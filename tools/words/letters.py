# Makes each people's lettering from the open fonts named in faces.json: one bold weight, only the letters anybody says, renamed as the licence asks; for the page as page/letters-<people>.json (the font in base64, its licence with it) and, given --game, as <folder>/<people>.ttf. Usage: python3 tools/words/letters.py <a clone of github.com/google/fonts> [--game unity/Assets/Boat/Resources/Lettering]. Needs fonttools and brotli.
import base64, io, json, os, subprocess, sys
from fontTools import subset
from fontTools.ttLib import TTFont
from fontTools.varLib import instancer

here = os.path.dirname(os.path.abspath(__file__))
page = os.path.join(here, '..', 'walk-page', 'page')
said = ''.join(chr(c) for c in range(0x20, 0x7F)) + '\u2018\u2019\u201c\u201d\u2013\u2014\u2026\u00e9'


def shown(clone, path):
    return subprocess.run(['git', '-C', clone, 'show', f'HEAD:ofl/{path}'], capture_output=True, check=True).stdout


def made(clone, people, face):
    font = TTFont(io.BytesIO(shown(clone, face['file'])), recalcTimestamp=False)
    if 'fvar' in font:
        font = instancer.instantiateVariableFont(font, {'wght': face['weight']})
    options = subset.Options(drop_tables=['Silt', 'Silf', 'Glat', 'Gloc', 'Feat', 'Sill', 'FFTM', 'DSIG'], layout_features=['kern', 'lnum'], hinting=False, name_IDs=[0, 1, 2, 3, 4, 5, 6, 13, 14], notdef_outline=True)
    cut = subset.Subsetter(options)
    cut.populate(text=said)
    cut.subset(font)
    name = f'Boat {people.capitalize()}'
    for i, text in {1: name, 2: 'Regular', 3: f'{name} 1', 4: name, 6: name.replace(' ', '')}.items():
        font['name'].setName(text, i, 3, 1, 0x409)
        if font['name'].getName(i, 1, 0, 0):
            font['name'].setName(text, i, 1, 0, 0)
    return name, font


def main():
    args = sys.argv[1:]
    game = args.pop(args.index('--game') + 1) if '--game' in args else None
    clone = args[0]
    with open(os.path.join(here, 'faces.json')) as f:
        faces = json.load(f)
    credits = ['# Whose letters these are', '', 'Each is under the SIL Open Font License 1.1, whose text stands beside it. Each was cut down to one weight and the letters', 'anybody says, and renamed, by `tools/words/letters.py`; the fonts themselves are at github.com/google/fonts.', '', '| People | Made from | By |', '|---|---|---|']
    folder = os.path.join(here, 'licences')
    os.makedirs(folder, exist_ok=True)
    if game:
        os.makedirs(game, exist_ok=True)
    for people, face in faces.items():
        name, font = made(clone, people, face)
        licence = '\n'.join(l.rstrip() for l in shown(clone, os.path.dirname(face['file']) + '/OFL.txt').decode('utf8').splitlines()) + '\n'
        by = licence.split('\n')[0]
        credits.append(f"| {people} | {face['font']} | {by} |")
        high, em = font['glyf'][font.getBestCmap()[ord('H')]].yMax, font['head'].unitsPerEm
        for at in [folder] + ([game] if game and people != 'fjord' else []):
            with open(os.path.join(at, f'{people}-OFL.txt'), 'w', newline='\n') as f:
                f.write(licence)
        if game and people != 'fjord':
            font.flavor = None
            font.save(os.path.join(game, f'{people}.ttf'))
        font.flavor = 'woff2'
        out = io.BytesIO()
        font.save(out)
        with open(os.path.join(page, f'letters-{people}.json'), 'w', newline='\n') as f:
            json.dump({'name': name, 'high': round(high / em, 4), 'licence': licence, 'font': base64.b64encode(out.getvalue()).decode()}, f)
        print(f'letters: {people}: {face["font"]}, {len(out.getvalue())} bytes, a capital {high / em:.3f} of the size')
    for at in [here] + ([game] if game else []):
        with open(os.path.join(at, 'CREDITS.md'), 'w', newline='\n') as f:
            f.write('\n'.join(credits) + '\n')


main()
