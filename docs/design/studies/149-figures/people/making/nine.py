# The pictures of the nine cities' peoples and home's: `nine.py rank <city>` one city's twelve at the sheet's scale, `sheet` all ten side by side, `far` the same as seen from 25, 8 and 3 m, `moves <city>` one in every pose with the wind.
import sys
from folk_of import *
import quick as Q
from PIL import Image, ImageDraw, ImageFont

PAPER, INK = (251, 250, 246), (25, 28, 30)
font = lambda size, bold=False: ImageFont.truetype(f'/usr/share/fonts/truetype/dejavu/DejaVuSans{"-Bold" if bold else ""}.ttf', size)
ORDER = ['salt', 'bone', 'rookery', 'hulks', 'home', 'chalk', 'cone', 'giant', 'stilt', 'cap']
SCALE, WIDE = 200, 5.05
SHOTS = os.path.join(folk.OUT, 'nine')
os.makedirs(SHOTS, exist_ok=True)
GO = {3: 'run', 1: 'talk', 7: 'walk', 10: 'walk', 5: 'walk'}

def rank(city, scene, x0=0., up=.92, back=.95):
    c = BOOK[city]
    for i in range(12):
        f = made(city, i)
        row, n = i % 2, i // 2
        who = c['people'][i][0]
        o = c['outfits'][who]
        what = 'headload' if o.get('top load') else GO.get(i, 'stand')
        if o.get('held') and what == 'talk':
            what = 'stand'
        if what == 'run' and o.get('held'):
            what = 'stand'
        items, _, _ = laid(f, what, i * 7 + 1)
        at = (x0 + n * .82 + (.41 if row else 0), back if row else 0, up if row else 0)
        turn = (.32, -.28, .18, -.40, .30, -.15, .36, -.32, -.2, .26, -.36, .15)[i]
        scene.items(placed(items, at, turn))

def step(scene, x0, x1, high=.92, y=.45):
    V = np.array([[x0, y, 0], [x1, y, 0], [x1, y, high], [x0, y, high], [x0, y + 1.6, high], [x1, y + 1.6, high]])
    scene.mesh(V, np.array([(0, 1, 2), (0, 2, 3), (3, 2, 5), (3, 5, 4)]), np.tile([.70, .70, .66], (4, 1)), flat=True)

def picture(city):
    s = Q.Scene('studio')
    step(s, -3, 8)
    rank(city, s)
    h = 3.30
    mid = 2.25
    im = s.shot((mid + 1.2, -16, 3.1), (mid, .4, h / 2 - .06), (int(WIDE * SCALE), int(h * SCALE)), ortho=h, centre=(mid, .4, 1.2), radius=4.2, ss=2, skies=48, sunmap=3072)
    im.save(os.path.join(SHOTS, f'rank_{city}.png'))

def sheet(path):
    ims = [Image.open(os.path.join(SHOTS, f'rank_{c}.png')) for c in ORDER]
    w, h = ims[0].size
    out = Image.new('RGB', (w * len(ims), h + 118), PAPER)
    d = ImageDraw.Draw(out)
    d.text((18, 10), 'Who lives in the nine cities, and at home: twelve of each, at one scale', font=font(34, True), fill=INK)
    for i, (c, im) in enumerate(zip(ORDER, ims)):
        out.paste(im, (i * w, 118))
        d.text((i * w + 18, 66), BOOK[c]['name'], font=font(30, True), fill=INK)
        if i:
            d.line([(i * w, 66), (i * w, h + 118)], fill=PAPER, width=5)
    q = 90
    out.save(path, quality=q, optimize=True)
    print(path, out.size, os.path.getsize(path))

POSES = ['stand', 'walk', 'windwalk', 'sit', 'kneel', 'squat', 'climb', 'haul', 'work', 'floor']


def pokes(items):
    from geo import vnormals
    legs, cloth = [], []
    for a, q, X, N in items:
        T = X[q.F]
        if a in ('skin', 'lower') and (a == 'skin' or 'thigh' and q.W[:, BI['pelvis']].min() < .01 and not q.mat == 'x'):
            w = sum(q.W[:, BI[b + '_' + s]] for b in ('thigh', 'calf') for s in 'lr')
            if a == 'skin' or 'skirt' in [i[0] for i in items]:
                legs.append(X[w > .9])
        if a == 'skirt' or a == 'lower' and 'skirt' not in [i[0] for i in items]:
            n = nrm(np.cross(T[:, 1] - T[:, 0], T[:, 2] - T[:, 0]))
            for u in ((1 / 3, 1 / 3, 1 / 3), (.6, .2, .2), (.2, .6, .2), (.2, .2, .6)):
                cloth.append(np.c_[np.einsum('i,fij->fj', np.array(u), T), n])
    if not cloth or not legs:
        return 0., 0
    L, C = np.concatenate(legs), np.concatenate(cloth)
    kn = [np.mean([X[(q.W[:, BI['calf_' + s]] > .25) & (q.W[:, BI['thigh_' + s]] > .25)].mean(0) for a, q, X, N in items if a == 'skin' and ((q.W[:, BI['calf_' + s]] > .25) & (q.W[:, BI['thigh_' + s]] > .25)).any()] or [np.full(3, 9.)], 0) for s in 'lr']
    L = L[np.minimum(*[np.linalg.norm(L - v, axis=1) for v in kn]) < .10]
    if not len(L):
        return 0., 0
    d = ((L[:, None] - C[None, :, :3]) ** 2).sum(-1)
    j = d.argmin(1)
    out = ((L - C[j, :3]) * C[j, 3:]).sum(1)
    near = d[np.arange(len(L)), j] < .05 ** 2
    deep = np.where(near, out, 0)
    return float(deep.max()), int((deep > .008).sum())


def moves(city, who):
    s = Q.Scene('studio')
    c = BOOK[city]
    said = []
    for r, i in enumerate(who):
        f = made(city, i)
        for n, w in enumerate(POSES):
            what = 'headload' if w == 'walk' and c['outfits'][c['people'][i][0]].get('top load') else w
            items, _, _ = laid(f, what, 3, wind=1. if w == 'windwalk' else 0.)
            if f['parts']['lower'].dye == 0 and (c['outfits'][c['people'][i][0]].get('legs') == 'wrap' or 'skirt' in f['parts']):
                deep, count = pokes(items)
                said.append(f'{c["people"][i][0]}:{w} {deep * 100:.1f}cm/{count}')
            s.items(placed(items, (n * 1.25, 0, -r * 2.55), .75 if n % 2 else -.65))
    h = 2.55 * len(who)
    s.shot((5.6, -30, 1.6), (5.6, 0, 1.2 - (len(who) - 1) * 1.275), (1900, int(1900 * h / 12.8)), ortho=h, floorz=-40, skies=24).save(os.path.join(SHOTS, f'moves_{city}.png'))
    print(city, [x for x in said if float(x.split(' ')[-1].split('cm')[0]) > .8])


if __name__ == '__main__':
    what, *rest = sys.argv[1:]
    if what == 'rank':
        for c in rest:
            picture(c)
    if what == 'moves':
        for c in rest:
            a, _, w = c.partition(':')
            moves(a, [int(x) for x in w.split(',')])
    if what == 'sheet':
        sheet(rest[0])
