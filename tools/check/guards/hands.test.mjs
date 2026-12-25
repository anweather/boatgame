import { test } from 'node:test';
import assert from 'node:assert/strict';
import { worstGap } from './hands.mjs';

const out = `raft tiller: the hands at most 0.000 m from their grips; each hand moved 0.10 m
raft oar+oar: the hands at most 0.042 m from their grips; each hand moved 0.30 and 0.31 m
raft sheet: the hands at most 0.000 m from their grips
raft halyard: the hands at most 0.000 m from their grips
raft anchor: the hands at most 0.069 m from their grips
raft horn: the hands at most 0.000 m from their grips
canoe oar+oar: the hands at most 0.041 m from their grips (seated: Sit)`;

test('the hands guard takes the worst hold and names it', () => {
  const r = worstGap(out);
  assert.equal(r.value, 0.069);
  assert.equal(r.pass, true);
  assert.match(r.lines[0], /7 holds measured, the worst at raft anchor/);
});

test('the hands guard fails a hold off its grip', () => {
  const r = worstGap(out.replace('0.069', '0.121') + '\nraft anchor: NOT on the grip');
  assert.equal(r.pass, false);
});
