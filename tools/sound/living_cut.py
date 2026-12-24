# The sounds of living in a place (-ears), cut from free recordings by docs/research/sound/living/living.json ("clips"): each clip's recordings cleaned of their hiss, its takes found (hits: single strokes, each from its start to where it has died; bouts: the liveliest stretches of steady work or voice; beds: a long even stretch whose end runs into its start), levelled alike by their loudest tenth of a second, laid end to end in the bank it belongs to (one all places share, one a town), with a plain list of where each take lies for the game (Sound/LivingClips.cs) and the credits. Usage: living_cut.py <living.json> <recordings> <out folder> [clip...]
import json
import os
import sys
from concurrent.futures import ProcessPoolExecutor

import numpy as np
import soundfile
from scipy import signal

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import living_speech

RATE = living_speech.RATE
GAP = int(0.02 * RATE)


def gated(x, floor_hz, much):
    x = signal.sosfiltfilt(signal.butter(3, floor_hz, 'highpass', fs=RATE, output='sos'), x)
    if much <= 0 or len(x) < 4096:
        return x
    _, _, z = signal.stft(x, RATE, nperseg=1024, noverlap=768)
    power = np.abs(z)
    floor = np.percentile(power, 15, axis=1, keepdims=True)
    gain = np.clip(1.0 - (much * floor / np.maximum(power, 1e-12)) ** 2, 0.04, 1.0)
    gain = signal.convolve2d(gain, np.ones((3, 3)) / 9, mode='same', boundary='symm')
    _, y = signal.istft(z * gain, RATE, nperseg=1024, noverlap=768)
    return y[:len(x)]


def envelope(x, seconds):
    n = max(3, int(seconds * RATE))
    return np.sqrt(signal.fftconvolve(x ** 2, np.hanning(n) / np.hanning(n).sum(), mode='same').clip(0))


def faded(y, first, last):
    y = y.copy()
    a, b = min(len(y) // 3, int(first * RATE)), min(len(y) // 2, int(last * RATE))
    y[:a] *= np.sin(np.linspace(0, np.pi / 2, a))
    y[-b:] *= np.cos(np.linspace(0, np.pi / 2, b))
    return y


def hits(x, most, longest):
    env = envelope(x, 0.012)
    top = np.percentile(env, 99.7)
    rise = np.diff(np.log(env + top * 0.01), prepend=np.log(env[0] + top * 0.01))
    lead = signal.fftconvolve(rise, np.ones(int(0.012 * RATE)), mode='same')
    peaks, _ = signal.find_peaks(env, height=top * 0.3, distance=int(0.12 * RATE))
    found = []
    for p in peaks:
        a = p
        while a > 0 and env[a] > env[p] * 0.06 and p - a < int(0.12 * RATE):
            a -= 1
        before = env[max(0, a - int(0.05 * RATE)):max(1, a)].mean()
        ends = p
        stop = min(len(x), p + int(longest * RATE))
        while ends < stop and env[ends] > env[p] * 0.022:
            ends += 1
        later = [q for q in peaks if p < q < ends and env[q] > env[p] * 0.45]
        if later:
            ends = max(p + int(0.09 * RATE), later[0] - int(0.03 * RATE))
        if ends - a < int(0.05 * RATE):
            continue
        found.append((float(np.log(env[p] / (before + 1e-6))) + min(1.0, (ends - a) / RATE / longest), a, ends))
    found.sort(reverse=True)
    return [(a, b) for _, a, b in spread(found, most)]


def spread(found, most):
    kept = []
    for f in found:
        if all(f[2] <= k[1] or f[1] >= k[2] for k in kept):
            kept.append(f)
        if len(kept) >= most:
            break
    return kept


def bouts(x, most, longest):
    env = envelope(x, 0.05)
    n = min(len(x), int(longest * RATE))
    found = []
    for a in range(0, len(x) - n + 1, int(0.1 * RATE)):
        e = env[a:a + n]
        found.append((float(np.log(np.mean(e) + 1e-6) - 0.25 * np.log(np.max(e) / (np.mean(e) + 1e-9))) - 1.2 * float(e[0] + e[-1]) / (np.max(e) + 1e-9), a, a + n))
    found.sort(reverse=True)
    out = []
    for _, a, b in spread(found, most):
        lo = np.argmin(env[a:a + n // 5]) + a
        hi = b - n // 5 + np.argmin(env[b - n // 5:b])
        out.append((int(lo), int(hi)))
    return out


def phrases(x, most, longest):
    env = envelope(x, 0.05)
    loud = env > np.percentile(env, 97) * 0.07
    edges = np.flatnonzero(np.diff(np.concatenate([[0], loud.astype(int), [0]])))
    runs = [[int(a), int(b)] for a, b in zip(edges[::2], edges[1::2])]
    joined = []
    for r in runs:
        if joined and r[0] - joined[-1][1] < int(0.3 * RATE) and r[1] - joined[-1][0] < int(longest * RATE):
            joined[-1][1] = r[1]
        else:
            joined.append(r)
    pad = int(0.03 * RATE)
    found = [(float(np.log(env[a:b].max())) + 0.4 * min(1, (b - a) / RATE), max(0, a - pad), min(len(x), min(b, a + int(longest * RATE)) + pad)) for a, b in joined if b - a > int(0.16 * RATE)]
    found.sort(reverse=True)
    return [(a, b) for _, a, b in spread(found, most)]


def bed(x, longest):
    lap, n = int(1.5 * RATE), min(int(longest * RATE), len(x) - int(1.6 * RATE))
    env = envelope(x, 0.2)
    best = min(range(0, len(x) - n - lap, RATE // 4), key=lambda a: np.std(np.log(env[a:a + n + lap:200] + 1e-6)))
    y = x[best:best + n + lap].copy()
    ramp = np.sin(np.linspace(0, np.pi / 2, lap))
    y[:lap] = y[:lap] * ramp + y[n:n + lap] * np.cos(np.linspace(0, np.pi / 2, lap))
    return y[:n]


def levelled(y, loud):
    e = envelope(y, 0.1)
    y = y * loud / (np.max(e) + 1e-9)
    peak = np.max(np.abs(y))
    return np.where(np.abs(y) > 0.75, np.sign(y) * (0.75 + 0.2 * np.tanh((np.abs(y) - 0.75) / 0.2)), y) if peak > 0.75 else y


def one(job):
    name, c, raw = job
    kind, takes = c.get('kind', 'hits'), c.get('takes', 6)
    longest = c.get('longest', 0.6)
    out = []
    for s in c['from']:
        x = living_speech.decode(os.path.join(raw, s['file']), s.get('at', 0), s.get('seconds', 60))
        if len(x) < 2000:
            continue
        x = x / (np.max(np.abs(x)) + 1e-9)
        x = gated(x, c.get('floor', 70), 0 if kind == 'bed' else c.get('clean', 1.4))
        if s.get('pitch', 1.0) != 1.0:
            x = signal.resample(x, int(len(x) / s['pitch']))
        if c.get('dull'):
            x = signal.sosfiltfilt(signal.butter(1, c['dull'], 'lowpass', fs=RATE, output='sos'), x)
        many = max(1, round(takes / len(c['from'])))
        if kind == 'bed':
            out.append(bed(x, longest))
            continue
        for a, b in {'hits': hits, 'bouts': bouts, 'phrases': phrases}[kind](x, many, longest):
            out.append(faded(x[a:b], 0.002 if kind == 'hits' else 0.04, 0.03 if kind == 'hits' else 0.12))
    if kind == 'bed' and len(out) > 1:
        n = max(len(y) for y in out)
        out = [sum(np.resize(y / (np.sqrt(np.mean(y ** 2)) + 1e-9), n) * w for y, w in zip(out, c.get('share', [1.0] * len(out))))]
    return name, [levelled(y, c.get('loud', 0.22)) for y in out]


def main(plan, raw, out, *only):
    spec = json.load(open(plan, encoding='utf8'))
    jobs = [(n, c, raw) for n, c in spec['clips'].items() if not only or n in only]
    with ProcessPoolExecutor(4) as pool:
        made = dict(pool.map(one, jobs))
    banks, lines = {}, []
    for n, c, _ in jobs:
        rows = banks.setdefault(c.get('bank', 'common'), [])
        places = []
        for y in made[n]:
            at = sum(len(r) for r in rows)
            places.append(f'{at} {len(y)}')
            rows += [y, np.zeros(GAP)]
        lines.append(f"{n} {c.get('bank', 'common')} {'loop' if c.get('kind') == 'bed' else 'takes'} " + ' '.join(places))
        if not places:
            print(f'NOTHING found for {n}')
    os.makedirs(out, exist_ok=True)
    for name, rows in banks.items():
        y = np.concatenate(rows)
        soundfile.write(os.path.join(out, name + '.wav'), y, RATE, subtype='PCM_16')
        print(f'{name}: {len(y) / RATE:.1f} s')
    open(os.path.join(out, 'clips.txt'), 'w', newline='\n').write('\n'.join(lines) + '\n')


if __name__ == '__main__':
    main(*sys.argv[1:])
