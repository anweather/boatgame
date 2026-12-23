// The machine-wide graphics lock (tools/lib/lock.mjs): one holder at a time across processes, the others waiting and saying so, freed on exit, taken over from a dead or silent holder (node --test tools).
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { spawn, spawnSync } from 'node:child_process';
import { existsSync, mkdirSync, mkdtempSync, readdirSync, readFileSync, unlinkSync, utimesSync, writeFileSync } from 'node:fs';
import { hostname, tmpdir } from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { heldBesides, holder, lastFile, queue, queueDir, release, stale, take, tryCreate, unlinkPatiently } from './lock.mjs';

const lib = path.dirname(fileURLToPath(import.meta.url));
const lockUrl = new URL('./lock.mjs', import.meta.url).href;
const freshFile = () => path.join(mkdtempSync(path.join(tmpdir(), 'boat-lock-')), 'graphics.lock');
const said = () => { const lines = []; return { lines, say: (l) => lines.push(l) }; };
const deadPid = () => spawnSync(process.execPath, ['-e', '0']).pid;
const fake = (file, h) => writeFileSync(file, JSON.stringify({ folder: 'C:\\elsewhere\\boatgame', tool: 'bench.mjs', host: hostname(), started: new Date().toISOString(), token: 'theirs', ...h }));

const until = async (ok) => { while (!ok()) await new Promise((r) => setTimeout(r, 10)); };

test('a waiter given a most gives up after it, leaves the queue and does not touch the holder', async () => {
  const file = freshFile(), { lines, say } = said();
  fake(file, { pid: process.pid });
  assert.equal(await take('late', { file, every: 10, say, mostMinutes: 0.001 }), null);
  assert.match(lines.at(-1), /not taken in .*, given up/);
  assert.equal(queue(file).length, 0);
  assert.equal(holder(file).token, 'theirs');
});

function holdInChild(file) {
  const code = `import { take, release } from ${JSON.stringify(lockUrl)};
await take('child', { file: ${JSON.stringify(file)}, every: 50, say: (l) => console.log(Date.now() + ' ' + l) });
process.stdin.once('data', () => { const letGo = Date.now(); release(); console.log(letGo + ' child done'); process.exit(0); });`;
  const child = spawn(process.execPath, ['--input-type=module', '-e', code], { env: { ...process.env, BOAT_GRAPHICS_LOCK_TOKEN: '' } });
  let out = '';
  let exited = false;
  child.stdout.on('data', (d) => { out += d; });
  const done = new Promise((r) => child.on('exit', (code) => { exited = true; r(code); }));
  const freedAt = () => Number(out.split('\n').find((l) => l.endsWith('child done')).split(' ')[0]);
  const heard = async (words) => {
    await until(() => exited || out.includes(words));
    assert.ok(out.includes(words), `the child said "${words}": ${out}`);
  };
  return {
    child, done, freedAt, out: () => out,
    taken: () => heard('taken at'),
    waiting: () => heard('waiting for'),
    letGo: () => child.stdin.write('go\n'),
  };
}

test('taking an empty lock writes the holder, its folder and start time, and releasing removes it', async () => {
  const file = freshFile();
  const s = said();
  await take('bench.mjs', { file, say: s.say });
  const h = holder(file);
  assert.equal(h.tool, 'bench.mjs');
  assert.equal(h.pid, process.pid);
  assert.ok(h.folder.length > 0);
  assert.ok(Date.now() - Date.parse(h.started) < 5000);
  assert.match(s.lines[0], /^graphics lock: taken at \d\d:\d\d:\d\d \(/);
  release();
  assert.equal(existsSync(file), false);
});

test('taken twice in one process, it is freed by the second release only', async () => {
  const file = freshFile();
  const s = said();
  await take('a', { file, say: s.say });
  await take('b', { file, say: s.say });
  release();
  assert.equal(existsSync(file), true);
  release();
  assert.equal(existsSync(file), false);
});

test('a second process waits, says for whom, and takes it when the first lets go', async () => {
  const file = freshFile();
  const first = holdInChild(file);
  await first.taken();
  const s = said();
  const second = take('second', { file, every: 50, say: s.say });
  await until(() => s.lines.length > 0);
  first.letGo();
  await second;
  const got = Date.now();
  release();
  await first.done;
  assert.match(s.lines[0], /^graphics lock: waiting for .* \(child, pid \d+\) since \d\d:\d\d:\d\d$/);
  assert.match(s.lines[1], /taken at .*, after waiting \d+ s/);
  assert.ok(got >= first.freedAt(), 'took it only after the first let go');
});

test('a holder killed without letting go is taken over at once, its pid being dead', async () => {
  const file = freshFile();
  const first = holdInChild(file);
  await first.taken();
  first.child.kill('SIGKILL');
  await first.done;
  assert.equal(existsSync(file), true);
  const s = said();
  await take('after a crash', { file, every: 50, say: s.say });
  assert.match(s.lines[0], /has gone; taking it/);
  assert.equal(holder(file).tool, 'after a crash');
  release();
});

test('a live holder is waited for until its beat is older than the stale time', async () => {
  const file = freshFile();
  fake(file, { pid: process.ppid });
  const h = holder(file);
  assert.equal(stale(h), false);
  assert.equal(stale(h, { now: h.beat + 21 * 60 * 1000 }), true);
  const old = new Date(Date.now() - 30 * 60 * 1000);
  utimesSync(file, old, old);
  const s = said();
  await take('late', { file, every: 50, say: s.say });
  assert.match(s.lines[0], /has gone; taking it/);
  release();
});

test("a holder on another machine is never judged by this machine's pids", () => {
  const h = { folder: 'x', tool: 'y', pid: deadPid(), host: 'another-machine', started: new Date().toISOString(), beat: Date.now() };
  assert.equal(stale(h), false);
  assert.equal(stale({ ...h, host: hostname() }), true);
});

test('a child started by the holder shares the lock instead of waiting for its parent', async () => {
  const file = freshFile();
  await take('parent', { file, say: () => { } });
  const code = `import { take, release } from ${JSON.stringify(lockUrl)};
const h = await take('child', { file: ${JSON.stringify(file)}, every: 50, say: (l) => console.log(l) });
console.log(h.inherited ? 'shared' : 'own'); release();`;
  const r = spawnSync(process.execPath, ['--input-type=module', '-e', code], { encoding: 'utf8', timeout: 10000, cwd: lib });
  assert.equal(r.stdout.trim(), 'shared');
  assert.equal(JSON.parse(readFileSync(file, 'utf8')).tool, 'parent');
  release();
  assert.equal(existsSync(file), false);
});

test('who held the lock besides a folder lately: the holder now, or the last to free it within the minutes', async () => {
  const file = freshFile();
  const mine = 'C:\\Users\\Andrew\\Nightly\\boatgame';
  assert.equal(heldBesides(mine, 10, { file }), null);
  fake(file, { pid: process.pid });
  assert.match(heldBesides(mine, 10, { file }), /elsewhere.*holds it now/);
  assert.equal(heldBesides('C:\\elsewhere\\boatgame', 10, { file }), null);
  const now = Date.now();
  writeFileSync(lastFile(file), JSON.stringify({ folder: 'C:\\elsewhere\\boatgame', tool:'views.mjs', freed: new Date(now - 4 * 60000).toISOString() }));
  unlinkSync(file);
  assert.match(heldBesides(mine, 10, { file, now }), /views\.mjs.*until 4 min ago/);
  assert.equal(heldBesides(mine, 10, { file, now: now + 7 * 60000 }), null);
  writeFileSync(lastFile(file), JSON.stringify({ folder: mine, tool: 'guards.mjs', freed: new Date(now).toISOString() }));
  assert.equal(heldBesides(mine, 10, { file, now }), null);
});

test('freeing the lock writes who held it last', async () => {
  const file = freshFile();
  await take('views.mjs', { file, say: () => { } });
  release();
  const l = JSON.parse(readFileSync(lastFile(file), 'utf8'));
  assert.equal(l.tool, 'views.mjs');
  assert.ok(Date.now() - Date.parse(l.freed) < 5000);
});

test('a tool that asked first goes first: a free lock is not taken past a live waiter ahead in the queue (T69)', async () => {
  const file = freshFile();
  const sleeper = spawn(process.execPath, ['-e', 'setTimeout(() => {}, 10000)']);
  mkdirSync(queueDir(file), { recursive: true });
  const ahead = path.join(queueDir(file), `${String(1).padStart(15, '0')}-${String(sleeper.pid).padStart(8, '0')}-theirs.json`);
  writeFileSync(ahead, JSON.stringify({ folder: 'C:/elsewhere/boatgame', tool: 'tour.mjs', pid: sleeper.pid, host: hostname(), token: 'theirs' }));
  const s = said();
  const taking = take('nightly step', { file, every: 50, say: s.say });
  await until(() => s.lines.length > 0);
  assert.equal(existsSync(file), false, 'the free lock was not taken past the waiter ahead');
  const left = Date.now();
  unlinkSync(ahead);
  await taking;
  assert.ok(Date.now() >= left, 'took it only after the one ahead left the queue');
  assert.match(s.lines[0], /waiting for .*elsewhere.boatgame \(tour\.mjs, pid \d+\), which asked first/);
  release();
  assert.deepEqual(readdirSync(queueDir(file)), []);
  sleeper.kill();
});

test("a dead waiter's place in the queue is dropped and does not hold anyone back (T69)", async () => {
  const file = freshFile();
  mkdirSync(queueDir(file), { recursive: true });
  writeFileSync(path.join(queueDir(file), `${String(1).padStart(15, '0')}-00000001-dead.json`), JSON.stringify({ folder: 'x', tool: 'gone', pid: deadPid(), host: hostname(), token: 'dead' }));
  const s = said();
  await take('next', { file, every: 50, say: s.say });
  assert.equal(s.lines.length, 1, 'took it without waiting');
  assert.match(s.lines[0], /^graphics lock: taken at \d\d:\d\d:\d\d \(/);
  assert.deepEqual(queue(file), []);
  release();
});

test('the holder freeing and asking again waits behind the one that waited (T69)', async () => {
  const file = freshFile();
  await take('slow set step 1', { file, every: 50, say: () => { } });
  const waiter = holdInChild(file);
  await waiter.waiting();
  release();
  const s = said();
  const step2 = take('slow set step 2', { file, every: 50, say: s.say });
  await waiter.taken();
  await until(() => s.lines.some((l) => l.includes('waiting for ')));
  waiter.letGo();
  await step2;
  const got = Date.now();
  await waiter.done;
  assert.ok(got >= waiter.freedAt(), 'step 2 took it only after the waiter let go');
  release();
});

const refused = (code) => Object.assign(new Error(code), { code });

test('T70: on Windows a lock file still being deleted refuses its making for a moment, and that is a wait, not a failure', () => {
  const file = freshFile();
  const e = tryCreate(file, { tool: 't' }, { open: () => { throw refused('EPERM'); }, platform: 'win32' });
  assert.equal(e.code, 'EPERM');
  assert.throws(() => tryCreate(file, { tool: 't' }, { open: () => { throw refused('EPERM'); }, platform: 'linux' }), /EPERM/);
  assert.throws(() => tryCreate(file, { tool: 't' }, { open: () => { throw refused('ENOSPC'); }, platform: 'win32' }), /ENOSPC/);
  assert.equal(tryCreate(file, { tool: 't' }), 'taken');
  assert.equal(tryCreate(file, { tool: 't' }), 'held');
  assert.equal(holder(file).tool, 't');
});

test('T70: freeing the lock asks again while Windows refuses the delete for a moment, and gives up only past its patience', () => {
  let asked = 0;
  const flaky = () => { if (++asked < 3) throw refused('EBUSY'); };
  assert.equal(unlinkPatiently('x', { unlink: flaky, platform: 'win32' }), true);
  assert.equal(asked, 3);
  assert.equal(unlinkPatiently('x', { unlink: () => { throw refused('EBUSY'); }, platform: 'win32', patience: 30 }), false);
  assert.equal(unlinkPatiently('x', { unlink: () => { throw refused('EBUSY'); }, platform: 'linux' }), false);
  assert.equal(unlinkPatiently('x', { unlink: () => { throw refused('ENOENT'); } }), true);
});
