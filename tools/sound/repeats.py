# What an ear catches coming round again in the voyage by ear: from the ear bands soundrender voyage wrote, how much of each place's sound is a stretch heard before in it (three seconds of twenty-four bands, laid over all that came earlier), and at how steady a time it comes back; and from the list of one-shots, how often the same take is played again within ten seconds at the same pitch.
import argparse
from collections import defaultdict
from pathlib import Path

import numpy as np

from voyage import RATE, read, smoothed

LONG, SAME, LEAST = 3.0, 0.72, 6.0


def shape(bands):
    x = 10 * np.log10(bands + 1e-10)
    slow = np.stack([smoothed(x[:, b], 12.0) for b in range(x.shape[1])], -1)
    return x - slow


def comes_round(bands):
    x = shape(bands)
    n = int(LONG * RATE)
    if len(x) < 3 * n:
        return 0.0, 0.0, 0.0
    held = np.lib.stride_tricks.sliding_window_view(x, n, axis=0).reshape(len(x) - n + 1, -1).astype(np.float32)
    held = held - held.mean(1, keepdims=True)
    held /= np.maximum(np.linalg.norm(held, axis=1, keepdims=True), 1e-6)
    lags, again, asked = [], 0, 0
    for at in range(0, len(held), 5):
        until = at - int(LEAST * RATE)
        if until <= 0:
            continue
        asked += 1
        like = held[:until] @ held[at]
        best = int(like.argmax())
        if like[best] > SAME:
            again += 1
            lags.append((at - best) / RATE)
    if not lags:
        return 0.0, 0.0, 0.0
    lags = np.array(lags)
    steady = max((np.abs(lags - v) <= 0.3).mean() for v in lags)
    return again / asked, steady, float(np.median(lags))


def shots(folder):
    seen, same, count = {}, defaultdict(int), defaultdict(int)
    for line in (Path(folder) / 'shots.tsv').read_text().splitlines():
        place, at, group, name, pitch, _ = line.split('\t')
        at, pitch = float(at), float(pitch)
        count[group] += 1
        for t, p in seen.get((place, name), []):
            if at - t < 10 and abs(p / pitch - 1) < 0.01 and at - t > 0.01:
                same[group] += 1
                break
        seen.setdefault((place, name), []).append((at, pitch))
    return {g: (same[g], count[g]) for g in count}


if __name__ == '__main__':
    ask = argparse.ArgumentParser()
    ask.add_argument('folders', nargs='+')
    for folder in ask.parse_args().folders:
        print(f'== {folder}')
        for p in read(folder):
            rows = [('all', comes_round(p['bands'].sum(0)))] + [(g, comes_round(p['bands'][i])) for i, g in enumerate(p['groups']) if g in ('Wind', 'Sea', 'Surf', 'Hull', 'Rain', 'Fire', 'Wood', 'Town')]
            print(f"{p['place']:12} " + '  '.join(f'{g} {a * 100:.0f}% heard before, {s * 100:.0f}% of it after {l:.0f} s' if a > 0.02 else f'{g} -' for g, (a, s, l) in rows))
        print('takes again within 10 s at the same pitch: ' + ', '.join(f'{g} {a} of {n}' for g, (a, n) in sorted(shots(folder).items()) if a))
