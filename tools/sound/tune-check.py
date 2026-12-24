# Is the old song's tune like one that exists (#1628)? Its notes (docs/research/sound/song-and-storm/song.json) slid along every tune of the music21 corpus (about 13,000: German, Chinese, Irish, Scottish, American and English folk tunes, in ABC), in any key and at any speed, each phrase and the whole: the distance is the mean semitones between the two lines, sampled at every eighth of the song, after the best shift. The nearest are printed beside how near ordinary tunes of the corpus come to a stranger. Usage: python3 tools/sound/tune-check.py [song.json] (needs music21 installed for its corpus only).
import glob
import importlib.util
import json
import os
import re
import sys
from fractions import Fraction
from multiprocessing import Pool

import numpy as np

STEPS = {'C': 0, 'D': 2, 'E': 4, 'F': 5, 'G': 7, 'A': 9, 'B': 11}
SHARPS = 'FCGDAEB'
MODES = {'': 0, 'maj': 0, 'ion': 0, 'm': -3, 'min': -3, 'aeo': -3, 'mix': -1, 'dor': -2, 'phr': -4, 'lyd': 1, 'loc': -5}
FIFTHS = {'C': 0, 'G': 1, 'D': 2, 'A': 3, 'E': 4, 'B': 5, 'F': -1}
TOKEN = re.compile(r'"[^"]*"|![^!]*!|\{[^}]*\}|\[[A-Za-z]:[^\]]*\]|(\^\^|\^|__|_|=)?([A-Ga-gzx])([,\']*)(\d*)(/*)(\d*)|(\|)|([<>])')


def signature(key):
    m = re.match(r'\s*([A-G])([#b]?)\s*([A-Za-z]*)', key)
    if not m:
        return {}
    n = FIFTHS[m[1]] + {'#': 7, 'b': -7, '': 0}[m[2]] + MODES.get(m[3].lower()[:3] if m[3].lower() != 'm' else 'm', 0)
    n = max(-7, min(7, n))
    return {s: 1 for s in SHARPS[:n]} if n > 0 else {s: -1 for s in SHARPS[::-1][:-n]} if n < 0 else {}


def tunes(path):
    title, sig, notes, unit, held = '', {}, [], Fraction(1, 8), {}
    for line in open(path, encoding='utf-8', errors='replace').read().split('\n') + ['X:0']:
        head = re.match(r'([A-Za-z]):(.*)', line)
        if head:
            if head[1] == 'X':
                if len(notes) > 8:
                    yield title, notes
                title, sig, notes, unit, held = '', {}, [], Fraction(1, 8), {}
            elif head[1] == 'T' and not title:
                title = head[2].strip()
            elif head[1] == 'L':
                m = re.match(r'\s*(\d+)/(\d+)', head[2])
                unit = Fraction(int(m[1]), int(m[2])) if m else unit
            elif head[1] == 'K':
                sig = signature(head[2])
            continue
        for m in TOKEN.finditer(line.split('%')[0]):
            if m[7]:
                held = {}
            if not m[2]:
                continue
            long = Fraction(int(m[4] or 1), 1) / (int(m[6]) if m[6] else 2 ** len(m[5]))
            if m[2] in 'zx':
                if notes:
                    notes[-1][1] += float(long * unit)
                continue
            letter = m[2].upper()
            octave = (12 if m[2].islower() else 0) + 12 * (m[3].count("'") - m[3].count(','))
            if m[1]:
                held[letter] = {'^^': 2, '^': 1, '=': 0, '_': -1, '__': -2}[m[1]]
            notes.append([60 + STEPS[letter] + held.get(letter, sig.get(letter, 0)) + octave, float(long * unit)])


def line_of(notes, step):
    ends = np.cumsum([n[1] for n in notes])
    at = np.arange(step / 2, ends[-1], step)
    return np.array([n[0] for n in notes], float)[np.searchsorted(ends, at).clip(0, len(notes) - 1)]


def nearest(asked, line):
    n = len(asked)
    if len(line) < n:
        return 99.0
    w = np.lib.stride_tricks.sliding_window_view(line, n)[:: 2 if n > 16 else 1] - asked
    return float(np.abs(w - w.mean(axis=1)[:, None]).mean(axis=1).min())


def look(job):
    path, asked = job
    out = []
    for title, notes in tunes(path):
        lines = [line_of(notes, step) for step in (1 / 16, 1 / 8, 1 / 4)]
        out.append((title, os.path.basename(path), [min(nearest(a, line) for line in lines) for a in asked]))
    return out


def main():
    song = json.load(open(sys.argv[1] if len(sys.argv) > 1 else 'docs/research/sound/song-and-storm/song.json'))
    phrases = [[[n['pitch'], n['eighths']] for n in p['notes']] for p in song['phrases']]
    asked = [line_of(p, 1) for p in phrases]
    whole = np.concatenate(asked)
    halves = [np.concatenate(asked[:2]), np.concatenate(asked[2:])]
    corpus = os.path.join(os.path.dirname(importlib.util.find_spec('music21').origin), 'corpus')
    files = sorted(glob.glob(corpus + '/**/*.abc', recursive=True))
    strangers = []
    for f in files[:: max(1, len(files) // 12)]:
        for title, notes in list(tunes(f))[:1]:
            line = line_of(notes, 1 / 8)
            if len(line) >= 64:
                strangers.append((title, line[:64]))
    asks = asked + halves + [whole] + [s[1] for s in strangers] + [s[1][:16] for s in strangers]
    with Pool() as pool:
        found = [r for part in pool.imap_unordered(look, [(f, asks) for f in files], 8) for r in part]
    print(f'{len(found)} tunes looked at; the distance in mean semitones, 0 is the same line')
    names = ['phrase 1', 'phrase 2', 'phrase 3', 'phrase 4', 'phrases 1 and 2', 'phrases 3 and 4', 'the whole']
    for i, name in enumerate(names):
        best = sorted(found, key=lambda r: r[2][i])[:3]
        print(f'{name}: ' + '; '.join(f'{r[2][i]:.2f} {r[0]} ({r[1]})' for r in best))
    for base, label in ((7, 'the whole'), (7 + len(strangers), 'a phrase')):
        near = []
        for k, (title, _) in enumerate(strangers):
            near.append(min(r[2][base + k] for r in found if r[0] != title and r[2][base + k] > 0.0))
        near = np.array(near)
        print(f'for {len(near)} tunes of the corpus, the nearest other tune to {label}: median {np.median(near):.2f}, a tenth under {np.quantile(near, 0.1):.2f}')


if __name__ == '__main__':
    main()
