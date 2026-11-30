# Final Day 1.0.0 rc2

Cierre del 30 de noviembre de 2026. Plataforma: Windows de 64 bits. Candidata con validación ampliada; no se anuncia una beta externa realizada.

## Cambios

- Modo opcional `--qa-journey`: prueba la misión completa dentro del Player con entradas virtuales de teclado y ratón, movimiento real, colisiones y enemigos activos.
- El recorrido comprueba botín, combate, extracción, persistencia, reinicio, fabricación, retirada y derrota. Usa un perfil aislado; no teletransporta ni inyecta objetos.
- Lanzadores de diagnóstico incluidos en la carpeta Windows. El script PowerShell compara el guardado original y su copia antes y después.
- Huella del contenido ejecutable y sus datos para vincular la prueba con el ZIP. El empaque rechaza carpetas que no correspondan a la build probada.
- Los fallos de creación del diagnóstico o escritura de su informe terminan con salida de error.
- Fichas vacías para beta y segundo equipo; instrucciones de descarga y ruta de compilación corregidas.
- La candidata rc.1, su etiqueta y archivos publicados se conservan como antecedente.

## Evidencia

Los resultados finales se conservan en `Docs/QA/Resultados-pruebas.xml` y `Docs/QA/Recorrido-Player/`. La regresión del juego normal reúne 23 pruebas. El nuevo recorrido contiene 26 comprobaciones; se validó primero en una build separada y se ejecuta nuevamente en el mismo binario que se empaqueta.

La medición de rendimiento de rc.1 se mantiene como antecedente con su versión y alcance explícitos. Beta externa, otro equipo y requisitos mínimos certificados continúan pendientes para fundamentar Master.
