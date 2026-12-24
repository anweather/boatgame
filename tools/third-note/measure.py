# What the third note sounds like in numbers (brief 351): from listen.mjs's stories, how fast the two tones beat as an ear has it and how deep, beside what the rule says at that moment; how loud the notes are over the water and in which third of an octave they stand out best; and the chord when it is in; then a picture a story (the sound over time, the beating note's own swell under it). Usage: python3 tools/third-note/measure.py <folder> [<numbers.json>]
import json
import os
import sys

import numpy as np
from scipy import signal
from scipy.io import wavfile

folder, kept = sys.argv[1], sys.argv[2] if len(sys.argv) > 2 else None
Ground, Notes = 82.5, dict(child=1.5, net=2.5, friend=1.5, town=2.5)


def read(name):
    rate, x = wavfile.read(os.path.join(folder, name + '.wav'))
    return rate, x.astype(np.float64) / 32768


def ear(x, rate):
    f = np.fft.rfftfreq(len(x), 1 / rate)
    f2 = np.maximum(f, 1) ** 2
    a = 12194 ** 2 * f2 ** 2 / ((f2 + 20.6 ** 2) * np.sqrt((f2 + 107.7 ** 2) * (f2 + 737.9 ** 2)) * (f2 + 12194 ** 2)) * 1.2589
    return np.fft.irfft(np.fft.rfft(x) * a, len(x))


def db(v):
    return 20 * np.log10(np.maximum(v, 1e-7))


def loud(x, rate):
    return float(db(np.sqrt(np.mean(ear(x, rate) ** 2))))


def swell(x, rate, hz, wide=16):
    b = signal.butter(3, [(hz - wide) / (rate / 2), (hz + wide) / (rate / 2)], 'band', output='sos')
    y = signal.sosfiltfilt(b, x)
    return np.abs(signal.hilbert(y))[:: rate // 200]


def beats(e, a, b):
    y = e[int(a * 200):int(b * 200)]
    if y.max() < 1e-5:
        return 0.0, 0.0
    lows, highs = np.percentile(y, 8), np.percentile(y, 92)
    if highs / max(lows, 1e-7) < 1.25:
        return 0.0, float(db(highs) - db(max(lows, 1e-7)))
    tops, _ = signal.find_peaks(y, prominence=0.35 * (highs - lows))
    return (200 / float(np.mean(np.diff(tops)))) if len(tops) > 1 else 0.0, float(db(highs) - db(max(lows, 1e-7)))


def stands(notes, rest, rate, a, b):
    n, r = (np.abs(np.fft.rfft(ear(v[int(a * rate):int(b * rate)], rate))) ** 2 for v in (notes, rest))
    f = np.fft.rfftfreq(int(b * rate) - int(a * rate), 1 / rate)
    best = max(((10 * np.log10((n[k].sum() + 1e-9) / (r[k].sum() + 1e-9)), m) for m in 63 * 2 ** (np.arange(13) / 3) for k in [(f >= m * 0.89) & (f < m * 1.122)]))
    return dict(over=round(float(best[0]), 1), best=round(float(best[1])))


out = {}
for name in sorted(f[:-5] for f in os.listdir(folder) if f.endswith('.json')):
    told = json.load(open(os.path.join(folder, name + '.json')))
    rate, whole = read(name)
    notes, rest = read(name + '-notes')[1], read(name + '-rest')[1]
    mono, n1, r1 = whole.mean(axis=1), notes.mean(axis=1), rest.mean(axis=1)
    rows, hz = told['rows'], Notes.get(name, 2.5) * Ground
    e, e2, facts = swell(mono, rate, hz), swell(mono, rate, 2 * hz, 24), dict(peak=round(float(db(np.abs(whole).max())), 1), water=round(loud(r1, rate), 1), said=told['said'], seconds=[])
    for a in range(0, int(len(mono) / rate) - 1):
        k = [r for r in rows if a <= r[0] < a + 2]
        rule = np.median([abs(r[1] - Notes.get(name, 2.5)) * Ground for r in k if r[2] > 0.3]) if any(r[2] > 0.3 for r in k) else None
        heard, deep = beats(e, a, a + 2)
        second = beats(e2, a, a + 2)
        facts['seconds'].append(dict(at=a, rule=None if rule is None else round(float(rule), 1), heard=round(heard, 1), deep=round(deep, 1), second=[round(second[0], 1), round(second[1], 1)], notes=round(loud(n1[a * rate:(a + 1) * rate], rate), 1), state=k[0][5], rings=k[0][6], **stands(n1, r1, rate, a, a + 1)))
    out[name] = facts
    print(f"{name}: peak {facts['peak']} dB, the water {facts['water']}, {facts['said']}")
    for s in facts['seconds']:
        print(f"  {s['at']:3d} s  rule {s['rule']}  heard {s['heard']} a second, {s['deep']} dB deep (partial 2: {s['second'][0]}, {s['second'][1]} dB)  notes {s['notes']} dB, {s['over']} over the water near {s['best']} Hz  {s['state']} rings {s['rings']}")
if kept:
    json.dump(out, open(kept, 'w'), indent=1)
