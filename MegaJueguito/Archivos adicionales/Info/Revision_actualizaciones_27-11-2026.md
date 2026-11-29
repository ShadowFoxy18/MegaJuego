# Revisión de actualizaciones — 27/11/2026

**Proyecto:** Aetherion: The Ethereal Tower / MegaJuego  
**Alcance:** revisión estática de los cambios recientes de Git y documentos añadidos.  
**Estado:** observaciones por comprobar en Unity; no se ejecutó el proyecto ni se probaron las escenas.

## Resumen

Las novedades principales son una nueva base para rehacer la generación de la dungeon con un catálogo de piezas WFC, un controlador de movimiento 3D añadido a la escena Plaza y una reorganización de documentos de diseño. La generación WFC aún no resuelve ni coloca un mapa: por ahora hay catálogo y configuración en el Inspector. También se encontró un campo de controles vacío en la instancia de movimiento de Plaza que, según el propio script, hace que se desactive.

## 1. Dungeon y WFC

**Estado: Propuesta en implementación; generación completa pendiente.**

- Se añadió `WfcRoomCatalog.cs`, que describe piezas por prefab, lados con puerta, permiso para ser inicio y peso. Incluye validación del catálogo y un elemento vacío.
- `Dungeon.unity` tiene ahora un objeto `WFCManager` con un catálogo de dos piezas: `BasicExample` con puerta norte y apta como inicio; `BasicExample 2` con puertas este y oeste.
- `BasicExample` se modificó a una estructura de Tilemap y se añadió `BasicExample 2`; se eliminó el prefab `BasicRectangularExample Variant`.
- El README marca como siguientes etapas inicializar opciones por celda, propagar compatibilidad entre vecinos, resolver contradicciones/conectividad e instanciar las piezas.
- El catálogo mantiene orientaciones fijas. Cada rotación deseada necesita una pieza/prefab diferente. Con solo una sala de inicio norte y una pieza recta este-oeste todavía hay poca variedad para resolver mapas conectados de forma flexible.

### Riesgo de integración pendiente

En la misma escena continúa el `DungeonGenerator` anterior con `generateOnStart: 1`, `startRoomPrefab` y `basicRoomPrefab` sin asignar. El README dice que el solver WFC no utilizará ese prototipo anterior, pero aún no existe el solver que lo sustituya. Antes de probar la escena, hay que definir qué componente debe generar la dungeon y apagar o retirar el flujo anterior cuando deje de ser necesario. La revisión estática no confirma si ahora genera errores en consola o si otro componente consume su cuadrícula.

## 2. Movimiento 3D en Plaza

**Estado: Implementación añadida; falta revisar la referencia de controles y probarla en ejecución.**

- Se añadió `Movimiento3D.cs`: usa `CharacterController`, gravedad y movimiento relativo a la cámara con Input System.
- El script busca la acción `DungeonMovement/Movement` en el `InputActionAsset`.
- En `Plaza.unity`, el componente está habilitado, pero su campo `inputActions` está serializado como `None`. En `Awake()`, el script detecta el valor vacío, registra un error y se deshabilita. Por tanto, esa instancia concreta no podrá mover al personaje hasta que se asigne el asset o se corrija la referencia.
- El prefab `Player` sí tiene un asset de acciones asignado, pero hay que confirmar que incluye exactamente el mapa y acción que busca este script y que el componente nuevo está usando ese prefab o la misma referencia.
- La escena Plaza incluye además una jerarquía de prueba 3D. Hace falta probar suelo, cámara, colisiones y entrada antes de dar por validado el control.

## 3. Documentos y proceso de diseño

**Estado: Acordado en `Acuerdo_de_trabajo_y_constancia_MegaJuego.md`.**

- El GDD y los artefactos del proyecto pasan a ser la fuente oficial vigente.
- Los MD temáticos anteriores quedan como referencia histórica y no deben prevalecer sobre el GDD o artefactos actuales.
- El GDD no se actualizará hasta que el usuario lo pida expresamente.
- Las respuestas de diseño, propuestas y análisis deben registrarse en documentos `.md` dentro de `Archivos adicionales/Info`, indicando si son **Acordado**, **Propuesta**, **Pendiente** o **Por comprobar**.
- Se añadió una lista amplia de preguntas de diseño y una primera pregunta sobre la experiencia principal del combate. La respuesta está pendiente; no se registra una decisión de diseño derivada.
- La carpeta de Info contiene el informe histórico del proyecto, documentos temáticos y el plan de inicio/final del combate; la mudanza de esos archivos no cambia por sí misma su estado de diseño.

## 4. Fuentes TMP y otros archivos

**Estado: Por comprobar en Unity.**

- En la actualización se vaciaron las tablas serializadas de glifos/caracteres y se redujeron las texturas raíz de dos assets TMP. Ambos indican modo de atlas dinámico y conservan sus archivos fuente; esto puede ser una reserialización/caché regenerable, así que no se concluye que las fuentes estén rotas solo con el diff.
- Conviene abrir escenas que usen `KiwiSoda SDF` y `VCR_OSD_MONO_1.001 SDF` y comprobar que los textos se muestran después de importar y entrar en Play Mode.
- También se añadieron algunos archivos auxiliares/fuente de arte, incluido un respaldo de Blender `.blend1` y un acceso directo `.lnk` en la carpeta personal del proyecto. Confirmar si deben versionarse; no parecen necesarios para ejecutar el juego.

## 5. Relación con el combate

**Estado: Sin implementación nueva detectada en estos commits.**

No se detectaron cambios en los scripts de combate, inicio/fin de batalla ni carga aditiva de escenas. El documento `Plan_inicio_y_fin_del_combate.md` sigue siendo un plan futuro, no una transición implementada. Las novedades de dungeon y controles pueden servir al flujo de exploración, pero todavía no conectan encuentros con `CombatZone`.

## 6. Próximo orden recomendado

1. Asignar y verificar `Input Actions` en la escena Plaza; confirmar el nombre exacto de la acción y probar el movimiento en Play Mode.
2. Decidir el punto de transición del generador antiguo al WFC y evitar ejecutar ambos flujos a la vez.
3. Implementar la siguiente etapa del README: conjunto de opciones por celda y restricción de la celda inicial; luego propagación de vecinos.
4. Añadir comprobaciones de conectividad y reintento antes de instanciar el mapa final.
5. Revisar las dos fuentes TMP en Unity y confirmar que el atlas dinámico genera glifos.
6. Cuando se implemente el combate, conectar su inicio y regreso a la dungeon sin asumir que la generación WFC ya está terminada.

