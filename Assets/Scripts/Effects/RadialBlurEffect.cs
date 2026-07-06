using UnityEngine;

/// <summary>
/// 径向模糊控制器。挂到场景中任意物体上，通过动画事件或代码调用 Play 系列方法。
/// 使用前请在 URP Renderer 中添加 RadialBlurRendererFeature（菜单：FirstARPG/Effects/Setup Radial Blur）。
/// </summary>
public class RadialBlurEffect : MonoBehaviour
{
    public static RadialBlurEffect Instance { get; private set; }

    [Header("默认参数（动画事件无参调用时使用）")]
    [SerializeField, Range(0f, 1f)] private float defaultIntensity = 0.25f;
    [SerializeField, Min(0.01f)] private float defaultDuration = 0.35f;
    [SerializeField, Min(0f)] private float defaultFadeInTime = 0.05f;
    [SerializeField, Min(0f)] private float defaultFadeOutTime = 0.2f;

    [Header("模糊设置")]
    [SerializeField] private Vector2 blurCenter = new Vector2(0.5f, 0.5f);
    [SerializeField, Range(2, 32)] private int sampleCount = 12;
    [SerializeField] private bool useUnscaledTime;

    [Header("相机过滤")]
    [SerializeField] private Camera targetCamera;

    public static float CurrentIntensity { get; private set; }
    public static Vector2 CurrentCenter { get; private set; }
    public static int CurrentSampleCount { get; private set; } = 12;
    public static bool IsPlaying => CurrentIntensity > 0.001f;

    private float peakIntensity;
    private float totalDuration;
    private float fadeInTime;
    private float fadeOutTime;
    private float elapsedTime;
    private bool isPlaying;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;

        if (targetCamera == null)
            targetCamera = Camera.main;

        SyncStaticSettings();
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            CurrentIntensity = 0f;
        }
    }

    void Update()
    {
        if (!isPlaying)
            return;

        float delta = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
        elapsedTime += delta;

        if (elapsedTime >= totalDuration)
        {
            StopInternal();
            return;
        }

        CurrentIntensity = peakIntensity * EvaluateEnvelope(elapsedTime);
        SyncStaticSettings();
    }

    /// <summary>使用 Inspector 默认参数播放。</summary>
    public void PlayRadialBlur()
    {
        Play(defaultIntensity, defaultDuration, defaultFadeInTime, defaultFadeOutTime);
    }

    /// <summary>动画事件：仅指定强度，其余用默认值。</summary>
    public void PlayRadialBlur(float intensity)
    {
        Play(intensity, defaultDuration, defaultFadeInTime, defaultFadeOutTime);
    }

    /// <summary>动画事件：指定强度与总时长。</summary>
    public void PlayRadialBlur(float intensity, float duration)
    {
        Play(intensity, duration, defaultFadeInTime, defaultFadeOutTime);
    }

    /// <summary>完整参数播放。</summary>
    public void Play(float intensity, float duration, float fadeIn, float fadeOut)
    {
        peakIntensity = Mathf.Clamp01(intensity);
        totalDuration = Mathf.Max(duration, 0.01f);
        fadeInTime = Mathf.Max(0f, fadeIn);
        fadeOutTime = Mathf.Max(0f, fadeOut);

        float fadeTotal = fadeInTime + fadeOutTime;
        if (fadeTotal > totalDuration)
        {
            float scale = totalDuration / fadeTotal;
            fadeInTime *= scale;
            fadeOutTime *= scale;
        }

        elapsedTime = 0f;
        isPlaying = peakIntensity > 0.001f;
        SyncStaticSettings();

        if (isPlaying)
            CurrentIntensity = 0f;
        else
            StopInternal();
    }

    /// <summary>立即停止模糊。</summary>
    public void StopRadialBlur()
    {
        StopInternal();
    }

    /// <summary>设置模糊中心（屏幕 UV，0~1）。</summary>
    public void SetBlurCenter(float x, float y)
    {
        blurCenter = new Vector2(Mathf.Clamp01(x), Mathf.Clamp01(y));
        SyncStaticSettings();
    }

    /// <summary>将世界坐标点投影到屏幕中心作为模糊中心。</summary>
    public void SetBlurCenterFromWorld(Transform worldTarget)
    {
        if (worldTarget == null || targetCamera == null)
            return;

        Vector3 viewport = targetCamera.WorldToViewportPoint(worldTarget.position);
        if (viewport.z <= 0f)
            return;

        SetBlurCenter(viewport.x, viewport.y);
    }

    public bool ShouldAffectCamera(Camera camera)
    {
        if (!isPlaying && CurrentIntensity <= 0.001f)
            return false;

        if (targetCamera == null)
            return camera != null && camera.CompareTag("MainCamera");

        return camera == targetCamera;
    }

    private float EvaluateEnvelope(float time)
    {
        if (time <= fadeInTime)
        {
            if (fadeInTime <= 0f)
                return 1f;
            return time / fadeInTime;
        }

        float fadeOutStart = totalDuration - fadeOutTime;
        if (time >= fadeOutStart)
        {
            if (fadeOutTime <= 0f)
                return 0f;
            return 1f - (time - fadeOutStart) / fadeOutTime;
        }

        return 1f;
    }

    private void SyncStaticSettings()
    {
        CurrentCenter = blurCenter;
        CurrentSampleCount = sampleCount;
    }

    private void StopInternal()
    {
        isPlaying = false;
        elapsedTime = 0f;
        CurrentIntensity = 0f;
    }
}
