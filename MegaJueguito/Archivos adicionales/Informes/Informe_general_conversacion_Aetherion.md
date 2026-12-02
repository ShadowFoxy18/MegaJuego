# Informe general de la conversación del proyecto

**Proyecto:** Aetherion: The Ethereal Tower / MegaJuego  
**Alcance:** síntesis de las decisiones, propuestas y tareas tratadas en este chat.  
**Fecha de actualización:** 2 de diciembre de 2026

## Cómo leer este informe

El chat recoge diseño de juego, implementación en Unity, organización de archivos y materiales de progresión. Para no convertir ideas en decisiones por accidente, cada punto se entiende como **acordado** cuando el usuario lo afirmó expresamente; **provisional** cuando se presentó como objetivo o idea por revisar; y **abierto** cuando se indicó que todavía hay que definirlo. El informe resume la conversación, no sustituye al GDD ni a los scripts.

## Proyecto, archivos y documentación

Se pidió revisar a fondo la carpeta de MegaJueguito, recorriendo Unity, modelos de Blender aún sin exportar, referencias y materiales de trabajo. A partir de ese contenido se planteó crear una base de conocimiento del juego separando narrativa, visual/diseño y lógica. El Word del GDD debe ser el pilar de referencia: se va adaptando y mejorando con nuevas decisiones, no se toma cada propuesta aislada como una versión definitiva.

También se organizaron los materiales de «Archivos adicionales» en documentación, información, informes y artefactos. Se trabajó con Markdown, Excel, Word, presentaciones y otros recursos derivados del proyecto. Se pidió un nuevo GDD Word con los apartados pertinentes, procurando que se centre en lo que ya existe, con prosa y sin llenar el documento de listas de tareas pendientes.

En conversaciones posteriores se habló de crear un vídeo a partir de la valoración general del proyecto y de la cuenta de itch.io: cómo subir juegos y editar su página. No se acordó un nombre definitivo para el grupo. «DisfuncionalCatNeighbor» generaba reparos por «disfuncional»; la línea de «Vecino Gato Caótico» gustaba, pero se descartó la idea de usar «Next Door» y no quedó un nombre final.

## Mundo, personajes y estructura narrativa

La aventura se organiza alrededor de una torre con pueblo, mazmorra y varios pisos. Los personajes mencionados en la progresión son la maga, el bardo y el guerrero. El bardo obtiene Lumen en el piso 2 al salvar al guerrero. La maga desbloquea elementos adicionales al completar el piso 1. El postgame comienza después del piso 3.

El detalle de la historia y su construcción debe seguirse contrastando con el Word/GDD existente. En este chat se definieron algunos hitos y relaciones entre personajes, pero no se cerró una sinopsis completa ni todos los detalles narrativos de cada piso.

## Elementos y reacciones

### Principios de diseño discutidos

Se decidió que agua, hielo, fuego y electricidad no reaccionen por sí solos: sus efectos de reacción se producen al combinarse entre ellos o con otros elementos y estados. El elemento físico es necesario para personajes sin afinidad etérea y, según lo acordado, su única reacción será **Quebradizo**, al combinarse con **Congelado**. La idea elegida es que el golpe contundente rompa el hielo y que el ataque que provoca la reacción inflija un 30 % más de daño. No se quieren añadir más reacciones físicas por ahora.

Se distinguieron tres clases de reacción. Las **transformativas** producen efectos sobre los usuarios; las **aditivas** añaden daño a ataques posteriores o al daño que recibe un objetivo afectado; las **multiplicativas** aumentan el daño del ataque que desencadena la reacción. El tipo elegido describe cómo se aplica el efecto y debe mantenerse claro al registrar cada reacción.

El éter puede reaccionar consigo mismo y con reacciones/estados ya presentes. Su papel discutido es alterar o amplificar esos estados, por lo que la interacción debe especificar qué estado se conserva, cuál se transforma y cuál desaparece. Se nombraron **Prisión Etérea** para agua + éter y **Descarga Etérea** para electricidad + éter. Si se aplica corrupción a un usuario con agua y electricidad/Sobrecarga, las interacciones con agua y electricidad deben resolver sus reacciones etéreas y limpiar Sobrecarga, en lugar de conservarla junto a ellas. También se aclaró que, si un usuario tiene Vórtice y Enredo y recibe Corrupción, ambos estados se corrompen y quedan afectados por el éter.

### Cargas etéreas y daño

Se propuso que las cargas etéreas acumulen hasta cuatro niveles. La progresión de ejemplo para el daño base por carga fue 20, 40, 60 y 80. La fórmula discutida aplica un porcentaje de Maestría al daño base de la carga: `dañoBaseCarga × porcentaje de Maestría`. El objetivo de diseño es que el daño sea aditivo y dependa tanto de las cargas como de la Maestría. Se habló de una duración de dos turnos para las cargas/efecto. El valor final del porcentaje, el modo exacto de contabilizar cada carga y la curva de XP/Maestría no quedaron cerrados.

Para el escalado general de reacciones se pidió revisar una curva que empieza en multiplicador 1 con Maestría 0 y sube con la Maestría. La forma que se planteó fue `1 + Multiplicador base × ((Maestría × Numerador) / (Maestría + Denominador))`, usando 0,5 como multiplicador base para que el resultado medio ronde 1,5. Se planteó un control editable de Maestría de 0 a 1300 y gráficas por reacción. La calibración definitiva debe revisarse con la curva real de personajes y el límite de daño deseado.

### Reglas de propagación y límites de bucles

Se corrigió que el Huracán Elemental normal no es un aplicador infinito: propaga el elemento en tres instancias y causa daño durante el proceso. El Huracán Elemental Etéreo propaga cinco instancias. Si estas alcanzan usuarios con otros elementos, ocurre la reacción entre el elemento del huracán y el del usuario y se generan tres huracanes del elemento que ya tenía ese usuario; esos huracanes son normales y no crean nuevas instancias adicionales. Esta regla limita la recursión.

**Granizo Etéreo** se considera un efecto independiente de los usuarios que actúa periódicamente; por eso no hay un estado de usuario que lo rompa. Se concluyó que no debe diseñarse como si fuera un estado normal aplicable a un personaje.

No se acordó una reacción directa entre Naturaleza y Viento: se rechazó **Esporas Errantes** y se descartó esa combinación directa. Viento/Huracán puede interactuar con Naturaleza y con Viento cuando su propagación entra en contacto con esos elementos, pero el resultado depende de la reacción que porte o genere el huracán; no equivale a una reacción base Naturaleza + Viento.

Durante el diseño se revisaron las capturas del mapa de elementos y reacciones, estados como Mojado, Helado, Quemado, Electriz(i)ado, Enredo, Vórtice, Corrupción, Lumen y diversos estados etéreos. Se compararon comportamientos como Florecimiento, Enredo y Enredo Corrupto para detectar duplicaciones. Los nombres, fórmulas, prioridades y duraciones de todas las reacciones deben contrastarse con el Word/GDD actualizado antes de tratarlos como definitivos. Vaporizado y Derretido se excluyeron temporalmente de una revisión anterior mientras se migraba el contenido del Word.

## Combate por turnos y acciones

Se analizó el combate ya creado en scripts y se propuso una cola de acciones inspirada en la lectura de turnos de Honkai: Star Rail. La distinción acordada para el diseño es:

- **Acciones normales:** pertenecen a la cola principal y actúan al alcanzar su AV.
- **Acciones adicionales sin prioridad:** se añaden a una cola adicional ordenada y esperan su turno.
- **Acciones adicionales con prioridad:** actúan inmediatamente, según la prioridad definida.

La propuesta es que una reacción pueda crear una acción adicional y que esta se resuelva cuando le corresponda en esa cola. Falta fijar reglas de orden, prioridad, cancelación, límites por turno y cómo interactúa cada clase de reacción con la cola. Las acciones normales se expresaron en AV; para la progresión de personajes se acordó evaluar el daño en una unidad de 200 AV por turno.

## Progresión del jugador, sesiones y hitos

El perfil de referencia elegido fue un jugador **habitual**, estimado en 3–4 sesiones por semana y 1–2 horas por sesión. Para cálculos de referencia se usó el punto medio de 3,5 sesiones y 1,5 horas, es decir, 5,25 horas por semana. Es una hipótesis de diseño, no una medición de jugadores reales.

Los tiempos acumulados planteados fueron: la primera hora para aprender combate, reacciones, capacidades del equipo y sistemas básicos del pueblo como taberna y guardado; entre 1 y 2 horas para llegar a la primera planta del piso 1; entre 3 y 5 horas para completar el piso 1; cerca de 10 horas para completar el piso 2; y cerca de 15 horas para completar el piso 3. La herrería y la boticaria no forman parte de lo que se enseña en la primera hora. El piso 1 se concibe como el tutorial real, donde el jugador aprende usando objetos encontrados y el apoyo de la boticaria. Tras superar la primera planta del piso 1 aparece el herrero, con funciones contempladas de creación, reparación y mejora de objetos.

El usuario quiere que los hitos se indiquen en función de la XP aunque no se entregue una recompensa. La recompensa, si existe, es una asociación opcional al hito. Aún no se ha definido cuánto XP se gana, qué acciones la otorgan ni los umbrales de XP para cada hito.

La captura de referencia mostraba sesiones, horas, XP, semanas y columnas de recompensas. Se tomó como estructura de ejemplo, no como contenido del juego de motos de la imagen. Se pidió acotar el Excel a sesiones/días/horas/XP/semanas/hitos, sin mezclar DPS, características ni otras simulaciones. El libro **Xp provisional.xlsx**, en la hoja **Ritmo y Hitos**, quedó reducido a una tabla por sesión con fecha, horas acumuladas, XP acumulada, semana y hito alcanzado por XP; incluye los hitos de mecánicas, planta/pisos y postgame, con objetivos de XP vacíos para completar más adelante.

El Excel actual registra partidas reales: las fechas, horas acumuladas y XP se introducen a mano; la semana se calcula desde la fecha y el hito depende de los umbrales. Esto no es todavía una simulación automática a partir de sesiones por semana, horas por sesión y XP por sesión. El tema de PJU analizado después propone justamente usar esas premisas para generar una proyección. También queda por decidir si las semanas del modelo se asignarán por calendario real o por bloques de sesiones previstos; ambas vistas sirven para propósitos distintos.

## Progresión y estadísticas de los personajes

Se plantearon tres vías que contribuyen juntas al poder/DPS: las **características** aumentan estadísticas base; el **equipamiento y los conjuntos** permiten cubrir carencias o potenciar fortalezas; y la **rama permanente de habilidades** se centra sobre todo en tipos de ataque, movimientos y multiplicadores. El peso total de la progresión debe surgir de las tres vías, no de una sola.

Se propusieron cinco características inspiradas en D&D: **Fue**, centrada en ataque, defensa, vida y daño crítico; **Des**, en ataque, defensa, Maestría y probabilidad crítica; **Int**, en daño elemental, Maestría y críticos; **Sab**, en Maestría, daño elemental y probabilidad crítica; y **Con**, sobre todo en vida, luego defensa y menos ataque. Se mencionó un total de seis, pero solo se definieron estas cinco. También se propuso como inspiración que 10 equivalga a modificador 0 y que cada dos puntos den un modificador, y que al subir de nivel el personaje reciba uno o dos puntos de característica. Son ideas pendientes de decidir y convertir en fórmulas.

El nivel de los personajes está vinculado al avance por la torre; el nivel inicial y la XP necesaria para subir deben ajustarse con simulaciones. Se exploró como referencia Pokémon la relación entre estadísticas, nivel, IV, EV y curva de experiencia, y se pidió una visualización de subida de nivel inspirada en Pokémon y Mario & Luigi: mostrar las características, animar sus aumentos y cerrar con un resumen total. La intención es conservar la claridad del progreso y que los aumentos se entiendan, sin copiar sistemas aleatorios que dificulten el equilibrio de los protagonistas.

### Objetivos preliminares de daño

El término DPS se usa en el proyecto para el daño que hace **cada personaje durante un turno de 200 AV**, no el daño total del equipo. Los objetivos propuestos fueron 1.000 durante la introducción de combate, 15.000 al final del piso 1, 35.000 al final del piso 2 y 50.000–55.000 al final del piso 3. Para el postgame se planteó progresar de unos 50.000 a 100.000 si el alcance del proyecto lo permite. Son objetivos de diseño que requieren simulación y ajuste, no cifras verificadas dentro del juego.

## Implementación en Unity

### Movimiento y jerarquía del personaje

Se trabajó en el movimiento del personaje en el pueblo y se corrigió una interpretación inicial de la jerarquía. El objeto que debe moverse es el `Player` raíz, que desplaza el conjunto; la visual de `MAGA3` es hija y no es imprescindible para la lógica del movimiento. El collider y el rig pertenecen a la parte lógica. El movimiento debe respetar el collider y chocar con el Tilemap de paredes configurado con la etiqueta/capa apropiada (`Wall`, según la configuración discutida). La prioridad es que la estructura sea comprensible para otras personas del equipo y que el Empty seleccionado desde el Inspector tenga los componentes necesarios.

### Interacción genérica

Se propuso un objeto de interacción genérico, asociado a un personaje de pruebas, que detecta cuándo entra, permanece y sale el jugador de un radio. El detector notifica al EventSystem o llama a scripts de evento externos para ejecutar las funciones concretas. Así se busca reutilizar la base en puertas, enemigos y otras interacciones. También se pidió poder activar o desactivar desde el script un círculo visual de radio. Se habló de `Invoke` y de por qué requiere un `GameObject` como argumento en esa implementación.

### Teletransporte y fundido

`RoomTeleport` debe trasladar al jugador de un punto/sala a otro con fundido a negro y mantener la pantalla negra hasta que el traslado termine. El usuario indicó que los dos extremos son gemelos: al teletransportarse de A a B, el destino B y su zona de interacción no deben activarse de inmediato dentro del radio de llegada. Deben reactivarse cuando el jugador salga de ese radio, para permitir el retorno sin crear un bucle de teletransportes.

Se diseñó un canvas global adjuntado a un script encargado de las funciones de oscurecer, aclarar y conmutar el canvas (activar/desactivar según su estado). También se pidió un booleano de activar al inicio y una función que active o desactive conforme a ese valor. `EnsureBlackPanel` se trató como una rutina para garantizar la existencia/configuración del panel negro que usa el fundido. Se aclaró la asignación del Canvas, la imagen y el `CanvasGroup` para controlar la opacidad/interacción del fundido.

### Localización y diálogos

Se propuso separar el sistema en: un componente que detecta el contexto/evento actual; una base central con los diálogos; un lector que obtiene el fragmento correcto; y una capa que traduce los datos al Canvas. La comunicación se pensó con enums y keys, con JSON como fuente de textos.

La key de conversación se planteó como una letra de contexto (pueblo `P`, dungeon `D` o genérico `G`) seguida de tres dígitos para el segmento narrativo. Cada línea tendría un identificador de hablante, posición de imagen (`I` o `D`) y numeración secuencial de diálogo. Se quiere que un lector interprete ese formato y lo presente como una conversación continua. La convención es una propuesta de estructura; queda precisar el formato final, validación de claves, idiomas y herramientas de autoría antes de llenar el JSON con textos.

## Material de PJU y su relación con el proyecto

El PDF **PJU_UT3_Sistemas de un videojuego** trata sistemas y mecánicas, las 3C, acciones, cámara, controles y ergonomía, y dedica una sección a progresión y tutoriales. Para este proyecto, su aportación principal es pensar el avance como un viaje del jugador, repartir el aprendizaje gradualmente, definir sesiones y horas según un perfil, modelar XP cuando sea útil, diferenciar crecimiento horizontal/vertical y probar el equilibrio coste-beneficio.

El tema recomienda enseñar mediante la acción en un entorno seguro, conectar conceptos nuevos con los anteriores y no cargar el tutorial con explicaciones innecesarias. Esto refuerza la idea de que la primera hora y el piso 1 tengan funciones didácticas distintas y complementarias.

## Artefactos de cálculo: reacciones, estadísticas y AV

Además de la hoja de progreso del jugador, se solicitaron herramientas interactivas para comparar el escalado del combate. Para las reacciones, se pidió un desglose por reacción, controles editables de Maestría entre 0 y 1300 y una gráfica debajo de cada desglose. La vista debía agrupar los apartados para poder elegir qué reacción consultar y ajustar los números sin mezclar el panel de controles con las gráficas. La fórmula se cambió de `Multiplicador base × curva` a `1 + Multiplicador base × curva`, con 0,5 como base para que el resultado parta de 1 en Maestría cero y crezca hacia el valor objetivo.

También se diseñó una hoja de ritmo de acciones por AV. La velocidad y el número de acciones por personaje deben estar vinculados: editar la SPD cambia la cantidad de acciones y editar la cantidad de acciones ajusta la SPD. Se quiere poder elegir entre inicio, mitad y final de la progresión. La referencia de velocidad inicial que se anotó fue Maga 2, Bardo 3 y Guerrero 1 acciones, manteniendo el orden de velocidad indicado por el usuario. Como objetivos generales, cada personaje debería hacer aproximadamente 1–2 acciones al inicio y 5–6 al final.

La gráfica principal debía abarcar cuatro turnos, marcar en qué AV actúa cada personaje y dejar visibles las diferencias de tiempo entre sus acciones. Se pidió una tercera gráfica para comparar dos turnos en los escenarios de inicio, mitad y final. La presentación debía separar las secciones de SPD y estadísticas, con selección de gráficos. Además, las estadísticas debían acumularse hasta cumplir los objetivos de daño por etapa y mostrar tanto el DPS real del personaje como el objetivo. Después se pidió simplificar el libro de progresión para que contuviera únicamente sesiones, días, horas, XP, semanas e hitos; esos objetivos de DPS pertenecen a la herramienta de combate, no a esa hoja resumida.

## Otros temas y referencias del chat

Se habló de revisar los scripts existentes del proyecto Unity, explicar los cambios de movimiento, simplificar la implementación para que el equipo pueda comprenderla y separar con claridad la lógica de la visualización. El movimiento en el pueblo se abordó como un script 3D y el movimiento del personaje en otra escena como una jerarquía cuyo objeto raíz `Player` es el que se desplaza. También se revisaron las advertencias de LeanTween y los mensajes de consola `Screen position out of view frustum`; se explicó que el primero era una advertencia de API obsoleta y los siguientes provenían de coordenadas GUI fuera del área de la cámara/ventana.

Se pidió analizar referencias visuales y materiales existentes, y preparar un documento de valoración general del proyecto y un vídeo basado en ese material. Se consultó sobre el plugin InVideo y sobre la publicación de juegos y edición de páginas en itch.io. También se barajaron nombres para el grupo, sin tomar una decisión final. Estas conversaciones son de producción y organización del proyecto, no definen por sí mismas mecánicas del juego.
## Estado general y decisiones por cerrar

El chat ha producido varias bases de trabajo, pero no todas las ideas son especificaciones finales. Los siguientes temas aparecen como pendientes de definición: curva y fuentes de XP; umbrales de XP de los hitos; diferencia exacta entre XP de progresión y XP/nivel de personaje; sesiones por calendario frente a proyección semanal; fórmula y ritmo de estadísticas; sexta característica y asignación de puntos; número de ranuras y conjuntos; funciones y desbloqueos del herrero; balance de objetivos de daño; multiplicadores, duración y prioridad de cada reacción; orden y límites de la cola de acciones; escenas/salas exactas; estructura definitiva de claves y JSON de diálogos; y nombre final del grupo.

El orden recomendado para consolidar el diseño es: mantener el GDD como fuente de verdad; cerrar el recorrido de aprendizaje y los hitos narrativos; decidir cómo se gana y usa la XP; simular la progresión junto con salas, niveles y DPS; y después cerrar las tablas de reacciones, equipo y habilidades con esos datos. Las propuestas de este informe deben pasar al GDD solo cuando se validen con el equipo.

