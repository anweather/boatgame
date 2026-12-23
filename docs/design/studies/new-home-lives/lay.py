# Lays the film's stills into one another (film.mjs): python3 lay.py <stills.json> <out.mp4>. A day is a second: its low sun, then its dusk; the last five, from the sea, a second and a half each, and the last of them held.
import json, subprocess, sys
from PIL import Image, ImageDraw, ImageFont

stills = json.load(open(sys.argv[1]))
rate = 24
font = ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf", 22)
first = Image.open(stills[0][0])
out = subprocess.Popen(["ffmpeg", "-y", "-loglevel", "error", "-f", "rawvideo", "-pix_fmt", "rgb24", "-s", f"{first.width}x{first.height}", "-r", str(rate), "-i", "-", "-c:v", "libx264", "-crf", "25", "-preset", "slow", "-pix_fmt", "yuv420p", "-movflags", "+faststart", sys.argv[2]], stdin=subprocess.PIPE)


def read(k):
    picture = Image.open(stills[k][0]).convert("RGB")
    day = stills[k][1]
    if day is not None:
        ImageDraw.Draw(picture).text((24, picture.height - 44), "the first night" if day == 0 else f"day {day}", font=font, fill=(235, 220, 200), stroke_width=1, stroke_fill=(20, 16, 20))
    return picture


now = read(0)
for k in range(len(stills)):
    last = k == len(stills) - 1
    after = None if last else read(k + 1)
    long = rate // 2 if stills[k][1] is not None else rate * 3 // 2
    fade = 5 if stills[k][1] is not None else 14
    for f in range(rate * 5 if last else long):
        share = 0 if last or f < long - fade else (f - (long - fade) + 1) / (fade + 1)
        out.stdin.write((now if share == 0 else Image.blend(now, after, share)).tobytes())
    now = after
out.stdin.close()
sys.exit(out.wait())
