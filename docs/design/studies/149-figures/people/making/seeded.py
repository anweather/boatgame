# The game's own seeded hash (Scripts/World/Seeded.cs, Unit) and the picks a person makes from it, so that this Python and the game's C# pick the same.
import math

M = 0xFFFFFFFF


def unit(seed, i):
    h = ((seed & M) * 0x9E3779B1 ^ ((i + 1) & M) * 0x85EBCA77) & M
    h ^= h >> 15
    h = h * 0x2C1B3C6D & M
    h ^= h >> 12
    h = h * 0x297A2D39 & M
    h ^= h >> 15
    return (h & 0xFFFFFF) / 16777216


class Picks:
    def __init__(s, seed):
        s.seed, s.n = (seed[0] * 31 + seed[1]) if isinstance(seed, (list, tuple)) else seed, 0

    def random(s):
        s.n += 1
        return unit(s.seed, s.n - 1)

    def uniform(s, a, b, count=None):
        return a + (b - a) * s.random() if count is None else [a + (b - a) * s.random() for _ in range(count)]

    def integers(s, a, b):
        return a + int(s.random() * (b - a))

    def normal(s, mean, wide, count):
        out = []
        for _ in range(count):
            r = math.sqrt(-2 * math.log(1 - s.random() * .999999))
            out.append(mean + wide * r * math.cos(2 * math.pi * s.random()))
        return out
