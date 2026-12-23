// How near people come to the eye (page/manners.js, arm.mjs), held to the curator's rules of 2026-12-23: walking and running straight at people, backing into them and standing in the way of one who walks, in every town where somebody lives, nobody is stuck, nobody who makes way steps into a wall or another, and nearer than an arm's length is seldom. MANY=2000 is the whole count, a minute and a half.
import assert from 'node:assert/strict';
import { execFileSync } from 'node:child_process';
import { existsSync } from 'node:fs';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { givesTo, goesOn, need } from './page/manners.js';

test('coming up to people: never stuck, nobody in a wall or another, an arm\'s length nearly always', { skip: existsSync(new URL('out/index.html', import.meta.url)) ? false : 'the page is not made' }, () => {
  const all = JSON.parse(execFileSync(process.execPath, [fileURLToPath(new URL('arm.mjs', import.meta.url)), '--many', process.env.MANY ?? '700', '--json'], { encoding: 'utf8' })), share = (k) => all[k] / all.tries;
  assert.equal(all.stuck, 0);
  assert.ok(share('wall') < 0.003 && share('water') < 0.003 && share('other') < 0.003, JSON.stringify(all));
  assert.ok(share('under75') < 0.1 && share('under35') < 0.005 && all.hundredth > 0.45, JSON.stringify(all));
});

test('who walks slows and stands at 1.2 m, and goes on when their way is clear', () => {
  const me = { at: [0, 0, 0] };
  assert.equal(goesOn([0, 0, -3], [0, 1], 1, me), 1);
  assert.equal(goesOn([0, 0, -1.2], [0, 1], 1, me), 0);
  assert.ok(goesOn([0, 0, -1.5], [0, 1], 1, me) < 0.7);
  assert.equal(goesOn([1, 0, -1.2], [0, 1], 1, me), 1);
  assert.equal(goesOn([0, 0, 1], [0, 1], 1, me), 1);
});

test('who stands gives half a step away, to the side when a wall is behind, and none when there is nowhere', () => {
  const me = { at: [0, 0, 0] }, back = givesTo([0, 0, 0.8], me, () => true), side = givesTo([0, 0, 0.8], me, (x, z) => z < 1);
  assert.ok(back[1] > 0.4 && Math.abs(back[0]) < 1e-9);
  assert.ok(Math.abs(side[0]) > 0.2 && 0.8 + side[1] < 1);
  assert.equal(givesTo([0, 0, 0.8], me, () => false), null);
});

test('one keeps 75 cm from a face where there is room, and less where there is not', () => {
  const f = { head: [0, 1.6, 0], yaw: 0, headYaw: 0, size: 1 }, eye = [0, 1.6, 1];
  assert.ok(need(eye, f, 1).far - 0.12 >= 0.75);
  assert.ok(need(eye, f, 0).far < 0.6 && need(eye, f, -1).far === 0);
});
