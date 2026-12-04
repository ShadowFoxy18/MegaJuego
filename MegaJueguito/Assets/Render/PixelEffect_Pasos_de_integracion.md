# PixelEffect: pasos de integración

## Objetivo

Conectar el efecto de contorno por profundidad de `PixelEffect.shadergraph` al renderizado del juego, conservando el aspecto pixel art actual. Esta guía describe el trabajo pendiente; todavía no cambia escenas, materiales ni renderers.

## Estado actual del proyecto

- `PixelEffect.shadergraph` contiene un shader Unlit transparente con las propiedades `Pixel` (`_MainTex`), `Depth` (`_DepthTex`) y `EdgeColor` (negro por defecto). El grafo compara muestras cercanas de profundidad, forma una máscara de borde y mezcla el color del borde con la imagen.
- El grafo usa una salida antigua `Unlit Master`. Conviene crear una copia para migrarla a un grafo de pantalla completa de URP y conservar el original como referencia.
- `Render material.mat` no referencia este Shader Graph y no encontré referencias al material ni al grafo desde escenas o prefabs. Los GUID usados como texturas predeterminadas de `Pixel` y `Depth` tampoco corresponden a assets presentes en el proyecto.
- El aspecto pixelado actual se apoya en Render Textures con filtro Point: `PixelDungeon` (512×288) y `Pixel3D` (192×108). Esas texturas ya se usan desde las escenas; mantener sus tamaños durante las primeras pruebas.
- `PC_Renderer` ya tiene SSAO y `PC_RPAsset` solicita profundidad y color opaco. `Mobile_Renderer` no tiene Renderer Features y `Mobile_RPAsset` no solicita esas texturas. El efecto debe configurarse y comprobarse para cada renderer que se vaya a usar.

## Pasos recomendados

### 1. Crear copias de trabajo

- Duplicar `PixelEffect.shadergraph` y nombrar la copia `PixelEffect_Fullscreen.shadergraph`.
- Crear un material nuevo para esa copia, por ejemplo `PixelEffect_Fullscreen.mat`.
- No reutilizar ni sobrescribir `Render material.mat` hasta confirmar qué shader debe llevar; ahora mismo usa un shader distinto.

### 2. Adaptar el grafo a pantalla completa

- Abrir la copia en Unity y comprobar si la conversión desde `Unlit Master` produce errores. Si la conversión no es limpia, crear un grafo nuevo con el tipo **URP > Fullscreen Shader Graph** y trasladar la lógica de muestreo.
- Obtener el color de cámara mediante `URP Sample Buffer` con `BlitSource`. No depender de la textura predeterminada de `_MainTex` del grafo antiguo.
- Leer profundidad con `Scene Depth` y solicitar el pase Depth en el Renderer Feature. Eliminar la textura `_DepthTex` manual, salvo que una prueba demuestre que el proyecto necesita una textura de profundidad separada.
- Mantener las muestras vecinas y el cálculo de diferencias del grafo original para generar la máscara de contorno. Reconectar `EdgeColor` y controlar la fuerza/umbral del borde con propiedades ajustables del material.
- Usar una salida opaca de pantalla completa si el resultado debe reemplazar la imagen entera; usar transparencia solo si se verifica que se compone correctamente con el color de cámara.

### 3. Crear y configurar el material

- Asignar `PixelEffect_Fullscreen.shadergraph` a `PixelEffect_Fullscreen.mat`.
- Confirmar en el Inspector que el shader del material es el grafo nuevo.
- Ajustar `EdgeColor` y el umbral/fuerza del contorno desde el material, sin editar el shader cada vez.

### 4. Añadir el pase a los URP Renderer

- En `PC_Renderer`, añadir **Full Screen Pass Renderer Feature** y asignar `PixelEffect_Fullscreen.mat` como material del pase.
- Empezar con **Injection Point: After Rendering Post Processing** y **Requirements: Color + Depth**. La opción Color proporciona `_BlitTexture`; Depth habilita la lectura de profundidad.
- Conservar la feature SSAO existente y revisar el orden de las features para que el contorno se aplique después del sombreado ambiental.
- Si las builds móviles deben tener el efecto, configurar también `Mobile_Renderer`. Activar color/profundidad puede tener coste de rendimiento; medirlo en dispositivo antes de adoptarlo.
- Aplicar el renderer correcto a las cámaras que dibujan a `PixelDungeon` o `Pixel3D`. Revisar la cámara concreta de cada escena, no solo el renderer por defecto del proyecto.

### 5. Probar sin cambiar la pixelación existente

- Probar primero en Dungeon con `PixelDungeon` (512×288), después Plaza y CombatZone con `Pixel3D` (192×108).
- Comparar una captura antes/después desde la misma posición y resolución. Comprobar contornos en siluetas, paredes, objetos cercanos/lejanos y transparencias.
- Confirmar que no aparecen bordes en toda la pantalla, halos, parpadeo al mover cámara, pérdida de contraste ni cambios en la escala pixel art.
- Confirmar que los Canvas/RawImage siguen mostrando la textura de la cámara y que el efecto no duplica el procesado sobre la interfaz.
- Revisar PC y móvil por separado, así como la consola y el rendimiento.

## Criterio para darlo por terminado

- El material usa el Shader Graph nuevo y la feature está activa en cada renderer objetivo.
- La escena muestra contornos únicamente donde cambia la profundidad, con color e intensidad controlables.
- La pixelación conserva su resolución y filtro Point actuales.
- Dungeon, Plaza y CombatZone funcionan sin errores de shader ni degradación visible de la interfaz.
- El coste del pase se mide en la plataforma objetivo, especialmente en móvil.

## Referencias oficiales de Unity 6

- [Full Screen Pass Renderer Feature (URP)](https://docs.unity3d.com/6000.0/Manual/urp/renderer-features/renderer-feature-full-screen-pass.html): material del pase, punto de inyección y requisitos Color/Depth.
- [Fullscreen Shader Graph para URP](https://docs.unity3d.com/6000.0/Manual/urp/prebuilt-shader-graphs-urp-fullscreen.html): configuración y salida del grafo de pantalla completa.
- [Crear un efecto de postprocesado personalizado](https://docs.unity3d.com/6000.0/Manual/urp/post-processing/post-processing-custom-effect-low-code.html): ejemplo de `URP Sample Buffer` con `BlitSource` y conexión al Renderer Feature.
