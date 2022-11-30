// Made with Amplify Shader Editor
// Available at the Unity Asset Store - http://u3d.as/y3X 
Shader "Shield"
{
	Properties
	{
		_T_Shield01("T_Shield01", 2D) = "white" {}
		_T_Cloud03("T_Cloud03", 2D) = "white" {}
		_Lerp_Con("Lerp_Con", Range( 0 , 1)) = 0.2941177
		_Line_Location("Line_Location", Range( 0 , 1)) = 1
		_Line_Interval("Line_Interval", Range( 0 , 1)) = 0.05
		_Line_Inten("Line_Inten", Float) = 1
		_Shield_Inten("Shield_Inten", Float) = 1
		_ShieldLine_Color("ShieldLine_Color", Color) = (1,1,1,0)
		_Line_Color("Line_Color", Color) = (0,0.00298214,1,0)
		[Toggle]_Particle_Switch("Particle_Switch", Float) = 0
		_Opacity("Opacity", Range( 0 , 1)) = 0
		[HideInInspector] _texcoord( "", 2D ) = "white" {}
		[HideInInspector] __dirty( "", Int ) = 1
	}

	SubShader
	{
		Tags{ "RenderType" = "Custom"  "Queue" = "Transparent+0" "IsEmissive" = "true"  }
		Cull Back
		ZWrite Off
		Blend SrcAlpha One
		
		CGINCLUDE
		#include "UnityPBSLighting.cginc"
		#include "Lighting.cginc"
		#pragma target 3.0
		#undef TRANSFORM_TEX
		#define TRANSFORM_TEX(tex,name) float4(tex.xy * name##_ST.xy + name##_ST.zw, tex.z, tex.w)
		struct Input
		{
			float4 uv_texcoord;
			float4 vertexColor : COLOR;
		};

		uniform float _Shield_Inten;
		uniform float4 _ShieldLine_Color;
		uniform sampler2D _T_Shield01;
		uniform float4 _T_Shield01_ST;
		uniform sampler2D _T_Cloud03;
		uniform float _Lerp_Con;
		uniform float _Particle_Switch;
		uniform float _Line_Location;
		uniform float _Line_Interval;
		uniform float _Line_Inten;
		uniform float4 _Line_Color;
		uniform float _Opacity;

		inline half4 LightingUnlit( SurfaceOutput s, half3 lightDir, half atten )
		{
			return half4 ( 0, 0, 0, s.Alpha );
		}

		void surf( Input i , inout SurfaceOutput o )
		{
			float2 uv_T_Shield01 = i.uv_texcoord * _T_Shield01_ST.xy + _T_Shield01_ST.zw;
			float lerpResult10 = lerp( ( 1.0 - i.uv_texcoord.y ) , tex2D( _T_Cloud03, i.uv_texcoord.xy ).r , _Lerp_Con);
			float temp_output_17_0 = step( lerpResult10 , ( (( _Particle_Switch )?( i.uv_texcoord.z ):( _Line_Location )) + (0.0 + (_Line_Interval - 0.0) * (1.0 - 0.0) / (1.0 - 0.0)) ) );
			float temp_output_21_0 = ( temp_output_17_0 - step( lerpResult10 , (( _Particle_Switch )?( i.uv_texcoord.z ):( _Line_Location )) ) );
			float4 temp_cast_1 = (temp_output_21_0).xxxx;
			o.Emission = ( ( ( ( _Shield_Inten * _ShieldLine_Color * tex2D( _T_Shield01, uv_T_Shield01 ) ) - temp_cast_1 ) + ( _Line_Inten * _Line_Color * temp_output_21_0 ) ) * i.vertexColor ).rgb;
			o.Alpha = ( ( i.vertexColor.a * temp_output_17_0 ) * _Opacity );
		}

		ENDCG
		CGPROGRAM
		#pragma surface surf Unlit keepalpha fullforwardshadows 

		ENDCG
		Pass
		{
			Name "ShadowCaster"
			Tags{ "LightMode" = "ShadowCaster" }
			ZWrite On
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 3.0
			#pragma multi_compile_shadowcaster
			#pragma multi_compile UNITY_PASS_SHADOWCASTER
			#pragma skip_variants FOG_LINEAR FOG_EXP FOG_EXP2
			#include "HLSLSupport.cginc"
			#if ( SHADER_API_D3D11 || SHADER_API_GLCORE || SHADER_API_GLES || SHADER_API_GLES3 || SHADER_API_METAL || SHADER_API_VULKAN )
				#define CAN_SKIP_VPOS
			#endif
			#include "UnityCG.cginc"
			#include "Lighting.cginc"
			#include "UnityPBSLighting.cginc"
			sampler3D _DitherMaskLOD;
			struct v2f
			{
				V2F_SHADOW_CASTER;
				float4 customPack1 : TEXCOORD1;
				float3 worldPos : TEXCOORD2;
				half4 color : COLOR0;
				UNITY_VERTEX_INPUT_INSTANCE_ID
				UNITY_VERTEX_OUTPUT_STEREO
			};
			v2f vert( appdata_full v )
			{
				v2f o;
				UNITY_SETUP_INSTANCE_ID( v );
				UNITY_INITIALIZE_OUTPUT( v2f, o );
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO( o );
				UNITY_TRANSFER_INSTANCE_ID( v, o );
				Input customInputData;
				float3 worldPos = mul( unity_ObjectToWorld, v.vertex ).xyz;
				half3 worldNormal = UnityObjectToWorldNormal( v.normal );
				o.customPack1.xyzw = customInputData.uv_texcoord;
				o.customPack1.xyzw = v.texcoord;
				o.worldPos = worldPos;
				TRANSFER_SHADOW_CASTER_NORMALOFFSET( o )
				o.color = v.color;
				return o;
			}
			half4 frag( v2f IN
			#if !defined( CAN_SKIP_VPOS )
			, UNITY_VPOS_TYPE vpos : VPOS
			#endif
			) : SV_Target
			{
				UNITY_SETUP_INSTANCE_ID( IN );
				Input surfIN;
				UNITY_INITIALIZE_OUTPUT( Input, surfIN );
				surfIN.uv_texcoord = IN.customPack1.xyzw;
				float3 worldPos = IN.worldPos;
				half3 worldViewDir = normalize( UnityWorldSpaceViewDir( worldPos ) );
				surfIN.vertexColor = IN.color;
				SurfaceOutput o;
				UNITY_INITIALIZE_OUTPUT( SurfaceOutput, o )
				surf( surfIN, o );
				#if defined( CAN_SKIP_VPOS )
				float2 vpos = IN.pos;
				#endif
				half alphaRef = tex3D( _DitherMaskLOD, float3( vpos.xy * 0.25, o.Alpha * 0.9375 ) ).a;
				clip( alphaRef - 0.01 );
				SHADOW_CASTER_FRAGMENT( IN )
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
	CustomEditor "ASEMaterialInspector"
}
/*ASEBEGIN
Version=18935
423;81;480;566;-717.3044;548.5043;1.639156;False;False
Node;AmplifyShaderEditor.RangedFloatNode;20;-662.2106,296.8012;Inherit;False;Property;_Line_Interval;Line_Interval;5;0;Create;True;0;0;0;False;0;False;0.05;0;0;1;0;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;14;-649.8958,81.59319;Inherit;False;Property;_Line_Location;Line_Location;4;0;Create;True;0;0;0;False;0;False;1;0;0;1;0;1;FLOAT;0
Node;AmplifyShaderEditor.TextureCoordinatesNode;2;-906.249,-197.0246;Inherit;False;0;-1;4;3;2;SAMPLER2D;;False;0;FLOAT2;1,1;False;1;FLOAT2;0,0;False;5;FLOAT4;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SamplerNode;9;-673.9208,-214.9678;Inherit;True;Property;_T_Cloud03;T_Cloud03;2;0;Create;True;0;0;0;False;0;False;-1;28a77437eb427cc449ecf21f62e1ea48;28a77437eb427cc449ecf21f62e1ea48;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.OneMinusNode;11;-654.9802,-332.0675;Inherit;False;1;0;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;13;-647.1672,-4.874887;Inherit;False;Property;_Lerp_Con;Lerp_Con;3;0;Create;True;0;0;0;False;0;False;0.2941177;0;0;1;0;1;FLOAT;0
Node;AmplifyShaderEditor.TFHCRemapNode;19;-329.4568,296.8012;Inherit;False;5;0;FLOAT;0;False;1;FLOAT;0;False;2;FLOAT;1;False;3;FLOAT;0;False;4;FLOAT;1;False;1;FLOAT;0
Node;AmplifyShaderEditor.ToggleSwitchNode;15;-371.5748,159.7044;Inherit;False;Property;_Particle_Switch;Particle_Switch;10;0;Create;True;0;0;0;False;0;False;0;True;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleAddOpNode;18;-128.7752,202.4632;Inherit;False;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.LerpOp;10;-334.6755,-214.9668;Inherit;True;3;0;FLOAT;0;False;1;FLOAT;0;False;2;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;27;67.23009,-703.1488;Inherit;False;Property;_Shield_Inten;Shield_Inten;7;0;Create;True;0;0;0;False;0;False;1;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.ColorNode;28;36.00857,-615.0682;Inherit;False;Property;_ShieldLine_Color;ShieldLine_Color;8;0;Create;True;0;0;0;False;0;False;1,1,1,0;0,0,0,0;True;0;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SamplerNode;1;-52.27647,-437.2361;Inherit;True;Property;_T_Shield01;T_Shield01;1;0;Create;True;0;0;0;False;0;False;-1;dcc499a98375fb8459d82d763e5aed72;dcc499a98375fb8459d82d763e5aed72;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.StepOpNode;17;13.58784,96.11838;Inherit;True;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.StepOpNode;16;-32.72175,-200.6176;Inherit;True;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleSubtractOpNode;21;252.3194,64.74741;Inherit;True;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;23;300.6365,-236.8179;Inherit;False;Property;_Line_Inten;Line_Inten;6;0;Create;True;0;0;0;False;0;False;1;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.ColorNode;24;247.3211,-143.5159;Inherit;False;Property;_Line_Color;Line_Color;9;0;Create;True;0;0;0;False;0;False;0,0.00298214,1,0;0,0.00298214,1,0;True;0;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;26;316.6259,-455.3163;Inherit;False;3;3;0;FLOAT;0;False;1;COLOR;0,0,0,0;False;2;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;22;500.5694,-180.1703;Inherit;True;3;3;0;FLOAT;0;False;1;COLOR;0,0,0,0;False;2;FLOAT;0;False;1;COLOR;0
Node;AmplifyShaderEditor.SimpleSubtractOpNode;25;499.6194,-453.2878;Inherit;True;2;0;COLOR;0,0,0,0;False;1;FLOAT;0;False;1;COLOR;0
Node;AmplifyShaderEditor.VertexColorNode;32;805.3082,-191.1214;Inherit;False;0;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SimpleAddOpNode;29;751.9268,-432.9076;Inherit;True;2;2;0;COLOR;0,0,0,0;False;1;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;31;986.5223,-88.50105;Inherit;False;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;33;850.0757,39.95282;Inherit;False;Property;_Opacity;Opacity;11;0;Create;True;0;0;0;False;0;False;0;0;0;1;0;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;30;1089.986,-298.4495;Inherit;False;2;2;0;COLOR;0,0,0,0;False;1;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;34;1138.568,-81.34476;Inherit;False;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.StandardSurfaceOutputNode;0;1307.485,-328.1534;Float;False;True;-1;2;ASEMaterialInspector;0;0;Unlit;Shield;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;False;Back;2;False;-1;0;False;-1;False;0;False;-1;0;False;-1;False;0;Custom;0.5;True;True;0;True;Custom;;Transparent;All;18;all;True;True;True;True;0;False;-1;False;0;False;-1;255;False;-1;255;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;False;2;15;10;25;False;0.5;True;8;5;False;-1;1;False;-1;0;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;0;0,0,0,0;VertexOffset;True;False;Cylindrical;False;True;Relative;0;;0;-1;-1;-1;0;False;0;0;False;-1;-1;0;False;-1;0;0;0;False;0.1;False;-1;0;False;-1;False;15;0;FLOAT3;0,0,0;False;1;FLOAT3;0,0,0;False;2;FLOAT3;0,0,0;False;3;FLOAT;0;False;4;FLOAT;0;False;6;FLOAT3;0,0,0;False;7;FLOAT3;0,0,0;False;8;FLOAT;0;False;9;FLOAT;0;False;10;FLOAT;0;False;13;FLOAT3;0,0,0;False;11;FLOAT3;0,0,0;False;12;FLOAT3;0,0,0;False;14;FLOAT4;0,0,0,0;False;15;FLOAT3;0,0,0;False;0
WireConnection;9;1;2;0
WireConnection;11;0;2;2
WireConnection;19;0;20;0
WireConnection;15;0;14;0
WireConnection;15;1;2;3
WireConnection;18;0;15;0
WireConnection;18;1;19;0
WireConnection;10;0;11;0
WireConnection;10;1;9;1
WireConnection;10;2;13;0
WireConnection;17;0;10;0
WireConnection;17;1;18;0
WireConnection;16;0;10;0
WireConnection;16;1;15;0
WireConnection;21;0;17;0
WireConnection;21;1;16;0
WireConnection;26;0;27;0
WireConnection;26;1;28;0
WireConnection;26;2;1;0
WireConnection;22;0;23;0
WireConnection;22;1;24;0
WireConnection;22;2;21;0
WireConnection;25;0;26;0
WireConnection;25;1;21;0
WireConnection;29;0;25;0
WireConnection;29;1;22;0
WireConnection;31;0;32;4
WireConnection;31;1;17;0
WireConnection;30;0;29;0
WireConnection;30;1;32;0
WireConnection;34;0;31;0
WireConnection;34;1;33;0
WireConnection;0;2;30;0
WireConnection;0;9;34;0
ASEEND*/
//CHKSM=84047DFA7D56CF1059C7D2E394F9A613E440A293