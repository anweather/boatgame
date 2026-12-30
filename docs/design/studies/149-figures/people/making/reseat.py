# Puts right, in the files already written, two faults of the hair that head.py and wear.py had (they are put right there too, so whoever has the grown models makes the same anew): a braid's root was bound to the chest and its tip to the head, so it hung from the chin; and in the far figures a knot of hair touched the head at a point only and the braid hung a hand before the chest. The players' own models (.fbx) the same, read and written node by node. Files a second run finds right are left alone. python reseat.py <unity/Assets> [--check]
import os, struct, sys, zlib
import numpy as np

HEAD, CHEST, HAIR, DYE, HATS = 22, 12, 2, 6, (7, 8)
SEAT, OVER = .45, .010


class Shape:
    def __init__(self, path):
        self.path, self.d = path, bytearray(open(path, 'rb').read())
        n, f, _ = struct.unpack('<HHB', self.d[4:9])
        self.at_bones = 9 + n * 6
        self.P = np.frombuffer(bytes(self.d), '<i2', n * 3, 9).reshape(-1, 3) / 8192
        self.B = np.frombuffer(bytes(self.d), 'u1', n * 4, self.at_bones).reshape(-1, 4).copy()
        self.W = np.frombuffer(bytes(self.d), 'u1', n * 4, self.at_bones + n * 4).reshape(-1, 4)
        at = self.at_bones + n * 8
        self.F = np.frombuffer(bytes(self.d), '<u2', f * 3, at).reshape(-1, 3)
        self.K = np.frombuffer(bytes(self.d), 'u1', f, at + f * 9)
        self.piece = self.pieces()

    def pieces(self):
        _, ids = np.unique(np.round(self.P * 4000).astype(int), axis=0, return_inverse=True)
        ids = ids.ravel()
        over = np.arange(ids.max() + 1)

        def top(a):
            while over[a] != a:
                over[a] = over[over[a]]
                a = over[a]
            return a
        for t in self.F:
            a, b, c = (top(ids[x]) for x in t)
            over[b] = a
            over[top(c)] = a
        return np.array([top(ids[t[0]]) for t in self.F])

    def share(self, bone):
        return np.where(self.B == bone, self.W, 0).sum(1) / 255

    def turned(self, v):
        b = self.B[v]
        self.B[v] = np.where(b == HEAD, CHEST, np.where(b == CHEST, HEAD, b))

    def write(self):
        self.d[9:9 + self.P.size * 2] = np.round(self.P * 8192).astype('<i2').tobytes()
        self.d[self.at_bones:self.at_bones + self.B.size] = self.B.tobytes()
        open(self.path, 'wb').write(self.d)


KINDS = {'Y': '<h', 'C': '<b', 'I': '<i', 'F': '<f', 'D': '<d', 'L': '<q'}
LISTS = {'f': '<f4', 'd': '<f8', 'l': '<i8', 'i': '<i4', 'b': 'u1', 'c': 'u1'}


class Fbx:
    def __init__(self, path):
        self.path, self.d = path, open(path, 'rb').read()
        assert struct.unpack('<I', self.d[23:27])[0] == 7400
        self.top, at = [], 27
        while True:
            node, at = self.read(at)
            if node is None:
                break
            self.top.append(node)
        self.foot = self.d[at:]
        part = {n[0]: n[2] for n in self.top}
        self.of = {o[1][0][1]: o for o in part[b'Objects']}
        self.under = {}
        for c in part[b'Connections']:
            self.under.setdefault(c[1][2][1], []).append(c[1][1][1])

    def read(self, at):
        d = self.d
        end, many, _, letters = *struct.unpack('<III', d[at:at + 12]), d[at + 12]
        name, at = d[at + 13:at + 13 + letters], at + 13 + letters
        if end == 0:
            return None, at
        props, kids = [], []
        for _ in range(many):
            t, at = chr(d[at]), at + 1
            if t in KINDS:
                long = struct.calcsize(KINDS[t])
                props.append((t, struct.unpack(KINDS[t], d[at:at + long])[0]))
            elif t in 'SR':
                long = 4 + struct.unpack('<I', d[at:at + 4])[0]
                props.append((t, d[at + 4:at + long]))
            else:
                _, packed, long = struct.unpack('<III', d[at:at + 12])
                raw, long = d[at + 12:at + 12 + long], long + 12
                props.append((t, np.frombuffer(zlib.decompress(raw) if packed else raw, LISTS[t]).copy(), packed, raw))
            at += long
        block = at < end
        while at < end:
            kid, at = self.read(at)
            if kid is not None:
                kids.append(kid)
        return [name, props, kids, block], end

    def bytes(self):
        out = bytearray(self.d[:27])

        def put(node):
            name, props, kids, block = node
            at = len(out)
            out.extend(bytes(12) + bytes([len(name)]) + name)
            began = len(out)
            for p in props:
                out.append(ord(p[0]))
                if p[0] in KINDS:
                    out.extend(struct.pack(KINDS[p[0]], p[1]))
                elif p[0] in 'SR':
                    out.extend(struct.pack('<I', len(p[1])) + p[1])
                else:
                    raw = p[3] if len(p) > 3 else zlib.compress(p[1].tobytes(), 1) if p[2] else p[1].tobytes()
                    out.extend(struct.pack('<III', len(p[1]), p[2], len(raw)) + raw)
            long = len(out) - began
            for k in kids:
                put(k)
            if block:
                out.extend(bytes(13))
            struct.pack_into('<III', out, at, len(out), len(props), long)
        for n in self.top:
            put(n)
        out.extend(bytes(13) + self.foot[:20])
        out.extend(bytes(16 - len(out) % 16) + self.foot[-140:])
        return bytes(out)

    def write(self):
        now = self.bytes()
        open(self.path, 'wb').write(now)

    def meshes(self):
        return [Mesh(self, o) for o in self.of.values() if o[0] == b'Geometry' and o[1][2][1] == b'Mesh' and o[1][1][1].split(b'\0')[0] in (b'Hair', b'Far')]


def kid(node, name):
    return next((k for k in node[2] if k[0] == name), None)


class Mesh(Shape):
    def __init__(self, fbx, o):
        self.at = kid(o, b'Vertices')
        V = self.at[1][0][1].reshape(-1, 3)
        self.P = np.stack([-V[:, 0], V[:, 2], -V[:, 1]], 1)
        corners = kid(o, b'PolygonVertexIndex')[1][0][1]
        self.F = np.where(corners < 0, -corners - 1, corners).reshape(-1, 3)
        skin = next(c for c in fbx.under[o[1][0][1]] if fbx.of[c][1][2][1] == b'Skin')
        self.bound = {fbx.of[c][1][1][1].split(b'\0')[0]: fbx.of[c] for c in fbx.under[skin]}
        self.piece = self.pieces()
        self.K = np.full(len(self.F), HAIR if o[1][1][1].startswith(b'Hair') else 1)
        if self.K[0] == HAIR:
            return
        many = dict(zip(*np.unique(self.piece, return_counts=True)))
        by, head = np.array([many[p] for p in self.piece]), self.share(HEAD)
        self.K[(by == 72) | (by == 16)] = HATS[0]
        self.K[np.isin(by, (20, 46, 129, 130))] = HAIR

    def share(self, bone):
        got, c = np.zeros(len(self.P)), self.bound[b'Head' if bone == HEAD else b'UpperChest']
        if kid(c, b'Indexes'):
            got[kid(c, b'Indexes')[1][0][1]] = kid(c, b'Weights')[1][0][1]
        return got

    def turned(self, v):
        head, chest = self.share(HEAD), self.share(CHEST)
        head[v], chest[v] = chest[v], head[v]
        for name, w in ((b'Head', head), (b'UpperChest', chest)):
            on = np.where(w > 0)[0]
            for part, now in ((b'Indexes', on.astype('<i4')), (b'Weights', w[on].astype('<f8'))):
                node = kid(self.bound[name], part)
                node[1][0] = (*node[1][0][:1], now, node[1][0][2])

    def lies(self):
        self.at[1][0] = ('d', np.stack([-self.P[:, 0], -self.P[:, 2], self.P[:, 1]], 1).ravel().astype('<f8'), self.at[1][0][2])


def surface(P, F, k=4):
    T = P[F]
    return np.concatenate([(T[:, 0] * i + T[:, 1] * j + T[:, 2] * (k - i - j)) / k for i in range(k + 1) for j in range(k + 1 - i)])


def braid(s):
    head, chest = s.share(HEAD), s.share(CHEST)
    hangs = [(p, np.unique(s.F[s.piece == p])) for p in np.unique(s.piece[np.isin(s.K, (HAIR, DYE))])]
    hangs = [(p, v) for p, v in hangs if (head[v] + chest[v] > .99).all()]
    bound = np.concatenate([v for _, v in hangs if (chest[v] > .5).any()] or [np.zeros(0, int)])
    if len(bound) < 3:
        return False, None
    low = s.P[bound][chest[bound] > .5][:, 1].min()
    of = [v for _, v in hangs if (chest[v] > .01).any() or s.P[v][:, 1].max() < low + .01]
    v = np.unique(np.concatenate(of))
    y = s.P[v][:, 1]
    wrong = head[v][y < y.min() + .05].mean() > .5
    if wrong:
        s.turned(v)
    return wrong, v


def lies_on(s, v):
    P = s.P
    places, of = np.unique(np.round(P[v], 4), axis=0, return_inverse=True)
    if len(places) != 25:
        return False
    order = np.argsort(-places[:, 1])
    ring = lambda i: v[np.isin(of.ravel(), order[i:i + 5])]
    body = surface(P, s.F[~np.isin(np.arange(len(s.F)), np.where(np.isin(s.F, v).any(1))[0]) & ~np.isin(s.K, HATS)], 6)
    mid = [places[order[i:i + 5]].mean(0) for i in (10, 15, 20)]
    front = lambda p: body[(np.abs(body[:, 0] - p[0]) < .03) & (np.abs(body[:, 1] - p[1]) < .015)][:, 2].max()
    half = np.ptp(places[order[15:20]][:, 2]) / 2
    need = [front(mid[i]) + OVER + half * .5 - mid[i][2] for i in (1, 2)]
    for t in (.25, .5, .75):
        p = mid[1] * (1 - t) + mid[2] * t
        z = p[2] + need[0] * (1 - t) + need[1] * t
        short = front(p) + OVER - z
        if short > 0:
            need = [n + short for n in need]
    if max(np.abs(need)) < .012:
        return False
    for i, n in zip((15, 20), need):
        P[ring(i), 2] += n
    return True


def knots(s):
    P, bare = s.P, ~np.isin(s.K, HATS)
    top = P[np.unique(s.F[bare])][:, 1].max()
    hair = [(p, np.unique(s.F[s.piece == p])) for p in np.unique(s.piece) if (s.K[s.piece == p] == HAIR).all()]
    whole = max(hair, key=lambda h: len(h[1]), default=None)
    moved = 0
    for p, v in hair:
        q = P[v]
        c, e = (q.min(0) + q.max(0)) / 2, np.ptp(q, axis=0)
        if (s.piece == p).sum() != 20 or p == whole[0] or c[1] < top * .72 or c[2] > 0 or e.max() > .13:
            continue
        on = surface(P, s.F[s.piece == whole[0]])
        near = on[((on - c) ** 2).sum(1).argmin()]
        far, r = np.linalg.norm(near - c), e.mean() / 2
        if far < (SEAT + .12) * r:
            continue
        P[v] += (near - c) * (1 - SEAT * r / far)
        moved += 1
    return moved


def righted(s, far):
    swapped, v = braid(s)
    laid = far and v is not None and lies_on(s, v)
    seated = knots(s) if far else 0
    return [x for x in ('a braid bound the right way up' if swapped else '', 'laid on the chest' if laid else '', f'{seated} knots seated' if seated else '') if x]


def main(root, check):
    wrong = 0
    for folder, _, files in sorted(os.walk(root)):
        if not any(x in folder for x in ('People', 'Folk')):
            continue
        for f in sorted(files):
            path = os.path.join(folder, f)
            if f.endswith('.fbx'):
                s = Fbx(path)
                assert s.bytes() == s.d, path + ' would not be written as it was read'
                did = []
                for m in s.meshes():
                    now = righted(m, m.K[0] != HAIR)
                    if any('laid' in x or 'knots' in x for x in now):
                        m.lies()
                    did += now
            elif f.endswith('.bytes') and open(path, 'rb').read(4) == b'BPS1':
                s = Shape(path)
                did = righted(s, len(s.F) < 2500)
            else:
                continue
            if not did:
                continue
            wrong += 1
            print(os.path.relpath(path, root) + ':', ', '.join(did))
            if not check:
                s.write()
    print(wrong, 'files wrong' if check else 'files put right')
    return wrong


if __name__ == '__main__':
    sys.exit(1 if main(sys.argv[1], '--check' in sys.argv) and '--check' in sys.argv else 0)
