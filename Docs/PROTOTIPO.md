# Prototipo de exploración 0.1

Esta guía conserva la primera prueba. Para la demo actual con zombis, combate, botiquines y pantallas de partida, consultar [la entrega jugable](ENTREGA-HOY.md) y abrir `SurvivalDemo.unity`.

Primera persona principal, tercera persona y cámara táctica opcionales. PC es el primer objetivo; móvil sigue en el alcance del proyecto.

## Abrir y jugar

En Unity `6000.0.37f1`, abrir `Assets/FinalDay/Scenes/ExplorationPrototype.unity` y pulsar Play. También está disponible el menú `Tools > Final Day > Abrir o crear prototipo de exploración`.

La herramienta de editor crea una escena nueva si falta. Si existe, la abre sin regenerarla ni sobrescribir cambios. La escena inicial de la plantilla se conserva y la lista de escenas de compilación no se modifica.

## Controles

| Tecla | Acción |
| --- | --- |
| WASD | Moverse |
| Ratón | Mirar en primera y tercera persona; señalar objetos en vista táctica |
| Shift izquierdo | Correr |
| V | Cambiar cíclicamente entre cámaras |
| 1 / 2 / 3 | Primera persona / tercera persona / táctica |
| F | Encender o apagar linterna |
| E | Interactuar con el objeto señalado y cercano |
| I | Abrir o cerrar mochila |
| Esc | Suspender controles y liberar cursor; volver |

Hay bindings básicos de mando como apoyo, sin validación manual completa: stick izquierdo para movimiento, derecho para mirar, botón sur para interacción, oeste para linterna, hombro derecho para cámara, Select para mochila y Start para liberar controles.

## Recorrido

1. Se empieza entre el refugio y una casa. Buscar la llave sobre la mesa exterior, a la izquierda de la entrada.
2. Acercarse, apuntar a la llave y pulsar E. Abrir la puerta con E después de recogerla.
3. Encender la linterna con F para explorar. Buscar tres piezas recuperadas en el banco de trabajo y dos vendas en el armario médico.
4. Se puede recoger una radio averiada rara en la parte posterior y consultar la mochila con I.
5. Regresar al círculo verde del refugio. La interfaz confirma el objetivo cuando se llevan las piezas y las vendas.

En la vista táctica, el cursor debe señalar el objeto y el personaje debe estar cerca. La distancia y la línea de visión se comprueban desde el personaje, independientemente de dónde esté la cámara.

## Estado y límites

- Geometría provisional, sin animaciones ni arte definitivo. El cuerpo es una cápsula.
- Casa sin techo para evaluar las tres vistas. Iluminación provisional, sin ciclo de día y noche.
- No hay aún zombis, combate, daño, ventana rompible, construcción, contenedores o saqueos multijugador.
- La mochila recibe objetos del mundo; todavía no permite consumir, soltar ni transferir a cofres.
- Botín fijo y rareza demostrativa; sin generación procedural ni equilibrio final.
- Salir de Play reinicia la expedición. No hay guardado persistente.
- Esc suspende controles del personaje; no es un sistema de pausa de una simulación multijugador.
- Sin controles táctiles, build móvil ni medición en dispositivos móviles.
- La escena está preparada para pruebas en el editor; todavía no se añade al perfil de compilación.

## Validación

Unity importó y compiló los ensamblados de ejecución, editor y pruebas, y generó la escena propia. Se añadieron pruebas automatizadas para capacidad y conservación de inventario, recogidas duplicadas, puerta con llave, distancia y obstáculos. Hay además una prueba en Play que ejercita movimiento, cámara, linterna, mochila y regreso con suministros mediante entrada simulada y preparación directa del botín.

La prueba de regreso no sustituye una expedición manual de principio a fin, ya que recoge suministros directamente para aislar las reglas del objetivo.

Resultado de esta revisión: los tres ensamblados (ejecución, editor y nueve pruebas) compilan con el compilador Roslyn y las referencias del Unity instalado. La ejecución de las pruebas y la revisión visual en Play quedan pendientes; no se consideran aprobadas por compilar.

La instancia abierta del proyecto impide ejecutar una segunda instancia sobre la misma carpeta. Se intentó validar una copia bajo `.validation/UnityProject`, pero su importación inicial no completó durante la revisión y se detuvo únicamente esa instancia auxiliar. Esa copia no es una segunda fuente de desarrollo y está excluida de Git. La automatización de ventana tampoco pudo recuperar la ventana original para entrar en Play.

Para ejecutar las pruebas desde el editor abierto, guardar las escenas y usar `Tools > Final Day > Validar prototipo`. El menú usa Unity Test Framework y registra el resultado en `Logs/FinalDay-EditMode.xml` y `Logs/FinalDay-ValidationSummary.txt`. También se pueden ejecutar desde la ventana Test Runner. No se deja ninguna ejecución automática pendiente para el siguiente inicio.
