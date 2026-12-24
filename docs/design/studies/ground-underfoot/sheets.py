# The ground near the eye's pictures laid before beside after, a sheet a place at full size, from the folder draw.mjs drew into. Usage: python3 sheets.py <folder> <out folder>
import glob, os, sys
from PIL import Image, ImageDraw, ImageFont

given, out = sys.argv[1:3]
os.makedirs(out, exist_ok=True)
font = ImageFont.load_default(26)
places = sorted({os.path.basename(f)[:-5].rsplit('-', 1)[0] for f in glob.glob(f'{given}/was/*.json')})
for place in places:
    for hour, looks in (('noon', ('feet', '3', '15')), ('morning', ('3',)), ('rain', ('3',))):
        rows = [[next(iter(glob.glob(f'{given}/{side}/{place}-{hour}-*_{look}.png')), None) for side in ('was', 'now')] for look in looks]
        rows = [r for r in rows if all(r)]
        if not rows: continue
        first = Image.open(rows[0][0])
        w, h = first.size
        sheet = Image.new('RGB', (2 * w + 12, len(rows) * (h + 12) - 12), 'white')
        for j, row in enumerate(rows):
            for i, f in enumerate(row):
                picture = Image.open(f).convert('RGB')
                ImageDraw.Draw(picture).text((16, 12), 'before' if i == 0 else 'after', fill='white', font=font, stroke_width=2, stroke_fill='black')
                sheet.paste(picture, (i * (w + 12), j * (h + 12)))
        sheet.save(f'{out}/{place}-{hour}.jpg', quality=55, optimize=True, progressive=True)
