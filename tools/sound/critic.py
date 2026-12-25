# The critic of sounds (brief 221): what a machine finds in a clip that a maker can mend, in plain words: how loud it is, a hum that stands, a click, a stretch that comes back, a hole in the spectrum against the real recordings of the same thing, a loudness too even or too jumpy, silence, clipping. Plain sums over the waveform, no model.
import numpy as np
from scipy import signal
from scipy.ndimage import median_filter

import fingerprint
import picture

RATE = picture.RATE
THIRDS = 1000.0 * 2.0 ** (np.arange(-14, 11) / 3.0)
HUM_DB, HUM_SHARE, CLICK, HOLE_DB, REPEATS, EVEN_DB, SILENT_SHARE = 12.0, 0.8, 14.0, 8.0, 0.25, 0.35, 0.15


def weighed(x):
    b1, a1 = signal.bilinear([1.0, 2 * np.pi * 20.6 * 2, 0], [1.0, 2 * 2 * np.pi * 38.1, (2 * np.pi * 38.1) ** 2], RATE)
    y = signal.sosfilt(signal.butter(2, 60.0, 'highpass', fs=RATE, output='sos'), x)
    high = signal.sosfilt(signal.butter(1, 1500.0, 'highpass', fs=RATE, output='sos'), y)
    return y + 0.585 * high


def loudness(x):
    y = weighed(x)
    n, hop = int(0.4 * RATE), int(0.1 * RATE)
    if len(y) < n:
        y = np.pad(y, (0, n - len(y)))
    power = np.array([np.mean(y[i: i + n] ** 2) for i in range(0, len(y) - n + 1, hop)])
    db = -0.691 + 10 * np.log10(power + 1e-12)
    keep = power[db > -70]
    if not len(keep):
        return -99.0
    gate = -0.691 + 10 * np.log10(np.mean(keep)) - 10
    keep = power[db > max(gate, -70)]
    return float(-0.691 + 10 * np.log10(np.mean(keep))) if len(keep) else -99.0


def thirds(x):
    f, p = signal.welch(x, RATE, nperseg=8192)
    rows = [np.sum(p[(f >= c / 2 ** (1 / 6)) & (f < c * 2 ** (1 / 6))]) for c in THIRDS]
    db = 10 * np.log10(np.array(rows) + 1e-14)
    return db - 10 * np.log10(np.sum(rows) + 1e-14)


def hums(x):
    f, _, s = signal.spectrogram(x, RATE, nperseg=8192, noverlap=4096, mode='psd')
    if s.shape[1] < 4:
        return []
    db = 10 * np.log10(s + 1e-14)
    over = db - median_filter(db, size=(41, 1), mode='nearest')
    share = np.mean(over > HUM_DB, axis=1)
    found = []
    for i in np.argsort(-share * np.median(over, axis=1)):
        if share[i] < HUM_SHARE or f[i] < 45 or f[i] > 9000:
            continue
        if all(abs(f[i] - g) > 25 for g, _ in found):
            found.append((round(float(f[i])), round(float(np.median(over[i])))))
        if len(found) == 3:
            break
    return found


def clicks(x):
    d = np.abs(np.diff(x, 2))
    n = int(0.05 * RATE)
    usual = median_filter(d[:: max(1, n // 50)], size=101, mode='nearest')
    floor = np.repeat(usual, max(1, n // 50))[: len(d)]
    floor = np.pad(floor, (0, len(d) - len(floor)), mode='edge') + 1e-5
    at = np.where(d > CLICK * 4 * floor)[0]
    out = []
    for i in at:
        t = i / RATE
        around = d[max(0, i - 200): i + 200]
        if np.sum(around > 0.3 * d[i]) <= 6 and (not out or t - out[-1] > 0.3):
            out.append(round(t, 2))
    return out


def swing(x):
    e = picture.db(picture.envelope(x, 0.5))
    return float(np.std(e)) if len(e) > 4 else None


def seconds_that_jump(x):
    e = picture.db(picture.envelope(x, 0.25))
    if len(e) < 8:
        return []
    usual = median_filter(e, size=9, mode='nearest')
    off = e - usual
    at = np.where(np.abs(off) > max(9.0, 5 * np.median(np.abs(off)) * 1.48))[0]
    out = []
    for i in at:
        t = i * 0.25
        if not out or t - out[-1][0] > 1:
            out.append((round(t, 1), 'louder' if off[i] > 0 else 'quieter', round(float(abs(off[i])))))
    return out


def goes_on(x):
    e = picture.db(picture.envelope(x, 0.05))
    return bool(len(x) > 4 * RATE and np.mean(e < np.percentile(e, 95) - 30) < SILENT_SHARE)


def set_measures(clips):
    rows = [thirds(x) for x in clips]
    swings = [v for v in (swing(x) for x in clips) if v is not None]
    return {'low': np.min(rows, axis=0), 'high': np.max(rows, axis=0), 'least_swing': min(swings) if swings else 0.0, 'most_swing': max(swings) if swings else 99.0}


def stretches(at):
    out = []
    for c in at:
        if out and c / out[-1][1] < 1.3:
            out[-1][1] = c
        else:
            out.append([c, c])
    return ['%d Hz' % a if a == b else '%d to %d Hz' % (a, b) for a, b in out]


def finds(x, real=None, steady=True):
    said, weight = [], 0.0
    bed = goes_on(x)
    steady = steady and bed
    loud = loudness(x)
    peak = float(np.max(np.abs(x))) if len(x) else 0.0
    if loud < -70:
        return {'loud': loud, 'finds': ['silence'], 'weight': 10.0}
    if float(np.mean(np.abs(x) > 0.985)) > 2e-5:
        said.append('it clips (%d samples at the top): turn it down' % int(np.sum(np.abs(x) > 0.985)))
        weight += 2
    for hz, db in hums(x) if steady else []:
        said.append('a tone at %d Hz stands %d dB over its neighbours all the way through: a hum or a whistle' % (hz, db))
        weight += 1.5
    c = clicks(x) if steady else []
    if c and len(c) <= 12:
        said.append('a click at %s s' % ', '.join(str(t) for t in c[:4]))
        weight += 1.5
    back, lag = fingerprint.comes_back(x) if bed and len(x) > 6 * RATE else (0.0, 0.0)
    if back > REPEATS:
        said.append('the same stretch comes back every %.1f s (%.0f%% alike): longer loop, or more takes' % (lag, 100 * back))
        weight += 2
    for t, way, db in seconds_that_jump(x)[:3] if steady else []:
        said.append('at %.1f s it is suddenly %d dB %s' % (t, db, way))
        weight += 0.7
    s = swing(x)
    if real is not None:
        t = thirds(x)
        holes = [int(round(f)) for f, a, b in zip(THIRDS, t, real['low']) if a < b - HOLE_DB and b > -45]
        heaps = [int(round(f)) for f, a, b in zip(THIRDS, t, real['high']) if a > b + HOLE_DB and a > -25]
        if holes:
            said.append('nearly nothing at %s, where every real one has something' % ', '.join(stretches(holes)))
            weight += min(3, 0.6 * len(holes))
        if heaps:
            said.append('far more at %s than any real one' % ', '.join(stretches(heaps)))
            weight += min(3, 0.6 * len(heaps))
        if s is not None and steady and s < 0.8 * real['least_swing']:
            said.append('too even: its loudness moves %.1f dB from one half second to the next, the evenest real one %.1f' % (s, real['least_swing']))
            weight += 1.5
        if s is not None and steady and s > 1.25 * real['most_swing']:
            said.append('too jumpy: its loudness moves %.1f dB, the jumpiest real one %.1f' % (s, real['most_swing']))
            weight += 1
    elif s is not None and s < EVEN_DB and steady:
        said.append('dead even: its loudness moves %.1f dB from one half second to the next' % s)
        weight += 1.5
    return {'loud': round(loud, 1), 'peak': round(float(20 * np.log10(peak + 1e-9)), 1), 'swing': None if s is None else round(s, 1), 'finds': said, 'weight': round(weight, 1)}
