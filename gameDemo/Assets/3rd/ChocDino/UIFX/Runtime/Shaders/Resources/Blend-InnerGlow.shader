Shader "Hidden/ChocDino/UIFX/Blend-InnerGlow"
{
	Properties
	{
		[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
		[PerRendererData] _ResultTex ("Sprite Texture", 2D) = "white" {}
		[PerRendererData] _SourceTex ("Source Texture", 2D) = "white" {}
		[PerRendererData] _GradientTex ("Gradient Texture", 2D) = "white" {}
		[PerRendererData] _ContourTex ("Contour Texture", 2D) = "white" {}

		_StencilComp ("Stencil Comparison", Float) = 8
		_Stencil ("Stencil ID", Float) = 0
		_StencilOp ("Stencil Operation", Float) = 0
		_StencilWriteMask ("Stencil Write Mask", Float) = 255
		_StencilReadMask ("Stencil Read Mask", Float) = 255

		_Color ("Color", Color) = (1, 1, 1, 1)
		_Choke ("Choke", Float) = 0.0
		_Noise ("Noise", Float) = 0.0

		[Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
		_ColorMask			("Color Mask", Float) = 15
	}

	CGINCLUDE

	#pragma multi_compile_local _ UNITY_UI_CLIP_RECT
	#pragma multi_compile_local_fragment _ UNITY_UI_ALPHACLIP
	#pragma multi_compile_local_fragment _ USE_NOISE
	
	#include "BlendUtils.cginc"
	#include "CompUtils.cginc"
	#include "ColorUtils.cginc"
	#include "Common/BlendModes.cginc"

	uniform float4 _Color;
	uniform float _Choke;
	uniform float _Noise;
	uniform sampler2D _GradientTex;
	uniform sampler2D _ContourTex;

	// Linear version of smoothstep
	float linearstep(float edge0, float edge1, float x)
	{
		// Scale, bias, and saturate the value between 0.0 and 1.0
		return clamp((x - edge0) / (edge1 - edge0), 0.0, 1.0);
	}

	float hash13(float3 p3)
	{
		p3 = frac(p3 * .1031);
		p3 += dot(p3, p3.yzx + 19.19);
		return frac((p3.x + p3.y) * p3.z);
	}

	float4 fragInnerGlow(v2f i) : SV_Target
	{
		// Note: This is already pre-multiplied alpha
		float4 source = tex2D(_SourceTex, i.uv);

		float4 color = 0;//source;

		// Note: This is already pre-multiplied alpha
		float mask = 1.0 - tex2D(_ResultTex, i.uv).a;

		// This remap is needed so that mask 0 is the edge.
		mask = linearstep(0.0, 0.5, mask);

		// Remap using the contour
		float contour = tex2D(_ContourTex, mask).r;
		mask = contour;

		// Add noise for dithering
		#if USE_NOISE
		float signedNormalNoise = (hash13(float3(i.uv.xy * 523.126, 1)) - 0.5) * 0.25;
		mask = saturate(mask + (signedNormalNoise * _Noise));
		#endif

		float4 glowColor = _Color;
		glowColor *= tex2D(_GradientTex, 1.0 - mask);

		// Choke
		mask = linearstep(0.0, _Choke, saturate(mask));

		float4 blur = glowColor * mask;
		color = AlphaComp_ATop(blur, source);
		
		// NOTE: when using blend, can remove the * source.a above.
		//color = DoBlend(BLENDMODE_BLEND, source, blur);

		// 2D rect clipping
		#ifdef UNITY_UI_CLIP_RECT
		color = ApplyClipRect(color, i.mask);
		#endif

		// Alpha clipping
		#ifdef UNITY_UI_ALPHACLIP
		clip (color.a - 0.001);
		#endif
		
		color.rgb *= i.color.a;
		color *= i.color;

		return color;
	}

	ENDCG

	SubShader
	{
		Tags
		{
			"Queue"="Transparent"
			"IgnoreProjector"="True"
			"RenderType"="Transparent"
			"PreviewType"="Plane"
			"CanUseSpriteAtlas"="True"
			"OutputsPremultipliedAlpha"="True"
		}

		Stencil
		{
			Ref [_Stencil]
			Comp [_StencilComp]
			Pass [_StencilOp]
			ReadMask [_StencilReadMask]
			WriteMask [_StencilWriteMask]
		}

		Cull Off
		ZWrite Off
		ZTest [unity_GUIZTestMode]
		Blend One OneMinusSrcAlpha // Premultiplied transparency
		ColorMask [_ColorMask]

		Pass
		{
			Name "Blend-InnerGlow"
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment fragInnerGlow
			ENDCG
		}
	}
}
