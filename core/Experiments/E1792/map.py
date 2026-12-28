# Paints a fresh city's steps from what `e1792 map` wrote: python3 map.py <folder> <out.png>
import json,sys,numpy as np
from PIL import Image,ImageDraw,ImageFont
folder,out=sys.argv[1:3]
c=json.load(open(folder+'/city.json'));n=c['wide'];cell=c['cell'];fx,fy=c['from']
F=lambda k:np.fromfile(f'{folder}/{k}.f32','<f4').reshape(n,n)
worn=F('worn')
font=lambda s:ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf',s)
def shade(h):
    gy,gx=np.gradient(h,cell);k=np.array([-.5,.75,.45]);k/=np.linalg.norm(k)
    return np.clip((-gx*2*k[0]+k[1]-gy*2*k[2])/np.sqrt(1+4*gx*gx+4*gy*gy),0,1)
def base(h,tint=None,plain=False):
    s=shade(h)[...,None];land=np.array([.80,.83,.70]) if plain else np.array([.62,.72,.44])
    rgb=np.where(h[...,None]>0,land,np.array([.55,.72,.82])*np.clip(1+h[...,None]/22,.45,1))
    if tint is not None:
        a=tint[...,3:];rgb=rgb*(1-a)+tint[...,:3]*a
    rgb=np.where(h[...,None]>0,rgb*(.42+.68*s),rgb)
    if not plain:
        pass
    lv=np.floor(h/5);e=(lv!=np.roll(lv,1,0))|(lv!=np.roll(lv,1,1));rgb[e&(h>0)]*=.86
    return rgb
class View:
    def __init__(s,rgb,mid=None,half=None,size=900):
        mid=mid or [0,0];half=half or -fx
        s.k=size/(2*half);s.x0=mid[0]-half;s.y1=mid[1]+half
        im=Image.fromarray((np.clip(rgb[::-1],0,1)*255).astype('uint8'))
        px=lambda x:(x-fx)/cell
        y1=fy+(n-1)*cell
        s.im=im.transform((size,size),Image.AFFINE,(2*half/cell/size,0,px(s.x0),0,2*half/cell/size,(y1-s.y1)/cell),Image.BICUBIC)
        s.d=ImageDraw.Draw(s.im)
    def p(s,q):return ((q[0]-s.x0)*s.k,(s.y1-q[1])*s.k)
    def line(s,l,w,col):s.d.line([s.p(q) for q in l],fill=col,width=max(1,int(w*s.k+.5)),joint='curve')
    def dot(s,q,r,col):
        x,y=s.p(q);s.d.ellipse([x-r,y-r,x+r,y+r],fill=col,outline='#222')
    def text(s,q,t,sz=17,col='#111',anchor='mm'):
        x,y=s.p(q);s.d.text((x,y),t,font=font(sz),fill=col,stroke_width=3,stroke_fill='#fffbe8',anchor=anchor)
def streams(v):
    for s in c['streams']:v.line(s['line'],max(2*s['half'],2.2),'#3b7fb0')
def title(v,t):
    v.d.rectangle([0,0,v.im.width,34],fill='#fffbe8');v.d.text((10,6),t,font=font(19),fill='#111')
q,m=c['quay'],c['market'];mid=[(q[0]*.35+m[0]*.65),(q[1]*.35+m[1]*.65)];H=330
panels=[]
v=View(base(F('hills')));title(v,'1a  The hills as made');panels.append(v)
v=View(base(worn));streams(v);title(v,'1b  After 25,000 years of water');panels.append(v)
sl=F('slope');t=np.zeros((n,n,4));t[...,3]=.75
t[...,:3]=np.where((sl<.1)[...,None],[.55,.8,.45],np.where((sl<.2)[...,None],[.93,.86,.5],np.where((sl<.32)[...,None],[.92,.62,.35],[.75,.3,.25])))
v=View(base(worn,t),mid,H);streams(v);title(v,'2a  Slope: green level, yellow, orange, red too steep');panels.append(v)
t=np.zeros((n,n,4));fl=F('flood')>.5;t[fl]=[.25,.5,.85,.75];r=F('ridge');t[(r>2.2)&~fl]=[.6,.4,.25,.6];sh=F('shelter');t[(sh>.4)&~fl&(r<=2.2)]=[.45,.75,.5,.55]
v=View(base(worn,t,True),mid,H);streams(v)
for s in c['springs']:v.dot(s,6,'#7fe0ff')
w=c['wind'];a=[mid[0]+w[0]*290,mid[1]+w[1]*290];b=[mid[0]+w[0]*230,mid[1]+w[1]*230];v.line([a,b],3,'#a22');v.dot(b,7,'#a22');v.text(a,'wind from here',15)
title(v,'2b  Blue floods, brown ridges, green lee, dots springs');panels.append(v)
ow=F('owner').astype(int);t=np.zeros((n,n,4))
for i,d in enumerate(c['districts']):t[ow==i]=d['paint']+[.72]
v=View(base(worn,t,True),mid,H);streams(v)
for d in c['districts']:v.text(d['at'],d['kind'])
title(v,'3  Districts, each for a reason');panels.append(v)
t[...,3]*=.55
v=View(base(worn,t,True),mid,H);streams(v)
for w in c['ways']:v.line(w['line'],2*w['half']+2,'#5a4a30')
for w in c['ways']:v.line(w['line'],2*w['half'],'#fff2c8' if w['main'] else '#e8d6a8')
for b in c['bridges']:v.line(b,9,'#7a4a20')
for k,nm in(('quay','quay'),('market','market'),('great','great house'),('works','works'),('ford','ford')):v.dot(c[k],7,'#d33');v.text([c[k][0],c[k][1]+16],nm,15)
title(v,'4  Main ways, the easiest for feet and carts');panels.append(v)
W=900;im=Image.new('RGB',(W*3+20,W*2+10+330),'#fffbe8')
for i,p in enumerate(panels):im.paste(p.im,((i%3)*(W+10),(i//3)*(W+10)))
d=ImageDraw.Draw(im);y=W*2+22;d.text((14,y),f"Seed {c['seed']}: why each lies where it does",font=font(24),fill='#111');y+=36
for k,x in enumerate(c['districts']):
    d.rectangle([14,y+4,34,y+22],fill=tuple(int(255*a) for a in x['paint']));d.text((42,y),f"{x['kind']}: {x['why']}",font=font(19),fill='#111');y+=27
y=W*2+58
for w in c['ways']:d.text((1700,y),f"{w['name']}: {w['why']}",font=font(19),fill='#111');y+=27
im.save(out)
