# Writes every move as a small glTF animation on the 53 bones, reads each back into Blender against the numbers it came from, and measures how far a hand is off on the other people.
import json, struct, sys
from stage import *
from models import File, UNITY, AXES, turned, quaternion

TO = os.path.join(folk.HERE, '..', 'moves')
TIGHT = np.radians(.22)


def fewer(t, v, far):
    keep = {0, len(t) - 1}
    todo = [(0, len(t) - 1)]
    while todo:
        a, b = todo.pop()
        if b - a < 2:
            continue
        u = ((t[a + 1:b] - t[a]) / (t[b] - t[a]))[:, None]
        e = far(v[a] * (1 - u) + v[b] * u, v[a + 1:b])
        i = int(e.argmax())
        if e[i] > 1:
            keep.add(a + 1 + i)
            todo += [(a, a + 1 + i), (a + 1 + i, b)]
    return np.array(sorted(keep))


def angle(p, q):
    p = p / np.linalg.norm(p, axis=1, keepdims=True)
    return 2 * np.arccos(np.clip(np.abs((p * q).sum(1)), 0, 1)) / TIGHT


def looks_of(face):
    out = {c: v for c, v in face.items() if c not in ('gx', 'gy')}
    for c, a, b in (('gx', 'LookLeft', 'LookRight'), ('gy', 'LookUp', 'LookDown')):
        if c in face:
            out[a], out[b] = np.clip(face[c], 0, 1), np.clip(-face[c], 0, 1)
    return {c: np.clip(v, 0, 1) for c, v in out.items() if np.abs(v).max() > .01}


def write(name):
    m = MOVES[name]
    who = 'boy' if m.child else 'man'
    b, c = someone(who), clip(name)
    J, out = b.J, File()
    turn = lambda R_: AXES @ R_ @ AXES.T
    W = mats(c.D) @ np.array([b.T[x] for x in B.ORD])[None]
    nodes, index = [], {x: i for i, x in enumerate(B.ORD)}
    for x in B.ORD:
        up = mh.PAR[x]
        R_ = b.T[x] if not up else b.T[up].T @ b.T[x]
        nodes.append(dict(name=UNITY[x], translation=[round(float(v), 6) for v in turned(J[x][0] - (J[up][0] if up else np.zeros(3)))], rotation=[round(float(v), 6) for v in quaternion(turn(R_))]))
        if up:
            nodes[index[up]].setdefault('children', []).append(index[x])
    t = c.t.astype(float)
    samplers, channels, times = [], [], {}

    def timed(k):
        key = tuple(k)
        if key not in times:
            a = t[k].astype('<f4')
            i = out.add(a, 'SCALAR', 5126, None)
            out.accessors[i].update(min=[float(a.min())], max=[float(a.max())])
            times[key] = i
        return times[key]

    def channel(node, path, k, o):
        samplers.append(dict(input=timed(k), output=o))
        channels.append(dict(sampler=len(samplers) - 1, target=dict(node=node, path=path)))

    for x in B.ORD:
        up = mh.PAR[x]
        local = W[:, index[x]] if not up else np.swapaxes(W[:, index[up]], -1, -2) @ W[:, index[x]]
        q = steady(quats(AXES @ local @ AXES.T))
        if angle(q, np.repeat([nodes[index[x]]['rotation']], len(q), 0)).max() < 1:
            continue
        k = np.array([0]) if angle(q, q[:1].repeat(len(q), 0)).max() < 1 else fewer(t, q, angle)
        channel(index[x], 'rotation', k, out.add(np.round(q[k] * 32767).astype('<i2'), 'VEC4', 5122, None, norm=True))
    p = turned(J['pelvis'][0] - J['Root'][0] + c.P * b.hipz)
    channel(index['pelvis'], 'translation', k := fewer(t, p, lambda a, e: np.linalg.norm(a - e, axis=1) / .0008), out.add(p[k].astype('<f4'), 'VEC3', 5126, None))
    meshes, looks, tops = [], looks_of(c.face), [0]
    ibm = np.tile(np.eye(4), (len(B.ORD), 1, 1))
    ibm[:, 3, :3] = [-turned(J[x][0]) for x in B.ORD]
    skin = dict(joints=list(range(len(B.ORD))), skeleton=0, inverseBindMatrices=out.add(ibm.reshape(-1, 16).astype('<f4'), 'MAT4', 5126, None), name='People')
    if looks:
        flat = out.add(np.array([[0, 0, 0], [1e-4, 0, 0], [0, 1e-4, 0]], '<f4'), 'VEC3', 5126, ends=True)
        still = out.add(np.zeros((3, 3), '<f4'), 'VEC3', 5126, ends=True)
        meshes = [dict(name='Body', primitives=[dict(attributes=dict(POSITION=flat, JOINTS_0=out.add(np.zeros((3, 4), 'u1'), 'VEC4', 5121), WEIGHTS_0=out.add(np.tile(np.array([[255, 0, 0, 0]], 'u1'), (3, 1)), 'VEC4', 5121, norm=True)), targets=[dict(POSITION=still)] * len(looks))], weights=[0.] * len(looks), extras=dict(targetNames=list(looks)))]
        nodes.append(dict(name='Body', mesh=0, skin=0))
        tops.append(len(nodes) - 1)
        v = np.stack(list(looks.values()), 1)
        k = fewer(t, v, lambda a, e: np.abs(a - e).max(1) / .015)
        channel(len(nodes) - 1, 'weights', k, out.add(np.round(v[k] * 255).astype('u1').ravel(), 'SCALAR', 5121, None, norm=True))
    doc = dict(asset=dict(version='2.0', generator='boat game people, making/clips.py'), scene=0, scenes=[dict(nodes=tops)], nodes=nodes, skins=[skin], animations=[dict(name=name, samplers=samplers, channels=channels)], accessors=out.accessors, bufferViews=out.views,
               buffers=[dict(byteLength=len(out.blob))], extras=dict(move=name, loop=m.loop, seconds=m.seconds, body=who, kind=m.kind, what=m.doc))
    if meshes:
        doc['meshes'] = meshes
    text = json.dumps(doc, separators=(',', ':')).encode()
    text += b' ' * (-len(text) % 4)
    blob = out.blob + b'\0' * (-len(out.blob) % 4)
    whole = struct.pack('<4sII', b'glTF', 2, 28 + len(text) + len(blob)) + struct.pack('<I4s', len(text), b'JSON') + text + struct.pack('<I4s', len(blob), b'BIN\0') + blob
    os.makedirs(TO, exist_ok=True)
    open(os.path.join(TO, name + '.glb'), 'wb').write(whole)
    return len(whole)


def check(name):
    path = os.path.join(TO, name + '.glb')
    m = MOVES[name]
    b, c = someone('boy' if m.child else 'man'), clip(name)
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.context.scene.render.fps = RATE
    bpy.ops.import_scene.gltf(filepath=path)
    rig = next(o for o in bpy.data.objects if o.type == 'ARMATURE')
    worst = 0
    for i in np.linspace(0, len(c.t) - 1, 5).astype(int):
        bpy.context.scene.frame_set(int(i))
        got = played(b, mats(c.D[i]), c.P[i]).solve()
        for x in ('hand_l', 'hand_r', 'foot_l', 'foot_r', 'head'):
            worst = max(worst, np.linalg.norm(np.array(rig.matrix_world @ rig.pose.bones[UNITY[x]].head) - got.P[x] + b.J['Root'][0] * 0))
    size = os.path.getsize(path)
    good = size < 60000 and worst < .012
    return dict(name=name, kind=m.kind, seconds=m.seconds, loop=m.loop, body='child' if m.child else 'grown', bytes=size, off_mm=round(float(worst) * 1000, 1), bones=len(rig.pose.bones), what=m.doc, good=bool(good))


def drift(who):
    b = someone(who)
    out = []
    for name in ('Clap', 'Thanks', 'Hush', 'Hark', 'ShieldEyes', 'StiltSame', 'WarmHands', 'MendNet', 'SitByFire'):
        ref, own = clip(name, 'boy' if b.p['age'] < 0 else 'man'), clip(name, who)
        for i in range(0, len(ref.t), 6):
            p, q = played(b, mats(ref.D[i]), ref.P[i]).solve(), played(b, mats(own.D[i]), own.P[i]).solve()
            out.append([np.linalg.norm(p.P['hand_' + s_] - q.P['hand_' + s_]) for s_ in 'lr'])
    return np.array(out).max(1)


if __name__ == '__main__':
    what, k, n = sys.argv[1], int(sys.argv[2]), int(sys.argv[3])
    if what == 'moves':
        rows = []
        for name in list(MOVES)[k::n]:
            write(name)
            rows.append(check(name))
        json.dump(rows, open(os.path.join(folk.OUT, f'moves-{k}.json'), 'w'))
        for r in rows:
            if not r['good']:
                print('WRONG', r['name'], r['bytes'], r['off_mm'])
        print(len(rows), 'moves, largest', max(r['bytes'] for r in rows), 'bytes, furthest off', max(r['off_mm'] for r in rows), 'mm')
    if what == 'drift':
        for who in [*K.GROWN, *KIDS][k::n]:
            d = drift(who)
            print(who, 'middle', round(np.median(d) * 100, 1), 'cm, worst', round(d.max() * 100, 1), 'cm', flush=True)
    if what == 'list':
        rows = [r for i in range(n) for r in json.load(open(os.path.join(folk.OUT, f'moves-{i}.json')))]
        order = list(MOVES)
        rows.sort(key=lambda r: order.index(r['name']))
        json.dump([{c: v for c, v in r.items() if c not in ('good', 'off_mm', 'bones')} for r in rows], open(os.path.join(TO, 'moves.json'), 'w'), indent=1)
        print(len(rows), 'moves', sum(r['bytes'] for r in rows), 'bytes, all good' if all(r['good'] for r in rows) else 'bytes, SOME WRONG')
