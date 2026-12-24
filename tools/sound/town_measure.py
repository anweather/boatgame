# How a town's made sounds stand beside real ones, with no ears (town.py measure, town.py walks): each clip's fingerprint against its own real set, whether a loop's seam can be heard, whether a tone stands over it or its loudness beats; and a walk's loudness over time and its spectrum as pictures beside real places.
import json
import os
import sys

import matplotlib
matplotlib.use('Agg')
import matplotlib.pyplot as plt
import numpy as np
import soundfile
from concurrent.futures import ProcessPoolExecutor
from scipy import ndimage, signal

import fingerprint
from town import decoded

RATE = 44100
SPECTRUM = ['band125', 'band250', 'band500', 'band1k', 'band2k', 'band4k', 'centre', 'spread']
AIR = ['band125', 'band250', 'band500', 'band1k', 'band2k', 'band4k', 'centre', 'spread', 'flatness', 'grain', 'swing', 'mod0.5', 'mod2', 'mod8', 'crest', 'band_kurtosis']


def db(v):
    return 20 * np.log10(np.maximum(v, 1e-9))


def seam(x, clip):
    start, long = clip['loop']
    a, n = int(start * RATE), int(round(long * RATE))
    y = x[a:a + n]
    ring = np.concatenate([y[-4000:], y[:4000]])
    step = np.abs(np.diff(ring, 2))
    around = np.percentile(np.abs(np.diff(y, 2)), 99.9)
    tight = signal.sosfilt(signal.butter(4, 6000, 'highpass', fs=RATE, output='sos'), ring)[1000:]
    e = np.sqrt(ndimage.uniform_filter1d(tight ** 2, 64))
    return round(float(np.max(step[3990:4010]) / around), 2), round(float(np.max(e[2900:3100]) / (np.median(e) + 1e-9)), 1)


def standing(x):
    f, p = signal.welch(x, RATE, nperseg=16384)
    keep = (f > 150) & (f < 8000)
    level = 10 * np.log10(p + 1e-14)
    over = level - ndimage.median_filter(level, 81)
    i = np.argmax(np.where(keep, over, -99))
    return round(float(over[i]), 1), int(f[i])


def beating(x):
    e = np.sqrt(np.mean(x[:len(x) // 441 * 441].reshape(-1, 441) ** 2, axis=1))
    if len(e) < 400:
        return 0.0, 0.0
    f, p = signal.periodogram(e / np.mean(e) - 1, 100)
    keep = (f > 0.6) & (f < 20)
    share = p * f[1]
    i = np.argmax(np.where(keep, share, 0))
    return round(float(np.sqrt(2 * share[i])), 2), round(float(f[i]), 2)


def printed(job):
    name, path, start, seconds, takes = job
    half = fingerprint.RATE
    x = decoded(path, start, seconds, half)
    if takes:
        x = np.concatenate([x[int(a * half):int((a + n) * half)] for a, n in takes])
    return name, fingerprint.fingerprint(x / (np.sqrt(np.mean(x ** 2)) or 1) * 0.1)


def clips(spec, raw, out, to):
    made = json.load(open(os.path.join(out, 'clips.json')))
    lows = {}
    for plan in spec['clips'].values():
        for n in plan['real']:
            lows.setdefault(n, plan.get('low', 60))
    jobs = [('real ' + n, os.path.join(raw, n), 5, 30, None) for n in lows]
    jobs += [('ours ' + n, os.path.join(out, c['file']), 0, 30, c.get('takes')) for n, c in made.items()]
    with ProcessPoolExecutor(4) as pool:
        prints = dict(pool.map(printed, jobs))
    sets = {n: [prints['real ' + r] for r in p['real']] for n, p in spec['clips'].items() if len(p['real']) > 1}
    scale = fingerprint.scales(sets, AIR)
    said = {}
    for n, c in made.items():
        x, _ = soundfile.read(wave(os.path.join(out, c['file'])))
        row = {'seconds': round(len(x) / RATE, 1), 'rms_db': round(float(db(np.sqrt(np.mean(x ** 2)))), 1)}
        if 'loop' in c:
            row['seam'], row['seam_high'] = seam(x, c)
            row['tone_db'], row['tone_hz'] = standing(x)
            row['beat'], row['beat_hz'] = beating(x)
        if n in sets:
            by = AIR if 'loop' in c else SPECTRUM
            row['from_real'] = round(fingerprint.distance(prints['ours ' + n], sets[n], scale[n], by), 1)
            row['reals_apart'] = round(fingerprint.radius(sets[n], scale[n], by), 1)
            row['worst'] = fingerprint.worst(prints['ours ' + n], sets[n], scale[n], by, 3)
        said[n] = row
        print(n, json.dumps(row))
    json.dump(said, open(os.path.join(to, 'clips-measured.json'), 'w'), indent=1)
    sheet(made, out, os.path.join(to, 'clips.png'))


def wave(path):
    import subprocess
    to = path[:-4] + '.check.wav'
    subprocess.run(['ffmpeg', '-v', 'error', '-y', '-i', path, to], check=True)
    return to


def draw(axis, x, seconds, title):
    f, t, s = signal.spectrogram(x, RATE, nperseg=2048, noverlap=512 if len(x) < 40 * RATE else 0)
    axis.pcolormesh(t, np.maximum(f, 20), 10 * np.log10(s + 1e-13), vmin=-105, vmax=-45, cmap='magma', rasterized=True)
    axis.set_yscale('log')
    axis.set_ylim(60, 14000)
    axis.set_xlim(0, seconds)
    axis.set_title(title, fontsize=9)
    axis.tick_params(labelsize=7)


def sheet(made, out, to):
    n = len(made)
    fig, axes = plt.subplots((n + 3) // 4, 4, figsize=(22, 2.6 * ((n + 3) // 4)))
    for a, (name, c) in zip(axes.ravel(), made.items()):
        x, _ = soundfile.read(os.path.join(out, c['file'][:-4] + '.check.wav'))
        draw(a, x, len(x) / RATE, name)
    plt.tight_layout()
    plt.savefig(to, dpi=65)
    for c in made.values():
        os.remove(os.path.join(out, c['file'][:-4] + '.check.wav'))


def main(asked, spec, argv):
    if asked == 'measure':
        clips(spec, argv[0], argv[1], argv[2])
    elif asked == 'walks':
        import town_walks
        town_walks.main(spec, argv)
    else:
        sys.exit('town.py fetch|make|measure|walks')
