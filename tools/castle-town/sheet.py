"""The castle town's own sheet (#1824): its plan with each part's reason, what it promises, how it grew and twelve pictures. Usage: python3 tools/castle-town/sheet.py <folder of the page> <folder of pictures> <folder of the steps> <out.jpg>, after make.mjs, shot.mjs and shot.mjs --spots steps.json"""
import glob, json, subprocess, sys, textwrap
from PIL import Image, ImageDraw, ImageFont

made, shots, grown, out = sys.argv[1:5]
subprocess.run([sys.executable, __file__.replace('sheet.py', 'plan.py'), made, '--paint'], check=True)
P, T = json.load(open(f'{made}/plan.json')), json.load(open(f'{made}/table.json')); W, G = 3200, 24
font = lambda size, bold='': ImageFont.truetype(f'/usr/share/fonts/truetype/dejavu/DejaVuSans{bold}.ttf', size)
pictures = sorted(glob.glob(f'{shots}/*.jpg'))[:26]; keep = [0, 1, 2, 4, 6, 7, 8, 10, 13, 15, 19, 24]; steps = sorted(glob.glob(f'{grown}/*.jpg'))
plan = Image.open(f'{made}/plan.png').convert('RGB'); pw = 2050; plan = plan.resize((pw, plan.height * pw // plan.width), Image.LANCZOS)
cell = (W - G * 5) // 4; high = cell * 9 // 16; sw = (W - G * 7) // 6; sh = sw * 9 // 16
top = 150 + max(plan.height, 1170) + G; img = Image.new('RGB', (W, top + sh + 130 + 3 * (high + 58) + G), (247, 245, 239)); d = ImageDraw.Draw(img); ink = (38, 34, 30)
d.text((G, 22), f"{P['name']}, the castle town", font=font(46, '-Bold'), fill=ink); d.text((G, 88), P['line'], font=font(25), fill=ink); img.paste(plan, (G, 150))
x, y = pw + G * 3, 150
d.text((x, y), 'Why each part lies where it does', font=font(26, '-Bold'), fill=ink); y += 44
for p in P['parts']:
    for k, line in enumerate(textwrap.wrap(f"{p['name'][0].upper()}{p['name'][1:]}: {p['why']}.", 68)): d.text((x, y), line, font=font(22), fill=ink); y += 31
    y += 8
y += 16; d.text((x, y), 'What it holds, and what is reached on foot', font=font(26, '-Bold'), fill=ink); y += 44
for name, found in T:
    for line in textwrap.wrap(f'{name}: {found}', 68): d.text((x, y), line, font=font(22), fill=ink); y += 31
    y += 6
for k, f in enumerate(steps[:6]):
    at = G + k * (sw + G); img.paste(Image.open(f).resize((sw, sh), Image.LANCZOS), (at, top)); d.text((at, top + sh + 6), ['Before anybody came', 'The castle', 'The road and the quay', 'The town along the road', 'The wall', 'Fields and pasture'][k], font=font(23), fill=ink)
base = top + sh + 60
for n, k in enumerate(keep):
    at = (G + n % 4 * (cell + G), base + n // 4 * (high + 58)); img.paste(Image.open(pictures[k]).resize((cell, high), Image.LANCZOS), at); name = pictures[k].split('/')[-1][3:-4].replace('-s-', "'s ").replace('-', ' ')
    d.text((at[0], at[1] + high + 6), name[0].upper() + name[1:], font=font(23), fill=ink)
img.crop((0, 0, W, base + 3 * (high + 58))).save(out, quality=86)
