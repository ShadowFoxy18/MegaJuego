# Valoración global de Aetherion: The Ethereal Tower

**Fecha:** 28 de noviembre de 2026  
**Estado:** auditoría estática de diseño, documentación y estructura Unity.  
**Uso:** diagnóstico del estado actual y orden sugerido para continuar. No sustituye el GDD ni convierte recomendaciones en decisiones del equipo.

## 1. Conclusión ejecutiva

Aetherion ya tiene una **identidad táctica con personalidad**: un trío cuyos integrantes cubren funciones distintas, una torre de rutas persistentes durante cada intento y un combate por turnos donde importan la preparación elemental, la lectura del enemigo y el orden AV. La idea principal más fuerte es que el jugador coordine a los tres personajes para crear una oportunidad y decida quién la aprovecha.

La cantidad de diseño conversado y documentado es considerable, sobre todo en elementos, reacciones, roles y progresión. Sin embargo, el proyecto Unity todavía no integra esos sistemas en un ciclo jugable de principio a fin. Lo que hay es una mezcla de prototipos técnicos, datos iniciales, escenas de trabajo y sistemas descritos en MD, HTML y Excel. No encontré un combate funcional completo, un generador de pisos terminado ni una conexión entre exploración, combate, recompensa y siguiente sala.

Mi lectura honesta es: **la dirección de diseño está bastante más avanzada que el juego ejecutable**. El proyecto no está cerca de tener todos sus sistemas listos, pero sí tiene suficiente material para construir un primer tramo jugable sin inventar desde cero la identidad del juego.

El hallazgo técnico más urgente es que la configuración de compilación incluye una escena que no existe: `Assets/Scenes/SampleScene.unity`. Las cuatro escenas de trabajo presentes no aparecen en esa lista. Esto debe resolverse antes de usar una compilación como medida de progreso.

## 2. Alcance y método

Revisé el GDD, los informes y fichas de `Archivos adicionales`, los siete artefactos actuales, las carpetas de scripts, datos, escenas y modelos, y los sistemas principales de combate, personajes, localización, inventario, teletransporte y mazmorra. Apliqué la skill Sakurai como lente de diseño —claridad de decisiones, respuesta inmediata, riesgo y recompensa, ritmo, progresión, aprendizaje y motivación para reintentar—. La skill es una recopilación fan-made, no una fuente oficial ni una lista de reglas obligatorias.

La carpeta señalada como personal no se abrió ni se incluyó en el análisis.

Interpreto “proyecto cooperativo” como trabajo compartido entre varias personas. No doy por hecho que el juego sea multijugador cooperativo: en esta revisión no encontré un flujo de red jugable que lo demuestre.

Esta valoración es **estática**. No abrí Unity, no entré en Play Mode, no generé una build, no recalculé los Excel y no ejecuté pruebas. Donde digo que algo “funciona” en la implementación me refiero a la estructura de código que leí; el teletransporte, además, ya había sido descrito por el usuario como funcional. No afirmo haberlo comprobado ahora.

## 3. Cuánto hay: inventario objetivo

| Área | Lo encontrado | Qué significa |
|---|---|---|
| Unity | Unity 6.0.0.68f1; URP 17.0.4; Input System 1.18.0; AI Navigation 2.0.10; UGUI 2.0.0 | Base moderna suficiente para prototipar el juego. Tener paquetes instalados no significa que sus sistemas ya estén integrados. |
| Código propio | 49 archivos C# bajo `Assets/Script` | Hay bases de personaje, movimiento, turnos, daño, interacción, localización y prototipos de mazmorra. El número de archivos no equivale a sistemas completos. |
| Escenas del proyecto | 4 escenas de trabajo: CombatZone, ScenaPruebas, Dungeon y Plaza | Hay lugares donde desarrollar y probar piezas, pero no una secuencia conectada de juego. También hay escenas de demostración de paquetes. |
| Configuración de build | Una sola entrada, `Assets/Scenes/SampleScene.unity` | Esa ruta no existe. Ninguna de las cuatro escenas de trabajo figura como escena de build. Es un bloqueo de configuración que hay que revisar. |
| Datos de Unity | 8 assets `.asset` en `Assets/Data`: Guerrero, Humano, arma y cinco rarezas | Hay una base de ScriptableObjects, pero falta el catálogo representativo de clases, personajes, habilidades, armas y enemigos del juego. |
| Modelos y gráficos | 3 FBX en `Assets/FBX`; el conjunto de `Assets` contiene también recursos de varias extensiones | Existe material para trabajar, pero el volumen incluye ejemplos y paquetes de Unity. No lo contaría como contenido final integrado sin revisar cada recurso en escena. |
| Documentación de trabajo | 16 MD en `Archivos adicionales/Info` antes de añadir este informe, además del GDD y un informe general previo | Se ha registrado mucho diseño, preguntas, planes y revisiones. Hay decisiones recientes que aún no se han reflejado de forma uniforme en todos los documentos. |
| Artefactos | 7 HTML/Excel: fórmulas, progreso AV/DPS, catálogo elemental, catálogo V2 y configuradores | Son herramientas valiosas de consulta y balance. Son independientes de Unity y algunos números siguen siendo de referencia, no balance final. |
| Pruebas | Está instalado Unity Test Framework; `TestRunner.cs` construye dos personajes de prueba y escribe resultados en consola, pero no encontré una suite de pruebas Unity reconocible | No hay evidencia suficiente para decir que el juego esté cubierto por pruebas automatizadas. No ejecuté ninguna. |

El proyecto está dentro de un repositorio con **cambios sin commit y archivos nuevos sin seguimiento** en el momento de la revisión. Eso no permite saber quién hizo cada modificación. No revertí ni limpié nada; conviene conservar el estado compartido y revisar esos cambios antes de una entrega o integración.

## 4. Valoración del diseño

### 4.1 Identidad del trío — uno de los puntos más fuertes

- **Kael, guerrero:** daño bruto y explotación de ventanas de debilidad. Su limitación es que depende de un repertorio elemental reducido y de la selección de armas y ataques.
- **Sylvaine, maga:** aplica elementos con eficacia; su daño directo es bajo y su aporte se expresa mediante reacciones, invocaciones o fuentes elementales que generan sus habilidades. Debe elegir elementos y aprovechar debilidades.
- **Cassian, bardo:** apoya y protege con Éter, amplifica a los otros dos y depende de sus aplicaciones para hacer combinaciones. No es un segundo atacante bruto.

La complementariedad tiene sentido: cada personaje resuelve problemas diferentes y el grupo puede superar resistencias mediante preparación y coordinación. También da una razón táctica para inspeccionar y para elegir el personaje que recibe una oportunidad adicional.

El riesgo es que el rol quede descrito mejor de lo que queda expresado en las acciones disponibles. Para validarlo hacen falta habilidades reales que creen estas decisiones: un enemigo resistente, una oportunidad de PEN, una aplicación elemental y un golpe de Kael que la aproveche. Si todo el valor de Sylvaine y Cassian aparece solo después de varias acciones, el juego tiene que comunicar de manera clara qué están preparando y quién se beneficiará.

### 4.2 Bucle de la torre — buen marco, reglas de persistencia por cerrar

La forma acordada es piso por piso. Cada piso es una red de salas con caminos alternativos; al llegar a una sala, el jugador ve sus puertas, elige por dónde continuar y puede volver para explorar caminos pendientes. Las salas ya visitadas conservan su estado. El minijefe desbloquea el acceso al jefe de ese piso. Al vencerlo, probablemente se avanza al siguiente piso, pero esa transición sigue provisional.

La última aclaración es importante: **el mapa queda fijo durante un intento; cuando el grupo sale de la torre y vuelve a empezar desde cero, el juego cambia automáticamente el tipo de mapa para ese nuevo intento**. No se vuelve a generar el mapa al regresar a una sala anterior. Esta regla da variedad a las nuevas subidas sin borrar la lectura espacial que el jugador hizo en la partida actual.

El sistema tiene potencial para combinar orientación, riesgo y planificación. La propuesta de dar pistas sobre las salas tras las puertas también ayuda a que una ruta sea una elección informada. Aún falta decidir si esas pistas muestran una categoría, una probabilidad o información parcial, y qué hace que una rama opcional merezca el riesgo.

Hay que distinguir tres situaciones que ahora conviven en el diseño:

1. **Retroceder dentro del intento:** se conserva el mapa y el estado de las salas.
2. **Salir en un descanso para reanudar después:** se guarda un punto de regreso y se cobra un porcentaje aún no definido de recursos.
3. **Abandonar o perder la subida por completo:** se pierde el progreso de esa torre; al volver a empezar, el juego genera otro tipo de mapa. La XP permanente ya acumulada se conserva.

Estas tres salidas no deben compartir una única operación técnica. El juego necesitará distinguir “suspender y reanudar” de “cerrar la subida y generar una nueva”. También queda por definir qué ocurre con recursos, salud y energía en cada caso.

La generación actual no hace esto todavía. El generador antiguo solo crea una cuadrícula conectada de salas iniciales y básicas. El nuevo trabajo WFC tiene un catálogo de piezas con puertas y pesos, pero su propio README enumera como etapas futuras la propagación, conectividad, reintentos e instanciación. Tampoco asigna aún contenido de sala, tipo de piso, minijefe, recompensas o estado persistente. El mapa que describe el diseño está por delante de ambos prototipos.

### 4.3 Combate, turnos y acciones — buena dirección, resolución incompleta

La cola de turnos por AV ya es una pieza concreta. El turno se ordena por el AV actual, y hay una base para adelantar o retrasar acciones. La intención expresada para juego por turnos es clara: retrasar una acción **añade AV al valor actual y posterga la siguiente acción; no elimina el turno**. Un aumento de Velocidad debe afectar el cálculo de cuándo vuelve a actuar el personaje, sin cambiar arbitrariamente el AV base.

También conviene mantener separadas las **cinco acciones generales** (Atacar, Aguantar, Investigar, Consumir objeto y Huir) del repertorio de **seis ataques/técnicas equipados** por personaje. El ataque concreto depende de las armas equipadas; cambiar armas ocurre fuera del combate y no consume una acción de batalla.

También hay decisiones tácticas con personalidad:

- Investigar consume una acción, pero revela debilidades, resistencias y el moveset del enemigo; esa información queda disponible en el Bestiario y se puede consultar sin coste después. La recompensa informativa puede justificar el turno invertido. La interfaz debe hacer visible el coste antes de confirmar.
- Romper Estabilidad abre inmediatamente la selección de un aliado para un turno adicional prioritario. Ese turno es extra, no reemplaza su siguiente turno normal. El enemigo aturdido aún podrá actuar cuando le llegue su turno; cada enemigo tiene su propia barra y puede volver a ser aturdido al recuperar Estabilidad.
- Aguantar reduce daño hasta la siguiente acción del personaje y aumenta la energía en esa siguiente acción.
- Consumir un objeto cuesta la acción del personaje.
- Huir tarda los turnos de los tres aliados: cada uno omite su turno mientras los enemigos pueden hacerles daño. El coste crea una salida con riesgo real, pero puede sentirse muy dura si los enemigos actúan varias veces durante la retirada. Conviene mostrar con antelación el peligro esperado y el progreso de los tres turnos.

La dificultad no está en las ideas, sino en convertirlas en una secuencia consistente: selección, coste, objetivo, aplicación de efectos, reacciones, cambios de AV, respuesta visual y fin del turno. `CombatDirector` actualmente obtiene una decisión del agente y la escribe en consola; no ejecuta el ataque ni sus efectos. Aún no hay una partida de combate completa.

### 4.4 Elementos y reacciones — sistema rico, necesita resolver y versionar

La nomenclatura acordada es una fortaleza: **elemento**, **aplicación elemental**, **anomalía elemental** y **reacción** son cosas diferentes. También está aclarado que hacer daño de un elemento no implica automáticamente aplicar su marca; cada acción debe declarar por separado si deja aplicación. Agua, Hielo, Fuego, Electricidad y Naturaleza tienen marcas de dos turnos como base; Éter y Lumen, tres, salvo que una reacción aplique una duración propia.

La estructura de roles elementales se entiende: Agua/Hielo controlan y defienden; Fuego/Electricidad concentran daño; Viento/Naturaleza amplifican interacciones; Éter/Lumen cumplen soporte; Físico se trata aparte con contundente, cortante y perforante. Lumen y Éter no son sinónimos: Lumen es una forma purificada de Éter y aplica Purificación; Agua Bendita y Santa Cura son conceptos distintos de Purificación.

El catálogo ya documenta una gran parte de las interacciones, como Vaporizar, Quebrahielo, Derretido, Plasma, Sobrecarga, Escarcha, Calcinado, Granizo Etéreo, Corrupción, Huracanes, Agua Bendita y Fuego Fatuo. La complejidad que más condiciona el código es Viento: primero se crea Vórtice si no había marca; Vórtice más Corrupción pasa a Vórtice Etéreo; después puede recibir Agua, Hielo, Fuego o Electricidad y generar los Huracanes correspondientes. Las instancias de Huracán aplican su elemento y pueden provocar nuevas reacciones; los dos Huracanes Etéreos adicionales no se replican. El tipo normal afecta en cono y el etéreo puede alcanzar a todos los enemigos, hasta el límite previsto de cinco.

Esto necesita una resolución por etapas y eventos, no una llamada recursiva sin límites. La idea conversada de guardar un registro de reacciones creadas por cada aplicación es acertada: permite resolver, por ejemplo, un Huracán Etéreo de Fuego contra una marca de Agua, aplicar Vaporizado al daño de esa instancia y después crear el Huracán Etéreo de Agua, sin repetir infinitamente el mismo efecto. El diseño debe fijar prioridad, consumo de marcas, origen de cada daño, objetivos, límite de reacciones y qué eventos pueden crear nuevas instancias.

**Inconsistencia que debe corregirse antes de implementar:** la ficha de reacciones todavía enumera cuatro categorías (Aditiva, Multiplicativa, Transformativa y Limpiadora), pero el usuario aclaró que el esquema antiguo de cuatro tipos no es la versión actual y describió tres comportamientos principales: aditivo, multiplicativo y transformativo. La limpieza aparece como efecto de reacciones como Agua Bendita, Vaporizar o Plasma. Por tanto, debe tratarse provisionalmente como propiedad/efecto de una reacción, no como una cuarta categoría, a menos que el usuario vuelva a aprobarla explícitamente.

También queda una contradicción de documentación en Naturaleza y Viento: el diseño conversado más reciente dice que pueden coexistir, pero no reaccionan directamente entre sí. El catálogo debe mostrar esta diferencia entre coexistencia y combinación, para que la ficha no sugiera una reacción inexistente.

### 4.5 Fórmulas y balance — herramientas útiles, modelo de juego aún incompleto

Las capturas y hojas separan daño base, resistencia, factor elemental y crítico. También se introdujo **Tasa de Anomalía** como estadística asociada al daño de reacciones, diferente de Maestría, que tiene usos más amplios. Se propusieron techos distintos por rol; la Maga favorece Maestría, el Bardo soporte/Éter y el Guerrero daño base/crítico. Se ha trabajado con objetivos de 1.000, 5.000, 15.000 y 40.000 de daño en cuatro fases.

Estas hojas son apropiadas para explorar curvas y comparar referencias, pero sus DPS son teóricos. No incluyen todavía de manera fiable el patrón completo de ataques, número real de acciones, retrasos, energía, ventajas de PEN, acciones de preparación, reacciones encadenadas, objetivos múltiples, supervivencia ni ventanas de oportunidad. Además, la ventana de 200 AV se usa para comparar balances en informes; no es una regla cerrada del sistema del juego.

La fórmula de daño está lejos de estar incorporada al runtime. En `DamageManager`:

- El daño base usa ataque, escalador, multiplicador de ataque y multiplicador de daño, pero no sigue de forma completa la fórmula documentada de multiplicadores y daño aditivo.
- El código suma daño aditivo después de aplicar la reducción; la fórmula documentada coloca AdditiveDamage dentro del daño base antes de multiplicar por resistencia y factor elemental.
- El factor elemental existe como método que devuelve 1 y no se incorpora al cálculo.
- Maestría y Tasa de Anomalía aparecen en `AttackerStats`, pero no participan en el cálculo actual.
- No hay cálculo crítico en el código leído.
- En la fórmula de defensa de la ficha, `(AtqLevel + 20)` aparece arriba y abajo, por lo que se cancela; el factor resultante no depende del nivel del atacante. Hay que confirmar que esto sea intencional.
- `Character` inicializa resistencias elementales a 1, y el daño usa `1 - resistencia + penetración`. Si 1 representa neutralidad, el multiplicador neutral resultaría cero; si representa resistencia completa, el comportamiento sería coherente. El convenio debe fijarse y probarse con un caso neutral.

Las fórmulas específicas de reacción y los tres valores configurables por reacción son una buena dirección de datos. Hay valores de referencia discutidos para algunas multiplicativas, pero falta verificar la fórmula, las unidades y la asignación por reacción entre el MD, Excel, HTML y Unity. No se debe usar una cifra de un artefacto antiguo como balance final por estar dibujada en una gráfica.

### 4.6 Progresión y recursos — una buena conexión de partida, aún con costes abiertos

La progresión combina dos escalas:

- Durante una subida se gana afinidad elemental temporal; al llegar a umbrales se desbloquean elementos asociados. La afinidad de la subida se reinicia al terminarla.
- La XP acumulada se conserva y se distribuye permanentemente en un árbol propio por personaje. Puede mejorar distintas cosas, no solo afinidad inicial: se han mencionado daño y Maestría inicial.

Esto sirve al tono de repetición de la torre: cada intento construye una configuración temporal y a la vez alimenta crecimiento permanente. El peligro es duplicar la progresión entre afinidad temporal y árbol permanente, o permitir que el crecimiento permanente haga irrelevante el riesgo de una ruta. Falta diseñar costes, ramas, límites, efectos y cuánto tarda en desbloquearse cada elemento.

La energía es individual por personaje, se gasta en habilidades, se conserva entre combates y aumenta al comenzar el siguiente; hay regeneración pequeña y Aguantar recupera más. Su máximo puede aumentar con progresión. Falta cuantificar recuperación, costes y relación con los objetos.

En combate, si un personaje cae y el grupo gana, revive al final con poca salud y la mitad de energía. Si cae todo el grupo, se pierde el avance de la subida, pero la XP permanente se conserva. El destino de otros recursos al caer aún se aplazó. Las zonas de descanso pueden curar y habilitar salida/reanudación pagando una parte de los recursos, porcentaje y condiciones aún por fijar.

### 4.7 Armas, ataques y estados físicos — un buen sistema de construcción sin datos conectados

Cada personaje puede llevar hasta dos armas; una de dos manos ocupa ambos espacios. Se equipan fuera del combate y no se cambian durante una batalla. Las armas desbloquean ataques, el jugador prepara seis de los disponibles y cada habilidad define su tipo de daño, potencia, objetivos y coste. El ataque requiere el arma compatible. Kael puede cubrir tipos físicos; Sylvaine utiliza báculo/libro; Cassian instrumento/estoque.

La propuesta permite construir repertorios y tiene sinergia con los roles. Pero `Character` solo guarda un `EquippedWeaponId`, `WeaponData` solo contiene un elemento y `SkillData` está vacío. No está implementado el equipo doble, los requisitos de arma, los seis espacios, las técnicas por nivel, ni las aplicaciones físicas. Los efectos de contundente, cortante y perforante siguen como ejemplos por concretar; no los presentaría aún como reglas terminadas.

### 4.8 Inspección y Bestiario — premio informativo sólido, por implementar

La decisión de que Inspeccionar cueste la acción y revele resistencias, debilidades, habilidades y efectos de un enemigo tiene una recompensa clara. Después, esa información puede verse durante cualquier turno y guardarse en el Bestiario. No conocerla antes no impide acertar por intuición: la acción confirma y entrega datos.

Esta regla funciona bien si el juego distingue el conocimiento descubierto del desconocido sin bloquear la interfaz, y muestra lo que cada habilidad del enemigo hace tanto a aliados como a otros enemigos. No encontré un Bestiario conectado ni datos de moveset que cubran ese flujo. El beneficio está en diseño, no en código.

### 4.9 Inventario, moneda y diálogos — hay documentación y cimientos parciales

El inventario previsto separa un almacén compartido fuera del combate y recursos/objetos asignados a cada personaje durante el combate. Esto abre preparación estratégica; usar objeto durante el combate ya se entiende como una acción. El usuario también pidió moneda e intercambio con el herrero. La carpeta de inventario contiene un README que dice que la lógica aún no existe; hay `ItemData`, rarezas y `ItemDatabase`, pero la base de datos usa `Resources.Load("ItemDatabase")` y no encontré un asset ItemDatabase ni una carpeta propia Resources en el juego. `WeaponData` no deriva de `ItemData`, así que el modelo de objetos y armas todavía está separado.

El sistema de economía y comercio solo está en informes. No hay monedero, compra, venta, intercambio, stock o pago por descanso ejecutándose.

La localización sí tiene código que carga catálogos JSON, resuelve texto por key, usa fallback y avisa de keys ausentes; hay un catálogo español `Assets/Localization/es.json`. El sistema que elige qué conversación se muestra, cómo avanza, qué retratos aparecen y cómo se guarda el progreso del diálogo sigue siendo diseño. Es una buena base de textos, pero no equivale a un gestor de conversaciones.

### 4.10 Artefactos visuales — buena herramienta de conversación, no juego integrado

La ficha elemental plantea selección de elementos, elección de dos elementos, mostrar la aplicación cuando se selecciona el mismo dos veces y un botón para abrir el resumen de interacciones. Usa colores inspirados en las capturas y pasteles para Huracanes. El catálogo V2 da una vista general con enlaces a detalles y un gráfico de daño respecto a Maestría.

Esto facilita debatir el sistema sin abrir hojas diferentes. Sus límites: el catálogo mezcla reglas acordadas y valores provisionales; los gráficos responden a parámetros del artefacto y no a datos de Unity; algunas definiciones V1 siguen en documentos. Además, la taxonomía de tres/cuatro categorías debe corregirse para que el artefacto no enseñe la regla antigua.

## 5. Revisión técnica de los cimientos

| Sistema | Estado observado | Valoración |
|---|---|---|
| Cola AV | Ordena por menor AV, adelanta el reloj compartido y reinicia el AV del actor que actúa | Buen prototipo de orden. Requiere conectarse al estado de velocidad dinámico, retrasos positivos y una resolución completa del turno. |
| Director de combate | Registra equipos/oleadas y pide decisión a agentes | Base de coordinación, pero la decisión solo se escribe en consola; no se ejecutan acciones. Victoria/derrota son logs con TODOs. |
| Daño | Hay structs de estadísticas y factores de defensa, vulnerabilidad y resistencia | Esqueleto útil, no coincide todavía con la fórmula completa ni con las reglas de reacciones. Riesgo neutral de resistencia. |
| Personajes | Se combinan datos de raza/clase para crear estadísticas y resistencias | Cimiento para ScriptableObjects. Solo aparece un asset de Guerrero y uno de Humano; un arma, sin perfiles completos del trío. |
| Mazmorra antigua | Genera de 8 a 12 salas conectadas, con sala inicial y salas básicas | Prototipo de cuadrícula; no contiene rutas con recompensa/minijefe/jefe ni persistencia de sala. El README de WFC declara que este prototipo anterior no participa en el nuevo solver. |
| Mazmorra WFC | Catálogo de piezas con orientación fija, puertas, peso y marca de inicio | Es preparación de datos; no encontré solver WFC. El propio README deja propagación, conectividad y creación de salas como etapas pendientes. |
| Teletransporte | Fundido negro, bloqueo breve de movimiento, movimiento con Rigidbody2D, sincronización de físicas y prevención de retorno inmediato | Código más completo que varios sistemas centrales. El usuario considera que quizá sea más complejo de lo que necesita y lo dejó como pendiente; no hay razón de diseño para priorizar una refactorización ahora. |
| Movimiento/interacción | Hay scripts de movimiento y un sensor de interacción 2D | Infraestructura de exploración local; su conexión con el mapa de pisos no fue confirmada aquí. |
| Inventario/economía | Datos de objetos y rareza, sin lógica de inventario/moneda | Documentado pero no integrado. |
| Conversaciones | Claves y catálogos localizados | Localización parcial real; flujo de conversaciones pendiente. |
| Construcción del juego | La única escena de build apunta a SampleScene inexistente | Corregir referencia y decidir escena inicial de build antes de validar distribución. |

Hay una diferencia de escala entre sistemas: el teletransporte, la localización y la interacción local tienen piezas concretas; la parte que da identidad al juego —combate con roles, reacciones y recorrido de torre— aún está mayormente en especificación. Yo protegería esos cimientos existentes, pero pondría el desarrollo principal en el bucle central.

## 6. Coherencia documental y decisiones que no deben perderse

El GDD de Word contiene material de mundo, personajes, combate y fórmulas, pero varias secciones reflejan versiones anteriores. Las fichas recientes y la conversación describen mejor la intención actual, aunque no siempre coinciden entre sí. Según el acuerdo de trabajo vigente, no actualicé el GDD: las decisiones aceptadas se deben consolidar solo cuando se pida expresamente.

Discrepancias o detalles por reconciliar antes de usar estos documentos como especificación técnica:

1. La ficha documenta **cuatro tipos** de reacción, aunque la clasificación antigua de cuatro fue retirada y el usuario ha descrito tres comportamientos principales.
2. Naturaleza y Viento pueden coexistir, pero no tienen una reacción directa, según la aclaración más reciente.
3. El GDD mantiene una organización de zonas/terrenos distinta al mapa ramificado y persistente descrito ahora.
4. El GDD contiene reacciones y terminología anteriores; Corrupción, Lumen, Agua Bendita, Santa Cura y Purificación deben conservar sus distinciones actuales.
5. La fórmula y los ejemplos de Excel/HTML no son una especificación de código hasta que se defina una fuente de verdad para constantes, unidades, valores neutrales y orden de aplicación.
6. Los informes de inventario y comercio mantienen algunas decisiones como pendientes que ya se respondieron parcialmente en conversación. Deben actualizarse después de esta revisión, sin borrar la incertidumbre que sí sigue abierta.
7. “Salir para volver a este punto pagando recursos” y “salir definitivamente, perder la subida y entrar a otro mapa” son flujos distintos. La diferencia debe aparecer igual en GDD, guardado y juego.

Recomendación de organización: mantener las etiquetas **Acordado**, **Provisional**, **Pendiente**, **Por comprobar** e **Histórico**; dar a cada regla un único documento temático; y registrar en el GDD solo cuando el equipo decida consolidarla.

## 7. MDA: qué experiencia ofrece y dónde puede fallar

| Mecánica | Dinámica que puede producir | Experiencia buscada | Riesgo que hay que vigilar |
|---|---|---|---|
| Rutas ramificadas, volver atrás y salas persistentes | Comparar rutas y administrar riesgo dentro de un piso | Exploración y control del recorrido | Retroceder puede sentirse como trayecto vacío si no cambia la decisión o el peligro. |
| Mapa fijo por intento y mapa de otro tipo al reiniciar | Aprender el mapa actual y reevaluar la torre en otra subida | Dominio y variedad | Si el cambio de tipo no se comunica o los tipos apenas varían, la repetición será cosmética. |
| Investigar a cambio de una acción | Pagar un turno ahora para anticipar amenazas y preparar equipo | Inteligencia y conocimiento | Debe haber información que cambie una decisión; un escaneo obligatorio siempre igual se vuelve trámite. |
| Roles complementarios y reacciones | Preparar, amplificar y escoger quién aprovecha la oportunidad | Coordinación y estrategia | Si una secuencia óptima domina todas las peleas, los roles dejan de ofrecer decisiones. |
| Turno extra al romper Estabilidad | Convertir una acción defensiva/ofensiva en una ventana a favor del grupo | Impacto y control | Puede disparar una bola de nieve de daño; limitar re-aturdimientos por objetivo ayuda, pero habrá que medirlo. |
| Recursos persistentes y mejoras permanentes | Aceptar riesgo actual para fortalecer intentos futuros | Progreso y motivo para reintentar | Si la progresión permanente trivializa el inicio, o una derrota borra demasiado, se rompe la tensión. |
| Salida de descanso con peaje | Seguir con riesgo o pagar para pausar y volver | Decisión de riesgo/recompensa | Si el porcentaje parece arbitrario o se cobra sin transparencia, se siente como castigo. |

La fantasía del juego no debe depender solo de una matriz grande de reacciones. Su centro es que el jugador lea la situación, coordine personajes distintos y escoja un camino con consecuencias. Las reacciones sirven cuando hacen visible esa coordinación y no obligan a memorizar decenas de reglas antes de poder jugar.

## 8. Madurez estimada

Escala de esta revisión: **0** no existe; **1** idea o datos iniciales; **2** prototipo parcial; **3** sistema integrado en un tramo jugable; **4** probado y estable. Son estimaciones cualitativas de estado, no porcentajes de avance.

| Dominio | Madurez estimada | Motivo |
|---|---:|---|
| Identidad y roles | 3/4 en diseño | Funciones y limitaciones del trío están claras; faltan habilidades concretas y prueba en combate. |
| Diseño elemental | 2.5/4 | Muchas interacciones y nomenclatura desarrolladas; fórmulas, valores y excepciones siguen abiertas y hay inconsistencias documentales. |
| Balance numérico | 2/4 | Hay Excel y HTML para explorar curvas; no modelan la contribución real de turnos, armas, reacciones y disponibilidad. |
| Cola de AV | 2/4 | Estructura base implementada; retrasos, cambios de Velocidad y acciones reales aún no están conectados. |
| Combate completo | 1/4 | Registro de participantes/oleadas y decisiones de agente; falta ejecutar acciones, interfaz, estados, victoria/derrota útil y recompensa. |
| Generación de mapa | 1/4 | Un generador antiguo limitado y un catálogo WFC nuevo sin solver. |
| Bucle de torre | 0.5/4 | Diseño detallado en conversación; no está integrado con mapas, salas, combate y persistencia. |
| Inventario y economía | 1/4 | ScriptableObjects y documentos, sin monedero ni contenedores funcionales. |
| Diálogo/localización | 1.5/4 | Resolución de texto por JSON y key implementada; sistema de conversación pendiente. |
| Arte y contenido integrado | 1/4 | Hay modelos y recursos de trabajo; no hay una biblioteca amplia de personajes, habilidades, salas y enemigos finalizados. |
| Build y verificación | 0/4 en esta auditoría | La escena indicada por la build no existe; no se ejecutó Unity ni hay resultado de pruebas. |

**Resumen de cantidad:** hay bastante avance conceptual y una base técnica inicial; el juego como experiencia integrada está alrededor del **primer nivel de madurez** de la escala. Es una fundación de prototipos, no una vertical slice completa. No asignaría un porcentaje global porque mezclar documentos, modelos, scripts y reglas daría una cifra engañosa.

## 9. Prioridades recomendadas

Estas son recomendaciones de análisis, no decisiones ya aprobadas:

### Fase 1 — Desbloquear el proyecto

1. Corregir `EditorBuildSettings.asset`: quitar la ruta inexistente y elegir la escena inicial correcta.
2. Abrir el proyecto en la versión declarada de Unity y comprobar que importa sin errores; registrar mensajes de consola.
3. Identificar qué escenas son de trabajo, qué escenas son demos de paquetes y cuál será el punto de entrada.

### Fase 2 — Una batalla mínima jugable

1. Tres aliados con datos mínimos y un enemigo.
2. Mostrar orden AV y permitir escoger objetivo y acción.
3. Resolver ataque, daño, HP, retraso y el fin del turno de forma observable.
4. Añadir victoria/derrota y regresar a la sala que inició el encuentro.
5. Probar que la cola, los datos de personaje y la interfaz son coherentes antes de llenar el juego de habilidades.

### Fase 3 — Fijar una sola versión de las reglas de daño

1. Acordar el valor neutral de RES, PEN y DES, las unidades y los límites.
2. Hacer que la misma acción produzca el mismo resultado en fórmula, hoja y código.
3. Incorporar ataque, velocidad dinámica, maestría, tasa de anomalía, crítico y bonos donde correspondan.
4. Validar con casos simples: neutral, resistencia alta, penetración y objetivo vulnerable.

### Fase 4 — Un piso pequeño que conserve su estado

1. Generar una sola vez un tipo de mapa y su semilla al comenzar una subida.
2. Guardar nodos, puertas, contenido y estado de cada sala durante esa subida.
3. Implementar inicio, una sala de riesgo, una de recompensa, minijefe y jefe.
4. Confirmar que regresar no regenera salas; reiniciar la torre debe cambiar automáticamente el tipo del mapa.
5. Dejar el cobro del descanso parametrizado, pero no esconder que la salida de reanudación y la salida definitiva son diferentes.

### Fase 5 — Resolver una reacción de extremo a extremo

Crear un catálogo de datos y un procesador de fases/eventos con instantánea de aplicaciones, orden determinista, registro de reacciones causadas y límite de cadenas. Probar primero una reacción de dos elementos y luego las instancias complejas de Viento. Después se puede añadir el resto sin duplicar excepciones dentro del Director.

### Fase 6 — Progresión, inventario, Bestiario y diálogo

Conectar los árboles permanentes y afinidad temporal; establecer el inventario compartido/preparación individual; integrar el Bestiario y completar el gestor de conversaciones. Estos sistemas ganarán valor cuando ya exista un ciclo de sala y combate donde sus decisiones se usen.

### Fase 7 — Medición con jugadores y ampliación de contenido

Probar el primer recorrido con gente que no conozca las reglas. Medir en qué momento entiende las marcas, cuándo inspecciona, cómo evalúa una puerta y si los roles son distinguibles. Ajustar primero claridad y ritmo; luego escalar la cantidad de reacciones, armas, enemigos, mapas y cifras.

## 10. Dictamen final

El proyecto tiene una **premisa táctica que merece prototiparse**. El trío, las rutas y la mezcla de progresión temporal/permanente se refuerzan entre sí. La idea más diferenciadora es combinar lectura del enemigo, preparación de marcas y elección del aliado que aprovecha una ventana.

La debilidad actual no es que falten ideas; es que hay más ideas descritas que reglas unificadas y mucho más diseño que implementación integrada. El mayor riesgo es seguir ampliando el catálogo elemental, el balance o los artefactos antes de comprobar una pelea completa y una sala conectada a una recompensa.

Yo consideraría el siguiente hito real no “terminar todas las reacciones”, sino poder entrar en una sala, iniciar una batalla, elegir acciones para los tres roles, provocar una reacción, ganar, recibir algo y volver al mismo mapa persistente. Cuando eso funcione y el build tenga una escena válida, el equipo tendrá una base fiable para decidir cuánto contenido y complejidad añadir.

---

## Referencias de proyecto revisadas

- GDD: `Archivos adicionales/Documentacion/GDD - MegaJuego.docx`.
- Reacciones y fórmulas: `Archivos adicionales/Info/Reacciones_elementales_MegaJuego.md` y `Archivos adicionales/Artefactos/`.
- Decisiones conversadas: `Archivos adicionales/Info/Preguntas_y_puntos_pendientes_MegaJuego.md`, `Pregunta_01_experiencia_principal.md` y `Pregunta_02_identidad_tactica_del_trio.md`.
- Combate: `Assets/Script/Logic/CombatLogic/TurnQueue.cs`, `CombatDirector.cs`, `DamageManager.cs`, `Assets/Script/Logic/StructCode/Stats.cs`.
- Personajes y datos: `Assets/Script/Characters/Character.cs`, `Assets/Script/Logic/ScriptableScripts/SkillData.cs`, `ItemData.cs`, `WeaponData.cs` y `ItemDatabase.cs`.
- Mazmorra: `Assets/Script/Dungeon/DungeonGenerator.cs`, `DungeonGrid.cs`, `WfcRoomCatalog.cs` y `README.md`.
- Proyecto: `ProjectSettings/EditorBuildSettings.asset`, `ProjectSettings/ProjectVersion.txt` y `Packages/manifest.json`.
