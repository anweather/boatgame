# The eight views of the two ways side by side: python3 pairs.py <today's folder> <fresh folder> <out.jpg> [title]
import sys
from PIL import Image,ImageDraw,ImageFont
a,b,out=sys.argv[1:4];W,H=800,450
names=['1 from a boat 300 m out','2 on the landing','3 the market','4 the narrowest lane','5 where families live','6 first sight of the great house','7 out over it, from the highest street','8 a street along the slope']
f=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf',20)
im=Image.new('RGB',(W*2+8,(H+6)*8+34),'#fffbe8');d=ImageDraw.Draw(im);d.text((10,6),"Today's way",font=f,fill='#111');d.text((W+18,6),'Land first',font=f,fill='#111')
for k in range(8):
    for x,(folder,pre) in enumerate(((a,'freshtoday'),(b,'fresh'))):
        im.paste(Image.open(f'{folder}/{pre}-f{k+1}.png').resize((W,H),Image.LANCZOS),(x*(W+8),34+k*(H+6)))
    d.text((12,40+k*(H+6)),names[k],font=f,fill='#fff',stroke_width=2,stroke_fill='#000')
im.save(out,quality=84)
