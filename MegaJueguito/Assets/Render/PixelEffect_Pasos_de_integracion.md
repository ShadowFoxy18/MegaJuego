# PixelEffect: integración y pasos pendientes

## Objetivo

Añadir un contorno por diferencias de profundidad al render 3D del juego, conservando el aspecto pixel art. La prueba se ha integrado primero en Plaza.

## Estado de la prueba en Plaza (5 de diciembre de 2026)

- Se añadió `PixelDepthOutline.shader`, un shader HLSL de pantalla completa para URP 17. Toma el color de cámara (`_BlitTexture`), consulta la textura de profundidad de escena y dibuja un contorno configurable.
- Se creó `PixelDepthOutline.mat`, que permite ajustar el color, el umbral de profundidad, la intensidad y el grosor.
- Se agregó **Full Screen Pass Renderer Feature** a `PC_Renderer`, después del postprocesado, con requisitos de color y profundidad. La feature SSAO existente se conserva.
- Plaza usa la cámara que renderiza a `Pixel3D_Plaza` (256×144, filtro Point), una textura propia para que los ajustes visuales de esta escena no alteren otras cámaras. El contorno se aplica al render de esa cámara antes de mostrarse en pantalla.
- Valores iniciales probados: color negro, umbral `0.035`, intensidad `0.7`, grosor `1` píxel. El umbral inicial de `0.012` marcaba demasiados píxeles en el suelo y creaba manchas oscuras; `0.035` da un resultado más contenido.
- La prueba se vio en Unity Play Mode en Windows. No se midió todavía el rendimiento en builds ni dispositivos móviles.
- `PC_Renderer` es compartido: el efecto también se aplicará a las cámaras de otras escenas que lo usen. `Mobile_Renderer` no se modificó.
- `PixelEffect.shadergraph` y `Render material.mat` permanecen como estaban. El nuevo pase usa el shader HLSL, no el Shader Graph antiguo.

## Próximos pasos

1. Revisar Plaza desde varias posiciones y distancias, prestando atención a siluetas, suelo, transparencias, objetos cercanos/lejanos y movimiento de cámara.
2. Decidir si el contorno debe usarse en todas las escenas de PC. Si debe ser exclusivo de Plaza, crear y asignar un renderer dedicado; la cámara deberá seleccionar correctamente esa entrada del `PC_RPAsset`.
3. Si se quiere aplicar el efecto en Dungeon o CombatZone, revisar primero qué renderer usa cada cámara y comparar sus respectivas Render Textures (`PixelDungeon`, 512×288, y `Pixel3D`, 192×108).
4. Si el efecto se quiere en móvil, configurar `Mobile_Renderer`, solicitar profundidad allí y medir el coste en un dispositivo real antes de adoptarlo.
5. Revisar el aviso de compatibilidad con SRP Batcher del shader en el siguiente pase técnico; no impidió que la prueba se renderizara.

## Criterio para darlo por terminado

- El efecto dibuja contornos en discontinuidades de profundidad sin oscurecer superficies planas.
- Se conserva la resolución y el filtro Point de las Render Textures.
- Se valida en todas las escenas y plataformas objetivo, incluida la interfaz que se compone sobre la imagen de cámara.
- El coste se mide en las plataformas donde se vaya a usar.

## Referencias oficiales de Unity 6

- [Full Screen Pass Renderer Feature (URP)](https://docs.unity3d.com/6000.0/Manual/urp/renderer-features/renderer-feature-full-screen-pass.html)
- [Fullscreen Shader Graph para URP](https://docs.unity3d.com/6000.0/Manual/urp/prebuilt-shader-graphs-urp-fullscreen.html)
- [Crear un efecto de postprocesado personalizado](https://docs.unity3d.com/6000.0/Manual/urp/post-processing/post-processing-custom-effect-low-code.html)
