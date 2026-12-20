# The glass sea's reflection measured (B74): on a picture taken level with the horizon (tools/measure/sea/glass.mjs --reflect), python tools/measure/sea/reflect.py bands <png> <vfov> | below <png> <vfov> | stars <png> <vfov> <from> <to> [threshold] | dashes <png> <vfov> | sides <png> <vfov> <from> <to> [threshold]; on a film (tools/measure/sea/calm.mjs --film), python tools/measure/sea/reflect.py flash <folder> <the horizon's height from the top, 0 to 1> [flipped]: the whole sea's brightness frame to frame
import sys
from PIL import Image, ImageChops, ImageFilter
import math


def linear(v):
    c = v / 255.0
    return c / 12.92 if c <= 0.04045 else ((c + 0.055) / 1.055) ** 2.4


LIN = [linear(v) for v in range(256)]


def row_at(deg, h, vfov):
    return int(round(h / 2 - math.tan(math.radians(deg)) / math.tan(math.radians(vfov / 2)) * h / 2))


def band_mean(im, deg, vfov):
    w, h = im.size
    a, b = sorted((row_at(deg - 0.5, h, vfov), row_at(deg + 0.5, h, vfov)))
    a, b = max(a, 0), min(max(b, a + 1), h)
    crop = im.crop((0, a, w, b))
    hist = crop.histogram()
    n = sum(hist)
    return sum(LIN[v] * c for v, c in enumerate(hist)) / max(n, 1)


def bands(path, vfov):
    im = Image.open(path).convert('L')
    out = []
    for deg in (2, 5, 10, 20, 40):
        if deg + 0.5 >= vfov / 2:
            continue
        sky, sea = band_mean(im, deg, vfov), band_mean(im, -deg, vfov)
        out.append(f'{deg} deg: sky {sky:.4f}, water {sea:.4f}, water / sky {sea / max(sky, 1e-6):.2f}')
    return out


def below(path, vfov):
    im = Image.open(path).convert('L')
    w, h = im.size
    hist = im.crop((0, row_at(-1, h, vfov), w, h)).histogram()
    return [f'the water below the horizon: mean {sum(LIN[v] * c for v, c in enumerate(hist)) / max(sum(hist), 1):.5f}']


def peaks(im, top, bottom, threshold):
    w, h = im.size
    part = im.crop((0, top, w, bottom))
    biggest = part.filter(ImageFilter.MaxFilter(5))
    pp, mp = part.load(), biggest.load()
    pw, ph = part.size
    ring = [(dx, dy) for dx in range(-4, 5) for dy in range(-4, 5) if max(abs(dx), abs(dy)) >= 3]
    found = 0
    for y in range(4, ph - 4):
        for x in range(4, pw - 4):
            v = pp[x, y]
            if v != mp[x, y] or v < threshold:
                continue
            if v - max(pp[x + dx, y + dy] for dx, dy in ring) >= threshold:
                found += 1
    return found


def stars(path, vfov, lo, hi, threshold):
    im = Image.open(path).convert('L')
    w, h = im.size
    sky = peaks(im, row_at(hi, h, vfov), row_at(lo, h, vfov), threshold)
    sea = peaks(im, row_at(-lo, h, vfov), row_at(-hi, h, vfov), threshold)
    return [f'stars {lo} to {hi} deg up: {sky}; in the water {lo} to {hi} deg down: {sea}; water / sky {sea / max(sky, 1):.2f}']


def dashes(path, vfov):
    im = Image.open(path).convert('L')
    w, h = im.size
    top, bottom = row_at(-0.15, h, vfov), row_at(-2.0, h, vfov)
    px = im.load()
    count = 0
    for y in range(top, bottom):
        row = [px[x, y] for x in range(w)]
        for x in range(15, w - 15):
            near = sorted(row[x - 15:x + 16])[15]
            if near >= 8 and row[x] < 0.75 * near and px[x, y - 2] > row[x] + 4 and px[x, y + 2] > row[x] + 4:
                count += 1
    return [f'dark dashes 0.15 to 2 deg under the horizon: {count} pixels ({count / (w * (bottom - top)) * 1000:.2f} a thousand)']


def sides(path, vfov, lo, hi, threshold):
    im = Image.open(path).convert('L')
    w, h = im.size
    out = {'sides': [0, 0], 'middle': [0, 0]}
    for name, box in (('sides', (0, w // 4)), ('sides', (w - w // 4, w)), ('middle', (w // 4, w - w // 4))):
        part = im.crop((box[0], 0, box[1], h))
        out[name][0] += peaks(part, row_at(hi, h, vfov), row_at(lo, h, vfov), threshold)
        out[name][1] += peaks(part, row_at(-lo, h, vfov), row_at(-hi, h, vfov), threshold)
    return [f'{k}: sky {s} water {wa}' for k, (s, wa) in out.items()]


def flash(folder, horizon, flipped):
    import glob, os
    files = sorted(glob.glob(os.path.join(folder, 'f*.jpg')))
    means, blocks = [], []
    for f in files:
        im = Image.open(f).convert('L')
        w, h = im.size
        box = (0, int(h * (horizon + 0.03)), w, h) if not flipped else (0, 0, w, int(h * (1.0 - horizon - 0.03)))
        sea = im.crop(box)
        hist = sea.histogram()
        means.append(sum(LIN[v] * c for v, c in enumerate(hist)) / max(sum(hist), 1))
        sw, sh = sea.size
        row = []
        for by in range(6):
            for bx in range(12):
                part = sea.crop((bx * sw // 12, by * sh // 6, (bx + 1) * sw // 12, (by + 1) * sh // 6)).histogram()
                row.append(sum(LIN[v] * c for v, c in enumerate(part)) / max(sum(part), 1))
        blocks.append(row)
    jumps = [(means[i] - means[i - 1]) / max(means[i - 1], 1e-6) for i in range(1, len(means))]
    big = [i for i, j in enumerate(jumps) if abs(j) > 0.02]
    worst = max(range(len(jumps)), key=lambda i: abs(jumps[i])) if jumps else 0
    spread = []
    for i in range(1, len(blocks)):
        lifts = sorted((b - a) / max(a, 1e-6) for a, b in zip(blocks[i - 1], blocks[i]))
        spread.append((lifts[len(lifts) // 2], sum(1 for x in lifts if x > 0.02) / len(lifts)))
    wm = max(range(len(spread)), key=lambda i: abs(spread[i][0])) if spread else 0
    ws = max(range(len(spread)), key=lambda i: spread[i][1]) if spread else 0
    return [f'{len(means)} frames; the whole sea, mean brightness {min(means):.4f} to {max(means):.4f}; its biggest change from one frame to the next {100 * jumps[worst]:+.2f}% (frame {worst + 1}); frames changing by more than 2%: {len(big)}'
            + (f' ({", ".join(str(i + 1) for i in big[:12])})' if big else ''),
            f'the sea in 72 patches: the middle patch, biggest change from one frame to the next {100 * spread[wm][0]:+.2f}% (frame {wm + 1}); the most patches brightening by more than 2% at once {100 * spread[ws][1]:.0f}% (frame {ws + 1})']


if __name__ == '__main__':
    if sys.argv[1] == 'flash':
        print('\n'.join(flash(sys.argv[2], float(sys.argv[3]), len(sys.argv) > 4 and sys.argv[4] == 'flipped')))
        sys.exit(0)
    kind, path, vfov = sys.argv[1], sys.argv[2], float(sys.argv[3])
    if kind == 'bands':
        lines = bands(path, vfov)
    elif kind == 'sides':
        lines = sides(path, vfov, float(sys.argv[4]), float(sys.argv[5]), int(sys.argv[6]) if len(sys.argv) > 6 else 12)
    elif kind == 'dashes':
        lines = dashes(path, vfov)
    elif kind == 'below':
        lines = below(path, vfov)
    else:
        lines = stars(path, vfov, float(sys.argv[4]), float(sys.argv[5]), int(sys.argv[6]) if len(sys.argv) > 6 else 12)
    print('\n'.join(lines))
