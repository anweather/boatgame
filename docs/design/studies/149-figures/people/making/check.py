import sys, glob, os, json
from scene import *

names = sys.argv[1:] or [os.path.basename(p)[:-4] for p in sorted(glob.glob(os.path.join(folk.HERE, '../models/*.glb')))]
studio()
for i, n in enumerate(names):
    path = os.path.join(folk.HERE, '../models', n + '.glb')
    before = set(bpy.data.objects)
    bpy.ops.import_scene.gltf(filepath=path)
    new = [o for o in bpy.data.objects if o not in before]
    rig = next(o for o in new if o.type == 'ARMATURE')
    near = sum(len(o.data.loop_triangles) if o.data.calc_loop_triangles() is None else 0 for o in new if o.type == 'MESH' and not o.name.startswith(('Far', 'Icosphere')))
    far = sum(len(o.data.loop_triangles) if o.data.calc_loop_triangles() is None else 0 for o in new if o.name.startswith('Far'))
    bad = 0
    for o in new:
        if o.type == 'MESH' and not o.name.startswith('Icosphere'):
            bad += sum(1 for v in o.data.vertices if abs(sum(g.weight for g in v.groups) - 1) > .01 or len(v.groups) > 4)
        if o.name.startswith(('Far', 'Icosphere')):
            o.hide_render = True
        if o.type == 'MESH' and o.data.shape_keys:
            for k in o.data.shape_keys.key_blocks:
                if k.name in ('Smile', 'UnderHat'):
                    k.value = 1
    size = os.path.getsize(path)
    print(n, 'near', near, 'far', far, 'bones', len(rig.data.bones), 'bad weights', bad, round(size / 1e6, 2), 'MB', 'OK' if near <= 12000 and far <= 2100 and not bad and size < 3e6 else 'WRONG')
    rig.location.x = i * 1.95
R.shot(os.path.join(folk.OUT, 'models.png'), (.975 * (len(names) - 1) + 2, -14, 2.2), (.975 * (len(names) - 1), 0, .95), (420 * len(names), 440), ortho=2.05, samples=10)
