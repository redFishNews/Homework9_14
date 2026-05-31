Shader "Custom/InvisibilityShader"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Opacity ("Opacity", Range(0,1)) = 0.3
        _SilhouetteColor ("Silhouette Color", Color) = (0.5, 0.8, 1.0, 1.0)
        _FresnelPower ("Fresnel Power", Range(1, 5)) = 3.0
        _FresnelIntensity ("Fresnel Intensity", Range(0, 2)) = 1.5
        _PulseSpeed ("Pulse Speed", Range(0, 10)) = 2.0
        _PulseAmount ("Pulse Amount", Range(0, 1)) = 0.2
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        LOD 100

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float3 worldNormal : TEXCOORD1;
                float3 worldPos : TEXCOORD2;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float _Opacity;
            fixed4 _SilhouetteColor;
            float _FresnelPower;
            float _FresnelIntensity;
            float _PulseSpeed;
            float _PulseAmount;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // 🔹 Пульсация (как дыхание призрака)
                float pulse = sin(_Time.y * _PulseSpeed) * _PulseAmount + 1.0;
                
                // 🔹 Fresnel (свечение по краям силуэта)
                float3 viewDir = normalize(_WorldSpaceCameraPos - i.worldPos);
                float fresnel = dot(viewDir, i.worldNormal);
                fresnel = 1.0 - abs(fresnel);
                fresnel = pow(fresnel, _FresnelPower) * _FresnelIntensity;
                
                // 🔹 Базовый цвет силуэта
                fixed4 col = _SilhouetteColor;
                
                // 🔹 Добавляем свечение по краям
                col.rgb += fresnel * _SilhouetteColor.rgb;
                
                // 🔹 Применяем пульсацию к прозрачности
                col.a = _Opacity * pulse;
                
                return col;
            }
            ENDCG
        }
    }
}