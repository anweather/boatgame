# Reads the people's .fbx files back as Unity will: the bones and where each stands with the arms out, at most four bones a point, every shape a face needs, the counts, the size, and that each picture's squares are all told in parts.txt.
import os, sys
import bpy, numpy as np
from PIL import Image
from chosen import MODELS, who
from models import UNITY, t_pose
from pose import *

FACE = {'Smile', *folk.LOOKS, *folk.EYES, *[n.capitalize() for n in folk.FACE_NUMBERS]}


def read(name, folder):
    path, wrong = os.path.join(folder, name + '.fbx'), []
    T = t_pose(folk.shaped(who(name))['J'])
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=path)
    rig = next(o for o in bpy.data.objects if o.type == 'ARMATURE')
    if {b.name for b in rig.data.bones} != set(UNITY.values()):
        wrong.append('bones')
    off = max(np.linalg.norm(np.array(rig.matrix_world @ rig.pose.bones[UNITY[b]].head) - T.P[b]) for b in B.ORD)
    if off > .001:
        wrong.append(f'joints {off:.4f}')
    parts = dict(l.split()[:2] for l in open(os.path.join(folder, 'parts.txt')))[name]
    tell = {}
    for o in bpy.data.objects:
        if o.type != 'MESH':
            continue
        m = o.data
        m.calc_loop_triangles()
        tell[o.name] = len(m.loop_triangles)
        if any(abs(sum(g.weight for g in v.groups) - 1) > .01 or len(v.groups) > 4 for v in m.vertices):
            wrong.append('weights ' + o.name)
        if not m.has_custom_normals:
            wrong.append('normals ' + o.name)
        uv = np.zeros(len(m.loops) * 2, 'f4')
        m.uv_layers[0].data.foreach_get('uv', uv)
        x, y = np.floor(uv[::2] * 32).astype(int), np.floor((1 - uv[1::2]) * 32).astype(int)
        if (y * 32 + x).max() >= len(parts):
            wrong.append('colours ' + o.name)
        if o.name == 'Body':
            have = {k.name for k in m.shape_keys.key_blocks}
            if FACE - have:
                wrong.append('shapes ' + ' '.join(sorted(FACE - have)))
    near = sum(v for k, v in tell.items() if k not in ('Far', 'Shade'))
    if near > 12000 or tell['Far'] > 2100 or set(tell) - {'Hair', 'Hat'} != {'Body', 'Clothes', 'Far', 'Shade'}:
        wrong.append('pieces ' + str(tell))
    size = os.path.getsize(path)
    if size > 1000000 or Image.open(os.path.join(folder, name + '.png')).size != (32, 32):
        wrong.append('size')
    print(name, 'near', near, 'far', tell['Far'], 'colours', len(parts), size, 'bytes, joints off mm', round(off * 1000, 2), 'OK' if not wrong else 'WRONG ' + ', '.join(wrong), flush=True)


if __name__ == '__main__':
    for n in sys.argv[2:] or MODELS:
        read(n, sys.argv[1])
