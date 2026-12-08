# Informe de estilo pixel art 3D — Aetherion

**Fecha:** 6 de diciembre de 2026  
**Alcance:** revisión de la escena Plaza/Aetherion y de sus recursos de cámara, render, cielo, niebla, iluminación y postprocesado. Se consultaron documentación de Unity 6 y testimonios técnicos de desarrolladores. Se aplicó la resolución 320×180, se corrigió la jerarquía física del jugador y se asignó una variante pixelada del cielo. **No se ejecutó Play Mode ni una build; los cambios visuales requieren validación en Unity.**

## Resumen ejecutivo

Aetherion ya tiene una base coherente para un juego 3D pixelado: la cámara principal renderiza a una textura de baja resolución de **320×180**, la amplía con filtro Point, y encima hay un contorno de pantalla que cuantiza el color. El cielo propio, la niebla gris lavanda, la luz cálida y las sombras moradas suaves dan una dirección visual reconocible.

La principal oportunidad ahora no es acumular efectos. Conviene ordenar y comprobar los que ya existen. La comprobación más reciente confirma que el Depth of Field guardado coincide con la captura del Inspector. El Bloom aparece serializado como **75,5**, aunque la documentación de Unity 6 describe su intensidad en un rango de **0 a 1**. Además, el perfil guarda un contraste de **55**, hay desenfoque de profundidad y Motion Blur activos, y el shader de contorno añade su propio contraste, saturación y reducción de colores. Esa combinación puede explicar una imagen más borrosa, intensa o fluctuante de lo que se busca.

La recomendación central es fijar primero cuál perfil está realmente activo, establecer una imagen base nítida y comparar los efectos de uno en uno. Después conviene abordar el escalado de la textura, el movimiento de cámara y la mezcla entre niebla y horizonte. Esos cambios se proponen para una fase futura; no se aplican ahora.

## 1. Estado encontrado en el proyecto

| Apartado | Configuración encontrada | Lectura |
|---|---|---|
| Motor | Unity **6000.0.68f1**; paquetes URP y Shader Graph **17.0.4** | Referencias de Unity 6 son las más pertinentes. |
| Cámara de mundo | Main Camera renderiza a **Pixel3D_Plaza**, de **320 × 180**, relación 16:9, sin MSAA ni mipmaps y con filtro **Point**. | Es la fuente principal del tamaño de píxel. 320×180 escala de forma entera a 1280×720 (4×) y 1920×1080 (6×). El filtro Point conserva los bloques al ampliar la imagen; Unity lo describe como nítido/bloqueado, frente a la suavidad de Bilinear. |
| Movimiento del jugador | `Movimiento3D` apunta a `Player3D`. El input se lee en `Update` y el movimiento se aplica en `FixedUpdate`. La cámara está bajo `Player3D`; la cápsula sigue en `Logic/Collider & rig`. | En la jerarquía del jugador se colocó un Rigidbody en `Player3D`, con gravedad desactivada, interpolación y rotación X/Z congelada. La cápsula queda en el hijo como collider compuesto, para que el movimiento con `MovePosition/MoveRotation` pase por física y la cámara herede la pose interpolada. |
| Presentación en pantalla | Una RawImage anclada a los cuatro bordes ocupa todo un Canvas Screen Space Overlay. El CanvasScaler usa Scale With Screen Size, referencia 800 × 600 y Match Width; Display Output Camera no aplica postprocesado. | La UI y la RawImage llenan la pantalla. Como las pantallas objetivo serán 16:9, coinciden con la relación de la RenderTexture; no hace falta añadir bandas ni Aspect Ratio Fitter. |
| Render Pipeline | PC_RPAsset usa PC_Renderer. El Render Scale está en 1 y MSAA en 1. Está solicitada la textura de profundidad. | La resolución baja viene de la RenderTexture, no de bajar la resolución general de URP. |
| Contorno/pixelización | Pixel Depth Outline está activo después del postprocesado, con color y profundidad. Material: umbral 0,035; intensidad 0,7; grosor 1 píxel; contraste 1,08; saturación 1,1; 48 niveles de color por canal. | Da silueta nítida y un acabado de color más escalonado. El ajuste a 48 niveles por canal no equivale a una paleta artística limitada; aún permite muchos colores. |
| SSAO | Activo en PC_Renderer, intensidad 0,4 y radio 0,3. | Puede oscurecer juntas y contactos. Hay que juzgarlo aparte de las sombras de la luz. |
| Cielo | Shader propio PlazaPixelArtSky; la escena usa el material `PlazaPixelSky_Pixelated` y la copia `sky_86_2k_PixelArt_1024.png` (1024×512), con filtro Point y sin mipmaps. Conserva exposición 1,16, rotación 135°, escala de nubes 1 y desplazamiento vertical -0,004. | La copia de menor resolución hace más visibles los bloques del cielo sin bajar la resolución general de la escena. El material original y el panorama de 2K se conservan; `_PixelGrid` permanece apagado para evitar la rejilla UV adicional que puede hacer saltar píxeles al mover la cámara. |
| Niebla | RenderSettings tiene niebla Linear de 35 a 180 unidades, color RGB 0,38 / 0,36 / 0,43. | La atmósfera lavanda acompaña las sombras. El shader del cielo no calcula la niebla de escena, así que no debe esperarse que esa niebla funda automáticamente el panorama con el borde del escenario. |
| Luz y sombras | Luz direccional cálida, intensidad 1,45; fuerza de sombra 0,261. Ambiente: cielo 0,5/0,48/0,56, ecuador 0,44/0,42/0,5 y suelo 0,26/0,24/0,31. El color de sombra sustractiva también es morado. | La dirección coincide con lo pedido: ambiente claro, sombra suave y matiz violeta sutil. SSAO y el contraste pueden volver a oscurecer partes pequeñas. |
| Box Volume | Local, en la capa Pixel, peso 1, prioridad 0 y distancia de mezcla 5,44. El collider escalado cubre una zona muy grande. Main Camera procesa la capa Pixel con postprocesado habilitado. | El volumen está filtrado por capa y encaja con la cámara de mundo. El tamaño y la mezcla merecen comprobarse en los límites de la plaza. |

### Perfil de postprocesado guardado

El archivo Box Volume Profile serializado en disco tiene estos valores activos:

- **Depth of Field:** coincide con la captura: Bokeh, distancia de enfoque 1,07, focal 50, apertura 6,3, seis hojas, curvatura 0,391 y rotación 21°. El perfil también conserva los parámetros Gaussian (inicio 30, final 75 y radio máximo 0,5), que corresponden al otro modo.
- **Color Adjustments:** contraste **55**, saturación 10 y filtro cálido RGB 1 / 0,899 / 0,882.
- **Motion Blur:** intensidad 0,08 y Clamp 0,05.
- **Bloom:** intensidad **75,5**, umbral 1,12, dispersión 0,414 y tinte naranja.
- **Vignette:** intensidad 0,12 con color violeta oscuro.

**Comprobación de la captura:** sí, ahora coincide con el asset guardado. La cámara principal procesa la capa Pixel y el Box Volume de la Plaza, situado en esa capa, referencia este mismo perfil. El Inspector muestra Bokeh y el asset guarda el mismo modo y los mismos valores: enfoque 1,07; focal 50; apertura 6,3; 6 hojas; curvatura 0,391; rotación 21°.

También destaca Bloom: Unity 6 documenta su intensidad de 0 a 1; **75,5** está fuera de ese rango documentado. No conviene asumir cómo se ve en ejecución hasta revisar el valor del Inspector y guardar/reabrir el perfil.

## 2. Qué está funcionando bien

1. **La cadena de render está clara.** La cámara 3D produce una imagen pequeña y una RawImage la presenta en pantalla. El mismo principio se usó en juegos como *A Short Hike*: su creador explica que eligió sombreado plano y cohesivo, quitó el antialiasing y añadió contornos suaves para conservar lectura con pocos píxeles. Es una referencia útil para Aetherion porque comparte el objetivo de hacer que los píxeles formen parte del estilo, no esconderlos.
2. **El filtro Point y el contorno de un píxel** apoyan un aspecto deliberadamente retro y hacen que edificios y personajes tengan siluetas legibles.
3. **La atmósfera tiene identidad.** Cielo de nubes, luz cálida, entorno más claro y sombras violetas cuentan una misma intención visual.
4. **El volumen local está separado por capa.** Esto permite ajustar el aspecto de la plaza sin depender de un volumen global compartido con todas las cámaras.
5. **La niebla ya afecta a la intensidad de los contornos lejanos.** PixelDepthOutline usa la profundidad para atenuar sus líneas según la niebla; eso ayuda a que el delineado no compita tanto con el fondo. No sustituye a la niebla de geometría ni integra el shader de cielo.

## 3. Qué añadir en una fase futura

### A. Una guía visual corta para todo el equipo

Registrar una referencia única para:

- resolución base y tamaño de píxel esperado;
- paleta por material/bioma y colores reservados para luces, sombras y elementos interactivos;
- densidad de detalle de modelos y texturas;
- grosor máximo del contorno en píxeles;
- cómo se dibujan las sombras moradas, luces cálidas, niebla y efectos elementales;
- ajustes de importación de texturas: Point o filtrado suave según su función, mipmaps, compresión y resolución.

Esto evitaría que un modelo nuevo tenga una densidad de detalle o una iluminación que no encaje con el resto. La recomendación del creador de *A Short Hike* también subraya que su estilo dependía de sombreado cohesivo y lectura, no solo de renderizar a poca resolución.

### B. Resolución y escalado de píxel

La opción seleccionada es **320 × 180**, en relación 16:9. Escala exactamente 4× a 1280 × 720 y 6× a 1920 × 1080, así que Point puede mantener bloques uniformes en esas salidas habituales. Si más adelante se necesita decidir cuánto detalle conservar, se puede comparar con 256 × 144 y 384 × 216 usando capturas iguales; no es necesario cambiar ahora el Canvas.

Como todas las pantallas objetivo serán 16:9, se mantiene la RawImage llenando el Canvas sin bandas ni Aspect Ratio Fitter.

### C. Estabilidad de cámara para evitar parpadeos

Se encontró una causa de judder independiente del pixel crawl: `Player3D` se movía directamente en `FixedUpdate` sin Rigidbody en la raíz, mientras la cámara era hija suya y el Rigidbody dinámico estaba en `Logic/Collider & rig`. Eso separaba el transform visual del cuerpo físico y daba a la cámara actualizaciones discretas.

**Cambio aplicado en Plaza:** el Rigidbody único ahora está en `Player3D`; la cápsula permanece en el hijo `Collider & rig` como collider compuesto. El Rigidbody conserva gravedad desactivada, activa interpolación y congela la rotación X/Z. El script ya detectaba el Rigidbody del objetivo y usaba `MovePosition/MoveRotation`, por lo que no hubo que modificar el script. Unity recomienda interpolación para suavizar el movimiento renderizado entre pasos de física, especialmente en personajes seguidos por cámara, y un único Rigidbody en la raíz para colliders compuestos.

Para recuperar el bloque del cielo sin degradar toda la escena, se creó y asignó una copia 1024×512 del panorama con el filtro Point. Se mantuvo `_PixelGrid` desactivado: la rejilla UV adicional del shader puede provocar saltos al rotar. El original de 2K queda intacto para volver atrás o ajustar la intensidad.

La interpolación debería suavizar el salto temporal del personaje y la cámara, y la copia reduce el detalle fino del cielo; ninguno de los dos cambios elimina por sí solo el **pixel crawl** del render 3D de baja resolución. Hay que comparar en Play Mode cuatro casos desde la misma posición: cámara quieta, caminar sin girar, girar sin caminar y caminar mientras gira. Si el parpadeo queda solo en el giro, se puede estudiar estabilización de cámara/texels o compensación del desplazamiento de la imagen; es una técnica más compleja y debe probarse con la cámara perspectiva existente.

La Pixel Perfect Camera de Unity está documentada para pixel art 2D/sprites. Conviene aprovechar sus ideas de escalado y estabilidad, pero no añadirla directamente a esta cámara 3D sin probar compatibilidad con la cadena de RenderTexture.

### D. Mezcla de niebla con horizonte y límites

- Asegurar que los materiales de edificios, suelo y terreno lejano participan correctamente en la niebla.
- Hacer un desvanecido del horizonte en el shader del cielo o en una capa/gradiente compatible con su paleta.
- Diseñar el borde geométrico del poblado para que termine detrás de esa transición, sin dejar una línea oscura o un corte duro.
- Mantener separados el control de niebla del mundo y la apariencia del panorama para poder ajustar el horizonte sin lavar al personaje.

El shader de cielo actual toma muestras del panorama y no aplica RenderSettings fog. La atenuación de contorno ya considera la niebla, pero no difumina el cielo ni todo el fondo por sí sola.

### E. Opciones de acabado, para probar después de estabilizar lo básico

- **Paleta LUT o rampa de color:** cuantizar a un conjunto de colores elegido por arte, en vez de solo redondear cada canal a 48 niveles. Probarlo antes de combinarlo con el contraste del perfil y del outline.
- **Dithering ordenado muy sutil:** solo si se ven bandas en cielos o niebla; evitar ruido aleatorio que parpadee en movimiento.
- **Sombreado toon o por bandas:** mantener pocas transiciones de luz en modelos y edificios.
- **Contornos selectivos:** reservar líneas para siluetas y objetos importantes; evitar marcar cada cambio pequeño del suelo.
- **Partículas y VFX pixelados:** revisar que fuego, agua, curación y viento tengan formas legibles a 320 × 180 y compartan tamaño de píxel.
- **Perfiles por escena o bioma:** plaza cálida y clara, dungeon más contrastada, combate con efectos visibles; mantener una base común de resolución y paleta.
- **Iluminación por estados del mundo:** amanecer/tarde o interiores usando paletas controladas, no cambios de luz realista que rompan la lectura.

## 4. Qué cambiar o comprobar primero

| Prioridad | Acción futura | Motivo |
|---|---|---|
| **1 — Bloom** | Confirmar en el Inspector el valor guardado 75,5 y comprobar cómo lo interpreta URP; guardar/reabrir el perfil. El DOF ya coincide con la captura. | El valor de Bloom está fuera del rango 0–1 documentado por Unity 6, así que hay que verificarlo antes de recomendar un ajuste final. |
| **2 — nitidez de juego** | Crear una comparación con DOF, Bloom y Motion Blur apagados; después reintroducir uno cada vez. | Unity define DOF como desenfoque y Motion Blur como blur por movimiento de cámara; ambos pueden suavizar o emborronar el patrón de píxeles. |
| **3 — contraste acumulado** | Comparar Color Adjustments en 0/10/20 de contraste, luego ajustar el contraste 1,08 del outline por separado. Revisar el resultado en luces, medios tonos y sombras. | El perfil tiene 55 y el pase añade otro ajuste. Conviene evitar que se pierdan tonos de edificios claros o que las sombras se conviertan en manchas. |
| **4 — brillo local** | Primero poner Bloom dentro del rango documentado y probar valores bajos, por ejemplo 0,1–0,25, con Scatter moderado. | El valor guardado 75,5 es inconsistente con el rango 0–1 de Unity 6 y el tinte naranja puede dominar el cielo o las luces. Ese rango es solo un punto de partida para comparación, no un valor universal. |
| **5 — sombras** | Comparar SSAO activo frente a desactivado; mantener mientras tanto la fuerza de sombra de luz como control separado. | SSAO añade oscurecimiento local y puede contradecir la meta de sombras más claras y lavanda. |
| **6 — escala de píxel** | Usar la RenderTexture elegida de **320 × 180**. Verificarla visualmente a 720p y 1080p en Play Mode. | La resolución ya está fijada y escala por enteros a ambas salidas; falta comprobar la percepción real de detalle. |
| **7 — estilo global** | Decidir si contorno/SSAO deben estar en todas las escenas PC. Si la plaza requiere otro tratamiento, crear una configuración de Renderer específica. | PC_Renderer está asignado desde PC_RPAsset y sus Renderer Features pueden afectar a otras cámaras que usen ese renderer. |

### Punto de partida para una prueba visual, no preset definitivo

- **DOF:** primero Off para obtener una referencia nítida. Luego probar Bokeh solo si se quiere profundidad cinematográfica; enfocar a la distancia real del personaje y aumentar la apertura numérica reduce el desenfoque. Comparar con Gaussian, que Unity describe como más rápido y menos flexible.  
- **Motion Blur:** empezar desactivado durante el movimiento normal. Si se desea, reintroducirlo con intensidad pequeña tras comprobar que no deja estelas en bordes pixelados.
- **Bloom:** corregir el valor serializado y probar en el rango documentado 0–1, empezando bajo.
- **Contraste y saturación:** tocar el perfil y el pase de contorno de forma independiente.
- **AO:** comparar una captura sin SSAO antes de tocar la luz morada o subir más el ambiente.
- **Resolución:** comparar las tres opciones con la misma cámara, la misma posición y el mismo brillo.

La documentación de Unity ofrece rangos y describe qué hace cada parámetro, pero no existe un único ajuste “correcto para pixel art”: las referencias de desarrolladores coinciden en que cámara, densidad de píxel, iluminación y contornos hay que valorar juntos en el juego.

## 5. Método de comparación recomendado

Guardar capturas de la plaza desde una misma posición, a una salida 16:9 fija y con el personaje visible. Hacer pases separados:

1. Imagen base sin postprocesado.
2. Luz, ambiente y niebla.
3. Contorno.
4. Bloom.
5. DOF.
6. Motion Blur.
7. SSAO.
8. Movimiento lateral y giro de cámara.
9. 720p y 1080p con la RenderTexture 320×180.

En cada pase mirar: ¿se reconoce la silueta del personaje?, ¿los edificios mantienen bloques de píxel uniformes?, ¿las sombras conservan el matiz violeta?, ¿la niebla tapa los bordes sin borrar los edificios?, ¿parpadean el cielo o las líneas al mover la cámara?, ¿los VFX siguen siendo distinguibles? Así se identifica qué efecto ayuda y cuál está compitiendo con el acabado.

## Fuentes consultadas

- Unity, [Depth of Field Volume Override reference for URP](https://docs.unity.com/en-us/engine/6000.0/manual/post-processing-and-full-screen-effects/urp/effect-list/depth-of-field-urp/volume-override-reference): diferencias entre Off, Gaussian y Bokeh, y función de enfoque, focal y apertura.
- Unity, [Bloom Volume Override reference for URP](https://docs.unity.com/en-us/engine/6000.0/manual/post-processing-and-full-screen-effects/urp/effect-list/bloom): intensidad 0–1, umbral, dispersión y filtrado.
- Unity, [Motion Blur Volume Override reference for URP](https://docs.unity.com/en-us/engine/6000.0/manual/post-processing-and-full-screen-effects/urp/effect-list/motion-blur): blur de cámara, intensidad y clamp.
- Unity, [Default texture Import Settings](https://docs.unity.com/en-us/engine/6000.0/manual/materials-and-shaders/textures/textures-reference/texture-type-default): Point produce bloques nítidos; Bilinear suaviza.
- Unity, [Rigidbody interpolation](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Rigidbody-interpolation.html): interpolar la pose entre pasos físicos reduce el judder, especialmente en un personaje seguido por una cámara.
- Unity, [compound colliders](https://docs.unity3d.com/6000.0/Documentation/Manual/CollidersOverview.html): se pueden poner colliders en hijos, con un único Rigidbody en el objeto raíz.
- Unity, [Configure a pixel perfect camera](https://docs.unity.com/en-us/engine/6000.0/manual/unity2d/2d-urp/2d-pixelperfect/configure): compromiso entre píxeles más nítidos y shimmering; documentación centrada en Pixel Perfect Camera 2D.
- Adam Robinson-Yu, creador de *A Short Hike*, [cómo definió el arte pixelado 3D del juego](https://blog.playstation.com/2021/08/05/crafting-a-tiny-open-world-a-look-behind-the-scenes-at-the-creation-of-a-short-hike/): sombreado plano cohesivo, sin antialiasing y contorno suave para mantener lectura con poca resolución.
- Acquire/Square Enix, [entrevista técnica sobre el estilo HD-2D de Octopath Traveler II](https://www.unrealengine.com/developer-interviews/octopath-traveler-ii-builds-a-bigger-bolder-world-in-its-stunning-hd-2d-style): equilibrio entre personajes pixelados, fondos 3D, iluminación dinámica y límites de rotación de cámara.
- David Holland, [3D Pixel Art Rendering](https://www.davidhol.land/articles/3d-pixel-art-rendering/): artefactos de movimiento de cámara, rejilla de texels, compensación en pantalla, iluminación y contornos. Es una experiencia técnica de otro motor, útil como referencia de principios, no como receta directa de Unity.
- GDC, [A Short Hike Postmortem](https://www.youtube.com/watch?v=ZW8gWgpptI8): charla del creador sobre decisiones de desarrollo y estilo visual.





