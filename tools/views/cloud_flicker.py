# The clouds' flicker from frame to frame (B404): for each film of a take (tools/views/sky/b404-flicker-views.txt, png=1), in the sky from the top of the picture to 2 degrees over the horizon (pictures.json's middle row, or the top 40% with none), each frame's brightness (0 to 255) against the mean of the frames either side of it, so a cloud drifting or the view turning slowly cancels and what is left is what jumps and comes back; the mean and the 99th percentile over every sky pixel of every frame, and the share of that jumping in the four-frame cycle (the temporal spectrum's power at a quarter of the frame rate over all but the still part); a strip of a patch of sky over eight frames and its jumps magnified (<view>-strip.png). Usage: python tools/views/cloud_flicker.py <take> [--json out.json] [--strip x,y,w,h as shares]
import json
import math
import sys
from pathlib import Path

import numpy as np
from PIL import Image


def luminance(path):
    a = np.asarray(Image.open(path).convert('RGB'), dtype=np.float32)
    return 0.2126 * a[..., 0] + 0.7152 * a[..., 1] + 0.0722 * a[..., 2]


def sky_rows(pictures, view, h):
    for p in pictures:
        if p.get('view') == view and p.get('rows'):
            mid = p['rows'][1] * h
            per_degree = (h / 2) / math.tan(math.radians(p['fov']) / 2) * math.radians(1)
            return max(8, int(mid - 2 * per_degree))
    return int(h * 0.4)


def measure(folder, top_rows):
    files = sorted(folder.glob('f*.png')) or sorted(folder.glob('f*.jpg'))
    frames = np.stack([luminance(f)[:top_rows] for f in files])
    jump = np.abs(frames[1:-1] - 0.5 * (frames[:-2] + frames[2:]))
    n = (len(frames) // 4) * 4
    series = frames[:n] - frames[:n].mean(axis=0)
    spectrum = np.abs(np.fft.rfft(series, axis=0)) ** 2
    rest = spectrum[1:].sum()
    quarter = spectrum[n // 4].sum() / rest if rest > 0 else 0.0
    half = spectrum[n // 2].sum() / rest if rest > 0 else 0.0
    return frames, jump, {
        'frames': len(files),
        'mean': float(jump.mean()),
        'p99': float(np.percentile(jump, 99)),
        'over4': float((jump > 4).mean() * 100),
        'cycle4': float(quarter * 100),
        'cycle2': float(half * 100),
    }


def strip(frames, jump, box, out):
    _, h, w = frames.shape
    x, y, bw, bh = int(box[0] * w), int(box[1] * h), int(box[2] * w), int(box[3] * h)
    y = min(y, h - bh)
    tiles = [frames[i, y:y + bh, x:x + bw] for i in range(1, 9)]
    jumps = [np.clip(jump[i - 1, y:y + bh, x:x + bw] * 16, 0, 255) for i in range(1, 9)]
    top = np.concatenate(tiles, axis=1)
    bottom = np.concatenate(jumps, axis=1)
    Image.fromarray(np.concatenate([top, bottom], axis=0).astype(np.uint8)).resize((bw * 8 * 2, bh * 2 * 2), Image.NEAREST).save(out)


def main():
    args = sys.argv[1:]
    take = Path(args[0])
    out_json = args[args.index('--json') + 1] if '--json' in args else None
    box = [float(v) for v in args[args.index('--strip') + 1].split(',')] if '--strip' in args else [0.4, 0.1, 0.12, 0.12]
    pictures = json.loads((take / 'pictures.json').read_text()) if (take / 'pictures.json').exists() else []
    results = {}
    print('| film | frames | jump mean | jump 99th | over 4 (%) | in the 4-frame cycle (%) | in the 2-frame cycle (%) |')
    print('|---|---|---|---|---|---|---|')
    for folder in sorted(take.glob('*-film')):
        view = folder.name[:-5]
        first = next(iter(sorted(folder.glob('f*.png')) or sorted(folder.glob('f*.jpg'))), None)
        if first is None:
            continue
        h = Image.open(first).height
        frames, jump, r = measure(folder, sky_rows(pictures, view, h))
        strip(frames, jump, box, take / f'{view}-strip.png')
        results[view] = r
        print(f"| {view} | {r['frames']} | {r['mean']:.3f} | {r['p99']:.2f} | {r['over4']:.3f} | {r['cycle4']:.1f} | {r['cycle2']:.1f} |")
    if out_json:
        Path(out_json).write_text(json.dumps(results, indent=1))


if __name__ == '__main__':
    main()
