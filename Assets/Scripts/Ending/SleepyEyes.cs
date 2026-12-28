using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Shows the camera's picture through sleepy eyes: curved eyelids, blurred sight, and daylight shining
/// red through closed lids. EndingSequence changes the values. The UI is drawn on top and isn't affected.
/// </summary>
[RequireComponent(typeof(Camera))]
public class SleepyEyes : MonoBehaviour
{
    public Shader shader;
    [Range(0f, 1f)] public float open = 1f;
    [Range(0f, 1f)] public float blur = 0f;
    [Range(0f, 1f)] public float glare = 0f; // Dazzled by the light
    [Range(0f, 1f)] public float daylight = 0f; // How much light shines through closed lids
    public float maxBlurRadius = 0.03f; // As a part of the screen's height
    public Color lidColor = new Color(0.2f, 0.022f, 0.012f);

    private static readonly int OpenId = Shader.PropertyToID("_EyesOpen");
    private static readonly int BlurId = Shader.PropertyToID("_EyesBlur");
    private static readonly int GlareId = Shader.PropertyToID("_EyesGlare");
    private static readonly int LidColorId = Shader.PropertyToID("_LidColor");

    private Camera eyesCamera;
    private Material material;
    private EyesPass pass;

    private void OnEnable()
    {
        eyesCamera = GetComponent<Camera>();
        material = CoreUtils.CreateEngineMaterial(shader);
        pass = new EyesPass(material);
        RenderPipelineManager.beginCameraRendering += AddPass;
    }

    private void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering -= AddPass;
        CoreUtils.Destroy(material);
    }

    private void AddPass(ScriptableRenderContext context, Camera renderingCamera)
    {
        bool isWideAwake = open >= 1f && blur <= 0f && glare <= 0f;
        if (renderingCamera != eyesCamera || isWideAwake) return;

        // Shadows of whatever the car passes flicker over the lids, which look dark next to an open view
        float flicker = Mathf.Lerp(0.5f, 1f, Mathf.PerlinNoise(Time.time * 2.6f, 0f));
        float contrast = Mathf.Lerp(1f, 0.25f, open * 3f);

        material.SetFloat(OpenId, open);
        material.SetFloat(BlurId, blur * maxBlurRadius);
        material.SetFloat(GlareId, glare);
        material.SetColor(LidColorId, lidColor * (daylight * flicker * contrast));
        eyesCamera.GetUniversalAdditionalCameraData().scriptableRenderer.EnqueuePass(pass);
    }

    /// <summary>Runs the shader's two steps over the finished picture, before the color effects.</summary>
    private class EyesPass : ScriptableRenderPass
    {
        private const int BlurStep = 0;
        private const int EyesStep = 1;

        private readonly Material material;

        public EyesPass(Material material)
        {
            this.material = material;
            renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing;
            requiresIntermediateTexture = true;
        }

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            UniversalResourceData resources = frameData.Get<UniversalResourceData>();
            if (resources.isActiveTargetBackBuffer) return; // Can't be read from

            TextureHandle picture = resources.activeColorTexture;
            TextureDesc description = renderGraph.GetTextureDesc(picture);
            description.name = "_SleepyEyes";
            description.clearBuffer = false;
            description.msaaSamples = MSAASamples.None;
            TextureHandle blurred = renderGraph.CreateTexture(description);

            renderGraph.AddBlitPass(new RenderGraphUtils.BlitMaterialParameters(picture, blurred, material, BlurStep), "Sleepy Eyes Blur");
            renderGraph.AddBlitPass(new RenderGraphUtils.BlitMaterialParameters(blurred, picture, material, EyesStep), "Sleepy Eyes Lids");
        }
    }
}
