import { test } from 'node:test';
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { copyFileSync, mkdtempSync } from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { here, noBuildHere } from '../../lib/machine.mjs';
import { verdict } from './ship-dry.mjs';

const own = path.dirname(fileURLToPath(import.meta.url));
const floor = path.join(own, 'fixtures', 'dry', 'floor.png');

const pool = "ImageDraw.Draw(a).ellipse((120, 70, 200, 120), fill=(38, 92, 110))";
const seams = (shift) => `[ImageDraw.Draw(a).line((x + ${shift}, 0, x + ${shift} + 20, a.size[1]), fill=(28, 24, 20), width=4) for x in range(10, a.size[0], 24)]`;

function judge(paint, again = null) {
  const take = mkdtempSync(path.join(os.tmpdir(), 'dry-'));
  copyFileSync(floor, path.join(take, 'dry-cabin-nosea.png'));
  const shot = (what, file) => `a = Image.open(${JSON.stringify(floor)}).convert('RGB')
${what ?? ''}
a.save(${JSON.stringify(path.join(take, file))})`;
  const code = `from PIL import Image, ImageDraw
${shot(paint, 'dry-cabin.png')}
${again === null ? '' : shot(again, 'dry-cabin-again.png')}`;
  const p = spawnSync(here.python, ['-c', code], { encoding: 'utf8' });
  assert.equal(p.status, 0, p.stderr);
  const r = spawnSync(here.python, [path.join(own, 'ship_dry.py'), take], { encoding: 'utf8' });
  assert.equal(r.status, 0, r.stderr);
  return verdict(JSON.parse(r.stdout));
}

test('the cabin floor as drawn and with the sea hidden alike: dry', { skip: noBuildHere }, () => {
  assert.equal(judge(null).pass, true);
});

test('sea painted on her floor still fails the dry guard (F31: the views were turned, not the rule loosened)', { skip: noBuildHere }, () => {
  const v = judge(pool);
  assert.equal(v.pass, false);
  assert.ok(v.most > 0.05, `the painted pool is ${v.most} of the view`);
});

test('sea that moves inside the cabin from one frame to the next fails the dry guard (B399: no frame drawn again hides it)', { skip: noBuildHere }, () => {
  const moved = "ImageDraw.Draw(a).ellipse((60, 40, 140, 90), fill=(38, 92, 110))";
  const v = judge(pool, moved);
  assert.equal(v.pass, false);
  assert.ok(v.most > 0.05, `the moving pool is ${v.most} of the view`);
});
