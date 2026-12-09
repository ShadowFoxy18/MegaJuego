# Actualización de interacción universal y fases de trabajo

**Fecha:** 9 de diciembre de 2026  
**Proyecto:** Aetherion / MegaJueguito  
**Estado:** migración integrada e importada; validación funcional pendiente.

## Cambio integrado

- `InteractionSensor` mantiene el estado de actores, eventos y bloqueo hasta salir, sin depender de la física 2D o 3D.
- `InteractionDetector2D` configura círculo/elipse, cuadrado o rectángulo y reenvía eventos 2D.
- `InteractionDetector3D` configura esfera, caja o cápsula y reenvía eventos 3D.
- `RoomTeleport`, `RoomConnectionSupervisor`, `DungeonFloorExit` y `WfcRoomCatalog` usan `InteractionSensor`.
- `RoomTeleport` consulta `sensor.IsInside(actor)`; se retiró `TeleportContactState`.
- En `Plaza`, `Warrior` ahora tiene un hijo `Interaction 3D` con `InteractionSensor` y un `InteractionDetector3D` de caja, alineado al centro y tamaño actuales del collider físico existente.
- `PlazaUI` consulta el sensor solo para mostrar/ocultar el botón. El nuevo `IrALaDungeon`, añadido al objeto `Warrior`, usa el mismo sensor, `Player.inputactions` y `DungeonMovement/Interact` para cargar `Dungeon`; el collider físico permanece sólido.
- Los archivos `.meta` de `InteractionSensor2D` y `InteractionArea2D` se conservaron al renombrar los scripts, para mantener los GUID que usan los prefabs y escenas.
- Se reforzó la finalización de la corrutina de teletransporte: restaura los scripts de movimiento y libera el bloqueo global aunque la transición termine antes de tiempo.
- El README WFC ahora describe el catálogo conectado a `sala_v2` y las fases de actualización/validación.

## Fases actualizadas

| Fase | Estado | Criterio de cierre |
|---|---|---|
| 1. Migración del núcleo de interacción | Integrada | Sensor común, detectores 2D/3D y dependencias migradas; GUID anteriores conservados. |
| 2. Actualización del catálogo y documentación | Integrada | El catálogo y README corresponden a `sala_v2`; queda identificada la sala inicial provisional. |
| 3. Reimportación y compilación en Unity | Completada | Unity importó y compiló los scripts sin errores C#. El log muestra dos advertencias ajenas a esta migración: `Goblin._name` oculta el campo base y un ejemplo de LeanTween usa `FindObjectsOfType` obsoleto. |
| 4. Integración de Warrior en Plaza 3D | Integrada en escena y código | La zona trigger está separada del collider sólido. `PlazaUI` muestra el botón al entrar; `IrALaDungeon` carga Dungeon al pulsar Interact. Probar en Play Mode. |
| 5. Validación funcional 2D y 3D | Pendiente | Revisar enlaces del Inspector; probar varios colliders, retorno por puerta gemela, salida de piso, distancia desde TP y el flujo de Warrior en Plaza. |
| 6. Factorización de lógica repetida | Propuesta para planificar | Introducir utilidades compartidas en orden, preservando estados del actor y serialización de lados. |
| 7. Optimización de rendimiento | Pendiente | Registrar tiempos, allocations y coste de triggers antes de ajustar solver o limpieza de contactos; comparar después con la misma escena y semilla. |

## Verificaciones pendientes en Unity

1. Revisar `Interaction TpA`, `TpPool` e `Interaction Tp Exit`: confirmar que eventos, forma y dimensiones siguen serializados. En `Interaction Tp Exit`, conservar su collider existente con `Manage Colliders` desactivado si corresponde.
2. En `Dungeon`, probar una puerta con un actor que tenga varios colliders; comprobar que no se emiten salidas prematuras ni se produce un bucle al volver por la puerta gemela.
3. Probar la salida de piso con `DungeonMovement/Interact` y verificar que una transición interrumpida no deja al jugador bloqueado.
4. En `Plaza`, probar Warrior: entrar en el volumen, verificar que aparece el botón y que `IrALaDungeon` carga Dungeon al pulsar Interact; confirmar que el collider sólido sigue bloqueando el paso.
5. Revisar la sala inicial provisional `Room start prueba` y decidir cuándo sustituirla por la sala con retorno a Aetherion e inicio de combate.

## Optimización

Las cinco duplicaciones detectadas son primero un tema de mantenimiento y consistencia; extraerlas no garantiza que el juego vaya más rápido. Se propone esta secuencia para reducir riesgo y revisar cada cambio por separado:

| Orden | Herramienta propuesta | Código que generaliza | Decisiones y cautelas |
|---|---|---|---|
| 1 | `SideUtil` sobre `TeleportOrientation` | Tablas de dirección, lado opuesto y máscara en `WfcSolver`, `WfcRoomCatalog`, `RoomConnectionSupervisor`, `RoomTeleport` y el detector 2D. | Reutilizar el enum existente en lugar de introducir otro duplicado. Mantener el orden serializado Norte=0, Este=1, Sur=2, Oeste=3. Centralizar delta de cuadrícula, opuesto y bit de máscara; la orientación local de la sala se transforma a mundo en el punto de uso. |
| 2 | `ActorMover.PlaceAt(actor, posición)` | Traslado y reinicio de velocidades en `RoomTeleport` y `WfcDungeonGenerator.MovePlayerToStart`. | Acordar si se reposiciona solo el Rigidbody raíz o también cuerpos hijos; el comportamiento actual difiere. Sincronizar la física 2D/3D solo para los cuerpos que corresponda. |
| 3 | `ActorControlLock` | Guardar/desactivar/restaurar `MovementBehavior` durante TP y cambio de piso. | Usar leases/referencias contadas; guardar el estado original una sola vez y restaurarlo al liberar el último lease. Limpiar leases si se destruye el actor. |
| 4 | `ScreenTransition` | Fundido, pausa, acción y exclusión mutua de TP/cambio de piso. | Construirlo sobre `ActorControlLock`. Debe correr desde un host persistente (`GlobalTpObjs` o servicio persistente), no desde la sala que se destruye. Liberar el bloqueo y aclarar pantalla en rutas de fallo/cancelación. |
| 5 | `PlayerRef` y acceso a servicios | Búsquedas repetidas por tag/escena e instancias de `GlobalTpObjs`, `PartyManager`, `LocalizationManager`, `ItemDatabase`. | Empezar por una referencia de jugador con caché e invalidación al cambiar/destruir escena. Usar `SceneSingleton<T>` solo para servicios realmente únicos. `ItemDatabase` es un `ScriptableObject` de Resources y no necesariamente debe entrar en un localizador genérico. |

No se cambia el límite de `maxAttempts` ni la lógica WFC como parte de esta migración. El valor actual de 10.000 es un techo de reintentos, no un número fijo de ejecuciones. Después de validar las mecánicas, perfilar una generación representativa y registrar semilla, tiempo, allocations y resultado; optimizar solo los costes identificados. Para interacción, medir triggers y limpieza de contactos con varios actores antes de modificar su frecuencia.

La fase de factorizar debe entregar compilación y pruebas de regresión por herramienta; la de rendimiento debe comparar mediciones antes/después con la misma escena, semilla y equipo.

## Alcance de la revisión

La integración se hizo sobre el commit `dd86c65` (`main` coincide con `origin/main`). Se mantuvieron intactos los cambios locales preexistentes en Player, Dungeon, CombatZone y las render textures. Unity compiló los scripts, pero el juego todavía no se ha probado en Play Mode.
