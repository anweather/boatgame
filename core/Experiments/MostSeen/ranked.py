# The list (part 3 of brief 145): the things most-seen counts gathered into pieces of work a builder could take, each with how far it stands today from the best things in this game (0 the best there is, 1 nothing there: a judgement from the pictures named in docs/research/what-a-crew-looks-at/README.md, not a measure), and minutes times that distance by the three guesses of where eyes rest; prints the ranks side by side and how they move when every judgement is a step out. `python3 ranked.py <folder>`.
import random
import sys

import count

LAND = ('Grass', 'Field', 'Path', 'Tree', 'Bush', 'Palm', 'Rock', 'BeachPlant', 'Stream')
WORK = {
    'far islands: ground and plants': (0.8, lambda t, k: t in LAND and k in ('peopled', 'empty', 'city')),
    'far islands: homes and people': (1.0, lambda t, k: t in ('CountryHome', 'CountryPeople')),
    'the ship from on board': (0.5, lambda t, k: t in ('ShipDeck', 'ShipSails')),
    'the raft from on board': (0.4, lambda t, k: t in ('RaftDeck', 'RaftSail', 'RaftOar')),
    'the open sea': (0.4, lambda t, k: t == 'Sea'),
    'the shallows': (0.4, lambda t, k: t in ('Shallows', 'Reef')),
    'the night sky': (0.5, lambda t, k: t == 'NightSky'),
    'the day sky': (0.4, lambda t, k: t in ('FairSky', 'GreySky', 'LowSunSky')),
    'fog': (0.7, lambda t, k: t == 'Fog'),
    'bare sand': (0.5, lambda t, k: t == 'Sand'),
    'towns: streets and houses': (0.7, lambda t, k: t in ('TownStreet', 'TownHouse')),
    'people of the towns': (0.6, lambda t, k: t == 'TownPeople'),
    'people of the home village': (1.0, lambda t, k: t == 'Villager'),
    'your friends': (0.7, lambda t, k: t == 'Friend'),
    'the home village': (0.4, lambda t, k: t in ('HomeHut', 'HomeThing', 'HomeFire')),
    'home, wreck cay and forest island: plants': (0.2, lambda t, k: t in LAND and k in ('home', 'wreck', 'forest')),
    'the chart and what a hand holds': (0.3, lambda t, k: t in ('Chart', 'Held')),
    'islands on the horizon': (0.6, lambda t, k: t == 'FarIsland'),
    'your boat from the shore': (0.4, lambda t, k: t == 'OwnBoat'),
}


def minutes(rows):
    plays = len({(r['seed'], r['crew']) for r in rows})
    out = {w: [0.0, 0.0, 0.0] for w in WORK}
    for g in range(3):
        for (t, k), v in count.total(rows, lambda r, s: (s[0], r['kind'].split(' ')[0]), g).items():
            for w, (_, takes) in WORK.items():
                if takes(t, k):
                    out[w][g] += v / plays
                    break
    return out


def order(m, g, far=None):
    far = far or {w: WORK[w][0] for w in WORK}
    return sorted(WORK, key=lambda w: -m[w][g] * far[w])


def main():
    rows = count.load(sys.argv[1])
    m = minutes(rows)
    ranks = [order(m, g) for g in range(3)]
    for w in ranks[0]:
        print(f"{w:44} far {WORK[w][0]:.1f} | minutes {[round(x, 1) for x in m[w]]} | worth {[round(x * WORK[w][0], 1) for x in m[w]]} | places {[r.index(w) + 1 for r in ranks]}")
    tens = [set(r[:10]) for r in ranks]
    print('of the first ten, kept by guess 2 and 3:', len(tens[0] & tens[1]), len(tens[0] & tens[2]), '| new:', tens[1] - tens[0], tens[2] - tens[0], '| in all three:', sorted(tens[0] & tens[1] & tens[2]))
    dice = random.Random(145)
    kept, first = {w: 0 for w in WORK}, {}
    for _ in range(2000):
        far = {w: min(1.0, max(0.05, WORK[w][0] + dice.uniform(-0.2, 0.2))) for w in WORK}
        o = order(m, 0, far)
        for w in o[:10]:
            kept[w] += 1
        first[o[0]] = first.get(o[0], 0) + 1
    print('in the first ten when every judgement is up to 0.2 out:', {w: round(k / 2000, 2) for w, k in sorted(kept.items(), key=lambda x: -x[1])}, '| first:', first)
    by_seed = [order(minutes([r for r in rows if r['seed'] == s]), 0)[:10] for s in sorted({r['seed'] for r in rows})]
    print('first three by world:', [o[:3] for o in by_seed])


if __name__ == '__main__':
    main()
