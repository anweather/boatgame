# Experiment #1113: the measures and the sheet. python sheet.py <pictures folder> <out.jpg> [scores.json]; the folder holds <curve>/a/<view>.png (fire A, and the sky views) and <curve>/b/<view>.png (fire B) for each curve.
import colorsys, json, os, sys
import numpy as np
from PIL import Image, ImageDraw, ImageFont

CURVES = ['none', 'neutral', 'aces', 'ours']
ROWS = [
    ('a/low-sun', 'low sun'), ('a/sunset', 'sunset'), ('a/sun-disc', "the sun's disc, 17:51"), ('a/noon-sea', 'noon sea'), ('a/ice-wall', 'ice wall in sun'),
    ('a/bonfire-3m-night', 'bonfire 3 m night, fire A'), ('b/bonfire-3m-night', 'bonfire 3 m night, fire B'),
    ('a/torch-2m-day', 'torch by day, fire A'), ('b/torch-2m-day', 'torch by day, fire B'),
    ('a/ship-night', 'burning ship by night, fire A'), ('b/ship-night', 'burning ship by night, fire B'),
]
FIRE = ('bonfire', 'torch', 'ship')
BY_DAY = {'torch-2m-day': (0.05, 0.5, 0.45, 1.0)}


def load(folder, curve, view):
    for ext in ('.png', '.jpg'):
        p = os.path.join(folder, curve, view + ext)
        if os.path.exists(p):
            return np.asarray(Image.open(p).convert('RGB')).astype(np.float32) / 255.0
    return None


def hsv(img):
    mx = img.max(axis=2)
    mn = img.min(axis=2)
    sat = np.where(mx > 1e-4, (mx - mn) / np.maximum(mx, 1e-4), 0.0)
    return mx, sat


def measures(img, view):
    mx, sat = hsv(img)
    lum = img @ np.array([0.2126, 0.7152, 0.0722], dtype=np.float32)
    out = {'clipped': float((img.max(axis=2) >= 254 / 255).mean() * 100)}
    h = img.shape[0]
    top = slice(0, int(h * 0.4))
    out['sky_sat'] = float(sat[top].mean())
    hot = lum >= np.percentile(lum, 99)
    out['hot_sat'] = float(sat[hot].mean())
    r, g, b = [float(img[..., i][hot].mean()) for i in range(3)]
    out['hot_hue'] = float(colorsys.rgb_to_hsv(r, g, b)[0] * 360)
    out['mean'] = float(lum.mean())
    fire = (mx > 140 / 255) & (img[..., 0] > img[..., 2])
    for name, (l, t, r, b) in BY_DAY.items():
        if name in view:
            box = np.zeros_like(fire)
            box[int(t * img.shape[0]):int(b * img.shape[0]), int(l * img.shape[1]):int(r * img.shape[1])] = True
            fire &= box & ((sat > 0.35) | (mx > 0.97))
    if fire.sum() >= 20:
        fl = lum[fire]
        hottest = fire & (lum >= np.percentile(fl, 90))
        dimmest = fire & (lum <= np.percentile(fl, 25))
        out['fire_hot_sat'] = float(sat[hottest].mean())
        out['fire_hot_gr'] = float((img[..., 1][hottest] / np.maximum(img[..., 0][hottest], 1e-4)).mean())
        out['fire_dim_gr'] = float((img[..., 1][dimmest] / np.maximum(img[..., 0][dimmest], 1e-4)).mean())
    return out


def main():
    folder, out_path = sys.argv[1], sys.argv[2]
    scores = json.load(open(sys.argv[3])) if len(sys.argv) > 3 and os.path.exists(sys.argv[3]) else {}
    tile_w, tile_h, label_w, head_h, foot_h = 400, 225, 190, 40, 60
    rows = [r for r in ROWS if any(load(folder, c, r[0]) is not None for c in CURVES)]
    sheet = Image.new('RGB', (label_w + tile_w * len(CURVES), head_h + tile_h * len(rows) + foot_h), (24, 24, 24))
    d = ImageDraw.Draw(sheet)
    try:
        font = ImageFont.truetype('arial.ttf', 15)
        big = ImageFont.truetype('arialbd.ttf', 18)
    except OSError:
        font = big = ImageFont.load_default()
    table = {}
    for i, c in enumerate(CURVES):
        mean = [scores[c][r[0]] for r in rows if c in scores and r[0] in scores[c]]
        title = c + (f'   score {sum(mean) / len(mean):.1f}' if mean else '')
        d.text((label_w + i * tile_w + 8, 10), title, fill=(255, 255, 255), font=big)
    for j, (view, name) in enumerate(rows):
        y = head_h + j * tile_h
        d.text((8, y + 8), name, fill=(230, 230, 230), font=font)
        base = load(folder, 'none', view)
        base_sat = hsv(base)[1][: int(base.shape[0] * 0.4)].mean() if base is not None else None
        for i, c in enumerate(CURVES):
            img = load(folder, c, view)
            if img is None:
                continue
            m = measures(img, view)
            table.setdefault(view, {})[c] = m
            tile = Image.fromarray((img * 255).astype(np.uint8)).resize((tile_w - 4, tile_h - 4))
            x = label_w + i * tile_w
            sheet.paste(tile, (x + 2, y + 2))
            lines = [f"clipped {m['clipped']:.1f}%"]
            if any(f in view for f in FIRE):
                if 'fire_hot_sat' in m:
                    lines.append(f"fire's hottest tenth: sat {m['fire_hot_sat']:.2f} (Ghost 0.21)")
                    lines.append(f"G/R hottest {m['fire_hot_gr']:.2f}, dimmest quarter {m['fire_dim_gr']:.2f}")
            else:
                sky = f"sky sat {m['sky_sat']:.2f}"
                if base_sat:
                    sky += f" ({(m['sky_sat'] / base_sat - 1) * 100:+.0f}%)"
                lines.append(sky + f", sun hue {m['hot_hue']:.0f}")
            if c in scores and view in scores[c]:
                lines.append(f"score {scores[c][view]}")
            for k, line in enumerate(lines):
                tw = d.textlength(line, font=font)
                d.rectangle((x + 4, y + tile_h - 22 * (len(lines) - k) - 2, x + 10 + tw, y + tile_h - 22 * (len(lines) - k) + 18), fill=(0, 0, 0))
                d.text((x + 7, y + tile_h - 22 * (len(lines) - k)), line, fill=(255, 255, 140), font=font)
    if 'cost' in scores:
        d.text((8, head_h + tile_h * len(rows) + 10), 'cost: ' + scores['cost'], fill=(255, 255, 255), font=font)
    sheet.save(out_path, quality=88)
    json.dump(table, open(os.path.splitext(out_path)[0] + '-measures.json', 'w'), indent=1)
    for view, by in table.items():
        print(view.ljust(22), '  '.join(f"{c}: clip {m['clipped']:.1f} sky {m['sky_sat']:.2f} sun hue {m['hot_hue']:.0f} fire sat {m.get('fire_hot_sat', 0):.2f}" for c, m in by.items()))


main()
