# Final Day

Proyecto universitario de supervivencia con zombis y aspiración de publicación comercial. Nombre de trabajo tomado de la carpeta; pendiente de confirmar.

La experiencia central: explorar lugares creíbles, encontrar suministros con utilidad real y decidir cuánto arriesgar antes de volver al refugio.

**Candidata de cierre Windows 1.0.0-rc.1:** estados explícitos, trigger de extracción, protección del botín ante fallos de guardado, música/SFX con volumen y 23 pruebas aprobadas. Consulta el [manual actual](Docs/MANUAL-WINDOWS.md), las [notas de versión](Docs/RELEASE-1.0.0-rc.1.md) y la [evidencia QA](Docs/QA/README.md). La beta externa y otro equipo siguen pendientes para Master. No incluye Android.

**Para jugar en Windows:** descarga el ZIP de [Releases](https://github.com/AngelHS12-svg/final-day/releases). **Para editar en otra computadora:** consulta la [guía de descarga, copia y clonación](Docs/DESCARGAR-Y-CLONAR.md).

## Estado comprobado

Actualización del 5 de noviembre de 2026: conexión Blender Lab MCP restaurada en Blender 5.2.2 LTS. Se creó un paquete original de nueve modelos con fuentes editables y exportaciones FBX para Unity. La ampliación incorpora almacén del refugio, fabricación de botiquines y guardado al completar expediciones. Ver [el avance de esta iteración](Docs/AVANCE-2026-11-05.md). Las notas del 17 y 18 de octubre que siguen describen el estado inicial.

Revisión inicial: 17 de octubre de 2026. Avance del prototipo: 18 de octubre de 2026.

- Unity `6000.0.37f1`, plantilla 3D con Universal Render Pipeline `17.0.3`.
- Input System `1.12.0`, AI Navigation `2.0.5` y Test Framework `1.4.5` declarados en el manifiesto.
- Escena inicial: `Assets/Scenes/SampleScene.unity`.
- Primera base de exploración implementada en `Assets/FinalDay`: movimiento, cámaras, linterna, objetos, mochila y puerta con llave.
- En la revisión inicial no había MCP; Blender Lab MCP quedó conectado el 5 de noviembre. Unity se valida mediante el editor y su modo batch.

La escena `Assets/FinalDay/Scenes/ExplorationPrototype.unity` es el prototipo de exploración con geometría provisional. Sus verificaciones y limitaciones se registran en [la guía del prototipo](Docs/PROTOTIPO.md).

## Documentación

- [Plan de cierre Release/Master 1.0.0](Docs/PLAN-RELEASE-MASTER.md): diagnóstico frente a la rúbrica, alcance final, QA, portafolio PDF y criterios de entrega.
- [Misión y controles de la demo](Docs/ENTREGA-HOY.md): contenido jugable con zombis, combate y modelos propios.
- [Visión y diseño inicial](Docs/DISENO.md): requisitos del creador, propuestas y preguntas abiertas.
- [Primer prototipo y ruta de trabajo](Docs/PLAN.md): alcance, tareas y criterios de aceptación.
- [Herramientas y conexiones](Docs/HERRAMIENTAS.md): versiones, fuentes oficiales y comprobaciones de integración.
- [Probar el prototipo](Docs/PROTOTIPO.md): controles, objetivo y limitaciones actuales.

## Primer objetivo

Una expedición corta a una casa: entrar, iluminar, buscar suministros, enfrentarse a una amenaza y regresar al refugio con lo recuperado. Construirla con geometría simple antes de producir arte definitivo.

Decisiones del creador: primera persona como perspectiva principal, tercera persona y vista táctica superior como opciones; PC primero y móvil como plataforma posterior. Se prepara una entrega de avances para hoy; la fecha de entrega final queda pendiente.

## Demo de supervivencia

Abrir `Assets/FinalDay/Scenes/SurvivalDemo.unity` y pulsar Play. La partida incluye una casa, garaje, campamento y refugio; siete infectados (uno mutante), pistola y machete, salud, botiquines, suministros contextuales, victoria, derrota y reinicio. Los nueve modelos hechos en Blender y las fuentes editables están incluidos; no se requieren descargas de la tienda.

El menú `Tools > Final Day > Crear ejecutable para entrega (Windows)` prepara una distribución para PC. La primera escena de compilación es la demo; las escenas anteriores se conservan.

La entrega v02 del 9 de noviembre está en `Entrega/v02`, con la demo para Windows y el proyecto editable con sus fuentes de Blender. Se aprobaron las 20 pruebas de Unity; la compilación finalizó con cero errores y cero advertencias.
