# The moves, the bodies and the people written as the game's own small data files, and what this Python gets for them kept for the game's C# to be held to (core/Tests.People/python).
import struct, sys
from clips import fewer, looks_of
from game_models import MODELS, who, TEN, OWN
from stage import *
from models import UNITY
import wear, life
from seeded import Picks

HOME = os.path.join(folk.HERE, '../../../../../..')
PEOPLE = os.path.join(HOME, 'unity/Assets/Boat/People')
HELD = os.path.join(HOME, 'core/Tests.People/python')
TIGHT = np.radians(.10)
ANCHORS = ['world', 'hip', 'knee', 'belly', 'chest', 'mouth', 'eye', 'ear', 'brow']
GROUPS = ['hips', 'legs', 'trunk', 'head', 'left', 'right']
FACES = ['Smile', *folk.LOOKS, 'LookX', 'LookY']
KIND = {'gesture': 0, 'rest': 1, 'work': 2, 'go': 3, 'child': 4, 'sailor': 5}
MANY = {b: i for i, b in enumerate(B.ORD)}
PALM_ALONG, PALM_OUT = -.025, .022

spot = lambda v: np.stack([-v[..., 0], v[..., 2], -v[..., 1]], -1)
turn = lambda q: np.stack([q[..., 0], -q[..., 2], q[..., 1], q[..., 3]], -1)


def group_of(b):
    if b in ('Root', 'pelvis'):
        return 0
    if b.startswith(('thigh', 'calf', 'foot', 'ball')):
        return 1
    if b.startswith('spine'):
        return 2
    if b in ('neck_01', 'head'):
        return 3
    return 4 if b.endswith('_l') else 5


GROUP = np.array([group_of(b) for b in B.ORD])


def angle(p, q):
    p = p / np.linalg.norm(p, axis=1, keepdims=True)
    return 2 * np.arccos(np.clip(np.abs((p * q).sum(1)), 0, 1)) / TIGHT


def packed(q):
    q = q / np.linalg.norm(q)
    i = int(np.abs(q).argmax())
    q = q * (1 if q[i] >= 0 else -1)
    n = i
    for j in range(4):
        if j != i:
            n = n << 15 | int(np.clip(round((q[j] * math_r2 * .5 + .5) * 32767), 0, 32767))
    return n.to_bytes(6, 'little')


math_r2 = float(np.sqrt(2))


def local(D):
    W = mats(D)
    out = W.copy()
    for b in B.ORD:
        if mh.PAR[b]:
            out[:, MANY[b]] = np.swapaxes(W[:, MANY[mh.PAR[b]]], -1, -2) @ W[:, MANY[b]]
    return steady(quats(out))


def anchor(b, rig, of, q):
    if of == 'world':
        return np.zeros(3), np.eye(3)
    if of == 'hip':
        return rig.P['thigh_' + q], rig.R['pelvis']
    if of == 'knee':
        return rig.P['calf_' + q], np.eye(3)
    bone, p = b.marks[of]
    return rig.at(bone, p * ([sign(q), 1, 1] if of == 'ear' else 1)), rig.R[bone]


def palm(b, q):
    f, n = handframe(b.J, q)
    kn = np.mean([b.J[f'{g}_01_{q}'][0] for g in FINGERS], 0)
    return kn + f * PALM_ALONG * b.k + n * PALM_OUT * b.k - b.J['hand_' + q][0]


def meetings(m, b, c):
    out = []
    n = len(c.t)
    for q in SIDES:
        keys = [(at, v) for at, key in m.keys for name, v in key.items() if name in (q, 'both')]
        spans_ = []
        if m.hands and q in m.hands(.5, dict(PLAIN)):
            spans_ = [m.hands(.5, dict(PLAIN))[q]['of'], m.hands(.5, dict(PLAIN))[q]['touch']]
            spans_ = [(spans_[0], spans_[1], np.ones(n))] if spans_[0] in ANCHORS and not keys else spans_ and []
            if m.name == 'Clap':
                spans_ = []
        for of in ANCHORS:
            w = [(at, 0. if v == REST or v['of'] != of else 1.) for at, v in keys]
            if any(x for _, x in w):
                ts, vs = zip(*w)
                touch = next(v['touch'] for _, v in keys if v != REST and v['of'] == of)
                spans_.append((of, touch, np.interp(c.t, ts, vs)))
        for of, touch, w in spans_:
            P, by = [], touch == 'palm'
            for i in range(n):
                rig = played(b, mats(c.D[i]), c.P[i]).solve()
                at, Q3 = anchor(b, rig, of, q)
                p = rig.at('hand_' + q, b.J['hand_' + q][0] + (palm(b, q) if by else 0))
                P.append(Q3.T @ (p - at) / b.k)
            out.append((SIDES.index(q), ANCHORS.index(of), by, w, spot(np.array(P))))
    return out


def number(v, f):
    v = np.round(np.asarray(v, float) * f).astype(int)
    assert np.abs(v).max() < 32768
    return v.astype('<i2').tobytes()


def write(name, still):
    m = MOVES[name]
    b, c = someone('boy' if m.child else 'man'), clip(name)
    t = c.t.astype(float)
    L = local(c.D)
    tracks = b''
    count_ = 0
    for i, x in enumerate(B.ORD):
        q = turn(L[:, i])
        if angle(q, np.repeat([[0, 0, 0, 1.]], len(q), 0)).max() < 1:
            continue
        k = np.array([0]) if angle(q, q[:1].repeat(len(q), 0)).max() < 1 else fewer(t, q, angle)
        tracks += bytes([i, len(k), *k]) + b''.join(packed(q[j]) for j in k)
        count_ += 1
    P = spot(c.P)
    k = fewer(t, P, lambda a, e: np.linalg.norm(a - e, axis=1) / .0008)
    hips = bytes([len(k), *k]) + number(P[k], 8192)
    face, faces = b'', 0
    looks = {('LookX' if n == 'gx' else 'LookY' if n == 'gy' else n): v for n, v in c.face.items() if np.abs(v).max() > .01}
    for n, v in looks.items():
        k = fewer(t, v[:, None], lambda a, e: np.abs(a - e).max(1) / .012)
        face += bytes([FACES.index(n), len(k), *k]) + np.round(v[k] * 100).astype('i1').tobytes()
        faces += 1
    meet, met = b'', 0
    for q, of, by, w, at in meetings(m, b, c):
        k = fewer(t, np.c_[at, w * .2], lambda a, e: np.abs(a - e).max(1) / .0015)
        meet += bytes([q, of, int(by), len(k), *k]) + number(at[k], 8192) + np.round(w[k] * 255).astype('u1').tobytes()
        met += 1
    far = np.degrees(angle(L.reshape(-1, 4), np.tile(still, (len(L), 1))) * TIGHT).reshape(len(L), -1).max(0)
    owns = 0
    for g in range(6):
        if far[GROUP == g].max() > (6 if g in (4, 5, 1) else 2.5) or g == 0 and np.linalg.norm(c.P - c.P[:1], axis=1).max() * b.hipz > .05:
            owns |= 1 << g
    if name in ('Stand', 'Hark'):
        owns = 63
    flags = m.loop | (name in LOOSE) << 1 | bool(m.child) << 2 | KIND.get(m.kind, 6) << 4
    whole = b'BPM1' + struct.pack('<BBBfBBB', flags, owns, len(t), m.seconds, count_, faces, met) + tracks + hips + face + meet
    path = os.path.join(PEOPLE, 'Moves', name + '.bytes')
    os.makedirs(os.path.dirname(path), exist_ok=True)
    open(path, 'wb').write(whole)
    return len(whole), [GROUPS[g] for g in range(6) if owns >> g & 1], [(SIDES[q], ANCHORS[o]) for q, o, *_ in meetings(m, b, c)] if met else []


line = lambda *v: ' '.join(f'{x:.5g}' if isinstance(x, (float, np.floating)) else str(x) for x in v) + '\n'


def body_lines(name, b):
    J, T = b.J, t_pose(b.J)
    out = line('body', name, float(b.p['height']), float(b.k), float(b.hipz), float(b.stoop), 'child' if b.p['age'] < 0 else 'grown')
    for x in B.ORD:
        out += line('joint', UNITY[x], *spot(T.P[x]))
    for n, (bone, p) in b.marks.items():
        out += line('mark', n, UNITY[bone], *spot(p - J[bone][0]))
    for q in SIDES:
        f, n = handframe(J, q)
        Q3 = T.R['hand_' + q]
        kn = np.mean([J[f'{g}_01_{q}'][0] for g in FINGERS], 0)
        dev = max((J[f'{g}_01_{q}'][0] - kn) @ n for g in FINGERS)
        fat = .0118 * np.linalg.norm(J['thigh_l'][0] - J['calf_l'][0]) / .42 * (.9 if b.k < .8 else 1)
        out += line('palm', q, *spot(Q3 @ palm(b, q)))
        out += line('grip', q, *spot(Q3 @ (kn - J['hand_' + q][0] + n * (fat * 1.6 + dev * .85))), *spot(Q3 @ n), *spot(Q3 @ f), float(fat))
        for g in ('thumb', *FINGERS):
            out += line('tip', q, UNITY[f'{g}_03_{q}'], *spot(T.R[f'{g}_03_{q}'] @ (J[f'{g}_03_{q}'][1] - J[f'{g}_03_{q}'][0])))
    return out


def bodies(names, path):
    text = ''
    for n in names:
        text += body_lines(n, someone_of(n))
    open(path, 'w').write(text)


def someone_of(model):
    key = 'model ' + model
    if key not in _of:
        p = who(model)
        f = person('man', p=p, looks=[*folk.LOOKS, *folk.EYES])
        f['d'] = {k: f['d'][k] for k in ('V', 'J', 'fr', 'S')}
        _of[key] = Body(f)
    return _of[key]


_of = {}
hexed = lambda c: ''.join(f'{int(round(float(np.clip(x, 0, 1)) * 255)):02x}' for x in c)


def looks_like(p):
    q = dict(p, **(p.get('dress') or {}))
    crew = wear.CREW[q['crew']]
    of = lambda c: 'crew' if c == 'crew' else hexed(wear.OTHER[c])
    up, low = q['cloth']
    if q.get('top') == 'robe':
        low = up
    return dict(skin=hexed(q['skin']), hair=hexed(folk.HAIR[q['hair']]), iris=hexed(folk.IRIS[q.get('iris', 'brown')]), upper=of(up), lower=of(low), crew=hexed(crew))


NUMBERS = list(folk.FACE_NUMBERS)
wide = lambda p: dict(age=p['age'], height=(p['height'] - 1.7) * 4, fat=p['fat'], muscle=p['muscle'] * .6, lat=p.get('lat', .45) * 1.4, tone=folk.TONES.shape[0] and p.get('tone', near_tone(p['skin'])) * .10, curl=p.get('curl', 1.) * .12)


def near_tone(skin):
    return 1 + float(np.linalg.norm(folk.TONES - np.array(skin), axis=1).argmin())


def model_for(p):
    best = None
    a = wide(p)
    for m in MODELS:
        o = who(m)
        if o['trade' if 'trade' in o else 'crew'] == p.get('trade') and o['height'] == p['height'] and o['age'] == p['age']:
            return m
        if (o['age'] < 0) != (p['age'] < 0) or (p['age'] >= 0 and o['sex'] != p['sex']) or (p['age'] >= 0 and (o['age'] > .75) != (p['age'] > .75)):
            continue
        c = wide(o)
        far = sum((a[k] - c[k]) ** 2 for k in a) + .15 * (o['sex'] != p['sex'])
        if best is None or far < best[0]:
            best = far, m
    return best[1] if best else ('OldMan' if p['sex'] == 'male' else 'OldWoman')


def row(kind, name, p, model):
    c = looks_like(p)
    face = [float(p['face'].get(n, 0)) for n in NUMBERS]
    build = [float(p.get('body', {}).get(n, 0)) for n in folk.BODY_NUMBERS]
    return '\t'.join([kind, name, model, p['sex'], *(f'{x:.3g}' for x in (p['age'], p['height'], p['muscle'], p['fat'], p.get('stoop', 0), p.get('lat', .45), p.get('tone', near_tone(p['skin'])), p.get('curl', 1.), *build)), c['skin'], c['hair'], c['iris'], c['upper'], c['lower'], c['crew'], p['style'], p.get('beard') or 'none', *(f'{x:.3g}' for x in face)]) + '\n'


def rows():
    out = '\t'.join(['kind', 'name', 'model', 'sex', 'age', 'height', 'muscle', 'fat', 'stoop', 'lat', 'tone', 'curl', *folk.BODY_NUMBERS, 'skin', 'hairs', 'iris', 'upper', 'lower', 'crew', 'way', 'beard', *NUMBERS]) + '\n'
    for m in MODELS:
        out += row('model', m, who(m), m)
    for m, n in TEN.items():
        out += row('ten', folk.NAMES[n] if n not in ('man', 'woman') else {'man': 'Sailor', 'woman': 'Second sailor'}[n], folk.P[n], m)
    kids = 0
    for p in K.crowd():
        kids += p['age'] < 0
        out += row('crowd', p['trade'] if p['age'] > 0 else f'Child {kids}', p, model_for(p))
    open(os.path.join(PEOPLE, 'people.txt'), 'w').write(out)
    return [r.split('\t')[1:3] for r in out.splitlines()[17:]]


def held_moves():
    out = struct.pack('<B', len(MOVES))
    for name in MOVES:
        m = MOVES[name]
        b, c = someone('boy' if m.child else 'man'), clip(name)
        out += bytes([len(name)]) + name.encode()
        for u in (.13, .41, .77):
            t = float(np.float32(min(round(u * m.seconds * RATE), len(c.t) - 1) / RATE))
            D, P, face = c.at(t)
            rig = played(b, D, P).solve()
            out += struct.pack('<f', t) + (turn(quats(D)) * 32767).round().astype('<i2').tobytes() + spot(P).astype('<f4').tobytes()
            out += b''.join(spot(rig.P[x]).astype('<f4').tobytes() for x in ('hand_l', 'hand_r', 'foot_l', 'foot_r', 'head', 'middle_03_r'))
    open(os.path.join(HELD, 'moves.bin'), 'wb').write(out)


def loud_at(t):
    t += .0071
    return max(0., np.sin(t * 17.) * .5 + .45) * (1. if t % 3. < 2. else 0.) * (.35 if 4. < t < 5. else 1.)


def aim_at(t):
    return (0., 0.) if t < 1.01 else (.9, .1) if t < 3.01 else (-.7, -.25) if t < 6.01 else (1.6, .5) if t < 8.01 else (.1, 0.)


HEADS = ['look', 'nod', 'tilt']
BODIES = ['side', 'twist', 'bend']


def held_life():
    life.picks = Picks
    out = ''
    dt = float(np.float32(1 / 60))
    ear, t = life.Loudness(), 0.
    for i in range(600):
        t += dt
        x = ear.step(.02 + .1 * loud_at(t) * (1 if t < 6.01 else .2), dt)
        if i % 10 == 0:
            out += line('ear', i, float(x))
    for seed in (1, 9):
        m, t = life.Mouth(seed), 0.
        for i in range(900):
            t += dt
            w = m.step(loud_at(t), dt)
            if i % 9 == 0:
                out += line('mouth', seed, i, *[float(w[n]) for n in (*life.SAY, 'SayMm')])
        l, t = life.Life(seed), 0.
        for i in range(600):
            t += dt
            head, body, f, mouth, shut = l.step(dt, aim_at(t), loud_at(t))
            if i % 10 == 0:
                own = dict(Smile=.4 + .3 * np.sin(t), Afraid=.5, Laugh=max(0, np.sin(t * .7)), gx=.2, Blink=0.)
                whole = life.together(own, f, mouth, shut)
                out += line('life', seed, i, *[float(head[n]) for n in HEADS], *[float(body[n]) for n in BODIES], *[float(x) for x in l.sway], *[float(x) for x in l.arms], float(shut),
                            *[float(whole.get(n, 0.)) for n in ('LookLeft', 'LookRight', 'LookUp', 'LookDown', 'BrowUp', 'Smile', 'Afraid', 'Laugh', 'Blink', 'SayAh', 'SayEe', 'SayOh', 'SayOo', 'SayMm')])
    open(os.path.join(HELD, 'life.txt'), 'w').write(out)


def held_actor():
    life.picks = Picks
    out = ''
    dt = float(np.float32(1 / 60))
    plan = [(0, 'Stand'), (.5, 'Greet', dict(fade=.35)), (2.2, 'Haul', dict(fade=.55)), (4.0, 'Thanks', dict(fade=.4)), (6., 'SitByFire', dict(fade=.6))]
    a = Actor('man', plan, seed=5)
    a.pace = 1.
    for i in range(480):
        t = (i + 1) * dt
        a.step_with(dt, aim_at(t), loud_at(t))
        if i % 12 == 0:
            out += line('actor', i, *[float(x) for b in ('pelvis', 'hand_l', 'hand_r', 'foot_l', 'foot_r', 'calf_l', 'head', 'lowerarm_r') for x in spot(a.rig.P[b])])
    open(os.path.join(HELD, 'actor.txt'), 'w').write(out)


def met_at(b, rig, q, of, by):
    at, Q3 = anchor(b, rig, ANCHORS[of], q)
    return spot(Q3.T @ (rig.at('hand_' + q, b.J['hand_' + q][0] + (palm(b, q) if by else 0)) - at)).astype('<f4').tobytes()


def held_reach():
    out = b''
    names = ('Clap', 'Thanks', 'ShieldEyes', 'StiltSame', 'WarmHands', 'MendNet', 'SitByFire', 'StirPot', 'Haul', 'CarryInHands')
    for m in MODELS:
        b = someone_of(m)
        if b.p['age'] < 0:
            continue
        for name in names:
            c = MOVES[name].solve(b)
            met = {q: (of, by) for q, of, by, w, _ in meetings(MOVES[name], someone('man'), clip(name)) if w.max() > .99}
            for i in range(0, len(c.t), 12):
                rig = played(b, mats(c.D[i]), c.P[i]).solve()
                out += struct.pack('<BBf', MODELS.index(m), names.index(name), c.t[i]) + b''.join(met_at(b, rig, q, *met.get(i_, (0, 1))) for i_, q in enumerate(SIDES))
    open(os.path.join(HELD, 'reach.bin'), 'wb').write(out)
    open(os.path.join(HELD, 'reach-moves.txt'), 'w').write('\n'.join(names) + '\n')


if __name__ == '__main__':
    os.makedirs(HELD, exist_ok=True)
    for what in sys.argv[1:]:
        if what == 'moves':
            still = local(clip('Stand').D)[0]
            sizes = {}
            for n in MOVES:
                size, owns, met = write(n, still)
                sizes[n] = size
                print(n, size, *owns, met)
            print('largest', max(sizes.values()), 'whole', sum(sizes.values()))
            open(os.path.join(PEOPLE, 'Moves', 'names.txt'), 'w').write('\n'.join(MOVES) + '\n')
        if what == 'bodies':
            bodies(MODELS, os.path.join(PEOPLE, 'bodies.txt'))
        if what == 'rows':
            print(*rows())
        if what.startswith('held'):
            globals()[what.replace('-', '_')]()
