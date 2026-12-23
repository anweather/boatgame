# Every place on one sheet, for the user: the pictures of a list of views (all-places.json: a title a view, and the raft's own picture beside them), in the list's order, three across. Usage: python3 tools/kit-bench/places_sheet.py <views.json> <folder of its pictures> <out.jpg>
import json
import sys
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont

Across, Wide, High, Gap, Band = 3, 960, 540, 14, 46


def font(size):
    for name in ("DejaVuSans.ttf", "Arial.ttf", "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"):
        try:
            return ImageFont.truetype(name, size)
        except OSError:
            pass
    return ImageFont.load_default()


def main(views, folder, out):
    said = json.loads(Path(views).read_text())
    shown = [(v["name"], v["title"]) for v in said["views"]]
    if "raft" in said:
        shown.append((said["raft"]["view"], said["raft"]["title"]))
    missing = [name for name, _ in shown if not (Path(folder) / f"{name}.jpg").exists()]
    if missing:
        sys.exit(f"no picture of {', '.join(missing)} in {folder}")
    down = -(-len(shown) // Across)
    sheet = Image.new("RGB", (Across * (Wide + Gap) + Gap, down * (High + Band + Gap) + Gap), (244, 241, 235))
    draw, face = ImageDraw.Draw(sheet), font(28)
    for n, (name, title) in enumerate(shown):
        x, y = Gap + n % Across * (Wide + Gap), Gap + n // Across * (High + Band + Gap)
        sheet.paste(Image.open(Path(folder) / f"{name}.jpg").convert("RGB").resize((Wide, High), Image.LANCZOS), (x, y))
        draw.text((x + 6, y + High + 6), title, fill=(43, 35, 32), font=face)
    sheet.save(out, quality=86, optimize=True)


if __name__ == "__main__":
    if len(sys.argv) != 4:
        sys.exit("usage: python3 tools/kit-bench/places_sheet.py <views.json> <folder of its pictures> <out.jpg>")
    main(*sys.argv[1:])
