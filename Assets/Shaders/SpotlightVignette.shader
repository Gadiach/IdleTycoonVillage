Shader "UI/SpotlightVignette"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        _Radius ("Radius", Range(0,1)) = 0.25
        _Softness ("Softness", Range(0,1)) = 0.15
        _Darkness ("Darkness", Range(0,1)) = 0.7
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]

        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM

            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            sampler2D _MainTex;
            float4 _Color;

            float _Radius;
            float _Softness;
            float _Darkness;

            v2f vert(appdata v)
            {
                v2f o;

                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color * _Color;

                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 centeredUV = i.uv - 0.5;

                float aspect = _ScreenParams.x / _ScreenParams.y;

                centeredUV.x *= aspect;

                float distanceFromCenter = length(centeredUV);

                float spotlight = smoothstep(
                    _Radius,
                    _Radius + max(_Softness, 0.0001),
                    distanceFromCenter
                );

                fixed4 color = tex2D(_MainTex, i.uv) * i.color;

                color.rgb = 0;
                color.a *= spotlight * _Darkness;

                return color;
            }

            ENDCG
        }
    }
}