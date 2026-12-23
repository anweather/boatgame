# Each film twice over, side by side: at the left as this Python plays it, at the right the same scene with every bone, eye and mouth from the game's own C# (core/PeoplePosed) and its own files. Prints how far the two are from each other.
import subprocess, sys
import life
from seeded import Picks
life.picks = Picks
import film, stage
from ingame import body_lines, HOME
from stage import *
from PIL import Image

FILMS = dict(talking='friends-talking', wave='a-great-wave', village='village-at-work', feeling='all-it-can-feel', land='first-sight-of-land', helping='up-you-get')
FACES = ['Smile', *folk.LOOKS, *folk.EYES]
SIZE = 53 * 4 + 3 + len(FACES)
TO = os.path.join(folk.HERE, '..', 'in-the-game')
back_turn = lambda q: np.stack([q[..., 0], q[..., 2], -q[..., 1], q[..., 3]], -1)
back_spot = lambda v: np.array([-v[0], -v[2], v[1]])

log, actors, now, frames, posed = [], [], {}, [], []
made, laid = Actor.__init__, Actor.lay


def begin(s, *a, **k):
    made(s, *a, **k)
    s.number = len(actors)
    actors.append(s)


def recorded(s, dt, got, name, tn, at, turn, want, loud):
    extra = s.extra(s.t) if s.extra else {}
    log.append(' '.join(['step', str(s.number), f'{dt:.7g}', f'{want[0]:.6g}', f'{want[1]:.6g}', f'{loud:.6g}', *[f'{n} {v:.5g}' for n, v in extra.items()]]))
    laid(s, dt, got, name, tn, at, turn, want, loud)
    posed.append([s.rig.P[b].copy() for b in B.ORD])
    return s


def played_back(s, dt, got, name, tn, at, turn, want, loud):
    v = now['all'][now['at']]
    D, P, face = mats(back_turn(v[:212].reshape(53, 4))), back_spot(v[212:215]), v[215:]
    p = played(s.b, D, P / s.b.hipz)
    s.life.t += dt
    s.name, s.tn, s.look = name, tn, dict(zip(FACES, map(float, face)))
    s.pose, s.rig, s.now, s.nowturn = p, p.solve(), at, turn
    now['off'].append([np.linalg.norm(s.rig.P[b] - q) for b, q in zip(B.ORD, posed[now['at']])])
    now['at'] += 1
    return s


def run(what):
    actors.clear()
    frames.clear()
    film.gif = lambda name, ims, fps=film.FPS: frames.extend(ims)
    film.ALL[what]()
    return list(frames)


def both(what):
    Actor.__init__, Actor.lay = begin, recorded
    stage.LOOSE.update(n for n, m in MOVES.items() if m.stand)
    left = run(what)
    lines, text = [], ''
    for a in actors:
        name = a.b.name.replace(' ', '_')
        text += body_lines(name, a.b)
        lines.append(f'actor {name} {a.seed} {a.life.still}')
        for start, move, *more in a.plan:
            m = more[0] if more else {}
            lines.append(f"plays {start} {move} {m.get('fade', .35)} {m.get('from', 0.)} {m.get('speed', 1. if move in PAIRED else a.pace):.7g}")
    path = lambda end: os.path.join(folk.OUT, f'beside-{what}.{end}')
    open(path('txt'), 'w').write('\n'.join(lines + log) + '\n')
    open(path('bodies'), 'w').write(text)
    subprocess.run(['dotnet', os.environ.get('PEOPLE_POSED') or os.path.join(HOME, 'core/PeoplePosed/bin/Release/net8.0/peopleposed.dll'), 'film', path('txt'), path('bodies'), path('out')], check=True)
    now.update(all=np.fromfile(path('out'), '<f4').reshape(-1, SIZE), at=0, off=[])
    Actor.lay = played_back
    right = run(what)
    off = np.array(now['off']) * 100
    hands = off[:, [B.ORD.index('hand_l'), B.ORD.index('hand_r')]]
    print(f"{FILMS[what]}: {now['at']} steps; a joint is off by {np.median(off):.2f} cm in the middle, {np.percentile(off, 95):.2f} at one in twenty, {off.max():.1f} at most; a wrist {np.median(hands):.2f}, {np.percentile(hands, 95):.2f}, {hands.max():.1f}", flush=True)
    if '-v' in sys.argv:
        t, was = [0.] * len(actors), {}
        for l, o in zip([l.split() for l in log], off):
            n = int(l[1])
            t[n] += float(l[2])
            if o.max() > 3 and int(t[n] * 5) != was.get(n):
                was[n] = int(t[n] * 5)
                print(actors[n].b.name, round(t[n], 2), B.ORD[int(o.argmax())], round(o.max(), 1), 'pelvis', round(o[1], 1), 'hands', *o[[B.ORD.index('hand_l'), B.ORD.index('hand_r')]].round(1), 'head', round(o[B.ORD.index('head')], 1))
        return
    w, h = left[0].size
    k = min(1., 372 / w)
    out = []
    for a, b in zip(left, right):
        im = Image.new('RGB', (2 * round(w * k) + 6, round(h * k) + 26), (251, 250, 246))
        im.paste(a.resize((round(w * k), round(h * k)), Image.LANCZOS), (0, 26))
        im.paste(b.resize((round(w * k), round(h * k)), Image.LANCZOS), (round(w * k) + 6, 26))
        film.write(im, "as the study draws it", (6, 5), 13, False)
        out.append(film.write(im, "from the game's own C# and files", (round(w * k) + 12, 5), 13, False))
    film.FILMS = TO
    real(FILMS[what], out[::2], film.FPS / 2)


real = film.gif
if __name__ == '__main__':
    os.makedirs(TO, exist_ok=True)
    for what in [a for a in sys.argv[1:] if a != '-v'] or FILMS:
        log.clear()
        posed.clear()
        both(what)
