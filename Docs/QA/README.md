# Evidencia Release/Master Windows 1.0.0

Aceptación local acordada con el estudiante, por disponibilidad de una sola computadora. Los archivos identifican las comprobaciones realmente ejecutadas y no atribuyen resultados a participantes externos.

- Resultados-pruebas.xml: 23 pruebas de regresión de Unity.
- Instalacion-local/: distribución comprimida y extraída en una carpeta nueva; recorrido completo en 1024x768, 1920x1080 y 2560x1080; prueba prolongada a 720p hasta superar 300 segundos de juego medidos.
- Recorrido-Player/: resultado de resistencia y protección del perfil. Los ciclos usan entradas del juego, colisiones, botín real y enemigos activos; no hay teletransporte, suministros inyectados ni invulnerabilidad.
- Rendimiento.csv: muestra local de la Master bajo límite diagnóstico de 60 FPS. Describe el bucle de Unity y memoria asignada, no FPS máximos, tiempos GPU ni mínimos certificados para otro hardware.
- Interfaz-resoluciones/: inspección estática con cámara y RenderTexture del proyecto real. No es beta humana ni prueba de rendimiento. Capturas nativas negras de ventanas sin foco se excluyen como evidencia visual.

El lanzador compara el guardado original y su copia antes y después. Una huella de los binarios, motor y datos vincula la evidencia con la carpeta empaquetada y rechaza otra build. Los fallos de inicialización o escritura del diagnóstico terminan con código de error.

No se realizaron beta humana externa ni pruebas en otro hardware. Los instrumentos y fichas vacías se conservan para futuras sesiones. Android está excluido; el propietario se encarga del acceso público al repositorio. Las candidatas anteriores se conservan como antecedentes.
