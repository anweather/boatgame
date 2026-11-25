"""A picture's strongest repeat (F33): the sea's pattern seen from high up, as the strongest peak of the power spectrum of a crop of its lower middle, its broad light and shade taken off (less a copy blurred over 16 pixels), among periods of 4 to 40 pixels, against the spectrum's mean there; and its period in pixels. python tools/views/far/repeat.py <picture> [...]"""
import sys
import numpy as np
from PIL import Image, ImageFilter


def strongest(path, top=0.55, shortest=4, longest=40):
    im = Image.open(path).convert('L')
    a = np.asarray(im, dtype=np.float64) - np.asarray(im.filter(ImageFilter.GaussianBlur(16)), dtype=np.float64)
    h, w = a.shape
    size = min(int(h * (1 - top)) // 2 * 2, w // 2 * 2, 320)
    y0, x0 = h - size, (w - size) // 2
    crop = a[y0:y0 + size, x0:x0 + size]
    crop = crop - crop.mean()
    win = np.outer(np.hanning(size), np.hanning(size))
    power = np.abs(np.fft.fftshift(np.fft.fft2(crop * win))) ** 2
    c = size // 2
    yy, xx = np.mgrid[0:size, 0:size]
    r = np.hypot(yy - c, xx - c)
    keep = (r >= size / longest) & (r <= size / shortest)
    k = np.argmax(np.where(keep, power, 0))
    py, px = divmod(k, size)
    period = size / max(r[py, px], 1e-6)
    return power[py, px] / power[keep].mean(), period


if __name__ == '__main__':
    for p in sys.argv[1:]:
        s, period = strongest(p)
        print(f'{p}: strongest repeat {s:.1f} times the mean, every {period:.1f} px')
