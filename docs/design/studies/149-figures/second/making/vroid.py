import bpy,numpy as np,json,struct
from geo import *;import mh
from styles import Mapped,SKIN,DARK
from hair import *
def groups(path):
    b=open(path,'rb').read();n=struct.unpack('<I',b[12:16])[0];j=json.loads(b[20:20+n]);return {g['name']:[(x['index'],x['weight']/100) for x in g['binds']] for g in j['extensions']['VRM']['blendShapeMaster']['blendShapeGroups']}
MAP={'J_Bip_C_Hips':'pelvis','J_Bip_C_Spine':'spine_01','J_Bip_C_Chest':'spine_02','J_Bip_C_UpperChest':'spine_03','J_Bip_C_Neck':'neck_01','J_Bip_C_Head':'head'}
for S,s in(('L','l'),('R','r')):
    MAP.update({f'J_Bip_{S}_{a}':f'{b}_{s}' for a,b in(('Shoulder','clavicle'),('UpperArm','upperarm'),('LowerArm','lowerarm'),('Hand','hand'),('UpperLeg','thigh'),('LowerLeg','calf'),('Foot','foot'),('ToeBase','ball'))})
    for A,a in(('Index','index'),('Middle','middle'),('Ring','ring'),('Little','pinky'),('Thumb','thumb')):
        for k in(1,2,3): MAP[f'J_Bip_{S}_{A}{k}']=f'{a}_0{k}_{s}'
def tint(img,fn,name):
    if name in bpy.data.images: return bpy.data.images[name]
    w,h=img.size;p=np.zeros(w*h*4,np.float32);img.pixels.foreach_get(p);p=p.reshape(-1,4);p[:,:3]=np.clip(fn(p[:,:3]),0,1)
    o=bpy.data.images.new(name,w,h,alpha=True);o.pixels.foreach_set(p.ravel());o.pack();return o
def texmat(img,name,rough=.55,spec=.25,alpha=True):
    def mk():
        if name in bpy.data.materials: return bpy.data.materials[name]
        m=bpy.data.materials.new(name);m.use_nodes=True;n=m.node_tree.nodes;l=m.node_tree.links;p=n['Principled BSDF'];t=n.new('ShaderNodeTexImage');t.image=img;l.new(t.outputs[0],p.inputs['Base Color'])
        if alpha: l.new(t.outputs[1],p.inputs['Alpha'])
        p.inputs['Roughness'].default_value=rough;p.inputs['Specular IOR Level'].default_value=spec;return m
    return mk
lum=lambda c:(c@np.array([.3,.59,.11]))[:,None]
def make_v(sex):
    M=sex=='male';path=f"dl/vr/hairsample_{sex}/HairSample_{'Male' if M else 'Female'}.vrm";before=set(bpy.data.objects)
    bpy.ops.import_scene.gltf(filepath=f"lk/HairSample_{'Male' if M else 'Female'}.glb");new=[o for o in bpy.data.objects if o not in before]
    arm=[o for o in new if o.type=='ARMATURE'][0];fl=np.array([-1,-1,1.]);bones=arm.data.bones
    def canon(n):
        b=bones.get(n)
        while b is not None and b.name not in MAP: b=b.parent
        return MAP[b.name] if b is not None else 'pelvis'
    height=1.80 if M else 1.67;hsc=.93 if M else .92
    J={}
    for b in bones:
        if b.name in MAP: J[MAP[b.name]]=[np.array(arm.matrix_world@b.head_local)*fl,None]
    for b in bones:
        if b.name in MAP: 
            kids=[c for c in b.children if c.name in MAP or c.name.endswith('_end')];J[MAP[b.name]][1]=np.array(arm.matrix_world@(kids[0].head_local if kids else b.tail_local))*fl
    J['Root']=[np.zeros(3),J['pelvis'][0]]
    g=groups(path);meshes={}
    for o in new:
        if o.type!='MESH' or o.name.startswith('Ico'): continue
        me=o.data;V=np.array([o.matrix_world@v.co for v in me.vertices])*fl;W=np.zeros((len(V),len(mh.BN)));nm=[mh.BN.index(canon(x.name)) for x in o.vertex_groups]
        for v in me.vertices:
            for q in v.groups: W[v.index,nm[q.group]]+=q.weight
        W/=np.maximum(W.sum(1,keepdims=True),1e-9);O=np.zeros_like(V)
        if o.name.startswith('Face'):
            kb=me.shape_keys.key_blocks
            for i,w in g['Fun']+[(i,w*.0) for i,w in g['Joy']]: O+=w*(np.array([o.matrix_world@k.co for k in kb[i+1].data])*fl-V)
        uv=np.zeros((len(V),2));ix=np.zeros(len(me.loops),int);me.loops.foreach_get('vertex_index',ix);u=np.zeros(len(ix)*2);me.uv_layers[0].data.foreach_get('uv',u);uv[ix]=u.reshape(-1,2)
        meshes[o.name.split('.')[0]]=(V,[tuple(p.vertices) for p in me.polygons],[p.material_index for p in me.polygons],[m.name for m in me.materials],W,O,uv,[[n.image for n in m.node_tree.nodes if n.type=='TEX_IMAGE'][0] for m in me.materials])
    for o in new: bpy.data.objects.remove(o)
    B=meshes['Body'];sk=[f for f,m in zip(B[1],B[2]) if 'SKIN' in B[3][m]];z0=B[0][np.unique(sum(map(list,sk),[]))][:,2].min();Fc=meshes['Face'];ztop=Fc[0][:,2].max()
    k=height/(ztop-z0-(1-hsc)*(ztop-J['head'][0][2]));hp=J['neck_01'][0]*.4+J['head'][0]*.6;ez=Fc[0][[v for f,m in zip(Fc[1],Fc[2]) if 'EyeIris' in Fc[3][m] for v in f]][:,2].mean()
    sq=.92 if M else .94
    def warp(X,W):
        d=X[:,2]-ez;h=W[:,mh.BN.index('head')]*(np.abs(d)<.2);nz=np.sign(d)*np.where(np.abs(d)<.02,np.abs(d)*sq,.02*sq+(np.abs(d)-.02)+ .02*(1-sq)*(1-np.exp(-(np.abs(d)-.02)/.03)));X=X.copy();X[:,2]=np.where(h>.5,ez+nz,X[:,2])
        w=(W[:,mh.BN.index('head')]*np.ones(len(X)))[:,None];X=hp+(X-hp)*(1+(hsc-1)*w);return (X-[0,0,z0])*k
    for b in J: 
        w=np.zeros((2,len(mh.BN)));w[:,mh.BN.index('head')]=0;J[b]=tuple(warp(np.array(J[b]),w))
    parts={};SK=SKIN[sex];ref=np.array([.985,.90,.84]);allV=[];allF=[];allW=[];allO=[];off=0
    def skin_fn(c): r=np.clip(c/ref,0,1.1);return SK*np.power(r,1.25)
    for nm in('Body','Face','Hair001'):
        V,F,mi,mats,W,O,uv,im=meshes[nm];V2=warp(V+O,W);V=warp(V,W);O=V2-V
        for q,m in enumerate(mats):
            f=[a for a,b in zip(F,mi) if b==q]
            if 'CLOTH' in m or 'EyeExtra' in m or 'HAIR_02' in m or 'HairBack' in m or not f: continue
            X,G,w,o,u=compact(V,f,W,O,uv)
            if nm=='Hair001' and not M:
                par=np.arange(len(X))
                def find(a):
                    while par[a]!=a: par[a]=par[par[a]];a=par[a]
                    return a
                key={}
                for a,x in enumerate(np.round(X,5)): 
                    t=tuple(x)
                    if t in key: par[find(a)]=find(key[t])
                    else: key[t]=a
                for a in G:
                    for b in a[1:]: par[find(b)]=find(a[0])
                rt=np.array([find(a) for a in range(len(X))]);kill=set();hx=np.abs(meshes['Face'][0][:,0]).max()*k*hsc;zt=height
                for r in np.unique(rt):
                    P=X[rt==r]
                    if np.abs(P[:,0]).max()>hx*1.22 or P[:,2].max()>zt+.035: kill.add(r)
                G=[a for a in G if rt[a[0]] not in kill];X,G,w,o,u=compact(X,G,w,o,u)
            p=Part(X,G,(1,1,1));p.W=w;p.O=o;p.uv=u
            if 'SKIN' in m:
                fn=skin_fn;p.V=X
                allV.append(X);allF+=[tuple(a+off for a in t) for t in G];allW.append(w);allO.append(o);off+=len(X)
            elif 'EyeIris' in m: fn=lambda c: np.power(np.clip(lum(c),0,1),.75)*np.array([.62,.36,.20])*1.5
            elif 'HAIR' in m: fn=lambda c: np.clip(lum(c)*np.array([.95,.70,.58])*1.15+.012,0,1)
            elif 'EyeWhite' in m: fn=lambda c: c*np.array([.93,.90,.86])
            elif 'Mouth' in m: fn=lambda c: c*np.array([.82,.62,.56])
            elif 'EyeHigh' in m: fn=lambda c:c
            elif 'Eyeline' in m or 'Eyelash' in m: fn=lambda c: lum(c)*np.array([.42,.27,.20])
            else: fn=lambda c: c*np.array([.55,.42,.38])
            if nm=='Body':
                p.mat='skin';p.C=np.tile(SK,(len(X),1));p.uv=None
            else: p.texmat=texmat(tint(im[q],fn,f'{sex}{m}'),f'{sex}{m}T',rough=.6 if 'SKIN' in m else .5,spec=.2,alpha='SKIN' not in m)
            parts[('skin' if nm=='Body' else m.split('_00_',1)[1] if nm=='Face' else 'hair0')+('' if 'x' else '')]=p
    if nm and not M: pass
    full=Mapped(np.concatenate(allV),allF,np.concatenate(allW),np.concatenate(allO));fV=parts['Face_00_SKIN'].V if 'Face_00_SKIN' in parts else full.V
    e=np.array([0,parts['EyeIris_00_EYE'].V[:,1].min(),parts['EyeIris_00_EYE'].V[:,2].mean()]);fr=dict(e=e,top=height,back=(fV[:,1].max()),front=e[1],eyes=[],h=None)
    if not M:
        rng=np.random.default_rng(4);kn=np.array([0,fr['back']+.030,e[2]-.035]);L=[];cs=[]
        for i in range(46):
            a=rng.uniform(0,2*np.pi);r=.022*np.sqrt(rng.random());le=rng.uniform(.36,.46);t=np.linspace(0,1,12);x=np.cos(a)*r*(1+.9*np.sin(t*2.6));y=np.sin(a)*r*(1+.6*np.sin(t*2.6));P=np.c_[kn[0]+x+.006*np.sin(t*7+a),kn[1]+y+.018*np.sin(t*3)-.02*t,kn[2]-le*t]
            v,f=lock(P,.0085,.005,np.tile([np.cos(a),np.sin(a),.01],(12,1)),sides=6,root=.7,tip=.1);L.append((v,f));cs.append(np.tile(shade(DARK*1.2,rng.uniform(.8,1.4)),(len(v),1)))
        tv,tf=tube([kn+[0,0,.004],kn-[0,0,.012],kn-[0,0,.03]],[.021,.025,.021],12);L.append((tv,tf));cs.append(np.tile([.68,.52,.22],(len(tv),1)))
        v,f=merge(L);p=Part(v,f,np.concatenate(cs),mat='hair');p.W=np.tile(np.eye(len(mh.BN))[mh.BN.index('head')],(len(v),1));p.O=np.zeros_like(v);parts['hair1']=p
    h0=parts['hair0'];pv=np.array([0,(fr['front']+fr['back'])/2,e[2]+.02]);h0.V=pv+(h0.V-pv)@rot((1,0,0),-.20 if M else -.12).T+[0,0,.006]
    for a in parts:
        parts[a].O=parts[a].O*1.15
        if a.startswith('hair'): parts[a].W=np.tile(np.eye(len(mh.BN))[mh.BN.index('head')],(len(parts[a].V),1))
    return dict(parts=parts,skin=full,fr=fr,J=J,V=full.V,name='H',sex=sex,h=height)
