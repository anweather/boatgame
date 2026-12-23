import numpy as np
from geo import *
from fig import *
def cap(V,F,mask,off,col):
    keep=[f for f in F if (mask[list(f)]>-.0).all()];N=vnormals(V,F);X=V+N*off*np.clip(.25+smooth(0,.12,mask),0,1)[:,None]
    U,G,=compact(X,keep)[:2];return Part(U,G,col,mat='hair')
def grow(sk,p,dirf,L,n,lift,rng,wave=0,wl=.05,fall=0,ph=0):
    q,nn,_,_=sk.near(p);P=[q+nn*lift(0)];NN=[nn];st=L/(n-1)
    for i in range(1,n):
        t=i/(n-1);x=P[-1];q,nn,_,d=sk.near(x)
        D=dirf(x,nn,t);on=(x-q)@nn
        if fall: D=D+np.array([0,0,-1])*fall*t
        D=D-nn*(D@nn);D=nrm(D);s=nrm(np.cross(nn,D));x2=x+D*st
        q,nn2,_,_=sk.near(x2);h=lift(t);x2=q+nn2*h
        P.append(x2);NN.append(nn2)
    P=np.array(P);NN=np.array(NN)
    if wave:
        T=nrm(np.gradient(P,axis=0));B=np.cross(T,NN);s=np.linspace(0,L,n);P=P+B*(np.sin(s/wl*2*np.pi+ph)*wave*np.linspace(0,1,n))[:,None]
    return P,NN
def shade(col,k): return np.clip(np.array(col)*k,0,1)
def locks(sk,R,dirf,rng,L,wid,thk,lift,n=7,sides=6,col=(.07,.05,.045),wave=0,wl=.05,jit=.25,smooth_=True,mat='hair',prof=None,cv=.35):
    ps=[];cs=[]
    for p in R:
        l=L(p) if callable(L) else L
        l=l*(1+rng.uniform(-jit,jit))
        if l<.008: continue
        P,N=grow(sk,p,dirf,l,n,lift,rng,wave,wl,ph=rng.uniform(0,6))
        w=wid(p) if callable(wid) else wid
        v,f=lock(P,w*rng.uniform(.8,1.2),thk,N,sides=sides,prof=prof);ps.append((v,f));k=1+rng.uniform(-cv,cv);cs.append(np.tile(shade(col,k),(len(v),1))*np.repeat(np.linspace(.8,1.25,n),sides)[:,None])
    V,F=merge(ps);return Part(V,F,np.concatenate(cs),mat=mat,smooth=smooth_)
def crown(fr): return np.array([0,fr['front']+.70*(fr['back']-fr['front']),fr['top']])
def swirl(fr,turn=.5,fwd=0.6,rng=None,noise=.35):
    c=crown(fr)
    def d(x,n,t):
        v=x-c;v=v-n*(v@n);v=nrm(v+1e-6);s=np.cross(n,v);o=v+turn*s+fwd*np.array([0,-1,0])*(x[1]<c[1])
        o=o+noise*np.sin(np.array([x[2]*130+x[0]*90,x[0]*150,x[1]*110+x[2]*60]));return o-n*(o@n)
    return d
def toward(pt,down=0):
    def d(x,n,t): return nrm(pt-x)+np.array([0,0,-down])
    return d
def tube(path,rad,sides=10):
    P=np.asarray(path,float);T=nrm(np.gradient(P,axis=0));up=np.array([1.,0,0]);N=nrm(up-(T@up)[:,None]*T);B=np.cross(T,N);a=np.linspace(0,2*np.pi,sides,endpoint=False);r=np.broadcast_to(rad,(len(P),))
    V=(P[:,None]+(np.cos(a)[None,:,None]*N[:,None]+np.sin(a)[None,:,None]*B[:,None])*r[:,None,None]).reshape(-1,3)
    F=[(i*sides+j,(i+1)*sides+j,(i+1)*sides+(j+1)%sides,i*sides+(j+1)%sides) for i in range(len(P)-1) for j in range(sides)]+[tuple(range(sides)),tuple((len(P)-1)*sides+j for j in range(sides))[::-1]];return V,F
def braid(path,r,col,rng,mat='hair',sides=8,tie=(.5,.2,.15),turns=None,smooth_=True):
    P=np.asarray(path);s=np.r_[0,np.cumsum(np.linalg.norm(np.diff(P,axis=0),axis=1))];n=int(s[-1]/(r*.42))+2;u=np.linspace(0,s[-1],n);C=np.c_[[np.interp(u,s,P[:,k]) for k in range(3)]].T
    T=nrm(np.gradient(C,axis=0));X=nrm(np.cross(T,np.array([0,1.,0])));Y=np.cross(X,T);w=u/(r*4.2)*2*np.pi;tp=r*np.where(u<.8*s[-1],1,1-.45*(u-.8*s[-1])/(.2*s[-1]))
    L=[];cs=[]
    for k in range(3):
        a=w+k*2*np.pi/3;Q=C+X*(np.sin(a)*tp*.62)[:,None]+Y*(np.sin(2*a)*tp*.36)[:,None];v,f=tube(Q,tp*.56,sides);L.append((v,f));cs.append(np.tile(shade(col,[.8,1.05,1.3][k]),(len(v),1)))
    e=C[-1];d=T[-1]
    for k in range(9):
        o=rng.normal(size=3)*.5;pp=np.array([e+d*r*q*1.1+o*r*q*.35 for q in np.linspace(-.3,3,5)]);v,f=lock(pp,r*.35,r*.3,np.tile(Y[-1],(5,1)));L.append((v,f));cs.append(np.tile(shade(col,rng.uniform(.8,1.3)),(len(v),1)))
    tv,tf=tube([e-d*r*.5,e+d*r*.1,e+d*r*.5],[r*.72,r*.78,r*.72],10);L.append((tv,tf));cs.append(np.tile(np.array(tie),(len(tv),1)))
    V,F=merge(L);return Part(V,F,np.concatenate(cs),mat=mat,smooth=smooth_)
def bun(c,r,col,rng,axis=(0,1,.35),n=9,mat='hair',smooth_=True):
    ax=nrm(np.array(axis,float));X=nrm(np.cross(ax,[1,0,0]));Y=np.cross(ax,X);L=[];cs=[]
    t=np.linspace(0,1,64);a=t*2*np.pi*3;rr=r*(1-.78*t);P=c+(np.cos(a)*rr)[:,None]*X+(np.sin(a)*rr)[:,None]*Y+ax*(r*.75*t)[:,None]
    v,f=tube(P,r*.36*(1-.25*t),9);L.append((v,f));cs.append(np.tile(shade(col,1.),(len(v),1))*np.repeat(1+.25*np.sin(t*60),9)[:,None])
    V,F=merge(L);return Part(V,F,np.concatenate(cs),mat=mat,smooth=smooth_)
def brows(sk,fr,col,rng,rise=.0,arch=.006,th=.0052,len_=(-.55,1.15),up=.0225,n=30,mat='hair',tilt=0,strand=True,smooth_=True,scale=1):
    L=[];cs=[]
    for i,(c,r) in enumerate(fr['eyes']):
        sg=1 if c[0]>0 else -1
        def pt(t,dz=0):
            x=c[0]+sg*scale*.0165*(len_[0]*1.35+(len_[1]-len_[0])*1.35*t);z=c[2]+up+arch*np.sin(np.pi*np.clip(t*.85+.05,0,1))-tilt*(t-.5)+rise+dz
            q,nn=sk.ray((x,c[1]-.12,z),(0,1,0));return (q,nn) if q is not None else (np.array([x,c[1]-r,z]),np.array([0,-1,0]))
        pr=lambda t: np.interp(t,[0,.12,.55,1],[.55,1,.8,.12])*th
        if strand:
            for k in range(int(n*1.6)):
                t0=rng.random()*.9;h=rng.uniform(-1,1);a=pt(t0,h*pr(t0));b=pt(min(1,t0+.09),h*pr(t0)*.4+pr(t0)*.55);d=pt(min(1,t0+.2),h*pr(t0+.2)*.25)
                P=np.array([a[0]+a[1]*.0004,b[0]+b[1]*.0014,d[0]+d[1]*.0006]);v,f=lock(P,.0011,.0007,np.array([a[1],b[1],d[1]]),sides=4,root=.7,tip=.15);L.append((v,f));cs.append(np.tile(shade(col,rng.uniform(.8,1.3)),(len(v),1)))
        ts=np.linspace(0,1,14);Q=[pt(t) for t in ts];P=np.array([q[0]+q[1]*.0003 for q in Q]);N=np.array([q[1] for q in Q])
        v,f=lock(P,1,.0011 if strand else .0022,N,sides=8,prof=None);v=[];
        T=nrm(np.gradient(P,axis=0));B=np.cross(T,N);a=np.linspace(0,2*np.pi,8,endpoint=False);w=np.array([pr(t) for t in ts])*(.8 if strand else 1)
        V=(P[:,None]+np.cos(a)[None,:,None]*B[:,None]*w[:,None,None]+np.sin(a)[None,:,None]*N[:,None]*(.0012 if strand else .003)).reshape(-1,3)
        L.append((V,f));cs.append(np.tile(shade(col,1.0),(len(V),1)))
    V,F=merge(L);return Part(V,F,np.concatenate(cs),mat=mat,smooth=smooth_)
