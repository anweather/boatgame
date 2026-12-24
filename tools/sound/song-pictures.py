# The old song's score on one page and the great storm's 22 minutes as one picture (#1628), from the files core/SoundRender writes (song.json, storm-whole.tsv): score.png has the staff, the words, the notes' names, the oars' strokes and the one note heard once; storm-whole.png the loudness every ten seconds on the beach and in the hut, with each layer's own on the beach and the storm's parts named. Usage: python3 tools/sound/song-pictures.py <folder>.
import csv
import json
import os
import sys

import matplotlib

matplotlib.use('Agg')
import matplotlib.pyplot as plt
from matplotlib import font_manager
from matplotlib.patches import Ellipse

STAFF = {0: -2, 2: -1, 4: 0, 7: 2, 9: 3, 11: 4, 12: 5}
NAMES = {0: 'do', 2: 're', 4: 'mi', 7: 'so', 9: 'la', 11: 'ti', 12: "do'"}
INK, SEA, WARM = '#1d1d1b', '#2b6c8f', '#b4532a'


def score(folder):
    song = json.load(open(os.path.join(folder, 'song.json')))
    clef = next((f.fname for f in font_manager.fontManager.ttflist if os.path.basename(f.fname) == 'FreeSerif.ttf'), None)
    fig, axes = plt.subplots(4, 1, figsize=(11, 13.4), dpi=150)
    fig.subplots_adjust(left=0.05, right=0.97, top=0.89, bottom=0.115, hspace=0.42)
    fig.text(0.05, 0.955, 'The old song', fontsize=30, family='serif', color=INK)
    fig.text(0.05, 0.922, 'Slow and even, a stroke of the oars or two steps to the bar. Written with home on C; sing it wherever it sits.', fontsize=12, color=INK)
    fig.text(0.05, 0.9, 'Six notes, one octave. The low home note is sung on one word only, the last.', fontsize=12, color=INK)
    for l, (ax, phrase) in enumerate(zip(axes, song['phrases'])):
        ax.set_xlim(-2.9, 16.6)
        ax.set_ylim(-9.2, 14)
        ax.axis('off')
        for line in range(5):
            ax.plot([-2.8, 16.12], [2 * line] * 2, color=INK, lw=0.8)
        if clef:
            ax.text(-2.7, 0.05, '\U0001d11e', fontproperties=font_manager.FontProperties(fname=clef, size=54), color=INK, va='baseline')
        if l == 0:
            for y in (4, 0):
                ax.text(-1.25, y - 0.1, '2' if y == 4 else '4', fontsize=21, family='serif', weight='bold', va='bottom', ha='center', color=INK)
        at = -1 if phrase['notes'][0]['eighths'] == 1 else 0
        begins = at
        sung = [n for n in phrase['notes'] if not n['rest']]
        left = {id(n) for n in sung}
        slurred = []
        for n in phrase['notes']:
            x = at + 0.62 - (0.0 if at >= 0 else 0.05)
            if n['rest']:
                ax.text(x, 3.1, '\U0001d13e', fontproperties=font_manager.FontProperties(fname=clef, size=30) if clef else None, color=INK, ha='center', va='center')
                ax.annotate('a breath', (x, 6), (x - 1.2, 10.6), fontsize=9.5, ha='center', color=SEA, arrowprops=dict(arrowstyle='-', color=SEA, lw=0.8))
                at += n['eighths']
                continue
            y, e = STAFF[n['pitch']], n['eighths']
            color = WARM if n['pitch'] in (11, 0) else INK
            ax.add_patch(Ellipse((x, y), 0.4, 1.8, angle=-6, facecolor=color if e < 4 else 'white', edgecolor=color, lw=1.7))
            if y <= -2:
                ax.plot([x - 0.38, x + 0.38], [-2, -2], color=INK, lw=0.9)
            up = y < 4
            sx, top = (x + 0.19, y + 6.6) if up else (x - 0.19, y - 6.6)
            ax.plot([sx, sx], [y, top], color=color, lw=1.2)
            if e == 1:
                d = -1 if up else 1
                ax.plot([sx, sx + 0.27, sx + 0.24], [top, top + 1.7 * d, top + 3.0 * d], color=color, lw=1.8)
            if e == 3:
                ax.plot([x + 0.42], [y + (1 if y % 2 == 0 else 0)], 'o', ms=3.2, color=color)
            word = n['word']
            if word == '-':
                slurred.append((x, y))
            else:
                slurred = [(x, y)]
                ax.text(x, -6.3, word, fontsize=12.5, family='serif', ha='center', color=color, weight='bold' if color == WARM else 'normal')
            if len(slurred) == 3:
                ax.annotate('', (slurred[2][0], -2.6), (slurred[0][0], -2.6), arrowprops=dict(arrowstyle='-', connectionstyle='arc3,rad=0.25', color=INK, lw=1))
            ax.text(x, -8.2, NAMES[n['pitch']], fontsize=9.5, ha='center', color=color if color == WARM else '#777')
            if n['pitch'] == 11:
                ax.annotate('the turn: this note is heard here and nowhere else', (x, 6.4), (x - 0.3, 11.6), fontsize=10, ha='left', color=WARM, arrowprops=dict(arrowstyle='-', color=WARM, lw=0.8))
            if n['pitch'] == 0:
                ax.annotate('home, for the first time', (x + 0.05, 5), (x + 0.4, 10.6), fontsize=10, ha='center', color=WARM, arrowprops=dict(arrowstyle='-', color=WARM, lw=0.8))
            if n['pitch'] == 12:
                ax.annotate('the door: home, an octave up', (x, 8.6), (x, 12.2), fontsize=10, ha='center', color=WARM, arrowprops=dict(arrowstyle='-', color=WARM, lw=0.8))
            at += e
        for bar in range(0, 17, 4):
            if bar and bar <= at + 0.01 or bar == 16:
                ax.plot([bar + 0.12] * 2, [0, 8], color=INK, lw=0.9 if bar < 16 or l < 3 else 3)
            if bar < 16:
                ax.plot([bar + 0.62], [-10.0], marker='v', ms=6, color=SEA, clip_on=False)
        if begins < 0:
            ax.plot([0.12] * 2, [0, 8], color=INK, lw=0.9)
    fig.text(0.05, 0.075, '\u25bc a pull of the oars, or the left foot', fontsize=10.5, color=SEA)
    fig.text(0.05, 0.05, 'Why it goes so: the first three lines rest on re, mi and the high do, never on home, so the ear waits. "Up" stops and leaves a short', fontsize=10.5, color=INK)
    fig.text(0.05, 0.03, 'silence; "inside" then steps to the one strange note, ti, which wants to rise and falls instead. "High" answers it, "home" ends it.', fontsize=10.5, color=INK)
    fig.savefig(os.path.join(folder, 'score.png'))
    plt.close(fig)


def storm(folder):
    rows = list(csv.reader(open(os.path.join(folder, 'storm-whole.tsv')), delimiter='\t'))
    head, data = rows[0], [[float(v) for v in r] for r in rows[1:]]
    column = lambda name: [r[head.index(name)] for r in data]
    at = column('minute')
    fig, (a, b) = plt.subplots(2, 1, figsize=(13, 8.6), dpi=130, sharex=True, gridspec_kw=dict(height_ratios=[1, 1.15]))
    a.plot(at, column('beach dB'), color=SEA, lw=2.2, label='on the open beach')
    a.plot(at, column('hut dB'), color=WARM, lw=2.2, label='inside the hut')
    a.plot(at, column('beach peak dB'), color=SEA, lw=0.8, ls=':', label='the beach, its highest peak')
    a.axhline(0, color='#999', lw=0.8)
    a.text(at[-1], -1, 'clipped above here', fontsize=8.5, ha='right', va='top', color='#777')
    a.set_ylabel('loudness, dB under the loudest a file holds')
    a.set_ylim(-55, 14)
    a.legend(loc='lower right', fontsize=9, frameon=False, ncol=3)
    a.set_title('The great storm as it is heard, ten seconds at a time', loc='left', fontsize=14)
    for x, word, up in ((-0.9, 'one low\nnote', 3), (0, 'the wall', 3), (3.35, 'push 1', 3), (5.05, 'push 2:\nthe thatch goes', 3), (6.7, 'push 3', 3), (7.9, 'the door\nshuts', 3), (9.4, 'the eye', 3), (10.7, 'the hill\nroars', 3), (11.9, 'push 4', 3), (14.3, 'the last push', 3), (18, 'the wind dies first', 3), (21.6, 'drips and surf', 3)):
        a.text(x, up, word, fontsize=9, ha='center', va='bottom')
    for name, word, color in (('low', 'the low note', '#5b3b8c'), ('roar', 'the roar', '#b4532a'), ('hill', 'the hill', '#d19a2a'), ('wind', 'wind', '#2b6c8f'), ('shriek', 'its shriek', '#6fb1c9'), ('rain', 'rain', '#3f8f5a'), ('surf', 'surf', '#8a8a8a'), ('eye', 'drips and the voice', '#c2418a')):
        b.plot(at, [v if v > -75 else float('nan') for v in column('beach ' + name)], color=color, lw=1.6, label=word)
    b.set_ylim(-72, -10)
    b.set_ylabel('each layer alone on the beach, dB')
    b.set_xlabel('minutes since the wall struck')
    b.set_xticks(range(-1, 25))
    b.legend(loc='upper right', fontsize=9, frameon=False, ncol=2)
    for ax in (a, b):
        ax.set_xlim(-1.5, 24)
        ax.axvspan(8, 11, color='#f2e9d0', zorder=0)
        ax.spines[['top', 'right']].set_visible(False)
    fig.tight_layout()
    fig.savefig(os.path.join(folder, 'storm-whole.png'))


if __name__ == '__main__':
    score(sys.argv[1])
    storm(sys.argv[1])
    print('score.png and storm-whole.png in ' + sys.argv[1])
