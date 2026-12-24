# Draws what the way into the hollow sounds like: its strength low to high over the seconds, a row a minute, each leg named where it begins, the loudness of the left ear and the right as two lines. Usage: python3 tools/dark-by-ear/picture.py <way-in.wav> <way.json> <picture.png> [<first second> <last second> <seconds a row>]
import json
import sys

import matplotlib
matplotlib.use('Agg')
import matplotlib.pyplot as plt
import numpy as np
from scipy import signal
from scipy.io import wavfile

rate, data = wavfile.read(sys.argv[1])
data = data.astype(np.float32) / 32768
legs, at = [], 0
for leg in json.load(open(sys.argv[2]))['legs']:
    legs.append((at, leg['name']))
    at += leg['takes']
first, last, row = [float(v) for v in sys.argv[4:7]] if len(sys.argv) > 6 else (0, len(data) / rate, 60)
rows = int(np.ceil((last - first) / row))
figure, axes = plt.subplots(rows, 1, figsize=(19, 2.7 * rows))
for n, ax in enumerate(np.atleast_1d(axes)):
    a = first + n * row
    x = data[int(a * rate):int(min(last, a + row) * rate)]
    f, t, s = signal.stft(x.mean(axis=1), rate, nperseg=1024, noverlap=512)
    ax.pcolormesh(a + t[::2], f[1:], 20 * np.log10(np.abs(s[1:, ::2]) + 1e-7), vmin=-105, vmax=-40, cmap='magma', shading='nearest', rasterized=True)
    ax.set_yscale('log')
    ax.set_ylim(60, 14000)
    ax.set_xlim(a, a + row)
    other = ax.twinx()
    for side, colour in ((0, '#7fd4ff'), (1, '#b8f08a')):
        e = np.sqrt(np.convolve(x[:, side] ** 2, np.ones(1600) / 1600, 'same'))[::400]
        other.plot(a + np.arange(len(e)) * 400 / rate, 20 * np.log10(e + 1e-6), color=colour, lw=0.7)
    other.set_ylim(-85, 0)
    for begins, name in legs:
        if a <= begins < a + row:
            ax.axvline(begins, color='white', lw=0.4)
            ax.text(begins + 0.1, 9000, name, color='white', fontsize=7)
    ax.tick_params(labelsize=6)
    other.tick_params(labelsize=6)
plt.tight_layout(pad=0.4)
plt.savefig(sys.argv[3], dpi=72)
