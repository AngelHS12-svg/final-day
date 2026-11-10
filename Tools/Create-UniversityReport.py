from pathlib import Path
import xml.etree.ElementTree as ET
from docx import Document
from docx.shared import Inches, Pt, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.table import WD_TABLE_ALIGNMENT, WD_CELL_VERTICAL_ALIGNMENT
from docx.oxml import OxmlElement
from docx.oxml.ns import qn

ROOT = Path(__file__).resolve().parents[1]
IMAGES = ROOT / 'Docs/Reporte/Evidencias'
OUT = ROOT / 'Entrega/Avance de Videojuego Final Day.docx'
doc = Document()
s = doc.sections[0]
s.page_width, s.page_height = Inches(8.5), Inches(11)
s.top_margin, s.bottom_margin = Inches(.65), Inches(.65)
s.left_margin, s.right_margin = Inches(.8), Inches(.8)
s.header_distance, s.footer_distance = Inches(.25), Inches(.28)
for name in ['Normal','Title','Subtitle','Heading 1','Heading 2','Heading 3','Caption']:
    st=doc.styles[name]
    st.font.name='Calibri'
    st.font.color.rgb=RGBColor(0,0,0)
    st.paragraph_format.space_after=Pt(7)
doc.styles['Normal'].font.size=Pt(11)
doc.styles['Normal'].paragraph_format.line_spacing=1.08
doc.styles['Title'].font.size=Pt(30)
doc.styles['Title'].font.bold=True
for border in list(doc.styles['Title'].element.iter(qn('w:pBdr'))):
    border.getparent().remove(border)
doc.styles['Subtitle'].font.size=Pt(14)
for name,size in [('Heading 1',19),('Heading 2',15),('Heading 3',12)]:
    doc.styles[name].font.size=Pt(size)
    doc.styles[name].font.bold=True
    doc.styles[name].paragraph_format.space_before=Pt(10)
    doc.styles[name].paragraph_format.space_after=Pt(8)
doc.styles['Caption'].font.size=Pt(9)
doc.styles['Caption'].font.italic=True
doc.styles['Caption'].paragraph_format.space_after=Pt(9)
code_style=doc.styles.add_style('Codigo',1)
code_style.font.name='Consolas'
code_style.font.size=Pt(9)
code_style.paragraph_format.line_spacing=1
code_style.paragraph_format.space_after=Pt(2)
doc.core_properties.title='Avance de Videojuego Final Day'
doc.core_properties.subject='Reporte universitario y manual de usuario de la demo de supervivencia'
doc.core_properties.author='Proyecto Final Day'
doc.core_properties.keywords='Unity, supervivencia, zombis, manual, pruebas, avance universitario'

foot=s.footer.paragraphs[0]
foot.alignment=WD_ALIGN_PARAGRAPH.RIGHT
r=foot.add_run('Final Day   |   '); r.font.size=Pt(9)
field=OxmlElement('w:fldSimple'); field.set(qn('w:instr'),'PAGE'); foot._p.append(field)

def p(text,style=None):
    return doc.add_paragraph(text,style)

def h(text,level=1):
    return doc.add_heading(text,level)

def page(title,level=1):
    heading=h(title,level); heading.paragraph_format.page_break_before=True

fig=0
def picture(name,caption,width=6.6):
    global fig
    fig+=1
    para=doc.add_paragraph()
    para.alignment=WD_ALIGN_PARAGRAPH.CENTER
    para.paragraph_format.space_after=Pt(4)
    para.paragraph_format.keep_with_next=True
    run=para.add_run()
    shape=run.add_picture(str(IMAGES/name),width=Inches(width))
    shape._inline.docPr.set('descr',caption)
    cp=p(f'Figura {fig}. {caption}','Caption')
    cp.alignment=WD_ALIGN_PARAGRAPH.CENTER
    return cp

def picture_pair(first,second,caption):
    global fig
    fig+=1
    para=doc.add_paragraph()
    para.alignment=WD_ALIGN_PARAGRAPH.CENTER
    para.paragraph_format.keep_with_next=True
    for i,name in enumerate([first,second]):
        if i: para.add_run('   ')
        shape=para.add_run().add_picture(str(IMAGES/name),width=Inches(3.27))
        shape._inline.docPr.set('descr',caption)
    cp=p(f'Figura {fig}. {caption}','Caption'); cp.alignment=WD_ALIGN_PARAGRAPH.CENTER

def table(headers,rows,widths):
    t=doc.add_table(rows=1,cols=len(headers))
    t.alignment=WD_TABLE_ALIGNMENT.CENTER
    t.autofit=False
    for c,w in zip(t.columns,widths): c.width=Inches(w)
    for cell,txt,w in zip(t.rows[0].cells,headers,widths):
        cell.width=Inches(w); cell.text=txt
    repeat=OxmlElement('w:tblHeader'); t.rows[0]._tr.get_or_add_trPr().append(repeat)
    for row in rows:
        cells=t.add_row().cells
        for cell,txt,w in zip(cells,row,widths): cell.width=Inches(w); cell.text=str(txt)
    for ri,row in enumerate(t.rows):
        trPr=row._tr.get_or_add_trPr()
        cant=OxmlElement('w:cantSplit'); trPr.append(cant)
        for ci,cell in enumerate(row.cells):
            cell.vertical_alignment=WD_CELL_VERTICAL_ALIGNMENT.CENTER
            tcPr=cell._tc.get_or_add_tcPr()
            margins=OxmlElement('w:tcMar')
            for edge in ['top','left','bottom','right']:
                e=OxmlElement('w:'+edge); e.set(qn('w:w'),'90'); e.set(qn('w:type'),'dxa'); margins.append(e)
            tcPr.append(margins)
            borders=OxmlElement('w:tcBorders')
            for edge in ['top','left','bottom','right']:
                e=OxmlElement('w:'+edge); e.set(qn('w:val'),'single'); e.set(qn('w:sz'),'4'); e.set(qn('w:color'),'D9D9D9'); borders.append(e)
            tcPr.append(borders)
            shade=OxmlElement('w:shd'); shade.set(qn('w:fill'),'363D3B' if ri==0 else ('F2F4F3' if ri%2==0 else 'FFFFFF')); tcPr.append(shade)
            for para in cell.paragraphs:
                para.paragraph_format.space_after=Pt(2)
                para.paragraph_format.space_before=Pt(2)
                para.paragraph_format.line_spacing=1.02
                if ci==0 and len(headers)>2: para.alignment=WD_ALIGN_PARAGRAPH.CENTER
                for run in para.runs:
                    run.font.name='Calibri'; run.font.size=Pt(10)
                    run.font.color.rgb=RGBColor(255,255,255) if ri==0 else RGBColor(0,0,0)
                    run.bold=ri==0
    p('').paragraph_format.space_after=Pt(1)
    return t

def code(text):
    lines=text.strip('\n').splitlines()
    for i,line in enumerate(lines):
        para=p(line,'Codigo'); para.paragraph_format.keep_with_next=i<len(lines)-1

# 1 Cover
p('Avance de Videojuego','Title')
p('Final Day','Subtitle')
p('Demo de supervivencia con zombis para PC')
p('Reporte de desarrollo y manual de usuario\nProyecto universitario\n18 de octubre de 2026')
picture('02_primera_persona.png','Vista principal de la expedición en el Bosque de Santa Lucía.',6.8)
h('Presentación del avance',2)
p('Final Day ya cuenta con una expedición que se puede iniciar, completar o perder. El avance integra exploración, suministros, combate y tres perspectivas de cámara dentro de una escena local. Este documento explica sus reglas, la organización del programa, la configuración de pantalla y la evidencia de pruebas que respalda la entrega.')
p('Versión documentada: Unity 6000.0.37f1 y compilación de Windows de 64 bits. Doce pruebas aprobadas. Compilación final con cero errores y cero advertencias.')

# 2 Intro
page('Introducción')
p('La idea de Final Day surge del interés por un juego de supervivencia donde saquear una casa implique observar el espacio, buscar suministros y decidir si conviene llamar la atención de los enemigos. El objetivo de este avance fue convertir esa idea en una experiencia corta que pudiera demostrarse y evaluarse como proyecto universitario.')
p('La misión consiste en recuperar cuatro piezas, dos vendas y una radio de emergencia, y regresar al refugio con vida. La primera persona es la perspectiva principal; la tercera persona y la vista superior permiten comparar formas de explorar y combatir. La rareza diferencia objetos y enemigos, mientras que el botín se relaciona con el lugar: vendas en un armario médico y piezas en cajas de repuestos o herramientas.')
picture('01_menu.png','Menú inicial con la misión, el contexto y el botón para comenzar.',6.6)
p('El alcance actual es una demo de un jugador. Los saqueos online con atacante y defensor conectados, el guardado permanente y la versión móvil siguen pendientes. El estilo visual es low poly con modelos propios generados mediante código en Unity. Blender forma parte de las herramientas previstas para ampliar el arte; no se presenta como origen de los modelos de esta entrega. [P1, P2]')

# 3 Development events
page('Desarrollo del videojuego')
h('Eventos estados y acciones del jugador',2)
p('SurvivalSession coordina la partida mediante estados. IsRunning solo es verdadero si la expedición comenzó y no está pausada, no tiene la mochila abierta y no terminó. Esa condición habilita el movimiento, la interacción, el combate y la actividad de los enemigos. Así, abrir un menú tiene una consecuencia consistente sobre toda la escena. [P1]')
table(['Evento o entrada','Condición','Comportamiento observable'],[
('Comenzar o Enter','Menú inicial','Activa la expedición, el control y el cronómetro.'),
('WASD y Shift','Partida activa','Camina o corre respetando las colisiones.'),
('E sobre un objeto','Objeto cercano y accesible','Recoge botín o intenta abrir una puerta.'),
('Mantener E','Contenedor alcanzable','Registra durante 1.4 s; al completarse transfiere el contenido.'),
('Clic izquierdo','Arma lista y partida activa','Dispara o realiza un ataque de machete.'),
('R o H','Recarga o curación válidas','Transfiere munición o consume un botiquín.'),
('I o Esc','Expedición sin terminar','Abre la mochila o pausa la sesión local.'),
('Daño y salud cero','Ataque o caída fuera del mapa','Activa la derrota y bloquea las acciones.'),
('Volver al refugio','Botín completo y distancia menor a 2.6 m','Activa la victoria y permite repetir la expedición.')
],[1.5,1.8,3.6])
h('Secuencia general de la sesión',2)
p('Menú inicial → expedición activa → pausa o mochila → expedición activa → victoria o derrota → nueva expedición.')
p('Los cambios de cámara y la linterna son acciones del jugador; una muerte es un evento provocado por el sistema de salud. Conviene distinguirlos porque una entrada solo solicita una acción: las condiciones de la sesión y del componente deciden si puede ejecutarse. Reiniciar recarga la escena y restablece inventario, enemigos, tiempo y salud.')

# 4 Zombies
page('Comportamientos de los zombis',2)
p('Los siete infectados usan ZombieBrain y NavMeshAgent. Patrullan alrededor de su posición inicial, investigan ruidos y persiguen al jugador cuando tienen visión o una alerta reciente. Una pared puede impedir la detección visual. El sonido utiliza una distancia de alcance; todavía no calcula la atenuación acústica de cada pared. [P1]')
picture_pair('06_zombi_comun.png','07_mutante.png','Infectado común a la izquierda y El Portador a la derecha. La variante mutante tiene mayor tamaño y resistencia.')
table(['Parámetro','Común','Mutante'],[
('Cantidad en la escena','6','1'),('Salud','68','180'),('Velocidad del agente','1.5 m/s','2.1 m/s'),('Daño por golpe','12','23'),('Intervalo de ataque','1.25 s','1.5 s'),('Distancia de visión','Menor a 10 m','Menor a 13 m')
],[3.1,1.9,1.9])
p('Al morir, el infectado desactiva su agente y sus colisionadores, cae visualmente y suma una unidad al contador de abatidos. La protección de muerte única evita que el mismo enemigo incremente ese contador varias veces.')

# 5 Inventory transactions
page('Inventario rareza y transacciones',2)
p('La mochila tiene ocho casillas y admite pilas con un límite por objeto. Cada pila conserva identificador, nombre, cantidad, límite y rareza. La interfaz distingue COMÚN, POCO COMÚN y RARO; por ejemplo, las piezas son comunes, el botiquín y la llave son poco comunes y la radio es rara. No hay comercio ni dinero en esta versión. [P1]')
picture('05_inventario.png','Mochila con cuatro tipos de objetos y cuatro casillas libres. Inventario preparado para inspeccionar las rarezas.',6.6)
h('Conservación de los recursos',2)
p('Una transacción es un cambio controlado del estado del juego. Al recoger, Backpack.TryAdd comprueba primero si cabe la cantidad completa. Si no cabe, no agrega una parte ni elimina el objeto del escenario. SupplyContainer solo queda vacío después de una transferencia exitosa. Esto evita perder suministros por una mochila llena.')
p('La curación retira un botiquín y recupera hasta 55 puntos de salud, sin superar 100; con salud completa no lo consume. La recarga mueve balas de la reserva al cargador hasta un máximo de 12, y tarda 1.35 s. Abrir la puerta comprueba la llave y la conserva. Estas operaciones funcionan en memoria durante la expedición; no son transacciones de una base de datos.')

# 6 Collisions points lives
page('Colisiones puntaje y oportunidades',2)
p('El jugador se mueve con CharacterController, gravedad y colisionadores del escenario. Los disparos consultan la física mediante SphereCast; el daño depende del blanco alcanzado y, en la pistola, de la altura del impacto. Las interacciones combinan apuntado, distancia máxima de 2.7 m desde los ojos y una comprobación de obstáculos. Cambiar a cámara táctica no permite recoger a distancia. [P1]')
table(['Caso','Regla aplicada'],[
('Puertas','El panel gira sobre una bisagra. Si su nueva posición se superpone con el jugador, se restaura la posición anterior.'),
('Ventanas','Al romperse dejan de bloquear físicamente y desactivan su obstáculo de navegación. La rotura emite ruido.'),
('Puntaje','Se muestran infectados abatidos, tiempo transcurrido y progreso de suministros. No hay XP, clasificación ni puntuación ponderada.'),
('Vidas e intentos','Hay un intento por expedición con 100 de salud. Al llegar a cero se pierde; se puede reiniciar sin un límite global de intentos.')
],[1.25,5.65])
picture('10_derrota.png','Pantalla de derrota con salud cero y opción de volver a jugar. Estado provocado para revisar la interfaz.',5.7)
p('La victoria depende del regreso con el botín requerido, no de eliminar a todos los zombis. Reiniciar genera una partida nueva; no existe reaparición automática, punto de control ni recuperación persistente de la mochila anterior.')

# 7 Manual
page('Manual de usuario')
h('Instalación e inicio',2)
p('Extraer por completo FinalDay-Demo-Windows.zip en una carpeta de Windows. Abrir Final Day.exe manteniendo a su lado Final Day_Data, UnityPlayer.dll y los demás archivos del paquete. No ejecutar solamente el .exe fuera de su carpeta. En el menú, pulsar Comenzar expedición o Enter. Para jugar desde Unity, abrir Assets/FinalDay/Scenes/SurvivalDemo.unity y pulsar Play.')
table(['Control','Acción'],[
('W A S D','Mover al superviviente'),('Ratón','Mirar; en vista táctica, colocar el puntero para apuntar'),('Shift izquierdo','Correr'),('Clic izquierdo','Disparar o atacar con machete'),('Q','Alternar pistola y machete'),('R','Recargar la pistola'),('E','Recoger objetos, abrir puertas o romper una ventana'),('Mantener E','Registrar un contenedor hasta llenar la barra'),('H','Usar un botiquín disponible'),('F','Encender o apagar la linterna'),('1 / 2 / 3 o V','Primera persona / tercera persona / táctica; V alterna'),('I','Abrir o cerrar la mochila'),('Esc','Pausar o cerrar la mochila'),('Enter','Comenzar, reanudar o reiniciar según la pantalla'),('F12','Guardar una captura en Capturas junto al juego'),('Alt y F4','Cerrar la aplicación de Windows')
],[1.65,5.25])
h('Lectura de la interfaz',2)
p('La esquina superior izquierda muestra los materiales de la misión. A la derecha aparecen tiempo, abatidos, cámara, linterna y casillas ocupadas. Abajo se muestran salud, arma y munición. Al mirar un objeto cercano aparece la indicación de E; un contenedor requiere mantener la tecla y completar su barra. La mochila y la pausa detienen esta demo local.')

# 8 Manual route
page('Recorrido recomendado de la expedición',2)
p('1. Revisar el refugio y conservar el botiquín inicial. La misión no exige combatir a todos los infectados; mantener distancia ayuda a conservar munición y salud.')
p('2. Ir al porche de CASA 01. Buscar la llave sobre la mesa exterior y recogerla con E. Abrir la puerta; una ventana rompible ofrece otra entrada, con el riesgo de atraer enemigos por ruido.')
p('3. Dentro de la casa, usar F si hace falta más luz. Registrar el armario médico para obtener dos vendas, buscar la radio sobre una mesa y registrar la caja de repuestos. Las piezas también pueden conseguirse en el taller o el campamento.')
picture('08_interior_linterna.png','Interior de CASA 01 con la linterna encendida y el botiquín sobre la mesa.',6.45)
p('4. Revisar I para comprobar el botín. La meta es llevar al menos cuatro piezas, dos vendas y una radio. Si un objeto no cabe, permanece disponible; la demo todavía no incluye una interfaz para arrastrar o descartar pilas.')
p('5. Ante un ataque, usar H para curarse si hay daño y botiquines. R recarga la pistola y Q cambia al machete. Disparar o romper cristales puede atraer infectados cercanos.')
p('6. Regresar al círculo verde del refugio con los tres requisitos completos. Aparecerá la pantalla de victoria. Si la salud llega a cero, elegir Volver a jugar para intentar otra ruta. [P2]')

# 9 cameras
page('Cámaras y exploración del escenario',2)
p('Las tres vistas comparten inventario, salud y misión. La vista táctica mantiene el norte estable, permite apuntar con el cursor y oculta los techos para leer los interiores. Las otras vistas conservan los techos y ajustan la cámara ante obstáculos. [P1]')
picture('03_tercera_persona.png','Tercera persona con el cuerpo visible y la cámara detrás del superviviente.',5.65)
picture('04_vista_tactica.png','Vista táctica de la casa con el techo oculto. La interacción mantiene el alcance del personaje.',5.65)

page('Pantallas de pausa y victoria',2)
p('La pausa permite revisar los controles y reanudar. La victoria aparece al cumplir el objetivo y volver al refugio. Ambos estados detienen la simulación de esta demo local y liberan el cursor para usar los botones.')
picture('09_pausa.png','Menú de pausa con el resumen de controles y la opción de reanudar.',5.6)
picture('12_victoria.png','Pantalla de victoria comprobada con el botín preparado y el personaje colocado en el refugio para inspección.',5.6)

# 10 structure
page('Estructura del programa')
p('El proyecto se organiza por responsabilidades. La escena SurvivalDemo contiene el componente de arranque y referencias a materiales; SurvivalDemoBootstrap crea edificios, vegetación, jugador, enemigos, navegación e interfaz al entrar en Play. Por eso el escenario completo se observa durante la ejecución, aunque la escena guardada sea pequeña. [P1]')
picture('11_estructura_unity.png','Unity durante Play con la jerarquía de la demo y los parámetros de la cámara principal en el Inspector.',6.6)
code('''Assets/FinalDay/
  Art/SurvivalPalette/    Materiales del escenario y modelos
  Scenes/                SurvivalDemo y prototipo de exploración
  Scripts/               Lógica de la demo y generación de modelos
  Editor/                Construcción, validación y capturas
  Tests/Editor/          Pruebas NUnit y pruebas de integración
Packages/                Dependencias del proyecto
ProjectSettings/         Versión, entrada, gráficos y escenas
Docs/ y Tools/           Documentación y empaquetado
Builds/ y Entrega/        Ejecutable y archivos para entregar''')
p('ExplorationPrototype se conserva como etapa previa. SurvivalDemo es la escena de la entrega actual. Los scripts de Editor y Tests tienen ensamblados separados del código de ejecución; las herramientas de validación no forman parte de la lógica jugable del ejecutable.')

# 11 syntax
page('Reglas sintácticas y funcionalidad',2)
p('Los scripts usan C# y el espacio de nombres FinalDay. Las clases que participan como componentes derivan de MonoBehaviour. Las llaves delimitan bloques, el punto y coma termina instrucciones y los nombres distinguen mayúsculas de minúsculas. Los valores como 1.4f indican números float; bool expresa condiciones y un enum limita opciones como ViewMode. [R1, R2]')
table(['Componente','Responsabilidad'],[
('PrototypeInput y SurvivorController','Leer entradas y mover al jugador con colisiones.'),('ViewRig y RoofVisibility','Posicionar cámara, cambiar perspectiva, linterna y techo.'),('SurvivalSession y SurvivalHud','Controlar estados, objetivo, menús y datos en pantalla.'),('Backpack y WorldInteractable','Conservar objetos y definir contratos de interacción.'),('PlayerCombat y Vitality','Atacar, recargar, recibir daño, curar y emitir muerte.'),('ZombieBrain y ActorMotion','Percibir, navegar, atacar y mover las extremidades.'),('LowPolyFactory y SurvivalDemoBootstrap','Construir modelos, materiales y el escenario.')
],[2.55,4.35])
h('Ejemplo real de una regla del programa',3)
p('Estas propiedades de SurvivalSession muestran una condición de ejecución y el requisito de suministros. Las propiedades se consultan desde otros componentes sin duplicar la regla. [P1]')
code('''public bool Ended => Won || health.IsDead;
public bool IsRunning => Started && !Paused
    && !InventoryOpen && !Ended;
public bool HasSupplies => backpack.Count("scrap") >= 4
    && backpack.Count("bandage") >= 2
    && backpack.Count("radio") >= 1;''')
h('Orden de ejecución',3)
p('Awake prepara referencias; Start construye o inicializa el sistema; Update procesa reglas cada cuadro y LateUpdate coloca la cámara después del movimiento. PrototypeInput tiene orden −200 y SurvivalSession −100 para leer la entrada antes de aplicar las reglas. Vitality.Died conecta la muerte con el comportamiento del enemigo. El orden entre componentes debe establecerse cuando una dependencia lo necesita, en lugar de asumirlo. [R1, P1]')

# 12 deployment
page('Configuración para despliegue en pantalla')
h('De la escena al ejecutable',2)
p('1. Abrir el proyecto con Unity 6000.0.37f1 y esperar la importación de los paquetes. El manifiesto fija URP 17.0.3, Input System 1.12.0, AI Navigation 2.0.5, UGUI 2.0.0 y Test Framework 1.4.5. Estas versiones describen la entrega y facilitan reproducirla. [P1]')
p('2. Abrir SurvivalDemo y comprobar su componente de arranque y la paleta. La cámara usa proyección Perspective, campo de visión de 72 grados, plano cercano de 0.05 y lejano de 110. No se requiere un Canvas colocado manualmente: SurvivalHud lo crea al iniciar.')
p('3. La interfaz se dibuja como Screen Space Overlay. CanvasScaler utiliza Scale With Screen Size, referencia de 1600 × 900 y correspondencia entre ancho y alto de 0.5. Los anclajes mantienen misión, salud y munición en sus zonas. Se debe revisar legibilidad y recortes en cada resolución; una referencia no garantiza compatibilidad con todas las pantallas.')
p('4. Usar Tools > Final Day > Crear ejecutable para entrega (Windows). SurvivalDemoBuilder indica explícitamente la escena SurvivalDemo, el destino StandaloneWindows64 y la ruta Builds/FinalDayDemo/Final Day.exe. Unity 6 también permite gestionar plataformas y escenas con Build Profiles. [R3]')
code('''scenes = new[] { ScenePath },
locationPathName = "Builds/FinalDayDemo/Final Day.exe",
target = BuildTarget.StandaloneWindows64,
options = BuildOptions.None''')
p('5. Ejecutar el juego fuera del editor, revisar menú y partida y empaquetar la carpeta completa. Tools/Package-Delivery.ps1 genera el ZIP de Windows y el ZIP del proyecto. Excluye cachés, capturas personales y carpetas auxiliares DoNotShip de la distribución.')
table(['Comprobación','Resultado de la entrega'],[
('Plataforma','Windows de 64 bits'),('Escena compilada','Assets/FinalDay/Scenes/SurvivalDemo.unity'),('Resultado del build','Succeeded; 0 errors; 0 warnings'),('Tamaño de los datos del build','97 656 039 bytes, aproximadamente 97.7 MB'),('Prueba visual fuera de Unity','Menú, escenario y letreros comprobados'),('Estado de móvil y publicación','Sin build móvil ni publicación comercial todavía')
],[2.2,4.7])
p('El tamaño corresponde al reporte de Unity y no debe confundirse con el tamaño del ZIP. La compilación sin errores tampoco sustituye las pruebas de jugabilidad ni una medición de rendimiento. [P3]')

# 13 tests process
page('Proceso de pruebas del videojuego')
p('La comprobación del avance combina pruebas automatizadas de reglas, integración dentro de Play y revisión visual del ejecutable. Cada caso parte de una condición inicial, aplica una acción y compara el resultado con una regla esperada. El resultado se registra para que otra persona pueda repetirlo. [P4, R4]')
table(['Tipo','Instrumento','Aplicación en Final Day'],[
('Unitaria','NUnit y Assert','Capacidad y conservación de objetos; llave; salud y muerte única.'),('Integración','Unity Test Framework con EnterPlayMode e Input System','Movimiento, cámaras, disparo, recarga, curación, navegación y condición de victoria.'),('Funcional manual','Guía de misión y lista de cotejo','Arranque del .exe, menús, modelos, letreros y lectura de la interfaz.'),('Usabilidad propuesta','Tareas observadas, escala y pregunta abierta','Comprensión de la misión y facilidad para buscar, curarse y cambiar cámara.'),('Rendimiento pendiente','Unity Profiler y medición de cuadros','Todavía no se reportan FPS, memoria ni resultados en celular.')
],[1.3,2.2,3.4])
h('Procedimiento reproducible',2)
p('Preparar la escena y las entradas; ejecutar Tools > Final Day > Validar prototipo; consultar la consola y los archivos Logs/FinalDay-EditMode.xml y FinalDay-ValidationSummary.txt. Cuando aparece un fallo, corregir su causa y repetir el caso y las comprobaciones relacionadas. Para la entrega también existe Validar y crear entrega Windows, que compila después de una validación aprobada.')
p('Los casos de integración están en un ensamblado de pruebas EditMode, pero entran explícitamente en Play. Simulan entradas como clic, R y la tecla 3. Preparan parte del botín y sitúan al personaje para aislar la victoria; por ello no equivalen a recorrer manualmente toda la misión. Se separa la verificación de reglas de una sesión libre con jugadores.')
h('Aprendizaje de la validación',2)
p('La prueba de recarga espera el reloj del juego mediante un ciclo y yield return null. Esto evita interpretar como transcurrido un tiempo que el enumerador de pruebas no había esperado. También se comprueba que, tras recargar una bala disparada, el cargador vuelva a 12 y la reserva baje de 36 a 35. El caso evalúa conservación de munición, además de la animación o el mensaje.')

# 14 results
page('Resultados de las pruebas',2)
p('El archivo de resultados registra 12 casos aprobados, 0 fallidos y 0 omitidos. La tabla resume los nombres y el criterio de cada caso; no implica que se haya probado cada combinación posible de entrada, resolución o equipo. [P4]')
test_rows=[
('01','PickupTooLargeLeavesBackpackUnchanged','Una recogida que excede la capacidad no modifica la mochila.'),
('02','FailedPickupDoesNotPartiallyFillExistingStack','El rechazo no agrega parcialmente a una pila existente.'),
('03','StackOverflowUsesAnotherSlotWithoutLosingItems','El excedente usa otra casilla y conserva cantidades.'),
('04','FailedLootPickupStaysInWorld','Un objeto rechazado permanece en el escenario.'),
('05','PickupCannotBeCollectedTwice','Un objeto ya recogido no entrega una segunda copia.'),
('06','LockedDoorNeedsKeyAndKeepsKeyAfterOpening','La puerta requiere la llave y no la consume.'),
('07','WallBlocksInteractionEvenWhenTargetIsInRange','Una pared impide interactuar aunque la distancia sea corta.'),
('08','TacticalCameraDoesNotIncreaseInteractionRange','La altura de la cámara no amplía el alcance del personaje.'),
('09','ExpeditionStartsMovesSwitchesViewsAndCompletes','El prototipo inicial acepta movimiento, vistas y objetivo.'),
('10','RemovingItemsIsAtomicAndFreesSlots','Retirar requiere cantidad suficiente y libera pilas vacías.'),
('11','DeadActorsCannotHealOrDieTwice','La muerte ocurre una vez y no se revierte con curación.'),
('12','DemoHasNavigationCombatHealingLootAndVictory','La demo integra agentes, disparo, recarga, curación y victoria.')]
table(['Caso','Identificador en el código','Criterio comprobado'],test_rows,[.45,3.1,3.35])
p('Todos los casos anteriores tienen resultado Passed en el XML. Se verificó también que los archivos ZIP incluyeran la escena, las dependencias y el runtime de la compilación más reciente. La construcción de Windows finalizó sin errores ni advertencias. [P3, P4]')
h('Lectura de la evidencia visual',3)
p('Las imágenes de interfaz y modelos se capturaron en la escena real durante Play. Para documentar cada pantalla se congelaron tiempo e IA, se colocó la cámara y se prepararon objetos en la mochila. Estas capturas sirven para inspección; no sustituyen pruebas de combate, rendimiento ni una partida completa. La figura del editor muestra la jerarquía creada en ejecución.')

# 15 Reactivos
page('Instrumentos y tipos de reactivos',2)
p('Se propone complementar las pruebas de código con una evaluación de comprensión y uso. Los siguientes reactivos están listos para aplicarse en una sesión supervisada. No se reportan respuestas de participantes ni porcentajes de satisfacción, porque esta evaluación con usuarios aún no se ha realizado.')
h('Reactivos de comprensión',3)
p('1. Opción múltiple. ¿Qué condición completa la misión?\nA) Eliminar siete infectados.\nB) Volver al refugio con cuatro piezas, dos vendas y la radio.\nC) Vaciar todas las cajas.\nClave: B. Evalúa si el objetivo se entiende sin confundirlo con el contador de abatidos.')
p('2. Verdadero o falso. Si la mochila está llena, el objeto que no cabe desaparece del escenario.\nClave: falso. La transferencia debe rechazarse sin pérdida. Evalúa la regla del inventario.')
p('3. Respuesta breve. Explicar una diferencia entre Update y LateUpdate usando un componente del proyecto.\nCriterio: relacionar Update con entrada o reglas y LateUpdate con el ajuste posterior de la cámara. No basta con memorizar el nombre del método.')
h('Reactivos de ejecución y lista de cotejo',3)
table(['Tarea observable','Criterio de logro','Registro'],[
('Recoger la llave y abrir CASA 01','Reconoce E, obtiene la llave y abre sin atravesar la pared.','Logrado / con ayuda / no logrado'),('Registrar un contenedor','Mantiene E hasta terminar y reconoce el cambio de cantidad.','Tiempo, ayudas y errores'),('Curarse tras recibir daño','Usa H, consume un botiquín y comprueba la salud.','Salud antes y después'),('Volver con los suministros','Identifica la meta y llega al círculo verde con el botín.','Victoria / derrota / abandono')
],[1.7,3.4,1.8])
h('Escala de percepción y pregunta abierta',3)
p('Usar una escala de 1 a 5: 1 = totalmente en desacuerdo y 5 = totalmente de acuerdo. Valorar por separado: «Entendí qué debía recuperar», «Pude reconocer los objetos interactivos» y «Los controles de cámara me resultaron claros». Registrar además la cámara utilizada y la experiencia previa de la persona.')
p('Pregunta abierta: «¿En qué momento no supiste qué hacer y qué señal te habría ayudado?». Contrastar la respuesta con la observación, sin convertir la opinión en una medida de funcionamiento. Para tareas prácticas, anotar el tiempo sin fijar todavía un umbral de aprobación que no haya sido validado.')

# 16 Conclusion references
page('Conclusión')
p('El avance cumplió el objetivo de tener una demo básica y jugable: existe una misión con inicio y final, exploración con botín contextual, combate contra enemigos comunes y un mutante, inventario, curación y tres cámaras. El escenario y los modelos permiten demostrar esas funciones sin depender de compras de assets. Las doce pruebas aprobadas y el ejecutable de Windows respaldan las reglas comprobadas en esta etapa.')
p('El aprendizaje principal fue que una mecánica debe conservar su regla al conectarse con las demás. Recoger no debe perder objetos; cambiar de cámara no debe aumentar el alcance; morir no debe sumar abatidos repetidos; y pausar debe detener también el combate. La separación entre entrada, sesión, inventario y presentación permite revisar cada problema sin concentrar todo el juego en un solo script.')
p('La siguiente etapa debe mejorar la sensación de combate, los modelos, las animaciones y la claridad del saqueo. También hace falta medir rendimiento, probar con usuarios y agregar guardado. El multijugador y la adaptación a móvil requieren desarrollo y validación específicos. La regla futura de saqueos con ambos jugadores conectados se mantiene en el diseño, pero no se considera implementada en esta entrega.')
h('Referencias',1)
p('Documentación técnica consultada el 18 de octubre de 2026. Las referencias P corresponden a evidencia del propio proyecto; las referencias R describen el lenguaje y las herramientas utilizadas.')
refs=[
('P1','Proyecto Final Day. (2026). Código y configuración del prototipo. Assets/FinalDay/Scripts/, Assets/FinalDay/Editor/, Packages/manifest.json y ProjectSettings/.'),
('P2','Proyecto Final Day. (2026). Guía de la demo y diseño del proyecto. Docs/ENTREGA-HOY.md y Docs/DISENO.md.'),
('P3','Proyecto Final Day. (2026). Resultado de compilación de Windows. Logs/FinalDay-DemoBuild.txt; copia en Entrega/Resultado-compilacion.txt.'),
('P4','Proyecto Final Day. (2026). Casos y resultados de pruebas. Assets/FinalDay/Tests/Editor/ y Logs/FinalDay-EditMode.xml; copia en Entrega/Resultados-pruebas.xml.'),
('R1','Unity Technologies. (s. f.). Event function execution order. Unity 6 Manual. https://docs.unity3d.com/6000.0/Documentation/Manual/execution-order.html'),
('R2','Microsoft. (s. f.). Overview A tour of C#. Microsoft Learn. https://learn.microsoft.com/en-us/dotnet/csharp/tour-of-csharp/overview'),
('R3','Unity Technologies. (s. f.). Create a build from the Editor. Unity 6 Manual. https://docs.unity3d.com/6000.0/Documentation/Manual/BuildSettings.html'),
('R4','Unity Technologies. (s. f.). About Unity Test Framework. Test Framework 1.4. https://docs.unity3d.com/Packages/com.unity.test-framework@1.4/manual/index.html')]
for label,text in refs:
    pp=p(f'[{label}] {text}'); pp.paragraph_format.space_after=Pt(5)
    for rr in pp.runs: rr.font.size=Pt(9)

OUT.parent.mkdir(exist_ok=True)
doc.save(OUT)
print(OUT)
print(f'Figures: {fig}; tables: {len(doc.tables)}; paragraphs: {len(doc.paragraphs)}')
