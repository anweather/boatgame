# How much of the shade by lamplight a place asks for (#1739): over the triangles seen near the eye of a kept bench run (bench.mjs scene ... --keep with BENCH_LAMP_SHADE=1), on random points of them, how many lamps reach a point and how many shapes lie in its way from them and are worked out whole, as LampShade.hlsl does; and from the operations of the two, counted in the shader by hand, what that is for a picture 2560 by 1440 on a graphics card of so many billion operations a second, half of them put to use. An estimate, never a timed frame. python3 lamp-shade-count.py <run> [billion operations a second, 4400]
import json
import sys
import numpy as np

run, speed, lights = sys.argv[1], float(sys.argv[2]) if len(sys.argv) > 2 else 4400.0, 4
Whole, Found = 150, 60
asked, shade = json.load(open(run + "/shades-asked.json")), json.load(open(run + "/shades.json"))[0]
at, of, ways = (np.array(shade[k]).reshape(-1, 4) for k in ("_ShadeLampAt", "_ShadeLampOf", "_ShadeWays"))
ways = ways.astype(int).reshape(len(at), 256)
v = np.fromfile(run + "/vertices.bin", "f4").reshape(-1, 8)[:, :6]
t = np.fromfile(run + "/triangles.bin", "i4").reshape(-1, 3)
eye, ran = np.array(asked["eye"]), np.random.default_rng(1)
c = v[t].mean(1)
to = eye - c[:, :3]
far = np.linalg.norm(to, axis=1)
area = np.linalg.norm(np.cross(v[t[:, 1], :3] - v[t[:, 0], :3], v[t[:, 2], :3] - v[t[:, 0], :3]), axis=1)
seen = area * np.maximum((c[:, 3:] * to).sum(1) / np.maximum(far, 1e-3), 0) / np.maximum(far, 0.7) ** 2 * (far < 9)
pick = ran.choice(len(t), 20000, p=seen / seen.sum())
p = c[pick, :3]
bright = np.array(shade["_ShadeLampBright"])
lit, asked_ = np.zeros((len(p), len(at))), np.zeros((len(p), len(at)))
for i in range(len(at)):
    if at[i, 3] <= 0:
        continue
    way = p - at[i, :3]
    d = np.linalg.norm(way, axis=1)
    lit[:, i] = np.where((d < of[i, 0]) & ((c[pick, 3:] * -way).sum(1) > -0.4 * d), bright[i] / d ** 2, 0)
    way /= np.abs(way).sum(1)[:, None]
    x, z = way[:, 0], way[:, 2]
    under = way[:, 1] < 0
    x, z = np.where(under, (1 - np.abs(z)) * np.where(x < 0, -1, 1), x), np.where(under, (1 - np.abs(x)) * np.where(z < 0, -1, 1), z)
    cell = np.clip((x * 0.5 + 0.5) * 16, 0, 15).astype(int) + 16 * np.clip((z * 0.5 + 0.5) * 16, 0, 15).astype(int)
    asked_[:, i] = [min(3, bin(b).count("1")) for b in ways[i][cell]]
strongest = np.argsort(-lit, axis=1)[:, :2]
counts = np.take_along_axis(np.where(lit > 0.03, 1, 0), strongest, 1)
lamps, whole = counts.sum(1).mean(), (np.take_along_axis(asked_, strongest, 1) * counts).sum(1).mean()
work = 80 + lamps * Found + whole * Whole
print(f"{lamps:.1f} lamps a point, {whole:.1f} shapes worked out: some {work:.0f} operations a pixel, {work * 2560 * 1440 / (speed * 1e9 / 2) * 1e3:.2f} ms over a whole picture of 2560 by 1440")
