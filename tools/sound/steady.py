# The steady line that gives a made sound away: in every file named, the pitches over 2 kHz that stand 12 dB over what lies beside them on either side, and for how much of the time each does; more than a third of the time is said to be wrong. Used by voyage.mjs for the places and the loops of -ears.
import sys
import wave
from pathlib import Path

import numpy as np

LEAST_HZ, STANDS, SHARE, SIZE = 2000.0, 12.0, 1 / 3, 4096


def read(path):
    with wave.open(str(path)) as w:
        data = np.frombuffer(w.readframes(w.getnframes()), dtype='<i2').reshape(-1, w.getnchannels()).astype(np.float32) / 32768
        return data.mean(1) if data.shape[1] < 2 else data, w.getframerate()


def lines(path):
    data, rate = read(path)
    if data.ndim == 1:
        data = data[:, None]
    hop = SIZE
    n = (len(data) - SIZE) // hop
    if n < 1:
        return []
    window = np.hanning(SIZE)
    at = np.arange(n)[:, None] * hop + np.arange(SIZE)[None, :]
    power = sum(np.abs(np.fft.rfft(data[:, c][at] * window, axis=1)) ** 2 for c in range(data.shape[1])) + 1e-9
    db = 10 * np.log10(power)
    away = [int(hz * SIZE / rate) for hz in range(150, 650, 25)]
    under, above = (np.median(np.stack([np.roll(db, side * a, 1) for a in away]), 0) for side in (1, -1))
    over = db - np.maximum(under, above)
    first, last = int(LEAST_HZ * SIZE / rate), int(0.46 * SIZE)
    heard = db > db[:, first:last].max() - 38
    stands = (over > STANDS) & heard
    near = stands | np.roll(stands, 1, 1) | np.roll(stands, -1, 1)
    share = near.mean(0)[first:last]
    found = []
    while share.max() > 0.12:
        k = int(share.argmax())
        found.append((float((first + k) * rate / SIZE), float(share[k]), float(np.median(over[:, first + k][near[:, first + k]]))))
        share[max(0, k - away[0]):k + away[0]] = 0
        if len(found) > 3:
            break
    return found


if __name__ == '__main__':
    wrong = 0
    for name in (a for a in sys.argv[1:] if a != '-v'):
        for path in sorted(Path(name).glob('*.wav')) if Path(name).is_dir() else [Path(name)]:
            for hz, share, db in lines(path):
                bad = share > SHARE
                wrong += bad
                if bad or '-v' in sys.argv:
                    print(f"{path.stem:16} {hz:6.0f} Hz stands {db:4.1f} dB over what is beside it, {share * 100:3.0f}% of the time{'  WRONG' if bad else ''}")
    print(f'{wrong} steady lines' if wrong else 'no steady line')
