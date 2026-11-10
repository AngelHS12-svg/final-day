# Final Day — Avance del proyecto

Fecha: 18 de octubre de 2026.

## Objetivo

Crear un juego de supervivencia con zombis que dé importancia a explorar lugares, reconocer suministros y decidir cuánto riesgo asumir. La primera persona es la perspectiva principal, con tercera persona y una cámara superior táctica opcionales. PC es la primera plataforma y móvil una ampliación posterior.

## Avance demostrable

La demo presenta una expedición con principio y final. El jugador sale de un refugio, registra una casa y otras zonas, recoge materiales y una radio, combate o evade infectados y debe regresar con vida. Se puede ganar, morir y comenzar otra partida.

Se implementaron movimiento con colisiones, tres cámaras, linterna, mochila, rareza, recogida de objetos y registro de contenedores. El acceso a la casa se realiza mediante una llave o una ventana rompible. El ruido de disparos o cristales puede atraer enemigos.

El combate incluye pistola con cargador y reserva, recarga, machete, daño, salud y curación mediante botiquines. Los siete infectados incluyen una variante mutante. Usan una malla de navegación, patrullaje, percepción visual e investigación de ruido.

El escenario contiene casa, taller, campamento y refugio. Los personajes, botiquines, radio, armas, muebles y vegetación son modelos originales construidos mediante geometría y materiales del proyecto. Hay animación procedural sencilla de extremidades y efectos de sonido sintetizados.

## Validación

Doce pruebas automatizadas aprobadas en Unity 6: conservación y capacidad del inventario, eliminación de objetos, protección frente a recogidas duplicadas, llave de puerta, interacción bloqueada por distancia y paredes, salud y muerte, movimiento y cámaras, y una prueba integrada de navegación, disparo, recarga, curación, ventana, suministros y victoria.

Las pruebas de integración entran en Play y usan entrada simulada. Para aislar el objetivo, preparan parte del botín directamente; no equivalen a una sesión manual completa de principio a fin. Se revisaron visualmente el menú inicial y la partida, incluidos el ataque de los zombis y la pantalla de derrota.

Los resultados originales se encuentran en `Logs/FinalDay-EditMode.xml`. La guía de la demo incluye los controles y la misión.

## Próximas etapas

Pulir arte, animaciones, dificultad y sensación de combate; ampliar los interiores y el guardado; medir rendimiento y adaptar controles a móvil. El multijugador y los saqueos entre jugadores permanecen en el diseño futuro: la demo no simula que esas funciones ya existan. Su regla central será exigir presencia online de atacante y defensor y resolver explícitamente las desconexiones durante el ataque.
