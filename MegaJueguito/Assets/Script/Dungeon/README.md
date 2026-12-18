# Dungeon: generación WFC

## Flujo activo en la escena

La escena `Dungeon` contiene el prefab `Dungeon Generator`, el jugador y la UI compartida. `GlobalSceneManager` se crea automáticamente al iniciar el juego y conserva el fundido entre escenas. Al iniciar Play Mode, `WfcDungeonGenerator.Start()` genera automáticamente el primer piso.

1. `WfcRoomCatalog` reconoce las familias y prefabs y valida los datos.
2. `WfcDungeonDirector` pasa las opciones y parámetros a `WfcSolver`, que elige inicio y final, propaga compatibilidad de puertas y paredes y valida conectividad y distancias.
3. `WfcDungeonBuilder` construye las salas bajo un nodo temporal, refresca su `RoomInfo` y limpia destinos TP heredados.
4. `WfcDungeonGenerator` pide a `RoomConnectionSupervisor` que valide y conecte los teletransportes contiguos (Este-Oeste y Norte-Sur). Solo después sustituye el piso anterior y coloca al jugador.
5. La salida de la sala final escucha `DungeonMovement/Interact`. `GlobalSceneManager` cubre la pantalla, se genera un piso nuevo y `ExplorationUI` actualiza el indicador.

## Reconocimiento del catálogo

`WfcRoomCatalog.TryBuildOptions()` recorre el catálogo una vez, valida cada familia y devuelve las opciones que usan el solver y el constructor. Cada opción guarda una clave única basada en el nombre del prefab, una máscara booleana `[Norte, Este, Sur, Oeste]`, el prefab, el peso, las reglas de su familia y una copia de las reglas de encuentros que lee desde `RoomInfo`. Los nombres repetidos reciben sufijos (`_2`, `_3`, ...).

Las orientaciones se leen desde los `RoomTeleport` activos que registra `RoomInfo.GetActiveTeleports()`. Si Unity no resuelve los componentes heredados al consultar el asset, el catálogo inspecciona una instancia temporal del prefab y la destruye al terminar. Comprueba también el vínculo entre `RoomInfo` y `TpController`, que exista un único TP por orientación y que cada TP tenga `InteractionSensor`. Cada variante conserva su propia máscara, aunque difiera de las otras de su familia.

`maxInstances = 0` significa sin límite. Un valor mayor limita el número total de salas de esa familia, sumando sus variantes. El solver aplica este tope durante la propagación. El peso total de la familia se divide entre sus variantes.

## Fases y conexión entre scripts

El Inspector configura las dos primeras fases. Las dos siguientes se ejecutan como pasos internos llamados por el coordinador; no requieren añadir componentes manualmente a la escena.

1. **Reconocimiento — `WfcRoomCatalog`:** lee familias, prefabs, pesos, topes y banderas de inicio/final; obtiene las orientaciones de TP de `RoomInfo`. Devuelve opciones validadas y máscaras por prefab. No crea salas.
2. **Dirección — `WfcDungeonDirector` y `WfcSolver`:** reciben esas opciones y los parámetros del piso que expone `WfcDungeonGenerator` en el Inspector. Resuelven la cuadrícula, la conectividad y la distancia al final y devuelven un `WfcSolution` sin instanciar objetos.
3. **Construcción — `WfcDungeonBuilder`:** recibe la solución, calcula el espacio a partir de los prefabs, crea un piso temporal y devuelve la matriz de `RoomInfo` y los centros de sala. Limpia destinos heredados.
4. **Enlace y publicación — `RoomConnectionSupervisor`, coordinado por `WfcDungeonGenerator`:** valida todos los pares Este-Oeste y Norte-Sur antes de asignar destinos. Si el catálogo, la solución, la construcción o los enlaces fallan, se descarta el piso temporal y se conserva el anterior. Tras validar, el coordinador cambia la raíz activa y coloca al jugador.

`WfcDungeonGenerator` es la fachada de escena: conserva los valores del Inspector, invoca las cuatro fases en orden y gestiona las transiciones de piso. El flujo es `Catálogo → Director/Solver → Constructor → Supervisor → publicar piso`.

## Configuración actual

- Cuadrícula: `5 x 5`.
- Inicio: celda central.
- Distancia del final desde el inicio: entre `3` y `12` conexiones de puerta.
- Separación entre celdas: `32` unidades en X y `32` en Y, además del tamaño de la sala más grande del catálogo.
- Intentos máximos de resolución: `10000` en la escena actual (`Dungeon`). El solver suele encontrar una solución antes; el valor es un límite de reintentos, no un número de ejecuciones fijo.
- Semilla inicial: `12345`; el índice aumenta al regenerar para cambiar el mapa.
- La opción vacía permite que una celda no genere sala. Actualmente no hay un mínimo/máximo de salas ocupadas.
- El catálogo enlazado usa `sala_v2`: una sala inicial (`Room start prueba`), ocho variantes normales de `RoomType` y cuatro variantes finales (`RoomFinal`). Los pesos de familia son `1`, `3` y `1`, respectivamente; `maxInstances = 0` no limita la cantidad.
- `Room start prueba` es provisional. La sala inicial definitiva debe definir también la vuelta a Aetherion y el inicio del combate antes de retirar la provisional.

## Responsabilidades

- `WfcDungeonGenerator`: coordina las fases, conserva configuración del Inspector, gestiona transiciones y posiciona al jugador.
- `WfcRoomCatalog`: variantes, peso, permisos de inicio/final y lectura de orientaciones desde `RoomInfo`.
- `WfcDungeonDirector` y `WfcSolver`: restricciones, colapso WFC, conectividad y distancia al final; devuelven `WfcSolution`.
- `WfcDungeonBuilder`: mide e instancia salas en un nodo temporal, refresca `RoomInfo` y devuelve centros y referencias por celda.
- `RoomInfo` y `TpController`: identidad de sala y consulta de sus teletransportes.
- `RoomInfo.EnemyRules` y `WfcRoomEnemyRules`: indica si la sala admite encuentros y qué `CombatEncounterDefinition` pueden elegirse. `WfcRoomOption` conserva una copia para que el Director pueda consumirla en una fase futura.
- `RoomConnectionSupervisor`: valida todos los enlaces WFC antes de asignar destinos; también contiene una herramienta de conexiones manuales para otros mapas.
- `RoomTeleport`: traslado entre salas, bloqueo de movimiento y ajuste del punto de llegada.
- `Logic/Interact/DungeonFloorExit`: interacción con la salida final y solicitud de un nuevo piso.
- `GlobalSceneManager`: instancia persistente que centraliza cargas de escena y el fundido compartido.
- `ExplorationUI`: controlador compartido con contexto Plaza o Dungeon.

## Organización de scripts

```text
Assets/Script/
├─ Dungeon/
│  ├─ README.md                       Documentación de generación e integración
│  └─ Generator/
│     ├─ WfcRoomCatalog.cs             Reconocimiento y validación
│     ├─ WfcDungeonDirector.cs          Parámetros de generación
│     ├─ WfcSolver.cs                  Resolución lógica WFC
│     ├─ WfcDungeonBuilder.cs           Instanciación de salas
│     ├─ WfcDungeonGenerator.cs         Coordinador y transiciones
│     └─ Editor/WfcDungeonGeneratorEditor.cs
├─ Logic/Interact/InteractionSensor.cs       Estado y eventos de interacción
├─ Logic/Interact/InteractionDetector2D.cs   Formas 2D y relé de triggers
├─ Logic/Interact/InteractionDetector3D.cs   Formas 3D y relé de triggers
├─ Logic/Interact/DungeonFloorExit.cs        Interacción de salida y avance de piso
├─ Logic/Teletrasportation/RoomConnectionSupervisor.cs  Validación y enlace de TP
└─ UI/ExplorationUI.cs                HUD compartido de Plaza y Dungeon
```

Se retiraron los scripts del prototipo anterior porque no estaban conectados al WFC ni tenian referencias desde escenas, prefabs o scripts. Los sistemas de teletransporte (`RoomInfo`, `RoomTeleport`, `RoomConnectionSupervisor`, `TpController`) permanecen en `Logic/Teletrasportation` y son dependencias compartidas.

## Actualización: interacción universal

La interacción separa el estado (`InteractionSensor`) de la física (`InteractionDetector2D` o `InteractionDetector3D`). Los detectores pueden configurar círculo, rectángulo/cuadrado y elipse en 2D, o esfera, caja y cápsula en 3D. `RoomTeleport`, `RoomConnectionSupervisor`, `DungeonFloorExit` y `WfcRoomCatalog` usan el sensor común. `TeleportContactState` ya no forma parte del flujo: el sensor consulta contactos con `IsInside(actor)` y bloquea la puerta de llegada hasta que el actor salga.

La migración conserva los GUID de los componentes anteriores (`InteractionSensor2D` y `InteractionArea2D`) mediante sus archivos `.meta` renombrados. No crear componentes sustitutos en los prefabs: hacerlo rompería los eventos y valores serializados. `Interaction Tp Exit` puede adoptar el collider trigger ya presente; revisa que `Manage Colliders` quede desactivado cuando se use ese collider existente.

### Fases de actualización y optimización

1. **Actualizar compatibilidad — completada en código:** migrar sensor, detector 2D y dependencias de teletransporte/catálogo; añadir detector 3D; retirar `TeleportContactState`.
2. **Actualizar configuración — completada en documentación/catálogo:** registrar la composición actual `sala_v2`, el sensor universal y las notas de integración.
3. **Importar y compilar en Unity — completada:** el Editor importó los cambios y compiló los scripts sin errores C#. Queda una advertencia preexistente en un ejemplo de LeanTween. La revisión de eventos serializados y las pruebas funcionales siguen pendientes.
4. **Validar interacciones en Play Mode — pendiente:** probar entrada/salida 2D, varios colliders, retorno por puerta gemela, salida de piso y distancia desde TP; en Plaza, confirmar que Warrior muestra el botón al entrar en su área 3D y que `SceneTransitionInteractor` solicita Dungeon al gestor global al pulsar `Interact`.
5. **Factorizar lógica repetida — propuesta:** crear `SideUtil` reutilizando `TeleportOrientation` (sin cambiar su orden serializado); luego `ActorMover`, `ActorControlLock`, `ScreenTransition` con host persistente y una referencia cacheada al jugador. Evaluar `SceneSingleton<T>` solo para servicios realmente únicos; conservar `ItemDatabase` como asset si su ciclo de vida actual basta.
6. **Optimizar con mediciones — pendiente:** tras validar las mecánicas, perfilar generación WFC y triggers antes de ajustar `maxAttempts`, la limpieza de contactos o la gestión de colliders. Comparar tiempos, allocations y resultado con la misma escena y semilla.

La importación y compilación terminaron; la validación funcional sigue pendiente. La fase 4 cierra la actualización funcional. La factorización y optimización son fases posteriores; los cambios de rendimiento requieren mediciones comparables.

## Límites actuales

- El generador reconoce qué encuentros permite cada sala, pero todavía no selecciona encuentros ni instancia enemigos. El futuro Director debe consumir `WfcRoomOption.EnemyRules` y aplicar las reglas de contenido.
- Todas las salas conservan su orientación de prefab; las variantes rotadas deben añadirse por separado al catálogo.
- La salida crea otro piso y reemplaza el conjunto de salas generado anteriormente.
- `GlobalSceneManager` se crea una sola vez por sesión y conserva su Canvas de fundido; las escenas no necesitan un Canvas de transición propio.
- En Unity 6.0.68f1, una recarga inicial del dominio registró excepciones internas del Inspector (`GameObjectInspector` y `TransformInspector`, objeto nulo), sin stack trace de scripts del juego. Se reconstruyó el estado del Inspector alternando su bloqueo y dejándolo desbloqueado. Las pruebas siguientes quedaron con `0` errores y `0` advertencias; la generación y regeneración WFC completaron correctamente.
