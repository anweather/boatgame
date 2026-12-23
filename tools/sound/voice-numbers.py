# Does a hummed or sung voice move as a person's does (#1628)? Each WAV's voice measured without its words: how much of its energy sits where, how its harmonics fall, how far its pitch strays inside a held note (slow drift, quick roughness, a tremble's speed and width), how long a slide from one note to the next takes, how its loudness swells inside a note, how much breath is in it. Given folders of real recordings as well, their middle half (from a quarter to three quarters) is printed beside, and a value outside their tenth and ninetieth is marked. Usage: python3 tools/sound/voice-numbers.py ours.wav [...] [--real folder] [--most n] [--picture out.png].
import glob
import os
import sys
from multiprocessing import Pool

import numpy as np
from scipy import signal

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from picture import RATE, read

HOP, FRAME = 128, 1024
NAMES = ['under 500 Hz %', '500-1k %', '1k-2k %', '2k-5k %', '2nd over 1st dB', '3rd over 1st dB', 'drift cents', 'roughness cents', 'tremble Hz', 'tremble cents', 'slide ms', 'swell dB', 'shimmer dB', 'breath dB under']


def pitch(x):
    n = (len(x) - 2 * FRAME) // HOP
    if n < 10:
        return np.zeros(0), np.zeros(0)
    frames = np.lib.stride_tricks.sliding_window_view(x, 2 * FRAME)[::HOP][:n] * np.hanning(2 * FRAME)
    spec = np.abs(np.fft.rfft(frames, 4 * FRAME)) ** 2
    auto = np.fft.irfft(spec)[:, : FRAME]
    window = np.fft.irfft(np.abs(np.fft.rfft(np.hanning(2 * FRAME), 4 * FRAME)) ** 2)[: FRAME]
    auto = auto / np.maximum(auto[:, :1], 1e-12) / (window / window[0])
    low, high = int(RATE / 700), int(RATE / 75)
    cut = auto[:, low:high]
    best = cut.max(axis=1)
    near = cut >= (best * 0.9)[:, None]
    peak = np.zeros_like(near)
    peak[:, 1:-1] = near[:, 1:-1] & (cut[:, 1:-1] >= cut[:, :-2]) & (cut[:, 1:-1] >= cut[:, 2:])
    lag = np.where(peak.any(axis=1), peak.argmax(axis=1), cut.argmax(axis=1)) + low
    i = np.arange(n)
    a, b, c = auto[i, lag - 1], auto[i, lag], auto[i, np.minimum(lag + 1, FRAME - 1)]
    lag = lag + 0.5 * (a - c) / np.where(np.abs(a - 2 * b + c) < 1e-9, 1e-9, a - 2 * b + c)
    return RATE / lag, best


def measure(path, seconds=40.0):
    x = read(path, seconds)
    x = x / max(1e-9, np.abs(x).max())
    f0, sure = pitch(x)
    if len(f0) < 50:
        return None
    n = len(f0)
    loud = 20 * np.log10(np.sqrt(np.convolve(x ** 2, np.ones(512) / 512, 'same'))[FRAME: FRAME + n * HOP: HOP][:n] + 1e-6)
    good = (sure > 0.85) & (loud > np.quantile(loud, 0.9) - 22)
    st = 12 * np.log2(np.maximum(f0, 1.0) / 100.0)
    smooth = signal.medfilt(st, 9)
    step = HOP / RATE
    notes, start = [], None
    wide = int(0.06 / step)
    for i in range(n + 1):
        still = i < n and good[i] and (start is None or abs(smooth[i] - np.median(smooth[max(start, i - 30): i + 1])) < 0.7)
        if still and start is None:
            start = i
        elif not still and start is not None:
            if (i - start) * step > 0.18:
                notes.append((start, i))
            start = i if i < n and good[i] else None
    if len(notes) < 4:
        return None
    drift, rough, hz, width, swell, shimmer = [], [], [], [], [], []
    for a, b in notes:
        a, b = a + wide, b - wide
        if (b - a) * step < 0.2:
            continue
        s = st[a:b] - np.median(st[a:b])
        s = np.clip(s, -1, 1)
        k = max(3, int(0.12 / step) | 1)
        slow = np.convolve(np.pad(s, k // 2, 'edge'), np.ones(k) / k, 'valid')
        fine = np.convolve(np.pad(s, 2, 'edge'), np.ones(5) / 5, 'valid')
        drift.append(100 * slow.std())
        rough.append(100 * (s - fine).std())
        l = loud[a:b]
        swell.append(np.quantile(l, 0.95) - np.quantile(l, 0.05))
        shimmer.append((l - signal.medfilt(l, 5)).std() if len(l) > 5 else 0)
        if (b - a) * step > 0.6:
            d = signal.detrend(s) * np.hanning(b - a)
            p = np.abs(np.fft.rfft(d, 4096)) ** 2
            f = np.fft.rfftfreq(4096, step)
            band = (f > 3) & (f < 9)
            hz.append(f[band][p[band].argmax()])
            width.append(100 * np.sqrt(2) * np.sqrt(p[band].sum() / max(p[(f > 0.5)].sum(), 1e-12)) * s.std())
    slides = []
    for (a, b), (c, d) in zip(notes, notes[1:]):
        if c - b > 0.25 / step:
            continue
        p, q = np.median(smooth[a:b]), np.median(smooth[c:d])
        if abs(q - p) < 1.5 or abs(q - p) > 9:
            continue
        run = (smooth[max(0, b - 40): c + 40] - p) / (q - p)
        up = np.nonzero(run > 0.15)[0]
        done = np.nonzero(run > 0.85)[0]
        if len(up) and len(done):
            slides.append(max(0, done[0] - up[0]) * step * 1000)
    inside = np.zeros(n, bool)
    for a, b in notes:
        inside[a:b] = True
    at = np.nonzero(inside)[0]
    frames = np.stack([x[i * HOP: i * HOP + 2 * FRAME] for i in at[:: 4]]) * np.hanning(2 * FRAME)
    spec = np.abs(np.fft.rfft(frames)) ** 2
    f = np.fft.rfftfreq(2 * FRAME, 1 / RATE)
    total = spec[:, (f > 70) & (f < 8000)].sum()
    share = [100 * spec[:, (f >= lo) & (f < hi)].sum() / total for lo, hi in ((70, 500), (500, 1000), (1000, 2000), (2000, 5000))]
    base = f0[at[::4]]
    def tall(k):
        c = np.rint(base * k / f[1]).astype(int).clip(2, spec.shape[1] - 3)
        return np.max([spec[np.arange(len(c)), c + o] for o in (-2, -1, 0, 1, 2)], axis=0)
    first = tall(1)
    breath = 10 * np.log10(np.median((1 - np.clip(sure[at], 0, 0.9999)) / np.clip(sure[at], 0.01, 1)))
    med = lambda v: float(np.median(v)) if len(v) else float('nan')
    return share + [med(10 * np.log10(tall(2) / first)), med(10 * np.log10(tall(3) / first)), med(drift), med(rough), med(hz), med(width), med(slides), med(swell), med(shimmer), breath]


def safe(path):
    try:
        return measure(path)
    except Exception as wrong:
        print(path, wrong)
        return None


def main(argv):
    real, most, ours, i = None, 1000, [], 0
    while i < len(argv):
        if argv[i] == '--real':
            real, i = argv[i + 1], i + 1
        elif argv[i] == '--most':
            most, i = int(argv[i + 1]), i + 1
        else:
            ours.append(argv[i])
        i += 1
    with Pool() as pool:
        found = pool.map(safe, ours)
        known = [r for r in pool.map(safe, sorted(glob.glob(real + '/**/*.wav', recursive=True))[:most]) if r] if real else []
    known = np.array(known) if known else None
    print('\t'.join(['measure'] + [os.path.basename(p)[:22] for p in ours] + (['real (%d): a quarter, middle, three quarters' % len(known)] if real else [])))
    for k, name in enumerate(NAMES):
        row = [name]
        for r in found:
            mark = ''
            if r and known is not None and not np.nanquantile(known[:, k], 0.1) <= r[k] <= np.nanquantile(known[:, k], 0.9):
                mark = ' *'
            row.append(f'{r[k]:.1f}{mark}' if r else '-')
        if known is not None:
            row.append(' '.join(f'{v:.1f}' for v in np.nanquantile(known[:, k], (0.25, 0.5, 0.75))))
        print('\t'.join(row))


if __name__ == '__main__':
    main(sys.argv[1:])
