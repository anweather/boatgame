# Today's way and land first side by side at eye height, eight pairs, from what `make-city.mjs <recipe> --today` drew: python3 pairs.py <folder> <out.jpg>
import sys
from PIL import Image,ImageDraw,ImageFont
folder,out=sys.argv[1:3];W,H=800,450
names=['from a boat 300 m out','on the landing','the market','the narrowest lane','where families live','first sight of the great house','out over it, from the highest street','a street along the slope']
t=__import__('json').load(open(f'{folder}/table.json'));afloat='swell' in t
if t.get('pans'):names[7]='a pan between four dikes'
if t.get('rock'):names[7]='a gallery over the drop'
if afloat:names[2:]=['the market','the narrowest lane','where families live','first sight of the great ship','out over it','a street (today), the basin (now)']
try:f=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf',20)
except OSError:f=ImageFont.load_default(20)
im=Image.new('RGB',(W*2+8,(H+6)*8+34),'#fffbe8');d=ImageDraw.Draw(im);d.text((10,6),"Today's city of hulks, at its own island" if afloat else "Today's way",font=f,fill='#111');d.text((W+18,6),'Water first, from its recipe' if afloat else 'Land first, from its recipe',font=f,fill='#111')
for k in range(8):
    for x,name in enumerate(('today','noon')):im.paste(Image.open(f'{folder}/{name}/{name}-f{k+1}.png').convert('RGB').resize((W,H),Image.LANCZOS),(x*(W+8),34+k*(H+6)))
    d.text((12,40+k*(H+6)),names[k],font=f,fill='#fff',stroke_width=2,stroke_fill='#000')
im.save(out,quality=82)
