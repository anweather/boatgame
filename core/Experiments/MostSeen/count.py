# The counts out of the minutes most-seen writes (<folder>/<seed>.tsv): minutes of ten hours each thing holds the eyes by the three guesses, near, middle and far, by crew, by place and by light, how long each stands in view at all, and the stretches in which nothing new comes into view; prints them and writes counts.json beside the study. `python3 count.py <folder> [counts.json]`.
import collections
import glob
import json
import os
import sys

GUESSES = ('the middle of the look', 'the whole picture evenly', 'what draws an eye')
BANDS = ('near', 'middle', 'far')
CREWS = ('one player', 'two players', 'four players', 'two in a hurry', 'two who wander')


def load(folder):
    rows = []
    for name in sorted(glob.glob(os.path.join(folder, '*.tsv'))):
        with open(name) as f:
            for line in f:
                p = line.rstrip('\n').split('\t')
                seen = [s.split(':') for s in p[12].split()]
                rows.append(dict(seed=int(p[0]), crew=p[1], minute=int(p[2]), what=p[3], doing=p[4], place=p[5], kind=p[6], light=p[7], hour=float(p[8]), fog=float(p[10]), storm=p[11] == '1',
                                 seen=[(t, int(b), float(x), float(y), float(z)) for t, b, x, y, z in seen], new=[n for n in p[13].split(';') if n]))
    return rows


def total(rows, key, guess=0):
    out = collections.Counter()
    for r in rows:
        for s in r['seen']:
            out[key(r, s)] += s[2 + guess]
    return out


def dull(rows):
    runs = []
    by = collections.defaultdict(list)
    for r in rows:
        by[r['seed'], r['crew']].append(r)
    for (seed, crew), ms in by.items():
        last = 0
        for r in ms + [dict(minute=600, new=['end'])]:
            if not r['new']:
                continue
            if r['minute'] - last > 1:
                runs.append((r['minute'] - last, seed, crew, last, r['minute']))
            last = r['minute']
    return sorted(runs, reverse=True)


def main():
    rows = load(sys.argv[1])
    plays = len({(r['seed'], r['crew']) for r in rows})
    out = {'plays': plays}
    whole = [total(rows, lambda r, s: s[0], g) for g in range(3)]
    bands = total(rows, lambda r, s: (s[0], s[1]))
    view = collections.Counter()
    for r in rows:
        for t in {s[0] for s in r['seen'] if s[3] >= 0.01}:
            view[t] += 1
    print(f'{plays} plays\nthing, minutes of 600 by guess 1, 2, 3 | near middle far | in view over 1% | crews')
    crews = {c: total([r for r in rows if r['crew'] == c], lambda r, s: s[0]) for c in CREWS}
    for t, v in whole[0].most_common():
        out.setdefault('things', {})[t] = dict(guess=[round(w[t] / plays, 1) for w in whole], bands=[round(bands[t, b] / plays, 1) for b in range(3)], view=round(view[t] / plays), crews={c: round(crews[c][t] / plays * 5, 1) for c in CREWS})
        d = out['things'][t]
        print(f"{t:14} {d['guess']} | {d['bands']} | {d['view']} | {list(d['crews'].values())}")
    for name, key in (('kind', lambda r: r['kind'].split(' ')[0] + (' isle' if 'isle' in r['kind'] else '')), ('light', lambda r: r['light']), ('what', lambda r: r['what'] + ':' + r['doing'].split(' ')[0])):
        n = collections.Counter(key(r) for r in rows)
        out[name] = {k: round(v / plays, 1) for k, v in n.most_common()}
        print(name, out[name])
    print('fog', round(sum(r['fog'] >= 0.3 for r in rows) / plays, 1), 'storm', round(sum(r['storm'] for r in rows) / plays, 1))
    cross = total(rows, lambda r, s: (s[0], r['kind'].split(' ')[0]))
    print('thing by place:', [(f'{a} @ {b}', round(v / plays, 1)) for (a, b), v in cross.most_common(45)])
    runs = dull(rows)
    out['dull'] = runs[:40]
    print('dull', runs[:15])
    hours = [[r['minute'] for r in rows if r['new'] and r['minute'] // 60 == h] for h in range(10)]
    print('minutes with something new, by hour', [round(len(h) / plays, 1) for h in hours])
    longest = [max([min(e, (h + 1) * 60) - max(b, h * 60) for _, s, c, b, e in runs if b < (h + 1) * 60 and e > h * 60 and (s, c) == p] or [0]) for h in range(10) for p in {(r['seed'], r['crew']) for r in rows}]
    out['longest by hour'] = [sorted(longest[h * plays:(h + 1) * plays])[plays // 2] for h in range(10)]
    print('middle play longest stretch within each hour', out['longest by hour'])
    if len(sys.argv) > 2:
        with open(sys.argv[2], 'w') as f:
            json.dump(out, f, indent=1)


if __name__ == '__main__':
    main()
