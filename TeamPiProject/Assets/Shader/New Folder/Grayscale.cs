using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[Serializable, VolumeComponentMenu("Custom Post-processing/Grayscale")]
public class GrayScale : VolumeComponent, IPostProcessComponent
{
    private const string SHADER_NAME = "Hidden/Postprocess/Grayscale";
    private const string PROPERTY_AMOUNT = "_Amount";
    
    private Material _material;

    public BoolParameter IsEnable = new BoolParameter(false);
    public ClampedFloatParameter amount = new ClampedFloatParameter(0f, 0f, 1f);
    
    public bool IsActive()
    {
        if (IsEnable.value == false) return false;
        if (!active || 
            !_material || 
            amount.value <= 0.0f) return false;
        return true;
    }

    
    public void Setup()
    {
        if (!_material)
        {
            Shader shader = Shader.Find(SHADER_NAME);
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

    public void Render(CommandBuffer commandBuffer, ref RenderingData renderingData, RenderTargetIdentifier source, RenderTargetIdentifier destination)
    {
        if (!_material) return;
        
        _material.SetFloat(PROPERTY_AMOUNT, amount.value);
        
        commandBuffer.Blit(source, destination, _material);
    }

    public bool IsTileCompatible() => false;
}
