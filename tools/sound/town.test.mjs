// A town's sounds as the walk page hears them, with no browser: the same twice, never over twelve, silence where the list says so, the page's copy the game's own, each clip whole in one part under 1 MB, and the places of the sounds on the town's own plan.
import assert from 'node:assert/strict';
import { readFileSync, readdirSync, statSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { TownHearing$ } from '../walk-page/page/rules.js';
import { fall, heard, hourOf, shareAt, strokesOf, underfoot } from '../walk-page/page/sound.js';

const root = resolve(dirname(fileURLToPath(import.meta.url)), '../..'), kept = join(root, 'unity/Assets/Resources/TownSound'), page = join(root, 'tools/walk-page/page'), read = (f) => JSON.parse(readFileSync(f, 'utf8'));
const town = read(join(kept, 'cap-landing.json')), { shape } = read(join(root, 'core/Tests.Sound/town-hearing.json'));
const market = [294, 9.4, 189], at = (ear, hour, clock = 40000) => heard(town, shape, ear, { clock, hour, wet: 0 });

test('the same place and moment sound the same, never more than twelve at once', () => {
  for (let i = 0; i < 80; i++) {
    const a = at(market, 18.6, 40000 + i);
    assert.deepEqual(a, at(market, 18.6, 40000 + i));
    assert.ok(a.length <= TownHearing$.Most);
  }
});

test('the town rests from noon to three, and by night nobody speaks or works', () => {
  const work = (hour) => Array.from({ length: 60 }, (_, i) => at([230, 4, 124], hour, 40000 + i)).flat().filter((h) => h.clip === 'adze').length;
  assert.ok(work(11) > 20 * Math.max(1, work(13.5)) || work(13.5) === 0);
  for (let i = 0; i < 60; i++) assert.ok(at(market, 2, 40000 + i).every((h) => !['market', 'voices', 'adze', 'inn', 'children', 'lanterns', 'quern'].includes(h.clip)));
});

test('a bridge is crossed at a walk, board after board, from one end to the other', () => {
  const i = town.sounds.findIndex((s) => s.paths), all = strokesOf(town, i, 0, 40000, 40600, { hour: 18.5, wet: 0 });
  const run = all.filter((s, k) => k && s.start - all[k - 1].start < 1);
  assert.ok(all.length > 60 && run.length > all.length * 0.85);
  assert.ok(all.every((s) => s.along >= 0 && s.along <= 1));
});

test('hours turn over midnight and the fall ends at its reach', () => {
  assert.equal(shareAt([[22, 0], [2, 1]], 0), 0.5);
  assert.equal(shareAt([[22, 0], [2, 1]], 12), 0.5);
  assert.equal(fall(2, 40, 40), 0);
  assert.equal(fall(2, 40, 1), 1);
  assert.ok(hourOf(0) < 12 && hourOf(1) > 18);
});

test('underfoot: sand at the shore, boards over the water, tuff on the street, moss off it', () => {
  assert.equal(underfoot(town, shape, [280, 1, 128], 0), 'sand');
  assert.equal(underfoot(town, shape, [300, 1.45, 108], 3), 'boards');
  assert.equal(underfoot(town, shape, [300, 5, 166], 0.02), 'tuff');
  assert.equal(underfoot(town, shape, [312, 9.5, 203], 0.02), 'moss');
});

test('the page carries the game\'s own sounds, in parts under 1 MB', () => {
  const { parts, ...copy } = read(join(page, 'sound-cap-landing.json')), names = [];
  assert.deepEqual(copy, town);
  for (let i = 0; i < parts; i++) {
    const f = join(page, `sound-cap-landing-${i}.json`);
    assert.ok(statSync(f).size < 1e6);
    for (const [name, text] of Object.entries(read(f))) {
      names.push(name);
      assert.ok(Buffer.from(text, 'base64').equals(readFileSync(join(kept, town.clips[name].file))), name);
    }
  }
  assert.deepEqual(names.sort(), Object.keys(town.clips).sort());
  assert.equal(readdirSync(page).filter((f) => /^sound-cap-landing-\d+\.json$/.test(f)).length, parts);
});
