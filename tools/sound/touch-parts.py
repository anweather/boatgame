# The pieces hands and feet are heard by, cut from free recordings (223): each source read, its rumble and its steady hiss taken down, its single footfalls, knocks or rubs found, the untypical left out (a bird, a word, a slip), the rest picked as far apart as they come, each levelled and laid end to end in one bank with a little silence between; and the table of where each lies and where a footfall's heel ends (TouchPieces.cs), and the credits.
import json
import os
import subprocess
import sys

import numpy as np
from scipy import signal

RATE = 22050
HOP = 44
QUIET = int(0.03 * RATE)
LEVEL = 0.16
LEAST_OVER = 22
LONGEST = {'step': 0.55, 'hit': 0.45, 'rub': 0.9}
APART = {'step': 0.36, 'hit': 0.16, 'rub': 0.5}


def decode(path):
    raw = subprocess.run(['ffmpeg', '-v', 'error', '-t', '100', '-i', path, '-ac', '1', '-ar', str(RATE), '-f', 'f32le', '-'], check=True, capture_output=True).stdout
    return np.frombuffer(raw, np.float32).astype(float)


def cleaned(x, low):
    x = signal.sosfiltfilt(signal.butter(3, low, 'highpass', fs=RATE, output='sos'), x)
    _, _, s = signal.stft(x, RATE, nperseg=512, noverlap=384)
    a = np.abs(s)
    hiss = np.percentile(a, 12, axis=1, keepdims=True) * 1.6
    keep = np.clip(1.0 - (hiss / (a + 1e-12)) ** 2, 0.03, 1.0)
    keep = signal.convolve2d(keep, np.ones((3, 3)) / 9.0, mode='same', boundary='symm')
    _, y = signal.istft(s * np.sqrt(keep), RATE, nperseg=512, noverlap=384)
    return y[:len(x)]


def loudness(x, ms):
    n = len(x) // HOP
    e = np.sqrt(np.mean(x[:n * HOP].reshape(n, HOP) ** 2, axis=1))
    w = max(1, int(ms / 1000 * RATE / HOP))
    return 20 * np.log10(np.convolve(e, np.hanning(w + 2)[1:-1] / np.sum(np.hanning(w + 2)), 'same') + 1e-7)


def found(x, cut, longest):
    slow = loudness(x, 60 if cut != 'hit' else 16)
    fast = loudness(x, 8)
    floor, top = np.percentile(slow, 20), np.percentile(slow, 99)
    peaks, _ = signal.find_peaks(slow, height=floor + max(8, 0.45 * (top - floor)), distance=max(1, int(APART[cut] * RATE / HOP)), prominence=5)
    down = {'step': 26, 'hit': 34, 'rub': 16}[cut]
    out = []
    for p in peaks:
        level = np.max(fast[max(0, p - 10):p + 10])
        a = p
        back = int({'step': 0.16, 'hit': 0.03, 'rub': 0.7 * longest}[cut] * RATE / HOP)
        while a > 0 and a > p - back and fast[a - 1] > level - down and fast[a - 1] > floor + 2:
            a -= 1
        b = p
        while b < len(fast) - 1 and b < a + longest * RATE / HOP and slow[b] > max(level - down - 6, floor + 1.5):
            b += 1
        after = peaks[peaks > p]
        if len(after) and cut != 'rub':
            b = min(b, after[0] - int(0.03 * RATE / HOP))
        if (b - a) * HOP > {'step': 0.09, 'hit': 0.03, 'rub': 0.25}[cut] * RATE:
            out.append((a * HOP, b * HOP, level - floor))
    return out


def shape(y):
    f, p = signal.welch(y, RATE, nperseg=min(512, len(y)), nfft=512)
    edges = [40, 90, 180, 360, 700, 1400, 2800, 5600, 11025]
    v = np.array([10 * np.log10(np.sum(p[(f >= lo) & (f < hi)]) + 1e-12) for lo, hi in zip(edges[:-1], edges[1:])])
    v = np.maximum(v - np.max(v), -45)
    return np.append(v / 6, [np.log2(len(y) / RATE) * 2])


def voiced(y):
    n, best = int(0.04 * RATE), 0
    top = np.sqrt(np.max(np.convolve(y ** 2, np.ones(n) / n, 'valid'))) if len(y) > n else 1.0
    run = 0
    for a in range(0, len(y) - n, n // 2):
        w = y[a:a + n] * np.hanning(n)
        if np.sqrt(np.mean(y[a:a + n] ** 2)) < 0.15 * top:
            run = 0
            continue
        r = np.fft.irfft(np.abs(np.fft.rfft(w, 2 * n)) ** 2)[:n]
        lags = r[int(RATE / 380):int(RATE / 85)] / (r[0] + 1e-12)
        run = run + 1 if np.max(lags) > 0.62 else 0
        best = max(best, run)
    return best >= 5


def heel_ends(y):
    e = loudness(y, 14)
    lo, hi = int(0.05 * RATE / HOP), int(0.3 * RATE / HOP)
    best, at = 0.0, int(0.45 * len(e))
    top = np.argmax(e[:max(3, int(0.12 * RATE / HOP))])
    for k in range(max(lo, top + 6), min(hi, len(e) - 8)):
        dip = min(np.max(e[top:k]), np.max(e[k:])) - e[k]
        if np.max(e[k:]) > e[top] - 18 and dip > best:
            best, at = dip, k
    return at * HOP, best


def picked(cands, keep):
    if len(cands) <= keep:
        return cands
    v = np.array([c['shape'] for c in cands])
    off = np.sqrt(np.mean((v - np.median(v, axis=0)) ** 2, axis=1)) - 0.02 * np.array([min(c['over'], 40) for c in cands])
    order = np.argsort(off)
    pool = order[:max(keep, int(0.6 * len(cands)))]
    chosen = [pool[0]]
    while len(chosen) < keep:
        near = np.min([np.sqrt(np.mean((v[pool] - v[c]) ** 2, axis=1)) for c in chosen], axis=0)
        near[np.isin(pool, chosen)] = -1
        chosen.append(pool[int(np.argmax(near))])
    return [cands[i] for i in sorted(chosen)]


def finished(y, cut):
    n = len(y)
    into, out = int((0.002 if cut == 'hit' else 0.006) * RATE), int(min(0.3 * n, (0.12 if cut == 'rub' else 0.05) * RATE))
    if cut == 'rub':
        into = int(min(0.25 * n, 0.08 * RATE))
    y = y.copy()
    y[:into] *= np.sin(0.5 * np.pi * np.arange(into) / into) ** 2
    y[n - out:] *= np.cos(0.5 * np.pi * np.arange(out) / out) ** 2
    w = int(0.05 * RATE)
    power = np.convolve(np.pad(y, w) ** 2, np.ones(w) / w, 'same')
    y *= LEVEL / np.sqrt(np.max(power))
    return y * min(1.0, 0.97 / np.max(np.abs(y)))


def cut_set(raw, spec):
    cut, longest = spec['cut'], spec.get('longest', LONGEST[spec['cut']])
    kept = []
    share = spec['keep'] / len(spec['from'])
    for i, source in enumerate(spec['from']):
        x = cleaned(decode(os.path.join(raw, source + '.mp3')), spec['low'])
        cands = [dict(y=x[a:b], over=over, shape=shape(x[a:b]), source=source, at=a / RATE) for a, b, over in found(x, cut, longest) if b - a > 200 and not (cut == 'step' and not spec.get('rings') and voiced(x[a:b]))]
        loud = [c for c in cands if c['over'] >= spec.get('over', LEAST_OVER)]
        cands = loud if len(loud) >= 3 else cands
        want = min(int(round(share * (i + 1))) + (0 if i else spec.get('more', 0)) - len(kept), len(cands)) if i < len(spec['from']) - 1 else spec['keep'] - len(kept)
        kept += picked(cands, max(want, 0)) if want > 0 else []
    for k in kept:
        k['y'] = finished(k['y'], cut)
        k['heel'], k['dip'] = heel_ends(k['y']) if cut == 'step' else (len(k['y']), 0.0)
    return kept


def table(sets):
    lines = ['// Where each piece of what hands and feet touch lies in its bank (SoundParts/touch), in samples at 22050 a second (223): where it starts, how long it is, and where a footfall\'s heel ends; written by tools/sound/touch-parts.py from docs/research/sound/223-touch.json: do not edit by hand.',
             'public enum TouchSet { ' + ', '.join(sets) + ' }', '', 'public static class TouchPieces', '{', '    public static readonly int[][] All =', '    {']
    at = QUIET
    for name, kept in sets.items():
        row = []
        for k in kept:
            row += [at, len(k['y']), k['heel']]
            at += len(k['y']) + QUIET
        lines.append('        new[] { ' + ', '.join(str(int(v)) for v in row) + ' },')
    return '\n'.join(lines + ['    };', '', '    public const int Length = %d;' % at, '}']) + '\n'


def credit(spec, meta):
    lines = ['# The recordings what hands and feet touch is cut from (223, D58)', '', 'Every one is under CC0 1.0: no credit is owed, and it is given gladly. `touch.ogg` beside this file is cut from them by',
             '`tools/sound/touch-parts.py` (the list: `docs/research/sound/223-touch.json`).', '']
    for name, s in spec['sets'].items():
        lines += ['## ' + name, ''] + ['- "%s" by %s, %s (CC0 1.0)' % (meta[i]['title'], meta[i]['by'], meta[i]['page']) for i in s['from']] + ['']
    return '\n'.join(lines)


def main(argv):
    root, raw, out = argv[0], argv[1], argv[2]
    spec = json.load(open(os.path.join(root, 'docs/research/sound/223-touch.json'), encoding='utf-8'))
    meta = spec['sources']
    for name, s in spec['sets'].items():
        for i in s['from']:
            if meta.get(i, {}).get('licence') != 'CC0 1.0':
                raise SystemExit('%s: %s is not known to be CC0' % (name, i))
    from concurrent.futures import ProcessPoolExecutor
    with ProcessPoolExecutor(4) as many:
        sets = dict(zip(spec['sets'], many.map(cut_set, [raw] * len(spec['sets']), spec['sets'].values())))
    bank = [np.zeros(QUIET)]
    for name, kept in sets.items():
        for k in kept:
            bank += [k['y'], np.zeros(QUIET)]
        print('%-10s %2d  %s' % (name, len(kept), ' '.join('%s@%.1f/%.2fs%s' % (k['source'], k['at'], len(k['y']) / RATE, '*' if k['dip'] > 4 else '') for k in kept)))
    bank = np.concatenate(bank)
    os.makedirs(out, exist_ok=True)
    pcm = np.clip(bank * 32767, -32767, 32767).astype('<i2').tobytes()
    ogg = os.path.join(root, spec['bank'])
    form = ['-f', 's16le', '-ar', str(RATE), '-ac', '1', '-i', '-']
    subprocess.run(['ffmpeg', '-v', 'error', '-y'] + form + ['-c:a', 'libvorbis', '-q:a', str(spec['quality']), '-map_metadata', '-1', ogg], input=pcm, check=True)
    subprocess.run(['ffmpeg', '-v', 'error', '-y', '-i', ogg, '-c:a', 'pcm_s16le', '-ar', str(RATE), '-ac', '1', os.path.join(out, 'touch.wav')], check=True)
    open(os.path.join(root, spec['table']), 'w', encoding='utf-8', newline='\n').write(table(sets))
    open(os.path.join(root, spec['credits']), 'w', encoding='utf-8', newline='\n').write(credit(spec, meta))
    print('%.1f s, %.0f KB' % (len(bank) / RATE, os.path.getsize(ogg) / 1024))


if __name__ == '__main__':
    main(sys.argv[1:])
