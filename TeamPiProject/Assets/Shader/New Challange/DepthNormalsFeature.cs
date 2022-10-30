using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class DepthNormalsFeature : ScriptableRendererFeature
{
	public class CustomPostProcessPass : ScriptableRenderPass
	{
		/*protected const string _TEMP_BUFFER_NAME = "_TempThicknessBuffer";
		//protected const string _TEMP_ZBUFFER_NAME = "_TempZBuffer";

		protected PostProcessOutlineComponenet _component;
		protected string _RenderTag { get; }

		private RenderTargetIdentifier _source;
		private RenderTargetHandle _tempTexture;*/
		//private RenderTargetHandle _tempZTexture;

		private int kDepthBufferBits = 32;
		private RenderTargetHandle depthAttachmentHandle { get; set; }
		internal RenderTextureDescriptor descriptor { get; private set; }

		private Material depthNormalMatrtial = null;
		private FilteringSettings m_FilteringSttings;
		string m_ProfilerTag = "DepthNoramls Prepass";
		ShaderTagId m_ShaderTagId = new ShaderTagId("DepthOnly");

		public CustomPostProcessPass(RenderQueueRange renderQueueRange, LayerMask layerMask, Material m)
		{
			m_FilteringSttings = new FilteringSettings(renderQueueRange, layerMask);
			depthNormalMatrtial = m;
		}

		public void Setup(RenderTextureDescriptor baseDescriptor, RenderTargetHandle depthAttachment)
		{
			depthAttachmentHandle = depthAttachment;
			baseDescriptor.colorFormat = RenderTextureFormat.ARGB32;
			baseDescriptor.depthBufferBits = kDepthBufferBits;
			descriptor = baseDescriptor;
		}

		public override void Configure(CommandBuffer cmd, RenderTextureDescriptor renderTextureDescriptor)
		{
			cmd.GetTemporaryRT(depthAttachmentHandle.id, descriptor, FilterMode.Point);
			ConfigureTarget(depthAttachmentHandle.Identifier());
			ConfigureClear(ClearFlag.All, Color.black);
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData rendering)
		{
			CommandBuffer cmd = CommandBufferPool.Get(m_ProfilerTag);

			using (new ProfilingSample(cmd, m_ProfilerTag))
			{
				context.ExecuteCommandBuffer(cmd);
				cmd.Clear();

				SortingCriteria sortFlags = rendering.cameraData.defaultOpaqueSortFlags;
				DrawingSettings drawSettings = CreateDrawingSettings(m_ShaderTagId, ref rendering, sortFlags);
				drawSettings.perObjectData = PerObjectData.None;

				ref CameraData cameraData = ref rendering.cameraData;
				Camera camera = cameraData.camera;
				if (cameraData.isStereoEnabled)
					context.StartMultiEye(camera);

				drawSettings.overrideMaterial = depthNormalMatrtial;

				context.DrawRenderers(rendering.cullResults, ref drawSettings, ref m_FilteringSttings);

				cmd.SetGlobalTexture("_CameraDepthNormalsTexture", depthAttachmentHandle.id);
			}

			context.ExecuteCommandBuffer(cmd);
			CommandBufferPool.Release(cmd);
		}

		public override void FrameCleanup(CommandBuffer cmd)
		{
			if (depthAttachmentHandle != RenderTargetHandle.CameraTarget)
			{
				cmd.ReleaseTemporaryRT(depthAttachmentHandle.id);
				depthAttachmentHandle = RenderTargetHandle.CameraTarget;
			}
		}

		/*public CustomPostProcessPass(string renderTag, RenderPassEvent passEvent)
		{
			renderPassEvent = passEvent;
			_RenderTag = renderTag;
		}

		public virtual void Setup(in RenderTargetIdentifier source)
		{
			_source = source;
			_tempTexture.Init(_TEMP_BUFFER_NAME);
			//_tempZTexture.Init(_TEMP_ZBUFFER_NAME);
		}

		*//*public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
		{
			RenderTextureDescriptor descriptor = renderingData.cameraData.cameraTargetDescriptor;
			descriptor.depthBufferBits = 0;

			ScriptableRenderer renderer = renderingData.cameraData.renderer;
			_source = renderer.cameraColorTarget;

			cmd.GetTemporaryRT(tempRTIdA, descriptor, FilterMode.Bilinear);
			_destA = new RenderTargetIdentifier(tempRTIdA);
			cmd.GetTemporaryRT(tempRTIdB, descriptor, FilterMode.Bilinear);
			_destB = new RenderTargetIdentifier(tempRTIdB);
		}*//*

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (*//*renderingData.cameraData.isSceneViewCamera ||*//* !renderingData.postProcessingEnabled)
				return;

			*//*CustomPostProcessingMaterials mats = CustomPostProcessingMaterials.Instance;
			if(mats == null)
			{
				Debug.LogError("Custom Post Processing Materials instance is null");
				return;
			}

			CommandBuffer cmd = CommandBufferPool.Get("Custom Post Processing");
			cmd.Clear();*//*

			VolumeStack stack = VolumeManager.instance.stack;
			_component = stack.GetComponent<PostProcessOutlineComponenet>();
			if (_component) _component.Setup();
			if (!_component || !_component.IsActive()) return;

			CommandBuffer cmd = CommandBufferPool.Get(_RenderTag);
			RenderTargetIdentifier dest = _tempTexture.Identifier();
			//RenderTargetIdentifier zBuffer = _tempTexture.Identifier();

			// 렌더 텍스처 설정
			CameraData camData = renderingData.cameraData;
			RenderTextureDescriptor descriptor = new RenderTextureDescriptor(camData.camera.scaledPixelWidth, camData.camera.scaledPixelHeight);
			descriptor.colorFormat = camData.isHdrEnabled ? RenderTextureFormat.DefaultHDR : RenderTextureFormat.Default; // HDR 설정인 듯...?
			cmd.GetTemporaryRT(_tempTexture.id, descriptor);
			//cmd.GetTemporaryRT(_tempZTexture.id, descriptor);

			// 임시 버퍼 생성
			cmd.Blit(_source, dest);
			//cmd.Blit(_source, zBuffer);

			// Pass Rendering
			_component.Render(cmd, ref renderingData, dest, _source);
			cmd.ReleaseTemporaryRT(_tempTexture.id);
			//cmd.ReleaseTemporaryRT(_tempZTexture.id);

			*//*#region Local Methods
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
			Blit(cmd, _latestDest, _source);*//*

			context.ExecuteCommandBuffer(cmd);
			CommandBufferPool.Release(cmd);
		}

		*//*public override void OnCameraCleanup(CommandBuffer cmd)
		{
			cmd.ReleaseTemporaryRT(tempRTIdA);
			cmd.ReleaseTemporaryRT(tempRTIdB);
		}*/
	}

	CustomPostProcessPass depthNormalsPass;
	RenderTargetHandle depthNormalsTexture;
	Material depthNormalsMaterial;

	public override void Create()
	{
		depthNormalsMaterial = CoreUtils.CreateEngineMaterial("Hidden/Internal-DepthNormalsTexture");
		depthNormalsPass = new CustomPostProcessPass(RenderQueueRange.opaque, -1, depthNormalsMaterial);
		depthNormalsPass.renderPassEvent = RenderPassEvent.AfterRenderingPrePasses;
		depthNormalsTexture.Init("_CameraDepthNormalsTexture");
	}

	// Here you can inject one or multiple render passes in the renderer.
	// This method is called when setting up the renderer once per-camera.
	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		depthNormalsPass.Setup(renderingData.cameraData.cameraTargetDescriptor, depthNormalsTexture);
		renderer.EnqueuePass(depthNormalsPass);
	}
}

