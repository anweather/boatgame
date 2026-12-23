# What a real sound is, as numbers (T181): a recording's fingerprint (where its energy sits, how much of it is pure tones, how its loudness comes and goes fast and slow, how many separate sounds the ear picks out, whether it repeats), each sound's set of real recordings as the ground truth, a clip's distance from a set, the proof that the fingerprint holds (each real recording left out still lands with its own set, the known bad land outside), and the known bad made from the real ones (the same spectrum with no life, the real with bubbles on it, a short piece looped).
import json
import os
import sys

import numpy as np
from scipy import signal

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import picture

RATE = picture.RATE
SECONDS = 30.0
EDGES = [0, 125, 250, 500, 1000, 2000, 4000, 8000, RATE / 2]
MODS = [(0.05, 0.5), (0.5, 2.0), (2.0, 8.0), (8.0, 32.0)]
MEASURES = ['band<125', 'band125', 'band250', 'band500', 'band1k', 'band2k', 'band4k', 'band8k', 'centre', 'spread',
            'tonal', 'flatness', 'events', 'grain', 'swing', 'mod0.05', 'mod0.5', 'mod2', 'mod8', 'crest', 'band_kurtosis', 'repeats']
FLOOR = 0.05
TOP = 3
OWN_LEAST = 0.5
REPEATING = 0.25
APART = 2.0


def clip(path):
    x = picture.read(path, SECONDS)
    rms = np.sqrt(np.mean(x ** 2))
    return x / rms * 0.1 if rms > 0 else x


def bands(x):
    f, p = signal.welch(x, RATE, nperseg=4096)
    total = float(np.sum(p[f >= 30])) or 1e-20
    share = [float(np.sum(p[(f >= max(lo, 30)) & (f < hi)])) / total for lo, hi in zip(EDGES[:-1], EDGES[1:])]
    keep = f >= 30
    lf = np.log2(np.maximum(f[keep], 30.0))
    w = p[keep] / np.sum(p[keep])
    centre = float(np.sum(lf * w))
    spread = float(np.sqrt(np.sum(w * (lf - centre) ** 2)))
    return [float(np.log10(max(s, 1e-5))) for s in share], centre, spread


def tonal(x, low=150.0, high=6000.0, n=1024, over_db=10.0, around=12):
    from scipy.ndimage import median_filter
    f, t, s = signal.spectrogram(x, RATE, nperseg=n, noverlap=n // 2, window='hann', mode='psd')
    keep = (f >= low) & (f < high)
    floors = median_filter(s, size=(2 * around + 1, 1), mode='nearest')
    band, floor = s[keep], floors[keep]
    standing = band > floor * 10 ** (over_db / 10)
    energy = float(np.sum(band)) or 1e-30
    flat = np.exp(np.mean(np.log(band + 1e-30), axis=0)) / (np.mean(band, axis=0) + 1e-30)
    weights = np.sum(band, axis=0)
    return 100.0 * float(np.sum(band[standing])) / energy, float(np.sum(flat * weights) / (np.sum(weights) or 1e-30))


def envelope_db(x, step):
    return picture.db(picture.envelope(x, step))


def grain(x):
    e = envelope_db(x, 0.005)
    slow = np.convolve(e, np.ones(100) / 100, mode='same')
    d = (e - slow)[100:-100]
    return float(np.std(d)) if len(d) > 10 else 0.0


def swing(x):
    e = envelope_db(x, 0.5)
    return float(np.std(e)) if len(e) > 4 else 0.0


def modulation(x):
    step = 0.01
    e = picture.envelope(x, step)
    e = e / (np.mean(e) or 1e-12) - 1.0
    f, p = signal.welch(e, 1.0 / step, nperseg=min(len(e), 2048))
    total = float(np.sum(p[(f >= MODS[0][0]) & (f < MODS[-1][1])])) or 1e-20
    return [float(np.log10(max(np.sum(p[(f >= lo) & (f < hi)]) / total, 1e-5))) for lo, hi in MODS]


def crest(x):
    rms = np.sqrt(np.mean(x ** 2)) or 1e-12
    return float(picture.db(np.percentile(np.abs(x), 99.95) / rms))


def repeats(x, low_s=1.0):
    return comes_back(x, low_s)[0]


def comes_back(x, low_s=1.0):
    f, t, s = signal.spectrogram(x, RATE, nperseg=512, noverlap=512 - 96, window='hann', mode='psd')
    edges = np.geomspace(300, 10000, 21)
    rows = np.array([np.mean(s[(f >= a) & (f < b)], axis=0) for a, b in zip(edges[:-1], edges[1:])])
    m = 10 * np.log10(np.maximum(rows, 1e-14))
    m = m - m.mean(axis=1, keepdims=True)
    m = m - m.mean(axis=0, keepdims=True)
    n = m.shape[1]
    spec = np.fft.rfft(m, 2 * n, axis=1)
    ac = np.fft.irfft(np.abs(spec) ** 2, 2 * n, axis=1).sum(axis=0)[:n]
    lo, hi = int(low_s / (t[1] - t[0])), n // 2
    if hi <= lo or ac[0] <= 0:
        return 0.0, 0.0
    lags = np.arange(lo, hi)
    alike = ac[lo:hi] / (ac[0] * (n - lags) / n)
    at = int(np.argmax(alike))
    return float(max(0.0, alike[at])), float(lags[at] * (t[1] - t[0]))


def fingerprint(x):
    share, centre, spread = bands(x)
    tone, flat = tonal(x)
    ev, kurt = picture.events(x)
    mods = modulation(x)
    values = share + [centre, spread, float(np.log10(1.0 + tone)), flat, float(np.log10(1.0 + (ev or 0.0))), grain(x), swing(x)] + mods
    values += [crest(x) / 10.0, float(np.log(max(kurt or 3.0, 1.0))), repeats(x)]
    return dict(zip(MEASURES, [round(v, 4) for v in values]))


def spreads(sets, measures):
    out = {}
    for k in measures:
        dev = []
        for members in sets.values():
            v = np.array([m[k] for m in members])
            if len(v) > 1:
                dev.extend(np.abs(v - np.median(v)))
        out[k] = max(1.4826 * float(np.median(dev)), FLOOR) if dev else 1.0
    return out


def scales(sets, measures):
    pooled = spreads(sets, measures)
    out = {}
    for s, members in sets.items():
        out[s] = {}
        for k in measures:
            v = np.array([m[k] for m in members])
            own = 1.4826 * float(np.median(np.abs(v - np.median(v)))) if len(v) > 1 else pooled[k]
            out[s][k] = max(OWN_LEAST * pooled[k], own)
    return out


def distance(fp, members, scale, measures):
    centre = {k: float(np.median([m[k] for m in members])) for k in measures}
    z = np.sort(np.abs([(fp[k] - centre[k]) / scale[k] for k in measures]))[::-1]
    return float(np.mean(z[:TOP])) if TOP else float(np.sqrt(np.mean(z ** 2)))


def worst(fp, members, scale, measures, n=3):
    centre = {k: float(np.median([m[k] for m in members])) for k in measures}
    z = sorted(((abs(fp[k] - centre[k]) / scale[k], k, fp[k] - centre[k]) for k in measures), reverse=True)
    return [(k, round(d, 3), round(a, 1)) for a, k, d in z[:n]]


def radius(members, scale, measures):
    return max(distance(m, members[:i] + members[i + 1:], scale, measures) for i, m in enumerate(members))


def above(bad, real):
    return float(np.mean([[1.0 if b > r else 0.5 if b == r else 0.0 for r in real] for b in bad])) if bad and real else None


def proof(sets, bad, measures):
    scale = scales({s: list(v.values()) for s, v in sets.items()}, measures)
    rows = {}
    for s, members in sets.items():
        names = list(members)
        right, loo = 0, []
        for n in names:
            rest = [members[m] for m in names if m != n]
            d_own = distance(members[n], rest, scale[s], measures)
            others = {o: distance(members[n], list(sets[o].values()), scale[o], measures) for o in sets if o != s}
            nearest = min(others, key=others.get)
            right += d_own < others[nearest]
            loo.append((n, round(d_own, 2), nearest, round(others[nearest], 2)))
        r = max(d for _, d, _, _ in loo)
        outs = [(name, round(distance(fp, list(members.values()), scale[s], measures), 2)) for name, fp in bad.get(s, {}).items()]
        kinds = {}
        for kind in KINDS:
            ds = [d for name, d in outs if name.startswith(kind)]
            if ds:
                kinds[kind] = {'apart': round(above(ds, [d for _, d, _, _ in loo]), 2), 'out': sum(d > r for d in ds), 'of': len(ds)}
        rows[s] = {'radius': round(r, 2), 'loo_right': right, 'loo_of': len(names), 'loo': loo, 'kinds': kinds,
                   'bad_out': sum(d > r for _, d in outs), 'bad_of': len(outs), 'bad': outs}
    return scale, rows


KINDS = ['twin', 'bubbled', 'looped', 'heard bad']


def score(rows):
    loo = sum(r['loo_right'] for r in rows.values()) / max(1, sum(r['loo_of'] for r in rows.values()))
    apart = [np.mean([r['kinds'][k]['apart'] for r in rows.values() if k in r['kinds']]) for k in KINDS]
    apart = float(np.mean([a for a in apart if not np.isnan(a)]))
    return apart + 0.5 * loo, loo, apart


def clean(sets, bad, repeating=REPEATING, apart=APART, least=5):
    left_out = {}
    for s in sets:
        for n, fp in list(sets[s].items()):
            if fp['repeats'] > repeating and len(sets[s]) > least:
                left_out[n] = 'repeats itself (%.2f): an edited loop, not a field recording' % fp['repeats']
                del sets[s][n]
    _, rows = proof(sets, bad, MEASURES)
    for s, r in rows.items():
        middle = float(np.median([d for _, d, _, _ in r['loo']]))
        for n, d, _, _ in sorted(r['loo'], key=lambda row: -row[1]):
            if d > apart * middle and len(sets[s]) > least:
                left_out[n] = 'its set\'s outlier (%.2f, over %.1f times the set\'s middle %.2f)' % (d, apart, middle)
                del sets[s][n]
    for s in bad:
        for n in list(bad[s]):
            if any(n.endswith(' of ' + o) for o in left_out):
                del bad[s][n]
    return sets, bad, left_out


def choose(sets, bad, measures):
    kept = list(measures)
    dropped = []
    best = score(proof(sets, bad, kept)[1])
    while len(kept) > 4:
        trials = []
        for k in kept:
            trial = [m for m in kept if m != k]
            trials.append((score(proof(sets, bad, trial)[1]), k))
        (s, loo, b), k = max(trials, key=lambda t: (t[0][0], t[0][1]))
        if s + 1e-9 < best[0]:
            break
        kept.remove(k)
        dropped.append((k, round(s, 3)))
        best = (s, loo, b)
    return kept, dropped, best


def twin(x, seed):
    rng = np.random.default_rng(seed)
    spec = np.fft.rfft(x)
    phase = np.exp(2j * np.pi * rng.random(len(spec)))
    return np.fft.irfft(np.abs(spec) * phase, len(x))


def bubbled(x, seed, per_second=25.0, share_db=-10.0):
    rng = np.random.default_rng(seed)
    out = np.zeros(len(x))
    n = int(0.06 * RATE)
    t = np.arange(n) / RATE
    for _ in range(int(per_second * len(x) / RATE)):
        at = rng.integers(0, len(x) - n)
        hz = np.exp(rng.uniform(np.log(400), np.log(2500)))
        rise = hz * (1.0 + 0.3 * t / 0.015)
        out[at:at + n] += np.sin(2 * np.pi * np.cumsum(rise) / RATE) * np.exp(-t / rng.uniform(0.004, 0.012))
    gain = np.sqrt(np.mean(x ** 2) / (np.mean(out ** 2) + 1e-20)) * 10 ** (share_db / 20)
    return x + out * gain


def looped(x, piece_s=4.0, lap_s=0.25):
    piece, lap = int(piece_s * RATE), int(lap_s * RATE)
    p = x[:piece + lap].copy()
    fade = np.linspace(0, 1, lap)
    body = p[:piece].copy()
    body[:lap] = body[:lap] * np.sqrt(fade) + p[piece:piece + lap] * np.sqrt(1 - fade)
    return np.tile(body, int(np.ceil(len(x) / piece)))[:len(x)]


def made_bad(x, seed):
    return {'twin': twin(x, seed), 'bubbled': bubbled(x, seed), 'looped': looped(x)}


class Kept:
    def __init__(self, out):
        import os
        self.path = os.path.join(out, 'fingerprints.json')
        self.all = json.load(open(self.path, encoding='utf-8')) if os.path.exists(self.path) else {}

    def of(self, path, make=None):
        import os
        key = '%s|%d' % (os.path.abspath(path).replace('\\', '/'), int(os.path.getmtime(path))) if make is None else path
        if key not in self.all:
            self.all[key] = fingerprint(make() if make else clip(path))
            json.dump(self.all, open(self.path, 'w', encoding='utf-8'), indent=0)
        return self.all[key]


def load(spec_path, root):
    import os
    spec = json.load(open(spec_path, encoding='utf-8'))
    refs = os.path.join(root, spec['refs'])
    builds = os.path.join(root, spec['builds'])
    return spec, (lambda name: os.path.join(refs, name + '.wav')), (lambda name: os.path.join(builds, name + '.wav'))


def ground(spec_path, root, out):
    import os
    os.makedirs(out, exist_ok=True)
    spec, real, built = load(spec_path, root)
    kept = Kept(out)
    sets, bad, ours = {}, {}, {}
    for s, v in spec['sounds'].items():
        sets[s] = {n: kept.of(real(n)) for n in v['real'] if os.path.exists(real(n))}
        bad[s] = {}
        for i, n in enumerate(v['real']):
            if not os.path.exists(real(n)):
                continue
            x = clip(real(n))
            for kind, y in made_bad(x, 1000 + i).items():
                bad[s]['%s of %s' % (kind, n)] = kept.of('made:%s:%s' % (kind, n), lambda y=y: y / (np.sqrt(np.mean(y ** 2)) or 1) * 0.1)
        for n in v.get('bad', []):
            if os.path.exists(built(n)):
                bad[s]['heard bad: ' + n] = kept.of(built(n))
        ours[s] = {k: {n: kept.of(built(n)) for n in v.get(k, []) if os.path.exists(built(n))} for k in ('today', 'sound2')}
    sets, bad, left_out = clean(sets, bad)
    every = score(proof(sets, bad, MEASURES)[1])
    measures, dropped, best = choose(sets, bad, MEASURES)
    scale, rows = proof(sets, bad, measures)
    separation = {}
    for k in MEASURES:
        alone = proof(sets, bad, [k])[1]
        separation[k] = {'apart': round(score(alone)[2], 2), 'loo': round(score(alone)[1], 2)}
    result = {'left_out': left_out, 'measures': measures, 'dropped': dropped, 'scale': scale, 'score_all': every, 'score_kept': best,
              'separation': separation, 'sounds': rows, 'ours': {}}
    for s, kinds in ours.items():
        members = list(sets[s].values())
        result['ours'][s] = {k: {n: {'distance': round(distance(fp, members, scale[s], measures), 2), 'worst': worst(fp, members, scale[s], measures)}
                                 for n, fp in named.items()} for k, named in kinds.items()}
    json.dump(result, open(os.path.join(out, 'proof.json'), 'w', encoding='utf-8'), indent=1)
    return result


def scored(proof_path, spec_path, root, sound, wav, without=()):
    import os
    p = json.load(open(proof_path, encoding='utf-8'))
    spec, real, _ = load(spec_path, root)
    kept = Kept(os.path.dirname(proof_path))
    without = set(without) | set(p.get('left_out', {}))
    rest = [n for n in spec['sounds'][sound]['real'] if n not in without and os.path.exists(real(n))]
    members = [kept.of(real(n)) for n in rest]
    scale = p['scale'][sound]
    r = radius(members, scale, p['measures'])
    fp = fingerprint(clip(wav))
    own = [kept.of(real(n)) for n in without if n in spec['sounds'][sound]['real'] and n not in p.get('left_out', {}) and os.path.exists(real(n))]
    source = round(max(distance(o, members, scale, p['measures']) for o in own), 2) if own else None
    return {'sound': sound, 'wav': wav, 'distance': round(distance(fp, members, scale, p['measures']), 2), 'radius': round(r, 2), 'source': source,
            'against': rest, 'worst': worst(fp, members, scale, p['measures'], 4), 'tonal_pct': round(10 ** fp['tonal'] - 1, 1), 'events': round(10 ** fp['events'] - 1, 1)}


RENDERED = {'sea-calm': 'sea', 'sea-breeze': 'sea', 'sea-gale': 'sea', 'surf-calm': 'surf', 'surf-swell': 'surf',
            'rain-light': 'rain-light', 'rain-heavy': 'rain-heavy', 'stream': 'stream', 'falls': 'falls',
            'wind-breeze': 'wind', 'wind-gale': 'wind', 'fire': 'fire'}


def held_out(spec, part):
    plan = spec.get('parts', {}).get(part)
    sources = [src.get('in_set', os.path.splitext(src['file'])[0]) for src in plan['sources']] if plan else []
    return (plan['real_set'] if plan else part), sources


def scored_all(proof_path, spec_path, root, folder):
    spec, _, _ = load(spec_path, root)
    out = {}
    for name, part in RENDERED.items():
        wav = os.path.join(folder, name + '.wav')
        if os.path.exists(wav):
            sound, sources = held_out(spec, part)
            out[name] = scored(proof_path, spec_path, root, sound, wav, sources)
    return out


def main(argv):
    if argv[0] == 'scoreall':
        print(json.dumps(scored_all(argv[1], argv[2], argv[3], argv[4]), indent=1))
        return 0
    if argv[0] == 'ground':
        r = ground(argv[1], argv[2], argv[3])
        print(json.dumps({k: r[k] for k in ('measures', 'dropped', 'score_all', 'score_kept')}))
        return 0
    if argv[0] == 'score':
        print(json.dumps(scored(argv[1], argv[2], argv[3], argv[4], argv[5], argv[6:])))
        return 0
    if argv[0] == 'even':
        import soundfile
        x = picture.read(argv[1])
        start, seconds = int(float(argv[4]) * RATE), int(float(argv[3]) * RATE)
        y = x[start:start + seconds]
        y = y / (np.sqrt(np.mean(y ** 2)) or 1) * 0.1
        lap = int(0.3 * RATE)
        y[:lap] *= np.linspace(0, 1, lap)
        y[-lap:] *= np.linspace(1, 0, lap)
        soundfile.write(argv[2], np.clip(y, -1, 1).astype(np.float32), RATE, subtype='PCM_16')
        return 0
    if argv[0] == 'one':
        print(json.dumps(fingerprint(clip(argv[1]))))
        return 0
    if argv[0] == 'bad':
        import soundfile
        x = clip(argv[1])
        for kind, y in made_bad(x, int(argv[3])).items():
            soundfile.write('%s/%s.wav' % (argv[2], kind), (y / max(1.0, np.max(np.abs(y)) / 0.99)).astype(np.float32), RATE)
        return 0
    print('fingerprint.py one <wav> | bad <wav> <folder> <seed>')
    return 1


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))
