# The minutes of the evenings put into kinds of sky a person would name, and counted (README.md beside it): `python3 kinds.py count <folder of tables> <out.json> [minutes in a day]` gives each kind's share, how long one lasts, how often it comes, and the sky's own numbers; `pick <folder> <out.txt> [kind ...]` finds for each kind the played minute nearest its middle weather and hour, for the benches to draw; `three` the three nearest, each of another world.
import collections
import csv
import glob
import json
import os
import sys

import numpy as np

WORDS = ('crew', 'doing', 'place')
LOW, VEIL, WET, FOGGY, TORN, WHOLE, MOON_UP, MOON_LIT = 8, 0.5, 0.3, 0.3, 0.235, 0.5, 5, 0.3

KINDS = [
    'fog by day', 'fog by night', 'rain by day', 'rain by night',
    'low sun, open sky with heaped clouds', 'low sun, broken overcast', 'low sun, all grey',
    'day, blue overhead', 'day, fair with heaped clouds', 'day, a high milky veil', 'day, broken overcast', 'day, all grey',
    'moonlit night, open', 'moonlit night, broken overcast', 'moonless night, open', 'moonless night, broken overcast', 'night, all grey',
]


def load(folder):
    rows = collections.defaultdict(list)
    for name in sorted(glob.glob(os.path.join(folder, '*.csv')), key=lambda p: int(os.path.basename(p)[:-4])):
        with open(name) as f:
            for row in csv.DictReader(f):
                for k, v in row.items():
                    rows[k].append(v if k in WORDS else float(v))
    return {k: np.array(v) for k, v in rows.items()}


def moon_up(t):
    return (t['moon'] > MOON_UP) & (t['lit'] >= MOON_LIT)


def kind_of(t):
    night, low, day = t['sun'] < -LOW, np.abs(t['sun']) <= LOW, t['sun'] > LOW
    fog, wet = t['fog'] >= FOGGY, t['rain'] >= WET
    grey = (t['overcast'] >= WHOLE) | (t['mid'] >= VEIL)
    torn = ~grey & (t['overcast'] >= TORN)
    veiled = ~grey & ~torn & (t['high'] >= VEIL)
    clear = ~grey & ~torn & ~veiled & (t['cover'] < 0.3)
    moon = moon_up(t)
    asked = [
        fog & ~night, fog & night, wet & ~night, wet & night,
        low & ~grey & ~torn, low & torn, low & grey,
        day & clear, day & ~clear & ~veiled & ~torn & ~grey, day & veiled, day & torn, day & grey,
        night & moon & ~torn & ~grey, night & moon & torn, night & ~moon & ~torn & ~grey, night & ~moon & torn, night & grey,
    ]
    return np.select(asked, range(len(KINDS)), -1)


def stays(kind, per):
    runs = [[] for _ in KINDS]
    for evening in kind.reshape(-1, per):
        cuts = np.flatnonzero(np.diff(evening)) + 1
        for part in np.split(evening, cuts):
            runs[part[0]].append(len(part))
    return runs


def pct(x):
    return round(100 * float(np.mean(x)), 1)


def sunsets(t, day_minutes):
    near, world = np.abs(t['sun']) <= LOW, t['world'].reshape(-1, 180)
    days = float(np.mean(world[:, -1] - world[:, 0])) / (60 * day_minutes)
    return {
        'sunrises and sunsets an evening': round(2 * days),
        'each lasts in the hand, seconds': round(3600 * 3 * float(near.mean()) / (2 * days)),
        'at the common pace, seconds': round(30 * day_minutes * float(near[t['times'] <= 1.5].mean())),
    }


def count(t, day_minutes=20):
    kind, per = kind_of(t), 180
    evenings, runs = len(kind) // per, stays(kind, per)
    out = {'evenings': evenings, 'minutes': len(kind), 'kinds': []}
    by_evening = kind.reshape(-1, per)
    for k, name in enumerate(KINDS):
        m = kind == k
        if not m.any():
            continue
        r = np.array(runs[k])
        out['kinds'].append({
            'kind': name, 'share': pct(m), 'minutes an evening': round(float(m.sum()) / evenings, 1), 'lasts, middle': float(np.median(r)), 'lasts, 9 in 10 under': float(np.quantile(r, 0.9)),
            'times an evening': round(len(r) / evenings, 1), 'evenings with it': pct((by_evening == k).any(axis=1)),
            'where': {p: pct(t['place'][m] == p) for p in ('at sea', 'near an island', 'in port', 'ashore')},
            'middle': {c: round(float(np.median(t[c][m])), 2) for c in ('hour', 'sun', 'moon', 'lit', 'humidity', 'overcast', 'high', 'mid', 'cirrus', 'stratus', 'rainSheet', 'storm', 'fog', 'cover', 'wind', 'stormKm')},
        })
    out['kinds'].sort(key=lambda k: -k['share'])
    night, low, day = t['sun'] < -LOW, np.abs(t['sun']) <= LOW, t['sun'] > LOW
    grey = (t['overcast'] >= WHOLE) | (t['mid'] >= VEIL)
    fog, wet = t['fog'] >= FOGGY, t['rain'] >= WET
    open_ = ~grey & ~fog & ~wet & (t['overcast'] < TORN)
    changes = (np.diff(by_evening, axis=1) != 0).sum(axis=1) / (per / 60)
    sky = np.select([fog, wet, grey, t['overcast'] >= TORN, t['high'] >= VEIL], [0, 1, 2, 3, 4], 5).reshape(-1, per)
    weather_changes = (np.diff(sky, axis=1) != 0).sum(axis=1) / (per / 60)
    gone = (t['world'].reshape(-1, per)[:, -1] - t['world'].reshape(-1, per)[:, 0]) / (60 * day_minutes)
    out['sky'] = {
        'day': pct(day), 'sun within 8 degrees': pct(low), 'night': pct(night), 'sun 0 to 8 up': pct((t['sun'] >= 0) & low), 'sun 0 to 8 under': pct((t['sun'] < 0) & low),
        'of night: a moon up 5 degrees and 30% lit': pct(moon_up(t)[night]), 'of night: that moon and no fog, rain or whole cloud': pct((moon_up(t) & ~grey & ~fog & ~wet)[night]), 'of night: moon up and half lit': pct(((t['moon'] > MOON_UP) & (t['lit'] >= 0.5))[night]),
        'of night: moonless': pct(~moon_up(t)[night]), 'all grey, fog or rain': pct(grey | fog | wet), 'of day: all grey, fog or rain': pct((grey | fog | wet)[day]), 'broken overcast': pct(~grey & ~fog & ~wet & (t['overcast'] >= TORN)),
        'open': pct(open_), 'of day: open': pct(open_[day]), 'fog': pct(fog), 'rain': pct(wet), 'nearly clear': pct(open_ & (t['cover'] < 0.3) & (t['high'] < VEIL)), 'a high veil': pct(t['high'] >= VEIL), 'a grey veil': pct(t['mid'] >= VEIL), 'low stratus': pct(t['stratus'] >= 0.4),
        'storm overhead': pct(t['storm'] >= 0.5), 'storm clouds within 10 km': pct(t['stormKm'] < 10), 'within 30 km': pct(t['stormKm'] < 30), 'a middling or great storm within 30 km': pct((t['stormKm'] < 30) & (t['stormSize'] >= 1 / 3)),
        'wind under level 1': pct(t['wind'] < 1), 'level 1 to 2': pct((t['wind'] >= 1) & (t['wind'] < 2)), 'level 2 to 3': pct((t['wind'] >= 2) & (t['wind'] < 3)), 'level 3 and over': pct(t['wind'] >= 3),
        'where': {p: pct(t['place'] == p) for p in ('at sea', 'near an island', 'in port', 'ashore')},
        'the kind changes an hour': round(float(changes.mean()), 1), 'the weather alone changes an hour': round(float(weather_changes.mean()), 1), 'game days an evening': round(float(gone.mean()), 1), 'hurried': pct(t['times'] > 1.5),
    }
    out['sun'] = sunsets(t, day_minutes)
    return out


FEATURES = {'sun': 12, 'moon': 25, 'lit': 0.25, 'humidity': 0.15, 'overcast': 0.12, 'high': 0.3, 'mid': 0.3, 'cirrus': 0.35, 'stratus': 0.3, 'rainSheet': 0.3, 'storm': 0.3, 'fog': 0.3, 'cover': 0.2, 'round': 0.15, 'wind': 0.6}


def pick(t, only, each=1):
    kind, lines = kind_of(t), []
    for k, name in enumerate(KINDS):
        m = np.flatnonzero(kind == k)
        if not len(m) or only and name not in only:
            continue
        far = np.zeros(len(m))
        for f, span in FEATURES.items():
            if f in ('moon', 'lit') and not (name.startswith('moonlit')):
                continue
            far += ((t[f][m] - np.median(t[f][m])) / span) ** 2
        far += np.where(t['place'][m] == 'ashore', 3, 0) + np.where(t['place'][m] == 'in port', 3, 0)
        seeds = []
        for i in m[np.argsort(far)]:
            if t['seed'][i] in seeds:
                continue
            seeds.append(t['seed'][i])
            again = '' if each == 1 else '_%d' % len(seeds)
            lines.append('%s%s %d %.3f %.2f %.2f' % (name.replace(' ', '_').replace(',', ''), again, t['seed'][i], t['world'][i], t['x'][i], t['z'][i]))
            if len(seeds) == each:
                break
    return lines


if __name__ == '__main__':
    what, folder, out = sys.argv[1:4]
    table = load(folder)
    if what == 'count':
        with open(out, 'w') as f:
            json.dump(count(table, float(sys.argv[4]) if len(sys.argv) > 4 else 20), f, indent=1)
            f.write('\n')
    else:
        with open(out, 'w') as f:
            f.write('\n'.join(pick(table, sys.argv[4:], 3 if what == 'three' else 1)) + '\n')
