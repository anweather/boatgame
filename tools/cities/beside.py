# Pictures two by two with a line over each pair, before on the left and now on the right (#1794): python3 beside.py <out.jpg> "<line>" <before.png> <now.png> ["<line>" <before.png> <now.png> ...]
import sys
from PIL import Image,ImageDraw,ImageFont
out,rest=sys.argv[1],sys.argv[2:];W,H,T=900,506,34
rows=[rest[k:k+3] for k in range(0,len(rest),3)]
try:f=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf',19)
except OSError:f=ImageFont.load_default(19)
im=Image.new('RGB',(W*2+8,(H+T)*len(rows)),'#fffbe8');d=ImageDraw.Draw(im)
for k,(line,before,now) in enumerate(rows):
    d.text((10,k*(H+T)+6),line,font=f,fill='#111')
    for x,p in enumerate((before,now)):im.paste(Image.open(p).convert('RGB').resize((W,H),Image.LANCZOS),(x*(W+8),k*(H+T)+T))
im.save(out,quality=84)
