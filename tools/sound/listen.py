# What a machine hears in a sound (brief 221): prove holds the listener itself to real recordings left out and to sounds known bad and writes down where it may be trusted (listener.json); listen tells of one clip what it is taken for, how near our own words and its real recordings, and what stands out second by second; critic lays a whole folder in one table, worst first. The ears are in ears.py, the measures of a waveform in fingerprint.py.
import json
import os
import sys

import numpy as np

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import critic
import ears
import fingerprint
import picture

PROOF = os.path.join(ears.ROOT, 'docs', 'research', 'sound', 'listener.json')
SPACES = ['clap', 'cnn', 'ast']
NATURE = ['lapping', 'surf', 'rain', 'roof-rain', 'stream', 'falls', 'wind', 'leaves', 'fire', 'night']
NEAREST = 3
TRUSTED = 0.8
WRONGED = 0.25
VERSIONS = ('now', 'second', 'recorded', 'ears')
PROBES = os.path.join(ears.MODELS, 'probes.npz')
PROVED_SECONDS = 20.0
BAD_EACH = 4


def heard(E, path):
    return E.hear(ears.samples(path, most=PROVED_SECONDS))


def bad_of(path, seed):
    x = fingerprint.clip(path)[: int(PROVED_SECONDS * fingerprint.RATE)]
    return {k: ears.turned(y.astype(np.float32), ears.GAME_RATE, ears.RATE) for k, y in fingerprint.made_bad(x, seed).items()}


def usable(s):
    import soundfile
    out = {}
    for n, v in s['sets'].items():
        out[n] = [c for c in v['clips'] if os.path.exists(ears.real(c, s)) and soundfile.info(ears.real(c, s)).duration >= s['least_seconds']]
    return out


def jobs(s, sets):
    for n, clips in sets.items():
        for i, c in enumerate(clips):
            yield 'real', n, c, i < BAD_EACH and n in NATURE


def warm(shard, of):
    s = ears.spec()
    E = ears.Ears()
    E.torch.set_num_threads(1)
    for i, (_, n, c, bad) in enumerate(jobs(s, usable(s))):
        if i % of != shard:
            continue
        heard(E, ears.real(c, s))
        if bad:
            for y in bad_of(ears.real(c, s), 221 + c).values():
                E.hear(y)


def nearness(v, members):
    return float(1.0 - np.mean(np.sort(members @ v)[::-1][:NEAREST]))


def auc(bad, good):
    return float(np.mean([[1.0 if b > g else 0.5 if b == g else 0.0 for g in good] for b in bad]))


def all_heard(E, s, sets):
    real, bad = {}, {}
    for _, n, c, made in jobs(s, sets):
        real[(n, c)] = heard(E, ears.real(c, s))
        if made:
            for kind, y in bad_of(ears.real(c, s), 221 + c).items():
                bad[(n, c, kind)] = E.hear(y)
    return real, bad


def places(real, space):
    return {k: ears.one(h[space]) for k, h in real.items()}


def distances(v, at, sets, space, without=None):
    return {n: nearness(v, np.stack([at[(n, c)] for c in clips if c != without])) for n, clips in sets.items()}


def features(h):
    return np.concatenate([ears.one(h[k]) for k in SPACES])


def learn(good, bad, pull=1.0):
    from scipy.optimize import minimize
    x = np.stack(good + bad)
    middle = x.mean(0)
    x = x - middle
    y = np.r_[np.ones(len(good)), -np.ones(len(bad))]
    weigh = np.where(y > 0, 0.5 / len(good), 0.5 / len(bad))
    gram = x @ x.T

    def loss(p):
        a, b = p[:-1], p[-1]
        f = gram @ a + b
        m = np.logaddexp(0, -y * f)
        g = -y * weigh / (1.0 + np.exp(np.clip(y * f, -50, 50)))
        lam = pull * 1e-3
        return float(weigh @ m + 0.5 * lam * a @ gram @ a), np.r_[gram @ g + lam * gram @ a, g.sum()]

    p = minimize(loss, np.zeros(len(y) + 1), jac=True, method='L-BFGS-B', options={'maxiter': 500}).x
    return {'middle': middle, 'weights': x.T @ p[:-1], 'lean': float(p[-1])}


def alive(probe, h):
    return float(1.0 / (1.0 + np.exp(-((features(h) - probe['middle']) @ probe['weights'] + probe['lean']))))


def probe_without(real, bad, left_out):
    return learn([features(h) for (n, _), h in real.items() if n in NATURE and n not in left_out], [features(h) for (n, _, _), h in bad.items() if n not in left_out])


def never_met(real, bad):
    out = {}
    for kind in ('twin', 'bubbled', 'looped'):
        probe = learn([features(h) for (n, _), h in real.items() if n in NATURE], [features(h) for (_, _, k), h in bad.items() if k != kind])
        out[kind] = round(1 - auc([alive(probe, h) for (_, _, k), h in bad.items() if k == kind], [alive(probe, h) for (n, _), h in real.items() if n in NATURE]), 2)
    return out


def probes():
    kept = dict(np.load(PROBES))
    return {n: {k.split('/')[1]: v for k, v in kept.items() if k.startswith(n + '/')} for n in {k.split('/')[0] for k in kept}}


def reach(h, at, sets, proof):
    far = []
    for space in SPACES:
        d = distances(ears.one(h[space]), at[space], sets, space)
        far.append({n: d[n] / proof['spaces'][space]['radius'][n] for n in d})
    return {n: float(np.mean([f[n] for f in far])) for n in far[0]}


GENERATIONS = {'bubbly': 'E1335, which the user heard as wrong', 'gen-1': 'as the game plays today', 'gen-2': '-sound-2', 'gen-3': '-sound-3'}


def generations(E, s, proof):
    folder = os.path.join(ears.ROOT, 'unity', 'Builds', 'sound', 'ears')
    sets = usable(s)
    at = {space: {(n, c): ears.one(heard(E, ears.real(c, s))[space]) for n, clips in sets.items() for c in clips} for space in SPACES}
    known = probes()
    out = {}
    for name in fingerprint.RENDERED:
        names = set_of(name, s)
        row = {}
        for g in GENERATIONS:
            to = os.path.join(folder, g, name + '.wav')
            if not os.path.exists(to):
                continue
            h = heard(E, to)
            r = reach(h, at, sets, proof)
            row[g] = {'reach': round(min(r[n] for n in names), 2), 'nearest': min(r, key=r.get), 'alive': round(max(alive(known[n], h) for n in names), 2)}
        out[name] = row
    return out


def prove():
    s = ears.spec()
    E = ears.Ears()
    sets = usable(s)
    real, bad = all_heard(E, s, sets)
    classes = E.classes()
    out = {'sets': {n: len(c) for n, c in sets.items()}, 'spaces': {}, 'tags': {}, 'alive': {}}
    for space in SPACES:
        at = places(real, space)
        right, near, taken = 0, {n: [] for n in sets}, {}
        for (n, c), v in at.items():
            d = distances(v, at, sets, space, without=c)
            first = min(d, key=d.get)
            right += first == n
            near[n].append(d[n])
            if first != n:
                taken['%s %s' % (n, c)] = first
        kinds = {}
        for kind in ('twin', 'bubbled', 'looped'):
            kinds[kind] = round(float(np.mean([auc([distances(ears.one(h[space]), at, {n: sets[n]}, space, without=c)[n] for (m, c, k), h in bad.items() if m == n and k == kind], near[n]) for n in NATURE])), 2)
        out['spaces'][space] = {'nearest_own_set': '%d/%d' % (right, len(at)), 'share': round(right / len(at), 2), 'bad_apart': kinds,
                                'radius': {n: round(max(v), 3) for n, v in near.items()}, 'middle': {n: round(float(np.median(v)), 3) for n, v in near.items()}, 'taken_for': taken}
    for tagger in ('cnn_tags', 'ast_tags'):
        rows = {}
        for n in sets:
            wanted = {classes.index(t) for t in s['tags'][n] if t in classes}
            first = [bool(set(np.argsort(-real[(n, c)][tagger].mean(0))[:3]) & wanted) for c in sets[n]]
            rows[n] = round(float(np.mean(first)), 2)
        out['tags'][tagger] = {'right_in_first_three': rows, 'all': round(float(np.mean(list(rows.values()))), 2)}
    rows, every_good, every_bad, probes = {}, [], [], {}
    for n in NATURE:
        probe = probe_without(real, bad, [n])
        probes.update({'%s/%s' % (n, k): v for k, v in probe.items()})
        good = [alive(probe, real[(n, c)]) for c in sets[n]]
        kinds = {k: [alive(probe, h) for (m, _, kk), h in bad.items() if m == n and kk == k] for k in ('twin', 'bubbled', 'looped')}
        rows[n] = {'real': round(float(np.median(good)), 2), 'least_real': round(min(good), 2), **{k: round(float(np.median(v)), 2) for k, v in kinds.items()}, 'apart': {k: round(1 - auc(v, good), 2) for k, v in kinds.items()}}
        every_good += good
        every_bad += [v for vs in kinds.values() for v in vs]
    out['alive'] = {'sets': rows, 'apart': {k: round(float(np.mean([r['apart'][k] for r in rows.values()])), 2) for k in ('twin', 'bubbled', 'looped')},
                    'real_called_alive': round(float(np.mean(np.array(every_good) > 0.5)), 2), 'bad_called_dead': round(float(np.mean(np.array(every_bad) < 0.5)), 2)}
    out['alive']['a_fault_never_met'] = never_met(real, bad)
    out['alive']['made_kinds'] = 'twin: the same spectrum, no life; bubbled: rising chirps laid on; looped: 4 s going round'
    np.savez(PROBES, **probes, **{'any/%s' % k: v for k, v in probe_without(real, bad, []).items()})
    texts = s['words']['place'] + s['words']['wrong']
    words, middle = usual(E, texts, real)
    out['real_called_wrong_in_words'] = {n: round(float(np.mean([texts[int(np.argmax(words @ ears.one(real[(n, c)]['clap']) - middle))] in s['words']['wrong'] for c in sets[n]])), 2) for n in sets if n != 'tap'}
    said = list(s['places'])
    words, middle = usual(E, list(s['places'].values()), real)
    ranks = [rank_of(E, h, words, middle, said.index(s['place_of_set'][n])) for (n, _), h in real.items() if n in s['place_of_set']]
    out['places'] = {'first': round(float(np.mean([r == 1 for r in ranks])), 2), 'in_the_first_three': round(float(np.mean([r <= 3 for r in ranks])), 2), 'of': len(ranks), 'places': len(said)}
    out['generations'] = generations(E, s, out)
    with open(PROOF, 'w', encoding='utf-8') as f:
        json.dump(out, f, indent=1)
    return out


CRACKLES = ('fire', 'boards', 'thunder', 'market', 'night')


def usual(E, texts, real):
    words = E.words(texts)
    return words, np.stack([ears.one(h['clap']) for h in real.values()]).dot(words.T).mean(0)


def rank_of(E, h, words, middle, own):
    return list(np.argsort(-(words @ ears.one(h['clap']) - middle))).index(own) + 1


def place_of(name, s):
    parts = os.path.splitext(name)[0].split('-')
    return parts[0] if parts[0] in s['places'] and len(parts) > 1 and parts[1] in VERSIONS else None


def set_of(name, s):
    if place_of(name, s):
        return None
    hits = [k for k in s['ours'] if name.startswith(k)]
    return s['ours'][max(hits, key=len)] if hits else None


class Listener:
    def __init__(self):
        self.s = ears.spec()
        self.E = ears.Ears()
        self.sets = usable(self.s)
        self.classes = self.E.classes()
        w = self.s['words']
        self.place, self.wrong = w['place'], w['wrong']
        self.at = {space: {} for space in SPACES}
        self.hold = {}
        for n, clips in self.sets.items():
            for c in clips:
                h = self.hold[(n, c)] = heard(self.E, ears.real(c, self.s))
                for space in SPACES:
                    self.at[space][(n, c)] = ears.one(h[space])
        self.probes = probes() if os.path.exists(PROBES) else {}
        self.proof = json.load(open(PROOF, encoding='utf-8')) if os.path.exists(PROOF) else None
        self.real = {}

    def measures(self, names):
        key = tuple(names)
        if key not in self.real:
            self.real[key] = critic.set_measures([picture.read(ears.real(c, self.s), 30.0) for n in names for c in self.sets[n]])
        return self.real[key]

    def tags(self, h):
        both = (h['cnn_tags'].mean(0) + h['ast_tags'].mean(0)) / 2
        return [(self.classes[i], round(float(both[i]), 2)) for i in np.argsort(-both)[:5]]

    def near(self, h, names):
        if not self.proof:
            return None
        mean = reach(h, self.at, self.sets, self.proof)
        nearest = sorted(mean, key=mean.get)
        own = min((mean[n] for n in names), default=None) if names else None
        return {'nearest': nearest[:3], 'own': None if own is None else round(own, 2)}

    def words(self, h, asked=()):
        texts = list(dict.fromkeys(self.place + self.wrong + list(asked)))
        words, middle = usual(self.E, texts, self.hold)
        v = words @ ears.one(h['clap']) - middle
        order = np.argsort(-v)
        return [(texts[i], round(float(v[i]), 2)) for i in order], set(self.wrong)

    def odd_seconds(self, x48):
        n = hop = 2 * ears.RATE
        starts = list(range(0, min(len(x48), int(40 * ears.RATE)) - n + 1, hop))
        if len(starts) < 6:
            return []
        w = np.stack([ears.level(x48[i: i + n]) for i in starts])
        h = self.E.kept('odd', w, self.E.ear_cnn)
        middle = ears.unit(np.median(h['cnn'], axis=0))
        off = 1 - h['cnn'] @ middle
        usual, wide = np.median(off), 1.48 * np.median(np.abs(off - np.median(off))) + 0.02
        base = np.median(h['cnn_tags'], axis=0)
        out = []
        for i in np.argsort(-off):
            if off[i] < usual + 4 * wide or len(out) == 3:
                break
            if any(abs(2 * int(i) - j) < 4 for j, _ in out):
                continue
            new = np.argmax(h['cnn_tags'][i] - base)
            out.append((2 * int(i), '%s (%.2f)' % (self.classes[new], h['cnn_tags'][i][new])))
        return sorted(out)

    def listen(self, path, names=None, seconds=True, asked=()):
        x48 = ears.samples(path, most=60)
        x = picture.read(path, 60.0)
        h = self.E.hear(x48[: int(PROVED_SECONDS * ears.RATE)])
        names = names or set_of(os.path.basename(path), self.s)
        words, wrong = self.words(h, asked)
        steady = critic.goes_on(x) and not (names and set(names) & set(CRACKLES))
        real = self.measures(names) if names else None
        found = critic.finds(x, real, steady)
        out = {'clip': os.path.basename(path), 'hears': self.tags(h), 'words': words[:5], 'asked': [w for w in words if w[0] in asked],
               'near': self.near(h, names), 'alive': self.life(h, names), **found}
        if words[0][0] in wrong and self.words_sure(names):
            out['finds'].append('by words it is nearest "%s"' % words[0][0])
            out['weight'] += 1.5 if names else 0.7
        if names and self.proof:
            if out['near']['own'] > 1:
                out['finds'].append('it lies outside its real recordings (%.2f of their reach)' % out['near']['own'])
                out['weight'] += 2 * min(2, out['near']['own'])
            if out['near']['nearest'][0] not in names:
                out['finds'].append('it lies nearer the real recordings of: %s' % self.s['sets'][out['near']['nearest'][0]]['title'].lower())
                out['weight'] += 1
        least = self.least_alive(names)
        if least is not None and out['alive'] is not None and out['alive'] < least:
            out['finds'].append('it is heard as made, not recorded (%.0f%% alive; the least of the real ones %.0f%%)' % (100 * out['alive'], 100 * least))
            out['weight'] += 2
        if seconds:
            out['odd'] = self.odd_seconds(x48)
            for t, what in out['odd'] if steady else []:
                out['finds'].append('at %d s something else is heard: %s' % (t, what))
                out['weight'] += 0.5
        self.as_a_place(h, os.path.basename(path), out)
        self.drowned(path, out)
        out['weight'] = round(out['weight'], 1)
        return out

    def as_a_place(self, h, name, out):
        said = self.s['places']
        own = place_of(name, self.s)
        if not own:
            return
        words, middle = usual(self.E, list(said.values()), self.hold)
        v = words @ ears.one(h['clap']) - middle
        order = [list(said)[i] for i in np.argsort(-v)]
        out['place'] = {'rank': order.index(own) + 1, 'of': len(order), 'near': round(float(v[list(said).index(own)]), 2), 'first': order[0]}
        if out['place']['rank'] > 3:
            out['finds'].insert(0, 'not known for where it is ("%s" comes %d of %d); it is more like "%s"' % (said[own], out['place']['rank'], len(order), said[order[0]]))
            out['weight'] += 0.4 * out['place']['rank']

    def words_sure(self, names):
        rows = (self.proof or {}).get('real_called_wrong_in_words', {})
        return all(rows.get(n, 0.0) <= WRONGED for n in names or [])

    def drowned(self, path, out):
        list_ = os.path.join(os.path.dirname(path), 'levels.json')
        name = os.path.splitext(os.path.basename(path))[0]
        leads = self.s['leads'].get(name.split('-')[0])
        if not leads or not os.path.exists(list_):
            return
        with open(list_, encoding='utf-8') as f:
            levels = json.load(f).get(name, {})
        if leads not in levels:
            return
        loudest = max(levels, key=levels.get)
        over = levels[loudest] - levels[leads]
        if loudest != leads and over > 3:
            out['finds'].append('the %s here lies %.0f dB under the %s' % (leads.lower(), over, loudest.lower()))
            out['weight'] += over / 5

    def life(self, h, names):
        if not self.probes:
            return None
        which = [n for n in names or [] if n in self.probes] or ['any']
        return round(max(alive(self.probes[n], h) for n in which), 2)

    def least_alive(self, names):
        rows = (self.proof or {}).get('alive', {}).get('sets', {})
        sure = [rows[n]['least_real'] for n in names or [] if n in rows and min(rows[n]['apart'].values()) >= TRUSTED]
        return min(sure) if sure else None


def told(r):
    near = r['near'] or {}
    lines = ['%s' % r['clip'],
             '  hears     %s' % ', '.join('%s %.0f%%' % (n, 100 * p) for n, p in r['hears']),
             '  in words  %s' % ', '.join('%s %.2f' % w for w in r['words'])]
    if r.get('asked'):
        lines.append('  asked     %s' % ', '.join('%s %.2f' % w for w in r['asked']))
    lines.append('  nearest   %s%s' % (', '.join(near.get('nearest', [])), '' if near.get('own') is None else '; its own real set %.2f of its reach' % near['own']))
    lines.append('  %s LUFS, peak %s dB, moves %s dB, alive %s' % (r['loud'], r.get('peak'), r.get('swing'), r['alive']))
    lines += ['  - ' + f for f in r['finds']]
    return '\n'.join(lines)


def table(rows, title):
    out = ['# %s' % title, '', 'A machine\'s hearing, worst first; no person has listened. How far each column may be trusted: `docs/research/sound/ears.md`.', '',
           '| Clip | Taken for | Nearest our words | Of its real set\'s reach | Alive | LUFS | What stands out | Weight |', '|---|---|---|---|---|---|---|---|']
    for r in sorted(rows, key=lambda r: -r['weight']):
        near = r['near'] or {}
        out.append('| %s | %s | %s | %s | %s | %s | %s | %s |' % (os.path.splitext(r['clip'])[0], ', '.join('%s %.0f%%' % (n, 100 * p) for n, p in r['hears'][:3]), ', '.join(w[0] for w in r['words'][:2]),
                   near.get('own') if near.get('own') is not None else '', '' if r['alive'] is None else r['alive'], r['loud'], '; '.join(r['finds']) or 'nothing', r['weight']))
    return '\n'.join(out) + '\n'


def clips_of(paths):
    out = []
    for p in paths:
        if os.path.isdir(p):
            out += [os.path.join(p, f) for f in sorted(os.listdir(p)) if f.lower().endswith(('.wav', '.mp3', '.ogg', '.flac'))]
        else:
            out.append(p)
    return out


def flags(args):
    paths, named = [], {'--as': None, '--ask': [], '--out': None, '--title': None, '--shard': None, '--rows': None}
    i = 0
    while i < len(args):
        if args[i] == '--ask':
            named['--ask'].append(args[i + 1])
            i += 2
        elif args[i] in named:
            named[args[i]] = args[i + 1]
            i += 2
        else:
            paths.append(args[i])
            i += 1
    return paths, named


def main(argv):
    if argv[0] == 'fetch':
        missing = ears.fetch_real()
        print('the real recordings are here' if not missing else 'not found: %s' % missing)
    elif argv[0] == 'warm':
        warm(int(argv[1]), int(argv[2]))
    elif argv[0] == 'prove':
        print(json.dumps(prove(), indent=1))
    elif argv[0] in ('listen', 'critic'):
        paths, named = flags(argv[1:])
        names = named['--as'].split(',') if named['--as'] else None
        clips = clips_of(paths)
        rows = []
        if named['--shard']:
            mine, of = map(int, named['--shard'].split('/'))
            clips = clips[mine::of]
        if argv[0] == 'critic' and named['--rows'] and not named['--shard']:
            for f in sorted(os.listdir(named['--rows'])):
                with open(os.path.join(named['--rows'], f), encoding='utf-8') as held:
                    rows += json.load(held)
        else:
            L = Listener()
            for p in clips:
                rows.append(L.listen(p, names, asked=named['--ask']))
                if argv[0] == 'listen':
                    print(told(rows[-1]), flush=True)
        if named['--shard']:
            with open(os.path.join(named['--rows'], named['--shard'].replace('/', '-') + '.json'), 'w', encoding='utf-8') as f:
                json.dump(rows, f)
        elif argv[0] == 'critic':
            text = table(rows, named['--title'] or 'What the machine hears')
            if named['--out']:
                with open(named['--out'] + '.md', 'w', encoding='utf-8') as f:
                    f.write(text)
                with open(named['--out'] + '.json', 'w', encoding='utf-8') as f:
                    json.dump(rows, f, indent=1)
            print(text)
    return 0


if __name__ == '__main__':
    sys.exit(main(sys.argv[1:]))
