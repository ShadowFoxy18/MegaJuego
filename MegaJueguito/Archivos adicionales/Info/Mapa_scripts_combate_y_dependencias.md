# Mapa de scripts de combate y dependencias

**Proyecto:** MegaJuego / Aetherion: The Ethereal Tower  
**Revisión:** 10 de diciembre de 2026  
**Alcance:** scripts de combate y sistemas externos que deberían entregar datos o abrir el combate.  
**Método:** lectura estática de scripts, prefabs, escena, Build Settings y documentación. No se ejecutó el combate; la solicitud de fase 1 sí se comprobó en el Editor.

## 1. Lectura rápida del estado

El proyecto tiene piezas separadas para crear participantes, ordenar turnos y pedir decisiones. Todavía no hay un recorrido conectado desde un encuentro de la dungeon hasta un golpe que reduzca la vida de un objetivo.

```text
MENÚ / TRANSICIÓN DE ESCENA
MenuUI ──> GlobalSceneManager ──> carga Single de Plaza o Dungeon
                                      │
                                      └── no inicia combate

DUNGEON
WfcDungeonGenerator ──> catálogo ──> solver/director ──> builder
        └──────────────> RoomConnectionSupervisor / TP
        └──────────────> SceneTransitionInteractor / DungeonFloorExit
                         No crea encuentros ni llama a StartCombat

COMBATZONE · PRUEBA DE FASE 1
CombatEncounterTestSender ──RequestEncounter(id)──> EventSystem
                                      └── emite EncounterRequested
                                          (no inicia aún el combate)

COMBATE (flujo disponible, pero sin llamada encontrada)
EventSystem.StartCombat(oleadas)
  ├─ PartyManager.GetCombatUnits()
  ├─ instancia CombatSystem.prefab
  ├─ CombatDirector.SetProtagonist(aliados)
  └─ CombatDirector.InitializeCombat(oleadas)
       ├─ TurnQueue: orden por AV
       ├─ ITurnAgent: pide una decisión
       └─ TurnAction: se registra en log, todavía no se ejecuta

DAÑO / VIDA
Character.GetAttackStats + Character.GetDefenseStats
  └─ DamageManager.CalculateDamage existe, pero no tiene llamadas
Character._health existe, pero no tiene API pública de daño/derrota
```

## 2. Scripts de combate

| Script | Responsabilidad actual | Estado / conexión |
| --- | --- | --- |
| [`EventSystem.cs`](../../Assets/Script/Logic/EventSystem.cs) | Recibe solicitudes identificadas de encuentro; conserva además el método que toma oleadas, consulta `PartyManager`, instancia el prefab y llama al director. | La solicitud de fase 1 ya está conectada al emisor manual de prueba de `CombatZone`. No encontré un llamador de `StartCombat()` ni un emisor conectado desde la dungeon. No cambia escenas. |
| [`CombatDirector.cs`](../../Assets/Script/Logic/CombatLogic/CombatDirector.cs) | Registra equipos, mantiene unidades y oleadas, construye `BattleContext`, pide una acción al agente y elimina unidades. | La decisión solo se escribe en el log. No hay resolución de `Attack`, selección interactiva, daño, muerte ni eventos de resultado completos. No encontré llamadas a `ProcessTurn()`. |
| [`TurnQueue.cs`](../../Assets/Script/Logic/CombatLogic/TurnQueue.cs) | Calcula AV inicial desde velocidad; selecciona el valor actual más bajo, avanza el resto y reinicia al actor. | Base reutilizable para iniciativa. No encontré quién la avance desde el director. Los efectos de velocidad/retraso aún no se conectan a la cola. |
| [`ITurnAgent.cs`](../../Assets/Script/Logic/CombatLogic/ITurnAgent.cs) | Contrato `DecideAction(BattleContext)`. | La IA lo implementa; no encontré agente para el jugador. |
| [`EnemyBrain.cs`](../../Assets/Script/Logic/CombatLogic/EnemyBehavior/EnemyBrain.cs) | Flujo base de IA: elegir objetivo y construir acción. | Devuelve `TurnAction`; no aplica sus efectos. |
| [`EnemyBrainFactory.cs`](../../Assets/Script/Logic/FactoryCharacter/EnemyBrainFactory.cs) | Crea IA según alineamiento; actualmente hay básica, legal malvada y caótica malvada. | Los demás alineamientos usan la IA básica. |
| [`CombatUnit.cs`](../../Assets/Script/Logic/CombatLogic/EnemyBehavior/CombatUnit.cs) | Paquete de participante, agente, equipo y referencia visual. | `VisualRepresentation` no se asigna ni se consume en el flujo revisado. |
| [`TurnTypes.cs`](../../Assets/Script/Logic/StructCode/TurnTypes.cs) | Define equipos, `ITurnParticipant`, AV, tipos de acción, `TurnAction` y `BattleContext`. | `ActionType` ya enumera Attack, Guard, Investigate, UseItem y Flee; no hay resolutores para esas acciones. |
| [`ActionMoment.cs`](../../Assets/Script/Logic/CombatLogic/ActionMoment.cs) | — | Plantilla vacía; no participa en el combate. |
| [`DamageManager.cs`](../../Assets/Script/Logic/CombatLogic/DamageManager.cs) | Calcula daño con estadísticas atacante/defensor. | No encontré llamadas a `CalculateDamage()`. El factor elemental devuelve siempre 1. La fórmula y la convención de resistencias necesitan revisión antes de usarla como daño definitivo. |

## 3. Datos, personajes y fábricas conectados al combate

| Script / asset | Para qué sirve | Situación encontrada |
| --- | --- | --- |
| [`Character.cs`](../../Assets/Script/Characters/Character.cs) | Datos de participante y generación de estadísticas desde raza y clase. Implementa `ITurnParticipant.Speed`. | Tiene `_health`, pero es protegido y no hay método público para recibir daño, quedar derrotado o notificarlo. `GetAttackStats()` deja varios valores como placeholders. |
| [`CharacterView.cs`](../../Assets/Script/Characters/CharacterView.cs) | Enlaza un GameObject con un objeto `Character` en tiempo de ejecución. | `PartyManager` lo necesita, pero no encontré su GUID de script en `Player.prefab`; debe confirmarse cómo se crea/enlaza cada personaje de la party. |
| [`PartyManager.cs`](../../Assets/Script/Logic/PartyBehavior/PartyManager.cs) | Mantiene party y transforma sus miembros a `CombatUnit`. | `actualParty` está vacío en `CombatZone`. No encontré llamadas a `ChangeParty()`. Busca `ITurnAgent` en el mismo objeto que `CharacterView`; si falta, el director avisa y después omite el turno de esa unidad. Usa `DontDestroyOnLoad` aunque su instancia serializada está en `CombatZone`. |
| [`Stats.cs`](../../Assets/Script/Logic/StructCode/Stats.cs) | Estructuras `AttackerStats` y `DefenderStats`. | Ya tienen campos de Maestría, anomalía, vulnerabilidad y penetración, pero los efectos de estados aún son placeholders. |
| [`SkillData.cs`](../../Assets/Script/Logic/ScriptableScripts/SkillData.cs) | Debería describir habilidades usadas por `TurnAction`. | Está vacío; el campo `skill` todavía no transporta reglas de ataque. |
| [`NpcData.cs`](../../Assets/Script/Logic/ScriptableScripts/NpcData.cs) | Datos de NPC: nombre, nivel, raza, clase, alineamiento y arma. | Hay el tipo de dato, pero no encontré assets de `NPCData`/encuentro/oleadas en `Assets/Data`. |
| [`CharacterFactory.cs`](../../Assets/Script/Logic/FactoryCharacter/CharacterFactory.cs) | Construye un `Character` a partir de `NPCData`. | Actualmente instancia siempre `Goblin`; no encontré llamadas a la fábrica. |
| [`NPCFactory.cs`](../../Assets/Script/Logic/FactoryCharacter/NPCFactory.cs) | Une el personaje fabricado con un `EnemyBrain` en `CombatUnit`. | No encontré llamadas. El arma inicial está pendiente/comentada y no se asigna representación visual. |
| [`RaceData.cs`](../../Assets/Script/Logic/ScriptableScripts/RaceData.cs), [`ClassData.cs`](../../Assets/Script/Logic/ScriptableScripts/ClassData.cs) | Definen atributos base, resistencias, afinidades y escalados. | Hay assets de Humano y Guerrero. La fórmula de daño debe fijar cómo se interpreta resistencia neutral respecto a los valores que generan estos datos. |
| [`WeaponData.cs`](../../Assets/Script/Logic/ScriptableScripts/WeaponData.cs), [`ElementType.cs`](../../Assets/Script/Logic/StructCode/Elements/ElementType.cs) | Datos de arma y enumeración de elementos. | Son datos base; no hay conexión de arma/elemento con la acción mínima de ataque. |

## 4. Sistemas fuera del combate que deberían conectarse

| Script / sistema | Función actual | Límite respecto al combate |
| --- | --- | --- |
| [`GlobalSceneManager.cs`](../../Assets/Script/Logic/Teletrasportation/GlobalSceneManager.cs) | Servicio persistente con fundido y carga de escenas mediante `LoadSceneMode.Single`. | No tiene carga/descarga aditiva ni retención/reactivación de Dungeon. No inicia ni cierra combates. |
| [`SceneTransitionInteractor.cs`](../../Assets/Script/Logic/Interact/SceneTransitionInteractor.cs) | Detecta al jugador dentro de un sensor y pide a `GlobalSceneManager` cargar una escena al pulsar Interact. | Cambia a una escena por nombre; no prepara una sesión ni participantes de combate. |
| [`MenuUI.cs`](../../Assets/Script/UI/MenuUI.cs) | Solicita al gestor global cambiar de escena. | Solo navegación del menú. |
| [`WfcDungeonGenerator.cs`](../../Assets/Script/Dungeon/Generator/WfcDungeonGenerator.cs) y [`Assets/Script/Dungeon/README.md`](../../Assets/Script/Dungeon/README.md) | Generación y reemplazo de pisos/salas WFC; gestiona transiciones de piso. | El README indica expresamente que el generador no asigna enemigos, encuentros ni recompensas. No encontré que llame a `EventSystem.StartCombat()`. |
| [`WfcRoomCatalog.cs`](../../Assets/Script/Dungeon/Generator/WfcRoomCatalog.cs), [`WfcDungeonDirector.cs`](../../Assets/Script/Dungeon/Generator/WfcDungeonDirector.cs), [`WfcSolver.cs`](../../Assets/Script/Dungeon/Generator/WfcSolver.cs), [`WfcDungeonBuilder.cs`](../../Assets/Script/Dungeon/Generator/WfcDungeonBuilder.cs) | Reconoce prefabs, resuelve el mapa y construye las salas. | Entregan geometría/conectividad; no crean una definición de encuentro para el combate. |
| [`DungeonFloorExit.cs`](../../Assets/Script/Logic/Interact/DungeonFloorExit.cs) | Usa el sensor y `Interact` para solicitar al generador el siguiente piso. | Transición de piso, no comienzo de combate. |
| [`InteractionSensor.cs`](../../Assets/Script/Logic/Interact/InteractionSensor.cs), [`InteractionDetector2D.cs`](../../Assets/Script/Logic/Interact/InteractionDetector2D.cs), [`InteractionDetector3D.cs`](../../Assets/Script/Logic/Interact/InteractionDetector3D.cs) | Detectan entrada/salida de actores y entregan eventos a portales y salidas. | Infraestructura reutilizable para un posible disparador de encuentro, pero no existe esa conexión hoy. |
| [`ExplorationUI.cs`](../../Assets/Script/UI/ExplorationUI.cs) | HUD compartido para Plaza/Dungeon, muestra interacción o piso. | No muestra estados ni acciones de combate. |
| [`MovementEnemy.cs`](../../Assets/Script/Logic/Movement/MovementEnemy.cs) | Movimiento de enemigos en exploración. | No implementa `ITurnAgent` ni está enlazado a `CombatUnit`; es un sistema distinto de la IA por turnos. |

## 5. Conexiones comprobadas en escena y prefab

- `CombatZone` contiene el `EventSystem` propio del juego y una referencia serializada al prefab `Assets/Prefabs/System/CombatSystem.prefab`.
- `CombatZone` contiene el objeto `CombatEncounterTestSender`, con referencia al `EventSystem` e identificador `PruebaFase1`. Su comando de contexto del Inspector envía una solicitud manual; no inicia una batalla.
- `CombatSystem.prefab` contiene un hijo `CombatDirector` con el script correspondiente. Es el prefab que instancia el método `EventSystem.StartCombat()`.
- `CombatZone` contiene además el `EventSystem` de Unity para UI; tiene el mismo nombre que el objeto con el script propio, aunque son funciones distintas.
- `PartyManager.actualParty` en la escena está vacío.
- `CombatZone` **no está habilitada en `ProjectSettings/EditorBuildSettings.asset`**. El gestor actual valida Build Settings antes de cargar una escena; al intentar cargarla por nombre, la transición fallaría hasta habilitarla.
- El `EventSystem` de combate no llama al `GlobalSceneManager`: no hay transición desde Dungeon a `CombatZone` en código. El emisor manual solo existe en `CombatZone`; el `EventSystem` de la dungeon es el sistema de UI de Unity.
- La escena `CombatZone` aloja `PartyManager`, pero este se marca persistente con `DontDestroyOnLoad`; hay que decidir si debe vivir desde el inicio de la partida o construirse/recibir datos al iniciar el combate.

## 6. Diferencia entre diseño documentado y código

El documento [`Plan_inicio_y_fin_del_combate.md`](Plan_inicio_y_fin_del_combate.md) propone cargar `CombatZone` aditivamente, mantener Dungeon cargada y después descargar la zona de combate. Eso sigue siendo **diseño propuesto**; no es lo que hace hoy `GlobalSceneManager`, que carga en modo `Single`.

El documento también enumera correctamente la falta de ejecución de acciones, vida/derrotas, asignación visual y retorno. Este mapa concreta además las conexiones que no aparecen: `StartCombat`, `ChangeParty`, `ProcessTurn`, fábricas y cálculo de daño no tienen llamadores encontrados.

## 7. Puntos de unión sugeridos para el MVP sin elementos

1. **Entrada:** fijar un único punto de entrada de encuentro. Separar carga de escena (servicio global) de preparación de equipos/combate (servicio local a `CombatZone`). Antes de crear otro coordinador, decidir si `EventSystem` se adapta o se divide.
2. **Datos de sesión:** pasar identificadores/definiciones de aliados y enemigos; construir `CombatUnit` al entrar. No transportar referencias visuales de objetos que pertenezcan a Dungeon si se va a descargar esa escena.
3. **Actor:** resolver cómo la unidad jugable recibe su acción (selección del jugador) y cómo el enemigo genera la suya (`ITurnAgent`).
4. **Golpe mínimo:** resolver `TurnAction.Attack`, validar objetivo, aplicar daño básico a vida y emitir derrota al llegar a cero. Mantener elemental/reacciones fuera de este paso.
5. **Presentación:** asignar `VisualRepresentation` y posiciones desde una disposición de arena, sin que la UI sea la fuente de reglas.
6. **Automatización posterior:** crear datos de encuentro/oleadas y repertorio de NPCs; el generador WFC puede señalar la sala/encuentro, pero no conviene mezclar esa responsabilidad con solver o builder.

## 8. Prioridades de verificación antes de implementar

- Habilitar `CombatZone` en Build Settings cuando se conecte la transición.
- Decidir carga aditiva frente a Single. Si se conserva Dungeon, implementar pausa/reactivación explícita de movimiento, sensores, cámara y otros sistemas.
- Definir quién mantiene la party entre escenas y en qué momento se llama a `ChangeParty()`.
- Resolver personaje visual ↔ `CharacterView` ↔ `Character` ↔ `CombatUnit`.
- Añadir una API de vida/daño/derrota y comprobar que el `DamageManager` no tiene contradicciones de escala/resistencia antes de usarlo.
- Definir el desempate de AV y qué ocurre si una unidad no tiene agente/objetivo.
- Mantener explícita la diferencia entre scripts activos, datos de diseño y propuestas; las ideas futuras de elementos y reacciones quedan fuera del MVP.

## 9. Estado del contenido

- **Comprobado en código/archivos:** los roles y enlaces señalados en secciones 2–5.
- **Diseño ya propuesto en documentos:** transición aditiva, resultado/retorno y futuro de oleadas en `Plan_inicio_y_fin_del_combate.md`.
- **Pendiente de decisión:** punto de entrada definitivo, propietario de la sesión/party, forma de carga de escena y detalles del protocolo de datos.
- **Fuera del MVP:** elementos, reacciones, estados complejos, inventario, balance, habilidades completas y repertorio final de enemigos.

## 10. Avance de la fase 1: solicitud de encuentro

- `EventSystem.RequestEncounter(string)` valida el identificador, registra la recepción y emite `EncounterRequested` para que otro sistema pueda suscribirse.
- `CombatEncounterTestSender` es un emisor temporal separado en la jerarquía de `CombatZone`. Tiene su referencia al receptor y el comando de Inspector **Fase 1 → Enviar solicitud de encuentro**.
- **Verificación en Unity:** el proyecto compiló y al ejecutar el comando se registró `EventSystem recibió la solicitud de encuentro 'PruebaFase1'.` en la consola.
- Esta prueba solo comprueba el paso emisor → receptor. No envía una party ni enemigos, no crea el `CombatDirector`, no carga otra escena y no usa todavía un `InteractionSensor`.
- `EventSystem.StartCombat()` ahora valida sus referencias y busca `CombatDirector` dentro de los hijos del prefab, que es donde está colocado en `CombatSystem.prefab`. Esta ruta se ha preparado, pero todavía no se prueba como flujo de combate porque la `actualParty` de `CombatZone` está vacía y no se han construido oleadas de enemigos.
- **Criterio para cerrar la fase:** conservar una solicitud válida que llega una sola vez al receptor y que se pueda distinguir de una solicitud vacía/inválida. **Siguiente fase:** decidir y transportar los datos mínimos del encuentro (aliados y enemigos).

## 11. Avance de la fase 2: preparar y entregar los datos

- `CombatEncounterDefinition` es un `ScriptableObject` creado desde **Create > Combat > Encounter Definition**. En el Inspector permite definir el ID y una secuencia de oleadas con referencias a `NPCData`.
- Cada `NPCData` se convierte en `CombatUnit` a través de `EnemyFactory`; las claves repetidas en una oleada reciben un sufijo (`Goblin`, `Goblin_2`, etc.). Se comprueban nombre, raza, clase y que cada unidad pueda construirse.
- `PartyManager.TryGetCombatUnits()` valida y devuelve la party preparada. `actualParty` se puede llenar en el Inspector y el manager intenta registrarla en `Awake`; también sigue disponible `ChangeParty()` para un futuro selector/guardado.
- `EventSystem.StartCombat(CombatEncounterDefinition)` recibe la definición, solicita el encuentro, obtiene aliados, construye las oleadas y busca `CombatDirector` dentro del prefab de combate.
- `CombatDirector.ReceiveEncounter()` valida ambos equipos antes de registrarlos, guarda las oleadas y expone el ID y los recuentos recibidos. Rechaza inicializaciones duplicadas o datos incompletos. No ejecuta `ProcessTurn()`.
- En `CombatEncounterTestSender` se añadió el campo `Encounter Definition` y el comando de Inspector **Fase 2 → Preparar encuentro y entregar datos**. El comando anterior de fase 1 se mantiene.
- **Compilación en Unity:** el último ciclo de compilación terminó con `Tundra build success`; no aparecieron errores C#. Continúan dos avisos ajenos a esta fase: el campo `_name` duplicado en `Goblin` y una API obsoleta en un ejemplo de LeanTween.
- **Bloqueo para validar una transferencia real:** la party de `CombatZone` sigue vacía. No hay llamadas de proyecto a `ChangeParty()` ni a `CharacterView.SetCharacter()`, por lo que ningún personaje aliado válido llega a `PartyManager`. Tampoco hay assets `NPCData`/encuentro preparados. No se asignaron personajes ni estadísticas inventadas para forzar la prueba.
- Al preparar un encuentro desde el emisor, el Inspector debe tener asignados `EventSystem` y `CombatEncounterDefinition`; el asset debe tener oleadas con NPCs completos, y `PartyManager` una party con `CharacterView` ya inicializados. Hasta completar esa última dependencia, la validación debe detenerse con un mensaje claro de party vacía.
- **Límite de esta fase:** se define, valida y entrega el paquete de equipos al director. No carga `CombatZone` como escena, no crea representaciones visuales, no toma turnos y no resuelve acciones ni daño.
- **Siguiente trabajo necesario:** establecer cómo el selector/estado del jugador crea los objetos `Character`, inicializa `CharacterView` y llama a `ChangeParty()`. Después se puede configurar un encuentro de prueba real y verificar los recuentos recibidos desde el Inspector.

## 12. Revisión de CombatZone y modo de depuración

- En la escena actual hay un objeto raíz `Enemy`, pero su componente es solo `Transform`. Agrupa un objeto `Party` de presentación y un `PartyManager`; no contiene todavía una lista de enemigos de combate ni enlaza unidades con el director.
- Se detectan dos objetos con `PartyManager`: uno en el grupo principal y otro bajo `Enemy`. Ambos tienen `actualParty` vacío. Como usan un singleton, el segundo se destruirá al iniciar si el primero ya estableció `Instance`; conviene dejar un solo propietario de la party.
- El `EventSystem` que usa `CombatEncounterTestSender` es una instancia del prefab `Assets/Prefabs/System/EventSystem.prefab`; el `EventSystem` UI de Unity es otro componente distinto.
- Se añadió el bool `debugMode` al `EventSystem` (activado inicialmente en el prefab). Esa única opción se propaga al `CombatDirector` y controla los logs de solicitud, nombres de equipos/oleadas, registro de unidades, actor y decisión propuesta, bajas y resultado. Los errores y avisos de configuración se mantienen visibles aunque debug esté apagado.
- Las decisiones siguen siendo solo propuestas: `CombatDirector.ProcessTurn()` registra la acción, pero no la ejecuta. No encontré una llamada activa a `ProcessTurn()`, de modo que la parte de logs de turnos aparecerá cuando se conecte el avance de la cola.
- La fase de transferencia continúa sin una prueba integral: `actualParty` está vacía y no se encontró ningún uso de `CharacterView.SetCharacter()` ni de `PartyManager.ChangeParty()`. El grupo `Enemy` de la escena no reemplaza `CombatEncounterDefinition` ni las unidades `CombatUnit`.

## 13. Catálogo de enemigos por mundo y región

- El módulo está en `Assets/Script/Logic/CombatLogic/Catalog/EnemyCatalog.cs` y su asset en `Assets/Data/Combat/Catalog/EnemyCatalog.asset`.
- El asset contiene enemigos Comunes y de World 1, World 2 y World 3. La distribución actual de la captura se ha asignado provisionalmente como Slimes → Comunes, Forest → World 1, Frozen → World 2 y Castle → World 3; se puede reorganizar en el Inspector.
- Cada ficha conserva el nombre, región, referencia a su asset `NPCData`, `Objetos`, `CD` como texto literal y una lista `Obj`. `CD` no se interpreta ni transforma porque su significado aún no se ha definido.
- `GetEnemiesForWorld(world)` combina los comunes con el mundo elegido, `GetEnemiesByRegion(region)` filtra por bioma, `GetAllEnemies()` devuelve todas las fichas y `GetCombatDataForWorld()` devuelve solo los NPCData completos.
- `Assets/Data/Combat/Catalog/NPCData/` contiene un asset `NPCData` por cada uno de los 14 enemigos. Por ahora solo tienen nombre y nivel base 1; raza, clase y arma siguen sin asignar. `TrueNeutral` es un alineamiento provisional para la ficha, no una decisión de diseño.
- `GetCombatDataForWorld()` omite NPCData incompletos hasta que tengan nombre, raza y clase; así no se pasan por error a la fábrica actual de encuentros.
