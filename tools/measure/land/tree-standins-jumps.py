# The trees' stand-ins' sharp drifts measured (F49, tools/measure/land/tree-standins.mjs --sharp): python3 tools/measure/land/tree-standins-jumps.py <folder> <name:line[:over[:box]]> ... reads each <name>-before/ and <name>-after/ film (full-size frames, f0000.png on) with its <name>-<mode>-drift.csv, and says for each the most of the middle of the picture (seven tenths each way, or what the share box leaves at each edge when it is given, where the trees stand in the narrowed view, no sea in it) whose brightness changes by over 24 of 255 from one frame to the next, and that change less the middle of the five frames' changes either side (the drift's own steady change), its jump: the largest jump over the drift (its first five frames left out, where the drift starts) and within a second of the frame where the eye crosses the line (its distance from the drift's metres along the ground and its height over the place).
import csv
import os
import sys

from PIL import Image, ImageChops

STEP = 24


def changed(a, b, edge=0.15):
    w, h = a.size
    box = (int(w * edge), int(h * edge), int(w * (1 - edge)), int(h * (1 - edge)))
    d = ImageChops.difference(a.crop(box), b.crop(box)).point(lambda v: 255 if v > STEP else 0)
    hist = d.histogram()
    return hist[255] / float(sum(hist))


def main():
    if len(sys.argv) < 3 or sys.argv[1] in ('-h', '--help'):
        print('python3 tools/measure/land/tree-standins-jumps.py <folder> <name:line> ...')
        return 0
    folder = sys.argv[1]
    for arg in sys.argv[2:]:
        parts = arg.split(':')
        name, line = parts[0], float(parts[1])
        over = float(parts[2]) if len(parts) > 2 else 0.0
        edge = float(parts[3]) if len(parts) > 3 else 0.15
        for mode in ('before', 'after'):
            film = os.path.join(folder, f'{name}-{mode}')
            rows = os.path.join(folder, f'{name}-{mode}-drift.csv')
            if not os.path.isdir(film) or not os.path.exists(rows):
                continue
            metres = {int(r['frame']): (float(r['metres']) ** 2 + over ** 2) ** 0.5 for r in csv.DictReader(open(rows))}
            crossing = min(metres, key=lambda f: abs(metres[f] - line))
            prev, frames, changes, size = None, [], [], None
            for i in sorted(metres):
                path = os.path.join(film, f'f{i:04d}.png')
                if not os.path.exists(path):
                    continue
                im = Image.open(path).convert('L')
                size = im.size
                if prev is not None:
                    frames.append(i)
                    changes.append(changed(prev, im, edge))
                prev = im
            best, near = (0.0, -1, 0.0), (0.0, -1, 0.0)
            for k, i in enumerate(frames):
                if i < 5:
                    continue
                around = sorted(changes[max(0, k - 5):k] + changes[k + 1:k + 6])
                jump = changes[k] - around[len(around) // 2]
                if jump > best[0]:
                    best = (jump, i, changes[k])
                if abs(i - crossing) <= 30 and jump > near[0]:
                    near = (jump, i, changes[k])
            print(f'{name} {mode} ({size[0]}x{size[1]}, line {line:g} m at frame {crossing}): largest jump {best[0] * 100:.2f}% of the picture at frame {best[1]} ({metres.get(best[1], 0):.0f} m, {best[2] * 100:.2f}% changed); within a second of the line {near[0] * 100:.2f}% at frame {near[1]} ({metres.get(near[1], 0):.0f} m)')
    return 0


if __name__ == '__main__':
    sys.exit(main())
