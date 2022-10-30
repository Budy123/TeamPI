/*using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using System;

[ExecuteInEditMode]
[Serializable]
[PostProcess(typeof(PostProcessOutlineRenderer), PostProcessEvent.AfterStack, "Outline")]
public class PostProcessOutline : PostProcessEffectSettings
{
    public FloatParameter thickness = new FloatParameter { value = 1f };
    public FloatParameter depthMin = new FloatParameter { value = 0f };
    public FloatParameter depthMax = new FloatParameter { value = 1f };
}
*//*

using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[Serializable, VolumeComponentMenu("Custom/Outline")]
public class PostProcessOutlineComponenet : VolumeComponent, IPostProcessComponent
{
	// Shader Parameters
	public FloatParameter _thickness = new FloatParameter(value: 1f);
	public FloatParameter _depthMin = new FloatParameter(value: 0f);
	public FloatParameter _depthMax = new FloatParameter(value: 1f);
	//public ClampedFloatParameter amount = new ClampedFloatParameter(0f, 0f, 1f);

    // Shader Data
    private const string _SHADER_NAME = "Hidden/Custom/OutlineEffectShader";
    private const string _PROPERTY_THICKNESS = "_Thickness";
    private const string _PROPERTY_DEPTHMIN = "_MinDepth";
    private const string _PROPERTY_DEPTHMAX = "_MaxDepth";

    private const string PROPERTY_AMOUNT = "_Amount";

    private Material _material;

    public bool IsActive() => _thickness.value > 0; //_thickness.value > 0;

    public bool IsTileCompatible() => false;

    public void Setup()
	{
        if (!_material)
		{
            Shader shader = Shader.Find(_SHADER_NAME);
            _material = CoreUtils.CreateEngineMaterial(shader);
		}
	}

    public void Destroy()
	{
		if (_material)
		{
            CoreUtils.Destroy(_material);
            _material = null;
		}
	}

    public void Render(CommandBuffer command, ref RenderingData renderingData, RenderTargetIdentifier source, RenderTargetIdentifier dest)
	{
        if (!_material) return;

		_material.SetFloat(_PROPERTY_THICKNESS, _thickness.value);
		_material.SetFloat(_PROPERTY_DEPTHMIN, _depthMin.value);
		_material.SetFloat(_PROPERTY_DEPTHMAX, _depthMax.value);
		//_material.SetFloat(PROPERTY_AMOUNT, amount.value);

        command.Blit(source, dest, _material);
	}
}*/