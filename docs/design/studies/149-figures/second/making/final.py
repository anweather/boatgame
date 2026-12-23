import sys,json,os;os.makedirs('out',exist_ok=True);from people import *
nm=sys.argv[1];what=sys.argv[2];FAT=.0098*{'G':1.3,'E':1.15,'D':1.1,'F':1.1,'H':.8}[nm];SS=int(sys.argv[3]) if len(sys.argv)>3 else 48
AX=nrm(np.array([1,0,.14]))
def oar(f,at,turn,inb=.42,out=2.3):
    h=f['h'];c=np.array([0,-.275*h/1.7,f['wz']+.10]);Q=rot((0,0,1),turn);zz=f['rig'].skin(f['skin'].V,f['skin'].W)[:,2].min();b=np.array(at)-[0,0,zz]
    v,g=tube([c+AX*inb,c-AX*out],[.0275]*2,24);R.add(Part(v@Q.T+b,g,(.70,.50,.30),mat='flat'))
    AY=-AX;e=c+AY*out;s=nrm(np.cross(AX,[0,1,0]));B=np.array([e-AY*.05+s*.03,e+AY*.12+s*.085,e+AY*.6+s*.085,e+AY*.6-s*.085,e+AY*.12-s*.085,e-AY*.05-s*.03]);y=np.array([0,.017,0]);v=np.r_[B-y,B+y];n=6;g=[tuple(range(n)),tuple(range(2*n-1,n-1,-1))]+[(i,i+n,(i+1)%n+n,(i+1)%n) for i in range(n)];R.add(Part(v@Q.T+b,g,(.70,.50,.30),mat='flat',smooth=False));return Q@c+b
def gripped(f): return grip(f['J'],.0275,(0,-.275*f['h']/1.7,f['wz']+.10),AX,fat=FAT*f['h']/1.72,head=(0,.10))
F={s:figure(nm,s) for s in('male','female')};cnt={}
if what=='full':
    R.reset();R.studio();x=0
    for s in('male','female'):
        A,rel=relaxed(F[s]['J'])
        for tn,ht in((0,1),(1.57,1),(3.14,0)):
            t=place(posed(F[s],A,rel,.25,ht),(x,0,0),tn);x+=.80
            if ht: cnt[s]=t
    for q in range(18): v,g=tube([[-.385,.0,q*.1+.001],[-.385,.0,q*.1+.099]],[.022]*2,12);R.add(Part(v,g,(.95,.95,.9) if q%2 else (.2,.21,.22),mat='flat'))
    json.dump(cnt,open(f'out/{nm}.json','w'));cx=2.0
    R.shot(f'out/{nm}_full.png',(cx,-14,1.3),(cx,0,.93),(1800,740),ortho=2.0,samples=SS)
if what=='face':
    for s in('male','female'):
        for sm in(0,1):
            R.reset();R.studio();A,rel=relaxed(F[s]['J']);its=posed(F[s],A,rel,sm,0);place(its,(0,0,0),0);z=F[s]['rig'].at('head',F[s]['fr']['e'])[2]-F[s]['rig'].skin(F[s]['skin'].V,F[s]['skin'].W)[:,2].min()
            R.shot(f'out/{nm}_face_{s}{sm}.png',(.55,-2.1,z+.12),(0,0,z-(.045 if nm!='H' else .025)),(450,480),ortho=.43 if nm!='H' else .47,samples=SS)
if what=='hands':
    R.reset();R.studio();f=F['male'];A,rel=gripped(f);place(posed(f,A,rel,0,0),(0,0,0),0);c=oar(f,(0,0,0),0)
    R.shot(f'out/{nm}_hand0.png',(.5,-3,c[2]+1.5),c+[0,0,.03],(450,420),ortho=.66,samples=SS);h=c+AX*.23;R.shot(f'out/{nm}_hand1.png',(h[0]+1.4,h[1]-1.6,h[2]-.35),h,(450,420),ortho=.30,samples=SS)
    f=F['female'];R.reset();R.studio();A,rel=gripped(f);place(posed(f,A,rel,0,0),(0,0,0),0);c=oar(f,(0,0,0),0);R.shot(f'out/{nm}_hand2.png',(.5,-3,c[2]+1.5),c+[0,0,.03],(450,420),ortho=.66,samples=SS)
if what in('noon','low'):
    R.reset();low=what=='low';Z=.28
    def sky(n,l,b):
        t=n.new('ShaderNodeTexCoord');sp=n.new('ShaderNodeSeparateXYZ');l.new(t.outputs['Generated'],sp.inputs[0]);r=n.new('ShaderNodeValToRGB');e=r.color_ramp.elements;c=[(0,(.93,.70,.50)),(.10,(.80,.68,.62)),(.45,(.42,.52,.68))] if low else [(0,(.80,.88,.92)),(.12,(.58,.74,.87)),(.6,(.25,.46,.72))]
        e[0].position,e[0].color=c[0][0],(*srgb(c[0][1]),1);e[1].position,e[1].color=c[2][0],(*srgb(c[2][1]),1);m=e.new(c[1][0]);m.color=(*srgb(c[1][1]),1);l.new(sp.outputs[2],r.inputs[0]);l.new(r.outputs[0],b.inputs[0])
    if low: R.world((.52,.58,.70),.55,sky);R.sun((.80,.52,-.17),3.6,(1,.60,.32),.02)
    else: R.world((.66,.76,.86),1.5,sky);R.sun((.30,.42,-.92),3.6,(1,.97,.90),.02)
    sea=R.plane(0,(.10,.27,.36) if not low else (.10,.19,.27),3000);m=sea.data.materials[0].copy();sea.data.materials[0]=m;n=m.node_tree.nodes;l=m.node_tree.links;p=n['Principled BSDF'];p.inputs['Roughness'].default_value=.18;p.inputs['Specular IOR Level'].default_value=.5;w=n.new('ShaderNodeTexNoise');w.inputs['Scale'].default_value=1.4;w.inputs['Detail'].default_value=5;co=n.new('ShaderNodeNewGeometry');l.new(co.outputs['Position'],w.inputs['Vector']);b=n.new('ShaderNodeBump');b.inputs['Strength'].default_value=.55;b.inputs['Distance'].default_value=.25;l.new(w.outputs[0],b.inputs['Height']);l.new(b.outputs[0],p.inputs['Normal'])
    def raft(o,ln=6.4):
        o=np.array(o,float);rg=np.random.default_rng(1)
        for i in range(9): v,g=tube([o+[(i-4)*.31,-ln*.62+rg.uniform(-.1,.1),Z-.15],o+[(i-4)*.31,ln*.38,Z-.15]],[.155,.148],14);pt=Part(v,g,np.array([.52,.41,.31])*rg.uniform(.85,1.12),mat='plank');pt.rest=v[:,[1,0,2]];R.add(pt)
        for y in(-2.6,-.9,1.1):
            v,g=tube([o+[-1.5,y,Z+.055],o+[1.5,y,Z+.055]],[.055,.055],12);R.add(Part(v,g,(.47,.36,.27),mat='flat'))
            for i in range(9):
                a=np.linspace(0,2*np.pi,14);c=o+np.array([(i-4)*.31,y,Z+.04]);v,g=tube(c+np.c_[.03*np.sin(a),np.cos(a)*.085,np.sin(a)*.085],[.012]*14,6);R.add(Part(v,g,(.68,.56,.38),mat='flat'))
        v,g=tube([o+[-.95,1.55,Z],o+[-.95,1.55,Z+4.2]],[.075,.05],14);R.add(Part(v,g,(.50,.38,.28),mat='flat'))
        gx=np.linspace(-1.1,1.9,20);gz=np.linspace(.75,4.0,20);X,Y=np.meshgrid(gx,gz);yy=1.72+.32*np.sin((X+1.1)/3.0*np.pi)*np.sin((Y-.6)/3.5*np.pi);v=np.c_[X.ravel(),yy.ravel(),Y.ravel()]+o+[0,0,Z];g=[(r*20+c,r*20+c+1,r*20+c+21,r*20+c+20) for r in range(19) for c in range(19)];R.add(Part(v,g,(.84,.77,.62),mat='cloth'))
    sm=.55
    def crew(o):
        f=F['male'];A,rel=gripped(f);place(posed(f,A,rel,sm,1),(o[0]-.52,o[1],Z),-.15);oar(f,(o[0]-.52,o[1],Z),-.15,out=2.3)
        f=F['female'];A,rel=relaxed(f['J'],head=(-.12,0));place(posed(f,A,rel,sm,1),(o[0]+.52,o[1]-.05,Z),-.22)
    raft((0,0,0));crew((0,0));eye=Z+1.62
    R.shot(f'out/{nm}_{what}4.png',(0,-4,eye),(0,0,eye-.55),(900,600),fov=2*np.degrees(np.arctan(600/1080*np.tan(np.radians(30)))),samples=SS)
    R.shot(f'out/{nm}_{what}15.png',(0,-15,eye),(0,0,eye-.35),(450,420),fov=2*np.degrees(np.arctan(420/1080*np.tan(np.radians(30)))),samples=SS)
