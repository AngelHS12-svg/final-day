# Final Day para Windows

Versión Release/Master Windows 1.0.0. Supervivencia local para un jugador en el Bosque de Santa Lucía. Validación local; sin beta externa ni certificación de otros equipos.

## Instalar y jugar

Extrae el ZIP completo en una carpeta donde tengas permisos de escritura. Abre `Final Day.exe`, conservando a su lado `Final Day_Data`, `UnityPlayer.dll` y los demás archivos. No requiere Unity ni Blender instalados. Usa un sistema Windows de 64 bits y un equipo compatible con DirectX 11; los requisitos mínimos de rendimiento siguen en validación.

Pulsa **Comenzar expedición** o Enter. Reúne **4 piezas recuperadas, 2 vendas y 1 radio** y regresa al círculo verde del refugio, al sur. El taller contiene piezas; la casa contiene suministros médicos y la radio. Hay recursos adicionales en el campamento.

## Controles

| Entrada | Acción |
| --- | --- |
| W A S D | Moverse según la cámara. |
| Ratón | Mirar en primera/tercera persona; apuntar en vista táctica. |
| Shift | Correr. |
| Clic izquierdo | Disparar o atacar con machete. |
| R | Recargar la pistola. |
| Q | Cambiar pistola/machete. |
| E | Abrir, recoger o usar una estación. Mantener para registrar contenedores. |
| H | Usar un botiquín de la mochila si falta salud. |
| F | Encender/apagar la linterna. |
| V o 1 / 2 / 3 | Alternar cámara o elegir primera/tercera/táctica. |
| I | Abrir/cerrar la mochila; el juego queda detenido. |
| Esc | Pausar/reanudar o cerrar la mochila. |
| Enter | Comenzar, reanudar o reiniciar según la pantalla. |
| F12 | Guardar una captura en la carpeta persistente del juego. |

El menú inicial, la pausa y los resultados ofrecen controles de volumen independientes para música y efectos, además de **Salir del juego**. Los volúmenes se recuerdan en este equipo.

## Explorar y sobrevivir

Busca la llave del porche para abrir la casa. Romper una ventana ofrece otro acceso, pero hace ruido; los disparos también pueden atraer infectados. Debes acercarte a los objetos y tener un acceso visible: no se puede recoger a través de paredes. En la vista táctica apunta al objeto con el cursor y acércate físicamente.

La mochila tiene ocho casillas con apilado. La rareza aparece con texto y color: común, poco común y raro. Si no cabe el contenido completo, el contenedor conserva sus objetos. La munición recogida se incorpora automáticamente a la reserva del arma; su capacidad es limitada.

La salud inicia en 100. Un botiquín recupera hasta 55 puntos sin superar el máximo y no puede revivir al personaje. La pistola tiene 12 balas por cargador; usa el machete cuando necesites ahorrar munición. El contador de abatidos representa la puntuación del recorrido y el tiempo permite comparar expediciones.

## Extraer, guardar y fabricar

Cuando tengas los suministros requeridos, entra en la zona de extracción. Una victoria guarda piezas, vendas, radios, botiquines sobrantes y estadísticas en el almacén del refugio. Si no se puede guardar, se informa el problema y la expedición permanece activa con la mochila intacta; no se mostrará una victoria guardada.

En otra expedición, usa E en el banco: **2 piezas + 2 vendas del almacén = 1 botiquín**. Retíralo con E en el contenedor metálico cercano. La operación requiere espacio en la mochila y una escritura correcta del guardado.

Al morir se pierde la carga de la salida y se conserva el almacén de extracciones anteriores. **No se guarda una expedición a mitad del recorrido.** Repetir crea otra salida con recursos y enemigos renovados. Las opciones de volumen y el progreso son locales; copiar el repositorio no transfiere tu partida.

El guardado se encuentra en `Application.persistentDataPath/Refuge/profile-v1.json`, normalmente dentro de `%USERPROFILE%/AppData/LocalLow/DefaultCompany/Final Day/`. Su copia `.bak` se intenta recuperar si el archivo principal es ilegible. F12 guarda imágenes en `Capturas`, dentro de esa misma carpeta persistente. No elimines ni modifiques estos archivos mientras el juego esté abierto.

## Alcance y problemas conocidos

La carpeta incluye `Probar-Recorrido.cmd` como diagnóstico opcional. Ejecuta una misión automática y comprueba extracción, reinicio, fabricación y derrota con un perfil separado. No uses los controles durante esa prueba; su resultado no sustituye jugar ni evaluar la diversión. El registro queda en `QA-Player.log` y el JSON dentro de `Diagnosticos`, en los datos persistentes. `Probar-Recorrido.ps1` añade la comparación del guardado original antes y después para quien utilice PowerShell.

Esta versión es para Windows, un jugador y una sola zona. No incluye servidores, saqueos entre usuarios, continuación a mitad de expedición ni versión Android. Sus animaciones son procedurales mediante pivotes de los modelos.

Si no inicia, confirma que extrajiste todos los archivos y que tu equipo admite DirectX 11. Para informar un problema anota versión, pasos, resultado y equipo; conserva `Player.log` de la carpeta persistente. Las pruebas de beta con personas y los requisitos mínimos medidos se documentan aparte: un compilado correcto no sustituye esas verificaciones.
