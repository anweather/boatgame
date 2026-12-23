"""Pictures side by side with their names: python3 sheet.py <out.jpg> <title> <columns> <wide of one> <picture>=<label> ... ; a label of - gives none. A row's first picture may carry its row's name before a | in its label."""
import sys

from PIL import Image, ImageDraw, ImageFont


def font(size, bold=False):
    for name in (('DejaVuSans-Bold.ttf' if bold else 'DejaVuSans.ttf'), 'Arial.ttf'):
        try:
            return ImageFont.truetype(name, size)
        except OSError:
            pass
    return ImageFont.load_default(size)


def main():
    out, title, columns, wide = sys.argv[1], sys.argv[2], int(sys.argv[3]), int(sys.argv[4])
    cells = [a.rsplit('=', 1) for a in sys.argv[5:]]
    first = Image.open(cells[0][0])
    high, gap, head, line = round(wide * first.height / first.width), 6, 54, 24
    rows = (len(cells) + columns - 1) // columns
    sheet = Image.new('RGB', (columns * (wide + gap) + gap, head + rows * (high + line + gap)), (24, 25, 28))
    pen = ImageDraw.Draw(sheet)
    pen.text((gap + 2, 12), title, (240, 240, 236), font(24, True))
    for i, (file, label) in enumerate(cells):
        x, y = gap + i % columns * (wide + gap), head + i // columns * (high + line + gap)
        sheet.paste(Image.open(file).convert('RGB').resize((wide, high), Image.LANCZOS), (x, y + line))
        if label == '-':
            continue
        row, _, name = label.rpartition('|')
        at = x + 2
        if row:
            pen.text((at, y + 2), row, (250, 214, 130), font(16, True))
            at += pen.textlength(row, font(16, True)) + 14
        pen.text((at, y + 3), name, (206, 208, 206), font(15))
    sheet.save(out, quality=88)


main()
