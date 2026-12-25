// The paper map (C132) and bone's layout on it (C133): the page is one file that loads no script from elsewhere and keeps the browser's storage in try/catch; its heights are read as the export wrote them; a layout made from today's plan, edited, saved and loaded back is equal; a stair keeps its stretch through points added and taken away; and the checks flag a street ending at a cliff or the sea, a stretch too steep for its kind, and say which of the five are present.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import path from 'node:path';
import { plannerCore, loadExport } from './planner-core.mjs';
import { root } from '../lib/machine.mjs';

const C = plannerCore();
const plain = (x) => JSON.parse(JSON.stringify(x));
const folder = path.join(root, 'world', 'cities', 'bone', 'plan');
const page = readFileSync(path.join(root, 'tools', 'city', 'planner.html'), 'utf8');

test('one file: no script or style from elsewhere, storage only in try/catch, light and dark colours', () => {
  for (const m of page.matchAll(/<script[^>]*\bsrc="([^"]+)"/g)) assert.match(m[1], /^https:\/\/cdnjs\.cloudflare\.com\/ajax\/libs\/[^/]+\/\d+\.\d+\.\d+\//);
  assert.doesNotMatch(page, /<link[^>]+stylesheet/);
  const uses = [...page.matchAll(/localStorage\.\w+/g)].length;
  assert.ok(uses > 0);
  assert.match(page, /try \{ if \(value === undefined\) return localStorage\.getItem\(key\); if \(value === null\) localStorage\.removeItem\(key\); else localStorage\.setItem\(key, value\); \} catch/);
  assert.equal(uses, 3);
  assert.match(page, /prefers-color-scheme: dark/);
  assert.match(page, /showSaveFilePicker/);
  assert.match(page, /a\.download = name/);
});

test("the heights are read as the export wrote them", async () => {
  const { island, bare } = await loadExport(folder, C);
  assert.equal(bare.heights.length, island.grid.width * island.grid.height);
  const g = island.grid;
  assert.ok(Math.abs(bare.heightAt(g.x0, g.z0) - bare.cellAt(0, 0)) < 1e-6);
  assert.ok(bare.heightAt(...island.market) > 0);
});

test('a layout edited, saved and loaded back is equal', async () => {
  const { island, rules, plan, today } = await loadExport(folder, C);
  const l = C.layoutFromPlan(plan, island, today, rules);
  const s = l.streets[0];
  C.insertPoint(s, 0, [(s.points[0][0] + s.points[1][0]) / 2 + 3.33, (s.points[0][1] + s.points[1][1]) / 2]);
  s.points[1][0] += 1.04;
  s.stairs = [0];
  s.ends = ['the quay', ''];
  l.streets.push({ id: C.nextId(l, 'streets'), name: 'New Lane', kind: 'lane', points: [[0, 0], [10, 5], [20, 5]], stairs: [1], ends: ['', ''] });
  l.squares.push({ id: C.nextId(l, 'squares'), name: 'A square', kind: 'square', at: [1.23, 4.56], radius: 14 });
  l.districts.push({ id: C.nextId(l, 'districts'), name: 'The skull', use: 'the rich', colour: '#AABBCC', points: [[0, 0], [10, 0], [10, 10]] });
  l.edges.push({ id: C.nextId(l, 'edges'), name: 'A terrace', kind: 'terrace', points: [[0, 0], [5, 5]] });
  l.landmarks.push({ id: C.nextId(l, 'landmarks'), name: 'A tower', kind: 'tower', at: [7, 8] });
  l.gates.push({ id: C.nextId(l, 'gates'), name: 'The jaw gate', at: [3, 4] });
  l.squares.splice(1, 1);
  l.notes = 'a note "quoted"';
  const text = C.serialize(l);
  const back = C.parse(text);
  assert.deepEqual(plain(back), plain(C.normalize(l)));
  assert.equal(C.serialize(back), text);
  assert.equal(back.districts.at(-1).colour, '#aabbcc');
  assert.equal(back.streets.at(-1).id, 's' + back.streets.length);
  assert.deepEqual(plain(back.streets[0].stairs), [0]);
  assert.throws(() => C.parse('{"format":"something else"}'));
});

test('a stair keeps its stretch through points added and taken away, and through a reversal', () => {
  const s = { id: 's1', name: '', kind: 'lane', points: [[0, 0], [10, 0], [20, 0], [30, 0]], stairs: [1], ends: ['a', ''] };
  C.insertPoint(s, 0, [5, 0]);
  assert.deepEqual(plain(s.stairs), [2]);
  C.insertPoint(s, 2, [15, 0]);
  assert.deepEqual(plain(s.stairs), [2, 3]);
  C.removePoint(s, 0);
  assert.deepEqual(plain(s.stairs), [1, 2]);
  C.reverse(s);
  assert.deepEqual(plain(s.points[0]), [30, 0]);
  assert.deepEqual(plain(s.stairs), [1, 2]);
  assert.deepEqual(plain(s.ends), ['', 'a']);
});

test("the checks flag today's plan's ends at cliffs and the sea, and steep stretches", async () => {
  const { island, rules, plan, today } = await loadExport(folder, C);
  const r = C.check(C.layoutFromPlan(plan, island, today, rules), today, rules, island);
  assert.ok(r.counts.streetsAtCliffs > 0);
  assert.equal(r.flags.filter((f) => f.kind === 'cliff end').length, r.counts.cliffEnds);
  assert.equal(r.five.length, 5);
});

test('a stretch steeper than its kind is flagged until it is a stair, and an end at the sea until it has a reason', async () => {
  const { island, rules, bare } = await loadExport(folder, C);
  const g = { heightAt: (x, z) => (x > 100 ? -5 : 10 + x * 0.3), slopeAt: () => 0.3, grid: island.grid };
  const l = C.emptyLayout(island);
  l.streets.push({ id: 's1', name: 'Up', kind: 'main', points: [[0, 0], [20, 0], [95, 0]], stairs: [], ends: ['', ''] });
  let r = C.check(l, g, rules, island);
  assert.deepEqual(plain(r.flags.filter((f) => f.kind === 'steep').map((f) => f.stretch)), [0, 1]);
  assert.equal(r.counts.seaEnds, 1);
  l.streets[0].stairs = [0, 1];
  l.streets[0].ends = ['', 'a landing stage'];
  r = C.check(C.normalize(l), g, rules, island);
  assert.equal(r.flags.filter((f) => f.kind === 'steep' || f.kind === 'sea end').length, 0);
  assert.equal(r.counts.stairs, 2);
  assert.ok(bare);
});

test("bone's layout (world/cities/bone/plan/layout.json, C133) passes the planner's checks on the island before the city: no flags, the five whole", async () => {
  const { island, rules, bare } = await loadExport(folder, C);
  const l = C.parse(readFileSync(path.join(folder, 'layout.json'), 'utf8'));
  const r = C.check(l, bare, rules, island);
  assert.deepEqual(plain(r.flags.map((f) => f.text)), []);
  assert.deepEqual(plain(r.five.filter((f) => !f.ok).map((f) => f.key)), []);
  assert.equal(r.counts.streetsAtCliffs, 0);
});

test("bone's quay is its layout's (Samuta Quay at -440, 226), not the generated plan's (8.3, 21.7 since B380's smoothing; -459.1, 233.9 before): the main street from it reaches the rib hall", async () => {
  const { island, rules, bare } = await loadExport(folder, C);
  const l = C.parse(readFileSync(path.join(folder, 'layout.json'), 'utf8'));
  assert.deepEqual(plain(C.quayOf(l, island)), [-440, 226]);
  assert.deepEqual(plain(island.quay), [-440, 226]);
  assert.equal(island.quayFrom, 'layout.json');
  assert.deepEqual(plain(island.planQuay), [8.32, 21.67]);
  const paths = (x, isl) => C.check(x, bare, rules, isl).five.find((f) => f.key === 'paths');
  assert.equal(paths(l, island).ok, true);
  const withoutQuay = C.normalize({ ...l, squares: l.squares.filter((q) => q.kind !== 'quay') });
  assert.equal(paths(withoutQuay, { ...island, quay: island.planQuay }).ok, false);
  assert.equal(paths(withoutQuay, { ...island, quay: [-459.06, 233.9] }).ok, true);
  assert.deepEqual(plain(C.quayOf(C.emptyLayout(island), island)), [-440, 226]);
});
