/*using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class PostProcessOutlineRenderer : PostProcessEffectRenderer<PostProcessOutline>
{
    public override void Render(PostProcessRenderContext context)
    {
        PropertySheet sheet = context.propertySheets.Get(Shader.Find("Hidden/Custom/OutlineEffectShader"));
        sheet.properties.SetFloat("_Thickness", settings.thickness);
        sheet.properties.SetFloat("_MinDepth", settings.depthMin);
        sheet.properties.SetFloat("_MaxDepth", settings.depthMax);

        context.command.BlitFullscreenTriangle(context.source, context.destination, sheet, 0);
    }
}
*/

using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;

public class PostProcessingOutlineRenderer : ScriptableRendererFeature
{
    private CustomPostProcessPass _pass;

	public override void Create()
	{
        _pass = new CustomPostProcessPass("OutlinePass", RenderPassEvent.AfterRenderingPostProcessing);
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
        _pass.Setup(renderer.cameraColorTarget);
		renderer.EnqueuePass(_pass);
	}
}