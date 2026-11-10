# Diseño inicial de Final Day

Fecha inicial: 17 de octubre de 2026. Actualización: 18 de octubre de 2026. Documento vivo, versión 0.2.

## Intención del creador

Crear un juego de supervivencia con zombis para la universidad que pueda evolucionar hacia un producto comercial. La referencia Last Day on Earth sirve para comunicar parte de la experiencia.

Decisiones confirmadas por el creador: primera persona como cámara principal, con tercera persona y vista superior táctica opcionales; primera versión para PC y adaptación posterior a celular. La fecha de entrega se comunicará más adelante. El modelo de sesiones todavía no está decidido.

La cámara táctica requerirá evaluar qué información ofrece en combate y en saqueos competitivos. La primera prueba usa una casa sin techo para evaluar movimiento e interacción; no representa la solución final de visibilidad de interiores.

## Requisitos expresados

1. Saquear casas, lugares y campamentos con una sensación más cercana a explorar un espacio real. La iluminación y buscar con atención deben importar.
2. Recursos básicos accesibles de forma creíble. Reducir ciclos repetitivos de obtener madera y piedra para fabricar herramientas y repetir.
3. Poder saquear campamentos de otros jugadores únicamente cuando atacante y defensor estén conectados. Evitar la indefensión al empezar o estar desconectado.
4. Accesos mediante puertas, llaves, ventanas y paredes que puedan romperse. Saquear un campamento debe ser una oportunidad que se gana.
5. Inventario fácil de usar, objetos con rareza y realismo subordinado a la diversión.
6. Lugares con dificultad que justifique preparar buen equipo, mutantes y variantes de zombis con distinta rareza.

## Propuesta de identidad

La progresión nace de aprender a explorar y prepararse: conocer accesos, reconocer suministros, escoger herramientas y salir a tiempo.

Ejemplo de expedición propuesta: se necesita reparar una instalación del refugio. El jugador localiza una casa con garaje, entra a oscuras y encuentra una puerta cerrada. Puede buscar una llave o romper una ventana; romperla produce ruido. Decide si lleva piezas voluminosas o conserva espacio para medicinas y vuelve al refugio.

La misión y sus reglas son propuestas para probar la intención del creador; no son mecánicas aprobadas ni implementadas.

## Exploración y recursos — propuestas

- Cocina: alimentos, recipientes y utensilios; baño: vendas y productos de higiene; garaje: herramientas y repuestos.
- Madera recuperable de tablas, palés o muebles. Chatarra y piezas procedentes de objetos reconocibles.
- Interacciones breves: acercarse, identificar y recoger. Registrar un contenedor toma un tiempo corto, ajustable tras probarlo.
- Linterna y luces locales ayudan a leer el espacio. Los objetos importantes deben poder distinguirse sin exigir búsqueda de píxeles.
- Buscar puede exponerte a peligro, pero la oscuridad no debe volver ilegible la interfaz.
- No llenar el mapa de recursos infinitos antes de decidir cómo se renuevan las zonas.

## Inventario y rareza — propuestas

Primer prototipo: casillas simples, apilado y transferencia clara entre contenedor y mochila. Probar inicialmente sin peso ni cuadrícula tipo rompecabezas.

Separar tipo, rareza y estado del objeto. Una herramienta rara puede ofrecer una utilidad distinta sin convertir cada objeto común en basura. Mostrar rareza con texto o iconos además de color.

La distribución del botín debe depender del lugar y del riesgo. Evitar que toda recompensa dependa de matar zombis repetidamente. Las cantidades, probabilidades y categorías quedan para las pruebas.

## Amenazas — propuestas

Comenzar con un zombi común que pueda detectar, perseguir y atacar, y que respete obstáculos. Probar después un mutante con una diferencia observable de comportamiento, por ejemplo reaccionar mejor al ruido.

Las zonas difíciles deben comunicar su peligro antes de comprometer al jugador. El equipo puede dar opciones de acceso, protección y retirada; no depender únicamente de barras de vida más grandes.

## Saqueos de campamentos

### Regla confirmada por el creador

No iniciar un saqueo si cualquiera de los dos jugadores está desconectado.

### Reglas complementarias propuestas, pendientes de decidir

- Proteger a principiantes y evitar ataques repetidos contra el mismo refugio.
- Desbloquear expediciones de saqueo mediante progreso y recursos obtenidos jugando.
- Avisar al defensor y darle tiempo de preparación: estar conectado mientras explora lejos no garantiza poder defenderse.
- Limitar duración, destrucción y botín para que una derrota sea recuperable.
- Dar utilidad a puertas, cerraduras, herramientas y rutas alternativas.

### Desconexión durante el ataque: decisión necesaria

La condición inicial no resuelve la salida de un jugador durante el saqueo. Permitir seguir dañando la base introduciría saqueo con el defensor desconectado; cancelar sin consecuencias permitiría escapar desconectándose.

Propuesta para evaluar: al detectar una desconexión, suspender daño y transferencias de botín, conservar el estado y permitir reconexión durante un plazo acotado. Al expirar, resolver únicamente lo ya confirmado y cerrar la sesión. Evaluar abuso por desconexiones repetidas sin castigar cortes de red reales. Ninguna duración ni penalización está aprobada.

La detección tiene latencia: la regla técnica deberá expresarse como presencia de sesión válida en el servidor, con un intervalo explícito de detección. No prometer detección instantánea.

### Restricciones para la implementación futura

Un servidor debe decidir presencia, elegibilidad, daño y transferencias. El reloj o estado enviado por un cliente no debe decidir estas reglas. Cada transferencia necesita un identificador único para evitar duplicación al reconectar. Comprobar presencia al iniciar y durante el ataque, y volver a validarla antes de confirmar cambios.

La tecnología de red y alojamiento se seleccionará al llegar a una prueba con dos clientes. El prototipo local no demuestra que el multijugador funciona.

## Alcance por concretar

- Reglas y transición entre las tres cámaras, incluida la visibilidad justa en multijugador.
- Dispositivo mínimo de referencia para PC y, después, para celular.
- Fecha, rúbrica y requisitos de la entrega universitaria.
- Equipo de trabajo, experiencia y tiempo disponible por semana.
- Partidas privadas, encuentros por sesiones o mundo persistente.
- Preferencia visual y referencias propias.
- Qué se pierde al morir y cuánto tiempo debe durar una expedición.

## Objetivo comercial

La intención comercial es parte de la visión, no una previsión de ingresos. Antes de definir precio o compras internas, probar si las expediciones resultan divertidas, si los jugadores desean repetir y si el alcance se puede producir y mantener. Revisar condiciones de publicación y licencias de recursos al elegir tienda y plataforma.
