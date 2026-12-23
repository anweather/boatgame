# The level gaps through small clouds, counted in a picture of the sky (#1546): of the pixels that hold cloud (away from the sky's own colour round them, a wide median), the share that is much thinner than cloud both over and under it within a few pixels (a cloud cut like a stack of plates), beside the same count sideways, which a ragged cloud has as much of. Usage: python3 tools/views/level_gaps.py <picture>[@x,y,w,h] ... [--under <share of the height counted, from the top, 0.88>]
import sys

import numpy as np
from PIL import Image, ImageFilter

REACH, DEEP, CLOUD, SMALLER = 8, 0.25, 0.08, 4


def cloud(picture):
    small = picture.resize((picture.width // SMALLER, picture.height // SMALLER), Image.BOX)
    behind = small.filter(ImageFilter.MedianFilter(61)).resize(picture.size, Image.BILINEAR)
    return np.abs(np.asarray(picture, float) - np.asarray(behind, float)) / 255


def gaps(c, axis):
    before, after = np.zeros_like(c), np.zeros_like(c)
    for k in range(1, REACH + 1):
        before, after = np.maximum(before, np.roll(c, k, axis)), np.maximum(after, np.roll(c, -k, axis))
    both = np.minimum(before, after)
    return ((both > CLOUD) & (c < both * (1 - DEEP))).sum()


def main(args):
    under = 0.88
    if '--under' in args:
        at = args.index('--under')
        under = float(args[at + 1])
        args = args[:at] + args[at + 2:]
    for given in args:
        name, _, box = given.partition('@')
        c = cloud(Image.open(name).convert('L'))
        c = c[:int(c.shape[0] * under)]
        if box:
            x, y, w, h = map(int, box.split(','))
            c = c[y:y + h, x:x + w]
        held = max((c > CLOUD).sum(), 1)
        print(f'{given}: cloud {held} px, level gaps {100 * gaps(c, 0) / held:.1f}%, upright gaps {100 * gaps(c, 1) / held:.1f}%')


main(sys.argv[1:])
