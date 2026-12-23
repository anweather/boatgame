import heapq, numpy as np


def quadrics(V, T):
    a, b, c = V[T[:, 0]], V[T[:, 1]], V[T[:, 2]]
    n = np.cross(b - a, c - a)
    area = np.linalg.norm(n, axis=1)
    n = n / np.maximum(area, 1e-12)[:, None]
    p = np.c_[n, -(n * a).sum(1)]
    K = p[:, :, None] * p[:, None, :] * area[:, None, None]
    Q = np.zeros((len(V), 4, 4))
    for k in range(3):
        np.add.at(Q, T[:, k], K)
    return Q


def edge_quadrics(V, T, Q, weight):
    seen = {}
    for t, tri in enumerate(T):
        for a, b in ((tri[0], tri[1]), (tri[1], tri[2]), (tri[2], tri[0])):
            seen.setdefault((min(a, b), max(a, b)), []).append(t)
    for (a, b), ts in seen.items():
        if len(ts) > 1:
            continue
        tri = T[ts[0]]
        n = np.cross(V[tri[1]] - V[tri[0]], V[tri[2]] - V[tri[0]])
        e = V[b] - V[a]
        m = np.cross(e, n)
        m /= max(np.linalg.norm(m), 1e-12)
        p = np.r_[m, -m @ V[a]]
        K = np.outer(p, p) * (e @ e) * weight
        Q[a] += K
        Q[b] += K


def mirror_of(V, eps=2e-4):
    from mathutils.kdtree import KDTree
    tree = KDTree(len(V))
    for i, v in enumerate(V):
        tree.insert(v, i)
    tree.balance()
    return np.array([(lambda r: r[1] if r[2] < eps else -1)(tree.find(v * [-1, 1, 1])) for v in V])


def carve(shapes, T, keep, targets, mirror, border=20.):
    n = len(shapes[0])
    T = [list(map(int, t)) for t in T]
    A = np.array(T)
    Q = np.zeros((len(shapes), n, 4, 4))
    for s, V in enumerate(shapes):
        Q[s] = quadrics(V, A)
        edge_quadrics(V, A, Q[s], border)
    H = np.stack([np.c_[V, np.ones(n)] for V in shapes])
    P = np.stack(shapes)
    faces = [set() for _ in range(n)]
    for i, t in enumerate(T):
        for v in t:
            faces[v].add(i)
    alive = [True] * len(T)
    gone = np.zeros(n, bool)
    stamp = np.zeros(n, int)
    count = len(T)
    heap = []

    def cost(a, b):
        h = H[:, b]
        q = Q[:, a] + Q[:, b]
        e = np.einsum('si,sij,sj->s', h, q, h).max()
        d = ((P[:, a] - P[:, b]) ** 2).sum(-1).mean()
        return (max(e, 0) + 1e-7 * d) * keep[a]

    def around(v):
        return {w for f in faces[v] for w in T[f]} - {v}

    def push(a, b):
        ma, mb = mirror[a], mirror[b]
        if ma == a and mb != b:
            return
        heapq.heappush(heap, (cost(a, b), a, b, stamp[a], stamp[b]))

    def fits(a, b):
        shared = [f for f in faces[a] if b in T[f]]
        if len(around(a) & around(b)) != len(shared) or not shared:
            return False
        rest = [f for f in faces[a] if b not in T[f]]
        if not rest:
            return False
        old = np.array([T[f] for f in rest])
        new = np.where(old == a, b, old)
        for X in P:
            m = np.cross(X[old[:, 1]] - X[old[:, 0]], X[old[:, 2]] - X[old[:, 0]])
            k = np.cross(X[new[:, 1]] - X[new[:, 0]], X[new[:, 2]] - X[new[:, 0]])
            lm, lk = np.linalg.norm(m, axis=1), np.linalg.norm(k, axis=1)
            if (lk < 1e-9).any() or ((m * k).sum(1) < .25 * lm * lk).any():
                return False
            u = [X[new[:, (i + 1) % 3]] - X[new[:, i]] for i in range(3)]
            long2 = np.max([(e * e).sum(1) for e in u], axis=0)
            if (lk < .06 * long2).any():
                return False
        return True

    def fold(a, b):
        nonlocal count
        for f in list(faces[a]):
            if b in T[f]:
                for v in T[f]:
                    faces[v].discard(f)
                alive[f] = False
                count -= 1
            else:
                T[f][T[f].index(a)] = b
                faces[b].add(f)
        faces[a].clear()
        gone[a] = True
        Q[:, b] += Q[:, a]
        stamp[b] += 1
        for w in around(b):
            stamp[w] += 0

    for a in range(n):
        for b in around(a):
            push(a, b)
    out = []
    targets = list(targets)
    while targets:
        if not heap:
            out.append(np.array([t for t, k in zip(T, alive) if k]))
            break
        c, a, b, sa, sb = heapq.heappop(heap)
        if gone[a] or gone[b] or stamp[a] != sa or stamp[b] != sb or b not in around(a):
            continue
        ma, mb = mirror[a], mirror[b]
        if not fits(a, b):
            continue
        pair = ma >= 0 and mb >= 0 and ma != a and not gone[ma] and not gone[mb] and ma != b
        fold(a, b)
        touched = [b]
        if pair and mb in around(ma) and fits(ma, mb):
            fold(ma, mb)
            touched.append(mb)
        for t in touched:
            for w in around(t):
                push(w, t)
                push(t, w)
        while targets and count <= targets[0]:
            out.append(np.array([t for t, k in zip(T, alive) if k]))
            targets.pop(0)
    return out
