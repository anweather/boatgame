# Writes a town's paintings (raw rgb from Maker/Paint.cs) as a WebP no larger than asked, as good as that allows. Usage: python3 paint.py <sheet.rgb> <wide> <deep> <to.webp> <most bytes>.
import io
import sys
from PIL import Image

source, wide, deep, to, most = sys.argv[1], int(sys.argv[2]), int(sys.argv[3]), sys.argv[4], int(sys.argv[5])
picture = Image.frombytes('RGB', (wide, deep), open(source, 'rb').read())


def told(quality):
    into = io.BytesIO()
    picture.save(into, 'WEBP', quality=quality, method=6)
    return into.getvalue()


low, high, best = 5, 88, None
while low <= high:
    middle = (low + high) // 2
    data = told(middle)
    if len(data) <= most:
        best, low = (middle, data), middle + 1
    else:
        high = middle - 1
open(to, 'wb').write(best[1])
print(f'{wide} x {deep}, quality {best[0]}, {len(best[1]):,} bytes')
