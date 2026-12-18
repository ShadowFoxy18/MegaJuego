# Mapa del proyecto MegaJuego / Aetherion

**Revisión:** 9 de diciembre de 2026  
**Proyecto Unity:** `MegaJueguito`  
**Versión observada:** Unity 6.0.68f1, URP 17.0.4

## Alcance

Este documento sirve como mapa de navegación del proyecto: muestra dónde están las escenas, scripts, datos, prefabs y documentos, y cómo se conectan los sistemas principales. Distingue los sistemas presentes en código de los apartados que aún son documentación o estructura inicial.

El proyecto contiene también material de trabajo que no forma parte del juego. Este mapa se centra en los archivos técnicos y de diseño necesarios para orientarse por Aetherion.

## Vista general del flujo del juego

```mermaid
flowchart LR
    Menu[GameMenu] --> Manager[GlobalSceneManager] --> Plaza[Plaza / Aetherion]
    Plaza --> PlazaUI[ExplorationUI: contexto Plaza] --> Interactor[SceneTransitionInteractor] --> Manager
    Manager -->|carga de escena + fundido| Dungeon[Dungeon]
    Dungeon --> Catalog[WfcRoomCatalog]
    Catalog --> Director[WfcDungeonDirector + WfcSolver]
    Director --> Builder[WfcDungeonBuilder]
    Builder --> Links[RoomConnectionSupervisor]
    Links --> Floor[Piso publicado]
    Floor -->|RoomTeleport| Floor
    Floor -->|DungeonFloorExit + Interact| Next[Generar siguiente piso]
    Next --> Catalog
    Combat[CombatZone] -. integración pendiente .-> Dungeon
```

La línea de combate está representada por escena y scripts, pero `CombatZone` no está habilitada actualmente en `ProjectSettings/EditorBuildSettings.asset` y no aparece conectada al flujo de escenas activo.

## Estructura del repositorio

```text
MegaJuego/
├─ README.md
├─ .git/                         Historial del proyecto
└─ MegaJueguito/                 Proyecto Unity
   ├─ Assets/                    Escenas, scripts, arte y recursos Unity
   ├─ Packages/                  Dependencias y paquetes de Unity
   ├─ ProjectSettings/           Versión, render, entrada y configuración
   ├─ Archivos adicionales/      GDD, informes, diseños y artefactos
   ├─ BlenderThings/             Modelos fuente y archivos de Blender
   ├─ Library/, Logs/, UserSettings/  Datos locales generados por Unity
   └─ *.csproj                   Archivos auxiliares del IDE
```

### Carpetas principales de `Assets`

| Ruta | Contenido y función |
|---|---|
| `Assets/Scenes` | Escenas `GameMenu`, `Plaza`, `Dungeon` y `CombatZone`. Las carpetas por nombre también agrupan escenas auxiliares. |
| `Assets/Script` | Código de juego, organizado por dominio. El índice de scripts está más abajo. |
| `Assets/Prefabs` | Prefabs de personajes, salas, sistemas y UI. La generación de la dungeon usa `ModularSalas/sala_v2`. |
| `Assets/Data` | Assets de datos de clases, objetos y razas. |
| `Assets/Localization` | Catálogo de texto localizado; actualmente incluye `es.json`. |
| `Assets/Render` | URP, shaders, materiales, render textures y notas del estilo pixel art. |
| `Assets/Sprites`, `Textures`, `FBX`, `Font`, `VFX` | Recursos visuales y efectos. |
| `Assets/Settings` | Perfiles de volumen, renderers y configuración de URP. |
| `Assets/Editor` | Herramientas exclusivas del editor de Unity. |
| `Assets/LeanTween`, `Assets/TextMesh Pro` | Paquetes y recursos integrados para animación/UI. |

## Escenas y navegación

| Escena | Papel actual | Estado en Build Settings |
|---|---|---|
| `Assets/Scenes/GameMenu.unity` | Menú de inicio. | Habilitada |
| `Assets/Scenes/Plaza.unity` | Poblado de Aetherion, movimiento 3D, cámara y zonas de interacción. | Habilitada |
| `Assets/Scenes/Dungeon.unity` | Exploración 2D y generación de pisos con WFC. | Habilitada |
| `Assets/Scenes/CombatZone.unity` | Escena de zona de combate/prototipo. | Existe, pero no está habilitada |

## Sistemas y dependencias

### 1. Entrada, plaza y movimiento

- `Assets/Player.inputactions` contiene las acciones de entrada usadas por el juego.
- `Logic/Movement/Movimiento3D.cs` mueve el cuerpo configurado en la plaza; `CameraFollow3D.cs` controla la cámara.
- `MovementPlayer.cs`, `MovementEnemy.cs` y `MovementBehavior.cs` forman la base de movimiento 2D y de los personajes.
- `ExplorationUI.cs` presenta la interacción o el piso según el contexto configurado.
- `InteractionSensor` conserva actores dentro de una zona; los detectores 2D/3D proporcionan los contactos físicos.
- `SceneTransitionInteractor.cs` consulta el `InteractionSensor` y `DungeonMovement/Interact`; solicita la carga al `GlobalSceneManager`.

### 2. Interacción y teletransporte

```mermaid
flowchart LR
    Collider2D[Collider 2D] --> Detector2D[InteractionDetector2D]
    Collider3D[Collider 3D] --> Detector3D[InteractionDetector3D]
    Detector2D --> Sensor[InteractionSensor]
    Detector3D --> Sensor
    Sensor --> RoomTP[RoomTeleport]
    Sensor --> FloorExit[DungeonFloorExit]
    Sensor --> PlazaEntry[SceneTransitionInteractor]
    RoomInfo[RoomInfo + TpController] --> Supervisor[RoomConnectionSupervisor]
    Supervisor --> RoomTP
    RoomTP --> Fade[GlobalSceneManager]
    PlazaEntry --> Fade
```

- `InteractionSensor.cs` mantiene contactos, consulta `IsInside(actor)`, emite eventos y aplica el bloqueo “hasta salir”.
- `InteractionDetector2D.cs` configura círculo/elipse, cuadrado o rectángulo; `InteractionDetector3D.cs` configura esfera, caja o cápsula.
- `RoomInfo.cs` y `TpController.cs` identifican la sala y sus puertas orientadas.
- `RoomConnectionSupervisor.cs` valida conexiones manuales o enlaza salas vecinas generadas. Las salidas válidas son Norte-Sur y Este-Oeste.
- `RoomTeleport.cs` mueve al actor, bloquea el sensor de llegada hasta salir y usa `GlobalSceneManager` para el fundido.
- `DungeonFloorExit.cs` solicita el siguiente piso al generador mediante la acción de interacción.

### 3. Generación de la dungeon

El Inspector configura el catálogo y los parámetros del generador. El coordinador llama las fases internas en orden:

```mermaid
flowchart LR
    Catalog[1. WfcRoomCatalog] --> Director[2. WfcDungeonDirector]
    Director --> Solver[WfcSolver]
    Solver --> Builder[3. WfcDungeonBuilder]
    Builder --> Supervisor[4. RoomConnectionSupervisor]
    Supervisor --> Publish[Publicar piso y mover jugador]
```

- `WfcRoomCatalog.cs`: lee familias y variantes, valida `RoomInfo`, `TpController` y puertas, y genera una máscara Norte/Este/Sur/Oeste por prefab.
- `WfcDungeonDirector.cs` y `WfcSolver.cs`: resuelven la cuadrícula, compatibilidad de puertas, conectividad y distancia de la sala final.
- `WfcDungeonBuilder.cs`: calcula el tamaño del espacio, instancia el piso temporal y prepara sus referencias.
- `WfcDungeonGenerator.cs`: fachada de escena; conserva la configuración del Inspector, coordina las fases, publica el piso y gestiona la transición al siguiente.
- `WfcDungeonGeneratorEditor.cs`: controles del Inspector para trabajar con el generador.
- `Assets/Prefabs/Script prefabs/Dungeon Generator.prefab` mantiene el catálogo actual: una familia inicial, ocho variantes normales y cuatro finales. `maxInstances = 0` significa sin límite.
- Las salas actuales están en `Assets/Prefabs/ModularSalas/sala_v2`; `Room start prueba` sigue siendo provisional según la documentación WFC.

La especificación detallada está en [README de Dungeon](../../Assets/Script/Dungeon/README.md).

### 4. Combate y personajes

Scripts de combate actuales:

- `CombatDirector.cs`: registra equipos, prepara el contexto y solicita decisiones a agentes.
- `TurnQueue.cs` y `ActionMoment.cs`: base para ordenar turnos por AV.
- `CombatUnit.cs`, `ITurnAgent.cs`, `EnemyBrain.cs` y las fábricas: representación de unidades y decisiones enemigas.
- `DamageManager.cs`, `Stats.cs`, `TurnTypes.cs` y `ElementType.cs`: datos y cálculo inicial de daño/acciones.
- `Character.cs`, `Ethereal.cs`, `EtherealCharacter.cs`, `Human.cs` y `CharacterView.cs`: modelos de personajes y presentación.

**Estado:** hay componentes y una escena `CombatZone`, pero el combate no aparece conectado al recorrido activo de escenas. El código de daño también es una base inicial; las fórmulas completas y el diseño de reacciones están documentados en los artefactos de `Archivos adicionales`.

### 5. Datos, grupo y recursos jugables

- `Logic/ScriptableScripts`: `ClassData`, `RaceData`, `NpcData`, `ItemData`, `ItemDatabase`, `SkillData`, `WeaponData` y `RarityConfig`.
- `Logic/PartyBehavior/PartyManager.cs`: gestión del grupo.
- `Assets/Data/ClassData`, `ObjectData` y `RaceData`: instancias de datos configurables en Unity.
- `Assets/Prefabs/Players` y `Assets/Prefabs/Script prefabs/AllysPrefab`: prefabs de personajes y aliados.

**Pendiente de implementación:** `Logic/Inventory` y `Logic/Trading` solo tienen sus README de organización; todavía no contienen la lógica de inventario ni transacciones.

### 6. Textos y diálogos

- `Assets/Script/Localization/LocalizationManager.cs` y `LocalizedText.cs` resuelven textos mediante keys; `Assets/Localization/es.json` contiene el catálogo actual.
- `Assets/Script/Logic/Interact/ChatBehavior` está reservado para comportamiento de diálogo, pero no se encontraron scripts de diálogo en esa carpeta.
- La arquitectura de diálogos y JSON está planteada en `Archivos adicionales/Info/Informe_sistema_dialogos_Keys_JSON.md`.

**Estado:** existe la base para localizar textos; el flujo de conversación por keys sigue siendo trabajo futuro.

### 7. Render y estilo visual

- `Assets/Settings` contiene recursos de URP y perfiles de volumen.
- `Assets/Render` contiene shaders de pixelado/contorno, materiales y render textures para Plaza, además de informes de integración y diagnóstico.
- `Assets/Prefabs/Players/Player.prefab` tiene configuración visual para el personaje 2D y sus render textures.
- `BlenderThings` conserva modelos fuente, mientras que los FBX y texturas importados para el juego se encuentran bajo `Assets`.

## Mapa de scripts

```text
Assets/Script/
├─ Characters/                 Base de personajes y tipos de criatura
├─ Dungeon/
│  ├─ README.md
│  └─ Generator/                Catálogo, solver, constructor y coordinador WFC
├─ Localization/               Manager, componente LocalizedText y README
├─ Logic/
│  ├─ CombatLogic/              Director, cola, agentes y unidades de combate
│  ├─ FactoryCharacter/         Fábricas de personajes y cerebros enemigos
│  ├─ Interact/                 Sensor/detectores, entrada a dungeon y salida de piso
│  ├─ Inventory/                README; lógica aún no implementada
│  ├─ Movement/                 Movimiento y cámara 2D/3D
│  ├─ PartyBehavior/            Gestor de grupo
│  ├─ ScriptableScripts/        Definiciones de datos de juego
│  ├─ StructCode/               Estadísticas, turnos, alineación y elementos
│  ├─ Teletrasportation/        Información de sala, enlaces, TP y fundido
│  └─ Trading/                  README; lógica aún no implementada
└─ UI/                          Menú, Plaza y UI de Dungeon
```

## Documentación y artefactos

`Archivos adicionales` concentra material de diseño, seguimiento y prototipos:

| Carpeta | Qué buscar allí |
|---|---|
| `Documentacion` | GDD, copias de la fórmula de daño y material de referencia. |
| `Informes` | Valoraciones globales, análisis del proyecto, progresión y estilo visual. |
| `Info` | Especificaciones de elementos, reacciones, teletransportes, combate, diálogos, economía e inventario; también revisiones y preguntas pendientes. |
| `Artefactos` | HTML interactivos de reacciones/acciones y hojas de cálculo de fórmulas y progresión. |
| `Progresion_Personajes_Torre_y_Combate.md` y `Xp provisional.xlsx` | Material de progresión en curso. |

## Configuración técnica relevante

- Unity `6000.0.68f1`.
- URP `17.0.4`; Input System `1.18.0`; Cinemachine `3.1.8`; LeanTween está dentro de `Assets`.
- Build Settings habilita `GameMenu`, `Plaza` y `Dungeon`. `CombatZone` existe en el proyecto, pero no está en la lista habilitada.
- Los archivos `Library`, `Logs` y `UserSettings` son datos locales de Unity y no describen sistemas del juego.

## Siguientes pasos recomendados para mantener el mapa vigente

1. Integrar y probar el flujo de combate antes de marcar `CombatZone` como parte del recorrido jugable.
2. Completar la prueba funcional de sensores 2D/3D, puertas gemelas, colliders múltiples y salida de piso.
3. Cuando comiencen inventario, comercio y diálogo, actualizar el estado de cada sistema desde “planificado” a “implementado” con enlaces a sus scripts.
4. Sustituir `Room start prueba` cuando la sala inicial definitiva y su regreso a Aetherion estén preparados.



## Transiciones y HUD compartidos

- `GlobalSceneManager` se crea al iniciar el juego y persiste entre escenas. Centraliza el fundido y las cargas en modo Single; MenuUI y los interactores de escena le envían solicitudes.
- SceneTransitionInteractor permite cambiar de escena desde un InteractionSensor con DungeonMovement/Interact. En Dungeon, el generador instala el portal de retorno en la sala inicial.
- `ExplorationUI` es el mismo componente para Plaza y Dungeon; el campo `context` decide si controla el aviso de interacción o el texto del piso.
- La escena Dungeon ya no incluye un Canvas de fundido propio; el manager lo crea y persiste.
