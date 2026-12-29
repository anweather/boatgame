# One sheet of a city of hulks (#1794), as sheet.py's of a land city: the plan with each row of ships and its reason, the table of its promises, eight views by noon and four at dusk: python3 hulks.py <folder> [--pictures]; writes sheet.jpg and plan.png (grey).
import json,sys,math,textwrap
from PIL import Image,ImageDraw,ImageFont
folder=sys.argv[1];pictures='--pictures' in sys.argv
c=json.load(open(folder+'/city.json'));t=json.load(open(folder+'/table.json'))
def font(s,bold=False):
    for f in ('/usr/share/fonts/truetype/dejavu/DejaVuSans%s.ttf'%('-Bold' if bold else ''),'arialbd.ttf' if bold else 'arial.ttf','/System/Library/Fonts/Supplemental/Arial.ttf'):
        try:return ImageFont.truetype(f,s)
        except OSError:pass
    return ImageFont.load_default(s)
W=1500;pts=[q for w in c['ways'] for q in w['line']]+[s['at'] for s in c['ships']]
mx=(min(p[0] for p in pts)+max(p[0] for p in pts))/2;my=(min(p[1] for p in pts)+max(p[1] for p in pts))/2
H=max(max(p[0] for p in pts)-min(p[0] for p in pts),max(p[1] for p in pts)-min(p[1] for p in pts))/2+20;S=W/(2*H)
paint=[(118,92,70),(138,150,112),(104,120,140),(150,112,84),(122,72,120),(84,122,128),(196,150,84),(170,80,60)]
tone={x['name']:paint[k%len(paint)] for k,x in enumerate(c['tiers'])};tone['the flagship']=(168,36,30);tone['the fire float']=(196,88,40)
P=lambda q:((q[0]-mx+H)*S,(my+H-q[1])*S)
def hull(s):
    f=(s['front'][0]/100,s['front'][1]/100);a=(f[1],-f[0]);x,z=s['at'];along,across=(f,a)
    long_,beam=s['deep'],s['wide'];bow=-1
    if s['kit']=='broadside house':along,across=(a,f);long_,beam=s['wide'],s['deep'];bow=1 if along[1]<0 else -1
    if s['kit']=='moored flagship':bow=1
    if s['kit'] in('turned loft',):return [P((x+across[0]*u*beam/2+along[0]*v*long_/2,z+across[1]*u*beam/2+along[1]*v*long_/2)) for u,v in((-1,-1),(1,-1),(1,1),(-1,1))]
    shape=[(-.38,-1),(.38,-1),(.5,-.5),(.5,.2),(.42,.55),(.22,.86),(0,1),(-.22,.86),(-.42,.55),(-.5,.2),(-.5,-.5)]
    if s['kit'] in('low half hull','cut hull works'):shape=[(-.5,-1),(.5,-1),(.5,0),(.36,.5),(0,1),(-.36,.5),(-.5,0)]
    return [P((x+across[0]*u*beam+along[0]*v*bow*long_/2,z+across[1]*u*beam+along[1]*v*bow*long_/2)) for u,v in shape]
def drawn(grey):
    im=Image.new('RGB',(W,W),'#b9b9b9' if grey else '#5f8ba5');d=ImageDraw.Draw(im,'RGBA')
    x0,z0,e,nx,nz=c['depthAt']
    for j in range(nz):
        for i in range(nx):
            v=c['depth'][j*nx+i];a,b=P((x0+i*e-e/2,z0+j*e+e/2));g=max(0,min(1,v/16))
            col=(226,226,226) if grey and v<0 else (int(196-46*g),)*3 if grey else (190,196,140) if v<0 else (int(142-70*g),int(182-68*g),int(196-48*g))
            d.rectangle([a,b,a+e*S+1,b+e*S+1],fill=col)
    way={'Quay':'#f0d79c','Street':'#fff3c8','Ring':'#f3c9b8','Row':'#e8e1cf','Squeeze':'#f3b264','Lane':'#ddd','Low':'#b9cfae','Fire':'#e08060'}
    for w in c['ways']:
        if w['kind'] in way:d.line([P(q) for q in w['line']],fill='#fff' if grey else way[w['kind']],width=max(2,int(2*w['half']*S)),joint='curve')
    for w in c['yards']:d.line([P(q) for q in w['line']],fill='#fff' if grey else {'Green':'#6f9a3c','Play':'#d8b0d0','Gardens':'#9dbb58'}[w['kind']],width=int(2*w['half']*S))
    for x,z,turn in c['boats']:
        a=math.radians(turn);u=(math.sin(a)*2.4,math.cos(a)*2.4);v=(math.cos(a)*.8,-math.sin(a)*.8)
        d.polygon([P((x+u[0],z+u[1])),P((x+v[0],z+v[1])),P((x-u[0],z-u[1])),P((x-v[0],z-v[1]))],fill='#666' if grey else '#e9dcc0',outline='#333')
    for s in c['ships']:
        d.polygon(hull(s),fill='#333' if grey else tone[s['tier']],outline='#111')
        if s['mast']>9:x,y=P(s['at']);d.ellipse([x-4,y-4,x+4,y+4],fill='#fff' if grey else '#f7ecd0',outline='#111')
    for w in c['ways']:
        if w['kind'] in('Door','Bridge','Gangway'):d.line([P(q) for q in w['line']],fill='#fff' if grey else '#ffd23c' if w['kind']!='Door' else '#fff',width=int(max(2,2*w['half']*S*.8)))
    L=50*S;d.line([(30,W-30),(30+L,W-30)],fill='#111',width=6);d.text((34,W-70),'50 m',font=font(26),fill='#111')
    if grey:return im
    for name,at in [(x['name'],None) for x in c['tiers']]:
        own=[s['at'] for s in c['ships'] if s['tier']==name]
        if not own:continue
        q=max(own,key=lambda p:p[0]);a,b=P((q[0]+9,sum(p[1] for p in own)/len(own)));d.text((min(a,W-230),b),name,font=font(20,True),fill=tone[name],anchor='lm',stroke_width=4,stroke_fill='#fffbe8')
    for w in c['yards']:a,b=P([(p+q)/2 for p,q in zip(*w['line'])]);d.text((a,b),w['name'],font=font(16,True),fill='#fff',anchor='mm',stroke_width=3,stroke_fill='#3c5a1c')
    for word,at in (('THE BASIN',c['basin']),('A SHIP LIES HERE',(c['berth'][0],c['berth'][1]+4))):a,b=P(at);d.text((a,b),word,font=font(19,True),fill='#fff',anchor='mm',stroke_width=3,stroke_fill='#234')
    def arrow(at,way,col,word):
        l=math.hypot(*way);u=(way[0]/l,way[1]/l);a,b=at,(at[0]+u[0]*110,at[1]-u[1]*110);d.line([a,b],fill=col,width=9)
        for s in(-1,1):d.line([b,(b[0]-u[0]*32+s*u[1]*20,b[1]+u[1]*32+s*u[0]*20)],fill=col,width=9)
        d.text((a[0]+16,a[1]+16),word,font=font(20,True),fill=col,stroke_width=3,stroke_fill='#fffbe8')
    arrow((90,W-250),(0,1),'#123f66','the swell');arrow((90,190),c['wind'],'#8a3a1a','the wind, and smoke')
    return im
drawn(True).save(folder+'/plan.png');plan=drawn(False);wide=W*2+20
text=Image.new('RGB',(W,W),'#fffbe8');d=ImageDraw.Draw(text);y=16
d.text((20,y),f"{t['name']}: a city of the kind \"{t['kind']}\", seed {t['seed']}",font=font(34,True),fill='#111');y+=56
def lines(s,x,size,col='#111',chars=112):
    global y
    for l in textwrap.wrap(s,chars):d.text((x,y),l,font=font(size),fill=col);y+=size+7
for x in [dict(name=p['name'],why=p['why']) for p in c['parts']]+c['tiers']:
    d.rectangle([20,y+3,42,y+25],fill=tone.get(x['name'],(150,150,150)),outline='#222');lines(f"{x['name']}: {x['why']}",54,21,'#111',116);y+=3
y+=16
for p in t['promises']:
    bad=len(p['wrong']);d.text((20,y),'ok' if not bad else str(bad),font=font(21,True),fill='#2a7a2a' if not bad else '#b02020');lines(f"{p['name']}: {p['found']}",70,21,'#111',112)
    for w in p['wrong'][:2]:lines('- '+w,92,17,'#b02020',134)
    if y>W-60:break
if not pictures:
    im=Image.new('RGB',(wide,W),'#fffbe8');im.paste(plan,(0,0));im.paste(text,(W+20,0));im.save(folder+'/sheet.jpg',quality=85);sys.exit()
names={'f1':'from a boat 300 m out','f2':'on the landing','f3':"the market on the flagship's deck",'f4':'the narrowest lane','f5':'where families live','f6':'first sight of the flagship','f7':'out over it, from her lookout','f8':'the basin'}
cells=[('noon',f'f{k}') for k in range(1,9)]+[('dusk',e) for e in ('f2','f3','f6','f8')];cw=(wide-20)//3;ch=cw*9//16
im=Image.new('RGB',(wide,W+20+(ch+10)*4),'#fffbe8');im.paste(plan,(0,0));im.paste(text,(W+20,0));d=ImageDraw.Draw(im)
for i,(when,e) in enumerate(cells):
    x,y=(i%3)*(cw+10),W+20+(i//3)*(ch+10);im.paste(Image.open(f'{folder}/{when}/{when}-{e}.png').convert('RGB').resize((cw,ch),Image.LANCZOS),(x,y));d.text((x+14,y+10),names[e]+(', at dusk' if when=='dusk' else ''),font=font(28),fill='#fff',stroke_width=3,stroke_fill='#111')
im.save(folder+'/sheet.jpg',quality=84)
