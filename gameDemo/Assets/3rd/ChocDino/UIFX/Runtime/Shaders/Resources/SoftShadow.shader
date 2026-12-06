Shader "Hidden/ChocDino/UIFX/SoftShadow"
{
	Properties
	{
		[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
	}

	CGINCLUDE

	#include "UnityCG.cginc"
	#include "CompUtils.cginc"
	#include "ColorUtils.cginc"

	struct appdata
	{
		float4 vertex : POSITION;
		float2 uv : TEXCOORD0;
	};

	struct v2f
	{
		float4 vertex : SV_POSITION;
		float2 uv : TEXCOORD0;
		float4 colorFront : TEXCOORD1;
		float4 colorBack : TEXCOORD2;
	};

	sampler2D _DistanceTex;
	sampler2D _MainTex;
	float4 _MainTex_TexelSize;
	int _Length;
	float _Power;
	float _Spread;
	float2 _Angle;
	float4 _ColorFront;
	float4 _ColorBack;

	v2f vert (appdata v)
	{
		v2f o;
		o.vertex = UnityObjectToClipPos(v.vertex);
		o.uv = v.uv;
		#ifdef UNITY_COLORSPACE_GAMMA
		o.colorFront = ToPremultiplied(_ColorFront);
		o.colorBack = ToPremultiplied(_ColorBack);
		#else
		o.colorFront = StraightGammaToPremultipliedLinear(_ColorFront);
		o.colorBack = StraightGammaToPremultipliedLinear(_ColorBack);
		#endif
		return o;
	}

	// Maximum steps to march. 16-32 is usually plenty for 2D screens.
#define MAX_STEPS 64
// If we get closer than this to an object, we are safely "inside" the shadow.
#define MIN_DIST 0.1
// Maximum distance to march before giving up (light reach)
#define MAX_DIST 1200.1225

	uniform float2 u_lightDir = float2(1.0, 0.0);
	uniform float u_lightRadius = 0.5;

	float calculateSoftShadow(float2 rayOrigin)
	{
		float2 rayDir = normalize(u_lightDir);

		float aspect = _MainTex_TexelSize.z / _MainTex_TexelSize.w;
		float minPixelDist = min(_MainTex_TexelSize.x, _MainTex_TexelSize.y);

		float traveledDist = 0.0;
		float shadowFactor = 1.0; // 1.0 = fully lit, 0.0 = fully shadowed


		for (int i = 0; i < MAX_STEPS; i++) {
			// Current position of the ray front
			float2 currentPos = rayOrigin + rayDir * traveledDist * _MainTex_TexelSize.xy;

			// Break early if the ray travels outside the screen/texture bounds
			if (currentPos.x < 0.0 || 
				currentPos.x > 1.0 || 
				currentPos.y < 0.0 || 
				currentPos.y > 1.0)
			{
				break;
			}

			// Sample the distance to the nearest object boundary
			float sceneDist = tex2Dlod(_DistanceTex, float4(currentPos, 0.0, 0.0)).x;
			//sceneDist = max(0.0, sceneDist - 1.0);

			// 1. Hit Detection: If we go inside an object, it's a hard shadow
			if (sceneDist <= MIN_DIST) {
				//return ;
				//break;
			}

			// 2. Soft Shadow Penumbra Math:
			// Evaluate how close this step is to an object relative to the distance traveled.
			// u_lightRadius scales how quickly the shadow spreads out.

			float dividor = traveledDist * u_lightRadius;
			float penumbraCone = max(0.0, dividor - sceneDist);

			// Accumulate the darkest occlusion found along the ray path
			float currentShadow = 1.0;
			if (dividor != 0.0)
			{
				currentShadow = 1.0 - (penumbraCone / dividor);
			}

			//float distanceFade = smoothstep(MAX_DIST * 0, MAX_DIST, traveledDist);
			float distanceFade = saturate(traveledDist / _Length);
			currentShadow = lerp(currentShadow, 1.0, distanceFade);

			shadowFactor = min(shadowFactor, currentShadow);

			// Move the ray forward safely by the distance given by the SDF
			//sceneDist = max(minPixelDist, sceneDist);
			traveledDist += sceneDist * 0.25;// *  * 0.1 * float2(aspect, 1.0);// * _MainTex_TexelSize.xy;

			// 3. Escape Condition: Past maximum designated shadow length
			if (traveledDist >= _Length) 
			{
				//return i/8;
				//return 0.5;
				break;
			}
		}

		// Smooth and clamp the final shadow factor
		return saturate(shadowFactor);
	}

	float4 GetSoftShadow(v2f i)
	{
		u_lightDir = _Angle;
		u_lightRadius = _Spread;

		float shadow = calculateSoftShadow(i.uv);

		//return max(0, tex2Dlod(_DistanceTex, float4(i.uv, 0.0, 0.0)).x - 2.0)/100;

		// Optional: Enhance the contrast of the penumbra falloff for a nicer look
		//shadow = smoothstep(0.0, 1.0, shadow);
		shadow = pow(shadow, _Power);
		

		// Mix shadow color with ambient/background light
		float4 shadowColor = float4(0.0, 0.0, 0.0, 1.0); // 60% opacity shadow
		float4 shadowColor2 = float4(1.0, 1.0, 1.0, 1.0); // 100% opacity shadow
		//return lerp(_ColorFront, _ColorBack, shadow);
		return i.colorFront * (1.0 - shadow);
	}

	float4 frag(v2f i) : SV_Target
	{
		return GetSoftShadow(i);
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

		Cull Off
		ZWrite Off
		ZTest Always

		Pass
		{
			Name "SoftShadow"
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			ENDCG
		}
	}
}