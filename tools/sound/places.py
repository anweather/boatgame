# The numbers of the places heard by ear (-ears): each rendered walk (soundrender places) cut into its stretches (docs/design/studies/places-by-ear/stretches.json), and for each way of hearing it the loudness, how much of it is high (over 2 kHz), how much lies in the left ear over the right, how unlike the two ears are, and the largest step in loudness from one 50 ms to the next; a table, and the same as JSON.
import json
import os
import sys

import numpy as np
import soundfile


def db(v):
    return 20 * np.log10(max(float(v), 1e-7))


def high(x, rate, over=2000.0):
    n = 4096
    if len(x) < n:
        return 0.0
    p = (np.abs(np.fft.rfft(x[: len(x) // n * n].reshape(-1, n) * np.hanning(n))) ** 2).mean(0)
    f = np.fft.rfftfreq(n, 1 / rate)
    return 100 * p[f >= over].sum() / max(p[f >= 40].sum(), 1e-20)


def middle(x, rate):
    n = 4096
    p = (np.abs(np.fft.rfft(x[: len(x) // n * n].reshape(-1, n) * np.hanning(n))) ** 2).mean(0)
    f = np.fft.rfftfreq(n, 1 / rate)
    return float((p * f).sum() / max(p.sum(), 1e-20))


def step(x, rate):
    n = rate // 20
    e = np.sqrt((x[: len(x) // n * n].reshape(-1, n) ** 2).mean(1)) + 1e-6
    d = np.abs(np.diff(20 * np.log10(e)))
    return float(np.percentile(d, 99))


def stretch(x, rate):
    left, right = x[:, 0], x[:, 1]
    alike = np.mean(left * right) / (np.sqrt(np.mean(left ** 2) * np.mean(right ** 2)) + 1e-12)
    both = x.mean(1)
    return {'db': round(db(np.sqrt(np.mean(x ** 2))), 1), 'high_pct': round(high(both, rate), 1), 'middle_hz': round(middle(both, rate)),
            'left_over_right_db': round(db(np.sqrt(np.mean(left ** 2))) - db(np.sqrt(np.mean(right ** 2))), 1), 'alike': round(float(alike), 2), 'step_db': round(step(both, rate), 1)}


def main(argv):
    spec, folder = json.load(open(argv[0], encoding='utf-8')), argv[1]
    out = {}
    for name, cuts in spec.items():
        if len(argv) > 3 and name not in argv[3:]:
            continue
        out[name] = {}
        print(name)
        for way in ('now', 'before', 'new') + (('new-speakers',) if os.path.exists('%s/%s-new-speakers.wav' % (folder, name)) else ()):
            x, rate = soundfile.read('%s/%s-%s.wav' % (folder, name, way), always_2d=True)
            out[name][way] = {what: stretch(x[int(a * rate):int(b * rate)], rate) for what, (a, b) in cuts.items()}
        for what in cuts:
            print('  %-24s' % what + ' | '.join('%s %6.1f dB %5.1f%% high %5.0f Hz L-R %5.1f alike %5.2f step %4.1f' % (way, *out[name][way][what].values()) for way in out[name]))
    if len(argv) > 2:
        json.dump(out, open(argv[2], 'w', encoding='utf-8'), indent=1)
    return 0


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))
