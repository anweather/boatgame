# The strips: every move in seven frames, and the faces, on large sheets.
import sys
from film import *

W, N = 270, 7
PAPER, INK = (251, 250, 246), (25, 28, 30)
near, whole = dict(up=1.22, fov=23), dict(up=.93, fov=30)
ROWS = {
    'gestures-1': ('Gestures: meeting and parting', [('Greet', 'boatwright', near), ('Hail', 'trader', dict(up=1.12, fov=33)), ('Nod', 'cook', dict(up=1.45, fov=11)), ('Yes', 'healer', near), ('No', 'smith', near), ('Thanks', 'grower', near), ('Farewell', 'sled maker', near)]),
    'gestures-2': ('Gestures: showing, asking, answering', [('Beckon', 'baker', near), ('LookThere', 'fisher', near), ('ThatWay', 'cooper', near), ('PointSky', 'pilot', dict(up=1.32, fov=30)), ('Shrug', 'cook', near), ('HoldOut', 'smith', near), ('ShieldEyes', 'healer', near), ('Listen', 'rope maker', near)]),
    'gestures-3': ('Gestures: together, and in the cold', [('Clap', 'lamp keeper', dict(near, span=(.42, 1.23))), ('Cheer', 'ferry hand', dict(up=1.18, fov=36)), ('Hush', 'singer', near), ('HandOnShoulder', 'healer', dict(up=1.05, fov=26, two=('man', 'Hark', (-.04, -.66, 0)))), ('HelpUp', 'man', dict(up=.85, fov=31, two=('ferry hand', 'GetUp', (-.24, -.75, 0)))), ('WarmHands', 'baker', near), ('Shiver', 'ice cutter', near)]),
    'cities-1': ('Each city\'s own, from its guide', [('BoneTruth', 'ice cutter', dict(up=1.15, fov=27)), ('StiltSame', 'grower', near), ('StiltHeel', 'diver', dict(up=.80, fov=30)), ('CapLight', 'sailmaker', near), ('CapFaceTheWay', 'salt maker', whole), ('ChalkPlank', 'carpenter', near), ('ChalkDust', 'cooper', near)]),
    'cities-2': ('Each city\'s own, from its guide, the rest', [('SaltWeigh', 'salt maker', near), ('SaltBrush', 'trader', near), ('HulkKnots', 'rope maker', near), ('HulkTap', 'herder', dict(up=1.10, fov=27)), ('ConePlume', 'weaver', near), ('GiantHush', 'boatwright', near), ('GiantThanks', 'cook', near), ('RookChin', 'pilot', near), ('RookKnot', 'fisher', near), ('RookThanks', 'lamp keeper', dict(up=1.32, fov=29))]),
    'work': ('At work', [('MendNet', 'net mender', dict(up=.62, fov=22)), ('StirPot', 'cook', dict(up=.80, fov=28)), ('Weave', 'weaver', dict(up=.74, fov=25, turn=.95)), ('Hammer', 'carpenter', dict(up=.95, fov=27, turn=.8)), ('CarryOnShoulder', 'ferry hand', dict(up=.95, fov=29, turn=.9)), ('CarryInHands', 'baker', dict(up=.90, fov=28)), ('Sweep', 'herder', dict(up=.84, fov=30)), ('ScrapeHull', 'smith', dict(up=.95, fov=28, turn=1.75))]),
    'rest-and-children': ('At rest, and the children', [('SitByFire', 'old singer', dict(up=.66, fov=23)), ('Talk', 'boatwright', near), ('Hark', 'healer', near), ('TurnRight', 'trader', dict(up=.93, fov=30)), ('Doze', 'old man', dict(up=.68, fov=22)), ('FeedChild', 'weaver', dict(up=.60, fov=24, turn=1.45, two=('far 2', 'Fed', (0, -.86, 0)))), ('BearChild', 'smith', dict(up=1.35, fov=30, ride='far 1')), ('Chase', 'far 1', dict(up=.95, fov=31, turn=1.0)), ('Flee', 'south 1', dict(up=.95, fov=31, turn=1.0)), ('SkipStone', 'far 1', dict(up=.95, fov=30)), ('Hop', 'shore 1', dict(up=.98, fov=34))]),
    'a-sailor-s-body': ('What a sailor\'s body says by itself', [('Haul', 'smith', dict(up=.92, fov=28, turn=-.75)), ('Brace', 'pilot', dict(up=.90, fov=28)), ('Winded', 'man', dict(up=.82, fov=26, turn=.75)), ('FishOn', 'diver', dict(up=.95, fov=28, turn=-.7)), ('Shiver', 'healer', near), ('LookThere', 'baker', near), ('Cheer', 'fisher', dict(up=1.18, fov=36))]),
}


def rows(name):
    title, todo = ROWS[name]
    im = Image.new('RGB', (W * N, 62 + (W + 26) * len(todo)), PAPER)
    d = ImageDraw.Draw(im)
    d.text((12, 12), title, font=ImageFont.truetype(FONT, 28), fill=INK)
    for r, (move, who, v) in enumerate(todo):
        m = MOVES[move]
        a = Actor(who, move, seed=r + 3, aim=None)
        a.step(1e-6)
        b, k = None, a.b.k
        if 'two' in v:
            b = Actor(v['two'][0], v['two'][1], v['two'][2], pi, seed=r + 20)
        if 'ride' in v:
            b = Actor(v['ride'], 'OnShoulders', seed=r + 20)
        if b:
            b.step(1e-6)
        end = m.seconds * (N - 1) / N if m.loop else m.seconds - .32
        start = 0 if m.loop else .12
        if 'ride' in v:
            end = 3.9
        start, end = v.get('span', (start, end))
        for i, t in enumerate(np.linspace(start, end, N)):
            while a.t < t - 1e-6:
                dt = min(.05, t - a.t)
                if 'two' in v:
                    a.aim, b.aim = b.eye(), a.eye()
                a.step(dt)
                if b:
                    b.step(dt)
            if 'ride' in v:
                rides(b, a)
            sc = Q.Scene('studio')
            for x in (a, b):
                if x:
                    x.draw(sc)
                    x.around(sc)
            turn = v.get('turn', 1.35 if 'two' in v else .40)
            c = np.array([0, -.38 if 'two' in v else -.12, v['up']]) * (1 if 'two' in v or 'ride' in v else k)
            e = c + np.array([sin(turn) * 4, -cos(turn) * 4, .5]) * (1 if 'two' in v or 'ride' in v else k)
            im.paste(sc.shot(tuple(e), tuple(c), (W - 3, W), fov=v['fov'] * .92, ss=3), (i * W, 62 + r * (W + 26) + 24))
        d.text((10, 62 + r * (W + 26) + 3), m.doc, font=ImageFont.truetype(FONT, 15), fill=INK)
    keep_(im, name)


def keep_(im, name):
    path = os.path.join(FILMS, name + '.jpg')
    for q in range(92, 60, -3):
        im.save(path, quality=q, optimize=True)
        if os.path.getsize(path) < 900000:
            break
    print(name, im.size, q, os.path.getsize(path), flush=True)


FACES = [('At rest', {}, 0, 0), ('Smiling', dict(Smile=1.), 0, 0), ('Laughing', dict(Laugh=1.), -.06, .06), ('Proud', dict(Proud=1.), -.10, 0), ('Listening', dict(Listening=1.), 0, -.12), ('Moved', dict(Moved=1.), .04, .05), ('Surprised', dict(Surprise=1.), -.04, 0),
         ('Worried', dict(Worry=1.), .04, .04), ('Afraid', dict(Afraid=1.), -.06, 0), ('Sad', dict(Sad=1., LookDown=.4), .12, .05), ('Tired', dict(Tired=1., LookDown=.2), .10, .08), ('Cold', dict(Cold=1.), .08, 0), ('Straining', dict(Effort=1.), .06, 0), ('Stern', dict(Stern=1.), .02, 0),
         ('Ah', dict(SayAh=1.), 0, 0), ('Ee', dict(SayEe=1.), 0, 0), ('Oh', dict(SayOh=1.), 0, 0), ('Oo', dict(SayOo=1.), 0, 0), ('Lips shut', dict(SayMm=1.), 0, 0), ('Eyes aside', dict(LookLeft=1.), 0, 0), ('A blink', dict(Blink=1.), 0, 0),
         ('Glad and sad', dict(Smile=.7, Sad=.6), .04, .06), ('Afraid, smiling', dict(Smile=.65, Afraid=.55), 0, 0), ('Tired, laughing', dict(Laugh=.7, Tired=.5), .04, .06), ('Stern, amused', dict(Stern=.6, Smile=.45), 0, 0), ('Proud and moved', dict(Proud=.6, Moved=.7), -.06, .04), ('Surprised, glad', dict(Surprise=.6, Smile=.7), 0, 0), ('Cold, laughing', dict(Cold=.6, Laugh=.6), .05, 0)]


def faces(k):
    who = ['baker', 'smith', 'old singer', 'healer'][int(k)]
    f = someone(who)
    im = Image.new('RGB', (W * N, 62 + W * 4), PAPER)
    ImageDraw.Draw(im).text((12, 12), 'Fourteen looks, five mouths, the eyes, and seven mixed from two', font=ImageFont.truetype(FONT, 28), fill=INK)
    for i, (label, look, nod, tilt) in enumerate(FACES):
        s = Pose(f.d, f.stoop * .5)
        s.rel['head'] = rot((0, 1, 0), tilt) @ rot((1, 0, 0), nod) @ s.rel.get('head', np.eye(3))
        sc = Q.Scene('studio')
        sc.items(s.dress(f.f, look, False))
        z = f.marks['eye'][1][2] - (.02 if f.stoop else 0)
        y = -.12 * f.stoop
        g = sc.shot((.48, -2.6 + y, z + .06), (0, y, z - .035), (W - 3, W - 3), fov=8.0, centre=(0, y, z - .1), radius=.6, ss=3)
        im.paste(write(g, label, size=14), (i % N * W, 62 + i // N * W))
    keep_(im, 'faces-' + who.replace(' ', '-'))


if __name__ == '__main__':
    for a in sys.argv[1:]:
        faces(a.split(':')[1]) if a.startswith('faces') else rows(a)
