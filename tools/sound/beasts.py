# The voices of the animals people keep (#99), cut from recordings in the public domain or under CC0 that archive.org keeps and lets a program read (docs/research/sound/beasts/beasts.json says which, whose, and from which second to which): `python3 tools/sound/beasts.py fetch <folder>` brings the ones that are not there yet, one after the other, and `make <folder>` cuts them. Each cut is taken clean of what lies under the voice's floor and over its ceiling and of the noise that stands beside it, faded, levelled alike and written one take a file into Assets/Resources/BeastSound, with the credits. It needs numpy, scipy and ffmpeg.
import json
import os
import re
import subprocess
import sys
import time
import urllib.parse

import numpy as np
from scipy import signal

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../..')
OUT = os.path.join(ROOT, 'unity/Assets/Resources/BeastSound')
PLAN = json.load(open(os.path.join(ROOT, 'docs/research/sound/beasts/beasts.json'), encoding='utf-8'))
RATE = PLAN['rate']
BESIDE = 1.5


def kept(folder, source):
    return os.path.join(folder, source['item'] + '__' + re.sub(r'[^A-Za-z0-9.]+', '_', os.path.basename(source['file'])))


def fetch(folder):
    os.makedirs(folder, exist_ok=True)
    for c in PLAN['clips'].values():
        for s in c['sources']:
            to = kept(folder, s)
            if os.path.exists(to):
                continue
            subprocess.run(['curl', '-sSL', '--fail', '--retry', '2', '-o', to, 'https://archive.org/download/' + s['item'] + '/' + urllib.parse.quote(s['file'])], check=True)
            time.sleep(1)


def heard(path, start, end):
    r = subprocess.run(['ffmpeg', '-v', 'error', '-ss', str(start), '-t', str(end - start), '-i', path, '-ac', '1', '-ar', str(RATE), '-f', 'f32le', '-'], capture_output=True, check=True)
    return np.frombuffer(r.stdout, np.float32).astype(float)


def between(x, floor, ceiling):
    x = signal.sosfiltfilt(signal.butter(4, floor, 'highpass', fs=RATE, output='sos'), x)
    return signal.sosfiltfilt(signal.butter(4, ceiling, 'lowpass', fs=RATE, output='sos'), x) if ceiling else x


def quieted(x, least=0.12):
    f, t, s = signal.stft(x, RATE, nperseg=1024, noverlap=768)
    power = np.abs(s) ** 2
    level = power.sum(axis=0)
    noise = np.median(power[:, level <= np.percentile(level, 25)], axis=1, keepdims=True) * 1.6
    gain = np.sqrt(np.maximum(1 - noise / (power + 1e-15), least ** 2))
    gain = signal.convolve2d(gain, np.ones((3, 3)) / 9, mode='same', boundary='symm')
    return signal.istft(s * gain, RATE, nperseg=1024, noverlap=768)[1][:len(x)]


def loudness(x, seconds):
    n = int(seconds * RATE)
    return np.sqrt(np.convolve(x ** 2, np.hanning(n) / np.hanning(n).sum(), mode='same').clip(0))


def written(clip, k, y, first=0.006, last=0.07):
    a, b = int(first * RATE), min(int(last * RATE), len(y) // 2)
    y = y.copy()
    y[:a] *= np.linspace(0, 1, a)
    y[-b:] *= np.linspace(1, 0, b)
    y = np.tanh(1.05 * y * 0.22 / loudness(y, min(0.1, len(y) / RATE * 0.5)).max())
    to = os.path.join(OUT, f'{clip}-{k}.ogg')
    subprocess.run(['ffmpeg', '-v', 'error', '-y', '-f', 'f32le', '-ar', str(RATE), '-ac', '1', '-i', '-', '-c:a', 'libvorbis', '-q:a', '3', '-map_metadata', '-1', '-bitexact', to], input=y.astype(np.float32).tobytes(), check=True)
    s, f = np.abs(np.fft.rfft(y)) ** 2, np.fft.rfftfreq(len(y), 1 / RATE)
    print(f'{clip}-{k}: {len(y) / RATE:.2f} s, middle {(s * f).sum() / s.sum():.0f} Hz, peak {abs(y).max():.2f}, {os.path.getsize(to) / 1024:.0f} KB')


def make(folder):
    os.makedirs(OUT, exist_ok=True)
    credits = []
    for clip, c in PLAN['clips'].items():
        credits.append(f'\n**{c["name"]}**\n\n')
        k = 0
        for s in c['sources']:
            credits.append(f'- "{s["title"]}" by {s["by"]}, https://archive.org/details/{s["item"]} ({s["licence"]})\n')
            for start, end in s['cuts']:
                before = min(BESIDE, start)
                x = quieted(between(heard(kept(folder, s), start - before, end + BESIDE), c['floor'], s.get('ceiling')))
                written(clip, k, x[int(before * RATE):int((before + end - start) * RATE)])
                k += 1
    with open(os.path.join(OUT, 'CREDITS.md'), 'w', encoding='utf-8') as f:
        f.write('# The recordings the animals people keep are heard in (#99)\n\nEvery one is in the public domain or under CC0 1.0, from archive.org, which lets a program read it: no credit is owed, and it is given\ngladly. Cut by `tools/sound/beasts.py` from `docs/research/sound/beasts/beasts.json`.\n' + ''.join(credits))


{'fetch': fetch, 'make': make}[sys.argv[1]](sys.argv[2])
