# What masks what in the deep (brief 336): plays a place without a sound and then with it (listen.mjs) and says by how much it stands over the rest in its best third of an octave, as heard (dB; under about 0 it is lost, over 6 it is plain); and draws the reef's crackle as the page has it beside real reefs. Usage: python3 tools/deep-by-ear/masks.py <folder> [<real reef recording> ...]
import json
import os
import subprocess
import sys
from concurrent.futures import ThreadPoolExecutor

import numpy as np
from scipy import signal
from scipy.io import wavfile

here, folder = os.path.dirname(os.path.abspath(__file__)), sys.argv[1]
os.makedirs(folder, exist_ok=True)
Street = dict(depth=44, hour=18, reef=24)
Hum = lambda metres, clip='hum-greeting-4', reach=7: [dict(key='h', clip=clip, metres=metres, side=0.2, reach=reach)]
Asked = [
    ('a greeting at 4 m, deep street', Street, dict(hums=Hum(4))), ('a greeting at 10 m, deep street', Street, dict(hums=Hum(10))), ('a greeting at 25 m, deep street', Street, dict(hums=Hum(25))),
    ('a greeting at 4 m, on the top at noon', dict(depth=8, hour=12), dict(hums=Hum(4))), ('a greeting at 4 m, in the current', dict(Street, run=0.9), dict(hums=Hum(4))),
    ('the first hum, 13 m off', dict(depth=36, hour=18, reef=26), dict(hums=Hum(13, 'hum-alone', 8))),
    ('fish biting, 7 m, on the top', dict(depth=8, hour=18), dict(pens=dict(metres=7, side=0.3))), ('fish biting, 40 m, over the edge', dict(depth=22, hour=18, reef=14), dict(pens=dict(metres=40, side=0.3))),
    ('rain, 2 m down, over the reef', dict(depth=2, hour=12), dict(rain=0.8)), ('rain, 44 m down', Street, dict(rain=0.8)),
    ('joy under the floor of the bell', dict(Street, dry='lower'), dict(hums=Hum(5, 'hum-joy'))),
]


def played(job):
    name, place, seconds = job
    to = os.path.join(folder, name + '.wav')
    subprocess.run(['node', os.path.join(here, 'listen.mjs'), to, json.dumps(place), str(seconds)], check=True, capture_output=True)
    rate, x = wavfile.read(to)
    return rate, x.astype(np.float64).mean(axis=1) / 32768


def thirds(x, rate):
    f, t, s = signal.stft(x[rate * 2:], rate, nperseg=4096, noverlap=2048)
    p = np.abs(s) ** 2
    mids = 100 * 2 ** (np.arange(0, 22) / 3)
    return mids, np.array([p[(f >= m * 0.89) & (f < m * 1.122)].sum(axis=0) for m in mids])


jobs = [(f'{k}-{w}', place if w == 'bare' else {**place, **more}, 14) for k, (_, place, more) in enumerate(Asked) for w in ('bare', 'with')] + [('reef-dusk', dict(depth=8, hour=18.5), 20), ('reef-noon', dict(depth=8, hour=12), 20), ('wall-dusk', dict(depth=34, hour=18.5, reef=20), 20)]
with ThreadPoolExecutor(3) as pool:
    made = dict(zip([j[0] for j in jobs], pool.map(played, jobs)))
for k, (name, _, _) in enumerate(Asked):
    rate, bare = made[f'{k}-bare']
    mids, a = thirds(bare, rate)
    _, b = thirds(made[f'{k}-with'][1], rate)
    over = 10 * np.log10(np.maximum(np.percentile(b, 85, axis=1) / np.percentile(a, 85, axis=1) - 1, 1e-3))
    best = int(np.argmax(over))
    print(f'{name:40s} stands {over[best]:5.1f} dB over the rest at {mids[best]:.0f} Hz')


def reef(x, rate):
    x = signal.sosfilt(signal.butter(4, 1500, 'highpass', fs=rate, output='sos'), x)
    f, p = signal.welch(x, rate, nperseg=2048)
    k = rate // 200
    e = np.sqrt((x[:len(x) // k * k].reshape(-1, k) ** 2).mean(axis=1))
    snaps = len(signal.find_peaks(e, height=2.5 * np.median(e), distance=2)[0]) / (len(x) / rate)
    bands = [p[(f >= a) & (f < b)].sum() for a, b in ((1500, 3000), (3000, 6000), (6000, 12000))]
    return f, 10 * np.log10(p / p[(f > 1500)].max()), snaps, float((x ** 4).mean() / (x ** 2).mean() ** 2), 10 * np.log10(np.array(bands) / sum(bands))


rows = [(n, *made[n]) for n in ('reef-noon', 'reef-dusk', 'wall-dusk')]
for path in sys.argv[2:]:
    raw = subprocess.run(['ffmpeg', '-v', 'fatal', '-ss', '10', '-t', '40', '-i', path, '-ac', '1', '-ar', '32000', '-f', 'f32le', '-'], capture_output=True).stdout
    rows.append((os.path.basename(path), 32000, np.frombuffer(raw, np.float32).astype(np.float64)))
for name, rate, x in rows:
    f, p, snaps, tails, bands = reef(x, rate)
    print(f'{name:28s} snaps {snaps:4.1f} a second, tails {tails:6.0f}, 1.5 to 3 / 3 to 6 / 6 to 12 kHz: {" ".join("%4.0f" % b for b in bands)} dB')
