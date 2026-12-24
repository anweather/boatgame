# How blocky a picture of rock is (#1660), the same sums for a photograph and for the game: python3 tools/measure/rock-edges.py <picture> [--within left,top,right,bottom] [--opening x,y,spread]... [--faces 1] all as shares of the picture. The spread of its edges' directions (0 all one way, 1 even over all), how much of them lies level or plumb within 5 degrees; and, given a point in an opening or the sky, its outline taken as straight pieces: how many of its corners are right angles, and how much of it is level treads and plumb risers. With --faces the same is asked of the edges inside the rock: the patches of one brightness it falls into, light faces and dark, each traced like an outline.
import math, sys
import numpy as np
from PIL import Image

WIDE = 1200


def directions(grey, inside):
    k = np.array([1, 4, 6, 4, 1]) / 16
    soft = grey
    for axis in (0, 1):
        soft = np.apply_along_axis(lambda r: np.convolve(r, k, 'same'), axis, soft)
    across, down = np.gradient(soft, axis=1), np.gradient(soft, axis=0)
    strong = np.hypot(across, down)
    inside = inside.copy()
    inside[:4], inside[-4:], inside[:, :4], inside[:, -4:] = False, False, False, False
    strong[~inside] = 0
    strong[strong < np.percentile(strong[inside], 70)] = 0
    lies = (np.degrees(np.arctan2(down, across)) + 90) % 180
    tally = np.histogram(lies, bins=36, range=(0, 180), weights=strong)[0]
    share = tally / tally.sum()
    spread = -(share[share > 0] * np.log(share[share > 0])).sum() / math.log(36)
    off = np.minimum(lies % 90, 90 - lies % 90)
    return spread, strong[off < 5].sum() / strong.sum()


def opening(rgb, x, y, most):
    high, wide = rgb.shape[:2]
    from collections import deque
    seed = rgb[int(y * high), int(x * wide)]
    near = np.abs(rgb - seed).max(axis=2) < most
    seen = np.zeros((high, wide), bool)
    line = deque([(int(y * high), int(x * wide))])
    seen[line[0]] = True
    while line:
        j, i = line.popleft()
        for b, a in ((j + 1, i), (j - 1, i), (j, i + 1), (j, i - 1)):
            if 0 <= b < high and 0 <= a < wide and near[b, a] and not seen[b, a] and np.abs(rgb[b, a] - rgb[j, i]).max() < 14:
                seen[b, a] = True
                line.append((b, a))
    return seen


def outline(seen):
    high, wide = seen.shape
    tall = np.pad(seen, 1)
    starts = np.argwhere(tall)
    at = tuple(starts[0])
    ways = [(0, 1), (1, 1), (1, 0), (1, -1), (0, -1), (-1, -1), (-1, 0), (-1, 1)]
    ring, way, first = [at], 0, None
    while len(ring) < 60000:
        for k in range(8):
            turn = (way + 6 + k) % 8
            to = (at[0] + ways[turn][0], at[1] + ways[turn][1])
            if tall[to]:
                break
        else:
            break
        if first is None:
            first = (at, turn)
        elif (at, turn) == first:
            break
        at, way = to, turn
        ring.append(at)
    return [(i - 1, j - 1) for j, i in ring], wide, high


def pieces(ring, slack):
    kept, stack = {0, len(ring) - 1}, [(0, len(ring) - 1)]
    p = np.array(ring, float)
    while stack:
        a, b = stack.pop()
        if b - a < 2:
            continue
        along = p[b] - p[a]
        long1 = np.hypot(*along)
        rest = p[a + 1:b] - p[a]
        off = np.abs(rest[:, 0] * along[1] - rest[:, 1] * along[0]) / long1 if long1 > 1e-6 else np.hypot(rest[:, 0], rest[:, 1])
        k = int(off.argmax())
        if off[k] > slack:
            kept.add(a + 1 + k)
            stack += [(a, a + 1 + k), (a + 1 + k, b)]
    return p[sorted(kept)]


def faces(grey, inside):
    k = np.array([1, 4, 6, 4, 1]) / 16
    for _ in range(3):
        for axis in (0, 1):
            grey = np.apply_along_axis(lambda r: np.convolve(r, k, 'same'), axis, grey)
    square, whole, high, wide = 0, 0, *grey.shape
    for cut in np.percentile(grey[inside], (15, 30, 50, 70)):
        left = (grey < cut) & inside
        while True:
            here = np.argwhere(left)
            if not len(here):
                break
            patch, line = np.zeros_like(left), [tuple(here[0])]
            left[line[0]] = False
            for j, i in line:
                patch[j, i] = True
                for b, a in ((j + 1, i), (j - 1, i), (j, i + 1), (j, i - 1)):
                    if 0 <= b < high and 0 <= a < wide and left[b, a]:
                        left[b, a] = False
                        line.append((b, a))
            if len(line) < 120:
                continue
            share, _, _, met = corners(pieces(outline(patch)[0], 2.2), wide, high)
            square += share * met
            whole += met
    return square / max(whole, 1), whole


def corners(line, wide, high):
    whole = square = 0
    level = plumb = length = 0.0
    border = lambda q: q[0] < 3 or q[1] < 3 or q[0] > wide - 4 or q[1] > high - 4
    for k in range(1, len(line) - 1):
        u, v = line[k] - line[k - 1], line[k + 1] - line[k]
        if border(line[k]) or min(np.hypot(*u), np.hypot(*v)) < 4:
            continue
        turn = abs(math.degrees(math.atan2(u[0] * v[1] - u[1] * v[0], u @ v)))
        whole += 1
        square += 78 < turn < 102
    for a, b in zip(line, line[1:]):
        if border(a) and border(b):
            continue
        run = math.hypot(*(b - a))
        lies = math.degrees(math.atan2(b[1] - a[1], b[0] - a[0])) % 180
        length += run
        level += run * (min(lies, 180 - lies) < 8)
        plumb += run * (abs(lies - 90) < 8)
    return square / max(whole, 1), level / max(length, 1), plumb / max(length, 1), whole


if __name__ == '__main__':
    image = Image.open(sys.argv[1]).convert('RGB')
    image = image.resize((WIDE, round(WIDE * image.height / image.width)), Image.LANCZOS)
    rgb = np.asarray(image, float)
    high, wide = rgb.shape[:2]
    inside = np.zeros((high, wide), bool)
    given = [a.split(',') for f, a in zip(sys.argv[2:], sys.argv[3:]) if f == '--within']
    l, t, r, b = map(float, given[0]) if given else (0, 0, 1, 1)
    inside[int(t * high):int(b * high), int(l * wide):int(r * wide)] = True
    said = []
    for flag, value in zip(sys.argv[2:], sys.argv[3:]):
        if flag != '--opening':
            continue
        x, y, most = map(float, value.split(','))
        seen = opening(rgb, x, y, most * 255)
        inside &= ~seen
        square, level, plumb, whole = corners(pieces(outline(seen)[0], 2.2), wide, high)
        said.append(f'outline of {seen.mean():.0%} of the picture: {square:.0%} of {whole} corners right angles, {level:.0%} level, {plumb:.0%} plumb')
    if '--faces' in sys.argv:
        square, whole = faces(rgb.mean(axis=2), inside)
        said.append(f'inside the rock {square:.0%} of {whole} corners right angles')
    spread, square = directions(rgb.mean(axis=2), inside)
    print(f"{sys.argv[1].split('/')[-1]}: directions spread {spread:.3f}, level or plumb {square:.0%}" + ''.join('; ' + s for s in said))
