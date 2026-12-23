# Every move the people have, as key poses and loops: gestures, each city's own, work and rest, children's games, and what a sailor's body says by itself.
from move import *

pi, sin, cos = np.pi, np.sin, np.cos
MOVES = {}
HIP = .925


def move(name, seconds, keys=(), kind='gesture', **k):
    m = Move(name, seconds, keys, **k)
    m.kind = kind
    MOVES[name] = m
    return m


def G(at, thumb, n, r=.016, of='world', pole=(.8, -.6, -.6), lift=0., hand=None):
    n, thumb = np.array(n, float), nrm(np.array(thumb, float))
    n = nrm(n - (n @ thumb) * thumb)
    return A(at, np.cross(n, thumb), n, hand or ('grip', r), of, 'palm', pole, lift)


def world(p, q):
    return (sign(q) * p[0], -p[1], p[2])


def bump(t, at, wide):
    return float(np.exp(-((t - at) / wide) ** 2))


def part(t, a, b):
    u = np.clip((t - a) / (b - a), 0, 1)
    return float(u * u * (3 - 2 * u))


move('Stand', 4.0, [(0, dict(Smile=.05))], loop=True, kind='rest', doc='Standing at ease, the weight on one leg')

UP = A((.16, .20, .20), (.10, .05, 1), (0, 1, -.05), 'spread', pole=(.6, -.4, -1), lift=.06)
move('Greet', 2.4, [
    (0, dict(r=REST, nod=0, tilt=0, side=0, Smile=.1, BrowUp=0)),
    (.18, dict(nod=-.06, BrowUp=1.)),
    (.45, dict(r=UP, tilt=.07, side=-.03, Smile=.9, BrowUp=.5)),
    (.68, dict(r=A((.24, .18, .20), (.36, .05, 1), (.1, 1, 0), 'spread', pole=(.6, -.4, -1), lift=.06), nod=.02)),
    (.90, dict(r=A((.11, .20, .20), (-.22, .05, 1), (-.1, 1, 0), 'spread', pole=(.6, -.4, -1), lift=.06), BrowUp=.1)),
    (1.12, dict(r=A((.23, .18, .20), (.34, .05, 1), (.1, 1, 0), 'spread', pole=(.6, -.4, -1), lift=.06), nod=.10)),
    (1.36, dict(r=UP, nod=.03, tilt=.05, Smile=.8)),
    (1.95, dict(r=REST, nod=0, tilt=0, side=0)),
    (2.4, dict(Smile=.35, BrowUp=0))], doc='A hand up beside the face, brows lifted, a small wave')

HIGH = lambda x: A((.16 + x * .26, .02, .47 - .05 * abs(x)), (x * .9, 0, 1), (0, 1, 0), 'spread', pole=(1, -.2, -.2), lift=.40)
move('Hail', 3.0, [
    (0, dict(r=REST, y=0, side=0, look=0, Smile=.2, SayAh=0, kl=.1, z=0, roll=0)),
    (.45, dict(r=HIGH(.1), side=.10, Smile=1., z=-.01, roll=.03)),
    (.80, dict(r=HIGH(.9), side=-.03, SayAh=.5, x=.03)), (1.15, dict(r=HIGH(-.7), side=.13, x=-.03)), (1.50, dict(r=HIGH(.9), side=-.03, x=.03)), (1.85, dict(r=HIGH(-.7), side=.13, SayAh=.4, x=-.03)), (2.15, dict(r=HIGH(.5), side=.03, x=0, SayAh=0)),
    (2.85, dict(r=REST, side=0, roll=0, z=0, Smile=.5)), (3.0, {})], doc='The whole arm swung over the head: read from 15 m and more')

move('Nod', 1.2, [(0, dict(nod=0, Smile=.1, Blink=0)), (.14, dict(nod=-.05, BrowUp=.4)), (.38, dict(nod=.30, Blink=.55)), (.70, dict(nod=-.02, Blink=0, BrowUp=0, Smile=.35)), (1.0, dict(nod=0)), (1.2, dict(Smile=.2))], doc='One nod: I see you, or agreed')

move('Yes', 1.9, [
    (0, dict(nod=0, bend=0, Smile=.2, r=REST)), (.15, dict(nod=-.08)), (.38, dict(nod=.30, bend=.05, Smile=.7, r=A((.06, .30, -.24), (.05, 1, .25), (-.2, .15, 1), 'soft', pole=(.8, -.5, -.7)))),
    (.62, dict(nod=-.04)), (.86, dict(nod=.30, bend=.06, r=A((.09, .33, -.28), (.1, 1, .1), (-.2, 0, 1), 'soft', pole=(.8, -.5, -.7)))), (1.12, dict(nod=0)), (1.30, dict(nod=.12, bend=.03)), (1.70, dict(nod=0, bend=0, r=REST, Smile=.5)), (1.9, {})], doc='Two deep nods, an open hand')

CUTOFF = lambda x: A((x, .30, -.22), (-.55, 1, 0), (0, 0, -1), 'flat', pole=(.9, -.5, -.4))
move('No', 2.0, [
    (0, dict(look=0, r=REST, Stern=0, nod=0, bend=0, BrowUp=0)), (.22, dict(look=.30, Stern=.55, r=CUTOFF(-.24), nod=.05, bend=-.02)), (.52, dict(look=-.32, r=CUTOFF(.22))), (.82, dict(look=.28, r=CUTOFF(-.14))), (1.10, dict(look=-.18, r=CUTOFF(.16))),
    (1.40, dict(look=0, nod=.02)), (1.80, dict(r=REST, nod=0, bend=0, Stern=.25)), (2.0, {})], doc='The head shaken, a flat hand cut sideways')

HEART = A((-.05, .015, .02), (-.95, .10, .42), (.05, -1, .1), 'flat', 'chest', 'palm', (.95, .1, -.75))
move('Thanks', 2.8, [
    (0, dict(r=REST, nod=0, bend=0, tilt=0, Moved=0, Blink=0, Smile=.2)), (.50, dict(r=HEART, nod=-.04, Moved=.6, tilt=.05)), (1.00, dict(nod=.30, bend=.20, Blink=.95, Moved=.8)), (1.50, dict(nod=.30, bend=.20, Blink=.9, r=HEART)),
    (1.95, dict(nod=-.02, bend=.03, Blink=0, Smile=.6, r=HEART)), (2.10, dict(Moved=.4)), (2.65, dict(r=REST, nod=0, bend=0, tilt=0)), (2.8, dict(Smile=.6, Moved=.1))], doc='A hand laid on the heart, a small bow with the eyes shut')

BYE = lambda h, z=.26: A((.20, .20, z), (.12, .1, 1), (0, 1, 0), h, pole=(.7, -.4, -1), lift=.12)
move('Farewell', 3.2, [
    (0, dict(r=REST, yaw=0, twist=0, tilt=0, Smile=.2, Sad=0, y=0)), (.55, dict(r=BYE('spread'), tilt=.10, Smile=.6)), (.85, dict(r=BYE('claw'), Sad=.35)), (1.10, dict(r=BYE('spread'))), (1.35, dict(r=BYE('claw'))), (1.60, dict(r=BYE('spread', .30), twist=-.12, tilt=.14)),
    (1.85, dict(r=BYE('claw', .30))), (2.15, dict(r=BYE('spread', .28), nod=0)), (2.40, dict(nod=.14)), (2.95, dict(r=REST, twist=0, tilt=0, nod=0, Smile=.45, Sad=.25)), (3.2, {})], doc='A high hand whose fingers fold and open, the head to one side')

OUT, IN = A((.10, .46, -.02), (.05, 1, .15), (-.25, 0, 1), 'flat', pole=(.8, -.4, -.8), lift=.05), A((-.10, .20, .04), (-.55, -.35, .85), (-.3, -1, -.2), 'cup', pole=(1, -.2, -.6), lift=.05)
move('Beckon', 2.6, [
    (0, dict(r=REST, nod=0, twist=0, bend=0, Smile=.2, BrowUp=0, tip=0)), (.40, dict(r=OUT, bend=.07, twist=.10, Smile=.7, BrowUp=.8)), (.72, dict(r=IN, bend=-.05, twist=-.10, nod=-.10, tilt=0)), (1.06, dict(r=OUT, bend=.07, twist=.10, nod=.02)), (1.38, dict(r=IN, bend=-.06, twist=-.12, nod=-.12, tilt=.10)),
    (1.70, dict(r=A((.0, .30, .02), (-.3, .5, .8), (-.3, -.8, .5), 'cup', pole=(1, -.2, -.6)), bend=-.03)), (2.30, dict(r=REST, twist=0, bend=0, nod=0, tilt=0, BrowUp=0, Smile=.5)), (2.6, {})], doc='The arm goes out open and scoops you in, twice')

POINT = lambda z=.03, n=.0: A((.20 + n, .47, z), (.42 + n, 1, .06), (-1, .4, 0), 'point', pole=(.7, -.5, -1), lift=.10)
move('LookThere', 3.2, [
    (0, dict(gx=0, look=0, twist=0, r=REST, Surprise=0, Smile=.1, bend=0, x=0, rz=0)), (.16, dict(gx=-1.)), (.40, dict(look=-.42, Surprise=.45, gx=-.5)), (.70, dict(r=POINT(), twist=-.18, bend=.10, gx=0, y=.03, lp=0)), (.86, dict(r=POINT(.06, .02))), (1.02, dict(r=POINT(.03), Surprise=.3)),
    (1.45, dict(look=-.42, r=POINT(.03))), (1.62, dict(gx=.9)), (1.85, dict(look=.12, gx=.1, BrowUp=.8, Smile=.5)), (2.10, dict(look=.12, twist=-.12)), (2.22, dict(gx=-.8)), (2.42, dict(look=-.38, gx=-.2, r=POINT(.05), BrowUp=0)), (3.05, dict(r=REST, look=0, twist=0, bend=0, y=0, gx=0, Surprise=0, Smile=.4)), (3.2, {})],
     doc='The eyes go first, then the head, then the arm; a look back at you to see that you saw')

WAY = lambda x, z=-.06: A((.24 + x, .40 - x * .5, z), (.75 + x, .8 - x, .02), (-.75, .75, .15), 'flat', pole=(.7, -.6, -1), lift=.04)
move('ThatWay', 2.8, [
    (0, dict(r=REST, look=0, twist=0, Smile=.2)), (.45, dict(r=WAY(-.14, .02), look=-.12, nod=0)), (.80, dict(r=WAY(.06), look=-.42, twist=-.16, nod=.05)), (1.00, dict(r=WAY(.04, .05))), (1.22, dict(r=WAY(.10, -.05), nod=.12)), (1.45, dict(r=WAY(.08, .06), look=-.42)),
    (1.70, dict(r=WAY(.14, -.03), nod=.02, look=.05, BrowUp=.5)), (2.05, dict(nod=.14, look=.05)), (2.55, dict(r=REST, look=0, twist=0, nod=0, BrowUp=0, Smile=.5)), (2.8, {})], doc='An open hand laid along the way, chopped twice, and a nod')

SHRUG = A((.20, .24, -.24), (.80, .65, .12), (-.1, .1, 1), 'spread', pole=(.35, -.9, -.8), lift=.42)
move('Shrug', 2.0, [
    (0, dict(both=REST, tilt=0, nod=0, Shrug=0, BrowUp=0)), (.42, dict(both=SHRUG, tilt=.16, nod=-.02, BrowUp=1., Sad=.45, bend=-.03)), (.95, dict(both=SHRUG, tilt=.18)), (1.10, dict(look=0)), (1.25, dict(look=.10)), (1.60, dict(both=REST, tilt=0, look=0, nod=0, bend=0, BrowUp=0, Sad=0)), (2.0, dict(Smile=.2))], doc='Both palms turned up, the shoulders to the ears, the mouth pulled down')

GIVE = A((-.10, .37, -.18), (-.15, 1, .10), (0, 0, 1), 'cup', pole=(.8, -.5, -.8), lift=.02)
move('HoldOut', 3.2, [
    (0, dict(r=REST, l=REST, nod=0, bend=0, Smile=.2, gy=0)), (.45, dict(r=A((-.12, .18, -.20), (-.4, .9, .1), (0, 0, 1), 'cup', pole=(.8, -.5, -.8)), nod=.26, gy=-.5)), (.95, dict(r=GIVE, bend=.08, gy=-.5, Smile=.4, l=A((-.02, .22, -.30), (-.6, .8, .1), (0, 0, 1), 'soft', pole=(.8, -.5, -.8)))),
    (1.25, dict(nod=.02, gy=0, BrowUp=.9, Smile=.6)), (1.60, dict(r=A((-.10, .39, -.16), (-.15, 1, .14), (0, 0, 1), 'cup', pole=(.8, -.5, -.8)), nod=-.02)), (1.85, dict(r=GIVE, tilt=.08)), (2.55, dict(r=GIVE, bend=.08, tilt=.08, l=REST, BrowUp=.3)), (3.1, dict(r=REST, bend=0, tilt=0, nod=0, BrowUp=0)), (3.2, {})],
     doc='An ask held out: a token on the open palm, the eyes from it to you', props=dict(held=[('r', 'token')]))


def clap_hands(t, v):
    a, b = part(t, .10, .40), part(t, 2.1, 2.55)
    w = a * (1 - b)
    beat = (t - .42) / .27
    gap = (.5 - .5 * cos(2 * pi * np.clip(beat, 0, 6))) if 0 < beat < 6 else 0
    gap = .004 + .10 * gap + .20 * (1 - w)
    return {q: A((gap * (1 if q == 'l' else 1.05) + .004, .30, -.02 + .015 * sin(beat * 2)), (-.12, .72, .72) if q == 'l' else (-.25, .85, .50), (-1, .0, 0), 'flat', 'chest', 'palm', (1, -.1, -.7)) for q in SIDES} if w > .02 else {}


move('Clap', 2.8, [(0, dict(both=REST, Smile=.3, Laugh=0, nod=0, bend=0)), (.38, dict(both=A((.12, .30, -.02), (-.2, .8, .6), (-1, 0, 0), 'flat', 'chest', 'palm', (1, -.1, -.7)), Smile=.6, Laugh=.4, bend=.03)), (.8, dict(nod=-.05)), (1.4, dict(nod=.05, tilt=.06)), (2.1, dict(nod=-.03, tilt=0, Laugh=.5)),
                   (2.12, dict(both=A((.12, .30, -.02), (-.2, .8, .6), (-1, 0, 0), 'flat', 'chest', 'palm', (1, -.1, -.7)))), (2.65, dict(both=REST, bend=0, nod=0, Laugh=.1, Smile=.6)), (2.8, {})], hands=lambda t, v: clap_hands(t, v) if .42 <= t <= 2.1 else {}, doc='Six claps before the chest')

VEE = lambda k, h='spread': A((.17 + .05 * k, .04, .47), (.35 + .2 * k, 0, 1), (0, 1, 0), h, pole=(1, -.3, 0), lift=.45)


def hop(t, v):
    out = {}
    for at in (.55, 1.12):
        u = (t - at) / .32
        if 0 < u < 1:
            h = 4 * u * (1 - u) * .16
            out['z'] = h
            for q in 'lr':
                out[q + 'z'] = h + .035 * sin(pi * u)
                out[q + 'p'] = .55 * sin(pi * u)
        elif -.5 < u <= 0 or 1 <= u < 1.6:
            d = sin(pi * ((u + .5) / .5 if u <= 0 else (u - 1) / .6))
            out['z'] = -.10 * d
            out['bend'] = v['bend'] + .12 * d
    return out


move('Cheer', 2.6, [(0, dict(both=REST, Smile=.3, Laugh=0, nod=0, bend=0)), (.36, dict(both=A((.16, .22, -.10), (.1, .6, .8), (-1, 0, 0), 'fist', pole=(.8, -.6, -.8)), nod=.06, Laugh=.5)), (.66, dict(both=VEE(0), nod=-.22, bend=-.10, Laugh=1.)), (.98, dict(both=VEE(1.), nod=-.12)), (1.22, dict(both=VEE(-.2), nod=-.24)),
                    (1.50, dict(both=VEE(1.), tilt=.08)), (1.75, dict(both=VEE(.2), tilt=-.06)), (2.0, dict(both=VEE(.8), tilt=0)), (2.5, dict(both=REST, nod=0, bend=0, Laugh=.4)), (2.6, {})], each=hop, stand=True, doc='Both arms thrown up and two hops: read from across the water')

SKY = lambda x: A((.10 + x, .24, .44), (.12 + x, .42, 1), (-1, .1, 0), 'point', pole=(.9, -.3, -.2), lift=.38)
move('PointSky', 3.0, [(0, dict(r=REST, nod=0, gy=0, Surprise=0, look=0, bend=0)), (.18, dict(gy=1.)), (.45, dict(nod=-.42, look=-.12, Surprise=.5, gy=.4)), (.78, dict(r=SKY(0), bend=-.12, l=REST)), (1.1, dict(r=SKY(.05))), (1.45, dict(r=SKY(-.02), nod=-.46)), (1.70, dict(gy=-.6, gx=.4)), (1.95, dict(nod=-.12, look=.10, gy=0, gx=0, Smile=.5, BrowUp=.6)),
                       (2.25, dict(r=SKY(.02), nod=-.12)), (2.85, dict(r=REST, nod=0, look=0, bend=0, Surprise=0, BrowUp=0)), (3.0, {})], doc='The head goes back and the arm up')

LIPS_ = A((-.004, .012, -.055), (-.42, .10, 1), (-.75, -.62, 0), 'point', 'mouth', 'palm', (.9, .1, -1))
move('Hush', 2.6, [(0, dict(r=REST, bend=0, nod=0, SayOo=0, z=0, BrowUp=0, l=REST)), (.42, dict(r=LIPS_, bend=.10, nod=.05, z=-.04, SayOo=.7, BrowUp=.7)), (.70, dict(l=A((.12, .30, -.26), (.1, 1, 0), (0, 0, -1), 'flat', pole=(.8, -.5, -.6)))), (1.0, dict(l=A((.13, .31, -.32), (.1, 1, -.05), (0, 0, -1), 'flat', pole=(.8, -.5, -.6)), gx=-.8)), (1.3, dict(gx=.8)), (1.6, dict(gx=0, r=LIPS_, l=A((.13, .31, -.32), (.1, 1, -.05), (0, 0, -1), 'flat', pole=(.8, -.5, -.6)), bend=.10, z=-.04)),
                   (2.35, dict(r=REST, l=REST, bend=0, nod=0, z=0, SayOo=0, BrowUp=0)), (2.6, dict(Smile=.2))], doc='A finger at the lips, the other hand pressing the air down, a small crouch')

SHOULDER = lambda z=0.: A((-.02, .54, .045 + z), (-.12, 1, -.10), (.08, .05, -1), 'soft', pole=(.9, -.4, -.7), lift=.10)
move('HandOnShoulder', 3.0, [(0, dict(r=REST, bend=0, y=0, tilt=0, Moved=0, Smile=.1, ry=0, rz=0)), (.30, dict(rz=.05, ry=.08)), (.52, dict(rz=0, ry=.16)), (.62, dict(r=SHOULDER(.06), y=.10, bend=.06, tilt=.10, Moved=.5)), (.80, dict(r=SHOULDER())), (1.05, dict(r=SHOULDER(.04), nod=.05)), (1.25, dict(r=SHOULDER(), nod=.12)), (1.45, dict(r=SHOULDER(.035), nod=.03)), (1.65, dict(r=SHOULDER(), Smile=.5)),
                             (2.2, dict(r=SHOULDER(), nod=.02, ry=.16, rz=0, y=.10)), (2.5, dict(rz=.05, ry=.08)), (2.75, dict(rz=0, ry=0)), (2.85, dict(r=REST, bend=0, y=0, tilt=0, nod=0, Moved=.2)), (3.0, {})], doc='A step in, a hand set on the other\'s near shoulder and patted twice')

move('HelpUp', 3.4, [(0, dict(r=REST, z=0, bend=0, tip=0, y=0, ry=0, Effort=0, Smile=.3, nod=0, rz=0)), (.55, dict(r=A((-.03, .42, -.30), (-.1, 1, -.3), (-1, 0, .25), 'soft', pole=(.8, -.5, -.6)), z=-.15, bend=.38, tip=.20, ry=.24, y=.05, nod=-.10, BrowUp=.4)),
                     (1.15, dict(r=G((.12, .60, .62), (0, .15, 1), (-1, 0, 0), .022), z=-.20, bend=.52, tip=.30, y=.06)), (1.5, dict(r=G((.12, .56, .66), (0, .1, 1), (-1, 0, 0), .022), Effort=.9, Smile=0, y=-.04, z=-.20, bend=.30)), (2.15, dict(r=G((.12, .42, 1.02), (0, .1, 1), (-1, 0, 0), .022), Effort=.8, y=-.05, z=-.07, bend=-.02, tip=-.02, nod=0, ry=.20)),
                     (2.45, dict(r=G((.12, .40, 1.10), (0, .1, 1), (-1, 0, 0), .022), Effort=0, Laugh=.4, z=-.02)), (2.75, dict(r=G((.12, .40, 1.07), (0, .1, 1), (-1, 0, 0), .022), BrowUp=0)), (3.25, dict(r=REST, y=0, z=0, bend=0, tip=0, ry=0, Laugh=.1, Smile=.6)), (3.4, {})], hands=lambda t, v: clasp(t, True), stand=True, doc='A hand held down to one sitting, and a pull')


def clasp(t, mine):
    y = float(eased([1.15, 1.5, 2.15, 2.45, 2.75, 3.0], [.60, .565, .43, .40, .40, .40], [t])[0])
    z = float(eased([1.15, 1.5, 2.15, 2.45, 2.75, 3.0], [.62, .66, 1.02, 1.08, 1.06, 1.05], [t])[0])
    share = part(t, .85, 1.15) * (1 - part(t, 2.8, 3.0))
    return {'r': dict(G((.12, y if mine else .75 - y, z), (0, .1, 1) if mine else (0, 0, 1), (-1, 0, 0), .022), share=share)} if share > 0 else {}


def rising(t, v):
    u = part(t, 1.45, 2.35)
    lean = bump(t, 1.72, .30)
    return dict(z=(.10 - HIP) * (1 - u), y=(-.42) * (1 - u) + .0 * u, bend=.40 * (1 - u) + .16 * lean, tip=.05 + .22 * lean - .05 * u, ly=.10 * (1 - u), ry=.02 * (1 - u), lx=.04 * (1 - u), rx=.02 * (1 - u), nod=v['nod'] - .35 * (1 - u) + .1 * u)


move('GetUp', 3.4, [(0, dict(r=A((.10, .20, -.18), (0, .8, -.5), (-1, 0, 0), 'soft', 'knee', pole=(.8, -.5, -.6)), l=A((.10, -.02, .05), (0, 1, -.3), (0, 0, -1), 'soft', 'knee', pole=(.8, -.5, -.3)), Tired=.5, nod=0)), (.6, dict(Tired=.3, Smile=.4, BrowUp=.4)), (1.15, dict(r=G((.12, .15, .62), (0, 0, 1), (-1, 0, 0), .022), l=A((.12, -.10, .04), (0, 1, -.3), (0, 0, -1), 'soft', 'knee', pole=(.8, -.5, -.3)), Effort=0)),
                    (1.5, dict(r=G((.12, .19, .66), (0, 0, 1), (-1, 0, 0), .022), Effort=.7, BrowUp=0, Tired=0)), (2.15, dict(r=G((.12, .33, 1.04), (0, 0, 1), (-1, 0, 0), .022), l=REST, Effort=.3)), (2.45, dict(r=G((.12, .35, 1.10), (0, 0, 1), (-1, 0, 0), .022), Effort=0, Smile=.9)), (2.75, dict(r=G((.12, .35, 1.07), (0, 0, 1), (-1, 0, 0), .022))), (3.25, dict(r=REST)), (3.4, {})], each=rising, hands=lambda t, v: clasp(t, False), doc='Taken by the hand and up from the ground')


def sitting(high, forward=.42, apart=.10, lean=.10, tuck=0.):
    return lambda t, v: dict(z=high + .10 - HIP, lx=apart, rx=apart * .8, ly=forward - tuck, ry=forward + .06, bend=v['bend'] + lean, kl=.25, kr=.25, lt=.15, rt=.2)


def warm(t, v):
    turn = part((t % 4) / 4, .55, .62) * (1 - part((t % 4) / 4, .92, .99))
    out = {}
    for q in SIDES:
        s_ = sin(2 * pi * t / 2 + (0 if q == 'l' else 1.1)) * .012
        if turn < .5:
            out[q] = A((.02, .40 + s_, -.26 + s_), (-.10, .8, .62), (-.1, 1, -.7), 'spread', pole=(.9, -.4, -.8))
        else:
            out[q] = A((.02, .38 + s_, -.26), (-.25, .75, .62), (.1, -1, .7), 'soft', pole=(.9, -.4, -.8))
    return out


SPREADW = A((.02, .40, -.26), (-.10, .8, .62), (-.1, 1, -.7), 'spread', pole=(.9, -.4, -.8))
RUB = lambda y: A((.012, .30 + y, -.16), (-.35, .8, .45), (-1, .1, 0), 'flat', 'chest', 'palm', (1, -.1, -.7))
move('WarmHands', 5.0, [(0, dict(both=SPREADW, bend=.16, nod=.16, Cold=.25, Smile=.15, gy=-.3, z=-.03)), (.9, dict(both=A((.03, .42, -.24), (-.10, .8, .62), (-.1, 1, -.7), 'spread', pole=(.9, -.4, -.8)), bend=.20)), (1.8, dict(both=SPREADW)),
                        (2.2, dict(l=RUB(.03), r=RUB(-.03), Cold=.1, Smile=.4)), (2.45, dict(l=RUB(-.03), r=RUB(.03))), (2.7, dict(l=RUB(.03), r=RUB(-.03))), (2.95, dict(l=RUB(-.03), r=RUB(.03), nod=.10)), (3.2, dict(l=RUB(.03), r=RUB(-.03))), (3.5, dict(l=RUB(-.02), r=RUB(.02), bend=.14)), (4.1, dict(both=SPREADW)), (5.0, dict(both=SPREADW, bend=.16, nod=.16, Cold=.25, Smile=.15, gy=-.3, z=-.03))],
     loop=True, doc='Palms to the fire, then rubbed together')


def shiver(t, v):
    s_ = sin(2 * pi * 7 * t) * (.65 + .35 * sin(2 * pi * t / 2))
    return dict(twist=.020 * s_, look=.014 * s_, x=.004 * s_, z=-.035, kl=-.05, kr=-.05, lx=-.03, rx=-.03)


HUGL, HUGR = A((-.150, .075, .045), (-1, -.15, .55), (.15, -1, .1), 'rest', 'chest', 'palm', (1, .25, -1), .22), A((-.145, .105, .0), (-1, -.15, .5), (.15, -1, .1), 'rest', 'chest', 'palm', (1, .25, -1), .22)
move('Shiver', 4.0, [(0, dict(l=HUGL, r=HUGR, bend=.20, nod=.16, Cold=1.)), (1.0, dict(tilt=.05)), (2.0, dict(nod=.10, Cold=.8, tilt=0)), (3.0, dict(tilt=-.05)), (4.0, dict(l=HUGL, r=HUGR, bend=.20, nod=.16, Cold=1., tilt=0))], loop=True, each=shiver, doc='Arms wrapped round, shoulders up, a fast small shake')

BROWH = A((-.055, .035, .012), (-.95, .35, .06), (0, .28, -1), 'flat', 'brow', 'palm', (1, .1, -.5), .20)
move('ShieldEyes', 3.4, [(0, dict(r=REST, look=0, bend=0, Squint=0, nod=0)), (.50, dict(r=BROWH, Squint=.9, bend=.06, nod=.02)), (.9, dict(look=.38, twist=.10)), (1.5, dict(look=.40)), (2.1, dict(look=-.35, twist=-.10)), (2.7, dict(look=-.35, r=BROWH, bend=.06)), (3.25, dict(r=REST, look=0, twist=0, bend=0, Squint=0, nod=0)), (3.4, {})], doc='A flat hand over the brow, and a slow look along the horizon')

EARH = A((.035, -.012, -.01), (.05, -.05, 1), (-.45, .85, 0), 'cup', 'ear', 'palm', (1, .0, -.7), .18)
move('Listen', 3.4, [(0, dict(r=REST, look=0, tilt=0, bend=0, Listening=0)), (.25, dict(Listening=.6, gx=.5)), (.55, dict(r=EARH, look=.40, tilt=-.18, bend=.10, Listening=1., gx=.6, twist=.08)), (1.2, dict(gx=.8, SayMm=.4)), (1.8, dict(gx=-.4, tilt=-.22)), (2.5, dict(r=EARH, look=.40, tilt=-.20, bend=.10, gx=.3, twist=.08)), (2.85, dict(BrowUp=.7)), (3.25, dict(r=REST, look=0, tilt=0, bend=0, twist=0, gx=0, Listening=.2, BrowUp=0, SayMm=0)), (3.4, {})], doc='Everything stops; a hand cupped behind the ear turned to the sound')

RIB = A((.30, .30, .06), (.10, .35, 1), (.75, .75, 0), 'flat', pole=(.8, -.5, -1), lift=.05)
move('BoneTruth', 3.4, [(0, dict(r=REST, look=0, nod=0, Stern=0, gx=0)), (.20, dict(gx=-.8)), (.70, dict(r=RIB, look=-.25, gx=-.2, nod=.04, twist=-.06)), (1.1, dict(Blink=0, r=RIB)), (1.35, dict(look=0, gx=0, Stern=.30, Proud=.3)), (1.7, dict(nod=.04)), (2.0, dict(nod=.16)), (2.35, dict(nod=0, r=RIB)), (3.1, dict(r=REST, twist=0, Stern=0, Proud=0, Smile=.25)), (3.4, {})], kind='bone', props=dict(set=['rib']), doc='Bone city: a hand laid flat on the nearest rib before a true thing')

SAMEL, SAMER = A((-.015, .30, .03), (-1, .45, 0), (0, 0, -1), 'flat', 'belly', 'palm', (1, -.2, -.3)), A((-.015, .30, .20), (-1, .45, 0), (0, 0, -1), 'flat', 'belly', 'palm', (1, -.2, -.3))
flip = lambda a, n: dict(a, n=n)
move('StiltSame', 3.2, [(0, dict(l=REST, r=REST, nod=0, gy=0)), (.55, dict(r=dict(SAMER, at=(.05, .30, .20)), l=flip(dict(SAMEL, at=(.05, .30, .02)), (0, 0, 1)), gy=-.4, Smile=.2, nod=.05)), (1.2, dict(r=SAMER, l=flip(SAMEL, (0, 0, 1)), nod=.24, gy=-.6)), (1.7, dict(r=dict(SAMER, at=(-.015, .30, .15)), l=flip(dict(SAMEL, at=(-.015, .30, .07)), (0, 0, 1)), nod=.24)), (2.0, dict(nod=.02, gy=0, Smile=.55)), (2.4, dict(r=dict(SAMER, at=(-.015, .30, .15)), l=flip(dict(SAMEL, at=(-.015, .30, .07)), (0, 0, 1)))), (3.0, dict(l=REST, r=REST, nod=0, Smile=.4)), (3.2, {})],
     kind='stilt', doc='Stilt city: two flat hands one over the other, a lamp and its double: as it should be')


def heel(t, v):
    d = max(0, sin(pi * (t - .45) / .28)) if .45 < t < 1.01 else 0
    u = abs(sin(pi * (t - .45) / .28)) if .45 < t < 1.01 else 0
    return dict(rp=.38 * u, rz=.040 * u, ry=.02 * u)


move('StiltHeel', 1.8, [(0, dict(nod=0, Smile=.2, x=0)), (.4, dict(nod=.06, x=.025, gy=-.3)), (.6, dict(nod=.16)), (1.0, dict(nod=.10, Smile=.6, gy=0)), (1.6, dict(nod=0, x=0)), (1.8, {})], each=heel, stand=True, kind='stilt', doc='Stilt city: a heel tapped twice on the plank: agreed')

CUPL, CUPR = lambda z=0.: A((.045, .24, .03 + z), (-.45, .75, .55), (-.75, -.15, .65), 'cup', 'belly', 'palm', (1, -.2, -.6)), lambda z=0.: A((.045, .24, .03 + z), (-.45, .75, .55), (-.75, -.15, .65), 'cup', 'belly', 'palm', (1, -.2, -.6))
move('CapLight', 4.0, [(0, dict(l=CUPL(), r=CUPR(), nod=.08, gy=-.2, Smile=.25, tilt=0)), (.8, dict(l=CUPL(.03), r=CUPR(.02), nod=.0, gy=0, tilt=.06)), (1.5, dict(l=CUPL(.0), r=CUPR(.02), nod=-.34, gy=.8)), (2.3, dict(l=CUPL(.10), r=CUPR(.10), nod=-.36, gy=.7, tilt=-.04)), (3.1, dict(l=CUPL(.01), r=CUPR(.0), nod=.16, gy=-.6)), (4.0, dict(l=CUPL(), r=CUPR(), nod=.08, gy=-.2, Smile=.25, tilt=0))], loop=True, kind='cap',
     doc='Town in the caps: hands cupped as if round a small light, the eyes on the caps and not on you')


def shuffle(t, v):
    u = part(t, .35, 1.25) * (1 - part(t, 2.3, 3.0))
    ang = -.95 * u
    out = dict(yaw=ang, z=-.012)
    for q, a, b in (('r', .35, .75), ('l', .7, 1.2)):
        w = part(t, a, b) * (1 - part(t, 2.3 + (0 if q == 'l' else .3), 2.7 + (0 if q == 'l' else .3)))
        th = -.95 * w
        base = np.array([sign(q) * .085, 0])
        p = np.array([cos(th) * base[0], sin(th) * base[0]])
        out[q + 'x'], out[q + 'y'] = sign(q) * (p[0] - base[0]), -p[1]
        out[q + 't'] = sign(q) * th
        out[q + 'z'] = .05 * sin(pi * np.clip((t - a) / (b - a), 0, 1)) + .05 * sin(pi * np.clip((t - 2.3 - (0 if q == 'l' else .3)) / .4, 0, 1))
    return out


move('CapFaceTheWay', 3.4, [(0, dict(look=0, nod=0, BrowUp=0, gx=0)), (.2, dict(gx=-1.)), (.5, dict(look=-.4, gx=-.3)), (1.2, dict(look=0, gx=0, nod=-.06)), (1.6, dict(look=.75, gx=.6, BrowUp=.7)), (2.0, dict(look=.75, nod=.12)), (2.3, dict(look=.4, nod=0)), (3.0, dict(look=0, gx=0, BrowUp=0, Smile=.3)), (3.4, {})], each=shuffle, kind='cap', doc='Town in the caps: never a pointed finger; the whole body turned to face the way')

def turning(way):
    def each(t, v):
        out = dict(yaw=way * 1.5708 * part(t, .20, 1.10), z=-.014 - .016 * bump(t, .62, .25), x=-way * .03 * bump(t, .40, .16) + way * .03 * bump(t, .85, .16))
        near, off = ('l', 'r') if way > 0 else ('r', 'l')
        for q, a, b in ((near, .18, .62), (off, .62, 1.08)):
            th = way * 1.5708 * part(t, a, b)
            out[q + 'x'], out[q + 'y'] = .085 * (cos(th) - 1), -sign(q) * .085 * sin(th)
            out[q + 't'] = sign(q) * th
            out[q + 'z'] = .065 * sin(pi * np.clip((t - a) / (b - a), 0, 1))
            out[q + 'p'] = .30 * sin(pi * np.clip((t - a) / (b - a), 0, 1))
        return out
    return each


for name_, way_ in (('TurnLeft', 1), ('TurnRight', -1)):
    move(name_, 1.4, [(0, dict(look=0, gx=0)), (.10, dict(gx=.9 * way_)), (.35, dict(look=.55 * way_, gx=.3 * way_)), (1.05, dict(look=0, gx=0)), (1.4, {})], each=turning(way_), kind='go', doc='A quarter turn: the eyes, the head, then the feet, a step each')

PLANK = A((-.12, .42, -.02), (0, 1, .02), (-1, 0, 0), 'flat', 'eye', 'wrist', (1, -.2, -.6), .22)
move('ChalkPlank', 3.2, [(0, dict(r=REST, look=0, tilt=0, Squint=0, bend=0)), (.55, dict(r=PLANK, tilt=-.12, Squint=.8, bend=.05, look=.02, nod=.05)), (1.1, dict(r=dict(PLANK, at=(-.10, .46, -.02)))), (1.7, dict(r=PLANK, Squint=.8)), (1.95, dict(tilt=0, Squint=0, gx=.4)), (2.3, dict(nod=.14, r=PLANK, gx=0)), (2.95, dict(r=REST, nod=0, bend=0, look=0, Smile=.2)), (3.2, {})], kind='chalk', doc='Chalk city: an eye along a flat hand, as along a plank, to show the way')

DUST = lambda s_: A((-.05, .33, .02), (-.35, .85, .45 + s_), (-.5, -.1, .8), 'cup', 'chest', 'wrist', (1, -.2, -.7))
move('ChalkDust', 3.2, [(0, dict(r=REST, nod=0, gy=0)), (.45, dict(r=DUST(0), nod=.12, gy=-.4, SayMm=.4))] + [(.6 + .16 * i, dict(r=DUST(.16 if i % 2 else -.10))) for i in range(9)] + [(1.2, dict(gy=.7, nod=-.06, gx=.3)), (2.0, dict(gy=.5, nod=-.04)), (2.25, dict(gy=0, gx=0, nod=.10, BrowUp=.5, SayMm=0, r=DUST(0))), (2.95, dict(r=REST, nod=0, BrowUp=0)), (3.2, {})], kind='chalk', doc='Chalk city: dust rubbed off the fingers while thinking')

WEIGH = lambda z: A((.02, .33, -.20 + z), (-.1, 1, .05), (0, 0, 1), 'cup', pole=(.8, -.5, -.8))
move('SaltWeigh', 3.2, [(0, dict(r=REST, nod=0, gy=0)), (.45, dict(r=WEIGH(0), look=0, gy=.2)), (.75, dict(r=WEIGH(.06), side=.02)), (1.0, dict(r=WEIGH(-.02))), (1.25, dict(r=WEIGH(.05), SayMm=.5)), (1.5, dict(r=WEIGH(0), nod=0, gy=0)), (1.75, dict(nod=.24, gy=-.5)), (2.1, dict(nod=.02, gy=0, BrowUp=.7)), (2.35, dict(nod=.14, r=WEIGH(0))), (3.0, dict(r=REST, nod=0, BrowUp=0, SayMm=0, Smile=.3)), (3.2, {})], kind='salt', props=dict(held=[('r', 'token')]), doc='Salt city: what is handed over is weighed on the palm before it is looked at')

BRUSH = lambda u: A((-.03 - .0 * u, .20 - .0 * u, -.04 - .20 * u), (-.9, .3, -.3), (-.1, -.7, -.6), 'flat', 'chest', 'palm', (1, .0, -.4))
SLEEVE = A((.10, .24, -.26), (-.45, .85, -.05), (0, 0, -1), 'soft', pole=(1, -.4, -.4))
move('SaltBrush', 2.6, [(0, dict(l=REST, r=REST, nod=0)), (.40, dict(l=SLEEVE, r=A((-.13, .10, -.20), (-.8, .5, .1), (0, -.2, -1), 'flat', pole=(1, -.2, -.3)), nod=.16, gy=-.3)), (.62, dict(r=A((-.13, .33, -.24), (-.8, .5, .1), (0, -.2, -1), 'flat', pole=(1, -.2, -.3)))), (.88, dict(r=A((-.13, .12, -.18), (-.8, .5, .1), (0, -.2, -1), 'flat', pole=(1, -.2, -.3)))), (1.10, dict(r=A((-.13, .36, -.24), (-.8, .5, .1), (0, -.2, -1), 'flat', pole=(1, -.2, -.3)), l=SLEEVE)),
                        (1.5, dict(nod=0, gy=0, Proud=.4)), (1.75, dict(nod=.08)), (2.2, dict(l=REST, r=REST, nod=0)), (2.6, {})], kind='salt', doc='Salt city: salt brushed from the sleeve at the end of a sentence')


def knots(t, v):
    p = 2 * pi * t / 2
    pull = part((t % 4) / 4, .70, .78) * (1 - part((t % 4) / 4, .92, .99))
    w = 1 - pull
    return {'l': A((.045 + .10 * pull + .02 * sin(p) * w, .24, .05 + .025 * cos(p) * w), (-.75, .65, .15), (-.4, -.1, 1), 'claw', 'belly', 'palm', (1, -.2, -.5)),
            'r': A((.045 + .10 * pull - .03 * sin(2 * p) * w, .25 + .02 * sin(p) * w, .06 + .030 * sin(2 * p + 1) * w), (-.75, .65, .15), (-.4, -.1, .6 - .5 * sin(p) * w), 'claw', 'belly', 'palm', (1, -.2, -.5))}


move('HulkKnots', 4.0, [(0, dict(nod=.10, x=0, side=0, roll=0, gy=-.3, Smile=.3)), (1.0, dict(x=.03, side=-.04, roll=.03, nod=0, gy=0)), (2.0, dict(x=0, side=0, roll=0, nod=.04)), (3.0, dict(x=-.03, side=.04, roll=-.03, nod=.14, gy=-.4)), (4.0, dict(nod=.10, x=0, side=0, roll=0, gy=-.3, Smile=.3))], hands=knots, loop=True, kind='hulks', props=dict(held=[('two', 'line')]), doc='City of hulks: a short end of line knotted, pulled tight and undone while they talk, the knees riding a deck that is still')

TAP = lambda x: A((.26 + x, .28, -.16), (.75, .6, .15), (.1, -.3, -1), 'fist', pole=(.7, -.6, -.8))
move('HulkTap', 2.2, [(0, dict(r=REST, nod=0, look=0)), (.40, dict(r=TAP(0), look=-.18, gx=-.3)), (.58, dict(r=TAP(.055))), (.74, dict(r=TAP(0))), (.92, dict(r=TAP(.055), nod=0, gx=0)), (1.10, dict(r=TAP(0), look=0, Smile=.5)), (1.35, dict(nod=.18)), (1.7, dict(r=REST, nod=0)), (2.2, dict(Smile=.6))], kind='hulks', props=dict(set=['post']), doc='City of hulks: two knocks on the wood: done')

PLUME = lambda a: A((.12, .36, .06), (-.10 - .95 * a, .30, 1 - .35 * a), (-1 + .4 * a, .1, -.9 * a), 'flat', pole=(.8, -.4, -1), lift=.08)
move('ConePlume', 3.4, [(0, dict(r=REST, nod=0, gy=0)), (.18, dict(gy=1.)), (.45, dict(nod=-.36, look=.15, gy=.4, Squint=.4)), (1.0, dict(nod=-.36, r=REST)), (1.35, dict(r=PLUME(0), nod=-.05, look=0, gy=0, Squint=0)), (1.9, dict(r=PLUME(1.), side=-.05, tilt=-.10)), (2.4, dict(r=PLUME(1.), nod=0)), (2.6, dict(nod=.16, tilt=0, Stern=.2)), (3.1, dict(r=REST, nod=0, side=0)), (3.4, dict(Stern=0))], kind='cone', doc='Cone city: a look up at the plume, then a flat hand tilted as it leans')

DOWN = lambda z: A((.02, .38, z), (-.05, 1, .05), (0, 0, -1), 'flat', pole=(.8, -.6, -.4))
move('GiantHush', 2.8, [(0, dict(r=REST, z=0, nod=0, BrowUp=0, bend=0)), (.45, dict(r=DOWN(-.06), Worry=.4, BrowUp=.5, z=-.02, bend=.04)), (.95, dict(r=DOWN(-.24), nod=.10)), (1.25, dict(r=DOWN(-.12), gy=.5, nod=-.05)), (1.75, dict(r=DOWN(-.26), gy=0, nod=.10, SayOo=.4)), (2.55, dict(r=REST, z=0, nod=0, bend=0, Worry=0, BrowUp=0, SayOo=0, Smile=.3)), (2.8, {})], kind='giant', doc='City on the giant: a flat hand laid on the air: softly, it sleeps')

THROAT = A((-.03, .035, .15), (-.85, .1, .55), (.1, -1, .1), 'soft', 'chest', 'palm', (.95, .1, -.8))
move('GiantThanks', 2.6, [(0, dict(r=REST, nod=0, Blink=0)), (.50, dict(r=THROAT, Moved=.5)), (.9, dict(nod=.16, Blink=1.)), (1.55, dict(nod=.16, Blink=1., r=THROAT)), (1.85, dict(nod=0, Blink=0, Smile=.5)), (2.4, dict(r=REST, Moved=.1)), (2.6, {})], kind='giant', doc='City on the giant: a touch to the lashing knot at the throat, the eyes shut as it sleeps')

move('RookChin', 2.2, [(0, dict(nod=0, look=0, gx=0, gy=0)), (.16, dict(gx=-.9, gy=.6)), (.42, dict(nod=-.40, look=-.46, tilt=.06, gx=-.3, gy=.2, BrowUp=.6)), (.62, dict(nod=-.30)), (.82, dict(nod=-.44)), (1.15, dict(nod=-.40, look=-.46)), (1.30, dict(gx=.9)), (1.55, dict(nod=0, look=0, tilt=0, gx=0, gy=0)), (2.2, dict(BrowUp=0))], kind='rookery', doc='City of the rookery: the way shown with the chin, for hands are for holding on')

FISTL = A((-.01, .27, .06), (-.8, .55, .0), (-.55, -.8, 0), 'fist', 'belly', 'palm', (1, -.2, -.7))
PRESS = lambda z: A((.03, .27, .19 + z), (-.9, .35, .0), (.35, .9, 0), 'thumb', 'belly', 'palm', (1, -.1, .1))
move('RookKnot', 2.4, [(0, dict(l=REST, r=REST, nod=0)), (.50, dict(l=FISTL, r=PRESS(.06), nod=.06, gy=-.3)), (.75, dict(r=PRESS(0), nod=.14)), (1.3, dict(l=FISTL, r=PRESS(0), gy=0, nod=0)), (1.5, dict(nod=.14, Smile=.3)), (2.1, dict(l=REST, r=REST, nod=0)), (2.4, {})], kind='rookery', doc='City of the rookery: a thumb pressed down on the other fist: a deal made')

TWO = A((.02, .045, .02), (-.6, -.2, .8), (0, -1, -.3), 'two', 'brow', 'palm', (1, .1, -.6), .15)
move('RookThanks', 2.6, [(0, dict(r=REST, nod=0, gy=0)), (.45, dict(r=TWO, nod=.05)), (.75, dict(r=TWO, gy=.8)), (1.15, dict(r=A((.18, .22, .42), (.2, .3, 1), (-1, .3, 0), 'two', pole=(.9, -.3, -.3), lift=.35), nod=-.34, gy=.3, Smile=.6)), (1.7, dict(r=A((.19, .22, .44), (.2, .3, 1), (-1, .3, 0), 'two', pole=(.9, -.3, -.3), lift=.35), nod=-.30)), (2.35, dict(r=REST, nod=0, gy=0)), (2.6, {})], kind='rookery', doc='City of the rookery: two fingers to the brow, then up at the birds')


def gait(t, period, stride, lift=.07, stance=.62, bob=.022, sway=.022, arms=0., heel_=.55, turn_=.10, lean=.03, run=0.):
    out = {}
    ph = t / period
    for q, o in (('l', 0), ('r', .5)):
        u = (ph + o) % 1
        if u < stance:
            y = stride * (.5 - u / stance)
            z, p = 0, heel_ * part(u / stance, .60, 1.0) - .28 * (1 - part(u / stance, 0, .14))
        else:
            w = (u - stance) / (1 - stance)
            y = stride * (-.5 + w * w * (3 - 2 * w))
            z = lift * sin(pi * w) + run * sin(pi * min(1, w * 1.3)) * (w < .77)
            p = heel_ * (1 - w) ** 1.5 * (1 + 1.3 * (run > 0)) - .28 * part(w, .5, 1.)
        out[q + 'y'] = y + .10 * sin(max(p, 0)) * .4
        out[q + 'z'] = z + (.125 * sin(p) if p > 0 else -.02 * sin(p))
        out[q + 'p'] = p
    c = cos(4 * pi * (ph - .07))
    out['z'] = -.030 - bob * c if not run else -.055 + bob * cos(4 * pi * (ph - .36))
    out['x'] = sway * sin(2 * pi * (ph + .03))
    out['yaw'] = -turn_ * cos(2 * pi * ph)
    out['twist'] = turn_ * 1.7 * cos(2 * pi * ph)
    out['roll'] = .035 * sin(2 * pi * (ph + .05))
    out['bend'] = lean
    return out


def swing(t, period, size=.30, bent=.12, up=0.):
    out = {}
    for q, o in (('l', .5), ('r', 0)):
        a = size * cos(2 * pi * (t / period + o - .03))
        f = .35 + bent
        out[q] = A((.07, .50 * sin(a) + .06 + up * .22, -.50 * cos(a) + bent * .25 + up * .24), (-.05, sin(a) + f * .8 + up * 1.2, -1 + up * 1.2), (-1, .15, 0), 'rest' if up < .5 else 'curl', pole=(.45, -1, -.3))
    return out


def with_(base, **more):
    def each(t, v):
        out = base(t, v)
        for k, w in more.items():
            out[k] = out.get(k, v[k]) + (w(t) if callable(w) else w)
        return out
    return each


move('Walk', 1.12, [(0, dict(Smile=.15))], loop=True, kind='go', each=lambda t, v: gait(t, 1.12, .62), hands=lambda t, v: swing(t, 1.12), doc='A plain walk, 0.9 m a second')
WALK_SPEED = .62 / (.62 * 1.12)


def shoulder_load(t, v):
    b_ = .010 * cos(4 * pi * t / 1.2)
    return {'r': A((.055, .15, .055 + b_), (-.15, -.15, 1), (-.75, .1, .4), 'cup', pole=(1, .5, -.9), lift=.16, of='shoulder'), **{'l': swing(t, 1.2, .26)['l']}}


move('CarryOnShoulder', 1.2, [(0, dict(Effort=.25, tilt=.14, side=.05))], loop=True, kind='work', each=lambda t, v: {**gait(t, 1.2, .56, sway=.03), 'side': .06, 'tilt': .15, 'look': 0}, hands=shoulder_load, props=dict(held=[('shoulder', 'log')]), doc='A log on the right shoulder, the head leaned away from it')

BASKET = lambda t: {q: G((.17, .33, 1.02 + .010 * cos(4 * pi * t / 1.2)), (0, 1, .25), (-1, 0, .25), .014, pole=(.9, -.7, -.5)) for q in SIDES}
move('CarryInHands', 1.2, [(0, dict(Smile=.1))], loop=True, kind='work', each=lambda t, v: {**gait(t, 1.2, .52, turn_=.05, sway=.02), 'bend': -.08}, hands=lambda t, v: BASKET(t), props=dict(held=[('two', 'basket')]), doc='A full basket before the body, leaning back from it')


def net(t, v):
    p = 2 * pi * t / 1.5
    pull = max(0, sin(p))
    return {'l': A((-.02, .29, .10), (-.7, .7, .1), (-.2, -.2, 1), 'claw', 'belly', 'palm', (1, -.2, -.5)),
            'r': A((.03 + .15 * pull, .27 - .05 * pull, .09 + .15 * pull - .04 * max(0, -sin(p))), (-.8, .6, -.1 + .2 * sin(p)), (-.3, -.2, -.9), 'curl', 'belly', 'palm', (1, -.2, -.3))}


move('MendNet', 4.5, [(0, dict(nod=.26, gy=-.5, tilt=.04, Listening=.0, Squint=.25)), (1.5, dict(nod=.30, tilt=-.03)), (2.7, dict(nod=.26, gy=-.4)), (2.9, dict(gy=0)), (3.1, dict(nod=.0, look=.18, Smile=.35, Squint=0)), (3.7, dict(nod=.02, look=.18, gy=0)), (4.1, dict(gy=-.5)), (4.5, dict(nod=.26, gy=-.5, look=0, tilt=.04, Squint=.25, Smile=0))], loop=True, kind='work', each=sitting(.36, lean=.20), hands=net, props=dict(set=['stool'], held=[('two', 'net')]), doc='Sitting, a net across the knees, the needle drawn through and pulled; now and then a look up')


def stir(t, v):
    p = 2 * pi * t / 2
    x, y = .10 * cos(p), .10 * sin(p)
    grip = np.array([.02 + x * .55, .50 + y * .55, .98])
    low = np.array([x * 1.0, .58 + y * 1.0, .52])
    ax = nrm(grip - low)
    r = np.array([-grip[0], grip[1], grip[2]])
    axr = np.array([-ax[0], ax[1], ax[2]])
    return {'r': G(r, axr, (-1, .35, 0), .014, pole=(.9, -.6, -.3)), 'l': A((.02, .13, -.02), (-.3, .75, -.55), (-.3, -.5, -.8), 'soft', 'hip', pole=(1, -.6, .2))}


move('StirPot', 4.0, [(0, dict(bend=.22, nod=.24, gy=-.4, tilt=0, Smile=.1)), (2, dict(tilt=.08, SayOo=0)), (2.5, dict(nod=.30, SayOo=.5, bend=.28)), (3.1, dict(SayOo=.5)), (3.3, dict(SayOo=0, Smile=.45)), (4.0, dict(bend=.22, nod=.24, gy=-.4, tilt=0, Smile=.1))], loop=True, kind='work', each=lambda t, v: dict(x=.018 * cos(pi * t), y=.02 * sin(pi * t), z=-.02, twist=-.05 + .05 * cos(pi * t), rx=.05, lx=.05, ly=.10), hands=stir, props=dict(set=['pot'], held=[('r', 'spoon')]), doc='A long spoon round a pot over the fire; a bend to smell it')


def weave(t, v):
    u = (t % 3) / 3
    side = 0
    a, b = part(u, .05, .30), part(u, .52, .77)
    s_ = a - b
    beat = max(0, sin(pi * (u - .34) / .12)) * (.34 < u < .46) + max(0, sin(pi * (u - .82) / .12)) * (.82 < u < .94)
    x = -.22 + .44 * s_
    return {'r': A((.20 - max(0, .30 * s_ - .02), .42 - .16 * beat, .88), (-.45, .9, .0), (0, 0, -1), 'curl', 'world', 'palm', (1, -.5, -.3)), 'l': A((.20 - max(0, .30 * (1 - s_) - .02), .42 - .16 * beat, .88), (-.45, .9, .0), (0, 0, -1), 'curl', 'world', 'palm', (1, -.5, -.3))}


move('Weave', 3.0, [(0, dict(nod=.26, gy=-.4, look=.10, SayMm=.2)), (.9, dict(look=-.12, tilt=.03)), (1.5, dict(look=-.12)), (2.4, dict(look=.10, tilt=-.03)), (3.0, dict(nod=.26, gy=-.4, look=.10, tilt=0, SayMm=.2))], loop=True, kind='work', each=lambda t, v: {**sitting(.40, .46, .12, .16)(t, v), 'bend': .16 - .06 * (max(0, sin(pi * ((t % 3) / 3 - .34) / .12)) * (.34 < (t % 3) / 3 < .46) + max(0, sin(pi * ((t % 3) / 3 - .82) / .12)) * (.82 < (t % 3) / 3 < .94))}, hands=weave, props=dict(set=['stool', 'loom']),
     doc='At a low loom: the shuttle from hand to hand, and the weft beaten down')


def strike(t):
    u = (t % 1) / 1
    if u < .50:
        return part(u, 0, .50)
    if u < .66:
        w = (u - .50) / .16
        return 1 - w * w
    return .10 * sin(pi * (u - .66) / .34) * (u < 1)


def hammer(t, v):
    h = strike(t)
    a = .15 + 1.25 * h
    at = np.array([.02 + .10 * h, .42 - .16 * h, .98 + .42 * h])
    ax = nrm(np.array([-.05, cos(a), sin(a)]))
    return {'r': G(at, ax, (-1, 0, -.1), .016, pole=(.8, -.8, -.2), lift=.18 * h), 'l': A((.02, .44, .915), (-.55, .8, -.1), (-.3, .0, -1), 'claw', 'world', 'palm', (1, -.5, -.3))}


move('Hammer', 3.0, [(0, dict(bend=.24, nod=.24, gy=-.3, Effort=.15, Squint=.2))], loop=True, kind='work', each=lambda t, v: dict(bend=.30 - .16 * strike(t), twist=-.16 * strike(t), z=-.05 + .02 * strike(t), ly=.16, ry=-.10, lx=.06, rx=.06), hands=hammer, face=lambda t: dict(Effort=.15 + .45 * bump(t % 1, .60, .10)), props=dict(set=['bench'], held=[('r', 'mallet')]), doc='A mallet on a peg: a slow lift, a fast fall, a small bounce')


def sweep(t, v):
    p = 2 * pi * t / 1.6
    s_ = sin(p) if sin(p) < 0 else sin(p)
    lift = max(0, cos(p)) * .05
    low = np.array([.42 * s_ * .8, .62, .06 + lift])
    top = np.array([-.10 + .10 * s_, .16, 1.24])
    ax = nrm(top - low)
    c1, c2 = low + ax * (np.linalg.norm(top - low) - .10), low + ax * (np.linalg.norm(top - low) - .52)
    m = lambda x, q: np.array([sign(q) * x[0], x[1], x[2]])
    return {'l': G(m(c1, 'l'), m(ax, 'l'), (-.5, .2, -.8), .014, pole=(1, -.4, 0)), 'r': G(m(c2, 'r'), m(-ax, 'r') * -1, (-.6, 1, .2), .014, pole=(1, -.5, -.4))}


move('Sweep', 3.2, [(0, dict(nod=.26, gy=-.4, bend=.20))], loop=True, kind='work', each=lambda t, v: dict(twist=.22 * sin(2 * pi * t / 1.6 - .2), yaw=.08 * sin(2 * pi * t / 1.6 - .3), x=.03 * sin(2 * pi * t / 1.6), look=-.05 * sin(2 * pi * t / 1.6), rx=.05, lx=.05, ly=.12, ry=-.06, z=-.025), hands=sweep, props=dict(held=[('l', 'broom')]), doc='A long broom swept from side to side')


def scrape(t, v):
    p = 2 * pi * t / 1.4
    u = .5 - .5 * cos(p)
    push = u ** 1.4 if (t % 1.4) < .7 else u
    away = .05 * max(0, -sin(p))
    y, z = .40 + .16 * push - away, .92 - .20 * push + away * .6
    return {'r': A((.05, y, z), (-.35, 1, -.25), (-.2, .35, -1), 'curl', 'world', 'palm', (.9, -.6, .1)), 'l': A((.03, y + .05, z + .035), (-.8, .75, -.2), (.0, .35, -1), 'flat', 'world', 'palm', (1, -.5, .1))}


move('ScrapeHull', 2.8, [(0, dict(nod=.22, gy=-.4))], loop=True, kind='work', each=lambda t, v: dict(bend=.36 + .10 * (.5 - .5 * cos(2 * pi * t / 1.4)), y=.05 * (.5 - .5 * cos(2 * pi * t / 1.4)) - .06, tip=.12, z=-.07, ly=.16, ry=-.20, rp=.25, rz=.03), hands=scrape, face=lambda t: dict(Effort=.15 + .5 * (.5 - .5 * cos(2 * pi * t / 1.4 - .4))), props=dict(set=['hull'], held=[('r', 'scraper')]), doc='The whole back behind a scraper, pushed down the hull')

KNEEH = lambda x=0., h='soft': A((.0 + x, -.10, .075), (-.35, 1, -.25), (0, -.1, -1), h, 'knee', 'palm', (1, -.3, -.2))
FOLD = A((-.05, .06, .095), (-.55, .75, -.45), (-.1, -.4, -1), 'rest', 'knee', 'wrist', (1, -.7, .1))
move('SitByFire', 6.0, [(0, dict(l=FOLD, r=FOLD, nod=-.06, gy=-.3, Smile=.15, bend=0, look=0)), (1.5, dict(nod=-.12, bend=.02, tilt=.05)), (2.2, dict(r=FOLD)), (2.9, dict(r=A((-.02, .42, -.20), (0, .8, .5), (-.1, 1, -.7), 'spread', pole=(.9, -.4, -.8)), bend=.10, nod=-.06, look=.10)), (4.0, dict(r=A((.0, .43, -.18), (0, .8, .5), (-.1, 1, -.7), 'spread', pole=(.9, -.4, -.8)), tilt=.02)), (4.9, dict(r=FOLD, look=-.05)), (6.0, dict(l=FOLD, r=FOLD, nod=-.06, gy=-.3, Smile=.15, bend=0, look=0, tilt=0))], loop=True, kind='rest',
     each=sitting(.32, .44, .36, .24), props=dict(set=['stool']), doc='Sitting, elbows on the knees; one hand held to the fire a while')

TALKR = lambda x, z, n=(-.35, .1, 1), h='soft': A((x, .33, z), (.05 + x, 1, .22), n, h, pole=(.9, -.5, -.7))
move('Talk', 6.0, [(0, dict(l=REST, r=REST, nod=0, side=0, x=0)), (.45, dict(r=TALKR(.02, -.20), nod=.04, twist=.05)), (.80, dict(r=TALKR(.05, -.28), nod=.10)), (1.10, dict(r=TALKR(.10, -.16), nod=0, tilt=.06)), (1.45, dict(r=TALKR(.12, -.26, (-.7, .2, .6)), l=REST, nod=.08, x=.025)), (1.9, dict(l=TALKR(.04, -.20), r=TALKR(.06, -.20), BrowUp=.5, tilt=-.04)), (2.3, dict(l=TALKR(.20, -.16, (-.1, .1, 1), 'spread'), r=TALKR(.20, -.16, (-.1, .1, 1), 'spread'), nod=-.04, bend=-.02)), (2.75, dict(l=TALKR(.14, -.24), r=TALKR(.14, -.26), nod=.09, BrowUp=0)),
                   (3.2, dict(l=REST, r=TALKR(-.02, -.18, (-.2, -.9, .4), 'cup'), x=-.02, side=.03)), (3.6, dict(r=TALKR(.10, -.10, (-.4, .9, .4), 'point'), nod=0, BrowUp=.6, tilt=.05)), (3.85, dict(r=TALKR(.10, -.17, (-.4, .9, .4), 'point'), nod=.10)), (4.15, dict(r=TALKR(.10, -.10, (-.4, .9, .4), 'point'), nod=.0)), (4.6, dict(r=TALKR(.08, -.28), BrowUp=0, tilt=0)), (5.3, dict(r=REST, side=0, x=0, twist=0)), (6.0, dict(l=REST, r=REST, nod=0, bend=0))], loop=True, kind='rest', doc='Hands that talk: an open hand, both hands, a finger raised for the point')

FOLDL = A((-.12, .075, .10), (-1, .05, .25), (.1, -1, 0), 'rest', 'belly', 'palm', (1, -.1, -.6))
FOLDR = A((-.10, .115, .13), (-1, .05, .10), (.1, -1, 0), 'rest', 'belly', 'palm', (1, -.1, -.6))
move('Hark', 6.0, [(0, dict(l=FOLDL, r=FOLDR, tilt=.08, nod=.02, x=.03, side=0, Listening=.3, roll=.03)), (1.2, dict(nod=.02)), (1.4, dict(nod=.15)), (1.65, dict(nod=.02, Smile=.3)), (2.6, dict(tilt=-.03, x=0)), (3.2, dict(x=-.03, roll=-.03, tilt=-.09, BrowUp=0)), (3.7, dict(BrowUp=.7, nod=-.03)), (4.2, dict(BrowUp=.1)), (4.5, dict(nod=.16)), (4.72, dict(nod=.04)), (4.95, dict(nod=.15)), (5.25, dict(nod=.0, Smile=.6)), (6.0, dict(l=FOLDL, r=FOLDR, tilt=.08, nod=.02, x=.03, side=0, roll=.03, Listening=.3, Smile=.1))], loop=True, kind='rest', doc='Listening: arms folded, weight from foot to foot, a nod where a nod belongs')


def doze(t, v):
    u = (t % 8) / 8
    sink = part(u, .05, .66)
    jerk = part(u, .66, .70)
    s_ = sink * (1 - jerk)
    return dict(nod=.16 + .42 * s_ - .10 * bump(u, .73, .03), bend=.10 + .16 * s_, tilt=.10 * s_, z=.34 + .10 - HIP, lx=.10, rx=.09, ly=.46, ry=.54, kl=.3, kr=.3, breath=.5 - .5 * cos(2 * pi * t / 4))


def dozing(t):
    u = (t % 8) / 8
    wake = part(u, .66, .69) * (1 - part(u, .80, .95))
    return dict(Blink=float(np.clip(1 - .62 * wake, 0, 1)) * (1 - .0), Tired=.5 * (1 - wake), BrowUp=.7 * wake, SayAh=.12 * part(u, .3, .6) * (1 - wake))


LAP = A((-.03, -.10, .085), (-.55, 1, -.1), (0, -.1, -1), 'rest', 'knee', 'palm', (.5, -1, -.4))
move('Doze', 8.0, [(0, dict(l=LAP, r=dict(LAP, at=(-.03, -.07, .085))))], loop=True, kind='rest', each=doze, face=dozing, props=dict(set=['stool']), doc='The head sinks, and sinks, and jerks up, and sinks')


def feed(t, v):
    u = (t % 4) / 4
    w = part(u, .20, .42) * (1 - part(u, .60, .80))
    dip = bump(u, .02, .06) + bump(u, 1.02, .06)
    at = np.array([-.10, .30, .70]) * (1 - w) + np.array([.0, .56, .815]) * w
    return {'r': A((at[0], at[1], at[2] - .03 * dip + .05 * sin(pi * w)), (-.35 + .3 * w, 1, .05 - .15 * (1 - w)), (-.8, 0, .6), 'curl', 'world', 'palm', (.6, -.7, -1)), 'l': A((-.02, .28, .615), (-.7, .7, 0), (0, 0, 1), 'cup', 'world', 'palm', (1, -.4, -.5))}


move('FeedChild', 4.0, [(0, dict(nod=.24, gy=-.4, SayAh=0, Smile=.3)), (.9, dict(nod=.24, SayAh=0)), (1.5, dict(nod=.14, gy=-.1, SayAh=.65, BrowUp=.7)), (2.3, dict(SayAh=.5)), (2.7, dict(SayAh=0, SayMm=.6, Smile=.7, BrowUp=.2)), (3.4, dict(SayMm=0, nod=.24, gy=-.4)), (4.0, dict(nod=.24, gy=-.4, BrowUp=0, Smile=.3))], loop=True, kind='rest', each=sitting(.32, .44, .14, .22), hands=feed, props=dict(set=['stool'], held=[('l', 'bowl'), ('r', 'smallspoon')]), doc='A spoon from the bowl to the child, the mouth opening with the child\'s')

CHILDLAP = A((-.02, -.05, .075), (-.3, 1, -.2), (0, 0, -1), 'rest', 'knee', 'palm', (.5, -1, -.4))
move('Fed', 4.0, [(0, dict(both=CHILDLAP, nod=.0, SayMm=.5, Smile=.4, gy=-.1, x=0, tilt=0)), (.5, dict(tilt=.08)), (1.0, dict(SayMm=0, SayAh=.2, nod=-.05, tilt=0)), (1.6, dict(SayAh=1., nod=-.08, bend=.08)), (2.35, dict(SayAh=.9)), (2.55, dict(SayAh=0, SayMm=.9, nod=.06, bend=0)), (2.8, dict(SayMm=.3)), (3.05, dict(SayMm=.9, nod=0)), (3.3, dict(SayMm=.3, tilt=-.08, Smile=.8)), (3.55, dict(SayMm=.8)), (4.0, dict(both=CHILDLAP, nod=0, SayMm=.5, Smile=.4, tilt=0))], loop=True, kind='child', child=True, each=sitting(.30, .40, .08, .04), props=dict(set=['stool']), doc='A mouth wide open for the spoon, and chewing')

RUN = lambda t, p, **k: gait(t, p, .74, lift=.16, stance=.36, bob=.040, sway=.012, heel_=1.0, turn_=.16, lean=.20, run=.16, **k)
move('Chase', .60, [(0, dict(Laugh=.8, nod=-.08))], loop=True, kind='child', child=True, each=lambda t, v: RUN(t, .60), hands=lambda t, v: {'r': A((.0, .47, .06 + .03 * sin(2 * pi * t / .6)), (0, 1, .1), (-.3, .2, -1), 'spread', pole=(.8, -.5, -.4), lift=.1), 'l': swing(t, .60, .8, .3, .55)['l']}, doc='Tag: running, one hand out to touch')
move('Flee', .60, [(0, dict(Laugh=1., SayAh=.2))], loop=True, kind='child', child=True, each=lambda t, v: with_(lambda t, v: RUN(t, .60), look=.62, nod=-.08, twist=.12)(t, v), hands=lambda t, v: swing(t, .60, .85, .3, .55), doc='Tag: running, the head turned back over the shoulder')

COCK, FLING, AFTER = A((.32, -.22, -.24), (.6, -.6, -.4), (-.3, .5, 1), 'curl', pole=(.6, -1, -.1)), A((.14, .42, -.26), (-.2, 1, 0), (-.1, 0, 1), 'curl', pole=(.8, -.6, -.6)), A((-.24, .34, -.04), (-1, .5, .25), (-.2, -.7, .6), 'flat', pole=(1, -.2, -.5))
move('SkipStone', 3.4, [(0, dict(r=REST, l=REST, yaw=0, twist=0, side=0, z=0, bend=0, ly=0, Smile=.3, look=0, nod=0)), (.35, dict(nod=.2, gy=-.4)), (.85, dict(r=COCK, l=A((.24, .30, -.14), (.3, 1, 0), (0, 0, -1), 'soft', pole=(.8, -.5, -.6)), yaw=-.30, twist=-.45, side=-.22, z=-.10, look=.55, nod=0, gy=0, Squint=.6, ly=.10, y=-.05, rz=0, SayMm=.6)), (1.10, dict(r=COCK, twist=-.50)), (1.30, dict(r=FLING, twist=.20, yaw=.05, ly=.24, y=.10, side=-.20, z=-.13, look=0, bend=.18)), (1.48, dict(r=AFTER, twist=.42, yaw=.16, look=-.40, l=A((.22, -.10, -.36), (.4, -.3, -.8), (-1, 0, 0), 'soft', pole=(.6, -1, -.2)), rp=.6, rz=.06)),
                        (1.95, dict(r=AFTER, twist=.30, Squint=0, SayMm=0, Surprise=.5, z=-.08, nod=-.05)), (2.4, dict(Surprise=.2, Laugh=.8, nod=.04, ly=.20, rp=.4, rz=.04, y=.08)), (3.2, dict(r=REST, l=REST, yaw=0, twist=0, side=0, z=0, bend=0, ly=0, y=0, look=0, nod=0, rp=0, rz=0, Surprise=0, Laugh=.4)), (3.4, {})], kind='child', child=True, props=dict(held=[('r', 'stone')]), doc='A flat stone slung low over the water, and a stoop to count the skips')


def hopping(t, v):
    u = (t % .56) / .56
    one = int(t / .56) % 4 != 3
    air = max(0, sin(pi * np.clip((u - .28) / .55, 0, 1)))
    dip = bump(u, .12, .10) + bump(u, 1.02, .12)
    h = .17 * air
    out = dict(z=h - .085 * dip - .02, bend=.10 + .10 * dip, lz=h + .03 * air, lp=.6 * air, x=(.06 if one else 0), side=(-.06 if one else 0))
    if one:
        out.update(rz=h + .30, ry=-.22, rp=1.2, rx=-.02, lx=-.05)
    else:
        out.update(rz=h + .03 * air, rp=.6 * air, rx=.12, lx=.12)
    return out


def flapping(t, v):
    u = (t % .56) / .56
    a = sin(2 * pi * (u - .30))
    return {q: A((.34, .06, -.16 + .16 * a), (1, .1, .15 + .4 * a), (0, .2, -1), 'spread', pole=(.3, -.8, -.6), lift=.1) for q in SIDES}


move('Hop', 2.24, [(0, dict(nod=.18, gy=-.4, Laugh=.5))], loop=True, kind='child', child=True, each=hopping, hands=flapping, props=dict(set=['squares']), doc='A hopping game: three on one foot, then both')

move('OnShoulders', 4.48, [(0, dict(l=A((.13, .16, -.36), (-.5, .7, -.3), (-.3, 0, -1), 'soft', pole=(.8, -.6, -.4)), r=A((.13, .16, -.36), (-.5, .7, -.3), (-.3, 0, -1), 'soft', pole=(.8, -.6, -.4)), Laugh=.7, nod=.05)), (1.2, dict(l=A((.13, .16, -.36), (-.5, .7, -.3), (-.3, 0, -1), 'soft', pole=(.8, -.6, -.4)))), (1.6, dict(r=POINT(.12), look=-.3, Surprise=.3)), (2.7, dict(r=POINT(.10), look=-.3)), (3.4, dict(r=A((.13, .16, -.36), (-.5, .7, -.3), (-.3, 0, -1), 'soft', pole=(.8, -.6, -.4)), look=0, Surprise=0)), (4.48, dict(l=A((.13, .16, -.36), (-.5, .7, -.3), (-.3, 0, -1), 'soft', pole=(.8, -.6, -.4)), Laugh=.7, nod=.05))], loop=True, kind='child', child=True,
     each=lambda t, v: dict(x=.02 * sin(2 * pi * t / 1.12 + .2), side=-.04 * sin(2 * pi * t / 1.12), lx=.16, rx=.16, ly=.20, ry=.20, kl=1.1, kr=1.1, lz=.44 - .02 * cos(2 * pi * t / .56), rz=.44 + .02 * cos(2 * pi * t / .56), lp=.5, rp=.5, bend=.10 + .02 * cos(2 * pi * t / .56), z=0), doc='Riding on a father\'s shoulders, holding on to his head, one arm out at what it sees')
move('BearChild', 1.12, [(0, dict(Smile=.7, nod=.10))], loop=True, kind='child', each=lambda t, v: gait(t, 1.12, .52, sway=.02, lean=.04), hands=lambda t, v: {q: G((.15, .25, 1.20 + .012 * cos(4 * pi * t / 1.12)), (-.2, .3, 1), (-.6, -1, 0), .030, pole=(1, -.3, -.7)) for q in SIDES}, doc='A child on the shoulders: walking, a hand round each ankle; the child looks about and points')


def haul_hands(t, v):
    p = (t % 2) / 2
    u = (1 - part(p, .10, .55)) if p < .55 else part(p, .62, .95)
    out = {}
    for q, o in (('l', .20), ('r', 0)):
        out[q] = G((.03, .20 + o * .9 + .36 * u, 1.04 + .10 * u), (.0, .92, .38), (-.5, 0, -1), .016, pole=(1, -.5, -.2))
    return out


move('Haul', 4.0, [(0, dict(nod=.0))], loop=True, kind='sailor', each=lambda t, v: (lambda u: dict(y=.08 * u - .17 * (1 - u), bend=.30 * u - .24 * (1 - u), z=-.10 - .04 * (1 - u), ly=.26, ry=-.24, lx=.06, rx=.08, rt=.5, tip=.04, nod=.06 * u - .04, twist=.10))((1 - part((t % 2) / 2, .10, .55)) if (t % 2) / 2 < .55 else part((t % 2) / 2, .62, .95)), hands=haul_hands, face=lambda t: dict(Effort=.15 + .85 * bump((t % 2) / 2, .36, .20), SayAh=.35 * bump((t % 2) / 2, .74, .08)), props=dict(held=[('two', 'rope')]), doc='Hauling: the weight thrown back, the face shut tight on the pull, a breath on the reach')

BR = A((.26, .22, -.20), (.5, .8, .1), (0, .1, -1), 'spread', pole=(.7, -.7, -.3), lift=.15)
move('Brace', 3.0, [(0, dict(both=BR, bend=.28, nod=-.16, Afraid=.9, gy=.4)), (1.0, dict(both=dict(BR, at=(.28, .20, -.14)), nod=-.20)), (2.0, dict(both=dict(BR, at=(.25, .24, -.24)), nod=-.14)), (3.0, dict(both=BR, bend=.28, nod=-.16, Afraid=.9, gy=.4))], loop=True, kind='sailor', each=lambda t, v: dict(z=-.16 + .02 * sin(2 * pi * t / 3), lx=.12, rx=.12, ly=.10, ry=-.12, x=.03 * sin(2 * pi * t / 3), side=.05 * sin(2 * pi * t / 3), tip=.08), doc='A great wave coming: knees bent, arms wide, the eyes up at it')

PALMK = A((.0, -.06, .09), (-.15, .75, -.75), (0, -.4, -1), 'soft', 'knee', 'palm', (1, -.4, .0))
move('Winded', 2.4, [(0, dict(both=PALMK, Tired=.7, nod=-.30))], loop=True, kind='sailor', each=lambda t, v: (lambda b_: dict(bend=.62 - .10 * b_, tip=.42, z=-.13 + .02 * b_, y=-.10, lx=.08, rx=.08, breath=2.5 * b_, nod=-.34 - .08 * b_))(.5 - .5 * cos(2 * pi * t / 1.2)), face=lambda t: dict(Tired=.6, SayAh=.25 + .5 * (.5 + .5 * cos(2 * pi * t / 1.2 + 2.2)), BrowUp=.3), doc='Out of breath: hands on the knees, the back heaving, the mouth open')

move('FishOn', 3.0, [(0, dict(Surprise=.5, Smile=.5, nod=.02))], loop=True, kind='sailor', each=lambda t, v: dict(bend=-.10 + .06 * sin(2 * pi * t / 1.5) + .02 * sin(2 * pi * t * 4), z=-.09, ly=.20, ry=-.18, lx=.06, rx=.08, y=-.05 + .03 * sin(2 * pi * t / 1.5), twist=.06 * sin(2 * pi * t / 3), look=.10 * sin(2 * pi * t / 3)), hands=lambda t, v: {q: G((.02, .34 + o + .05 * sin(2 * pi * t / 1.5) + .010 * sin(2 * pi * t * 6), 1.08 + .05 * sin(2 * pi * t / 1.5) + .012 * sin(2 * pi * t * 6)), (0, 1, -.15), (-.5, 0, -1), .012, pole=(1, -.5, -.2)) for q, o in (('l', .20), ('r', 0))},
     face=lambda t: dict(Surprise=.5 - .3 * bump(t, 1.5, .5), Laugh=.8 * bump(t, 1.5, .6), Effort=.4 * bump(t, .4, .3) + .4 * bump(t, 2.7, .3)), props=dict(held=[('two', 'line2')]), doc='A fish on the line: the line jumps in the hands, a laugh and a strain by turns')
