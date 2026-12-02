# Análisis del tema PJU UT3: sistemas de progresión

**Proyecto:** Aetherion: The Ethereal Tower  
**Documento analizado:** *PJU_UT3_Sistemas de un videojuego (1).pdf*  
**Fecha del análisis:** 2 de diciembre de 2026

## Síntesis

El tema presenta la progresión como el ritmo al que el jugador descubre y experimenta los sistemas, las mecánicas y el contenido. Por eso, planificarla no consiste solamente en fijar niveles o repartir recompensas: también requiere decidir qué aprende el jugador, qué puede hacer en cada etapa y cuánto tiempo tarda en llegar a cada hito.

La propuesta del documento es definir primero un perfil de jugador y unas premisas de juego; después, registrar sesiones, tiempo y XP; y finalmente repartir el contenido y las recompensas a lo largo de ese recorrido. El ejemplo de las motos sirve para mostrar el método. Sus cifras concretas no son parámetros para Aetherion.

## Modelo de recorrido del jugador

El documento separa el recorrido en cuatro etapas. El **primer contacto** presenta lo indispensable y debe resultar interesante por sí mismo. La **exploración** introduce los sistemas durante varias sesiones. La **maestría** ocupa la mayor parte del juego y lleva al jugador desde una comprensión general hasta completar la experiencia principal. El **endgame** comienza después de terminarla y ofrece retos u objetivos adicionales.

También recomienda anotar qué ha aprendido el jugador, qué contenido ha visto, qué partes ha completado y cuánto tiempo ha jugado. Esto permite comprobar si la progresión entrega información y posibilidades a un ritmo adecuado, en lugar de medirla únicamente por el poder numérico del equipo.

## XP, sesiones y semanas

El ejemplo del PDF modela una hoja de cálculo con el número de sesión, las horas acumuladas, la XP acumulada y la semana. Sus valores de muestra son 15 minutos y 100 XP por sesión, con cuatro sesiones por semana; de ahí que la quinta sesión aparezca en la segunda semana. El texto explica que la XP por sesión puede ser lineal para una primera simulación y que la XP no es necesaria en todos los juegos.

Para Aetherion, esto sugiere mantener separados dos usos posibles: la XP como medida para planificar el avance del jugador y la XP o nivel que haga crecer a los personajes. Si se usan ambas, conviene nombrarlas y definir sus efectos por separado. El documento no establece cuánta XP debe ganar nuestro jugador ni qué acciones la conceden; los 100 puntos del ejemplo no deberían trasladarse directamente al proyecto.

La frecuencia elegida para el perfil habitual —aproximadamente 3–4 sesiones semanales y 1–2 horas por sesión— equivale a un rango de 3–8 horas por semana. Como punto medio provisional, 3,5 sesiones de 1,5 horas dan 5,25 horas semanales. Es solo una referencia para convertir las duraciones de juego en semanas; no sustituye las pruebas con jugadores.

## Aplicación a los hitos de Aetherion

| Tiempo acumulado previsto | Hito del proyecto | Etapa aproximada |
|---|---|---|
| Primera hora | Aprender el combate, las reacciones y las capacidades del equipo; conocer sistemas básicos del pueblo | Primer contacto |
| 1–2 horas | Llegar a la primera planta del piso 1 | Exploración inicial |
| 3–5 horas | Completar el piso 1, que funciona como tutorial práctico del juego | Exploración y aprendizaje de sistemas |
| Cerca de 10 horas | Completar el piso 2; el bardo obtiene Lumen al salvar al guerrero | Maestría |
| Cerca de 15 horas | Completar el piso 3 | Cierre de la experiencia principal |
| Después del piso 3 | Postgame | Endgame |

Según lo conversado, el tutorial inicial enseña combate y sistemas básicos del pueblo, pero deja la herrería y la boticaria para más adelante. El piso 1 enseña a sostenerse en la mazmorra usando hallazgos y apoyo de la boticaria. Tras superar la primera planta del piso 1 aparece el herrero; al completar el piso, la maga desbloquea elementos adicionales. Estos hitos son distintos y conviene conservar esa distinción al repartir las enseñanzas.

Con el punto medio del perfil habitual, completar el piso 1 en 3–5 horas ocuparía aproximadamente la primera semana; llegar a 10 horas, unas dos semanas; y alcanzar 15 horas, alrededor de tres. Es una conversión orientativa basada en 5,25 horas semanales, no una promesa de duración ni un requisito para los desbloqueos.

## Recompensas y crecimiento

El tema describe dos sensaciones de progreso: **coleccionar** cosas nuevas y **empoderarse** para superar retos que antes eran difíciles. Distingue metas a corto plazo, que ayudan a superar la situación inmediata; a medio plazo, que reúnen varios avances; y a largo plazo, como completar el juego. Recomienda acompañar las recompensas con feedback reconocible y evitar concentrar tantos premios que compitan entre sí o pierdan valor.

La distinción entre progreso horizontal y vertical también encaja con el proyecto. Desbloquear elementos, movimientos, servicios o maneras nuevas de combinar sistemas amplía las opciones (horizontal). Mejorar características, equipo o multiplicadores aumenta la capacidad de opciones conocidas (vertical). Las tres vías de crecimiento ya contempladas —características, equipamiento y rama de habilidades— se deberían evaluar en conjunto para que ninguna sea una mejora claramente dominante.

Un hito puede definirse por XP aunque no entregue un objeto. Para que eso sea claro, el hito narrativo o de aprendizaje debe registrarse por separado de la recompensa opcional que pueda asociarse a él. Así, alcanzar un umbral de XP puede marcar, por ejemplo, que el jugador ya debería haber visto o aprendido cierto contenido, aunque no haya un desbloqueo material.

## Tutorial y aprendizaje

El apartado de tutorial recomienda enseñar de forma gradual, relacionando cada concepto nuevo con otro que el jugador ya conoce. Propone el aprendizaje mediante la acción en un entorno seguro, con consecuencias poco frustrantes y feedback rápido. No hace falta detener la partida y explicar todo con texto: el nivel y las situaciones pueden enseñar lo necesario justo antes de que el jugador lo utilice.

Para Aetherion, esto respalda dividir las enseñanzas entre la introducción inicial y las plantas del piso 1. Conviene evitar presentar al mismo tiempo demasiados servicios, reglas de combate y sistemas de progresión. La primera hora puede preparar al jugador; las salas posteriores pueden convertir lo aprendido en práctica y presentar la boticaria, los objetos y, después, la herrería cuando ya tengan contexto.

## Revisión del Excel actual

La hoja **Ritmo y Hitos** de *Xp provisional.xlsx* ya reúne sesión, día jugado, horas acumuladas, XP acumulada, semana e hito alcanzado por XP. Los umbrales de XP para cada hito están vacíos porque todavía no se ha acordado la curva; las recompensas no son obligatorias. Esta organización representa bien la idea de que el hito depende de XP y puede existir sin recompensa.

La hoja actual funciona como registro de partidas reales: las fechas, las horas acumuladas y la XP acumulada se introducen manualmente, mientras la semana se obtiene de las fechas y el hito se identifica al alcanzar su umbral. No es todavía una simulación de XP por sesión. Para simular el plan del tema habría que definir, como entradas, la duración media de una sesión, las sesiones por semana y la XP ganada por sesión; luego se calcularían las horas, la XP acumulada y la semana prevista.

Hay una diferencia que conviene decidir antes de ampliar el Excel: el tema asigna semanas según una frecuencia asumida —por ejemplo, con cuatro sesiones semanales, la sesión cinco ya corresponde a la semana dos—. La hoja actual calcula semanas naturales desde las fechas reales. La primera opción sirve para planificar un jugador tipo; la segunda, para registrar cuándo juega una persona concreta.

## Conclusión

El tema respalda la dirección general de la progresión planteada: establecer un jugador de referencia, distribuir el aprendizaje y los hitos por tiempo, y tratar la XP como una medida útil cuando ayude a modelar ese recorrido. Para cerrar la hoja de cálculo, faltan dos decisiones de diseño: cuánto XP obtiene el jugador y si se quiere usar el Excel para planificar una curva teórica, registrar partidas reales o mantener ambas vistas separadas.
