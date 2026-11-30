# Final Day — Plan de cierre Release/Master 1.0.0

Plan original del 29 de noviembre de 2026; revisión de avance del 30 de noviembre. Las tareas pendientes todavía no constituyen funcionalidad entregada.

Decisión final de aceptación: Release/Master 1.0.0 solo Windows con QA local, instalación limpia y prueba prolongada en la computadora disponible. El estudiante no dispone de otra PC y pidió realizar aquí la validación. Beta humana y otro hardware se declaran no ejecutados, sin inventar evidencia. Android fue excluido expresamente; el propietario se encarga de hacer público el repositorio.

Avance del cierre: candidata Windows 1.0.0-rc.2, con 23 pruebas de regresión y 26 comprobaciones del recorrido completo dentro del Player, además de compilación sin errores ni advertencias. El guardado real y su copia permanecieron intactos. Portafolio y paquetes se preparan en `Entrega/v1.0.0-rc.2`; rc.1 se conserva como antecedente. La beta externa y otro equipo continúan pendientes para fundamentar Master; ver `Docs/QA/README.md`.

Entrega académica indicada: jueves 3 de diciembre de 2026, sin hora especificada. Objetivo del estudiante: terminar hoy, domingo 29 de noviembre. Última decisión de alcance: **solo Windows**. El estudiante había confirmado que el docente pide Windows y Android; Android queda pendiente frente a esa exigencia, aunque se excluya del trabajo de hoy.

## 1. Resultado que vamos a entregar

Una versión completa y acotada de supervivencia para un jugador: salir del refugio, explorar una casa, taller y campamento, conseguir suministros, enfrentarse a infectados, regresar y conservar lo recuperado para preparar otra expedición. La identidad será la exploración con iluminación, accesos alternativos y decisiones de riesgo, con arte low poly propio.

La plataforma de esta entrega será Windows de 64 bits por la última indicación del estudiante. Se distinguirá el cierre del juego para Windows del cumplimiento de toda la rúbrica: no se dará por satisfecho el requisito de Android con un ejecutable de PC ni con instrucciones para compilarlo en el futuro.

La entrega tendrá tres piezas principales: repositorio accesible al evaluador, ZIP ejecutable y un PDF único. Se conservará la versión v0.2.0 como antecedente; la nueva candidata pasará de 1.0.0-rc.1 a 1.0.0 únicamente después de superar QA.

## 2. Diagnóstico contra la rúbrica

Revisión realizada sobre los scripts y documentos locales. La última validación registrada es del 9 de noviembre, hora de México: 20 pruebas aprobadas, sin fallos ni omisiones. El informe de compilación registra cero errores y cero advertencias. Estos resultados son de v02; habrá que repetirlos sobre la candidata final.

| Requisito | Base comprobada | Trabajo para cerrar y evidencia exigida |
| --- | --- | --- |
| Repositorio y `.gitignore` | Git inicializado, remoto GitHub y exclusiones para Unity, builds y credenciales | Actualizar README, instrucciones y versión. Verificar acceso del profesor y clonación limpia. |
| POO y componentes | `WorldInteractable` abstracta y sus implementaciones; `Vitality`, `Backpack`, combate, cámara, IA y persistencia separados | Revisar responsabilidades y encapsulamiento; elaborar UML coherente con el código final. |
| Patrones y eventos | `Vitality.Died` implementa notificación por eventos; la sesión se consulta mediante `SurvivalSession.Instance` | Explicar el uso de Observer mediante el evento y las limitaciones del acceso global. No atribuir patrones que no estén implementados. |
| Movimiento, física y colisiones | `CharacterController`, gravedad, raycasts, colisionadores y navegación de enemigos | Validar suelos, paredes, puertas, ventanas y ataques en las tres cámaras. |
| Disparadores lógicos | Buscar, recoger, romper, curar y extraer producen cambios de juego | Incorporar una zona de extracción con trigger y una condición explícita de misión; probar entrada, salida y acreditación única. Actualmente la extracción usa distancia. |
| Estados y UI | Inicio, pausa, mochila, victoria, derrota y reinicio | Ordenar transiciones, añadir salida del juego y revisar foco, cursor, pausa y resoluciones. |
| HUD y resultados | Salud, munición, objetivos, tiempo y abatidos | Presentar abatidos como puntuación y tiempo como resultado; conservar salud como sistema de supervivencia. No hace falta añadir vidas artificiales. |
| Transacciones | Mochila de ocho espacios, botín, fabricación, retirada y almacén persistente | Comprobar conservación, capacidad, saldo insuficiente, doble interacción y errores de escritura. |
| Arte y ambientación | Nueve modelos propios de Blender integrados y escenarios low poly | Unificar iluminación, materiales, carteles y legibilidad; corregir defectos visibles y capturar la versión final. |
| Audio | SFX originales sintetizados por código en `DemoAudio` | Añadir música ambiental y gestión de música/SFX con control de volumen; probar pausa, reinicio y ausencia de duplicación. |
| Compilado final | Ejecutable Windows y ZIP v02 existentes | Compilar Release, probar fuera del editor y comprimir toda la distribución, no solo el `.exe`. |
| Multiplataforma | Solo está instalado el módulo de compilación Windows; el usuario eligió entregar únicamente Windows | Pendiente frente a la exigencia docente de Windows y Android. Se documentará esta limitación; no se anunciará un APK inexistente. |
| GDD y planeación | Visión, plan histórico y notas de avances | Consolidar ficha, narrativa, arte, guiones, storyboard, viabilidad y cronograma real frente al planeado. |
| Documentación técnica | Fuentes, guías de clonación, build y notas de implementación | Preparar diagramas UML/estados y manual de instalación con requisitos verificados. |
| QA y beta | Pruebas automatizadas y defectos técnicos documentados | Ejecutar regresión final, pruebas manuales, beta con personas y medición en equipos reales. |
| Manual visual | Guía de controles e informe de avance con capturas antiguas | Actualizar textos e imágenes a la Master, incluyendo progreso del refugio y audio. |
| Legalidad y distribución | Modelos propios con archivos fuente; falta inventario completo de licencias | Revisar paquetes, fuentes, iconos, audio y cualquier recurso de terceros; preparar análisis de registro y tienda. |
| Empaque | Nombre de trabajo y material de avance | Diseñar portada, icono y ficha de tienda simulada con capturas reales y prestaciones verificadas. |

El informe Word anterior es evidencia de avance, no el portafolio final: describe una iteración previa y no cubre por sí solo todos estos apartados.

## 3. Alcance de la primera versión completa

### Contenido comprometido

- Una zona de expedición terminable, con casa, taller, campamento y refugio; primera persona principal y cámaras tercera persona/táctica funcionales.
- Objetivo actual: reunir cuatro piezas, dos vendas y una radio y volver al refugio. Primera expedición orientativa de 5–10 minutos, ajustada después de la beta.
- Llave y puerta, ventana rompible con ruido, linterna y búsqueda contextual de contenedores. Botín legible y categorías de rareza comprensibles.
- Infectados comunes y mutante; pistola, machete, recarga, daño, curación y muerte.
- Mochila, extracción, almacenamiento entre partidas, fabricación y retirada de botiquines. La muerte pierde la carga de la expedición y conserva el almacén.
- Inicio, pausa, controles, opciones básicas de audio, victoria, derrota, reinicio, salida, HUD y resultados.
- Modelos propios coherentes, SFX, música ambiental, icono, distribución Windows y documentación final.

Las partidas guardan el resultado de las extracciones; no se anunciará continuación a mitad de una expedición. Se revisará el botiquín inicial para que el apoyo al principiante y la fabricación tengan utilidad sin permitir acumulación gratuita injustificada.

### Ampliaciones posteriores

Multijugador, saqueo de bases con ambos jugadores conectados, servidores, mundo abierto, destrucción general de paredes, monetización y catálogo amplio de equipo seguirán en la hoja de ruta. Android queda fuera de esta entrega por decisión expresa del estudiante, conservando identificado el requisito académico pendiente. La protección del jugador desconectado conserva su lugar en el diseño futuro.

## 4. Hitos de trabajo y condiciones de aceptación

### Hito A — Diseño final y contrato de entrega

1. Registrar la fecha de entrega y la decisión Windows; completar hora límite y datos institucionales cuando estén disponibles.
2. Cerrar el GDD de esta versión: reglas, misión, inventario, dificultad, salud, resultados y alcance.
3. Crear una matriz de trazabilidad con identificadores de requisitos, scripts, casos de prueba y páginas del PDF.
4. Abrir un registro de defectos con gravedad, reproducción, corrección y verificación.

**Salida:** alcance aprobado y cada renglón de la rúbrica tiene una tarea y una evidencia previstas. Las decisiones aún no confirmadas quedan identificadas.

### Hito B — Cierre funcional y POO

1. Revisar `SurvivalSession` y formalizar las transiciones entre inicio, jugando, inventario, pausa, victoria y derrota. Se puede usar un estado enumerado y transiciones centralizadas, sin añadir una jerarquía de clases innecesaria.
2. Separar responsabilidades donde se mezclen reglas, presentación y construcción del nivel. Conservar componentes útiles; no rehacer sistemas estables para inflar la arquitectura.
3. Encapsular cambios de salud, abatidos y saldos detrás de operaciones válidas; mantener la herencia de interacciones y el evento de muerte reutilizable.
4. Implementar el trigger de extracción y comprobar que solo funciona con el jugador, la misión cumplida y una acreditación por salida.
5. Añadir salir y completar la navegación de menús; revisar entrada de teclado/ratón, cursor y bloqueo durante pausa y pantallas finales.
6. Recorrer el nivel para corregir colisiones, navegación, alcance de interacción, señalización y equilibrio de recursos.

**Salida:** desde una partida nueva se puede ganar, morir, reiniciar, extraer y comenzar otra expedición; las transacciones conservan sus cantidades y el guardado falla de forma controlada.

### Hito C — Presentación y candidata Release

1. Crear o incorporar música ambiental con procedencia documentada y gestionar música/SFX mediante un componente de audio reutilizable.
2. Incorporar volumen o silencio, y comprobar que cambiar de estado o reiniciar no superpone pistas.
3. Unificar arte, iluminación e interfaz. Verificar textos en 1280×720 y 1920×1080; probar una relación de aspecto distinta.
4. Diseñar icono, portada y composición promocional. La inspiración visual no implicará copiar modelos, marcas o imágenes de Last Day on Earth.
5. Configurar nombre, icono, versión y build de distribución sin Development Build. Mantener Unity 6000.0.37f1 durante el cierre salvo necesidad demostrada.
6. Mantener el trabajo de cierre centrado en Windows. No instalar módulos ni producir versiones Android/WebGL durante este alcance.

**Salida:** candidata `1.0.0-rc.1` con todos los requisitos funcionales y visuales comprometidos. A partir de aquí solo se corrigen defectos y se completa evidencia.

### Hito D — QA, beta y congelación Master

1. Repetir las pruebas automatizadas existentes y añadir únicamente las necesarias para las reglas nuevas o modificadas: trigger, transiciones, audio y persistencia según corresponda.
2. Ejecutar la matriz manual en el ejecutable, con recorridos de victoria, derrota y segunda expedición; revisar los registros del Player.
3. Hacer beta con 3–5 personas ajenas al desarrollo, registrar equipo y versión, observar sin guiarlas y recoger respuestas anónimas. Son participantes previstos, todavía no evaluados.
4. Medir rendimiento fuera del editor. En una build de diagnóstico usar Profiler para investigar; confirmar después el comportamiento de la build Release.
5. Corregir bloqueos, pérdidas de datos y errores del recorrido principal; volver a probar cada corrección y sus sistemas afectados.
6. Probar una copia extraída del ZIP en otra carpeta y, de ser posible, en la computadora universitaria sin Unity instalado.

**Salida:** cero defectos críticos o graves abiertos; pruebas de reglas aprobadas, recorrido completo verificable y resultados de rendimiento registrados con hardware y resolución. Los defectos menores aceptados se declaran.

### Hito E — PDF, empaquetado y entrega

1. Capturar la versión congelada: menú, HUD, tres cámaras, búsqueda, inventario, puerta/ventana, combate, mutante, fabricación, pausa, victoria y derrota.
2. Generar UML, diagrama de estados y storyboard a partir del comportamiento final; tomar capturas del editor y de los modelos de Blender.
3. Completar el PDF con resultados reales, índice, figuras numeradas, referencias y anexos. Revisar todas las páginas renderizadas, enlaces, legibilidad y correspondencia entre imágenes y versión.
4. Actualizar README, instalación, controles, notas de versión, créditos y avisos de licencias.
5. Actualizar el empaquetador: usar explícitamente los resultados finales de QA, evitando sus rutas predeterminadas a informes antiguos. Copiar las evidencias necesarias a la entrega, ya que `Logs/` está excluido de Git.
6. Crear etiqueta `v1.0.0` sobre el commit probado, generar los ZIP finales y hashes SHA-256, y publicar la Release en el repositorio autorizado.
7. Verificar descarga y acceso del evaluador. El repositorio actual es privado según la guía existente: el enlace por sí solo no garantiza acceso. Mantener esa privacidad hasta decidir el acceso apropiado.

**Salida:** otra persona puede obtener el proyecto o ejecutar el juego siguiendo únicamente las instrucciones entregadas. El PDF y los ZIP identifican la misma versión y commit.

## 5. Estructura del PDF único

La portada y la introducción precederán a las cuatro secciones; conclusión, referencias y anexos irán al final. Se redactará con tono técnico de proyecto universitario, explicando decisiones concretas de Final Day. La extensión dependerá de la evidencia, no de un número artificial de páginas.

| Bloque | Contenido y evidencia |
| --- | --- |
| Portada institucional e índice | Institución, carrera, asignatura, docente, integrantes, grupo, fecha, nombre y versión. Índice con páginas correctas. |
| Introducción | Problema de diseño, objetivo académico, alcance de esta versión y metodología de trabajo. |
| I. GDD y planeación | Ficha técnica, público y clasificación sugerida con justificación; historia breve, personaje y enemigos; mapa, armas, vestimenta, objetos y paleta; core loop y reglas; guion literario y técnico; storyboard; herramientas/hardware usados; cronograma real frente al planeado; viabilidad técnica, económica y de alcance. |
| II. Documentación técnica | Arquitectura y UML con visibilidad, herencia, asociaciones y evento de muerte; flujo de colisiones/raycast/trigger; estados y UI; transacciones y guardado; instalación del ejecutable, clonación, configuración y compilación en Unity; requisitos mínimos sustentados por pruebas. |
| III. QA | Estrategia y ambiente de prueba; matriz funcional/jugabilidad/rendimiento; beta y sus instrumentos; defectos con antes/corrección/después; resultados automatizados, mediciones, limitaciones y decisión de liberación. |
| IV. Distribución, legalidad y usuario | Manual visual de controles, objetivos, HUD, salud, rarezas, inventario, fabricación, victoria/derrota y guardado; créditos y licencias; análisis de registro de obra y publicación; portada, icono y ficha de tienda simulada. |
| Conclusión | Resultados logrados, relación con POO y despliegue, límites conocidos y siguiente etapa del proyecto. |
| Referencias y anexos | Fuentes oficiales con fecha de consulta, trazabilidad requisito→prueba→evidencia, instrumentos de beta y datos complementarios. |

### Storyboard mínimo previsto

Ocho viñetas: inicio y objetivo; salida del refugio; aproximación a la casa; búsqueda con linterna; elección llave/ventana y ruido; combate y curación; extracción y resultados; fabricación y preparación de la siguiente salida. Cada viñeta tendrá imagen, acción del jugador, respuesta del sistema, cámara/UI y audio.

El guion literario narrará la situación y el propósito de la radio. El guion técnico describirá condiciones de inicio, entradas, eventos, estados y fin de cada secuencia. No se requieren cinemáticas para demostrar estas mecánicas.

### Diagramas previstos

- UML principal: `SurvivorController`, `PrototypeInput`, `ViewRig`, `SurvivalSession`, `PlayerCombat`, `Vitality`, `Backpack`, `WorldInteractable` y sus implementaciones, `ZombieBrain`, `RefugeProgress`, `RefugeStore` y datos persistidos.
- Diagrama de estados de la sesión y sus transiciones permitidas.
- Flujo de recoger → mochila → extracción → almacén → fabricación → retirada; incluir la reversión cuando falla el guardado.

## 6. Instrumentos de prueba

Cada caso registrará ID, requisito, versión/commit, equipo, precondiciones, pasos, resultado esperado, resultado observado, estado, evidencia y defecto asociado. No se marcará aprobado un caso solamente porque exista código para él.

| Grupo | Casos mínimos previstos |
| --- | --- |
| Funcionalidad | Inicio/pausa/reinicio/salida; movimiento y colisiones; cámaras; llave y ventana; búsquedas dentro/fuera de alcance y detrás de paredes; disparo/recarga/machete; salud/curación/muerte; trigger con y sin misión; inventario lleno; extracción y fabricación; persistencia, recuperación y fallo de guardado; audio y menús. |
| Jugabilidad | Comprensión del objetivo y controles, localización de suministros, diferencia entre usar llave y romper ventana, legibilidad interior, comprensión de rareza y almacén, dificultad del mutante y duración de una expedición. |
| Rendimiento | Arranque, recorrido exterior/interior, combate con varios enemigos, cambio de cámara, reinicios repetidos, memoria y estabilidad. Medir en desarrollo y al menos otro equipo si está disponible. |

Instrumentos: lista de cotejo para el observador; escala Likert de 1–5 para claridad, controles, dificultad y legibilidad; preguntas abiertas sobre confusión y mejoras; tarea práctica de completar una extracción. Registrar éxito, tiempo y ayuda recibida. Las respuestas de beta no se sustituirán con respuestas inventadas.

Objetivo provisional de rendimiento: al menos 30 FPS de media durante un recorrido de cinco minutos a 1280×720 en el equipo mínimo que se consiga validar, sin bloqueos. Registrar también mínimos/percentiles de tiempo por cuadro, picos y memoria máxima; no ocultar caídas detrás del promedio. Los requisitos mínimos finales se publicarán después de medir, distinguiendo equipos probados de estimaciones.

Gravedades: crítica = cierre, corrupción o pérdida de datos; grave = impide completar el recorrido o altera transacciones; menor = defecto que no bloquea la misión. Los incidentes históricos, como orientación de modelos y movimiento en simulaciones de cuadros cortos, se documentarán solo con respaldo en fuentes o registros disponibles.

## 7. Licencias, registro y tienda

Preparar un inventario por recurso: ruta, nombre, procedencia, autor/contribuciones, licencia o condiciones, permiso de distribución comercial y atribución requerida. Incluir los modelos y scripts de generación propios, música/SFX, fuentes tipográficas, iconos y paquetes del motor. Conservar fuentes `.blend`, exportaciones y referencias de terceros; revisar los términos aplicables antes de afirmar derechos de explotación.

La sección de registro explicará la ruta aplicable en México mediante INDAUTOR, consultando requisitos vigentes para programas de cómputo y materiales artísticos. Será un análisis documental; no se afirmará que la obra ya fue registrada ni se tramitará un registro durante esta etapa sin solicitud expresa.

Propongo itch.io como tienda de referencia para la ficha simulada. Prepararemos descripción, plataformas, instrucciones, imágenes reales, créditos y advertencias de contenido; revisaremos sus normas y la declaración de IA aplicable al trabajo realizado. Esto no requiere publicar una página real para cumplir una simulación de ficha. La clasificación ESRB/PEGI será una propuesta académica argumentada, sin presentar una certificación oficial.

Referencias oficiales consultadas el 29 de noviembre de 2026:

- [Unity 6.0: compilación y publicación](https://docs.unity.com/en-us/engine/6000.0/manual/building-and-publishing). Contrastar los procedimientos con el editor 6000.0.37f1 instalado.
- [itch.io: creación de la primera página](https://itch.io/docs/creators/getting-started.amp).
- [itch.io: normas de calidad, representación del contenido y declaración de IA](https://itch.io/docs/creators/quality-guidelines).
- [ESRB: guía de categorías y descriptores](https://www.esrb.org/ratings-guide/).
- [INDAUTOR: inscripción de obra](https://www.gob.mx/tramites/ficha/inscripcion-de-obra-literaria-o-artistica/INDAUTOR3258). Revalidar los requisitos concretos al redactar el apartado final.

## 8. Cronograma y responsabilidades

La meta es ejecutar los bloques de cierre hoy, reutilizando mapa, modelos y sistemas actuales. Las siguientes cifras son una estimación inicial de esfuerzo total, no una promesa de que toda la rúbrica pueda completarse en las horas restantes del día: 20–34 horas de trabajo técnico, pruebas y documentación. El tiempo real dependerá de los defectos encontrados, las compilaciones y la disponibilidad de participantes. El jueves es el límite académico indicado, no una excusa para posponer trabajo que pueda quedar listo hoy.

| Hito | Estimación de trabajo | Dependencia |
| --- | --- | --- |
| A. Diseño y trazabilidad | 2–3 h | Windows decidido; completar los datos académicos sin inventarlos. |
| B. Cierre funcional | 5–8 h | A. |
| C. Audio, arte y candidata | 3–5 h | B; inventario de recursos puede comenzar antes. |
| D. QA y correcciones | 5–9 h | C; depende además de disponibilidad de participantes y segundo equipo. |
| E. PDF y distribución | 5–9 h | Estructura y borrador desde A; resultados y capturas después de D. |

Ruta crítica: alcance → cierre funcional → candidata → beta y correcciones → congelación → PDF y paquetes finales. El borrador documental y las licencias avanzarán junto al desarrollo, sin esperar al último día.

### Orden de ejecución para hoy

1. **Cerrar reglas y navegación:** revisar los recorridos completos, ordenar estados, salida del juego, extracción y transacciones; corregir lo que bloquee jugar.
2. **Completar presentación:** música ambiental y volumen, legibilidad de UI, icono y retoques del arte existente. Evitar ampliar el mapa o rehacer modelos.
3. **Generar candidata y probar:** regresión automatizada, compilación Windows, pruebas del ZIP y beta con participantes disponibles. Registrar resultados en el momento.
4. **Cerrar el portafolio:** completar GDD, UML, guiones, storyboard, manuales, QA, legalidad y empaque; capturas después de congelar la versión.
5. **Empaquetar y verificar:** PDF único, proyecto, juego, hashes, README y versión publicada en el repositorio autorizado.

Si una prueba crítica falla, su corrección precederá al empaque. Si hoy no se consigue una beta real o un segundo equipo, se registrará el pendiente y se utilizará el margen anterior al jueves; no se rellenarán resultados para aparentar una Master verificada.

Yo puedo preparar código, arte mediante las herramientas disponibles, pruebas automatizadas, diagramas, documentación y paquetes. Del estudiante se necesitan los datos de portada, hora de entrega, revisión del diseño y acceso a participantes/equipo universitario. Las observaciones de jugadores requieren sesiones reales.

Para el cronograma real se tomarán como antecedentes las notas del 17–18 de octubre, los modelos y progreso local de noviembre, la validación del 9 de noviembre y el repositorio inicial. Las fechas exactas se contrastarán con archivos y registros. El nuevo cronograma se identifica como plan de cierre del 29 de noviembre, sin hacerlo pasar por una planeación escrita antes del desarrollo.

## 9. Paquete final previsto

```text
Entrega/v1.0.0/
  FinalDay-1.0.0-Windows-x64.zip
  FinalDay-1.0.0-Proyecto-Unity.zip
  FinalDay-Portafolio-1.0.0.pdf
  LEEME-ENTREGA.txt
  SHA256SUMS.txt
  Evidencias-QA/
    Resultados-pruebas.xml
    Matriz-pruebas.csv
    Registro-defectos.csv
    Rendimiento.csv
    Informe-compilacion.txt
```

El PDF contendrá el portafolio completo; los archivos auxiliares permitirán verificarlo y no sustituirán sus secciones. Los nombres son propuestos para la entrega final y todavía no existen.

### Lista de liberación Master

- [x] Requisitos trazados, alcance Windows cerrado y limitación de Android declarada.
- [x] Victoria, derrota, reinicio y segunda expedición comprobados en el ejecutable rc.2.
- [x] Interacciones, transacciones y guardado verificados, incluidos casos de error.
- [ ] Música y SFX presentes, configurables y sin duplicaciones al reiniciar.
- [ ] Sin defectos críticos o graves abiertos; pruebas y mediciones finales identifican la versión.
- [ ] Build de distribución sin errores críticos, ejecutable fuera del editor y probada desde el ZIP.
- [x] Alcance de distribución Windows identificado; Android permanece como requisito académico pendiente.
- [ ] UML, estados, storyboard, capturas y manual corresponden al código congelado.
- [ ] Licencias, contribuciones, referencias y limitaciones revisadas.
- [ ] PDF único revisado visualmente, con portada institucional, índice y cuatro secciones completas.
- [ ] Repositorio accesible al evaluador y clonación/importación comprobadas.
- [ ] Etiqueta, commit, versión del juego, ZIP, PDF y hashes consistentes.

**Primer paso de ejecución:** cerrar el hito A y trabajar el hito B sobre la base existente, con prioridad en estados, extracción, transacciones y navegación. Audio y evidencia se completarán antes de congelar la candidata.
