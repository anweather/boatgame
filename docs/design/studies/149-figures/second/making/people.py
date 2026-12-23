from styles import *;from body import *;import vroid,render as R,pickle,os
CLOTHMAT={'F':'cloth'}
def figure(name,sex):
    f=vroid.make_v(sex) if name=='H' else make(name,sex);J=f['J'];M=sex=='male';dye=DYE[0] if M else DYE[1];mt='cloth';px=J['pelvis'][0][2];wz=(J['spine_01'][0][2]+J['thigh_l'][0][2])/2+.035;f['wz']=wz;f['dye']=dye
    P=f['parts']
    if M:
        P['shirt']=shirt(f,dye,J['thigh_l'][0][2]-.055,mat=mt,fold=.0022);P['shorts']=shorts(f,CREAM,wz-.0,mat=mt,fold=.002,seed=2)
        sv,_=P['shirt'].V,0;n=P['shirt'].V
        sk=Skin(P['shorts'].V,P['shorts'].F);X=P['shirt'].V
        for i,p in enumerate(X):
            if p[2]<wz+.07 and abs(p[0])<.35:
                q,nn,_,d=sk.near(p);s=(p-q)@nn
                if s<.015 and d<.05: X[i]=q+nn*.015
    else: P['shirt']=shirt(f,CREAM,wz-.012,mat=mt,fold=.0018,loose=.016)
    flds={a:P[a].fld for a in('shirt','shorts') if a in P}
    P['hat']=hat(f,dye,low=name=='D')
    if name=='D':
        for a in('shirt','shorts'):
            if a in P:
                p=P[a];sk=Mapped(p.V,p.F,p.W,p.O);v,g=decimate(p.V,p.F,.075);q=Part(v,g,p.C[0],mat='flat',smooth=False);sk.dress(q);P[a]=q
        P['hat'].smooth=False;P['hat'].mat='flat'
    sk=P['skin'];g=np.full(len(sk.V),-1.);A,rel=relaxed(J);rg=Rig(J).solve(A,rel)
    for a in('shirt','shorts'):
        if a in P: g=np.maximum(g,flds[a](sk.V,sk.W))
    V,F,C,W,O,_=clip(sk.V,sk.F,(.008 if name=='H' else .022)-g,sk.C,sk.W,sk.O,sk.V);sk.V,sk.F,sk.C,sk.W,sk.O=V,F,C,W,O
    if name=='F':
        for a in('skin',): P[a].rest=rg.skin(P[a].V,P[a].W)
    return f
def posed(f,A,rel,smile=0,hat_on=True,root=np.zeros(3)):
    rig=Rig(f['J']).solve(A,rel,root);out=[];P=f['parts'];sv=f['skin'];PV=rig.skin(sv.V,sv.W);cloth=[]
    for a,p in P.items():
        if a=='eyes2' and smile<.8 or a=='eyes' and smile>=.8 and 'eyes2' in P or a=='hat' and not hat_on: continue
        V=p.V+(p.O*smile)
        if a.startswith('hair') and hat_on and not getattr(p,'beard',0): q=Part(V,p.F,p.C);V=under(q,P['hat'])
        X=rig.skin(V,p.W);out.append((p,X,a))
        if a=='shirt': cloth.append(X)
    dk=np.array(f['dye'])*.72;n=f['name'];wz=f['wz']+root[2]
    if f['sex']=='female':
        lift=f['J']['calf_l'][0][2]-.10;w=wrap(PV,sv.W,f['dye'],wz+.012,lift+root[2],n=48 if n=='D' else 96)
        if n=='D': w.mat='flat';w.smooth=False
        out.append((w,w.V,'wrap'))
    s=sash(PV,sv.W,cloth+([w.V] if f['sex']=='female' else []),dk,wz,n=18 if n=='D' else 72)
    if n=='D': s.mat='flat';s.smooth=False
    out.append((s,s.V,'sash'));f['rig']=rig;return out
def place(items,at=(0,0,0),turn=0):
    Q=rot((0,0,1),turn);T=0;tot={}
    lo=min(X[:,2].min() for p,X,a in items if a=='skin')
    for p,X,a in items:
        o=R.add(p,X@Q.T+np.array(at)-[0,0,lo],solid=.004 if a in('shirt','shorts','wrap') else 0);tot[a]=len(tris(p.F))
    return tot
