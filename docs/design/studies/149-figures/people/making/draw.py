import folk, numpy as np, bpy
import render as R
from geo import srgb
from planes import group, group_normals


class Piece:
    def __init__(s, V, F, C, W=None, S=None, mat='flat', tuck=None, under=None):
        s.V = np.asarray(V, float)
        s.F = np.asarray(F, int)
        C = np.asarray(C, float)
        s.C = np.tile(C, (len(s.F), 1)) if C.ndim == 1 else C
        s.W = W
        s.S = np.zeros_like(s.V) if S is None else S
        s.mat = mat
        s.tuck = tuck
        s.morphs = {}
        s.g = np.arange(len(s.F))
        s.part = np.zeros(len(s.F), int)

    def cut(s, degrees):
        s.g = group(s.V, s.F, s.C, degrees)
        return s

    def only(s, keep):
        F, C = s.F[keep], s.C[keep]
        u = np.unique(F)
        m = -np.ones(len(s.V), int)
        m[u] = np.arange(len(u))
        p = Piece(s.V[u], m[F], C, None if s.W is None else s.W[u], s.S[u], s.mat, None if s.tuck is None else s.tuck[u])
        p.morphs = {k: v[u] for k, v in s.morphs.items()}
        p.g = np.unique(s.g[keep], return_inverse=True)[1]
        p.part = s.part[keep]
        return p


def join(ps):
    o, F = 0, []
    for p in ps:
        F.append(p.F + o)
        o += len(p.V)
    q = Piece(np.concatenate([p.V for p in ps]), np.concatenate(F), np.concatenate([p.C for p in ps]),
              None if ps[0].W is None else np.concatenate([p.W for p in ps]), np.concatenate([p.S for p in ps]), ps[0].mat)
    at, gs = 0, []
    for p in ps:
        gs.append(p.g + at)
        at += p.g.max() + 1
    q.g = np.concatenate(gs)
    q.part = np.concatenate([p.part for p in ps])
    if all(p.morphs for p in ps):
        q.morphs = {n: np.concatenate([p.morphs[n] for p in ps]) for n in ps[0].morphs}
    if any(p.tuck is not None for p in ps):
        q.tuck = np.concatenate([p.V if p.tuck is None else p.tuck for p in ps])
    return q


def material(kind):
    if kind == 'eye':
        return R.mat('eye')
    name = 'P_' + kind
    if name in bpy.data.materials:
        return bpy.data.materials[name]
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    n, l = m.node_tree.nodes, m.node_tree.links
    p = n['Principled BSDF']
    a = n.new('ShaderNodeVertexColor')
    a.layer_name = 'Col'
    l.new(a.outputs[0], p.inputs['Base Color'])
    p.inputs['Roughness'].default_value = .78
    p.inputs['Specular IOR Level'].default_value = .18
    return m


def put(p, V=None, N=None):
    V = p.V if V is None else V
    if N is None:
        N = np.repeat(group_normals(V, p.F, p.g)[:, None], 3, 1)
    me = bpy.data.meshes.new('p')
    me.from_pydata([tuple(v) for v in V], [], p.F.tolist())
    c = me.color_attributes.new('Col', 'FLOAT_COLOR', 'CORNER')
    rgb = np.c_[srgb(np.clip(p.C, 0, 1)), np.ones(len(p.C))]
    c.data.foreach_set('color', np.repeat(rgb, 3, 0).ravel())
    o = bpy.data.objects.new('p', me)
    bpy.context.scene.collection.objects.link(o)
    me.materials.append(material(p.mat))
    me.polygons.foreach_set('use_smooth', [True] * len(me.polygons))
    me.normals_split_custom_set(N.reshape(-1, 3).tolist())
    return o
