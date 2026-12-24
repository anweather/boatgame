// The build's wait (lib/building.mjs): which shader the Editor's log says is being compiled, and a wait that ends with the build, the Editor or the silence, never in the middle of a shader.
import assert from 'node:assert/strict';
import { mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { test } from 'node:test';
import { builtOrQuiet, compilingIn, logSince, logSize } from './building.mjs';

const begun = 'Compiling shader "Hidden/Boat/Cloud Pass" pass "Trace" (fp)\n    Full variant space:         36\n    After scriptable stripping: 8\n    starting compilation...\n';
const ended = '    finished in 55.40 seconds. Local cache hits 0 (0.00s CPU time), remote cache hits 0 (0.00s CPU time), compiled 8 variants (300.12s CPU time), skipped 0 variants\n    Prepared data for serialisation in 0.01s\n';

test('the shader being compiled is the last begun and not finished', () => {
  assert.equal(compilingIn(''), null);
  assert.equal(compilingIn(begun), 'Hidden/Boat/Cloud Pass, Trace (fragment)');
  assert.equal(compilingIn(begun + ended), null);
  assert.equal(compilingIn(`${begun}${ended}Compiling shader "Boat/Sea" pass "ForwardLit" (vp)\r\n    starting compilation...\r\n`), 'Boat/Sea, ForwardLit (vertex)');
  assert.equal(compilingIn('Compiling compute shader "Sky Ambient" kernel "Gather"\n'), 'Sky Ambient, Gather');
});

test('the log is read from where it stood, and whole if it was begun again', () => {
  const at = mkdtempSync(path.join(tmpdir(), 'building-')), file = path.join(at, 'Editor.log');
  try {
    assert.equal(logSize(file), 0);
    writeFileSync(file, 'before\n');
    const from = logSize(file);
    writeFileSync(file, 'before\nafter\n');
    assert.equal(logSince(file, from), 'after\n');
    writeFileSync(file, 'new\n');
    assert.equal(logSince(file, from), 'new\n');
    assert.equal(logSince(path.join(at, 'none.log'), 0), '');
  } finally { rmSync(at, { recursive: true, force: true }); }
});

function clock(log, { readyAt = Infinity, closesAt = Infinity } = {}) {
  let at = 1000;
  const said = [], secs = () => (at - 1000) / 1000;
  return { said, secs, how: { ready: async () => secs() >= readyAt, log: () => log(secs()), alive: () => secs() < closesAt, say: (l) => said.push(l), now: () => at, sleep: async (ms) => { at += ms; } } };
}

test('it waits out a shader of twenty minutes and says which', async () => {
  const c = clock((s) => (s < 10 ? 'x' : s < 1210 ? begun : begun + ended), { readyAt: 1300 });
  await builtOrQuiet(c.how);
  assert.ok(c.secs() >= 1300 && c.secs() < 1310);
  assert.equal(c.said[0], 'still compiling a shader: Hidden/Boat/Cloud Pass, Trace (fragment), 0 s so far');
  assert.ok(c.said.length >= 19 && c.said.length <= 21, String(c.said.length));
});

test('it gives up when the log falls silent with no shader in it, and when the Editor closes', async () => {
  const quiet = clock(() => begun + ended);
  await assert.rejects(builtOrQuiet(quiet.how), /has not answered for 900 s/);
  assert.ok(quiet.secs() > 900 && quiet.secs() < 920);
  await assert.rejects(builtOrQuiet(clock(() => begun, { closesAt: 30 }).how), /closed before the build was done/);
});
