using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class CustomPostProcessPass : ScriptableRenderPass
{
	/*private RenderTargetIdentifier _source;
	private RenderTargetIdentifier _destA;
	private RenderTargetIdentifier _destB;
	private RenderTargetIdentifier _latestDest;

	private readonly int tempRTIdA = Shader.PropertyToID("_TempRTA");
	private readonly int tempRTIdB = Shader.PropertyToID("_TempRTB");*/

	protected const string _TEMP_BUFFER_NAME = "_TempThicknessBuffer";

	protected PostProcessOutlineComponenet _component;
	protected string _RenderTag { get; }

	private RenderTargetIdentifier _source;
	private RenderTargetHandle _tempTexture;

	public CustomPostProcessPass(string renderTag, RenderPassEvent passEvent)
	{
		renderPassEvent = passEvent;
		_RenderTag = renderTag;
	}

	public virtual void Setup(in RenderTargetIdentifier source)
	{
		_source = source;
		_tempTexture.Init(_TEMP_BUFFER_NAME);
	}

	/*public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
	{
		RenderTextureDescriptor descriptor = renderingData.cameraData.cameraTargetDescriptor;
		descriptor.depthBufferBits = 0;

		ScriptableRenderer renderer = renderingData.cameraData.renderer;
		_source = renderer.cameraColorTarget;

		cmd.GetTemporaryRT(tempRTIdA, descriptor, FilterMode.Bilinear);
		_destA = new RenderTargetIdentifier(tempRTIdA);
		cmd.GetTemporaryRT(tempRTIdB, descriptor, FilterMode.Bilinear);
		_destB = new RenderTargetIdentifier(tempRTIdB);
	}*/

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		if (renderingData.cameraData.isSceneViewCamera || !renderingData.postProcessingEnabled)
			return;

		/*CustomPostProcessingMaterials mats = CustomPostProcessingMaterials.Instance;
		if(mats == null)
		{
			Debug.LogError("Custom Post Processing Materials instance is null");
			return;
		}

		CommandBuffer cmd = CommandBufferPool.Get("Custom Post Processing");
		cmd.Clear();*/

		VolumeStack stack = VolumeManager.instance.stack;
		_component = stack.GetComponent<PostProcessOutlineComponenet>();
		if (_component) _component.Setup();
		if (!_component || !_component.IsActive()) return;

		CommandBuffer cmd = CommandBufferPool.Get(_RenderTag);
		RenderTargetIdentifier dest = _tempTexture.Identifier();

		// 렌더 텍스처 설정
		CameraData camData = renderingData.cameraData;
		RenderTextureDescriptor descriptor = new RenderTextureDescriptor(camData.camera.scaledPixelWidth, camData.camera.scaledPixelHeight);
		descriptor.colorFormat = camData.isHdrEnabled ? RenderTextureFormat.DefaultHDR : RenderTextureFormat.Default; // HDR 설정인 듯...?
		cmd.GetTemporaryRT(_tempTexture.id, descriptor);

		// 임시 버퍼 생성
		cmd.Blit(_source, dest);

		// Pass Rendering
		_component.Render(cmd, ref renderingData, dest, _source);
		cmd.ReleaseTemporaryRT(_tempTexture.id);

		/*#region Local Methods
		void BlitTo(Material mat, int pass = 0)
		{
			RenderTargetIdentifier first = _latestDest;
			RenderTargetIdentifier last = first == _destA ? _destB : _destA;
			Blit(cmd, first, last, mat, pass);

			_latestDest = last;
		}
		#endregion

		_latestDest = _source;*//*


		// -- Custom Effects -- // 
		PostProcessOutlineComponenet customeEffect = stack.GetComponent<PostProcessOutlineComponenet>();

		if (customeEffect.IsActive())
		{
			Material material = mats._customEffect;
			material.SetFloat(Shader.PropertyToID("_Thickness"), customeEffect._thickness.value);
			material.SetFloat(Shader.PropertyToID("_MinDepth"), customeEffect._depthMin.value);
			material.SetFloat(Shader.PropertyToID("_MaxDepth"), customeEffect._depthMax.value);

			BlitTo(material);
		}

		// End
		Blit(cmd, _latestDest, _source);*/

		context.ExecuteCommandBuffer(cmd);
		CommandBufferPool.Release(cmd);
	}

	/*public override void OnCameraCleanup(CommandBuffer cmd)
	{
		cmd.ReleaseTemporaryRT(tempRTIdA);
		cmd.ReleaseTemporaryRT(tempRTIdB);
	}*/
}
