# The small things' stand-ins' contact sheet (F51, tools/measure/land/small-standins.mjs): python3 tools/measure/land/small-standins-sheet.py <folder> lays each still taken before and after (<name>-before.png, <name>-after.png) side by side, a row a still, into <folder>/sheet.png.
import os
import sys

from PIL import Image, ImageDraw

CELL_W, CELL_H = 480, 270


def main():
    if len(sys.argv) < 2 or sys.argv[1] in ('-h', '--help'):
        print('python3 tools/measure/land/small-standins-sheet.py <folder>')
        return 0
    folder = sys.argv[1]
    names = sorted(f[:-len('-before.png')] for f in os.listdir(folder) if f.endswith('-before.png') and os.path.exists(os.path.join(folder, f.replace('-before.png', '-after.png'))))
    if not names:
        print('no stills in ' + folder)
        return 0
    out = Image.new('RGB', (CELL_W * 2, CELL_H * len(names)), (0, 0, 0))
    for r, name in enumerate(names):
        for c, mode in enumerate(('before', 'after')):
            cell = Image.open(os.path.join(folder, f'{name}-{mode}.png')).convert('RGB').resize((CELL_W, CELL_H), Image.LANCZOS)
            ImageDraw.Draw(cell).text((6, 4), f'{name} {mode}', fill=(255, 255, 0))
            out.paste(cell, (c * CELL_W, r * CELL_H))
    into = os.path.join(folder, 'sheet.png')
    out.save(into)
    print(into)
    return 0


if __name__ == '__main__':
    sys.exit(main())
