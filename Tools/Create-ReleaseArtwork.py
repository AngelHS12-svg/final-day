"""Create original geometric branding for Final Day, without external artwork."""
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont

ROOT = Path(__file__).resolve().parents[1]
DEST = ROOT / 'Assets/FinalDay/Art/Branding'
DEST.mkdir(parents=True, exist_ok=True)
size = 1024
image = Image.new('RGB', (size, size), '#132b27')
d = ImageDraw.Draw(image)
d.polygon([(0,650),(200,410),(380,600),(650,260),(1024,630),(1024,1024),(0,1024)], fill='#24483b')
d.ellipse((160,210,870,920), fill='#192e27', outline='#b7d96c', width=18)
d.polygon([(250,570),(505,350),(765,570)], fill='#d49652')
d.rectangle((305,565,710,825), fill='#dfc7a0')
d.rectangle((450,625,565,825), fill='#18342e')
d.rectangle((585,630,660,710), fill='#17332f')
d.line((605,280,695,130), fill='#b7d96c', width=14)
d.arc((585,90,880,390), 265, 355, fill='#b7d96c', width=15)
d.arc((615,140,830,360), 265, 355, fill='#b7d96c', width=12)
font = ImageFont.truetype('C:/Windows/Fonts/arialbd.ttf', 120)
d.text((510,850), 'FD', fill='#e4efc3', font=font, anchor='mm')
image.resize((512,512), Image.Resampling.LANCZOS).save(DEST / 'FinalDay-Icon.png')
# The SVG is the editable, code-native source for the geometric composition.
(DEST / 'FinalDay-Icon.svg').write_text('''<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1024 1024">
<rect width="1024" height="1024" fill="#132b27"/>
<path d="M0 650L200 410 380 600 650 260 1024 630V1024H0Z" fill="#24483b"/>
<circle cx="515" cy="565" r="355" fill="#192e27" stroke="#b7d96c" stroke-width="18"/>
<path d="M250 570L505 350 765 570Z" fill="#d49652"/>
<path d="M305 565H710V825H305Z" fill="#dfc7a0"/>
<path d="M450 625H565V825H450ZM585 630H660V710H585Z" fill="#18342e"/>
<path d="M605 280L695 130M735 90Q890 170 880 310M730 145Q835 205 830 300" fill="none" stroke="#b7d96c" stroke-width="14"/>
<text x="510" y="890" text-anchor="middle" font-family="Arial" font-weight="bold" font-size="120" fill="#e4efc3">FD</text></svg>''', encoding='utf-8')
print(DEST / 'FinalDay-Icon.png')
