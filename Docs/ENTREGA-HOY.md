# Final Day — Demo de supervivencia

Demo de supervivencia para un jugador en PC. Esta versión incorpora nueve modelos originales creados en Blender y progreso local en el refugio.

## Jugar

En Unity: abrir `Assets/FinalDay/Scenes/SurvivalDemo.unity` y pulsar Play. También existe `Tools > Final Day > Abrir demo jugable`.

Si se entrega un ejecutable, ejecutar `Final Day.exe` dentro de la carpeta completa del juego. Conservar a su lado `Final Day_Data`, `UnityPlayer.dll` y los demás archivos generados.

## Misión

Comenzar la expedición, buscar la llave en la mesa del porche de la casa, recuperar cuatro piezas, dos vendas y la radio de emergencia, y regresar al círculo verde del refugio. Las cajas se registran manteniendo E. Las ventanas pueden romperse como acceso alternativo, pero generan ruido.

## Progreso del refugio

Al completar la misión, el refugio guarda las piezas, vendas, radios y botiquines recuperados. En otra expedición, pulsa E frente al banco de trabajo para fabricar un botiquín con dos piezas y dos vendas del almacén. Pulsa E en el almacén para llevarte un botiquín. La mochila (I) muestra el saldo. Si mueres, pierdes el botín de esa salida y conservas lo que ya habías guardado.

## Controles

| Control | Acción |
| --- | --- |
| WASD / ratón | Movimiento / mirar |
| Shift | Correr |
| Clic izquierdo | Disparar o atacar con machete |
| R | Recargar |
| Q | Alternar pistola y machete |
| E | Interactuar; mantener para registrar cajas |
| H | Usar botiquín |
| F | Linterna |
| V o 1 / 2 / 3 | Cambiar cámara; primera / tercera / táctica |
| I | Mochila |
| Esc | Pausa o cerrar mochila |
| Enter | Comenzar, reanudar o volver a jugar según la pantalla |
| F12 | Guardar una imagen de la partida en la carpeta `Capturas` junto al juego o proyecto |
| Alt + F4 | Cerrar el ejecutable de Windows |

## Contenido

- Refugio, casa con interior y techo, garaje y campamento abandonado.
- Zombis comunes y un mutante resistente; patrullan, investigan ruido, persiguen y atacan con navegación que respeta obstáculos.
- Pistola, recarga, munición, machete, salud, botiquines y efectos de sonido originales sintetizados.
- Modelos propios hechos en Blender para el superviviente, los infectados, la pistola y los objetos del refugio y de saqueo. Los personajes conservan la animación de extremidades; el entorno incluye también geometría del prototipo.
- Mochila de ocho casillas, objetos con rareza y suministros ubicados según el lugar.
- Primera persona principal y dos cámaras opcionales; la vista táctica oculta los techos.
- Menú inicial, pausa, victoria, derrota y reinicio de la expedición.

## Límites de esta entrega

Es una demo local. Conserva el progreso del refugio, pero no permite reanudar una expedición a mitad del recorrido. No incluye partidas online, saqueos entre jugadores ni controles táctiles. El diseño futuro conserva la regla de que ambos jugadores deben estar conectados para un saqueo.

Los modelos representan una dirección visual propia y sencilla; no son modelos extraídos de Last Day on Earth.

## Compilar y validar

`Tools > Final Day > Crear ejecutable para entrega (Windows)` produce `Builds/FinalDayDemo/Final Day.exe`. El menú `Validar prototipo` ejecuta las pruebas automatizadas del proyecto; sus resultados se registran en `Logs`.

La entrega incluye el resultado de la compilación y el XML de pruebas. El ZIP del proyecto incluye los FBX y la escena editable de Blender en `SourceArt`; excluye cachés, archivos temporales y compilaciones. El ZIP de Windows omite las capturas personales y los archivos auxiliares de depuración.

El proyecto y el ejecutable incluyen el ajuste de los letreros: se orientan hacia la cámara y se ocultan al estar demasiado cerca o al abrir los menús, para evitar texto invertido o que tape la vista.
