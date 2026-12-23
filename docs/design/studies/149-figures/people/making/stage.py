# People, their things and their places set out for a picture or a film, played from the moves' own numbers.
import hashlib, pickle
from moves import *
from acts import rod
import crowd as K, quick as Q
from life import Life, voice, together

CACHE = os.path.join(folk.OUT, 'cache')
os.makedirs(CACHE, exist_ok=True)
WOOD, PALE, IRON, STRAW_, HEMP = np.array([.52, .38, .26]), np.array([.72, .58, .40]), np.array([.24, .24, .25]), np.array([.80, .66, .38]), np.array([.70, .60, .42])


def stamp(*names):
    h = hashlib.md5()
    for n in names:
        h.update(open(os.path.join(folk.HERE, n), 'rb').read())
    return h.hexdigest()[:10]


def kept(key, make):
    path = os.path.join(CACHE, key + '.pkl')
    if os.path.exists(path):
        return pickle.load(open(path, 'rb'))
    v = make()
    own = f'{path}.{os.getpid()}'
    pickle.dump(v, open(own, 'wb'))
    os.replace(own, path)
    return v


_people = {}


def someone(name):
    if name not in _people:
        def make():
            p = K.GROWN.get(name) or folk.P.get(name) or KIDS.get(name)
            f = person('man', p=p, looks=[*folk.LOOKS, *folk.EYES])
            f['d'] = {k: f['d'][k] for k in ('V', 'J', 'fr', 'S')}
            return f
        _people[name] = Body(kept(f'p-{name.replace(" ", "-")}-{stamp("folk.py", "wear.py", "head.py", "crowd.py")}', make))
        _people[name].name = name
    return _people[name]


KIDS = {f'{h} {i + 1}': p for h, ps in (('shore', K.homes()['one shore']), ('far', K.homes()['two far shores']), ('south', K.homes()['the south'])) for i, p in enumerate(q for q in ps if q['age'] < 0)}
_clips = {}
PAIRED = ('HelpUp', 'GetUp', 'FeedChild', 'Fed', 'OnShoulders', 'BearChild', 'Walk', 'CarryOnShoulder', 'CarryInHands', 'Chase', 'Flee', 'Hop')
LOOSE = {n for n, m in MOVES.items() if m.stand}


def clip(name, who=None):
    who = who or ('boy' if MOVES[name].child else 'man')
    if (name, who) not in _clips:
        _clips[name, who] = kept(f'm-{name}-{who.replace(" ", "-")}-{stamp("move.py", "moves.py", "folk.py", "pose.py", "crowd.py")}', lambda: solved(name, who))
        _clips[name, who].move = MOVES[name]
    return _clips[name, who]


def solved(name, who):
    c = MOVES[name].solve(someone(who))
    c.move, c.bones = None, None
    return c


def gripped(b, rig, q, r=.016):
    J = b.J
    f0, n0 = handframe(J, q)
    kn = np.mean([J[f'{g}_01_{q}'][0] for g in FINGERS], 0)
    dev = max((J[f'{g}_01_{q}'][0] - kn) @ n0 for g in FINGERS)
    c = kn + n0 * (r * b.k + .0118 * b.k * 1.6 + dev * .85)
    Q3 = rig.R['hand_' + q] @ fr3(f0, n0)
    return rig.at('hand_' + q, c), Q3 @ np.diag([1, 1, 1 if q == 'r' else -1])


def ball(c, r, colour, squash=(1, 1, 1), n=5, m=8, seed=1):
    v, g = blob(np.array(c, float), r, np.random.default_rng(seed), squash, n=n, m=m, rough=.06)
    return Piece(v, np.array(g), shaded(colour, np.random.default_rng(seed), len(g), .06))


def ropeway(pts, r, colour, sides=5):
    return [rod(a, c, r, colour, sides) for a, c in zip(pts[:-1], pts[1:])]


def tub(c, r0, r1, h, colour, wall=.03, n=10, fill=None, Q3=np.eye(3)):
    a = np.linspace(0, 2 * np.pi, n, endpoint=False)
    ring_ = lambda r, z: np.c_[np.cos(a) * r, np.sin(a) * r, np.full(n, z)]
    V = np.concatenate([ring_(r0, 0), ring_(r1, h), ring_(r1 - wall, h), ring_(r1 - wall * 1.4, h * .72), [[0, 0, 0], [0, 0, h * .72]]])
    F, C = [], []
    for i in range(n):
        j = (i + 1) % n
        for k in range(3):
            F += [(k * n + i, k * n + j, k * n + n + j), (k * n + i, k * n + n + j, k * n + n + i)]
            C += [colour] * 2
        F.append((3 * n + i, 3 * n + j, 4 * n + 1))
        C.append(fill if fill is not None else np.array(colour) * .5)
        F.append((j, i, 4 * n))
        C.append(colour)
    return Piece(V @ Q3.T + c, np.array(F), np.array(C, float))


def box(c, size, colour, Q3=np.eye(3)):
    x, y, z = np.array(size) / 2
    V = np.array([(a * x, b_ * y, d * z) for a in (-1, 1) for b_ in (-1, 1) for d in (-1, 1)])
    F = [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)]
    return Piece(V @ Q3.T + c, tris(F), np.array(colour, float))


def seat_of(name):
    return {'MendNet': .36, 'Weave': .40, 'SitByFire': .32, 'Doze': .34, 'FeedChild': .32, 'Fed': .30}.get(name, .36)


def scenery(name, k, t):
    out = []
    what = (MOVES[name].props or {}).get('set', [])
    if 'stool' in what:
        h = seat_of(name)
        out.append(rod((0, .06, .0), (0, .06, h), .17, WOOD, 9))
    if 'pot' in what:
        out += [tub(np.array([0, -.58, .16]), .20, .27, .34, IRON, fill=(.62, .40, .20))]
        for i in range(6):
            a = i * 1.047 + .3
            out.append(ball((cos(a) * .32, -.58 + sin(a) * .32, .05), .085, (.42, .40, .38), seed=i))
        for i in range(5):
            a = i * 1.257
            h = .13 + .05 * sin(t * 9 + i * 2)
            out.append(rod((cos(a) * .13, -.58 + sin(a) * .13, .01), (cos(a) * .05, -.58 + sin(a) * .05, h), .035, (1., .62, .16), 5))
    if 'loom' in what:
        for x in (-.52, .52):
            out += [rod((x, -.30, 0), (x, -.30, .80), .028, WOOD, 6), rod((x, -1.12, 0), (x, -1.12, .86), .028, WOOD, 6), rod((x, -.26, .74), (x, -1.16, .80), .024, WOOD, 6)]
        out += [rod((-.56, -.34, .77), (.56, -.34, .77), .032, PALE, 7), rod((-.56, -1.10, .82), (.56, -1.10, .82), .032, PALE, 7)]
        for i in range(17):
            x = -.40 + i * .05
            up = .018 if i % 2 == (int((t % 3) / 1.5)) else -.018
            out += ropeway([(x, -.50, .795), (x, -.75, .80 + up), (x, -1.10, .845)], .0035, (.86, .80, .66), 3)
        for i in range(7):
            out.append(box((0, -.355 - .024 * i, .795), (.82, .022, .012), ((.62, .24, .17), (.86, .79, .62), (.20, .32, .45))[i % 3]))
        u = (t % 3) / 3
        x = -.36 + .72 * part(u, .08, .30) - .72 * part(u, .55, .77)
        out.append(box((-x, -.50, .83), (.16, .035, .028), PALE * .8))
        w = max(0, sin(pi * (u - .34) / .12)) * (.34 < u < .46) + max(0, sin(pi * (u - .82) / .12)) * (.82 < u < .94)
        out.append(box((0, -.60 + .10 * w, .84), (.92, .018, .045), WOOD))
    if 'bench' in what:
        out += [box((0, -.52, .80), (1.0, .38, .08), WOOD), rod((-.4, -.45, 0), (-.4, -.45, .78), .04, WOOD, 6), rod((.4, -.45, 0), (.4, -.45, .78), .04, WOOD, 6), rod((-.4, -.62, 0), (-.4, -.62, .78), .04, WOOD, 6), rod((.4, -.62, 0), (.4, -.62, .78), .04, WOOD, 6)]
        out += [box((.05, -.56, .865), (.62, .13, .05), PALE), rod((-.02, -.60, .86), (-.02, -.60, .955), .017, PALE * 1.1, 6)]
    if 'post' in what:
        out += [rod((-.60, -.42, 0), (-.60, -.42, 1.38), .085, WOOD, 9)]
    if 'rib' in what:
        a = np.linspace(0, 1, 8)
        P = np.c_[-.62 - .10 * np.sin(a * 2.6) + .5 * a ** 3, -.46 - .0 * a, a * 2.7]
        out += ropeway([tuple(p) for p in P], .085, (.86, .83, .74), 8)
    if 'hull' in what:
        n = 7
        for j in range(n):
            a0, a1 = j / n, (j + 1) / n
            f_ = lambda a: np.array([-.52 - .52 * a ** 1.6, .20 + 1.0 * a - .25 * a * a])
            p, q = f_(1 - a0), f_(1 - a1)
            y0, z0, y1, z1 = p[0], 1.38 - p[1] * .95 + .02, q[0], 1.38 - q[1] * .95 + .02
            c = np.array([(.55, .40, .28), (.50, .36, .25)][j % 2]) * (1 if j < 3 else .92)
            V = np.array([(-1.5, y0, z0), (1.5, y0, z0), (1.5, y1, z1), (-1.5, y1, z1)])
            out.append(Piece(V, np.array([(0, 1, 2), (0, 2, 3)]), c))
    if 'squares' in what:
        for i in range(4):
            for x in ((0,) if i != 3 else (-.24, .24)):
                y = .10 - i * .5
                out += [box((x, y - .22, .003), (.46, .03, .004), (.9, .9, .86)), box((x, y + .22, .003), (.46, .03, .004), (.9, .9, .86)), box((x - .22, y, .003), (.03, .46, .004), (.9, .9, .86)), box((x + .22, y, .003), (.03, .46, .004), (.9, .9, .86))]
    for p in out:
        p.V = p.V * k
    return out


def held(name, b, rig, t):
    out = []
    k = b.k
    for q, what in (MOVES[name].props or {}).get('held', []):
        if q in 'lr' and len(q) == 1:
            c, Q3 = gripped(b, rig, q)
            X, Y, Z = Q3.T
        else:
            (cl, Ql), (cr, Qr) = gripped(b, rig, 'l'), gripped(b, rig, 'r')
        if what == 'token' and .30 < t < MOVES[name].seconds - .55:
            o = c + Y * .022 * k - X * .030 * k
            out.append(rod(o - Y * .006, o + Y * .006, .038, (.85, .66, .28), 8))
        elif what == 'stone' and t < 1.36:
            out.append(rod(c - Y * .006, c + Y * .012, .026, (.45, .46, .47), 6))
        elif what == 'spoon':
            out += [rod(c + Z * .16 * k, c - Z * .50 * k, .013, PALE, 6), ball(c - Z * .52 * k, .040 * k, PALE, (1, .6, 1.3))]
        elif what == 'mallet':
            e = c + Z * .24 * k
            out += [rod(c - Z * .07 * k, e, .015, PALE, 6), rod(e - X * .085 * k, e + X * .085 * k, .046 * k, WOOD * .9, 8)]
        elif what == 'broom':
            e = c - Z * 1.16 * k
            out.append(rod(c + Z * .12 * k, e, .015, PALE, 6))
            for i in range(7):
                s_ = nrm(np.cross(Z, [0, -1, 0]) + 1e-9)
                out.append(rod(e + Z * .06 * k, e - Z * .22 * k + s_ * (i - 3) * .030 * k, .016 * k, STRAW_ * (.9 + .03 * i), 4))
        elif what == 'scraper':
            out += [rod(c - X * .02, c + X * .15 * k, .015, PALE, 6), box(c + X * .17 * k, (.09 * k, .012, .05), IRON * 1.8, np.c_[Z, Y, X])]
        elif what == 'bowl':
            out.append(tub(c + np.array([0, 0, -.012]), .04 * k, .078 * k, .055 * k, WOOD, .008, 9, (.80, .66, .42)))
        elif what == 'smallspoon':
            d = nrm(X + [0, 0, .10])
            out += [rod(c - d * .05 * k, c + d * .13 * k, .006, PALE, 5), ball(c + d * .145 * k, .018 * k, PALE, (1, 1.3, .6))]
        elif what == 'log':
            s_ = rig.P['upperarm_r'] + np.array([.030, .02, .115]) * k
            d = nrm(rig.R['spine_03'] @ np.array([-.04, -1, .10]))
            out.append(rod(s_ - d * .80 * k, s_ + d * .95 * k, .075 * k, WOOD * 1.05, 8))
        elif what == 'basket':
            m = (cl + cr) / 2
            out.append(tub(m - [0, 0, .13 * k], .11 * k, .165 * k, .20 * k, STRAW_ * .85, .015, 11, (.55, .30, .16)))
            for i in range(9):
                a = i * 2.4
                out.append(ball(m + np.array([cos(a) * .012 * i, sin(a) * .012 * i, .055]) * k, .038 * k, ((.70, .36, .18), (.55, .52, .22))[i % 2], n=3, m=5, seed=i))
        elif what == 'line':
            d = cr - cl
            n_ = np.linspace(0, 1, 7)
            P = [cl + d * u + np.array([0, 0, -.35 * max(.01, .12 - np.linalg.norm(d) * .45)]) * sin(pi * u) for u in n_]
            out += ropeway([cl + (0, 0, -.16)] + P + [cr + (0, 0, -.13)], .006, HEMP, 4)
        elif what == 'rope':
            d = nrm(cl - cr)
            d = nrm(cl - cr)
            e = cr + np.array([0, .06, -.12]) * k
            out += ropeway([np.array([0, -3.4, 1.75]) * k, cl, cr, e, (e[0] - .02, e[1] + .05, .55), (e[0] + .03, e[1] - .02, .03)], .016, HEMP, 6)
        elif what == 'line2':
            d = nrm(cl - cr)
            out += ropeway([cl + d * .1 + np.array([.0, -4.0, -1.5]), cl + d * .05, cr, cr + (.0, .12, -.25), cr + (.05, .10, -.7)], .005, HEMP, 4)
        elif what == 'net':
            out += netting(b, rig, cl, cr)
    return out


def netting(b, rig, cl, cr):
    k = b.k
    kn = (rig.P['calf_l'] + rig.P['calf_r']) / 2
    top = [cl + (.10 * k, 0, 0), cl, (cl + cr) / 2 - (0, 0, .015), cr]
    rows = []
    down = [np.array([0, 0, 0]), np.array([0, -.05, -.10]), None, None, None]
    n = 13
    xs = np.linspace(.26, -.26, n) * k
    a = np.array([np.interp(np.linspace(0, 3, n), range(4), [p[i] for p in top]) for i in range(3)]).T
    lap = np.array([[x, kn[1] + .16 * k, kn[2] + .085 * k] for x in xs])
    knee = np.array([[x * 1.15, kn[1] - .06 * k, kn[2] + .060 * k - .02 * (i % 2)] for i, x in enumerate(xs)])
    shin = np.array([[x * 1.25, kn[1] - .13 * k, kn[2] * .55] for x in xs])
    foot_ = np.array([[x * 1.4 + .02 * (i % 2), kn[1] - .20 * k - .05 * (i % 3), .02] for i, x in enumerate(xs)])
    rows = [a, a * .45 + lap * .55 - [0, 0, .02], lap, knee, knee * .5 + shin * .5 - [0, .02, 0], shin, shin * .5 + foot_ * .5, foot_]
    out = []
    for i in range(len(rows) - 1):
        for j in range(n):
            for dj in (-1, 1):
                if 0 <= j + dj < n:
                    out.append(rod(rows[i][j], rows[i + 1][j + dj], .0032, (.80, .72, .54), 3))
    return out + [rod(cr, cr + (0, .02, .09), .006, PALE, 4)]


class Actor:
    def __init__(s, who, plan, at=(0, 0, 0), turn=0., seed=0, hat=False, still=1., walk=None, aim=None, voice_=None, extra=None, fit=True, seated=None, deck=None):
        s.b = someone(who)
        s.plan = [(0., p) if isinstance(p, str) else p for p in (plan if isinstance(plan, list) else [plan])]
        s.at, s.turn, s.hat, s.walk, s.aim, s.voice, s.extra, s.deck = np.array(at, float), turn, hat, walk, aim, voice_, extra, deck
        s.life = Life(seed, still)
        s.pace = float(np.random.default_rng([seed, 77]).uniform(.92, 1.07))
        s.t, s.seed = 0., seed

    def pose_at(s, t):
        got, last = None, None
        for i, step in enumerate(s.plan):
            start, name = step[0], step[1]
            more = step[2] if len(step) > 2 else {}
            if t < start and i:
                break
            c = clip(name, s.b.name)
            pace = more.get('speed', 1. if name in PAIRED else s.pace)
            new = c.at((t - start) * pace + more.get('from', 0.))
            fade = more.get('fade', .35)
            got = new if got is None else blend(got, new, (t - start) / fade)
            last = (name, (t - start) * pace + more.get('from', 0.))
        return got, last

    def place(s, t):
        if s.walk:
            at, turn = s.walk(t)
            return np.array(at, float), turn
        return s.at, s.turn

    def step(s, dt, aims=None):
        s.t += dt
        (D, P, face), (name, tn) = s.pose_at(s.t)
        at, turn = s.place(s.t)
        aim = s.aim(s.t) if callable(s.aim) else s.aim
        if isinstance(aim, str) and aims:
            aim = aims.get(aim)
        want = (0., 0.)
        if aim is not None:
            e = at + np.array([0, 0, 1]) * (s.b.hipz + (s.b.marks['eye'][1][2] - s.b.hipz) + P[2] * s.b.hipz)
            d = rot((0, 0, 1), -turn) @ (np.array(aim, float) - e)
            want = (np.arctan2(d[0], -d[1]), np.arctan2(d[2], np.hypot(d[0], d[1])))
        return s.lay(dt, (D, P, face), name, tn, at, turn, want, s.voice(s.t) if s.voice else 0.)

    def step_with(s, dt, want, loud):
        s.t += dt
        got, (name, tn) = s.pose_at(s.t)
        return s.lay(dt, got, name, tn, *s.place(s.t), want, loud)

    def lay(s, dt, got, name, tn, at, turn, want, loud):
        D, P, face = got
        head, body, f, mouth, shut = s.life.step(dt, want, loud)
        turnhead = lambda a: rot((0, 0, 1), head['look'] * a) @ rot((0, 1, 0), head['tilt'] * a) @ rot((1, 0, 0), head['nod'] * a)
        bodyturn = lambda a: rot((0, 0, 1), body['twist'] * a) @ rot((0, 1, 0), body['side'] * a) @ rot((1, 0, 0), body['bend'] * a)
        extra = dict(head=turnhead(.6), neck_01=turnhead(.4), spine_02=bodyturn(.5), spine_03=bodyturn(.5), upperarm_l=rot((1, 0, 0), s.life.arms[0]), upperarm_r=rot((1, 0, 0), s.life.arms[1]))
        free = name in LOOSE
        if not free:
            extra = {c: m for c, m in extra.items() if c in ('head', 'neck_01')}
        p = played(s.b, D, P, extra, s.life.sway if free else None)
        s.name, s.tn = name, tn
        s.look = together({**face, **(s.extra(s.t) if s.extra else {})}, f, mouth, shut)
        s.pose, s.rig, s.now, s.nowturn = p, p.solve(), at, turn
        return s

    def eye(s):
        Q3 = rot((0, 0, 1), s.nowturn)
        return Q3 @ s.rig.at(*s.b.marks['eye']) + s.now

    def draw(s, scene, props=True):
        look = dict(s.look)
        if s.b.p['wear'] == 'shorts':
            c = s.rig
            up = np.mean([nrm(c.P['calf_' + q] - c.P['thigh_' + q])[2] for q in 'lr'])
            look['Seated'] = float(np.clip((up + .85) / .6, 0, 1))
        look = {c: v for c, v in look.items() if abs(v) > .003}
        Q3 = rot((0, 0, 1), s.nowturn)
        for a, q, X, N in s.pose.dress(s.b.f, look, s.hat):
            scene.mesh(X @ Q3.T + s.now, q.F, q.C, N @ Q3.T)
        if props:
            for q in held(s.name, s.b, s.rig, s.tn):
                scene.piece(q, q.V @ Q3.T + s.now)
        return s

    def around(s, scene, t=0):
        Q3 = rot((0, 0, 1), s.nowturn)
        for q in scenery(s.name, s.b.k, s.tn):
            scene.piece(q, q.V @ Q3.T + s.now)
