# The films: short scenes of people alive, drawn with quick.c and written as small GIFs.
import subprocess, sys
import scene as old
from stage import *
from life import Loudness, Mouth
from PIL import Image, ImageDraw, ImageFont

FPS = 12.5
FILMS = os.path.join(folk.HERE, '..', 'alive')
FONT = '/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf'
MOST = 1.95e6


def pieces(make, *a, **k):
    got = []
    was, old.put = old.put, lambda p, *_, **__: got.append(p)
    make(*a, **k)
    old.put = was
    return got


def gif(name, frames, fps=FPS):
    to = os.path.join(folk.OUT, 'film-' + name)
    os.makedirs(to, exist_ok=True)
    for f in os.listdir(to):
        os.remove(os.path.join(to, f))
    for i, im in enumerate(frames):
        im.save(os.path.join(to, f'{i:04}.png'))
    pack(name, fps)


def palette(ims, count):
    X = np.concatenate([np.asarray(im)[::2, ::2].reshape(-1, 3) for im in ims[::max(1, len(ims) // 16)]])
    bins, where_, n = np.unique(X // 8 @ np.array([1024, 32, 1]), return_inverse=True, return_counts=True)
    C = np.stack([np.bincount(where_.ravel(), X[:, k]) / n for k in range(3)], 1)
    keep = n > 3
    C, w = C[keep], n[keep] ** .42 * (1 + 1.6 * np.ptp(C[keep], axis=1) / 255)
    P = [C[w.argmax()]]
    far = ((C - P[0]) ** 2).sum(1)
    for _ in range(count - 1):
        P.append(C[(far * w).argmax()])
        far = np.minimum(far, ((C - P[-1]) ** 2).sum(1))
    P = np.array(P)
    for _ in range(12):
        own = ((C[:, None] - P[None]) ** 2).sum(2).argmin(1)
        t = np.bincount(own, w, count)
        P = np.where(t[:, None] > 0, np.stack([np.bincount(own, w * C[:, k], count) for k in range(3)], 1) / np.maximum(t, 1e-9)[:, None], P)
    return np.round(P).astype(int)


def pack(name, fps=FPS):
    to = os.path.join(folk.OUT, 'film-' + name)
    whole = [Image.open(os.path.join(to, f)).convert('RGB') for f in sorted(os.listdir(to))]
    os.makedirs(FILMS, exist_ok=True)
    path = os.path.join(FILMS, name + '.gif')
    for size, colours, slack in ((1, 200, 5), (1, 160, 8), (1, 128, 10), (.92, 128, 10), (.85, 128, 11), (.78, 128, 11), (.78, 112, 14), (.72, 112, 12)):
        ims = whole if size == 1 else [im.resize((round(im.size[0] * size), round(im.size[1] * size)), Image.LANCZOS) for im in whole]
        table = palette(ims, colours)
        cube = np.stack(np.meshgrid(*[np.arange(32) * 8 + 4] * 3, indexing='ij'), -1).reshape(-1, 3)
        nearest = np.concatenate([((c[:, None] - table[None]) ** 2).sum(2).argmin(1) for c in np.array_split(cube, 64)]).astype(np.uint8)
        shown, frames = None, []
        for im in ims:
            X = np.asarray(im).astype(int)
            now = nearest[X // 8 @ np.array([1024, 32, 1])]
            out = now
            if shown is not None:
                was = np.abs(X - table[shown]).max(2)
                now = np.where(was <= np.maximum(slack, np.abs(X - table[now]).max(2)), shown, now)
                out = np.where(now == shown, colours, now).astype(np.uint8)
            shown = now
            f = Image.fromarray(out, 'P')
            f.putpalette(table.astype(np.uint8).ravel().tolist() + [0, 0, 0])
            frames.append(f)
        frames[0].save(path, save_all=True, append_images=frames[1:], duration=round(1000 / fps), loop=0, transparency=colours, disposal=1, optimize=False)
        if os.path.getsize(path) < MOST:
            break
    print(name, len(ims), 'frames', ims[0].size, colours, 'colours', slack, 'slack', os.path.getsize(path), flush=True)


def write(im, text, at=(10, 8), size=17, box_=True):
    d, f = ImageDraw.Draw(im), ImageFont.truetype(FONT, size)
    b = d.textbbox((0, 0), text, font=f)
    if box_:
        d.rectangle([at[0] - 6, at[1] - 4, at[0] + b[2] + 6, at[1] + b[3] + 5], fill=(251, 250, 246))
    d.text(at, text, font=f, fill=(25, 28, 30))
    return im


def rocked(sc, m, t, size=1.):
    Q3 = rot((0, 1, 0), size * .022 * sin(t * 1.3)) @ rot((1, 0, 0), size * .014 * sin(t * .9 + 1))
    up = np.array([0, 0, size * .035 * sin(t * 1.1 + .5)])
    for i in range(m, len(sc.p)):
        sc.p[i] = sc.p[i] @ Q3.T + up
        sc.n[i] = sc.n[i] @ Q3.T
    return Q3, up


def stepped(actors, dt, looks=True):
    for a in actors:
        a.step(dt)


def talking():
    Z = .34
    A_ = Actor('boatwright', [(0, 'Talk'), (3.9, 'Hark', dict(fade=.6)), (7.1, 'Stand', dict(fade=.4)), (8.0, 'Nod'), (9.2, 'Stand')], (.50, .0, Z), -.52, seed=4, voice_=voice(3, [(.35, 1.9), (2.15, 3.7), (7.55, 8.0), (8.9, 9.6)], 11))
    B_ = Actor('healer', [(0, 'Hark'), (3.7, 'Talk', dict(fade=.5)), (6.3, 'LookThere', {'fade': .3}), (9.4, 'Stand')], (-.46, -.02, Z), .50, seed=9, voice_=voice(8, [(3.95, 5.0), (5.2, 6.35), (6.75, 7.5), (9.3, 9.9)], 11))
    far = np.array([-9., -6., 1.6])
    A_.aim = lambda t: far if 7.0 < t < 8.7 else B_.eye()
    B_.aim = lambda t: (None if 6.3 < t < 9.3 else A_.eye())
    A_.extra = lambda t: dict(Smile=.35 * part(t, 1, 2) + .3 * part(t, 4.5, 5.2) + .2 * part(t, 8.7, 9.3), Laugh=.55 * bump(t, 5.9, .35) + .5 * part(t, 9.0, 9.5), Surprise=.6 * part(t, 7.1, 7.4) * (1 - part(t, 8.0, 8.8)))
    B_.extra = lambda t: dict(Smile=.2 + .3 * part(t, 2.4, 3), Laugh=.5 * bump(t, 2.9, .4) + .55 * part(t, 9.2, 9.7))
    boat = pieces(old.raft, np.zeros(3), Z, False)
    out = []
    for a in (A_, B_):
        w, a.aim = a.aim, None
        a.step(1e-6)
        a.aim = w
    for i in range(int(10.2 * FPS)):
        for _ in range(4):
            A_.step(1 / FPS / 4)
            B_.step(1 / FPS / 4)
        t = i / FPS
        sc = Q.Scene('noon')
        for p in boat:
            sc.piece(p)
        A_.draw(sc)
        B_.draw(sc)
        out.append(sc.shot((.0, -3.0, 1.88), (.0, 0, 1.655), (600, 380), fov=20.5, time=int(t * 2) * .22, centre=(0, 0, 1.2), radius=2.4, skies=28))
    gif('friends-talking', out)


FEEL = [('At rest', {}, 0), ('Listening', dict(Listening=1.), 0), ('Smiling', dict(Smile=.9), 0), ('Laughing', dict(Laugh=1.), -.05), ('Proud', dict(Proud=1.), -.10), ('Surprised', dict(Surprise=1.), -.04), ('Worried', dict(Worry=1.), .04), ('Afraid', dict(Afraid=1.), -.08), ('Straining', dict(Effort=1.), .10), ('Cold', dict(Cold=1.), .12),
        ('Tired', dict(Tired=1.), .16), ('Sad', dict(Sad=1.), .16), ('Moved', dict(Moved=1.), .02), ('Stern', dict(Stern=1.), .04), ('Glad and sad at once', dict(Smile=.7, Sad=.6), .05), ('Afraid, but smiling', dict(Afraid=.55, Smile=.65), -.02)]


def feeling(who='healer', name='all-it-can-feel'):
    each = 1.12
    b = someone(who)
    aims = [(0, 0), (.35, .05), (0, 0), (0, .05), (.1, .1), (-.2, .15), (.25, -.05), (-.15, .25), (0, -.2), (.1, -.2), (0, -.35), (-.2, -.45), (0, 0), (0, 0), (.15, -.1), (-.2, .05)]
    tilt = [0, -.12, .03, .06, 0, 0, .06, 0, .05, 0, .10, .10, .08, 0, .08, .05]

    def extra(t):
        i = min(int(t / each), len(FEEL) - 1)
        w = part(t - i * each, 0, .26)
        f = {}
        for c, v in FEEL[i][1].items():
            f[c] = f.get(c, 0) + v * w
        if i:
            for c, v in FEEL[i - 1][1].items():
                f[c] = f.get(c, 0) + v * (1 - w)
        if FEEL[i][0] == 'Cold':
            f['Cold'] = f.get('Cold', 0) * (.92 + .08 * sin(t * 45))
        return f
    a = Actor(who, 'Stand', seed=21, extra=extra)
    a.step(1e-6)
    out = []
    down = [q[2] for q in FEEL]
    n = int(len(FEEL) * each * FPS)
    lag = np.zeros(2)
    for i in range(n):
        t = i / FPS
        j = min(int(t / each), len(FEEL) - 1)
        e = a.eye()
        a.aim = e + np.array([sin(aims[j][0]), -1, np.tan(aims[j][1])]) * 2
        for _ in range(4):
            lag += (np.array([down[j], tilt[j]]) - lag) * min(1, 9 / FPS / 4)
            a.step(1 / FPS / 4)
        shake = .02 * sin(t * 47) * (FEEL[j][0] == 'Cold')
        a.pose.rel['head'] = rot((0, 0, 1), shake) @ rot((0, 1, 0), lag[1]) @ rot((1, 0, 0), lag[0]) @ a.pose.rel['head']
        a.rig = a.pose.solve()
        sc = Q.Scene('studio')
        a.draw(sc)
        z = b.marks['eye'][1][2]
        im = sc.shot((.62, -2.9, z + .05), (0, 0, z - .055), (440, 440), fov=9.2, centre=(0, 0, z - .1), radius=.62, ss=3)
        out.append(write(im, FEEL[j][0], size=18))
    gif(name, out)


def hut_(at, r=1.7, wall=1.75, high=3.3, door=0.):
    rng = np.random.default_rng(3)
    out = []
    n = 22
    for i in range(n):
        a, c = 2 * pi * i / n, 2 * pi * (i + 1) / n
        if abs((a + pi / 2 - door + pi) % (2 * pi) - pi) < .42:
            continue
        P = np.array([(cos(a) * r, sin(a) * r, 0), (cos(c) * r, sin(c) * r, 0), (cos(c) * r, sin(c) * r, wall), (cos(a) * r, sin(a) * r, wall)]) + at
        out.append(Piece(P, np.array([(0, 1, 2), (0, 2, 3)]), np.array([.66, .54, .34]) * rng.uniform(.85, 1.08)))
    for k in range(3):
        r0, r1 = [(2.25, 1.55), (1.60, .85), (.90, .05)][k]
        z0, z1 = [(1.45, 2.15), (2.05, 2.80), (2.70, high + .1)][k]
        for i in range(n):
            a, c = 2 * pi * i / n, 2 * pi * (i + 1) / n
            j = rng.uniform(-.05, .05)
            P = np.array([(cos(a) * r0, sin(a) * r0, z0 + j), (cos(c) * r0, sin(c) * r0, z0 + j), (cos(c) * r1, sin(c) * r1, z1), (cos(a) * r1, sin(a) * r1, z1)]) + at
            out.append(Piece(P, np.array([(0, 1, 2), (0, 2, 3)]), np.array([.72, .60, .36]) * rng.uniform(.82, 1.08)))
    return out


def palm_(at, high=4.4, lean=(.5, .2), seed=1):
    rng = np.random.default_rng(seed)
    P = [np.array([lean[0] * u * u, lean[1] * u * u, high * u]) + at for u in np.linspace(0, 1, 7)]
    out = [rod(a, c, .11 - .008 * i, (.50, .42, .32), 7) for i, (a, c) in enumerate(zip(P[:-1], P[1:]))]
    top = P[-1]
    for i in range(9):
        a = i * 2 * pi / 9 + rng.uniform(-.2, .2)
        d, s_ = np.array([cos(a), sin(a), 0]), np.array([-sin(a), cos(a), 0])
        L = [top + d * x + [0, 0, .55 * x - .42 * x * x] for x in np.linspace(0, 1.9, 5)]
        w = [.05, .26, .30, .20, .02]
        for j in range(4):
            for g in (-1, 1):
                V = np.array([L[j], L[j + 1], L[j + 1] + s_ * g * w[j + 1] - [0, 0, .12 * (j > 0) + .05], L[j] + s_ * g * w[j] - [0, 0, .12 * (j > 1)]])
                out.append(Piece(V, np.array([(0, 1, 2), (0, 2, 3)]), np.array([.30, .42, .20]) * rng.uniform(.8, 1.15)))
    return out


def rides(child, father):
    p = father.rig.P['neck_01']
    h = (child.rig.P['thigh_l'] + child.rig.P['thigh_r']) / 2
    Q3 = rot((0, 0, 1), father.nowturn)
    child.nowturn = father.nowturn
    child.now = father.now + Q3 @ (p - h + np.array([0, .075, .045]) * father.b.k)


def village(seconds=10.4, name='village-at-work'):
    line = lambda a, c, speed, turn, start=0.: (lambda t: (np.array(a) + nrm(np.array(c, float) - a) * speed * (t + start), turn))
    who = {}
    who['net'] = Actor('net mender', [(0, 'MendNet')], (-2.55, -1.15, 0), .45, seed=1)
    who['pot'] = Actor('cook', [(0, 'StirPot')], (-.55, .15, 0), .15, seed=2)
    who['sit'] = Actor('old singer', [(0, 'SitByFire')], (-1.55, -.15, 0), 1.15, seed=3, voice_=voice(5, [(.5, 2.2), (2.6, 4.1), (6.4, 9.6)], 12))
    who['loom'] = Actor('weaver', [(0, 'Weave')], (1.05, .55, 0), -.40, seed=4)
    who['hammer'] = Actor('carpenter', [(0, 'Hammer')], (2.55, -.55, 0), -.45, seed=5)
    who['broom'] = Actor('herder', [(0, 'Sweep')], (-3.1, 1.35, 0), .55, seed=6)
    who['hull'] = Actor('smith', [(0, 'ScrapeHull')], (3.75, 1.45, 0), pi - .45, seed=7)
    who['log'] = Actor('ferry hand', [(0, 'CarryOnShoulder')], walk=line((-5.2, 2.55, 0), (6, 2.55, 0), .80, pi / 2), seed=8)
    who['basket'] = Actor('baker', [(0, 'CarryInHands')], walk=line((6.6, 1.55, 0), (-6, 1.35, 0), .66, -pi / 2), seed=9)

    def loop(t, off):
        u = (t - 2.6) * 2.30 - off
        x = -5.6 + u
        return np.array([x, -2.05 + .30 * sin(x * .9), 0.]), pi / 2 - .27 * cos(x * .9)
    who['flee'] = Actor('far 2', [(0, 'Flee')], walk=lambda t: loop(t, 0), seed=11)
    who['chase'] = Actor('far 1', [(0, 'Chase')], walk=lambda t: loop(t, 1.15), seed=12)
    still = hut_(np.array([-3.4, 4.2, 0]), door=.35) + hut_(np.array([1.6, 6.2, 0]), 1.9, door=-.2) + palm_(np.array([4.9, 4.9, 0])) + palm_(np.array([-6.3, 5.4, 0]), 5.0, (-.6, .2), 2) + palm_(np.array([-.8, 7.6, 0]), 5.2, (.4, .1), 3)
    for a in who.values():
        a.step(1e-6)
    for k_ in ('sit', 'pot'):
        who[k_].aim = None
    who['net'].aim = None
    out = []
    for i in range(int(seconds * FPS)):
        t = i / FPS
        if i:
            for a in who.values():
                a.step(1 / FPS / 2)
                a.step(1 / FPS / 2)
        kids = who['flee'].now
        near = t > 3.2 and abs(kids[0] - 0) < 4.2
        for k_ in ('sit', 'net'):
            who[k_].aim = tuple(kids + [0, 0, .9]) if near and abs(kids[0] - who[k_].now[0]) < 1.9 else None
        sc = Q.Scene('sand')
        for p in still:
            sc.piece(p)
        for a in who.values():
            a.draw(sc)
            a.around(sc)
        out.append(sc.shot((.2, -8.6, 2.35), (.1, .6, .92), (640, 336), fov=24, time=t, centre=(0, 1, 1.0), radius=6.6, sunmap=2600, skymap=420, skies=36))
    gif(name, out)


def cities():
    A1 = Actor('ice cutter', [(0, 'Stand'), (.25, 'BoneTruth'), (3.7, 'Nod')], seed=2, voice_=voice(4, [(1.5, 2.5), (3.2, 4.0)], 8))
    A2 = Actor('grower', [(0, 'Stand'), (.25, 'StiltSame'), (3.4, 'StiltHeel')], seed=3, voice_=voice(6, [(.9, 1.7), (2.2, 3.1)], 8))
    A3 = Actor('sailmaker', [(0, 'CapLight', {'from': .3})], seed=5, voice_=voice(7, [(.5, 1.9), (2.4, 4.0)], 8))
    out = []
    for a in (A1, A2, A3):
        a.step(1e-6)
        a.extra = lambda t: dict(Smile=.25)
    a = np.linspace(0, 1, 8)
    ribs = []
    for y, x in ((.9, -1.4), (.9, 1.5), (2.4, -1.7), (2.4, 1.8)):
        s_ = np.sign(x)
        ribs += ropeway([tuple(p) for p in np.c_[x + s_ * .3 * np.sin(a * 2.6) - s_ * 1.5 * a ** 3, np.full(8, y), a * 4.2]], .11, (.84, .81, .72), 8)
    deck = [box((0, y, -.03), (3.4, .20, .05), np.array([.50, .40, .29]) * (1 + .06 * (i % 3))) for i, y in enumerate(np.arange(-1.6, 1.8, .22))] + [rod((x, 1.5, -.8), (x, 1.5, 1.0), .05, WOOD, 7) for x in (-1.5, 0, 1.5)] + [rod((-1.7, 1.5, .95), (1.7, 1.5, .95), .035, WOOD, 6)]
    caps = []
    for x, y, h, r in ((-1.25, 1.6, 2.9, 1.35), (1.5, 2.6, 3.7, 1.7), (.2, 4.4, 4.6, 2.2), (-.75, .75, .55, .28)):
        n = 12
        caps.append(rod((x, y, 0), (x + .08, y, h), .10 * r + .05, (.80, .74, .62), 9))
        for k, (r0, z0, r1, z1, c) in enumerate(((1., .0, .82, .22, (.60, .27, .20)), (.82, .22, .45, .40, (.66, .32, .23)), (.45, .40, .02, .47, (.70, .38, .27)), (1., .0, .12, .04, (.88, .76, .58)))):
            for i in range(n):
                p, q = 2 * pi * i / n, 2 * pi * (i + 1) / n
                V = np.array([(cos(p) * r0, sin(p) * r0, z0), (cos(q) * r0, sin(q) * r0, z0), (cos(q) * r1, sin(q) * r1, z1), (cos(p) * r1, sin(p) * r1, z1)]) * [r, r, r] + [x + .08, y, h - .05 * r]
                caps.append(Piece(V, np.array([(0, 1, 2), (0, 2, 3)]), np.array(c) * (1 + .05 * (i % 2))))
    looks = [('grey', dict(mode=0, floorc=Q.lin((.55, .54, .50)), sunc=np.array([1, .95, .88]) * .55, haze=.05)), ('noon', dict(floorz=-.9)), ('low', dict(mode=0, floorc=Q.lin((.40, .38, .27)), back=Q.lin((.62, .60, .56)), high=Q.lin((.40, .46, .52)), haze=.05))]
    for i in range(int(5.0 * FPS)):
        t = i / FPS
        im = Image.new('RGB', (3 * 252 - 4, 372), (251, 250, 246))
        for j, (a, things, title) in enumerate(((A1, ribs, 'The bone city'), (A2, deck, 'The stilt city'), (A3, caps, 'The town in the caps'))):
            if i:
                a.step(1 / FPS / 2)
                a.step(1 / FPS / 2)
            a.aim = (.25, -3.4, 1.55) if j < 2 else None
            sc = Q.Scene(looks[j][0])
            for p in things:
                sc.piece(p)
            a.draw(sc)
            a.around(sc)
            c = 1.20 * a.b.k
            g = sc.shot((.35 - .22 * (j == 0), -3.7, 1.5), (-.03 - .20 * (j == 0), 0, c), (248, 372), fov=24.5 - 2.5 * (j > 0), time=t, centre=(0, .4, 1.1), radius=3.2, **looks[j][1])
            im.paste(write(g, title, size=15), (j * 252, 0))
        out.append(im)
    gif('greetings-in-three-cities', out)


SPOKEN = [(.35, 'slt', 'Is that an island?', .9), (1.75, 'slt', 'There, past the rocks.', .30), (3.55, 'slt', 'Look! Look at the size of it!', 1.35), (5.45, 'slt', 'ha ha ha ha ha', 1.0)]


def recorded(seconds, rate=48000, block=1024):
    import wave
    rng = np.random.default_rng(2)
    whole = np.zeros(int(seconds * rate))
    for i, (at, who, words, gain) in enumerate(SPOKEN):
        path = os.path.join(folk.OUT, f'spoken-{i}.wav')
        subprocess.run(['ffmpeg', '-y', '-loglevel', 'error', '-f', 'lavfi', '-i', f"flite=text='{words}':voice={who}", '-ar', str(rate), '-ac', '1', path], check=True)
        x = np.frombuffer(wave.open(path).readframes(10 ** 8), np.int16) / 32768. * gain
        a = int(at * rate)
        x = x[:len(whole) - a]
        whole[a:a + len(x)] += x
    whole += rng.normal(0, .0015, len(whole))
    n = len(whole) // block
    level = np.sqrt((whole[:n * block].reshape(n, block) ** 2).mean(1))
    dt, ear = block / rate, Loudness()
    loud = np.array([ear.step(v, dt) for v in level])
    return level, loud, dt


def voice_film(seconds=7.4):
    level, loud, dt_ = recorded(seconds)
    v = lambda t: float(loud[min(len(loud) - 1, int(t / dt_))])
    m, opened = Mouth(31), []
    for x in loud:
        w = m.step(x, dt_)
        opened.append(sum(w[c] for c in w if c != 'SayMm'))
    opened, talk = np.array(opened), np.convolve(loud > 0, np.ones(9), 'same') > 0
    runs, run = [0], 0
    for o in opened:
        run = run + 1 if o > .5 else 0
        runs.append(run)
    print('widest in silence', round(float(opened[~talk].max()), 3), 'longest hanging open', round(max(runs) * dt_, 2), 's, openings', int(((opened[1:] > .3) & (opened[:-1] <= .3)).sum()), 'widest', round(float(opened.max()), 2))
    pair = [Actor('singer', 'Stand', seed=31, voice_=v, aim=(.2, -3, 1.72)), Actor('baker', 'Stand', seed=33, voice_=v, aim=(-.2, -3, 1.6))]
    for a in pair:
        a.step(1e-6)
        a.extra = lambda t: dict(Smile=.3 * part(t, 3.4, 4.0), Laugh=.75 * part(t, 5.3, 5.6) * (1 - .6 * part(t, 6.7, 7.2)), Surprise=.4 * part(t, 3.3, 3.5) * (1 - part(t, 4.6, 5.2)))
    out = []
    top = level.max()
    for i in range(int(seconds * FPS)):
        t = i / FPS
        im = Image.new('RGB', (640, 402), (251, 250, 246))
        for j, a in enumerate(pair):
            for _ in range(8 if i else 0):
                a.step(1 / FPS / 8)
            sc = Q.Scene('studio')
            a.draw(sc)
            z = a.b.marks['eye'][1][2]
            im.paste(sc.shot((.30 * (1 - 2 * j), -2.9, z + .04), (0, 0, z - .05), (318, 318), fov=8.2, centre=(0, 0, z - .1), radius=.6, ss=3), (j * 322, 0))
        d = ImageDraw.Draw(im)
        for x in range(0, 640, 3):
            at = x / 640 * seconds
            h = level[min(len(level) - 1, int(at / dt_))] / top * 54
            d.rectangle([x, 390 - h, x + 1, 392], fill=(52, 96, 140) if at <= t else (205, 208, 206))
        write(im, 'mouths moved by the level of this voice alone; the smile and the laugh are set by hand', (12, 324), 12, False)
        out.append(im)
    gif('a-voice-moves-the-mouth', out)


def helping():
    A_ = Actor('man', [(0, 'Stand'), (.5, 'HelpUp', dict(fade=.4)), (3.8, 'Stand'), (4.2, 'HandOnShoulder', dict(fade=.3)), (7.1, 'Stand')], (0, 0, 0), 0, seed=1, voice_=voice(9, [(.5, 1.2), (5.0, 5.9)], 9))
    B_ = Actor('ferry hand', [(0, 'GetUp', {'speed': .0001}), (.5, 'GetUp', {'fade': .01}), (3.7, 'Thanks', dict(fade=.4)), (6.4, 'Stand')], (-.24, -.75, 0), pi, seed=2, voice_=voice(10, [(4.1, 4.8), (6.3, 7.0)], 9))
    A_.extra = lambda t: dict(Smile=.3 * part(t, 3, 3.6))
    B_.extra = lambda t: dict(Smile=.5 * part(t, 4.8, 5.4), Laugh=.4 * part(t, 6.2, 6.7))
    A_.step(1e-6)
    B_.step(1e-6)
    out = []
    for i in range(int(7.7 * FPS)):
        t = i / FPS
        A_.aim, B_.aim = B_.eye(), A_.eye()
        for _ in range(3 if i else 0):
            A_.step(1 / FPS / 3)
            B_.step(1 / FPS / 3)
        sc = Q.Scene('sand')
        A_.draw(sc)
        B_.draw(sc)
        out.append(sc.shot((-4.2, -1.9, 1.45), (-.1, -.48, .80), (520, 400), fov=28, time=t, centre=(0, -.4, .9), radius=1.7))
    gif('up-you-get', out)


def wave_film():
    Z = .34
    A_ = Actor('smith', [(0, 'Haul'), (3.75, 'Brace', dict(fade=.55)), (6.6, 'Winded', dict(fade=.6)), (8.1, 'Stand', dict(fade=.6)), (9.6, 'Cheer', dict(fade=.3))], (-.75, -.1, Z), -.30, seed=3)
    B_ = Actor('pilot', [(0, 'Stand'), (1.7, 'LookThere', dict(fade=.2)), (3.2, 'Brace', {'fade': .5, 'from': 1.}), (6.6, 'Walk', dict(fade=.5)), (7.9, 'HandOnShoulder', dict(fade=.4)), (10.05, 'Stand', dict(fade=.6))], walk=lambda t: (np.array([.65 - .76 * part(t, 6.8, 7.75), -.0 - .18 * part(t, 6.8, 7.75), Z]), -.45 - 1.05 * part(t, 6.7, 7.4)), seed=6, voice_=voice(14, [(1.9, 2.5), (2.7, 3.3), (8.0, 8.8)], 13))
    up = np.array([-7., -4., 2.9])
    A_.aim = lambda t: tuple(up) if 2.4 < t < 6.6 else (tuple(B_.eye()) if t > 8.4 else None)
    B_.aim = lambda t: None if 1.7 < t < 3.2 else (tuple(up) if t < 6.4 else tuple(A_.eye()))
    A_.extra = lambda t: dict(Afraid=.35 * part(t, 2.6, 3.1) * (1 - part(t, 3.6, 4)), Laugh=.6 * part(t, 9.4, 9.9), Smile=.4 * part(t, 8.6, 9))
    B_.extra = lambda t: dict(Afraid=.5 * part(t, 2.5, 3.0) * (1 - part(t, 3.4, 3.8)), Smile=.6 * part(t, 7.0, 7.6))
    boat = pieces(old.raft, np.zeros(3), Z, False)
    for a in (B_, A_):
        w, a.aim = a.aim, None
        a.step(1e-6)
        a.aim = w
    out = []
    for i in range(int(11.4 * FPS)):
        t = i / FPS
        for _ in range(3 if i else 0):
            A_.step(1 / FPS / 3)
            B_.step(1 / FPS / 3)
        sc = Q.Scene('grey')
        for p in boat:
            sc.piece(p)
        A_.draw(sc)
        B_.draw(sc)
        crest = -11 + (t - 2.2) * 4.1
        swell = lambda x: 2.3 * np.exp(-((x - crest) / 1.9) ** 2)
        Q3 = rot((0, 1, 0), -.55 * np.arctan((swell(.6) - swell(-.6)) / 1.2))
        lift = np.array([0, 0, 1.0 * swell(0)])
        for j in range(len(sc.p)):
            sc.p[j] = sc.p[j] @ Q3.T + lift
            sc.n[j] = sc.n[j] @ Q3.T
        if -11 < crest < 9:
            xs, ys = np.linspace(crest - 5, crest + 5, 21), np.linspace(-2.7, 26, 15)
            X, Y = np.meshgrid(xs, ys)
            H = (1 - .34 * np.exp(-(X ** 2 + Y ** 2 * .5) / 5)) * swell(X) * (1 + .10 * np.sin(Y * .9 + t)) + .05 * np.sin(X * 2 + Y * 1.4 + t * 3) - .06
            V = np.c_[X.ravel(), Y.ravel(), H.ravel()]
            F = np.array([q for r in range(14) for c in range(20) for q in ((r * 21 + c, r * 21 + c + 1, r * 21 + c + 22), (r * 21 + c, r * 21 + c + 22, r * 21 + c + 21))])
            top = np.clip((V[F][:, :, 2].mean(1) - 1.75) / .5, 0, 1)[:, None]
            sc.piece(Piece(V, F, np.array([.33, .42, .47]) * (1 - top) + np.array([.78, .83, .85]) * top))
        ride_ = 1.0 * swell(0)
        out.append(sc.shot((.55, -5.0, 1.95 + ride_ * .75), (-.12, 0, 1.25 + ride_ * .85), (500, 344), fov=25, time=int(t * 6) / 6 * 1.2, centre=(0, 0, 1.4 + ride_), radius=3.4, skies=30))
    gif('a-great-wave', out)


def children():
    b1 = Actor('far 1', [(0, 'SkipStone'), (3.5, 'Clap')], (-2.35, .5, 0), .5, seed=1)
    along = np.array([sin(.45), -cos(.45), 0])

    def hopped(t):
        n, u = int(t / .56) % 8, part((t % .56) / .56, .28, .83)
        gone = (n + u if n < 3 else 3 if n == 3 else 7 - n - u if n < 7 else 0) * .36
        back = part(t % 4.48, 1.75, 2.15) if n < 7 else 1 + part(t % 4.48, 4.0, 4.4)
        return np.array([-.10, 1.05, 0]) + along * gone, .45 + pi * back
    hop_ = Actor('shore 1', [(0, 'Hop')], walk=hopped, seed=2)
    squares = [box(np.array([-.10, 1.05, .003]) + along * .36 * i + np.array([along[1], -along[0], 0]) * x + rot((0, 0, 1), .45) @ np.array(o), s_, (.95, .95, .90), rot((0, 0, 1), .45)) for i in range(4) for x in ((0,) if i != 3 else (-.17, .17)) for o, s_ in (((0, -.17, 0), (.34, .025, .004)), ((0, .17, 0), (.34, .025, .004)), ((-.17, 0, 0), (.025, .34, .004)), ((.17, 0, 0), (.025, .34, .004)))]
    f = Actor('sled maker', [(0, 'BearChild')], walk=lambda t: (np.array([4.2 - .70 * t, 2.1, 0]), -pi / 2 + .35), seed=3)
    c = Actor('south 2', [(0, 'OnShoulders')], seed=4)

    def ring_(t, off):
        a = -(t * 2.15 - off) / 1.35
        return np.array([1.55 * cos(a) + .2, sin(a) - 1.15, 0])
    g1, g2 = Actor('far 2', [(0, 'Flee')], seed=5), Actor('south 1', [(0, 'Chase')], seed=6)

    def around(off):
        def go(t):
            p, q = ring_(t, off), ring_(t + .02, off)
            d = q - p
            return p, np.arctan2(d[0], -d[1])
        return go
    g1.walk, g2.walk = around(0), around(1.35)
    who = [b1, hop_, f, c, g1, g2]
    still = palm_(np.array([-3.6, 3.6, 0])) + palm_(np.array([3.3, 5.0, 0]), 4.9, (-.5, 0), 4) + hut_(np.array([.2, 6.8, 0]), door=.2)
    for a in who:
        a.step(1e-6)
    b1.aim = lambda t: tuple(g1.now + [0, 0, .8]) if t > 3.0 else None
    out = []
    for i in range(int(6.72 * FPS)):
        t = i / FPS
        for a in who:
            for _ in range(2 if i else 0):
                a.step(1 / FPS / 2)
        rides(c, f)
        c.aim = None
        sc = Q.Scene('sand')
        for p in still:
            sc.piece(p)
        for p in squares:
            sc.piece(p)
        for a in who:
            a.draw(sc)
        out.append(sc.shot((.2, -7.2, 2.25), (.05, .2, .82), (600, 340), fov=24, time=t, centre=(0, .8, 1), radius=5.2, sunmap=2200, skymap=400))
    gif('children', out)


def land():
    Z = .34
    A_ = Actor('healer', [(0, 'Stand'), (.7, 'ShieldEyes'), (3.5, 'LookThere', dict(fade=.35)), (6.5, 'Cheer', dict(fade=.3)), (9.0, 'Stand')], (-.55, -.3, Z), -.10, seed=4, voice_=voice(21, [(3.7, 4.2), (4.5, 5.2), (6.9, 7.6)], 11))
    B_ = Actor('trader', [(0, 'SitByFire'), (3.9, 'Stand', dict(fade=.9)), (6.95, 'Hail', dict(fade=.4)), (9.75, 'Stand')], walk=lambda t: (np.array([.75, .15, Z]) + np.array([-.14, -.40, 0]) * part(t, 3.95, 4.7), -.35), seed=8, voice_=voice(22, [(5.6, 6.1), (6.9, 7.8)], 11))
    far = np.array([-4., -22., 1.5])
    A_.aim = lambda t: tuple(far) if t < 3.2 or t > 6.4 else None
    B_.aim = lambda t: tuple(A_.eye()) if 3.7 < t < 5.0 or t > 9 else (tuple(far) if t > 5.0 else None)
    A_.extra = lambda t: dict(Smile=.5 * part(t, 5, 6))
    B_.extra = lambda t: dict(Tired=.5 * (1 - part(t, 3.8, 4.3)), Surprise=.7 * part(t, 5.1, 5.5) * (1 - part(t, 6.2, 6.8)), Laugh=.6 * part(t, 6.4, 7))
    boat = pieces(old.raft, np.zeros(3), Z, False)
    for a in (A_, B_):
        w, a.aim = a.aim, None
        a.step(1e-6)
        a.aim = w
    out = []
    for i in range(int(10.4 * FPS)):
        t = i / FPS
        for _ in range(3 if i else 0):
            A_.step(1 / FPS / 3)
            B_.step(1 / FPS / 3)
        sc = Q.Scene('low')
        for p in boat:
            sc.piece(p)
        sc.piece(rod((.77, .20, Z), (.77, .20, Z + .30), .17, WOOD, 9))
        A_.draw(sc)
        B_.draw(sc)
        out.append(sc.shot((1.9, -5.0, 1.75), (.05, 0, 1.42), (560, 384), fov=27, time=int(t * 6) / 6, centre=(0, 0, 1.6), radius=3.4))
    gif('first-sight-of-land', out)


ALL = dict(talking=talking, feeling=feeling, village=village, cities=cities, voice=voice_film, helping=helping, wave=wave_film, children=children, land=land)
if __name__ == '__main__':
    for a in sys.argv[1:]:
        ALL[a]() if a in ALL else pack(a)
