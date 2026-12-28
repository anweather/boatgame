# A great city before beside now, a row a view (a house from 5 m at noon and at night, its corner, a street, the market, from 300 m), titled as the test bench's. Usage: python3 tools/kit-bench/cities_sheet.py <folder of the pictures before> <folder of those now> <city's name in them> "<title>" <out.jpg>
import sys
from pathlib import Path
from PIL import Image, ImageDraw
from painted_sheet import font

Wide, High, Gap, Band, Top = 1120, 630, 6, 28, 44
Views = (("house-noon", "a house from 5 m, noon"), ("house-night", "the same at night"), ("corner-noon", "its corner"), ("street-noon", "a street at eye height"), ("market-noon", "the market"), ("300-noon", "from 300 m"))

before, now, city, title, out = Path(sys.argv[1]), Path(sys.argv[2]), sys.argv[3], sys.argv[4], sys.argv[5]
sheet = Image.new("RGB", (Wide * 2 + Gap, Top + len(Views) * (High + Band)), (28, 28, 28))
draw = ImageDraw.Draw(sheet)
draw.text((8, 9), f"TEST BENCH, not the game: {title}", fill=(255, 214, 120), font=font(24))
for j, (view, said) in enumerate(Views):
    for i, (when, folder) in enumerate((("before", before), ("now", now))):
        x, y = i * (Wide + Gap), Top + j * (High + Band)
        draw.text((x + 8, y + 4), f"{said}, {when}", fill=(236, 236, 236), font=font(18))
        sheet.paste(Image.open(folder / f"{city}-{view}.jpg").convert("RGB").resize((Wide, High), Image.LANCZOS), (x, y + Band))
sheet.save(out, quality=82, optimize=True)
print(out)
