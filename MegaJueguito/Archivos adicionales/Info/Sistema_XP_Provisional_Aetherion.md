# Sistema de XP provisional — Aetherion

## Para qué sirve

Este sistema da una primera escala para asignar XP a enemigos y decidir cuánto tarda el jugador en comprar mejoras permanentes. Los valores son de prototipo: el número real de combates y salas por piso todavía puede cambiar.

## Separar los dos avances

Para no mezclar recompensas de combate con progresión de la expedición:

- **XP de Legado:** se obtiene al vencer encuentros y se conserva entre expediciones. El jugador la distribuye en los árboles permanentes de Kael, Sylvaine y Cassian. Puede comprar mejoras de estadísticas iniciales, movimientos y afinidad elemental inicial.
- **Nivel de expedición:** representa el avance de poder durante la subida actual. Para el primer balance conviene ligarlo a hitos de la torre o a una curva temporal propia; no usar la misma XP que se gasta en los árboles. Así, gastar XP permanente no reduce el nivel del grupo.

La afinidad que se obtiene dentro de una subida sigue siendo temporal y se reinicia al abandonar la torre, de acuerdo con el GDD.

## XP por dificultad del grupo (CD)

La unidad de recompensa es el **encuentro completo**. Su CD representa la dificultad del grupo de enemigos que combate el jugador; no es una cantidad de XP individual guardada en cada `NPCData`. Al vencer el combate, el grupo recibe una sola recompensa calculada desde ese CD. No importa qué aliado dio el último golpe.

Para encuentros preparados a mano, el CD se asigna al grupo. Para encuentros aleatorios, el generador podrá calcularlo desde la composición y el peso de cada enemigo. La cifra debe representar el reto total —daño recibido, duración, control y recursos que obliga a gastar—, no solo contar criaturas.

| CD del encuentro | XP base sugerida en el piso 1 | Uso típico |
|---:|---:|---|
| 1 | 20 | Grupo muy sencillo |
| 2 | 40 | Grupo sencillo |
| 3 | 60 | Combate estándar |
| 4 | 80 | Combate exigente |
| 5 | 100 | Grupo élite o reto opcional |
| 6–8 | 120–160 | Minijefe o encuentro de gran amenaza |
| 9–10 | 180–200 | Jefe, según duración y dificultad |

Esta primera conversión usa **20 XP por punto de CD**. Los rangos de jefes se pueden ajustar si su duración real se desvía mucho del CD previsto.

### Ejemplo de equivalencia entre grupos

Como referencia para el primer piso, los grupos de estas composiciones deberían quedar en CDs cercanos:

| Composición del encuentro | CD de grupo sugerido | XP base resultante |
|---|---:|---:|
| 3 Setas | 2 | 40 XP |
| 4 Setas | 3 | 60 XP |
| 1 Grud | 2 | 40 XP |
| 2 Grud | 3–4 | 60–80 XP |

Así, 3–4 Setas quedan en una escala parecida a 1–2 Grud. Son valores de CD del encuentro completo, no puntos que se suman por cada enemigo. Se deben validar con la duración y dificultad reales de los combates en manada. El multiplicador de piso se aplica después a la recompensa base.

## Relación con el campo `CD` existente en el catálogo

En `Assets/Data/Combat/EnemyCatalog.asset`, el campo `CD` se conserva actualmente como texto y el propio `EnemyCatalog.cs` indica que todavía no está definido qué significa. La aclaración actual de diseño es que el CD se debe tratar como dificultad del grupo/encuentro. Por eso, el campo actual asociado a cada entrada del catálogo no debería convertirse directamente en recompensa XP individual.

Conviene registrar el CD en `CombatEncounterDefinition` (o en un futuro dato de encuentro) y mantener la recompensa junto a la configuración del combate:

`XP del encuentro = CD del grupo × 20 × multiplicador del piso`

Si más adelante el director genera grupos aleatorios, puede sumar pesos internos de las criaturas y convertirlos a CD de grupo. Esos pesos serían una herramienta de cálculo; el CD final es la dificultad total del encuentro que determina la XP.

## Escalado por piso

Usar un multiplicador de piso permite conservar una escala de CD entre mundos y ajustar la recompensa sin rehacer cada encuentro.

| Piso | Multiplicador sugerido |
|---|---:|
| Bosque — piso 1 | ×1,00 |
| Llanura helada — piso 2 | ×1,35 |
| Castillo — piso 3 | ×1,70 |

**Fórmula:** `XP del encuentro = CD del grupo × 20 × multiplicador del piso`.

Ejemplo: un encuentro de CD 3 en el piso 2 da `3 × 20 × 1,35 = 81 XP`.

## Presupuesto orientativo por piso

Como todavía no está fijado el número de encuentros de cada mapa, sirve un presupuesto inicial por completar el piso. La tabla asume cerca de ocho encuentros normales y la ruta que lleva al minijefe y al jefe; las salas opcionales pueden sumar XP adicional. Las manadas reciben XP según el CD total asignado a su encuentro, no por una suma fija individual que ignore cómo funciona el grupo.

| Piso completado | XP esperada aproximada | Acumulado de una subida completa |
|---|---:|---:|
| Piso 1 | 720–1.020 | 720–1.020 |
| Piso 2 | 970–1.380 | 1.690–2.400 |
| Piso 3 | 1.220–1.730 | 2.910–4.130 |

No hace falta que cada partida alcance el total. Como la XP de Legado se conserva, una expedición parcial también debe dejar progreso permanente.

### Ejemplo de reparto de un piso 1

| Fuente | Estimación |
|---|---:|
| Ocho encuentros normales, promedio CD 2–3 | 320–480 |
| Encuentros de élite / ruta opcional | 100–180 |
| Minijefe | 120–160 |
| Jefe | 180–200 |
| Eventos o descubrimientos con recompensa | 0–50 |
| **Total estimado** | **720–1.020** |

El promedio normal se ajusta sumando la XP calculada para cada encuentro. No es una recompensa fija por sala.

## Coste inicial de mejoras permanentes

Estos costes buscan que los primeros puntos se sientan frecuentes, pero obliguen a elegir en qué árbol invertir.

| Rango de mejora | Coste sugerido | Ejemplos |
|---|---:|---|
| Menor | 100 XP | Mejora pequeña de característica o recurso inicial |
| Intermedia | 250 XP | Mejora clara de una estadística, o una opción adicional de combate |
| Mayor | 500 XP | Ataque distintivo o afinidad elemental inicial |
| Clave | 900 XP | Mejora de rama que cambia de forma importante el plan del personaje |

Como el saldo es común y el jugador lo distribuye entre árboles individuales, completar el primer piso permitiría comprar unas pocas mejoras menores/intermedias o ahorrar para una mejora mayor. No conviene vender con XP un desbloqueo narrativo obligatorio para avanzar.

## Reglas de entrega recomendadas

1. Entregar la XP del CD del grupo al ganar el encuentro. Si el grupo huye o cae, conserva la XP de los encuentros que ya había completado.
2. No entregar XP por cada golpe ni por infligir daño: el pago ocurre una sola vez al cerrar el encuentro.
3. Registrar que un encuentro ya pagó su recompensa durante esa expedición, para evitar cobrarlo varias veces al volver a cargar la sala.
4. Dar XP también por algunas decisiones de exploración o eventos, pero en cantidades pequeñas (por ejemplo, 10–30), para que la ruta no combativa tenga progreso sin superar el valor de los combates.
5. Si un encuentro contiene varios enemigos, mantener un CD para toda la composición. El CD puede tener en cuenta sinergias; no asumir que dos grupos con el mismo número de enemigos tienen la misma dificultad.

## Ajuste cuando exista el mapa real

Al cerrar la cantidad de salas y encuentros, medir la XP esperada de tres rutas: mínima, normal y exhaustiva. Comparar cuánto recibe el jugador antes de cada hito y cuántas mejoras puede comprar. Si una ruta opcional permite mucho más progreso, aumentar sus riesgos o reducir el XP de repetición; no bajar la XP de toda la campaña sin revisar primero ese desvío.

Para el primer balance, comprobar estos objetivos:

- Una expedición fallida deja una mejora menor o progreso apreciable hacia una mejora intermedia.
- Completar el piso 1 permite una o varias compras tempranas, sin desbloquear todo el árbol.
- Completar los tres pisos una vez acumula aproximadamente 2.910–4.130 XP de Legado según la cantidad de rutas opcionales y el CD final que se asigne a cada encuentro.
- Repetir la torre ayuda a completar árboles, pero no vuelve irrelevantes los combates por exceso de estadísticas iniciales.

## Decisiones que se dejan abiertas

- Si la XP de Legado se obtiene siempre o solo la primera vez que se vence cada encuentro.
- Si hay límite de nivel para personajes durante una expedición y cómo aumenta ese nivel.
- Qué porcentaje de la XP de una subida se conserva si se abandona o se pierde.
- Costes finales, prerequisitos y número de nodos de cada árbol.
- Cálculo y valor final de CD por encuentro una vez que estén cerradas las composiciones de grupos por piso.

Los valores de esta propuesta no son datos definitivos para los `NPCData`; son una escala inicial para simularlos y ajustarlos.
