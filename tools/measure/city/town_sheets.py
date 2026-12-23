# A town's proof drawn for the user's eye (.claude/skills/make-a-place/town.md, "The proof"): the key map in flat colours, the flow at dawn, noon and dusk with every way as wide as it is walked, and the walks from every home, from the folder a town tool writes (core/Islands: stilt-town), with an earlier town's walks beside them if its folder is given. Usage: python3 tools/measure/city/town_sheets.py <folder> "<title>" [<earlier folder>].
import json, math, os, sys
from PIL import Image, ImageDraw, ImageFilter, ImageFont

folder, title = sys.argv[1], sys.argv[2]
earlier = sys.argv[3] if len(sys.argv) > 3 else None
town = json.load(open(os.path.join(folder, 'town.json')))
x0, z0, x1, z1 = town['bounds']
INK, SOFT, PAPER = (38, 34, 30), (112, 104, 94), (250, 247, 240)
WAY = {'Quay': (120, 66, 38), 'Walk': (120, 66, 38), 'Ring': (171, 104, 62), 'Lane': (201, 152, 106), 'Low': (216, 184, 140), 'Jetty': (201, 152, 106)}
RANK = [('Main street and quay', 'Walk'), ('Rings', 'Ring'), ('Lanes and jetties', 'Lane'), ('Low and one-plank ways', 'Low')]
QUARTER = {'the landing': (226, 178, 120), 'the market': (232, 140, 104), "the sisters' lane": (214, 176, 196), 'the ring houses': (228, 212, 148), 'the rafts': (176, 172, 150), "the temple's pool": (186, 200, 224), 'the shell walk': (190, 214, 178), 'the works': (184, 160, 140)}
MARK = {'Water': ((36, 108, 190), 'Fresh water'), 'Wash': ((104, 160, 214), 'Washing place'), 'Green': ((58, 142, 62), "Children's green"), 'Garden': ((132, 160, 52), 'Gardens'), 'Work': ((104, 62, 120), 'Works, stores and fishing'), 'Lookout': ((206, 40, 48), 'Lookout, bell and beacon'), 'Square': ((236, 118, 44), 'Named meeting place'), 'Seat': ((150, 110, 60), 'Seats'), 'Edge': ((206, 40, 48), 'Mark posts: the edge')}


def font(size, bold=False):
    return ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans%s.ttf' % ('-Bold' if bold else ''), size)


class Map:
    def __init__(self, scale, faded=0.0, box=None):
        self.s, self.box = scale, box or (x0, z0, x1, z1)
        bx0, bz0, bx1, bz1 = self.box
        self.w, self.h = round((bx1 - bx0) * scale), round((bz1 - bz0) * scale)
        ground = Image.open(os.path.join(folder, 'ground.png')).convert('RGB')
        k = ground.width / (x1 - x0)
        ground = ground.crop((round((bx0 - x0) * k), round((z1 - bz1) * k), round((bx1 - x0) * k), round((z1 - bz0) * k)))
        self.im = Image.blend(ground.resize((self.w, self.h), Image.BICUBIC), Image.new('RGB', (self.w, self.h), PAPER), faded)
        self.d = ImageDraw.Draw(self.im)

    def at(self, p):
        return ((p[0] - self.box[0]) * self.s, (self.box[3] - p[1]) * self.s)

    def line(self, points, wide, colour):
        q = [self.at(p) for p in points]
        w = max(1, round(wide * self.s))
        self.d.line(q, fill=colour, width=w, joint='curve')
        for x, y in q:
            self.d.ellipse((x - w / 2, y - w / 2, x + w / 2, y + w / 2), fill=colour)

    def rect(self, at, a, f, fill, outline=None, wide=1):
        q = [self.at((at[0] + i * a[0] + j * f[0], at[1] + i * a[1] + j * f[1])) for i, j in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
        self.d.polygon(q, fill=fill)
        if outline:
            self.d.line(q + [q[0]], fill=outline, width=wide)

    def dot(self, p, r, fill, outline=None, wide=2):
        x, y = self.at(p)
        self.d.ellipse((x - r, y - r, x + r, y + r), fill=fill, outline=outline, width=wide)


def grown(v, by):
    l = math.hypot(*v)
    return (v[0] * (l + by) / l, v[1] * (l + by) / l)


def label(d, xy, words, f, colour=INK, anchor='mm', halo=PAPER, taken=None):
    if taken is not None:
        box = d.textbbox(xy, words, font=f, anchor=anchor)
        for dy in (0, 1, -1, 2, -2, 3, -3, 4, -4, 5, -5, 6, -6):
            step = dy * (box[3] - box[1]) * 0.75
            now = (box[0] - 3, box[1] + step - 2, box[2] + 3, box[3] + step + 2)
            if all(now[2] < t[0] or now[0] > t[2] or now[3] < t[1] or now[1] > t[3] for t in taken):
                break
        xy = (xy[0], xy[1] + step)
        taken.append(now)
    d.text(xy, words, font=f, fill=colour, anchor=anchor, stroke_width=max(2, f.size // 7), stroke_fill=halo)


def key_map():
    k = 14
    m = Map(k)
    tint = Image.new('RGB', m.im.size, (0, 0, 0))
    mask = Image.new('L', m.im.size, 0)
    keep, keep_d = m.im, m.d
    m.im, m.d = tint, ImageDraw.Draw(tint)
    md = ImageDraw.Draw(mask)
    for b in town['buildings']:
        a, f = grown(b['across'], 4.5), grown(b['front'], 4.5)
        m.rect(b['at'], a, f, QUARTER.get(b['quarter'], (200, 200, 200)))
        md.polygon([m.at((b['at'][0] + i * a[0] + j * f[0], b['at'][1] + i * a[1] + j * f[1])) for i, j in ((-1, -1), (1, -1), (1, 1), (-1, 1))], fill=205)
    m.im, m.d = keep, keep_d
    m.im.paste(tint, (0, 0), mask.filter(ImageFilter.GaussianBlur(5)))
    m.d = ImageDraw.Draw(m.im)
    lamp = Image.new('L', m.im.size, 0)
    ld = ImageDraw.Draw(lamp)
    for p in town['lamps']:
        x, y = m.at(p)
        ld.ellipse((x - 5 * k, y - 5 * k, x + 5 * k, y + 5 * k), fill=70)
    m.im.paste(Image.new('RGB', m.im.size, (255, 222, 110)), (0, 0), lamp.filter(ImageFilter.GaussianBlur(20)))
    m.d = ImageDraw.Draw(m.im)
    for p in town['places']:
        if p['kind'] in ('Green', 'Garden', 'Square', 'Wash') and p['half'][0] > 0:
            t = math.radians(p['turn'])
            a, f = (math.cos(t) * p['half'][0], -math.sin(t) * p['half'][0]), (math.sin(t) * p['half'][1], math.cos(t) * p['half'][1])
            c = MARK[p['kind']][0]
            m.rect(p['at'], a, f, tuple((3 * v + 2 * 255) // 5 for v in c), c, 6)
    order = {'Low': 0, 'Lane': 1, 'Jetty': 1, 'Ring': 2, 'Walk': 3, 'Quay': 3}
    for w in sorted(town['ways'], key=lambda w: order[w['kind']]):
        m.line(w['line'], w['wide'], WAY[w['kind']])
    for b in town['buildings']:
        fill = (252, 246, 232) if b['people'] else (214, 200, 222)
        if b['kit'] in ('tide temple', 'water market'):
            fill = (248, 214, 92)
        m.rect(b['at'], b['across'], b['front'], fill, INK, 3)
        m.line([(b['at'][0] + b['front'][0] * 0.72, b['at'][1] + b['front'][1] * 0.72), (b['at'][0] + b['front'][0], b['at'][1] + b['front'][1])], 0.55, INK)
    for p in town['lamps']:
        m.dot(p, 6, (255, 205, 40), (120, 80, 0), 1)
    taken = []
    for l in town['marks']:
        x, y = m.at(l['at'])
        m.d.regular_polygon((x, y, 24), 3, fill=(206, 40, 48), outline=PAPER)
        taken.append((x - 24, y - 24, x + 24, y + 24))
    for p in town['places']:
        if p['kind'] in MARK:
            c = MARK[p['kind']][0]
            m.dot(p['at'], 9 if p['kind'] in ('Edge', 'Seat') else 17, c, (255, 255, 255), 4)
            if p['kind'] in ('Edge', 'Seat'):
                continue
            x, y = m.at(p['at'])
            label(m.d, (x + 26, y), p['name'].replace('the ', '', 1), font(27, True), c, 'lm', taken=taken)
    named = {p['name'] for p in town['places'] if p['kind'] in MARK}
    for l in town['marks']:
        if l['name'] in named:
            continue
        x, y = m.at(l['at'])
        label(m.d, (x, y + 40), l['name'].replace('the ', '', 1), font(27, True), (150, 20, 30), taken=taken)
    for w in town['ways']:
        pts = w['line']
        a, b = pts[(len(pts) - 1) // 2], pts[(len(pts) - 1) // 2 + 1]
        x, y = m.at(((a[0] + b[0]) / 2, (a[1] + b[1]) / 2))
        label(m.d, (x, y), w['name'][0].upper() + w['name'][1:] if not w['name'].startswith('the ') else w['name'][4].upper() + w['name'][5:], font(25), INK, taken=taken)
    out = m.im.resize((m.w // 2, m.h // 2), Image.LANCZOS)
    side = 560
    sheet = Image.new('RGB', (out.width + side, out.height + 96), PAPER)
    sheet.paste(out, (0, 96))
    d = ImageDraw.Draw(sheet)
    d.text((28, 26), title + ': the key map', font=font(36, True), fill=INK)
    x, y = out.width + 28, 106

    def head(words):
        nonlocal y
        y += 12
        d.text((x, y), words, font=font(21, True), fill=INK)
        y += 34

    def row(draw, words, faint=False):
        nonlocal y
        draw(x + 18, y + 12)
        d.text((x + 50, y), words, font=font(18), fill=(190, 40, 30) if faint else INK)
        y += 30

    head('Ways, by their order')
    for words, kind in RANK:
        some = [w for w in town['ways'] if WAY[w['kind']] == WAY[kind]]
        if some:
            lo, hi = min(w['wide'] for w in some), max(w['wide'] for w in some)
            row(lambda a, b, c=WAY[kind], h=hi: d.line((a - 18, b, a + 18, b), fill=c, width=max(3, round(h * 2.2))), f'{words}: {lo:.1f} m' if lo == hi else f'{words}: {lo:.1f} to {hi:.1f} m')
    head('Quarters')
    for q in dict.fromkeys(b['quarter'] for b in town['buildings']):
        some = [b for b in town['buildings'] if b['quarter'] == q]
        row(lambda a, b, c=QUARTER[q]: d.rectangle((a - 16, b - 10, a + 16, b + 10), fill=c), f"{q[0].upper() + q[1:]}: {len(some)} building{'s' * (len(some) > 1)}, {sum(b['people'] for b in some)} people")
    head('What a town needs')
    for kind, (c, words) in MARK.items():
        n = sum(p['kind'] == kind for p in town['places'])
        if kind == 'Seat' and not n:
            continue
        row(lambda a, b, c=c, n=n: d.ellipse((a - 10, b - 10, a + 10, b + 10), fill=c if n else PAPER, outline=c, width=3), f'{words}: {n if n else "NONE"}', not n)
    row(lambda a, b: d.regular_polygon((a, b, 13), 3, fill=(206, 40, 48)), 'Landmark to steer by')
    row(lambda a, b: d.ellipse((a - 5, b - 5, a + 5, b + 5), fill=(255, 205, 40), outline=(120, 80, 0)), f"Lamps: {len(town['lamps'])}")
    row(lambda a, b: d.rectangle((a - 12, b - 9, a + 12, b + 9), fill=(252, 246, 232), outline=INK, width=2), 'Home or shop, its mark the door')
    row(lambda a, b: d.rectangle((a - 12, b - 9, a + 12, b + 9), fill=(214, 200, 222), outline=INK, width=2), 'Store or works')
    head('In numbers')
    n = town['numbers']
    for words in (f"{n['buildings']} buildings, {n['homes']} homes, {n['people']} people", f"{n['metres']:.0f} m of ways", f"Main street lit at night: {n['mainLit']:.0%}", f"Something tall in sight from {n['landmarkSeen']:.0%}", '  of all the ways', f"Work done at home: {n['workAtHome']:.0%}"):
        d.text((x, y), words, font=font(18), fill=INK)
        y += 27
    y += 14
    d.line((x, y + 10, x + 20 * k / 2, y + 10), fill=INK, width=4)
    d.text((x + 20 * k / 2 + 14, y - 1), '20 m. North is up, the sea below.', font=font(17), fill=SOFT)
    sheet.save(os.path.join(folder, 'key-map.png'), optimize=True)


HOURS = (('dawn', 'Dawn: to work, and the first water', (214, 120, 30)), ('noon', 'Noon: the market, and children to play', (190, 44, 60)), ('dusk', 'Dusk: home, the inn, the temple', (92, 70, 160)))


def flow():
    k, box = 7, (x0 + 18, z0 + 40, x1 - 10, z1 - 24)
    maps = []
    most = max(p[2 + i] for w in town['walks'] for p in w['points'] for i in range(3))
    for i, (hour, words, colour) in enumerate(HOURS):
        m = Map(k, 0.45, box)
        for w in town['ways']:
            m.line(w['line'], w['wide'], (226, 216, 200))
        for b in town['buildings']:
            m.rect(b['at'], b['across'], b['front'], (240, 234, 222), (150, 142, 130), 2)
        for w in town['walks']:
            pts = w['points']
            for a, b in zip(pts, pts[1:]):
                n = min(a[2 + i], b[2 + i])
                if n > 0:
                    m.line([a[:2], b[:2]], 0.35 + 6.2 * math.sqrt(n / most), colour)
        taken = []
        shown = {'dawn': ('Work', 'Water', 'Landing'), 'noon': ('Market', 'Green', 'Shop', 'Temple', 'Garden'), 'dusk': ('Inn', 'Temple', 'Green', 'Water')}[hour]
        for p in town['places']:
            if p['kind'] in shown:
                m.dot(p['at'], 9, (255, 255, 255), INK, 3)
                x, y = m.at(p['at'])
                label(m.d, (x + 14, y), p['name'].replace('the ', '', 1), font(22, True), INK, 'lm', taken=taken)
        for w in town['walks']:
            n = max(p[2 + i] for p in w['points'])
            if n >= 12:
                at = max(w['points'], key=lambda p: p[2 + i])
                x, y = m.at(at[:2])
                label(m.d, (x, y), f'{n:.0f}', font(23, True), (255, 255, 255), halo=colour, taken=taken)
        maps.append((m.im, words, colour))
    w, h = maps[0][0].size
    scale = 0.62
    w, h = round(w * scale), round(h * scale)
    sheet = Image.new('RGB', (w * 3 + 80, h + 190), PAPER)
    d = ImageDraw.Draw(sheet)
    d.text((20, 20), title + ': where everyone walks', font=font(36, True), fill=INK)
    for i, (im, words, colour) in enumerate(maps):
        d.text((20 + i * (w + 20), 84), words, font=font(23, True), fill=colour)
        sheet.paste(im.resize((w, h), Image.LANCZOS), (20 + i * (w + 20), 124))
    d.text((20, h + 142), 'Each way is drawn as wide as it is walked; the numbers are people passing its busiest spot in that part of the day, there and not back. Everyone goes by the easiest way: the shortest, wide ways liked better than narrow ones.', font=font(19), fill=SOFT)
    sheet.save(os.path.join(folder, 'flow.png'), optimize=True)


ROWS = (('water', 'Fresh water', 100), ('green', "Children's green", 150), ('market', 'The market', 200), ('workWalk', 'Work', 250), ('landing', 'The landing', 250))


def walks():
    old = json.load(open(os.path.join(earlier, 'town.json'))) if earlier else None
    sets = ([('before', old, (176, 160, 146))] if old else []) + [('now' if old else '', town, (30, 96, 150))]
    wide, left, far = 1500, 330, 260
    each = 58 * len(sets) + 40
    sheet = Image.new('RGB', (wide, 170 + each * len(ROWS) + 60), PAPER)
    d = ImageDraw.Draw(sheet)
    d.text((28, 22), title + ": every home's walk", font=font(36, True), fill=INK)
    X = lambda v: left + (wide - left - 220) * min(v, far) / far
    top, end = 130, 130 + each * len(ROWS)
    for v in range(0, far, 50):
        d.line((X(v), top, X(v), end), fill=(224, 216, 204), width=2)
        d.text((X(v), top - 26), f'{v} m', font=font(17), fill=SOFT, anchor='mm')
    d.text((wide - 118, top - 26), 'middle / worst', font=font(17, True), fill=INK, anchor='mm')
    y = top + 30
    for key, words, bound in ROWS:
        d.text((28, y + 29 * (len(sets) - 1)), words, font=font(23, True), fill=INK, anchor='lm')
        d.line((X(bound), y - 22, X(bound), y + 58 * len(sets) - 36), fill=(200, 60, 40), width=3)
        for name, t, colour in sets:
            some = sorted(h[key] for h in t['homes'] if h[key] > 0)
            if name:
                d.text((left - 14, y), name, font=font(17), fill=colour, anchor='rm')
            if any(h[key] < 0 for h in t['homes']):
                d.text((X(0) + 12, y), 'There is none', font=font(21, True), fill=(200, 60, 40), anchor='lm')
            else:
                for v in some:
                    d.ellipse((X(v) - 8, y - 8, X(v) + 8, y + 8), outline=colour, width=2)
                mid = some[len(some) // 2]
                d.ellipse((X(mid) - 11, y - 11, X(mid) + 11, y + 11), fill=colour)
                d.text((wide - 118, y), f'{mid:.0f} / {some[-1]:.0f} m', font=font(21, True), fill=colour, anchor='mm')
            y += 58
        y += 40
    d.text((28, end + 20), 'A ring is one home, the full dot the middle one, the red line the most we want. Metres along the boardwalks.\nWho works at home or goes out by canoe from the ladder is left out of the work row.', font=font(17), fill=SOFT)
    sheet.save(os.path.join(folder, 'walks.png'), optimize=True)


key_map()
flow()
walks()
print(f'town sheets: {folder}')
