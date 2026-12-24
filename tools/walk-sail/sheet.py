# Lays pictures from both browsers side by side, a row a moment. Usage: python3 tools/walk-sail/sheet.py <out.jpg> <columns> <width of one> <pictures...>
import sys
from PIL import Image

out, columns, wide, *files = sys.argv[1:]
columns, wide = int(columns), int(wide)
pictures = [Image.open(f).convert('RGB') for f in files]
pictures = [p.resize((wide, round(p.height * wide / p.width)), Image.LANCZOS) for p in pictures]
high = max(p.height for p in pictures)
rows = (len(pictures) + columns - 1) // columns
sheet = Image.new('RGB', (columns * (wide + 6) - 6, rows * (high + 6) - 6), 'white')
for i, p in enumerate(pictures):
    sheet.paste(p, ((i % columns) * (wide + 6), (i // columns) * (high + 6)))
sheet.save(out, quality=82)
