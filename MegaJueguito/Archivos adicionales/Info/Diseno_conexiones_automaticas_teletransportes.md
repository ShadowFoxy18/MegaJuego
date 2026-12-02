# Diseño: conexiones automáticas entre teletransportes

**Estado:** propuesta de diseño; todavía no implementada  
**Fecha:** 29 de noviembre de 2026  
**Ámbito:** salas generadas de la mazmorra/torre

> **Actualización de implementación (2 de diciembre de 2026):** `RoomInfo` ahora incluye el campo configurable `Distance From Teleport` (distancia desde el punto de llegada hacia el interior de la sala). `RoomTeleport` consulta la orientación del portal de destino y aplica ese desplazamiento usando la orientación cardinal transformada por la raíz de la sala. El valor inicial es 1,5 unidades y se puede ajustar por sala; establecerlo en 0 conserva la llegada al punto original. Esta mejora de posición de llegada no implementa por sí sola el emparejamiento automático de portales WFC descrito en este documento.

## Objetivo

Al generarse un piso, las salas no conocen de antemano qué otra sala quedará a su lado. Por eso los destinos de los teletransportes no deben enlazarse a mano en cada prefab. Un supervisor debe recibir el mapa generado, averiguar qué salas son contiguas y enlazar automáticamente sus teletransportes compatibles.

Las conexiones válidas son únicamente:

| Lado de la sala A | Lado opuesto requerido en la sala B |
| --- | --- |
| Norte | Sur |
| Este | Oeste |

## Revisión de la implementación actual

- [`RoomTeleport.cs`](../../Assets/Script/Logic/Teletrasportation/RoomTeleport.cs) realiza el fundido, detiene temporalmente los scripts de movimiento, mueve al actor al `destination`, sincroniza la física y evita una reactivación inmediata si se le asigna el sensor de llegada.
- Actualmente `destination` y `destinationInteractionSensor` son referencias serializadas que se asignan desde el Inspector. El componente no tiene orientación ni búsqueda automática de una sala vecina.
- El prefab [`ParejasTp.prefab`](../../Assets/Prefabs/ParejasTp.prefab) es una pareja de ejemplo enlazada manualmente. No demuestra todavía el emparejamiento de salas generadas.
- [`DungeonGrid.cs`](../../Assets/Script/Dungeon/DungeonGrid.cs) conoce vecinos ortogonales de una cuadrícula: `+X` es Este, `-X` Oeste, `+Y` Norte y `-Y` Sur.
- [`DungeonLayout.cs`](../../Assets/Script/Dungeon/DungeonLayout.cs) ya tiene un modelo de ubicación que incluye posición de cuadrícula e instancia de sala, útil como contrato entre generación y conexión.
- El estado actual del WFC es parcial: [`WfcRoomCatalog.cs`](../../Assets/Script/Dungeon/WfcRoomCatalog.cs) describe piezas y lados abiertos, pero no hay todavía un solver/instanciador WFC que entregue el mapa completo al supervisor. Además, [`Assets/Script/Dungeon/README.md`](../../Assets/Script/Dungeon/README.md) indica que `DungeonGenerator` y `DungeonGrid` son del prototipo anterior.

**Consecuencia:** el supervisor depende de que el futuro generador entregue una representación final y estable de las salas instanciadas y sus coordenadas. No conviene que intente deducir adyacencias leyendo posiciones físicas de los prefabs en el mundo.

## Modelo propuesto

### Orientación del teletransporte

Añadir una orientación cardinal al componente de teletransporte:

```text
TeleportOrientation
- North
- East
- South
- West
```

La orientación identifica el lado de la sala donde está ese acceso. Debe acordarse si el valor se interpreta respecto a la sala (local) o respecto a la cuadrícula (global). Se recomienda que sea **local a la sala**, y que el generador la convierta a orientación de cuadrícula si rota una sala. En la primera versión, si las salas conservan la orientación fija que indica la documentación del catálogo WFC, puede bastar con configurar cada acceso según esa orientación fija.

### Supervisor de conexiones

Crear un gestor/supervisor por mazmorra o piso generado —no confundirlo con `GlobalTpObjs`, que gestiona el fundido global—. El supervisor recibe el resultado completo del generador y:

1. Recorre cada instancia de sala del mapa.
2. Recoge los `RoomTeleport` que pertenecen a esa instancia, sin incluir objetos ajenos al piso.
3. Consulta la coordenada de cuadrícula de la sala y comprueba sus cuatro vecinos ortogonales.
4. Busca el acceso del lado compartido y el acceso opuesto de la sala vecina.
5. Asigna en ambos sentidos el destino y el sensor correspondiente.
6. Registra los enlaces válidos y los problemas de configuración.

El enlace se configura tras instanciar todas las salas. Los teletransportes pueden registrarse al crearse, pero no deben resolver destinos hasta que el mapa del piso esté completo.

### Jerarquía por sala propuesta

La jerarquía que se está preparando en la escena encaja con esta separación:

```text
Room (raíz de la sala)
├── RoomController                 [metadatos de esta instancia de sala]
└── TP Controller (Empty)          [registro local de accesos]
    ├── Teleport North             [RoomTeleport]
    ├── Teleport East              [RoomTeleport]
    └── ...
```

- El `TP Controller` de cada sala mantiene la colección de los `RoomTeleport` que le pertenecen y puede exponer cuántos hay. Es mejor calcular el número a partir de esa colección que guardar un contador manual, para que no se desincronice al añadir o quitar un acceso del prefab.
- El script de `Room` conoce la instancia concreta, su posición en la cuadrícula y su referencia al `TP Controller`. La posición de cuadrícula debe inyectarla el generador al crear cada sala; no se debe inferir comparando posiciones mundiales aproximadas.
- El supervisor de piso sigue siendo necesario para comparar los datos de distintas salas y enlazar salas vecinas. Un controlador local sabe qué accesos hay dentro de su sala, pero por sí solo no sabe cuál es la sala contigua del mapa generado.
- Los destinos no se configuran a mano en esos scripts de prefab. El supervisor los asigna cuando ya tiene todas las salas y sus coordenadas.

### Responsabilidades

| Pieza | Responsabilidad propuesta |
| --- | --- |
| `RoomTeleport` | Conservar orientación, sensor local y punto de llegada; ejecutar la transición al destino que el supervisor le asignó. No decide qué sala es vecina. |
| `RoomTeleportController` (Empty por sala) | Recoger los portales de esa sala y exponer su lista y cantidad. No decide conexiones con otras salas. |
| `DungeonRoomController` (raíz de sala) | Representar la instancia de sala, conservar su posición de cuadrícula y dar acceso al registro local de portales. |
| Supervisor de enlaces del piso | Conocer el mapa, emparejar accesos compatibles entre salas, asignar referencias y validar enlaces. |
| Generador de mazmorra | Entregar coordenadas, instancias de sala y lados transitables del mapa final. |
| `GlobalTpObjs` | Seguir gestionando únicamente el fundido; no resolver topología ni emparejar destinos. |

En salas generadas, el destino serializado del prefab debe quedar vacío o ser sustituido por la conexión calculada en ejecución. El prefab no debe conservar un enlace de prueba que pueda mandar al jugador a otra instancia.

## Flujo de generación y conexión

```mermaid
flowchart TD
    A[Generar mapa lógico del piso] --> B[Instanciar todas las salas]
    B --> C[RoomController recibe la coordenada de cada instancia]
    C --> D[TP Controller recoge los portales de su sala]
    D --> E[Supervisor recibe todas las salas y sus registros]
    E --> F[Consulta salas vecinas en la cuadrícula]
    F --> G{Hay acceso en ambos lados opuestos?}
    G -- Sí --> H[Enlaza destino y sensor en ambos sentidos]
    G -- No --> I[Deja el acceso sin enlace y registra diagnóstico]
    H --> J[Validación final del piso]
    I --> J
```

## Regla de emparejamiento

Para cada sala situada en `(x, y)`, el supervisor solo consulta:

- Norte: `(x, y + 1)` y busca Sur en la vecina.
- Este: `(x + 1, y)` y busca Oeste en la vecina.
- Sur: `(x, y - 1)` y busca Norte en la vecina.
- Oeste: `(x - 1, y)` y busca Este en la vecina.

Puede procesar solo Norte y Este para evitar calcular cada pareja dos veces. La regla de fondo debe seguir siendo simétrica: cada enlace A→B también configura B→A. Una sala no se conecta con otra solo por estar cerca en el mundo; deben ser vecinas según la cuadrícula generada y ambos lados deben permitir el paso.

Si el mapa generado contiene una puerta/conexión entre dos salas pero falta uno de los teletransportes esperados, eso es un error de configuración del prefab o del generador. El supervisor no debe enlazar un portal de otro lado como sustituto.

## Punto de llegada y prevención de retorno inmediato

El `RoomTeleport` actual lleva al actor al `Transform` de destino y usa `destinationInteractionSensor` para bloquear el sensor hasta que el actor salga de su área. El enlace automático debe preservar ese comportamiento y asignar también el sensor de destino; en `ParejasTp.prefab` esa referencia está actualmente vacía.

Conviene decidir si el propio transform del portal será siempre el punto de llegada o si cada acceso tendrá un hijo `ArrivalPoint`. Se recomienda un `ArrivalPoint` cuando el centro del trigger no sea un lugar seguro para aparecer. Su rotación debe establecer explícitamente hacia dónde queda mirando el actor al llegar.

El supervisor debe comprobar que cada enlace tiene un destino y un sensor de llegada válidos antes de iniciar el piso. Así se evitan errores tardíos al pulsar Interactuar.

## Validaciones y fallos

Al terminar de resolver el piso, el supervisor debería informar:

- Accesos enlazados correctamente.
- Accesos sin pareja porque la sala vecina no existe o no tiene el lado opuesto.
- Accesos duplicados en el mismo lado, si la primera versión solo admite uno por lado.
- Enlaces que apunten fuera de la instancia del piso actual.
- Referencias de llegada o sensores ausentes.
- Enlaces no recíprocos.

Un acceso no enlazado debe quedar inactivo o claramente inutilizable. No debe conservar un destino viejo por defecto. Para prototipos de salas fijas se puede mantener un modo manual explícito, separado del modo generado; la torre generada debe usar el supervisor.

## Decisiones que conviene cerrar antes de programar

1. **Una salida por lado o varias:** se recomienda empezar con máximo un teletransporte por lado de sala. Si se necesitan varios en el mismo lado, habrá que añadir un identificador de ranura/puerta para emparejar cada pareja sin ambigüedad.
2. **Sistema de orientación:** confirmar orientación local a la sala y conversión por rotación, o usar orientación de cuadrícula directamente. No mezclar ambas convenciones.
3. **Compatibilidad con WFC:** determinar si WFC rota instancias o usa prefabs separados por orientación. El README actual propone piezas con orientación fija.
4. **Acceso abierto sin teletransporte:** decidir si es imposible por diseño o si las puertas y los teletransportes pueden existir de forma independiente.
5. **Llegada:** confirmar si se usa el transform del portal o un hijo `ArrivalPoint`, y cómo debe orientarse el actor al aparecer.
6. **Pisos y regeneración:** el supervisor debe vivir lo mismo que el mapa de ese piso y limpiar referencias al destruirlo/regenerarlo. No debe enlazar instancias de intentos o pisos anteriores.

## Plan de implementación por fases

1. **Contrato de orientación:** añadir el enum y documentar el significado cardinal/local sin alterar aún el fundido existente.
2. **Salida del generador:** completar la entrega de instancias y coordenadas en `DungeonLayout` (o el modelo final de WFC).
3. **Supervisor de una pareja:** recibir dos salas vecinas y validar Norte–Sur / Este–Oeste en ambos sentidos.
4. **Supervisor del piso:** recorrer el mapa completo, resolver todos los accesos y generar diagnósticos de configuración.
5. **Integración con `RoomTeleport`:** asignar destino y sensor en ejecución, respetando la rutina actual de fundido, bloqueo de movimiento y prevención de rebote.
6. **Validación de casos:** probar sala inicial, pasillo, bifurcación, acceso sin pareja, varias salidas del mismo lado, regeneración y regreso por el enlace inverso.

## Criterio de aceptación

En un piso generado al azar, el jugador puede atravesar cada conexión entre salas contiguas en los dos sentidos correctos; Norte solo enlaza con Sur y Este solo con Oeste. Ningún portal depende de una referencia manual a una sala futura y ningún enlace queda apuntando a una instancia antigua tras regenerar el mapa.
