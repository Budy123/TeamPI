Shader "Hidden/Custom/OutlineEffectShader"
{
    // HLSLINCLUDE
    // #include "Packages/com.unity.postprocessing/PostProcessing/Shaders/StdLib.hlsl"
    
    // TEXTURE2D_SAMPLER2D(_MainTex, sampler_MainTex);
    // float4 _MainTex_TexelSize;
    // TEXTURE2D_SAMPLER2D(_CameraDepthTexture, sampler_CameraDepthTexture);
    // float4x4 unity_MatrixMVP;

    // half _MinDepth;
    // half _MaxDepth;
    // half _Thickness;
    // half4 _EdgeColor;

    // struct v2f {
    //     float2 uv : TEXCOORD0;
    //     float4 vertex : SV_POSITION;
    //     float3 screen_pos : TEXCOORD2;
    // };

    //         inline float4 ComputeScreenPos(float4 pos) {
    //             float4 o = pos * 0.5f;
    //             o.xy = float2(o.x, o.y * _ProjectionParams.x) + o.w;
    //             o.zw = pos.zw;
    //             return o;
    //         }

    //         v2f Vert(AttributesDefault v) {
    //             v2f o;
    //             o.vertex = float4(v.vertex.xy, 0.0, 1.0);
    //             o.uv = TransformTriangleVertexToUV(v.vertex.xy);
    //             o.screen_pos = ComputeScreenPos(o.vertex);
    //         #if Unity_UV_STARTS_AT_TOP
    //             o.uv = o.uv * float2(1.0, -1.0) + float2(0.0, 1.0);
    //         #endif
            
    //             return o;
    //         }

    //         float4 Frag(v2f i) : SV_Target{
    //             float4 original = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv);
    //             float4 depth = SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, sampler_CameraDepthTexture, i.uv); // for testing

    //             // four sample UV points
    //             float offset_positive = +ceil(_Thickness * 0.5);
    //             float offset_negative = -floor(_Thickness * 0.5);
    //             float left = _MainTex_TexelSize.x * offset_negative;
    //             float right = _MainTex_TexelSize.x * offset_positive;
    //             float top = _MainTex_TexelSize.y * offset_negative;
    //             float bottom = _MainTex_TexelSize.y * offset_positive;
    //             float2 uv0 = i.uv + float2(left, top);
    //             float2 uv1 = i.uv + float2(right, bottom);
    //             float2 uv2 = i.uv + float2(right, top);
    //             float2 uv3 = i.uv + float2(left, bottom);

    //             // smaple depth
    //             float d0 = Linear01Depth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, sampler_CameraDepthTexture, uv0));
    //             float d1 = Linear01Depth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, sampler_CameraDepthTexture, uv1));
    //             float d2 = Linear01Depth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, sampler_CameraDepthTexture, uv2));
    //             float d3 = Linear01Depth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, sampler_CameraDepthTexture, uv3));
    //             float d = length(float2(d1 - d0, d3 - d2));
    //             d = smoothstep(_MinDepth, _MaxDepth, d);
    //             half4 output = d;
    //             return output;
    //         }
    // ENDHLSL

    // SubShader{
    //     Cull Off ZWrite Off ZTest Always
    //     //Tags{ "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline"}
    //     Pass{
    //         HLSLPROGRAM
    //         #pragma vertex Vert
    //         #pragma fragment Frag
            
            
    
    //         ENDHLSL
    //     }
    // }
    Properties 
	{
        //_MainTex ("Main Texture", 2D) = "white"{}
		_OutlineColor ("Outline Color", Color) = (0,0,0,1)
		_Outline ("Outline width", Range (0, 1.0)) = .5
	}
	SubShader 
	{
		Tags { "RenderType"="Opaque" }
		
		Cull Front
        ZWrite On
        ColorMask RGB
        Blend SrcAlpha OneMinusSrcAlpha

		Pass 
		{
			Name "OUTLINE"
			
            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_fog

            TEXTURE2D(_MainTex);
            TEXTURE2D(_CameraDepthTexture); 
            SAMPLER(sampler_MainTex);
            SAMPLER(sampler_CameraDepthTexture);
            float4 _MainTex_TexelSize;
            float4x4 unity_MatrixMVP;
			
            CBUFFER_START(UnityPerMaterial)
            float _Outline;
            float4 _OutlineColor;
            float4 _depthBuffer;
            CBUFFER_END
			
            struct Attributes 
            {
                //float4 positionOS : POSITION;
                //float3 normalOS : NORMAL;
                //UNITY_VERTEX_INPUT_INSTANCE_ID
                float3 vertex : POSITION;
            };
        
            struct Varyings 
            {
                // float4 positionCS : SV_POSITION;
                // half fogCoord : TEXCOORD0;
                // half4 color : COLOR;
                // UNITY_VERTEX_OUTPUT_STEREO
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float3 screen_pos : TEXCOORD2;
                half4 color : COLOR;
            };

            float2 TransformTriangleVertexToUV(float2 vertex)
            {
                float2 uv = (vertex + 1.0) * 0.5;
                return uv;
            }
            
            Varyings vert(Attributes input) 
            {
                // Varyings output = (Varyings)0;
                // UNITY_SETUP_INSTANCE_ID(input);
                // UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
	
                // input.positionOS.xyz += input.normalOS.xyz * _Outline;
                
                // VertexPositionInputs vertexInput = GetVertexPositionInputs(input.positionOS.xyz);
                // output.positionCS = vertexInput.positionCS;
                
                // output.color = _OutlineColor;
                // output.fogCoord = ComputeFogFactor(output.positionCS.z);
                // return output;
                Varyings o;
                o.vertex = float4(input.vertex.xy, 0.0, 1.0);
                o.uv = TransformTriangleVertexToUV(input.vertex.xy);
                o.screen_pos = ComputeScreenPos(o.vertex);
                o.color = _OutlineColor;
            #if Unity_UV_STARTS_AT_TOP
                o.uv = o.uv * float2(1.0, -1.0) + float2(0.0, 1.0);
            #endif
            
                return o;
            }
			
			half4 frag(Varyings i) : SV_Target
			{
				//i.color.rgb = MixFog(i.color.rgb, i.uv);
                float4 original = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv);
                float4 depth = SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, sampler_CameraDepthTexture, i.uv); // for testing

                // four sample UV points
                float offset_positive = +ceil(_Outline * 0.5);
                float offset_negative = -floor(_Outline * 0.5);
                float left = _MainTex_TexelSize.x * offset_negative;
                float right = _MainTex_TexelSize.x * offset_positive;
                float top = _MainTex_TexelSize.y * offset_negative;
                float bottom = _MainTex_TexelSize.y * offset_positive;
                float2 uv0 = i.uv + float2(left, top);
                float2 uv1 = i.uv + float2(right, bottom);
                float2 uv2 = i.uv + float2(right, top);
                float2 uv3 = i.uv + float2(left, bottom);

                // smaple depth
                float d0 = Linear01Depth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, sampler_CameraDepthTexture, uv0), _depthBuffer);
                float d1 = Linear01Depth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, sampler_CameraDepthTexture, uv1), _depthBuffer);
                float d2 = Linear01Depth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, sampler_CameraDepthTexture, uv2), _depthBuffer);
                float d3 = Linear01Depth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, sampler_CameraDepthTexture, uv3), _depthBuffer);
                float d = length(float2(d1 - d0, d3 - d2));
                d = smoothstep(0, 1, d);
                half4 output = d;
                return output * i.color;
				//return i.color;
			}
            ENDHLSL
		}
	}
}
