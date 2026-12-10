Shader "Hidden/MegaJuego/PixelGridPlaza"
{
    Properties
    {
        _PixelBlockSize ("Tamaño del píxel (texeles de cámara)", Range(1, 4)) = 2
        [Header(Contorno negro)]
        [Toggle] _OutlineEnabled ("Activar contorno", Float) = 1
        _OutlineColor ("Color del contorno", Color) = (0, 0, 0, 1)
        _OutlineThreshold ("Umbral de profundidad", Range(0.005, 0.25)) = 0.065
        _OutlineStrength ("Intensidad", Range(0, 1)) = 0.8
        _OutlineThickness ("Grosor (bloques de píxel)", Range(1, 3)) = 1
        _OutlineFadeStart ("Inicio de desvanecimiento (m)", Range(0, 100)) = 20
        _OutlineFadeEnd ("Fin de desvanecimiento (m)", Range(1, 120)) = 40
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "PixelGridPlaza"
            ZTest Always ZWrite Off Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.5

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _PixelBlockSize;
                float _OutlineEnabled;
                float4 _OutlineColor;
                float _OutlineThreshold;
                float _OutlineStrength;
                float _OutlineThickness;
                float _OutlineFadeStart;
                float _OutlineFadeEnd;
            CBUFFER_END

            float ReadLinearDepthAtPixel(int2 pixel, int2 textureSize)
            {
                pixel = clamp(pixel, int2(0, 0), textureSize - int2(1, 1));
                float2 uv = (float2(pixel) + 0.5) / float2(textureSize);
                return LinearEyeDepth(SampleSceneDepth(uv), _ZBufferParams);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                int blockSize = max((int)floor(_PixelBlockSize + 0.5), 1);
                int2 textureSize = max((int2)_BlitTexture_TexelSize.zw, int2(1, 1));

                // Derive the cell from the source texel, not a filtered UV.
                // Integer loads keep the grid anchored to the final camera image.
                int2 sourcePixel = clamp((int2)floor(input.texcoord * textureSize),
                                         int2(0, 0), textureSize - int2(1, 1));
                int2 blockOrigin = (sourcePixel / blockSize) * blockSize;

                // Take the center texel of each block, including even-sized blocks.
                int2 samplePixel = min(blockOrigin + blockSize / 2, textureSize - int2(1, 1));
                half4 color = LOAD_TEXTURE2D_X(_BlitTexture, samplePixel);

                if (_OutlineEnabled > 0.5 && _OutlineStrength > 0.001)
                {
                    float centerDepth = ReadLinearDepthAtPixel(samplePixel, textureSize);
                    int outlineStride = blockSize * max((int)floor(_OutlineThickness + 0.5), 1);

                    // Draw only on the nearer side of a depth break. Testing at the
                    // pixel-grid stride keeps the silhouette aligned with the blocks.
                    float fartherNeighbor = max(
                        max(ReadLinearDepthAtPixel(samplePixel + int2(0, outlineStride), textureSize),
                            ReadLinearDepthAtPixel(samplePixel - int2(0, outlineStride), textureSize)),
                        max(ReadLinearDepthAtPixel(samplePixel + int2(outlineStride, 0), textureSize),
                            ReadLinearDepthAtPixel(samplePixel - int2(outlineStride, 0), textureSize)));
                    float relativeDepthBreak = max(fartherNeighbor - centerDepth, 0.0) / max(centerDepth, 0.01);
                    float edge = smoothstep(_OutlineThreshold, _OutlineThreshold * 1.5, relativeDepthBreak);
                    float fadeEnd = max(_OutlineFadeEnd, _OutlineFadeStart + 0.01);
                    edge *= 1.0 - smoothstep(_OutlineFadeStart, fadeEnd, centerDepth);
                    color.rgb = lerp(color.rgb, _OutlineColor.rgb, saturate(edge * _OutlineStrength * _OutlineColor.a));
                }

                return color;
            }
            ENDHLSL
        }
    }

    CustomEditor "MegaJuego.Editor.PixelGridPlazaShaderGUI"
}
