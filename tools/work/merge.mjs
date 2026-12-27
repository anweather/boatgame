#!/usr/bin/env node
// The curator's merge (T163): finished branches merged onto the tip of develop with --no-ff, every gate run on the result, and develop pushed only when all pass and the tip has not moved; then the backlog's statuses.
import { spawnSync } from 'node:child_process';
import { existsSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { developBranch, developTip, mainBranch, remote } from '../lib/branches.mjs';
import { logStep } from '../lib/steps.mjs';

export const trailersEnv = 'BOAT_MERGE_TRAILERS';
const usage = `node tools/work/merge.mjs <branch> "<message>" [--more <branch> "<message>" ...] [--set <id> <status> ...]
    [--trailer "Key: value" ...] [--dry-run]
  Fetches, detaches at ${developTip} and merges each branch in order (git merge --no-ff; ${remote}/<branch> when the
  remote has it, else the local branch), each with its message ("Merge <branch>: " put before it unless it starts
  "Merge ") and the trailers. Then the gates, stopping at the first that fails:
    test-projects  node tools/check/test-projects.mjs --write leaves the tree clean
    lint           node tools/work/lint.mjs --full ends "no errors" (the full lint, whatever the branch: #1542)
    tools-tests    node --test "tools/**/*.test.mjs" shows "# fail 0"
    core-tests     dotnet test core has no failed project
  Only if all pass and ${developTip} is still an ancestor of HEAD after a fresh fetch: git push ${remote} HEAD:${developBranch},
  with the modules' health kept in a small commit of its own (node tools/work/health.mjs --write: the scores' line, #1789),
  then node tools/work/backlog.mjs set <id> <status> for each --set. A failure pushes nothing, names the gate with its
  failing lines and exits 1. --dry-run runs everything but the push and the statuses.
  The trailers come from --trailer (repeated) or ${trailersEnv} (one "Key: value" a line); there is no default.
  Never a force-push, never ${mainBranch}, never --no-verify. HEAD is left detached at the result.`;

const trailerPattern = /^[A-Za-z][A-Za-z0-9-]*: \S.*$/;

export function parseArgs(argv, env = {}) {
  const merges = [];
  const sets = [];
  const trailers = [];
  let dryRun = false;
  const errors = [];
  for (let i = 0; i < argv.length; i++) {
    const a = argv[i];
    if (a === '--dry-run') dryRun = true;
    else if (a === '--set') { sets.push({ id: argv[i + 1], status: argv[i + 2] }); i += 2; }
    else if (a === '--trailer') { trailers.push(argv[i + 1]); i += 1; }
    else if (a === '--more') { merges.push({ branch: argv[i + 1], message: argv[i + 2] }); i += 2; }
    else if (a.startsWith('--')) errors.push(`unknown option ${a}`);
    else if (!merges.length) { merges.push({ branch: a, message: argv[i + 1] }); i += 1; }
    else errors.push(`unexpected ${a}: name a second branch with --more <branch> "<message>"`);
  }
  if (!trailers.length && env[trailersEnv]) trailers.push(...String(env[trailersEnv]).split(/\r?\n/).map((l) => l.trim()).filter(Boolean));
  if (!merges.length) errors.push('no branch to merge');
  for (const m of merges) {
    if (!m.branch || m.branch.startsWith('--')) errors.push('a branch is missing its name');
    else if (!m.message || m.message.startsWith('--')) errors.push(`${m.branch}: no message`);
  }
  for (const s of sets) if (!s.id || !s.status || s.id.startsWith('--') || s.status.startsWith('--')) errors.push('--set takes <id> <status>');
  if (!trailers.length) errors.push(`no trailers: pass --trailer "Key: value" or set ${trailersEnv}`);
  for (const t of trailers) if (!t || !trailerPattern.test(t)) errors.push(`not a trailer: "${t ?? ''}" (Key: value)`);
  return { merges, sets, trailers, dryRun, errors };
}

export const messageFor = (branch, message, trailers) =>
  `${/^Merge /.test(message) ? message : `Merge ${branch}: ${message}`}\n\n${trailers.join('\n')}\n`;

const lines = (text) => String(text ?? '').split(/\r?\n/);
const tail = (list, n = 40) => list.filter((l) => l.trim()).slice(-n);

export function judgeTests({ code, out }) {
  const all = lines(out);
  const ran = Math.max(0, ...all.map((l) => Number(/^# tests (\d+)\s*$/.exec(l)?.[1] ?? 0)));
  if (code === 0 && ran > 0 && all.some((l) => /^# fail 0\s*$/.test(l))) return { ok: true };
  if (code === 0 && !ran) return { ok: false, lines: ['no test ran', ...tail(all, 5)] };
  const failing = all.filter((l) => /^\s*not ok /.test(l) || /^# (fail|cancelled) /.test(l));
  return { ok: false, lines: failing.length ? failing.slice(0, 40) : tail(all) };
}

export function judgeLint({ code, out }) {
  const all = lines(out);
  const last = all.filter((l) => l.trim()).pop();
  if (code === 0 && last?.trim() === 'no errors') return { ok: true };
  const failing = all.filter((l) => /^error[: ]/.test(l) || /\d+ error\(s\)/.test(l));
  return { ok: false, lines: failing.length ? failing.slice(0, 40) : tail(all) };
}

const restProject = /\bBoat\.Rest\.Tests\.dll\b/;
const ranIn = (line) => Number((/\bTotal:\s*(\d+)/.exec(line) ?? /\bPassed:\s*(\d+)/.exec(line))?.[1] ?? 0);

export function judgeCore({ code, out }) {
  const all = lines(out);
  const failing = all.filter((l) => /^\s*Failed!/.test(l) || /^\s*Failed \S/.test(l) || /\berror [A-Z]+\d+:/.test(l) || /\[FAIL\]/.test(l));
  const passed = all.filter((l) => /^\s*Passed!/.test(l));
  const empty = all.filter((l) => (/No test is available/.test(l) || (/^\s*Passed!/.test(l) && ranIn(l) === 0)) && !restProject.test(l));
  if (code === 0 && !failing.length && passed.length && !empty.length) return { ok: true };
  if (code === 0 && !failing.length) return { ok: false, lines: ['no test ran in a project', ...(empty.length ? empty : tail(all, 5))] };
  return { ok: false, lines: failing.length ? failing.slice(0, 40) : tail(all) };
}

const run = (cwd, cmd, args) => {
  const r = spawnSync(cmd, args, { cwd, encoding: 'utf8', maxBuffer: 1 << 28, env: { ...process.env, NODE_NO_WARNINGS: '1' } });
  if (r.error) return { code: -1, out: String(r.error.message), stdout: '', stderr: '' };
  return { code: r.status, out: `${r.stdout ?? ''}\n${r.stderr ?? ''}`, stdout: r.stdout ?? '', stderr: r.stderr ?? '' };
};
const git = (cwd, ...args) => run(cwd, 'git', args);
const tracked = (cwd) => tail(lines(git(cwd, 'status', '--porcelain', '--untracked-files=no').stdout), 1000);

export const defaultGates = [
  {
    name: 'test-projects',
    run: (cwd) => {
      const r = run(cwd, process.execPath, ['tools/check/test-projects.mjs', '--write']);
      if (r.code !== 0) return { ok: false, lines: tail(lines(r.out)) };
      const dirty = tracked(cwd);
      return dirty.length ? { ok: false, lines: ['check/test-projects.mjs --write changed the tree (core/GameModules.props is stale):', ...dirty] } : { ok: true };
    },
  },
  { name: 'lint', run: (cwd) => judgeLint(run(cwd, process.execPath, ['tools/work/lint.mjs', '--full'])) },
  { name: 'tools-tests', run: (cwd) => judgeTests(run(cwd, process.execPath, ['--test', 'tools/**/*.test.mjs'])) },
  { name: 'core-tests', run: (cwd) => judgeCore(run(cwd, 'dotnet', ['test', 'core'])) },
];

export const gateTool = (name) => `merge:${name}`;
export const checksOf = (gates = defaultGates) => gates.map((g) => ({ name: g.name, tool: gateTool(g.name), needsEngine: !!g.needsEngine }));

export function setWithBacklog(cwd, id, status) {
  const r = run(cwd, process.execPath, ['tools/work/backlog.mjs', 'set', id, status]);
  return { ok: r.code === 0, lines: tail(lines(r.out), 10) };
}

export function keptHealth(cwd, name, trailers) {
  if (!existsSync(path.join(cwd, 'tools/work/health.mjs'))) return { ok: true, said: null };
  const r = run(cwd, process.execPath, ['tools/work/health.mjs', '--write', name]);
  if (r.code !== 0) return { ok: false, lines: tail(lines(r.out)) };
  const files = ['tools/work/health-known.txt', 'tools/work/health-scores.txt'];
  if (git(cwd, 'add', '--', ...files).code !== 0 || git(cwd, 'diff', '--cached', '--quiet').code === 0) return { ok: true, said: null };
  const made = git(cwd, 'commit', '--quiet', '-m', `The modules' health kept after ${name}\n\n${trailers.join('\n')}\n`);
  return made.code === 0 ? { ok: true, said: 'the modules\' health kept' } : { ok: false, lines: tail(lines(made.out)) };
}

export function mergeAndPush({ cwd, merges, sets = [], trailers, dryRun = false, gates = defaultGates, setStatus = setWithBacklog, keepHealth = keptHealth, log = console.log, step = logStep }) {
  const fail = (gate, failing) => {
    log(`FAILED at ${gate}; nothing pushed`);
    for (const l of failing ?? []) log(`  ${l}`);
    return { ok: false, gate, lines: failing ?? [], pushed: false };
  };
  if (!trailers?.length) return fail('trailers', [`no trailers: pass --trailer "Key: value" or set ${trailersEnv}`]);
  const dirty = tracked(cwd);
  if (dirty.length) return fail('clean tree', ['uncommitted changes in the clone:', ...dirty]);
  const fetched = git(cwd, 'fetch', '--quiet', remote);
  if (fetched.code !== 0) return fail('fetch', tail(lines(fetched.out)));
  const detach = git(cwd, 'checkout', '--quiet', '--detach', developTip);
  if (detach.code !== 0) return fail('detach', tail(lines(detach.out)));
  const base = git(cwd, 'rev-parse', 'HEAD').stdout.trim();
  log(`detached at ${developTip} ${base.slice(0, 9)}`);
  for (const { branch, message } of merges) {
    const remoteRef = `${remote}/${branch}`;
    const ref = git(cwd, 'rev-parse', '--verify', '--quiet', `refs/remotes/${remoteRef}`).code === 0 ? remoteRef
      : git(cwd, 'rev-parse', '--verify', '--quiet', `refs/heads/${branch}`).code === 0 ? branch : null;
    if (!ref) return fail(`merge ${branch}`, [`no branch ${branch} here or on ${remote}`]);
    const merged = git(cwd, 'merge', '--no-ff', '--quiet', '-m', messageFor(branch, message, trailers), ref);
    if (merged.code !== 0) {
      const conflicts = lines(git(cwd, 'diff', '--name-only', '--diff-filter=U').stdout).filter(Boolean);
      git(cwd, 'merge', '--abort');
      return fail(`merge ${branch}`, conflicts.length ? ['conflicts in:', ...conflicts] : tail(lines(merged.out)));
    }
    log(`merged ${ref}`);
  }
  for (const gate of gates) {
    const started = Date.now();
    const r = gate.run(cwd);
    step({ tool: gateTool(gate.name), part: 'check', seconds: (Date.now() - started) / 1000, cwd });
    if (!r.ok) return fail(gate.name, r.lines);
    log(`passed ${gate.name} (${Math.round((Date.now() - started) / 1000)} s)`);
  }
  const again = git(cwd, 'fetch', '--quiet', remote);
  if (again.code !== 0) return fail('fetch', tail(lines(again.out)));
  if (git(cwd, 'merge-base', '--is-ancestor', developTip, 'HEAD').code !== 0)
    return fail('develop moved', [`${developTip} has commits this merge does not hold; run it again on the new tip`]);
  if (dryRun) {
    const head = git(cwd, 'rev-parse', 'HEAD').stdout.trim();
    log(`dry run: every gate passed at ${head.slice(0, 9)}; nothing pushed, no status set`);
    return { ok: true, pushed: false, head };
  }
  const health = keepHealth(cwd, merges.map((m) => m.branch).join(', '), trailers);
  if (!health.ok) return fail('health', health.lines);
  if (health.said) log(health.said);
  const head = git(cwd, 'rev-parse', 'HEAD').stdout.trim();
  const pushed = git(cwd, 'push', '--quiet', remote, `HEAD:refs/heads/${developBranch}`);
  if (pushed.code !== 0) return fail('push', tail(lines(pushed.out)));
  log(`pushed ${head.slice(0, 9)} to ${remote}/${developBranch}`);
  const unset = [];
  for (const { id, status } of sets) {
    const r = setStatus(cwd, id, status);
    if (r.ok) log(`${id} set ${status}`);
    else unset.push(`${id} not set ${status}: ${(r.lines ?? []).join(' ')}`);
  }
  for (const u of unset) log(u);
  return { ok: !unset.length, pushed: true, head, unset };
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const argv = process.argv.slice(2);
  if (!argv.length || argv.includes('--help') || argv.includes('-h')) { console.log(usage); process.exit(argv.length ? 0 : 1); }
  const opts = parseArgs(argv, process.env);
  if (opts.errors.length) { for (const e of opts.errors) console.error(e); console.error('node tools/work/merge.mjs --help'); process.exit(1); }
  const root = path.join(path.dirname(fileURLToPath(import.meta.url)), '..', '..');
  const result = mergeAndPush({ cwd: root, ...opts });
  process.exit(result.ok ? 0 : 1);
}
