# Lays the village's smoke (core/Experiments/E1183, "smoke") over a sea bench picture, by the view its .json keeps: python3 smoke.py <picture.png> <puffs.txt> <out.png>
import json, math, sys
from PIL import Image, ImageDraw, ImageFilter
picture, puffs, out = sys.argv[1:4]
image = Image.open(picture).convert('RGB')
view = json.load(open(picture.replace('.png', '.json')))['view']
width, height = image.size
yaw, pitch = math.radians(float(view['yaw'])), math.radians(float(view['pitch']))
eye = [float(view['x']), float(view['eye']), float(view['z'])]
ahead = [math.sin(yaw) * math.cos(pitch), math.sin(pitch), math.cos(yaw) * math.cos(pitch)]
right = [math.cos(yaw), 0, -math.sin(yaw)]
up = [ahead[1] * right[2] - ahead[2] * right[1], ahead[2] * right[0] - ahead[0] * right[2], ahead[0] * right[1] - ahead[1] * right[0]]
scale = height / 2 / math.tan(math.radians(float(view['fov'])) / 2)
layer = Image.new('L', image.size, 0)
for line in open(puffs):
    x, y, z, size, age = map(float, line.split())
    d = [x - eye[0], y - eye[1], z - eye[2]]
    far = sum(a * b for a, b in zip(d, ahead))
    if far < 1:
        continue
    px = width / 2 + scale * sum(a * b for a, b in zip(d, right)) / far
    py = height / 2 - scale * sum(a * b for a, b in zip(d, up)) / far
    r = max(0.5, scale * size / 2 / far)
    puff = Image.new('L', image.size, 0)
    ImageDraw.Draw(puff).ellipse([px - r, py - r, px + r, py + r], fill=int(255 * (0.38 + (0.2 - 0.38) * age) * (1 - age) ** 0.5 * 0.6))
    box = [max(0, int(px - r - 2)), max(0, int(py - r - 2)), min(width, int(px + r + 3)), min(height, int(py + r + 3))]
    if box[0] >= box[2] or box[1] >= box[3]:
        continue
    a, b = layer.crop(box), puff.crop(box)
    layer.paste(Image.composite(Image.new("L", a.size, 255), a, b), box[:2])
layer = layer.filter(ImageFilter.GaussianBlur(0.6))
Image.composite(Image.new('RGB', image.size, (222, 222, 220)), image, layer).save(out)
