# Paints what `e1792 dirt-life` wrote: python3 dirtlife.py map <folder>/both <out.jpg> is the island with its dirt and its life; python3 dirtlife.py plans <folder> <out.jpg> [half width, m] the city's plan with life alone beside the plan with both
import json,sys,numpy as np
from PIL import Image,ImageDraw,ImageFont
what,folder,out=sys.argv[1:4];R=float(sys.argv[4]) if len(sys.argv)>4 else 330
font=lambda s:ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf',s)
KIND={1:('strand',(.92,.86,.68)),2:('bare chalk',(.97,.97,.93)),3:('reed',(.12,.62,.66)),4:('meadow',(.72,.80,.42)),5:('scrub',(.62,.56,.24)),6:('wood',(.20,.42,.20)),7:('kept bare by water',(.80,.72,.58))}
GRAVEL=np.array([.93,.62,.22]);MUD=np.array([.42,.27,.36])
def island(f):
    v=json.load(open(f+'/living.json'));n=v['wide'];h=np.fromfile(f+'/worn.f32','<f4').reshape(n,n);u=lambda k:np.fromfile(f'{f}/{k}.u8','u1').reshape(n,n)
    g=u('grows');gy,gx=np.gradient(h,v['cell']);k=np.array([-.5,.75,.45]);k/=np.linalg.norm(k);s=np.clip((-gx*2*k[0]+k[1]-gy*2*k[2])/np.sqrt(1+4*gx*gx+4*gy*gy),0,1)[...,None]
    rgb=np.zeros((n,n,3));rgb[:]=KIND[1][1]
    for i,(_,c) in KIND.items():rgb[g==i]=c
    sea=np.array([.55,.72,.82])*np.clip(1+h[...,None]/22,.45,1);yy,xx=np.indices((n,n))
    for col,name in ((GRAVEL,'stony'),(MUD,'muddy')):
        a=u(name)[...,None]/255;a=np.where(h[...,None]>0,a*np.where(((xx+yy)%3==0)[...,None],.85,.3),a*.5);rgb=rgb*(1-a)+col*a;sea=sea*(1-a)+col*a
    return v,h,g,np.where(h[...,None]>0,rgb*(.5+.6*s),sea)
def crop(v,rgb,x0,x1,y0,y1,W,H):
    n=v['wide'];c=v['cell'];fx,fy=v['from'];top=fy+(n-1)*c
    return Image.fromarray((np.clip(rgb[::-1],0,1)*255).astype('uint8')).transform((W,H),Image.AFFINE,((x1-x0)/W/c,0,(x0-fx)/c,0,(y1-y0)/H/c,(top-y1)/c),Image.NEAREST)
def marks(d,v,f,P,K):
    for t in v['streams']:d.line([P(q) for q in t['line']],fill='#2f7fc0',width=max(3,int(2*t['half']*K)),joint='curve')
    for t in v['tracks']:
        l=[P(q) for q in t['line']];d.line(l,fill='#3a2410',width=5,joint='curve');d.line(l,fill='#e8b070',width=3,joint='curve')
    for q in json.load(open(f+'/stones.json')):x,y=P(q);d.ellipse([x-4,y-4,x+4,y+4],fill='#b02020')
def oaks(d,v,P,K):
    for t in v['trees']:x,y=P(t['at']);r=max(8,t['crown']*K);d.ellipse([x-r,y-r,x+r,y+r],fill='#0c5a18',outline='#fff36a',width=3)
def map_():
    v,h,g,rgb=island(folder);ys,xs=np.where(h>0);c=v['cell'];fx,fy=v['from'];m=45
    x0,x1,y0,y1=fx+xs.min()*c-m,fx+xs.max()*c+m,fy+ys.min()*c-m,fy+ys.max()*c+m;H=1500;K=H/(y1-y0);W=int((x1-x0)*K)
    im=crop(v,rgb,x0,x1,y0,y1,W,H);d=ImageDraw.Draw(im);P=lambda q:((q[0]-x0)*K,(y1-q[1])*K);marks(d,v,folder,P,K);oaks(d,v,P,K)
    B={'Drink':('#1560d0','drink'),'Graze':('#e8e020','graze'),'Lie':('#b06030','lie up'),'Salt':('#60e0e0','lick salt'),'Warren':('#e07ab0','rabbits'),'Geese':('#ffffff','geese'),'Gulls':('#404040','gulls')}
    for p in v['places']:x,y=P(p['at']);d.ellipse([x-8,y-8,x+8,y+8],fill=B[p['haunt']][0],outline='#111',width=2)
    full=Image.new('RGB',(W+400,H),'#fffbe8');full.paste(im,(0,0));d=ImageDraw.Draw(full);X=W+20;y=20
    def key(col,t,round_=False):
        nonlocal y
        (d.ellipse if round_ else d.rectangle)([X,y,X+26,y+24],fill=col,outline='#555');d.text((X+38,y),t,font=font(20),fill='#111');y+=34
    d.text((X,y),'What the water left,\nand what grows on it',font=font(25),fill='#111');y+=84
    tot=(h>0).sum()
    for i,(nm,col) in KIND.items():key(tuple(int(a*255) for a in col),f'{nm}  {100*((g==i)&(h>0)).sum()/tot:.1f}%')
    y+=12;key(tuple(int(a*255) for a in GRAVEL),'gravel (striped over what grows)');key(tuple(int(a*255) for a in MUD),'mud (the same)');key('#b02020','boulders',True);key('#0c5a18','great old trees',True);y+=12
    for col,t in B.values():key(col,t,True)
    key('#e8b070','their tracks');full.save(out,quality=90)
def plan(f,title,mid):
    v,h,g,rgb=island(f);l=json.load(open(f+'/step7.json'));S=1150;K=S/2/R;x0,y1=mid[0]-R,mid[1]+R
    im=crop(v,rgb,x0,x0+2*R,y1-2*R,y1,S,S);d=ImageDraw.Draw(im);P=lambda q:((q[0]-x0)*K,(y1-q[1])*K);marks(d,v,f,P,K)
    for w in l['ways']:d.line([P(q) for q in w['line']],fill='#4a3a28',width=int((2*w['half']+1.6)*K+.5),joint='curve')
    for w in l['ways']:d.line([P(q) for q in w['line']],fill='#fff2c8' if w['main'] else '#e2cfa0',width=max(1,int(2*w['half']*K+.5)),joint='curve')
    for a in l['courts']:
        x,y=P(a['at']);r=a['radius']*K
        d.polygon([P(q) for q in a['rim']],fill='#fff2c8',outline='#4a3a28') if a['rim'] else d.ellipse([x-r,y-r,x+r,y+r],fill='#fff2c8',outline='#4a3a28')
    for p in l['plots']:
        a=np.array(p['front'])/100;b=np.array([a[1],-a[0]]);m=np.array(p['at']);home='house' in p['type'] or 'cottage' in p['type']
        d.polygon([P(m+b*i*p['wide']/2+a*j*p['deep']/2) for i,j in((1,1),(1,-1),(-1,-1),(-1,1))],fill='#b5533c' if home else '#6fae4f' if 'green' in p['type'] else '#5d4a78',outline='#2a1a14')
    for kd,x,y in json.load(open(f+'/lived.json'))['stood']:
        x,y=P((x,y));r,col={'Hawthorn':(2,'#3f6b2a'),'ShelfStump':(2.2,'#c98f55'),'Oak':(4,'#2f7a2f')}[kd];d.ellipse([x-r,y-r,x+r,y+r],fill=col)
    oaks(d,v,P,K);d.rectangle([0,0,S,38],fill='#fffbe8');d.text((10,7),title,font=font(21),fill='#111');return im
def plans():
    c=[json.load(open(f'{folder}/{k}/city.json')) for k in('life','both')];mid=[sum(q[i] for a in c for q in(a['quay'],a['market']))/4 for i in(0,1)]
    a,b=plan(folder+'/life','Life first alone',mid),plan(folder+'/both','Life first, on what the water left (gravel orange, mud violet)',mid)
    im=Image.new('RGB',(a.width*2+12,a.height),'#fffbe8');im.paste(a,(0,0));im.paste(b,(a.width+12,0));im.save(out,quality=90)
map_() if what=='map' else plans()
