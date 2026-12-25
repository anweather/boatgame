# The island survey's films counted (T130, tools/measure/land/survey.mjs): python3 tools/measure/land/survey.py <folder> [--json out.json] counts, in each <view>-film/ of a take, the patches of the picture whose look changes at once and holds (a pop) and the frames where the game says the island is not drawn as itself (state.csv), an arrival's (T131) apart from its drift, with the frames its island was first raised, built and shown, the islands near all built, and its far shape last drawn, and lays out a contact sheet and each film's worst pops before and after.
import csv
import json
import os
import sys

from PIL import Image, ImageDraw

COLS, ROWS = 64, 36
WINDOW = 6
JUMP = 14.0
STILL = 0.25
MAGENTA = (200, 60, 200)


def lab(rgb):
    def lin(c):
        c /= 255.0
        return c / 12.92 if c <= 0.04045 else ((c + 0.055) / 1.055) ** 2.4
    r, g, b = (lin(c) for c in rgb)
    x = (0.4124 * r + 0.3576 * g + 0.1805 * b) / 0.95047
    y = 0.2126 * r + 0.7152 * g + 0.0722 * b
    z = (0.0193 * r + 0.1192 * g + 0.9505 * b) / 1.08883

    def f(t):
        return t ** (1 / 3) if t > 0.008856 else 7.787 * t + 16 / 116
    fx, fy, fz = f(x), f(y), f(z)
    return (116 * fy - 16, 500 * (fx - fy), 200 * (fy - fz))


def de(a, b):
    return ((a[0] - b[0]) ** 2 + (a[1] - b[1]) ** 2 + (a[2] - b[2]) ** 2) ** 0.5


def mean(cells):
    n = len(cells)
    return (sum(c[0] for c in cells) / n, sum(c[1] for c in cells) / n, sum(c[2] for c in cells) / n)


def frames_of(film):
    names = sorted(f for f in os.listdir(film) if f.startswith('f') and f.endswith('.jpg'))
    grids, magenta = [], []
    for name in names:
        im = Image.open(os.path.join(film, name)).convert('RGB')
        small = im.resize((COLS, ROWS), Image.BOX)
        px = list(small.get_flattened_data()) if hasattr(small, "get_flattened_data") else list(small.getdata())
        grids.append([lab(p) for p in px])
        magenta.append(sum(1 for p in px if p[0] > MAGENTA[0] and p[1] < MAGENTA[1] and p[2] > MAGENTA[2]))
    return names, grids, magenta


def pops(grids):
    found = []
    n = len(grids)
    for k in range(WINDOW, n - WINDOW + 1):
        cells = []
        was, now = grids[k - 1], grids[k]
        for c in range(COLS * ROWS):
            if de(was[c], now[c]) < JUMP * 0.7:
                continue
            before = [grids[k - i][c] for i in range(1, WINDOW + 1)]
            after = [grids[k + i][c] for i in range(0, WINDOW)]
            mb, ma = mean(before), mean(after)
            jump = de(mb, ma)
            if jump < JUMP:
                continue
            spread = max(max(de(x, mb) for x in before), max(de(x, ma) for x in after))
            if spread > jump * STILL:
                continue
            cells.append((c, jump))
        if cells:
            found.append((k, cells))
    events = []
    for k, cells in found:
        if events and k - events[-1]['last'] <= WINDOW:
            e = events[-1]
            e['last'] = k
            e['cells'] |= {c for c, _ in cells}
            if len(cells) > e['most']:
                e.update(most=len(cells), at=k, jump=max(j for _, j in cells))
            continue
        events.append({'first': k, 'last': k, 'at': k, 'most': len(cells), 'jump': max(j for _, j in cells), 'cells': {c for c, _ in cells}})
    for e in events:
        cs = e['cells']
        xs, ys = [c % COLS for c in cs], [c // COLS for c in cs]
        e['box'] = [min(xs) / COLS, min(ys) / ROWS, (max(xs) + 1) / COLS, (max(ys) + 1) / ROWS]
        e['patches'] = len(cs)
        del e['cells']
    return events


def state_of(film):
    path = os.path.join(film, 'state.csv')
    if not os.path.exists(path):
        return None
    with open(path) as f:
        rows = list(csv.DictReader(f))
    n = len(rows)

    def count(test):
        return sum(1 for r in rows if test(r))
    def first(test):
        return next((int(r['frame']) for r in rows if test(r)), None)

    def last(test):
        return next((int(r['frame']) for r in reversed(rows) if test(r)), None)
    arriving = [r for r in rows if r.get('arriving') == '1']
    arrival = None
    if arriving:
        arrival = {
            'frames': len(arriving),
            'raised': first(lambda r: r['raised'] == '1'),
            'built': first(lambda r: r['built'] == '1'),
            'shown': first(lambda r: r['near'] == '1' or r['far'] == '1'),
            'ready': first(lambda r: r.get('ready') == '1' and r['built'] == '1'),
            'farShapeLast': last(lambda r: r['farShape'] == '1'),
            'notRaised': sum(1 for r in arriving if r['raised'] == '0'),
            'notBuilt': sum(1 for r in arriving if r['raised'] == '1' and r['built'] == '0'),
            'neither': sum(1 for r in arriving if r['farShape'] == '0' and r['near'] == '0' and r['far'] == '0'),
        }
    rows = [r for r in rows if r.get('arriving') != '1']
    n = len(rows)
    return {
        'arrival': arrival,
        'frames': n,
        'notRaised': count(lambda r: r['raised'] == '0'),
        'notBuilt': count(lambda r: r['raised'] == '1' and r['built'] == '0'),
        'farShapeOnly': count(lambda r: r['raised'] == '0' and r['farShape'] == '1'),
        'noLayers': count(lambda r: r['raised'] == '1' and r['layers'] == '0'),
        'noOwnLook': count(lambda r: r['raised'] == '1' and r['madeLook'] == '0'),
        'nearShown': count(lambda r: r['near'] == '1'),
        'farLodShown': count(lambda r: r['far'] == '1'),
        'notWhole': count(lambda r: r['detail'] not in ('2', '-1')),
        'detailChanges': sum(1 for a, b in zip(rows, rows[1:]) if a['detail'] != b['detail']),
        'lodChanges': sum(1 for a, b in zip(rows, rows[1:]) if (a['near'], a['far']) != (b['near'], b['far'])),
        'othersNotBuilt': max((int(r['notBuilt']) for r in rows), default=0),
    }


def at(k):
    return '-' if k is None else f'{k / 60:.2f} s'


def stop_of(film):
    path = os.path.join(film, 'stop.txt')
    return open(path).read().strip() if os.path.exists(path) else ''


def pair(film, names, e, into):
    k = e['at']
    a = Image.open(os.path.join(film, names[max(0, k - 1)])).convert('RGB')
    b = Image.open(os.path.join(film, names[k])).convert('RGB')
    w, h = a.size
    box = (e['box'][0] * w, e['box'][1] * h, e['box'][2] * w, e['box'][3] * h)
    out = Image.new('RGB', (w // 2 * 2, h // 2))
    for i, im in enumerate((a, b)):
        im = im.copy()
        ImageDraw.Draw(im).rectangle(box, outline=(255, 0, 255), width=4)
        out.paste(im.resize((w // 2, h // 2)), (i * (w // 2), 0))
    ImageDraw.Draw(out).text((6, 4), f'frame {k - 1} | frame {k}: {e["patches"]} patches, a jump of {e["jump"]:.0f}', fill=(255, 255, 0))
    out.save(into, quality=88)


def sheet(folder, films, into):
    per = 6
    w, h = 320, 180
    out = Image.new('RGB', (w * per, h * len(films)), (0, 0, 0))
    for r, (view, film, names) in enumerate(films):
        for i in range(per):
            k = round(i * (len(names) - 1) / (per - 1)) if len(names) > 1 else 0
            if not names:
                continue
            im = Image.open(os.path.join(film, names[k])).convert('RGB').resize((w, h), Image.LANCZOS)
            ImageDraw.Draw(im).text((4, 3), f'{view} {k / 60:.1f} s' if i == 0 else f'{k / 60:.1f} s', fill=(255, 255, 0))
            out.paste(im, (i * w, r * h))
    out.save(into, quality=85)


def main():
    args = sys.argv[1:]
    if not args or args[0] in ('-h', '--help'):
        print('python3 tools/measure/land/survey.py <folder> [--json out.json]: the pops and the frames not drawn as the island, in each <view>-film/ of a survey take')
        return 0
    folder = args[0]
    out_json = args[args.index('--json') + 1] if '--json' in args else os.path.join(folder, 'survey.json')
    films, results = [], []
    for d in sorted(os.listdir(folder)):
        film = os.path.join(folder, d)
        if not d.endswith('-film') or not os.path.isdir(film):
            continue
        view = d[:-5]
        names, grids, magenta = frames_of(film)
        events = pops(grids)
        state = state_of(film)
        arrival = (state or {}).get('arrival')
        coming = arrival['frames'] if arrival else 0
        worst = sorted(events, key=lambda e: -e['patches'])[:3]
        for i, e in enumerate(worst):
            pair(film, names, e, os.path.join(folder, f'{view}-pop{i + 1}.jpg'))
        films.append((view, film, names))
        inward = [e for e in events if e['at'] < coming]
        over = [e for e in events if e['at'] >= coming]
        results.append({'view': view, 'stop': stop_of(film), 'frames': len(names), 'pops': len(over),
                        'popPatches': sum(e['patches'] for e in over), 'arrivingPops': len(inward),
                        'arrivingPatches': sum(e['patches'] for e in inward), 'worst': worst,
                        'magentaFrames': sum(1 for m in magenta if m > 0), 'state': state})
        s = state or {}
        a = arrival
        print(f"{view}: {stop_of(film)}; {len(names)} frames"
              + (f"; arriving {a['frames']} frames, {len(inward)} pops ({sum(e['patches'] for e in inward)} patches), raised at {at(a['raised'])},"
                 f" built {at(a['built'])}, shown {at(a['shown'])}, all near built {at(a['ready'])}, far shape last {at(a['farShapeLast'])},"
                 f" drawn as neither {a['neither']} frames; drifting" if a else '')
              + f" {len(over)} pops ({sum(e['patches'] for e in over)} patches)"
              + (f"; not raised {s['notRaised']}, far shape only {s['farShapeOnly']}, not built {s['notBuilt']}, no layers {s['noLayers']}, no own look {s['noOwnLook']}, not whole {s['notWhole']}, detail changes {s['detailChanges']}, LOD changes {s['lodChanges']}" if s else '')
              + (f"; magenta in {results[-1]['magentaFrames']} frames" if results[-1]['magentaFrames'] else ''))
    if films:
        sheet(folder, films, os.path.join(folder, 'sheet.jpg'))
    with open(out_json, 'w') as f:
        json.dump(results, f, indent=1)
    return 0


if __name__ == '__main__':
    sys.exit(main())
