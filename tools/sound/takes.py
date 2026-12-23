# The banks of the sea by ear cut from free recordings (-ears, SeaTakes): from docs/research/sound/the-sea-by-ear.json, each bank either pieces (long stretches cut at quiet moments, for the loops, as parts.py cuts them) or events (the separate sounds that stand out of a recording, each with the recording's own steady noise taken from under it, faded in and out, brought near one loudness and spread along the recording so no two are the same moment); written as an Ogg Vorbis for the game, a WAV for the core's renderer, each piece's length (SeaPieces.cs) and the makers' names (CREDITS.md). Usage: takes.py <spec> <repository> <recordings> <wav folder> [bank ...]
import json
import os
import sys
from concurrent.futures import ProcessPoolExecutor

import numpy as np
from scipy import signal

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import parts

RATE = parts.RATE


def shaped(x, src):
    speed = src.get('speed', 1.0)
    if speed != 1.0:
        x = signal.resample_poly(x, 100, int(round(100 * speed)))
    x = parts.floor_cut(x, src.get('floor_hz', 30.0))
    if src.get('top_hz'):
        x = signal.sosfiltfilt(signal.butter(src.get('top_order', 2), src['top_hz'], 'lowpass', fs=RATE, output='sos'), x)
    for lo, hi, db in src.get('bands', []):
        band = signal.sosfiltfilt(signal.butter(2, [lo, hi], 'bandpass', fs=RATE, output='sos'), x)
        x = x + band * (10 ** (db / 20) - 1)
    return x


def cleaned(x, share=20, most_db=18.0):
    f, t, s = signal.stft(x, RATE, nperseg=1024, noverlap=768)
    power = np.abs(s) ** 2
    floor = np.percentile(power, share, axis=1, keepdims=True) * 2.2
    gain = np.sqrt(np.maximum(1 - floor / np.maximum(power, 1e-16), 10 ** (-most_db / 10)))
    gain = signal.convolve2d(gain, np.ones((3, 3)) / 9, mode='same', boundary='symm')
    y = signal.istft(s * gain, RATE, nperseg=1024, noverlap=768)[1]
    return y[:len(x)]


def envelope(x, seconds=0.006):
    k = max(1, int(seconds * RATE))
    return np.sqrt(np.convolve(x ** 2, np.ones(k) / k, mode='same') + 1e-14)


def events(x, src):
    y = cleaned(x, src.get('noise_share', 20), src.get('clean_db', 18.0)) if src.get('clean', True) else x
    band = src.get('heard_hz')
    probe = signal.sosfiltfilt(signal.butter(2, band, 'bandpass', fs=RATE, output='sos'), y) if band else y
    env = envelope(probe, src.get('smooth_s', 0.02))
    least, most = int(src.get('least_s', 0.12) * RATE), int(src.get('most_s', 1.2) * RATE)
    before = int(src.get('before_s', 0.012) * RATE)
    peaks, _ = signal.find_peaks(env, distance=int(src.get('apart_s', 0.35) * RATE))
    found = []
    down = 10 ** (-src.get('down_db', 24.0) / 20)
    for p in peaks:
        a = p
        while a > 0 and env[a] > env[p] * src.get('rise', 0.15) and p - a < int(src.get('rise_s', 0.25) * RATE):
            a -= 1
        b = p
        low = p
        while b < len(env) - 1 and b - a < most:
            b += 1
            if env[b] < env[low]:
                low = b
            if env[b] < env[p] * down or env[b] > max(env[low] * 4, env[p] * 0.5) and b - p > least and b - low > int(0.02 * RATE):
                break
        b = min(b, low + int(0.03 * RATE)) if env[b] > env[p] * down else b
        if b - a < least or a < before:
            continue
        clear = env[p] / (np.median(env[max(0, a - int(0.15 * RATE)):a]) + 1e-9)
        found.append((env[p], clear, a - before, b))
    if not found:
        return []
    loud = np.array([f[0] for f in found])
    lo, hi = np.percentile(loud, src.get('from_pct', 50)), np.percentile(loud, src.get('to_pct', 100))
    found = [f for f in found if lo <= f[0] <= hi * 1.0001]
    want = src.get('count', 6)
    apart, end = [], -1
    for f in sorted(found, key=lambda f: f[2]):
        if f[2] >= end:
            apart.append(f)
            end = f[3]
    found = sorted(apart, key=lambda f: -f[1])
    found = sorted(found[:max(want * 2, want)], key=lambda f: f[2])
    if len(found) > want:
        found = [found[i] for i in np.linspace(0, len(found) - 1, want).round().astype(int)]
    return [y[a:b] for _, _, a, b in found]


def closed(y, src):
    y = y - np.mean(y)
    n, i = len(y), int(src.get('fade_in_s', 0.004) * RATE)
    o = min(int(src.get('fade_out_s', 0.12) * RATE), n // 2)
    y[:i] *= np.sin(0.5 * np.pi * np.arange(i) / max(i, 1)) ** 2
    y[n - o:] *= np.cos(0.5 * np.pi * np.arange(o) / o) ** 2
    return y


def loudness(y):
    f, p = signal.welch(y, RATE, nperseg=min(2048, len(y)))
    a = (12194 ** 2 * f ** 4) / ((f ** 2 + 20.6 ** 2) * np.sqrt((f ** 2 + 107.7 ** 2) * (f ** 2 + 737.9 ** 2)) * (f ** 2 + 12194 ** 2)) * 1.2589
    k = max(1, len(envelope(y)) // max(1, int(0.05 * RATE)))
    hot = np.sqrt(np.mean(np.sort(y ** 2)[-max(1, int(0.12 * RATE)):]))
    share = np.sum(p * a ** 2) / (np.sum(p) + 1e-20)
    return hot * share ** 0.25


def evened(takes, rms, keeps=0.35):
    each = np.array([loudness(t) for t in takes])
    middle = np.exp(np.mean(np.log(each)))
    out = [t * rms / middle * (middle / e) ** (1 - keeps) for t, e in zip(takes, each)]
    return [t * min(1.0, 0.97 / np.max(np.abs(t))) for t in out]


def bank(args):
    name, plan, raw = args
    made = []
    for src in plan['sources']:
        x = parts.decode(os.path.join(raw, src['file']), src.get('from', 0.0), src.get('seconds'))
        x = shaped(x, src)
        x = x / (np.sqrt(np.mean(x ** 2)) or 1) * 0.1 * src.get('gain', 1.0)
        if plan['kind'] == 'events':
            made += [closed(y, src) for y in events(x, src)]
            continue
        if src.get('clean'):
            x = cleaned(x, src.get('noise_share', 10), src.get('clean_db', 10.0))
        kept = [(a, b) for a, b in parts.cuts(x, src.get('piece_s', 8.0)) if parts.screened(x[a:b], src.get('most_tonal', 40.0), src.get('most_crest', 24.0))[0]]
        most = src.get('count', 6)
        if len(kept) > most:
            kept = [kept[i] for i in np.linspace(0, len(kept) - 1, most).round().astype(int)]
        made += [x[a:b] * (0.1 / np.sqrt(np.mean(x[a:b] ** 2))) ** src.get('evens', 0.6) for a, b in kept]
    if plan['kind'] == 'events':
        made = evened(made, plan.get('rms', 0.2), plan.get('keeps', 0.35))
    return name, made


def pieces_cs(lengths):
    lines = ['// Each bank of the sea by ear\'s pieces, their lengths in samples at 22050 a second in the order the bank lays them (-ears), written by tools/sound/takes.py from docs/research/sound/the-sea-by-ear.json: do not edit by hand.',
             'public static partial class SeaTakes', '{']
    for name, ls in lengths.items():
        lines += ['    static readonly int[] %sPieces = { %s };' % (name.capitalize(), ', '.join(map(str, ls))), '']
    lines[-1] = '}'
    return '\n'.join(lines) + '\n'


def credits(spec):
    lines = ['# The recordings the sea by ear is cut from (-ears, D58)', '',
             'Every one is under CC0 1.0: no credit is owed, and it is given gladly. Each bank (`<name>.ogg` beside this file) is',
             'cut from the recordings named under it by `python3 tools/sound/takes.py` from `docs/research/sound/the-sea-by-ear.json`.', '']
    for name, plan in spec['banks'].items():
        lines += ['## ' + name, '']
        for page, by, title in dict.fromkeys((s['page'], s['by'], s['title']) for s in plan['sources']):
            lines.append('- "%s" by %s, %s (CC0 1.0)' % (title, by, page))
        lines.append('')
    return '\n'.join(lines)


def main(argv):
    spec = json.load(open(argv[0], encoding='utf-8'))
    root, raw, wavs, only = argv[1], argv[2], argv[3], argv[4:]
    oggs = os.path.join(root, spec['bank_folder'])
    kept = os.path.join(wavs, 'takes.json')
    lengths = json.load(open(kept)) if os.path.exists(kept) else {}
    with ProcessPoolExecutor(4) as pool:
        for name, made in pool.map(bank, [(n, p, raw) for n, p in spec['banks'].items() if not only or n in only]):
            size, n = parts.write(name, made + [np.zeros(RATE // 10)], oggs, wavs, spec['banks'][name].get('quality', spec.get('quality', 3)))
            lengths[name] = [len(m) for m in made]
            print('%-9s %2d pieces %5.1f s %4.0f KB  %s' % (name, len(made), n / RATE, size / 1024, ' '.join('%.2f' % (len(m) / RATE) for m in made)))
    os.makedirs(wavs, exist_ok=True)
    json.dump(lengths, open(kept, 'w'))
    open(os.path.join(root, spec['pieces_file']), 'w', encoding='utf-8', newline='\n').write(pieces_cs({n: lengths[n] for n in spec['banks'] if n in lengths}))
    open(os.path.join(oggs, 'CREDITS.md'), 'w', encoding='utf-8', newline='\n').write(credits(spec))
    print('banks %.2f MB' % (sum(os.path.getsize(os.path.join(oggs, f)) for f in os.listdir(oggs) if f.endswith('.ogg')) / 1e6))
    return 0


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))
