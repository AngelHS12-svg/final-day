# Plan de desarrollo propuesto

Para la entrega final universitaria, consultar el [plan de cierre Release/Master 1.0.0](PLAN-RELEASE-MASTER.md), revisado el 29 de noviembre de 2026. Este archivo conserva el plan y los avances históricos.

Estado: demo básica de supervivencia para una entrega de avances hoy. La fecha de entrega final se concretará más adelante; los hitos posteriores se ordenan por dependencia.

Actualización para la entrega de hoy: existe una demo local jugable con siete infectados (incluido un mutante), armas, recarga, curación, objetos y búsqueda de cajas, acceso por puerta o ventana rompible, tres cámaras y estados de inicio, pausa, victoria, derrota y reinicio. Doce pruebas automatizadas aprobadas en Unity, incluidas dos que entran en Play. Ver [entrega](ENTREGA-HOY.md). Las notas del primer avance más abajo conservan su estado histórico.

Confirmado: PC primero, móvil después; primera persona principal, tercera persona y vista táctica opcionales. La entrada está separada del movimiento y de la cámara. Todavía no hay controles táctiles ni validación de rendimiento en celular.

## Hito 0 — Preparación

- Cámara y plataforma concretadas. Requisitos universitarios pendientes.
- Preparar control de versiones y una primera copia recuperable del proyecto.
- Comprobar que la escena inicial abre y compila en Unity `6000.0.37f1`.
- Si se incorporan conexiones con los editores, validarlas con una operación pequeña y reversible.

Revisión inicial completada, decisiones de cámara y plataforma documentadas, scripts compilados por Unity y escena de exploración generada. Control de versiones, integración MCP y requisitos universitarios siguen pendientes.

## Avance del 18 de octubre

Implementados: movimiento con colisiones, tres cámaras, linterna, puerta que requiere llave, objetos de rareza fija, mochila de ocho casillas y objetivo de volver al refugio. Escena propia creada mediante herramienta de editor reproducible que conserva la escena inicial.

Pendientes del hito 1: ventana rompible, contenedores, zombi, combate, daño y derrota/reinicio. El éxito del recorrido está implementado; no se considera terminado el hito completo. Ver [guía y validación](PROTOTIPO.md).

## Hito 1 — Expedición a una casa

Pregunta que debe responder: ¿explorar esta casa es interesante incluso con gráficos provisionales?

Alcance propuesto para una sesión de aproximadamente 5 a 10 minutos:

1. Personaje y cámara según la perspectiva elegida, movimiento y colisiones.
2. Casa pequeña de una planta y refugio de retorno, hechos con formas simples.
3. Linterna y una habitación oscura con objetos distinguibles.
4. Interacción común para puertas, objetos y contenedores.
5. Puerta con llave; ventana rompible como acceso alternativo.
6. Mochila de casillas con apilado y transferencia de objetos.
7. Un zombi común con navegación, detección, ataque y daño al jugador.
8. Un recurso que se recupera de un objeto del entorno en una interacción breve.
9. Objetivo visible: recuperar suministros y regresar. Pantalla de éxito o derrota y reinicio.

Un solo sistema de daño y una sola arma provisional bastan. La primera versión utiliza cantidades de botín fijas para poder evaluar el recorrido.

### Criterios de aceptación

- Completar una expedición desde el inicio hasta el regreso al refugio.
- Poder usar ambos accesos y comprender su diferencia de riesgo.
- Impedir interacción a través de paredes o fuera de alcance.
- El zombi no atraviesa paredes ni puertas cerradas; reacciona al acceso roto cuando corresponda.
- Transferir conserva el total de objetos y respeta la capacidad de ambas partes.
- Una mochila llena da una explicación y no elimina el objeto del contenedor.
- La iluminación permite encontrar lo necesario sin un brillo que revele toda la habitación.
- El jugador puede perder y reiniciar sin reiniciar el editor.
- La consola no presenta errores durante el recorrido.

No incluir todavía mundo abierto, destrucción general de edificios, servidores públicos, economía de pago ni catálogo grande de armas. Son ampliaciones del proyecto.

### Prueba con personas

Dar el objetivo a 3–5 personas que no hayan desarrollado la escena. Observar sin explicar cada interacción. Registrar dónde se atascan, qué encuentran interesante, cuánto tardan en conseguir materiales y si desean hacer otra expedición. Usar los resultados para decidir el siguiente hito.

## Hito 2 — Progresión local

Avance de noviembre: el refugio guarda el botín al extraer y permite fabricar y retirar botiquines para otra salida. Se incorporaron nueve modelos propios hechos en Blender. El siguiente paso de este hito es una segunda zona con sus propios riesgos y recompensas.

Añadir guardado y carga, utilidad de suministros en el refugio, definición de objetos mediante datos, rareza contextual y una segunda zona de mayor dificultad. Introducir un mutante después de probar el zombi común.

Salida: varias expediciones conservan progreso y generan decisiones distintas. Guardar y cargar no duplica ni pierde objetos.

## Hito 3 — Prueba de saqueo con dos jugadores

Decidir alojamiento y librería de red mediante una prueba pequeña. Implementar presencia y reglas de saqueo bajo autoridad del servidor. Usar una base mínima con una puerta, una ventana, una pared rompible y un contenedor.

Casos obligatorios: defensor desconectado antes del inicio, atacante desconectado, caída durante el ataque, reconexión, solicitudes simultáneas, transferencia repetida y cierre por tiempo. Validar también aviso al defensor, protección inicial y recuperación tras derrota.

Salida: dos clientes reales y un servidor comprueban las reglas. Una simulación de estados local puede ayudar a probar lógica, pero no sustituye esta prueba.

## Hito 4 — Muestra representativa y evaluación comercial

Sustituir parte del arte provisional por un pequeño conjunto modular propio en Blender. Añadir sonido, interfaz consistente, ajustes de accesibilidad y mediciones de rendimiento en el dispositivo elegido. Preparar una build reproducible para pruebas externas.

Evaluar interés de jugadores, esfuerzo de producir nuevas zonas y coste de operación si hay servidores. Elegir entonces el alcance de una posible publicación y su modelo comercial.

## Organización técnica propuesta

Crear carpetas conforme aparezca contenido, evitando estructuras vacías innecesarias:

- `Assets/FinalDay/Scenes`: escenas propias del juego.
- `Assets/FinalDay/Scripts`: sistemas de personaje, interacción, inventario y amenazas.
- `Assets/FinalDay/Data`: definiciones editables de objetos y configuración.
- `Assets/FinalDay/Prefabs`: piezas reutilizables.
- `Assets/FinalDay/Art` y `Audio`: recursos que consume Unity.
- `SourceArt`: archivos fuente de Blender y exportaciones de trabajo.
- `Docs`: decisiones, instrucciones y resultados de pruebas.

Separar la lógica de inventario y de elegibilidad de saqueos de la interfaz y el control del personaje para poder verificar sus reglas. Evitar seleccionar una arquitectura grande o un servicio online antes de necesitarlo.
