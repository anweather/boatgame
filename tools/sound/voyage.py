# The voyage by ear in numbers: reads what soundrender voyage wrote (a table of ear bands a place) and says, place by place, how loud it is and how that moves over the twenty minutes, how much of each voice group stands clear of all the others (a partial loudness over the ear's twenty-four bands, each hiding its neighbours), what is noticed first beside what should be (first-heard.json), and the same through a phone's speaker in a room. What goes on without change is let slip by degrees, as an ear lets it, and the two seconds in which a thing is clearest count most. A stand-in for an ear, not one.
import argparse
import json
from pathlib import Path

import numpy as np

EDGES = np.array([20, 100, 200, 300, 400, 510, 630, 770, 920, 1080, 1270, 1480, 1720, 2000, 2320, 2700, 3150, 3700, 4400, 5300, 6400, 7700, 9500, 11025, 15500.0])
MIDDLES = np.sqrt(EDGES[:-1] * EDGES[1:])
RATE = 10.0
AT_THE_EAR = 90.0
HIDES = 4.0
ROOM, PHONE_ROOM = 26.0, 38.0
PHONE_LOW = 450.0
TIRES, USED_TO, CATCHES = 0.7, 8.0, 20


def weighed():
    f = MIDDLES
    high = 4.0 / (1 + (1500.0 / f) ** 2.5)
    low = -10 * np.log10(1 + (38.0 / f) ** 4)
    return 10 ** ((high + low - 0.691) / 10)


def spreading():
    d = np.arange(24)[None, :] - np.arange(24)[:, None]
    return 10 ** (np.where(d >= 0, -12.0 * d, 27.0 * d) / 10)


K, SPREAD = weighed(), spreading()


def quiet(room):
    f = MIDDLES / 1000
    own = 3.64 * f ** -0.8 - 6.5 * np.exp(-0.6 * (f - 3.3) ** 2) + 1e-3 * f ** 4
    air = room - 8 - 5.0 * np.log2(np.maximum(MIDDLES, 60) / 500)
    return 10 ** ((np.maximum(np.minimum(own, 60), air) - AT_THE_EAR) / 10)


def through_phone(bands):
    return bands * 10 ** (-24 * np.log2(np.maximum(PHONE_LOW / MIDDLES, 1)) / 10)


def read(folder):
    folder = Path(folder)
    lines = [l.split('\t') for l in (folder / 'voyage.tsv').read_text().splitlines()]
    places = []
    for row in lines[1:]:
        p = dict(zip(lines[0], row))
        groups = p['groups'].split(',')
        data = np.fromfile(folder / f"{p['place']}.bands", dtype='<f4')
        p['groups'], p['bands'] = groups, data.reshape(len(groups), -1, 24).astype(float)
        places.append(p)
    return places


def lufs(energy):
    return 10 * np.log10(np.maximum((energy * K).sum(-1), 1e-12))


def smoothed(x, seconds):
    n = max(1, int(seconds * RATE))
    c = np.cumsum(np.concatenate([[0.0], x]))
    out = np.empty_like(x)
    for i in range(len(x)):
        a, b = max(0, i - n // 2), min(len(x), i + n // 2 + 1)
        out[i] = (c[b] - c[a]) / (b - a)
    return out


def clear(bands, room):
    whole, floor, found = bands.sum(0), quiet(room), {}
    for g in range(len(bands)):
        own = bands[g]
        rest = np.maximum(whole - own, 0) @ SPREAD * 10 ** (-HIDES / 10) + floor
        found[g] = (((own + rest) / 1e-9) ** 0.23 - (rest / 1e-9) ** 0.23).sum(-1)
    return found


def used_to(n):
    held, out, k = n[0], np.empty_like(n), 1 - np.exp(-1 / (USED_TO * RATE))
    for i, v in enumerate(n):
        out[i] = held
        held += (v - held) * k
    return out


def noticed(place, phone=False):
    bands = through_phone(place['bands']) if phone else place['bands']
    rows = []
    for g, n in clear(bands, PHONE_ROOM if phone else ROOM).items():
        fresh = np.maximum(n - TIRES * used_to(n), 0)
        loud = smoothed((place['bands'][g] * K).sum(-1), 0.4)
        rows.append({'group': place['groups'][g], 'heard': float((n > 1.0).mean()), 'stands': float(0.4 * n.mean() * (1 - TIRES) + 0.6 * np.sort(fresh)[-CATCHES:].mean()), 'lufs': float(10 * np.log10(max((place['bands'][g] * K).sum(-1).mean(), 1e-12))), 'most': float(10 * np.log10(max(loud.max(), 1e-12)))})
    return sorted(rows, key=lambda r: -r['stands'])


def part(place, a, b):
    return {**place, 'bands': place['bands'][:, int(a * RATE):int(b * RATE)]}


def agrees(first, order):
    held = [r['group'] for r in order if r['stands'] > 0.6]
    ranks = [min([held.index(w) for w in want.split('|') if w in held], default=None) for want in first]
    good = ranks[0] == 0
    top = sum(r is not None and r < 3 for r in ranks)
    return good, top, [w for w, r in zip(first, ranks) if r is None]


def say(folder, first, brief=False):
    places = read(folder)
    print(f'== {folder}')
    out, line = {}, []
    for p in places:
        whole = p['bands'].sum(0)
        short = lufs(np.stack([smoothed(whole[:, b], 3.0) for b in range(24)], -1))
        line.append(short)
        order, small = noticed(p), noticed(p, True)
        good, top, lost = agrees(first[p['place']]['first'], order)
        phone = 10 * np.log10(max((through_phone(whole) * K).sum(-1).mean(), 1e-12))
        turns = [(want, [r['group'] for r in noticed(part(p, a, b))]) for a, b, want in first[p['place']].get('turns', [])]
        out[p['place']] = {'turns': [{'want': w, 'rank': o.index(w) + 1 if w in o else 0, 'order': o[:3]} for w, o in turns], 'lufs': float(10 * np.log10((whole * K).sum(-1).mean())), 'low': float(np.quantile(short, 0.05)), 'high': float(np.quantile(short, 0.95)), 'phone': float(phone), 'firstRight': good, 'ofThree': top, 'neverHeard': lost, 'noticed': order, 'onAPhone': [r['group'] for r in small if r['stands'] > 0.6]}
        o = out[p['place']]
        turned = '  '.join(f"{t['want']}: {'>'.join(t['order'])}" for t in o['turns'])
        tell = '  '.join(f"{r['group']} {r['stands']:.1f} ({r['heard'] * 100:.0f}%, {r['lufs']:.0f}/{r['most']:.0f})" for r in order[:7])
        if not brief:
            print(f"{p['place']:12} {o['lufs']:6.1f} [{o['low']:.0f}..{o['high']:.0f}] phone {o['phone']:.0f} {'first right' if good else 'FIRST WRONG'} {top}/3 {'lost ' + ','.join(lost) if lost else ''}\n    want {' > '.join(first[p['place']]['first'])}\n    now  {tell}\n    turns {turned}\n    phone {' '.join(o['onAPhone'][:5])}")
    whole = np.concatenate(line)
    a, b = np.quantile(whole, [0.05, 0.95])
    still = np.abs(np.diff(whole[::100]))
    out['voyage'] = {'range': float(b - a), 'quietest': float(whole.min()), 'loudest': float(whole.max()), 'nightUnderBreeze': out['crossing']['lufs'] - out['anchored']['lufs'] if 'crossing' in out and 'anchored' in out else None, 'firstRight': sum(v.get('firstRight', False) for v in out.values()), 'ofThree': sum(v.get('ofThree', 0) for v in out.values()), 'places': len(places), 'turnsRight': sum(t['rank'] in (1, 2) for v in out.values() for t in v.get('turns', [])), 'turns': sum(len(v.get('turns', [])) for v in out.values()), 'line': [round(float(v), 1) for v in whole[::10]]}
    v = out['voyage']
    print(f"voyage: 5..95% {v['range']:.1f} dB, quietest {v['quietest']:.0f}, loudest {v['loudest']:.0f}, night under breeze {v['nightUnderBreeze']}, first right {v['firstRight']}/{v['places']}, {v['ofThree']}/{3 * v['places']} of the threes, {v['turnsRight']}/{v['turns']} of what is being done")
    return out


if __name__ == '__main__':
    ask = argparse.ArgumentParser()
    ask.add_argument('folders', nargs='+')
    ask.add_argument('--first', default=str(Path(__file__).resolve().parents[2] / 'docs/design/studies/the-voyage-by-ear/first-heard.json'))
    ask.add_argument('--out')
    args = ask.parse_args()
    first = json.loads(Path(args.first).read_text())['places']
    found = {Path(f).name: say(f, first) for f in args.folders}
    if args.out:
        Path(args.out).write_text(json.dumps(found, indent=1) + '\n')
