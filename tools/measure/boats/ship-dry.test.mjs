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

function judge(paint) {
  const take = mkdtempSync(path.join(os.tmpdir(), 'dry-'));
  copyFileSync(floor, path.join(take, 'dry-cabin-nosea.png'));
  const code = `from PIL import Image, ImageDraw
a = Image.open(${JSON.stringify(floor)}).convert('RGB')
${paint ? "ImageDraw.Draw(a).ellipse((120, 70, 200, 120), fill=(38, 92, 110))" : ''}
a.save(${JSON.stringify(path.join(take, 'dry-cabin.png'))})`;
  const p = spawnSync(here.python, ['-c', code], { encoding: 'utf8' });
  assert.equal(p.status, 0, p.stderr);
  const r = spawnSync(here.python, [path.join(own, 'ship_dry.py'), take], { encoding: 'utf8' });
  assert.equal(r.status, 0, r.stderr);
  return verdict(JSON.parse(r.stdout));
}

test('the cabin floor as drawn and with the sea hidden alike: dry', { skip: noBuildHere }, () => {
  assert.equal(judge(false).pass, true);
});

test('sea painted on her floor still fails the dry guard (F31: the views were turned, not the rule loosened)', { skip: noBuildHere }, () => {
  const v = judge(true);
  assert.equal(v.pass, false);
  assert.ok(v.most > 0.05, `the painted pool is ${v.most} of the view`);
});
