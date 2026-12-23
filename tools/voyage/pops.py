# Looks for pops in drawn shots: how much each frame differs from the one before, against the shot's own middle; a frame far over its neighbours is named with its second. Usage: python3 tools/voyage/pops.py [name ...]
import sys
from concurrent.futures import ProcessPoolExecutor
from pathlib import Path

import numpy as np
from PIL import Image

BUILD = Path(__file__).resolve().parent / 'build'


def small(f):
    return np.asarray(Image.open(f).convert('RGB').resize((320, 180), Image.BOX), np.float32)


def looked(name):
    files = sorted((BUILD / name).glob('*.png'))
    frames = [small(f) for f in files]
    steps = np.array([np.abs(b - a).mean() for a, b in zip(frames, frames[1:])])
    near = np.array([np.median(steps[max(0, i - 6):i + 7]) for i in range(len(steps))])
    odd = [(i + 1, steps[i] / near[i]) for i in range(len(steps)) if steps[i] > 1.6 * near[i] and steps[i] - near[i] > 0.6]
    gaps = [int(b.stem) for a, b in zip(files, files[1:]) if int(b.stem) != int(a.stem) + 1]
    said = ', '.join(f'{i / 24:.2f} s ({r:.1f}x)' for i, r in odd) or 'no pop'
    return f'{name}: {len(files)} frames, a step {np.median(steps):.2f}; {said}' + (f'; frames missing before {gaps}' if gaps else '')


if __name__ == '__main__':
    names = sys.argv[1:] or sorted(d.name for d in BUILD.iterdir() if d.is_dir() and d.name[0].isdigit() and not d.name.endswith('rough'))
    with ProcessPoolExecutor(2) as pool:
        for line in pool.map(looked, names):
            print(line)
