"""The home village's own three clips (-village-weather, unity/Assets/Resources/TownSound): the crickets, the birds before the sun and the loom, made from numbers; mono, looped by laying each loop's end over its beginning. Usage: python3 tools/sound/home-village.py [folder to write, else the game's]. Needs numpy and ffmpeg."""
import subprocess, sys, tempfile, os
import numpy as np

here = os.path.dirname(os.path.abspath(__file__))
game = os.path.join(here, '../../unity/Assets/Resources')
to = sys.argv[1] if len(sys.argv) > 1 else os.path.join(game, 'TownSound')
RATE = 22050
rng = np.random.default_rng(149)


def written(name, x, rms_db, kbps=64):
    x = x * 10 ** (rms_db / 20) / np.sqrt(np.mean(x ** 2))
    x = np.tanh(x * 1.1) / 1.1
    with tempfile.NamedTemporaryFile(suffix='.raw') as f:
        x.astype('<f4').tofile(f.name)
        subprocess.run(['ffmpeg', '-y', '-loglevel', 'error', '-f', 'f32le', '-ar', str(RATE), '-ac', '1', '-i', f.name, '-b:a', f'{kbps}k', os.path.join(to, name + '.mp3')], check=True)
    print(f'{name}: {len(x) / RATE:.1f} s, {20 * np.log10(np.sqrt(np.mean(x ** 2))):.1f} dB rms, {np.max(np.abs(x)):.2f} at most')


def looped(x, seconds, lap=1.0):
    n, m = int(seconds * RATE), int(lap * RATE)
    y = x[:n].copy()
    up = np.sqrt(np.linspace(0, 1, m))
    y[:m] = y[:m] * up + x[n:n + m] * up[::-1]
    return np.concatenate([y[-int(0.15 * RATE):], y, y[:int(0.4 * RATE)]])


def low(x, hz):
    f = np.fft.rfft(x)
    w = np.fft.rfftfreq(len(x), 1 / RATE)
    return np.fft.irfft(f / (1 + (w / hz) ** 4), len(x))


def crickets():
    seconds = 16.0
    n = int((seconds + 1.2) * RATE)
    t = np.arange(n) / RATE
    x = np.zeros(n)
    for hz, every, pulses, loud, off in [(4310, 0.86, 3, 1.0, 0.0), (4520, 1.07, 3, 0.7, 0.31), (4180, 0.97, 4, 0.55, 0.6), (3890, 1.33, 2, 0.4, 0.2), (4760, 0.79, 3, 0.35, 0.5)]:
        k = 0
        while k * every + off < seconds + 1.2:
            at = k * every + off + rng.normal(0, 0.02)
            for p in range(pulses):
                u = (t - at - p * 0.042) / 0.03
                live = (u > 0) & (u < 1)
                x[live] += loud * rng.uniform(0.8, 1.0) * np.sin(np.pi * u[live]) ** 2 * np.sin(2 * np.pi * hz * (1 - 0.012 * u[live]) * t[live])
            k += 1
    written('crickets', looped(x + 0.004 * rng.normal(size=n), seconds), -31)


def dawn():
    seconds = 24.0
    n = int((seconds + 1.2) * RATE)
    t = np.arange(n) / RATE
    x = np.zeros(n)
    for bird, (base, sweep, notes, each, rest, loud) in enumerate([(2350, 420, 5, 0.13, 2.9, 1.0), (3150, -650, 3, 0.2, 4.1, 0.7), (1750, 250, 2, 0.34, 5.3, 0.8), (3900, 900, 8, 0.07, 6.2, 0.45), (2050, -300, 4, 0.16, 3.7, 0.5)]):
        at = 0.4 + 0.7 * bird
        while at < seconds + 1.2:
            for k in range(notes):
                s, long_ = at + k * each * 1.25, each * rng.uniform(0.85, 1.1)
                u = (t - s) / long_
                live = (u > 0) & (u < 1)
                hz = base * rng.uniform(0.97, 1.03) + sweep * (u[live] - 0.5) + (120 if k % 2 else -80)
                x[live] += loud * np.sin(np.pi * u[live]) ** 1.5 * np.sin(2 * np.pi * np.cumsum(hz) / RATE)
            at += rest * rng.uniform(0.75, 1.3)
    far = np.zeros(n)
    for d, g in [(0.031, 0.35), (0.067, 0.25), (0.113, 0.18), (0.19, 0.1)]:
        m = int(d * RATE)
        far[m:] += g * x[:-m]
    written('dawn', looped(low(x + far, 5200) + 0.003 * rng.normal(size=n), seconds), -30)


def loom():
    parts, takes, at = [], [], 0.08
    for k in range(10):
        n = int(0.62 * RATE)
        t = np.arange(n) / RATE
        beat = np.zeros(n)
        for s, hz, loud, dies in [(0.0, 210 + 14 * (k % 3), 1.0, 0.05), (0.0, 540, 0.5, 0.022), (0.21, 180, 0.55, 0.06), (0.24, 460, 0.3, 0.02)]:
            u = t - s - rng.uniform(0, 0.012)
            live = u > 0
            beat[live] += loud * np.exp(-u[live] / dies) * np.sin(2 * np.pi * hz * u[live])
        slide = low(rng.normal(size=n), 2600) * np.where((t > 0.3) & (t < 0.52), np.sin(np.pi * (t - 0.3) / 0.22), 0) * 0.35
        parts += [np.zeros(int(0.08 * RATE)), beat + slide]
        takes.append([round(at, 4), 0.62])
        at += 0.70
    written('loom', np.concatenate(parts + [np.zeros(int(0.1 * RATE))]), -26)
    return takes


crickets()
dawn()
print('loom takes', loom())
