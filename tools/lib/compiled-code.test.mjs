// Where the running game's compiled code lies (compiled-code.mjs), read from vmmap's own text of the Mac's game with the library in it, cut to a few lines, and of the same game run as an Intel chip's
import test from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import path from 'node:path';
import { compiledIn, judged } from './compiled-code.mjs';

const kept = (name) => readFileSync(path.join(import.meta.dirname, 'fixtures/vmmap', name), 'utf8');
const together = kept('together.txt'), first = '800000000-800040000';
const moved = (to) => together.replace(first, to);

test('the regions written and run at once are counted, and no other', () => {
  const c = compiledIn(together);
  assert.equal(c.count, 7);
  assert.equal(c.bytes, 7 * 256 * 1024);
  assert.deepEqual([c.from, c.to], [0x800000000, 0x802494000]);
  assert.deepEqual([c.near, c.oneBlock, c.footprint], [true, true, '3.5G']);
  assert.deepEqual(c.others, []);
});

test('all in the one stretch is right, and says how much and how far', () => {
  const r = judged(together);
  assert.deepEqual([r.pass, r.value], [true, 0]);
  assert.match(r.lines[0], /^7 regions of compiled code, 1\.8 MB, from 0x800000000 to 0x802494000, 36\.6 MB/);
  assert.match(r.lines[1], /^within a near call's reach \(128 MB\); within one block of 4 GB$/);
});

test('one region where Mono puts it by itself is red, with where', () => {
  const r = judged(moved('358ac0000-358b00000'));
  assert.deepEqual([r.pass, r.value], [false, 1]);
  assert.match(r.lines[1], /^NOT within .*; NOT within one block/);
  assert.match(r.lines[2], /^1 of them outside the stretch from 0x800000000, the first at 0x358ac0000$/);
});

test('a stretch grown past a near call\'s reach is said, and is no fault while it is one block', () => {
  const r = judged(moved('80a000000-80a040000'));
  assert.equal(r.pass, true);
  assert.match(r.lines[1], /^NOT within a near call's reach \(128 MB\); within one block of 4 GB$/);
});

test('past the block of 4 GB is red', () => assert.equal(judged(moved('8ffff0000-900030000')).pass, false));

test('none found is red, never quietly right', () => {
  const r = judged(together.replaceAll('rwx/rwx', 'r-x/rwx'));
  assert.deepEqual([r.pass, r.value], [false, null]);
  assert.match(r.lines[0], /^no compiled code was found/);
});

test('a game run as an Intel chip\'s is not judged', () => assert.match(judged(kept('intel.txt')).lines[0], /^VOID/));

test('another kind of memory written and run is told and not counted', () => {
  const r = judged(together.replace('VM_ALLOCATE                 800000000', 'Rosetta JIT                 800000000'));
  assert.match(r.lines.join('\n'), /1 other regions .*: Rosetta JIT/);
});
