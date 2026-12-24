# A sheet of the game's cut leaves (told by Hill/: `hilltold <folder> sheets 0 1 2 3 Reef`) as the walk page fetches it: a WebP of 2,048 by 1,024 with its colours kept under what is cut away, as small as asked. Usage: python3 leaves.py <sheet.rgba> <out.webp> <most bytes>
import sys
from PIL import Image

sheet, out, most = sys.argv[1], sys.argv[2], int(sys.argv[3])
picture = Image.frombytes('RGBA', (2048, 1024), open(sheet, 'rb').read())
for quality in range(88, 20, -6):
    picture.save(out, 'WEBP', quality=quality, alpha_quality=70, method=6, exact=True)
    size = len(open(out, 'rb').read())
    if size <= most:
        break
print(f'{out}: quality {quality}, {size:,} bytes')
