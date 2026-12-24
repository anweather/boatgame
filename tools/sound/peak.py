"""What the city above the clouds sounds like, made from numbers (tools/walk-page/heard/peak-hanging.json, by hear.mjs): thin water in split bamboo and where it falls into a barrel, wind over a height, a rope taking a load, cloth in the wind, and thunder from below; 22,050 a second, mono, WAV; no bells and nothing that tinkles. Usage: python3 tools/sound/peak.py <folder>"""
import os, sys, wave
import numpy as np

to, RATE = sys.argv[1], 22050
os.makedirs(to, exist_ok=True)
rng = np.random.default_rng(309)


def shaped(x, gain):
    f = np.fft.rfft(x)
    return np.fft.irfft(f * gain(np.fft.rfftfreq(len(x), 1 / RATE)), len(x))


def band(n, lo, hi, soft=0.35):
    return shaped(rng.standard_normal(n), lambda f: np.exp(-((np.log(np.maximum(f, 1) / np.sqrt(lo * hi)) / (np.log(hi / lo) * (0.5 + soft))) ** 4)))


def slow(n, hz, lo=0.0, hi=1.0):
    k = int(n / RATE * hz) + 4
    v = np.interp(np.arange(n) / RATE * hz, np.arange(k), rng.random(k))
    return lo + (hi - lo) * v


def looped(x, seconds, lap=1.5):
    n, m = int(seconds * RATE), int(lap * RATE)
    y, up = x[:n].copy(), np.sqrt(np.linspace(0, 1, m))
    y[:m] = y[:m] * up + x[n:n + m] * up[::-1]
    return np.concatenate([y[-int(0.15 * RATE):], y, y[:int(0.25 * RATE)]])


def written(name, x, rms_db):
    x = np.tanh(x * 10 ** (rms_db / 20) / np.sqrt(np.mean(x ** 2)) * 1.1) / 1.1
    with wave.open(os.path.join(to, name + '.wav'), 'wb') as w:
        w.setnchannels(1), w.setsampwidth(2), w.setframerate(RATE)
        w.writeframes((x * 32000).astype('<i2').tobytes())
    print(f'{name}: {len(x) / RATE:.1f} s, at most {np.abs(x).max():.2f}')


def gulps(n, each, low, high, long):
    x = np.zeros(n + RATE)
    for at in np.cumsum(rng.exponential(each, int(n / RATE / each))):
        i = int(at * RATE)
        if i >= n:
            break
        hz, d = low * (high / low) ** rng.random(), long * (0.5 + rng.random())
        t = np.arange(int(d * 5 * RATE)) / RATE
        t = t[:n + RATE - i]
        x[i:i + len(t)] += np.sin(2 * np.pi * hz * (t + 1.6 * t * t)) * np.exp(-t / d) * np.minimum(1, t / 0.003) * (0.2 + rng.random() ** 2)
    return x[:n]


n = 14 * RATE
runs = band(n, 900, 3600) * slow(n, 7, 0.5, 1) * 0.5 + band(n, 300, 900) * slow(n, 3, 0.4, 1) * 0.35
written('runnel', looped(runs / runs.std() * 0.55 + gulps(n, 0.022, 420, 1500, 0.012) * 1.3, 11), -23)
falls = band(n, 500, 5200) * slow(n, 9, 0.6, 1) + band(n, 160, 520) * slow(n, 4, 0.4, 1) * 0.8
written('spill', looped(falls / falls.std() * 0.7 + gulps(n, 0.016, 240, 800, 0.02) * 1.2, 11), -20)
n = 24 * RATE
gust = shaped(slow(n, 0.55), lambda f: 1.0 * (f < 3))
gust = np.clip((gust - gust.min()) / (gust.max() - gust.min()), 0, 1)
wind = band(n, 90, 420) * (0.25 + gust) + band(n, 420, 1150, 0.2) * gust ** 2 * 0.55 + band(n, 38, 90) * 0.5
written('height', looped(wind, 20, 2.5), -21)
cloth = np.zeros(n)
for at in np.cumsum(rng.exponential(0.34, 60)):
    i = int(at * RATE)
    if i + 6000 > n:
        break
    t = np.arange(6000) / RATE
    cloth[i:i + 6000] += band(6000, 140, 900) * np.exp(-t / (0.03 + 0.05 * rng.random())) * np.minimum(1, t / 0.008) * (0.3 + gust[i])
written('cloth', looped(cloth + band(n, 200, 800) * gust * 0.04, 20, 2), -25)
takes = []
for k in range(6):
    long = int(2.2 * RATE)
    t = np.arange(long) / RATE
    rate = 16 + 26 * np.sin(np.pi * np.minimum(1, t / (1.1 + 0.12 * k))) ** 2 * (0.7 + 0.1 * k)
    ticks = np.diff(np.floor(np.cumsum(rate) / RATE), prepend=0) * (0.6 + 0.4 * rng.random(long))
    ring = np.exp(-np.arange(900) / 90) * np.sin(2 * np.pi * (210 + 34 * k) * np.arange(900) / RATE) + 0.6 * np.exp(-np.arange(900) / 60) * np.sin(2 * np.pi * (560 + 50 * k) * np.arange(900) / RATE)
    takes.append(np.convolve(ticks, ring)[:long] * np.sin(np.pi * np.minimum(1, t / 1.5)) ** 0.6 * (t < 1.5))
written('creak', np.concatenate(takes), -24)
takes = []
for k in range(4):
    long = int(9 * RATE)
    t = np.arange(long) / RATE
    roll = sum(np.exp(-((t - at) / (0.35 + 0.5 * rng.random())) ** 2) * (0.4 + rng.random()) for at in 0.7 + np.sort(rng.random(7)) * 4.6)
    takes.append(band(long, 24, 105 + 14 * k, 0.5) * roll * np.minimum(1, (9 - t) / 2))
written('below', np.concatenate(takes), -19)
