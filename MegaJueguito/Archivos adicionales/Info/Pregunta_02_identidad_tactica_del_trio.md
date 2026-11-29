# Pregunta 02 — Identidad táctica del trío

**Proyecto:** Aetherion: The Ethereal Tower / MegaJuego  
**Estado:** Respondida; perfiles de rol registrados como base de diseño.  
**Tipo:** Identidad táctica y complementariedad del grupo.

## Pregunta

¿En qué situación debería ser especialmente útil elegir a cada personaje y qué limitación hace que necesite al resto?

## Respuesta del usuario

### Kael — Guerrero

- Se elige para hacer daño bruto o aprovechar un momento de debilidad del enemigo.
- Su límite principal es el acceso elemental: se basa en un solo elemento. Algunos objetos podrían añadir una cantidad pequeña y poco frecuente de daño elemental.

### Sylvaine — Maga

- Su daño bruto individual es bajo, pero aplica elementos con mucha eficacia. La mayor parte de su daño proviene de las reacciones elementales que prepara y de habilidades que generan elementos o criaturas/efectos elementales que también dañan.
- Su función principal es habilitar reacciones y fuentes elementales de daño; no depender de su golpe directo como fuente principal.
- Si el jugador se especializa en Fuego y Electricidad, la resistencia enemiga reduce el daño, pero el equipo puede cambiar a otros elementos o usar a Cassian y reacciones para aplicar `PEN a Res` al elemento que quiere explotar.

### Cassian — Bardo

- Se elige para amplificar con Éter el daño de Sylvaine y Kael, o protegerlos.
- Su daño Físico es limitado y se centra en Éter puro. No destaca por daño bruto ni, según esta definición, puede causar reacciones por sí solo; depende del equipo.

## Aclaraciones posteriores del usuario

- **Investigar** informa de las debilidades elementales del enemigo y de las reacciones que se pueden explotar. Así el jugador puede planear una combinación con Sylvaine y Cassian.
- Cuando el enemigo queda aturdido, el jugador puede elegir a uno de los tres personajes para realizar un ataque adicional, inspirado en los ataques encadenados de *Zenless Zone Zero*.
- Éter y Físico no se combinan entre sí. Para combinar Éter con otro elemento, Cassian necesita una aplicación elemental de Sylvaine.
- **Corrupción** es la aplicación elemental de Éter. Al aplicarla puede producir daño adicional; además, Éter sirve para amplificar el daño de los demás elementos.
- Las cargas de Corrupción Etérea duran 3 turnos. Aplicar una nueva carga reinicia su duración. Mientras el enemigo conserva cargas y no está en el estado Corrupción, cualquier aliado que lo golpee añade daño fijo según la cantidad de cargas. Durante Corrupción, ese daño extra no se activa.
- **Daño de Sylvaine:** su daño sostenido se entiende principalmente como daño de reacciones y de elementos o criaturas generados por sus habilidades; aplica marcas con eficacia, pero aporta poco daño bruto directo.
- **Respuesta a resistencias:** Sylvaine puede cambiar a otros elementos y también coordinar con Cassian y reacciones para reducir con `PEN a Res` la resistencia del elemento que quiere usar. Ejemplo: ante 60 % de resistencia a Fuego, el equipo puede preparar PEN de Fuego y seguir causando daño de ese tipo. El usuario considera esta PEN más valiosa contra enemigos con resistencias altas que contra los que tienen poca o ninguna.
- **Sistema Físico:** existen tres tipos de daño —contundente, cortante y perforante—. No se plantea que un enemigo acumule varias aplicaciones físicas distintas a la vez; el arma y la habilidad usadas determinan el tipo del ataque. Los efectos asociados siguen por concretar: el contundente puede romper Defensa, el cortante causar Laceración durante varios turnos y el perforante aumentar el daño con golpes repetidos.
- **Armas y repertorio de ataques:** cada personaje puede llevar hasta dos armas; una de dos manos ocupa ambos espacios. El equipo se cambia fuera del combate y queda fijo durante cada encuentro. Cada personaje aprende ataques al subir de nivel o al conseguir armas que desbloquean ataques específicos; luego el jugador escoge seis de su lista para su repertorio activo. Cada ataque tiene datos propios que definen daño Físico o elemental, potencia, objetivos y coste de energía; por ejemplo, un ataque de Fuego a todos con un multiplicador del 80 %. Sylvaine usa báculo y libro; Cassian, instrumento y estoque; Kael puede acceder a los tres tipos de daño Físico.
- Las dos armas no tienen por qué usarse del mismo modo: Sylvaine utiliza el báculo para atacar y el libro apoya sus reacciones. Un conjunto de espada y escudo puede permitir entrar en Guardia tras atacar para recibir menos daño; otra opción es Provocar, que aumenta la probabilidad de que los enemigos ataquen al usuario. Son ejemplos de diseño.

## Lectura crítica

Los tres perfiles tienen una división legible: golpe directo, preparación elemental y apoyo. La limitación de cada uno favorece la coordinación en vez de hacer que todos sean versiones intercambiables.

Hay tres detalles que conviene concretar antes de convertir los perfiles en habilidades:

1. **Kael y el elemento:** Físico está definido como un sistema aparte con daño contundente, cortante y perforante. Falta confirmar cómo se distribuyen estos tipos entre las habilidades de Kael y qué aportan los objetos que le dan daño elemental marginal.
2. **Adaptación de Sylvaine a resistencias:** resuelto como dos vías complementarias: cambiar a otros elementos o coordinar con Cassian y reacciones para aplicar `PEN a Res` al elemento elegido. Falta fijar magnitudes, límites y acumulación de PEN; conviene decidir si puede bajar la resistencia efectiva de cero y convertirla en vulnerabilidad.
3. **Cargas y estado de Corrupción:** ya está aclarado que las cargas duran 3 turnos, se renuevan con una nueva aplicación y añaden daño fijo al golpe de cualquier aliado; ese bono se suspende mientras está activo el estado Corrupción. Falta definir X, si depende de Maestría, si cuenta por impacto o por acción y qué pasa con las cargas al alcanzar el umbral de la quinta aplicación.
4. **Ataque tras aturdimiento:** falta decidir si la selección del personaje concede un único ataque adicional o un turno completo, y cómo interactúa con AV, estados y reacciones.
5. **Requisito del arma para los ataques:** un ataque desbloqueado por un arma requiere tener equipada un arma compatible para poder ejecutarlo. La lista de seis ataques debe respetar el equipamiento actual.

La decisión de rol y la idea de seleccionar un personaje para el ataque encadenado quedan registradas. Las reglas de AV, duración, límites y resolución siguen pendientes.

## Interpretación propuesta del Éter

**Estado: Propuesta de análisis; no es una regla aprobada.**

Mi lectura es que Éter tendría tres capas que conviene representar por separado en diseño y código:

1. **Impacto y cargas de Éter:** al aplicar Éter, el golpe puede causar daño propio/adicional. Además, mientras haya cargas activas, cada golpe aliado añade daño fijo según la cantidad; fórmula y valor X pendientes.
2. **Aplicación de Corrupción:** las cargas duran 3 turnos y una nueva aplicación renueva el contador. El bono de daño de las cargas se desactiva al entrar en el estado Corrupción.
3. **Anomalía al alcanzar el umbral:** la regla anterior decía que, con cuatro cargas activas, la quinta aplicación activaba un estado de Corrupción de tres turnos que reduce resistencias elementales. Propongo tratar este estado como una fase distinta de la marca/cargas, aunque conserve un nombre relacionado.

Sin una aplicación de Sylvaine, Éter no haría una reacción de combinación con Físico ni con su propia marca; solo resolvería su daño y aplicación/cargas. Con una aplicación elemental compatible, podría producir la reacción correspondiente y apoyar el daño elemental del equipo.

## Observaciones críticas sobre el Éter

- Esta estructura da a Cassian una acción útil por sí mismo y una aportación mayor cuando coordina con Sylvaine. Evita que “no combinar solo” signifique que su turno no produce nada.
- El daño fijo de cargas para los golpes del equipo recompensa coordinar a Cassian con Kael y Sylvaine. La ficha debería mostrar las cargas y el daño extra que aportará el próximo golpe.
- También hay que separar el daño del impacto de Éter, el daño adicional por aplicación, el incremento por cargas, el daño de reacciones combinadas y el estado de umbral. Si se suman sin un orden explícito, se puede contar dos veces el mismo golpe.
- Bajar Resistencia Elemental y aumentar `PEN a Res` producen resultados distintos. La anomalía de umbral debe indicar cuál modifica.

## Preguntas pendientes sobre Éter

- ¿El daño fijo de cargas se añade por cada impacto de un ataque multigolpe o solo una vez por acción?
- Al alcanzar la quinta aplicación y activar Corrupción, ¿se conservan las cargas hasta que expiren o se consumen? ¿El golpe que activa Corrupción recibe el bono?
- ¿X es un valor fijo configurable por carga, o también escala con la Maestría del aplicador?
