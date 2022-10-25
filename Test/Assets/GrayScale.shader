Shader "Hidden/GrayScale"
{
    HLSLINCLUDE
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
    #include "Packages/com.unity.render-pipelines.universal/Shaders/PostProcessing/Common.hlsl"

    TEXTURE2D(_MainTex);
    SAMPLER(sampler_MainTex);
    float4 _MainTex_TexelSize;
    TEXTURE2D(_CameraDepthTexture);
    SAMPLER(sampler_CameraDepthTexture);
    float4x4 unity_MatrixMVP;

    float _Blend;
    half _MinDepth;
    half _MaxDepth;
    half _Thickness;
    half4 _EdgeColor;

    struct v2f {
        float2 uv : TEXCOORD0;
        float4 vertex : SV_POSITION;
        float3 screen_pos : TEXCOORD2;
    };

    struct AttributesDefault
    {
        float3 vertex : POSITION;
    };

    float4 ComputeScreenPosi(float4 pos) {
        float4 o = pos * 0.5f;
        o.xy = float2(o.x, o.y * _ProjectionParams.x) + o.w;
        o.zw = pos.zw;
        return o;
    }

    float2 TransformTriangleVertexToUV(float2 vertex)
    {
        float2 uv = (vertex + 1.0) * 0.5;
        return uv;
    }

    v2f Vert(AttributesDefault v) {
        v2f o;
        o.vertex = float4(v.vertex.xy, 0.0, 1.0);
        o.uv = TransformTriangleVertexToUV(v.vertex.xy);
        o.screen_pos = ComputeScreenPosi(o.vertex);
    #if Unity_UV_STARTS_AT_TOP
        o.uv = o.uv * float2(1.0, -1.0) + float2(0.0, 1.0);
    #endif
    
        return o;
    }

    float4 Frag(v2f i) : SV_Target{
        float4 original = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv);
        float4 depth = SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, sampler_CameraDepthTexture, i.uv); // for testin
        // four sample UV points
        _MinDepth = 0;
        _MaxDepth = 1;
        float offset_positive = +ceil(_Blend * 0.5);
        float offset_negative = -floor(_Blend * 0.5);
        float left = _MainTex_TexelSize.x * offset_negative;
        float right = _MainTex_TexelSize.x * offset_positive;
        float top = _MainTex_TexelSize.y * offset_negative;
        float bottom = _MainTex_TexelSize.y * offset_positive;
        float2 uv0 = i.uv + float2(left, top);
        float2 uv1 = i.uv + float2(right, bottom);
        float2 uv2 = i.uv + float2(right, top);
        float2 uv3 = i.uv + float2(left, bottom);
        // sample depth
        float d0 = Linear01Depth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, sampler_CameraDepthTexture, uv0));
        float d1 = Linear01Depth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, sampler_CameraDepthTexture, uv1));
        float d2 = Linear01Depth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, sampler_CameraDepthTexture, uv2));
        float d3 = Linear01Depth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, sampler_CameraDepthTexture, uv3));
        float d = length(float2(d1 - d0, d3 - d2));
        d = smoothstep(_MinDepth, _MaxDepth, d);
        half4 output = d;
        return output;
    }
    ENDHLSL

    SubShader{
        Cull Off ZWrite Off ZTest Always
        Pass{
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma ComputeScreenPos ComputeScreenPos
            ENDHLSL
        }
    }
    //  HLSLINCLUDE
    // #include "Packages/com.yetman.render-pipelines.universal.postprocess/ShaderLibrary/Core.hlsl"
    // #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

    // TEXTURE2D_X(_MainTex);

    // float _Blend;

    // float4 GrayscaleFragmentProgram (PostProcessVaryings input) : SV_Target
    // {
    //     UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

    //     float2 uv = UnityStereoTransformScreenSpaceTex(input.texcoord);
    //     float4 color = LOAD_TEXTURE2D_X(_MainTex, uv * _ScreenSize.xy);
        
    //     // Blend between the original and the grayscale color
    //     color.rgb = lerp(color.rgb, Luminance(color.rgb).xxx, _Blend);
        
    //     return color;
    // }
    // ENDHLSL

    // SubShader
    // {
    //     Cull Off ZWrite Off ZTest Always
    //     Pass
    //     {
    //         HLSLPROGRAM
    //         #pragma vertex FullScreenTrianglePostProcessVertexProgram
    //         #pragma fragment GrayscaleFragmentProgram
    //         ENDHLSL
    //     }
    // }
    // Fallback Off
}
