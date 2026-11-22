import { test } from 'node:test';
import assert from 'node:assert/strict';
import { judge, table, guardResult, limits } from './horizon-rules.mjs';

const day = { layer: 'all', sun: 0.9 }, night = { layer: 'all', sun: -0.5 };
const clean = { seen: true, black: { share: 0 }, flat: 0.001, meets: { gap: 0.1, brighter: -50 } };

test('each rule judged where it applies: black and the gap by day, the sea over the sky at night, the near thing where taken apart', () => {
  const d = judge(day, clean);
  assert.deepEqual(Object.keys(d).sort(), ['black', 'flat', 'haze']);
  assert.ok(Object.values(d).every((r) => r.pass));
  const n = judge(night, { ...clean, meets: { gap: 0.9, brighter: limits.brighterNight + 1 } });
  assert.equal(n.black, undefined);
  assert.equal(n.haze.pass, false);
  assert.equal(judge(day, { ...clean, meets: { gap: limits.gapDay + 0.01, brighter: 0 } }).haze.pass, false);
  assert.equal(judge(day, { ...clean, near: { value: limits.near + 1 } }).near.pass, false);
  assert.deepEqual(judge({ layer: 'far', sun: 1 }, clean), {});
});

test('a view takes its worst picture, high views are listed but not counted', () => {
  const pictures = [
    { ...day, name: 'a-1', view: 'a' }, { ...day, name: 'a-2', view: 'a' },
    { ...day, name: 'h', view: 'h', high: true },
  ];
  const measures = [
    { name: 'a-1', ...clean }, { name: 'a-2', ...clean, flat: limits.flat * 2 },
    { name: 'h', ...clean, flat: 0.5 },
  ];
  const rows = table(pictures, measures);
  assert.equal(rows.find((v) => v.view === 'a').rules.flat.picture, 'a-2');
  const r = guardResult(rows, 'flat');
  assert.equal(r.value, 1);
  assert.match(r.lines.join('\n'), /over 500 m \(not counted, D20\): h/);
});
