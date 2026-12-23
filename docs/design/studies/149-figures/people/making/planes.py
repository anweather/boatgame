import heapq, numpy as np


def face_normals(V, F):
    n = np.cross(V[F[:, 1]] - V[F[:, 0]], V[F[:, 2]] - V[F[:, 0]])
    return n


def group(V, F, C, degrees, limit=None):
    n = face_normals(V, F)
    m = len(F)
    total = n.copy()
    unit = n / np.maximum(np.linalg.norm(n, axis=1), 1e-12)[:, None]
    members = {i: [i] for i in range(m)}
    near = [set() for _ in range(m)]
    seen = {}
    for i, f in enumerate(F):
        for a, b in ((f[0], f[1]), (f[1], f[2]), (f[2], f[0])):
            seen.setdefault((min(a, b), max(a, b)), []).append(i)
    for fs in seen.values():
        for i in fs:
            for j in fs:
                if i != j and np.abs(C[i] - C[j]).max() < .06:
                    near[i].add(j)
    stamp = [0] * m
    cos = np.cos(np.radians(degrees))
    wide = np.cos(np.radians(limit or degrees * 1.25))
    heap = []
    size = lambda v: np.sqrt(v @ v)

    def push(i, j):
        d = total[i] @ total[j] / max(size(total[i]) * size(total[j]), 1e-15)
        if d > cos:
            a, b = size(total[i]), size(total[j])
            heapq.heappush(heap, ((1 - d) * (a * b / (a + b)) ** .5, min(i, j), max(i, j), stamp[min(i, j)], stamp[max(i, j)]))

    for i in range(m):
        for j in near[i]:
            if i < j:
                push(i, j)
    while heap:
        _, i, j, si, sj = heapq.heappop(heap)
        if i not in members or j not in members or stamp[i] != si or stamp[j] != sj:
            continue
        s = total[i] + total[j]
        u = s / size(s)
        both = members[i] + members[j]
        if (unit[both] @ u).min() < wide:
            continue
        total[i] = s
        members[i] = both
        del members[j]
        stamp[i] += 1
        near[i] |= near[j]
        near[i] -= {i, j}
        for k in near[j]:
            if k != i:
                near[k].discard(j)
                near[k].add(i)
        for k in near[i]:
            push(i, k)
    out = np.zeros(m, int)
    for g, (_, fs) in enumerate(members.items()):
        out[fs] = g
    return out


def group_normals(V, F, g):
    n = face_normals(V, F)
    s = np.zeros((g.max() + 1, 3))
    np.add.at(s, g, n)
    own = n / np.maximum(np.linalg.norm(n, axis=1), 1e-12)[:, None]
    s = s / np.maximum(np.linalg.norm(s, axis=1), 1e-12)[:, None]
    r = s[g]
    bad = (r * own).sum(1) < .2
    r[bad] = own[bad]
    return r
