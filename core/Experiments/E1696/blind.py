# The pictures put to eyes that are told nothing (#1696): `python3 blind.py deal <pictures' folder> <out folder>` copies them shuffled under names that say nothing, with key.json beside the out folder; `python3 blind.py score <pictures' folder> <ways.json> <depths.f32> <key.json> <answers.txt>` reads lines `<set> <name> <none | x y sure>` and says, for each eye, light and distance, whether the place pointed at is over the reef, and how often the same places are pointed at where there is no reef.
import json
import os
import random
import shutil
import sys

import numpy as np

import measure as m

REEF_SLOPE = 8.0
LIGHTS, EYES, OFFS = ["noon", "behind", "grey", "ahead"], ["wheel", "bow", "nest"], ["150", "100", "60", "40", "20"]


def deal(folder, out):
    rng = random.Random(1696)
    reef = [f"reef-{e}-{o}-{l}-fresh-home" for e in EYES for o in OFFS for l in LIGHTS]
    none = [f"reef-{e}-{o}-{l}-fresh-bare" for e in EYES for o in ["100", "60", "40", "20"] for l in LIGHTS[:3]]
    rng.shuffle(none)
    told = reef + none[:20]
    rng.shuffle(told)
    key = {}
    sets = {f"t{k + 1}": told[k::4] for k in range(4)}
    first = [f"reef-{e}-60-{l}-fresh-home" for e in EYES for l in ("noon", "grey")] + [f"reef-{e}-100-noon-fresh-home" for e in EYES] + [f"reef-{e}-60-noon-fresh-bare" for e in EYES]
    sets.update({f"n{k + 1}": [name] for k, name in enumerate(first)})
    for s, names in sets.items():
        os.makedirs(os.path.join(out, s))
        for k, name in enumerate(names):
            said = f"{k + 1:02d}.png"
            shutil.copy(os.path.join(folder, name + ".png"), os.path.join(out, s, said))
            key[f"{s} {said}"] = name
    json.dump(key, open(os.path.join(os.path.dirname(os.path.abspath(out)), "key.json"), "w"), indent=1)


def over_reef(ways, depths_file, name, x, y, near=(45, 14)):
    way, eye, off, *_ = name.split("-")
    at, yaw, lip, f, r = m.seat(ways, way, eye, float(off))
    wx, wz = m.water(at, yaw)
    n = int(m.SIDE / m.STEP)
    deep = -np.fromfile(depths_file, np.float32).reshape(n, n)
    c = ways["ways"]["reef"]["lip"]
    i, j = (np.nan_to_num((v - q + m.SIDE / 2) / m.STEP, nan=-1).astype(int) for v, q in ((wx, c[0]), (wz, c[1])))
    inside = (i > 0) & (i < n) & (j > 0) & (j < n) & ~np.isnan(wx)
    depth = np.where(inside, deep[np.clip(j, 0, n - 1), np.clip(i, 0, n - 1)], 99.0)
    along = (wx - lip[0]) * f[0] + (wz - lip[1]) * f[1]
    slope = inside & (depth < REEF_SLOPE) & (depth > 0) & (along < 26)
    a, b, p, q = max(0, x - near[0]), x + near[0], max(0, y - near[1]), y + near[1]
    return bool(slope[p:q, a:b].any())


def score(folder, ways_file, depths_file, key_file, answers):
    ways, key, got = json.load(open(ways_file)), json.load(open(key_file)), {}
    for line in open(answers):
        s, name, *said = line.split()
        real = key[f"{s} {name}"]
        hit = said[0] != "none" and over_reef(ways, depths_file, real, int(said[0]), int(said[1]))
        got.setdefault((s[0], real), []).append((said, hit))
        print(s, name, real, " ".join(said), "ON THE REEF" if hit else "")
    for l in LIGHTS:
        for e in EYES:
            print(l, e, " ".join(f"{o}:{'yes' if any(h for _, h in got.get(('t', f'reef-{e}-{o}-{l}-fresh-home'), [])) else 'no'}" for o in OFFS))
    bare = [h for (s, real), v in got.items() if s == "t" and real.endswith("bare") for _, h in v]
    print(f"told, no reef there: pointed at where the reef would be {sum(bare)} of {len(bare)}")


if __name__ == "__main__":
    {"deal": deal, "score": score}[sys.argv[1]](*sys.argv[2:])
