# Packs the page's own gzipped parts tighter (zopfli: the same bytes come out, only the packing is slower), so that the page keeps under its size. What was packed once is kept in build/. Usage: python3 tools/above-page/tighter.py <page's folder> (needs: pip install zopfli)
import base64
import glob
import gzip
import hashlib
import json
import os
import re
import sys
from concurrent.futures import ProcessPoolExecutor

import zopfli.gzip

HERE = os.path.dirname(os.path.abspath(__file__))
KEPT = os.path.join(HERE, 'build')
MOST = 930000


def numbered(folder, stem):
    found = [f for f in glob.glob(os.path.join(folder, f'{stem}*.json')) if re.fullmatch(rf'{stem}\d+\.json', os.path.basename(f))]
    return sorted(found, key=lambda f: int(re.search(r'(\d+)\.json$', f)[1]))


def tight(files):
    packed = base64.b64decode(''.join(json.load(open(f)) for f in files))
    kept = os.path.join(KEPT, hashlib.sha256(packed).hexdigest()[:24] + '.gz')
    if not os.path.exists(kept):
        plain = gzip.decompress(packed)
        made = zopfli.gzip.compress(plain, numiterations=4)
        if gzip.decompress(made) != plain:
            raise SystemExit(f'{files[0]} came out another way')
        open(kept, 'wb').write(min(made, packed, key=len))
    text = base64.b64encode(open(kept, 'rb').read()).decode()
    parts = [text[i:i + MOST] for i in range(0, len(text), MOST)]
    if len(parts) > len(files):
        raise SystemExit(f'{files[0]} grew')
    parts += [''] * (len(files) - len(parts))
    for f, part in zip(files, parts):
        json.dump(part, open(f, 'w'))
    return len(packed) - os.path.getsize(kept)


if __name__ == '__main__':
    out = sys.argv[1]
    os.makedirs(KEPT, exist_ok=True)
    sets = [numbered(os.path.join(out, d), s) for d in ('the-way-up', 'peak-hanging', 'peak-crown', 'people', 'people/peak') for s in ('', 'later-')]
    with ProcessPoolExecutor(4) as pool:
        saved = sum(pool.map(tight, [s for s in sets if s]))
    print(f'above-page: {saved * 4 / 3 / 1e6:.2f} MB saved by packing tighter')
