# Render pixel art: estado e integración

## Configuración actual de Plaza

- La cámara de Plaza renderiza a `Assets/Render/Pixel3D_Plaza.renderTexture`, con resolución 640 × 360 y filtro Point. El `RawImage` del Canvas muestra esa textura.
- La cámara usa `PC_Plaza_Renderer`, el renderer dedicado de `Assets/Settings/PC_Plaza_Renderer.asset`. El pipeline está en `Assets/Settings/PC_RPAsset.asset`.
- El renderer dedicado ejecuta `Pixel Grid Plaza` después del postprocesado mediante `Assets/Render/PixelGrid_Plaza.mat` y `Assets/Render/PixelGrid_Plaza.shader`. El shader integra la cuadrícula de píxel y el contorno negro por profundidad en el mismo pase.
- La feature de contorno del renderer general `PC_Renderer` está desactivada. Ese renderer se comparte con otras escenas y no debe recibir el efecto de Plaza por accidente.
- Se conserva la configuración propia de Plaza: SMAA en la cámara (pendiente de guardar en la escena) y perfil local de volumen asignado a `Box Volume`.
- Los ajustes actuales del material del contorno y del renderer de Plaza se dejan como están; son parámetros visuales iterables desde el Inspector.
- `Assets/Editor/PlazaDepthOutlineSetup.cs` contiene solo una entrada de menú obsoleta informativa. No crea, borra ni reasigna assets.

## Orden de responsabilidades

1. **Captura de escena:** cámara, culling, profundidad y Render Texture `Pixel3D_Plaza`.
2. **Estética base:** iluminación, fog y skybox de Plaza.
3. **Postprocesado de volumen:** perfil local `Box Volume Profile.asset` (DOF, color, bloom y demás efectos).
4. **Estilo pixel art y contorno:** resolución/filtro de la Render Texture y Full Screen Pass del `PC_Plaza_Renderer`.
5. **Presentación:** `RawImage` y Canvas.

Al diagnosticar parpadeos, probar temporalmente una capa cada vez. TAA, la resolución baja, el contorno basado en profundidad, los bloques por distancia y los cambios de LOD pueden producir artefactos que se confunden entre sí.

## Próximas comprobaciones

1. Comparar cámara quieta y movimiento lateral con el renderer de Plaza y el material dedicados; observar siluetas, edificios lejanos, suelo y personaje.
2. Para aislar el contorno, desactivar `Activar contorno` en el material `PixelGrid_Plaza` y comparar. No ejecutar la herramienta de menú obsoleta.
3. Confirmar SMAA en la cámara y guardar la escena; después revisar el movimiento lateral para detectar el shimmer que el antialiasing espacial no elimina.
4. Mantener el contorno fuera de `PC_Renderer` hasta decidir y validar su uso global.
5. Revisar rendimiento en una build y en las plataformas objetivo antes de adoptar el efecto fuera de Plaza.

## Assets antiguos

`PixelEffect.shadergraph`, `Render material.mat`, las variantes antiguas del skybox y las texturas que no estén referenciadas pueden ser prototipos. No se eliminan automáticamente: comprobar referencias de escenas, materiales, prefabs y renderer antes de borrarlos.

## Referencias oficiales de Unity 6

- [Full Screen Pass Renderer Feature (URP)](https://docs.unity3d.com/6000.0/Manual/urp/renderer-features/renderer-feature-full-screen-pass.html)
- [Fullscreen Shader Graph para URP](https://docs.unity3d.com/6000.0/Manual/urp/prebuilt-shader-graphs-urp-fullscreen.html)
- [Crear un efecto de postprocesado personalizado](https://docs.unity3d.com/6000.0/Manual/urp/post-processing/post-processing-custom-effect-low-code.html)
