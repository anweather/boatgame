# The sounds of the city above the clouds (docs/research/sound/peak.json): `make <raw> <out> [clip ...]` cuts most from public-domain recordings by town.py's own ways and makes the rest from numbers alone (steps on boards over nothing, goats' feet on a roof, carriers who call round a corner and are answered, the barrel that fills at the lift's head and its brake, a kite's line, the breath of the drop, the harbour's bell from far below), each a WAV as tools/walk-page/hear.mjs takes them: a loop with a little of its end before it and of its start after it, or takes of one length; `fetch <raw>` brings the recordings. The same bytes in, the same sounds out.
import json
import os
import sys
from concurrent.futures import ProcessPoolExecutor

import numpy as np
import soundfile
from scipy import signal

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import town
from town import AFTER, BEFORE, RATE, between, decoded, ended, envelope, heard, rms, soft

here = os.path.dirname(os.path.abspath(__file__))
SPEC = os.path.join(here, '../../docs/research/sound/peak.json')
KEPT = os.path.join(here, '../../unity/Assets/Resources/TownSound')


def seconds(n):
    return np.arange(int(n * RATE)) / RATE


def rung(t, hz, dies, at=0.0):
    u = t - at
    return np.where(u > 0, np.sin(2 * np.pi * hz * u) * np.exp(-np.maximum(u, 0) / dies), 0)


def puff(t, rng, at, dies, low, high):
    u = t - at
    return between(rng.standard_normal(len(t)), low, high) * np.where(u > 0, np.minimum(1, np.maximum(u, 0) / 0.002) * np.exp(-np.maximum(u, 0) / dies), 0)


def slow(n, hz, rng):
    m = max(8, int(n / RATE * hz) + 4)
    knots = rng.standard_normal(m)
    knots[-3:] = knots[1:4]
    x = np.linspace(1, m - 3, n, endpoint=False)
    i = x.astype(int)
    u = 0.5 - 0.5 * np.cos(np.pi * (x - i))
    return knots[i] * (1 - u) + knots[i + 1] * u


def hollow(plan, rng):
    out = []
    for k in range(plan['takes']):
        t, plank = seconds(plan['long']), rng.uniform(0.88, 1.14)
        y = np.zeros(len(t))
        for heel, loud in ((0.02, 1.0), (0.02 + rng.uniform(0.075, 0.12), rng.uniform(0.35, 0.6))):
            for hz, dies, share in ((88, 0.085, 1.0), (147, 0.06, 0.75), (236, 0.038, 0.5), (391, 0.022, 0.3), (640, 0.012, 0.16)):
                y += loud * share * rung(t, hz * plank * rng.uniform(0.97, 1.03), dies * rng.uniform(0.85, 1.2), heel)
            y += loud * 0.5 * puff(t, rng, heel, 0.006, 500, 3800)
        y += 0.12 * puff(t, rng, 0.03, 0.11, 90, 420)
        y[int(0.041 * RATE):] += 0.2 * between(y, 80, 500)[:-int(0.041 * RATE)]
        out.append(ended(y, 0.004, 0.4))
    return out


def hooves(plan, rng):
    out = []
    for k in range(plan['takes']):
        t = seconds(plan['long'])
        y, at, slate = np.zeros(len(t)), 0.03, rng.uniform(0.9, 1.15)
        for step in range(int(rng.integers(3, 6))):
            loud = rng.uniform(0.45, 1.0)
            for toe in (0.0, rng.uniform(0.009, 0.022)):
                y += loud * (0.7 * puff(t, rng, at + toe, 0.004, 900, 5200) + 0.55 * rung(t, 610 * slate, 0.011, at + toe) + 0.8 * rung(t, 205 * slate, 0.028, at + toe) + 0.4 * rung(t, 1180 * slate, 0.006, at + toe))
            if rng.random() < 0.3:
                y += 0.1 * loud * puff(t, rng, at + 0.03, 0.05, 1200, 4200)
            at += rng.uniform(0.13, 0.34)
            if at > plan['long'] - 0.2:
                break
        out.append(ended(y, 0.004, 0.12))
    return out


VOWELS = {'o': (430, 820, 2500), 'e': (480, 1750, 2550), 'a': (740, 1180, 2550), 'u': (330, 700, 2350)}


def sung(rng, notes, tone):
    long = sum(n[1] for n in notes)
    n = int(long * RATE)
    pitch, loud, forms = np.zeros(n), np.zeros(n), np.zeros((3, n))
    at = 0
    for i, (vowel, lasts, start, end, level) in enumerate(notes):
        m = min(int(lasts * RATE), n - at)
        u = np.arange(m) / m
        pitch[at:at + m] = start + (end - start) * u ** 1.4
        loud[at:at + m] = level * np.minimum(1, u / 0.16) * np.minimum(1, (1 - u) / 0.3) ** 0.8
        for f in range(3):
            forms[f, at:at + m] = VOWELS[vowel][f]
        at += m
    smooth = signal.windows.hann(int(0.06 * RATE))
    smooth /= smooth.sum()
    ends = lambda x: np.convolve(np.pad(x, len(smooth) // 2, mode='edge'), smooth, 'valid')[:n]
    pitch = ends(pitch) * (1 + 0.012 * slow(n, 7, rng) + 0.004 * slow(n, 40, rng))
    phase = np.cumsum(pitch) / RATE
    y = np.zeros(n)
    for h in range(1, 30):
        hz = pitch * h
        share = np.zeros(n)
        for f, (wide, much) in enumerate(((90, 1.0), (120, 0.55), (180, 0.22))):
            share += much / (1 + ((hz - ends(forms[f]) * tone) / wide) ** 2)
        y += share * h ** -0.55 * np.sin(2 * np.pi * h * phase + 0.6 * h) * (hz < 6000)
    breath = between(rng.standard_normal(n), 600, 4200) * 0.05
    return (y / rms(y) + breath) * ends(loud)


CALLS = [(('u', 0.16, 0.9, 1.0, 0.6), ('o', 0.46, 1.32, 1.18, 1.0)), (('e', 0.2, 1.05, 1.1, 0.8), ('o', 0.5, 1.4, 1.02, 1.0)), (('a', 0.3, 1.2, 1.25, 1.0), ('o', 0.24, 1.0, 0.9, 0.7))]


def call(plan, rng):
    out, throats = [], [(172, 1.0), (118, 0.92), (236, 1.12), (138, 0.95), (205, 1.08), (108, 0.9)]
    for k in range(plan['takes']):
        n = int(plan['long'] * RATE)
        y = np.zeros(n)
        for who, start, loud, dull in ((k, 0.06, 1.0, 3600), ((k + 3) % 6, rng.uniform(1.35, 1.7), 0.42, 1500)):
            base, tone = throats[who]
            words = CALLS[(k + (who != k)) % 3]
            v = between(sung(rng, [(a, b, c * base, d * base, e) for a, b, c, d, e in words], tone), 90, dull)
            at = int(start * RATE)
            y[at:at + len(v)] += loud * v[:n - at]
        back = between(y, 200, 1400)
        for late, share in ((0.11, 0.12), (0.19, 0.09), (0.34, 0.05)):
            m = int(late * RATE)
            y[m:] += share * back[:-m]
        out.append(ended(y, 0.01, 0.15))
    return out


def lift(plan, rng):
    n = int(plan['long'] * RATE)
    t, y = np.arange(n) / RATE, np.zeros(n)
    fills = np.clip(t / 24, 0, 1)
    hz = 95 / (1.02 - 0.82 * fills)
    pour = np.zeros(n)
    noise, grain = rng.standard_normal(n), between(rng.standard_normal(n), 300, 6000)
    phase = 2 * np.pi * np.cumsum(hz) / RATE
    for h, share in ((1, 1.0), (3, 0.5), (5, 0.25)):
        for turned in (np.cos, np.sin):
            wave = turned(h * phase)
            pour += share * between(noise * wave, None, 55 + 25 * h) * wave * 5
    splash = grain * (0.75 + 0.3 * slow(n, 9, rng)) * 0.62
    body = np.where(t < 24, np.minimum(1, t / 0.8), np.maximum(0, 1 - (t - 24) / 0.9))
    y += (pour + splash) * body * 0.5
    for at, loud in ((25.6, 1.0), (25.86, 0.6), (43.6, 1.3), (43.9, 0.5)):
        for f, dies in ((74, 0.11), (131, 0.07), (263, 0.035), (520, 0.014)):
            y += 1.5 * loud * rung(t, f, dies, at)
        y += loud * puff(t, rng, at, 0.012, 300, 3000)
    runs = np.clip((t - 26.4) / 3.5, 0, 1) * np.clip((43.6 - t) / 5, 0, 1) ** 0.7
    turn = np.cumsum(0.35 + 0.75 * runs) / RATE
    grip = np.maximum(0, 0.55 + 0.45 * np.sin(2 * np.pi * turn) + 0.35 * slow(n, 1.3, rng)) * runs
    slips = np.cumsum(62 + 26 * runs + 7 * slow(n, 3, rng) + 16 * slow(n, 28, rng)) / RATE
    saw = 1 - 2 * (slips % 1)
    wood = sum(between(saw + 0.4 * noise * (saw > 0.4), f * 0.82, f * 1.2) * g for f, g in ((190, 1.0), (330, 0.8), (610, 0.4)))
    y += 0.95 * wood * grip
    y += 0.2 * between(noise, 250, 2200) * runs * (0.8 + 0.25 * np.sin(2 * np.pi * turn * 6))
    for k in range(int(turn[-1] * 2)):
        i = int(np.searchsorted(turn, (k + 0.5) / 2))
        if i < n and runs[i] > 0.05:
            y += 0.5 * runs[i] * (rung(t, 118 * rng.uniform(0.96, 1.04), 0.06, t[i]) + 0.4 * rung(t, 274, 0.03, t[i]))
    return [ended(y, 0.3, 0.05)]


def thrum(plan, rng):
    n = int(plan['seconds'] * RATE)
    y = np.zeros(n)
    for hz, loud in ((57, 1.0), (43.5, 0.7), (71, 0.5)):
        cycles = np.cumsum(hz * (1 + 0.035 * slow(n, 0.5, rng) + 0.012 * slow(n, 5, rng)))
        phase = cycles / cycles[-1] * round(cycles[-1] / RATE)
        flutter = np.maximum(0, 0.6 + 0.35 * slow(n, 9, rng)) * np.maximum(0.12, 0.6 + 0.5 * slow(n, 0.35, rng))
        for h in range(1, 9):
            y += loud * flutter * h ** -0.9 * (1 + 0.3 * slow(n, 3, rng)) * np.sin(2 * np.pi * h * phase + h * h)
    noise = np.fft.irfft(np.fft.rfft(rng.standard_normal(n)) * between_share(n, 60, 700), n)
    return y / rms(y) + 0.55 * noise / rms(noise) * np.maximum(0.1, 0.6 + 0.4 * slow(n, 6, rng))


def between_share(n, low, high):
    f = np.fft.rfftfreq(n, 1 / RATE) + 1e-6
    return 1 / np.sqrt(1 + (low / f) ** 6) / np.sqrt(1 + (f / high) ** 6) / np.sqrt(np.maximum(f, 20))


def deep(plan, rng):
    n = int(plan['seconds'] * RATE)
    x = np.fft.irfft(np.fft.rfft(rng.standard_normal(n)) * between_share(n, 45, 210), n)
    return x / rms(x) * np.maximum(0.25, 0.75 + 0.4 * slow(n, 0.4, rng))


def bell(plan, rng):
    out = []
    for k in range(plan['takes']):
        t = seconds(plan['long'])
        y = sum(g * rung(t, f, dies, 0.05) for f, dies, g in ((131, 2.6, 1.0), (131.6, 2.4, 0.5), (262, 1.5, 0.55), (313, 1.0, 0.3), (392, 0.7, 0.18)))
        y = between(y * np.minimum(1, np.maximum(0, t - 0.05) / 0.03), 90, 480)
        for late, share in ((0.6, 0.35), (1.15, 0.2)):
            m = int((late + 0.1 * k) * RATE)
            y[m:] += share * y[:-m]
        out.append(ended(y, 0.02, 0.4))
    return out


def cut(plan, raw):
    out = []
    for x in town.pieces(plan, raw):
        y = ended(x, plan['rises'], plan['dies'])
        out.append(y)
    return out


def kept(plan, name):
    said = json.load(open(os.path.join(KEPT, 'cap-landing.json'), encoding='utf-8'))['clips'][plan.get('of', name)]
    x = decoded(os.path.join(KEPT, said['file']))
    if 'loop' in said:
        a, long = said['loop']
        return x[int(a * RATE):int(a * RATE) + int(long * RATE)], None
    return None, [x[int(a * RATE):int((a + long) * RATE)] for a, long in said['takes']]


LOOPS, TAKES = {'thrum': thrum, 'deep': deep}, {'hollow': hollow, 'hooves': hooves, 'call': call, 'lift': lift, 'bell': bell}


def one(job):
    name, plan, raw, out = job
    plan = {**plan, 'name': name}
    rng, way = np.random.default_rng(plan.get('seed', 1)), plan['make']
    loop, takes = None, None
    if way == 'kept':
        loop, takes = kept(plan, name)
    elif way == 'loop':
        loop = town.loop(plan, raw, rng)
    elif way in LOOPS:
        loop = LOOPS[way](plan, rng)
    else:
        takes = cut(plan, raw) if way == 'cut' else town.strokes(plan, raw, rng) if way == 'strokes' else TAKES[way](plan, rng)
    told = {'kbps': plan['kbps']}
    if loop is not None:
        x = soft(loop / rms(loop) * 0.1)
        sheet = np.concatenate([x[-int(BEFORE * RATE):], x, x[:int(AFTER * RATE)]])
    else:
        long = max(len(y) for y in takes) + int(0.03 * RATE)
        sheet = []
        for y in takes:
            e = envelope(y)
            y = soft(y / np.sqrt(np.mean(np.sort(e)[-max(4, len(e) // 4):] ** 2)) * 0.16)
            sheet += [y, np.zeros(long - len(y))]
        sheet = np.concatenate(sheet)
        told.update({'takes': len(takes)} if len(takes) > 1 else {'whole': True})
    soundfile.write(os.path.join(out, name + '.wav'), np.clip(sheet, -1, 1), RATE, subtype='PCM_16')
    return name, told, len(sheet) / RATE


def make(raw, out, only):
    os.makedirs(out, exist_ok=True)
    spec = json.load(open(SPEC, encoding='utf-8'))
    with ProcessPoolExecutor(4) as pool:
        for name, told, long in pool.map(one, [(n, p, raw, out) for n, p in spec['clips'].items() if not only or n in only]):
            print('%s: %.1f s %s' % (name, long, json.dumps(told)))


if __name__ == '__main__':
    if sys.argv[1] == 'fetch':
        town.fetch(json.load(open(SPEC, encoding='utf-8')), sys.argv[2])
    else:
        make(sys.argv[2], sys.argv[3], sys.argv[4:])
