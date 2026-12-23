import bpy,numpy as np,mathutils as M,math
from geo import srgb
first=[1]
def reset():
    if first: bpy.ops.wm.read_factory_settings(use_empty=True) if not bpy.data.images else None;first.clear()
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    for m in list(bpy.data.meshes): bpy.data.meshes.remove(m)
    s=bpy.context.scene;s.render.engine='CYCLES';s.cycles.use_denoising=True;s.view_settings.view_transform='Standard';s.view_settings.look='None';s.render.threads_mode='FIXED';s.render.threads=4;return s
_m={}
def mat(kind):
    name='M_'+kind
    if name in bpy.data.materials: return bpy.data.materials[name]
    m=bpy.data.materials.new(name);m.use_nodes=True;n=m.node_tree.nodes;l=m.node_tree.links;p=n['Principled BSDF'];a=n.new('ShaderNodeVertexColor');a.layer_name='Col'
    P=lambda k,v: p.inputs[k].__setattr__('default_value',v)
    col=a.outputs[0]
    def bump(tex,strength,dist):
        b=n.new('ShaderNodeBump');b.inputs['Strength'].default_value=strength;b.inputs['Distance'].default_value=dist;l.new(tex,b.inputs['Height']);l.new(b.outputs[0],p.inputs['Normal'])
    def coord(scale):
        at=n.new('ShaderNodeAttribute');at.attribute_name='rest';mp=n.new('ShaderNodeMapping');mp.inputs['Scale'].default_value=scale;l.new(at.outputs['Vector'],mp.inputs['Vector']);return mp.outputs[0]
    if kind=='skin': P('Roughness',.55);P('Specular IOR Level',.3);P('Subsurface Weight',.12);P('Subsurface Radius',(.012,.005,.003));P('Subsurface Scale',1.)
    elif kind=='eye': P('Roughness',.08);P('Specular IOR Level',.22)
    elif kind=='hair': P('Roughness',.5);P('Specular IOR Level',.35)
    elif kind=='flat': P('Roughness',.75);P('Specular IOR Level',.15)
    elif kind in('cloth','straw'):
        P('Roughness',.9);P('Specular IOR Level',.1);w=n.new('ShaderNodeTexNoise');w.inputs['Scale'].default_value=1;w.inputs['Detail'].default_value=3;l.new(coord((9,9,5)),w.inputs['Vector']);bump(w.outputs[0],.35,.02)
    elif kind=='wood':
        P('Roughness',.42);P('Specular IOR Level',.35)
        w=n.new('ShaderNodeTexNoise');w.inputs['Detail'].default_value=4;w.inputs['Scale'].default_value=1;l.new(coord((55,55,4)),w.inputs['Vector'])
        r=n.new('ShaderNodeValToRGB');r.color_ramp.elements[0].position=.36;r.color_ramp.elements[0].color=(.66,.6,.56,1);r.color_ramp.elements[1].position=.62;r.color_ramp.elements[1].color=(1.12,1.1,1.05,1);l.new(w.outputs[0],r.inputs[0])
        x=n.new('ShaderNodeMix');x.data_type='RGBA';x.blend_type='MULTIPLY';x.inputs[0].default_value=1;l.new(col,x.inputs[6]);l.new(r.outputs[0],x.inputs[7]);col=x.outputs[2];bump(w.outputs[0],.12,.004)
    elif kind=='plank':
        P('Roughness',.8);w=n.new('ShaderNodeTexNoise');w.inputs['Detail'].default_value=5;w.inputs['Scale'].default_value=1;l.new(coord((3,40,40)),w.inputs['Vector']);r=n.new('ShaderNodeValToRGB');r.color_ramp.elements[0].position=.3;r.color_ramp.elements[0].color=(.5,.46,.42,1);r.color_ramp.elements[1].position=.7;l.new(w.outputs[0],r.inputs[0]);x=n.new('ShaderNodeMix');x.data_type='RGBA';x.blend_type='MULTIPLY';x.inputs[0].default_value=1;l.new(col,x.inputs[6]);l.new(r.outputs[0],x.inputs[7]);col=x.outputs[2];bump(w.outputs[0],.3,.01)
    l.new(col,p.inputs['Base Color']);return m
def add(part,V=None,solid=0,coll=None,flip=False):
    V=part.V if V is None else V
    me=bpy.data.meshes.new('p');me.from_pydata([tuple(v) for v in V],[],[tuple(int(i) for i in f) for f in part.F]);me.validate(clean_customdata=False)
    c=me.color_attributes.new('Col','FLOAT_COLOR','POINT');c.data.foreach_set('color',np.c_[srgb(np.clip(part.C,0,1)),np.ones(len(V))].ravel())
    a=me.attributes.new('rest','FLOAT_VECTOR','POINT');a.data.foreach_set('vector',np.asarray(getattr(part,'rest',part.V)).ravel())
    me.polygons.foreach_set('use_smooth',[bool(part.smooth)]*len(me.polygons))
    o=bpy.data.objects.new('p',me);bpy.context.scene.collection.objects.link(o)
    if getattr(part,'texmat',None): me.materials.append(part.texmat());uv=me.uv_layers.new(name='UV');ix=np.zeros(len(me.loops),int);me.loops.foreach_get('vertex_index',ix);uv.data.foreach_set('uv',part.uv[ix].ravel())
    else: me.materials.append(mat(part.mat))
    if solid: s=o.modifiers.new('s','SOLIDIFY');s.thickness=solid;s.offset=0
    if part.smooth=='auto':
        bpy.context.view_layer.objects.active=o;o.select_set(True);bpy.ops.object.shade_smooth_by_angle(angle=.6);o.select_set(False)
    return o
def sun(d,strength,col=(1,1,1),ang=.02):
    s=bpy.data.lights.new('s','SUN');s.energy=strength;s.color=col;s.angle=ang;o=bpy.data.objects.new('s',s);o.rotation_euler=M.Vector(d).to_track_quat('-Z','Y').to_euler();bpy.context.scene.collection.objects.link(o)
def world(col,strength=1,seen=None):
    w=bpy.data.worlds.new('w');bpy.context.scene.world=w;w.use_nodes=True;n=w.node_tree.nodes;l=w.node_tree.links;b=n['Background'];b.inputs[0].default_value=(*srgb(col),1);b.inputs[1].default_value=strength
    if seen is not None:
        b2=n.new('ShaderNodeBackground')
        if callable(seen): seen(n,l,b2)
        else: b2.inputs[0].default_value=(*srgb(seen),1)
        lp=n.new('ShaderNodeLightPath');mx=n.new('ShaderNodeMixShader');l.new(lp.outputs[0],mx.inputs[0]);l.new(b.outputs[0],mx.inputs[1]);l.new(b2.outputs[0],mx.inputs[2]);l.new(mx.outputs[0],n['World Output'].inputs[0])
def plane(z,col,size=60,mat_='flat'):
    from geo import Part
    p=Part(np.array([[-size,-size,z],[size,-size,z],[size,size,z],[-size,size,z]],float),[(0,1,2,3)],col,mat=mat_);return add(p)
def studio():
    plane(0,(.81,.83,.80));world((.70,.75,.80),.75,(.70,.745,.775));sun((.45,.75,-.75),3.0,(1,.96,.9),.05)
def shot(path,loc,tgt,res,fov=None,ortho=None,samples=48):
    s=bpy.context.scene;d=bpy.data.cameras.new('c');o=bpy.data.objects.new('c',d);s.collection.objects.link(o);o.location=loc;o.rotation_euler=(M.Vector(tgt)-M.Vector(loc)).to_track_quat('-Z','Y').to_euler();d.sensor_fit='VERTICAL';d.clip_start=.02;d.clip_end=5000
    if ortho: d.type='ORTHO';d.ortho_scale=ortho
    else: d.angle=math.radians(fov)
    s.camera=o;s.render.resolution_x,s.render.resolution_y=res;s.cycles.samples=samples;s.cycles.max_bounces=4;s.render.filepath=path;s.render.image_settings.file_format='PNG';bpy.ops.render.render(write_still=True)
