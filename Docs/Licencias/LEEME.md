# Recursos y condiciones de distribución

Inventario del proyecto Final Day 1.0.0-rc.1. El repositorio no concede una licencia de código abierto general: no se ha elegido MIT, GPL ni otra licencia para el juego. Los componentes de terceros conservan sus propios términos.

| Recurso | Procedencia y contribución | Condiciones y evidencia |
| --- | --- | --- |
| Diseño, reglas y dirección del proyecto | Proyecto de Ángel Huerta Sánchez, con asistencia de Codex durante programación, diseño y documentación | Conservar historial y contribuciones; revisar titularidad y acuerdos antes de una explotación comercial. |
| Nueve modelos low poly y paleta | Producidos para este proyecto con Blender y script propio asistido; no se descargaron modelos de una tienda | Fuentes en `SourceArt/FinalDay_ArtPack_v02.blend`, `BuildArtPack.py` y manifiesto. No se atribuye un paquete comercial externo. |
| Escenario y animación | Geometría y movimiento procedural de los scripts propios | `SurvivalDemoBootstrap`, `LowPolyFactory`, `ActorMotion`; sin animaciones compradas. |
| Música y efectos | Composición determinista y síntesis por código asistido para Final Day | `OriginalSoundtrack`, `DemoAudio`, `GameAudio`. No utiliza grabaciones o muestras descargadas. |
| Icono FD | Composición geométrica propia creada por código asistido | Fuente SVG y PNG en `Assets/FinalDay/Art/Branding`, generador en `Tools/Create-ReleaseArtwork.py`. |
| Unity y paquetes | Unity 6000.0.37f1; paquetes exactos en `Packages/manifest.json` y `packages-lock.json` | Aplican términos del editor y licencias individuales. Copias de avisos encontrados en el PackageCache se conservan en `Docs/Licencias`. No se redistribuye el editor dentro del juego. |
| Fuente del juego | `LegacyRuntime.ttf`, recurso incorporado de Unity | Uso a través de la API y distribución del Player de Unity; no se presenta como una tipografía creada para Final Day. |
| Arial del PDF | Instalación local de Windows | Se utiliza en el documento; no se entregan archivos TTF independientes dentro del juego. |
| Plantilla institucional | Fondo y datos proporcionados por el estudiante | Uso académico en el portafolio. Los emblemas institucionales no se usan como marca ni como respaldo comercial del videojuego. |
| Capturas | Render del proyecto actual para inspección de UI y modelos | Las poses y cantidades de inventario pueden ser preparadas; no sustituyen resultados de una beta. |

La inspiración declarada en juegos de supervivencia no concede permiso para reutilizar sus nombres, logotipos o recursos. No se incluyeron recursos de Last Day on Earth. El nombre Final Day es de trabajo y su disponibilidad comercial no se ha verificado.

Los avisos se copiaron sin cambiar sus términos. Algunos corresponden a herramientas del editor y no implican que todo su contenido se incluya en el ejecutable. Antes de publicar comercialmente se revisará el inventario de la distribución final y la declaración de IA requerida por la tienda elegida.
