# A contact sheet of a folder of screenshots (tools/views/sky.mjs, tools/views/water.mjs), three across: python tools/views/sheet.py <folder>
import sys, glob, os
from PIL import Image, ImageDraw
folder = sys.argv[1]
files = sorted(glob.glob(os.path.join(folder, '*.png')), key=os.path.getmtime)
files = [f for f in files if os.path.basename(f) != 'sheet.png']
w, h, cols = 640, 360, 3
rows = (len(files) + cols - 1) // cols
sheet = Image.new('RGB', (w * cols, h * rows))
for i, f in enumerate(files):
    im = Image.open(f).convert('RGB').resize((w, h), Image.LANCZOS)
    ImageDraw.Draw(im).text((6, 4), os.path.basename(f)[:-4], fill=(255, 255, 0))
    sheet.paste(im, ((i % cols) * w, (i // cols) * h))
sheet.save(os.path.join(folder, 'sheet.png'))
