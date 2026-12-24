# Lays the pictures film.mjs took and the sound sound.py mixed into the film: hard cuts, out of the dark at the start, two dips, and five words on black under the last note. A picture that is missing is the one before it. Usage: python3 cut.py <frames> <sound.wav> <film.mp4> [--most 14.3 (megabytes)] [--sheet sheet.jpg (twenty stills in order)]. Needs Pillow, numpy and ffmpeg.
import json, os, subprocess, sys
from concurrent.futures import ThreadPoolExecutor
import numpy as np
from PIL import Image, ImageDraw, ImageFont

here, args = os.path.dirname(os.path.abspath(__file__)), sys.argv[1:]


def taken(name, usual=None):
    if name not in args:
        return usual
    i = args.index(name)
    value = args[i + 1]
    del args[i : i + 2]
    return value


most, sheet = float(taken('--most', 14.3)), taken('--sheet')
frames, sound, film = args
told = json.load(open(os.path.join(here, 'shots.json')))
rate, Black, Words = told['rate'], 3.5, 'Three cities nobody has seen'
Comes, Goes = {'01-grey': (1.2, 0), '05-white': (0.35, 0), '09-crack': (0.25, 0)}, {'04-run': (0.35, 255), '08-dive': (0.35, 0), '16-follows': (0.45, 0)}
Light = {'05-white': 255}
soft = lambda u: max(0.0, min(1.0, u)) ** 2 * (3 - 2 * max(0.0, min(1.0, u)))


def pictures():
    for shot in told['shots']:
        name, count = shot['name'], round(shot['seconds'] * rate)
        have, last = {int(f[:4]) for f in os.listdir(os.path.join(frames, name)) if f.endswith('.jpg')}, 0
        for i in range(count):
            last = i if i in have else last
            comes, goes = Comes.get(name), Goes.get(name)
            to, share = 0, 1.0
            if comes and i / rate < comes[0]:
                to, share = Light.get(name, 0), soft(i / rate / comes[0])
            if goes and (count - 1 - i) / rate < goes[0]:
                to, share = goes[1], soft((count - 1 - i) / rate / goes[0])
            yield os.path.join(frames, name, f'{last:04d}.jpg'), to, share


def words(t):
    picture = Image.new('RGB', (1280, 720))
    share = soft((t - 0.8) / 0.5) * soft((Black - t) / 0.5)
    font = ImageFont.truetype(next(f for f in ('/usr/share/fonts/truetype/liberation/LiberationSerif-Regular.ttf', '/usr/share/fonts/truetype/dejavu/DejaVuSerif.ttf', '/usr/share/fonts/truetype/freefont/FreeSerif.ttf') if os.path.exists(f)), 32)
    ImageDraw.Draw(picture).text((640, 352), Words, font=font, anchor='mm', fill=tuple(int(c * share) for c in (233, 226, 204)))
    return picture.tobytes()


def drawn(one):
    file, to, share = one
    a = np.asarray(Image.open(file).convert('RGB').resize((1280, 720)))
    return a.tobytes() if share >= 1 else (a * share + to * (1 - share)).astype(np.uint8).tobytes()


all_ = list(pictures())
seconds = len(all_) / rate + Black
raw, bits = f'{film}.raw.mp4', int(most * 8e6 / seconds) - 132000
made = subprocess.Popen(['ffmpeg', '-y', '-loglevel', 'error', '-f', 'rawvideo', '-pix_fmt', 'rgb24', '-s', '1280x720', '-r', str(rate), '-i', '-', '-c:v', 'libx264', '-preset', 'ultrafast', '-crf', '6', '-pix_fmt', 'yuv420p', raw], stdin=subprocess.PIPE)
with ThreadPoolExecutor(3) as pool:
    for i in range(0, len(all_), 48):
        for data in pool.map(drawn, all_[i : i + 48]):
            made.stdin.write(data)
for i in range(round(Black * rate)):
    made.stdin.write(words(i / rate))
made.stdin.close()
if made.wait():
    raise SystemExit('ffmpeg failed')
small = ['-c:v', 'libx264', '-preset', 'slow', '-profile:v', 'high', '-tune', 'animation', '-b:v', str(bits), '-maxrate', '3500k', '-bufsize', '7000k', '-passlogfile', f'{film}.pass']
subprocess.run(['ffmpeg', '-y', '-loglevel', 'error', '-i', raw, *small, '-pass', '1', '-an', '-f', 'null', '-'], check=True)
subprocess.run(['ffmpeg', '-y', '-loglevel', 'error', '-i', raw, '-i', sound, *small, '-pass', '2', '-pix_fmt', 'yuv420p', '-c:a', 'aac', '-b:a', '128k', '-t', str(seconds), '-movflags', '+faststart', film], check=True)
for f in (raw, f'{film}.pass-0.log', f'{film}.pass-0.log.mbtree'):
    os.remove(f)
print(f'{(len(all_) / rate + Black):.1f} s, {os.path.getsize(film) / 1e6:.1f} MB')
if sheet:
    page = Image.new('RGB', (1600, 5 * 225))
    for k in range(20):
        page.paste(Image.open(all_[round((k + 0.6) / 20 * len(all_))][0]).convert('RGB').resize((400, 225)), (k % 4 * 400, k // 4 * 225))
    page.save(sheet, quality=85)
