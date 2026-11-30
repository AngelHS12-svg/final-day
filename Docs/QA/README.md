# Evidencia de la candidata Windows

Versión 1.0.0-rc.2. Corte del 30 de noviembre de 2026 en America/Mexico_City.

`Resultados-pruebas.xml` conserva 23 pruebas aprobadas, cero fallos y cero omitidas. `Pruebas-automatizadas.csv` deriva del XML. La matriz diferencia pruebas automatizadas, revisión, verificación manual del creador y pendientes externos.

`Recorrido-Player/` conserva otras 26 comprobaciones aprobadas dentro del mismo Player rc.2 que se empaqueta. El diagnóstico camina, usa las entradas del juego, recoge llave y suministros, combate, extrae, guarda, reinicia, fabrica, retira y comprueba una muerte real. No utiliza teletransporte, botín inyectado ni invulnerabilidad. El código de salida fue cero y no se registraron errores del Player. El lanzador comparó el archivo real de progreso y su copia antes y después: ambos permanecieron intactos.

El modo `--qa-journey` usa un perfil aislado, limita ese proceso a 60 FPS y silencia su audio. Es integración automática del ejecutable, no beta humana. Se validó primero como 1.0.0-qa.1 y luego en rc.2. Un primer intento del guion dejó de defenderse durante el regreso y terminó en derrota; se corrigió la conducción del diagnóstico, sin atribuir ese fallo a una regla del juego.

La evidencia también registra una huella SHA-256 de ejecutable, motor y datos de juego antes y después del recorrido. El empaquetador compara esa huella con la carpeta a distribuir: no permite etiquetar otra build usando resultados anteriores. Los errores de inicialización o escritura del diagnóstico finalizan el proceso con salida de error.

`Rendimiento.csv` conserva el antecedente del ejecutable Windows rc.1 a 1280×720 en el equipo de desarrollo, con jugador en el punto inicial y enemigos activos. La ventana de observación duró unos 340 segundos. El registrador alcanzó su límite de 120000 cuadros: la muestra de juego contabilizada cubre unos 161 segundos. No equivale a medir cinco minutos de recorrido, a una frecuencia presentada por el monitor ni a un mínimo de hardware certificado. Los percentiles describen tiempos del bucle de Unity; la memoria corresponde a asignaciones de Unity.

`Informe-compilacion.txt` es el resumen de la build. Las imágenes del portafolio son capturas de inspección, con poses preparadas y guardado real deshabilitado; no representan beta ni mediciones de rendimiento.

Pendientes para fundamentar Master: beta con personas externas y correcciones asociadas, recorrido en otra computadora y requisitos mínimos sustentados. Android permanece fuera del alcance elegido. El juego puede ejecutarse y revisarse en Windows mientras se completa esa validación.
