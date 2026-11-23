import json, os, sys
from PIL import Image
S = sys.argv[1]
def luma(c): return 0.2126*c[0]+0.7152*c[1]+0.0722*c[2]
def rows(im):
    w,h=im.size; px=im.load(); out=[]
    for y in range(h):
        v=sorted(luma(px[x,y]) for x in range(0,w,4)); out.append(v[len(v)//2])
    return out
def band(r, line, per, a, b):
    ys=[int(line+d*per) for d in (a,b)]; lo,hi=min(ys),max(ys)
    v=r[max(lo,0):min(hi,len(r)-1)+1]; return sum(v)/len(v) if v else float('nan')
names={0:'drawn',1:'water x (1-mirror)',2:'sky x mirror',3:'sky mirrored (all)',4:'foam x its light',5:'before the air',6:'the air added',7:'mirror share x255'}
views=None
for k in range(8):
    d=os.path.join(S,f'term-{k}')
    if not os.path.exists(os.path.join(d,'pictures.json')): continue
    for p in json.load(open(os.path.join(d,'pictures.json'))):
        im=Image.open(os.path.join(d,p['file'])).convert('RGB'); h=im.size[1]; per=h/p['fov']; line=p['rows'][1]*h
        r=rows(im)
        sky=band(r,line,per,-1.5,-0.5); sea=band(r,line,per,0.5,1.5); up=band(r,line,per,-10.5,-9.5)
        print(f"{p['name']:14} {names[k]:20} sky over the line {sky:6.1f}  sea under it {sea:6.1f}  sky 10 up {up:6.1f}")
