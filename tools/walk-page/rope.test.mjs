// Hold the rope as the made page plays it (rope.mjs, its time held still): who holds has the water and the thread and slides nowhere they should not; who opens both hands is looked at, asks, and has another morning; two pages in one room hold one rope, and a friend goes out in her stead. Left out where the page is not made. Usage: OUT=<made page> node --test tools/walk-page/rope.test.mjs
import assert from 'node:assert/strict';
import { existsSync, mkdtempSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { begun, Player } from './rope.mjs';

const out = process.env.OUT ?? join(dirname(fileURLToPath(import.meta.url)), 'out'), skip = existsSync(join(out, 'peak-hanging')) ? false : 'the page is not made here', folder = mkdtempSync(join(tmpdir(), 'rope-')), size = [320, 180];
test.after(() => rmSync(folder, { recursive: true }));

async function played(friends, then) {
  const g = await begun({ out, size, friends }), p = new Player(g.pages[0], folder);
  if (friends) {
    p.mates = [new Player(g.pages[1], folder)];
    p.mates[0].mates = [p];
  }
  try {
    await then(p, p.mates[0], g);
    assert.deepEqual(g.said, []);
  } finally {
    await g.close();
  }
}

test('who holds has the water in the street and a thread round the wrist', { skip, timeout: 170000 }, () => played(0, async (p, _, g) => {
  await p.plays('until Offers 12; both; tend Slips 150; back; wait 3');
  const hung = await p.facts();
  assert.ok(hung.drop > 0.4 && hung.drop < 3 && hung.back > 0.3, JSON.stringify(hung));
  await p.plays('stop; tend Done 120');
  const done = await p.facts();
  assert.equal(done.hung, 1);
  assert.ok(done.water > 20);
  assert.equal(await g.pages[0].evaluate(() => localStorage.getItem('thread')), '1');
}));

test('who lets go is looked at, asks, and has another morning', { skip, timeout: 170000 }, () => played(0, async (p, _, g) => {
  await p.plays('until Offers 12; both; tend Slips 150; wait 1.7; open; until Caught 10');
  assert.equal((await p.facts()).stage, 13);
  await p.plays('until Sits 60; wait 1; both; wait 0.3; open; until Ties 20');
  const f = await p.facts();
  assert.equal(f.stage, 0);
  assert.equal(f.water, 0);
  assert.notEqual(await g.pages[0].evaluate(() => localStorage.getItem('thread')), '1');
}));

test('two pages hold one rope and see the same', { skip, timeout: 170000 }, () => played(1, async (p, q) => {
  await p.plays('goes 0.7,1.5; 2: goes -0.9,2; until Offers 12; both; 2: both; wait 2');
  const [a, b] = [await p.facts(), await q.facts()];
  assert.deepEqual([a.holders, b.holders, a.keeps !== b.keeps], [2, 2, true], JSON.stringify([a, b]));
  await p.plays('wait 6');
  const [c, d] = [await p.facts(), await q.facts()];
  assert.ok(Math.abs(c.out - d.out) < 0.4 && c.stage === d.stage, JSON.stringify([c, d]));
}));

test('a friend takes the loop and goes out', { skip, timeout: 170000 }, () => played(1, async (p, q) => {
  await p.plays('goes 0.6,1.9; 2: goes -1.2,0.8; 2: look -88,-5; until Offers 12; both; wait 8; 2: both; wait 0.6; 2: open; 2: look 88,0; wait 4; 2: ahead 3');
  const [a, b] = [await p.facts(), await q.facts()];
  assert.ok(a.outer > 0 && a.outer === b.outer && a.out > 0.3 && b.back < 0, JSON.stringify([a, b]));
}));
