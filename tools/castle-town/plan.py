"""Draws the castle town's plan (#1824) in grey, and its island before and after, from the numbers core/Experiments/E1824 wrote. Usage: python3 tools/castle-town/plan.py <folder> [--paint]"""
import json, math, sys
import numpy as np
from PIL import Image, ImageDraw, ImageFont

folder, paint = sys.argv[1], '--paint' in sys.argv
P = json.load(open(f'{folder}/plan.json'))
before = np.fromfile(f'{folder}/before.f32', 'f4').reshape(401, 401)
after = np.fromfile(f'{folder}/after.f32', 'f4').reshape(321, 531)
font = lambda size: ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf', size)


def shaded(h, cell, tone=(1, 1, 1)):
    gy, gx = np.gradient(h, cell); l = np.clip((.62 - gx * -.55 + gy * -.4 * -1) / np.sqrt(1 + gx ** 2 + gy ** 2), .15, 1.1)
    wet = h < 0; line = np.abs((h / 10) % 1 - .5) > .5 - np.clip(np.hypot(gx, gy) * cell / 14, .02, .2)
    g = np.where(wet, .52 + np.clip(h, -20, 0) * .006, .42 + .42 * l); g = np.where(line & ~wet, g * .9, g)
    return np.clip(np.stack([g * t for t in tone], -1) * 255, 0, 255).astype('u1')[::-1]


def town(scale=3, box=(-480, -300, 570, 300)):
    w, h = int((box[2] - box[0]) * scale), int((box[3] - box[1]) * scale)
    img = Image.fromarray(shaded(after, 2)).resize((int(1062 * scale), int(642 * scale)), Image.BICUBIC); ox, oy = (box[0] + 481) * scale, (321 - box[3]) * scale
    img = img.crop((int(ox), int(oy), int(ox) + w, int(oy) + h)); d = ImageDraw.Draw(img); q = lambda p: ((p[0] - box[0]) * scale, (box[3] - p[1]) * scale)
    line = lambda pts, wide, col: (d.line([q(p) for p in pts], fill=col, width=max(1, int(wide * scale)), joint='curve'), [d.ellipse((q(p)[0] - wide * scale / 2, q(p)[1] - wide * scale / 2, q(p)[0] + wide * scale / 2, q(p)[1] + wide * scale / 2), fill=col) for p in pts if wide > 3])
    line(P['stream'], 3.6, (120, 128, 136))
    for w_ in sorted(P['ways'], key=lambda w: (w['main'], not w['alley'])): line(w_['line'], w_['half'] * 2, (214, 212, 206) if w_['main'] else (196, 194, 188) if not w_['alley'] else (182, 180, 174))
    for s in P['squares']: d.polygon([q(p) for p in s['ring']], fill=(222, 220, 214))
    for p in P['plots']:
        f, s = p['facing'], (p['facing'][1], -p['facing'][0]); c = [(p['at'][0] + s[0] * a * p['wide'] / 2 + f[0] * b * p['deep'] / 2, p['at'][1] + s[1] * a * p['wide'] / 2 + f[1] * b * p['deep'] / 2) for a, b in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
        g = {'Noble': 92, 'Church': 40, 'Guildhall': 55, 'Cottage': 128, 'Poor': 128}.get(p['use'], 104); d.polygon([q(k) for k in c], fill=(g, g, g), outline=(60, 60, 60))
        if p['passage'] is not None: u = p['passage']; line([(p['at'][0] + s[0] * u + f[0] * b * p['deep'] / 2, p['at'][1] + s[1] * u + f[1] * b * p['deep'] / 2) for b in (-1, 1)], 2.2, (182, 180, 174))
    pair = lambda a: [(a[i], a[i + 1]) for i in range(0, len(a), 2)]
    for wall, wide in ((P['townWall'], 2.6), (P['holdWall'], 3.2), (pair(P['docks']['wall']), 1.4), (pair(P['docks']['south']), 1.4)):
        line(wall, wide, (28, 28, 28))
        for p in wall if wide > 2 else []: r = (3.6 if wide < 3 else 4.6) * scale; x, y = q(p); d.ellipse((x - r, y - r, x + r, y + r), fill=(28, 28, 28))
    for g in P['gates']:
        x, y = q(g['at']); n = g['outward']; s = (-n[1], n[0]); d.line([q((g['at'][0] - n[0] * 5, g['at'][1] - n[1] * 5)), q((g['at'][0] + n[0] * 13, g['at'][1] + n[1] * 13))], fill=(236, 234, 228), width=int(4.4 * scale))
    mx, my = P['middle']; f = lambda x, y: q((mx + x, my + y))
    d.rectangle((*f(-40, 40), *f(40, -40)), fill=(70, 70, 70))
    for x in (-41, 41):
        for y in (-41, 41): c = f(x, y); r = 14 * scale; d.ellipse((c[0] - r, c[1] - r, c[0] + r, c[1] + r), fill=(52, 52, 52))
    c = f(0, 0); r = 9 * scale; d.ellipse((c[0] - r, c[1] - r, c[0] + r, c[1] + r), fill=(160, 160, 160))
    if paint:
        over = Image.new('RGBA', img.size, (0, 0, 0, 0)); o = ImageDraw.Draw(over)
        for p in P['parts']: x, y = q(p['at']); o.text((x, y), p['name'], font=font(int(9 * scale)), fill=(150, 20, 10, 255), anchor='mm', stroke_width=3, stroke_fill=(255, 255, 255, 230))
        for g in P['gates']: x, y = q((g['at'][0] + g['outward'][0] * 22, g['at'][1] + g['outward'][1] * 22)); o.text((x, y), g['name'], font=font(int(5.5 * scale)), fill=(20, 20, 20, 255), anchor='mm', stroke_width=2, stroke_fill=(255, 255, 255, 230))
        img = Image.alpha_composite(img.convert('RGBA'), over).convert('RGB')
    return img


Image.fromarray(shaded(before, 4)).resize((1203, 1203), Image.BICUBIC).save(f'{folder}/before.png')
town().save(f'{folder}/plan.png')
