// The island survey's counting (T130): a made film with a patch that pops and holds over a drifting island and a glittering sea counts one pop where the patch is, and the frames the state says the island was not raised.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { here } from '../../lib/machine.mjs';
import { withSeconds } from './survey.mjs';

const dir = path.dirname(fileURLToPath(import.meta.url));

test('the films last the seconds asked', () => {
  assert.equal(withSeconds('a 12 survey:0 survey -45 60 humidity=0.2,film=20,drift=1 - -', 5), 'a 12 survey:0 survey -45 60 humidity=0.2,film=5,drift=1 - -');
});

test('one pop is counted where the patch changed, and none in the glitter', () => {
  const folder = mkdtempSync(path.join(os.tmpdir(), 'survey-'));
  try {
    const make = `
import os, random, sys
from PIL import Image, ImageDraw
random.seed(1)
film = os.path.join(sys.argv[1], 'a-film')
os.makedirs(film)
rows = ['frame,raised,built,shown,near,far,layers,madeLook,farShape,detail,raisedNear,notBuilt']
for k in range(60):
    im = Image.new('RGB', (640, 360), (40, 90, 140))
    d = ImageDraw.Draw(im)
    x = 100 + k // 2
    d.rectangle((x, 100, x + 250, 300), fill=(90, 140, 60))
    for i in range(150):
        px, py = random.randrange(0, 640), random.randrange(310, 360)
        d.rectangle((px, py, px + 15, py + 10), fill=(200, 220, 240))
    if k >= 30:
        d.rectangle((x + 50, 150, x + 100, 200), fill=(200, 180, 120))
    im.save(os.path.join(film, 'f%04d.jpg' % k), quality=92)
    rows.append(f"{k},{0 if k < 10 else 1},{0 if k < 10 else 1},1,1,0,1,1,{1 if k < 10 else 0},{1 if k < 10 else 2},1,0")
open(os.path.join(film, 'state.csv'), 'w').write('\\n'.join(rows) + '\\n')
`;
    writeFileSync(path.join(folder, 'make.py'), make);
    assert.equal(spawnSync(here.python, ['-I', path.join(folder, 'make.py'), folder]).status, 0);
    rmSync(path.join(folder, 'make.py'));
    const r = spawnSync(here.python, ['-I', path.join(dir, 'survey.py'), folder], { encoding: 'utf8' });
    assert.equal(r.status, 0, r.stderr);
    const [film] = JSON.parse(readFileSync(path.join(folder, 'survey.json'), 'utf8'));
    assert.equal(film.pops, 1);
    assert.equal(film.worst[0].at, 30);
    assert.ok(film.worst[0].box[0] > 0.2 && film.worst[0].box[2] < 0.4, JSON.stringify(film.worst[0].box));
    assert.equal(film.state.notRaised, 10);
    assert.equal(film.state.farShapeOnly, 10);
    assert.equal(film.state.notWhole, 10);
  } finally {
    rmSync(folder, { recursive: true, force: true });
  }
});
