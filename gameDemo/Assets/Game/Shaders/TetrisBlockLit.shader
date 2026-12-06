Shader "GameDemo/UI/Tetris Block Lit"
{
    Properties
    {
        [PerRendererData] _MainTex ("Albedo", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        [Normal] _BumpMap ("Normal Map", 2D) = "bump" {}
        _NormalStrength ("Normal Strength", Range(0,2)) = 1
        _Glossiness ("Glossiness", Range(0,1)) = 0.65
        _SpecularStrength ("Specular Strength", Range(0,1)) = 0.4
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="False" }
        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }
        Cull Off Lighting Off ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"
            struct appdata
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
                float2 lighting : TEXCOORD1;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
                float lighting : TEXCOORD1;
                half4 mask : TEXCOORD2;
                UNITY_VERTEX_OUTPUT_STEREO
            };
            sampler2D _MainTex, _BumpMap;
            fixed4 _Color, _TextureSampleAdd;
            float4 _ClipRect;
            float _UIMaskSoftnessX, _UIMaskSoftnessY;
            half _NormalStrength, _Glossiness, _SpecularStrength;
            // Canvas-space direction toward the light, +Z toward the viewer.
            float4 _TetrisUILightDirection;
            float4 _TetrisUILightColor;
            float _TetrisUIAmbient;
            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv; o.color = v.color * _Color; o.lighting = v.lighting.x;
                float2 pixelSize = o.vertex.w;
                pixelSize /= abs(mul((float2x2)UNITY_MATRIX_P, _ScreenParams.xy));
                float4 clipRect = clamp(_ClipRect, -2e10, 2e10);
                o.mask = half4(v.vertex.xy * 2 - clipRect.xy - clipRect.zw,
                    .25 / (.25 * half2(_UIMaskSoftnessX,_UIMaskSoftnessY) + abs(pixelSize.xy)));
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 c = (tex2D(_MainTex,i.uv) + _TextureSampleAdd) * i.color;
                half3 n = UnpackNormal(tex2D(_BumpMap,i.uv));
                n = normalize(half3(n.xy * _NormalStrength,n.z));
                half active = step(.5,_TetrisUILightColor.a);
                half3 l = normalize(lerp(half3(.35,.45,.82),_TetrisUILightDirection.xyz,active));
                half3 lightColor = lerp(half3(1,1,1),_TetrisUILightColor.rgb,active);
                half ambient = lerp(.4,_TetrisUIAmbient,active);
                half diffuse = saturate(dot(n,l));
                half3 h = normalize(l + half3(0,0,1.001));
                half specular = pow(saturate(dot(n,h)),lerp(8,128,_Glossiness)) * _SpecularStrength * diffuse;
                half3 lit = c.rgb * (ambient + lightColor * diffuse * .8) + lightColor * specular;
                c.rgb = lerp(c.rgb,lit,saturate(i.lighting));
                #ifdef UNITY_UI_CLIP_RECT
                half2 m = saturate((_ClipRect.zw-_ClipRect.xy-abs(i.mask.xy))*i.mask.zw);
                c.a *= m.x*m.y;
                #endif
                #ifdef UNITY_UI_ALPHACLIP
                clip(c.a-.001);
                #endif
                return c;
            }
            ENDCG
        }
    }
    Fallback "UI/Default"
}
