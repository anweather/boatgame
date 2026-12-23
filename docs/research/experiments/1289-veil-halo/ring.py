# How far the high veil's ring stands out in a drawn picture (experiment #1289): the ring's brightest level with the light against 19 and 28 degrees from it, in steps of 255, from the shader's pictures and from the plain sums' beside them. Usage: python3 ring.py <pictures> <scenes>.
import numpy as np,math
from PIL import Image
import sys
P,Q=sys.argv[1:3]
W=np.array([.2126,.7152,.0722])
def view(px,py,w,h,up,pitch,fov=60):
    t=math.tan(math.radians(fov/2)); x=((px+.5)/w*2-1)*t*w/h; y=(1-(py+.5)/h*2)*t
    p=math.radians(pitch); f=np.array([0,math.sin(p),math.cos(p)]); u=np.array([0,math.cos(p),-math.sin(p)])
    d=f[None,None]+x[...,None]*np.array([1,0,0])+y[...,None]*u
    return d/np.linalg.norm(d,axis=2,keepdims=True)
def go(path,up,pitch):
    a=np.asarray(Image.open(path).convert('RGB')).astype(float)@W; h,w=a.shape
    px,py=np.meshgrid(np.arange(w),np.arange(h)); d=view(px,py,w,h,up,pitch)
    s=np.array([0,math.sin(math.radians(up)),math.cos(math.radians(up))])
    ang=np.degrees(np.arccos(np.clip(d@s,-1,1))); el=np.degrees(np.arcsin(d[...,1])); m=abs(el-up)<4
    g=lambda c,r=.4: np.median(a[m&(abs(ang-c)<r)])
    pk=max(g(c,.25) for c in np.arange(21,25,.25))
    return pk-g(19),pk-g(28)
for n,up,pi in [('sun-60',60,60),('sun-30',30,30),('sun-10',10,15),('full-moon-30',30,30)]:
    for t in ['a-today','b-trial']:
        r=go(f'{P}/1289-{n}-{t}.png',up,pi); q=go(f'{Q}/1289-{n}-{t}-sums.png',up,pi)
        print(n,t,'shader in/out %.1f %.1f'%r,'sums %.1f %.1f'%q)
