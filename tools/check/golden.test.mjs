import { test } from 'node:test';
import assert from 'node:assert/strict';
import path from 'node:path';
import { mkdtempSync, readFileSync, rmSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import { tmpdir } from 'node:os';
import { fileURLToPath } from 'node:url';
import { compareFolders, horizonShare, judged, nearBox, limits, looseOf, tampered, untaken, sayResult, goldenFolder, together, rails } from './golden.mjs';
import { python as pythonHere } from '../lib/machine.mjs';

test('the golden views: where the horizon falls, the regions judged, the places and ways read', () => {
  assert.equal(horizonShare(0, 60), 0.5);
  assert.ok(horizonShare(10, 60) > 0.6);
  assert.ok(horizonShare(-40, 60) < 0);
  assert.deepEqual(nearBox('0.4,0.3,0.6,1'), [0.4, 0.3, 0.6, 1]);
  assert.equal(nearBox('-'), null);
  assert.equal(judged({ name: 'a', regions: { sky: { mean: 1, p95: 3 } } }).pass, true);
  const moved = judged({ name: 'a', regions: { sky: { mean: limits.mean + 1, p95: 3 }, below: { mean: 1, p95: limits.p95 + 1 } } });
  assert.deepEqual(moved.moved, ['sky', 'below']);
  assert.equal(moved.pass, true, 'moved past its limits is a note, not a failure (T159)');
  assert.equal(judged({ name: 'a', missing: 'golden' }).pass, true);
  assert.equal(judged({ name: 'a', missing: 'golden' }).unapproved, true);
  assert.equal(judged({ name: 'a', missing: 'taken' }).pass, false);
  assert.equal(tampered('a 12 sea:300,2 out 0 60 - - -', 'fog'), 'a 12 sea:300,2 out 0 60 fog=0.5 - -');
  assert.equal(tampered('a 12 sea:300,2 out 0 60 wind=4 - -', 'fog'), 'a 12 sea:300,2 out 0 60 wind=4,fog=0.5 - -');
  assert.equal(tampered('a 12 sea:300,2 out 0 60 fog=0.6 - -', 'fog'), 'a 12 sea:300,2 out 0 60 fog=0.6 - -');
  assert.equal(tampered('# a 12', 'fog'), '# a 12');
});

test("a view's own looseness read from its weather", () => {
  assert.equal(looseOf('wind=4,loose=1.6'), 1.6);
  assert.equal(looseOf('-'), 1);
  assert.equal(judged({ name: 'a', regions: { below: { mean: 1, p95: limits.p95 * 1.5 } } }, 1.6).pass, true);
});

test('a view in the views file with no picture taken fails the compare, named, approved or not (T59)', () => {
  const missing = untaken([{ name: 'dock-noon' }, { name: 'hill-dusk' }], (n) => n === 'dock-noon');
  assert.deepEqual(missing, [{ name: 'hill-dusk', missing: 'taken' }]);
  const r = judged(missing[0]);
  assert.equal(r.pass, false);
  assert.match(sayResult(r), /^NOT TAKEN hill-dusk/);
});

test('each machine compares against its own approved set: the Mac docs/golden/mac/, the PC docs/golden/ (T148)', () => {
  assert.equal(path.relative('/repo', goldenFolder('/repo', 'darwin')), path.join('docs', 'golden', 'mac'));
  assert.equal(path.relative('/repo', goldenFolder('/repo', 'win32')), path.join('docs', 'golden'));
});

const fixture = (name) => JSON.parse(readFileSync(new URL(`./fixtures/golden/${name}.json`, import.meta.url), 'utf8'));
const judgedTake = (rows) => together(rows.map((r) => judged({ name: r.name, regions: r.regions }, r.loose)));

test('the tamper takes of 2026-11-22: the fog bank over every view is off the rails, the palm moved 4 m only moved (T159)', () => {
  const fog = judgedTake(fixture('fog'));
  const off = fog.filter((r) => !r.pass);
  assert.ok(off.length >= 20, `fog: ${off.length} views off the rails`);
  assert.match(sayResult(off[0]), /^OFF THE RAILS .*at once/);
  const palm = judgedTake(fixture('palm'));
  assert.ok(palm.every((r) => r.pass), `palm: ${palm.filter((r) => !r.pass).map((r) => r.name).join(', ')} off the rails`);
  const moved = palm.filter((r) => r.moved.length).map((r) => r.name);
  assert.ok(moved.includes('palm-noon') && moved.includes('palm-sunset'), `palm moved: ${moved.join(', ')}`);
  assert.match(sayResult(palm.find((r) => r.name === 'palm-noon')), /^MOVED palm-noon/);
});

test('a region as light as approved whose fine shade is gone has moved, and is named coarser', () => {
  const lost = judged({ name: 'palm-noon', regions: { below: { mean: 1.8, p95: 7, fine: [10.21, 9.75] }, sky: { mean: 1, p95: 3, fine: [14, 14.3] } } });
  assert.equal(lost.pass, true);
  assert.deepEqual(lost.moved, ['below coarser, its fine detail 10.2 to 9.8']);
  assert.match(sayResult(lost), /^MOVED palm-noon: .*\(moved: below coarser, its fine detail 10\.2 to 9\.8\)$/);
  const steady = { below: { mean: 1.8, p95: 7, fine: [10.21, 10.0] } }, flat = { sky: { mean: 1, p95: 3, fine: [limits.grained - 0.1, 1] } };
  assert.deepEqual(judged({ name: 'palm-noon', regions: steady }).moved, []);
  assert.deepEqual(judged({ name: 'dock-night', regions: flat }).moved, [], 'a region with hardly any detail cannot lose it');
  assert.deepEqual(judged({ name: 'raft-deck-sail', regions: { below: { mean: 1, p95: 3, fine: [10, 9.3] } } }, 2.5).moved, [], "a view's looseness widens this limit too");
});

test('an approved picture with its shade softened passes by its light and is told by its fineness', (t) => {
  const approved = new URL('../../docs/golden/mac/palm-noon.jpg', import.meta.url), folder = mkdtempSync(path.join(tmpdir(), 'golden-fine-'));
  const python = (code, ...args) => spawnSync(pythonHere, ['-c', code, ...args], { encoding: 'utf8' });
  if (python('import PIL').status !== 0) return t.skip('no PIL here');
  try {
    const softened = python('import sys\nfrom PIL import Image, ImageFilter\na = Image.open(sys.argv[1]).convert("RGB")\ntop = a.height * 3 // 5\nlow = a.crop((0, top, a.width, a.height))\na.paste(Image.blend(low, low.filter(ImageFilter.GaussianBlur(3)), 0.12), (0, top))\na.save(sys.argv[2], quality=92)', fileURLToPath(approved), path.join(folder, 'palm-noon.jpg'));
    assert.equal(softened.status, 0, softened.stderr);
    const [view] = compareFolders(folder, path.join(folder, 'compare'), path.dirname(fileURLToPath(approved))).filter((r) => r.name === 'palm-noon');
    assert.ok(view.regions.below.mean < limits.mean && view.regions.below.p95 < limits.p95, JSON.stringify(view.regions.below));
    assert.match(view.moved.join(), /^below coarser/);
  } finally {
    rmSync(folder, { recursive: true, force: true });
  }
});

test('a view gone black or blank, or a region far past its limits, is off the rails alone (T159)', () => {
  const black = judged({ name: 'dock-noon', regions: { sky: { mean: 30, p95: 40, light: [[70, 8], [5, 1]] } } });
  assert.equal(black.pass, false);
  assert.deepEqual(black.rails, ['sky gone black']);
  const blank = judged({ name: 'dock-noon', regions: { below: { mean: 9, p95: 20, light: [[50, 12], [52, 1]] } } });
  assert.deepEqual(blank.rails, ['below gone blank']);
  const far = judged({ name: 'dock-noon', regions: { horizon: { mean: limits.mean * rails.far + 1, p95: 80 } } });
  assert.deepEqual(far.rails, ['horizon far past its limits']);
  const night = judged({ name: 'dock-night', regions: { sky: { mean: 1, p95: 3, light: [[3, 1], [0.5, 0.2]] } } });
  assert.equal(night.pass, true, 'a night sky, dark and flat already, is neither');
  const one = together([judged({ name: 'a', regions: { sky: { mean: 9, p95: 20 } } }), ...['b', 'c', 'd'].map((n) => judged({ name: n, regions: { sky: { mean: 1, p95: 2 } } }))]);
  assert.ok(one.every((r) => r.pass), 'one moved of four is a note');
});
