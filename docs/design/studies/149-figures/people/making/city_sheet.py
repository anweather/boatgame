# The sheets of the great cities' people (#562): twelve of a city at 3 m, today's above the new, laid by core/PeoplePosed (`city-sheet`) from the game's own files and drawn by quick.py. `python3 city_sheet.py <out folder> <city>[:<how>,<how>] ...`; how is today, now, middle, less, far, rain, wind, work or rainwork; a town's key (fjord-town) takes today and now; `city_sheet.py faces <out folder> <city>` is a strip of two who talk. The castle's today is a copy of its folder as it was, CASTLE_WAS.
import os, subprocess, sys, tempfile
import numpy as np
from PIL import Image, ImageDraw
import folk, quick as Q
from PIL import ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
DLL = os.path.join(HERE, '../../../../../../core/PeoplePosed/bin/Release/net8.0/peopleposed.dll')
CASTLE = os.path.join(HERE, '../../../../../../unity/Assets/Resources/CastleFolk')
SIZE = (1800, 760)
NAMES = dict(salt='The white grid', bone='The bone city', rookery='The cliff city of the birds', hulks='The city of lashed hulks', chalk='The chalk city', cone='The terraced cone', giant="The giant's back", stilt='The stilt city', cap='The town in the caps', castle='The castle town', peak='The city above the clouds', hollow='The town in the cave', fjord='The fjord town', home='Home', **{'fjord-town': 'The fjord town', 'peak-hanging': 'The city above the clouds, the hanging side', 'peak-crown': 'The city above the clouds, the crown', 'salt-quarter': 'The salt quarter', 'chalk-quarter': 'The chalk quarter', 'bone-landing': 'The bone landing', 'cone-landing': 'The cone landing', 'giant-landing': "The giant's landing", 'cap-landing': 'The landing in the caps'})
SAYS = dict(today='today', now='new', middle='new, as drawn from 5 to 13 m', less='new, as drawn from 13 to 45 m', far='new, as drawn past 45 m', rain='new, in the rain', wind='new, in wind and cold', work='new, at their work', rainwork='new, at their work in the rain', rainless='new, in the rain, as drawn from 13 to 45 m')


def read(path):
    d = open(path, 'rb').read()
    n = int.from_bytes(d[:4], 'little')
    a = np.frombuffer(d, np.dtype([('v', '<f4', 6), ('c', 'u1', 4)]), n, 4)
    turn = lambda v: np.stack([-v[:, 0], -v[:, 2], v[:, 1]], 1)
    return turn(a['v'][:, :3]).reshape(-1, 3, 3), turn(a['v'][:, 3:]).reshape(-1, 3, 3), a['c'][::3, :3] / 255.


def drawn(city, how, folder, size=SIZE, eye=(0, 4.2, 1.62), at=(0, 0, 1.02), fov=33):
    path = os.path.join(folder, f'{city}-{how}.bin')
    asked = ['castle-sheet', CASTLE, path, how] if city == 'castle' and how in ('far', 'less') else ['castle-sheet', CASTLE if how == 'now' else os.environ['CASTLE_WAS'], path] if city == 'castle' else ['town-sheet', city, how, path] if '-' in city else ['city-sheet', city, how, path]
    said = subprocess.run(['dotnet', DLL, *asked], check=True, capture_output=True, text=True).stdout
    T, N, C = read(path)
    s = Q.Scene('sand')
    s.p.append(T)
    s.n.append(N)
    s.c.append(Q.srgb(C))
    for x0, x1, y0, y1, z in ((-9, 9, -.6, 9, 0), (-9, 9, -6, -.6, .42)):
        s.mesh(np.array([(x0, y0, z), (x1, y0, z), (x1, y1, z), (x0, y1, z)], float), np.array([(0, 1, 2), (0, 2, 3)]), np.array([(.66, .6, .5)] * 2), flat=True)
    s.mesh(np.array([(-9, -.6, 0), (-9, -.6, .42), (9, -.6, .42), (9, -.6, 0)], float), np.array([(0, 1, 2), (0, 2, 3)]), np.array([(.5, .46, .4)] * 2), flat=True)
    return s.shot(eye, at, size, fov=fov, centre=(0, 0, .9), radius=5, sunmap=3000, sun=(.55, .62, .66)), said


if __name__ == '__main__':
    out, *wanted = sys.argv[1:]
    if out == 'faces':
        out, city = wanted
        with tempfile.TemporaryDirectory() as folder:
            frames = [drawn(city, f'face{k}', folder, (440, 400), (0, 1.35, 1.58), (0, 0, 1.55), 34)[0] for k in range(8)]
        strip = Image.new('RGB', (4 * 440, 2 * 400 + 34), (30, 30, 30))
        for k, p in enumerate(frames):
            strip.paste(p, (k % 4 * 440, k // 4 * 400 + 34))
        ImageDraw.Draw(strip).text((14, 5), f'{NAMES[city]}, new: one talks and one listens, 0.12 s from picture to picture. Test bench, not the game.', font=ImageFont.load_default(20), fill=(235, 235, 225))
        strip.save(os.path.join(out, f'talking-{city}.jpg'), quality=88)
        raise SystemExit
    os.makedirs(out, exist_ok=True)
    with tempfile.TemporaryDirectory() as folder:
        for w in wanted:
            city, _, hows = w.partition(':')
            hows = hows.split(',') if hows else ['today', 'now']
            sheet = Image.new('RGB', (SIZE[0], (SIZE[1] + 34) * len(hows)), (30, 30, 30))
            for i, how in enumerate(hows):
                p, said = drawn(city, how, folder, **(dict(eye=(0, 30, 1.7), at=(0, 0, 1.15), fov=4.9) if os.environ.get('FROM30') else {}))
                print(said, end='')
                sheet.paste(p, (0, i * (SIZE[1] + 34) + 34))
                ImageDraw.Draw(sheet).text((14, i * (SIZE[1] + 34) + 5), f'{NAMES[city]}, {SAYS[how] if not os.environ.get('FROM30') else ('today' if how == 'far' else 'new') + ', from 30 m, magnified'}: {said.strip().splitlines()[-1].split(": ")[1]}. Test bench, not the game.', font=ImageFont.load_default(20), fill=(235, 235, 225))
            sheet.save(os.path.join(out, f'{city}.jpg'), quality=88)
