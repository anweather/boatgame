# The two sheets of brief 145. `python3 sheet.py strips <folder of .tsv> <out.html>` draws the page a person reads in a minute: a strip for each of the five crews on world 1, ten hours long, stacked by what is before their eyes (the first guess), the dull stretches of 45 minutes and more ruled under it, and beside them the ten; a browser takes its picture. `python3 sheet.py state <pictures folder> <out.jpg>` sets each thing's newest picture beside the better one waiting, from the pictures named in STATE.
import collections
import html
import os
import sys

import count
import ranked

GROUPS = [
    ('the sea and the shallows', '#257de0', ('Sea', 'Shallows', 'Reef', 'FarIsland')),
    ('your boat, what you hold', '#f47230', ('RaftDeck', 'RaftSail', 'RaftOar', 'ShipDeck', 'ShipSails', 'OwnBoat', 'Held', 'Chart', 'Wreckage')),
    ('sand, ground and plants', '#00b894', ('Sand',) + ranked.LAND),
    ('homes, streets and works', '#f2a600', ('HomeHut', 'HomeThing', 'HomeFire', 'CountryHome', 'TownHouse', 'TownStreet')),
    ('people', '#ee7fac', ('Friend', 'Villager', 'CountryPeople', 'TownPeople')),
    ('the night sky', '#6a4ce2', ('NightSky',)),
    ('day sky and fog', '#c8c8c8', ('FairSky', 'GreySky', 'LowSunSky', 'Fog')),
]
TEN = [
    ('far islands: ground and plants', 'The far islands’ ground and plants', 'painted ground, palms from home; no woods, grass or paths of their own', '35 h with Unity'),
    ('the ship from on board', 'The ship, seen from on board', 'plain planks and wheel; a far better one waits, never compiled', '10 h with Unity'),
    ('the open sea', 'The open sea', 'grey-green with flat white patches; a blue sea waits behind a switch', '5 h with Unity'),
    ('fog', 'Fog', 'one blank grey for 73 minutes; drifts wait behind a switch', '3 h without, 3 h with'),
    ('the night sky', 'The night sky', 'near black; moonlit clouds wait behind the same switch', '5 h with Unity'),
    ('the shallows', 'The shallows', 'good over coral, dull elsewhere; nothing waits', '8 h without, 4 h with'),
    ('bare sand', 'Bare sand', 'one smooth yellow; nothing waits', '8 h without, 4 h with'),
    ('the day sky', 'The day sky', 'streaked, with ragged heaps; new skies wait behind the same switch', '4 h with Unity'),
    ('towns: streets and houses', 'The towns’ streets and houses', 'the old kits; nine towns made again wait on a branch', '25 h with Unity'),
    ('the raft from on board', 'The raft, seen from on board', 'good logs and sail; a home on the water waits, seen in play', '5 h with Unity'),
]


def strips(folder, out):
    rows = count.load(folder)
    m = ranked.minutes(rows)
    assert [t[0] for t in TEN] == ranked.order(m, 0)[:10], ranked.order(m, 0)[:10]
    of = {t: k for k, (_, _, things) in enumerate(GROUPS) for t in things}
    runs = [r for r in count.dull(rows) if r[1] == 1 and r[0] >= 45]
    W, H, STEP = 960, 104, 5
    parts = []
    for crew in count.CREWS:
        ms = [r for r in rows if r['crew'] == crew and r['seed'] == 1]
        svg = []
        for c in range(600 // STEP):
            shares = collections.Counter()
            for r in ms[c * STEP:(c + 1) * STEP]:
                for s in r['seen']:
                    shares[of.get(s[0], 6)] += s[2]
            total, y = sum(shares.values()), 0.0
            for k in range(len(GROUPS)):
                h = shares[k] / total * H
                if h > 0.4:
                    svg.append(f'<rect x="{c * W / (600 / STEP):.1f}" y="{y:.1f}" width="{W / (600 / STEP) - 1:.1f}" height="{h:.1f}" fill="{GROUPS[k][1]}"/>')
                y += h
        for n, _, who, b, e in runs:
            if who == crew:
                svg.append(f'<rect x="{b / 600 * W:.1f}" y="{H + 5}" width="{(e - b) / 600 * W - 2:.1f}" height="3" fill="#191919"/>')
        city = next((r['minute'] for r in ms if r['kind'].startswith('city')), None)
        ship = next((r['minute'] for r in ms if any(s[0] == 'ShipDeck' for s in r['seen'])), None)
        marks = [(ship, 'the ship', 'start')] if ship else []
        marks += [(city, 'first town', 'end')] if city else []
        for at, words, anchor in marks:
            x = at / 600 * W
            svg.append(f'<path d="M{x:.1f} -4V{H}" stroke="#191919" stroke-width="1.5"/><text x="{x + (4 if anchor == "start" else -4):.1f}" y="-5" text-anchor="{anchor}">{words}</text>')
        parts.append(f'<h3>{crew}</h3><svg width="{W}" height="{H + 28}" viewBox="0 -18 {W} {H + 28}">{"".join(svg)}</svg>')
    hours = ''.join(f'<span style="left:{h * W / 10}px">{h} h</span>' for h in range(10)) + f'<span style="left:{W}px;transform:translateX(-100%)">10 h</span>'
    legend = ''.join(f'<span><i style="background:{c}"></i>{html.escape(n)}</span> ' for n, c, _ in GROUPS) + '<span><i class="rule"></i>45 minutes or more with nothing new</span>'
    ten = ''.join(f'<li><b>{html.escape(name)}</b><em>{m[key][0]:.0f} min</em><p>{html.escape(state)}. <u>{html.escape(hours_)}</u></p></li>' for key, name, state, hours_ in TEN)
    page = f'''<!DOCTYPE html><meta charset="utf-8"><title>What a crew looks at</title><style>
body{{margin:0;width:1600px;background:#fff;color:#191919;font:15px Inter,sans-serif;padding:28px 32px;box-sizing:border-box}}
h1{{font-size:30px;margin:0 0 4px}}.sub{{color:#666;margin:0 0 12px;font-size:16px}}.two{{display:grid;grid-template-columns:960px 1fr;gap:44px}}
h3{{margin:0 0 -14px;font-size:16px}}svg{{display:block;margin-bottom:6px}}svg text{{font:12px Inter,sans-serif;fill:#191919}}
.hours{{position:relative;height:20px;color:#666;font-size:13px}}.hours span{{position:absolute;white-space:nowrap}}
.legend{{font-size:14px;margin:0 0 14px;line-height:24px}}.legend i{{display:inline-block;width:12px;height:12px;border-radius:3px;margin:0 6px -1px 0}}.legend span{{white-space:nowrap;margin-right:14px}}.legend .rule{{height:3px;border-radius:0;background:#191919;margin-bottom:4px;width:22px}}
h2{{font-size:20px;margin:0 0 2px}}ol{{margin:8px 0 0;padding-left:28px}}li{{margin-bottom:9px;font-size:16px}}li::marker{{font-weight:700}}li em{{float:right;font-style:normal;font-weight:600}}li p{{margin:1px 0 0;color:#666;font-size:14px;line-height:19px}}u{{text-decoration:none;color:#191919;white-space:nowrap}}</style>
<h1>What a crew looks at in its first ten hours</h1><p class="sub">Five crews played by the program on world 1. Height is the share of each five minutes the eyes rest there, by the first of three guesses.</p>
<div class="two"><div><div class="legend">{legend}</div>{"".join(parts)}<div class="hours">{hours}</div></div>
<div><h2>The ten to work on, in order</h2><p class="sub" style="font-size:14px;margin:0">Minutes of 600 looked at (all five worlds), times how far it is from the best in this game. Hours are a builder’s, estimated.</p><ol>{ten}</ol></div></div>'''
    with open(out, 'w') as f:
        f.write(page)


STATE = [
    ('Far islands, from the sea (2026-11-24); on foot: no picture', 'i08.jpg', (640, 150, 1280, 300), 'Nothing waits but broken cliffs (a small tracer’s picture)', 'cliffs.jpg', None),
    ('The ship at the wheel (2026-11-23)', 'shipold.jpg', None, 'Waits: -ship-made, drawn by the kit bench', 'ship_wheel-noon.jpg', None),
    ('The open sea, a wind at noon', 'gold:whitecaps.jpg', None, 'Waits, switched off: -all-looks', 'looks:sea-and-sky.jpg', (640, 1530, 1280, 1890)),
    ('A moonlit night', 'looks:sea-and-sky.jpg', (0, 1152, 640, 1512), 'Waits, switched off: -all-looks', 'looks:sea-and-sky.jpg', (640, 1152, 1280, 1512)),
    ('The shallows and the friend beside you', 'gold:second-player.jpg', None, 'Nothing waits for the water; the friend: -people', 'mates.jpg', (900, 520, 1800, 1030)),
    ('Sand at home', 'gold:dock-noon.jpg', None, 'Nothing waits', None, None),
    ('Fair day', 'gold:horizon-noon.jpg', None, 'Waits, switched off: -all-looks', 'looks:sea-and-sky.jpg', (640, 1908, 1280, 2268)),
    ('Fog’s edge; within, one flat grey', 'gold:fog-bank.jpg', None, 'Waits, switched off: -fog-drifts, the right half', 'most:most-seen.jpg', (0, 1650, 1296, 2060)),
    ('A town’s street: the old kit', 'town.jpg', None, 'Waits: nine towns made again (the bone market)', 'bonenew.jpg', None),
    ('The raft from her helm', 'gold:raft-deck-sail.jpg', None, 'Waits: -raft-made, seen in play', 'raft-made_in-play_noon.jpg', None),
    ('Home from the sea', 'gold:village-from-sea.jpg', None, 'Waits: -home-village-made, seen in play', 'home-village-made_in-play_noon.jpg', None),
    ('Home’s people: none are drawn', 'looks:land-and-raft.jpg', (0, 18, 640, 378), 'Waits: 24 people, never compiled', 'sailhouse.jpg', None),
]


def state(pictures, out):
    from PIL import Image, ImageDraw, ImageFont, ImageOps
    root = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', '..', 'docs')
    where = {'gold': os.path.join(root, 'golden', 'mac'), 'looks': os.path.join(root, 'research', 'looks', 'all-looks', 'in-the-game'), 'most': os.path.join(root, 'research', 'looks', 'all-looks')}
    W, H, T = 480, 270, 26
    font = ImageFont.truetype('/usr/share/fonts/opentype/inter/Inter-Medium.otf', 14)
    im = Image.new('RGB', (4 * (W + 8) + 24, (len(STATE) + 1) // 2 * (H + T + 10)), 'white')
    draw = ImageDraw.Draw(im)
    for n, (today, a, acut, waits, b, bcut) in enumerate(STATE):
        for side, (words, name, cut) in enumerate(((today, a, acut), (waits, b, bcut))):
            x, y = (n % 2 * 2 + side) * (W + 8) + n % 2 * 24, n // 2 * (H + T + 10)
            draw.text((x + 2, y + 4), words, fill='#191919', font=font)
            if name is None:
                draw.rectangle((x, y + T, x + W, y + T + H), fill='#efefef')
                continue
            folder, _, leaf = name.rpartition(':')
            p = Image.open(os.path.join(where[folder] if folder else pictures, leaf)).convert('RGB')
            im.paste(ImageOps.pad(p.crop(cut) if cut else p, (W, H), color='#efefef'), (x, y + T))
    im.save(out, quality=84)


if __name__ == '__main__':
    {'strips': strips, 'state': state}[sys.argv[1]](sys.argv[2], sys.argv[3])
