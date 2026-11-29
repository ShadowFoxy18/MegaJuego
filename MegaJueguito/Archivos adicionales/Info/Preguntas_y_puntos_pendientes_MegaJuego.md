# Preguntas y puntos pendientes — Aetherion: The Ethereal Tower

**Estado:** documento de trabajo. Las preguntas de abajo no cambian decisiones ya acordadas ni convierten las propuestas en requisitos. “Por comprobar” significa que hace falta verlo en el juego o contrastarlo con datos; no implica automáticamente que esté mal.

## 1. Lo que ya tiene una base sólida

- **El trío tiene motivos narrativos propios.** Kael, Sylvaine y Cassian quieren subir a la torre por razones distintas. ¿Cómo influye cada motivo en lo que el personaje puede hacer o en las decisiones de la partida?
- **El mundo y los elementos comparten una idea central.** El Éter, la Corrupción y Lumen ayudan a que el sistema elemental pertenezca al mundo de Aetherion. ¿Qué parte de esa historia descubrirá el jugador mientras juega?
- **La documentación identifica estados de decisión.** Mantener las etiquetas *Acordado*, *Provisional*, *Pendiente* e *Histórico* ayuda a no confundir una propuesta con una regla final.
- **El modelo de combate ya contempla orden por AV y agentes de turno.** La cola y la interfaz `ITurnAgent` son una base para ordenar combatientes y separar quién decide una acción.
- **Las reglas de reacción buscan evitar bucles.** La instantánea de estados, el límite de una reacción por evento y la profundidad fija de Huracanes son decisiones preventivas valiosas. ¿Se mantienen igual en la implementación?
- **El inventario compartido puede generar decisiones antes del combate.** Preparar objetos para cada personaje tiene potencial táctico si el coste y las restricciones son claros.
- **Hay infraestructura reutilizable.** La localización y la generación de mazmorras son piezas útiles, siempre que apoyen el combate y el recorrido que se valide primero.

Estos puntos se consideran una base de diseño, no una confirmación de que ya hayan sido probados con jugadores.

## 2. Experiencia principal y bucle de partida

- ¿Cómo describimos el gancho del juego en una sola frase que explique qué decisión o sensación lo diferencia de otros RPG por turnos?
- Usando MDA, ¿qué experiencias queremos priorizar: fantasía, narrativa, reto, descubrimiento u otras? ¿Cuáles son las dos o tres principales?
- **Respondida — prioridad de combate:** coordinar los roles del trío y elegir quién actúa es la decisión principal. Gestionar AV y recursos es una capa secundaria; las reacciones son una herramienta importante para afrontar enemigos. Registro: [Pregunta 01 — Experiencia principal](Pregunta_01_experiencia_principal.md).
- ¿Cuál es el bucle completo: explorar → combatir → recibir una recompensa → prepararse → elegir cómo avanzar?
- **Respondida parcialmente — estructura de la torre:** se avanza piso por piso; cada piso es una red de salas con enemigos o recompensas, inspirada en el Universo Simulado de Honkai: Star Rail. Al entrar en una sala se ven sus puertas y se elige por dónde continuar; se puede volver atrás y explorar otros caminos hasta llegar a la sala del jefe. **Propuesta pendiente:** dar pistas distintas según la sección sobre lo que puede haber tras una puerta, para que el jugador valore el riesgo frente a la recompensa. Las salas conservan su estado al volver; no se reinician. Cada piso genera un mapa fijo para ese intento, que identifica salas, contenidos y rutas; al pasar al siguiente piso se genera otro. Al abandonar la torre definitivamente, se pierde el progreso de subida; al volver a entrar desde cero, el juego cambia automáticamente el tipo de mapa para ese nuevo intento. El cambio no ocurre al retroceder ni al volver a una sala ya visitada. El acceso al jefe se desbloquea al derrotar al minijefe de la zona. **Provisional:** probablemente se avanza al siguiente piso al vencer al jefe. Pendiente: transición/recompensa exacta y cómo alterna el juego entre tipos de mapa.
- ¿Qué ocurre al morir? ¿Qué se pierde, qué se conserva y qué permite volver a empezar con ganas?
- **Respondida parcialmente — derrotas:** si un personaje cae durante el combate y el grupo lo gana, revive al finalizar con poca salud y la mitad de su energía. Si cae todo el grupo, sale de la torre y pierde el progreso de esa subida. La XP permanente ya acumulada se conserva. El destino de los demás recursos de la subida queda aplazado para hablarlo con el equipo.
- **Base definida, coste pendiente:** en una zona de descanso el jugador puede curar al grupo y salir de la torre; para reanudar desde ese punto pagaría un porcentaje de los recursos obtenidos. Falta definir el porcentaje, qué recursos se cobran y cuándo. El descanso restaura toda la salud y toda la energía. También queda revisar qué riesgo asume quien sigue avanzando.
- ¿Qué se gana al superar un combate y qué decisiones permite tomar esa recompensa?
- ¿Cómo termina una zona y qué razón da al jugador para querer entrar en la siguiente?

## 3. Combate: acciones, AV y recursos

- ¿Qué significa exactamente cada acción para el jugador: **Atacar**, **Aguantar**, **Investigar**, **Consumir objeto** y **Huir**?
- **Acordado:** Aguantar reduce el daño recibido hasta la siguiente acción del personaje; en esa siguiente acción recupera energía. Pendiente: magnitud de la reducción y cantidad de energía, para el balance.
- **Respondida parcialmente — Consumir objeto:** usar un objeto durante el combate consume la acción, porque el jugador elige a quién curar o qué efecto aplicar. Pendiente: alcance de objetivos y restricciones de uso.
- **Respondida parcialmente — Huir:** al seleccionarlo, se inicia la retirada del grupo. Cada personaje omite su turno al llegarle; los enemigos pueden dañarlos mientras esperan. Cuando los tres han omitido su turno, termina el combate por huida. El daño recibido durante la espera es el coste de escapar. Si un personaje queda incapacitado antes de que le toque, cuenta como que ya ha pasado para completar la huida.
- **Respondida parcialmente — Investigar/Inspeccionar:** consume la acción; lo que descubre queda guardado en el Bestiario. Se usa una vez por enemigo como acción de descubrimiento/confirmación, pero el jugador puede saberlo por deducción. Investigar ofrece dos ventajas: revela las debilidades y resistencias del enemigo, y su moveset completo, incluidas las habilidades y sus efectos sobre aliados y enemigos. Esa información queda oculta hasta investigarlo; después se puede consultar sin coste durante cualquier turno y queda guardada en el Bestiario para futuros encuentros. El jugador no recibe automáticamente una predicción de reacción antes de actuar.
- **Acordado — turno encadenado:** al romper la Estabilidad de un enemigo se abre inmediatamente una elección para uno de los tres personajes, cuyo turno adicional se coloca con prioridad. Es independiente de los turnos normales y no sustituye ni retrasa su siguiente turno de AV. El mismo objetivo no puede volver a sufrir Aturdimiento hasta recuperar su barra de Estabilidad. La Estabilidad se gestiona independientemente por enemigo: uno puede recuperarse mientras otro queda aturdido, así que los turnos extra pueden encadenarse entre objetivos distintos si sus barras lo permiten. Cuando llega su turno, el enemigo recupera toda su Estabilidad y aun así puede actuar; el Aturdimiento no cancela esa acción. Su efecto confirmado es conceder el turno adicional al aliado elegido. **Propuesta visual pendiente:** destacar a los tres aliados elegibles con un destello blanco u otra señal y mostrar claramente el selector activo. Pendiente: orden exacto de resolución del golpe/reacciones y cómo interactúa el turno extra con otros estados y reacciones.
- **Respondida parcialmente — Energía:** cada personaje tiene su propia reserva y la gasta en habilidades. Hay una regeneración automática pequeña; Aguantar recupera más energía cuando llega la siguiente acción del personaje. Atacar no genera energía. La energía restante se conserva entre combates y aumenta al comenzar el siguiente. **Propuesta:** permitir objetos que restauren energía; como los objetos consumen una acción, su uso competiría con atacar, defenderse o curar. Cada personaje tiene un máximo de energía que se puede aumentar mediante su árbol permanente de progresión. Pendiente: cantidad que se recupera entre combates, costes de habilidades y si se incluyen los objetos de energía.
- ¿Qué unidad de tiempo usa el juego? ¿Cómo se traducen velocidad, AV y las acciones adicionales en turnos comprensibles?
- ¿Cómo se ordenan acciones con el mismo AV? ¿Qué pasa si una acción adicional interrumpe a otra, si el objetivo muere o si el personaje queda incapacitado?
- ¿Cuánto debería durar un combate normal y cuántas decisiones debería tomar el jugador antes de resolverlo?
- **Acordado parcialmente — información de reacciones:** el jugador debe Investigar al enemigo para conocer sus debilidades y las reacciones que puede explotar; la interfaz no le adelanta automáticamente qué reacción desencadenará cada acción. Habrá un apartado de tutoriales donde también se podrán consultar las reacciones, que se irán descubriendo poco a poco. Al aparecer Sylvaine con sus tres elementos iniciales se desbloquea la primera parte del manual. Las reacciones de cada elemento se agregan al manual cuando el jugador desbloquea ese elemento; además, ese desbloqueo muestra una explicación/tutorial breve. La explicación se puede cerrar y consultar después desde el manual. El manual se consulta solo fuera del combate.
- ¿Qué información ve el jugador antes de confirmar una acción: objetivo, daño estimado, gasto de energía y estado aplicado?

## 4. Elementos, reacciones y Corrupción

- ¿Qué dos o tres reacciones son imprescindibles para el primer prototipo? ¿Qué aporta cada una que las otras no puedan hacer?
- ¿Cómo se muestran las marcas, las duraciones y las combinaciones posibles sin exigir que el jugador memorice una tabla extensa?
- ¿En qué momento del turno disminuye la duración de un estado: antes o después de actuar, y cómo afecta a una reacción que se activa en ese mismo golpe?
- Si un impacto puede activar varias reacciones, ¿cuál se resuelve primero y por qué?
- ¿Qué valores de reacción están acordados y cuáles siguen provisionales: multiplicadores, daño propio, duración, alcance y límites?
- ¿Cómo se aplica Corrupción: cargas, umbral, daño, duración, renovación y limpieza? ¿Qué riesgo introduce para quien la usa y qué recompensa ofrece?
- ¿Qué atributo reduce Corrupción: resistencia elemental, penetración u otro? ¿La misma regla se utiliza en el documento, la hoja de cálculo y Unity?
- ¿Qué sucede con Lumen y Purificación cuando se aplican otros elementos? ¿Cómo se comunica el bloqueo al jugador?
- **Respondida parcialmente — Físico y armas:** Físico es un sistema aparte con tipos contundente, cortante y perforante. El arma y la habilidad definen el tipo de daño o elemento; no se plantea que el enemigo acumule a la vez varias aplicaciones físicas distintas. Cada personaje puede llevar hasta dos armas y una de dos manos ocupa ambos espacios. Falta definir los efectos y acumulaciones físicos concretos.

## 5. Identidad del trío, progresión y experiencia por sesión

- **Respondida — identidad táctica:** Kael aporta daño bruto y aprovecha debilidades; Sylvaine aplica elementos con eficacia y causa la mayor parte de su daño mediante reacciones y elementos/criaturas generados por sus habilidades, con poco daño bruto directo; Cassian amplifica y protege con Éter, con poco daño propio y dependencia del grupo. Registro: [Pregunta 02 — Identidad táctica del trío](Pregunta_02_identidad_tactica_del_trio.md).
- **Respondida — adaptación a resistencias:** Sylvaine puede cambiar a otros elementos y, junto a Cassian y las reacciones, aplicar `PEN a Res` al elemento que quieren explotar. El usuario considera más valiosa la PEN contra enemigos con resistencia alta (por ejemplo, 60 % a Fuego) que contra enemigos con resistencia baja o nula. Pendiente: valores, límites y acumulación de PEN.
- **Aclaración registrada:** Éter y Físico no se combinan entre sí; Cassian necesita una aplicación elemental de Sylvaine para combinar Éter con otro elemento. Corrupción es la aplicación elemental de Éter y puede causar daño al aplicarse; Éter también amplifica el daño de otros elementos. Las cargas duran 3 turnos y se renuevan al aplicar otra; mientras están activas, cualquier aliado añade daño fijo según las cargas al golpear. Ese bono no se activa durante el estado Corrupción. Pendiente: fijar X, su relación con Maestría y qué pasa con las cargas al alcanzar la quinta aplicación.
- **Respondida parcialmente — armas y repertorio:** cada personaje equipa hasta dos armas; las de dos manos ocupan ambos espacios y el equipo se cambia fuera del combate. Cada personaje desbloquea ataques al subir de nivel o conseguir armas, y elige seis de una lista para su repertorio activo. Cada ataque define daño físico o elemental, potencia, objetivos y coste de energía. Interpreto las cinco opciones generales ya enumeradas (Atacar, Aguantar, Investigar, Consumir objeto, Huir) como distintas de esos seis ataques equipados; confirmar esta lectura terminológica.
- **Respondida — requisito de arma:** los ataques obtenidos por un arma requieren tener equipada un arma compatible. Por ejemplo, un ataque de estoque no se puede ejecutar sin estoque.
- ¿Los tres deberían alcanzar el mismo daño por acción o el mismo aporte total con patrones distintos? ¿Qué queremos que sea útil en cada rol?
- Para cada sesión o tramo, ¿qué mecánica aprende el jugador, qué contenido ve, qué logra completar y cuánto dura?
- **Respondida parcialmente — progresión elemental de Sylvaine:** al avanzar por la torre se gana afinidad en Agua, Fuego o Viento; al llegar a un umbral se desbloquea su elemento asociado. La XP acumulada persiste entre intentos y se puede distribuir en mejoras permanentes del personaje, no solo afinidad inicial (también se mencionaron daño y Maestría inicial); la afinidad normal se reinicia en cada ascenso. Las mejoras permanentes se organizan en un árbol propio para cada personaje. Pendiente: ramas, si las elecciones serán excluyentes o acumulables, costes, límites y redundancias entre mejoras y afinidad de torre. Registro: [Pregunta 01 — Experiencia principal](Pregunta_01_experiencia_principal.md).
- ¿Cómo evita el juego que la dificultad sea una subida lineal sin descansos, descubrimientos o momentos de dominio?
- ¿Qué ayuda se ofrece si el jugador no entiende una reacción o pierde varias veces? ¿Cómo se puede reintentar rápido?
- ¿Qué debería descubrir un jugador nuevo durante los primeros minutos, antes de leer explicaciones largas?

## 6. Economía, inventario, historia y presentación

- ¿Cuál es la moneda y qué compra el jugador que le resulte útil o deseable?
- ¿Qué vende el mercader, qué servicios ofrece el herrero y cómo cambia su inventario entre pisos o carreras?
- ¿Cuántos objetos puede preparar cada personaje? ¿Usarlos consume una acción, AV o energía?
- ¿Qué pasa con los objetos preparados si el grupo huye, pierde o termina el combate?
- ¿Qué partes de la historia se cuentan durante la partida y cuáles pueden saltarse o consultarse después?
- ¿Cómo se enseñan estados y reacciones con señales visuales, animación, sonido y texto consistentes?
- ¿Qué formato final tendrán las claves de diálogo, hablantes, retratos, secuencias y movimiento durante conversaciones?
- ¿Qué localizaciones estarán listas para la primera versión y qué texto de prueba permite comprobar que el sistema está conectado?

## 7. Fórmulas y datos por comprobar

Antes de ajustar el balance, contrastar la misma acción en la fórmula escrita, la hoja de cálculo y el juego:

- ¿La constante del bono elemental es **1,2** o **12**? El GDD y los anexos no coinciden.
- ¿La fórmula de defensa pretende que el nivel del atacante aparezca en numerador y denominador? En el `DamageManager` actual esos términos se cancelan.
- ¿Qué representa el valor neutral de resistencia? En `Character` se inicializa en 1, mientras `DamageManager` calcula `1 - resistencia`; hay que confirmar que un valor por defecto no anule el daño.
- ¿El multiplicador elemental se aplica en el daño? `GetElementalFactor` existe en `DamageManager`, pero no participa en `CalculateDamage`.
- ¿Cómo se suman daño aditivo, vulnerabilidad, defensa, resistencias y daño de reacción? Asegurar que las mismas reglas se usan en GDD, Excel y código.
- ¿Los objetivos de daño por fase se han medido en Unity o son valores teóricos? ¿Incluyen reacciones, estados, mejoras de equipo y oleadas?
- ¿Las resistencias configuradas en los assets usan el mismo convenio que la fórmula?

## 8. Implementación y pruebas de experiencia

- ¿El turno del jugador ya puede elegir una acción y un objetivo desde una interfaz?
- ¿`CombatDirector` ejecuta la acción, aplica daño y estados, y avanza el combate, o todavía registra la decisión en consola?
- ¿Qué responsabilidad tendrá `ActionMoment` y qué datos necesita `SkillData` para resolver una habilidad?
- ¿Existe ya un agente de jugador además del agente básico de enemigos? ¿Cómo se devuelve el control a la interfaz tras una acción adicional?
- ¿Se puede completar un combate de principio a fin, incluida victoria, derrota, huida y recompensa?
- ¿La escena de combate y su flujo de entrada/salida están incluidos en la configuración de compilación prevista?
- ¿Cuánto tarda el primer combate y dónde duda un jugador que no conoce el proyecto?
- ¿Qué errores aparecen al repetir turnos, derrotar a todos los enemigos, retirar una unidad o empezar otra oleada?

**Observación del código revisado:** `CombatDirector.ProcessTurn()` obtiene una decisión del agente y la registra, pero todavía no resuelve sus efectos; `ActionMoment` y `SkillData` están vacíos. La cola de AV ya es una base concreta. Hay que volver a comprobar estos estados al integrar cambios posteriores.

## 9. GDD y organización del trabajo

- ¿Cuál archivo es la fuente de verdad: el GDD o los anexos? ¿Quién mantiene la versión consolidada?
- ¿Qué secciones del GDD siguen desactualizadas: nombre del juego, número de elementos, reacciones, duraciones, fórmula, índice y NPC?
- ¿Cada decisión pendiente tiene responsable, fecha y estado?
- ¿Qué debe resolverse antes de añadir más reacciones, economía o diálogos?
- ¿Qué criterio hará que el combate mínimo se considere suficientemente claro y entretenido para ampliarlo?

## 10. Orden de trabajo sugerido

1. Acordar el gancho, la experiencia MDA prioritaria y el bucle de una carrera.
2. Cerrar energía, acciones y consecuencias básicas de ganar, perder, huir y descansar.
3. Construir un combate mínimo: el trío, un enemigo, una interfaz funcional y dos o tres reacciones.
4. Verificar las fórmulas y sus valores neutrales en el código y en el juego.
5. Probar la sesión inicial con jugadores nuevos; registrar duración, confusiones y acciones elegidas.
6. Ajustar los roles y el ritmo con datos de juego.
7. Integrar gradualmente pisos, recompensas, más reacciones, economía y diálogos.
8. Consolidar los acuerdos y las pruebas en el GDD para que los anexos no diverjan.
























































