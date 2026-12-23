import os, sys
import bpy, numpy as np
from PIL import Image

# Readies people for Unity: out/<name>.glb (models.py) to <folder>/<name>.fbx and <name>.png, its colours one flat colour a face on a small picture; the pieces joined to Body, Hair, Clothes, Hat, Far and Shade (the far head and hat on the chest, for the shadow of a player whose own head is not drawn).

HERE = os.path.dirname(os.path.abspath(__file__))
KEPT = ('Smile', 'Blink', 'Worry', 'Surprise', 'Effort', 'Laugh', 'UnderHat', 'Seated')
PIECES = dict(Body=('Body',), Hair=('Hair', 'Braid'), Clothes=('Shirt', 'Jersey', 'Shorts', 'Trousers', 'Wrap', 'Sash'), Hat=('Hat',), Far=('Far',))
SLOTS = dict(Body=('Plain', 'Eye'), Hair=('Plain',), Clothes=('Dye', 'Cloth'), Hat=('Plain', 'Dye'), Far=('Plain', 'Dye', 'Cloth'), Shade=('Plain',))
SIDE = 32


def only(o):
    bpy.ops.object.select_all(action='DESELECT')
    o.select_set(True)
    bpy.context.view_layer.objects.active = o


def joined(names, title):
    parts = [bpy.data.objects[n] for n in names if n in bpy.data.objects]
    if not parts:
        return None
    only(parts[0])
    for o in parts:
        o.select_set(True)
    if len(parts) > 1:
        bpy.ops.object.join()
    parts[0].name = parts[0].data.name = title
    return parts[0]


def shade(far):
    only(far)
    bpy.ops.object.duplicate()
    o = bpy.context.view_layer.objects.active
    o.name = o.data.name = 'Shade'
    head = o.vertex_groups['Head'].index
    on = np.array([sum(g.weight for g in v.groups if g.group == head) > .5 for v in o.data.vertices])
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.mesh.select_all(action='DESELECT')
    bpy.ops.object.mode_set(mode='OBJECT')
    for v in o.data.vertices:
        v.select = not on[v.index]
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.mesh.delete(type='VERT')
    bpy.ops.object.mode_set(mode='OBJECT')
    for g in list(o.vertex_groups):
        if g.name != 'UpperChest':
            o.vertex_groups.remove(g)
    o.vertex_groups['UpperChest'].add(range(len(o.data.vertices)), 1., 'REPLACE')
    return o


def slots(o, wanted):
    me = o.data
    was = [m.name.split('.')[0] for m in me.materials]
    index = np.array([p.material_index for p in me.polygons])
    now = np.array([wanted.index(was[i]) if was[i] in wanted else 0 for i in index])
    me.materials.clear()
    for w in wanted:
        me.materials.append(bpy.data.materials.get(w + '.kept') or named(w))
    me.polygons.foreach_set('material_index', now)


def named(w):
    m = bpy.data.materials.new(w + '.kept')
    m.use_nodes = False
    return m


def painted(objects, path):
    seen = {}
    for o in objects:
        me = o.data
        layer = me.color_attributes[0]
        colours = np.zeros(len(layer.data) * 4, np.float32)
        layer.data.foreach_get('color', colours)
        colours = colours.reshape(-1, 4)[:, :3]
        first = np.array([p.loop_start for p in me.polygons])
        corner = np.zeros(len(me.loops), int)
        me.loops.foreach_get('vertex_index', corner)
        at = corner[first] if layer.domain == 'POINT' else first
        c = colours[at]
        c = np.where(c <= .0031308, c * 12.92, 1.055 * np.clip(c, 1e-9, None) ** (1 / 2.4) - .055)
        c = np.clip(np.round(c * 255), 0, 255).astype(int)
        uv = me.uv_layers.new(name='Colours')
        out = np.zeros((len(me.loops), 2), np.float32)
        for p, k in zip(me.polygons, map(tuple, c)):
            i = seen.setdefault(k, len(seen))
            out[p.loop_start:p.loop_start + p.loop_total] = ((i % SIDE + .5) / SIDE, 1 - (i // SIDE + .5) / SIDE)
        uv.data.foreach_set('uv', out.ravel())
        for a in list(me.color_attributes):
            me.color_attributes.remove(a)
    if len(seen) > SIDE * SIDE:
        raise SystemExit(f'{len(seen)} colours, more than {SIDE * SIDE}')
    image = np.zeros((SIDE, SIDE, 3), np.uint8)
    for k, i in seen.items():
        image[i // SIDE, i % SIDE] = k
    Image.fromarray(image).save(path)
    return len(seen)


def ready(name, folder):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=os.path.join(HERE, 'out', name + '.glb'), bone_heuristic='TEMPERANCE')
    for o in list(bpy.data.objects):
        if o.name.startswith('Icosphere'):
            bpy.data.objects.remove(o)
    objects = [o for o in (joined(names, title) for title, names in PIECES.items()) if o]
    objects.append(shade(bpy.data.objects['Far']))
    for o in objects:
        slots(o, SLOTS[o.name])
        keys = o.data.shape_keys
        for k in list(keys.key_blocks) if keys else []:
            if k.name != 'Basis' and k.name not in KEPT:
                o.shape_key_remove(k)
    for m in list(bpy.data.materials):
        if not m.name.endswith('.kept'):
            bpy.data.materials.remove(m)
        else:
            m.name = m.name[:-5]
    count = painted(objects, os.path.join(folder, name + '.png'))
    path = os.path.join(folder, name + '.fbx')
    bpy.ops.export_scene.fbx(filepath=path, object_types={'ARMATURE', 'MESH'}, add_leaf_bones=False, bake_anim=False, mesh_smooth_type='OFF', use_mesh_modifiers=False, colors_type='NONE', apply_scale_options='FBX_SCALE_ALL')
    tell = {o.name: (len(o.data.loop_triangles) if o.data.calc_loop_triangles() is None else 0) for o in objects}
    print('READY', name, tell, count, 'colours', round(os.path.getsize(path) / 1e6, 2), 'MB', {o.name: [k.name for k in o.data.shape_keys.key_blocks][1:] for o in objects if o.data.shape_keys})


if __name__ == '__main__':
    folder = sys.argv[1]
    os.makedirs(folder, exist_ok=True)
    for name in sys.argv[2:]:
        ready(name, folder)
