import numpy as np,mh
from geo import *;from hair import shade
BI={b:i for i,b in enumerate(mh.BN)};ORD=[]
def _o(b):
    if b in ORD: return
    if mh.PAR[b]: _o(mh.PAR[b])
    ORD.append(b)
for b in mh.BN: _o(b)
DYE=[(.55,.24,.17),(.22,.31,.42)];CREAM=(.86,.79,.64)
def align(a,b):
    a=nrm(np.array(a,float));b=nrm(np.array(b,float));v=np.cross(a,b);s=np.linalg.norm(v);return np.eye(3) if s<1e-6 else rot(v,np.arctan2(s,a@b))
def fr3(f,n): f=nrm(np.array(f,float));n=np.array(n,float);n=nrm(n-(n@f)*f);return np.c_[f,n,np.cross(f,n)]
def handframe(J,s):
    f=nrm(J['middle_01_'+s][0]-J['hand_'+s][0]);n=np.cross(J['index_01_'+s][0]-J['pinky_01_'+s][0],f);n=nrm(n);sx=1 if s=='l' else -1
    if n@np.array([-sx*.6,0,-1])<0: n=-n
    return f,n
class Rig:
    def __init__(s,J): s.J=J;s.R={};s.P={}
    def solve(s,abs_,rel={},root=np.zeros(3)):
        for b in ORD:
            p=mh.PAR[b];pr=s.R[p] if p else np.eye(3);s.P[b]=(s.P[p]+pr@(s.J[b][0]-s.J[p][0])) if p else s.J[b][0]+root
            s.R[b]=abs_[b] if b in abs_ else pr@rel.get(b,np.eye(3))
        return s
    def at(s,b,p): return s.P[b]+s.R[b]@(p-s.J[b][0])
    def skin(s,V,W):
        o=np.zeros_like(V)
        for b in mh.BN:
            w=W[:,BI[b]]
            m=w>1e-5
            if m.any(): o[m]+=w[m,None]*(s.P[b]+(V[m]-s.J[b][0])@s.R[b].T)
        return o
def dirs(J,a,b): return J[b][0]-J[a][0]
def legs(J,wide=.085,turn=.12):
    A={}
    for s,sx in(('l',1),('r',-1)):
        hip=J['thigh_'+s][0];tgt=np.array([sx*wide,hip[1]+.01,J['foot_'+s][0][2]]);d=tgt-hip
        A['thigh_'+s]=align(J['foot_'+s][0]-hip,d);A['calf_'+s]=A['thigh_'+s]
        A['foot_'+s]=rot((0,0,1),sx*turn*.6)@align([J['ball_'+s][0][0]-J['foot_'+s][0][0],J['ball_'+s][0][1]-J['foot_'+s][0][1],0],[sx*.10,-1,0])
    return A
def relaxed(J,out=.17,bend=.22,curl=(.28,.42,.3),head=(0,0)):
    A=legs(J);rel={}
    for s,sx in(('l',1),('r',-1)):
        A['upperarm_'+s]=align(dirs(J,'upperarm_'+s,'lowerarm_'+s),(sx*out,.05,-1));A['lowerarm_'+s]=align(dirs(J,'lowerarm_'+s,'hand_'+s),(sx*out*.55,-bend,-1))
        f,n=handframe(J,s);A['hand_'+s]=fr3((sx*.02,-bend*.8,-1),(-sx,.25,0))@fr3(f,n).T
        ax=np.cross(f,n)
        for q,fg in enumerate(('index','middle','ring','pinky')):
            for k in(1,2,3): rel[f'{fg}_0{k}_{s}']=rot(ax,curl[k-1]*(1+.13*q))
        rel['thumb_02_'+s]=rot(ax,.15)
    rel['head']=rot((0,0,1),head[0])@rot((1,0,0),head[1]);return A,rel
def ik(S,H,l1,l2,pole):
    d=H-S;L=np.linalg.norm(d);L2=min(L,(l1+l2)*.995);u=d/L;a=(l1*l1-l2*l2+L2*L2)/(2*L2);h=np.sqrt(max(l1*l1-a*a,0));p=np.array(pole,float);p=nrm(p-(p@u)*u);return S+u*a+p*h,S+u*L2
def grip(J,r,centre,axis=(1,0,0),apart=.23,fat=.0095,lean=.0,head=(0,.16)):
    A,rel=relaxed(J);ax=nrm(np.array(axis,float));B=np.array(centre,float);rel['head']=rot((1,0,0),head[1])
    rig=Rig(J).solve(A,rel)
    for s,sx in(('l',1),('r',-1)):
        sg=1 if s=='l' else -1;c=B+ax*sg*apart;f0,n0=handframe(J,s);f1=np.array([0,-.86,-.5]);f1=nrm(f1-(f1@ax)*ax);n1=np.cross(ax,f1);n1=n1 if n1[2]<0 else -n1
        Rh=fr3(f1,n1)@fr3(f0,n0).T;hd=J['hand_'+s][0];kn=(J['index_01_'+s][0]+J['middle_01_'+s][0]+J['ring_01_'+s][0]+J['pinky_01_'+s][0])/4
        dev=max((J[f'{q}_01_{s}'][0]-kn)@n0 for q in('index','middle','ring','pinky'));palm=fat*1.6+dev*.85;K=c-n1*(r+palm)-f1*.002;H=K-Rh@(kn-hd)
        S_=rig.P['upperarm_'+s];l1=np.linalg.norm(dirs(J,'upperarm_'+s,'lowerarm_'+s));l2=np.linalg.norm(dirs(J,'lowerarm_'+s,'hand_'+s));E,Hh=ik(S_,H,l1,l2,(sg*.75,.7,-.55))
        A['upperarm_'+s]=align(dirs(J,'upperarm_'+s,'lowerarm_'+s),E-S_);A['lowerarm_'+s]=align(dirs(J,'lowerarm_'+s,'hand_'+s),Hh-E);A['hand_'+s]=Rh
        P0=Hh;ca=nrm(np.cross(f1,n1));dist=lambda p: np.linalg.norm((p-c)-((p-c)@ax)*ax)
        for fg in('index','middle','ring','pinky'):
            fk=fat*(.86 if fg=='pinky' else 1);R=Rh;p=P0+Rh@(J[f'{fg}_01_{s}'][0]-hd)
            for k in(1,2,3):
                b=f'{fg}_0{k}_{s}';nx=(J[f'{fg}_0{k+1}_{s}'][0] if k<3 else J[b][0]+(J[b][1]-J[b][0]))-J[b][0]
                best=min(((abs(dist(p+rot(ca,t)@R@nx)-(r+fk))+.35*max(0,(r+fk*.9)-dist(p+rot(ca,t)@R@nx*.5))+.0004*t,t) for t in np.linspace(0,1.9,96)))[1]
                R=rot(ca,best)@R;A[b]=R;p=p+R@nx
        rng=np.random.default_rng(3);b1,b2,b3=[f'thumb_0{k}_{s}' for k in(1,2,3)];q0=P0+Rh@(J[b1][0]-hd);d1=J[b2][0]-J[b1][0];d2=J[b3][0]-J[b2][0];d3=J[b3][1]-J[b3][0];bestc=1e9;x=np.zeros(5);sd=.5;tf=fat*1.15
        def th(x):
            R1=rot(f1,x[0])@rot(n1,x[1])@rot(ax,x[2])@Rh;a=q0+R1@d1;hx=nrm(np.cross(R1@d2,c-a-((c-a)@ax)*ax)+1e-9);R2=rot(hx,x[3])@R1;b=a+R2@d2;R3=rot(hx,x[4])@R2;t=b+R3@d3;return R1,R2,R3,a,b,t
        def cost(x):
            _,_,_,a,b,t=th(x);u=(t-c)-((t-c)@ax)*ax;tgt=nrm(n1*.9-f1*.25);al=(t-c)@ax
            return 40*((dist(a)-(r+tf*1.3))**2+(dist(b)-(r+tf))**2+(dist(t)-(r+tf*.8))**2)*100+ .25*(1-nrm(u)@tgt)+.15*(1-nrm((b-c)-((b-c)@ax)*ax)@nrm(n1-f1*.9))+6*(al-(q0-c)@ax*.55)**2*10+.02*(x**2).sum()+.5*max(0,x[4]-1.2)+.5*max(0,x[3]-1.2)+.5*max(0,-x[3])+.5*max(0,-x[4])
        bestc=cost(x)
        for i in range(2600):
            y=x+rng.normal(size=5)*sd;cc=cost(y)
            if cc<bestc: bestc=cc;x=y
            sd=max(.02,sd*.9985)
        R1,R2,R3,*_=th(x);A[b1],A[b2],A[b3]=R1,R2,R3
    return A,rel
def clip(V,F,fld,*att):
    V=list(V);n0=len(V);att=[list(a) for a in att];fld=np.asarray(fld);cache={};out=[]
    def cut(a,b):
        k=(min(a,b),max(a,b))
        if k not in cache:
            t=fld[a]/(fld[a]-fld[b]);cache[k]=len(V);V.append(V[a]+(V[b]-V[a])*t)
            for q in att: q.append(q[a]+(q[b]-q[a])*t)
        return cache[k]
    for f in F:
        s=fld[list(f)]>0
        if s.all(): out.append(tuple(f));continue
        if not s.any(): continue
        g=[]
        for i,a in enumerate(f):
            b=f[(i+1)%len(f)]
            if fld[a]>0: g.append(a)
            if (fld[a]>0)!=(fld[b]>0): g.append(cut(a,b))
        if len(g)>=3: out.append(tuple(g))
    return compact(np.array(V),out,*[np.array(a) for a in att])
def weld(V,F,*att,eps=1e-4):
    k={};m=np.zeros(len(V),int)
    for i,v in enumerate(np.round(V/eps).astype(int)): m[i]=k.setdefault(tuple(v),i)
    G=[]
    for f in F:
        g=[m[i] for i in f];g=[a for j,a in enumerate(g) if a!=g[j-1]]
        if len(set(g))>=3: G.append(tuple(g))
    return compact(V,G,*att)
def bound(F,n):
    c={}
    for f in F:
        for a,b in zip(f,list(f[1:])+[f[0]]): k=(min(a,b),max(a,b));c[k]=c.get(k,0)+1
    m=np.zeros(n,bool)
    for (a,b),q in c.items():
        if q==1: m[a]=m[b]=1
    return m
def collider(fig):
    if 'coll' not in fig:
        from styles import Mapped
        sk=fig['skin'];V,F,W=weld(sk.V,sk.F,sk.W);w=np.clip(wsum(W,['spine_02','spine_03'])*(1.0 if fig['sex']=='female' else .5),0,1)*(V[:,2]<fig['J']['neck_01'][0][2]-.07);X=lap(V,edges(F),w,60 if fig['sex']=='female' else 15,.5);fig['coll']=(Mapped(X,F,W,np.zeros_like(X)),X,F,W)
    return fig['coll']
def garment(fig,fld,off,col,smooth_n=14,mind=.0055,mat='cloth',fold=.0,seed=0):
    sk,V,F,W=collider(fig);f=fld(V,W);X,G,w=clip(V,F,f,W);N=vnormals(X,G);E=edges(G);bd=bound(G,len(X));N=nrm(lap(N,E,np.ones(len(X)),25))
    o=off(X,w);X=X+N*np.asarray(o)[:,None];X=lap(X,E,np.where(bd,.0,.9),smooth_n,.5);X=lap(X,E,np.where(bd,.35,.0),2,.5)
    if fold: X=X+N*(fold*(np.sin(X[:,0]*46+X[:,2]*31+seed)*np.sin(X[:,2]*23-X[:,0]*17+X[:,1]*28+seed*2)))[:,None]
    for i,p in enumerate(X):
        q,n,_,_=sk.near(p);d=(p-q)@n
        if d<mind: X[i]=q+n*mind
    ch=np.clip(wsum(w,['spine_02','spine_03'])*1.3,0,1)*smooth(fig['J']['neck_01'][0][2]-.05,fig['J']['neck_01'][0][2]-.10,X[:,2]);ch=np.maximum(ch,(col!=CREAM)*(~bd)*np.clip(wsum(w,['pelvis','thigh_l','thigh_r']),0,1)*.9);ch=ch*(1-np.clip(3*(wsum(w,ARM('l'))+wsum(w,ARM('r'))),0,1));sg=.026
    T_=tris(G);ar=np.linalg.norm(np.cross(X[T_[:,1]]-X[T_[:,0]],X[T_[:,2]]-X[T_[:,0]]),axis=1);aw=np.zeros(len(X));[np.add.at(aw,T_[:,q],ar) for q in(0,1,2)]
    for _ in range((4 if fig['sex']=='female' else 3) if ch.max()>.5 else 0):
        D=((X[:,None]-X[None])**2).sum(2);K=np.exp(-D/(2*sg*sg))*(N@N.T>.2)*aw[None];Y=K@X/K.sum(1,keepdims=True);X=X+(Y-X)*(ch*(~bd))[:,None]
    X=lap(X,E,ch*(~bd),40,.5);X=X+N*(.006*ch*(~bd))[:,None]
    X=lap(X,E,np.where(bd,0,.5),2,.4);p=Part(X,G,col,mat=mat);p.W=w;p.fld=fld;p.O=np.zeros_like(X);return p
def wsum(W,bs): return W[:,[BI[b] for b in bs]].sum(1)
ARM=lambda s:['upperarm_'+s,'lowerarm_'+s,'hand_'+s]+[f'{f}_0{k}_{s}' for f in('index','middle','ring','pinky','thumb') for k in(1,2,3)]
def shirt(fig,col,hem,sleeve=.6,loose=.012,mat='cloth',**k):
    J=fig['J'];nk=J['neck_01'][0]-np.array([0,0,.012 if fig['name']=='H' else 0])
    def fld(V,W):
        f=np.minimum(V[:,2]-hem,(nk[2]+.004+.50*np.clip(V[:,1]-nk[1],-.09,.05))-V[:,2]+1.3*np.maximum(0,np.abs(V[:,0])-.045))
        for s in 'lr':
            a,b=J['upperarm_'+s][0],J['lowerarm_'+s][0];t=((V-a)@(b-a))/((b-a)@(b-a));aw=wsum(W,ARM(s));f=np.where(aw>.35,np.minimum(f,(sleeve-t)*np.linalg.norm(b-a)),f)
        lg=wsum(W,['calf_l','calf_r','foot_l','foot_r','ball_l','ball_r']);return np.where((lg>.2)|(W[:,BI['head']]>.5),-1,f)
    def off(X,w):
        o=.007+loose*(1-smooth(hem,nk[2]-.06,X[:,2]))
        for s in 'lr':
            a,b=J['upperarm_'+s][0],J['lowerarm_'+s][0];t=np.clip(((X-a)@(b-a))/((b-a)@(b-a)),0,1);aw=wsum(w,ARM(s));o=o*(1-aw)+aw*(.007+.016*t)
        return o
    return garment(fig,fld,off,col,mat=mat,**k)
def shorts(fig,col,top,leg=.74,mat='cloth',**k):
    J=fig['J']
    def fld(V,W):
        f=top-V[:,2]
        for s in 'lr':
            a,b=J['thigh_'+s][0],J['calf_'+s][0];t=((V-a)@(b-a))/((b-a)@(b-a));sd=(V[:,0]>0)==(s=='l');f=np.where(sd,np.minimum(f,(leg-t)*np.linalg.norm(b-a)),f)
        return np.where(sum(wsum(W,ARM(s)) for s in 'lr')>.2,-1,f)
    def off(X,w):
        t=np.clip((top-X[:,2])/(top-(J['thigh_l'][0]*(1-leg)+J['calf_l'][0]*leg)[2]),0,1);return .006+.020*t
    return garment(fig,fld,off,col,mat=mat,**k)
def ring(P,th,off):
    c=(P.max(0)+P.min(0))/2;ph=np.linspace(0,2*np.pi,72,endpoint=False);h=((P-c)@np.c_[np.cos(ph),np.sin(ph)].T).max(0)
    d=th[:,None]-ph[None];cs=np.cos(d);r=np.where(cs>.2,h[None]/np.maximum(cs,.2),9).min(1);return c,r+off
def loft(rings,closed=True):
    n=len(rings[0]);V=np.concatenate(rings);F=[(i*n+j,(i+1)*n+j,(i+1)*n+(j+1)%n,i*n+(j+1)%n)[::-1] for i in range(len(rings)-1) for j in range(n if closed else n-1)];return V,F
def wrap(PV,PW,col,top,hem,mat='cloth',off=.012,n=96):
    keep=sum(wsum(PW,ARM(s)) for s in 'lr')<.1;P=PV[keep];th=np.linspace(0,2*np.pi*1.16,n)-np.pi/2+.35;R=[];prev=None;zs=np.linspace(top,hem,22)
    for i,z in enumerate(zs):
        s=P[np.abs(P[:,2]-z)<.022][:,:2];c,r=ring(s,th,off)
        t=i/21;r=r+ .0009*t*0
        if prev is not None: r=np.maximum(r,prev[1]*(.985 if t<.45 else .994));c=c*.35+prev[0]*.65
        prev=(c,r);lay=.007*smooth(2*np.pi*.985,2*np.pi*1.02,th+np.pi/2-.35);f=(t**1.3)*(.0085*np.sin(th*8+.6)+.005*np.sin(th*13+1.7+t))+.0015*np.sin(z*60+th*3)
        rr=r+lay+f;drop=.03*t*smooth(5.6,2*np.pi*1.16,th+np.pi/2-.35);R.append(np.c_[c[0]+np.cos(th)*rr,c[1]+np.sin(th)*rr,np.full(n,z)-drop])
    V,F=loft(R,False);return Part(V,F,col,mat=mat)
def sash(PV,PW,extra,col,z,high=.055,mat='cloth',side=1,n=72):
    keep=sum(wsum(PW,ARM(s)) for s in 'lr')<.1;P=np.concatenate([PV[keep]]+extra);th=np.linspace(0,2*np.pi,n,endpoint=False);R=[]
    for q,b in zip(np.linspace(1,0,7),(.004,.011,.012,.009,.0125,.011,.004)):
        zz=z+high*(q-.5)+.004*np.sin(th*2+1);c,r=ring(P[np.abs(P[:,2]-z)<high*.75][:,:2],th,b+.0015*np.sin(th*11+q*9));R.append(np.c_[c[0]+np.cos(th)*r,c[1]+np.sin(th)*r,zz])
    V,F=loft(R);L=[(V,F)];a=-np.pi/2+side*.62;c,r=ring(P[np.abs(P[:,2]-z)<high*.75][:,:2],np.array([a]),.018);k=np.array([c[0]+np.cos(a)*r[0],c[1]+np.sin(a)*r[0],z]);d=np.array([np.cos(a),np.sin(a),0]);sd=np.array([-np.sin(a),np.cos(a),0])
    from fig import sphere
    v,f=sphere(np.zeros(3),1,8,12);L.append((v@np.c_[sd,d,[0,0,1]].T*1.0*.0+ (v[:,:1]*.026*sd+v[:,1:2]*.017*d+v[:,2:]*.024*np.array([0,0,1]))+k,f))
    for w,le,o in((.024,.20,-.012),(.021,.15,.016)):
        t=np.linspace(0,1,9);Q=[]
        for x in t:
            cz=k[2]-le*x;s_=P[np.abs(P[:,2]-cz)<.03][:,:2];c2,r2=ring(s_,np.array([a]),.022) if len(s_)>5 else (c,r);rr=max(r2[0],r[0]*.96);cc=np.array([c2[0]+np.cos(a)*rr,c2[1]+np.sin(a)*rr,cz])+sd*(o+o*1.6*x);W_=w*(.45+.55*min(1,x*3))
            Q.append([cc-sd*W_+d*.004*np.sin(x*6),cc-sd*W_*.3+d*.007,cc+sd*W_*.3+d*.002,cc+sd*W_+d*.006*np.cos(x*5)])
        v,f=loft([np.array(q) for q in Q],False);L.append((v,f))
    V,F=merge(L);return Part(V,F,col,mat=mat)
def hat(fig,band,mat='straw',n=48,low=False):
    fr=fig['fr'];sk=fig['skin'];P=sk.V[sk.V[:,2]>fr['e'][2]+.2*(fr['top']-fr['e'][2])]
    P=np.concatenate([P]+[p.V[(p.V[:,2]>fr['e'][2]+.35*(fr['top']-fr['e'][2]))&(p.V[:,2]<fr['e'][2]+.7*(fr['top']-fr['e'][2]))] for a,p in fig['parts'].items() if a=='hair0'])
    zb=fr['e'][2]+.50*(fr['top']-fr['e'][2]);s=P[np.abs(P[:,2]-zb)<.022][:,:2];n=16 if low else n;th=np.linspace(0,2*np.pi,n,endpoint=False);c,r=ring(s,th,.010);H=fr['top']+.030-zb
    prof=[(2.02,-.020),(2.0,-.014),(1.78,.0),(1.55,.006),(1.3,.006),(1.10,.004),(1.0,.010),(.99,.35),(.97,.62),(.92,.82),(.80,.94),(.55,1.0),(.25,1.02),(.02,1.02)]
    if not low:
        q=[];
        for a,b in zip(prof,prof[1:]):
            m=max(1,int(np.hypot((a[0]-b[0])*.1,(a[1]-b[1])*(H if b[1]>.03 else 1))/.007));q+=[(a[0]+(b[0]-a[0])*t/m,a[1]+(b[1]-a[1])*t/m) for t in range(m)]
        prof=q+[prof[-1]]
    R=[];C=[];base=np.array([.86,.72,.42]);r0=r.mean()
    for i,(a,h) in enumerate(prof):
        out=a>1.0;rr=r*min(a,1)+(a-1)*r0*1.0*out;z=zb+(h if out else .008+h*(H-.008));w=.0011*(i%2)*(not low);wav=.006*np.sin(th*2+.6)*max(0,a-1)
        R.append(np.c_[c[0]+np.cos(th)*(rr+w),c[1]+np.sin(th)*(rr+w),z+wav+w]);bandq=(not out) and h<.36;C.append(np.tile(np.array(band) if bandq else base*(1-.10*(i%2)),(n,1))*(1 if bandq else np.repeat([[1.]],n,0)*(1+.05*np.sin(th*n/2*1.0+i))[:,None]))
    V,F=loft(R);tilt=rot((1,0,0),-.10);pv=np.array([c[0],c[1],zb]);V=pv+(V-pv)@tilt.T+[0,.004,0];p=Part(V,F,np.concatenate(C),mat=mat);p.W=np.tile(np.eye(len(mh.BN))[BI['head']],(len(V),1));p.O=np.zeros_like(V);p.zb=zb;p.H=H;p.c=c;p.r=r.min();p.tilt=tilt;return p
def under(p,h):
    V=p.V.copy();d=V-[h.c[0],h.c[1],h.zb];L=d@h.tilt;up=L[:,2]>-.012;rr=np.hypot(L[:,0],L[:,1]);k=np.where(up,np.minimum(1,h.r*.90/np.maximum(rr,1e-6)),1);L[:,0]*=k;L[:,1]*=k;L[:,2]=np.where(up,np.minimum(L[:,2],h.H*.82),L[:,2]);return L@h.tilt.T+[h.c[0],h.c[1],h.zb]
