import bpy,numpy as np
from fig import *;from hair import *;import mh
mh_BODY=BODY;mh_BE=BE
SKIN={'male':np.array([.60,.405,.285]),'female':np.array([.635,.435,.31])}
def front_roots(V,B,m,n,rng): return roots(V,B,np.where(m<.10,m,-1),n,0,rng)
def dmask(*paths):
    m=np.zeros(len(mh.V0))
    for p in paths:
        i,d=mh.target(p);l=np.linalg.norm(d,axis=1);m[i]=np.maximum(m[i],l/l.max())
    return m
LIPS=np.maximum(dmask('mouth/mouth-lowerlip-volume-incr'),dmask('mouth/mouth-upperlip-volume-incr'))
CHEEK=dmask('cheek/l-cheek-volume-incr','cheek/r-cheek-volume-incr');NOSE=dmask('nose/nose-volume-incr');FACE=mh.W0[:,mh.BN.index('head')]
class Mapped(Skin):
    def __init__(s,V,F,W,O):
        T=[tuple(t) for t in tris(F)];super().__init__(V,T);s.W=W;s.O=O;s.T=np.array(T)
    def bary(s,p):
        q,n,i,d=s.near(p);a,b,c=s.V[s.T[i]];M=np.c_[b-a,c-a];r=np.linalg.lstsq(M,q-a,rcond=None)[0];w=np.array([1-r.sum(),r[0],r[1]]);return s.T[i],np.clip(w,0,1)/np.clip(w,0,1).sum()
    def lookup(s,P,*arrs):
        o=[np.zeros((len(P),)+a.shape[1:]) for a in arrs]
        for k,p in enumerate(P):
            t,w=s.bary(p)
            for a,b in zip(arrs,o): b[k]=np.tensordot(w,a[t],1)
        return o
    def dress(s,part,one=False):
        part.W,part.O=s.lookup(part.V,s.W,s.O);return part
def decimate(V,F,ratio,vg=None,planar=None):
    me=bpy.data.meshes.new('d');me.from_pydata([tuple(v) for v in V],[],[tuple(f) for f in F]);o=bpy.data.objects.new('d',me);bpy.context.scene.collection.objects.link(o)
    m=o.modifiers.new('d','DECIMATE');m.ratio=ratio;m.use_symmetry=True;m.symmetry_axis='X';m.use_collapse_triangulate=True
    if vg is not None:
        g=o.vertex_groups.new(name='g')
        for i,x in enumerate(vg):
            if x>0: g.add([i],float(min(x,1)),'REPLACE')
        m.vertex_group='g';m.vertex_group_factor=1.
    dg=bpy.context.evaluated_depsgraph_get();e=o.evaluated_get(dg).to_mesh();VV=np.array([v.co[:] for v in e.vertices]);FF=[tuple(p.vertices) for p in e.polygons];bpy.data.objects.remove(o);return VV,FF
def thin(full,V,B,plan):
    X,F=compact(V,B)[:2];at=None
    for mask,keep in plan:
        if keep>=1: continue
        g=(full.lookup(X,mask[:,None])[0][:,0]>.5)*1.;T=tris(F);share=(g[T]>0).all(1).mean()
        if share>0: X,F=decimate(X,F,1-(1-keep)*share,g)
    return X,F,at
def paint(V,sex,fr,lip=.5,blush=.25,lid=1.,tone=1.):
    s=SKIN[sex]*tone;C=np.tile(s,(len(V),1));mix=lambda m,c: C*(1-m[:,None])+np.array(c)*m[:,None]
    C=mix(np.clip(CHEEK*1.1,0,1)*blush+NOSE*blush*.6,s*[1.06,.80,.74]);C=mix(smooth(.12,.5,LIPS)*lip,s*[.93,.62,.60])
    for c,r in fr['eyes']:
        d=np.linalg.norm(V-c,axis=1);C=mix((1-smooth(r*1.03,r*1.16,d))*lid*np.where(V[:,2]>c[2]-.1*r,1,.45),s*.22);C=mix((1-smooth(r*1.1,r*1.9,d))*.16,s*.7)
    return C
ST={}
ST['D']=dict(
 male=dict(person=dict(muscle=.55,weight=.45,race=(.4,.3,.3)),height=1.76,head=(1.10,1.08,1.05),hand=1.12,foot=1.05,det={'head/head-round':.25,'chin/chin-width-incr':.25,'neck/neck-scale-horiz-decr':.3,'expression/units/african/eye-#-opened-up':1.,'eyes/*-eye-height2-incr':.5,'nose/nose-scale-vert-incr':.2,'eyes/*-eye-scale-incr':.55,'nose/nose-width3-incr':.2,'mouth/mouth-scale-horiz-incr':.2,'mouth/mouth-angles-up':.3}),
 female=dict(person=dict(muscle=.45,weight=.45,race=(.35,.35,.3)),height=1.63,head=(1.10,1.10,1.06),hand=1.10,foot=1.03,det={'head/head-oval':.4,'expression/units/african/eye-#-opened-up':.9,'eyes/*-eye-height2-incr':.5,'eyes/*-eye-scale-incr':.8,'mouth/mouth-angles-up':.35,'chin/chin-triangle':.2,'nose/nose-scale-vert-decr':.2}))
ST['E']=dict(
 male=dict(person=dict(muscle=.4,weight=.62,race=(.35,.4,.25)),height=1.70,head=(1.22,1.20,1.16),hand=1.14,foot=1.12,det={'head/head-round':.7,'nose/nose-scale-depth-decr':.5,'nose/nose-scale-vert-decr':.6,'nose/nose-volume-incr':.4,'chin/chin-bones-decr':.4,'cheek/*-cheek-volume-incr':.5,'cheek/*-cheek-bones-decr':.4,'hands/*-hand-fingers-diameter-incr':.8,'hands/*-hand-fingers-length-decr':.4,'mouth/mouth-angles-up':.5,'forehead/forehead-scale-vert-incr':.2,'ears/*-ear-shape-round':.8,'neck/neck-scale-vert-decr':.3}),
 female=dict(person=dict(muscle=.35,weight=.58,race=(.35,.4,.25)),height=1.58,head=(1.24,1.22,1.18),hand=1.12,foot=1.1,det={'head/head-round':.75,'nose/nose-scale-depth-decr':.6,'nose/nose-scale-vert-decr':.7,'nose/nose-volume-incr':.3,'chin/chin-bones-decr':.5,'cheek/*-cheek-volume-incr':.6,'hands/*-hand-fingers-diameter-incr':.8,'hands/*-hand-fingers-length-decr':.4,'mouth/mouth-angles-up':.5,'ears/*-ear-shape-round':.8,'forehead/forehead-scale-vert-incr':.2}))
ST['F']=dict(
 male=dict(person=dict(muscle=.6,weight=.5,race=(.6,.2,.2)),height=1.74,head=(1.12,1.12,1.12),hand=1.15,foot=1.1,det={'head/head-oval':.7,'nose/nose-scale-horiz-incr':.6,'nose/nose-scale-vert-incr':.35,'nose/nose-greek-incr':.5,'expression/units/african/eye-#-opened-up':1.1,'eyes/*-eye-height2-incr':.7,'eyes/*-eye-scale-incr':1.,'mouth/mouth-scale-horiz-incr':.4,'mouth/mouth-upperlip-volume-incr':.6,'mouth/mouth-lowerlip-volume-incr':.6,'mouth/mouth-angles-up':.35,'ears/*-ear-shape-round':1,'chin/chin-prominent-incr':.3,'neck/neck-scale-horiz-incr':.4}),
 female=dict(person=dict(muscle=.45,weight=.5,race=(.6,.2,.2)),height=1.62,head=(1.12,1.12,1.12),hand=1.12,foot=1.08,det={'head/head-oval':1.,'nose/nose-scale-horiz-incr':.35,'nose/nose-scale-vert-incr':.2,'nose/nose-greek-incr':.4,'expression/units/african/eye-#-opened-up':1.1,'eyes/*-eye-height2-incr':.7,'eyes/*-eye-scale-incr':1.1,'mouth/mouth-upperlip-volume-incr':.6,'mouth/mouth-lowerlip-volume-incr':.6,'mouth/mouth-angles-up':.45,'ears/*-ear-shape-round':1,'neck/neck-scale-vert-incr':.4}))
ST['G']=dict(
 male=dict(smilek=1.15,smile={'expression/units/african/mouth-upward-retraction':.45,'expression/units/african/mouth-open':.16,'expression/units/african/mouth-corner-puller':.95},person=dict(muscle=.95,weight=.78,race=(.5,.2,.3),age={'young':.62,'old':.38}),height=1.74,head=(1.10,1.10,1.07),hand=1.26,foot=1.12,det={'head/head-square':.6,'nose/nose-volume-incr':.75,'nose/nose-hump-incr':.45,'nose/nose-width2-incr':.5,'nose/nose-width3-incr':.4,'chin/chin-width-incr':.5,'eyebrows/eyebrows-trans-forward':.6,'eyes/*-eye-scale-incr':.35,'hands/*-hand-fingers-diameter-incr':1.,'arms/*-lowerarm-muscle-incr':.6,'ears/*-ear-lobe-incr':.6,'ears/*-ear-scale-incr':.3,'mouth/mouth-laugh-lines-in':.5}),
 female=dict(smilek=1.1,smile={'expression/units/african/mouth-upward-retraction':.4,'expression/units/african/mouth-open':.14},person=dict(muscle=.85,weight=.72,race=(.5,.2,.3),age={'young':.72,'old':.28}),height=1.64,head=(1.10,1.10,1.07),hand=1.2,foot=1.1,det={'head/head-square':.35,'head/head-round':.3,'nose/nose-volume-incr':.55,'nose/nose-width2-incr':.35,'chin/chin-width-incr':.25,'eyes/*-eye-scale-incr':.5,'hands/*-hand-fingers-diameter-incr':.8,'arms/*-lowerarm-muscle-incr':.5,'mouth/mouth-scale-horiz-incr':.4,'mouth/mouth-lowerlip-volume-incr':.4,'mouth/mouth-laugh-lines-in':.4}))
DARK=np.array([.075,.055,.048])
def make(name,sex):
    st=dict(ST[name][sex]);st['person']=dict(st['person'],details=st['det']);st['person']['details']={**OPEN,**st['det']};rng=np.random.default_rng(7 if sex=='male' else 11);M=sex=='male'
    BODY=mh_BODY;BE=mh_BE;V,Sm=base(sex,st);fr=frame(V)
    if name=='E':
        sc=fr['eyes'];V,Sm,BODY=close_sockets(V,Sm,mh_BODY,fr);BE=edges(BODY)
        fw=np.zeros(len(V));e=fr['e']
        for c,r in sc: fw=np.maximum(fw,1-smooth(r*1.2,r*2.6,np.linalg.norm(V-c,axis=1)))
        face=np.clip(FACE*(V[:,1]<fr['front']+.09),0,1)*(1-np.clip(LIPS*1.5,0,1)*.85)*.6;face[EAR]=.5
        def soft(X):
            X=lap(X,BE,np.clip(fw,0,1),50,.6);X=lap(X,BE,face,14,.5);X=lap(X,BE,.8*(1-FACE)*(1-mh.W0[:,[mh.BN.index(b) for s in 'lr' for b in handbones(s)]].sum(1)),8,.5);return X
        V,Sm=soft(V),soft(Sm)
    if name in 'DF':
        w=np.clip(1-LIPS*1.2,0,1)*(.45 if name=='D' else .55)*np.clip(FACE,0,1)
        for c,r in fr['eyes']: w*=smooth(r*1.0,r*1.7,np.linalg.norm(V-c,axis=1))
        f=lambda X: lap(X,BE,w+.5*(1-FACE)*(1-mh.W0[:,[mh.BN.index(b) for s in 'lr' for b in handbones(s)]].sum(1)),9,.5)
        V,Sm=f(V),f(Sm)
    fr=frame(V);C=paint(V,sex,fr,**{'D':dict(lip=.3,blush=.12,lid=.9),'E':dict(lip=.6,blush=.4,lid=0),'F':dict(lip=.45,blush=.0,lid=1.),'G':dict(lip=.4,blush=.28,lid=.9,tone=.93)}[name])
    if name=='F': C=C*np.array([1.0,.95,.86])
    full=Mapped(V,BODY,mh.W0,Sm-V);m=scalp(V,fr);parts={}
    skin=Part(V,BODY,C);skin.W=mh.W0;skin.O=Sm-V;skin.mh=np.arange(len(V))
    if name in 'DEFG':
        hd=[mh.BN.index(b) for s in 'lr' for b in handbones(s)];hands=(mh.W0[:,hd].sum(1)>.5)*1.;eye=np.zeros(len(V))
        for c,r in fr['eyes']: eye=np.maximum(eye,(np.linalg.norm(V-c,axis=1)<r*1.45)*1.)
        lips=(LIPS>(.4 if name=='D' else .15))*1.;front=((FACE>.5)&(V[:,1]<fr['front']+.075)&(m<0))*1.*(1-eye)*(1-lips);nose=(NOSE>.3)*front;rest=(1-hands)*(1-eye)*(1-lips)*(1-front);backhead=rest*(FACE>.5);bodyr=rest-backhead
        X,F,at=thin(full,V,BODY,[(hands,{'D':.26,'E':.55,'F':.45,'G':.6}[name]),(backhead,.12 if name!='D' else .07),(bodyr,{'D':.075,'E':.24,'F':.2,'G':.24}[name]),(front-nose,{'D':.075,'E':1,'F':.45,'G':1}[name]),(nose,{'D':.2,'E':1,'F':.7,'G':1}[name])])
        W,O,c2=full.lookup(X,mh.W0,Sm-V,C);skin=Part(X,F,c2,smooth={'D':False,'F':'auto'}.get(name,True),mat={'F':'wood','D':'flat'}.get(name,'skin'));skin.W=W;skin.O=O
    parts['skin']=skin
    iris={'D':(.30,.15,.07),'F':(.20,.11,.06),'G':(.36,.20,.09)}.get(name)
    if name!='E':
        EV=[];EF=[];EC=[]
        for c,r in fr['eyes']:
            v,f,cc=eyeball(c,r*.995,iris,look=(0,.03),size={'D':.60,'F':.56,'G':.55}[name])
            if name=='F': cc=np.where(cc.mean(1,keepdims=True)>.6,cc*np.array([.96,.93,.84]),cc)
            EV.append((v,f));EC.append(cc)
        v,f=merge(EV);p=Part(v,f,np.concatenate(EC),mat='eye');p.W=np.tile(np.eye(len(mh.BN))[mh.BN.index('head')],(len(v),1));p.O=np.zeros_like(v);parts['eyes']=p
    else:
        for tag,X in(('eyes',V),('eyes2',Sm)):
            sk=Skin(X,BODY);L=[];cs=[]
            for c,r in fr['eyes']:
                x=c[0]*1.02;q,n=sk.ray((x,c[1]-.15,c[2]-.001),(0,1,0))
                if tag=='eyes':
                    v,f=sphere(np.zeros(3),1,16,20);v=v*np.array([.0078,.004,.0112]);cc=np.tile([.055,.035,.03],(len(v),1));L.append((v@rot((0,0,1),np.arctan2(n[0],-n[1])).T+q-n*.0006,f));cs.append(cc)
                    v,f=sphere(np.zeros(3),1,8,10);hq,hn=sk.ray((x-.0025,c[1]-.15,c[2]+.0032),(0,1,0));L.append((v*np.array([.0021,.0012,.0024])+hq+n*.0031,f));cs.append(np.tile([.97,.95,.92],(len(v),1)))
                else:
                    t=np.linspace(-1,1,13);P=[];N=[]
                    for a in t: q2,n2=sk.ray((x+a*.0125,c[1]-.15,c[2]-.0035+.0085*(1-a*a)),(0,1,0));P.append(q2+n2*.0006);N.append(n2)
                    v,f=lock(np.array(P),.0026,.0018,np.array(N),sides=8,prof=lambda t:.35+.65*np.sin(np.pi*t));L.append((v,f));cs.append(np.tile([.055,.035,.03],(len(v),1)))
            v,f=merge(L);p=Part(v,f,np.concatenate(cs),mat='eye');p.W=np.tile(np.eye(len(mh.BN))[mh.BN.index('head')],(len(v),1));p.O=np.zeros_like(v);parts[tag]=p
    if name=='G':
        tf=[f for f,g in zip(mh.F0,mh.G0) if g in('helper-upper-teeth','helper-lower-teeth')];tv,tf2,tw,to=compact(V,tf,mh.W0,Sm-V);p=Part(tv,tf2,(.90,.87,.80),mat='eye');p.W=tw;p.O=to;parts['teeth']=p
    sk=Skin(V,BODY);hc=DARK;H=[];back=fr['back'];e=fr['e'];top=fr['top'];hh=top-e[2]
    R=lambda n,mm=m: roots(V,BODY,mm,n,0,rng);k=st['height']/1.7*st['head'][0]
    if name=='D':
        H.append(cap(V,BODY,m,.012,hc*.9))
        if M: H.append(locks(sk,R(70),swirl(fr,.35,.8,noise=.5),rng,lambda p:.064*k*float(np.clip(.55+(p[1]-fr['front'])/.09,.55,1)),.019,.011,lambda t:.006+.011*np.sin(t*2.6),n=4,sides=5,col=hc*1.25,smooth_=False,jit=.3))
        else:
            kn=np.array([0,back+.022,e[2]+hh*.55]);H.append(locks(sk,np.concatenate([R(64),front_roots(V,BODY,m,16,rng)]),toward(kn),rng,lambda p:np.linalg.norm(p-kn)*.98,.018,.009,lambda t:.007+.004*np.sin(t*3),n=6,sides=5,col=hc*1.25,smooth_=False,jit=.03))
            b=bun(kn+[0,.012,0],.042,hc*1.3,rng);v,f=decimate(b.V,b.F,.35);H.append(Part(v,f,hc*1.3,mat='hair'))
        for h in H: h.smooth=False;h.mat='flat'
        br=brows(sk,fr,hc,rng,strand=False,th=.0052,arch=.005,mat='flat',smooth_=False,up=.021*k,scale=k)
    if name=='E':
        hc=np.array([.115,.075,.06])
        H.append(cap(V,BODY,m,.008,hc*1.1))
        if M:
            L=[];cs=[]
            for p in R(150):
                q,n,_,_=sk.near(p);r=.0135*k*rng.uniform(.8,1.2);v,f=sphere(np.zeros(3),1,5,7);v=v*np.array([r,r,r*.9]);v+= (v**2).sum(1,keepdims=True)*0;L.append((v+q+n*(.010+rng.uniform(0,.004)),f));cs.append(np.tile(shade(hc,rng.uniform(.85,1.35)),(len(v),1)))
            v,f=merge(L);H.append(Part(v,f,np.concatenate(cs),mat='hair'))
            H.append(locks(sk,R(170),swirl(fr,1.6,.2,noise=1.),rng,.036*k,.0052,.0045,lambda t:.018+.010*np.sin(t*3),n=6,sides=4,col=hc*1.35,wave=.006,wl=.026))
        else:
            def fallhair(x,n,t):
                s=np.sign(x[0]) or 1;d=np.array([s*.75,.45,-.35]) if x[2]>e[2]+.35*hh else np.array([s*.12,.25,-1]);return d
            H+=long_hair(sk,V,fr,m,rng,hc,k,n=110,end=e[2]-.150*k,wave=.007)
        br=brows(sk,fr,hc,rng,strand=False,th=.0033,arch=.004,up=.030*k,len_=(-.3,.75),scale=k)
    if name=='F':
        hc=np.array([.17,.105,.075]);H.append(cap(V,BODY,m,.008,hc*.7))
        if M: H.append(locks(sk,R(175),swirl(fr,.0,-.0,noise=0.),rng,lambda p:.052*k*float(np.clip(.55+(p[1]-fr['front'])/.09,.55,1)),.0085,.0065,lambda t:.007+.003*np.sin(t*3),n=7,sides=4,col=hc*1.2,jit=.12,mat='wood',cv=.15))
        else:
            kn=np.array([0,back+.012,e[2]+hh*.50]);H.append(locks(sk,np.concatenate([R(130),front_roots(V,BODY,m,34,rng)]),toward(kn),rng,lambda p:np.linalg.norm(p-kn)*1.08,.0085,.0062,lambda t:.007+.003*np.sin(t*3),n=7,sides=4,col=hc*1.2,jit=.02,mat='wood',cv=.15));H.append(bun(kn+[0,.004,.0],.040,hc*1.3,rng,axis=(0,1,.35),mat='wood'))
        for h in H: h.mat='wood'
        br=brows(sk,fr,hc*.8,rng,strand=False,th=.0045,arch=.008,up=.0245*k,mat='wood',scale=k*1.08)
    if name=='G':
        hc=np.array([.125,.10,.09]) if M else np.array([.10,.07,.058])
        H.append(cap(V,BODY,m,.005,hc*.8))
        kn=np.array([0,back+.01,e[2]-.005]) 
        if M:
            H.append(locks(sk,np.concatenate([R(190),front_roots(V,BODY,m,45,rng)]),lambda x,n,t: np.array([np.sin(x[0]*60)*.25,1,.25 if x[1]<fr['front']+.06 else -.55]),rng,.085*k,.0085,.005,lambda t:.005+.013*np.sin(np.clip(t*2.4,0,3)),n=7,sides=4,col=hc*1.25,wave=.005,wl=.05,cv=.5))
            H+=beard(sk,V,fr,rng,hc*1.35,k)
        else:
            H.append(locks(sk,np.concatenate([R(190),front_roots(V,BODY,m,45,rng)]),toward(kn),rng,lambda p:np.linalg.norm(p-kn)*1.02,.0085,.005,lambda t:.006+.004*np.sin(t*3),n=8,sides=4,col=hc*1.3,jit=.04,wave=.002,cv=.45))
            nb=kn+[0,.012,-.01];sh=e[2]-.24*k
            pth=np.array([nb,nb+[.02,.012,-.05],nb+[.055,.0,-.115],[.098,.028,sh+.05],[.108,-.055,sh+.015],[.105,-.128,sh-.05],[.098,-.150,sh-.13],[.095,-.155,sh-.2]]);uu=np.linspace(0,1,40);pth=np.c_[[np.interp(uu,np.linspace(0,1,len(pth)),pth[:,q]) for q in range(3)]].T
            for q in range(40):
                c,n,_,_=sk.near(pth[q]);d=(pth[q]-c)@n;pth[q]=c+n*max(d,.021*k+.032) if q>3 else pth[q]
            pth=np.c_[[np.convolve(np.r_[[pth[0,q]]*3,pth[:,q],[pth[-1,q]]*3],np.ones(7)/7,'valid') for q in range(3)]].T;H.append(braid(pth,.021*k,hc*1.25,rng,tie=(.68,.52,.22)))
        br=brows(sk,fr,hc,rng,th=.0072 if M else .0052,arch=.004,up=.021*k,tilt=.001,scale=k)
    parts['brows']=full.dress(br)
    for i,h in enumerate(H):
        full.dress(h)
        far=np.array([full.near(p)[3] for p in h.V[::1]])
        h.W=h.W if name=='G' and not M and i==len(H)-1 else np.tile(np.eye(len(mh.BN))[mh.BN.index('head')],(len(h.V),1))
        if getattr(h,'beard',0)==0: h.O=np.zeros_like(h.V)
        parts[f'hair{i}']=h
    return dict(parts=parts,skin=full,fr=fr,J=mh.joints(V),V=V,name=name,sex=sex,scalp=m,h=st['height'])
def line_angle(V,fr,m):
    i=np.where((m>.0)&(np.abs(V[:,0])<.02))[0];c=np.array([(fr['front']+fr['back'])/2,fr['e'][2]+.015]);return np.arctan2(V[i,2]-c[1],c[0]-V[i,1])[V[i,1]<c[0]].min()+.02
def long_hair(sk,V,fr,m,rng,hc,k,n,end,wave,wid=.012,thk=.006,side_part=.012):
    e=fr['e'];hh=fr['top']-e[2];L=[];cs=[];P=np.concatenate([roots(V,BODY,m,n,0,rng),np.array([sk.ray((side_part-sg*.011,(fr['front']+fr['back'])/2,e[2]+.015),(0,-np.cos(q),np.sin(q)))[0] for q in np.linspace(line_angle(V,fr,m),1.9,24) for sg in(-1,1)])]);cy=(fr['front']+fr['back'])/2+.02;ax=np.abs(V[fr['wide'],0]).max()
    ear=V[EAR];ez=ear[:,2].mean();ey=ear[:,1].mean()
    for ip,p in enumerate(P):
        s=(1 if p[0]>side_part else -1) if ip<n else (-1 if (ip-n)%2==0 else 1);q,nn,_,_=sk.near(p);X=[q+nn*.004];N=[nn];frontness=smooth(ey+.0,fr['front']+.03,np.array(p[1]))
        x=X[0]
        for i in range(60):
            on=x[2]>ez+.012
            if on:
                d=np.array([s*.8,.25+.50*float(frontness),-.42]) if abs(x[0])<ax*.75 else np.array([0,.35*float(frontness),-1.])
                q,nn,_,_=sk.near(x);d=d-nn*(d@nn);x2=x+nrm(d)*.011;q,nn,_,_=sk.near(x2);x2=q+nn*(.013+.004*np.sin(i*.9+p[1]*80));n2=nn
            else:
                r=np.array([x[0],x[1]-cy]);a=np.arctan2(r[0],r[1]);a=np.clip(a,-1.75,1.75);tr=ax*1.10+.006;tgt=np.array([np.sin(a)*tr,np.cos(a)*tr*1.0+cy]);x2=np.array([*(x[:2]*.82+tgt*.18),x[2]-.012]);q,nn,_,dd=sk.near(x2);
                if (x2-q)@nn<.014: x2=q+nn*.014
                n2=nrm(np.array([np.sin(a),np.cos(a),0.]))
            X.append(x2);N.append(n2);x=x2
            if x[2]<end+.03*np.sin(p[0]*200): break
        X=np.array(X);N=np.array(N);X=np.c_[[np.convolve(np.r_[X[0,j],X[0,j],X[:,j],X[-1,j],X[-1,j]],np.ones(5)/5,'valid') for j in range(3)]].T
        st=max(1,len(X)//8);ii=np.unique(np.r_[np.arange(0,len(X),st),len(X)-1]);X=X[ii];N=N[ii]
        if len(X)<3: continue
        T=nrm(np.gradient(X,axis=0));B=np.cross(T,N);s_=np.linspace(0,1,len(X));X=X+B*(np.sin(s_*9+p[0]*70)*wave*s_)[:,None]
        v,f=lock(X,wid*(1. if ip<n else 1.35)*k*rng.uniform(.8,1.2),thk*k,N,sides=4,root=.6,tip=.25);L.append((v,f));kk=rng.uniform(.8,1.45);cs.append(np.tile(shade(hc,kk),(len(v),1)))
    v,f=merge(L);return [Part(v,f,np.concatenate(cs),mat='hair')]
def beard(sk,V,fr,rng,hc,k):
    e=fr['e'];ear=V[EAR];ey=ear[:,1].mean();lp=np.where(LIPS>.3)[0];mz=V[lp,2].mean();my=V[lp,1].min();mw=np.abs(V[lp,0]).max();chinz=V[(FACE>.6)&(np.abs(V[:,0])<.02)&(V[:,1]<my+.045)][:,2].min()
    x,y,z=V.T;u=np.clip((y-my)/(ey-my),0,1);line=mz-.012+ (e[2]-.012-mz)*smooth(.35,1.,u)
    m=np.where((FACE>.35)&(y<ey-.004)&(z>chinz-.018),np.minimum((line-z)/.03,1),-1)
    mus=(np.abs(x)<mw*1.12)&(y<my+.03)&(z>mz+.007)&(z<mz+.026);m[mus]=1;m[(LIPS>.22)&~mus]=-1;m[EAR]=-1
    H=[];c=cap(V,BODY,m,.0028,hc*.8);H.append(c)
    b=locks(sk,roots(V,BODY,np.where(mus,-1,m),230,0,rng),lambda p,n,t: np.array([-p[0]*3.,-.35 if p[1]<my+.04 else -.5,-1]),rng,lambda p:.026*k+.018*k*(p[1]<my+.05),.0062,.0045,lambda t:.003+.013*t,n=5,sides=4,col=hc*1.15,wave=.003,wl=.03,cv=.5);H.append(b)
    u=locks(sk,roots(V,BODY,np.where(mus,m,-1),60,0,rng),lambda p,n,t: np.array([np.sign(p[0])*1.3,0,-.55]),rng,.024*k,.0045,.004,lambda t:.004+.005*np.sin(t*3),n=5,sides=4,col=hc*1.1,cv=.5);H.append(u)
    for h in H: h.beard=1
    return H
