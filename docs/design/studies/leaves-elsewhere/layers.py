# How many times over an island's plants are drawn (#1709): a kept ashore-bench run (ashorelaid.dll lay <folder> ... --plants [--cut-leaves]) counted by the sums of cut-leaves-soft-flames/layers.py, every plant in view, its own leaf sheet where it has one. Usage: python3 layers.py <run folder> <field of view>
import json,sys,os,re,numpy as np
src=open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'../cut-leaves-soft-flames/layers.py')).read()
exec(src.split('sheet_of = lambda')[0].replace("import ctypes, json","import ctypes, json"))
run,fov=sys.argv[1],float(sys.argv[2])
s=json.load(open(run+'/scene.json')); shapes={x['id']:x for x in s['shapes']}
sheet=np.fromfile(run+'/sprays9.f32',np.float32,2048*1024*4) if os.path.exists(run+'/sprays9.f32') else None
for e in s['eyes']:
    tr=[];uv=[]
    for d in e['drawn']:
        x=shapes[d['shape']]
        v=np.fromfile(f"{run}/shape-{d['shape']}.bin",np.float32).reshape(-1,18); t=np.fromfile(f"{run}/shape-{d['shape']}-tris.bin",np.int32).reshape(-1,3)
        m=np.fromfile(f"{run}/{e['id']}-{d['shape']}.places",np.float32).reshape(-1,4,4).transpose(0,2,1)
        own=x.get('sheet')==9 and x['cut']
        if len(sys.argv)>3: m=m[np.argsort(np.linalg.norm(np.floor(m[:,:3,3]/32)*32+16-np.array(e['eye']),axis=1))]
        q=v[t][:,:,:3]; u=(v[t][:,:,10:12]%1).reshape(-1,6) if own else np.tile(np.array([-.0]*6),(len(t),1))
        for p in m:
            tr.append((q@p[:3,:3].T+p[:3,3]).reshape(-1,9)); uv.append(u)
    tr=np.concatenate(tr).astype(float); uv=np.concatenate(uv)
    if sheet is not None:
        sh=sheet.copy(); sh[3]=1.0
    else: sh=None
    o=np.argsort(np.linalg.norm(tr[:,:3]-np.array(e['eye']),axis=1)//24*0, kind='stable')
    told(e['name'],tr[o],e['eye'],e['at'],fov,uv[o] if sh is not None else None,sh)
