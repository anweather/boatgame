"""How evenly the line of the sea is drawn: where each column of a picture goes over from sky to sea, in parts of a dot, against the line of the bent world, and the longest run and largest jump of its steps: python3 tools/sea-bench/line-steps.py <folder of line.mjs> [another folder to set beside it]"""
import json
import math
import sys
from pathlib import Path

import numpy as np
from PIL import Image

WORLD, HALF = 2.0e6, math.tan(math.radians(30))


def line_of(picture, eye):
    lit = np.asarray(Image.open(picture).convert('RGB'), float) @ (0.2126, 0.7152, 0.0722)
    high, wide = lit.shape
    dot = 2 * HALF / high
    across = (np.arange(wide) + 0.5 - wide / 2) * dot
    true = high / 2 + math.sqrt(2 * eye / WORLD) * np.sqrt(1 + across**2) / dot
    met = np.full(wide, np.nan)
    first, last = int(true.min()) - 4, int(true.max()) + 5
    rows = np.arange(first, last)
    for x in range(wide):
        beside = slice(max(x - 8, 0), x + 9)
        over, under = np.arange(first - 4, int(true[x]) - 1), np.arange(int(true[x]) + 3, last + 6)
        sky = np.polyval(np.polyfit(over, lit[over, x], 2 if len(over) > 5 else 1), rows)
        sea = np.polyval(np.polyfit(under, np.median(lit[under][:, beside], axis=1), 1), rows)
        apart = sky - sea
        if np.abs(apart).min() < 12:
            continue
        met[x] = first + np.clip((lit[first:last, x] - sea) / apart, 0, 1).sum()
    return met, true


def said(picture, eye):
    met, true = line_of(picture, eye)
    known = ~np.isnan(met)
    if known.sum() < 100:
        return None
    off = met[known] - true[known]
    off = off - np.median(off)
    smooth = np.convolve(off, np.ones(9) / 9, 'valid')
    return float(np.sqrt((smooth**2).mean())), float(np.abs(smooth[12:] - smooth[:-12]).max())


if __name__ == '__main__':
    folders = [Path(f) for f in sys.argv[1:]]
    print('| view |' + ''.join(f' {f.name}: strays, dots | its largest jump, dots |' for f in folders))
    print('|---|' + '---|---|' * len(folders))
    for told in sorted(folders[0].glob('*-*.json')):
        if told.name.startswith('line-'):
            continue
        row = f'| {told.stem} |'
        for f in folders:
            picture = f / f'{told.stem}.png'
            got = said(picture, float(json.loads(told.read_text())['view']['eye'])) if picture.exists() else None
            row += f' {got[0]:.2f} | {got[1]:.2f} |' if got else ' - | - |'
        print(row)
