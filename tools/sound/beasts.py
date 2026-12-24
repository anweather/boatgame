# The voices of the animals people keep (#99), cut from free recordings (CC0 on freesound) by docs/research/sound/beasts/beasts.json: `python3 tools/sound/beasts.py <folder of the recordings>`, each there as <its number>.mp3 with its title and maker in <its number>.json, or from the takes the living of places already has (LivingSound). It fetches nothing: freesound asks machines to stay away, so a person brings a new recording and reads its licence. The loudest sounds are found, taken clean of what lies under their floor, faded, levelled alike and written one take a file into Assets/Resources/BeastSound, with the credits. It needs numpy and ffmpeg.
import json
import os
import subprocess
import sys

import numpy as np

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../..')
OUT = os.path.join(ROOT, 'unity/Assets/Resources/BeastSound')
PLAN = json.load(open(os.path.join(ROOT, 'docs/research/sound/beasts/beasts.json')))
RATE = PLAN['rate']


def recording(folder, number):
    said = json.load(open(os.path.join(folder, number + '.json')))
    raw = subprocess.run(['ffmpeg', '-v', 'error', '-i', os.path.join(folder, number + '.mp3'), '-ac', '1', '-ar', str(RATE), '-f', 'f32le', '-'], capture_output=True, check=True).stdout
    return np.frombuffer(raw, np.float32).astype(float), said


def kept(name):
    path = 'unity/Assets/Resources/LivingSound/'

    def read(file):
        here = os.path.join(ROOT, path + file)
        return open(here, 'rb').read() if os.path.exists(here) else subprocess.run(['git', 'show', 'origin/feature/all-by-ear:' + path + file], cwd=ROOT, capture_output=True, check=True).stdout

    row = next(r.split() for r in read('clips.txt').decode().splitlines() if r.startswith(name + ' '))
    bank = read(row[1] + '.ogg')
    rate = int(subprocess.run(['ffprobe', '-v', 'error', '-show_entries', 'stream=sample_rate', '-of', 'csv=p=0', '-'], input=bank, capture_output=True, check=True).stdout)
    raw = subprocess.run(['ffmpeg', '-v', 'error', '-i', '-', '-ac', '1', '-ar', str(RATE), '-f', 'f32le', '-'], input=bank, capture_output=True, check=True).stdout
    x, at = np.frombuffer(raw, np.float32).astype(float), [int(n) * RATE // rate for n in row[3:]]
    said = read('CREDITS.md').decode().split('## ' + name + '\n')[1].split('## ')[0].strip()
    return [x[a:a + n] for a, n in zip(at[::2], at[1::2])], said


def above(x, floor):
    s, f = np.fft.rfft(x), np.fft.rfftfreq(len(x), 1 / RATE)
    return np.fft.irfft(s * (f / floor) ** 4 / (1 + (f / floor) ** 4), len(x))


def loudness(x, seconds=0.01):
    n = int(seconds * RATE)
    return np.sqrt(np.convolve(x ** 2, np.hanning(n) / np.hanning(n).sum(), mode='same').clip(0))


def takes(x, many, longest, gap):
    e = loudness(x)
    loud = e > e.max() * 0.09
    edge = np.flatnonzero(np.diff(np.concatenate([[0], loud.astype(int), [0]])))
    runs = []
    for a, b in zip(edge[::2], edge[1::2]):
        if runs and a - runs[-1][1] < gap * RATE and b - runs[-1][0] < longest * RATE:
            runs[-1][1] = b
        else:
            runs.append([a, b])
    runs = [(a, min(b, a + int(longest * RATE))) for a, b in runs if b - a > 0.02 * RATE]
    runs.sort(key=lambda r: -e[r[0]:r[1]].max() * min(1.0, 0.5 + (r[1] - r[0]) / RATE / longest))
    return sorted(runs[:many])


def written(clip, k, y, first=0.004, last=0.06):
    a, b = int(first * RATE), min(int(last * RATE), len(y) // 2)
    y = y.copy()
    y[:a] *= np.linspace(0, 1, a)
    y[-b:] *= np.linspace(1, 0, b)
    y *= 0.22 / loudness(y, min(0.1, len(y) / RATE * 0.5)).max()
    y = np.tanh(y * 1.05)
    to = os.path.join(OUT, f'{clip}-{k}.ogg')
    subprocess.run(['ffmpeg', '-v', 'error', '-y', '-f', 'f32le', '-ar', str(RATE), '-ac', '1', '-i', '-', '-c:a', 'libvorbis', '-q:a', '3', '-map_metadata', '-1', '-bitexact', to], input=y.astype(np.float32).tobytes(), check=True)
    s, f = np.abs(np.fft.rfft(y)) ** 2, np.fft.rfftfreq(len(y), 1 / RATE)
    print(f'{clip}-{k}: {len(y) / RATE:.2f} s, middle {(s * f).sum() / s.sum():.0f} Hz, peak {abs(y).max():.2f}, {os.path.getsize(to) / 1024:.0f} KB')


def main():
    os.makedirs(OUT, exist_ok=True)
    credits = []
    for clip, c in PLAN['clips'].items():
        credits.append(f'\n**{c["name"]}**\n\n')
        if 'living' in c:
            found, said = kept(c['living'])
            for k, y in enumerate(found[c.get('skip', 0):][:c['many']]):
                written(clip, k, y)
            credits.append(f'From the takes in `../LivingSound`:\n\n{said}\n')
            continue
        k = 0
        for number, many in c['from']:
            x, said = recording(sys.argv[1], number)
            title, by = said['title'].removesuffix(' by ' + said['by']), said['by']
            credits.append(f'- "{title}" by {by}, https://freesound.org/s/{number}/ (CC0 1.0)\n')
            x = above(x, c['floor'])
            for a, b in takes(x, many, c['longest'], c.get('gap', 0.12)):
                written(clip, k, x[max(0, a - RATE // 250):min(len(x), b + RATE // 33)])
                k += 1
    with open(os.path.join(OUT, 'CREDITS.md'), 'w') as f:
        f.write("# The recordings the animals people keep are heard in (#99)\n\nEvery one was released under CC0 1.0 on freesound: no credit is owed, and it is given gladly. Cut by `tools/sound/beasts.py` from\n`docs/research/sound/beasts/beasts.json`.\n" + ''.join(credits))


main()
