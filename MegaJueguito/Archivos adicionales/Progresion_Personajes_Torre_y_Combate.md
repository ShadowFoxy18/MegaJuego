# Progresión de personajes, torre y combate

## Propósito

Documento de trabajo para reunir lo conversado sobre la progresión del juego. Sirve como base para futuras simulaciones y para trasladar decisiones al GDD cuando estén acordadas. Las cifras señaladas como provisionales no son valores finales de balance.

## Estructura de la progresión

El avance del personaje se construye mediante tres vías que actúan conjuntamente:

1. **Características:** definen el perfil de cada personaje y aumentan sus estadísticas base al subir de nivel.
2. **Equipamiento y conjuntos:** permiten cubrir carencias o potenciar las fortalezas del personaje. Al principio habrá pocas opciones; la variedad crecerá al avanzar por la torre.
3. **Rama de habilidades permanente:** se centra principalmente en tipos de ataque y movimientos. No aporta grandes cantidades de estadísticas directas; desbloquea mejores movimientos y aumenta sus multiplicadores de daño.

El DPS final de un personaje resulta de la combinación de las tres vías. Las características modifican los valores base, el equipo aporta estadísticas y efectos, y las habilidades determinan qué movimientos puede usar y con qué escalado. Aunque las fuentes de progresión se suman en el diseño, sus efectos pueden multiplicarse dentro de la fórmula de daño; por eso deben simularse juntas.

## Torre, niveles y desbloqueos narrativos

El nivel de los personajes está vinculado al progreso por la torre. Tanto el nivel inicial como la XP necesaria para subir de nivel son parámetros que habrá que ajustar mediante simulaciones.

La primera hora se plantea como una introducción a las mecánicas de combate, las reacciones y la capacidad del equipo. El jugador aprende también sistemas del pueblo, como la taberna y el guardado. En esta fase todavía no se enseñan la herrería ni la boticaria.

El piso 1 funciona como el tutorial real del juego: el equipo aprende a sobrevivir con los objetos encontrados en la mazmorra y con el apoyo de la boticaria. Tras completar la primera planta del piso 1 aparece el herrero. Sus funciones contempladas son crear objetos, reparar objetos y mejorar el equipo existente; todavía falta definir qué función se desbloquea en cada momento.

Al completar el piso 1, la maga desbloquea elementos adicionales. Estos pueden obtenerse tanto mediante la progresión dentro de la mazmorra como a través de desbloqueos permanentes de habilidades.

En el piso 2, el bardo desbloquea el lumen al salvar al guerrero.

El postgame empieza después del piso 3. Si el alcance del proyecto lo permite, se quiere que en esa fase el DPS pueda progresar aproximadamente de 50.000 a 100.000 por personaje.

## Ritmo de juego considerado

El perfil de referencia elegido provisionalmente es el jugador **habitual**: aproximadamente 3–4 días de juego por semana y 1–2 horas por sesión. Como punto medio para estimaciones iniciales se habían usado 3,5 sesiones y 5,25 horas semanales.

La duración prevista hasta ahora es aproximada:

| Hito | Tiempo total de juego aproximado |
|---|---:|
| Introducción de mecánicas | Primera hora |
| Acceso a la primera planta del piso 1 | Entre 1 y 2 horas |
| Completar el piso 1 | Entre 3 y 5 horas |
| Completar el piso 2 | Cerca de 10 horas |
| Completar el piso 3 | Cerca de 15 horas |

Estas cifras representan tiempo acumulado de juego y se deben validar con la cantidad de salas, encuentros, exploración y desbloqueos. No se ha decidido que cada semana equivalga a un número fijo de sesiones; depende de los hábitos del jugador.

## Objetivos provisionales de daño

La unidad acordada para hablar de DPS es el daño que hace **cada personaje durante un turno de 200 AV**. No es el daño total del grupo. La duración de turno que se usará en las simulaciones debe mantenerse consistente con esta definición.

| Hito | Objetivo aproximado por personaje y turno de 200 AV |
|---|---:|
| Introducción de combate | 1.000 |
| Final del piso 1 | 15.000 |
| Final del piso 2 | 35.000 |
| Final del piso 3 | 50.000–55.000 |
| Postgame | Escalado de 50.000 a 100.000 |

Los valores son objetivos preliminares. El salto de 1.000 al final del piso 1 es grande y deberá repartirse entre niveles, boticaria, hallazgos de mazmorra, equipo, habilidades y desbloqueos de elementos. El objetivo anterior de 55.000 para el piso 3 queda como referencia previa; 50.000 se ha usado después como cifra redondeada para el final de la historia principal.

Para validar los objetivos se necesitan fórmulas de daño, estadísticas de personajes, duración esperada de los combates, vida y defensa de enemigos, y número de acciones que cada personaje realiza dentro de 200 AV.

## Características de personajes

Se han propuesto cinco características inspiradas en D&D:

| Característica | Enfoque propuesto |
|---|---|
| **Fue** | Ataque +++; defensa +; vida +; daño crítico + |
| **Des** | Ataque ++; defensa +; maestría +; probabilidad crítica +++ |
| **Int** | Daño elemental +++; maestría +; probabilidad crítica +; daño crítico + |
| **Sab** | Maestría +++; daño elemental +; probabilidad crítica ++ |
| **Con** | Vida +++; ataque +; defensa ++ |

Cada personaje tendrá valores base diferentes para reflejar su identidad. Al subir de nivel aumentarán puntos de características, posiblemente uno o dos; esto sigue pendiente de decidir. La intención es que Constitución aporte principalmente vida, después defensa y solo una cantidad pequeña de ataque.

La propuesta de modificadores inspirada en D&D sería que 10 equivalga a modificador 0 y que cada dos puntos aumenten el modificador en 1. Esto todavía no está decidido. Si se usa, la interfaz debería mostrar tanto el aumento del valor de característica como el progreso hacia el siguiente umbral, para que una subida que aún no cambia el modificador siga siendo comprensible.

Hasta ahora solo se han definido cinco características, aunque se ha hablado de un total de seis. Falta elegir la sexta y aclarar si el aumento por nivel es automático según cada personaje o si el jugador distribuye puntos.

## Equipamiento común y personalizado

Se contempla que existan objetos comunes e individualizados por personaje o estilo. La interpretación de trabajo es:

- **Común:** intercambiable entre varios personajes, con atributos versátiles. Puede ayudar a cubrir debilidades.
- **Personalizado:** diseñado para un personaje o una forma concreta de jugar, reforzando su identidad o mecánica.

Como idea inicial se mencionaron casco, arma y peto como candidatos a equipamiento personalizado; piernas, botas y accesorios podrían ser comunes o personalizados. La distribución por ranura no está cerrada. Es preferible decidir qué aporta cada ranura y permitir excepciones, evitando que las ranuras más importantes queden sin opciones de build.

La cantidad de ranuras debe decidirse antes de fijar bonificaciones de conjunto. Como ejemplos de diseño, con cuatro ranuras se pueden usar umbrales de 2 y 4 piezas; con seis, umbrales de 2, 4 y 6. No son decisiones finales.

## Referencia de Pokémon: qué es útil

En los juegos principales modernos, las estadísticas visibles de un Pokémon derivan de la estadística base de su especie, el nivel, los IV, los EV y la naturaleza. Los IV son valores individuales fijos; los EV representan entrenamiento distribuible. La fórmula hace que la aportación de IV y EV escale con el nivel y que los redondeos puedan hacer que una subida concreta no cambie cada estadística por igual.

Pokémon también usa curvas de experiencia: el nivel corresponde a un umbral de XP acumulada y la cantidad necesaria para el siguiente nivel cambia según la curva de crecimiento. En ciertos juegos, la interfaz de Superentrenamiento muestra visualmente la referencia de la especie y la mejora obtenida por entrenamiento.

Para este proyecto resulta útil separar perfil base, crecimiento por nivel y personalización. No se recomienda copiar IV aleatorios ocultos para los personajes principales, porque dificultarían equilibrar el DPS y podrían generar diferencias que el jugador no controla. La curva de XP puede ser común para el elenco si no hay una razón de diseño para que los personajes suban a ritmos distintos.

Fuentes consultadas:

- [Implementación de fórmulas de estadísticas en Pokémon Showdown](https://github.com/smogon/pokemon-showdown/blob/master/sim/dex.ts#L3423-L3473)
- [Tablas y curvas de experiencia de PokéEmerald](https://github.com/pret/pokeemerald/blob/master/src/data/pokemon/experience_tables.h#L1851-L1879)
- [Secuencia de subida de nivel y animación en PokéFireRed](https://github.com/pret/pokefirered/blob/master/src/battle_controller_oak_old_man.c#L3013-L3038)
- [Manual oficial de Pokémon Y: indicador de entrenamiento](https://www.nintendo.com/eu/media/downloads/games_8/emanuals/nintendo_3ds_2/pok_mon_y/ElectronicManual_Nintendo3DS_PokemonY_en.pdf#page=68)

## Simulaciones necesarias

Para asignar recompensas iniciales de XP y costes de mejoras, consultar el [sistema de XP provisional](Info/Sistema_XP_Provisional_Aetherion.md). Separa la XP permanente de Legado del nivel de expedición y propone valores por amenaza, piso y rango de mejora; deben recalibrarse cuando se cierre el número real de encuentros por piso.

La simulación debe recorrer la torre sala por sala y permitir editar XP obtenida, nivel inicial, XP necesaria por nivel, características base y crecimiento por personaje, recompensas, disponibilidad de equipo, mejoras del árbol, duración de encuentros y estadísticas de enemigos.

Como mínimo, debe mostrar por sala o hito:

- XP acumulada y progreso hacia el siguiente nivel.
- Nivel y características del grupo.
- Estadísticas derivadas tras características, equipo y habilidades.
- Daño esperado por personaje en 200 AV.
- DPS objetivo y diferencia frente al resultado simulado.
- Desbloqueos narrativos y de sistemas.
- Tiempo acumulado estimado para el jugador habitual.

Conviene probar una curva de progresión lenta, una central y una rápida, para comprobar si los objetivos de daño y las horas estimadas se sostienen con distintas formas de jugar.

## Decisiones aún abiertas

- La sexta característica.
- Si cada nivel otorga uno o dos puntos, y si se asignan o vienen definidos por personaje.
- Fórmula que convierte características en estadísticas derivadas.
- Curva de XP y relación exacta entre nivel y avance por la torre.
- Número final de ranuras de equipo y qué ranuras aceptan piezas comunes o personalizadas.
- Umbrales de conjuntos y magnitud de sus bonificaciones.
- Funciones del herrero y cuándo se desbloquea cada una.
- DPS final objetivo del piso 3: 50.000 o 55.000.
- Alcance y ritmo de progresión del postgame hasta 100.000.
