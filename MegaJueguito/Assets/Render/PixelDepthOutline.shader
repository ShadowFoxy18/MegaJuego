Shader "Hidden/MegaJuego/PixelDepthOutline"
{
    Properties
    {
        _EdgeColor ("Color del contorno", Color) = (0,0,0,1)
        _DepthThreshold ("Umbral de profundidad", Range(0.001, 0.1)) = 0.035
        _OutlineStrength ("Intensidad", Range(0, 1)) = 1
        _OutlineThickness ("Grosor en pixeles", Range(0.5, 3)) = 1
        _Contrast ("Contraste", Range(0.8, 1.5)) = 1
        _Saturation ("Saturación", Range(0, 2)) = 1
        _ColorLevels ("Niveles de color por canal", Range(8, 64)) = 64
        [Header(LOD visual por distancia)]
        _PixelLodEnabled ("Activar LOD pixel art", Float) = 0
        _NearDistance ("Fin de distancia cercana", Range(0, 100)) = 8
        _FarDistance ("Inicio de distancia lejana", Range(0, 200)) = 30
        _DistanceBlend ("Transición entre distancias", Range(0.1, 20)) = 3
        _NearPixelSize ("Bloque cercano (texeles)", Range(1, 4)) = 2
        _MidPixelSize ("Bloque medio (texeles)", Range(1, 4)) = 1
        _FarPixelSize ("Bloque lejano (texeles)", Range(1, 4)) = 2
        _MidColorLevels ("Niveles de color medios", Range(8, 64)) = 32
        _FarColorLevels ("Niveles de color lejanos", Range(4, 64)) = 20
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "PixelDepthOutline"
            ZTest Always ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.5
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _EdgeColor;
                float _DepthThreshold;
                float _OutlineStrength;
                float _OutlineThickness;
                float _Contrast;
                float _Saturation;
                float _ColorLevels;
                float _PixelLodEnabled;
                float _NearDistance;
                float _FarDistance;
                float _DistanceBlend;
                float _NearPixelSize;
                float _MidPixelSize;
                float _FarPixelSize;
                float _MidColorLevels;
                float _FarColorLevels;
            CBUFFER_END

            float ReadLinearDepth(float2 uv)
            {
                return LinearEyeDepth(SampleSceneDepth(saturate(uv)), _ZBufferParams);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv = input.texcoord;
                half4 color = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);
                float2 texel = _BlitTexture_TexelSize.xy * _OutlineThickness;

                float center = ReadLinearDepth(uv);
                float colorLevels = _ColorLevels;
                if (_PixelLodEnabled > 0.5)
                {
                    float blendWidth = max(_DistanceBlend, 0.01);
                    float nearToMid = smoothstep(_NearDistance - blendWidth, _NearDistance + blendWidth, center);
                    float midToFar = smoothstep(_FarDistance - blendWidth, _FarDistance + blendWidth, center);
                    float2 textureSize = _BlitTexture_TexelSize.zw;
                    float pixelSize = lerp(_NearPixelSize, _MidPixelSize, nearToMid);
                    pixelSize = lerp(pixelSize, _FarPixelSize, midToFar);
                    // El tamaño no puede ser fraccionario: evita que la cuadrícula
                    // se desplace continuamente al cambiar la profundidad.
                    pixelSize = clamp(floor(pixelSize + 0.5), 1.0, 4.0);

                    // Agrupa texeles y conserva el original si el bloque cruza una silueta.
                    float2 pixelPosition = uv * textureSize;
                    float2 blockPosition = floor(pixelPosition / pixelSize) * pixelSize + pixelSize * 0.5;
                    float2 blockUV = saturate(blockPosition / textureSize);
                    float blockDepth = ReadLinearDepth(blockUV);
                    float depthTolerance = max(0.12, center * 0.015);
                    float sameSurface = 1.0 - smoothstep(depthTolerance, depthTolerance * 2.0, abs(center - blockDepth));
                    half4 blockColor = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, blockUV);
                    color.rgb = lerp(color.rgb, blockColor.rgb, sameSurface);

                    colorLevels = lerp(_ColorLevels, _MidColorLevels, nearToMid);
                    colorLevels = lerp(colorLevels, _FarColorLevels, midToFar);
                    colorLevels = floor(colorLevels + 0.5);
                }

                float north = ReadLinearDepth(uv + float2(0, texel.y));
                float south = ReadLinearDepth(uv - float2(0, texel.y));
                float east = ReadLinearDepth(uv + float2(texel.x, 0));
                float west = ReadLinearDepth(uv - float2(texel.x, 0));

                // Grado moderado y paleta discretizada para reforzar el aspecto de pixel art.
                float luminance = dot(color.rgb, float3(0.2126, 0.7152, 0.0722));
                color.rgb = lerp(luminance.xxx, color.rgb, _Saturation);
                color.rgb = (color.rgb - 0.5) * _Contrast + 0.5;
                float levels = max(colorLevels, 2.0);
                color.rgb = floor(saturate(color.rgb) * levels + 0.5) / levels;

                float relativeDifference = max(
                    max(abs(center - north), abs(center - south)),
                    max(abs(center - east), abs(center - west))) / max(center, 0.01);
                float edge = smoothstep(_DepthThreshold, _DepthThreshold * 2.0, relativeDifference) * _OutlineStrength;

                // Atenúa el contorno con la misma niebla configurada en RenderSettings.
                // Usa la muestra más lejana del borde para que las siluetas del fondo se desvanezcan.
#if defined(FOG_LINEAR) || defined(FOG_EXP) || defined(FOG_EXP2)
                float edgeDepth = max(center, max(max(north, south), max(east, west)));
                float fogFactor = ComputeFogFactorZ0ToFar(max(edgeDepth - _ProjectionParams.y, 0.0));
                edge *= ComputeFogIntensity(fogFactor);
#endif
                color.rgb = lerp(color.rgb, _EdgeColor.rgb, saturate(edge));
                return color;
            }
            ENDHLSL
        }
    }
}


