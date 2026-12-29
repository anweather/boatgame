# Paints the chalk city laid without its island's life and with it, side by side, from what `e1792 life-pair` wrote: python3 lifepair.py <folder> <out.jpg> [half width, m]
import json,sys,numpy as np
from PIL import Image,ImageDraw,ImageFont
folder,out=sys.argv[1:3];R=float(sys.argv[3]) if len(sys.argv)>3 else 260
font=lambda s:ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf',s)
KIND={1:(.92,.86,.68),2:(.97,.97,.93),3:(.28,.62,.62),4:(.72,.80,.42),5:(.66,.58,.30),6:(.20,.42,.20)}
def one(name,title,mid):
    f=f'{folder}/{name}';c=json.load(open(f+'/city.json'));l=json.load(open(f+'/step7.json'));v=json.load(open(f+'/living.json'))
    n=c['wide'];cell=c['cell'];fx,fy=c['from'];h=np.fromfile(f+'/worn.f32','<f4').reshape(n,n);g=np.fromfile(f+'/grows.u8','u1').reshape(n,n)
    gy,gx=np.gradient(h,cell);k=np.array([-.5,.75,.45]);k/=np.linalg.norm(k);s=np.clip((-gx*2*k[0]+k[1]-gy*2*k[2])/np.sqrt(1+4*gx*gx+4*gy*gy),0,1)[...,None]
    rgb=np.zeros((n,n,3))
    rgb[:]=KIND[1]
    for i,col in KIND.items():rgb[g==i]=col
    if name=='now':
        lf=np.fromfile(f+'/left.u8','u1').reshape(n,n)[...,None]/255;cutc=np.where(np.isin(g,(5,6))[...,None],rgb*lf+np.array(KIND[4])*(1-lf),rgb);rgb=cutc
    rgb=rgb*(.5+.6*s);rgb=np.where(h[...,None]>0,rgb,np.array([.55,.72,.82])*np.clip(1+h[...,None]/22,.45,1))
    if mid is None:q,m=c['quay'],c['market'];mid=[(q[0]*.3+m[0]*.7),(q[1]*.3+m[1]*.7)]
    S=1150;K=S/(2*R);x0,y1=mid[0]-R,mid[1]+R;top=fy+(n-1)*cell
    im=Image.fromarray((np.clip(rgb[::-1],0,1)*255).astype('uint8')).transform((S,S),Image.AFFINE,(1/K/cell,0,(x0-fx)/cell,0,1/K/cell,(top-y1)/cell),Image.NEAREST)
    L=None
    if name=='now':L=json.load(open(f+'/lived.json'))
    d=ImageDraw.Draw(im);P=lambda q:((q[0]-x0)*K,(y1-q[1])*K)
    line=lambda pts,w,col:d.line([P(q) for q in pts],fill=col,width=max(1,int(w*K+.5)),joint='curve')
    for t in c['streams']:line(t['line'],max(2*t['half'],2.4),'#2f7fc0')
    for t in ([{'line':q} for q in L['tracks']] if L else v['tracks']):line(t['line'],2.6,'#3a2410');line(t['line'],1.6,'#e8b070')
    for w in l['ways']:line(w['line'],2*w['half']+1.6,'#4a3a28')
    for w in l['ways']:line(w['line'],2*w['half'],'#fff2c8' if w['main'] else '#e2cfa0')
    for a in l['courts']:
        x,y=P(a['at']);r=a['radius']*K
        if a['rim']:d.polygon([P(q) for q in a['rim']],fill='#fff2c8',outline='#4a3a28')
        else:d.ellipse([x-r,y-r,x+r,y+r],fill='#fff2c8',outline='#4a3a28')
    for p in l['plots']:
        a=np.array(p['front'])/100;b=np.array([a[1],-a[0]]);m=np.array(p['at'])
        d.polygon([P(m+b*i*p['wide']/2+a*j*p['deep']/2) for i,j in((1,1),(1,-1),(-1,-1),(-1,1))],fill='#b5533c' if 'house' in p['type'] or 'cottage' in p['type'] else '#6fae4f' if 'green' in p['type'] else '#5d4a78',outline='#2a1a14')
    for t in v['trees']:
        x,y=P(t['at']);r=t['crown']*K*.8;d.ellipse([x-r,y-r,x+r,y+r],outline='#fff36a',width=4);d.ellipse([x-5,y-5,x+5,y+5],fill='#0c5a18',outline='#fff36a')
    if L:
        for kd,x,y in L['stood']:
            x,y=P((x,y));r,col={'Hawthorn':(2.2,'#3f6b2a'),'ShelfStump':(2.4,'#c98f55'),'Oak':(4.5,'#2f7a2f')}[kd];d.ellipse([x-r,y-r,x+r,y+r],fill=col)
    for w in l['ways']:
        if w['main']:
            q=w['line'][len(w['line'])//2];x,y=P(q);d.text((x,y),w['name'],font=font(16),fill='#111',stroke_width=3,stroke_fill='#fffbe8',anchor='mm')
    d.rectangle([0,0,S,36],fill='#fffbe8');d.text((10,7),title,font=font(20),fill='#111')
    return im,mid
a,mid=one('was',"Today's plan (over what would have grown there)",None);b,_=one('now','With life first: the city reads it',mid)
im=Image.new('RGB',(a.width*2+12,a.height),'#fffbe8');im.paste(a,(0,0));im.paste(b,(a.width+12,0));im.save(out,quality=88)
