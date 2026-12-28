# Packs the people of the reef for the browser: `python3 pack.py <folder>` writes people.json (who they are, their joints, what of ours they were laid beside) and people-<n>.json (the points, gzipped, in base64, each under 940,000 bytes): the ten, one man of ours, and the moves of our own people that are theirs too (from tools/walk-page/people); and ideas.json and ideas-<n>.json, the four ideas, for a page that shows them.
import base64, gzip, json, os, sys
import numpy as np
import body as B
import people
from parts import *

HERE = os.path.dirname(os.path.abspath(__file__))
ACTS = ['standing easy', 'walking', 'listening, standing', 'hailing, standing', 'talking, standing', 'nodding, standing', 'telling them no, standing', 'shrugging, standing', 'pointing the way, standing', 'hands on the hips, standing', 'arms round the knees, knees up', 'cheering, standing', 'warming the hands, standing', 'beckoning, standing']
LIKES = ['man', 'woman', 'old-woman', 'girl']
MOST = 930000


class Bytes:
    def __init__(s):
        s.all = bytearray()

    def put(s, a):
        while len(s.all) % 4:
            s.all.append(0)
        at = len(s.all)
        s.all += np.ascontiguousarray(a).tobytes()
        return at


def split(a):
    return np.frombuffer(np.ascontiguousarray(a).tobytes(), np.uint8).reshape(-1, a.dtype.itemsize).T.copy()


def laid(piece):
    N = B.normals(piece.V, piece.T)
    n = len(piece.V)
    i = np.argsort(-piece.W, axis=1)[:, :4]
    w = np.take_along_axis(piece.W, i, 1)
    w = w / np.maximum(w.sum(1, keepdims=True), 1e-9)
    q = np.round(w * 255).astype(int)
    q[:, 0] += 255 - q.sum(1)
    out = np.zeros((n, 28), np.uint8)
    pos = np.round(piece.V * 8192).astype(np.int16)
    out[:, 0:6] = pos.view(np.uint8).reshape(n, 6)
    out[:, 6], out[:, 7] = piece.part, piece.chan
    out[:, 8:11] = np.round(N * 127).astype(np.int8).view(np.uint8)
    out[:, 11] = piece.tint
    out[:, 12:16], out[:, 16:20] = i, q
    out[:, 20:23] = np.clip(np.round(piece.morph * 1000), -127, 127).astype(np.int8).view(np.uint8)
    out[:, 23] = np.clip(piece.loose * 255, 0, 255)
    out[:, 24:26] = np.clip(piece.uv * 255, 0, 255)
    return out


def ordered(p):
    order, seen = np.full(len(p.V), -1), 0
    flat = p.T.ravel()
    _, first = np.unique(flat, return_index=True)
    used = flat[np.sort(first)]
    order[used] = np.arange(len(used))
    for k in Piece.KEYS:
        setattr(p, k, getattr(p, k)[used])
    p.T = order[p.T]
    return p


def level(data, piece, things):
    n = len(piece.T)
    whole = joined([piece, things]) if things is not None else piece
    if things is None:
        whole = ordered(whole)
    v = laid(whole)
    assert len(v) < 65536
    t = whole.T.astype(np.uint16).ravel()
    return dict(at=data.put(v.T), n=len(v), tri=data.put(split(np.diff(t.astype(np.int32), prepend=0).astype(np.int16))), count=len(t), body=n * 3)


def one(data, p):
    out, b = [], None
    for k in range(3):
        b, piece, things = people.pieces(p, k)
        out.append(level(data, piece, things))
    mouth = b.V[B.LIPS > .3].mean(0)
    said = dict(name=p['name'], called=p['called'], like=p['like'], family=p['family'], voice=p['voice'], height=b.height, child=b.child, joints=np.round(b.joints, 4).tolist(), palette=people.PALETTES[p['colours']], levels=out,
                eyes=[np.round(c, 4).tolist() + [round(float(r), 4)] for c, r in b.eyes], mouth=np.round(mouth, 4).tolist(), glows=p['name'] in ('deepling', 'idea-d'), stoop=p.get('stoop', 0), treads=p.get('treads', 1), idle=p.get('idle', 0), grips=p.get('grips'))
    print(p['name'], [f"{l['count'] // 3} triangles on {l['n']}" for l in out])
    return said


def folk():
    d = os.path.join(HERE, '../../walk-page/people')
    raw = gzip.decompress(b''.join(base64.b64decode(json.load(open(os.path.join(d, f'{i}.json')))) for i in range(2)))
    n = int.from_bytes(raw[:4], 'little')
    return json.loads(raw[4:4 + n]), np.frombuffer(raw[4 + n:], np.uint8)


def read(said, raw, b):
    o = b['from']

    def shorts(n):
        nonlocal o
        v = raw[o:o + n].astype(np.uint16) | raw[o + n:o + 2 * n].astype(np.uint16) << 8
        o += 2 * n
        return v

    def stepped(n):
        d = shorts(n).astype(np.int64)
        return np.cumsum((d >> 1) ^ -(d & 1))

    def small(n, t):
        nonlocal o
        v = raw[o:o + n].astype(np.uint8).view(t)
        o += n
        return v
    levels = []
    for n, count in b['levels']:
        at = np.stack([stepped(n) for _ in range(3)], 1) / said['grain']
        [small(n, np.int8) for _ in range(3)]
        first, second, share, thing = [small(n, np.uint8) for _ in range(4)]
        square = shorts(n)
        tri = (stepped(count) & 0xffff).reshape(-1, 3)
        levels.append((at, first & 127, second, share / 255, thing, square, tri))
    wide = said['bones'] * 3 + 4
    rows = np.stack([stepped(said['rows']) for _ in range(wide)], 1)
    return levels, rows


def ours(data, said, raw):
    b = next(x for x in said['builds'] if x['name'] == 'man')
    levels, _ = read(said, raw, b)
    out = []
    for at, first, second, share, thing, square, tri in levels:
        W = np.zeros((len(at), len(B.BONES)))
        np.add.at(W, (np.arange(len(at)), first), share)
        np.add.at(W, (np.arange(len(at)), second), 1 - share)
        colour = np.array([c[:3] for c in b['painted']])[square]
        p = Piece(at, tri, W, OURS, 0).kept((thing[tri] == 0).all(1))
        q = Piece(at, tri, W, OURS, 0, uv=np.c_[colour, colour][:, :2])
        q.morph = colour.astype(float)
        q.kept((thing[tri] == 0).all(1))
        v = laid(q)
        v[:, 20:23] = q.morph.astype(np.uint8)
        t = q.T.astype(np.uint16).ravel()
        out.append(dict(at=data.put(v.T), n=len(v), tri=data.put(split(np.diff(t.astype(np.int32), prepend=0).astype(np.int16))), count=len(t), body=len(t)))
    joints = np.array(b['joints'])
    joints = np.concatenate([joints, joints[[17, 17, 20, 20]]])
    return dict(name='ours', called='One of ours', like='man', family=0, voice='', height=b['height'], child=False, joints=joints.tolist(), palette=people.PALETTES['gold'], levels=out, eyes=[], mouth=[0, 1.56, .12], glows=False, stoop=0, ours=True)


def written(folder, name, data, more):
    for f in os.listdir(folder):
        if f.startswith(name + '-') or f == name + '.json':
            os.remove(os.path.join(folder, f))
    text = base64.b64encode(gzip.compress(bytes(data.all), 9, mtime=0)).decode()
    parts = [text[i:i + MOST] for i in range(0, len(text), MOST)]
    for i, t in enumerate(parts):
        json.dump(t, open(os.path.join(folder, f'{name}-{i}.json'), 'w'))
    json.dump(dict(files=len(parts), bytes=len(data.all), **more), open(os.path.join(folder, f'{name}.json'), 'w'), separators=(',', ':'))
    print(f'{name}: {len(parts)} files, {len(text) / 1e6:.2f} MB as sent, {len(data.all) / 1e6:.1f} MB laid out')


def main(folder):
    os.makedirs(folder, exist_ok=True)
    data = Bytes()
    builds = [one(data, p) for p in people.TEN]
    said, raw = folk()
    builds.append(ours(data, said, raw))
    acts, kept = [], []
    for a in said['acts']:
        if a['name'] in ACTS:
            acts.append(dict(name=a['name'], row=sum(len(k) for k in kept), rows=a['rows'], loops=a['loops'], seconds=a['seconds']))
            kept.append(np.arange(a['row'], a['row'] + a['rows']))
    kept = np.concatenate(kept)
    moves = {}
    for name in LIKES:
        b = next(x for x in said['builds'] if x['name'] == name)
        rows = read(said, raw, b)[1][kept]
        moves[name] = dict(at=data.put(split(np.diff(rows.T, axis=1, prepend=0).astype(np.int16).ravel())), joints=b['joints'], leg=b['joints'][2][1] - b['joints'][4][1])
    written(folder, 'people', data, dict(bones=B.BONES, parents=B.PARENTS, grain=8192, rows=int(len(kept)), acts=acts, moves=moves, builds=builds))
    data = Bytes()
    written(folder, 'ideas', data, dict(builds=[one(data, p) for p in people.IDEAS]))


if __name__ == '__main__':
    main(sys.argv[1])
