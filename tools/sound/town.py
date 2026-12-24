# A town's sounds made from free recordings (docs/research/sound/<town>.json says which): `fetch` brings each recording, `make` cuts and mixes them into small mp3s, murmurs being real voices with their syllables out of order so that they say nothing, a loop kept with a little of its own end before it and of its start after it so that any stretch one loop long closes without a seam, or takes laid apart on one file; and `measure` holds each beside its real set by the fingerprint, looks for clicks at a loop's seam and for tones that stand or beat. The same bytes in, the same sounds out: every choice comes from the sound's own seed.
import json
import os
import subprocess
import sys
import urllib.parse
import urllib.request
from concurrent.futures import ProcessPoolExecutor, ThreadPoolExecutor

import numpy as np
import soundfile
from scipy import ndimage, signal

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

RATE = 44100
BEFORE, AFTER = 0.15, 0.25
GUARD = 0.08
MOST_BYTES = 14000000


def db(v):
    return 20 * np.log10(np.maximum(v, 1e-9))


def rms(x):
    return float(np.sqrt(np.mean(x ** 2))) or 1e-9


def heard(raw, name, start=0.0, end=None):
    return decoded(os.path.join(raw, name), start, None if end is None else end - start)


def decoded(path, start=0.0, seconds=None, rate=RATE):
    cmd = ['ffmpeg', '-v', 'fatal', '-ss', str(start), '-i', path] + (['-t', str(seconds)] if seconds else [])
    r = subprocess.run(cmd + ['-ac', '1', '-ar', str(rate), '-f', 'f32le', '-'], check=True, capture_output=True)
    return np.frombuffer(r.stdout, np.float32).astype(np.float64)


def between(x, low, high):
    if low:
        x = signal.sosfiltfilt(signal.butter(3, low, 'highpass', fs=RATE, output='sos'), x)
    if high:
        x = signal.sosfiltfilt(signal.butter(3, high, 'lowpass', fs=RATE, output='sos'), x)
    return x


def spectral(x, change):
    f, t, s = signal.stft(x, RATE, nperseg=2048, noverlap=1536)
    _, y = signal.istft(s * change(np.abs(s)), RATE, nperseg=2048, noverlap=1536)
    return y[:len(x)] if len(y) >= len(x) else np.pad(y, (0, len(x) - len(y)))


def untoned(x):
    def change(m):
        middle = np.median(m, axis=1)
        around = ndimage.median_filter(middle, 61, mode='nearest')
        floor = ndimage.median_filter(m, size=(41, 1), mode='nearest')
        standing = np.minimum(1.0, 1.4 * around / (middle + 1e-12))[:, None]
        return standing * np.minimum(1.0, 2.5 * floor / (m * standing + 1e-12))
    return spectral(x, change)


def notched(x):
    def change(m):
        middle = np.median(m, axis=1)
        return np.minimum(1.0, 1.1 * ndimage.median_filter(middle, 41, mode='nearest') / (middle + 1e-12))[:, None]
    return spectral(x, change)


def cleaned(x, over=1.6, floor=0.06):
    def change(m):
        noise = np.percentile(m, 25, axis=1)[:, None]
        share = np.clip(1 - (over * noise / (m + 1e-12)) ** 2, floor, 1)
        return ndimage.uniform_filter(share, (3, 3))
    return spectral(x, change)


def envelope(x, step=0.005):
    n = int(step * RATE)
    return np.sqrt(np.mean(x[:len(x) // n * n].reshape(-1, n) ** 2, axis=1)) + 1e-9


def pieces(plan, raw):
    out = []
    for s in plan['from']:
        name, a, b = s[:3]
        x = between(heard(raw, name, a, b), plan.get('low', 60), plan.get('high'))
        if plan.get('untoned'):
            x = untoned(x)
        if plan.get('notched'):
            x = notched(x)
        if plan.get('cleaned'):
            x = cleaned(x, plan['cleaned'])
        out.append(x / rms(x) * (s[3] if len(s) > 3 else 1.0))
    return out


def loop(plan, raw, rng):
    n, lap = int(plan['seconds'] * RATE), int(plan.get('lap', 1.2) * RATE)
    bank, out = pieces(plan, raw), np.zeros(n)
    layers = plan.get('layers', 2)
    for layer in range(layers):
        own = bank[layer % len(bank)::layers] or bank
        spans = max(2, round(plan['seconds'] / plan.get('span', 7)))
        hop = n / spans
        for k in range(spans):
            x = own[k % len(own)]
            long = min(int(hop) + lap, len(x))
            at = int(rng.random() * (len(x) - long + 1))
            y = x[at:at + long].copy()
            y *= (rms(x) / rms(y)) ** plan.get('evened', 0.5)
            fade = np.sin(0.5 * np.pi * (np.arange(lap) + 0.5) / lap)
            y[:lap] *= fade
            y[-lap:] *= fade[::-1]
            np.add.at(out, (int(k * hop + layer * hop / layers) + np.arange(long)) % n, y / np.sqrt(layers))
    if 'turns' in plan:
        turns = round(plan['seconds'] * plan['turns'])
        phase = 2 * np.pi * turns * np.arange(n) / n
        slip = 0.5 * np.sin(phase * 3 / turns) + 0.35 * np.sin(phase * 7 / turns + 1)
        push = 0.5 + 0.5 * np.sin(phase + slip)
        out *= 0.22 + 0.78 * push ** 1.6 + 0.1 * np.sin(2 * phase + 0.8)
    return out


def soft(x, most=0.89):
    over = np.abs(x) > most * 0.8
    y = x.copy()
    y[over] = np.sign(x[over]) * most * (0.8 + 0.2 * np.tanh((np.abs(x[over]) / most - 0.8) / 0.2))
    return y


def moths(plan, raw, rng):
    n = int(plan['seconds'] * RATE)
    out, noise = np.zeros(n), between(rng.standard_normal(3 * n), 350, 3200)[n:2 * n]
    t = np.arange(n) / RATE
    for k in range(plan['wings']):
        beats = round((22 + 16 * rng.random()) * plan['seconds'])
        beat = np.maximum(0, np.sin(2 * np.pi * beats * t / plan['seconds'] + 1.1 * np.sin(2 * np.pi * (3 + k % 5) * t / plan['seconds'] + k) + 6 * rng.random())) ** 3
        near = np.maximum(0, np.sin(np.pi * ((t / plan['seconds'] * (1 + k % 3) + rng.random()) % 1))) ** 6
        out += beat * near * np.roll(noise, rng.integers(n)) * (0.4 + rng.random())
    return out


def clock(plan, raw, rng):
    n = int(plan['seconds'] * RATE)
    out, t = np.zeros(n), np.arange(int(0.42 * RATE)) / RATE
    brass, case = ((1720, .011, .5), (2870, .008, .6), (4350, .005, .4), (6100, .003, .2)), ((148, .055, .5), (236, .05, .7), (413, .034, .5), (690, .02, .35))
    for k in range(int(plan['seconds'])):
        high = 1.0 if k % 2 == 0 else 0.86
        for late, loud in ((0.0, 1.0), (0.021 + 0.002 * rng.random(), 0.34), (0.052, 0.12)):
            y = np.zeros(len(t))
            for hz, dies, share in brass + case:
                y += share * (0.9 + 0.2 * rng.random()) * np.sin(2 * np.pi * hz * high * t + 6 * rng.random() * (hz > 1000)) * np.exp(-t / dies)
            y += 0.5 * between(rng.standard_normal(len(t)), 900, 7000) * np.exp(-t / 0.0022)
            at = int((k + late) * RATE)
            np.add.at(out, (at + np.arange(len(y))) % n, y * loud * np.minimum(1, t / 0.0004))
    return out


def onsets(x, least_db, apart):
    e = envelope(between(x, 200, None))
    level = db(e)
    ground = ndimage.percentile_filter(level, 30, size=301)
    top = ndimage.maximum_filter1d(level, max(3, int(apart / 0.005)))
    return [(i, level[i] - ground[i]) for i in np.nonzero((level == top) & (level - ground > least_db))[0]]


def strokes(plan, raw, rng):
    found, long, lead = [], int(plan['long'] * RATE), int(plan.get('lead', 0.03) * RATE)
    for x in pieces(plan, raw):
        for i, rise in onsets(x, plan.get('rise', 14), plan.get('apart', 0.25)):
            at = i * int(0.005 * RATE) - lead
            if at < 0 or at + long > len(x):
                continue
            y = x[at:at + long]
            tail = rms(y[-long // 5:]) / rms(y[:long // 3])
            found.append((rise - 12 * tail, i, y.copy()))
    found.sort(key=lambda f: -f[0])
    kept = found[plan.get('skip', 0):][:max(plan['takes'] * 2, 1)]
    if len(kept) < plan['takes']:
        raise SystemExit('only %d takes of %s' % (len(kept), plan['name']))
    kept = [kept[i] for i in np.linspace(0, len(kept) - 1, plan['takes']).astype(int)]
    out = []
    for _, _, y in kept:
        if 'pitch' in plan:
            y = signal.resample(y, int(len(y) / plan['pitch']))
        body = 6 if 'thud' in plan else 0
        if body:
            t = np.arange(len(y)) / RATE
            hz = plan['thud'] * (0.92 + 0.16 * rng.random())
            y = y / np.max(np.abs(y)) + 0.4 * np.sin(2 * np.pi * hz * t) * np.exp(-t / 0.035) * np.minimum(1, t / 0.006)
        if 'dulled' in plan:
            y = between(y, None, plan['dulled'])
        out.append(ended(y, plan.get('rises', 0.004), plan.get('dies', 0.5)))
    return out


def ended(y, rises, dies):
    a, b = int(rises * RATE), max(1, int(dies * len(y)))
    y = y.copy()
    y[:a] *= np.sin(0.5 * np.pi * np.arange(a) / a) ** 2
    y[-b:] *= np.cos(0.5 * np.pi * np.arange(b) / b) ** 2
    return y


def spans(plan, raw, rng):
    out = []
    for y in pieces(plan, raw):
        out.append(ended(y, plan.get('rises', 0.05), plan.get('dies', 0.3)))
    return out


def syllables(x):
    e = ndimage.gaussian_filter1d(db(envelope(x)), 3)
    loud = np.percentile(e, 80)
    dips = [i for i in range(1, len(e) - 1) if e[i] <= e[i - 1] and e[i] < e[i + 1]]
    step = int(0.005 * RATE)
    out = []
    for a, b in zip(dips[:-1], dips[1:]):
        if 0.09 <= (b - a) * 0.005 <= 0.42 and np.max(e[a:b]) > loud and voiced(x[a * step:b * step]):
            out.append((a, x[a * step:b * step]))
    return out


def voiced(y):
    if len(y) < 1500:
        return False
    z = signal.resample_poly(y, 1, 4)
    a = signal.correlate(z, z, 'full')[len(z) - 1:]
    lo, hi = int(RATE / 4 / 480), int(RATE / 4 / 80)
    return a[0] > 0 and np.max(a[lo:min(hi, len(a) - 1)]) > 0.42 * a[0]


def murmurs(plan, raw, rng):
    units = []
    for x in pieces(plan, raw):
        units.append(syllables(x))
    phrases, lap = [], int(0.018 * RATE)
    for k in range(plan['takes']):
        own = units[k % len(units)]
        middle = int(rng.integers(len(own)))
        near = sorted(range(len(own)), key=lambda i: abs(own[i][0] - own[middle][0]))[:12]
        count = int(rng.integers(plan['words'][0], plan['words'][1] + 1))
        said, last = [], -9
        while len(said) < count:
            fits = [i for i in near if i != last + 1 and i != last and i not in said[-4:]]
            last = int(fits[rng.integers(len(fits))])
            said.append(last)
        out = np.zeros(0)
        for j, i in enumerate(said):
            y = own[i][1] / rms(own[i][1]) * (0.75 + 0.5 * rng.random()) * (1 - 0.35 * j / count)
            y = ended(y, 0.018, lap / len(y))
            if len(out):
                rest = int((0.12 if rng.random() < 0.18 else 0) * RATE)
                out = np.concatenate([out, np.zeros(max(0, rest + len(y) - lap))])
                out[-len(y):] += y
            else:
                out = y
        phrases.append(ended(out, 0.02, 0.12))
    return phrases


MADE = {'loop': loop, 'moths': moths, 'clock': clock}
TAKEN = {'spans': spans, 'strokes': strokes, 'murmurs': murmurs}


def mp3(path, x, kbps):
    wav = path[:-4] + '.wav'
    soundfile.write(wav, np.clip(x, -1, 1).astype(np.float32), RATE, subtype='PCM_16')
    subprocess.run(['ffmpeg', '-v', 'error', '-y', '-i', wav, '-map_metadata', '-1', '-fflags', '+bitexact', '-flags:a', '+bitexact', '-c:a', 'libmp3lame', '-b:a', '%dk' % kbps, '-ac', '1', path], check=True)
    os.remove(wav)


def one(job):
    name, plan, raw, out = job
    plan = {**plan, 'name': name}
    rng = np.random.default_rng(plan['seed'])
    path = os.path.join(out, name + '.mp3')
    if plan['make'] in MADE:
        x = MADE[plan['make']](plan, raw, rng)
        x = soft(x / rms(x) * plan.get('rms', 0.1))
        a, b = int(BEFORE * RATE), int(AFTER * RATE)
        mp3(path, np.concatenate([x[-a:], x, x[:b]]), plan.get('kbps', 64))
        return name, {'file': name + '.mp3', 'loop': [BEFORE, len(x) / RATE]}
    if plan['make'] == 'whole':
        x = heard(raw, plan['from'][0][0])
        x = x / rms(x) * 0.1
        guard = np.zeros(int(GUARD * RATE))
        mp3(path, np.concatenate([guard, soft(x), guard]), plan.get('kbps', 64))
        return name, {'file': name + '.mp3', 'takes': [[GUARD, round(len(x) / RATE, 3)]]}
    takes, sheet, at = [], [], 0
    for y in TAKEN[plan['make']](plan, raw, rng):
        e = envelope(y)
        y = soft(y / np.sqrt(np.mean(np.sort(e)[-max(4, len(e) // 4):] ** 2)) * 0.16)
        guard = np.zeros(int(GUARD * RATE))
        takes.append([round((at + len(guard)) / RATE, 4), round(len(y) / RATE, 4)])
        sheet += [guard, y, guard]
        at += len(y) + 2 * len(guard)
    mp3(path, np.concatenate(sheet), plan.get('kbps', 64))
    return name, {'file': name + '.mp3', 'takes': takes}


def fetch(spec, raw):
    os.makedirs(raw, exist_ok=True)

    def bring(kv):
        name, r = kv
        to = os.path.join(raw, name)
        if os.path.exists(to):
            return
        if 'own' in r:
            return
        if 'git' in r:
            with open(to, 'wb') as f:
                f.write(subprocess.run(['git', 'show', r['git']], check=True, capture_output=True).stdout)
            return
        url = 'https://archive.org/download/%s/%s' % (r['item'], urllib.parse.quote(r['file']))
        ask = urllib.request.Request(url, headers={'User-Agent': 'sound-research/1.0', 'Range': 'bytes=0-%d' % MOST_BYTES})
        with open(to, 'wb') as f:
            f.write(urllib.request.urlopen(ask, timeout=90).read())
    with ThreadPoolExecutor(5) as pool:
        list(pool.map(bring, spec['recordings'].items()))


def make(spec, raw, out, only):
    os.makedirs(out, exist_ok=True)
    wanted = [(n, p, raw, out) for n, p in spec['clips'].items() if not only or n in only]
    kept = os.path.join(out, 'clips.json')
    made = json.load(open(kept)) if only and os.path.exists(kept) else {}
    with ProcessPoolExecutor(4) as pool:
        for name, told in pool.map(one, wanted):
            made[name] = told
    json.dump({n: made[n] for n in spec['clips'] if n in made}, open(kept, 'w'), indent=1)
    size = sum(os.path.getsize(os.path.join(out, c['file'])) for c in made.values())
    print('%d clips, %.2f MB' % (len(made), size / 1e6))


def main(argv):
    spec = json.load(open(argv[1], encoding='utf-8'))
    if argv[0] == 'fetch':
        fetch(spec, argv[2])
    elif argv[0] == 'make':
        make(spec, argv[2], argv[3], argv[4:])
    else:
        import town_measure
        town_measure.main(argv[0], spec, argv[2:])
    return 0


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))
