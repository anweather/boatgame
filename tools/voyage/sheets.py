# Lays shots' rough sheets (or every nth kept frame of drawn shots) on one picture to look at. Usage: python3 tools/voyage/sheets.py <out.jpg> <name> ... [--every 12]
import sys
from pathlib import Path

from PIL import Image

args = sys.argv[1:]
every = int(args.pop(args.index('--every') + 1)) if '--every' in args else 0
args = [a for a in args if a != '--every']
build = Path(__file__).resolve().parent / 'build'
rows = []
for name in args[1:]:
    if every:
        files = sorted((build / name).glob('*.png'))[::every]
        small = [Image.open(f).resize((480, 270)) for f in files]
        sheet = Image.new('RGB', (480 * 4, 270 * -(-len(small) // 4)))
        for i, im in enumerate(small):
            sheet.paste(im, (i % 4 * 480, i // 4 * 270))
    else:
        sheet = Image.open(build / f'{name}-rough' / 'sheet.jpg')
        sheet = sheet.resize((960, 960 * sheet.height // sheet.width))
    rows.append(sheet)
if every:
    whole = Image.new('RGB', (1920, sum(r.height for r in rows)))
    y = 0
    for r in rows:
        whole.paste(r, (0, y))
        y += r.height
else:
    high = max(r.height for r in rows)
    whole = Image.new('RGB', (1920, high * -(-len(rows) // 2)))
    for i, r in enumerate(rows):
        whole.paste(r, (i % 2 * 960, i // 2 * high))
whole.save(args[0], quality=88)
