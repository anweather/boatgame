# The three walks through a town (walks.mjs mix) as pictures and numbers: how loud each is over its sixty seconds, as an ear weighs it, beside a real market street, a quiet lane and a forest at night; what stands in its spectrum; whether anything clicks (one sample's jump, not a knock), whistles or beats; and each as an mp3 for a person's ear.
import json
import os
import subprocess

import matplotlib
matplotlib.use('Agg')
import matplotlib.pyplot as plt
import numpy as np
import soundfile
from scipy import ndimage, signal

from town import RATE, decoded
from town_measure import beating, db, draw, standing

REAL = {'noon': ('a quiet lane, Acre', 'lane-acre', 10), 'dusk': ('a market street, Tel Aviv', 'market-tel-aviv', 5), 'two-in-the-morning': ('a forest at night, Naromoru', 'night-naromoru', 60)}


def weighed(x):
    f = np.fft.rfftfreq(len(x), 1 / RATE)
    a = 12194 ** 2 * f ** 4 / ((f ** 2 + 20.6 ** 2) * np.sqrt((f ** 2 + 107.7 ** 2) * (f ** 2 + 737.9 ** 2)) * (f ** 2 + 12194 ** 2)) * 1.2589
    return np.fft.irfft(np.fft.rfft(x) * a, len(x))


def loudness(x, step=0.25):
    y = weighed(x)
    n = int(step * RATE)
    e = np.mean(y[:len(y) // n * n].reshape(-1, n) ** 2, axis=1)
    return 10 * np.log10(ndimage.uniform_filter1d(e, 4) + 1e-12)


def clicks(x):
    d = np.abs(np.diff(x, 2))
    top = d[:len(d) // 64 * 64].reshape(-1, 64).max(axis=1)
    around = ndimage.percentile_filter(top, 50, 101)
    alone = top > 25 * around + 1e-4
    single = np.array([top[i] > 6 * np.sort(d[max(0, i * 64 - 32):i * 64 + 96])[-8] for i in np.nonzero(alone)[0]])
    return int(np.sum(single)), round(float(np.max(top)), 3)


def main(spec, argv):
    raw, folder, path = argv[:3]
    walk = json.load(open(path))
    fig, axes = plt.subplots(3, 2, figsize=(19, 10), width_ratios=[1, 1.25])
    told = {}
    for (left, right), (name, (real, clip, at)) in zip(axes, REAL.items()):
        both, _ = soundfile.read(os.path.join(folder, name + '.wav'))
        x = both.mean(axis=1)
        y = decoded(os.path.join(raw, clip), at, 60)
        ours, theirs = loudness(x), loudness(y)
        t = np.arange(len(ours)) * 0.25
        left.plot(t, ours, color='#b5432a', lw=1.8, label='the walk, ' + name.replace('-', ' '))
        left.plot(t[:len(theirs)], theirs[:len(t)] - np.median(theirs) + np.median(ours), color='#7d8794', lw=1, label=real + ' (set to the same middle)')
        for m in walk['marks']:
            left.axvline(m['t'], color='#cccccc', lw=0.8)
            left.text(m['t'] + 0.4, -13, m['name'], fontsize=8, color='#555555')
        left.set_ylim(-72, -10)
        left.set_xlim(0, 60)
        left.set_ylabel('dB, as an ear weighs it')
        left.legend(loc='lower right', fontsize=8)
        draw(right, x, 60, name.replace('-', ' '))
        level = {'the quay': (0, 6), 'under the gate caps': (13, 17), 'the market': (22, 27), 'the home': (35, 41), 'the bridge': (54, 60)}
        told[name] = {'peak': round(float(np.max(np.abs(both))), 3), 'db': {k: round(float(np.mean(ours[int(a * 4):int(b * 4)])), 1) for k, (a, b) in level.items()},
                      'quietest_loudest': [round(float(np.percentile(ours, 5)), 1), round(float(np.percentile(ours, 95)), 1)], 'real_quietest_loudest_apart': round(float(np.percentile(theirs, 95) - np.percentile(theirs, 5)), 1),
                      'tone': standing(x), 'beat': beating(x), 'clicks': clicks(x), 'real_clicks': clicks(y / np.sqrt(np.mean(y ** 2)) * np.sqrt(np.mean(x ** 2)))}
        print(name, json.dumps(told[name]))
        subprocess.run(['ffmpeg', '-v', 'error', '-y', '-i', os.path.join(folder, name + '.wav'), '-b:a', '160k', os.path.join(folder, name + '.mp3')], check=True)
    plt.tight_layout()
    plt.savefig(os.path.join(folder, 'walks.png'), dpi=75)
    json.dump(told, open(os.path.join(folder, 'walks-measured.json'), 'w'), indent=1)
