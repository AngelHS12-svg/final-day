# Probar Final Day en otra computadora

Usar la candidata Windows publicada, no el editor de Unity. Esta prueba documenta compatibilidad en un segundo equipo; no sustituye observar a otro jugador.

## Preparación

1. Iniciar sesión con una cuenta que tenga acceso al repositorio privado y abrir [la entrega 1.0.0-rc.2](https://github.com/AngelHS12-svg/final-day/releases/tag/v1.0.0-rc.2).
2. Descargar `FinalDay-1.0.0-rc.2-Windows-x64.zip` y extraer **todo** el contenido.
3. Mantener `Final Day.exe`, `Final Day_Data`, `UnityPlayer.dll`, las demás bibliotecas y el archivo LEEME juntos. No hace falta Unity ni Blender.
4. Anotar versión de Windows, modelo del equipo y CPU/RAM/GPU si se conocen, además de resolución utilizada. No inventar datos de hardware.

## Recorrido de compatibilidad

- Abrir el ejecutable: anotar si aparece el menú y si se oyen música y efectos.
- Comenzar, caminar, correr y mirar. Probar I, Esc, F y las cámaras 1, 2 y 3.
- Buscar la llave del porche y abrir la casa; registrar una caja manteniendo E.
- Reunir cuatro piezas, dos vendas y una radio; volver al círculo del refugio.
- Reiniciar desde la victoria y comprobar que el almacén conserva los suministros.
- Fabricar en el banco y retirar un botiquín del almacén. Comprobar cantidades.
- Probar una derrota y un reinicio; comprobar que la salida perdida no elimina el almacén anterior.
- Salir, abrir de nuevo y verificar el progreso del refugio.

Registrar qué pasos se completaron, dónde hubo problemas, tiempo aproximado, cambios de resolución y cualquier ayuda recibida. Una captura de victoria por sí sola no demuestra todos los pasos.

## Evidencia que devolver

Opcionalmente ejecutar `Probar-Recorrido.cmd` sin usar los controles mientras termina. Repite las verificaciones internas con un perfil separado y produce un registro; no sustituye el recorrido manual ni la beta de jugabilidad. El script PowerShell opcional añade comparación del guardado original y su copia.

Completar `Ficha-segundo-equipo.csv` o escribir los mismos campos en texto. Adjuntar capturas útiles y, si hay un error, `Player.log` de la carpeta persistente del juego. No enviar contraseñas, credenciales o el contenido completo de otras carpetas del equipo.

Para una medición opcional, iniciar el ejecutable con `--benchmark`. Al salir normalmente se genera un CSV en `Diagnosticos` dentro de `Application.persistentDataPath`, junto a los datos del juego. Describe solo el tiempo jugado que quedó registrado; en rc.1 el muestreo tiene límite de 120000 cuadros. Si el límite se alcanza antes, no anunciar cinco minutos medidos.

## Decisión de compatibilidad

Se considera comprobado el segundo equipo si inicia, permite completar y repetir la misión, guarda correctamente y no presenta un error crítico en el recorrido. Los mínimos de hardware se derivarán de equipos realmente medidos, no del hecho de que una computadora potente funcione.
