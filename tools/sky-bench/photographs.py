# The colours of a picture of the sky at the places named in photographs.json, for photographs.mjs: degrees over the line and off the sun, and of the dots there the bluest tenth (a gap), the warmest tenth (a cloud), the brightest or the middle by brightness.
import json
import sys

import numpy as np
from PIL import Image


def ways(width, height, pitch, fov):
    up = np.tan(np.radians(fov) / 2)
    y, x = np.mgrid[0:height, 0:width]
    across = ((x + 0.5) / width * 2 - 1) * up * width / height
    rise = (1 - (y + 0.5) / height * 2) * up
    long = np.sqrt(1 + across**2 + rise**2)
    p = np.radians(pitch)
    high = (np.sin(p) + rise * np.cos(p)) / long
    ahead = (np.cos(p) - rise * np.sin(p)) / long
    return np.degrees(np.arcsin(high)), across / long, high, ahead


def seen(job):
    picture = np.asarray(Image.open(job["file"]).convert("RGB")).astype(float)
    height, width, _ = picture.shape
    up, side, high, ahead = ways(width, height, job["pitch"], job["fov"])
    sun, aside = np.radians(job["sun"]), np.radians(job["aside"])
    off = np.degrees(np.arccos(np.clip(high * np.sin(sun) + (ahead * np.cos(aside) + side * np.sin(aside)) * np.cos(sun), -1, 1)))
    out = []
    for place in job["places"]:
        here = (up >= place["up"][0]) & (up <= place["up"][1]) & (off >= place["off"][0]) & (off <= place["off"][1])
        dots = picture[here]
        if not len(dots):
            continue
        kind = place["kind"]
        by = dots.sum(axis=1) if kind in ("bright", "middle") else (dots[:, 0] - dots[:, 2]) / np.maximum(dots[:, 2], 1)
        order = dots[np.argsort(by)]
        n = max(len(order) // 10, 1)
        kept = {"gap": order[:n], "cloud": order[-n:], "bright": order[-n:], "middle": order[len(order) // 2 - n // 2 : len(order) // 2 + n // 2 + 1]}[kind]
        ours = kept.mean(axis=0)
        out.append({"view": job["name"], "place": place["place"], "photograph": place["colour"], "ours": [round(v) for v in ours], "off": round(float(np.sqrt(((ours - place["colour"]) ** 2).mean())))})
    return out


print(json.dumps([row for job in json.load(sys.stdin) for row in seen(job)]))
