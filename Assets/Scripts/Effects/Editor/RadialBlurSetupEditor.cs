#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public static class RadialBlurSetupEditor
{
    private const string RendererAssetPath = "Assets/URPDefaultResources/UniversalRenderPipelineAsset_Renderer.asset";

    [MenuItem("FirstARPG/Effects/Setup Radial Blur")]
    public static void SetupRadialBlur()
    {
        var rendererData = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererAssetPath);
        if (rendererData == null)
        {
            EditorUtility.DisplayDialog(
                "Radial Blur",
                "未找到 URP Renderer 资源：\n" + RendererAssetPath + "\n\n请手动将 RadialBlurRendererFeature 添加到当前使用的 Forward Renderer。",
                "确定");
            return;
        }

        foreach (var feature in rendererData.rendererFeatures)
        {
            if (feature is RadialBlurRendererFeature)
            {
                EditorUtility.DisplayDialog("Radial Blur", "RadialBlurRendererFeature 已存在于 Renderer 中。", "确定");
                Selection.activeObject = rendererData;
                return;
            }
        }

        var blurFeature = ScriptableObject.CreateInstance<RadialBlurRendererFeature>();
        blurFeature.name = "RadialBlurRendererFeature";

        AssetDatabase.AddObjectToAsset(blurFeature, rendererData);

        var serializedRenderer = new SerializedObject(rendererData);
        SerializedProperty featuresProp = serializedRenderer.FindProperty("m_RendererFeatures");
        featuresProp.InsertArrayElementAtIndex(featuresProp.arraySize);
        featuresProp.GetArrayElementAtIndex(featuresProp.arraySize - 1).objectReferenceValue = blurFeature;
        serializedRenderer.ApplyModifiedPropertiesWithoutUndo();

        EditorUtility.SetDirty(rendererData);
        AssetDatabase.SaveAssets();

        Selection.activeObject = rendererData;
        EditorUtility.DisplayDialog(
            "Radial Blur",
            "已将 RadialBlurRendererFeature 添加到 URP Renderer。\n\n接下来：\n1. 在场景中创建空物体并挂载 RadialBlurEffect\n2. 在动画事件中调用 PlayRadialBlur()",
            "确定");
    }
}
#endif
