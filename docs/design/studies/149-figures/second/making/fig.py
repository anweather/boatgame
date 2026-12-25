import numpy as np, mh
from geo import *
def _ear(s):
    i,d=mh.target(f'ears/{s}-ear-wing-incr');l=np.linalg.norm(d,axis=1);return i[l>.12*l.max()]
EAR=np.unique(np.concatenate([_ear(s) for s in 'lr']))
BODY=[f for f,g in zip(mh.F0,mh.G0) if g=='body'];BE=edges(BODY)
OPEN={'expression/units/african/eye-#-opened-up':.35}
SM={'expression/units/african/mouth-corner-puller':.75,'expression/units/african/mouth-elevation':.15,'expression/units/african/mouth-retraction':.25,'cheek/*-cheek-volume-incr':.35,'cheek/*-cheek-trans-up':.35,'expression/units/african/eye-#-slit':.12,'expression/units/african/eyebrows-#-up':.18,'expression/units/african/nose-#-dilatation':.2,'mouth/mouth-dimples-in':.5}
class Fig: pass
class Skin:
    def __init__(s,V,F): s.V=V;s.F=F;s.N=vnormals(V,F);s.b=bvh(V,F)
    def near(s,p):
        q,n,i,d=s.b.find_nearest(tuple(p));return np.array(q),np.array(n),i,d
    def ray(s,o,d):
        q,n,i,t=s.b.ray_cast(tuple(o),tuple(d));return (None,None) if q is None else (np.array(q),np.array(n))
def scale_about(V,J,W,bones,sc,pivot,down=True):
    w=W[:,[mh.BN.index(b) for b in bones]].sum(1)[:,None];return pivot+(V-pivot)*(1+(np.asarray(sc)-1)*w)
FING=['index','middle','ring','pinky','thumb']
def handbones(s): return ['hand_'+s]+[f'{f}_0{k}_{s}' for f in FING for k in(1,2,3)]
def base(sex,st):
    P=st['person'];V=mh.person(sex,**P);S=V.copy()
    sm=dict(SM);sm.update(st.get('smile',{}))
    mh.apply(S,{k:v*st.get('smilek',1) for k,v in sm.items()})
    V,S=mh.conv(V),mh.conv(S);b=mh.GV['body']
    J=mh.joints(V)
    def both(fn):
        nonlocal V,S;V,S=fn(V),fn(S)
    hs=st.get('head',(1,1,1))
    if hs!=(1,1,1): both(lambda X:scale_about(X,J,mh.W0,['head'],hs,(J['head'][0]+J['neck_01'][0])/2))
    for s in 'lr':
        k=st.get('hand',1)
        if k!=1: both(lambda X:scale_about(X,J,mh.W0,handbones(s),k,J['hand_'+s][0]))
        k=st.get('foot',1)
        if k!=1: both(lambda X:scale_about(X,J,mh.W0,['foot_'+s,'ball_'+s],k,J['foot_'+s][0]))
    z0=V[b][:,2].min();k=st['height']/(V[b][:,2].max()-z0)
    both(lambda X:(X-[0,0,z0])*k)
    return V,S
def eyes_of(V):
    o=[]
    for s in 'lr':
        e=V[mh.GV[f'helper-{s}-eye']];c=(e.min(0)+e.max(0))/2;o.append((c,(e.max(0)-e.min(0)).max()/2))
    return o
def sphere(c,r,n=20,m=28,sc=(1,1,1)):
    V=[(0,-1,0)];F=[]
    for i in range(1,n):
        t=np.pi*i/n
        for j in range(m): a=2*np.pi*j/m;V.append((np.sin(t)*np.cos(a),-np.cos(t),np.sin(t)*np.sin(a)))
    V.append((0,1,0));L=len(V)-1
    for j in range(m): F.append((0,1+j,1+(j+1)%m));F.append((L,L-m+(j+1)%m,L-m+j))
    for i in range(n-2):
        for j in range(m): a=1+i*m+j;b=1+i*m+(j+1)%m;F.append((a,a+m,b+m,b))
    return np.array(V)*r*np.array(sc)+c,F
def eyeball(c,r,iris=(.30,.17,.09),look=(0,0),size=.53,n=40):
    pu0=size*.42;th=np.r_[np.arcsin([pu0*.5,pu0*.94,pu0*1.06,(pu0+size)/2,size*.84,size*.97,size*1.05]),1.0,1.3,1.6,1.85];m=24
    V=[(0,-1,0)];ang=[0]
    for t in th:
        for j in range(m): a=2*np.pi*j/m;V.append((np.sin(t)*np.cos(a),-np.cos(t),np.sin(t)*np.sin(a)));ang.append(t)
    F=[(0,1+j,1+(j+1)%m) for j in range(m)]+[(1+i*m+j,1+(i+1)*m+j,1+(i+1)*m+(j+1)%m,1+i*m+(j+1)%m) for i in range(len(th)-1) for j in range(m)]
    V=np.array(V);ang=np.array(ang);s=np.sin(ang);iris=np.array(iris)
    C=np.tile(np.array([.93,.90,.86]),(len(V),1));C*=(1-.18*smooth(.8,1.5,ang))[:,None]
    pu=size*.42
    I=iris[None]*(.75+.65*smooth(pu,size*.95,s))[:,None];lim=smooth(size*.84,size*.98,s)[:,None];I=I*(1-.7*lim)
    k=(1-smooth(size*.97,size*1.05,s))[:,None];C=C*(1-k)+I*k
    k=(1-smooth(pu*.94,pu*1.06,s))[:,None];C=C*(1-k)+np.array([.02,.015,.012])*k
    V=V*(1+.06*np.clip(1-(s/size)**2,0,1)*(ang<1.2))[:,None]
    R=rot((0,0,1),look[0])@rot((1,0,0),look[1]);return V@R.T*r+c,F,C
def frame(V):
    b=mh.GV['body'];ey=eyes_of(V);e=(ey[0][0]+ey[1][0])/2
    hw=mh.W0[:,mh.BN.index('head')];h=b[hw[b]>.6];H=V[h]
    return dict(e=e,top=H[:,2].max(),back=H[:,1].max(),front=e[1]-.0,eyes=ey,h=h,wide=np.setdiff1d(h,EAR))
LINE=np.array([[-.3,.46],[0.0,.45],[.07,.40],[.13,.27],[.18,.10],[.23,0.0],[.28,-.10],[.33,-.24],[.43,-.24],[.47,.0],[.56,.08],[.63,-.12],[.69,-.36],[.76,-.62],[1.2,-.78]])
def scalp(V,fr,line=LINE,soft=.03):
    u=(V[:,1]-fr['front'])/(fr['back']-fr['front']);v=(V[:,2]-fr['e'][2])/(fr['top']-fr['e'][2])
    m=v-np.interp(u,line[:,0],line[:,1]);m[EAR]=-1;hw=mh.W0[:,mh.BN.index('head')]+mh.W0[:,mh.BN.index('neck_01')];m[hw<.5]=-1;return m
def roots(V,F,mask,n,seed,rng):
    T=tris(F);T=T[(mask[T]>0).all(1)];a=np.linalg.norm(np.cross(V[T[:,1]]-V[T[:,0]],V[T[:,2]]-V[T[:,0]]),axis=1)
    k=rng.choice(len(T),n*8,p=a/a.sum());r=rng.random((n*8,2));f=r.sum(1)>1;r[f]=1-r[f]
    P=V[T[k,0]]+r[:,:1]*(V[T[k,1]]-V[T[k,0]])+r[:,1:]*(V[T[k,2]]-V[T[k,0]])
    pick=[0];d=np.linalg.norm(P-P[0],axis=1)
    for _ in range(n-1): i=int(d.argmax());pick.append(i);d=np.minimum(d,np.linalg.norm(P-P[i],axis=1))
    return P[pick]

def close_sockets(V,Sm,F,fr,rings=3,k=1.32):
    F=[tuple(f) for f in F];V=V.copy();Sm=Sm.copy()
    for c,r in fr['eyes']:
        S=set(np.where((np.linalg.norm(V[:13380]-c,axis=1)<k*r)|((np.abs(V[:13380,0]-c[0])<r)&(np.abs(V[:13380,2]-c[2])<r*.8)&(V[:13380,1]<c[1]+2*r)&(V[:13380,1]>c[1]-r)))[0]);out=[f for f in F if S&set(f)];F=[f for f in F if not S&set(f)]
        cnt={}
        for f in out:
            for a,b in zip(f,f[1:]+f[:1]): cnt[(a,b)]=1
        nx={a:b for a,b in cnt if (b,a) not in cnt}
        best=[]
        left=set(nx)
        while left:
            a=next(iter(left));L=[]
            while a in left: left.discard(a);L.append(a);a=nx[a]
            if len(L)>len(best): best=L
        L=best;n=len(L);free=sorted(S);R=[L]
        for X in(V,Sm):
            m=X[L].mean(0)+np.array([0,-.10*r,0])
            for q in range(1,rings+1):
                for j in range(n): X[free[(q-1)*n+j]]=X[L[j]]+(m-X[L[j]])*q/(rings+1)
            X[free[rings*n]]=m
        for q in range(rings): R.append(free[q*n:(q+1)*n])
        for a,b in zip(R,R[1:]): F+=[(a[j],a[(j+1)%n],b[(j+1)%n],b[j]) for j in range(n)]
        F+=[(R[-1][j],R[-1][(j+1)%n],free[rings*n]) for j in range(n)]
    return V,Sm,F
