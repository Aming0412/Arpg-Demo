using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EdgeHighlight : MonoBehaviour
{
    [Header("Renderer")]
    [SerializeField] private Renderer[] targetRenderers;
    [SerializeField] private bool includeInactiveChildren = true;

    [Header("Edge Light")]
    [SerializeField] private Color edgeColor = new Color(0.2f, 0.8f, 1f, 1f);
    [SerializeField] private float intensity = 3f;
    [SerializeField] private float edgeWidth = 0.025f;
    [SerializeField] private Material edgeMaterial;

    [Header("Timing")]
    [SerializeField] private float fadeInTime = 0.05f;
    [SerializeField] private float holdTime = 0.15f;
    [SerializeField] private float fadeOutTime = 0.2f;
    [SerializeField] private bool useUnscaledTime;

    private static readonly int EdgeColorId = Shader.PropertyToID("_EdgeColor");
    private static readonly int EdgeWidthId = Shader.PropertyToID("_EdgeWidth");

    private readonly List<Renderer> edgeRenderers = new List<Renderer>();
    private readonly List<GameObject> edgeObjects = new List<GameObject>();
    private Material runtimeEdgeMaterial;
    private Coroutine edgeLightCoroutine;
    private float currentAmount;

    private void Awake()
    {
        CreateEdgeMaterial();
        CreateEdgeRenderers();
        ApplyEdgeLight(0f);
    }

    private void OnDisable()
    {
        StopRunningCoroutine();
        ApplyEdgeLight(0f);
    }

    private void OnDestroy()
    {
        StopRunningCoroutine();

        foreach (GameObject edgeObject in edgeObjects)
        {
            if (edgeObject == null)
                continue;

            if (Application.isPlaying)
                Destroy(edgeObject);
            else
                DestroyImmediate(edgeObject);
        }

        if (runtimeEdgeMaterial != null && runtimeEdgeMaterial != edgeMaterial)
        {
            if (Application.isPlaying)
                Destroy(runtimeEdgeMaterial);
            else
                DestroyImmediate(runtimeEdgeMaterial);
        }
    }

    /// <summary>
    /// 动画事件可直接调用：按默认时间播放一次边缘高亮。
    /// </summary>
    public void PlayEdgeLight()
    {
        PlayEdgeLight(holdTime);
    }

    /// <summary>
    /// 动画事件可传 float：按指定保持时间播放一次边缘高亮。
    /// </summary>
    public void PlayEdgeLight(float duration)
    {
        StopRunningCoroutine();
        edgeLightCoroutine = StartCoroutine(PlayEdgeLightCoroutine(Mathf.Max(0f, duration)));
    }

    /// <summary>
    /// 动画事件可调用：立刻打开边缘高亮，直到调用 StopEdgeLight。
    /// </summary>
    public void StartEdgeLight()
    {
        StopRunningCoroutine();
        ApplyEdgeLight(1f);
    }

    /// <summary>
    /// 动画事件可调用：立刻关闭边缘高亮。
    /// </summary>
    public void StopEdgeLight()
    {
        StopRunningCoroutine();
        ApplyEdgeLight(0f);
    }

    /// <summary>
    /// 动画事件可传 int：0 为关闭，非 0 为打开。
    /// </summary>
    public void SetEdgeLight(int isOn)
    {
        StopRunningCoroutine();
        ApplyEdgeLight(isOn == 0 ? 0f : 1f);
    }

    /// <summary>
    /// 动画事件可传 float：0 到 1 控制边缘高亮强度。
    /// </summary>
    public void SetEdgeLight(float amount)
    {
        StopRunningCoroutine();
        ApplyEdgeLight(Mathf.Clamp01(amount));
    }

    private IEnumerator PlayEdgeLightCoroutine(float duration)
    {
        yield return FadeEdgeLight(currentAmount, 1f, fadeInTime);
        yield return Wait(duration);
        yield return FadeEdgeLight(currentAmount, 0f, fadeOutTime);

        edgeLightCoroutine = null;
    }

    private IEnumerator FadeEdgeLight(float from, float to, float time)
    {
        if (time <= 0f)
        {
            ApplyEdgeLight(to);
            yield break;
        }

        float timer = 0f;
        while (timer < time)
        {
            timer += useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            ApplyEdgeLight(Mathf.Lerp(from, to, timer / time));
            yield return null;
        }

        ApplyEdgeLight(to);
    }

    private IEnumerator Wait(float time)
    {
        if (time <= 0f)
            yield break;

        if (useUnscaledTime)
            yield return new WaitForSecondsRealtime(time);
        else
            yield return new WaitForSeconds(time);
    }

    private void CreateEdgeMaterial()
    {
        if (edgeMaterial != null)
        {
            runtimeEdgeMaterial = new Material(edgeMaterial);
            return;
        }

        Shader shader = Shader.Find("FirstARPG/EdgeHighlight");
        if (shader != null)
            runtimeEdgeMaterial = new Material(shader);
        else
            Debug.LogWarning("找不到 FirstARPG/EdgeHighlight Shader，边缘光不会显示。", this);
    }

    private void CreateEdgeRenderers()
    {
        edgeRenderers.Clear();
        edgeObjects.Clear();

        if (runtimeEdgeMaterial == null)
            return;

        if (targetRenderers == null || targetRenderers.Length == 0)
            targetRenderers = GetComponentsInChildren<Renderer>(includeInactiveChildren);

        foreach (Renderer targetRenderer in targetRenderers)
        {
            if (targetRenderer == null)
                continue;

            if (targetRenderer is SkinnedMeshRenderer skinnedMeshRenderer)
            {
                CreateSkinnedEdgeRenderer(skinnedMeshRenderer);
                continue;
            }

            if (targetRenderer is MeshRenderer meshRenderer)
                CreateMeshEdgeRenderer(meshRenderer);
        }
    }

    private void CreateSkinnedEdgeRenderer(SkinnedMeshRenderer sourceRenderer)
    {
        if (sourceRenderer.sharedMesh == null)
            return;

        GameObject edgeObject = CreateEdgeObject(sourceRenderer.transform, sourceRenderer.gameObject.name);
        SkinnedMeshRenderer edgeRenderer = edgeObject.AddComponent<SkinnedMeshRenderer>();
        edgeRenderer.sharedMesh = sourceRenderer.sharedMesh;
        edgeRenderer.bones = sourceRenderer.bones;
        edgeRenderer.rootBone = sourceRenderer.rootBone;
        edgeRenderer.localBounds = sourceRenderer.localBounds;
        edgeRenderer.updateWhenOffscreen = sourceRenderer.updateWhenOffscreen;
        edgeRenderer.quality = sourceRenderer.quality;
        edgeRenderer.sharedMaterials = CreateMaterialArray(sourceRenderer.sharedMesh.subMeshCount);

        RegisterEdgeRenderer(edgeObject, edgeRenderer);
    }

    private void CreateMeshEdgeRenderer(MeshRenderer sourceRenderer)
    {
        MeshFilter sourceFilter = sourceRenderer.GetComponent<MeshFilter>();
        if (sourceFilter == null || sourceFilter.sharedMesh == null)
            return;

        GameObject edgeObject = CreateEdgeObject(sourceRenderer.transform, sourceRenderer.gameObject.name);
        MeshFilter edgeFilter = edgeObject.AddComponent<MeshFilter>();
        MeshRenderer edgeRenderer = edgeObject.AddComponent<MeshRenderer>();
        edgeFilter.sharedMesh = sourceFilter.sharedMesh;
        edgeRenderer.sharedMaterials = CreateMaterialArray(sourceFilter.sharedMesh.subMeshCount);

        RegisterEdgeRenderer(edgeObject, edgeRenderer);
    }

    private GameObject CreateEdgeObject(Transform sourceTransform, string sourceName)
    {
        GameObject edgeObject = new GameObject(sourceName + "_EdgeLight");
        edgeObject.transform.SetParent(sourceTransform, false);
        edgeObject.transform.localPosition = Vector3.zero;
        edgeObject.transform.localRotation = Quaternion.identity;
        edgeObject.transform.localScale = Vector3.one;
        edgeObject.layer = sourceTransform.gameObject.layer;
        return edgeObject;
    }

    private Material[] CreateMaterialArray(int count)
    {
        Material[] materials = new Material[Mathf.Max(1, count)];
        for (int i = 0; i < materials.Length; i++)
        {
            materials[i] = runtimeEdgeMaterial;
        }

        return materials;
    }

    private void RegisterEdgeRenderer(GameObject edgeObject, Renderer edgeRenderer)
    {
        edgeRenderer.enabled = false;
        edgeRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        edgeRenderer.receiveShadows = false;

        edgeObjects.Add(edgeObject);
        edgeRenderers.Add(edgeRenderer);
    }

    private void ApplyEdgeLight(float amount)
    {
        currentAmount = Mathf.Clamp01(amount);
        Color highlightColor = edgeColor * intensity;
        highlightColor.a = edgeColor.a * currentAmount;

        if (runtimeEdgeMaterial != null)
        {
            runtimeEdgeMaterial.SetColor(EdgeColorId, highlightColor);
            runtimeEdgeMaterial.SetFloat(EdgeWidthId, edgeWidth * currentAmount);
        }

        foreach (Renderer edgeRenderer in edgeRenderers)
        {
            if (edgeRenderer != null)
                edgeRenderer.enabled = currentAmount > 0.001f;
        }
    }

    private void StopRunningCoroutine()
    {
        if (edgeLightCoroutine == null)
            return;

        StopCoroutine(edgeLightCoroutine);
        edgeLightCoroutine = null;
    }
}
