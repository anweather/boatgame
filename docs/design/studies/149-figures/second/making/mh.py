import numpy as np, gzip, json, os, functools
D=os.path.dirname(os.path.abspath(__file__))+'/dl/mpfb/data/'
def load_obj():
    V=[];F=[];G=[];g='';
    for l in open(D+'3dobjs/base.obj'):
        p=l.split()
        if not p: continue
        if p[0]=='v': V.append([float(x) for x in p[1:4]])
        elif p[0]=='g': g=p[1]
        elif p[0]=='f': F.append([int(x.split('/')[0])-1 for x in p[1:]]);G.append(g)
    return np.array(V),F,np.array(G)
V0,F0,G0=load_obj()
GV={}
for f,g in zip(F0,G0): GV.setdefault(g,set()).update(f)
GV={k:np.array(sorted(v)) for k,v in GV.items()}
@functools.lru_cache(None)
def target(path):
    ix=[];d=[]
    for l in gzip.open(D+'targets/'+path+'.target.gz','rt'):
        p=l.split()
        if len(p)==4 and p[0][0]!='#': ix.append(int(p[0]));d.append([float(x) for x in p[1:]])
    return np.array(ix,int),np.array(d).reshape(-1,3)
def add(V,path,w):
    if abs(w)<1e-6: return
    i,d=target(path); V[i]+=d*w
def tri(x,names): 
    return {names[0]:max(0,1-2*x),names[1]:1-abs(2*x-1),names[2]:max(0,2*x-1)}
def person(sex,race=(1/3,1/3,1/3),age='young',muscle=.5,weight=.5,prop=None,height=None,details={}):
    V=V0.copy()
    ages={age:1.} if isinstance(age,str) else age
    for ag,aw in ages.items():
        for r,w in zip(('african','asian','caucasian'),race): add(V,f'macrodetails/{r}-{sex}-{ag}',w*aw)
        for m,mw in tri(muscle,('minmuscle','averagemuscle','maxmuscle')).items():
            for k,kw in tri(weight,('minweight','averageweight','maxweight')).items():
                if mw*kw>0: add(V,f'macrodetails/universal-{sex}-{ag}-{m}-{k}',mw*kw*aw)
    apply(V,details)
    return V
def apply(V,details):
    for k,w in details.items():
        if '*' in k:
            for s in 'lr': add(V,k.replace('*',s),w)
        elif '#' in k:
            for s in('left','right'): add(V,k.replace('#',s),w)
        else: add(V,k,w)
RIG=json.load(open(D+'rigs/standard/rig.game_engine.json')); RIG=RIG.get('bones',RIG)
WT=json.load(open(D+'rigs/standard/weights.game_engine.json'))['weights']
BN=[b for b in RIG]
W0=np.zeros((len(V0),len(BN)))
for j,b in enumerate(BN):
    a=WT.get(b,[])
    if a: a=np.array(a);W0[a[:,0].astype(int),j]=a[:,1]
def conv(V): return np.c_[V[:,0],-V[:,2],V[:,1]]*.1
def joints(V):
    def pt(s):
        if s['strategy']=='CUBE': return V[GV[s['cube_name']]].mean(0)
        if s['strategy']=='VERTEX': return V[s['vertex_index']]
        if s['strategy']=='MEAN': return V[s['vertex_indices']].mean(0)
        raise Exception(s)
    return {b:(pt(RIG[b]['head']),pt(RIG[b]['tail'])) for b in BN}
PAR={b:RIG[b]['parent'] for b in BN}
