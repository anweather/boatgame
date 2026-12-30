"""Lays one of the four and writes it as an OBJ in metres, z up, one object a part named by what it is made of.
   python make.py chambord|valley|highroads|terraces OUT.obj"""
import importlib, random, sys
from collections import Counter

WHICH = {"chambord": ("keep", {"gardens": [0, 2]}), "valley": ("valley", {}), "highroads": ("highroads", {}), "terraces": ("terraces", {})}
UNIT = 3.048

name, out = sys.argv[1:3]
module, own = WHICH[name]
module = importlib.import_module(module)
level = module.generate(None, {**module.DEFAULTS, **own}, random.Random(f"1/{name}"))
at, triangles = 1, Counter()
with open(out, "w", encoding="utf-8", newline="\n") as f:
    for i, (tag, points, faces) in enumerate(level.parts):
        f.write(f"o {tag.rstrip('~')}_{i}\nusemtl {tag.rstrip('~')}\n")
        for p in points: f.write("v %.4f %.4f %.4f\n" % tuple(float(q) * UNIT for q in p))
        for face in faces: f.write("f " + " ".join(str(at + k) for k in face) + "\n"); triangles[tag.rstrip("~")] += len(face) - 2
        at += len(points)
print(name, len(level.parts), "parts", sum(triangles.values()), "triangles", dict(triangles))
