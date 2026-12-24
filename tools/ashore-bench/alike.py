# How alike an island is near and far from the same eye (#1709): of three pictures of bench.mjs, <eye>~near, <eye>~far and <eye>~none (what is sea and sky), the mean colour of each, how far apart they are place by place, how much of the hill is leaf, how rough its outline is against the sky and how far the two outlines lie apart, how grainy it is; and one number off, the sum by the weights below. python3 tools/ashore-bench/alike.py <folder>/<name> <eye> ...
import sys
import numpy as np
from PIL import Image, ImageFilter

ACROSS, DOWN, SEEN, LEAF = 24, 8, 4, -8.0


def lab(rgb):
    c = rgb.astype(np.float64) / 255
    c = np.where(c > 0.04045, ((c + 0.055) / 1.055) ** 2.4, c / 12.92)
    x = c @ np.array([[0.4124, 0.2126, 0.0193], [0.3576, 0.7152, 0.1192], [0.1805, 0.0722, 0.9505]]) / np.array([0.9505, 1.0, 1.089])
    f = np.where(x > 0.008856, np.cbrt(x), 7.787 * x + 16 / 116)
    return np.stack([116 * f[..., 1] - 16, 500 * (f[..., 0] - f[..., 1]), 200 * (f[..., 1] - f[..., 2])], -1)


def pixels(name):
    return np.asarray(Image.open(name).convert('RGB'))


def smoothed(line, wide=15):
    return np.convolve(np.pad(line, wide // 2, 'edge'), np.ones(wide) / wide, 'valid')


def look(picture, empty):
    mask = np.abs(picture.astype(int) - empty.astype(int)).max(-1) > SEEN
    mask[mask.shape[0] // 2 + mask.shape[0] // 6:] = False
    colour = lab(picture)
    light = colour[..., 0]
    soft = np.asarray(Image.fromarray(np.clip(light * 2.55, 0, 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(3))) / 2.55
    columns = np.where(mask.any(0))[0]
    tops = np.full(mask.shape[1], np.nan)
    tops[columns] = mask.argmax(0)[columns]
    return mask, colour, np.abs(light - soft)[mask].mean(), tops, columns


def alike(near, far, none):
    empty = pixels(none)
    (m1, c1, g1, t1, k1), (m2, c2, g2, t2, k2) = look(pixels(near), empty), look(pixels(far), empty)
    both = np.intersect1d(k1, k2)
    rough = [np.abs(t[both] - smoothed(t[both])).mean() for t in (t1, t2)]
    outline = np.abs(t1[both] - t2[both]).mean()
    mean = [c[m].mean(0) for c, m in ((c1, m1), (c2, m2))]
    leaf = [(c[m][:, 1] < LEAF).mean() for c, m in ((c1, m1), (c2, m2))]
    ys, xs = np.where(m1 | m2)
    apart = []
    for j in range(DOWN):
        for i in range(ACROSS):
            box = np.s_[ys.min() + (ys.max() + 1 - ys.min()) * j // DOWN:ys.min() + (ys.max() + 1 - ys.min()) * (j + 1) // DOWN, xs.min() + (xs.max() + 1 - xs.min()) * i // ACROSS:xs.min() + (xs.max() + 1 - xs.min()) * (i + 1) // ACROSS]
            a, b = m1[box], m2[box]
            if a.size and a.mean() > 0.5 and b.mean() > 0.5:
                apart.append(np.linalg.norm(c1[box][a].mean(0) - c2[box][b].mean(0)))
    whole = np.linalg.norm(mean[0] - mean[1])
    off = whole + np.mean(apart) + 20 * abs(leaf[0] - leaf[1]) + 2 * outline + 5 * abs(rough[0] - rough[1]) + 2 * abs(g1 - g2)
    return dict(near=mean[0], far=mean[1], whole=whole, apart=np.mean(apart), worst=np.percentile(apart, 95), leaf=leaf, rough=rough, outline=outline, grain=(g1, g2), off=off)


if __name__ == '__main__':
    base = sys.argv[1]
    print('eye            near L a b       far L a b      colour  by place (worst)  leaf near/far  rough near/far  outline px  grain near/far   OFF')
    for eye in sys.argv[2:]:
        r = alike(*(f'{base}-{eye}_{end}.png' for end in ('near', 'far', 'none')))
        said = lambda v: ' '.join(f'{x:5.1f}' for x in v)
        print(f"{eye:12} {said(r['near'])}  {said(r['far'])}   {r['whole']:5.1f}   {r['apart']:5.1f} ({r['worst']:4.1f})     {r['leaf'][0]:.2f} / {r['leaf'][1]:.2f}    {r['rough'][0]:.2f} / {r['rough'][1]:.2f}     {r['outline']:5.2f}      {r['grain'][0]:.2f} / {r['grain'][1]:.2f}   {r['off']:6.1f}")
