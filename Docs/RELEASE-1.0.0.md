# Final Day 1.0.0 Windows

Release/Master de alcance Windows y aceptación mediante QA local. Fecha: 30 de noviembre de 2026. Las candidatas rc.1 y rc.2 se conservan como antecedentes.

- Instalación portable mediante extracción en una carpeta limpia, sin depender del editor.
- Pruebas del recorrido completo en 1024×768, 1920×1080 y 2560×1080; inspección de interfaz por separado.
- Prueba prolongada con expediciones completas hasta acumular al menos 300 segundos medidos de juego. Incluye combate, extracción, guardado, fabricación, retirada, derrota y reinicio.
- Interfaz con escalado Expand para conservar el contenido de referencia dentro de distintas relaciones de aspecto.
- Perfil de diagnóstico aislado; hashes del guardado original y copia comparados antes y después.
- Huella de ejecutable y datos que vincula la build probada con los archivos empaquetados.

El diagnóstico limita su proceso a 60 FPS y silencia audio. Sus tiempos son del bucle de Unity, no tiempos GPU ni rendimiento máximo. No se certifican requisitos mínimos de rendimiento para otros equipos.

La beta con personas externas y la prueba en otro hardware no se realizaron. El estudiante eligió QA local por disponibilidad; se documenta esa limitación sin sustituirla por resultados inventados. Android está excluido. El acceso público del repositorio queda a cargo del propietario.
