# Final Day 1.0.0 rc1

Fecha del cierre iniciado: 29 de noviembre de 2026, America/Mexico_City. Plataforma: Windows de 64 bits. Estado: candidata de liberación; beta externa y aprobación Master pendientes.

## Cambios de esta candidata

- Sesión con estados explícitos y evento de transición: inicio, jugando, pausa, inventario, victoria y derrota.
- Las acciones de comenzar, reanudar, abrir inventario y curar respetan el estado actual. Los abatidos se registran mediante una operación de la sesión.
- Zona física de extracción con trigger, filtrado del jugador y comprobación de misión.
- Una extracción con error de guardado conserva mochila y estado de juego y muestra el aviso. Los reintentos se limitan para evitar escrituras continuas.
- Música ambiental original de 24 segundos, SFX sintetizados, pool de doce fuentes y volúmenes separados recordados localmente.
- Botón de salida, versión visible y menú reorganizado.
- F12 escribe en la carpeta persistente y maneja errores de creación de directorio.

## Validación

Regresión actual de esta candidata: 23 pruebas aprobadas, cero fallos y cero omitidas. `Docs/QA/Resultados-pruebas.xml` conserva la ejecución. Incluye los veinte casos previos y comprobaciones nuevas de estados, trigger, fallo de extracción, composición musical y límite de munición.

La build Windows compiló con cero errores y cero advertencias y se comprobó fuera del editor. El estudiante confirmó las teclas de inventario y pausa. `Docs/QA/Rendimiento.csv` conserva una observación local de la escena inicial con alcance limitado, descrito en el README de QA. La beta externa, recorrido en otro equipo y acceso del evaluador siguen pendientes.

## Límites declarados

Un jugador, una zona, progreso del refugio entre extracciones y tres cámaras. Sin multijugador, Android, guardado a mitad de expedición ni clasificación de edad oficial. La versión Windows no satisface por sí sola una exigencia de entrega adicional para Android.
