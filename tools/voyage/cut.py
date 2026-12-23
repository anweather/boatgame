# The voyage's cutter: lays the film named by cut.json (shots in order, each a drawn folder of frames, a clip, or a still under a slow move; then the sounds, each a part of a clip at its second) into one film. Usage: python3 tools/voyage/cut.py <out.mp4> [--places folder of worktrees] [--shots folder of drawn shots] [--size 1280x720] [--from s] [--to s] [--only-sound] [--crf 18] [--most 38 (megabytes, the bits shared out in two passes)]; tools/voyage/README.md says how each shot is drawn.
import argparse
import json
import subprocess
import wave
from concurrent.futures import ProcessPoolExecutor
from pathlib import Path

import numpy as np
from PIL import Image

HERE = Path(__file__).resolve().parent
RATE = 44100


def eased(t, how):
    if how == 'even':
        return t
    if how == 'out':
        return 1 - (1 - t) ** 2
    return t * t * (3 - 2 * t)


def graded(a, grade):
    if not grade:
        return a
    a = a.astype(np.float32) / 255
    gain, lift, bright, colour = grade.get('gain', [1, 1, 1]), grade.get('lift', [0, 0, 0]), grade.get('gamma', 1), grade.get('colour', 1)
    a = np.clip(a * np.array(gain, np.float32) + np.array(lift, np.float32), 0, 1) ** (1 / bright)
    grey = a @ np.array([0.2126, 0.7152, 0.0722], np.float32)
    a = grey[..., None] + (a - grey[..., None]) * colour
    return (np.clip(a, 0, 1) * 255 + 0.5).astype(np.uint8)


class Shot:
    def __init__(self, shot, roots, size, fps):
        self.shot, self.size, self.fps = shot, size, fps
        self.count = round(shot['seconds'] * fps)
        found = roots['shots'] / shot['name']
        self.frames = sorted(found.glob('*.png')) + sorted(found.glob('*.jpg')) if found.is_dir() and not shot.get('keepstill') else []
        self.still = None
        if not self.frames:
            if 'clip' in shot:
                kept = roots['shots'] / f".clip-{shot['name']}"
                if not kept.exists():
                    kept.mkdir(parents=True)
                    subprocess.run(['ffmpeg', '-loglevel', 'error', '-i', roots['places'] / shot['clip'], kept / '%05d.png'], check=True)
                self.frames = sorted(kept.glob('*.png'))
                self.rate = shot['rate']
            elif 'still' in shot:
                self.still = Image.open(roots['places'] / shot['still']).convert('RGB')
                if 'part' in shot:
                    self.still = self.still.crop(shot['part'])
        else:
            self.rate = shot.get('drawn', fps)

    def drawn(self):
        return self.still is None

    def at(self, i):
        w, h = self.size
        if self.still is None:
            n = self.shot.get('skip', 0) + i * self.rate / self.fps
            a = Image.open(self.frames[min(len(self.frames) - 1, int(n))]).convert('RGB')
            if a.size != (w, h):
                a = a.resize((w, h), Image.LANCZOS)
        else:
            t = eased(i / max(1, self.count - 1), self.shot.get('ease', 'even'))
            a0, b0 = self.shot.get('move', [[0.5, 0.5, 1], [0.5, 0.5, 0.9]])
            x, y, wide = (p + (q - p) * t for p, q in zip(a0, b0))
            sw, sh = self.still.size
            across = min(sw, sh * w / h) * wide
            step = across / w
            a = self.still.transform((w, h), Image.AFFINE, (step, 0, x * sw - across / 2, 0, step, y * sh - across * h / w / 2), Image.BICUBIC)
        a = graded(np.asarray(a), self.shot.get('grade'))
        light = 1.0
        if self.shot.get('fadein'):
            light *= min(1, max(0, (i / self.fps - self.shot.get('black', 0)) / self.shot['fadein']))
        if self.shot.get('fadeout'):
            left = (self.count - 1 - i) / self.fps - self.shot.get('blackend', 0)
            light *= min(1, max(0, left / self.shot['fadeout']))
        if light < 1:
            a = (a * eased(light, 'soft')).astype(np.uint8)
        return a


STATE = {}


def begin(film, roots, size, fps):
    STATE.update(film=film, roots=roots, size=size, fps=fps, shots={})


def shot_of(k):
    if k not in STATE['shots']:
        STATE['shots'][k] = Shot(STATE['film']['shots'][k], STATE['roots'], STATE['size'], STATE['fps'])
    return STATE['shots'][k]


def picture(asked):
    parts = [(shot_of(k).at(i), share) for k, i, share in asked]
    if len(parts) == 1:
        return parts[0][0].tobytes()
    (a, _), (b, s) = parts
    return (a + (b.astype(np.float32) - a) * s + 0.5).astype(np.uint8).tobytes()


def reel(film, fps):
    out, at = [], 0
    for k, shot in enumerate(film['shots']):
        count, over = round(shot['seconds'] * fps), round(shot.get('dissolve', 0) * fps)
        shot['begins'] = (len(out) - over) / fps
        for i in range(count):
            if i < over:
                out[at - over + i] = [out[at - over + i][0], (k, i, eased((i + 1) / (over + 1), 'soft'))]
            else:
                out.append([(k, i, 1)])
        at = len(out)
    return out


def heard(path, kept={}):
    if path not in kept:
        raw = subprocess.run(['ffmpeg', '-loglevel', 'error', '-i', path, '-f', 'f32le', '-ac', '2', '-ar', str(RATE), '-'], check=True, capture_output=True).stdout
        kept[path] = np.frombuffer(raw, np.float32).reshape(-1, 2)
    return kept[path]


def mixed(film, roots, seconds):
    mix = np.zeros((round(seconds * RATE), 2), np.float32)
    begins = {s['name']: s['begins'] for s in film['shots']}
    for s in film['sounds']:
        roots_of = roots['shots'] if s.get('made') else roots['places']
        source = np.concatenate([heard(roots_of / f) for f in s['clip']]) if isinstance(s['clip'], list) else heard(roots_of / s['clip'])
        first, last, speed = s.get('from', 0), s['to'], s.get('speed', 1)
        n = round((last - first) / speed * RATE)
        at = first * RATE + np.arange(n) * speed
        part = np.stack([np.interp(at, np.arange(len(source)), source[:, c]) for c in (0, 1)], 1).astype(np.float32)
        loud = np.full(n, 10 ** (s.get('gain', 0) / 20), np.float32)
        if 'level' in s:
            ts, dbs = zip(*s['level'])
            loud *= 10 ** (np.interp(np.arange(n) / RATE, ts, dbs) / 20)
        if 'under' in s:
            spectrum = np.fft.rfft(part, axis=0)
            spectrum /= np.sqrt(1 + (np.fft.rfftfreq(n, 1 / RATE)[:, None] / s['under']) ** 4)
            part = np.fft.irfft(spectrum, n, axis=0).astype(np.float32)
        rise, fall = max(1, round(s.get('in', 0.01) * RATE)), max(1, round(s.get('out', 0.01) * RATE))
        loud[:rise] *= np.sin(np.linspace(0, np.pi / 2, rise))
        loud[-fall:] *= np.cos(np.linspace(0, np.pi / 2, fall))
        on, late = s['at'] if isinstance(s['at'], list) else (None, s['at'])
        start = round((late + (begins[on] if on else 0)) * RATE)
        end = min(len(mix), start + n)
        mix[start:end] += part[:end - start] * loud[:end - start, None]
    return mix


def save(path, mix):
    with wave.open(str(path), 'wb') as f:
        f.setnchannels(2)
        f.setsampwidth(2)
        f.setframerate(RATE)
        f.writeframes((np.clip(mix, -1, 1) * 32767).astype('<i2').tobytes())


def main():
    p = argparse.ArgumentParser(add_help=False)
    p.add_argument('out')
    p.add_argument('--places', default=str(HERE.parents[2]))
    p.add_argument('--shots', default=str(HERE / 'build'))
    p.add_argument('--list', default=str(HERE / 'cut.json'))
    p.add_argument('--size', default='1280x720')
    p.add_argument('--from', dest='first', type=float, default=0)
    p.add_argument('--to', type=float)
    p.add_argument('--crf', default='18')
    p.add_argument('--most', type=float)
    p.add_argument('--only-sound', action='store_true')
    a = p.parse_args()
    film = json.loads(Path(a.list).read_text())
    fps, size = film.get('fps', 24), tuple(map(int, a.size.split('x')))
    roots = {'places': Path(a.places), 'shots': Path(a.shots)}
    roots['shots'].mkdir(parents=True, exist_ok=True)
    for shot in film['shots']:
        Shot(shot, roots, size, fps)
    laid = reel(film, fps)
    seconds = len(laid) / fps
    for s in film['shots']:
        print(f"{s['begins']:7.2f} s  {s['seconds']:5.2f} s  {s['name']}")
    print(f'{seconds:7.2f} s whole')
    sound = roots['shots'] / 'sound.wav'
    save(sound, mixed(film, roots, seconds))
    level = ['-i', sound, '-af', 'loudnorm=I=-16:TP=-1.5:LRA=20:print_format=json']
    said = subprocess.run(['ffmpeg', '-hide_banner', *level, '-f', 'null', '-'], capture_output=True, text=True, check=True).stderr
    n = json.loads(said[said.rindex('{'):said.rindex('}') + 1])
    gain = min(-16 - float(n['input_i']), 60)
    even = f"volume={gain:.2f}dB,alimiter=limit=0.84:level=false:attack=3:release=80"
    print(f"sound: {n['input_i']} LUFS as mixed, peak {n['input_tp']}; {even}")
    if a.only_sound:
        subprocess.run(['ffmpeg', '-y', '-loglevel', 'error', '-i', sound, '-af', even, '-ar', str(RATE), a.out], check=True)
        return
    wanted = a.out
    if a.most:
        a.out, a.crf = str(roots['shots'] / 'master.mp4'), '12'
    first, last = round(a.first * fps), round((a.to or seconds) * fps)
    enc = subprocess.Popen(['ffmpeg', '-y', '-loglevel', 'error', '-f', 'rawvideo', '-pix_fmt', 'rgb24', '-s', f'{size[0]}x{size[1]}', '-r', str(fps), '-i', '-', '-ss', str(first / fps), '-t', str((last - first) / fps), '-i', sound,
                            '-af', even, '-vf', 'scale=out_color_matrix=bt709:out_range=tv', '-c:v', 'libx264', '-preset', 'slow', '-crf', a.crf, '-pix_fmt', 'yuv420p', '-colorspace', 'bt709', '-color_primaries', 'bt709', '-color_trc', 'bt709',
                            '-c:a', 'aac', '-b:a', '192k', '-ar', str(RATE), '-movflags', '+faststart', a.out], stdin=subprocess.PIPE)
    with ProcessPoolExecutor(4, initializer=begin, initargs=(film, roots, size, fps)) as pool:
        for b in pool.map(picture, laid[first:last], chunksize=6):
            enc.stdin.write(b)
    enc.stdin.close()
    if enc.wait():
        raise SystemExit('ffmpeg failed')
    if a.most:
        rate = int(a.most * 8e6 / ((last - first) / fps) - 200e3)
        for k in (1, 2):
            subprocess.run(['ffmpeg', '-y', '-loglevel', 'error', '-i', a.out, '-c:v', 'libx264', '-preset', 'slow', '-b:v', str(rate), '-pass', str(k), '-passlogfile', roots['shots'] / 'passes', '-pix_fmt', 'yuv420p',
                            '-colorspace', 'bt709', '-color_primaries', 'bt709', '-color_trc', 'bt709', *(['-an', '-f', 'null', '-'] if k == 1 else ['-c:a', 'copy', '-movflags', '+faststart', wanted])], check=True)
        a.out = wanted
    print(f'{a.out}: {Path(a.out).stat().st_size / 1e6:.1f} MB')


if __name__ == '__main__':
    main()
