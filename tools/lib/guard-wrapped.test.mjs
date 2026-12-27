// A guard that runs another tool (lib/guard.mjs wrapped, T44): it passes only when the tool exits 0 with none of its checks NOT met; a tool that falls over, is stopped at its deadline or prints a NOT fails, its last words said, and a measure's own pass does not excuse a failed exit unless it says so.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { wrapped, verdict, line } from './guard.mjs';

const toolsDir = path.join(path.dirname(fileURLToPath(import.meta.url)), '..');

function standIn(body) {
  const dir = mkdtempSync(path.join(tmpdir(), 'wrapped-'));
  const f = path.join(dir, 'tool.mjs');
  writeFileSync(f, body);
  return { tool: path.relative(toolsDir, f), done: () => rmSync(dir, { recursive: true, force: true }) };
}

async function guarded(body, more = {}) {
  const s = standIn(body);
  try {
    const g = wrapped({ name: 'stand-in', task: 'T0', what: 'a stand-in tool', tool: s.tool, ...more });
    return verdict(await g.run({}));
  } finally { s.done(); }
}

test('a wrapped tool whose checks are all met and which exits 0 passes, its count said', async () => {
  const r = await guarded("console.log('ok   the bell rings'); console.log('ok   the raft comes');");
  assert.equal(r.pass, true);
  assert.equal(r.value, 0);
  assert.equal(r.lines[0], '2 met, 0 not');
  assert.match(line({ name: 'stand-in', unit: 'checks not met', ...r }), /^PASS stand-in: 0 checks not met \(at most 0 checks not met\)$/);
});

test('one check NOT met fails the guard even when the tool exits 0, the line named', async () => {
  const r = await guarded("console.log('ok   the bell rings'); console.log('NOT  the raft comes: 40 m off');");
  assert.equal(r.pass, false);
  assert.equal(r.value, 1);
  assert.deepEqual(r.lines, ['1 met, 1 not', 'NOT  the raft comes: 40 m off']);
});

test('a tool that falls over with no NOT line fails, its last line said', async () => {
  const r = await guarded("console.log('ok   the bell rings'); console.error('TypeError: x is undefined'); process.exit(3);");
  assert.equal(r.pass, false);
  assert.equal(r.value, 1);
  assert.equal(r.lines.at(-1), 'TypeError: x is undefined');
});

test('a tool that threw has its reason said, not the foot of the trace or its closing line', async () => {
  const thrown = "console.error('failed: the Editor did not run the code: Object reference not set to an instance of an object\\n  at Eval.Run ()\\n  at Unity.Pipeline.Compilation.EvalCodeCompiler.Run ()');";
  const none = await guarded(`${thrown} console.log('arms: NOT each side its own'); process.exit(1);`);
  assert.deepEqual(none.lines, ['0 met, 0 not', 'failed: the Editor did not run the code: Object reference not set to an instance of an object', 'arms: NOT each side its own']);
  const some = await guarded(`console.log('NOT  the raft comes: 40 m off'); ${thrown} process.exit(1);`);
  assert.equal(some.value, 1);
  assert.deepEqual(some.lines.slice(1), ['NOT  the raft comes: 40 m off', 'failed: the Editor did not run the code: Object reference not set to an instance of an object']);
});

test('what the tool said is kept whole in the guard\'s folder', async () => {
  const folder = mkdtempSync(path.join(tmpdir(), 'said-')), s = standIn("console.log('ok   the bell rings'); console.log('     12 m off');");
  try {
    await wrapped({ name: 'stand-in', task: 'T0', what: 'a stand-in tool', tool: s.tool }).run({ folder });
    assert.match(readFileSync(path.join(folder, 'tool.txt'), 'utf8'), /ok   the bell rings\r?\n     12 m off/);
  } finally { s.done(); rmSync(folder, { recursive: true, force: true }); }
});

test("a measure's own pass does not excuse a tool that exited badly, unless the measure says to ignore the exit", async () => {
  const body = "console.log('raft h0: the hands at most 0.01 m'); process.exit(1);";
  const strict = await guarded(body, { measure: () => ({ value: 0.01, max: 0.08 }) });
  assert.equal(strict.pass, false);
  const lenient = await guarded(body, { measure: () => ({ value: 0.01, max: 0.08, ignoreExit: true }) });
  assert.equal(lenient.pass, true);
  const over = await guarded("console.log('x');", { measure: () => ({ value: 0.2, max: 0.08 }) });
  assert.equal(over.pass, false, 'a clean exit does not excuse a number past its limit');
});

test('a tool still running at its deadline is stopped and fails', async () => {
  const r = await guarded("console.log('ok   started'); setTimeout(() => console.log('ok   too late'), 20000);", { timeoutSeconds: 1 });
  assert.equal(r.pass, false);
  assert.match(r.lines.join('\n'), /stopped after 1 s/);
});

test('a guard that threw or measured nothing fails, whatever it claimed', () => {
  assert.equal(verdict({ error: 'no Editor', pass: true, value: 0, max: 1 }).pass, false);
  assert.equal(verdict({}).pass, false);
  assert.equal(verdict({ value: undefined, max: 1 }).pass, false);
  assert.equal(verdict({ value: null, min: 1.5 }).pass, false);
  assert.equal(verdict({ value: 0.5, min: 0.3, max: 0.9 }).pass, true);
  assert.equal(verdict({ value: 1, min: 0.3, max: 0.9 }).pass, false);
  assert.equal(verdict({ value: 0.03, max: 0.03 }).pass, true, 'the limit itself passes');
});

test('a wrapped tool that met no check fails, though it exits 0 with nothing NOT met', async () => {
  const r = await guarded("console.log('measured the raft');");
  assert.equal(r.pass, false);
  assert.equal(r.lines[0], '0 met, 0 not');
});
