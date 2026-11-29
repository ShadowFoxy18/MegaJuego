# Revisión de Archivos adicionales

**Proyecto:** Aetherion: The Ethereal Tower / MegaJuego  
**Fecha:** 27 de noviembre de 2026  
**Tipo de revisión:** estructura y consistencia documental; no se modificaron fuentes de diseño ni artefactos.  
**Estado:** revisión estática. El GDD y las hojas no se probaron en Unity/Excel durante esta revisión.

## Conclusión

La carpeta tiene una separación útil entre artefactos, documentación, notas de diseño e informes. El problema principal es que hay contenido de distintas edades y estados mezclado: el GDD figura como fuente oficial, pero algunos puntos del GDD y de una hoja de cálculo todavía describen reglas antiguas; además, hay una contradicción interna actual sobre Naturaleza + Viento.

No conviene usar todos los archivos como si tuvieran el mismo nivel de vigencia. El acuerdo de trabajo ya define al GDD y los artefactos como fuentes oficiales y a los MD temáticos como referencia; cualquier consolidación del GDD queda pendiente hasta que el usuario la pida.

## 1. Mapa de la carpeta

| Carpeta | Contenido | Uso recomendado |
|---|---|---|
| `Documentacion` | GDD `.docx` | Documento oficial según el acuerdo actual. Algunas secciones requieren revisión antes de servir como referencia de implementación. |
| `Artefactos` | Hojas de cálculo y prototipos HTML de daño, reacciones, progresión y colas | Herramientas de diseño y balance. Cada artefacto debe indicar si usa reglas vigentes o datos de prueba. |
| `Info` | Acuerdos, MD temáticos, propuestas y pendientes | Registro de decisiones, análisis y trabajo futuro. No todas las propuestas son reglas aprobadas. |
| `Informes` | Informe total versión 1 y archivo ZIP de la skill Sakurai | Material de consulta/procedencia, no fuente de reglas del juego. |
| `References` | GIF de referencia | Referencia visual. El nombre en inglés desentona con las demás carpetas y el nombre del GIF no explica su contenido. |

La ubicación está bien encaminada, pero falta un índice breve que diga qué archivo consultar para cada tema y cuál prevalece cuando hay diferencias.

## 2. Hallazgos prioritarios

### 2.1 Naturaleza + Viento se contradice en la documentación de reacciones

**Estado: Discrepancia documental; requiere corregir la ficha temática cuando se autorice.**

- En `Reacciones_elementales_MegaJuego.md`, el catálogo de interacciones dice que Naturaleza + Viento **no** provoca reacción directa y que sus marcas pueden coexistir.
- Más adelante, en el apartado de Viento del mismo documento, se afirma que la reacción Naturaleza + Viento **sí existe** y que su ficha está pendiente.
- `Dinamicas_Corrupcion_Reacciones.md` y `Ficha_elementos_MegaJuego.md` repiten la segunda formulación, aunque el catálogo del propio documento elemental dice lo contrario.

La formulación que encaja con la aclaración más reciente del usuario es: **Naturaleza y Viento pueden coexistir, pero no reaccionan directamente entre sí.** Las interacciones de un Huracán con cada marca son independientes y no constituyen una reacción Naturaleza + Viento.

### 2.2 La matriz de reacciones de `Formula de daño.xlsx` es una referencia antigua

**Estado: Antiguo/provisional; no usar como catálogo vigente.**

En `Hoja2`, la matriz contiene “Quemado” en la mayoría de los cruces y repite los cuatro rótulos antiguos —Transformativa, Multiplicativa, Aditiva y Limpiadora— como si aplicaran a casi cualquier combinación. También solo enumera siete elementos: no aparecen Físico ni Lumen, y usa “Etereo”.

Eso no corresponde al catálogo actual de nueve elementos ni a las definiciones actuales de tipos. La propuesta más clara para los documentos recientes es registrar tres tipos funcionales —Aditiva, Multiplicativa y Transformativa— y una etiqueta de limpieza combinable cuando corresponda. La hoja necesita una marca visible de **histórica/provisional** o una actualización autorizada antes de usarse para diseñar o programar.

### 2.3 GDD y cálculos actuales no coinciden en una constante

**Estado: Por consolidar en el GDD; no se editó el documento.**

- En el GDD, la explicación del bono elemental indica una constante final **12**.
- En `Formula de daño.xlsx`, la constante equivalente está en `Q14` con valor **1,2**; esto coincide con la fórmula mostrada por el usuario en la captura posterior.
- `Preguntas_y_puntos_pendientes_MegaJuego.md` todavía plantea “¿1,2 o 12?” como pregunta abierta, aunque la captura posterior ya resuelve esa diferencia a favor de 1,2.

El acuerdo actual dice que el GDD es fuente oficial y no debe modificarse sin petición expresa. Por eso este punto se registra como discrepancia para una futura consolidación, no se corrige automáticamente.

### 2.4 El GDD conserva fichas elementales antiguas

**Estado: Contenido del GDD por revisar antes de usarlo como especificación de implementación.**

La sección elemental describe Agua/Hielo y Fuego/Electricidad como versiones “V1/V2”, presenta Corrupción como aditiva y con duración de dos turnos, y describe Viento como “Absorción elemental” dirigida a aliados. Son formulaciones de una versión previa frente a las reglas y nombres que se fueron definiendo después en los MD temáticos.

El GDD sigue siendo la fuente oficial por acuerdo, pero su sección elemental aún no refleja el nivel actual de detalle. Hasta que se pida consolidarla, los MD deben conservar su estado de propuesta/registro y no cambiar por sí solos el contenido oficial.

### 2.5 La fórmula de reacción y sus valores siguen en estado de diseño

El documento de reacciones separa correctamente el multiplicador de un golpe detonador del daño propio de reacción, e identifica como pendientes los valores por reacción y la incorporación de Tasa de Anomalía. Conviene conservar esa separación en los artefactos. No presentar la curva provisional del configurador como una fórmula final aprobada para todas las reacciones.

## 3. Documentos que están razonablemente bien delimitados

- `Informe_sistema_dialogos_Keys_JSON.md` distingue la localización ya implementada de las conversaciones que siguen pendientes; no confunde ambas cosas.
- Los informes de inventario y economía se presentan como propuestas, con decisiones como moneda, capacidad, costes y guardado todavía pendientes.
- `Modelo_Acciones_y_Colas_de_Combate.md` se identifica como propuesta y separa la cola de AV de las colas adicionales; no afirma que el sistema ya exista en código.
- `Plan_inicio_y_fin_del_combate.md` se presenta como plan futuro. La carga aditiva y el regreso a la dungeon no están documentados como implementación terminada.
- `Pregunta_01_experiencia_principal.md` mantiene la prioridad de diseño pendiente y no inventa una respuesta.

## 4. Recomendaciones de organización

1. Añadir un índice `README` a `Archivos adicionales` con una tabla de fuentes: tema, archivo vigente, estado y fecha de revisión.
2. Usar una etiqueta única en cada documento: **Acordado**, **Propuesta**, **Pendiente**, **Por comprobar** o **Histórico**. Evitar que un mismo archivo mezcle reglas confirmadas y recomendaciones sin marcarlas por apartado.
3. Corregir primero la contradicción Naturaleza + Viento en los MD relacionados y marcar `Hoja2` como antigua antes de que alguien copie esa matriz al código.
4. Cuando el usuario autorice la consolidación, actualizar la sección elemental y la constante del GDD a partir de la decisión vigente; revisar a la vez el anexo de pendientes para retirar preguntas ya resueltas.
5. Renombrar `References` a `Referencias` y dar al GIF un nombre descriptivo si el equipo quiere mantener todos los directorios en español.
6. Mantener el ZIP de Sakurai y el informe versión 1 como material de procedencia/histórico; no mezclarlos con reglas actuales de combate.

## 5. Alcance y límites

La revisión cubrió el inventario de archivos, los MD temáticos, la estructura y texto extraído del GDD, y la estructura/celdas relevantes de las hojas de cálculo. No se recalcularon los libros en Excel, no se verificó el render visual de las hojas ni se hizo una prueba de Unity. Las discrepancias descritas son documentales y no prueban por sí solas qué versión está usando el juego en ejecución.
