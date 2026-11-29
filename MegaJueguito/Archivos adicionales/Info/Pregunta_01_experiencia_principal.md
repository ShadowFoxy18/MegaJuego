# Pregunta 01 — Experiencia principal del combate

**Proyecto:** Aetherion: The Ethereal Tower / MegaJuego  
**Estado:** Respondida; prioridad principal acordada para orientar el diseño  
**Tipo:** Pregunta de diseño; las opciones son ideas para orientar la conversación, no decisiones aprobadas.

## Pregunta

¿Qué decisión quieres que el jugador disfrute más repetir durante los combates?

Puedes elegir una opción o explicarlo con tus propias palabras:

1. **Combinar elementos y provocar reacciones** para explotar las debilidades del enemigo.
2. **Gestionar AV y energía** para decidir cuándo actuar, aguantar o reservar recursos.
3. **Coordinar los roles del trío** y escoger qué personaje debe actuar en cada situación.
4. **Otra prioridad**: descríbela brevemente.

## Para qué sirve

La respuesta ayudará a definir el gancho jugable y a priorizar qué enseñar y comprobar primero en el prototipo. Después podremos concretar cómo se manifiesta esa decisión en un turno y qué experiencia busca producir, siguiendo el esquema MDA.

## Respuesta del usuario

La prioridad principal es **coordinar los roles del trío y elegir qué personaje debe actuar**. La gestión de AV y recursos acompaña esa decisión, y las reacciones elementales son importantes porque permiten distintas formas de enfrentarse a los enemigos.

La Maga empieza con Agua, Fuego y Viento. La progresión de los otros elementos combina dos vías relacionadas: (1) al subir por la torre se obtienen puntos de afinidad en los elementos iniciales; alcanzar un umbral en uno desbloquea su elemento asociado; (2) la XP acumulada al recorrer la torre se conserva entre intentos y puede gastarse en mejoras permanentes de afinidad inicial. La afinidad obtenida durante cada ascenso se reinicia al terminarlo. Los elementos asociados esperados son Hielo con Agua, Electricidad con Fuego y Naturaleza con Viento; confirmar la correspondencia al formalizar el sistema.

Las zonas de descanso permitirían curar el daño recibido y salir de la torre desde ese punto. Para regresar al mismo punto se pagaría un porcentaje todavía sin fijar de los recursos conseguidos.

## Decisión derivada

**Acordado como prioridad de diseño:** la coordinación de roles es el foco del combate; AV/recursos aportan una capa secundaria y las reacciones son una herramienta relevante para construir la estrategia.

**Propuesta registrada, detalles pendientes:** descanso con curación y posibilidad de abandonar y reanudar desde el punto alcanzado pagando una fracción de los recursos. Faltan el porcentaje, los recursos afectados y el momento exacto del cobro.

**Aclaración de progresión:** la afinidad obtenida durante el ascenso es temporal y se reinicia; la XP acumulada persiste y se puede invertir en un conjunto más amplio de mejoras permanentes para el personaje, no solo afinidad inicial. Las mejoras permanentes se organizan en un árbol propio para cada personaje. Falta definir la estructura interna, costes, límites y efectos redundantes con el progreso de afinidad de la torre.

**Lectura crítica:** esta dirección es coherente si cada personaje ofrece una decisión táctica que los demás no sustituyen fácilmente. Hay que cuidar que la progresión elemental no convierta a la Maga en la única fuente de decisiones interesantes. El coste de volver desde un descanso puede dar peso a seguir o retirarse, pero debe calcularse de forma clara para que no se sienta como una penalización arbitraria.





