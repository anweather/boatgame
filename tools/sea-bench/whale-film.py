# Joins a film's frames drawn by whale.mjs into an .mp4 with the sounds the game gives it (#1502): each breath as late and as loud as its way over the sea makes it, the breath drawn after it, the tail's water, over a low wash of the open sea so a quiet sound is judged against one. python3 tools/sea-bench/whale-film.py <frames' folder> <sounds' folder, soundrender's> <out.mp4> <frames a second> <the round's seconds at the first frame> <metres to her at a breath>
import subprocess
import sys
import tempfile
import wave
from pathlib import Path

import numpy as np

frames, sounds, out, fps, first, metres = Path(sys.argv[1]), Path(sys.argv[2]), sys.argv[3], float(sys.argv[4]), float(sys.argv[5]), float(sys.argv[6])
rate, late = 22050, metres / 343.0
seconds = len(list(frames.glob('*.png'))) / fps
track = np.zeros(int(seconds * rate) + 1)


def read(name):
    with wave.open(str(sounds / f'{name}.wav')) as w:
        data = np.frombuffer(w.readframes(-1), np.int16) / 32768.0
    return data[int(0.2 * rate):]


def lay(name, at, loud):
    data, begin = read(name) * loud, int((at - first) * rate)
    skip = max(0, -begin)
    begin = max(0, begin)
    end = min(len(track), begin + len(data) - skip)
    if end > begin:
        track[begin:end] += data[skip:skip + end - begin]


for breath in (6.0, 33.0, 60.0, 87.0):
    lay('whale-blow', breath + late, 0.95 * min(1.0, 45.0 / metres))
    lay('whale-draw', breath + late + 1.15, 0.5 * min(1.0, 10.0 / metres))
lay('whale-drip', 95.0, 0.5 * min(1.0, 9.0 / metres))
wash = np.convolve(np.random.default_rng(1502).standard_normal(len(track)), np.ones(40) / 40, 'same')
track += 0.05 * wash * (1.0 + 0.4 * np.sin(np.arange(len(track)) / rate * 0.9))
with tempfile.TemporaryDirectory() as folder:
    file = Path(folder) / 'sound.wav'
    with wave.open(str(file), 'wb') as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(rate)
        w.writeframes((np.clip(track, -1, 1) * 32767).astype(np.int16).tobytes())
    subprocess.run(['ffmpeg', '-y', '-loglevel', 'error', '-framerate', str(fps), '-i', str(frames / '%04d.png'), '-i', str(file), '-c:v', 'libx264', '-pix_fmt', 'yuv420p', '-crf', '25', '-c:a', 'aac', '-shortest', out], check=True)
