# A great city before beside now, a row a view (a street, the market, from 300 m, from 1.5 km), titled as the test bench's. Usage: python3 tools/kit-bench/cities_sheet.py <folder of its pictures> <city's name in them> "<title>" <out.jpg>
import sys
from pathlib import Path
from PIL import Image, ImageDraw
from painted_sheet import font

Wide, High, Gap, Band, Top = 960, 540, 6, 28, 44
Views = (("1", "a street at eye height"), ("market", "the market"), ("300", "from 300 m"), ("1500", "from 1.5 km"))

folder, city, title, out = Path(sys.argv[1]), sys.argv[2], sys.argv[3], sys.argv[4]
sheet = Image.new("RGB", (Wide * 2 + Gap, Top + len(Views) * (High + Band)), (28, 28, 28))
draw = ImageDraw.Draw(sheet)
draw.text((8, 9), f"TEST BENCH, not the game: {title}", fill=(255, 214, 120), font=font(24))
for j, (view, said) in enumerate(Views):
    for i, when in enumerate(("before", "now")):
        x, y = i * (Wide + Gap), Top + j * (High + Band)
        draw.text((x + 8, y + 4), f"{said}, {when}", fill=(236, 236, 236), font=font(18))
        sheet.paste(Image.open(folder / f"{city}-{view}-{when}.jpg").convert("RGB").resize((Wide, High), Image.LANCZOS), (x, y + Band))
sheet.save(out, quality=84, optimize=True)
print(out)
