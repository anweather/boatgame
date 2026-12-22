# A sound's picture and numbers (T179): a WAV as pitch against time (log pitch up, loudness as shade, one scale for every sound) and as numbers (how loud, how bright, where its energy sits by band, how fast it starts and fades, how its loudness comes and goes, how much it repeats itself, how much its two halves differ, how many separate sounds a second the ear would pick out of its middle, E1348); and a sheet of ours above the real thing below, on the same scales.
import json
import sys

import numpy as np
import soundfile
from scipy import signal

RATE = 22050
BANDS = [(20, 100), (100, 300), (300, 1000), (1000, 3000), (3000, 6000), (6000, 11025)]
BAND_NAMES = ['under 100 Hz', '100-300', '300-1k', '1k-3k', '3k-6k', 'over 6k']
TOP_DB, FLOOR_DB = -10.0, -90.0
LOW_HZ, HIGH_HZ = 30.0, 11000.0


def read(path, seconds=None):
    data, rate = soundfile.read(path, always_2d=True, dtype='float64')
    data = data.mean(axis=1)
    if rate != RATE:
        data = signal.resample_poly(data, RATE, rate)
    if seconds:
        data = data[: int(seconds * RATE)]
    return data


def envelope(x, step=0.05):
    n = max(1, int(step * RATE))
    frames = len(x) // n
    if frames == 0:
        return np.array([np.sqrt(np.mean(x ** 2)) if len(x) else 0.0])
    return np.sqrt(np.mean(x[: frames * n].reshape(frames, n) ** 2, axis=1))


def db(v):
    return 20.0 * np.log10(np.maximum(v, 1e-9))


def spectrum(x):
    f, p = signal.welch(x, RATE, nperseg=min(4096, max(256, len(x))))
    return f, p


def spectrogram(x):
    f, t, s = signal.spectrogram(x, RATE, nperseg=1024, noverlap=768, window='hann', mode='psd')
    return f, t, s


def numbers(x):
    out = {}
    rms = float(np.sqrt(np.mean(x ** 2))) if len(x) else 0.0
    peak = float(np.max(np.abs(x))) if len(x) else 0.0
    out['seconds'] = round(len(x) / RATE, 2)
    out['loud_db'] = round(float(db(rms)), 1)
    out['peak_db'] = round(float(db(peak)), 1)
    out['crest_db'] = round(float(db(peak) - db(rms)), 1)
    f, p = spectrum(x)
    total = float(np.sum(p)) or 1e-20
    out['bright_hz'] = round(float(np.sum(f * p) / total))
    cum = np.cumsum(p) / total
    out['rolloff85_hz'] = round(float(f[min(np.searchsorted(cum, 0.85), len(f) - 1)]))
    out['bands_pct'] = {name: round(100.0 * float(np.sum(p[(f >= lo) & (f < hi)])) / total, 1) for name, (lo, hi) in zip(BAND_NAMES, BANDS)}
    keep = (f >= 50) & (f <= 10000)
    pk = p[keep] + 1e-30
    out['noisiness'] = round(float(np.exp(np.mean(np.log(pk))) / np.mean(pk)), 3)
    env = envelope(x, 0.01)
    if len(env) > 2 and np.max(env) > 0:
        top = int(np.argmax(env))
        e = env / np.max(env)
        start = np.where(e[: top + 1] >= 0.1)[0]
        out['attack_ms'] = round(float((top - (start[0] if len(start) else top)) * 10.0), 0)
        after = np.where(e[top:] < 0.1)[0]
        out['fade_ms'] = round(float(after[0] * 10.0), 0) if len(after) else None
    swing = db(envelope(x, 0.1))
    alive = swing[swing > np.max(swing) - 60] if len(swing) else swing
    out['swing_db'] = round(float(np.percentile(alive, 90) - np.percentile(alive, 10)), 1) if len(alive) > 4 else 0.0
    out['rhythm_s'], out['rhythm_strength'] = rhythm(x)
    out['repeats_after_s'], out['repeats_alike'] = repeats(x)
    out['halves_differ_db'] = halves(x)
    out['mid_peaks_pct'], out['mid_flatness'] = tonal(x)
    out['events_per_s'], out['events_kurtosis'] = events(x)
    return out


def erb_bands(low=300.0, high=3000.0):
    number = lambda f: 21.4 * np.log10(1.0 + 0.00437 * f)
    hz = lambda e: (10 ** (e / 21.4) - 1.0) / 0.00437
    return [(hz(e), 24.7 * (4.37 * hz(e) / 1000.0 + 1.0)) for e in np.arange(number(low), number(high), 1.0)]


def events(x, over=2.5, slow_s=0.3, apart_s=0.025, step_s=0.002):
    step = int(step_s * RATE)
    skip = int(slow_s / step_s)
    if len(x) < RATE:
        return None, None
    smooth = signal.butter(2, 60.0, fs=RATE, output='sos')
    follow = signal.butter(1, 1.0 / slow_s, fs=1.0 / step_s, output='sos')
    count, kurt = 0, []
    for hz, width in erb_bands():
        y = signal.sosfilt(signal.butter(2, [hz - width / 2, hz + width / 2], 'bandpass', fs=RATE, output='sos'), x)
        env = np.sqrt(np.maximum(signal.sosfilt(smooth, y * y), 0.0))[::step][skip:]
        if len(env) < 3 * skip:
            return None, None
        r = env / (signal.sosfiltfilt(follow, env) + 1e-12)
        rising = np.flatnonzero((r[1:] > over) & (r[:-1] <= over))
        last = -10 ** 9
        for i in rising:
            if (i - last) * step_s > apart_s:
                count += 1
                last = i
        d = r - np.mean(r)
        kurt.append(float(np.mean(d ** 4) / max(np.mean(d ** 2) ** 2, 1e-30)))
    return round(count / (len(env) * step_s), 1), round(float(np.median(kurt)), 2)


def tonal(x, low=300.0, high=3000.0, n=1024, over_db=10.0, around=12):
    if len(x) < n:
        return None, None
    f, t, s = signal.spectrogram(x, RATE, nperseg=n, noverlap=n // 2, window='hann', mode='psd')
    keep = (f >= low) & (f < high)
    peaks, flat, weight = 0.0, 0.0, 0.0
    from scipy.ndimage import median_filter
    floors = median_filter(s, size=(2 * around + 1, 1), mode='nearest')
    for frame, floor in zip(s.T, floors.T):
        if np.sum(frame) <= 0:
            continue
        band = frame[keep]
        standing = band > floor[keep] * 10 ** (over_db / 10)
        energy = float(np.sum(band))
        if energy <= 0:
            continue
        peaks += float(np.sum(band[standing]))
        flat += energy * float(np.exp(np.mean(np.log(band + 1e-30))) / np.mean(band))
        weight += energy
    if weight <= 0:
        return None, None
    return round(100.0 * peaks / weight, 1), round(flat / weight, 3)


def rhythm(x):
    env = envelope(x, 0.05)
    if len(env) < 40:
        return None, 0.0
    e = env - np.mean(env)
    if np.std(e) < 1e-12:
        return None, 0.0
    ac = np.correlate(e, e, 'full')[len(e) - 1:]
    ac = ac / ac[0]
    lo, hi = 5, min(len(ac) // 2, 400)
    if hi <= lo:
        return None, 0.0
    i = lo + int(np.argmax(ac[lo:hi]))
    if i == lo or ac[i] < 0.3:
        return None, round(float(ac[i]), 2)
    return round(i * 0.05, 2), round(float(ac[i]), 2)


def frames_db(x):
    f, t, s = spectrogram(x)
    edges = np.geomspace(LOW_HZ, HIGH_HZ, 41)
    rows = [np.mean(s[(f >= a) & (f < b)], axis=0) if np.any((f >= a) & (f < b)) else np.zeros(len(t)) for a, b in zip(edges[:-1], edges[1:])]
    return t, 10.0 * np.log10(np.maximum(np.array(rows), 1e-14))


def repeats(x):
    t, m = frames_db(x)
    if len(t) < 60:
        return None, 0.0
    step = t[1] - t[0]
    m = m - m.mean(axis=1, keepdims=True)
    lo = int(1.0 / step)
    hi = len(t) // 2
    if hi <= lo:
        return None, 0.0
    best, at = -1.0, None
    for lag in range(lo, hi):
        a, b = m[:, :-lag].ravel(), m[:, lag:].ravel()
        c = float(np.corrcoef(a, b)[0, 1])
        if c > best:
            best, at = c, lag
    if at == lo:
        return None, round(best, 2)
    return round(at * step, 2), round(best, 2)


def halves(x):
    if len(x) < RATE:
        return None
    h = len(x) // 2
    _, a = spectrum(x[:h])
    _, b = spectrum(x[h:])
    da, dbb = 10 * np.log10(a + 1e-20), 10 * np.log10(b + 1e-20)
    da, dbb = da - np.max(da), dbb - np.max(dbb)
    keep = (da > -60) | (dbb > -60)
    return round(float(np.sqrt(np.mean((da[keep] - dbb[keep]) ** 2))), 1)


def level(x):
    env = envelope(x, 1.0) if len(x) > RATE else np.array([np.sqrt(np.mean(x ** 2))])
    loudest = float(np.max(env)) if len(env) else 0.0
    return x * (10 ** (-20 / 20) / loudest) if loudest > 0 else x


def draw(ax, x, title, seconds, colorbar=False):
    import matplotlib.ticker as ticker
    y = level(x)
    f, t, s = spectrogram(y)
    keep = (f >= LOW_HZ) & (f <= HIGH_HZ)
    shade = ax.pcolormesh(t, f[keep], 10 * np.log10(np.maximum(s[keep], 1e-14)), shading='auto', cmap='magma', vmin=FLOOR_DB, vmax=TOP_DB)
    ax.set_yscale('log')
    ax.set_ylim(LOW_HZ, HIGH_HZ)
    ax.set_xlim(0, seconds)
    ax.yaxis.set_major_locator(ticker.FixedLocator([50, 100, 200, 500, 1000, 2000, 5000, 10000]))
    ax.yaxis.set_major_formatter(ticker.FixedFormatter(['50', '100', '200', '500', '1k', '2k', '5k', '10k']))
    ax.set_ylabel('pitch (Hz)')
    ax.set_title(title, fontsize=9, loc='left')
    env = db(envelope(y, 0.05))
    twin = ax.twinx()
    twin.plot(np.arange(len(env)) * 0.05, env, color='#9fe', lw=0.8)
    twin.set_ylim(-70, 0)
    twin.set_yticks([])
    return shade


def sheet(out, ours, reals, title, lines, seconds=12.0, before=None, round1=None, known=None):
    import matplotlib
    matplotlib.use('Agg')
    import matplotlib.pyplot as plt
    named = ([('before', before)] if before else []) + ([('round 1', round1)] if round1 else []) + [('after' if before else 'ours', ours)] + [('real', r) for r in reals]
    clips = [(label + ': ' + path, read(path, seconds)) for label, path in named]
    n = len(clips)
    fig = plt.figure(figsize=(12, 2.4 * n + 2.8), dpi=80)
    grid = fig.add_gridspec(n + 1, 1, height_ratios=[1] * n + [1.1], hspace=0.35)
    shade = None
    for k, (name, x) in enumerate(clips):
        ax = fig.add_subplot(grid[k])
        label, path = name.split(': ', 1)
        shade = draw(ax, x, (label.upper() if label != 'real' else 'real') + '  ' + path.replace('\\', '/').split('/')[-1], seconds)
        if k == n - 1:
            ax.set_xlabel('seconds (each shown at the same loudness: its loudest second at -20 dB; the line is its loudness)')
    fig.colorbar(shade, ax=fig.axes, fraction=0.015, pad=0.01, label='dB')
    table = fig.add_subplot(grid[n])
    table.axis('off')
    keys = ['loud_db', 'bright_hz', 'noisiness', 'attack_ms', 'fade_ms', 'swing_db', 'rhythm_s', 'repeats_after_s', 'repeats_alike', 'mid_peaks_pct', 'events_per_s']
    head = ['', 'loud dB', 'bright Hz', 'noisy 0-1', 'attack ms', 'fade ms', 'swing dB', 'rhythm s', 'repeats s', 'alike', 'peaks %', 'events/s'] + BAND_NAMES
    rows = []
    for k, (name, x) in enumerate(clips):
        path = name.split(': ', 1)[1]
        nm = (known or {}).get(path) or numbers(read(path))
        label = named[k][0]
        rows.append([label if label != 'real' else 'real %d' % (k - len(named) + len(reals) + 1)] + [str(nm.get(key)) for key in keys] + [str(nm['bands_pct'][b]) for b in BAND_NAMES])
    t = table.table(cellText=rows, colLabels=head, loc='upper center', cellLoc='center')
    t.auto_set_font_size(False)
    t.set_fontsize(7)
    t.scale(1, 1.2)
    fig.text(0.01, 1.0 - 0.45 / fig.get_figheight(), '\n'.join(lines), fontsize=10, va='top', ha='left', wrap=True)
    fig.suptitle(title, fontsize=12, x=0.01, ha='left')
    fig.savefig(out)
    plt.close(fig)


def main(argv):
    if len(argv) < 2:
        print('picture.py numbers <wav> | one <wav> <out.png> | sheet <spec.json>')
        return 1
    if argv[0] == 'numbers':
        print(json.dumps(numbers(read(argv[1]))))
        return 0
    if argv[0] == 'one':
        sheet(argv[2], argv[1], [], argv[1], [])
        return 0
    if argv[0] == 'sheet':
        spec = json.load(open(argv[1], encoding='utf-8'))
        sheet(spec['out'], spec['ours'], spec.get('reals', []), spec.get('title', ''), spec.get('lines', []), spec.get('seconds', 12.0), spec.get('before'), spec.get('round1'), spec.get('known'))
        return 0
    print('unknown: ' + argv[0])
    return 1


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))
