# People as they were drawn and as they are drawn now, and eight times their difference, side by side (#607): `python3 pictures.py <folder that people-pictured of core/Islands filled> <out folder>`; drawn by the people's own quick.py (docs/design/studies/149-figures/people/making). Prints how many pixels differ and by how much at most.
import os, sys
from types import SimpleNamespace
import numpy as np
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.append(os.path.join(HERE, '../../docs/design/studies/149-figures/people/making'))
srgb = lambda c: np.where(np.asarray(c) <= .04045, np.asarray(c) / 12.92, ((np.asarray(c) + .055) / 1.055) ** 2.4)
sys.modules['geo'], sys.modules['draw'] = SimpleNamespace(srgb=srgb, rot=None), SimpleNamespace(Piece=None, group_normals=None)
import quick as Q

SIZE = (900, 620)
SAYS = {'supper': 'A village at its supper, from the fire', 'supper-11': 'the same from 11 m', 'supper-25': 'from 25 m', 'supper-60': 'from 60 m', 'eaves': 'In the rain, 45 seconds since the first drop', 'city': "A great city's market at noon"}
turn = lambda v: np.array([-v[0], -v[2], v[1]])


def read(path):
    d = open(path, 'rb').read()
    a = np.frombuffer(d, np.dtype([('v', '<f4', 6), ('c', 'u1', 4)]), int.from_bytes(d[:4], 'little'), 4)
    laid = lambda v: np.stack([-v[:, 0], -v[:, 2], v[:, 1]], 1).reshape(-1, 3, 3)
    return laid(a['v'][:, :3]), laid(a['v'][:, 3:]), a['c'][::3, :3] / 255.


def drawn(path, eye, fov, sun):
    T, N, C = read(path)
    s = Q.Scene('sand')
    s.p.append(T)
    s.n.append(N)
    s.c.append(Q.srgb(C))
    low = -1.0
    s.mesh(np.array([(-90, -90, low), (90, -90, low), (90, 90, low), (-90, 90, low)], float), np.array([(0, 1, 2), (0, 2, 3)]), np.array([(.66, .6, .5)] * 2), flat=True)
    return np.asarray(s.shot(tuple(turn(eye)), (0, 0, 0), SIZE, fov=fov, centre=(0, 0, 0), radius=9, sunmap=3000, sun=tuple(turn(sun))).convert('RGB')).astype(int)


folder, out = sys.argv[1:3]
os.makedirs(out, exist_ok=True)
font = ImageFont.load_default(20)
for line in open(os.path.join(folder, 'views.txt')):
    name, *n = line.split()
    n = [float(v) for v in n]
    was, now = (drawn(os.path.join(folder, f'{name}.{k}'), n[:3], n[3], n[4:7]) for k in ('before', 'now'))
    off = np.abs(was - now)
    sheet = Image.new('RGB', (SIZE[0] * 3 + 20, SIZE[1] + 40), 'white')
    pen = ImageDraw.Draw(sheet)
    for k, (a, says) in enumerate(((was, 'before'), (now, 'now'), (np.minimum(off * 8, 255), 'their difference, eight times'))):
        sheet.paste(Image.fromarray(a.astype('uint8')), (k * (SIZE[0] + 10), 40))
        pen.text((k * (SIZE[0] + 10) + 8, 8), f'{SAYS.get(name, name)}: {says}' if k == 0 else says, 'black', font=font)
    sheet.save(os.path.join(out, f'{name}.jpg'), quality=88)
    print(f'{name}: {(off.max(2) > 2).sum()} of {off.shape[0] * off.shape[1]} pixels differ by more than 2 of 255, at most by {off.max()}')
