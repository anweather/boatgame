# The forest island's cliffs scored against their reference photos (C186, after W03's ice-score.py): for each matched view, the rock cropped in ours and in its photo, both scaled to 1200 px wide, then the grey-scale tone chart (5%, middle, 95%, spread, and the chart distance, the mean gap between the two charts' percentiles), the hue and saturation of the shade (darkest quarter) and the light (brightest quarter), the contrast at coarse, middle and fine sizes (differences of blurs), the share of clipped pure white, and the grain (how much stronger the edges across are than the edges along: upright columns give more than one); each part turned into a 0 to 10 closeness and averaged. The photos sit in the folder views.json names as refs. python3 tools/views/near/cliff-score.py <views.json> <folder> <round> <scores.json>
import sys, json, math
from PIL import Image, ImageFilter
import numpy as np
def load(path, box, width=1200, scaled=False):
    a = Image.open(path).convert('RGB')
    if box and scaled: box = [int(v * a.width / 2560) for v in box]
    if box: a = a.crop(box)
    h = int(a.height * width / a.width)
    return a.resize((width, h), Image.LANCZOS)
def band(g, r1, r2):
    a = g.filter(ImageFilter.GaussianBlur(r1)); b = g.filter(ImageFilter.GaussianBlur(r2))
    return float((np.asarray(a, float) - np.asarray(b, float)).std())
def hue_sat(rgb, mask):
    hsv = np.asarray(Image.fromarray(rgb).convert('HSV'), float)[mask]
    h = hsv[:, 0] / 255 * 2 * math.pi; w = hsv[:, 1]
    hue = math.degrees(math.atan2((np.sin(h) * w).sum(), (np.cos(h) * w).sum())) % 360
    return hue, float(hsv[:, 1].mean() / 2.55)
def stats(a):
    rgb = np.asarray(a); g = np.asarray(a.convert('L'), float)
    p5, p50, p95 = np.percentile(g, [5, 50, 95]); lo, hi = np.percentile(g, [25, 75])
    sh = hue_sat(rgb, g <= lo); li = hue_sat(rgb, g >= hi)
    L = a.convert('L')
    return dict(p5=p5, p50=p50, p95=p95, spread=float(g.std()), q=np.percentile(g, np.arange(1, 100)).tolist(),
                shade_hue=sh[0], shade_sat=sh[1], light_hue=li[0], light_sat=li[1],
                coarse=band(L, 12, 36), middle=band(L, 3, 9), fine=band(L, 0.5, 2),
                clip=float((rgb.min(axis=2) >= 253).mean() * 100), grain=grain(g))
def grain(g):
    s = np.asarray(Image.fromarray(g.astype(np.uint8)).filter(ImageFilter.GaussianBlur(1.5)), float)
    gx = np.abs(np.diff(s, axis=1)).mean(); gy = np.abs(np.diff(s, axis=0)).mean()
    return float((gx + 0.1) / (gy + 0.1))
def hd(a, b):
    d = abs(a - b) % 360; return min(d, 360 - d)
def compare(o, r):
    tone = float(np.mean(np.abs(np.array(o['q']) - np.array(r['q']))))
    col = abs(o['shade_sat'] - r['shade_sat']) + abs(o['light_sat'] - r['light_sat'])
    hue = (hd(o['shade_hue'], r['shade_hue']) * o['shade_sat'] / 50 + hd(o['light_hue'], r['light_hue']) * o['light_sat'] / 50) / 2
    det = np.mean([abs(math.log((o[k] + .3) / (r[k] + .3))) for k in ('coarse', 'middle', 'fine')])
    clip = abs(o['clip'] - r['clip'])
    gr = abs(math.log(o['grain'] / r['grain']))
    s = dict(tone=10 * math.exp(-tone / 25), colour=10 * math.exp(-col / 25 - hue / 90), detail=10 * math.exp(-det / 0.7), clip=10 * math.exp(-clip / 3), grain=10 * math.exp(-gr / 0.35))
    s['measured'] = sum(s.values()) / 5
    return dict(chart_distance=tone, **s)
if __name__ == '__main__':
    spec = json.load(open(sys.argv[1])); views = spec['views']; REF = spec['refs'] + '/'; folder = sys.argv[2]; rnd = sys.argv[3]; out = sys.argv[4]
    res = json.load(open(out)) if __import__('os').path.exists(out) else {}
    res[rnd] = {}
    for v in views:
        r = stats(load(REF + v['ref'], v['ref_box'])); o = stats(load(folder + '/' + v['ours'] + '.png', v['box'], scaled=True))
        c = compare(o, r)
        res[rnd][v['name']] = dict(ours={k: x for k, x in o.items() if k != 'q'}, ref={k: x for k, x in r.items() if k != 'q'}, **c)
        print(f"{v['name']:16} tone {c['chart_distance']:5.1f}  ours {o['p5']:.0f}/{o['p50']:.0f}/{o['p95']:.0f} sd{o['spread']:.0f}  ref {r['p5']:.0f}/{r['p50']:.0f}/{r['p95']:.0f} sd{r['spread']:.0f}  "
              f"sat shade {o['shade_sat']:.0f}/{r['shade_sat']:.0f} light {o['light_sat']:.0f}/{r['light_sat']:.0f}  hue {o['shade_hue']:.0f}/{r['shade_hue']:.0f}  "
              f"detail c {o['coarse']:.1f}/{r['coarse']:.1f} m {o['middle']:.1f}/{r['middle']:.1f} f {o['fine']:.2f}/{r['fine']:.2f}  clip {o['clip']:.1f}/{r['clip']:.1f}%  grain {o['grain']:.2f}/{r['grain']:.2f}  -> {c['measured']:.1f}")
    json.dump(res, open(out, 'w'), indent=1)
