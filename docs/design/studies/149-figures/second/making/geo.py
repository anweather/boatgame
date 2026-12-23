import bpy, numpy as np
from mathutils.bvhtree import BVHTree
def nrm(v,ax=-1): return v/np.maximum(np.linalg.norm(v,axis=ax,keepdims=True),1e-12)
def tris(F):
    o=[]
    for f in F:
        for k in range(1,len(f)-1): o.append((f[0],f[k],f[k+1]))
    return np.array(o)
def vnormals(V,F):
    T=tris(F);n=np.cross(V[T[:,1]]-V[T[:,0]],V[T[:,2]]-V[T[:,0]]);N=np.zeros_like(V)
    for k in range(3): np.add.at(N,T[:,k],n)
    return nrm(N)
def edges(F):
    s=set()
    for f in F:
        for a,b in zip(f,list(f[1:])+[f[0]]): s.add((min(a,b),max(a,b)))
    return np.array(sorted(s))
def lap(V,E,w,n,lam=.5,mu=None):
    d=np.zeros(len(V));np.add.at(d,E[:,0],1);np.add.at(d,E[:,1],1);w=(np.asarray(w,float)*(d>0)).reshape(-1,1);d=np.maximum(d,1)[:,None]
    V=V.copy()
    for i in range(n):
        for l in ([lam] if mu is None else [lam,mu]):
            s=np.zeros_like(V);np.add.at(s,E[:,0],V[E[:,1]]);np.add.at(s,E[:,1],V[E[:,0]]);V+=l*w*(s/d-V)
    return V
def bvh(V,F): return BVHTree.FromPolygons([tuple(v) for v in V],[tuple(int(i) for i in f) for f in F])
def srgb(c):
    c=np.asarray(c,float);return np.where(c<=.04045,c/12.92,((c+.055)/1.055)**2.4)
def smooth(a,b,x): t=np.clip((x-a)/(b-a),0,1);return t*t*(3-2*t)
def rot(axis,ang):
    a=nrm(np.asarray(axis,float));K=np.array([[0,-a[2],a[1]],[a[2],0,-a[0]],[-a[1],a[0],0]]);return np.eye(3)+np.sin(ang)*K+(1-np.cos(ang))*K@K
class Part:
    def __init__(s,V,F,C,W=None,mat='skin',smooth=True,V2=None): s.V=np.asarray(V,float);s.F=[tuple(f) for f in F];s.C=np.asarray(C,float) if np.ndim(C)==2 else np.tile(np.asarray(C,float),(len(s.V),1));s.W=W;s.mat=mat;s.smooth=smooth;s.uv=None
def compact(V,F,*attrs):
    u=np.unique([i for f in F for i in f]);m=-np.ones(len(V),int);m[u]=np.arange(len(u))
    return (V[u],[tuple(m[i] for i in f) for f in F])+tuple(None if a is None else a[u] for a in attrs)
def lock(P,width,thick,normals,nseg=None,sides=6,tip=.08,root=.55,prof=None):
    n=len(P);T=nrm(np.gradient(P,axis=0));N=nrm(normals-(normals*T).sum(1,keepdims=True)*T);B=np.cross(T,N)
    t=np.linspace(0,1,n);w=prof(t) if prof is not None else np.where(t<.35,root+(1-root)*smooth(0,.35,t),tip+(1-tip)*(1-smooth(.35,1.02,t)))
    a=np.linspace(0,2*np.pi,sides,endpoint=False)
    V=(P[:,None]+(np.cos(a)[None,:,None]*B[:,None]*width+np.sin(a)[None,:,None]*N[:,None]*thick)*w[:,None,None]).reshape(-1,3)
    F=[(i*sides+j,i*sides+(j+1)%sides,(i+1)*sides+(j+1)%sides,(i+1)*sides+j) for i in range(n-1) for j in range(sides)]
    F+=[tuple(range(sides))[::-1],tuple((n-1)*sides+j for j in range(sides))]
    return V,F
def merge(L):
    V=[];F=[];o=0
    for v,f in L: V.append(v);F+=[tuple(i+o for i in q) for q in f];o+=len(v)
    return (np.concatenate(V),F) if V else (np.zeros((0,3)),[])
