Shader "Skybox/MegaJuego/PlazaPixelArtFog"
{
    Properties
    {
        _MainTex ("Panorama Equirectangular", 2D) = "white" {}
        _Tint ("Tinte", Color) = (0.72, 0.9, 1, 1)
        _Exposure ("Exposicion", Range(0, 2)) = 0.8
        _Rotation ("Rotacion", Range(0, 360)) = 90
        _PixelGrid ("Resolucion de pixeles", Vector) = (128, 64, 0, 0)
        _CloudScale ("Escala horizontal del panorama", Range(1, 3)) = 1
        _CloudHeight ("Escala vertical del panorama", Range(0.35, 1)) = 1
        _VerticalOffset ("Encuadre vertical", Range(-0.15, 0.15)) = -0.05
        _HorizonColor ("Color de niebla en horizonte", Color) = (0.38, 0.36, 0.43, 1)
        _HorizonBlendStart ("Inicio mezcla horizonte", Range(0, 0.4)) = 0.02
        _HorizonBlendEnd ("Fin mezcla horizonte", Range(0.01, 0.5)) = 0.16
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off
        ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.0
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                float4 _Tint;
                float4 _PixelGrid;
                float _Exposure;
                float _Rotation;
                float _CloudScale;
                float _CloudHeight;
                float _VerticalOffset;
                float4 _HorizonColor;
                float _HorizonBlendStart;
                float _HorizonBlendEnd;
            CBUFFER_END

            struct Attributes { float3 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 direction : TEXCOORD0; };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.positionCS.z = output.positionCS.w * UNITY_RAW_FAR_CLIP_VALUE;
                output.direction = input.positionOS;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 direction = normalize(input.direction);
                float2 uv;
                uv.x = (atan2(direction.z, direction.x) * (0.5 / PI) + 0.5 + (_Rotation / 360.0)) * _CloudScale;
                uv.x = frac(uv.x);
                uv.y = asin(clamp(direction.y, -1.0, 1.0)) / PI + 0.5;
                uv.y = saturate(0.5 + (uv.y - 0.5) * _CloudHeight + _VerticalOffset);

                // La cámara ya rasteriza el cielo en una RenderTexture de baja resolución.
                // Una segunda rejilla UV, distinta de esa resolución, causa aliasing y
                // hace que los píxeles del panorama salten al mover la cámara.
                if (_PixelGrid.x > 1.0 && _PixelGrid.y > 1.0)
                {
                    uv = (floor(uv * _PixelGrid.xy) + 0.5) / _PixelGrid.xy;
                }

                half3 sky = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv).rgb;
                float horizonBlend = 1.0 - smoothstep(_HorizonBlendStart, _HorizonBlendEnd, abs(direction.y));
                sky = lerp(sky, _HorizonColor.rgb, horizonBlend);
                return half4(sky * _Tint.rgb * _Exposure, 1.0);
            }
            ENDHLSL
        }
    }
}
