# Says how loud each leg of the way down is and draws it (brief 336): all of it, as an ear weighs it (A), its quietest and loudest second, low, middle, high and very high, how alike the two ears are, the highest peak; the picture is a row a minute, low to high over the seconds, each leg named, each ear's loudness a line. Usage: python3 tools/deep-by-ear/measure.py <way.wav> [<picture.png> [<first second> <last second> <seconds a row>]] [--json <file>]
import json
import os
import sys

import numpy as np
from scipy import signal
from scipy.fft import irfft, next_fast_len, rfft
from scipy.io import wavfile
from scipy.ndimage import uniform_filter1d

args = sys.argv[1:]
keep = args.pop(args.index('--json') + 1) if '--json' in args else None
if keep:
    args.remove('--json')
rate, data = wavfile.read(args[0])
data = data.astype(np.float32) / 32768
legs, at = [], 0
for leg in json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'score.json')))['legs']:
    legs.append((at, at + leg['takes'], leg['name']))
    at += leg['takes']


def db(v):
    return 10 * np.log10(np.maximum(v, 1e-12))


def weighed(x):
    n = next_fast_len(len(x))
    f = np.fft.rfftfreq(n, 1 / rate)
    a = 12194 ** 2 * f ** 4 / ((f ** 2 + 20.6 ** 2) * np.sqrt((f ** 2 + 107.7 ** 2) * (f ** 2 + 737.9 ** 2)) * (f ** 2 + 12194 ** 2) + 1e-20) * 1.2589
    return irfft(rfft(x, n) * a, n)[:len(x)]


mid = data.mean(axis=1)
heard = weighed(mid)
second = np.array([np.mean(heard[i * rate:(i + 1) * rate] ** 2) for i in range(len(mid) // rate)])
rows = []
for a, b, name in legs:
    x = mid[int(a * rate):int(b * rate)]
    if len(x) < rate:
        continue
    f, p = signal.welch(x, rate, nperseg=4096)
    step = f[1]
    band = [float(db(np.sum(p[(f >= lo) & (f < hi)]) * step)) for lo, hi in ((30, 250), (250, 1000), (1000, 4000), (4000, 15000))]
    l, r = data[int(a * rate):int(b * rate)].T
    s = second[int(a):int(b)]
    row = dict(leg=name, begins=a, all=float(db(np.mean(x ** 2))), heard=float(db(np.mean(heard[int(a * rate):int(b * rate)] ** 2))), quietest=float(db(s.min())), loudest=float(db(s.max())), bands=band, alike=float(np.sum(l * r) / np.sqrt(np.sum(l * l) * np.sum(r * r) + 1e-12)), peak=float(20 * np.log10(np.abs(data[int(a * rate):int(b * rate)]).max() + 1e-9)))
    rows.append(row)
    print(f"{a:5.0f} {name:30s} all {row['all']:6.1f}  heard {row['heard']:6.1f} ({row['quietest']:.0f} to {row['loudest']:.0f})  bands {' '.join('%4.0f' % v for v in band)}  ears alike {row['alike']:.2f}  peak {row['peak']:.0f}")
if keep:
    json.dump([{k: ([round(x, 1) for x in v] if isinstance(v, list) else round(v, 2) if isinstance(v, float) else v) for k, v in r.items()} for r in rows], open(keep, 'w'), indent=1)
if len(args) > 1:
    import matplotlib
    matplotlib.use('Agg')
    import matplotlib.pyplot as plt
    first, last, row = [float(v) for v in args[2:5]] if len(args) > 4 else (0, len(mid) / rate, 60)
    count = int(np.ceil((last - first) / row))
    figure, axes = plt.subplots(count, 1, figsize=(19, 2.6 * count))
    for n, ax in enumerate(np.atleast_1d(axes)):
        a = first + n * row
        x = data[int(a * rate):int(min(last, a + row) * rate)]
        f, t, s = signal.stft(x.mean(axis=1), rate, nperseg=2048, noverlap=1536)
        k = max(1, len(t) // 1800)
        ax.pcolormesh(a + t[::k], f[1:], 20 * np.log10(np.abs(s[1:, ::k]) + 1e-7), vmin=-105, vmax=-42, cmap='magma', shading='nearest', rasterized=True)
        ax.set_yscale('log')
        ax.set_ylim(40, 14000)
        ax.set_xlim(a, a + row)
        other = ax.twinx()
        for side, colour in ((0, '#7fd4ff'), (1, '#b8f08a')):
            w = weighed(x[:, side])
            e = np.sqrt(np.maximum(uniform_filter1d(w ** 2, rate // 8), 0))[::rate // 80]
            other.plot(a + np.arange(len(e)) * (rate // 80) / rate, 20 * np.log10(e + 1e-6), color=colour, lw=0.7)
        other.set_ylim(-85, 0)
        for begins, _, name in legs:
            if a <= begins < a + row:
                ax.axvline(begins, color='white', lw=0.5)
                ax.text(begins + row / 400, 9000, name, color='white', fontsize=8)
        ax.tick_params(labelsize=6)
        other.tick_params(labelsize=6)
    plt.tight_layout(pad=0.4)
    plt.savefig(args[1], dpi=72)
