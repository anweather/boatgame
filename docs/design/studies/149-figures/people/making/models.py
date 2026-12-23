import json, struct, sys
from pose import *
import crowd as K

UNITY = {'Root': 'Root', 'pelvis': 'Hips', 'spine_01': 'Spine', 'spine_02': 'Chest', 'spine_03': 'UpperChest', 'neck_01': 'Neck', 'head': 'Head'}
for q, side in (('l', 'Left'), ('r', 'Right')):
    for a, b in (('clavicle', 'Shoulder'), ('upperarm', 'UpperArm'), ('lowerarm', 'LowerArm'), ('hand', 'Hand'), ('thigh', 'UpperLeg'), ('calf', 'LowerLeg'), ('foot', 'Foot'), ('ball', 'Toes')):
        UNITY[f'{a}_{q}'] = side + b
    for g, n in (('thumb', 'Thumb'), ('index', 'Index'), ('middle', 'Middle'), ('ring', 'Ring'), ('pinky', 'Little')):
        for i, part in ((1, 'Proximal'), (2, 'Intermediate'), (3, 'Distal')):
            UNITY[f'{g}_0{i}_{q}'] = side + n + part

turned = lambda X: np.stack([X[..., 0], X[..., 2], -X[..., 1]], -1)
AXES = np.array([[1., 0, 0], [0, 0, 1], [0, -1, 0]])


def t_pose(J):
    A, rel = B.legs(J, wide=.09, turn=0), {}
    for q, sg in (('l', 1), ('r', -1)):
        A['upperarm_' + q] = align(dirs(J, 'upperarm_' + q, 'lowerarm_' + q), (sg, 0, 0))
        A['lowerarm_' + q] = align(dirs(J, 'lowerarm_' + q, 'hand_' + q), (sg, 0, 0))
        f, n = handframe(J, q)
        A['hand_' + q] = fr3((sg, 0, 0), (0, 0, -1)) @ fr3(f, n).T
    return B.Rig(J).solve(A, rel)


def quaternion(R_):
    from mathutils import Matrix
    q = Matrix(R_.tolist()).to_quaternion().normalized()
    return [q.x, q.y, q.z, q.w]


class File:
    def __init__(s):
        s.blob, s.views, s.accessors = b'', [], []

    def view(s, a, target=None):
        s.blob += b'\0' * (-len(s.blob) % 4)
        v = dict(buffer=0, byteOffset=len(s.blob), byteLength=a.nbytes)
        if target:
            v['target'] = target
        s.views.append(v)
        s.blob += a.tobytes()
        return len(s.views) - 1

    def add(s, a, kind, code, target=34962, norm=False, ends=False):
        o = dict(bufferView=s.view(a, target), componentType=code, count=len(a), type=kind)
        if norm:
            o['normalized'] = True
        if ends:
            o['min'], o['max'] = a.min(0).tolist(), a.max(0).tolist()
        s.accessors.append(o)
        return len(s.accessors) - 1

    def sparse(s, a):
        a = a.astype('<f4')
        i = np.where(np.linalg.norm(a, axis=1) > 1e-4)[0]
        if len(i) == 0:
            i = np.array([0])
        o = dict(componentType=5126, count=len(a), type='VEC3', min=np.minimum(a[i].min(0), 0).tolist(), max=np.maximum(a[i].max(0), 0).tolist(),
                 sparse=dict(count=len(i), indices=dict(bufferView=s.view(i.astype('<u2')), componentType=5123), values=dict(bufferView=s.view(a[i]))))
        s.accessors.append(o)
        return len(s.accessors) - 1


def primitive(out, q, colours, targets, material):
    n = np.repeat(group_normals(q.V, q.F, q.g), 3, 0)
    v = q.F.ravel()
    c = np.repeat(np.c_[np.round(np.clip(srgb(np.clip(colours, 0, 1)), 0, 1) * 255), 255 - 8 * q.part], 3, 0)
    key = np.c_[v, np.round(n * 500), c]
    _, first, index = np.unique(key, axis=0, return_index=True, return_inverse=True)
    index = index.ravel()
    v, n, c = v[first], n[first], c[first]
    w = q.W[v]
    top = np.argsort(-w, 1)[:, :4]
    k = np.take_along_axis(w, top, 1)
    k = k / k.sum(1, keepdims=True)
    b = np.round(k * 255).astype(int)
    b[:, 0] += 255 - b.sum(1)
    top[b == 0] = 0
    at = dict(POSITION=out.add(turned(q.V[v]).astype('<f4'), 'VEC3', 5126, ends=True), NORMAL=out.add(turned(n).astype('<f4'), 'VEC3', 5126),
              COLOR_0=out.add(c.astype('u1'), 'VEC4', 5121, norm=True),
              JOINTS_0=out.add(top.astype('u1'), 'VEC4', 5121), WEIGHTS_0=out.add(b.astype('u1'), 'VEC4', 5121, norm=True))
    p = dict(attributes=at, indices=out.add(index.astype('<u2'), 'SCALAR', 5123, 34963), material=material)
    if targets:
        p['targets'] = [dict(POSITION=out.sparse(turned(t[v]))) for t in targets]
    return p


def named():
    people, own = dict(folk.P), K.crowd()
    for i, p in enumerate(own):
        key = p['trade'].lower() if p['age'] > 0 else f"child {sum(q['age'] < 0 for q in own[:i + 1])}"
        people[key] = p
        people[key + ' in own clothes'] = dict(p, dress=K.abroad(p, i))
    return people


def write(name, path, who=None):
    who = who or named()[name]
    near, far = person(name, p=who, morphs=True), person(name, p=who, far=True)
    p, d = near['p'], near['d']
    J = d['J']
    out = File()
    bones = B.ORD
    rig = t_pose(J)
    floor = d['V'][:13380][:, 2].min()
    turn = lambda R_: AXES @ R_ @ AXES.T
    nodes = []
    for b in bones:
        up = mh.PAR[b]
        R_ = rig.R[b] if not up else rig.R[up].T @ rig.R[b]
        t = J[b][0] - (J[up][0] if up else np.zeros(3))
        nodes.append(dict(name=UNITY[b], translation=turned(t).tolist(), rotation=quaternion(turn(R_)), children=[]))
        if up:
            nodes[bones.index(up)]['children'].append(len(nodes) - 1)
    for n in nodes:
        if not n['children']:
            del n['children']
    order = [bones.index(b) for b in mh.BN]
    ibm = np.tile(np.eye(4), (len(mh.BN), 1, 1))
    for i, b in enumerate(mh.BN):
        ibm[i, 3, :3] = -turned(J[b][0])
    skin = dict(joints=order, skeleton=0, inverseBindMatrices=out.add(ibm.reshape(-1, 16).astype('<f4'), 'MAT4', 5126, None), name='People')
    crew = CREW[p['crew']]
    lin = lambda c: [*srgb(np.asarray(c, float)).tolist(), 1.]
    mats = [dict(name='Plain', pbrMetallicRoughness=dict(metallicFactor=0, roughnessFactor=.8)),
            dict(name='Dye', doubleSided=True, pbrMetallicRoughness=dict(metallicFactor=0, roughnessFactor=.85, baseColorFactor=lin(crew))),
            dict(name='Cloth', doubleSided=True, pbrMetallicRoughness=dict(metallicFactor=0, roughnessFactor=.85)),
            dict(name='Eye', pbrMetallicRoughness=dict(metallicFactor=0, roughnessFactor=.25))]
    meshes, tops = [], []
    numbers = list(folk.LOOKS) + list(folk.EYES) + list(folk.FACE_NUMBERS)

    def mesh(title, qs, names):
        prims = []
        for q, m in qs:
            c = np.clip(q.C / crew, 0, 1) if m == 1 else q.C
            t = []
            for n in names:
                t.append(q.S if n == 'Smile' else (q.tuck - q.V if q.tuck is not None else np.zeros_like(q.V)) if n == 'UnderHat' else q.morphs.get(n, np.zeros_like(q.V)))
            prims.append(primitive(out, q, c, t, m))
        e = dict(name=title, primitives=prims)
        if names:
            e['weights'] = [0.] * len(names)
            e['extras'] = dict(targetNames=[n if n in ('Smile', 'UnderHat', 'Seated', *folk.LOOKS, *folk.EYES) else n.capitalize() for n in names])
        meshes.append(e)
        nodes.append(dict(name=title, mesh=len(meshes) - 1, skin=0))
        tops.append(len(nodes) - 1)

    P_ = near['parts']
    head = [(P_['skin'], 0)] + [(P_[a], 3 if a == 'eyes' else 0) for a in ('teeth', 'brows', 'lines', 'marks', 'beard', 'eyes') if a in P_]
    mesh('Body', head, ['Smile'] + numbers)
    if 'hair' in P_:
        mesh('Hair', [(P_['hair'], 0)], ['UnderHat'] + numbers)
    tails = [P_[a] for a in P_ if a.startswith('tail')]
    if tails:
        mesh('Braid', [(join(tails), 0)], [])
    for a, title in (('shirt', p.get('top', 'shirt').capitalize()), ('lower', 'Skirt' if p.get('top') == 'robe' else p['wear'].capitalize()), ('over', 'Sheepskin'), ('feet', p.get('feet', '').capitalize()), ('sash', 'Sash')):
        if a in P_:
            mesh(title, [(P_[a], 1 if P_[a].dye else 2)], ['Seated'] if 'Seated' in P_[a].morphs else [])
    for a, tag in ((P_['hat'], ''), ):
        band = (np.abs(a.C - crew).max(1) < 1e-6)
        mesh(p.get('on', 'hat').capitalize(), [(a.only(~band), 0)] + ([(a.only(band), 1)] if band.any() else []), numbers)
    F_ = far['parts']
    band = np.abs(F_['hat'].C - crew).max(1) < 1e-6
    plain = [F_[a] for a in ('skin', 'hair', 'beard', 'eyes') if a in F_]
    for q in plain:
        q.S = np.zeros_like(q.V)
    for q in F_.values():
        q.morphs = {'Seated': q.morphs.get('Seated', np.zeros_like(q.V))}
    dyed = [q for a, q in F_.items() if q.dye] + ([F_['hat'].only(band)] if band.any() else [])
    cloth = [q for a, q in F_.items() if a in ('shirt', 'lower', 'over', 'feet') and not q.dye]
    mesh('Far', [(join(plain + [F_['hat'].only(~band)]), 0), (join(dyed), 1)] + ([(join(cloth), 2)] if cloth else []), ['Seated'])
    facts = dict(person=p.get('trade') or folk.NAMES.get(name, name), height=p['height'], trianglesNear=count(near), trianglesFar=count(far), numbers=p['face'], base='MakeHuman core assets, CC0')
    doc = dict(asset=dict(version='2.0', generator='boat game people, making/models.py', copyright='CC0: shaped on MakeHuman core assets'), scene=0, scenes=[dict(nodes=[0] + tops)], nodes=nodes, meshes=meshes,
               skins=[skin], materials=mats, accessors=out.accessors, bufferViews=out.views, buffers=[dict(byteLength=len(out.blob))], extras=facts)
    text = json.dumps(doc, separators=(',', ':')).encode()
    text += b' ' * (-len(text) % 4)
    blob = out.blob + b'\0' * (-len(out.blob) % 4)
    whole = struct.pack('<4sII', b'glTF', 2, 28 + len(text) + len(blob)) + struct.pack('<I4s', len(text), b'JSON') + text + struct.pack('<I4s', len(blob), b'BIN\0') + blob
    open(path, 'wb').write(whole)
    print(name, count(near), count(far), round(len(whole) / 1e6, 2), 'MB', {a: len(q.F) for a, q in P_.items()}, flush=True)
    return facts


if __name__ == '__main__':
    to = os.path.join(folk.HERE, '..', 'models')
    os.makedirs(to, exist_ok=True)
    for name in sys.argv[1:]:
        write(name, os.path.join(to, name.replace(' ', '-') + '.glb'))
