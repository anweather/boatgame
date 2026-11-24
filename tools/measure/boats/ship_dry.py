# The sea seen inside the ship (B301): for each view in a take of tools/views/near/ship-dry-views.txt, the share of pixels that differ by more than 10 of 255 in any channel between the view as drawn and the same view with the sea hidden (its -nosea picture), where a 3x3 block all differs (an edge's one- or two-pixel shimmer from frame to frame is not the sea), and a picture of where. python tools/measure/boats/ship_dry.py <take> prints a JSON list.
import json, os, sys
from PIL import Image, ImageChops, ImageFilter

take = sys.argv[1]
out = []
for f in sorted(os.listdir(take)):
    if not f.startswith('dry-') or not f.endswith('.png') or f.endswith('-nosea.png'):
        continue
    name = f[:-4]
    other = os.path.join(take, name + '-nosea.png')
    if not os.path.exists(other):
        out.append({'name': name, 'missing': True})
        continue
    a = Image.open(os.path.join(take, f)).convert('RGB')
    b = Image.open(other).convert('RGB')
    diff = ImageChops.difference(a, b)
    mask = diff.point(lambda v: 255 if v > 10 else 0).convert('L').point(lambda v: 255 if v > 0 else 0).filter(ImageFilter.MinFilter(3))
    seen = sum(1 for v in mask.getdata() if v)
    if seen:
        Image.composite(Image.new('RGB', a.size, (255, 0, 255)), a, mask).resize((640, 360)).save(os.path.join(take, name + '-sea.jpg'), quality=80)
    out.append({'name': name, 'pixels': seen, 'share': seen / (a.size[0] * a.size[1])})
print(json.dumps(out))
