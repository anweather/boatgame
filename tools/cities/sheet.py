# One sheet of a made city (#1794): the plan with each district's reason, the table of its promises, eight views by noon and four at dusk: python3 sheet.py <folder> [--pictures]; writes sheet.jpg and plan.png, a grey plan with no colours or words, by which one kind is told from another.
import json,sys,textwrap,numpy as np
from PIL import Image,ImageDraw,ImageFont
folder=sys.argv[1];pictures='--pictures' in sys.argv
c=json.load(open(folder+'/city.json'));j=json.load(open(folder+'/step7.json'));t=json.load(open(folder+'/table.json'))
import os
up=json.load(open(folder+'/above.json')) if os.path.exists(folder+'/above.json') else None
def font(s,bold=False):
    for f in ('/usr/share/fonts/truetype/dejavu/DejaVuSans%s.ttf'%('-Bold' if bold else ''),'arialbd.ttf' if bold else 'arial.ttf','/System/Library/Fonts/Supplemental/Arial.ttf'):
        try:return ImageFont.truetype(f,s)
        except OSError:pass
    return ImageFont.load_default(s)
S=4;n=j['wide'];fx,fy=j['from'];g=np.fromfile(f'{folder}/ground7.f32','<f4').reshape(n,n)
pts=[q for w in j['ways'] for q in w['line'] if abs(q[0]-c['market'][0])<300 and abs(q[1]-c['market'][1])<300 and (w['kind']=='Lane' or any(abs(q[0]-p['at'][0])+abs(q[1]-p['at'][1])<60 for p in j['plots']))]
xs=[q[0] for q in pts]+[c['quay'][0]];ys=[q[1] for q in pts]+[c['quay'][1]]
mx,my=(min(xs)+max(xs))/2,(min(ys)+max(ys))/2;H=min(260,max(max(xs)-min(xs),max(ys)-min(ys))/2+25);W=1500;S=W/(2*H)
gy,gx=np.gradient(g,.5);k=np.array([-.5,.75,.45]);k/=np.linalg.norm(k);sh=np.clip((-gx*k[0]*1.3+k[1]-gy*k[2]*1.3)/np.sqrt(1+1.7*gx*gx+1.7*gy*gy),0,1)[...,None]
def ground(land,sea):
    rgb=np.where(g[...,None]>0,np.array(land)*(.4+.72*sh),np.array(sea)*np.clip(1+g[...,None]/14,.6,1))
    if c.get('creeks'):rgb=np.where((g[...,None]<=0)&(g[...,None]>-1.05),np.array([.8,.8,.8] if sea[0]==sea[2] else [.66,.68,.58])*(.55+.45*sh),rgb);lv=np.floor(np.maximum(g,-1)/2);e=(lv!=np.roll(lv,1,0))|(lv!=np.roll(lv,1,1));rgb[e&(g>0)]*=.92
    im=Image.fromarray((np.clip(rgb[::-1],0,1)*255).astype('uint8'))
    return im.transform((W,W),Image.AFFINE,(2/S,0,2*(mx-H-fx),0,2/S,2*((fy+(n-1)/2)-(my+H))),Image.BICUBIC)
def drawn(grey):
    im=ground([.88,.88,.88] if grey else [.72,.79,.55],[.66,.66,.66] if grey else [.5,.68,.8]);d=ImageDraw.Draw(im,'RGBA')
    P=lambda q:((q[0]-mx+H)*S,(my+H-q[1])*S)
    L=lambda l,w,col:d.line([P(q) for q in l],fill=col,width=max(1,int(w*S+.5)),joint='curve')
    for r in c['streams']:L(r['line'],max(2*r['half'],2),'#8a8a8a' if grey else '#3b7fb0')
    for w in j['ways']:L(w['line'],2*w['half']+.8,'#777' if grey else '#6b5a3a')
    for w in j['ways']:L(w['line'],2*w['half'],'#fff' if grey else '#fff0c0' if w['main'] else '#efe2b8' if w['kind']!='Lane' else '#ddd0a8')
    for w in j['courts']:
        if w['rim']:
            d.polygon([P(q) for q in w['rim']],fill='#fff' if grey else '#fff0c0',outline='#777')
            if w['pool']:d.polygon([P(q) for q in w['pool']],fill='#8a8a8a' if grey else '#6fa3bd',outline='#777')
            for t in w['treads']:L(t,.6,'#777')
            continue
        x,y=P(w['at']);r=w['radius']*S;d.ellipse([x-r,y-r,x+r,y+r],fill='#fff' if grey else '#fff0c0',outline='#777')
    for r in j['runs']:L(r['line'],.7,'#444')
    for a,b,r,far in j.get('stems',[]):
        x,y=P((a,b));far*=S;r=max(r*S,3);d.ellipse([x-far,y-far,x+far,y+far],fill=(90,90,90,46) if grey else (176,74,44,40),outline=(60,60,60,130) if grey else (150,50,30,130),width=2);d.ellipse([x-r,y-r,x+r,y+r],fill='#222' if grey else '#f6ead0',outline='#222',width=2)
    for f in j['feet']:x,y=P(f);r=1.3*S;d.ellipse([x-r,y-r,x+r,y+r],fill='#fff',outline='#222',width=3)
    paint={x['kind']:tuple(int(255*a) for a in x['paint']) for x in c['districts']}
    def near(at):return min(c['districts'],key=lambda x:(x['at'][0]-at[0])**2+(x['at'][1]-at[1])**2)['kind']
    for p in j['plots']:
        f=np.array(p['front'])/100;sd=np.array([f[1],-f[0]]);a=np.array(p['at']);w,dp=p['wide']/2,p['deep']/2
        d.polygon([P(a+sd*x*w+f*y*dp) for x,y in((-1,-1),(1,-1),(1,1),(-1,1))],fill='#333' if grey else paint.get(near(p['at']),(150,90,70)),outline='#111')
    if up:
        q=up['queen'];x,y=P(q);r=up['reach']*S;d.ellipse([x-r,y-r,x+r,y+r],outline='#111' if grey else '#7a1020',width=4)
        for a,b in up['spans']:d.line([P(a),P(b)],fill='#111' if grey else '#3a1c08',width=max(3,int(1.9*S)));d.line([P(a),P(b)],fill='#ddd' if grey else '#e8b070',width=max(1,int(.9*S)))
        for a,b,r,st,h in up['decks']:
            x,y=P((a,b));r*=S;d.ellipse([x-r,y-r,x+r,y+r],outline='#111' if grey else '#3a1c08',width=max(3,int(1.6*S)))
            if st:d.ellipse([x-r*.5,y-r*.5,x+r*.5,y+r*.5],fill='#111' if grey else '#ffd040',outline='#111')
        for q in up['rooms']:x,y=P(q);r=1.75*S;d.ellipse([x-r,y-r,x+r,y+r],fill='#666' if grey else '#c84a78',outline='#111')
    if grey:
        d.line([(30,W-30),(30+100*S,W-30)],fill='#111',width=6);d.text((34,W-76),'100 m',font=font(30),fill='#111');return im
    for q in j['corners']:
        x,y=P(q['at']);d.ellipse([x-6,y-6,x+6,y+6],fill={'well':'#29f','tree':'#2a2','shrine':'#b4b','shop':'#f80','view of the hall':'#ff0'}.get(q['reason'],'#fff'),outline='#222')
    kinds=[p['type'] for p in j['plots']];few={k for k in kinds if kinds.count(k)<8}
    for p in j['plots']:
        if p['type'] in few:d.text(P(p['at']),p['type'],font=font(15),fill='#fff',anchor='mm',stroke_width=2,stroke_fill='#222')
    for x in c['districts']:
        a,b=P(x['at']);d.text((a,b-24),x['kind'].upper(),font=font(22,True),fill=paint[x['kind']],anchor='mm',stroke_width=4,stroke_fill='#fffbe8')
    d.line([(30,W-30),(30+50*S,W-30)],fill='#111',width=4);d.text((34,W-58),'50 m',font=font(18),fill='#111')
    return im
drawn(True).save(folder+'/plan.png')
plan=drawn(False);wide=W*2+20
text=Image.new('RGB',(W,W),'#fffbe8');d=ImageDraw.Draw(text);y=16
d.text((20,y),f"{t['name']}: a town of the {t['kind'].split('-')[0]} city, island {t['seed']}" if t.get('town') else f"{t['name']}: a city of the kind \"{t['kind']}\", seed {t['seed']}",font=font(34,True),fill='#111');y+=56
def lines(s,x,size,col='#111',chars=112):
    global y
    for l in textwrap.wrap(s,chars):d.text((x,y),l,font=font(size),fill=col);y+=size+7
for x in c['districts']:
    d.rectangle([20,y+3,42,y+25],fill=tuple(int(255*a) for a in x['paint']),outline='#222');lines(f"{x['kind']}: {x['why']}",54,21,'#111',116);y+=3
y+=8
for w in c['ways']:lines(f"{w['name']}: {w['why']}",20,18,'#444',136)
y+=10
for p in t['promises']:
    bad=len(p['wrong']);d.text((20,y),'ok' if not bad else str(bad),font=font(21,True),fill='#2a7a2a' if not bad else '#b02020');lines(f"{p['name']}: {p['found']}",70,21,'#111',112)
    for w in p['wrong'][:2]:lines('- '+w,92,17,'#b02020',134)
    if y>W-60:break
if not pictures:
    im=Image.new('RGB',(wide,W),'#fffbe8');im.paste(plan,(0,0));im.paste(text,(W+20,0));im.save(folder+'/sheet.jpg',quality=85);sys.exit()
names={'f1':'from a boat 300 m out','f2':'on the landing','f3':'the market','f4':'the narrowest lane','f5':'where families live','f6':'first sight of the great house','f7':'out over it, from the highest street','f8':'a street along the slope'}
if t.get('pans'):names['f8']='a pan between four dikes'
if t.get('rock'):names.update({'f8':'a gallery over the drop','f9':'from a boat 100 m out','f0':'down over the rail of the highest gallery'})
if t.get('above'):names.update({'f9':'over a bridge from cap to cap','f0':"out from the queen's gallery"})
if t.get('town'):names.update({'f1':'first sight, from the road','f2':'where it came to be','f6':'its chief building','f9':'from above'})
cells=[('noon',f'f{k}') for k in range(1,10)]+[('dusk',e) for e in ('f1','f3','f5')] if t.get('town') else [('noon',f'f{k}') for k in range(1,9)]+[('dusk',e) for e in ('f2','f3','f5','f7')]+([('noon','f9'),('noon','f0'),('dusk','f1'),('dusk','f9')] if t.get('rock') or t.get('above') else []);cw=(wide-20)//3;ch=cw*9//16
im=Image.new('RGB',(wide,W+20+(ch+10)*((len(cells)+2)//3)),'#fffbe8');im.paste(plan,(0,0));im.paste(text,(W+20,0));d=ImageDraw.Draw(im)
for i,(when,e) in enumerate(cells):
    x,y=(i%3)*(cw+10),W+20+(i//3)*(ch+10);im.paste(Image.open(f'{folder}/{when}/{when}-{e}.png').convert('RGB').resize((cw,ch),Image.LANCZOS),(x,y));d.text((x+14,y+10),names[e]+(', at dusk' if when=='dusk' else ''),font=font(24),fill='#fff',stroke_width=3,stroke_fill='#000')
im.save(folder+'/sheet.jpg',quality=84)
