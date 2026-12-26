# The numbers and the sheets of levels.mjs: for each building and line how much the two outlines overlap, how far the lit and shaded sides' mean colour and brightness are apart (roof and what is under it by themselves, parted at the whole's widest row), and whole beside far beside what lies between them. levels.py <folder of levels.mjs> [--sheet "<building>"], or levels.py <folder now> --beside <folder before> <out.png> <larger> [building ...]: whole, before and now for each sun at the lines.
import json
import sys
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw

Fine = 4
Lum = np.array([0.2126, 0.7152, 0.0722])
Behind = np.array([0.42, 0.55, 0.68]) ** 2.2
Least = 0.02


def read(folder, s):
    n = s["size"] * Fine
    a = np.fromfile(folder / "seen" / f"{s['name']}.f32", dtype=np.float32).reshape(n, n, 4).astype(np.float64)
    a[..., :3] *= a[..., 3:]
    return a.reshape(s["size"], Fine, s["size"], Fine, 4).mean(axis=(1, 3))


def eaves(whole):
    wide = whole[..., 3].sum(axis=1)
    return int(np.max(np.nonzero(wide >= wide.max() * 0.94)[0])) + 1


def mean(p):
    a = p[..., 3].sum()
    return p[..., :3].sum(axis=(0, 1)) / a if a > 0 else None


def off(whole, far):
    a, b = mean(whole), mean(far)
    if a is None or b is None or a @ Lum <= 0:
        return None
    return float(np.abs(b - a).max() / (a @ Lum)), float((b @ Lum) / (a @ Lum) - 1)


def seen(p, tone, over=1.0):
    c = (p[..., :3] + (1 - p[..., 3:]) * Behind) * over
    m = c.max(axis=-1, keepdims=True)
    k = tone["_ToneKnee"]
    held = np.where(m <= k, m, k + (1 - k) * (1 - np.exp(-(m - k) / max(1e-6, 1 - k))))
    c = np.clip(c * held / np.maximum(m, 1e-6), 0, 1)
    return np.where(c <= 0.0031308, c * 12.92, 1.055 * c ** (1 / 2.4) - 0.055)


def pairs(said):
    whole = {}
    for s in said["stands"]:
        key = (s["building"], s["far"], s["metres"], s["side"], s["sunAt"])
        whole.setdefault(key, {})["whole" if s["level"] == "whole" else "far"] = s
    return whole


def measured(folder, said):
    rows = []
    for (building, far, metres, side, sun), p in pairs(said).items():
        a, b = read(folder, p["whole"]), read(folder, p["far"])
        cut = eaves(a)
        share = a[..., 3].sum()
        parts = {"all": off(a, b), "roof": off(a[:cut], b[:cut])}
        if a[cut:, :, 3].sum() > 0.08 * share:
            parts["under"] = off(a[cut:], b[cut:])
        d = np.abs(seen(a, said["tone"]) - seen(b, said["tone"])).mean(axis=-1)
        rows.append(dict(building=building, far=far, line=p["whole"]["line"], metres=metres, side=side, sun=sun, overlap=float(np.minimum(a[..., 3], b[..., 3]).sum() / np.maximum(a[..., 3], b[..., 3]).sum()), seen=float(d.sum() / share), dots=float(share), parts=parts))
    return rows


def table(rows, key):
    out = []
    for name in sorted({key(r) for r in rows}, key=str):
        some = [r for r in rows if key(r) == name]
        def of(part, which):
            v = [r["parts"][part][which] for r in some if r["parts"].get(part)]
            return v or [0.0]
        out.append((name, np.mean([r["overlap"] for r in some]), min(r["overlap"] for r in some), *[f(np.abs(of(part, 0))) for part in ("all", "roof", "under") for f in (np.mean, np.max)], np.mean(of("all", 1)), np.mean([r["seen"] for r in some])))
    return out


def said_table(title, t):
    lines = [f"| {title} | overlap, mean | least | colour off, mean % | most | roof | most | under it | most | brighter by % | differs, of 255 |", "|---|---|---|---|---|---|---|---|---|---|---|"]
    for n, *v in t:
        n = n if isinstance(n, str) else ", ".join(f"{x} m" if isinstance(x, (int, float)) else x for x in n)
        lines.append(f"| {n} | {v[0]:.3f} | {v[1]:.3f} | " + " | ".join(f"{100 * x:.1f}" for x in v[2:8]) + f" | {100 * v[8]:+.1f} | {255 * v[9]:.0f} |")
    return "\n".join(lines)


def sheet(folder, said, building, sides, suns, share=1.0, larger=2):
    found = pairs(said)
    lines = sorted({(s["far"], s["line"]) for s in said["stands"]}, key=lambda x: x[1])
    cells, rows = [], []
    for far, line in lines:
        for side in sides:
            for sun in suns:
                p = found.get((building, far, line * share, side, sun))
                if p:
                    a, b = read(folder, p["whole"]), read(folder, p["far"])
                    x, y = seen(a, said["tone"]), seen(b, said["tone"])
                    rows.append((f"{far} {line * share:g} m, {side}, sun {sun}", x, y, np.clip(np.abs(x - y) * 3, 0, 1)))
    if not rows:
        return None
    across = len(suns)
    wide = max(r[1].shape[1] for r in rows) * larger
    cell = (wide * 3 + 12, wide + 16)
    page = Image.new("RGB", (cell[0] * across, cell[1] * ((len(rows) + across - 1) // across)), (24, 26, 30))
    d = ImageDraw.Draw(page)
    for i, (name, *three) in enumerate(rows):
        x0, y0 = cell[0] * (i % across), cell[1] * (i // across)
        d.text((x0 + 4, y0 + 2), name, fill=(230, 230, 230))
        for k, q in enumerate(three):
            im = Image.fromarray((q * 255 + 0.5).astype(np.uint8)).resize((q.shape[1] * larger,) * 2, Image.NEAREST)
            page.paste(im, (x0 + 2 + k * (wide + 2), y0 + 14))
    return page


def beside(now, before, out, larger, names):
    folders = [Path(before), Path(now)]
    was, is_ = [json.loads((f / "stands.json").read_text()) for f in folders]
    old, new = pairs(was), pairs(is_)
    keys = [k for k in new if new[k]["whole"]["line"] == k[2] and k[3] in ("front", "left") and k in old and (not names or k[0] in names)]
    rows = {}
    for k in keys:
        three = [read(folders[1], new[k]["whole"]), read(folders[0], old[k]["far"]), read(folders[1], new[k]["far"])]
        rows.setdefault((k[0], k[1], k[2], k[3]), []).extend(seen(p, is_["tone"]) for p in three)
    sizes = {k: max(p.shape[0] for p in v) * larger for k, v in rows.items()}
    wide = max(len(v) * (sizes[k] + 2) for k, v in rows.items())
    page = Image.new("RGB", (max(wide, 620), sum(v + 16 for v in sizes.values())), (24, 26, 30))
    d, y = ImageDraw.Draw(page), 0
    for k, some in rows.items():
        d.text((4, y + 2), f"{k[0]}, {k[3]}, {k[1]} from {k[2]} m: whole, before, now; the sun ahead, then beside, then behind", fill=(230, 230, 230))
        for i, p in enumerate(some):
            im = Image.fromarray((p * 255 + 0.5).astype(np.uint8)).resize((p.shape[1] * larger, p.shape[0] * larger), Image.NEAREST)
            page.paste(im, (i * (sizes[k] + 2), y + 14))
        y += sizes[k] + 16
    page.save(out)


def main():
    folder = Path(sys.argv[1])
    if sys.argv[2:3] == ["--beside"]:
        return beside(folder, sys.argv[3], sys.argv[4], int(sys.argv[5]), sys.argv[6:])
    said = json.loads((folder / "stands.json").read_text())
    if "--sheet" in sys.argv:
        names = [sys.argv[sys.argv.index("--sheet") + 1]]
    else:
        rows = measured(folder, said)
        (folder / "measured.json").write_text(json.dumps(rows))
        text = "\n\n".join([
            said_table("line and distance", table(rows, lambda r: (r["far"], r["metres"], "from above" if r["side"] == "above" else "from its sides"))),
            said_table("building, at its lines", table([r for r in rows if r["metres"] == r["line"]], lambda r: f"{r['building']}, {r['far']}")),
            said_table("side and sun, at the lines", table([r for r in rows if r["metres"] == r["line"]], lambda r: f"{r['side']}, {r['sun']}")),
        ])
        (folder / "table.md").write_text(text + "\n")
        print(text)
        names = sorted({s["building"] for s in said["stands"]})
    for n in names:
        page = sheet(folder, said, n, ["front", "right", "above"], ["ahead", "beside", "behind"])
        page.save(folder / f"{n.replace(' ', '-')}.png")


if __name__ == "__main__":
    main()
