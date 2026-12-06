Shader "Hidden/ChocDino/UIFX/Blend-Wipe-Tiles"
{
	Properties
	{
		[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
		[PerRendererData] _ResultTex ("Sprite Texture", 2D) = "white" {}
		[PerRendererData] _SourceTex ("Source Texture", 2D) = "white" {}

		_StencilComp ("Stencil Comparison", Float) = 8
		_Stencil ("Stencil ID", Float) = 0
		_StencilOp ("Stencil Operation", Float) = 0
		_StencilWriteMask ("Stencil Write Mask", Float) = 255
		_StencilReadMask ("Stencil Read Mask", Float) = 255

		[Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
		_ColorMask ("Color Mask", Float) = 15

		_Wipe("Wipe", Float) = 0.0
		_Softness("Softness", Float) = 0.0
		_InvertDirection("Invert Direction", Float) = 0.0
		_Size("Size", Float) = 8.0
		_CascadeFactor("Cascade Factor", Vector) = (0, 0, 0, 0)
	}

	CGINCLUDE

	#pragma multi_compile_local _ UNITY_UI_CLIP_RECT
	#pragma multi_compile_local_fragment _ UNITY_UI_ALPHACLIP
	#pragma multi_compile_local_fragment SHAPE_SQUARE SHAPE_DIAMOND SHAPE_CIRCLE

	#include "BlendUtils.cginc"
	#include "Common/Wipe.cginc"

	uniform float _Size;
	uniform float2 _CascadeFactor;

	float2 Tiled(float2 uv, float size)
	{
		uv %= size;
		size *= 0.5;
		uv -= size;
		uv = abs(uv);

		#if SHAPE_DIAMOND

		// diamonds
		float mask = abs(uv.x) + abs(uv.y);
		float maskRange = size * 2.0;

		#elif SHAPE_CIRCLE

		// circles
		float mask = length(uv.xy);
		float maskRange = size * 1.4142135; // sqrt(2)

		#else

		// squares
		float mask = max(uv.x, uv.y);
		float maskRange = size;

		#endif

		return float2(mask, maskRange);
	}

	float4 fragWipe(v2f i) : SV_Target
	{
		float mask = 0.5;
		float maskRange = 1.0;
		float2 axisLength = 1.0;

		float xyAspectRatio = _ResultTex_TexelSize.z / _ResultTex_TexelSize.w;
		if (xyAspectRatio > 1.0)
		{
			axisLength.x = xyAspectRatio;
		}
		else
		{
			axisLength.y = 1.0 / xyAspectRatio;
		}


		float2 uv = i.uv;
		uv *= axisLength;

		axisLength = _ResultTex_TexelSize.zw;
		uv = i.uv * axisLength;

		{
			float2 masked = Tiled(uv, _Size);
			mask = masked.x;
			maskRange = masked.y;


			// Cascade
			float maxSegsX = floor(axisLength.x / _Size);
			float maxSegsY = floor(axisLength.y / _Size);
			float segsX = floor(uv.x / _Size);
			float segsY = floor(uv.y / _Size);

			float maxCascadeDistance = 0;
			maxCascadeDistance += maxSegsX * abs(_CascadeFactor.x);
			maxCascadeDistance += maxSegsY * abs(_CascadeFactor.y);

			float segment = 0;
			segment += lerp( maxSegsX - segsX, segsX, max(0,sign(_CascadeFactor.x)) ) * abs(_CascadeFactor.x);
			segment += lerp( maxSegsY - segsY, segsY, max(0,sign(_CascadeFactor.y)) ) * abs(_CascadeFactor.y);

			mask += segment;
			maskRange += maxCascadeDistance;
		}

		#ifdef UNITY_UI_CLIP_RECT
		return FinishWipe(mask, maskRange, tex2D(_SourceTex, i.uv.xy), i.color, i.mask);
		#else
		return FinishWipe(mask, maskRange, tex2D(_SourceTex, i.uv.xy), i.color, 0.0);
		#endif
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
			Name "Blend-Wipe-Tiles"
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment fragWipe
			ENDCG
		}
	}
}