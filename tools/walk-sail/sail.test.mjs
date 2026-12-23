// The page's raft against the core's own: a minute in the open and half a minute among shoals and posts, every number .NET's to the bit; the frames of the two places against the world; and the sums of hands and feet. Left out, and said so, where there is no .NET.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { join } from 'node:path';
import { test } from 'node:test';
import { hasNet } from '../walk-code/make.mjs';
import { build, here, rules } from './make.mjs';
import { Frame, Pose, turned } from './page/frames.js';
import { boards, Half, stepped, Thumbs } from './page/hands.js';
import { same } from './same.mjs';

const skip = hasNet() ? false : 'no .NET 8 on this machine: the page\'s raft is not held against the core\'s', crossing = JSON.parse(readFileSync(join(here, 'told/crossing.json'), 'utf8')), close = (a, b, by, what) => a.forEach((v, i) => assert.ok(Math.abs(v - b[i]) < by, `${what}: ${a} is not ${b}`));

test('the page\'s raft sails as the core\'s does, to the bit', { skip }, async () => {
  const file = join(build, 'tested.js');
  rules(file);
  for (const [seconds, ashore] of [[60, false], [30, true]]) {
    const told = await same(seconds, ashore, file);
    assert.equal(told.notTheSame, 0, JSON.stringify(told));
    assert.equal(told.numbers, told.theirs);
    assert.ok(told.sailed > 15, 'she stood still, which proves nothing');
  }
});

test('the two places lie in the world where the game has them', () => {
  const cay = Frame.ofCay(crossing.cay), home = Frame.ofHome();
  close(cay.here(crossing.told[10], crossing.told[11]), [160, 194.4], 0.1, 'the raft off the cay');
  close(home.here(...crossing.home.dockHead), [1339.4, 875.2], 0.1, 'the head of the dock');
  for (const f of [cay, home]) {
    close(f.world(...f.here(12, -34)), [12, -34], 1e-3, 'there and back');
    close(turned([0, 0, 0, 1], f)[2], [f.way(0, 1)[0], 0, f.way(0, 1)[1]], 1e-9, 'which way is north');
    const pose = new Pose([5, 0.2, 9], [0.02, 0.6, -0.03, Math.sqrt(1 - 0.0004 - 0.36 - 0.0009)], f);
    close(pose.in(pose.out([0.4, 1.1, -1.4])), [0.4, 1.1, -1.4], 1e-6, 'on her and back');
  }
});

test('one does not walk off her but where one means to, nor through her mast', () => {
  assert.equal(stepped([0, 0], [0.1, 0]).leaves, null);
  assert.deepEqual(stepped([Half[0], 0], [0.1, 0]).leaves, [1, 0]);
  const at = stepped([0, 1], [0, 0.3]).at;
  assert.ok(Math.hypot(at[0], at[1] - 1.4) > 0.2399);
  assert.ok(boards([1.7, 0, 0], [-0.1, 0], 0), 'somebody beside her who walks toward her gets on');
  assert.equal(boards([1.7, 0, 0], [0.1, 0], 0), null);
  assert.equal(boards([1.7, 0, 0], [-0.1, 0], 2.2), null, 'not from two metres above');
});

test('a thumb pushes as far as it is slid, and a key all the way', () => {
  const t = new Thumbs();
  assert.deepEqual(t.pushed(new Set(['KeyD', 'KeyS'])), { steer: 1, haul: -1 });
  t.oar = { x0: 100, y0: 100, x: 104, y: 100 };
  assert.equal(t.pushed(new Set()).steer, 0, 'a thumb that only rests does not steer');
  t.oar.x = 60;
  assert.ok(t.pushed(new Set()).steer < -0.5);
  t.sheet = { x0: 300, y0: 500, x: 300, y: 440 };
  assert.ok(t.pushed(new Set()).haul > 0.9, 'up lets the sail out');
});
