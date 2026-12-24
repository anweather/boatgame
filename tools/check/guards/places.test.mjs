import { test } from 'node:test';
import assert from 'node:assert/strict';
import { judged, places } from './places.mjs';

const table = (names) => ['view,frames,x', ...names.map((p) => `${p},400,1`)].join('\n');

test('every place reached and a quiet log pass', () => {
  const r = judged({ log: 'SETTINGS the screen is 1280x720\nWHALE 1 near', table: table(places) });
  assert.equal(r.value, 0);
  assert.match(r.lines[0], /12 of 12/);
});

test('a crash fails and says where, and so does a place that was not reached', () => {
  const log = 'NEAR ISLE its village made\nObtained 32 stack frames.\n#0  0x00000358ae6c8c in  SurfBed:At (Unity.Mathematics.float2) [{0x1} + 0xaa4]  (0x3 0x4) [0x1 - Unity Root Domain]\n#1  0x0000035d79b83c in  PlacesSound:Crash (UnityEngine.Vector2,SurfSea)';
  const r = judged({ log, table: table(places.slice(0, 3)) });
  assert.equal(r.value, 1 + places.length - 3);
  assert.match(r.lines.join('\n'), /crashed in SurfBed:At/);
  assert.match(r.lines[0], /not storm-near/);
});

test('an exception of ours fails though every place was reached', () => {
  const r = judged({ log: "KeyNotFoundException: The given key 'grower' was not present in the dictionary.\n  at HomeVillageAlive.Of ()\n\n", table: table(places) });
  assert.equal(r.value, 1);
  assert.match(r.lines[2], /grower/);
});
