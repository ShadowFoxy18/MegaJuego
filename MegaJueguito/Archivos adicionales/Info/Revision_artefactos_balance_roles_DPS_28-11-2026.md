# Revisión de artefactos para balancear daño por rol

**Fecha:** 28 de noviembre de 2026  
**Estado:** Revisión estática; propuestas pendientes de aceptación  
**Alcance:** `Formula de daño.xlsx`, `Progresion_DPS_MegaJuego.xlsx`, `configurador-multiplicadores-reacciones.html`, `reacciones-elementales-v2.html` y la definición táctica de Kael, Sylvaine y Cassian. No se modificaron los artefactos originales ni se ejecutó Unity.

## Conclusión

La base que ya existe es buena y se parece a la comparación que necesitamos: separa a los personajes por sus techos de stats y compara su salida en cuatro hitos. La hoja de progresión sirve como **referencia de daño esperado de un golpe directo**. No es todavía una comparación de DPS real ni de rendimiento por rol, porque no modela una secuencia de acciones, reacciones, efectos periódicos, invocaciones o el daño que Cassian habilita para sus aliados.

Por eso, no conviene forzar que Sylvaine iguale a Kael en daño directo. La comparación justa debería mostrar dos cosas juntas:

1. **Daño directo individual**, para conservar visible la identidad de Kael.
2. **Aporte al daño del equipo durante una ventana de combate**, donde cuenten las reacciones y los efectos que Sylvaine prepara, además de las mejoras y el daño etéreo adicional que Cassian habilita.

Así se conserva el trabajo del artefacto existente y se completa con el eje que falta: cómo cada rol cambia el resultado del equipo.

## Qué hace cada artefacto

### `Progresion_DPS_MegaJuego.xlsx`

- Tiene una hoja de escalado y otra de parámetros.
- Usa cuatro hitos de daño esperado: 1.000, 5.000, 15.000 y 40.000.
- Escala Maestría, Tasa de Anomalía, Bono Elemental, probabilidad crítica y daño crítico según el progreso de cada arquetipo. En el hito final aparecen los topes configurados: Maga 1.000/120 %/50 %, Bardo 500/90 %/75 %, Guerrero 250/45 %/20 %; y daño crítico de 250 %/175 %/300 %.
- Mantiene iguales algunos supuestos del golpe para los tres: multiplicador de ataque ×1, multiplicador de daño ×1, daño aditivo 0 y multiplicador de resistencia ×1.
- Resuelve el escalador de daño base necesario para que el **golpe esperado** alcance cada objetivo. El daño esperado usa el promedio de crítico `1 + probabilidad crítica × daño crítico`.
- La salida se llama “daño esperado”; pese a la conversación sobre DPS, esta hoja no divide el daño por tiempo ni por duración de una rotación. Es una meta de daño por golpe bajo esos supuestos.
- La fórmula de daño elemental sí hace que Maestría y Bono Elemental alteren el golpe. Pero la hoja todavía no simula qué reacciones ocurren, cuántas veces, contra cuántos objetivos ni cuánto daño generan.

**Lectura crítica:** el escalado responde “qué escalador de base hace falta para que un golpe de cada arquetipo dé el mismo número”. No responde “qué personaje aporta más al grupo” ni “qué tan rápido llega a ese daño”. Es una referencia válida para comparar el componente directo, siempre que se mantenga explícita esa limitación.

### `Formula de daño.xlsx`

- Contiene la fórmula general del golpe, valores de ejemplo y cálculos auxiliares de niveles, defensa, resistencias y reacciones.
- Permite explorar Maestría, Bono Elemental, Tasa de Anomalía, críticos, defensa, vulnerabilidad y PEN a Res.
- Incluye ejemplos de fórmulas para daños transformativos y multiplicativos, además del daño de golpe.
- Es una hoja de análisis de fórmula, no una simulación de turnos ni una hoja conectada a las cuatro fases de progresión.
- En el estado guardado, el ejemplo conserva un `Bono Daño Adicional` de 25 %. En cambio, la hoja de progresión configura daño aditivo en cero y no aplica ese campo como componente separado del golpe. Conviene distinguir ese dato de prueba de los supuestos que se usarán para el balance, donde se acordó no contar `AdditionalBonus`.
- La fórmula de reacción que aparece en la hoja es un componente que se puede explorar; no convierte automáticamente cada reacción en daño por turno ni estima su frecuencia durante una pelea.

### `configurador-multiplicadores-reacciones.html`

- Permite escoger una reacción, editar Maestría y los parámetros comunes de la curva, y ajustar el multiplicador base de cada reacción.
- La gráfica muestra el multiplicador resultante frente a Maestría. Para las cuatro reacciones con referencia anterior (Vaporizado, Derretido, Plasma y Quebrahielo), los coeficientes iniciales conservan aproximadamente la referencia al valor de Maestría 500; el resto se marca como exploratorio.
- La ficha recoge desencadenantes y efectos descritos, pero su foco numérico es el multiplicador multiplicativo. No estima la duración de una rotación ni el aporte combinado de los tres personajes.
- El propio artefacto indica que sus parámetros no son finales y que no modifica GDD ni scripts.

### `reacciones-elementales-v2.html`

- Tiene un mapa de reacciones y una vista de detalle con controles por reacción y gráfica de daño respecto a Maestría 0–1200.
- Contempla modelos distintos para multiplicativas, transformativas y cargas etéreas, lo que sirve como prototipo para separar parámetros por reacción.
- Varias curvas y entradas son demostrativas/provisionales; por ejemplo, la ficha de Cargas Etéreas muestra una fórmula propuesta todavía pendiente de aprobación. No deben leerse como valores definitivos del sistema.
- El catálogo es independiente de la progresión DPS. Cambiar Maestría o un multiplicador allí no recalcula por sí solo el daño esperado de cada personaje en los cuatro hitos.
- La leyenda muestra “Limpiadora” junto a las categorías de reacción. Para mantener la nomenclatura reciente, conviene decidir en la interfaz si Limpiadora es una función/etiqueta que puede acompañar a una reacción o un cuarto tipo. El esquema acordado anteriormente distingue Aditiva, Multiplicativa y Transformativa; la limpieza puede coexistir como efecto.

## Qué implica para los roles reales

### Kael — Guerrero

**Acordado:** su valor más claro es el daño bruto y aprovechar ventanas de debilidad. Su daño directo es el punto de referencia natural del artefacto actual. También debe reflejar el tipo de ataque físico y el arma/repertorio que lo habilita.

**Pendiente de modelar:** daño por secuencia de ataques, disponibilidad de sus seis ataques equipados, armas elegidas, acciones de preparación y ventanas en las que sus golpes contundentes, cortantes o perforantes tienen efectos distintos. El artefacto actual trata el ataque como un multiplicador genérico común.

### Sylvaine — Maga

**Acordado:** su golpe directo individual es bajo; aplica elementos con eficacia y su producción potencial viene de reacciones y de habilidades/entidades elementales que hacen daño. Puede cambiar el elemento usado y, junto a Cassian, ayudar a superar resistencias con PEN a Res.

**Implicación:** si se mide solo el golpe base, la hoja la hará parecer débil por diseño. Si se le asigna a mano un golpe directo equivalente al de Kael para igualar cifras, se borra precisamente su especialidad. Hay que dejar el golpe bajo y medir por separado las reacciones y efectos que habilita.

**Pendiente de modelar:** ritmo de aplicaciones, qué ataques aplican marca, qué habilidades producen criaturas/efectos, cadencia de daño de estas fuentes, elecciones elementales frente a resistencias y cuántas reacciones puede preparar en una ventana concreta.

### Cassian — Bardo

**Acordado:** amplifica o protege al equipo; Éter puro y Físico limitado. Las cargas etéreas aumentan el daño fijo de los golpes aliados en función de cargas y Maestría mientras no esté activa Corrupción. Las cargas duran 3 turnos y se renuevan al volver a aplicar Éter.

**Implicación:** su daño propio tampoco mide su aporte completo. Parte de su valor aparece como daño adicional en los ataques de los demás, PEN a Res, preparación de una combinación o protección.

**Pendiente de modelar:** cuántos golpes aliados aprovechan las cargas, cuánto dura el beneficio de cada reacción, qué parte del aumento corresponde a Cassian y cómo se contabiliza sin sumar dos veces el mismo golpe aliado.

## Propuesta de evolución del artefacto

**Propuesta — no aprobada:** conservar la hoja actual como panel de **golpe directo esperado** y añadir una simulación sencilla de combate/rotación con una duración común o una ventana común de acciones. No hace falta reemplazar el configurador de reacciones: se pueden reutilizar sus parámetros como entradas de la simulación.

Para cada escenario, registrar:

- personaje y seis ataques elegidos; armas compatibles y costes de energía;
- orden y momento de las acciones, usando AV y retrasos;
- objetivo, nivel, resistencia elemental, defensa, vulnerabilidad y PEN a Res;
- aplicación elemental resultante de cada ataque y duración de las marcas;
- reacciones realmente activadas, daño del golpe detonador, daño propio de la reacción y efectos secundarios;
- daño de invocaciones/efectos por separado, con sus impactos y duración;
- cargas de Éter antes de cada golpe, daño fijo adicional aplicado y transición a Corrupción;
- daño total del equipo en la ventana y duración efectiva para calcular DPS.

La comparación debería presentar dos vistas complementarias:

| Vista | Qué responde | Lectura esperada |
|---|---|---|
| Daño directo del personaje | ¿Cuánto hace un golpe/ataque propio, con sus stats y crítico? | Kael puede liderar; Sylvaine y Cassian pueden quedar por debajo sin considerarse mal balanceados. |
| Aporte marginal al equipo | ¿Cuánto daño adicional habilita el personaje durante la misma ventana? | Sylvaine destaca por aplicaciones y reacciones; Cassian por cargas, mejoras y preparación; Kael por daño directo y explotación de ventanas. |

Para evitar doble conteo, una reacción multiplicativa debe compararse como el daño final del golpe detonador frente al mismo golpe sin reacción: el golpe original no se suma una segunda vez. El daño transformativo, los pétalos, invocaciones o pulsos periódicos se cuentan como instancias propias. El daño extra de cargas etéreas se registra como incremento del golpe aliado, no como un segundo golpe independiente. La PEN y los beneficios se reflejan comparando el daño del grupo con y sin ese efecto bajo el mismo escenario.

## Datos de diseño que faltan antes de confiar en el resultado

1. **Ventana de DPS:** fijar qué significa “DPS” para este combate por turnos: por unidad de AV, por tiempo equivalente, por ciclo de acciones o por una ventana de X turnos.
2. **Frecuencia:** decidir una rotación concreta o un patrón promedio de acciones por rol; una reacción que podría ocurrir no equivale a una reacción que ocurre cada golpe.
3. **Aplicación:** indicar por ataque si aplica elemento, cuánto dura y qué prioridad tiene al resolver varias marcas/reacciones.
4. **Objetivo de balance:** decidir si se busca igualdad del golpe, igualdad del daño personal en una ventana, o igualdad de contribución total al equipo. Por los roles acordados, la tercera es la comparación de equipo más útil; las dos primeras deben seguir visibles como diagnóstico.
5. **Atribución:** definir si se muestra el daño producido por el golpe aliado que consume una carga como daño de ese atacante, mejora habilitada por Cassian, o ambas métricas en paneles separados. No se deben sumar ambas como si fueran dos daños.
6. **Estado de valores:** separar números acordados, parámetros exploratorios y valores provisionales. Los ejemplos de los dos artefactos de reacciones no son balance final.

## Próximo paso recomendado

**Propuesta:** usar un escenario neutral como prueba de estructura (mismo enemigo, mismas resistencias salvo el caso de prueba, mismos niveles y una ventana de acciones fijada). Comparar:

- Kael usando una secuencia directa de su repertorio;
- Sylvaine aplicando elementos y activando las reacciones posibles con esa secuencia;
- Cassian habilitando las cargas/beneficios sobre esa misma secuencia del equipo.

Después, repetir un caso de enemigo resistente —por ejemplo, resistencia alta a Fuego— para que se vea cuándo cambiar de elemento o preparar PEN aporta valor. Esto mide la decisión táctica que se busca sin convertir el daño directo bajo de Sylvaine en un defecto ficticio.


## Aclaración del usuario: ventana de medición

**Acordado como criterio de análisis:** comparar una ventana de dos ciclos, equivalente a 200 AV. En esa ventana se contará cuántas acciones consigue cada personaje y el daño que se produzca, incluidas las reacciones y las combinaciones de equipo. La progresión original también pretende desarrollar velocidad y daño, no solo daño base.

### Cómo reflejarlo sin perder información

No conviene reducir todo a un único promedio por turno. Si solo se divide el daño por las acciones de cada personaje, se oculta el valor de Velocidad; si solo se compara el daño total al terminar 200 AV, no se ve la eficiencia de cada acción ni qué integrante habilitó las reacciones.

**Propuesta para el artefacto:** mostrar al menos estas tres salidas para la misma simulación de 200 AV:

1. **Acciones por personaje:** número de turnos/acciones que obtiene cada uno en el intervalo, explicado por su Velocidad, el AV y los retrasos o adelantos.
2. **Daño total del equipo en 200 AV:** todo el daño realmente resuelto en el intervalo: golpes, reacciones, efectos periódicos, criaturas elementales y daño adicional por cargas. Cada instancia se cuenta una sola vez.
3. **Daño medio por acción y aporte habilitado:** el daño de cada personaje por sus acciones, y en una columna separada el incremento que habilitó al equipo mediante aplicaciones, reacciones, PEN, cargas o mejoras.

Para estimar el aporte habilitado sin adjudicar el mismo daño dos veces, puede compararse el resultado de una rotación con el de una versión control donde se quite una contribución concreta (por ejemplo, una aplicación o mejora), manteniendo iguales los demás supuestos. El daño total del equipo sigue siendo la métrica principal del resultado de la rotación; el promedio por acción y la contribución habilitada explican cómo se obtuvo.

La simulación debe seguir el orden real de acciones según AV: 200 AV es un horizonte temporal, no necesariamente dos acciones exactas de cada integrante. Los retrasos de acción, buffs de Velocidad y otras modificaciones pueden cambiar cuántas acciones entran en la ventana. Por eso, la progresión debe indicar también cómo crece Velocidad y no asumir un número idéntico de turnos por personaje.

### Próxima decisión pendiente

**Pendiente:** precisar qué regla determina el cierre de los 200 AV en el sistema actual: si se trata de una escala acumulada de AV desde el inicio de la ventana, y cómo se normalizan los AV cuando un personaje obtiene otra acción. Esto debe contrastarse con la implementación de la cola de turnos antes de afirmar que el modelo coincide con el combate real.

### Precisión terminológica del usuario

**Acordado:** para esta comparación, un turno/ciclo de equipo se observa como una ventana de 200 AV. Se cuentan las acciones que Kael, Sylvaine y Cassian alcancen a realizar en esa ventana, y todo el daño y los efectos que produzcan o habiliten.

**Distinción:** el resultado principal de esa ventana es **daño por ciclo de 200 AV** (o daño por turno/ciclo, según la nomenclatura del juego). DPS significa daño por segundo. Para convertir el resultado a DPS real se necesitaría definir una equivalencia temporal entre AV y segundos; mientras no exista esa conversión, no se deben presentar como la misma unidad.

La Velocidad sigue siendo importante porque cambia cuántas acciones caben en esos 200 AV. Se deben presentar el daño total del ciclo, las acciones de cada personaje y, como diagnóstico adicional, el daño medio por acción y el aporte que cada uno habilita al equipo.

## Contraste con el artefacto existente de Velocidad

**Hallazgo de revisión estática:** `Progresion_AV_Personajes.html` ya combina progresión de SPD y estadísticas de daño. Su escala actual de presentación define **100 AV = 1 turno de referencia** y compara dos turnos en **200 AV**. También calcula un DPS de referencia como daño por acción × acciones por 100 AV, pero advierte que no incluye acciones adicionales, prioridades o retrasos por estados.

**Aclaración acordada para los informes de balance:** usar **200 AV como una ventana/ciclo de comparación** y contar las acciones que los tres personajes realicen dentro de ella. Esta convención sirve para los informes y cálculos de diseño; no modifica la escala del juego ni implica una decisión sobre cómo funcionará AV en la versión jugable. El artefacto de Velocidad existente puede conservarse como antecedente de su modelo actual, sin tratar su etiqueta de 100 AV por turno como regla definitiva del juego.

El HTML de Velocidad ya permite editar acciones/SPD y observar su progresión, pero su estimación actual de DPS no integra reacciones ni otros efectos de equipo. La futura comparación por rol deberá usar la ventana de 200 AV acordada para informes y registrar daño directo, reacciones y contribuciones habilitadas.

## Próxima pregunta de diseño

**Acordado:** no fijar ahora armas ni los seis ataques equipados. Ese nivel de detalle se tratará al balancear personajes y armas; en esta fase no es necesario para definir el modelo de progresión.

**Siguiente pregunta pendiente:** ¿los hitos existentes de 1.000, 5.000, 15.000 y 40.000 deben seguir representando el daño esperado de una acción individual, y añadimos aparte una meta para el daño total del equipo por ciclo de 200 AV?


