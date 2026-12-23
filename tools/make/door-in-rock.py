# The Evening Door in broken rock, its sheets (#1660): python3 tools/make/door-in-rock.py <pictures' folder> <out folder>, once core/Experiments/E1625/pictures.mjs --only coming --rock <folder> has drawn them: a sheet a step of coming home, the old rock (cut from docs/design/studies/evening-door/coming-home.jpg) over the new, and every other view alone; each a jpg under 400 KB.
import os, sys
from PIL import Image, ImageDraw, ImageFont

pictures, out = sys.argv[1:3]
MOST, WIDE, HIGH, BAR = 400_000, 1600, 900, 44
PAPER, INK = (246, 242, 232), (44, 38, 32)
STEPS = [
    ('dawnbare', 'first sight at dawn, 8 km off'), ('dawn', 'the same through a spyglass'), ('near', 'two kilometres off'), ('smoke', 'the village\'s smoke through the arch'),
    ('under', 'under the arch, from the wheel'), ('opening', 'the bay opens'), ('beach', 'the beach'), ('fire', 'the first night\'s fire, from the arch'), ('evening', 'the village as the sun goes down'),
]
old = Image.open(os.path.join(os.path.dirname(__file__), '../../docs/design/studies/evening-door/coming-home.jpg')).convert('RGB')
font = ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf', 24)
os.makedirs(out, exist_ok=True)


def kept(image, name):
    for quality in range(90, 40, -4):
        path = os.path.join(out, name + '.jpg')
        image.save(path, quality=quality, optimize=True, progressive=True)
        if os.path.getsize(path) < MOST:
            return
    raise SystemExit(f'{name} will not go under {MOST} bytes')


def drawn(name):
    return Image.open(os.path.join(pictures, f'coming-{name}.png')).convert('RGB')


for number, (name, line) in enumerate(STEPS):
    if not os.path.exists(os.path.join(pictures, f'coming-{name}.png')):
        continue
    top = 150 + number * (HIGH + 62) + 56
    sheet = Image.new('RGB', (WIDE, 2 * (HIGH + BAR)), PAPER)
    pen = ImageDraw.Draw(sheet)
    for row, (picture, word) in enumerate([(old.crop((0, top, WIDE, top + HIGH)), 'before'), (drawn(name).resize((WIDE, HIGH), Image.LANCZOS), 'now')]):
        sheet.paste(picture, (0, row * (HIGH + BAR) + BAR))
        pen.text((14, row * (HIGH + BAR) + 8), f'{number + 1}. {line}: {word}', font=font, fill=INK)
    kept(sheet, f'{number + 1}-{name}')
for file in sorted(os.listdir(pictures)):
    name = file[len('coming-'):-len('.png')]
    if file.startswith('coming-') and file.endswith('.png') and name not in dict(STEPS):
        kept(drawn(name), f'also-{name}')
