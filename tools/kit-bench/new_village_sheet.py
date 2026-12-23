# The new village's one sheet for the user (S09, #1629): the camp on its first evening, the village half raised and whole, each from above, from a person's height and from the sea, drawn by the bench's scene new-village:<seed>:<days> the first alone (it builds the bench) and then three at a time, the smoke laid over each picture afterwards (the bench draws none) from where the fires stand. Usage, from the repository's root: python3 tools/kit-bench/new_village_sheet.py <folder for the pictures> <out.jpg> [--laid] (--laid: the pictures are there already). The eyes are seed 3's; `new-village marks <seed>` says where things stand on another.
import math
import random
import subprocess
import sys
from concurrent.futures import ThreadPoolExecutor
from PIL import Image, ImageDraw, ImageFilter, ImageFont

folder, out = sys.argv[1:3]
SEED, SIZE = 3, (1280, 720)
CAMP, FIRE = (823.5, 2.2, 805.6), (788.5, 5.5, 762.6)
SHORE = [(762, 5.5), (790, 3.6), (805, 2.2), (837, 0.3), (840, 0.0)]
EVENING = "--sun 9,285 --sun-colour 1,0.72,0.45 --sun-strength 1.7 --sky 0.42,0.42,0.55 --side 0.62,0.48,0.42 --behind 0.93,0.68,0.5"
MORNING = "--sun 36,60 --sun-strength 1.9"
LATE = "--sun 30,300 --sun-strength 1.9 --sun-colour 1,0.9,0.74 --behind 0.72,0.79,0.86"
ROWS = [
    ("The first evening: five sails over spars, one fire, what was saved stacked above the tide line, a mat for each of the 24", 0.35, EVENING, [CAMP], [
        ("above", (842, 32, 838), (822, 0, 803), 44), ("person", (819.5, 1.6, 820.5), (823.6, 0.7, 804), 58), ("sea", (822, 2.2, 905), (814, 3, 800), 40)]),
    ("Day 4, half raised: four homes whole, the fishers' long house in its frame, the rest still under their sails", 4.3, MORNING, [CAMP, FIRE], [
        ("above", (846, 46, 830), (793, 0, 775), 46), ("person", (772.5, 1.7, 769.5), (760, 1.6, 763.6), 60), ("sea", (806, 2.2, 912), (798, 4, 780), 38)]),
    ("Day 12, whole: eight homes, the board and the stall, the loom's shelter, the canoe shed; the camp is gone", 12, LATE, [FIRE], [
        ("above", (846, 46, 830), (793, 0, 775), 46), ("person", (799, 1.7, 777.5), (786.5, 2, 761), 62), ("sea", (806, 2.2, 912), (798, 4, 780), 38)]),
]
WORDS = {"above": "from above", "person": "from a person's height", "sea": "from the sea"}


def named(day, view):
    return f"{folder}/new-village-{SEED}-{str(day).replace('.', '-')}-{view}-given.png"


def drawn(job):
    day, light, (view, eye, at, fov) = job
    cmd = ["node", "tools/kit-bench/bench.mjs", "scene", f"new-village:{SEED}:{day}", view, folder, "--eye", ",".join(map(str, eye)), "--at", ",".join(map(str, at)), "--fov", str(fov), "--size", f"{SIZE[0]}x{SIZE[1]}", *light.split()]
    done = subprocess.run(cmd, capture_output=True, text=True)
    if done.returncode:
        raise SystemExit(done.stderr or done.stdout)


def ground(p):
    for (z0, h0), (z1, h1) in zip(SHORE, SHORE[1:]):
        if p[2] <= z1:
            return h0 + (h1 - h0) * max(0.0, (p[2] - z0) / (z1 - z0))
    return 0.0


def seen(eye, at, fov):
    e, a = (eye[0], eye[1] + ground(eye), eye[2]), (at[0], at[1] + ground(at), at[2])
    f = [a[i] - e[i] for i in range(3)]
    n = math.hypot(*f)
    f = [v / n for v in f]
    r = [f[2], 0, -f[0]]
    n = math.hypot(*r)
    r = [v / n for v in r]
    u = [f[1] * r[2] - f[2] * r[1], f[2] * r[0] - f[0] * r[2], f[0] * r[1] - f[1] * r[0]]
    k = SIZE[1] / 2 / math.tan(math.radians(fov) / 2)

    def px(p):
        d = [p[i] - e[i] for i in range(3)]
        z = sum(d[i] * f[i] for i in range(3))
        if z < 0.5:
            return None
        return SIZE[0] / 2 + k * sum(d[i] * r[i] for i in range(3)) / z, SIZE[1] / 2 - k * sum(d[i] * u[i] for i in range(3)) / z, k / z
    return px


def smoked(im, px, fires, evening):
    chance = random.Random(7)
    for fire in fires:
        layer = Image.new("L", SIZE, 0)
        pen = ImageDraw.Draw(layer)
        for i in range(260):
            up = 0.7 + 34 * (i / 260) ** 1.25
            wide = 0.18 + up * 0.085
            p = (fire[0] + up * 0.3 + chance.gauss(0, wide * 0.5) + 0.9 * math.sin(up * 0.35), fire[1] + up, fire[2] - up * 0.1 + chance.gauss(0, wide * 0.5))
            at = px(p)
            if at is None:
                continue
            r = max(1.2, wide * at[2] * 0.62)
            shade = Image.new("L", SIZE, 0)
            ImageDraw.Draw(shade).ellipse([at[0] - r, at[1] - r, at[0] + r, at[1] + r], fill=int(30 * (1 - i / 260) + 5))
            layer = Image.composite(Image.new("L", SIZE, 255), layer, shade)
        layer = layer.filter(ImageFilter.GaussianBlur(3)).point(lambda v: min(v, 175))
        im = Image.composite(Image.new("RGB", SIZE, (214, 188, 172) if evening else (226, 230, 232)), im, layer)
        if evening:
            at = px((fire[0], fire[1] + 0.5, fire[2]))
            glow = Image.new("L", SIZE, 0)
            r = max(6, 3.2 * at[2])
            ImageDraw.Draw(glow).ellipse([at[0] - r, at[1] - r * 0.6, at[0] + r, at[1] + r * 0.6], fill=88)
            im = Image.composite(Image.new("RGB", SIZE, (255, 150, 60)), im, glow.filter(ImageFilter.GaussianBlur(r * 0.45)))
    return im


if "--laid" not in sys.argv:
    jobs = [(day, light, v) for _, day, light, _, views in ROWS for v in views]
    drawn(jobs[0])
    with ThreadPoolExecutor(3) as pool:
        list(pool.map(drawn, jobs[1:]))
W, GAP, LINE, TOP = 860, 8, 40, 92
HIGH = W * SIZE[1] // SIZE[0]
paper = Image.new("RGB", (3 * W + 4 * GAP, TOP + 3 * (HIGH + LINE + GAP)), (30, 32, 34))
pen = ImageDraw.Draw(paper)
pen.text((14, 8), "The new village on the new island (seed 3), raised by the same eight households; a crew that brings timber", font=ImageFont.load_default(size=30), fill=(240, 238, 230))
pen.text((14, 50), "Judge what stands where and when. The ground, water, palms, people and smoke are stand-ins; the huts are plain ones made for these pictures, not the game's own.", font=ImageFont.load_default(size=22), fill=(190, 190, 184))
for j, (words, day, light, fires, views) in enumerate(ROWS):
    y = TOP + j * (HIGH + LINE + GAP)
    pen.text((14, y + 6), words, font=ImageFont.load_default(size=24), fill=(240, 238, 230))
    for i, (view, eye, at, fov) in enumerate(views):
        im = smoked(Image.open(named(day, view)).convert("RGB"), seen(eye, at, fov), fires, light is EVENING)
        paper.paste(im.resize((W, HIGH), Image.LANCZOS), (GAP + i * (W + GAP), y + LINE))
        pen.text((GAP + i * (W + GAP) + 12, y + LINE + HIGH - 34), WORDS[view], font=ImageFont.load_default(size=22), fill=(255, 255, 255), stroke_width=2, stroke_fill=(30, 30, 30))
paper.save(out, quality=88)
print("wrote", out, paper.size)
