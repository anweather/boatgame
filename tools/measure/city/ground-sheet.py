# The test ground's contact sheet (C143, tools/measure/city/ground.mjs): python tools/measure/city/ground-sheet.py <folder> <views,...> <hours,...> lays each view's pictures in a row, a column an hour (noon, golden hour), each named, into <folder>/sheet.png.
import os
import sys

from PIL import Image, ImageDraw

CELL_W, CELL_H = 640, 360


def main():
    if len(sys.argv) < 4 or sys.argv[1] in ('-h', '--help'):
        print('python tools/measure/city/ground-sheet.py <folder> <views,...> <hours,...>')
        return 0
    folder = sys.argv[1]
    views = sys.argv[2].split(',')
    hours = sys.argv[3].split(',')
    out = Image.new('RGB', (CELL_W * len(hours), CELL_H * len(views)), (0, 0, 0))
    for r, view in enumerate(views):
        for c, hour in enumerate(hours):
            path = os.path.join(folder, f'{view}-{hour}.png')
            if not os.path.exists(path):
                continue
            cell = Image.open(path).convert('RGB').resize((CELL_W, CELL_H), Image.LANCZOS)
            draw = ImageDraw.Draw(cell)
            draw.rectangle((0, 0, 220, 16), fill=(0, 0, 0))
            draw.text((6, 3), f'{view}, {hour}', fill=(255, 255, 0))
            out.paste(cell, (c * CELL_W, r * CELL_H))
    into = os.path.join(folder, 'sheet.png')
    out.save(into)
    print(into)
    return 0


if __name__ == '__main__':
    sys.exit(main())
