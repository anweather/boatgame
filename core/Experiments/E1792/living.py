# Paints the living land of an island from what `e1792 living` wrote: python3 living.py <folder> <out.png> [half width, m, round the quay]
import json,sys,numpy as np
from PIL import Image,ImageDraw,ImageFont
folder,out=sys.argv[1:3];zoom=float(sys.argv[3]) if len(sys.argv)>3 else 0
c=json.load(open(folder+'/living.json'));n=c['wide'];cell=c['cell'];fx,fy=c['from']
F=lambda k:np.fromfile(f'{folder}/{k}.f32','<f4').reshape(n,n)
h=F('worn');g=np.fromfile(folder+'/grows.u8','u1').reshape(n,n)
font=lambda s:ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf',s)
KIND={1:('strand',(.92,.86,.68)),2:('bare chalk',(.97,.97,.93)),3:('reed',(.28,.62,.62)),4:('meadow',(.72,.80,.42)),5:('scrub',(.66,.58,.30)),6:('wood',(.20,.42,.20))}
KINDS={'cone':('black sand','young lava','wet hollow','grass on old ash','fern','ohia wood'),'stilt':('beach','open mud','nipa','dry clearing','young mangroves','mangroves'),'salt':('beach','salt crust','glasswort','dry grass','saltbush','palms at a well'),'bone':('strand','blown sand','wet slack','rye','marram','air kelp'),'cliff':('strand','bare rock, birds','rushes','short turf','mallow','tussock and burrows'),'giant':('barnacle shore','warm bare hide','wet fold','weed','young thicket','thicket'),'caps':('lilac sand','rotten rock','wet hollow','open moss','little caps','under the great caps')}
WHOSE=[p.split('-')[0] for p in folder.split('/') if p.split('-')[0] in KINDS and '-' in p]
if WHOSE:KIND={i:(KINDS[WHOSE[-1]][i-1],KIND[i][1]) for i in KIND}
gy,gx=np.gradient(h,cell);k=np.array([-.5,.75,.45]);k/=np.linalg.norm(k)
s=np.clip((-gx*2*k[0]+k[1]-gy*2*k[2])/np.sqrt(1+4*gx*gx+4*gy*gy),0,1)[...,None]
def paint(rgb):
    rgb=rgb*(.5+.6*s);sea=np.array([.55,.72,.82])*np.clip(1+h[...,None]/22,.45,1)
    return np.where(h[...,None]>0,rgb,sea)
land=h>0;ys,xs=np.where(land);x0,x1,y0,y1=fx+xs.min()*cell-25,fx+xs.max()*cell+25,fy+ys.min()*cell-25,fy+ys.max()*cell+25
if zoom:qx,qy=c['quay'];x0,x1,y0,y1=qx-zoom,qx+zoom,qy-zoom*1.5,qy+zoom*.5
H=1500 if not zoom else 1300;K=H/(y1-y0);W=int((x1-x0)*K)
def view(rgb,W,H,K,smooth):
    im=Image.fromarray((np.clip(rgb[::-1],0,1)*255).astype('uint8'));top=fy+(n-1)*cell
    return im.transform((W,H),Image.AFFINE,(1/K/cell,0,(x0-fx)/cell,0,1/K/cell,(top-y1)/cell),Image.BICUBIC if smooth else Image.NEAREST)
rgb=np.zeros((n,n,3))
for i,(_,col) in KIND.items():rgb[g==i]=col
im=view(paint(rgb),W,H,K,False);d=ImageDraw.Draw(im);P=lambda q:((q[0]-x0)*K,(y1-q[1])*K)
for t in c['streams']:d.line([P(q) for q in t['line']],fill='#2f7fc0',width=max(3,int(2*t['half']*K)),joint='curve')
for t in c['tracks']:
    l=[P(q) for q in t['line']];w=2+min(4,t['trod'])
    d.line(l,fill='#3a2410',width=w+2,joint='curve');d.line(l,fill='#e8b070',width=w-1,joint='curve')
MARK={'Drink':('#1560d0','drinks'),'Graze':('#e8e020','grazes'),'Lie':('#b06030','lies up'),'Salt':('#60e0e0','licks salt'),'Warren':('#e07ab0','warren'),'Geese':('#ffffff','geese'),'Gulls':('#404040','gulls')}
for p in c['places']:
    x,y=P(p['at']);d.ellipse([x-7,y-7,x+7,y+7],fill=MARK[p['haunt']][0],outline='#111',width=2)
for i,t in enumerate(c['trees']):
    x,y=P(t['at']);r=max(9,t['crown']*K);d.ellipse([x-r,y-r,x+r,y+r],fill='#0c5a18',outline='#fff36a',width=3);d.text((x+r+3,y),str(i+1),font=font(24),fill='#fff',stroke_width=3,stroke_fill='#111',anchor='lm')
x,y=P(c['quay']);d.rectangle([x-6,y-6,x+6,y+6],fill='#d02020',outline='#fff')
side=560;full=Image.new('RGB',(W+side,H),'#fffbe8');full.paste(im,(0,0));d=ImageDraw.Draw(full);X=W+18;y=14
d.text((X,y),f"What grew before the city, seed {c['seed']}",font=font(22),fill='#111');y+=38
tot=land.sum()
for i,(nm,col) in KIND.items():
    d.rectangle([X,y+3,X+26,y+23],fill=tuple(int(a*255) for a in col),outline='#555');d.text((X+36,y),f"{nm}  {100*(g==i).sum()/tot:.0f}%",font=font(19),fill='#111');y+=29
y+=6
for nm,(col,t) in MARK.items():
    d.ellipse([X+5,y+4,X+21,y+20],fill=col,outline='#111',width=2);d.text((X+36,y),f"{t}  ({sum(p['haunt']==nm for p in c['places'])})",font=font(19),fill='#111');y+=29
d.line([X,y+12,X+26,y+12],fill='#3a2410',width=7);d.line([X,y+12,X+26,y+12],fill='#e8b070',width=4);d.text((X+36,y),'beaten track, broader where more tread it',font=font(19),fill='#111');y+=29
d.rectangle([X+6,y+5,X+18,y+17],fill='#d02020');d.text((X+36,y),'where the city will land',font=font(19),fill='#111');y+=40
d.text((X,y),'The great old things',font=font(20),fill='#111');y+=28
import textwrap
for i,t in enumerate(c['trees']):
    for j,l in enumerate(textwrap.wrap(t['why'],50)):
        d.text((X,y),(f'{i+1}. ' if j==0 else '    ')+l,font=font(16),fill='#111');y+=20
    y+=4
y+=8;S=170
for j,(k,t) in enumerate((('wet','water'),('soil','soil'),('sun','sun'),('salt','salt'),('herds','grazing'))):
    f=np.clip(F(k),0,1)[...,None];v=paint(f*np.array([.15,.3,.6])+(1-f)*np.array([.95,.93,.8]))
    sm=view(v,W,H,K,True);sm=sm.resize((int(S*W/H) if W<H else S,S if W<H else int(S*H/W)))
    xx=X+(j%3)*(S+8);yy=y+(j//3)*(S+26)
    if yy+S+20<H:full.paste(sm,(xx,yy+20));d.text((xx,yy),t,font=font(16),fill='#111')
full.save(out,quality=88)
