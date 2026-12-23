# Keeps a reel's raw frames as pictures (and, asked for a sheet, lays them on one). Usage: python3 tools/voyage/keep.py <folder of .rgb> <folder> <width> <height> [sheet]
import sys
from concurrent.futures import ProcessPoolExecutor
from pathlib import Path

from PIL import Image

raw, out, w, h = Path(sys.argv[1]), Path(sys.argv[2]), int(sys.argv[3]), int(sys.argv[4])


def kept(f):
    im = Image.frombytes('RGB', (w, h), f.read_bytes())
    im.save(out / f'{f.stem}.png', compress_level=1)
    return f.stem


if __name__ == '__main__':
    files = sorted(raw.glob('*.rgb'))
    with ProcessPoolExecutor(4) as pool:
        names = list(pool.map(kept, files))
    if len(sys.argv) > 5:
        names = sorted(f.stem for f in out.glob('*.png'))
        across = 3
        sheet = Image.new('RGB', (w * across, h * -(-len(names) // across)))
        for i, n in enumerate(names):
            sheet.paste(Image.open(out / f'{n}.png'), (i % across * w, i // across * h))
        sheet.save(out / 'sheet.jpg', quality=88)
