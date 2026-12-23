using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace DeadlineZero.Visuals
{
    /// <summary>
    /// URP 17 ScriptableRendererFeature that blits the DZPostGrade full-screen material
    /// (port of godot/scripts/PostGrade.gd) after post-processing. Uses the RenderGraph API
    /// (default in Unity 6) via AddRasterRenderPass + Blitter.BlitTexture and swaps
    /// UniversalResourceData.cameraColor, so no extra blit back is needed.
    /// </summary>
    public class DzPostGradeFeature : ScriptableRendererFeature
    {
        public Material passMaterial;
        public RenderPassEvent renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing;

        private DzPostGradePass _pass;

        public override void Create()
        {
            if (_pass == null)
            {
                _pass = new DzPostGradePass();
            }
            _pass.renderPassEvent = renderPassEvent;
            _pass.requiresIntermediateTexture = true;
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (renderingData.cameraData.cameraType != CameraType.Game)
            {
                return;
            }
            Material material = DzPostGradeState.ActiveMaterial;
            if (material == null)
            {
                material = passMaterial;
            }
            if (material == null)
            {
                Shader shader = Shader.Find(DzAssetLibrary.PostGradeShaderName);
                if (shader == null)
                {
                    return;
                }
                material = new Material(shader);
                material.name = "DZ_PostGrade_Auto";
                material.hideFlags = HideFlags.HideAndDontSave;
                passMaterial = material;
            }
            if (_pass == null)
            {
                _pass = new DzPostGradePass();
            }
            _pass.renderPassEvent = renderPassEvent;
            _pass.requiresIntermediateTexture = true;
            _pass.Setup(material);
            renderer.EnqueuePass(_pass);
        }

        public class DzPostGradePass : ScriptableRenderPass
        {
            private class PassData
            {
                public TextureHandle source;
                public Material material;
            }

            private const string PassName = "DZ Post Grade";
            private Material _material;

            public DzPostGradePass()
            {
                renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing;
            }

            public void Setup(Material material)
            {
                _material = material;
                requiresIntermediateTexture = true;
            }

            public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
            {
                if (_material == null)
                {
                    return;
                }
                UniversalResourceData resourceData = frameData.Get<UniversalResourceData>();
                TextureHandle source = resourceData.activeColorTexture;
                if (!source.IsValid())
                {
                    // requiresIntermediateTexture guarantees an intermediate color target; if it
                    // is somehow missing there is nothing safe to grade this frame.
                    return;
                }

                TextureDesc desc = renderGraph.GetTextureDesc(source);
                desc.name = "_DzPostGradeColor";
                desc.clearBuffer = false;
                desc.depthBufferBits = 0;
                TextureHandle destination = renderGraph.CreateTexture(desc);

                Material material = _material;
                using (IRasterRenderGraphBuilder builder = renderGraph.AddRasterRenderPass<PassData>(PassName, out PassData passData))
                {
                    passData.source = source;
                    passData.material = material;
                    builder.UseTexture(source, AccessFlags.Read);
                    builder.SetRenderAttachment(destination, 0, AccessFlags.Write);
                    builder.SetRenderFunc(static (PassData data, RasterGraphContext context) =>
                    {
                        Blitter.BlitTexture(context.cmd, data.source, new Vector4(1f, 1f, 0f, 0f), data.material, 0);
                    });
                }

                // Swap the active camera color so following passes read the graded result.
                resourceData.cameraColor = destination;
            }
        }
    }
}
