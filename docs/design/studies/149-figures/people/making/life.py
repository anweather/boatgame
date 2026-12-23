# What a body does with nobody asking: breath, sway, blinks, eyes that jump to a thing and lead the head, and a mouth moved by nothing but how loud a voice is.
import numpy as np

SAY = ('SayAh', 'SayEe', 'SayOh', 'SayOo')
LIDS = dict(Blink=1., Sad=.27, Tired=.55, Proud=.2, Effort=.55, Laugh=.45, Smile=.15, Squint=.45, Cold=.4, Moved=.22, Stern=.18, LookDown=.27, Surprise=-.35, Afraid=-.4, Listening=-.12, BrowUp=-.07, Worry=-.08, LookUp=-.08)
MOUTHS = dict(Laugh=.75, Surprise=.7, Afraid=.6, Effort=.5, Cold=.5, Smile=.35, Sad=.3, Worry=.3, Tired=.2)
MOUTH = dict(opens=30., closes=17., quiet=.10, rise=.05, slide=16., tires=.16, slack=.55, beat=2.4)
VOICE = dict(floor=.035, fades=.05, gate=.07, wide=.85)
picks = np.random.default_rng
EYES = dict(turn=.55, up=.42, share=.62, jump=.045, head=5.5, most=1.15)


class Loudness:
    def __init__(s):
        s.most, s.still = VOICE['floor'], 0.

    def step(s, level, dt):
        s.most = max(level, VOICE['floor'], s.most * (1 - VOICE['fades'] * dt))
        x = level / s.most
        return float(np.clip((x - VOICE['gate']) / (VOICE['wide'] - VOICE['gate']), 0, 1) ** .8)


class Mouth:
    def __init__(s, seed=0):
        s.rng = picks(seed)
        s.open, s.slow, s.shape, s.w, s.since, s.was = 0., 0., 0, np.zeros(4), 9., False
        s.held = 0.

    def step(s, loud, dt):
        loud = float(np.clip(loud, 0, 1))
        s.since += dt
        up = loud > s.slow + MOUTH['rise']
        if up and not s.was and s.since > .11:
            s.shape = (s.shape + 1 + int(s.rng.integers(0, 3))) % 4
            s.since = 0.
        s.was = up
        s.slow += (loud - s.slow) * min(1, 9 * dt)
        loud = loud * float(np.clip(.62 + (loud - s.slow) * MOUTH['beat'], .22, 1))
        s.held = s.held + dt if s.open > .30 else max(0., s.held - 4 * dt)
        loud = loud * (1 - MOUTH['slack'] * float(np.clip((s.held - MOUTH['tires']) / .12, 0, 1)))
        s.open += (loud - s.open) * min(1, (MOUTH['opens'] if loud > s.open else MOUTH['closes']) * dt)
        s.w += (np.eye(4)[s.shape] - s.w) * min(1, MOUTH['slide'] * dt)
        talk = max(0, s.open - MOUTH['quiet'])
        out = {n: float(k * min(1., 1.25 * talk ** .75)) for n, k in zip(SAY, s.w)}
        out['SayMm'] = .45 * float(np.clip(1 - talk * 9, 0, 1)) * float(np.exp(-max(0, s.since - .1) * 2.2))
        return out


def voice(seed, spans, seconds, rate=100):
    rng = np.random.default_rng(seed)
    n = int(seconds * rate) + 1
    out = np.zeros(n)
    t = np.arange(n) / rate
    for a, b in spans:
        at = a
        while at < b - .1:
            long = rng.uniform(.13, .24)
            peak = rng.uniform(.45, 1.) * (1 - .35 * (at - a) / (b - a))
            u = np.clip((t - at) / long, 0, 1)
            out = np.maximum(out, peak * np.sin(np.pi * u ** .7) ** 1.2 * (u > 0) * (u < 1))
            at += long * .92 + (rng.uniform(.10, .22) if rng.random() < .13 else 0)
    return lambda x: float(out[int(np.clip(x * rate, 0, n - 1))])


class Life:
    def __init__(s, seed=0, still=1.):
        s.rng = picks([seed, 5])
        s.t = 0.
        s.mouth = Mouth(seed)
        s.still = still
        s.ph = np.array(s.rng.uniform(0, 6.28, 12))
        s.next, s.blink = s.rng.uniform(.4, 2.2), -9.
        s.jumpat, s.off = s.rng.uniform(.2, 1.), np.zeros(2)
        s.eye, s.head = np.zeros(2), np.zeros(2)
        s.accent, s.brow = 0., 0.
        s.first = True

    def shut(s):
        u = s.t - s.blink
        return 0. if u < 0 else u / .055 if u < .055 else 1. if u < .085 else max(0., 1 - (u - .085) / .13)

    def step(s, dt, aim=None, loud=0., own=None, seconds=1., lead=1.):
        s.t += dt
        w = lambda i, f: np.sin(2 * np.pi * f * s.t + s.ph[i])
        aim = np.array(aim if aim is not None else (0., 0.), float)
        if s.t > s.jumpat:
            s.off = np.array(s.rng.normal(0, 1, 2)) * [.055, .032]
            s.jumpat = s.t + s.rng.uniform(.45, 1.7)
        goal = np.clip(aim, -EYES['most'], EYES['most'])
        if s.first:
            s.head, s.eye, s.first = goal * EYES['share'] * lead, goal.copy(), False
        far = np.abs(goal - s.eye).max()
        if far > .30 and s.t - s.blink > .5:
            s.blink = s.t
        s.eye += (goal - s.eye) * min(1, dt / EYES['jump'])
        s.head += (goal * EYES['share'] * lead - s.head) * (1 - np.exp(-dt * EYES['head'] * (.55 + .45 * min(1, far * 3))))
        gaze = s.eye + s.off * s.still - s.head
        if s.t > s.next:
            s.blink = s.t
            s.next = s.t + (s.rng.uniform(.22, .35) if s.rng.random() < .16 else s.rng.uniform(1.8, 5.2))
        mouth = s.mouth.step(loud, dt)
        hit = max(0., loud - .72) * 3
        s.accent += (hit - s.accent) * min(1, 12 * dt)
        s.brow += (float(s.mouth.slow > .2) * (.5 + .5 * w(6, .31)) - s.brow) * min(1, 5 * dt)
        k = s.still
        head = dict(look=s.head[0] + k * (.030 * w(0, .13) + .012 * w(1, .37)), nod=-s.head[1] + k * (.018 * w(2, .17) + .010 * w(3, .43)) + .075 * s.accent, tilt=k * (.030 * w(4, .11) + .012 * w(5, .29)))
        body = dict(side=k * (.010 * w(7, .19) + .005 * w(8, .41)), twist=k * .012 * w(9, .15), bend=k * .008 * w(10, .22))
        lean = np.tanh(2.2 * (w(2, .061) + .5 * w(9, .103)))
        s.sway = (k * .016 * lean, -k * .024 * lean)
        s.arms = k * np.array([.030 * w(1, .23), .030 * w(3, .19)])
        face = {}
        face['LookLeft'], face['LookRight'] = np.clip([gaze[0] / EYES['turn'], -gaze[0] / EYES['turn']], 0, 1.1)
        face['LookUp'], face['LookDown'] = np.clip([gaze[1] / EYES['up'], -gaze[1] / EYES['up']], 0, 1.1)
        face['BrowUp'] = max(0., .10 * k * w(11, .21)) + .45 * s.brow * min(1, s.accent + .35) * (s.mouth.slow > .12)
        face['Smile'] = .06 * k * (1 + w(6, .09))
        return head, body, face, mouth, s.shut()


def together(own, life, mouth, shut):
    f = {}
    for part in (own, life):
        for c, v in part.items():
            f[c] = f.get(c, 0) + v
    gx, gy = f.pop('gx', 0), f.pop('gy', 0)
    x = f.pop('LookLeft', 0) - f.pop('LookRight', 0) + gx
    y = f.pop('LookUp', 0) - f.pop('LookDown', 0) + gy
    f.update(LookLeft=min(1.2, max(0, x)), LookRight=min(1.2, max(0, -x)), LookUp=min(1.2, max(0, y)), LookDown=min(1.2, max(0, -y)))
    feel = [c for c in f if c in MOUTHS or c in ('Stern', 'Moved', 'Proud', 'Listening')]
    whole = sum(max(0, f[c]) for c in feel)
    if whole > 1.25:
        for c in feel:
            f[c] *= 1.25 / whole
    busy = sum(f.get(c, 0) * k for c, k in MOUTHS.items())
    talk = sum(v for c, v in mouth.items() if c != 'SayMm')
    for c, k in MOUTHS.items():
        if c in f:
            f[c] *= 1 - .45 * k * min(1, talk * 1.5)
    for c, v in mouth.items():
        f[c] = f.get(c, 0) + v * max(.25, 1 - .7 * busy)
    lids = sum(f.get(c, 0) * k for c, k in LIDS.items() if c != 'Blink')
    want = max(f.get('Blink', 0), shut)
    f['Blink'] = float(np.clip(max(want * (1 - lids), min(0., 1.02 - lids)), -.6, 1.4))
    return f
