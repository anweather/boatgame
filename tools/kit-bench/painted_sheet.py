# One view on one sheet, before beside after, as the lashed ships' sheets have it: a row a light and one for its narrower look at what stands farther off (<view>-middle), a column a folder of pictures; and with --pair, two folders' pictures of one light side by side at full size. Usage: python3 tools/kit-bench/painted_sheet.py <views.json> <out folder> "<column title>=<folder>" ... [--pair <view>-<light>]
import json
import sys
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont

Wide, High, Gap, Band, Quality = 800, 450, 4, 30, 84


def font(size):
    for name in ("DejaVuSans.ttf", "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf", "Arial.ttf"):
        try:
            return ImageFont.truetype(name, size)
        except OSError:
            pass
    return ImageFont.load_default()


def laid(rows, columns, size, out):
    wide, high = size
    sheet = Image.new("RGB", (len(columns) * (wide + Gap), len(rows) * (high + Band)), (28, 28, 28))
    draw, face = ImageDraw.Draw(sheet), font(18)
    for j, (title, stem) in enumerate(rows):
        for i, (column, folder) in enumerate(columns):
            x, y = i * (wide + Gap), j * (high + Band)
            draw.text((x + 6, y + 5), f"{title}: {column}", fill=(236, 236, 236), font=face)
            sheet.paste(Image.open(Path(folder) / f"{stem}.jpg").convert("RGB").resize((wide, high), Image.LANCZOS), (x, y + Band))
    sheet.save(out, quality=Quality, optimize=True)
    print(out)


def main(args):
    pair = args.pop(args.index("--pair") + 1) if "--pair" in args else None
    if pair:
        args.remove("--pair")
    if len(args) < 4:
        sys.exit('usage: python3 tools/kit-bench/painted_sheet.py <views.json> <out folder> "<column title>=<folder>" ... [--pair <view>-<light>]')
    said, out = json.loads(Path(args[0]).read_text()), Path(args[1])
    columns = [a.split("=", 1) for a in args[2:]]
    out.mkdir(parents=True, exist_ok=True)
    if pair:
        return laid([(pair, pair)], columns[1:], (1280, 720), out / f"full-size-{pair}.jpg")
    for v in said["views"]:
        if v["name"].endswith("-middle"):
            continue
        middle = [w for w in said["views"] if w["name"] == f"{v['name']}-middle"]
        laid([(light, f"{v['name']}-{light}") for light in v["lights"]] + [("closer, at what stands off", f"{w['name']}-{light}") for w in middle for light in w["lights"]], columns, (Wide, High), out / f"{v['name']}.jpg")


if __name__ == "__main__":
    main(sys.argv[1:])
