// The listener's lists agree with the bench and the game (brief 221): every place has its words, every set enough recordings, every kind of sound a level the bench can keep; and, where the sound tools' Python is, the critic finds a hum, a loop and silence it is given and leaves live noise alone.
import assert from 'node:assert';
import { spawnSync } from 'node:child_process';
import { readFileSync } from 'node:fs';
import path from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { python } from './sound.mjs';

const here = path.dirname(fileURLToPath(import.meta.url)), root = path.resolve(here, '..', '..');
const read = (f) => readFileSync(path.join(root, f), 'utf8');
const ears = JSON.parse(read('docs/research/sound/ears.json'));

test('every place of the bench has words the listener knows it by', () => {
  const ids = [...read('tools/sound/Bench/Places.cs').matchAll(/new\(\) \{ id = "(\w+)"/g)].map((m) => m[1]);
  assert.equal(ids.length, 12);
  assert.deepEqual(Object.keys(ears.places).sort(), ids.sort());
});

test('every set of real recordings has a title, names and at least five clips, none in two sets', () => {
  const seen = new Set();
  for (const [name, s] of Object.entries(ears.sets)) {
    assert.ok(s.title && ears.tags[name]?.length, name);
    assert.ok(s.clips.length >= 5, name);
    for (const c of s.clips) assert.ok(!seen.has(c) && seen.add(c), `${name} ${c}`);
  }
  for (const names of Object.values(ears.ours)) for (const n of names) assert.ok(ears.sets[n], n);
});

test('each kind of sound the bench plays has a level the bench can keep', () => {
  const kept = [...read('unity/Assets/Boat/Scripts/Sound/EarLevels.cs').matchAll(/public const float (\w+) = [\d.]+f;/g)].map((m) => m[1]);
  const played = [...read('tools/sound/Bench/Hearing.cs').matchAll(/(?:Add|Strike)\([^;]*?"(Wind|Sea|Rain|Hull|Creak|Surf|Fire|Wood|Birds|Thunder)"/g)].map((m) => m[1]);
  assert.ok(new Set(played).size >= 9);
  for (const g of [...played, 'Town', 'Steps']) assert.ok(kept.includes(g), g);
});

test('the critic hears a hum, a loop and silence, and leaves live noise alone', { skip: !python() && 'no Python for the sound tools' }, () => {
  const said = spawnSync(python(), ['-c', `
import json, sys
sys.path.insert(0, sys.argv[1])
import numpy as np, critic
r = np.random.default_rng(1)
n = 20 * critic.RATE
t = np.arange(n) / critic.RATE
slow = np.interp(t, np.arange(30) * 0.7, r.uniform(0.4, 1.0, 30))
live = r.normal(0, 0.05, n) * slow
loop = np.tile(live[: 3 * critic.RATE], 7)[:n]
print(json.dumps({k: critic.finds(x)['finds'] for k, x in {'live': live, 'hum': live + 0.03 * np.sin(2 * np.pi * 220 * t), 'loop': loop, 'silence': live * 0}.items()}))`, here], { encoding: 'utf8' });
  assert.equal(said.status, 0, said.stderr);
  const found = JSON.parse(said.stdout);
  assert.deepEqual(found.live, []);
  assert.match(found.hum.join(), /a tone at 2(18|19|20|21|22) Hz/);
  assert.match(found.loop.join(), /comes back every (3|6|9)\.0 s/);
  assert.deepEqual(found.silence, ['silence']);
});
