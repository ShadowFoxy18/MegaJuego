# Integración del pixel art en Plaza

## Referencia 2D

Los sprites de personaje usan hojas de 40 × 80 píxeles, filtro Point y píxeles nítidos sin cuantización posterior de color. La Plaza conserva su salida 16:9 a 640 × 360 para escalarla 3× a 1920 × 1080.

## Fase 0: render base

Se mantiene como referencia reversible: cámara sin TAA ni postprocesado, renderer features apagadas y Render Texture Point a 640 × 360. En la comprobación breve de Unity, la imagen estática se vio estable.

## Fase 1: cuadrícula de píxel fija (base)

- La cámara de Plaza usa `PC_Plaza_Renderer`.
- La feature `Pixel Grid Plaza` aplica `Assets/Render/PixelGrid_Plaza.shader` mediante `Assets/Render/PixelGrid_Plaza.mat`.
- La cuadrícula está fijada en pantalla, usa Point sampling y agrupa bloques de 2 × 2 texeles de cámara. No cambia el tamaño de bloque con la profundidad. La versión actual añade contorno por profundidad alineado con esa cuadrícula.
- En esta fase base, TAA, postprocesado, volumen, SSAO, decals y `RenderObjects` se mantenían apagados para aislar la cuadrícula.
- El bloque 2 es un punto inicial ajustable en el material. A 1920 × 1080, cada bloque ocupa aproximadamente 6 × 6 píxeles de pantalla cuando la textura se escala 3×.

## Fases de integración

| Fase | Añadir | Mantener apagado |
|---|---|---|
| 2 (prueba actual) | TAA activo; postprocesado de cámara activo; `Box Volume` activo; Motion Blur apagado para aislar el desenfoque temporal | — |
| 3 (prueba) | Perfil de `Box Volume` activo | — |
| 4 (integrada) | SSAO, con intensidad 0.15 y radio 0.3 | — |
| 5 (revisada) | — | `RenderObjects` |
| 6 (integrada) | `DecalRendererFeature` | — |

En cada fase comparar el mismo encuadre quieto y un movimiento lateral lento. Si reaparece el parpadeo, la última capa habilitada lo introduce o lo amplifica.

**Configuración actual:** `Pixel Grid Plaza`, SSAO, `DecalRendererFeature` y el objeto `Box Volume` están activos. `RenderObjects` está desactivado porque su máscara solo encuentra los objetos de volumen, que no tienen renderers visuales. La cámara está configurada con SMAA en el Inspector; guardar la escena para persistir ese cambio. Motion Blur está desactivado en el perfil.

El usuario indicó que TAA funcionaba bien, así que se restauró. Para seguir aislando el parpadeo sin quitar los otros efectos del volumen, se desactivó únicamente Motion Blur, que añade mezcla temporal durante el movimiento. La vista estática conserva el grading cálido y el pixel art; falta comprobar movimiento lateral para confirmar si Motion Blur era el causante.

## Efectos que quedan fuera de la cuadrícula fija

El contorno por profundidad se ha integrado en `PixelGrid_Plaza.shader`, en lugar de añadir un segundo pase fullscreen. Así la silueta se detecta en la misma cuadrícula 2 × 2 y los bordes negros quedan alineados con los bloques. El material ofrece los controles de contorno en el Inspector personalizado `PixelGridPlazaShaderGUI`. `PixelDepthOutline.shader` y `PixelDepthOutline_Plaza.mat` quedan como prototipo anterior, fuera del renderer activo.

## Corrección del orden de render y muestreo

La revisión del renderer encontró que `Pixel Grid Plaza` tenía `injectionPoint: 500`. En URP 6, `500` corresponde a `AfterRenderingTransparents`, antes del pase de postprocesado; además, no es uno de los valores del enum propio de `FullScreenPassRendererFeature`. Por tanto, el antialiasing y los efectos del volumen podían volver a suavizar o mover temporalmente los bloques ya cuantizados.

Se cambió el punto a `600` (`AfterRenderingPostProcessing`) para que la cuadrícula se aplique después del antialiasing y del postprocesado. Se conservan el postprocesado de cámara, SMAA y el `Box Volume`; Motion Blur sigue apagado para evitar que mezcle temporalmente la imagen durante el movimiento.

El shader `PixelGrid_Plaza.shader` calcula la celda usando coordenadas enteras del render texture y lee el texel central del bloque con `LOAD_TEXTURE2D_X`. También pide la textura de profundidad a URP y dibuja el contorno en la cara cercana de las discontinuidades. El tamaño de bloque y los parámetros del contorno se editan desde el Inspector del material `PixelGrid_Plaza`.

Comprobación en Unity 6: la Game View de Plaza está renderizando la escena con el efecto visible y la Console mostraba 0 errores antes de integrar la lectura de profundidad. Tras esta integración, falta confirmar la compilación del shader y comparar la cámara quieta con un desplazamiento lateral lento.
