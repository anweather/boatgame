# The syllables people talk nonsense with (-ears): from public-domain readings (docs/research/sound/living/living.json, "speech"), the quiet cleaned away, cut at the dips between syllables into runs of two to four as they were said, only voiced ones of a person's middle pitch kept, spread over their vowels, never two that stood beside each other; written as one bank a speaker with each run's place, its syllables and the moments the voice's folds shut (its pitch marks), which the game moves apart or together to say a line in its own melody (Sound/SpokenBits.cs).
import json
import os
import subprocess
import sys

import librosa
import numpy as np
import soundfile
from scipy import signal

RATE = 22050


def decode(path, start, seconds):
    cmd = ['ffmpeg', '-v', 'error', '-ss', str(start), '-t', str(seconds), '-i', path, '-ac', '1', '-ar', str(RATE), '-f', 'f32le', '-']
    return np.frombuffer(subprocess.run(cmd, check=True, capture_output=True).stdout, dtype=np.float32).astype(np.float64)


def cleaned(x):
    x = signal.sosfiltfilt(signal.butter(4, 65, 'highpass', fs=RATE, output='sos'), x)
    f, t, z = signal.stft(x, RATE, nperseg=1024, noverlap=768)
    power = np.abs(z)
    floor = np.percentile(power, 8, axis=1, keepdims=True)
    gain = np.clip(1.0 - (1.6 * floor / np.maximum(power, 1e-12)) ** 2, 0.03, 1.0)
    gain = signal.convolve2d(gain, np.ones((3, 3)) / 9, mode='same', boundary='symm')
    _, y = signal.istft(z * gain, RATE, nperseg=1024, noverlap=768)
    return y[:len(x)]


def loudness(x, hop):
    env = np.sqrt(signal.convolve(x ** 2, signal.windows.hann(int(0.024 * RATE)) / (0.012 * RATE), mode='same').clip(0))
    return env[::hop]


def marks(y, f0, hop):
    out, at = [], None
    n = len(y)
    voiced = np.where(~np.isnan(f0))[0]
    if len(voiced) < 4:
        return None
    def period(i):
        k = min(len(f0) - 1, max(0, int(round(i / hop))))
        k = voiced[np.argmin(np.abs(voiced - k))]
        return RATE / f0[k]
    low = signal.sosfiltfilt(signal.butter(2, 900, 'lowpass', fs=RATE, output='sos'), y)
    sign = 1 if np.max(low) > -np.min(low) else -1
    low = low * sign
    mid = int(np.argmax(low))
    out = [mid]
    for way in (1, -1):
        at = mid
        while True:
            p = period(at)
            want = at + way * p
            a, b = int(want - 0.18 * p), int(want + 0.18 * p)
            if a < 0 or b >= n:
                break
            at = a + int(np.argmax(low[a:b + 1]))
            out.append(at)
    return sorted(set(out))


def syllables(x, most, seed, loose=False):
    hop = 128
    f0, _, _ = librosa.pyin(x.astype(np.float32), fmin=60, fmax=420, sr=RATE, hop_length=hop, frame_length=1024)
    env = loudness(x, hop)[:len(f0)]
    db = 20 * np.log10(env + 1e-9)
    top = np.percentile(db, 96)
    dips = signal.argrelmin(signal.savgol_filter(db, 9, 2), order=6)[0]
    middle = np.nanmedian(f0)
    fits = []
    for a, b in zip(dips[:-1], dips[1:]):
        seconds, held = (b - a) * hop / RATE, f0[a:b]
        voiced = np.mean(~np.isnan(held))
        fits.append(0.08 <= seconds <= (0.42 if loose else 0.34) and voiced >= (0.34 if loose else 0.5) and db[a:b].max() > top - (22 if loose else 17) and abs(12 * np.log2(np.nanmedian(held) / middle)) < (7 if loose else 5))
    found = []
    for first in range(len(fits)):
        for count in (4, 3, 2):
            if first + count <= len(fits) and all(fits[first:first + count]):
                break
        else:
            continue
        cut = dips[first:first + count + 1]
        a, b = cut[0], cut[-1]
        held = f0[a:b]
        p = np.nanmedian(held)
        if np.nanmax(held) / np.nanmin(held) > (2.0 if loose else 1.7) or max(db[a], db[b]) > db[a:b].max() - (4 if loose else 6):
            continue
        i, j = a * hop, b * hop
        y = x[i:j].copy()
        fade = int(0.008 * RATE)
        y[:fade] *= np.linspace(0, 1, fade)
        y[-fade:] *= np.linspace(1, 0, fade)
        m = marks(y, f0[a:b], hop)
        if m is None or len(m) < 5:
            continue
        y = y / (np.sqrt(np.mean(y ** 2)) + 1e-9) * 0.12
        if np.max(np.abs(y)) > 0.85:
            continue
        shape = librosa.feature.mfcc(y=y.astype(np.float32), sr=RATE, n_mfcc=9, n_fft=512)[1:].mean(axis=1)
        found.append(dict(at=i, y=y, marks=m, shape=shape, hz=float(p), cuts=[(int(c) - int(a)) * hop for c in cut]))
    rng = np.random.default_rng(seed)
    kept = [found[int(rng.integers(len(found)))]]
    while len(kept) < min(most, len(found)):
        left = [f for f in found if all(abs(f['at'] - k['at']) > (0.3 if loose else 0.7) * RATE for k in kept)]
        if not left:
            break
        kept.append(max(left[:], key=lambda f: min(np.linalg.norm(f['shape'] - k['shape']) for k in kept) * (0.6 + 0.4 * rng.random())))
    return kept, float(middle), len(found)


def main(plan, raw, out, code):
    spec = json.load(open(plan, encoding='utf8'))
    rows, bank, at = [], [], 0
    for k, s in enumerate(spec['speech']):
        x = cleaned(decode(os.path.join(raw, s['file']), s['from'], s['seconds']))
        kept, middle, of = syllables(x, spec['syllables'], 2250 + k, s.get('loose', False))
        said = []
        for c in kept:
            said.append((at, len(c['y']), round(c['hz'], 1), c['marks'], c['cuts']))
            bank.append(c['y'])
            at += len(c['y'])
        rows.append((s['who'], middle, said))
        print(f"{s['who']}: {len(kept)} of {of} syllables, middle {middle:.0f} Hz, {sum(len(c['y']) for c in kept) / RATE:.1f} s")
    y = np.concatenate(bank)
    soundfile.write(os.path.join(out, 'speech.wav'), y, RATE, subtype='PCM_16')
    lines = []
    for who, middle, said in rows:
        lines.append(f'speaker {who} {middle:.1f}')
        for a, n, hz, m, cut in said:
            lines.append(f"{a} {n} {hz} {','.join(map(str, cut))} {m[0]} " + ' '.join(str(q - p) for p, q in zip(m[:-1], m[1:])))
    open(code, 'w', newline='\n').write('\n'.join(lines) + '\n')
    print(f'{len(y) / RATE:.1f} s in all')


if __name__ == '__main__':
    main(*sys.argv[1:5])
