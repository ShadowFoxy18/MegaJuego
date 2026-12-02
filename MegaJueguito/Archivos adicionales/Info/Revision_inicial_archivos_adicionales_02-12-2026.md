# Revisión inicial de Archivos adicionales

**Proyecto:** Aetherion: The Ethereal Tower / MegaJuego  
**Fecha:** 2 de diciembre de 2026  
**Estado:** Revisión inicial de estructura y fuentes; no se modificaron reglas del juego ni el GDD.

## Alcance de esta pasada

Se revisó el inventario de `Archivos adicionales` y los encabezados de los documentos Markdown de `Info`. Se leyó el acuerdo de trabajo vigente y se contrastó con la revisión de carpeta del 27 de noviembre. Esta pasada sirve para orientar la consulta; no equivale a una auditoría completa de cada documento, hoja, prototipo, ni de su ejecución en Unity.

## Jerarquía de consulta

- **GDD y artefactos actuales:** fuentes oficiales vigentes según el acuerdo de trabajo.
- **`Info`:** registro de decisiones, propuestas, pendientes y revisiones. Su contenido debe leerse con el estado indicado en cada documento; no todo es una regla aprobada.
- **`Informes`:** análisis e instantáneas de contexto, útiles para localizar temas, pero sujetos a fecha y vigencia.
- **`Artefactos`:** prototipos y herramientas para explorar o balancear. Sus resultados dependen de los supuestos y datos cargados.
- **`Documentacion`:** contiene el GDD actual y una versión anterior; hay que identificar cuál se consulta antes de resolver discrepancias.

## Mapa temático de `Info`

- **Combate y elementos:** `Reacciones_elementales_MegaJuego.md`, `Dinamicas_Corrupcion_Reacciones.md`, `Modelo_Acciones_y_Colas_de_Combate.md`, `Plan_inicio_y_fin_del_combate.md`.
- **Identidad y progresión:** preguntas 01 y 02, `Preguntas_y_puntos_pendientes_MegaJuego.md` y `Revision_artefactos_balance_roles_DPS_28-11-2026.md`.
- **Sistemas de apoyo:** diálogo/localización, inventario, economía y teletransportes.
- **Proceso y estado documental:** `Acuerdo_de_trabajo_y_constancia_MegaJuego.md` y las revisiones fechadas de carpeta, actualizaciones e informes.

## Repaso de carpetas de `Assets`

**Estado: revisión estática del árbol de carpetas; las funciones se infieren por nombres y contenidos visibles, no por ejecución en Unity.**

- **Datos y configuración de contenido:** `Data` (ClassData, ObjectData y RaceData), `Localization` y `Settings`.
- **Código:** `Script`, organizado en Characters, Dungeon, Localization, UI y Logic. Dentro de Logic aparecen CombatLogic, FactoryCharacter, Interact, Inventory, Movement, PartyBehavior, ScriptableScripts, StructCode, Teletrasportation y Trading. `ChatBehavior` y `HabilitisData` están vacías en el árbol revisado.
- **Escenas y objetos reutilizables:** `Scenes` contiene escenas de trabajo y pruebas personales (Diego, Hector y webadasDeEnder); `Prefabs` incluye salas modulares, jugadores, objetos de sistema y UI.
- **Arte y recursos propios:** `FBX`, `Font`, `Sprites`, `Textures`, `Render` y `VFX`.
- **Paquetes y ejemplos externos:** `LeanTween`, `TextMesh Pro`, `GabrielAguiarProductions`, `Hovl Studio`, `Vefects` y `VFXPACK_FIRE_WALLCOEUR`. Incluyen demos, escenas, materiales, modelos, prefabs, shaders, sonidos y texturas.

**Lectura crítica inicial:** la carpeta separa razonablemente código, datos, escenas, prefabs y recursos; sin embargo, `Scenes` también mezcla pruebas identificadas por persona con el contenido general, y `Assets` contiene un volumen notable de demos y recursos de terceros. Antes de limpiar o mover nada, habría que rastrear referencias en escenas/prefabs y confirmar qué paquetes se usan en el juego. Este repaso no determina qué assets están en producción ni cuáles pueden eliminarse.

## Observaciones iniciales

1. El acuerdo fija que el GDD y los artefactos actuales son fuente oficial, y que las notas MD funcionan como registro y referencia. No se debe convertir una propuesta de `Info` en decisión sin aceptación expresa.
2. Ya hay revisiones fechadas que identifican discrepancias relevantes entre GDD, notas y artefactos; su fecha importa. En particular, la revisión del 27 de noviembre registra una contradicción documental sobre Naturaleza + Viento y divergencias entre la sección elemental del GDD y material de diseño posterior. Deben verificarse contra las versiones actuales antes de tomar decisiones.
3. La documentación cubre más sistemas que los que pueden resolverse a la vez. Para mantener una crítica útil, conviene avanzar por un tema, registrar el estado de cada punto y conectar mecánicas, decisiones del jugador y experiencia resultante (MDA).
4. Se aplicó la skill Sakurai como conjunto de preguntas de diseño —claridad, riesgo/recompensa, ritmo, aprendizaje y motivación— adaptadas a un RPG por turnos. No se toma como autoridad ni como especificación del equipo.

## Siguiente paso de revisión

**Propuesta:** usar el GDD actual como mapa y revisar después los temas de `Info` por prioridad, contrastando cada afirmación con el artefacto correspondiente. La primera pasada temática puede comenzar por identidad táctica del trío y experiencia principal, porque condicionan el combate, la progresión y el balance.

**Límite:** no se inspeccionó en esta pasada el contenido completo del GDD, todos los cuerpos de `Info`, ni las fórmulas y datos internos de cada archivo de Excel/HTML. No se hicieron pruebas de juego ni de Unity.
