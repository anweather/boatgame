#!/usr/bin/env python3
# Boat's icon, drawn from the game's own things (#1726): three ideas, each at 256, 64, 48, 32, 24 and 16 dots, the small ones laid out dot by dot and not shrunk. "raft" is the raft's plan (BoatDesign.Raft, RaftParts) under her patched sail with the crew's sun on it (RaftSailMark), "door" the Evening Door by the numbers of its own arch (arch.bin) with the sun and the smoke in it, "tern" the near village's white tern over its red fish (NearTern). `python3 tools/make/icon.py` draws all three and their sheet into docs/design/studies/an-icon/; `python3 tools/make/icon.py use raft` lays one where the game, the launcher and the setup take it from. Needs Pillow.
import hashlib
import io
import math
import os
import re
import shutil
import struct
import sys

from PIL import Image, ImageDraw, ImageFilter, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
STUDY = os.path.join(ROOT, 'docs', 'design', 'studies', 'an-icon')
ARCH = os.path.join(ROOT, 'unity', 'Assets', 'StreamingAssets', 'EveningDoor')
GAME = os.path.join(ROOT, 'unity', 'Assets', 'Boat', 'Textures', 'Icon')
LAUNCHER = os.path.join(ROOT, 'tools', 'update', 'Launcher', 'boat.ico')
SIZES = (256, 64, 48, 32, 24, 16)
UNITY_ASKS = (1024, 512, 256, 128, 48, 32, 16)

INK = (38, 30, 34)
CLOTH, CLOTH_LIT, CLOTH_DARK, PATCH = (240, 222, 180), (253, 241, 208), (208, 180, 134), (222, 178, 112)
RED, RED_DARK = (199, 52, 36), (150, 36, 28)
WOOD, WOOD_LIT, WOOD_DARK, WOOD_END = (152, 98, 58), (190, 132, 82), (98, 60, 38), (222, 172, 114)
SEA, SEA_DEEP, SEA_LIT, FOAM = (28, 136, 152), (14, 78, 104), (74, 184, 188), (232, 246, 240)
ROCK, ROCK_LIT, ROCK_DARK, GREEN = (128, 118, 112), (178, 164, 146), (78, 70, 76), (92, 132, 66)
SKY_HIGH, SKY_LOW, SUN = (236, 108, 62), (255, 196, 96), (255, 244, 196)
DUSK, DUSK_LOW, FEATHER, FEATHER_SHADE = (24, 62, 98), (38, 128, 150), (252, 248, 238), (204, 212, 218)


def mix(a, b, t):
    return tuple(round(a[k] + (b[k] - a[k]) * t) for k in range(3))


class Pic:
    def __init__(self, size, over):
        self.size, self.over = size, over
        self.im = Image.new('RGBA', (size * over, size * over))
        self.on = ImageDraw.Draw(self.im)

    def at(self, points):
        return [(x * self.over, y * self.over) for x, y in points]

    def shape(self, points, colour):
        self.on.polygon(self.at(points), fill=colour + (255,))

    def box(self, x, y, wide, high, colour):
        o = self.over
        self.on.rectangle((x * o, y * o, (x + wide) * o - 1, (y + high) * o - 1), fill=colour + (255,))

    def ring(self, x, y, wide, heart):
        self.box(x + 1, y, wide - 2, wide, RED)
        self.box(x, y + 1, wide, wide - 2, RED)
        self.box(x + 1, y + 1, wide - 2, wide - 2, CLOTH_LIT)
        for a in (x + 1, x + wide - 2):
            for b in (y + 1, y + wide - 2):
                self.box(a, b, 1, 1, mix(CLOTH_LIT, RED, 0.45))
        inset = (wide - heart) / 2
        self.box(x + inset, y + inset, heart, heart, RED)
        if heart > 2:
            for a in (x + inset, x + inset + heart - 1):
                for b in (y + inset, y + inset + heart - 1):
                    self.box(a, b, 1, 1, mix(CLOTH_LIT, RED, 0.5))

    def disc(self, x, y, round_, colour, high=None):
        high = high or round_
        self.on.ellipse([v * self.over for v in (x - round_, y - high, x + round_, y + high)], fill=colour + (255,))

    def line(self, points, wide, colour):
        self.on.line(self.at(points), fill=colour + (255,), width=max(1, round(wide * self.over)), joint='curve')
        for x, y in (points[0], points[-1]):
            self.disc(x, y, wide / 2, colour)

    def washed(self, points, high, low):
        ys = [y for _, y in points]
        top, bottom = min(ys) * self.over, max(ys) * self.over
        shade = Image.new('RGBA', (1, 256))
        for k in range(256):
            shade.putpixel((0, k), mix(high, low, k / 255) + (255,))
        shade = shade.resize((self.im.width, max(1, round(bottom - top))))
        mask = Image.new('L', self.im.size)
        ImageDraw.Draw(mask).polygon(self.at(points), fill=255)
        laid = Image.new('RGBA', self.im.size)
        laid.paste(shade, (0, round(top)))
        self.im.paste(laid, (0, 0), mask)

    def veil(self, points, colour, strength, soft=0):
        mask = Image.new('L', self.im.size)
        ImageDraw.Draw(mask).polygon(self.at(points), fill=round(255 * strength))
        if soft:
            mask = mask.filter(ImageFilter.GaussianBlur(soft * self.over))
        held = self.im.getchannel('A')
        self.im.paste(Image.new('RGBA', self.im.size, colour + (255,)), (0, 0), mask)
        self.im.putalpha(held)

    def done(self, rim=0.0):
        im = self.im
        if rim:
            small = im.resize((im.width // 2, im.height // 2), Image.BOX)
            edge = small.getchannel('A').filter(ImageFilter.MaxFilter(2 * max(1, round(rim * self.over / 2)) + 1))
            under = Image.new('RGBA', small.size, INK + (255,))
            under.putalpha(edge)
            under = under.resize(im.size, Image.BILINEAR)
            under.alpha_composite(im)
            im = under
        return im.convert('RGBa').resize((self.size, self.size), Image.BOX).convert('RGBA')


def curve(points, parts=8):
    out = []
    for i in range(len(points) - 1):
        a, b, c, d = points[max(i - 1, 0)], points[i], points[i + 1], points[min(i + 2, len(points) - 1)]
        for j in range(parts):
            t = j / parts
            out.append(tuple(0.5 * (2 * b[k] + (c[k] - a[k]) * t + (2 * a[k] - 5 * b[k] + 4 * c[k] - d[k]) * t * t + (3 * b[k] - a[k] - 3 * c[k] + d[k]) * t ** 3) for k in (0, 1)))
    return out + [points[-1]]


def swell(p, wide, top, height, crest, colours, left=0.0):
    line = [(left + wide * k / 60, top - crest * math.sin(2 * math.pi * k / 30 + 0.6) * (0.5 + 0.5 * k / 60)) for k in range(61)]
    foot = [(left + wide * (1 - k / 40), top + height * max(0, math.sin(math.pi * k / 40)) ** 0.55) for k in range(41)]
    p.washed(line + foot, *colours)
    return line


class RaftSeen:
    LONG, BEAM, LOGS, MAST, SAIL, FOOT = 4.0, 2.4, 6, 1.4, math.sqrt(12.0), 0.4

    def __init__(self, turn, up, away, scale, at):
        self.turn, self.up, self.away, self.scale, self.middle = math.radians(turn), math.radians(up), away, scale, at

    def to(self, x, y, z):
        c, s = math.cos(self.turn), math.sin(self.turn)
        a, b = x * c - z * s, x * s + z * c
        cu, su = math.cos(self.up), math.sin(self.up)
        high, deep = y * cu + b * su, b * cu - y * su
        k = self.scale * self.away / (self.away + deep)
        return self.middle[0] + a * k, self.middle[1] - high * k

    def cloth(self, u, v):
        belly = 0.75 * max(0, math.sin(math.pi * u)) ** 0.8 * (0.35 + 0.65 * math.sin(math.pi * min(1, 0.18 + 0.7 * (1 - v))))
        return self.to((u - 0.5) * self.SAIL, self.FOOT + v * self.SAIL + 0.28 * math.sin(math.pi * u) * (1 - v) ** 3, self.MAST + 0.1 + belly)

    def patch(self, u0, v0, u1, v1, fine=10):
        def side(a, b):
            return [self.cloth(a[0] + (b[0] - a[0]) * k / fine, a[1] + (b[1] - a[1]) * k / fine) for k in range(fine)]
        return side((u0, v0), (u1, v0)) + side((u1, v0), (u1, v1)) + side((u1, v1), (u0, v1)) + side((u0, v1), (u0, v0))


def mark_on(seen, high, size):
    def on(x, y):
        return seen.cloth(0.5 + x * size, high + y * size)

    def ring(r):
        return [on(r * math.cos(2 * math.pi * k / 48), r * math.sin(2 * math.pi * k / 48)) for k in range(48)]
    rays = []
    for a, b in (((0, 0.36), (0.02, 0.56)), ((0.26, 0.26), (0.41, 0.4)), ((-0.26, 0.26), (-0.4, 0.4)), ((0.37, 0), (0.56, 0.01)), ((-0.37, 0), (-0.55, -0.02))):
        way = (b[0] - a[0], b[1] - a[1])
        long_ = math.hypot(*way)
        side = (-way[1] / long_ * 0.04, way[0] / long_ * 0.04)
        middle = ((a[0] + b[0]) / 2, (a[1] + b[1]) / 2)
        rays.append([on(*a), on(middle[0] + side[0], middle[1] + side[1]), on(*b), on(middle[0] - side[0], middle[1] - side[1])])
    return ring(0.32), ring(0.225), ring(0.13), rays


def raft_large(size, over):
    p, s = Pic(size, over), size / 256
    seen = RaftSeen(-27, 13, 13, 41 * s, (118 * s, 186 * s))
    swell(p, 248 * s, 203 * s, 47 * s, 5 * s, (SEA_LIT, SEA_DEEP), 4 * s)
    log = seen.BEAM / seen.LOGS
    bow = seen.LONG / 2
    p.line([seen.to(0, 0, seen.MAST), seen.to(0, 4.28, seen.MAST)], 6.5 * s, WOOD_DARK)
    p.shape(seen.patch(0, 0, 1, 1, 24), CLOTH)
    for k in range(24):
        u = (k + 0.5) / 24
        lit = 0.5 + 0.5 * math.cos((u - 0.34) * 3.6)
        p.shape(seen.patch(k / 24, 0, (k + 1) / 24 + 0.004, 1, 12), mix(CLOTH_DARK, CLOTH_LIT, lit))
    p.shape(seen.patch(0.755, 0.77, 0.95, 0.94), PATCH)
    p.shape(seen.patch(0.06, 0.09, 0.27, 0.27), mix(PATCH, WOOD_LIT, 0.35))
    for u0, v0, u1, v1 in ((0.755, 0.77, 0.95, 0.94), (0.06, 0.09, 0.27, 0.27)):
        edge = seen.patch(u0 + 0.018, v0 + 0.018, u1 - 0.018, v1 - 0.018, 5)
        for a, b in zip(edge, edge[1:] + edge[:1]):
            p.line([a, (a[0] + (b[0] - a[0]) * 0.45, a[1] + (b[1] - a[1]) * 0.45)], 1.3 * s, WOOD_DARK)
    for v in (0.31, 0.64):
        p.line([seen.cloth(k / 30, v) for k in range(31)], 1.3 * s, mix(CLOTH_DARK, WOOD, 0.25))
    ring, hole, heart, rays = mark_on(seen, 0.52, 0.88)
    kept = p.im.copy()
    p.shape(ring, RED)
    mask = Image.new('L', p.im.size)
    ImageDraw.Draw(mask).polygon(p.at(hole), fill=255)
    p.im.paste(kept, (0, 0), mask)
    p.shape(heart, RED)
    for ray in rays:
        p.shape(ray, RED)
    p.veil(seen.patch(0.8, 0, 1, 1), WOOD_DARK, 0.22, 7 * s)
    p.line([seen.cloth(k / 30, 0) for k in range(31)], 2 * s, WOOD)
    p.line([seen.cloth(0, 0), seen.to(-0.6, 0.02, -1.0)], 1.6 * s, WOOD_END)
    p.line([seen.cloth(1, 0), seen.to(0.6, 0.02, -1.0)], 1.6 * s, WOOD_END)
    a, b = seen.to(-1.98, seen.FOOT + seen.SAIL + 0.05, seen.MAST + 0.08), seen.to(1.98, seen.FOOT + seen.SAIL + 0.05, seen.MAST + 0.08)
    p.line([a, b], 6 * s, WOOD_DARK)
    p.line([(a[0], a[1] - 1 * s), (b[0], b[1] - 1 * s)], 2.4 * s, WOOD_LIT)
    for k in range(9):
        x, y = seen.cloth(0.04 + 0.115 * k, 1)
        p.line([(x, y - 4.5 * s), (x, y + 2 * s)], 1.6 * s, WOOD_END)

    def log_laid(x, y, z0, z1, thick, end, colour=WOOD):
        near, far = seen.to(x, y, z0), seen.to(x, y, z1)
        rn = thick / 2 * seen.scale * seen.away / (seen.away + z0 * math.cos(seen.turn))
        rf = thick / 2 * seen.scale * seen.away / (seen.away + z1 * math.cos(seen.turn))
        way = math.atan2(far[1] - near[1], far[0] - near[0])
        nx, ny = -math.sin(way), math.cos(way)

        def band(lo, hi, c):
            p.shape([(near[0] + nx * rn * lo, near[1] + ny * rn * lo), (far[0] + nx * rf * lo, far[1] + ny * rf * lo), (far[0] + nx * rf * hi, far[1] + ny * rf * hi), (near[0] + nx * rn * hi, near[1] + ny * rn * hi)], c)
        p.disc(*far, rf, WOOD_DARK)
        for k in range(8):
            lo = -1 + k / 4
            band(lo, lo + 0.26, mix(mix(WOOD_LIT, colour, min(1, k / 3)), WOOD_DARK, max(0, (k - 3) / 4.5)))
        if end:
            p.disc(*near, rn, WOOD_DARK)
            p.disc(near[0], near[1], rn * 0.84, WOOD_END)
            p.disc(near[0] + rn * 0.05, near[1], rn * 0.5, mix(WOOD_END, WOOD, 0.45))
            p.disc(near[0] + rn * 0.05, near[1], rn * 0.32, WOOD_END)

    for k in sorted(range(seen.LOGS), key=lambda k: k if seen.turn < 0 else -k):
        x = -seen.BEAM / 2 + log * (k + 0.5)
        t = abs(k - 2.5) / 2.5
        stern = -bow + 0.05 * (1 + math.sin(k * 3.1)) + 0.12 * t
        log_laid(x, -log / 2, stern, bow - 0.2 * t, log * 1.02, True, mix(WOOD, WOOD_LIT, 0.35 * (k % 2)))

    def beam(z):
        a, b = seen.to(-1.3, 0.12, z), seen.to(1.3, 0.12, z)
        p.line([a, b], 9.5 * s, WOOD_DARK)
        p.line([(a[0], a[1] - 1.4 * s), (b[0], b[1] - 1.4 * s)], 4.6 * s, WOOD_LIT)
        for k in range(seen.LOGS):
            x, y = seen.to(-seen.BEAM / 2 + log * (k + 0.5), 0.12, z)
            for d in (-2.2, 1.6):
                p.line([(x + d * s, y - 5.2 * s), (x + (d + 1.6) * s, y + 6 * s)], 2 * s, WOOD_END)
    for z in (1.35, -1.35):
        beam(z)
    p.line([seen.to(0, 0.0, seen.MAST - 0.05), seen.to(0, 0.62, seen.MAST - 0.05)], 6.5 * s, WOOD_DARK)
    p.line([seen.to(0, 3.75, seen.MAST), seen.to(0, 4.28, seen.MAST)], 6.5 * s, WOOD)
    top = seen.to(0, 4.26, seen.MAST)
    rag = curve([top, (top[0] + 13 * s, top[1] - 4 * s), (top[0] + 25 * s, top[1] + 2 * s), (top[0] + 38 * s, top[1] - 3 * s)])
    p.shape(rag + [(top[0] + 31 * s, top[1] + 5 * s), (top[0] + 36 * s, top[1] + 9 * s)] + [(x, y + 10 * s) for x, y in reversed(rag[:18])], RED)

    crest = [(4 * s + 248 * s * k / 80, 221 * s - 4.5 * s * math.sin(2 * math.pi * k / 26 + 1.9)) for k in range(81)]
    foot = [(4 * s + 248 * s * (1 - k / 60), 221 * s + 30 * s * max(0, math.sin(math.pi * k / 60)) ** 0.6) for k in range(61)]
    p.washed(crest + foot, SEA, SEA_DEEP)
    p.line(crest, 3 * s, FOAM)
    for x, y, long_ in ((44, 235, 34), (112, 240, 46), (186, 233, 30)):
        p.line(curve([(x * s, y * s), ((x + long_ / 2) * s, (y - 3) * s), ((x + long_) * s, y * s)]), 2.2 * s, SEA_LIT)
    return p.done(2.6 * s)


def raft(size):
    if size == 256:
        return raft_large(size, 8)
    p = Pic(size, 16)
    if size == 16:
        p.box(7, 0, 2, 13, WOOD_DARK)
        p.shape([(3, 2), (13, 2), (14, 6), (15, 10), (11, 9.4), (5, 9.4), (1, 10), (2, 6)], CLOTH_LIT)
        p.box(2, 1, 12, 1, WOOD_DARK)
        p.box(9, 0, 3, 1, RED)
        p.ring(5, 3, 6, 2)
        p.box(1, 11, 14, 2, WOOD)
        p.box(1, 11, 14, 1, WOOD_LIT)
        p.box(0, 13, 16, 3, SEA)
        p.box(0, 13, 16, 1, SEA_LIT)
        return p.done(0.55)
    u = size / 24
    if size == 24:
        p.box(11, 0, 2, 18, WOOD_DARK)
        p.shape(curve([(3, 3), (2.6, 9), (1.4, 15)]) + curve([(1.4, 15), (12, 14), (22.6, 15)]) + curve([(22.6, 15), (21.4, 9), (21, 3)]), CLOTH_LIT)
        p.box(17, 4, 3, 3, PATCH)
        p.box(1, 2, 22, 1, WOOD_DARK)
        p.ring(8, 5, 8, 4)
        p.box(2, 16, 20, 3, WOOD)
        for k in range(5):
            p.disc(4 + 4 * k, 17.5, 1.5, WOOD_END)
        p.shape([(0, 20), (4, 19), (8, 20), (12, 19), (16, 20), (20, 19), (24, 20), (22, 24), (2, 24)], SEA)
        p.box(3, 21, 7, 1, SEA_LIT)
        return p.done(0.6)
    deep = 0.62
    p.box(11.2 * u, 0.2 * u, 1.6 * u, 18 * u, WOOD_DARK)
    left, right = curve([(3 * u, 3 * u), (2.2 * u, 9 * u), (1.2 * u, 14.6 * u)]), curve([(22.8 * u, 14.6 * u), (21.8 * u, 9 * u), (21 * u, 3 * u)])
    p.washed(left + curve([(1.2 * u, 14.6 * u), (12 * u, 13.4 * u), (22.8 * u, 14.6 * u)]) + right, CLOTH_LIT, CLOTH)
    p.shape([(18.6 * u, 3 * u), (21 * u, 3 * u)] + list(reversed(right)) + [(20 * u, 14.2 * u)], CLOTH_DARK)
    p.shape([(16.2 * u, 4 * u), (19.4 * u, 4.2 * u), (19.7 * u, 7 * u), (16.4 * u, 6.8 * u)], PATCH)
    if size >= 48:
        p.shape([(3.4 * u, 10.8 * u), (6.4 * u, 10.8 * u), (6.4 * u, 13.2 * u), (3 * u, 13.4 * u)], PATCH)
    p.line([(1.4 * u, 2.6 * u), (22.6 * u, 2.6 * u)], 1.1 * u, WOOD_DARK)
    p.line([(1.6 * u, 2.4 * u), (22.4 * u, 2.4 * u)], 0.45 * u, WOOD_LIT)
    sun = (11.6 * u, 9 * u)
    p.disc(*sun, 3.5 * u, RED)
    p.disc(*sun, 2.45 * u, CLOTH_LIT)
    p.disc(*sun, 1.45 * u, RED)
    if size >= 48:
        for a in (0, 45, 90, 135, 180):
            c, s = math.cos(math.radians(a)), -math.sin(math.radians(a))
            p.line([(sun[0] + 4.2 * u * c, sun[1] + 4.2 * u * s), (sun[0] + 5.3 * u * c, sun[1] + 5.3 * u * s)], 0.7 * u, RED)
        rag = [(12 * u, 0.2 * u), (16.4 * u, 0.5 * u), (15.4 * u, 1.1 * u), (16.2 * u, 1.8 * u), (12 * u, 1.6 * u)]
        p.shape(rag, RED)
    p.shape([(2.6 * u, 15.6 * u), (21.4 * u, 15.6 * u), (22.4 * u, 19.6 * u), (1.6 * u, 19.6 * u)], WOOD)
    p.box(2.2 * u, 15.4 * u, 19.6 * u, 0.9 * u, WOOD_LIT)
    for k in range(6):
        x = (3.4 + 3.44 * k) * u
        p.disc(x, 18 * u, 1.72 * u, WOOD_DARK)
        p.disc(x, 18 * u, 1.42 * u, WOOD_END)
        if size >= 48:
            p.disc(x, 18 * u, deep * u, WOOD)
    crest = [((0.3 + 23.4 * k / 60) * u, (20.1 - 0.5 * math.sin(2 * math.pi * k / 20)) * u) for k in range(61)]
    p.washed(crest + [((12 + 11.7 * math.cos(math.pi * k / 30)) * u, (20.1 + 3.7 * max(0, math.sin(math.pi * k / 30)) ** 0.6) * u) for k in range(31)], SEA, SEA_DEEP)
    p.line(crest, 0.5 * u, FOAM)
    p.line([(4 * u, 22 * u), (9 * u, 22 * u)], 0.45 * u, SEA_LIT)
    p.line([(14 * u, 22.3 * u), (18 * u, 22.3 * u)], 0.45 * u, SEA_LIT)
    return p.done(0.02 * size)


def arch_mouth():
    with open(os.path.join(ARCH, 'arch.json')) as f:
        head = f.read()

    def number(name):
        return float(head.split('"%s"' % name)[1].split(':')[1].split(',')[0].split('}')[0])
    m, n, unit = int(number('round')), int(number('through')), number('unit')
    with open(os.path.join(ARCH, 'arch.bin'), 'rb') as f:
        rows = struct.unpack('<%dh' % (2 * m * n * 3), f.read())
    i = n // 2

    def at(sheet, k):
        o = ((sheet * m + k) * n + i) * 3
        return rows[o + 2] * unit, rows[o + 1] * unit
    under, over = [at(0, k) for k in range(m)], [at(1, k) for k in range(m)]
    mouth = [q for q in under if q[1] > 0]
    middle = (min(x for x, _ in mouth) + max(x for x, _ in mouth)) / 2
    top = max(y for _, y in mouth)
    return [((x - middle) / top, y / top) for x, y in mouth], [((x - middle) / top, y / top) for x, y in over if y > top * 1.2]


def door_at(p, u, wide, high, line, mouth, fine):
    def shore(points):
        return [(x * u, y * u) for x, y in points]
    left = curve(shore([(0.4, line), (1.1, 15), (1.5, 10), (2.4, 6.2), (4.6, 4.2), (7, 3.6), (9.4, 4.4), (12, 5)]))
    right = curve(shore([(12, 5), (14.6, 4.2), (17, 3), (19.4, 3.6), (21.6, 5.6), (22.6, 9.6), (23, 15), (23.6, line)]))
    rock = left + right[1:]
    p.washed(rock, ROCK_LIT, ROCK)
    hole = [((12 + x * high * wide) * u, (line - y * high) * u) for x, y in mouth]
    hole = [(hole[0][0], line * u)] + hole + [(hole[-1][0], line * u)]
    return rock, hole


def door_large(size, over):
    p, s = Pic(size, over), size / 256
    u = size / 24
    mouth, _ = arch_mouth()
    line = 18.6
    rock, hole = door_at(p, u, 1.0, 11.6, line, mouth, True)
    p.veil([(0, 0), (6 * u, 0), (3.4 * u, line * u), (0, line * u)], ROCK_DARK, 0.35, 10 * s)
    p.veil([(24 * u, 0), (17 * u, 0), (21 * u, line * u), (24 * u, line * u)], (244, 214, 170), 0.3, 12 * s)
    for k in range(17):
        x = (1.8 + 1.27 * k) * u
        if 7.6 * u < x < 16.4 * u:
            low = 6.4 + 0.7 * math.sin(k * 2.1)
        else:
            low = 13 + 4 * math.sin(k * 1.7)
        p.veil([(x - 1.6 * s, 5.6 * u), (x + 2.2 * s, 5.4 * u), (x + (1 + 3 * math.sin(k)) * s, low * u)], ROCK_DARK, 0.6, 0.8 * s)
    for k in range(30):
        q = rock[2 + round(k * (len(rock) - 5) / 29)]
        if q[1] < 7.6 * u:
            r = (4.4 + 2.2 * math.sin(k * 2.7)) * s
            p.disc(q[0], q[1] + 1 * s, r * 1.35, mix(GREEN, INK, 0.42), r)
    for k in range(30):
        q = rock[2 + round(k * (len(rock) - 5) / 29)]
        if q[1] < 7.6 * u:
            r = (3.6 + 2 * math.sin(k * 2.7)) * s
            p.disc(q[0] + 1 * s, q[1] - 1.6 * s, r * 1.2, GREEN, r * 0.8)
    p.washed(hole, SKY_HIGH, SKY_LOW)
    held = Image.new('L', p.im.size)
    ImageDraw.Draw(held).polygon(p.at(hole), fill=255)
    kept = p.im.copy()
    p.disc(12 * u, 14.6 * u, 3.6 * u, mix(SKY_LOW, SUN, 0.45))
    p.disc(12 * u, 14.6 * u, 2.6 * u, SUN)
    smoke = [((14.5 + 0.35 * math.sin(k * 0.045) * k / 200) * u, (18 - 0.055 * k) * u) for k in range(220)]
    for k, q in enumerate(smoke):
        p.disc(*q, (1.4 + 0.017 * k) * s, mix(mix(SKY_LOW, FEATHER_SHADE, 0.55), SKY_HIGH, k / 250))
    kept.paste(p.im, (0, 0), held)
    p.im = kept
    p.on = ImageDraw.Draw(p.im)
    inner = [((x - 12 * u) * 0.9 + 12.35 * u, (y - line * u) * 0.955 + line * u) for x, y in hole]
    lit = Image.new('L', p.im.size)
    ImageDraw.Draw(lit).polygon(p.at(hole), fill=255)
    ImageDraw.Draw(lit).polygon(p.at(inner), fill=0)
    p.im.paste(Image.new('RGBA', p.im.size, (132, 66, 52, 255)), (0, 0), lit)
    crest = [((0.2 + 23.6 * k / 80) * u, (line + 0.05 * math.sin(k * 0.9)) * u) for k in range(81)]
    p.washed(crest + [((12 + 11.8 * math.cos(math.pi * k / 40)) * u, (line + 5 * max(0, math.sin(math.pi * k / 40)) ** 0.6) * u) for k in range(41)], SEA, SEA_DEEP)
    for k in range(9):
        half = (3.2 - 0.12 * k + 0.7 * math.sin(k * 2.3)) * u
        y = (line + 0.4 + 0.5 * k) * u
        p.line([(12 * u - half * 0.7, y), (12 * u + half * 0.7, y)], (3.2 - 0.1 * k) * s, mix(SUN, SKY_LOW, k / 8))
    x, y = 11.0 * u, (line + 0.9) * u
    p.shape([(x - 1.75 * u, y - 4.1 * u), (x + 1.55 * u, y - 4.1 * u), (x + 1.8 * u, y - 0.95 * u), (x - 2 * u, y - 0.95 * u)], INK)
    p.line([(x, y - 5 * u), (x, y)], 2.4 * s, INK)
    p.line([(x - 1.9 * u, y - 0.1 * u), (x + 1.9 * u, y - 0.1 * u)], 6 * s, INK)
    return p.done(2.6 * s)


def door(size):
    if size == 256:
        return door_large(size, 8)
    mouth, _ = arch_mouth()
    p = Pic(size, 16)
    if size == 16:
        p.shape([(0, 13), (1, 4), (4, 1), (7, 2), (9, 2), (12, 1), (15, 4), (16, 13)], ROCK_LIT)
        p.shape([(5, 13), (5, 7), (6, 5), (8, 4), (10, 5), (11, 7), (11, 13)], SKY_HIGH)
        p.disc(8, 10, 2.5, SUN)
        p.box(0, 13, 16, 3, SEA)
        p.box(6, 13, 4, 1, SKY_LOW)
        p.box(7, 14, 2, 1, SKY_LOW)
        return p.done(0.55)
    u, line = size / 24, 19
    rock, hole = door_at(p, u, 1.22, 12, line, mouth, False)
    p.shape([(1 * u, line * u), (1.8 * u, 9 * u), (4 * u, 5 * u), (5 * u, line * u)], ROCK)
    p.line([q for q in rock if q[1] < 6.2 * u], 1.3 * u, GREEN)
    p.washed(hole, SKY_HIGH, SKY_LOW)
    p.disc(12 * u, 14.8 * u, 2.7 * u, SUN)
    p.washed([(0.3 * u, line * u), (23.7 * u, line * u)] + [((12 + 11.7 * math.cos(math.pi * k / 30)) * u, (line + 4.6 * max(0, math.sin(math.pi * k / 30)) ** 0.6) * u) for k in range(31)], SEA, SEA_DEEP)
    for k in range(3):
        p.box((9 + k) * u, (line + 0.4 + 1.3 * k) * u, (6 - 2 * k) * u, 0.7 * u, SKY_LOW)
    if size >= 32:
        p.shape([(9.6 * u, 15.4 * u), (12.6 * u, 15.4 * u), (12.9 * u, 18.4 * u), (9.3 * u, 18.4 * u)], INK)
        p.box(9 * u, 18.7 * u, 4.2 * u, 0.9 * u, INK)
        p.box(10.8 * u, 14.6 * u, 0.6 * u, 4.4 * u, INK)
    return p.done(0.02 * size)


def wing(side, middle, foot, reach, feathers, wide):
    def arm(t):
        if t < 0.45:
            k = t / 0.45
            x, y = 0.8 + 5.6 * k, 0.4 + 8.2 * k
        else:
            k = (t - 0.45) / 0.55
            x, y = 6.4 + 4.4 * k, 8.6 + 6 * k
        return middle + side * x * reach, foot - y * reach
    out = []
    for k in range(feathers):
        t = (k + 0.4) / feathers
        angle = math.radians(-38 + 112 * t ** 0.9)
        long_ = (6.2 + 3.4 * math.sin(math.pi * (0.15 + 0.62 * t))) * (0.8 if k == feathers - 1 else 1) * reach
        root, way = arm(t), (math.cos(angle) * side, -math.sin(angle))
        across = (way[1], -way[0])

        def leaf(a, b):
            left, right = [], []
            for j in range(11):
                v = a + (b - a) * j / 10
                half = wide * reach * math.sin(math.pi * (0.2 + 0.72 * v ** 0.8)) / 2
                x, y = root[0] + way[0] * long_ * v, root[1] + way[1] * long_ * v
                left.append((x + across[0] * half, y + across[1] * half))
                right.append((x - across[0] * half, y - across[1] * half))
            return left + right[::-1]
        out.append((leaf(0, 1), leaf(0.7, 1), [root, (root[0] + way[0] * long_ * 0.86, root[1] + way[1] * long_ * 0.86)]))
    return out, [arm(k / 12) for k in range(13)]


def fish_at(p, x, y, long_, high, tail=True):
    body = [(x - long_ / 2 + long_ * k / 20, y - high * math.sin(math.pi * min(1, 0.06 + 0.9 * k / 20)) ** 0.8) for k in range(21)]
    body += [(x - long_ / 2 + long_ * (1 - k / 20), y + high * math.sin(math.pi * min(1, 0.06 + 0.9 * (1 - k / 20))) ** 0.8) for k in range(21)]
    if tail:
        p.shape([(x - long_ * 0.42, y), (x - long_ * 0.78, y - high * 1.25), (x - long_ * 0.66, y), (x - long_ * 0.78, y + high * 1.25)], RED)
    p.shape(body, RED)


def tern_large(size, over):
    p, s = Pic(size, over), size / 256
    c, r = 128 * s, 122 * s
    ring = [(c + r * math.cos(2 * math.pi * k / 180), c + r * math.sin(2 * math.pi * k / 180)) for k in range(180)]
    p.washed(ring, DUSK, (240, 150, 92))
    held = p.im.getchannel('A')
    p.shape([(0, 186 * s)] + [(256 * s * k / 60, (186 - 3 * math.sin(k * 0.5)) * s) for k in range(61)] + [(256 * s, 256 * s), (0, 256 * s)], SEA_DEEP)
    for x, y, long_ in ((30, 200, 40), (182, 198, 46), (70, 236, 34), (150, 240, 30)):
        p.line(curve([(x * s, y * s), ((x + long_ / 2) * s, (y - 3) * s), ((x + long_) * s, y * s)]), 2.4 * s, SEA)
    p.im.putalpha(held)
    middle, foot, reach = 128 * s, 142 * s, 5.55 * s
    for side in (-1, 1):
        feathers, arm = wing(side, middle, foot, reach, 11, 3.1)
        for k, (whole, tip, rib) in enumerate(feathers):
            p.shape(whole, FEATHER if k % 2 else mix(FEATHER, FEATHER_SHADE, 0.55))
            p.shape(tip, RED)
            p.line(rib, 1 * s, FEATHER_SHADE)
        p.line(arm, 10 * s, RED)
        p.line(arm, 3 * s, mix(RED, CLOTH, 0.35))
        p.shape([(middle, (foot + 12 * s)), (middle + side * 13 * s, foot + 50 * s), (middle + side * 3 * s, foot + 40 * s)], FEATHER_SHADE)
    p.disc(middle, foot + 10 * s, 13 * s, FEATHER, 27 * s)
    p.disc(middle, foot - 16 * s, 11 * s, FEATHER, 12 * s)
    p.shape([(middle - 10 * s, foot - 20 * s), (middle, foot - 30 * s), (middle + 10 * s, foot - 20 * s), (middle, foot - 23 * s)], INK)
    p.shape([(middle - 4.5 * s, foot - 15 * s), (middle + 4.5 * s, foot - 15 * s), (middle, foot + 7 * s)], RED)
    for side in (-1, 1):
        p.disc(middle + side * 6.4 * s, foot - 16 * s, 2 * s, INK)
    p.disc(middle, foot + 20 * s, 4 * s, SUN)
    fish_at(p, middle + 5 * s, 211 * s, 78 * s, 16 * s)
    for k in range(3):
        x = middle + (-14 + 13 * k) * s
        p.line(curve([(x, 201 * s), (x + 5 * s, 211 * s), (x, 221 * s)]), 2 * s, CLOTH)
    p.disc(middle + 33 * s, 207 * s, 3 * s, INK)
    return p.done(2.6 * s)


def tern(size):
    if size == 256:
        return tern_large(size, 8)
    p = Pic(size, 16)
    if size == 16:
        p.disc(8, 8, 7.6, DUSK_LOW)
        for f in (lambda x: x, lambda x: 16 - x):
            p.shape([(f(8), 10), (f(7), 7), (f(4), 4), (f(1.5), 3), (f(2), 6), (f(4), 8), (f(7), 11)], FEATHER)
            p.line([(f(7), 6.8), (f(4), 3.7), (f(1.6), 2.7)], 1, RED)
        p.box(7, 6, 2, 5, FEATHER)
        p.box(5, 12, 6, 2, RED)
        p.box(4, 12, 1, 2, RED)
        return p.done(0.4)
    u = size / 24
    p.washed([((12 + 11.4 * math.cos(2 * math.pi * k / 120)) * u, (12 + 11.4 * math.sin(2 * math.pi * k / 120)) * u) for k in range(120)], DUSK, DUSK_LOW)
    middle, foot, reach = 12 * u, 13.4 * u, 0.53 * u
    count = 5 if size < 48 else 7
    for side in (-1, 1):
        feathers, arm = wing(side, middle, foot, reach, count, 4.6 if size < 48 else 3.8)
        for k, (whole, tip, _) in enumerate(feathers):
            p.shape(whole, FEATHER if k % 2 or size < 48 else mix(FEATHER, FEATHER_SHADE, 0.5))
            if size >= 32:
                p.shape(tip, RED)
        p.line(arm, 1.1 * u, RED)
    p.disc(middle, foot + 1 * u, 1.4 * u, FEATHER, 2.6 * u)
    p.disc(middle, foot - 1.6 * u, 1.15 * u, FEATHER)
    p.shape([(middle - 0.6 * u, foot - 1.6 * u), (middle + 0.6 * u, foot - 1.6 * u), (middle, foot + 0.4 * u)], RED)
    fish_at(p, middle + 0.5 * u, 19.8 * u, 7.6 * u, 1.55 * u)
    if size >= 32:
        p.disc(middle + 3.1 * u, 19.4 * u, 0.4 * u, FEATHER)
    return p.done(0.02 * size)


IDEAS = {'raft': raft, 'door': door, 'tern': tern}
LARGE = {'raft': raft_large, 'door': door_large, 'tern': tern_large}
SAID = {
    'raft': ('1  The raft under her patched sail', "the raft's own plan, the crew's sun, the wreck's rag at the mast's head"),
    'door': ('2  The Evening Door', 'its arch by its own numbers, the sun and the smoke in it, a raft going in'),
    'tern': ('3  The wooden tern over the fish', "the near village's marks: keep the one under the other and the way in is ahead"),
}


def ico_of(pictures):
    held = []
    for im in pictures:
        out = io.BytesIO()
        im.save(out, 'PNG', optimize=True)
        if im.width >= 256:
            held.append(out.getvalue())
            continue
        n, stride = im.width, (im.width + 31) // 32 * 4
        rows = im.transpose(Image.FLIP_TOP_BOTTOM)
        r, g, b, a = rows.split()
        clear = bytearray(stride * n)
        for y in range(n):
            for x in range(n):
                if a.getpixel((x, y)) == 0:
                    clear[y * stride + x // 8] |= 128 >> (x % 8)
        head = struct.pack('<IiiHHIIiiII', 40, n, 2 * n, 1, 32, 0, 4 * n * n + len(clear), 0, 0, 0, 0)
        held.append(head + Image.merge('RGBA', (b, g, r, a)).tobytes() + bytes(clear))
    out, at = struct.pack('<HHH', 0, 1, len(held)), 6 + 16 * len(held)
    for im, data in zip(pictures, held):
        out += struct.pack('<BBBBHHII', im.width % 256, im.height % 256, 0, 0, 1, 32, len(data), at)
        at += len(data)
    return out + b''.join(held)


def letters(size, bold=False):
    for name in (('DejaVuSans-Bold.ttf', 'arialbd.ttf') if bold else ('DejaVuSans.ttf', 'arial.ttf')):
        try:
            return ImageFont.truetype(name, size)
        except OSError:
            pass
    return ImageFont.load_default(size)


def neighbours(im, y, step, size, first, count, ours):
    on = ImageDraw.Draw(im)
    tones = ((0, 120, 212), (247, 181, 0), (16, 137, 62), (232, 17, 35), (116, 77, 169), (0, 153, 188), (255, 140, 0), (90, 90, 96), (240, 240, 244), (30, 30, 34))
    k = 0
    for i in range(count):
        x = first + i * step
        if i in ours:
            im.alpha_composite(ours[i], (x, y))
            continue
        a, b = tones[k * 7 % 10], tones[(k * 3 + 4) % 10]
        kind = k % 5
        box = (x + 1, y + 1, x + size - 2, y + size - 2)
        if kind == 0:
            on.rounded_rectangle(box, size // 5, fill=a)
            on.ellipse((x + size * 0.3, y + size * 0.3, x + size * 0.7, y + size * 0.7), fill=b)
        elif kind == 1:
            on.ellipse(box, fill=a)
            on.pieslice(box, 20, 160, fill=b)
        elif kind == 2:
            on.rectangle((x + 1, y + size * 0.22, x + size - 2, y + size * 0.85), fill=a)
            on.rectangle((x + 1, y + size * 0.36, x + size - 2, y + size * 0.85), fill=b)
        elif kind == 3:
            on.polygon([(x + size / 2, y + 1), (x + size - 2, y + size - 2), (x + 1, y + size - 2)], fill=a)
        else:
            on.rounded_rectangle(box, 2, outline=a, width=max(2, size // 8))
        k += 1


def sheet(drawn):
    wide, row, top = 1240, 330, 70
    im = Image.new('RGBA', (wide, top + row * 3 + 470), (246, 243, 236, 255))
    on = ImageDraw.Draw(im)
    on.text((30, 20), "Boat's icon: three ideas", font=letters(26, True), fill=INK)
    for k, name in enumerate(IDEAS):
        y = top + row * k
        on.rectangle((0, y, wide // 2, y + row - 1), fill=(243, 243, 243))
        on.rectangle((wide // 2, y, wide, y + row - 1), fill=(32, 32, 32))
        for side in (0, 1):
            x = 24 + side * wide // 2
            ink = (40, 40, 44) if side == 0 else (232, 232, 236)
            on.text((x, y + 10), SAID[name][0] if side == 0 else '', font=letters(16, True), fill=ink)
            im.alpha_composite(drawn[name][256], (x, y + 44))
            for size, dx, dy in ((64, 280, 44), (48, 360, 52), (32, 424, 60), (24, 470, 64), (16, 508, 68)):
                im.alpha_composite(drawn[name][size], (x + dx, y + dy))
                on.text((x + dx, y + 116), str(size), font=letters(11), fill=ink)
            for size, dx in ((16, 280), (24, 420)):
                im.alpha_composite(drawn[name][size].resize((128, 128), Image.NEAREST), (x + dx, y + 150))
            on.text((x + 280, y + 284), '16 and 24, eight and five times as large', font=letters(11), fill=ink)
    y = top + row * 3 + 14
    on.text((30, y), 'Beside thirty others, at 24 and at 16 dots', font=letters(18, True), fill=INK)
    y += 34
    for tone in ((32, 32, 32), (238, 238, 240)):
        for size in (24, 16):
            on.rectangle((0, y, wide, y + 48), fill=tone)
            neighbours(im, y + 24 - size // 2, 37, size, 24, 33, {7: drawn['raft'][size], 16: drawn['door'][size], 25: drawn['tern'][size]})
            y += 48
        y += 10
    for name in IDEAS:
        on.text((30, y + 8), SAID[name][0] + ': ' + SAID[name][1], font=letters(14), fill=INK)
        y += 24
    im = im.crop((0, 0, wide, y + 24))
    im.convert('RGB').save(os.path.join(STUDY, 'sheet.png'), optimize=True)


def draw():
    drawn = {}
    for name, idea in IDEAS.items():
        folder = os.path.join(STUDY, name)
        os.makedirs(folder, exist_ok=True)
        drawn[name] = {size: idea(size) for size in SIZES}
        for size, im in drawn[name].items():
            im.save(os.path.join(folder, f'{size}.png'), optimize=True)
        with open(os.path.join(folder, 'boat.ico'), 'wb') as f:
            f.write(ico_of([drawn[name][size] for size in SIZES]))
        print(f'{name}: {", ".join(str(s) for s in SIZES)} and boat.ico')
    sheet(drawn)


def meta(name):
    return hashlib.md5(f'Boat icon {name}'.encode()).hexdigest()


def import_settings(name):
    with open(os.path.join(ROOT, 'unity', 'Assets', 'Boat', 'Textures', 'Cloth.png.meta')) as f:
        said = f.read()
    for was, now in ((r'guid: \w+', f'guid: {meta(name)}'), ('enableMipMap: 1', 'enableMipMap: 0'), ('aniso: 4', 'aniso: 1'), (r'wrap([UVW]): 0', r'wrap\1: 1'), ('nPOTScale: 1', 'nPOTScale: 0'), ('alphaIsTransparency: 0', 'alphaIsTransparency: 1'), ('textureType: 0', 'textureType: 2'), ('textureCompression: 1', 'textureCompression: 0')):
        said, n = re.subn(was, now, said)
        if not n:
            sys.exit(f'the import settings of Cloth.png hold no {was}')
    return said


def use(name):
    if name not in IDEAS:
        sys.exit(f'no idea {name}: {", ".join(IDEAS)}')
    os.makedirs(GAME, exist_ok=True)
    with open(GAME + '.meta', 'w', newline='\n') as f:
        f.write(f'fileFormatVersion: 2\nguid: {meta("folder")}\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {{}}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n')
    for size in UNITY_ASKS:
        im = IDEAS[name](size) if size in SIZES else LARGE[name](size, max(3, 2048 // size))
        im.save(os.path.join(GAME, f'Boat {size}.png'), optimize=True)
        with open(os.path.join(GAME, f'Boat {size}.png.meta'), 'w', newline='\n') as f:
            f.write(import_settings(f'{size}.png'))
    shutil.copyfile(os.path.join(STUDY, name, 'boat.ico'), LAUNCHER)
    print(f'{name} is the icon of the game, the launcher and the setup')


if __name__ == '__main__':
    if sys.argv[1:2] == ['use']:
        use(sys.argv[2] if len(sys.argv) > 2 else '')
    else:
        draw()
