# Paints steps 5 to 7 of a fresh city from above: python3 plan.py <folder> <out.png>
import json,sys,numpy as np
from PIL import Image,ImageDraw,ImageFont
folder,out=sys.argv[1:3];c=json.load(open(folder+'/city.json'))
font=lambda s:ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf',s)
S=3;H=210
def panel(step,name):
    j=json.load(open(f'{folder}/step{step}.json'));n=j['wide'];fx,fy=j['from'];g=np.fromfile(f'{folder}/ground{step}.f32','<f4').reshape(n,n)
    pts=[q for w in j['ways'] if w['name']!='Down Road' for q in w['line']];xs=[q[0] for q in pts];ys=[q[1] for q in pts]
    mx,my=(min(xs)+max(xs))/2,(min(ys)+max(ys))/2
    gy,gx=np.gradient(g,.5);k=np.array([-.5,.75,.45]);k/=np.linalg.norm(k);s=np.clip((-gx*k[0]*1.3+k[1]-gy*k[2]*1.3)/np.sqrt(1+1.7*gx*gx+1.7*gy*gy),0,1)[...,None]
    rgb=np.where(g[...,None]>0,np.array([.70,.78,.52])*(.4+.72*s),np.array([.5,.68,.8]))
    lv=np.floor(g/2);e=(lv!=np.roll(lv,1,0))|(lv!=np.roll(lv,1,1));rgb[e&(g>0)]*=.92
    im=Image.fromarray((np.clip(rgb[::-1],0,1)*255).astype('uint8'));W=2*H*S
    im=im.transform((W,W),Image.AFFINE,(2/S,0,2*(mx-H-fx),0,2/S,2*((fy+(n-1)/2)-(my+H))),Image.BICUBIC);d=ImageDraw.Draw(im)
    P=lambda q:((q[0]-mx+H)*S,(my+H-q[1])*S)
    L=lambda l,w,col:d.line([P(q) for q in l],fill=col,width=max(1,int(w*S+.5)),joint='curve')
    for r in c['streams']:L(r['line'],max(2*r['half'],2),'#3b7fb0')
    for w in j['ways']:L(w['line'],2*w['half']+.8,'#6b5a3a')
    for w in j['ways']:L(w['line'],2*w['half'],'#fff0c0' if w['main'] else '#efe2b8' if w['kind']!='Lane' else '#ddd0a8')
    for w in j['courts']:
        x,y=P(w['at']);r=w['radius']*S;d.ellipse([x-r,y-r,x+r,y+r],fill='#fff0c0',outline='#6b5a3a')
    for r in j['runs']:L(r['line'],1.1,'#222' if not r['face'] else '#c33')
    col={'flint house':'#a65a48','lean-to cottage':'#8f8263','wool hall':'#7a4a99','play green':'#5fc04a'}
    for p in j['plots']:
        f=np.array(p['front'])/100;sd=np.array([f[1],-f[0]]);a=np.array(p['at']);w,dp=p['wide']/2,p['deep']/2
        d.polygon([P(a+sd*x*w+f*y*dp) for x,y in((-1,-1),(1,-1),(1,1),(-1,1))],fill=col.get(p['type'],'#3f6f8f'),outline='#221')
        if p['type'] not in('flint house','lean-to cottage'):d.text(P(a),p['type'],font=font(13),fill='#fff',anchor='mm',stroke_width=2,stroke_fill='#222')
    rc={'well':'#29f','tree':'#2a2','shrine':'#b4b','shop':'#f80','view of the hall':'#ff0'}
    for q in j['corners']:
        x,y=P(q['at']);d.ellipse([x-6,y-6,x+6,y+6],fill=rc.get(q['reason'],'#fff'),outline='#222')
    for q in j['ends']:d.text(P(q['at']),q['reason'],font=font(14),fill='#a00',anchor='mm',stroke_width=2,stroke_fill='#fff')
    d.rectangle([0,0,W,30],fill='#fffbe8');d.text((8,5),name,font=font(18),fill='#111');return im
ps=[panel('5','5  Levelled ground: black walls, red cuts'),panel('6','6  Side streets; blue wells, green trees, purple shrines, orange benches, yellow views'),panel('7','7  Plots and houses')]
im=Image.new('RGB',(sum(p.width for p in ps)+20,ps[0].height),'white');x=0
for p in ps:im.paste(p,(x,0));x+=p.width+10
im.save(out);ps[2].save(out.replace('.png','-7.png'))
