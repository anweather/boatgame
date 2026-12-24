# The pictures of the kinds measured and laid on one sheet (README.md beside it): `python3 sheet.py measure <folder of pictures>` prints for each the sky's and the sea's brightness and colour and how flat they are; `sheet <shares.json> <folder> <out.jpg> <on|off|both>` lays them out in order of the time spent, each with its share.
import glob
import json
import os
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFont

FONT = '/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf'


def line_of(name):
    return 0.80 if 'moonlit' in name else 0.67


def measure(path):
    a = np.asarray(Image.open(path).convert('RGB'), float)
    row = int(len(a) * line_of(os.path.basename(path)))
    tone = a @ [0.2126, 0.7152, 0.0722]
    sky, sea = a[: row - 8], a[row + 14:]
    s, w = tone[: row - 8], tone[row + 14:]
    soft = [np.asarray(Image.fromarray(s.astype('uint8')).resize((32, 16), Image.BOX), float)]
    return {
        'sky': round(s.mean()), 'sky colour': '#%02x%02x%02x' % tuple(int(c) for c in sky.reshape(-1, 3).mean(0)), 'sky dark, middle, bright': [round(float(np.quantile(s, q))) for q in (0.03, 0.5, 0.97)],
        'form in the sky': round(float(soft[0].std()), 1), 'sea': round(w.mean()), 'sea colour': '#%02x%02x%02x' % tuple(int(c) for c in sea.reshape(-1, 3).mean(0)), 'form in the sea': round(float(w.std()), 1),
        'just over the line': '#%02x%02x%02x' % tuple(int(c) for c in a[row - 14: row - 6].reshape(-1, 3).mean(0)), 'just under': '#%02x%02x%02x' % tuple(int(c) for c in a[row + 6: row + 20].reshape(-1, 3).mean(0)),
    }


def sheet(shares, folder, out, how):
    kinds = json.load(open(shares))['kinds']
    across, wide, high, words, gap, top = 3, 600, 338, 52, 10, 46
    down = -(-len(kinds) // across)
    page = Image.new('RGB', (across * (wide + gap) + gap, top + down * (high + words + gap)), (24, 26, 30))
    draw, big, small = ImageDraw.Draw(page), ImageFont.truetype(FONT, 19), ImageFont.truetype(FONT, 14)
    said = {'on': 'every new look on', 'off': 'the new looks off, as the game ships', 'both': 'left the new looks on, right off, the same view'}[how]
    draw.text((gap, 12), 'The skies of an evening of three hours, by the time spent under each: ' + said, font=big, fill=(235, 235, 235))
    for i, k in enumerate(kinds):
        x, y = gap + (i % across) * (wide + gap), top + (i // across) * (high + words + gap)
        name = k['kind'].replace(' ', '_').replace(',', '')
        if how == 'both':
            for side, off in (('on', 0), ('off', wide // 2)):
                whole = Image.open(os.path.join(folder, f'{name}-{side}.png')).convert('RGB').resize((wide, high), Image.LANCZOS)
                page.paste(whole.crop((wide // 4, 0, wide // 4 + wide // 2 - 1, high)), (x + off, y))
        else:
            page.paste(Image.open(os.path.join(folder, f'{name}-{how}.png')).convert('RGB').resize((wide, high), Image.LANCZOS), (x, y))
        draw.text((x, y + high + 5), f"{i + 1}. {k['kind']}: {k['share']}%", font=big, fill=(245, 245, 245))
        draw.text((x, y + high + 30), f"{k['minutes an evening']:.0f} minutes an evening, in {k['times an evening']:.0f} spells", font=small, fill=(180, 184, 190))
    for quality in range(88, 40, -4):
        page.save(out, quality=quality, optimize=True)
        if os.path.getsize(out) < 1_450_000:
            break
    print(out, page.size, os.path.getsize(out), 'quality', quality)


if __name__ == '__main__':
    if sys.argv[1] == 'measure':
        for p in sorted(glob.glob(os.path.join(sys.argv[2], '*.png'))):
            print(os.path.basename(p)[:-4], json.dumps(measure(p)))
    else:
        sheet(*sys.argv[2:6])
