# The pictures of P17's page, each 1600 x 900 or less as WebP: the benches' own pictures of the village, the ship, the cities and the Door, a few warmed to an evening's light; the people of people.py laid over their dusk; and the cloth of the chart and the stone on the quay, from noise. `python pictures.py <folder of the benches' pictures> <people.py's folder> <page's pictures folder>`; README.md says where each came from.
import os, sys
import numpy as np
from PIL import Image, ImageFilter

BENCH, PEOPLE, TO = sys.argv[1:4]
SIZE = (1600, 900)


def bench(name):
    return Image.open(os.path.join(BENCH, name)).convert('RGB')


def lit(image, by=(1, 1, 1), gamma=1.):
    a = np.asarray(image, float) / 255
    return Image.fromarray((np.clip(a ** gamma * np.array(by), 0, 1) * 255).astype(np.uint8))


def keep(name, image, quality=80):
    if image.width > SIZE[0]:
        image = image.resize((SIZE[0], round(image.height * SIZE[0] / image.width)), Image.LANCZOS)
    image.save(os.path.join(TO, name + '.webp'), quality=quality, method=6)


def wide(image):
    h = round(image.width * 9 / 16)
    if h <= image.height:
        top = (image.height - h) // 2
        return image.crop((0, top, image.width, top + h))
    w = round(image.height * 16 / 9)
    left = (image.width - w) // 2
    return image.crop((left, 0, left + w, image.height))


def over(name, behind, blur, by=(1, 1, 1), gain=1.):
    person = Image.open(os.path.join(PEOPLE, name + '.png')).convert('RGBA')
    ground = lit(behind.resize(person.size, Image.LANCZOS).filter(ImageFilter.GaussianBlur(blur)), by)
    front = Image.merge('RGBA', (*lit(person.convert('RGB'), (gain,) * 3).split(), person.getchannel('A')))
    ground = ground.convert('RGBA')
    ground.alpha_composite(front)
    return ground.convert('RGB')


EVENING = (1.02, .86, .74)
for name, file, by, gamma in (
        ('home-far', 'cities/home-in-dusk.jpg', (1.25, 1.2, 1.2), .95), ('home-fire', 'cities/home-fire-dusk.jpg', (1.1, 1.08, 1.05), .95), ('home-night', 'people/149-villages-alive_fire-night.jpg', (1, 1, 1), 1),
        ('farm', 'n/farm.jpg', EVENING, 1), ('hermit', 'n/hutin.jpg', (1.1, 1, .9), .95), ('pine', 'n/ftrees.jpg', EVENING, 1.05), ('yard', 'n/state1.jpg', EVENING, 1.05),
        ('ships-sea', 'cities/hulks-seat-low.jpg', (1, .95, .93), 1.25), ('ships-quay', 'cities/hulks-landt-low.jpg', (1, 1, 1), 1), ('fire-sea', 'cities/cone-sea-dusk.jpg', (1.1, 1.05, 1.05), .95), ('fire-quay', 'cities/cone-land-dusk.jpg', (1.2, 1.15, 1.1), .9),
        ('giant-sea', 'cities/giant-sea-low.jpg', (1, .96, .94), 1.2), ('giant-quay', 'cities/giant-landt-low.jpg', (1, 1, 1), 1.05), ('birds-sea', 'cities/rookery-sea-low.jpg', (1, .95, .92), 1.1), ('birds-quay', 'cities/rookery-land-low.jpg', (1, .92, .88), 1.1),
        ('ship-low', 'cities/ship-three-hundred-low.jpg', (1, .96, .94), 1.2), ('ship-evening', 'cities/ship-last-night-sea.jpg', (1.15, 1.1, 1.1), .95), ('ship-night', 'cities/ship-stern-dusk.jpg', (1, .98, 1.02), 1.1), ('ship-deck', 'cities/ship-last-night-deck.jpg', (1.1, 1.05, 1.05), .95), ('ship-moored', 'cities/ship-gangway-dusk.jpg', (1.1, 1.05, 1.05), .95)):
    keep(name, wide(lit(bench(file), by, gamma)))

door = bench('cities/door.jpg')
k = door.width / 400
panels = {}
rows = np.asarray(door.convert('L'), float)
paper = (rows.min(1) > 200) | (rows.mean(1) > 236)
starts = [i for i in range(1, len(paper)) if paper[i - 1] and not paper[i]]
found = [(a, next((b for b in range(a, len(paper)) if paper[b]), len(paper))) for a in starts]
found = [(a, b) for a, b in found if b - a > 500]
print('the Door sheet has', len(found), 'pictures', found)
panel = lambda i: door.crop((0, found[i][0] + 2, door.width, found[i][1] - 2))
keep('door-dawn', wide(panel(1)))
p = panel(1)
w = p.width * .42
keep('door-arch', p.crop((round(p.width / 2 - w / 2), round(p.height * .30), round(p.width / 2 + w / 2), round(p.height * .30 + w * 9 / 16))).resize(SIZE, Image.LANCZOS).filter(ImageFilter.GaussianBlur(.8)))
keep('door-mast', wide(lit(panel(4), (1.05, .84, .68), 1.05)))
keep('door-island', wide(lit(panel(2), (1, .96, .9), 1)))

village = lit(bench('bg/8-from-the-hill.jpg'), (.95, .82, .84), 1.1)
w, h = village.size
near = village.crop((int(w * .10), int(h * .04), int(w * .90), int(h * .84)))
names = {'none': 'none', 'hs': 'sitting', 'bo': 'floor', 'hbso': 'all'}
for state in ('sing', 'hush', 'look'):
    for code, name in names.items():
        file = f'circle-{state}-{code}'
        if os.path.exists(os.path.join(PEOPLE, file + '.png')):
            keep(f'circle-{state}-{name}', over(file, near, 3.5))
soft = village.crop((int(w * .25), int(h * .18), int(w * .85), int(h * .78)))
for who in ('hens', 'bell', 'seedlings', 'boat', 'mender'):
    for state in ('wait', 'sing', 'look'):
        file = f'close-{who}-{state}'
        if os.path.exists(os.path.join(PEOPLE, file + '.png')):
            keep(file, over(file, soft, 11, (.85, .75, .8), 1.08))
for who, city, gain in (('hens', 'ships', 1.25), ('bell', 'fire', 1.35), ('seedlings', 'giant', 1.1), ('boat', 'birds', 1.2)):
    if os.path.exists(os.path.join(PEOPLE, f'quay-{who}.png')):
        keep(f'quay-{who}', over(f'quay-{who}', Image.open(os.path.join(TO, city + '-quay.webp')).convert('RGB'), 2.2, (.82, .8, .84), gain))

g = np.random.default_rng(17)


def noise(w, h, x, y):
    small = Image.fromarray((g.random((max(2, h // y), max(2, w // x))) * 255).astype(np.uint8))
    return np.asarray(small.resize((w, h), Image.BICUBIC), float) / 255 - .5


w, h = 1123, 794
weave = .06 * noise(w, h, 230, 7) + .05 * noise(w, h, 90, 3) + .06 * noise(w, h, 260, 200) + .035 * noise(w, h, 2, 40) + .02 * (g.random((h, w)) - .5)
X, Y = np.meshgrid(np.linspace(-1, 1, w), np.linspace(-1, 1, h))
shade = 1 + weave - .10 * np.clip(np.maximum(abs(X), abs(Y)) - .72, 0, 1) / .28
keep('cloth', Image.fromarray((np.clip(shade[..., None] * np.array((.77, .62, .42)), 0, 1) * 255).astype(np.uint8)), 74)
w, h = 900, 420
rock = 1 + .22 * noise(w, h, 190, 120) + .16 * noise(w, h, 40, 30) + .10 * noise(w, h, 9, 7) + .06 * (g.random((h, w)) - .5) - .22 * np.linspace(0, 1, h)[:, None]
keep('stone', Image.fromarray((np.clip(rock[..., None] * np.array((.64, .60, .57)), 0, 1) * 255).astype(np.uint8)), 74)
