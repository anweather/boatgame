# The sounds of P17's page out of the voices' WAV files (Voices/): each line by the village, by the one who brings it, and by both, every one made equally loud (the measure of broadcast loudness, ITU-R BS.1770, over the sung part alone); the fire, the sea and the hums each at their own level; and all of it written as small scripts, since a page opened from a folder may not read other files. `python sounds.py <folder of WAVs> <page's sounds folder>`; it prints what it measured.
import base64, json, os, subprocess, sys, tempfile
import numpy as np
from scipy.io import wavfile
from scipy.signal import bilinear, lfilter, butter, sosfilt

FROM, TO = sys.argv[1:3]
SONG, HUM, FIRE, SEA, SURF, CREAK, BREATH = -21., -33., -34., -37., -36., -42., -34.
CEILING = 10 ** (-2.5 / 20)


def read(name):
    rate, x = wavfile.read(os.path.join(FROM, name + '.wav'))
    return rate, x.astype(float) / 32768


def weighted(x, rate):
    f, g, q = 1681.974, 3.99984, .7071752
    k = np.tan(np.pi * f / rate)
    vh, vb = 10 ** (g / 20), 10 ** (g / 20 * .4996667)
    a0 = 1 + k / q + k * k
    x = lfilter([(vh + vb * k / q + k * k) / a0, 2 * (k * k - vh) / a0, (vh - vb * k / q + k * k) / a0], [1, 2 * (k * k - 1) / a0, (1 - k / q + k * k) / a0], x)
    f, q = 38.13547, .5003270
    k = np.tan(np.pi * f / rate)
    a0 = 1 + k / q + k * k
    return lfilter([1, -2, 1], [1, 2 * (k * k - 1) / a0, (1 - k / q + k * k) / a0], x)


def loudness(x, rate):
    y = weighted(x, rate) ** 2
    n, hop = int(.4 * rate), int(.1 * rate)
    p = np.array([y[i:i + n].mean() for i in range(0, max(1, len(y) - n), hop)]) + 1e-12
    level = -.691 + 10 * np.log10(p)
    p = p[level > -70]
    p = p[-.691 + 10 * np.log10(p) > -.691 + 10 * np.log10(p.mean()) - 10]
    return -.691 + 10 * np.log10(p.mean())


def soft(x):
    over = np.abs(x) > CEILING * .7
    y = x.copy()
    k = CEILING * .7
    y[over] = np.sign(x[over]) * (k + (CEILING - k) * np.tanh((np.abs(x[over]) - k) / (CEILING - k)))
    return y


def at(x, rate, level):
    for _ in range(4):
        x = soft(x * 10 ** ((level - loudness(x, rate)) / 20))
    return x


def write(name, x, rate, kbps=80):
    with tempfile.TemporaryDirectory() as d:
        wavfile.write(d + '/a.wav', rate, (np.clip(x, -1, 1) * 32767).astype(np.int16))
        subprocess.run(['ffmpeg', '-v', 'error', '-y', '-i', d + '/a.wav', '-ac', '1', '-ar', '44100', '-b:a', f'{kbps}k', d + '/a.mp3'], check=True)
        coded = base64.b64encode(open(d + '/a.mp3', 'rb').read()).decode()
        subprocess.run(['ffmpeg', '-v', 'error', '-y', '-i', d + '/a.mp3', d + '/b.wav'], check=True)
        back_rate, back = wavfile.read(d + '/b.wav')
    open(os.path.join(TO, name + '.js'), 'w').write(f'keepSound({json.dumps(name)}, "{coded}");\n')
    back = back.astype(float) / 32768
    print(f'{name:22s} {len(x) / rate:5.1f} s  {loudness(back, back_rate):6.1f} LUFS  peak {20 * np.log10(np.abs(back).max() + 1e-9):5.1f} dB  {len(coded) // 1024} KB')


rate, _ = read('fire')
village = [read(f'village-{i}')[1] for i in range(1, 5)]
guests = {'hens': 4, 'bell': 2, 'seedlings': 1, 'boat': 1}
own = {g: read(g)[1] for g in guests}
even = lambda x: x * 10 ** ((-24 - loudness(x, rate)) / 20)

for i, v in enumerate(village):
    write(f'line-{i + 1}-village', at(v, rate, SONG), rate)
for g, line in guests.items():
    write(f'line-{line}-{g}', at(own[g], rate, SONG), rate)
    write(f'line-{line}-{g}-village', at(even(own[g]) + .55 * even(village[line - 1]), rate, SONG), rate)
    write(f'hum-{g}', at(read(g + '-hum')[1], rate, HUM), rate, 64)
both = even(own['seedlings']) + even(own['boat'])
write('line-1-both', at(both, rate, SONG), rate)
write('line-1-both-village', at(.75 * both + .55 * even(village[0]), rate, SONG), rate)
write('line-3-planer', at(read('planer')[1], rate, SONG - 7), rate)
write('breath', at(read('breath')[1], rate, BREATH), rate, 64)
for name, level, kbps in (('fire', FIRE, 80), ('sea', SEA, 56), ('surf', SURF, 56), ('creak', CREAK, 56)):
    x = read(name)[1]
    if name != 'fire':
        x = sosfilt(butter(2, 2600, 'low', fs=rate, output='sos'), x)
    write(name, at(x, rate, level), rate, kbps)
