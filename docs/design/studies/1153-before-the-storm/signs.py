# The storm signs beside every day, from the water (from-the-water.json's pictures, 1:1 with a 1080-line screen at 60 degrees): a sheet of the middle of each, three times over, and for each sign how many pixels it changes by 6% or more (the smoke against every day, the others against the same village made ready with no sign) and the widest and tallest single patch of them, the sea's mirror left out.
import sys
import numpy as np
from PIL import Image, ImageDraw

folder, out = sys.argv[1:3]
SIGNS = {'storm': ['everyday', 'smoke', 'dark', 'sail'], 'night': ['everyday', 'smoke', 'red', 'sail']}
WORDS = {'everyday': 'every day', 'smoke': 'thick smoke, every hearth', 'dark': 'a dark cloth on a mast', 'red': 'a red lamp on a mast', 'sail': 'the storm sail'}
FAR, CUT, TIMES = [250, 500, 1000], (200, 118), 2


def shown(sign, light, far):
    return Image.open(f'{folder}/{sign}-{light}-{far}.jpg').convert('RGB')


def patch(mask):
    left, best = mask.copy(), (0, 0, 0)
    for y, x in zip(*np.nonzero(mask)):
        if not left[y, x]:
            continue
        todo, seen = [(y, x)], []
        left[y, x] = False
        while todo:
            b, a = todo.pop()
            seen.append((b, a))
            for d in range(max(0, b - 1), min(mask.shape[0], b + 2)):
                for c in range(max(0, a - 1), min(mask.shape[1], a + 2)):
                    if left[d, c]:
                        left[d, c] = False
                        todo.append((d, c))
        ys, xs = zip(*seen)
        best = max(best, (len(seen), max(xs) - min(xs) + 1, max(ys) - min(ys) + 1))
    return best


w, h = CUT[0] * TIMES, CUT[1] * TIMES
sheet = Image.new('RGB', (4 * (w + 6), 6 * (h + 6) + 20), (24, 24, 28))
pen = ImageDraw.Draw(sheet)
print('| | ' + ' | '.join(f'{f} m, {l}' for l in ('by day', 'by night') for f in FAR) + ' |')
print('|---|' + '---|' * 6)
rows = {}
for part, light in enumerate(SIGNS):
    for r, far in enumerate(FAR):
        land = 205
        for c, sign in enumerate(SIGNS[light]):
            im = shown(sign, light, far)
            at = (c * (w + 6), (part * 3 + r) * (h + 6) + 20)
            sheet.paste(im.crop((220, 108, 220 + CUT[0], 108 + CUT[1])).resize((w, h), Image.NEAREST), at)
            pen.text((at[0] + 6, at[1] + 4), f'{WORDS[sign]}, {far} m', fill=(255, 235, 150))
            if sign != 'everyday':
                plain = np.asarray(shown('everyday' if sign == 'smoke' else 'none', light, far)).astype(int)
                off = (np.abs(np.asarray(im).astype(int) - plain).max(axis=2) > 15)[:land]
                n, wide, tall = patch(off)
                rows.setdefault(WORDS[sign], {})[(light, far)] = f'{int(off.sum())} ({wide} by {tall})'
for name, cells in rows.items():
    print(f'| {name} | ' + ' | '.join(cells.get((l, f), '') for l in SIGNS for f in FAR) + ' |')
sheet.save(out, optimize=True)
