using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// URP 径向模糊渲染特性。添加到 Forward Renderer 后，由 RadialBlurEffect 驱动参数。
/// </summary>
public class RadialBlurRendererFeature : ScriptableRendererFeature
{
    [SerializeField] private Shader radialBlurShader;

    private Material blurMaterial;
    private RadialBlurRenderPass renderPass;

    private static readonly int BlurStrengthId = Shader.PropertyToID("_BlurStrength");
    private static readonly int BlurCenterId = Shader.PropertyToID("_BlurCenter");
    private static readonly int SampleCountId = Shader.PropertyToID("_SampleCount");

    public override void Create()
    {
        renderPass = new RadialBlurRenderPass();
        renderPass.renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing;
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (UniversalRenderer.IsOffscreenDepthTexture(in renderingData.cameraData))
            return;

        Camera camera = renderingData.cameraData.camera;
        if (camera == null)
            return;

        if (camera.cameraType is CameraType.Preview or CameraType.Reflection)
            return;

        if (RadialBlurEffect.Instance != null && !RadialBlurEffect.Instance.ShouldAffectCamera(camera))
            return;

        if (!RadialBlurEffect.IsPlaying)
            return;

        if (!EnsureMaterial())
            return;

        renderPass.Setup(blurMaterial);
        renderer.EnqueuePass(renderPass);
    }

    protected override void Dispose(bool disposing)
    {
        renderPass?.Dispose();
        CoreUtils.Destroy(blurMaterial);
        blurMaterial = null;
    }

    private bool EnsureMaterial()
    {
        if (blurMaterial != null)
            return true;

        if (radialBlurShader == null)
            radialBlurShader = Shader.Find("FirstARPG/RadialBlur");

        if (radialBlurShader == null)
        {
            Debug.LogError("RadialBlurRendererFeature: 找不到 FirstARPG/RadialBlur Shader。");
            return false;
        }

        blurMaterial = CoreUtils.CreateEngineMaterial(radialBlurShader);
        return blurMaterial != null;
    }

    private sealed class RadialBlurRenderPass : ScriptableRenderPass
    {
        private Material material;
        private RTHandle copiedColor;
        private static readonly ProfilingSampler ProfilingSampler = new("RadialBlur");

        public void Setup(Material mat)
        {
            material = mat;
        }

        public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
        {
            ResetTarget();

            var desc = renderingData.cameraData.cameraTargetDescriptor;
            desc.msaaSamples = 1;
            desc.depthBufferBits = 0;
            RenderingUtils.ReAllocateIfNeeded(ref copiedColor, desc, FilterMode.Bilinear, TextureWrapMode.Clamp, name: "_RadialBlurColorCopy");
        }

        public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
        {
            if (material == null)
                return;

            CommandBuffer cmd = CommandBufferPool.Get();
            using (new ProfilingScope(cmd, ProfilingSampler))
            {
                material.SetFloat(BlurStrengthId, RadialBlurEffect.CurrentIntensity);
                material.SetVector(BlurCenterId, RadialBlurEffect.CurrentCenter);
                material.SetInt(SampleCountId, RadialBlurEffect.CurrentSampleCount);

                RTHandle cameraColor = renderingData.cameraData.renderer.cameraColorTargetHandle;

                Blitter.BlitCameraTexture(cmd, cameraColor, copiedColor);
                Blitter.BlitCameraTexture(cmd, copiedColor, cameraColor, material, 0);
            }

            context.ExecuteCommandBuffer(cmd);
            CommandBufferPool.Release(cmd);
        }

        public void Dispose()
        {
            copiedColor?.Release();
        }
    }
}
