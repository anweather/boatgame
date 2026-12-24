# Mixes the film's sound from the three cities' own clips, laid by the shots of shots.json, and hums two notes with the third left free until the end (ReefHum.cs, brief 336, in numbers). Usage: python3 sound.py <repository> <clips folder, filled from the branches when empty> <out.wav>. Needs numpy, scipy and ffmpeg.
import base64, json, os, subprocess, sys
from concurrent.futures import ThreadPoolExecutor
import numpy as np
from scipy.signal import butter, fftconvolve, sosfilt
from scipy.io import wavfile

here = os.path.dirname(os.path.abspath(__file__))
repo, clips, out = sys.argv[1:4]
Rate, Tail = 48000, 3.5
Sources = {
    'peak': ('origin/pages/peak', 'sound-peak-hanging'),
    'deep': ('origin/feature/the-deep-by-ear', 'tools/deep-by-ear/page/clips'),
    'dark': ('origin/pages/dark-by-ear', 'clips'),
}


def fetched():
    os.makedirs(clips, exist_ok=True)
    if os.path.exists(os.path.join(clips, 'told.json')):
        return json.load(open(os.path.join(clips, 'told.json')))
    show = lambda ref, f: subprocess.run(['git', '-C', repo, 'show', f'{ref}:{f}'], capture_output=True, check=True).stdout
    told, files = {}, []
    for city, (ref, stem) in Sources.items():
        said = json.loads(show(ref, f'{stem}.json'))
        for i in range(said['parts']):
            for name, text in json.loads(show(ref, f'{stem}-{i}.json')).items():
                file = os.path.join(clips, f'{city}-{name}')
                open(f'{file}.mp3', 'wb').write(base64.b64decode(text))
                files.append(file)
        told.update({f'{city}-{k}': v for k, v in said['clips'].items()})
    with ThreadPoolExecutor(3) as pool:
        list(pool.map(lambda f: subprocess.run(['ffmpeg', '-y', '-loglevel', 'error', '-i', f'{f}.mp3', '-ar', str(Rate), '-ac', '2', f'{f}.wav'], check=True), files))
    json.dump(told, open(os.path.join(clips, 'told.json'), 'w'))
    return told


told = fetched()
shots, at = {}, 0
for s in json.load(open(os.path.join(here, 'shots.json')))['shots']:
    shots[s['name'][3:]] = (at, at + s['seconds'])
    at += s['seconds']
End = at
size = int((End + Tail) * Rate)
dry, hall, close, sea = (np.zeros((size, 2)) for _ in range(4))
kept = {}


def clip(name):
    if name not in kept:
        kept[name] = wavfile.read(os.path.join(clips, f'{name}.wav'))[1] / 32768
    return kept[name]


def shaped(a, low, high):
    if low:
        a = sosfilt(butter(2, low, 'low', fs=Rate, output='sos'), a, axis=0)
    if high:
        a = sosfilt(butter(2, high, 'high', fs=Rate, output='sos'), a, axis=0)
    return a


def lay(a, t, db, pan=0.0, to=None):
    to = dry if to is None else to
    i = int(t * Rate)
    a = a[: max(0, size - i)] * 10 ** (db / 20) * np.array([min(1, 1 - pan), min(1, 1 + pan)])
    to[i : i + len(a)] += a


def bed(name, t0, t1, db, comes=0.4, goes=0.4, low=None, high=None, pan=0.0, to=None, skip=0.0):
    a = clip(name)
    a = a[int(0.15 * Rate) :]
    need = int((t1 - t0) * Rate)
    a = np.tile(a, (need // len(a) + 2, 1))[int(skip * Rate) :][:need]
    a = shaped(a, low, high)
    n = np.arange(need) / Rate
    env = np.clip(n / max(comes, 0.06), 0, 1) * np.clip((n[-1] - n) / max(goes, 0.06), 0, 1)
    lay(a * np.sin(env * np.pi / 2)[:, None], t0, db, pan, to)


def one(name, take, t, db, pan=0.0, low=None, high=None, to=None, seconds=None):
    takes = told[name]['takes']
    twice = 0.5 if sum(takes[-1]) > 1.5 * len(clip(name)) / Rate else 1
    from_, long_ = (v * twice for v in takes[take % len(takes)])
    a = clip(name)[int(from_ * Rate) : int((from_ + min(long_, seconds or 99)) * Rate)].copy()
    n = min(len(a) // 3, int(0.04 * Rate))
    a[-n:] *= np.linspace(1, 0, n)[:, None]
    lay(shaped(a, low, high), t, db, pan, to)


def soft(u):
    u = np.clip(u, 0, 1)
    return u * u * (3 - 2 * u)


def hums(t, hz, seconds, db, comes, goes, pan=0.0, low=None, to=None, purrs=16.0, rough=0.3):
    n = np.arange(int((seconds + goes + 0.1) * Rate)) / Rate
    both = []
    for side in (-1, 1):
        own, purr = hz * (1 + side * 0.0045), purrs * (1 + side * 0.009)
        env = soft(n / comes) * (1 - soft((n - seconds) / goes))
        shakes = 1 - rough + rough * (0.5 + 0.5 * np.cos(2 * np.pi * purr * n)) ** 1.6 * 1.5
        phase = 2 * np.pi * (own * n + 0.0016 * own * np.sin(2 * np.pi * 0.8 * n))
        rings = lambda f: sum(m / (1 + ((f - c * 1.15) / w) ** 2) for c, w, m in ((165, 70, 1), (340, 85, 0.55), (610, 120, 0.2)))
        both.append(env * shakes * sum(rings(own * (h + 1)) / (h + 1) ** 0.35 * np.sin(phase * (h + 1) + h * h * 0.7 + side * 0.3 * h) for h in range(14) if own * (h + 1) < 1020))
    lay(shaped(0.17 * np.stack(both, 1), low or 1200, None), t, db, pan, to)


Ground, Chord = 165.0, (1.0, 1.5, 2.5)


def two(t, db, pan=0.0, low=None, to=None, seconds=2.2):
    hums(t, Ground * Chord[0], seconds, db, 0.3, 1.0, pan, low, to)
    hums(t + 0.35, Ground * Chord[1], seconds - 0.3, db - 1.5, 0.35, 1.0, pan, low, to)


a, b = shots['grey']
bed('peak-thrum', a, b + 0.3, -15, 1.5, 0.5, high=90)
bed('peak-lee', a, b, -26, 2.0, 0.5)
bed('peak-rush', a + 2, b + 0.2, -22, 3.0, 0.3)
for k, (t, p) in enumerate(((0.7, -0.3), (2.7, 0.35), (4.6, -0.2))):
    one('peak-creak', k, a + t, -15, p, seconds=1.8)
for k, t in enumerate((1.9, 2.8, 4.3)):
    one('peak-drip', k, a + t, -16, 0.2)
two(a + 2.7, -19, 0.35, 900)

a, b = shots['town']
bed('peak-gutter', a - 0.2, b + 0.2, -14, 0.4, 0.5, pan=-0.3)
bed('peak-market', a, b, -25, 0.4, 1.0, low=1800)
bed('peak-edge', a, b + 0.3, -20, 0.8, 0.4)
one('peak-call', 0, a + 1.2, -20, -0.4)
one('peak-creak', 5, a + 3.4, -18, 0.4, seconds=2.2)
one('peak-voices', 2, a + 3.9, -22, -0.5)
one('peak-children', 1, a + 0.3, -20, 0.4)

a, b = shots['pour']
bed('peak-rush', a - 0.1, b + 0.2, -15, 0.8, 0.4, low=2600)
bed('peak-lee', a, b, -19, 0.6, 0.4)
bed('peak-runnel', a, b, -27, 0.5, 0.4, pan=0.3)
one('peak-creak', 4, a + 1.9, -20, 0.4, seconds=1.8)

a, b = shots['run']
leaves = a + 3.3
bed('peak-edge', a - 0.2, leaves + 0.4, -11, 0.4, 0.5)
bed('peak-cloth', a, leaves + 0.6, -17, 0.4, 0.8)
one('peak-boards-work', 1, a + 0.4, -14, -0.2)
for k in range(8):
    one('peak-hollow', k + 2, a + 1.95 + k * 0.165, -9 + 0.3 * k, 0.1 * (-1) ** k, seconds=0.35)
bed('peak-edge', leaves + 0.5, b + 0.2, -24, 1.5, 0.3, high=300)
bed('peak-cloth', leaves + 1.5, b + 0.3, -29, 1.5, 0.3)

a, b = shots['white']
bed('peak-lee', a - 0.1, b, -21, 0.2, 0.3, low=1500)
for k in range(4):
    one('peak-leaf-drops', k, a + 0.3 + 0.55 * k, -17, 0.3 * (-1) ** k)

a, b = shots['blue']
bed('peak-edge', a, b + 0.1, -16, 0.6, 0.3, high=250)
bed('peak-shore', a + 0.4, b + 0.3, -20, 2.5, 0.4, low=2500)

a, b = shots['mouth']
bed('dark-sea', a - 0.05, b, -13, 0.1, 0.6, to=hall)
bed('dark-lap', a, b, -15, 0.2, 0.3, to=close)
one('dark-wade', 0, a + 0.8, -15, -0.2)
one('dark-wade', 3, a + 2.2, -15, 0.2)
one('dark-drop', 5, a + 1.6, -13, 0.4, to=hall)
one('dark-breath-in', 0, b - 0.3, -11)

a, b = shots['dive']
one('dark-submerge', 0, a - 0.12, -10)
bed('dark-under', a + 0.1, b + 0.05, -15, 0.3, 0.1, low=900)
for k in range(3):
    one('deep-heart', k, a + 1.1 + k * 1.05, -11, low=300)
one('deep-bubbles', 1, a + 1.0, -19, 0.2, low=2500)
one('deep-bubbles', 3, a + 3.0, -21, -0.2, low=2500)

a, b = shots['crack']
one('dark-breath-in', 2, a + 0.05, -11, to=close)
one('dark-breath-out', 0, a + 1.0, -12, to=close)
one('dark-breath-in', 1, a + 2.5, -13, to=close)
one('dark-breath-out', 2, a + 3.3, -14, to=close)
for k, t in enumerate((0.5, 1.5, 2.3, 3.1, 4.0)):
    one('dark-scrape' if k % 2 else 'dark-cloth', k + 1, a + t, -13, 0.35 * (-1) ** k, to=close)
    one('dark-step', k, a + t + 0.35, -13, 0, to=close)
one('dark-drop', 3, a + 2.9, -15, 0.3, to=hall)

a, b = shots['ledge']
opens = a + 2.6
for k, t in enumerate((0.2, 0.85, 1.5, 2.15, 2.8, 3.45, 4.1)):
    one('dark-step', k + 3, a + t, -11 - k * 0.6, 0.08 * (-1) ** k, to=close if t < 2.4 else hall)
one('dark-breath-out', 1, a + 4.7, -17)
bed('dark-murmur', a + 0.4, shots['light'][0] + 0.2, -14, 5.0, 0.3)
bed('dark-murmur', opens, b + 0.2, -24, 2.5, 0.3, to=hall)
one('dark-hammer', 1, a + 4.6, -14, 0.4, to=hall)
one('dark-hammer', 2, a + 5.3, -14, 0.4, to=hall)
two(a + 5.0, -20, -0.35, 900, to=hall, seconds=1.8)

a, b = shots['light']
bed('dark-murmur', a, b + 0.4, -14, 0.2, 0.8, skip=8)
bed('dark-talkers', a + 0.5, b, -23, 2.0, 0.8, low=2500, to=hall)
one('dark-boat', 1, a + 1.4, -13, 0.3, to=hall)
one('dark-hammer', 4, a + 0.5, -17, 0.4, to=hall)
one('dark-call', 0, a + 3.4, -17, -0.2, low=2500, to=hall)
bed('dark-stream', a, b, -30, 0.4, 0.4, pan=0.3)

a, b = shots['boat']
bed('dark-lap', a - 0.1, b + 0.1, -14, 0.3, 0.2)
bed('dark-murmur', a, b, -20, 0.3, 0.5, skip=15)
one('dark-wade', 2, a + 0.6, -19, -0.3, low=2500)
one('dark-wade', 4, a + 2.5, -19, 0.3, low=2500)
one('dark-boat', 0, a + 1.7, -16, 0.2, to=hall)
one('dark-hammer', 5, a + 3.0, -20, 0.4, to=hall)

a, b = shots['hangs']
one('deep-shuts', 0, a - 0.05, -9)
bed('deep-body', a, b, -18, 0.3, 0.1)
bed('deep-crackle', a + 0.3, b, -14, 1.0, 0.1)
one('deep-bubbles', 0, a + 0.9, -15, -0.3, low=4000)
one('peak-creak', 6, a + 1.8, -18, 0.2, low=600, seconds=1.6, to=sea)

a, b = shots['bell']
bed('deep-pool', a, b + 0.1, -14, 0.2, 0.2)
for k, t in enumerate((0.6, 2.4, 4.2)):
    one('peak-creak', k + 2, a + t, -15, 0.2, low=3000, seconds=1.5, to=close)
one('deep-breath-in', 0, a + 1.6, -14, to=close)
one('deep-breath-out', 1, a + 2.7, -15, to=close)
one('deep-breath-in', 1, b - 1.1, -10, to=close)
bed('deep-body', a + 0.5, b, -24, 2.0, 0.3)

a, b = shots['lamps']
last = shots['follows'][1]
one('deep-shuts', 1, a - 0.05, -10)
bed('deep-body', a, last + 0.6, -18, 0.3, 1.2)
bed('deep-crackle', a + 0.3, last + 0.4, -13, 1.0, 1.0)
two(a + 0.9, -19, -0.4, 1000, to=sea, seconds=1.9)
hums(a + 3.4, Ground * 1.25, 1.0, -26, 0.4, 0.8, 0.5, 800, sea)
one('deep-bubbles', 3, a + 2.6, -17, 0.2, low=4000)

a, b = shots['follows']
one('deep-bubbles', 2, a + 0.5, -15, -0.3, low=3500)
one('deep-bubbles', 4, a + 2.9, -18, -0.1, low=3500)
for k in range(5):
    one('deep-heart', k, a + 0.5 + k * 1.2, -15, low=300)
two(b - 3.1, -15, -0.15, to=sea, seconds=3.0)
hums(b + 0.6, Ground * Chord[2], 1.25, -10.5, 0.3, 1.45, 0.1, None, sea)


def answer(seconds, dull, before, seed):
    n = np.arange(int(seconds * 1.1 * Rate)) / Rate
    noise = np.random.default_rng(seed).standard_normal((len(n), 2)) * (10 ** (-3 * n / seconds))[:, None]
    noise = shaped(noise, dull, 150)
    noise = np.concatenate([np.zeros((int(before * Rate), 2)), noise])
    return noise / np.sqrt((noise**2).sum(0).mean())


def sent(room, share, *how):
    ir = answer(*how)
    return room + share * np.stack([fftconvolve(room[:, c], ir[:, c])[:size] for c in (0, 1)], 1)


mixed = dry + sent(hall, 0.9, 4.5, 2600, 0.06, 1) + sent(close, 0.35, 0.35, 4000, 0.004, 2) + sent(sea, 0.45, 1.6, 1200, 0.02, 3)
mixed = shaped(mixed, None, 45)
fine = Rate // 100
loud = np.sqrt(np.convolve((mixed**2).mean(1), np.ones(fine * 20) / (fine * 20), 'same') + 1e-9)
mixed *= (np.clip(loud / 0.09, 1, None) ** -0.4)[:, None]
heard = shaped(mixed, None, 120)
level = lambda t0, t1: 20 * np.log10(np.sqrt((heard[int(t0 * Rate) : int(t1 * Rate)] ** 2).mean()) + 1e-9)
leap = level(shots['run'][0], shots['run'][0] + 3.6)
spans = [*[(n, *ab) for n, ab in shots.items()], ('third', End, End + Tail)]
steps = [min(0, leap - 1.5 - level(t0 + 0.3, t1 - 0.3)) if n != 'run' else 0 for n, t0, t1 in spans]
times = [t for _, t0, t1 in spans for t in (t0 + 0.12, t1 - 0.12)]
mixed *= 10 ** (np.interp(np.arange(size) / Rate, times, np.repeat(steps, 2)) / 20)[:, None]
mixed[-int(0.25 * Rate) :] *= np.linspace(1, 0, int(0.25 * Rate))[:, None]
rough = f'{out}.rough.wav'
wavfile.write(rough, Rate, mixed.astype(np.float32))


def measured(file):
    said = subprocess.run(['ffmpeg', '-nostats', '-i', file, '-af', 'ebur128=peak=true', '-f', 'null', '-'], capture_output=True, text=True).stderr
    tell = lambda name: float(said[said.rindex(name) :].split(':')[1].split()[0])
    return tell('I:'), tell('Peak:')


gain = -16 - measured(rough)[0]
for _ in range(3):
    subprocess.run(['ffmpeg', '-y', '-loglevel', 'error', '-i', rough, '-af', f'volume={gain}dB,aresample=192000,alimiter=limit=0.62:attack=4:release=120:level=false,aresample={Rate}', '-c:a', 'pcm_s16le', out], check=True)
    whole, peak = measured(out)
    gain += -16 - whole
os.remove(rough)
mixed = wavfile.read(out)[1] / 32768
print(f'{whole} LUFS, true peak {peak} dB')
small = shaped(mixed.mean(1)[:, None], 9000, 300)[:, 0]
db = lambda v: round(20 * np.log10(np.sqrt((v**2).mean()) + 1e-9), 1)
print(f'{len(mixed) / Rate:.1f} s, peak {20 * np.log10(abs(mixed).max()):.1f} dB')
for name, (a, b) in [*shots.items(), ('third note', (End + 0.6, End + 2.6))]:
    i, j = int(a * Rate), int(b * Rate)
    print(f'{name:10} {a:5.1f}  whole {db(mixed[i:j])}  small speaker {db(small[i:j])}')
