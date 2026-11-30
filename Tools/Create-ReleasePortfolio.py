"""Build the university portfolio from the checked project and recorded evidence.

Uses bundled ReportLab, Arial from the local Windows installation, and the
institutional background supplied by the student. No external beta is invented.
"""
from pathlib import Path
from html import escape
import csv
import json
import math
import subprocess
import xml.etree.ElementTree as ET
from reportlab.pdfgen import canvas
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.lib import colors
from reportlab.lib.enums import TA_CENTER, TA_LEFT
from reportlab.lib.styles import ParagraphStyle
from reportlab.platypus import Paragraph, Table, TableStyle
from PIL import Image

ROOT = Path(__file__).resolve().parents[1]
VERSION = '1.0.0'
OUT = ROOT / ('Entrega/v'+VERSION)
OUT.mkdir(parents=True, exist_ok=True)
PDF = OUT / ('FinalDay-Portafolio-'+VERSION+'.pdf')
QA = ROOT / 'Docs/QA'
QA.mkdir(exist_ok=True)
PICS = ROOT / 'Docs/Reporte/Release'
META = json.loads((ROOT / 'Docs/Reporte/Plantilla/Portada.json').read_text(encoding='utf-8'))
REVISION = subprocess.check_output(['git','-C',str(ROOT),'rev-parse','HEAD'],text=True).strip()
pdfmetrics.registerFont(TTFont('Arial', 'C:/Windows/Fonts/arial.ttf'))
pdfmetrics.registerFont(TTFont('ArialBold', 'C:/Windows/Fonts/arialbd.ttf'))
pdfmetrics.registerFontFamily('Arial',normal='Arial',bold='ArialBold',italic='Arial',boldItalic='ArialBold')
INK = colors.HexColor('#172c28')
ACCENT = colors.HexColor('#7b163c')
GREY = colors.HexColor('#53605d')
BODY = ParagraphStyle('Body', fontName='Arial', fontSize=11, leading=16.5, textColor=colors.black)
SMALL = ParagraphStyle('Small', parent=BODY, fontSize=9.5, leading=13.5)
CELL = ParagraphStyle('Cell', parent=BODY, fontSize=9.5, leading=13)
HEAD = ParagraphStyle('Head', parent=BODY, fontName='ArialBold', fontSize=15, leading=21)
SUB = ParagraphStyle('Sub', parent=BODY, fontName='ArialBold', fontSize=11.5, leading=16.5)
CAP = ParagraphStyle('Caption', parent=SMALL, textColor=GREY)
tests = ET.parse(QA / 'Resultados-pruebas.xml').getroot()
cases = tests.findall('.//test-case')
BUILD = (ROOT / 'Logs/FinalDay-DemoBuild.txt').read_text(encoding='utf-8-sig').strip()
with (QA / 'Pruebas-automatizadas.csv').open('w',encoding='utf-8-sig',newline='') as f:
    writer=csv.writer(f); writer.writerow(['caso','resultado','duracion_segundos'])
    for test in cases: writer.writerow([test.get('fullname'),test.get('result'),test.get('duration')])

class Report:
    def __init__(self, path, contents=None):
        self.c=canvas.Canvas(str(path),pagesize=(612,792))
        self.c.setTitle('Final Day Portafolio de ingeniería y diseño')
        self.c.setAuthor(META['estudiante'])
        self.c.setSubject('Optativa Creación de Videojuegos proyecto universitario Unity Windows')
        self.entries=[]; self.contents=contents or []; self.y=700; self.number=0; self.title=''; self.section=''
    def finish_page(self):
        if self.number>1:
            self.c.setFont('Arial',8.5); self.c.setFillColor(GREY)
            self.c.drawString(54,32,'Final Day  |  '+VERSION+'  |  Portafolio académico')
            self.c.drawRightString(558,32,str(self.number))
        if self.number: self.c.showPage()
    def page(self,title,section='',entry=True):
        self.finish_page(); self.number+=1; self.title=title; self.section=section
        self.c.setFillColor(ACCENT); self.c.setFont('Arial',9)
        self.c.drawString(54,751,section or 'FINAL DAY  /  PROYECTO UNIVERSITARIO')
        self.y=721
        self.p(title,HEAD,after=16)
        if entry: self.entries.append((title,self.number))
    def check(self,height):
        if self.y-height<56: self.page(self.title+' continuación',self.section,False)
    def p(self,text,style=BODY,after=10):
        para=Paragraph(text,style); _,height=para.wrap(504,700)
        self.check(height+after); para.drawOn(self.c,54,self.y-height); self.y-=height+after
    def sub(self,text): self.p(text,SUB,7)
    def table(self,headers,rows,widths):
        data=[[Paragraph(escape(str(x)),ParagraphStyle('H',parent=CELL,fontName='ArialBold',textColor=colors.white)) for x in headers]]
        data += [[Paragraph(escape(str(x)),CELL) for x in row] for row in rows]
        table=Table(data,colWidths=widths,repeatRows=1)
        table.setStyle(TableStyle([('BACKGROUND',(0,0),(-1,0),INK),('ROWBACKGROUNDS',(0,1),(-1,-1),[colors.white,colors.HexColor('#f1f4f2')]),('GRID',(0,0),(-1,-1),.5,colors.HexColor('#d9d9d9')),('VALIGN',(0,0),(-1,-1),'MIDDLE'),('LEFTPADDING',(0,0),(-1,-1),8),('RIGHTPADDING',(0,0),(-1,-1),8),('TOPPADDING',(0,0),(-1,-1),7),('BOTTOMPADDING',(0,0),(-1,-1),7)]))
        _,height=table.wrap(504,700)
        if height>630: raise ValueError('Table too tall; split it deliberately')
        self.check(height+14); table.drawOn(self.c,54,self.y-height); self.y-=height+14
    def image(self,name,caption,width=504,maxheight=285):
        path=Path(name) if isinstance(name,Path) else PICS / (name+'.png')
        with Image.open(path) as image: w,h=image.size
        scale=min(width/w,maxheight/h); w*=scale; h*=scale
        self.check(h+44)
        self.c.drawImage(str(path),54+(504-w)/2,self.y-h,width=w,height=h,mask='auto')
        self.y-=h+6; self.p(caption,CAP,12)
    def cover(self):
        self.number=1
        self.c.drawImage(str(ROOT/'Docs/Reporte/Plantilla/Fondo-institucional.png'),0,0,width=612,height=792)
        def centered(text,top,size=14,bold=False,width=504):
            style=ParagraphStyle('Cover',fontName='ArialBold' if bold else 'Arial',fontSize=size,leading=size*1.5,alignment=TA_CENTER)
            para=Paragraph(escape(text),style); _,h=para.wrap(width,150); para.drawOn(self.c,(612-width)/2,top-h)
        centered(META['titulo'],655,16,True)
        centered(META['proyecto'],620,14,True)
        centered(META['materia'],577,16,False)
        centered('ESTUDIANTE',506)
        centered(META['estudiante'],482,14,True)
        centered('GRADO',412)
        centered(META['grado'],388,14,True)
        centered('MATRÍCULA',321)
        centered(META['matricula'],297,14,True)
        centered('DOCENTE',230)
        centered(META['docente'],206,14,True)
        self.c.setFillColor(colors.black); self.c.setFont('ArialBold',14)
        self.c.drawRightString(555,50,META['lugar_fecha'])
    def box(self,x,y,w,h,title,lines):
        self.c.setStrokeColor(GREY); self.c.setFillColor(colors.HexColor('#f7f9f7'))
        self.c.rect(x,y,w,h,fill=1)
        self.c.setFillColor(INK); self.c.setFont('ArialBold',10)
        self.c.drawCentredString(x+w/2,y+h-17,title)
        self.c.line(x,y+h-26,x+w,y+h-26)
        self.c.setFont('Arial',9)
        for i,line in enumerate(lines): self.c.drawString(x+9,y+h-41-i*13,line)
    def arrow(self,a,b,label='',dashed=False,inheritance=False):
        self.c.setStrokeColor(GREY); self.c.setFillColor(GREY)
        self.c.setDash(3,2) if dashed else self.c.setDash()
        self.c.line(*a,*b); self.c.setDash()
        ang=math.atan2(b[1]-a[1],b[0]-a[0]); size=6
        p=self.c.beginPath(); p.moveTo(*b)
        p.lineTo(b[0]-size*math.cos(ang-.5),b[1]-size*math.sin(ang-.5))
        p.lineTo(b[0]-size*math.cos(ang+.5),b[1]-size*math.sin(ang+.5)); p.close()
        if inheritance: self.c.setFillColor(colors.white)
        self.c.drawPath(p,fill=1)
        self.c.setFillColor(GREY)
        if label:
            self.c.setFont('Arial',8); self.c.drawCentredString((a[0]+b[0])/2,(a[1]+b[1])/2+5,label)
    def storyboard(self,items):
        for num,title,pic,description in items:
            self.sub(str(num)+' '+title)
            self.image(pic,description,maxheight=205)
    def save(self): self.finish_page(); self.c.save()

def build(path,contents=None):
    r=Report(path,contents); r.cover()
    r.page('Índice y control del documento')
    if contents:
        for title,page in contents:
            if title=='Índice y control del documento': continue
            r.p(escape(title)+' <b>'+str(page)+'</b>',SMALL,3)
    else: r.p('Índice generado en la segunda pasada del documento.',SMALL)
    r.p('Versión documentada: '+VERSION+'. Corte del proyecto: 30 de noviembre de 2026, America/Mexico_City. El documento distingue resultados comprobados, imágenes de inspección y actividades aún pendientes.',SMALL)
    r.p('Código de referencia: '+REVISION+'.',SMALL)

    r.page('Introducción')
    r.p('Final Day es un videojuego de supervivencia con infectados desarrollado en Unity para PC. El proyecto surgió de una preferencia concreta: explorar casas y recuperar objetos útiles con una sensación de búsqueda más creíble, evitando que toda la progresión dependa de repetir la recolección de madera y piedra.')
    r.p('En esta primera versión delimitamos una expedición al Bosque de Santa Lucía. El jugador entra a una casa, un taller y un campamento, administra su salud y munición y decide cómo regresar al refugio. Buscar una llave o romper una ventana cambia la exposición al peligro, porque el ruido puede atraer a los enemigos.')
    r.p('El objetivo académico es integrar planeación, programación orientada a objetos, física, interfaz y despliegue. Este portafolio relaciona esas unidades con decisiones del código, reglas observables y evidencias del proyecto, en lugar de presentar definiciones aisladas del videojuego.')
    r.p('Se entrega la versión Release/Master 1.0.0 para Windows, validada mediante regresión, instalación limpia y recorridos automatizados en este equipo. La estrategia final de aceptación utiliza QA local por disponibilidad de dispositivos y participantes. No se realizó beta humana externa ni comprobación en otro hardware; esas limitaciones se declaran y no se presentan como resultados obtenidos. Android está fuera del alcance por indicación del estudiante.')
    r.image('02_primera_persona','Figura 1. Vista principal de la candidata. Render de inspección del proyecto actual.',maxheight=210)

    r.page('Ficha técnica y propuesta de juego','I  GDD Y PLANEACIÓN')
    r.table(['Elemento','Definición de esta versión'],[
        ('Nombre y género','Final Day; supervivencia, exploración y acción 3D.'),
        ('Plataforma y modalidad','Windows de 64 bits; un jugador; teclado y ratón. Tres perspectivas con primera persona como principal.'),
        ('Público objetivo','Jugadores adolescentes y adultos interesados en expediciones cortas, administración de equipo y combate contra infectados.'),
        ('Clasificación sugerida','ESRB Teen como referencia académica provisional por violencia estilizada, armas y enemigos mutantes. No es una clasificación oficial ni una equivalencia automática con PEGI.'),
        ('Motor y arte','Unity 6000.0.37f1 con URP; modelos low poly propios de Blender y escenario construido por código.'),
        ('Condición de éxito','Reunir 4 piezas, 2 vendas y 1 radio y entrar en la zona de extracción del refugio.'),
        ('Condición de derrota','Llegar a 0 de salud. Se reinicia la salida y se conserva el almacén previamente guardado.')
    ],[130,374])
    r.sub('Ciclo central')
    r.p('Preparar una salida → explorar y buscar → administrar mochila, munición y salud → regresar con suministros → almacenar y fabricar → iniciar otra expedición. El botín del refugio da continuidad a las partidas sin exigir un mundo abierto para demostrar el sistema.')
    r.p('La duración de 5 a 10 minutos por primera expedición es una meta de diseño pendiente de contraste con participantes. La puntuación visible corresponde a infectados abatidos; el tiempo y las extracciones permiten comparar resultados sin introducir una economía de pago.')

    r.page('Narrativa personajes y objetos','I  GDD Y PLANEACIÓN')
    r.sub('Sinopsis')
    r.p('Tras la evacuación de Santa Lucía, un superviviente mantiene un refugio en el borde del bosque. Una radio de emergencia puede permitirle volver a escuchar señales del exterior. Para recuperarla necesita entrar a una casa abandonada y reunir suministros sin quedarse atrapado entre los infectados.')
    r.p('La historia se comunica mediante el objetivo inicial, los letreros, el equipamiento y la disposición de los objetos. No hay cinemáticas ni diálogos grabados en esta versión. El final de la expedición representa un avance práctico: la radio y las provisiones llegan al refugio.')
    r.table(['Elemento','Diseño y función'],[
        ('Superviviente','Ropa de campo, mochila y equipo de protección. Su silueta permite reconocer el cuerpo en tercera persona y táctica.'),
        ('Infectado común','Amenaza móvil de detección visual y auditiva; persigue y ataca a corta distancia.'),
        ('El Portador','Mutante del taller con crecimiento en el hombro, mayor resistencia y alcance. Señaliza una zona de riesgo.'),
        ('Pistola y machete','La pistola ofrece distancia, cargador y reserva limitada; el machete ahorra munición a cambio de acercarse al enemigo.'),
        ('Llave y radio','La llave permite abrir la casa; la radio es un objeto raro ligado al objetivo de extracción.'),
        ('Piezas vendas y botiquín','Recursos de misión y fabricación; el botiquín cura hasta 55 puntos sin rebasar la salud máxima.')
    ],[125,379])
    r.p('Las rarezas se muestran con texto y color: común, poco común y raro. En esta versión son categorías fijas asociadas al tipo de objeto; no existe un sistema aleatorio de atributos de armas.',SMALL)

    r.page('Diseño del nivel y decisiones de riesgo','I  GDD Y PLANEACIÓN')
    r.p('El área jugable ocupa aproximadamente 55 × 55 metros. Una ruta central conecta el refugio del sur con la casa al oeste y el taller al noreste. El campamento ofrece una alternativa de suministros hacia el sureste.')
    base=r.y-280
    r.c.setFillColor(colors.HexColor('#eff4ed')); r.c.rect(74,base,464,265,fill=1,stroke=0)
    def zone(x,y,w,h,name):
        r.c.setFillColor(colors.HexColor('#d8e3d3')); r.c.setStrokeColor(GREY); r.c.rect(x,y,w,h,fill=1)
        r.c.setFont('ArialBold',11); r.c.setFillColor(INK); r.c.drawCentredString(x+w/2,y+h/2,name)
    zone(100,base+130,160,95,'CASA'); zone(340,base+155,165,80,'TALLER / MUTANTE')
    zone(344,base+45,160,65,'CAMPAMENTO'); zone(242,base+10,115,40,'REFUGIO')
    r.arrow((300,base+55),(300,base+195),'ruta principal')
    r.c.setFont('Arial',9); r.c.drawString(87,base+248,'NORTE ↑   Esquema funcional; no es un minimapa del HUD.')
    r.y=base-15
    r.sub('Dos accesos a la casa')
    r.p('La puerta requiere una llave ubicada en el porche. La ventana puede romperse para entrar por un lateral. La segunda ruta elimina una barrera física, pero emite ruido y puede modificar la conducta de los infectados cercanos. No hay destrucción general de edificios.')
    r.sub('Distribución de suministros')
    r.p('La casa concentra objetos médicos y la radio. El taller contiene piezas y munición y está asociado al mutante. El campamento funciona como desvío para conseguir apoyo. La iluminación interior exige usar la linterna y acercarse a los contenedores; la búsqueda tiene un tiempo de exposición.')
    r.p('El mapa mantiene los recursos de misión alcanzables sin tener que vencer a todos los enemigos. El objetivo es equilibrar exploración y combate; la dificultad final requiere observar cómo juegan personas nuevas.')

    r.page('Dirección de arte y producción en Blender','I  GDD Y PLANEACIÓN')
    r.image(ROOT/'SourceArt/FinalDay_ArtPack_v02.png','Figura 2. Paquete de nueve modelos propios en Blender; imagen de producción, no de una partida.',maxheight=240)
    manifest=json.loads((ROOT/'SourceArt/ArtPackManifest.json').read_text(encoding='utf-8'))
    r.table(['Modelos','Triángulos','Uso'],[
        ('Superviviente / común / mutante','2924 / 2720 / 3308','Personajes con pivotes por extremidad.'),
        ('Botiquín / radio / caja','572 / 768 / 660','Objetos de misión y contenedores.'),
        ('Munición / banco / pistola','240 / 836 / 396','Equipo y estaciones del refugio.')
    ],[210,130,164])
    r.p('El arte usa volúmenes simples, paleta contenida y materiales URP. Conservamos los archivos .blend y FBX para poder corregir escala y orientación. Los personajes se animan por código mediante pivotes; no se presenta el paquete como un rig humanoide completo ni como animaciones producidas en Blender.')
    r.p('La música ambiental es una composición determinista de 24 segundos generada por código. Los efectos de disparo, vidrio, recogida y gruñido también se sintetizan en el proyecto. Un director de audio reutiliza doce fuentes para efectos y mantiene volúmenes independientes de música y SFX.')

    r.page('Guion literario y guion técnico','I  GDD Y PLANEACIÓN')
    r.sub('Guion literario')
    r.p('El superviviente abandona el refugio al final de la tarde. Reconoce la casa y busca una entrada mientras los infectados recorren el camino. Una habitación poco iluminada conserva suministros y una radio. Recuperarlos no basta: debe elegir cuándo retirarse, evitar un combate innecesario y regresar al refugio con vida. La expedición concluye al asegurar la carga; una derrota deja lo encontrado en el exterior.')
    r.table(['Secuencia','Acción y respuesta técnica','Fin de secuencia'],[
        ('Inicio','Enter o botón comienza. La sesión pasa de Title a Playing; el HUD presenta cantidades requeridas.','El personaje recibe control.'),
        ('Exploración','WASD y cámara orientan el recorrido. Un raycast identifica la interacción, verifica alcance y obstrucciones.','Objeto accesible identificado.'),
        ('Acceso y búsqueda','E utiliza llave o rompe vidrio; mantener E registra cajas. El ruido notifica a enemigos cercanos.','Botín añadido si cabe completo.'),
        ('Combate','Clic ejecuta ataque, R recarga, Q cambia arma y H consume un botiquín si falta salud.','Enemigo abatido o jugador en retirada.'),
        ('Extracción','El trigger detecta al jugador. La sesión comprueba suministros y solicita guardado.','Victory solo con operación válida; se conserva carga si falla la escritura.'),
        ('Derrota y repetición','La salud emite Died y la sesión pasa a Defeat. El botón de reinicio recarga la escena.','Nueva salida con almacén previo.')
    ],[85,279,140])
    r.p('El storyboard siguiente reconstruye el diseño de las mecánicas implementadas. Se preparó durante el cierre documental; no se afirma que estas viñetas fueran elaboradas antes de comenzar el desarrollo.',SMALL)

    r.page('Storyboard de inicio y exploración','I  GDD Y PLANEACIÓN')
    r.storyboard([(1,'Recibir la misión','01_menu','Acción: comenzar. Sistema: Playing. Cámara: primera persona. UI: misión y salud. Audio: ambiente original.'),(2,'Elegir una ruta','04_vista_tactica','Acción: desplazarse y observar accesos. Sistema: cámara táctica y ocultación del techo. UI: cantidades pendientes. Audio: entorno y enemigos.')])
    r.page('Storyboard de búsqueda y amenaza','I  GDD Y PLANEACIÓN')
    r.storyboard([(3,'Buscar con linterna','08_interior_linterna','Acción: iluminar y acercarse. Sistema: detectar el objeto y registrar el contenedor. UI: aviso y progreso de búsqueda. Audio: recogida.'),(4,'Decidir el acceso','14_ventana','Acción: usar llave o romper la ventana. Sistema: cambia colisión y emite ruido. UI: instrucción contextual. Audio: cristal al romper.')])
    r.page('Storyboard de combate y extracción','I  GDD Y PLANEACIÓN')
    r.storyboard([(5,'Enfrentar al mutante','07_mutante','Acción: apuntar, atacar y administrar distancia. Sistema: impacto, daño y respuesta del enemigo. UI: objetivo, munición y salud. Audio: arma y gruñido.'),(6,'Comprobar la carga','05_inventario','Acción: abrir mochila. Sistema: pausa y listado de ocho casillas. UI: cantidades, rareza y almacén. Audio: música configurable.')])
    r.page('Storyboard de resultado y progresión','I  GDD Y PLANEACIÓN')
    r.storyboard([(7,'Volver con vida','12_victoria','Acción: entrar al refugio con la misión completa. Sistema: persistencia y Victory. UI: resultado. La pose ilustra la pantalla; no prueba una extracción natural.'),(8,'Preparar otra salida','13_refugio','Acción: usar banco y almacén. Sistema: fabricar con 2 piezas y 2 vendas y retirar botiquín. UI: aviso de la operación. Audio: interacción.')])

    r.page('Herramientas cronograma y viabilidad','I  GDD Y PLANEACIÓN')
    r.table(['Herramienta','Uso verificado'],[
        ('Unity 6000.0.37f1 / C#','Motor, componentes, UI, física, pruebas y compilación Windows.'),
        ('URP 17.0.3 / Input System 1.12.0','Renderizado y lectura de teclado, ratón y gamepad.'),
        ('AI Navigation 2.0.5 / UTF 1.4.5','Navegación de infectados y pruebas automatizadas.'),
        ('Blender 5.2.2 LTS / Git','Producción de modelos; control de versiones y recuperación del proyecto.'),
        ('Equipo de desarrollo','Windows; GPU NVIDIA GeForce RTX 3050 Laptop GPU según registro del editor. Es equipo de desarrollo, no mínimo certificado.')
    ],[200,304])
    r.table(['Hito','Planeado','Resultado documentado'],[
        ('Exploración inicial','Expedición corta con accesos y suministros.','Avance del 17–18 de octubre: base de exploración y demo.'),
        ('Arte y progreso','Mejorar identidad y utilidad del refugio.','Noviembre: nueve modelos, almacén, fabricación y persistencia.'),
        ('Validación y repositorio','Hacer el proyecto recuperable y ejecutable.','Registros de noviembre: 20 pruebas y repositorio inicial.'),
        ('Cierre del 29 de noviembre','Terminar Windows hoy; entrega académica el jueves 3 de diciembre.','23 pruebas aprobadas, candidata Windows y portafolio. Beta externa pendiente.')
    ],[105,180,219])
    r.p('La viabilidad técnica se apoya en reutilizar una sola zona y arte propio. No se registran compras de assets ni gastos de servidores en esta versión; el tiempo de trabajo no equivale a costo cero. No hay partes de horas que permitan reconstruir duraciones reales, por lo que comparamos hitos y alcance sin inventar horas. Multijugador y monetización requieren otra evaluación de costos y mantenimiento.',SMALL)

    r.page('Estructura del proyecto','II  DOCUMENTACIÓN TÉCNICA')
    r.p('El proyecto editable conserva fuentes, recursos y configuración de Unity. La distribución ejecutable se genera aparte para no llenar el repositorio de cachés o versiones compiladas.')
    r.table(['Carpeta o archivo','Contenido real del proyecto'],[
        ('Assets/FinalDay/Scenes','SurvivalDemo.unity es la escena jugable; ExplorationPrototype.unity conserva el primer prototipo.'),
        ('Assets/FinalDay/Scripts','Movimiento, cámara, sesión, inventario, combate, IA, refugio, audio y construcción del escenario.'),
        ('Assets/FinalDay/Editor','Compilación, importación de modelos, validación y generación de capturas.'),
        ('Assets/FinalDay/Tests/Editor','Pruebas de exploración, combate, persistencia y cierre de la candidata.'),
        ('Assets/FinalDay/Art y Resources','FBX, materiales, icono y prefabs de los modelos que instancia el juego.'),
        ('SourceArt','Archivo Blender, generador reproducible, composición y manifiesto de modelos.'),
        ('Packages / ProjectSettings','Versiones de dependencias y configuración del editor y del Player.'),
        ('Docs / Tools','Diseño, manual, licencias, QA y scripts de documentación o empaquetado.'),
        ('Builds / Entrega / Logs','Salidas locales excluidas de Git. El paquete final y sus resultados se entregan explícitamente.')
    ],[195,309])
    r.p('Las dependencias se distribuyen en ensamblados de runtime, editor y pruebas mediante archivos asmdef. Los scripts exclusivos del editor no se incluyen como lógica del Player. Los archivos .meta forman parte de los recursos y deben conservarse al clonar.')

    r.page('Arquitectura de componentes','II  DOCUMENTACIÓN TÉCNICA')
    r.p('La lógica se distribuye entre componentes con responsabilidades concretas. La sesión coordina reglas y estados; el controlador mueve al personaje, la cámara determina la perspectiva y el combate resuelve ataques. La mochila y el servicio del refugio concentran operaciones sobre recursos.')
    r.box(64,490,215,115,'SurvivalSession',['+ State { get; private set; }','+ StateChanged : event','+ TryCompleteExpedition()','+ RegisterKill()'])
    r.box(335,490,215,115,'SurvivorController',['+ ControlsBlocked','+ EyePosition','- CharacterController','Update() mueve con gravedad'])
    r.box(64,300,215,115,'PlayerCombat',['+ Magazine / Reserve','+ ReserveSpace','+ AimRay() / AddAmmo()','- Attack(Ray)'])
    r.box(335,300,215,115,'Vitality',['+ Current { get; private set; }','+ Died : event','+ Damage() / Heal()','+ IsDead'])
    r.arrow((279,545),(335,545),'coordina')
    r.arrow((170,490),(170,415),'usa')
    r.arrow((440,490),(440,415),'tiene')
    r.arrow((279,355),(335,355),'daña')
    r.arrow((440,415),(275,490),'Died',True)
    r.y=270
    r.p('Figura 3. UML simplificado de coordinación, movimiento, combate y salud. + indica miembro público; - indica detalle privado. Las flechas señalan dependencias; el evento comunica la muerte sin incorporar el comportamiento del enemigo dentro de Vitality.',CAP)
    r.p('PrototypeInput encapsula dispositivos; ViewRig administra perspectivas; ZombieBrain usa NavMeshAgent y Vitality; SurvivalHud presenta información; GameAudio gestiona música y efectos. SurvivalDemoBootstrap construye la zona y enlaza componentes, sin reemplazar sus reglas individuales.')
    r.p('Se usa notificación Observer mediante eventos de C#. El acceso SurvivalSession.Instance facilita la coordinación local; también crea acoplamiento que habría que reducir para múltiples sesiones o multijugador. Los estados enumerados no se presentan como una implementación del patrón State con clases separadas.',SMALL)

    r.page('Herencia inventario y persistencia','II  DOCUMENTACIÓN TÉCNICA')
    r.box(164,555,285,95,'WorldInteractable  «abstract»',['+ Prompt : string { get; }','+ HoldDuration : float { get; }','+ Use(Backpack, Transform) : string'])
    r.box(64,420,215,75,'HouseDoor / BreakableWindow',['override Prompt / Use()','Acceso, colisión y ruido'])
    r.box(335,420,215,75,'LootPickup / SupplyContainer',['override Prompt / Use()','Capacidad y botín contextual'])
    r.arrow((170,495),(245,555),'hereda',inheritance=True)
    r.arrow((440,495),(370,555),'hereda',inheritance=True)
    r.box(64,250,215,110,'Backpack',['- stacks : List<ItemStack>','+ Capacity / Stacks','+ TryAdd() / TryRemove()','+ Count(id)'])
    r.box(335,250,215,110,'RefugeProgress',['+ Data { get; private set; }','+ RecordExtraction()','+ CraftMedkit()','+ TakeMedkit()'])
    r.arrow((170,420),(170,360),'transfiere')
    r.arrow((279,305),(335,305),'extrae')
    r.y=223
    r.p('Figura 4. Abstracción y herencia para interacciones; asociación entre mochila y progreso. RefugeStation también hereda de WorldInteractable. Las flechas de herencia se leen hacia la clase base; las demás son dependencias de uso.',CAP)
    r.p('RefugeProgress usa RefugeStore para leer y escribir RefugeData. La persistencia se separa del MonoBehaviour y puede probarse con una ruta temporal. Escribir utiliza un archivo temporal, reemplazo y copia .bak; un fallo revierte retiradas y no descuenta materiales de fabricación.')
    r.p('Backpack verifica capacidad antes de añadir y cantidad antes de retirar. Sus operaciones conservan el botín cuando no cabe completo. Queda una limitación de encapsulamiento: la lista se expone como IReadOnlyList, pero ItemStack y RefugeData siguen siendo objetos mutables; no se afirma inmutabilidad completa.',SMALL)

    r.page('Estados eventos y reglas de funcionamiento','II  DOCUMENTACIÓN TÉCNICA')
    r.table(['Estado','Entrada / transición permitida','Efecto observable'],[
        ('Title','Begin → Playing','Control bloqueado hasta comenzar.'),
        ('Playing','Pause → Paused; I → Inventory','Detiene movimiento y reloj escalado.'),
        ('Paused / Inventory','Resume o cierre → Playing','Recupera control y continúa la salida.'),
        ('Playing','Misión + trigger + operación válida → Victory','Muestra resultado y bloquea acciones.'),
        ('Estado iniciado','Vitality.Died → Defeat','No permite curar o reanudar una muerte.'),
        ('Victory / Defeat','Restart recarga escena','Nueva sesión conservando almacén guardado.')
    ],[110,230,164])
    r.p('ExpeditionState evita combinar indicadores incompatibles. ChangeState centraliza el bloqueo de controles, el cursor, Time.timeScale y el evento StateChanged. Los métodos públicos verifican el estado antes de comenzar, reanudar, abrir mochila o consumir curación.')
    r.sub('Reglas sintácticas aplicadas en C#')
    r.p('Las clases se agrupan en el espacio de nombres FinalDay. Los componentes heredan de MonoBehaviour; WorldInteractable declara miembros abstractos y sus derivados usan override. Las propiedades con get y private set permiten consultar salud y estado sin asignarlos libremente desde otros sistemas.')
    r.p('Las condiciones if protegen precondiciones de transacciones. Los eventos Action y la suscripción += desacoplan notificaciones; las suscripciones se retiran al destruir el componente. try/catch maneja errores esperados de archivos sin ocultar todos los errores de programación. Las pruebas usan Assert para comparar reglas con resultados observados.')

    r.page('Física interacción y transacciones','II  DOCUMENTACIÓN TÉCNICA')
    r.sub('Movimiento y detección')
    r.p('SurvivorController calcula velocidad horizontal respecto a la cámara y aplica gravedad con CharacterController.Move. Los colisionadores del escenario limitan el recorrido. El combate usa raycasts y SphereCast; la cámara evita obstáculos con SphereCast y la IA navega por un NavMesh generado para la zona.')
    r.p('La interacción selecciona un WorldInteractable con raycast y comprueba alcance de 2.7 metros y acceso visible desde el jugador. La cámara táctica no amplía ese alcance. Buscar un contenedor exige mantener E y reinicia el progreso cuando cambia el objetivo o se interrumpe la acción.')
    r.sub('Extracción mediante trigger')
    r.p('ExtractionZone dispone de SphereCollider marcado como trigger y Rigidbody cinemático. OnTriggerEnter y OnTriggerStay filtran el controlador del jugador; OnTriggerExit retira la ocupación. La sesión exige una partida activa, suministros y ocupación válida. Un objeto cualquiera dentro del área no puede extraer.')
    r.sub('Conservación y errores')
    r.p('La fabricación cuesta dos piezas y dos vendas del almacén, no de la carga sin extraer. Retirar un botiquín requiere espacio y escritura correcta. La munición transferida se limita al espacio de la reserva y el sobrante se conserva en la mochila. No se anuncian transacciones con dinero real.')
    r.p('Si el guardado falla durante la extracción, la sesión conserva la carga y permanece jugando, muestra el aviso y limita los reintentos a intervalos de cinco segundos. Una sesión de inspección puede desactivar escritura expresamente; esa excepción de pruebas no cambia la regla del jugador normal.')
    r.p('La copia de seguridad y el identificador de la última extracción previenen fallos concretos verificados. No son una base de datos de servidor, un historial ilimitado de transacciones ni una solución de guardado a mitad de expedición.',SMALL)

    r.page('Instalación configuración y compilación','II  DOCUMENTACIÓN TÉCNICA')
    r.sub('Ejecutar la distribución Windows')
    r.p('1. Descargar el ZIP de Windows de la entrega. 2. Extraer todos los archivos a una carpeta local. 3. Abrir Final Day.exe junto a Final Day_Data, UnityPlayer.dll y el resto de la distribución. No se necesita instalar Unity o Blender para jugar.')
    r.p('La plataforma técnica es Windows de 64 bits con gráficos compatibles con DirectX 11. Los mínimos de CPU, RAM y GPU no se certifican todavía: una medición en el equipo de desarrollo no establece el equipo mínimo. Requisitos y resultados medidos se distinguen en QA.')
    r.sub('Abrir el proyecto y compilar')
    r.p('Clonar https://github.com/AngelHS12-svg/final-day.git con una cuenta que tenga acceso, o extraer el ZIP del proyecto. Instalar Unity Hub y el editor 6000.0.37f1 con el módulo Windows. Añadir la carpeta que contiene Assets, Packages y ProjectSettings y esperar la importación.')
    r.p('Abrir Assets/FinalDay/Scenes/SurvivalDemo.unity y ejecutar Play. Los modelos FBX ya están incluidos; Blender es opcional para editarlos. Mantener archivos .meta, manifiesto y packages-lock.json; Library, Temp, Logs y builds se excluyen del repositorio.')
    r.p('El menú Tools → Final Day → Crear ejecutable para entrega (Windows) invoca SurvivalDemoBuilder.BuildWindows. La salida es Builds/FinalDayRelease; BuildOptions.None produce la distribución sin Development Build. El generador establece producto, versión e icono y escribe el resultado de compilación.')
    r.sub('Despliegue y datos locales')
    r.p('Application.persistentDataPath contiene Refuge/profile-v1.json y su copia .bak. El progreso guarda extracciones, no expediciones a mitad de recorrido. Los volúmenes usan PlayerPrefs. Copiar o clonar las fuentes no transfiere la partida personal.')
    r.p('No hay APK ni controles táctiles en esta entrega. La arquitectura de entrada facilita una adaptación posterior, pero esa posibilidad no equivale a haber validado Android.',SMALL)

    r.page('Estrategia de QA y resultados automatizados','III  ASEGURAMIENTO DE CALIDAD')
    r.p('Las pruebas cubren reglas aisladas y casos de integración que entran en Play. Los archivos temporales evitan modificar el almacén real. La evidencia se conserva en Resultados-pruebas.xml y en el listado CSV de casos, identificados con la candidata documentada.')
    r.table(['Indicador','Resultado registrado'],[
        ('Casos automatizados',str(tests.get('total'))),('Aprobados / fallidos / omitidos',tests.get('passed')+' / '+tests.get('failed')+' / '+tests.get('skipped')),
        ('Ejecución UTC',tests.get('start-time','')+'; ejecución de cierre del 30 de noviembre de 2026 en México.'),('Build Windows',BUILD),
        ('Verificación del estudiante','Confirmó que I abre/cierra mochila y Esc pausa/reanuda en el ejecutable.'),
        ('Alcance','La automatización valida reglas y recorridos preparados; no sustituye la beta de jugabilidad con personas externas.')
    ],[180,324])
    r.sub('Matriz de pruebas funcionales')
    r.table(['ID','Regla y resultado esperado','Evidencia / estado'],[
        ('F01','Mochila llena no elimina ni añade parcialmente objetos.','ExplorationTests y pruebas de mochila: aprobado.'),
        ('F02','Daño, curación, combate, recarga y victoria coherentes.','SurvivalGameplayTests: aprobado.'),
        ('F03','Puertas y alcance no permiten interactuar detrás de paredes.','ExplorationTests: aprobado.'),
        ('F04','Guardar, recuperar copia y retirar botiquín conservan recursos.','RefugeProgressTests: aprobado.'),
        ('F05','Pausa, muerte, trigger y fallo de extracción respetan estado.','ReleaseFlowTests: aprobado.'),
        ('F06','Música tiene muestras válidas y la reserva no desborda.','ReleaseFlowTests: aprobado.')
    ],[40,264,200])

    r.page('Recorrido automático del ejecutable','III  ASEGURAMIENTO DE CALIDAD')
    journey_path=QA/'Recorrido-Player/resultado.json'
    guard_path=QA/'Recorrido-Player/resumen.json'
    if journey_path.exists() and guard_path.exists():
        journey=json.loads(journey_path.read_text(encoding='utf-8-sig'))
        guard=json.loads(guard_path.read_text(encoding='utf-8-sig'))
        if journey['version']!=VERSION or journey['result']!='Passed' or not guard['original_profile_unchanged'] or not guard.get('payload_unchanged'):
            raise ValueError('Compiled journey evidence must match this version and preserve the original profile.')
        r.table(['Indicador','Resultado'],[
            ('Versión del ejecutable',journey['version']),('Comprobaciones',len(journey['checks'])),
            ('Fallos y errores del Player',str(guard['failed_checks'])+' / '+str(guard['player_errors'])),
            ('Código de salida',guard['player_exit_code']),('Guardado original y copia','Sin cambios según hashes antes y después de ejecutar.'),
            ('Huella del contenido probado',guard['payload_sha256']),
            ('Inicio y fin UTC',journey['startedUtc']+' / '+journey['finishedUtc'])
        ],[180,324])
    else:
        raise ValueError('Collect the compiled-player journey and profile guard evidence before creating the portfolio.')
    r.p('La prueba se ejecuta con --qa-journey dentro del mismo Player de la candidata. Envía eventos de teclado y ratón al Input System, camina por el escenario con colisiones y mantiene activos los enemigos. No teletransporta al personaje, no inyecta suministros y no concede invulnerabilidad.')
    r.p('Comprueba inicio, pausa, inventario, cámaras y linterna; recoge la llave, abre la puerta, registra los contenedores y recupera la radio. Durante el recorrido combate, regresa al refugio y verifica el archivo guardado. Después reinicia, fabrica y retira un botiquín, provoca una derrota mediante un enemigo real y comprueba la conservación del almacén.')
    r.p('Se utiliza un perfil aislado dentro de Diagnosticos. El lanzador compara los hashes del guardado normal y su copia antes y después. El modo limita su ejecución a 60 FPS y silencia audio únicamente en ese proceso; no es una medición del rendimiento sin límite ni una beta humana.')
    r.p('En Windows se puede ejecutar Probar-Recorrido.cmd desde la carpeta extraída. La herramienta PowerShell opcional añade la comprobación de hashes. El resultado JSON y el registro del Player permiten reproducir fallos; las instrucciones normales del juego permanecen en LEEME.',SMALL)

    r.page('Instalación limpia y resoluciones','III  ASEGURAMIENTO DE CALIDAD')
    local_runs=json.loads((QA/'Instalacion-local/resumen-global.json').read_text(encoding='utf-8'))
    r.p('La distribución se comprimió, extrajo y ejecutó desde una carpeta nueva, con su propio ejecutable y datos. Es una instalación limpia portable en la misma computadora de desarrollo; no se presenta como otra máquina ni otro sistema operativo.')
    r.table(['Prueba','Resolución real','Checks','Resultado'],[(x['prueba'],x['resolucion_real'],x['comprobaciones'],x['resultado']) for x in local_runs],[185,125,65,129])
    r.image(QA/'Interfaz-resoluciones/1024x768.png','Inspección estática de la interfaz real en 4:3, mediante cámara y RenderTexture. El registro funcional del Player se conserva por separado.',maxheight=235)
    r.p('Las capturas nativas totalmente negras de ventanas sin foco se excluyeron como evidencia visual. La revisión de diseño usa imágenes identificadas del render de Unity. El recorrido y la prueba prolongada tienen sus registros y huellas, sin atribuir opiniones a jugadores inexistentes.',SMALL)

    r.page('Defectos corregidos y evidencia de regresión','III  ASEGURAMIENTO DE CALIDAD')
    r.table(['ID / gravedad','Defecto y corrección','Verificación'],[
        ('B01 Grave','La victoria podía aparecer aunque fallara el guardado. TryCompleteExpedition conserva partida y carga si la escritura falla.','StatesBlockInvalidActionsAndFailedExtractionPreservesCargo: aprobado.'),
        ('B02 Grave','Recoger munición con reserva llena podía descartar el exceso. La transferencia ahora respeta ReserveSpace.','Prueba de conservación y control de int.MaxValue: aprobada; revisión del cálculo usado por la sesión.'),
        ('B03 Menor técnico','El nombre inicial SessionState entró en conflicto con UnityEditor.SessionState. Se renombró el enum a ExpeditionState.','Compilación posterior sin errores de scripts.'),
        ('B04 Previo','Los ejes de FBX y pivotes de brazos requerían correcciones de importación. Se conservó la orientación y articulación local.','Pruebas de prefabs y brazo durante Play: aprobadas.'),
        ('B05 Previo','Movimientos muy pequeños eran ignorados en simulaciones de cuadros cortos. Se configuró minMoveDistance a cero.','Prueba integrada de movimiento: aprobada.')
    ],[85,250,169])
    r.p('Los defectos previos se identifican como antecedentes de desarrollo. El repositorio comenzó con un commit consolidado, por lo que no se atribuye a cada corrección histórica un commit separado que no existe. Los registros técnicos y las pruebas actuales constituyen la evidencia disponible.')
    r.p('Las imágenes de derrota y victoria del manual muestran pantallas reales con posiciones y estados preparados. Su apariencia no se usa como demostración de haber superado una partida natural ni de haber corregido un defecto de persistencia: eso se sustenta en las pruebas y resultados anteriores.',SMALL)

    r.page('Rendimiento de la versión Windows','III  ASEGURAMIENTO DE CALIDAD')
    metrics=QA/'Rendimiento.csv'
    if metrics.exists():
        with metrics.open(encoding='utf-8-sig',newline='') as f: measured=dict(list(csv.reader(f))[1:])
        r.p('La Master se probó desde una instalación limpia en esta computadora, con expediciones repetidas y enemigos activos. La medición acumula al menos 300 segundos de juego. El diagnóstico limita ese proceso a 60 FPS: sus resultados evalúan estabilidad bajo ese límite, no rendimiento máximo ni otro hardware.')
        labels=[('resolucion','Resolución',None),('gpu','GPU',None),('ram_equipo_mb','RAM del equipo en MB',0),('tiempo_jugando_segundos','Duración de la muestra en segundos',2),('cuadros_jugando','Cuadros de la muestra',0),('fps_promedio','FPS medios del bucle de Unity',2),('tiempo_cuadro_p95_ms','Tiempo por cuadro p95 en ms',2),('tiempo_cuadro_p99_ms','Tiempo por cuadro p99 en ms',2),('pico_memoria_unity_mb','Pico de memoria asignada por Unity en MB',2)]
        values=[]
        for key,label,precision in labels:
            value=measured.get(key,'No registrado')
            if precision is not None:
                try: value=f'{float(value):.{precision}f}'
                except ValueError: pass
            values.append((label,value))
        r.table(['Métrica','Valor de la observación'],values,[280,224])
        r.p('Se excluyen menús y medio segundo tras reanudar; la memoria corresponde a asignaciones de Unity, no al proceso completo. Se registran ciclos de victoria, reinicio, fabricación y derrota. La medición pertenece al equipo de desarrollo y no certifica mínimos para otras computadoras.',SMALL)
    else:
        r.p('El proyecto incorpora un registrador opcional al iniciar con --benchmark. Registra equipo, resolución, FPS, percentiles de tiempo por cuadro y memoria asignada por Unity. A este corte no hay un CSV de medición incorporado; por ello no se publican cifras inventadas ni mínimos certificados.')
    r.page('Instrumentos de evaluación y aceptación','III  ASEGURAMIENTO DE CALIDAD')
    r.p('La beta externa todavía no se ha realizado. La comprobación del teclado por el estudiante es una prueba manual del ejecutable y no una muestra de participantes independientes. Se prevé invitar de tres a cinco personas y conservar la versión, equipo y asistencia recibida.')
    r.p('Tarea práctica: completar una extracción sin explicación continua. Lista de cotejo: comprende objetivo, encuentra llave, identifica contenedor, administra salud, regresa y comprende el almacén. Escala Likert de 1 a 5: claridad, comodidad, legibilidad y dificultad. Reactivos abiertos: ¿dónde te confundiste?, ¿qué cambiarías? y ¿volverías a jugar?')
    r.table(['Instrumento / reactivo','Registro previsto'],[
        ('Lista de cotejo: ¿completa la extracción?','Sí / no; anotar tiempo, ayudas recibidas y punto donde se detuvo.'),
        ('Escala: entiendo el objetivo de la misión','1 totalmente en desacuerdo a 5 totalmente de acuerdo.'),
        ('Escala: puedo leer el HUD y usar la mochila','1 totalmente en desacuerdo a 5 totalmente de acuerdo.'),
        ('Pregunta abierta: ¿dónde te confundiste?','Respuesta libre vinculada a una pantalla o acción concreta.'),
        ('Observación de jugabilidad','Anotar muertes, búsquedas fallidas y problemas de controles, sin sustituir las respuestas del participante.')
    ],[250,254])
    r.p('Estos instrumentos están preparados para una evaluación posterior. No contienen respuestas, participantes ni resultados simulados.',SMALL)
    r.p('Criterio de aceptación de esta entrega Windows: regresión aprobada, instalación limpia en el equipo disponible, recorrido completo reproducible, guardado protegido, varias resoluciones y al menos 300 segundos de juego medidos con 30 FPS medios o más. La beta humana y otro hardware se conservan como validaciones posteriores, no ejecutadas.')

    r.page('Manual visual inicio HUD y reglas','IV  USUARIO DISTRIBUCIÓN Y LEGALIDAD')
    r.image('02_primera_persona','Figura 5. HUD de la expedición: misión arriba a la izquierda; tiempo y abatidos arriba a la derecha; salud abajo a la izquierda; arma y munición abajo a la derecha.')
    r.p('Comienza desde el menú con el botón principal o Enter. Tu misión es conseguir cuatro piezas, dos vendas y una radio y regresar al círculo del refugio. El contador muestra cantidades reunidas y el tiempo de salida. La salud sustituye a un contador de vidas: al llegar a cero aparece la derrota.')
    r.p('Camina con WASD y corre con Shift. Usa el ratón para mirar; V alterna las tres cámaras y 1, 2 y 3 eligen una directamente. La perspectiva táctica mantiene orientación norte y un cursor libre, pero sigue exigiendo acercarse a los objetos.')
    r.p('I abre o cierra la mochila. Esc pausa/reanuda o cierra la mochila. El menú ofrece volúmenes separados y salida del juego. El reloj de la expedición y los enemigos se detienen durante pausa, inventario y pantallas finales.')
    r.p('F12 crea una imagen en Capturas dentro de la carpeta persistente del juego. El archivo de instrucciones incluido explica dónde encontrarla; no se requiere esta función para completar la misión.',SMALL)

    r.page('Manual visual mochila y búsqueda','IV  USUARIO DISTRIBUCIÓN Y LEGALIDAD')
    r.image('05_inventario','Figura 6. Mochila de ocho casillas con cantidades y rarezas. Los objetos de esta imagen fueron preparados para inspección de la interfaz.')
    r.table(['Control','Uso'],[('E','Abrir, recoger o usar una estación. Mantener E para registrar una caja.'),('F','Encender o apagar linterna; permite distinguir objetos dentro de la casa.'),('I / Esc','Cerrar la mochila para continuar; no se consume curación mientras está detenida la partida.'),('Rareza','Común, poco común y raro aparecen con texto y color; no indican atributos aleatorios de equipo.')],[110,394])
    r.p('La mochila apila objetos compatibles hasta su límite. Si una recolección no cabe completa, el contenedor conserva sus objetos. Debes estar cerca y tener acceso visible; apuntar desde lejos en la cámara táctica no permite saquear a distancia.')

    r.page('Manual visual combate y supervivencia','IV  USUARIO DISTRIBUCIÓN Y LEGALIDAD')
    r.image('06_zombi_comun','Figura 7. Infectado común y barra contextual del objetivo.',maxheight=195)
    r.image('07_mutante','Figura 8. El Portador dentro del taller; distingue el riesgo de esa zona.',maxheight=195)
    r.p('Clic izquierdo ataca. Q cambia pistola/machete y R recarga. El cargador tiene 12 balas; la reserva admite hasta 120. Si no cabe más munición en la reserva, el sobrante permanece en la mochila. El machete exige acercarse más al enemigo.')
    r.p('H consume un botiquín si tu salud no está completa y recupera hasta 55 puntos. El ruido de disparos o vidrio roto puede atraer enemigos cercanos. Mantén distancia, busca suministros y evita tratar el mutante como si fuera un infectado común.')

    r.page('Manual visual refugio y resultados','IV  USUARIO DISTRIBUCIÓN Y LEGALIDAD')
    r.image('13_refugio','Figura 9. Refugio con zona de extracción, banco y almacén.',maxheight=220)
    r.image('12_victoria','Figura 10. Pantalla de victoria preparada para mostrar su diseño; no representa un resultado de beta.',maxheight=220)
    r.p('Regresa con la misión completa para guardar. En una salida posterior, usa E en el banco: 2 piezas + 2 vendas del almacén producen un botiquín. Retíralo del contenedor cercano. Si mueres, pierdes la carga actual y conservas lo extraído anteriormente. No existe guardado a mitad del recorrido.')

    r.page('Propiedad intelectual licencias y créditos','IV  USUARIO DISTRIBUCIÓN Y LEGALIDAD')
    r.p('El proyecto combina código y arte producidos para Final Day con herramientas y bibliotecas sujetas a sus propios términos. Se utilizó asistencia de Codex para programación, generación mediante scripts y documentación. Esa participación se declara; no se presenta una conclusión jurídica automática sobre toda la titularidad del resultado.')
    r.table(['Recurso','Origen y tratamiento'],[
        ('Modelos y escenario','Fuentes .blend, FBX y scripts propios conservados. No se descargaron modelos de Asset Store ni de Last Day on Earth.'),
        ('Música y SFX','Síntesis y composición por código del proyecto; sin grabaciones o muestras de terceros.'),
        ('Icono y empaque','Composición geométrica original, fuente SVG y generador incluidos; capturas del juego real.'),
        ('Unity y paquetes','Aplican términos del editor y licencias individuales. Se copian los avisos disponibles a Docs/Licencias y a la distribución.'),
        ('Tipografías','El Player usa LegacyRuntime.ttf incorporada en Unity. El PDF utiliza Arial de Windows sin entregar archivos TTF separados.'),
        ('Fondo institucional','Proporcionado por el estudiante para el documento académico; no se usa como marca comercial del videojuego.')
    ],[135,369])
    r.p('No se añadió una licencia abierta general al repositorio. Antes de comercializar hay que verificar autorías y acuerdos, condiciones de cada recurso, permisos de redistribución y disponibilidad del nombre. Los archivos fuente y el historial ayudan a documentar contribuciones, pero no reemplazan ese análisis.')
    r.p('La ley mexicana contempla protección de programas de cómputo en sus artículos 101 y 102. El registro de obra debe analizarse según los componentes y titulares correspondientes; este proyecto no afirma tener un registro concluido. Se conservarían código, descripción, versiones y documentación de contribuciones para consultar el trámite vigente ante INDAUTOR. [R7]',SMALL)

    r.page('Registro de obra y preparación del expediente','IV  USUARIO DISTRIBUCIÓN Y LEGALIDAD')
    r.p('Para este proyecto se prepararía un expediente que identifique el programa, las contribuciones y los materiales de apoyo. El objetivo de esta sección es comprender el proceso de registro; no se ha presentado una solicitud ni se anuncia un certificado obtenido.')
    r.table(['Paso propuesto','Aplicación a Final Day'],[
        ('Identificar obra y titulares','Separar programa de cómputo, arte y música; revisar aportaciones humanas, acuerdos y asistencia de IA antes de afirmar titularidad.'),
        ('Preparar solicitud','Consultar y llenar el formato oficial RPDA-01. El formulario indica hoja RPDA-01-A1 cuando exista más de un autor; comprobar anexos según el caso. [R8]'),
        ('Organizar soporte','Conservar versión, código y descripción del programa; archivos de Blender, música por código, inventario de recursos y evidencia de contribuciones.'),
        ('Verificar trámite vigente','Revisar modalidad de presentación, identificación, acreditación de representación o titularidad, soporte requerido y comprobante de pago con INDAUTOR antes de enviar. [R9]'),
        ('Seguimiento','Conservar acuse y atender requerimientos. Un ZIP, un commit o una ficha de tienda no sustituyen la resolución del trámite.')
    ],[145,359])
    r.p('El nombre comercial y los logotipos requieren una revisión distinta de la documentación del programa. La disponibilidad del nombre Final Day no se comprobó. Los emblemas universitarios se utilizan en el documento académico y no se incorporan al empaque comercial.')
    r.p('La licencia del motor y las licencias de recursos ajenos siguen aplicando aunque el código propio se registre. Antes de vender el juego se revisarían permisos y atribuciones de la distribución final y los acuerdos correspondientes a sus contribuciones. Este análisis no atribuye derechos exclusivos sobre recursos de terceros.')

    r.page('Publicación y ficha de tienda simulada','IV  USUARIO DISTRIBUCIÓN Y LEGALIDAD')
    r.p('Se eligió itch.io como referencia para una ficha de distribución independiente. En esta entrega se prepara una simulación: no se afirma que exista una página comercial publicada ni que el juego haya sido aprobado por una tienda.')
    r.table(['Campo de publicación','Preparación del proyecto'],[
        ('Título y descripción','Final Day; expedición de supervivencia de un jugador al Bosque de Santa Lucía.'),
        ('Archivo y plataforma','ZIP completo del ejecutable Windows de 64 bits; instrucciones de extracción y controles.'),
        ('Imágenes y contenido','Capturas de esta candidata, icono propio y descripción ajustada a funciones realmente disponibles.'),
        ('Clasificación y avisos','Violencia estilizada, armas e infectados. Propuesta ESRB Teen únicamente académica; no mostrar sello de clasificación oficial.'),
        ('Créditos y asistencia','Contribuciones y recursos identificados; revisar y completar la declaración de IA aplicable en el formulario de la tienda.'),
        ('Modelo de distribución','Sin pagos ni monetización implementados; precio y publicación comercial pendientes de decisión.')
    ],[150,354])
    r.p('Las normas de itch.io piden representar el contenido con precisión y declarar los materiales producidos con IA según sus reglas. La ficha no prometerá multijugador, Android ni guardado de expediciones a mitad del recorrido. Se revisarán nuevamente las condiciones al publicar. [R5, R6]')
    r.p('Para una publicación real también quedarían pendientes revisión de nombre y marcas, compatibilidad en más equipos, versión final de licencias, atención de incidencias y resultados de QA. Una entrega universitaria funcional es una base de desarrollo; no certifica por sí sola viabilidad comercial.')

    r.page('Arte de empaque y material promocional','IV  USUARIO DISTRIBUCIÓN Y LEGALIDAD')
    r.image(ROOT/'Assets/FinalDay/Art/Branding/FinalDay-Icon.png','Figura 11. Icono de aplicación: refugio, señal de radio y siglas FD. Diseño geométrico propio.',maxheight=150)
    r.check(285)
    poster_y=r.y-270
    r.c.saveState()
    clip=r.c.beginPath(); clip.rect(54,poster_y,504,270); r.c.clipPath(clip,stroke=0,fill=0)
    r.c.drawImage(str(PICS/'03_tercera_persona.png'),54,poster_y-6.75,width=504,height=283.5)
    r.c.restoreState()
    r.c.setFillColor(INK); r.c.rect(54,poster_y,504,78,fill=1,stroke=0)
    r.c.setFillColor(colors.white); r.c.setFont('ArialBold',30); r.c.drawString(72,poster_y+42,'FINAL DAY')
    r.c.setFont('Arial',11); r.c.drawString(73,poster_y+20,'BOSQUE DE SANTA LUCÍA  /  WINDOWS  /  UN JUGADOR')
    r.y=poster_y-8
    r.p('Figura 12. Portada promocional simulada con una captura de la candidata y tipografía propia del empaque. No utiliza recursos visuales de otra franquicia.',CAP)
    r.p('Entra al pueblo abandonado. Encuentra lo necesario. Decide cuándo regresar. Una expedición de supervivencia con tres perspectivas, búsqueda contextual y progreso del refugio.')
    r.p('Windows de 64 bits · Un jugador · Teclado y ratón · '+VERSION+'. Material de ficha simulada. Contenido: violencia estilizada y criaturas mutantes. El empaque se presenta separado de la portada institucional del portafolio.')

    r.page('Conclusión y decisión de liberación')
    r.p('Final Day ya integra un recorrido de supervivencia que se puede iniciar, jugar, ganar o perder y repetir. La continuidad del refugio conecta inventario, fabricación y persistencia. El trabajo de cierre incorporó estados explícitos, una extracción física y controles de audio, además de corregir fallos que podían afectar la conservación de recursos.')
    r.p('La programación orientada a objetos tiene una aplicación concreta: interacciones derivadas de una clase abstracta, componentes de salud reutilizables, operaciones de mochila y un servicio de archivos verificable con datos temporales. La evidencia automatizada respalda reglas específicas; las capturas permiten revisar presentación e interfaz.')
    r.p('La versión 1.0.0 se libera como Master de Windows con aceptación de QA local. El informe declara la ausencia de beta externa y de pruebas en otro hardware; no se infieren opiniones de jugadores ni mínimos de rendimiento certificados. Android fue excluido por la última decisión de alcance. La publicación comercial sigue requiriendo su propia evaluación de compatibilidad, derechos y recepción del juego.')
    r.p('La siguiente decisión se tomará a partir de pruebas con personas: comprobar si explorar y regresar resulta comprensible e interesante, ajustar dificultad y legibilidad y cerrar los defectos observados. El multijugador con protección de bases desconectadas seguirá como una etapa distinta, con pruebas de red y reglas de servidor.')
    r.sub('Trazabilidad de los entregables')
    r.table(['Unidad / requisito','Evidencia incluida'],[('I Planeación y GDD','Ficha, reglas, historia, arte, guiones, ocho viñetas y cronograma por hitos.'),('II POO y funcionamiento','UML, estados, física, eventos, transacciones y pruebas automatizadas.'),('II QA','Casos, resultados, defectos, observación de rendimiento e instrumentos de beta.'),('III Distribución y usuario','Manual visual, instalación, licencias, análisis de publicación e icono.'),('Pendientes declarados','Beta externa, otro equipo y mínimos certificados.'),('Fuera del alcance','Android, por decisión del estudiante; entrega solo Windows.')],[170,334])

    r.page('Referencias')
    references=[
        ('R1','Unity Technologies. Documentación de Unity 6.0 y compilación.','https://docs.unity.com/en-us/engine/6000.0/manual/building-and-publishing'),
        ('R2','Unity Technologies. Player settings y asignación de iconos.','https://docs.unity.com/en-us/engine/6000.0/script-reference/unityeditor/playersettings/seticons'),
        ('R3','Unity Technologies. Unity Editor Software Terms.','https://unity.com/legal/editor-terms-of-service/software'),
        ('R4','Entertainment Software Rating Board. Ratings Guide.','https://www.esrb.org/ratings-guide/'),
        ('R5','itch.io. Your first itch.io page.','https://itch.io/docs/creators/getting-started.amp'),
        ('R6','itch.io. Content creator quality guidelines.','https://itch.io/docs/creators/quality-guidelines'),
        ('R7','Cámara de Diputados. Ley Federal del Derecho de Autor, texto vigente consultado, artículos 101 y 102.','https://www.diputados.gob.mx/LeyesBiblio/pdf_mov/Ley_Federal_del_Derecho_de_Autor.pdf'),
        ('R8','INDAUTOR. Formato RPDA-01 Solicitud de Registro de Obra.','https://www.indautor.gob.mx/servicios/documentos_registro/RPDA01.pdf'),
        ('R9','Gobierno de México. Registro de obra, homoclave INDAUTOR-01-001.','https://www.gob.mx/public/tramites/detalleTramite.xhtml?homoclave=INDAUTOR-01-001'),
    ]
    for ident,title,url in references:
        r.p('<b>'+ident+'</b> '+escape(title),after=4)
        r.p('<link href="'+url+'" color="#31565b">'+escape(url)+'</link>',SMALL,13)
    r.p('Consulta de fuentes oficiales: 29 de noviembre de 2026. Las condiciones de tienda y herramientas deben revalidarse cuando se realice una publicación comercial. No se incluyen citas extensas de las fuentes.',SMALL)
    r.sub('Fuentes primarias del proyecto')
    r.p('Scripts en Assets/FinalDay; notas históricas de Docs; fuentes de SourceArt; manifiesto y bloqueo de paquetes; resultados XML de Unity y compilación Windows. Las imágenes de inspección actuales se conservan en Docs/Reporte/Release con una nota de su método de captura.',SMALL)
    r.save(); return r.entries

pre=OUT/'_Medicion-portafolio.pdf'
entries=build(pre)
build(PDF,entries)
pre.unlink()
print(PDF)
print('Sections:',len(entries),'Tests:',tests.get('passed'))
