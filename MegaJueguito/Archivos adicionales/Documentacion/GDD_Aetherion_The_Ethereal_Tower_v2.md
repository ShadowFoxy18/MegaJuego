# GDD — Aetherion: The Ethereal Tower

**Documento de visión global**  
**Versión:** 1.0  
**Fecha:** 10 de diciembre de 2026  
**Proyecto:** MegaJuego  
**Motor:** Unity 6  
**Plataforma objetivo:** PC

## 1. Visión del juego

*Aetherion: The Ethereal Tower* es una aventura de rol centrada en un trío de héroes que explora una torre cambiante, combate criaturas nacidas de la corrupción y desarrolla nuevas formas de cooperar entre sí. Cada expedición combina exploración de mazmorras, decisiones de ruta, gestión de recursos y combates tácticos por turnos.

La experiencia se apoya en una idea principal: el jugador no se limita a elegir el ataque más fuerte, sino que decide **qué personaje conviene que actúe, qué oportunidad debe preparar y qué recursos merece la pena gastar**. Kael aporta fuerza física; Sylvaine prepara efectos elementales; Cassian amplifica, protege y utiliza el poder del Éter. Sus fortalezas diferentes convierten la coordinación del equipo en el centro del juego.

### Fantasía para el jugador

El jugador lidera a un grupo unido por motivos personales, aprende a dominar la torre y sus elementos, descubre cómo los héroes pueden cubrirse mutuamente y transforma cada hallazgo en nuevas posibilidades tácticas. La progresión combina el crecimiento permanente del grupo con mejoras que solo acompañan a la expedición actual.

### Pilares de diseño

1. **Un trío que funciona en conjunto:** los personajes se complementan y cada uno tiene una especialidad reconocible.
2. **Decisiones tácticas con consecuencias visibles:** la elección de personaje, acción, objetivo y gasto de energía cambia el estado del combate.
3. **Elementos que crean oportunidades:** aplicar marcas y combinar elementos transforma una ventaja preparada en una reacción que se puede leer y aprovechar.
4. **La torre invita a arriesgarse:** el jugador escoge rutas, recompensa, descanso o retirada según su estado y ambición.
5. **La progresión amplía el repertorio:** niveles, equipo, habilidades y afinidades dan nuevas maneras de jugar sin borrar la identidad del trío.
6. **La historia nace de la aventura:** la corrupción, la torre y las metas personales de los héroes se descubren mientras se juega.

## 2. Mundo y premisa narrativa

En el pasado, pilares negros de energía Etérea se alzaron y sometieron regiones enteras. Un grupo de héroes logró detener su expansión, pero sus hazañas se han perdido con el paso del tiempo. En el presente, sobreviven unas pocas civilizaciones que aún luchan contra la corrupción. Desde una de ellas, una nueva expedición parte hacia una torre que amenaza con extender de nuevo su influencia.

Los tres protagonistas llegan a la torre por razones distintas. Sus historias personales se entrelazan con el destino de las ciudades, el origen de las criaturas Etéreas y la memoria de quienes se enfrentaron antes a las torres. Cada piso representa un paso más hacia la fuente del peligro y una nueva parte de la historia del mundo.

### Protagonistas

| Personaje | Identidad | Motivación | Función en el grupo |
|---|---|---|---|
| **Kael** | Guerrero tabaxi, líder del grupo. Reservado, directo y distante. | Vengar la muerte de su esposa aventurera y regresar con su hija. | Daño físico directo y aprovechamiento de enemigos expuestos. |
| **Sylvaine, “Sylphie”** | Maga élfica. Lógica y sensible, de trato frío. | Encontrar a su amiga íntima, desaparecida mientras exploraba una torre. | Aplicar elementos, preparar reacciones y crear fuentes de daño elemental. |
| **Cassian** | Bardo humano. Reservado, carismático y entrometido; su miedo escénico contrasta con su deseo de contar historias. | Preservar los cantares de su reino, destruido por las torres, y mantener viva su historia. | Usar Éter para apoyar, debilitar enemigos y potenciar al equipo. |

Los héroes son No-Etéreos. Las razas enemigas y los monstruos nacen del Éter y son Etéreos. Esta diferencia representa el conflicto fundamental del mundo y guía la silueta, los efectos y la identidad de las criaturas.

## 3. Estructura general de la aventura

### La ciudad

La ciudad es el espacio de descanso y preparación entre incursiones. El jugador organiza el equipo, revisa objetos, prepara los repertorios de ataques y convierte los recursos de la torre en mejoras. Sus servicios —como la taberna, la boticaria, el herrero y el guardado— acompañan el avance y acercan las historias de los protagonistas a la vida de las personas afectadas por las torres.

### La torre

La aventura principal se desarrolla en una torre dividida en pisos y zonas temáticas. El recorrido conduce desde un bosque inicial a una llanura helada y, finalmente, a un castillo. Cada piso contiene una red de salas conectadas. Al entrar en una sala, el jugador puede leer las salidas disponibles y escoger qué camino explorar; la distribución variable hace que los ascensos tengan distintas rutas y encuentros.

Las salas pueden presentar combates, recursos, personajes, mercaderes, descansos, eventos o accesos a la siguiente sección. El objetivo es que cada decisión de ruta tenga una lectura sencilla: qué se arriesga, qué se puede obtener y cómo afectará al estado del grupo.

### Regreso y continuidad

El equipo puede avanzar por la torre, recuperarse en puntos de descanso o retirarse para conservar el progreso logrado. Volver a una expedición desde un descanso implica entregar una parte de los recursos reunidos. Si el grupo queda completamente derrotado, un objeto de rescate lo salva de perderlo todo; al regresar a la ciudad, el rescate vuelve a estar disponible.

La aventura equilibra dos escalas de avance: lo que los héroes consiguen durante un ascenso y el conocimiento o experiencia que mantienen entre intentos. Así, una expedición arriesgada puede terminar antes de llegar a la cima y aun así dejar al jugador más preparado para la siguiente.

## 4. Bucle de juego

### Bucle de expedición

1. Preparar personajes, armas, ataques y objetos en la ciudad.
2. Entrar en la torre y avanzar por salas conectadas.
3. Explorar, combatir y recoger monedas, objetos, experiencia y afinidad elemental.
4. Elegir entre caminos con distintos riesgos y recompensas.
5. Usar recursos y servicios cuando convenga, y decidir si continuar o retirarse.
6. Convertir las recompensas en equipo, mejoras y opciones permanentes.
7. Volver a la torre con un grupo más desarrollado y más conocimiento del desafío.

### Bucle de combate

1. Leer el orden de acción, la situación de los enemigos y los estados activos.
2. Escoger qué personaje actúa y qué capacidad del repertorio utiliza.
3. Aplicar daño, defensa, objetos, investigación o elementos.
4. Crear o aprovechar reacciones y estados alterados.
5. Actualizar la barra de acción, la energía y la situación de los combatientes.
6. Continuar hasta vencer, huir o ser derrotado.
7. Recibir la recompensa y regresar a la exploración.

## 5. Combate táctico

### Orden de acción y AV

El combate se organiza mediante una barra de acción basada en AV. Cada personaje y enemigo progresa hacia su turno de acuerdo con su velocidad. El jugador observa el orden previsto y adapta su plan: actuar con rapidez, reservar energía, preparar una debilidad o permitir que otro miembro del equipo tome la iniciativa.

La velocidad, los cambios de AV y las acciones adicionales dan forma al ritmo del combate. Las decisiones más importantes deben permanecer visibles, para que el jugador comprenda cuándo actuará cada unidad y por qué cambia el orden.

### Acciones del grupo

- **Atacar:** escoger una capacidad del repertorio de seis ataques activos del personaje.
- **Aguantar:** reducir el daño recibido y recuperar parte de la energía del personaje.
- **Investigar:** descubrir debilidades, resistencias y reacciones que el grupo puede aprovechar.
- **Consumir objeto:** utilizar un recurso del inventario compartido y asignado al equipo.
- **Huir:** abandonar un encuentro haciendo que cada miembro del grupo ceda su turno hasta que el equipo pueda escapar.

### Aturdimiento y ataque encadenado

Al aturdir a un enemigo, el jugador puede escoger a uno de los tres protagonistas para aprovechar la apertura con un ataque adicional. Esta recompensa destaca la coordinación: el jugador decide quién convierte la oportunidad en daño, aplicación elemental o apoyo a una reacción.

### Roles del trío

**Kael — fuerza directa.** Kael es la opción para infligir daño físico elevado y aprovechar ventanas de vulnerabilidad. Su repertorio físico abarca ataques contundentes, cortantes y perforantes. El tipo depende del arma y del ataque elegido. Las armas contundentes pueden romper defensa, las cortantes pueden causar laceración y las perforantes pueden beneficiarse de impactos repetidos.

**Sylvaine — preparación elemental.** Sylvaine aplica elementos con eficacia y convierte marcas en reacciones. Su daño se genera sobre todo mediante reacciones y efectos o criaturas elementales creados por sus habilidades, mientras que su daño directo es más limitado. Puede cambiar de elemento frente a resistencias y coordinar con Cassian para abrir paso a un tipo de daño concreto.

**Cassian — apoyo Etéreo.** Cassian utiliza Éter para debilitar, proteger y potenciar el daño del equipo. Éter no se combina directamente con Físico; para que sus efectos interactúen con otro elemento, Sylvaine prepara una aplicación elemental compatible. Su fuerza está en crear mejores oportunidades para los demás, no en superar a Kael en daño físico.

### Armas y ataques

Cada protagonista puede llevar hasta dos armas; un arma de dos manos utiliza ambos espacios. Las armas permanecen equipadas durante cada encuentro y se cambian fuera del combate. Algunas desbloquean ataques específicos y otras capacidades se aprenden al subir de nivel.

El jugador elige seis ataques desbloqueados para cada repertorio activo. Un ataque ligado a un arma requiere que el personaje lleve equipada un arma compatible. Cada capacidad define su tipo de daño, potencia, objetivos y gasto de energía. Las armas también pueden modificar la forma de apoyar al equipo: un escudo puede facilitar una guardia después de atacar, mientras que ciertas técnicas pueden provocar a los enemigos.

## 6. Elementos, estados y reacciones

El sistema contempla Hielo, Físico, Fuego, Agua, Eléctrico, Naturaleza, Viento, Éter y Lumen. Físico se trata como una familia de daños de arma —contundente, cortante y perforante—, mientras que los otros tipos tienen aplicaciones y combinaciones elementales.

### Afinidad inicial y descubrimiento

Sylvaine comienza con Agua, Fuego y Viento. Durante las expediciones puede obtener afinidad en esos elementos. Alcanzar umbrales de afinidad abre elementos asociados: Hielo con Agua, Electricidad con Fuego y Naturaleza con Viento. La torre también introduce esos elementos y enseña cómo usarlos.

Al terminar un ascenso, la afinidad conseguida dentro de esa expedición se reinicia. La experiencia acumulada permanece y puede invertirse en mejoras permanentes del árbol de cada personaje. La progresión temporal favorece la adaptación durante la partida; la permanente amplía las opciones disponibles en expediciones futuras.

### Corrupción y Éter

Éter expresa la influencia corruptora de las torres. Al aplicarlo, Cassian puede añadir cargas de Corrupción Etérea. Cada carga dura tres turnos y una nueva aplicación renueva su duración. Mientras el enemigo tenga cargas y no se encuentre bajo el estado Corrupción, cada golpe aliado añade daño adicional según la cantidad de cargas. Durante el estado Corrupción, ese bono de cargas se suspende.

Al acumular aplicaciones suficientes, Corrupción puede abrir una fase de vulnerabilidad que reduce la resistencia elemental enemiga. Así, Cassian prepara el objetivo y el resto del equipo aprovecha la apertura con ataques o reacciones.

### Lumen y purificación

Lumen representa la fuerza opuesta a la corrupción: puede purificar estados dañinos, proteger y sanar. Su despertar acompaña un momento clave de la historia del grupo en el segundo piso, cuando Cassian salva a Kael. El contraste entre Éter y Lumen conecta la progresión del bardo con el conflicto central del mundo.

### Reacciones

Las aplicaciones elementales se combinan para crear resultados ofensivos, defensivos o de control. Algunos ejemplos del repertorio son:

- Hielo ralentiza; combinado con Agua puede congelar y dejar al enemigo vulnerable a ataques físicos o de Fuego.
- Fuego y Hielo producen una reacción de daño amplificado; Fuego y Agua pueden provocar Vaporizado.
- Electricidad puede electrocutar y combinarse con Agua o Fuego para potenciar o extender sus efectos.
- Naturaleza puede enredar y preparar reacciones futuras al combinarse con Electricidad o Agua.
- Viento puede extender efectos elementales a enemigos cercanos.
- Éter crea corrupción y debilita; Lumen ayuda a purificar y sanar.

Las reacciones comparten una regla de presentación: el jugador debe entender qué aplicación las activó, qué efecto resultó y durante cuánto tiempo beneficiará o perjudicará al equipo. Las combinaciones deben ampliar las decisiones del trío y evitar cadenas de efectos difíciles de seguir.

## 7. Desarrollo de personajes y progresión de niveles

La progresión combina cuatro fuentes que se complementan: **nivel y características**, **armas y equipo**, **árboles de habilidades permanentes** y **afinidad obtenida en la torre**. El poder final de cada personaje surge de cómo se combinan, no de una sola cifra.

### Nivel y características

Los personajes suben de nivel a medida que reúnen experiencia en la aventura. Cada nivel mejora sus estadísticas y refuerza su perfil. Las características previstas son:

| Característica | Perfil que refuerza |
|---|---|
| **Fuerza (Fue)** | Ataque físico, defensa, vida y daño crítico. |
| **Destreza (Des)** | Ataque, defensa, maestría y probabilidad crítica. |
| **Inteligencia (Int)** | Daño elemental, maestría y atributos críticos mágicos. |
| **Sabiduría (Sab)** | Maestría, daño elemental y probabilidad crítica. |
| **Constitución (Con)** | Vida, defensa y una contribución menor al ataque. |

Los valores iniciales y el crecimiento reflejan el papel de cada protagonista: Kael destaca en el daño físico, Sylvaine en maestría y daño elemental, y Cassian en apoyo y capacidades Etéreas. La experiencia se distribuye a través de la torre para que la subida de nivel acompañe el avance de los pisos y mantenga un ritmo de mejora reconocible.

### Árboles permanentes

La experiencia que el jugador conserva entre expediciones se invierte en árboles de mejora individuales. Estos árboles se centran principalmente en desbloquear ataques, movimientos y multiplicadores mejores, más que en sumar grandes cantidades de estadísticas. El objetivo es que las mejoras permanentes amplíen el repertorio y personalicen el estilo de cada personaje.

### Afinidad de expedición

La afinidad se gana durante el ascenso y permite desarrollar temporalmente los elementos de Sylvaine. Las decisiones de ruta y las recompensas determinan qué afinidades se fortalecen y qué elementos asociados se desbloquean en esa partida. Al concluir la expedición, esa afinidad vuelve a su punto inicial, de manera que cada nuevo ascenso ofrece otra oportunidad de construir el recorrido elemental.

### Armas, equipo y conjuntos

El equipo aporta estadísticas, efectos y acceso a capacidades. Algunas piezas son versátiles y se pueden compartir entre personajes; otras se diseñan para reforzar una identidad o forma de jugar concreta. Los conjuntos pueden ofrecer bonificaciones al combinar varias piezas. El equipo se convierte así en una forma de cubrir una carencia del grupo o llevar más lejos la especialidad de un héroe.

### Economía y preparación

Las monedas y los objetos hallados en la torre se utilizan en la ciudad y con mercaderes. El herrero ofrece mejoras, reparación o creación de objetos, y la boticaria apoya la supervivencia durante los primeros ascensos. La gestión del inventario compartido permite decidir qué recursos lleva cada personaje y cuándo conviene gastarlos.

## 8. Ritmo y metas de progresión

La primera hora introduce el combate, las reacciones y las capacidades del equipo, junto con los sistemas básicos de la ciudad y el guardado. La boticaria acompaña la primera etapa; el herrero aparece después de completar la primera planta del piso 1. La primera planta enseña a sobrevivir con los recursos encontrados durante la expedición. Al terminar el piso 1, Sylvaine amplía su repertorio elemental. En el piso 2, la historia de Cassian y Kael abre el camino hacia Lumen. Tras el piso 3 comienza el postgame.

| Hito de aventura | Tiempo acumulado orientativo | Daño objetivo por personaje y ventana de 200 AV |
|---|---:|---:|
| Introducción de sistemas | Primera hora | 1.000 |
| Final del piso 1 | 3–5 horas | 15.000 |
| Final del piso 2 | Cerca de 10 horas | 35.000 |
| Final del piso 3 | Cerca de 15 horas | 50.000–55.000 |
| Postgame | Después de la historia principal | Escalado aproximado de 50.000 a 100.000 |

Los valores de daño representan a **cada personaje**, no el total del grupo, a lo largo de 200 AV. Sirven para dar forma al ritmo de crecimiento: la introducción debe permitir entender las acciones; cada piso abre nuevas opciones; el postgame prolonga la optimización del equipo y sus estrategias.

## 9. Pisos y biomas

### Piso 1 — The Forest

El bosque es la primera prueba real de supervivencia. Presenta la exploración por salas, los recursos de la torre, la boticaria, las afinidades iniciales y las primeras combinaciones. Slimes elementales, Grud, Setas, Trolls y la Capa Voladora muestran distintas formas de responder a amenazas. La primera planta introduce el papel del herrero; completar el piso expande las opciones elementales de Sylvaine.

### Piso 2 — Frozen Plain

La llanura helada aumenta la exigencia táctica y amplía la lectura de estados y resistencias. Lobos que cambian al enfadarse, piñas de hielo y el Yeti exigen adaptar el grupo y los elementos usados. La búsqueda y rescate de Kael por parte de Cassian vincula la historia con el despertar de Lumen.

### Piso 3 — The Castle

El castillo conduce la historia hacia el conflicto central de las torres y cierra la progresión principal del ascenso. Su repertorio de enemigos, jefes, salas y desenlace representa la culminación de los sistemas aprendidos en los dos pisos anteriores.

### Postgame

Después del tercer piso, el jugador continúa desarrollando al grupo y optimizando combinaciones, equipamiento y habilidades. La progresión de daño deseada permite que cada personaje alcance, de forma aproximada, valores entre 50.000 y 100.000 por ventana de 200 AV.

## 10. Presentación audiovisual e interfaz

### Dirección de arte

Aetherion utiliza una dirección visual de pixel art que contrasta la calidez de la ciudad con la presencia extraña y amenazadora de las torres. Las siluetas de los personajes y enemigos deben ser reconocibles; los efectos elementales deben comunicar con claridad la afinidad y el resultado de cada acción. La presentación combina encanto de aventura con una amenaza creciente, manteniendo consistencia entre sprites, escenarios, interfaz y efectos.

### Interfaz

La interfaz prioriza información útil para elegir la siguiente acción:

- orden de AV y próximas acciones;
- vida y energía de personajes y enemigos;
- repertorio de seis ataques y sus costes;
- armas compatibles y objetos disponibles;
- afinidades, marcas, resistencias y duración de estados;
- reacciones que una aplicación puede activar;
- efectos de Corrupción, aturdimiento e investigación.

Los efectos visuales y sonoros refuerzan la lectura: preparación, impacto, reacción y resultado deben percibirse como partes de una misma cadena causal. Los textos mantienen un tamaño legible y la información importante no depende únicamente del color.

## 11. Alcance de la experiencia

La aventura principal está organizada alrededor de la ciudad, tres pisos temáticos, el trío protagonista, el combate por AV, el repertorio de ataques, las reacciones y la progresión dual de expedición y mejora permanente. Los servicios, la economía, las rutas de mazmorra y la narrativa conectan esos sistemas en una experiencia de ascenso y regreso.

La prioridad de diseño es que el jugador pueda vivir esa fantasía de equipo en un ciclo completo: prepararse, entrar en la torre, tomar decisiones, coordinar a los héroes, recibir una recompensa significativa y crecer. Cada ampliación de contenido refuerza ese recorrido y la identidad de Aetherion.

## 12. Identidad resumida

**Aetherion: The Ethereal Tower** es una aventura de ascenso y descubrimiento donde el jugador guía a tres héroes complementarios a través de una torre cambiante. El progreso combina niveles, equipo y habilidades permanentes con afinidades temporales que se construyen durante cada expedición. En combate, decidir quién actúa y cómo prepara al siguiente miembro del grupo es la clave para transformar las debilidades enemigas en oportunidades.
