import os, sys
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
OUT, TO, OLD = os.path.join(HERE, 'out'), os.path.join(HERE, '..'), os.path.join(HERE, '../../second')
PAPER, INK = (251, 250, 246), (25, 28, 30)
font = lambda size, bold=False: ImageFont.truetype(f'/usr/share/fonts/truetype/dejavu/DejaVuSans{"-Bold" if bold else ""}.ttf', size)
picture = lambda n: Image.open(os.path.join(OUT, n + '.png')).convert('RGB')
WHO = ['Sailor', 'Sailor', 'Fisher', 'Weaver', 'Cook', 'Grower', 'Old man', 'Old woman', 'Boy', 'Girl']


class Sheet:
    def __init__(s, wide, high, title, line):
        s.im = Image.new('RGB', (wide, high), PAPER)
        s.d = ImageDraw.Draw(s.im)
        s.d.text((14, 10), title, font=font(30, True), fill=INK)
        s.d.text((14, 50), line, font=font(18), fill=(90, 94, 98))

    def put(s, im, x, y, label=None, size=16):
        s.im.paste(im, (int(x), int(y)))
        if label:
            b = s.d.textbbox((0, 0), label, font=font(size))
            s.d.rectangle([x + 6, y + 6, x + b[2] + 18, y + b[3] + 14], fill=PAPER)
            s.d.text((x + 12, y + 9), label, font=font(size), fill=INK)

    def head(s, x, y, text, size=20):
        s.d.text((x, y), text, font=font(size, True), fill=INK)

    def save(s, name, most=660000):
        path, q = os.path.join(TO, name + '.jpg'), 93
        while True:
            s.im.save(path, quality=q, subsampling=0 if q > 86 else 2, optimize=True)
            if os.path.getsize(path) < most:
                break
            q -= 2
        print(name, s.im.size, q, os.path.getsize(path))


def fit(im, wide):
    return im.resize((wide, round(im.size[1] * wide / im.size[0])), Image.LANCZOS)


def strengths():
    s = Sheet(1800, 1322, 'How far from G towards D', 'The same man and woman cut at three strengths. The middle one, half way, is chosen and is used in every other picture.')
    for i, (k, t) in enumerate((('third', 'A third of the way'), ('half', 'HALF WAY: CHOSEN'), ('two', 'Two thirds of the way'))):
        x, w = 226 + i * 452, 446
        s.put(fit(picture(f'strength_{k}_face'), w), x, 84, t, 18)
        s.put(fit(picture(f'strength_{k}_full'), w), x, 84 + 308)
        s.put(fit(picture(f'strength_{k}_back'), w), x, 84 + 308 + 466)
    for x, name, t in ((0, 'g-sturdy-sailor', 'G, as before'), (1582, 'd-faceted', 'D, as before')):
        o = Image.open(os.path.join(OLD, name + '.jpg')).convert('RGB')
        for j, (fx, bx) in enumerate(((0, 40), (904, 945))):
            s.put(fit(o.crop((fx + 30, 850, fx + 430, 1250)), 218), x, 84 + j * 224, t if j == 0 else None)
            s.put(fit(o.crop((bx, 96, bx + 236, 790)), 109), x + j * 109, 84 + 454)
    s.save('strengths')


def family():
    s = Sheet(1500, 84 + 646 * 2 + 400, 'The family', 'One body, the same points and the same bones for all ten. The rule is 1.8 m, a band each 10 cm.')
    s.put(picture('family_0'), 0, 84, 'Sailor, sailor, fisher, weaver, cook')
    s.put(picture('family_1'), 0, 84 + 646, 'Grower, old man, old woman, boy, girl')
    s.put(picture('family_back'), 0, 84 + 1292, 'All ten from behind')
    s.save('family')


def faces():
    s = Sheet(1700, 84 + 4 * 366 + 12, 'Faces at rest and smiling', 'Each face is the same few points moved by eight numbers and an age.')
    for i in range(10):
        for j, k in enumerate('rs'):
            s.put(fit(picture(f'face_{i}{k}'), 337), (i % 5) * 341, 84 + (i // 5) * 738 + j * 366, WHO[i] + (', smiling' if j else ''))
    s.save('faces')


def poses():
    s = Sheet(1800, 84 + 660 + 584 + 380, 'Poses', 'All held by the bones alone, as the game would hold them: no pose has shapes of its own.')
    for i, (k, t) in enumerate((('oar', 'Gripping an oar'), ('haul', 'Hauling a rope'), ('coconut', 'A coconut in one hand'))):
        s.put(fit(picture('pose_' + k), 598), i * 601, 84, t)
    for i, (k, t) in enumerate((('sit', 'Sitting on a log'), ('wave', 'Waving'))):
        s.put(fit(picture('pose_' + k), 530), i * 533, 84 + 657, t)
    lie = picture('pose_lie')
    s.put(fit(lie, 734), 1066, 84 + 657, 'Lying down')
    for i, (k, t) in enumerate((('oar', 'Fingers closed on the oar (5.5 cm)'), ('rope', 'On a rope (3.2 cm)'), ('elbow', 'The elbow'), ('knee', 'The knee'))):
        s.put(fit(picture('near_' + k), 448), i * 451, 84 + 657 + 584, t)
    s.save('poses')


def crew():
    s = Sheet(1804, 84 + 764 + 424 + 0, 'As a crew mate is seen', 'One picture point here is one on a 1920 x 1080 screen at the game\'s 60 degrees. At 40 m it is the far figure.')
    for i, (k, t) in enumerate((('nor', 'noon'), ('low', 'low sun'))):
        x = i * 904
        s.put(picture(f'crew_{k}4'), x, 84, '4 m, ' + t)
        s.put(picture(f'crew_{k}15'), x, 84 + 764, '15 m')
        s.put(picture(f'crew_{k}40'), x + 424, 84 + 764, '40 m')
        big = picture(f'crew_{k}40').crop((112, 60, 168, 105 + 60)).resize((188, 353), Image.NEAREST)
        s.put(big, x + 424 + 284, 84 + 764, '40 m, larger', 14)
    s.save('crew-mate')


def nearfar(counts='man 7,470 and 1,956 triangles, woman 7,326 and 1,614'):
    s = Sheet(1200, 84 + 620, 'Near and far', 'Near on the left, the far figure on the right.')
    s.put(picture('nearfar'), 0, 84)
    s.save('near-and-far')


def beside():
    s = Sheet(1600, 84 + 900, 'Beside the game\'s own hut and rocks', 'The hut and rocks are the game\'s own shapes, made by its code; the light, sand and plain paint here are Blender\'s.')
    s.put(picture('beside'), 0, 84)
    s.save('beside-the-hut')


def numbers():
    s = Sheet(1864, 84 + 30 + 2 * 254 + 40 + 2 * 406, 'Eight numbers make a face', 'Each number runs from -1 to 1. Top: one sailor, one number moved at a time, all the rest at 0.')
    for i, n in enumerate(('Jaw', 'Length', 'Full', 'Nose', 'Nostrils', 'Bridge', 'Brow', 'Lips')):
        for j in range(2):
            s.put(picture(f'number_{i}{j}'), i * 233, 84 + j * 254, f'{n} {"-1" if j == 0 else "+1"}')
    y = 84 + 2 * 254 + 8
    s.head(14, y, 'Ten strangers: numbers, age, build, skin, hair and beard drawn from a seed, nobody shaped by hand')
    for i in range(10):
        s.put(picture(f'stranger_{i}'), (i % 5) * 376, y + 34 + (i // 5) * 394)
    s.save('eight-numbers')


MOST = 880000


def crowd():
    for k, name, title, line in (('home', 'crowd', 'The crowd', 'Thirty people at one scale, from the far north at the left to the far south at the right, all in the clothes of home.'),
                                 ('own', 'crowd-where-they-live', 'The same thirty, dressed for where they live', 'Wool, boots and hoods in the north; the clothes of home in the middle; long robes, head cloths and sandals in the south. The sash and the crew\'s colour stay on all.')):
        im = picture('crowd_' + k)
        s = Sheet(im.size[0], 84 + im.size[1], title, line)
        s.put(im, 0, 84)
        s.save(name, MOST)


def rest():
    sys.path.insert(0, HERE)
    import crowd as K
    s = Sheet(6 * 384 - 4, 84 + 5 * 416 - 4, 'Every face at rest', 'From the far north, top left, to the far south, bottom right. One set of points for all thirty, moved by numbers.')
    for i, p in enumerate(K.crowd()):
        s.put(fit(picture(f'rest_{i}'), 380), i % 6 * 384, 84 + i // 6 * 416, p['trade'])
    s.save('crowd-faces', MOST)


def households():
    s = Sheet(1860, 84 + 3 * 560 - 10, 'Three households', 'Each child\'s numbers lie between the parents\', with a little of its own. Brothers and sisters get different shares.')
    who = [['Father', 'Mother', 'Daughter', 'Son'], ['Father', 'Mother', 'Son', 'Daughter'], ['Father', 'Mother', 'Her mother', 'Daughter', 'Son']]
    for k, names in enumerate(who):
        y = 84 + k * 560
        s.put(picture(f'home_{k}'), 0, y)
        w = 316
        for i, n in enumerate(names):
            im = fit(picture(f'home_{k}_{i}'), w).crop((0, 30, w, 30 + 258))
            young = n in ('Son', 'Daughter')
            across = sum((m in ('Son', 'Daughter')) == young for m in names[:i])
            s.put(im, 904 + across * 320, y + young * 262, n, 14)
    s.save('households', MOST)


def village():
    s = Sheet(2400, 84 + 2 * 562 - 4, 'The home village\'s twenty-four', 'By household and age as the game has them, made from a seed. Nobody here was shaped by hand.')
    names = ['A grower\'s family and a grandmother', 'A weaver and her mother', 'An old net-mender', 'A fisher\'s family', 'Two young fishers', 'The boatwright\'s family', 'An old couple', 'A family who fish the reef on foot']
    import crowd as K
    homes = K.village()
    for k in (0, 1):
        s.put(picture(f'village_{k}'), 0, 84 + k * 562)
        wide = [sum(.60 if p['age'] < 0 else .74 for p in h) for _, h in homes[k * 4:k * 4 + 4]]
        whole, x = sum(wide) + .9, 0
        scale = 520 / 2.24
        for j, w in enumerate(wide):
            at = 1200 + (x + w / 2 - whole / 2) * scale
            t = names[k * 4 + j]
            s.d.text((at - s.d.textlength(t, font=font(17)) / 2, 84 + k * 562 + 526), t, font=font(17), fill=INK)
            x += w + .30
    s.save('home-village', MOST)


def looks():
    s = Sheet(7 * 334 - 4, 84 + 4 * 359 - 4, 'Seven looks on four faces', 'Each is one shape that can be turned up from nothing to full, on every face alike.')
    for k in range(4):
        for i, n in enumerate(['At rest', 'Smiling', 'Laughing', 'Eyes shut', 'Worried', 'Surprised', 'Straining']):
            s.put(picture(f'look_{k}_{i}'), i * 334, 84 + k * 359, n if k == 0 else None)
    s.save('looks', MOST)


def deck():
    s = Sheet(2404, 84 + 844 + 840, 'On the raft and beside the hut', 'Four in the shorter hat, tipped back, so the face is lit at noon. The hut and rock are the game\'s own shapes; the light, sea and sand are Blender\'s.')
    s.put(picture('deck_nor'), 0, 84, 'Noon')
    s.put(picture('deck_low'), 1204, 84, 'Low sun')
    s.put(picture('by_the_hut'), 452, 84 + 844, 'Beside the hut')
    s.save('on-the-raft', MOST)


def places():
    s = Sheet(10 * 180 + 0, 84 + 5 * 226, 'One setting: how mixed a place is', 'Ten people each, drawn from a seed by how far north the place lies and by one number from 0 to 1.')
    for k, n in enumerate(['A far northern village, 0.05', 'A far southern village, 0.05', 'A small island near home, 0.05', 'The home village, 0.85', 'A great port, 1']):
        y = 84 + k * 226
        s.d.text((14, y + 4), n, font=font(17, True), fill=INK)
        for i in range(10):
            s.put(fit(picture(f'place_{k}_{i}'), 178), i * 180, y + 30)
    s.save('places', MOST)


for a in sys.argv[1:] or ['strengths', 'family', 'faces', 'poses', 'crew', 'nearfar', 'beside', 'numbers', 'crowd', 'rest', 'households', 'village', 'looks', 'deck', 'places']:
    globals()[a]()
