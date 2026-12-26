// The nightly's own script (#1551) run from start to end in a throwaway folder: a small repository whose tools are stand-ins, with no Unity, no game, no GitHub and a graphics lock of its own; what it writes for the morning, night after night, and what it says of another branch.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { execFileSync, spawnSync } from 'node:child_process';
import { existsSync, mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const nightly = path.join(path.dirname(fileURLToPath(import.meta.url)), 'nightly.mjs');
const logged = (body) => `import fs from 'node:fs'; import path from 'node:path'; const a = process.argv.slice(2); fs.appendFileSync(process.env.STAND_IN_LOG, path.basename(process.argv[1]) + ' ' + a.join(' ') + '\\n'); ${body}\n`;
const guards = (walk) => logged(`
if (a.includes('--list')) { console.log('body\\nwalk\\nhands'); process.exit(0); }
const out = a[a.indexOf('--out') + 1], again = out.includes('again') || out.includes('develop');
const named = a.filter((x, i) => !x.startsWith('--') && a[i - 1] !== '--out');
const all = [{ name: 'body', pass: true, value: 0 }, { name: 'walk', pass: ${walk}, value: 2 }, { name: 'hands', pass: again, value: 1 }].filter((g) => !named.length || named.includes(g.name));
fs.mkdirSync(out, { recursive: true });
fs.writeFileSync(path.join(out, 'guards.json'), JSON.stringify({ results: all }));
process.exit(all.every((g) => g.pass) ? 0 : 1);`);
const tools = {
  'make/reopen.mjs': logged(''),
  'make/build.mjs': logged("fs.mkdirSync('unity/Builds/Windows', { recursive: true }); fs.writeFileSync('unity/Builds/Windows/Boat.exe', '');"),
  'make/net.mjs': logged("if (a.includes('hands')) { console.log('net.mjs: a hands run needs at least 999 s, not ' + a[1]); process.exit(1); }"),
  'check/guards.mjs': guards(true),
};

function standIn(use) {
  const home = mkdtempSync(path.join(tmpdir(), 'nightly-home-'));
  const clone = path.join(home, 'boatgame'), origin = path.join(home, 'origin.git');
  const git = (cwd, ...a) => execFileSync('git', ['-c', 'user.name=t', '-c', 'user.email=t@example.com', '-c', 'commit.gpgsign=false', ...a], { cwd, encoding: 'utf8', stdio: ['ignore', 'pipe', 'pipe'] });
  const write = (files) => { for (const [f, text] of Object.entries(files)) { const to = path.join(clone, 'tools', f); mkdirSync(path.dirname(to), { recursive: true }); writeFileSync(to, text); } };
  const commit = (message) => { git(clone, 'add', 'tools'); git(clone, 'commit', '-qm', message); };
  const log = path.join(home, 'ran.log');
  const run = (...a) => {
    writeFileSync(log, '');
    const env = { ...process.env, BOAT_GRAPHICS_LOCK: path.join(home, 'graphics.lock'), STAND_IN_LOG: log };
    delete env.BOAT_GRAPHICS_LOCK_TOKEN;
    const r = spawnSync(process.execPath, [nightly, '--inside', '--home', home, ...a], { cwd: clone, encoding: 'utf8', timeout: 120000, env });
    assert.equal(r.status, 0, r.stdout + r.stderr);
    return { said: r.stdout, ran: readFileSync(log, 'utf8').trim().split('\n'), line: readFileSync(path.join(home, 'summary.md'), 'utf8').trim().split('\n').at(-1) };
  };
  try {
    mkdirSync(clone);
    git(home, 'init', '-q', '--bare', origin);
    git(clone, 'init', '-q', '-b', 'develop');
    git(clone, 'remote', 'add', 'origin', origin);
    write(tools);
    commit('the tools');
    git(clone, 'push', '-q', 'origin', 'develop');
    use({ home, clone, git, write, commit, run });
  } finally { rmSync(home, { recursive: true, force: true }); }
}

test('two nights running: three answers in the summary, the flake kept, the red counted once', () => standIn(({ home, write, commit, run }) => {
  write({ 'check/guards.mjs': guards(false) });
  commit('the walk broken');
  const parts = ['--only', 'build,guards,net'];
  const first = run('--night', '2026-12-23', ...parts);
  assert.match(first.line, /^- 2026-12-23 at \w{7}, 0 min: 6 passed, 1 failed \(guard walk\), 2 did not run \(net hands: net\.mjs: a hands run needs at least 999 s, not 160; net hands-everything-new: net\.mjs: a hands run needs at least 999 s, not 160\), 1 failed at random, passed when run again \(guard hands\);/);
  assert.match(first.said, /two players, hands: did not run: net\.mjs/);
  assert.match(readFileSync(path.join(home, 'flakes.txt'), 'utf8'), /^2026-12-23 \| guard hands \| \w{10} \| first 1 \| again 1\n$/);
  const at = (what) => first.ran.findIndex((l) => l.startsWith(what));
  assert.ok(at('reopen.mjs open') < at('build.mjs') && at('build.mjs') < at('guards.mjs --out'));
  assert.ok(first.ran.findIndex((l) => /^guards\.mjs .*again/.test(l)) > first.ran.findLastIndex((l) => l.startsWith('net.mjs')));
  assert.match(first.ran.find((l) => /^guards\.mjs .*again/.test(l)), / walk hands$/);
  assert.ok(existsSync(path.join(home, '2026-12-23', 'index.html')));
  const second = run('--night', '2026-12-24', ...parts);
  assert.match(second.line, /0 failed, 2 did not run \(.*, 2 nights running\), .*1 known already, not counted again \(guard walk, red since 2026-12-23\)/);
  assert.equal(existsSync(path.join(home, 'graphics.lock')), false);
}));

test('the lock is let go before the first stage with no Unity in it, and the log and the report say when', () => standIn(({ home, write, commit, run }) => {
  write({ 'check/faults.mjs': logged("console.log('lock ' + fs.existsSync(process.env.BOAT_GRAPHICS_LOCK) + ' ' + !!process.env.BOAT_GRAPHICS_LOCK_TOKEN); fs.appendFileSync(process.env.STAND_IN_LOG, 'faults under the lock: ' + fs.existsSync(process.env.BOAT_GRAPHICS_LOCK) + '\\n');"), 'check/picked.mjs': logged(''), 'check/guards.mjs': guards(true).replace('const out =', "if (!a.includes('--list')) fs.appendFileSync(process.env.STAND_IN_LOG, 'guards under the lock: ' + fs.existsSync(process.env.BOAT_GRAPHICS_LOCK) + '\\n');\nconst out =") });
  commit('stand-ins that look at the lock');
  const r = run('--night', '2026-12-23', '--only', 'guards,core');
  assert.ok(r.ran.includes('guards under the lock: true'), r.ran.join('\n'));
  assert.ok(r.ran.includes('faults under the lock: false'), r.ran.join('\n'));
  const at = (what) => r.said.indexOf(what);
  assert.ok(at('graphics lock: taken') >= 0 && at('graphics lock: taken') < at('graphics lock: freed') && at('graphics lock: freed') < at('the core plain set: dotnet'), r.said);
  assert.match(readFileSync(path.join(home, '2026-12-23', 'nightly.log'), 'utf8'), /graphics lock: freed at/);
  assert.match(readFileSync(path.join(home, '2026-12-23', 'index.html'), 'utf8'), /The graphics lock: held \d\d:\d\d to \d\d:\d\d/);
}));

test("after a batch on another branch: its red is run on develop, where it passes, and the clone comes back to the branch", () => standIn(({ clone, git, write, commit, run }) => {
  git(clone, 'checkout', '-q', '-b', 'feature/T1-x');
  write({ 'check/guards.mjs': guards(false) });
  commit('the walk broken');
  const r = run('--night', '2026-12-23', '--after-batch', '--branch', 'feature/T1-x', '--only', 'build,guards');
  assert.match(r.line, /1 failed \(guard walk\), 0 did not run/);
  assert.equal(r.ran.filter((l) => l.startsWith('build.mjs')).length, 2);
  assert.match(readFileSync(path.join(clone, '..', '2026-12-23', 'night.json'), 'utf8'), /passed on develop: it is feature\/T1-x's/);
  assert.equal(git(clone, 'rev-parse', '--abbrev-ref', 'HEAD').trim(), 'feature/T1-x');
}));
