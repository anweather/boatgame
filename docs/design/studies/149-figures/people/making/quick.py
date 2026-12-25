# Draws people and things in a fraction of a second with quick.c, so that a film can be looked at, mended and drawn again within a minute.
import ctypes as ct, os, subprocess
import numpy as np
from PIL import Image
from geo import srgb, rot
from draw import Piece, group_normals

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, 'out')


class Look(ct.Structure):
    _fields_ = [('eye', ct.c_float * 3), ('at', ct.c_float * 3), ('half', ct.c_float), ('ortho', ct.c_float), ('sun', ct.c_float * 3), ('sunc', ct.c_float * 3), ('sky', ct.c_float * 3),
                ('ground', ct.c_float * 3), ('centre', ct.c_float * 3), ('radius', ct.c_float), ('floorz', ct.c_float), ('floorc', ct.c_float * 3), ('back', ct.c_float * 3), ('high', ct.c_float * 3),
                ('time', ct.c_float), ('haze', ct.c_float)] + [(n, ct.c_int) for n in ('w', 'h', 'ss', 'mode', 'skies', 'sunmap', 'skymap')]


def library():
    src, lib = os.path.join(HERE, 'quick.c'), os.path.join(OUT, 'quick.so')
    if not os.path.exists(lib) or os.path.getmtime(lib) < os.path.getmtime(src):
        own = f'{lib}.{os.getpid()}'
        subprocess.run(['gcc', '-O3', '-march=native', '-ffast-math', '-fopenmp', '-shared', '-fPIC', src, '-o', own, '-lm'], check=True)
        os.replace(own, lib)
    return ct.CDLL(lib)


LIB = library()
lin = lambda c: srgb(np.asarray(c, float))
LIGHT = {
    'studio': dict(mode=0, sun=(-.45, -.75, .75), sunc=np.array([1, .95, .86]) * .92, sky=lin((.72, .77, .82)) * .80, ground=np.array([.30, .30, .28]), floorc=lin((.72, .74, .71)), back=lin((.70, .745, .775)), high=lin((.70, .745, .775)), haze=.06),
    'noon': dict(mode=1, sun=(-.36, -.55, .80), sunc=np.array([1, .96, .88]) * 1.0, sky=lin((.70, .80, .90)) * .85, ground=np.array([.20, .26, .28]), floorc=lin((.13, .34, .42)), back=lin((.80, .87, .90)), high=lin((.36, .57, .80)), haze=.004),
    'low': dict(mode=1, sun=(-.80, -.45, .26), sunc=np.array([1, .66, .38]) * 1.15, sky=lin((.62, .66, .78)) * .62, ground=np.array([.13, .14, .17]), floorc=lin((.12, .24, .33)), back=lin((.92, .74, .58)), high=lin((.45, .54, .70)), haze=.006),
    'grey': dict(mode=1, sun=(-.3, -.4, .9), sunc=np.array([.95, .97, 1.]) * .42, sky=lin((.66, .72, .76)) * 1.10, ground=np.array([.14, .17, .18]), floorc=lin((.13, .23, .27)), back=lin((.58, .63, .66)), high=lin((.44, .50, .55)), haze=.012),
    'sand': dict(mode=0, sun=(-.50, -.52, .70), sunc=np.array([1, .92, .78]) * 1.02, sky=lin((.68, .78, .88)) * .78, ground=np.array([.36, .31, .23]), floorc=lin((.80, .72, .55)), back=lin((.80, .86, .88)), high=lin((.42, .62, .82)), haze=.010),
}


class Scene:
    def __init__(s, light='studio'):
        s.light, s.p, s.n, s.c = light, [], [], []

    def mesh(s, X, F, C, N=None, g=None, flat=False):
        T = X[F]
        if N is None:
            n = group_normals(X, F, g) if g is not None else np.cross(T[:, 1] - T[:, 0], T[:, 2] - T[:, 0])
            N = np.repeat(n[:, None], 3, 1)
        s.p.append(T)
        s.n.append(N)
        s.c.append(srgb(np.clip(C, 0, 1)))

    def piece(s, q, X=None):
        s.mesh(q.V if X is None else X, q.F, q.C, g=q.g)

    def items(s, items):
        for a, q, X, N in items:
            s.mesh(X, q.F, q.C, N)

    def mark(s):
        return len(s.p)

    def back_to(s, m):
        del s.p[m:], s.n[m:], s.c[m:]

    def shot(s, eye, at, size, fov=30, ortho=0, centre=None, radius=None, time=0., ss=2, skies=40, sunmap=1536, skymap=320, **over):
        P, N, C = np.concatenate(s.p).astype('f4'), np.concatenate(s.n).astype('f4'), np.concatenate(s.c).astype('f4')
        if centre is None:
            lo, hi = P.reshape(-1, 3).min(0), P.reshape(-1, 3).max(0)
            centre, radius = (lo + hi) / 2, np.linalg.norm(hi - lo) / 2 + .05
        k = dict(LIGHT[s.light], **over)
        L = Look(half=np.tan(np.radians(fov) / 2), ortho=ortho / 2, radius=radius, floorz=k.pop('floorz', 0.), time=time, haze=k.pop('haze'), w=size[0], h=size[1], ss=ss, mode=k.pop('mode'), skies=skies, sunmap=sunmap, skymap=skymap)
        for name, v in dict(k, eye=eye, at=at, centre=centre).items():
            setattr(L, name, (ct.c_float * 3)(*[float(x) for x in v]))
        out = np.zeros((size[1], size[0], 3), np.uint8)
        f = lambda a: np.ascontiguousarray(a).ctypes.data_as(ct.POINTER(ct.c_float))
        P, N, C = P.reshape(-1), N.reshape(-1), C.reshape(-1)
        LIB.draw(ct.byref(L), len(P) // 9, f(P), f(N), f(C), out.ctypes.data_as(ct.POINTER(ct.c_ubyte)))
        return Image.fromarray(out)
