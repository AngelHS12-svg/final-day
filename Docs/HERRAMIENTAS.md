# Herramientas y conexiones

Revisión inicial: 17 de octubre de 2026. Actualización: 18 de octubre de 2026.

## Entorno observado

| Elemento | Evidencia local | Estado |
| --- | --- | --- |
| Proyecto Unity | `ProjectSettings/ProjectVersion.txt`: `6000.0.37f1` | Demo ejecutada en Play; doce pruebas aprobadas |
| URP | `Packages/manifest.json`: `17.0.3` | Dependencia declarada |
| Entrada y navegación | Input System `1.12.0`, AI Navigation `2.0.5` | Dependencias declaradas |
| Blender | Blender 5.2.2 LTS | Nueve modelos originales producidos y exportados a FBX |
| Control de versiones | La carpeta no es un repositorio Git | Preparación pendiente |
| Integración de editores | Blender Lab MCP en `127.0.0.1:9876`; Unity Editor en modo batch | Blender conectado durante la sesión de modelado; Unity verificado mediante su editor |

## Modelo de IA

La [documentación oficial de GPT-6 Astra](https://developers.openai.com/api/docs/models/gpt-6-astra) lo presenta para razonamiento complejo y programación, entre otras tareas. Es un candidato adecuado para discutir diseño y decisiones difíciles; eso no demuestra que sea el mejor en cada tarea concreta de este juego.

La elección del modelo no conecta aplicaciones. La conexión la aportan las herramientas o servidores MCP. El modelo tampoco sustituye las pruebas en Unity ni la evaluación del juego por personas. No se ha cambiado el modelo de este chat.

## Unity

Unity publica un [plugin oficial para Codex](https://unity.com/blog/unity-plugin-codex) que anuncia compatibilidad con Unity 6+. Sus [instrucciones oficiales](https://docs.unity.com/en-us/ai/unity-plugin/codex) son la referencia para preparar la integración. La compatibilidad concreta con este equipo y esta versión debe comprobarse al instalarlo.

La documentación publica estos comandos para el cliente Codex:

```text
codex plugin marketplace add Unity-Technologies/unity-agent-plugin
codex plugin add unity@unity-agent-plugin
```

Después indica iniciar una nueva sesión y comprobar `codex plugin list` y las habilidades `/unity:`. Son instrucciones de referencia; no se han ejecutado en este equipo. La presencia de habilidades por sí sola no demuestra control del editor.

La búsqueda del catálogo accesible en esta sesión no devolvió una integración pertinente que se pudiera sugerir directamente. Esto no significa que el plugin oficial no exista o no se pueda instalar por su vía oficial.

La primera comprobación tras conectarlo debe ser leer la versión y la escena del proyecto correcto. Después, crear un objeto temporal en una escena de prueba, deshacer el cambio y leer la consola. Confirmar acceso real antes de confiarle modificaciones de escenas.

## Blender

Blender Lab documenta un [servidor MCP para Blender](https://www.blender.org/lab/mcp-server/), con un complemento del editor y un servidor externo. La conexión se comprobó el 5 de noviembre de 2026 y se usó para crear y exportar el paquete de arte. Las instrucciones para iniciar el puente y regenerar los modelos están en [el avance de noviembre](AVANCE-2026-11-05.md).

Primera prueba propuesta: leer la versión y la escena, crear un cubo en un archivo de prueba dentro del proyecto y exportarlo para revisar escala y orientación en Unity. Conservar el archivo `.blend` como fuente y comprobar una exportación explícita antes de automatizar el flujo de arte.

## Configuración de MCP en Codex

La [documentación oficial de MCP](https://learn.chatgpt.com/docs/extend/mcp?surface=cli) describe conexiones mediante STDIO o HTTP y configuración del cliente. Al escoger una integración, usar el comando o dirección publicado por su proveedor; todavía no se ha validado un comando de instalación específico para este equipo.

Una instalación no cuenta como conexión comprobada hasta que las herramientas estén disponibles y puedan consultar el proyecto o archivo correcto. Para este avance se restauró la copia local del complemento de Blender y se comprobó consultando la escena antes de crear modelos. Las herramientas del editor de Unity se mantienen en el proyecto.

## Flujo de trabajo propuesto

Unity ejecuta las mecánicas y Blender produce recursos 3D. El código y los documentos pueden prepararse en esta carpeta antes de conectar los editores. Las escenas, la iluminación y las exportaciones requieren verificación dentro del motor.

Preparar control de versiones al comienzo. Conservar `Assets`, `Packages`, `ProjectSettings`, los archivos `.meta` y fuentes propias; excluir cachés como `Library` y `Temp`. La configuración `.gitignore` añadida prepara esa exclusión, pero no inicializa un repositorio ni crea copias de seguridad.
