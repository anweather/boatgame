// The scripted run's file (tools/check/tour.mjs): the commit line, the game's lines, and the closing line that sums the run up in one number, the same one tools/tour.sh made with sha1sum.
import { spawnSync } from 'node:child_process';
import { createHash } from 'node:crypto';
import { existsSync, readdirSync, readFileSync, statSync } from 'node:fs';
import path from 'node:path';

export const wallLine = /^\(the tour took /;
export const slowest = /slowest frame -?\d* ms/;
export const hashLine = 'the run in one number: ';
export const cutShort = 'cut short: the game did not finish in';
export const stoppedEarly = 'the game stopped before the end of the run:';
export const wasCutShort = (text) => text.split('\n').some((l) => l.startsWith(cutShort) || l.startsWith(stoppedEarly));
export const swimOrWrapEnd = /^errors in the log: /;

export function closed(text) {
  const lines = gameLines(text).filter((l) => l.trim() !== '' && !l.startsWith(hashLine));
  const last = lines.at(-1) ?? '';
  return wallLine.test(last) || swimOrWrapEnd.test(last);
}

export function runEnding(runText, code, seconds) {
  if (code === null) return `${cutShort} ${seconds} s of the clock and was stopped\n`;
  if (code === 0 && closed(runText)) return '';
  const last = gameLines(runText).filter((l) => l.trim() !== '').at(-1);
  return `${stoppedEarly} its exit code ${code}, its last line: ${last ? last.slice(0, 160) : '(none)'}\n`;
}

export const firstMastHeld = (text) => /^9 the first crossing: .*, the mast held/m.test(text);

export function runFaults(text) {
  const faults = [];
  const ended = text.split('\n').find((l) => l.startsWith(cutShort) || l.startsWith(stoppedEarly));
  if (ended) faults.push(ended.startsWith(cutShort) ? `the run cut short: ${ended}` : ended);
  if (firstMastHeld(text)) faults.push('the first crossing: the gust did NOT break the mast (line 9)');
  const start = text.split('\n').find((l) => l.startsWith('0 the start aboard'));
  if (!start) faults.push('the start aboard: its game wrote no line (line 0)');
  else if (!/\| upright$/.test(start)) faults.push('the start aboard: the raft did NOT stay upright (line 0)');
  for (const l of text.split('\n')) if (/^\d+ [^|]*: 0 s \|/.test(l)) faults.push(`over before it began, and nothing measured: ${l.slice(0, l.indexOf(':'))}`);
  return faults;
}

export function summed(lines) {
  const kept = lines.filter((l) => !wallLine.test(l)).map((l) => l.replace(slowest, 'slowest frame _ ms'));
  const text = kept.length ? kept.join('\n') + '\n' : '';
  return createHash('sha1').update(text).digest('hex').slice(0, 12);
}

export function gameLines(run) {
  if (!run) return [];
  const lines = run.split('\n');
  if (lines.at(-1) === '') lines.pop();
  return lines;
}

export function tourFile(commit, run) {
  const lines = gameLines(run);
  return [commit, ...lines, hashLine + summed(lines)].join('\n') + '\n';
}

export function hashOf(fileText) {
  const lines = gameLines(fileText).slice(1);
  if (lines.at(-1)?.startsWith(hashLine)) lines.pop();
  return summed(lines);
}

export function changedSince(dir, since, kinds = ['.cs', '.shader', '.hlsl', '.compute', '.unity']) {
  let entries;
  try { entries = readdirSync(dir, { withFileTypes: true }); } catch { return false; }
  for (const e of entries) {
    const p = path.join(dir, e.name);
    if (e.isDirectory()) { if (changedSince(p, since, kinds)) return true; }
    else if (kinds.some((k) => e.name.endsWith(k))) { try { if (statSync(p).mtimeMs >= since) return true; } catch { } }
  }
  return false;
}

export const buildMark = (n) => `the build begun, ${n}`;

function saidSince(logs, mark, words) {
  let from = -1;
  logs.forEach((m, i) => { if (m.includes(mark)) from = i; });
  return logs.slice(from + 1).filter((m) => m.includes(words)).pop() ?? null;
}

export const buildSaid = (logs, mark, name) => saidSince(logs, mark, `${name} build`);

export const buildLooks = (logs, mark, name) => saidSince(logs, mark, `${name} looks: `)?.split('\n')[0] ?? null;

export const buildWorked = (said) => typeof said === 'string' && said.includes(' build: Succeeded');

export const buildParts = ['unity/Assets', 'unity/Packages', 'unity/ProjectSettings', 'packages'];

export function buildSource(root, parts = buildParts) {
  const git = (args, input) => spawnSync('git', ['-C', root, ...args], { encoding: 'utf8', input, maxBuffer: 1 << 30 });
  if (git(['rev-parse', '--git-dir']).status !== 0) return null;
  const trees = git(['ls-tree', 'HEAD', '--', ...parts]).stdout ?? '';
  const changed = git(['diff', 'HEAD', '--binary', '--no-color', '--no-ext-diff', '--', ...parts]).stdout ?? '';
  const added = (git(['ls-files', '-z', '--others', '--exclude-standard', '--', ...parts]).stdout ?? '').split('\0').filter(Boolean);
  const addedHashes = added.length ? git(['hash-object', '--stdin-paths'], added.join('\n') + '\n').stdout ?? '' : '';
  const sum = createHash('sha1').update(trees).update('\0').update(changed).update('\0').update(added.join('\n')).update('\0').update(addedHashes);
  return 'built from ' + sum.digest('hex');
}

export function needsBuild(game, stamp, assets, source = null) {
  if (!existsSync(game) || !existsSync(stamp)) return true;
  if (source !== null && readFileSync(stamp, 'utf8').trim() !== source) return true;
  return changedSince(assets, statSync(stamp).mtimeMs);
}

export function difference(a, b) {
  const run = (cmd, list) => spawnSync(cmd, list, { encoding: 'utf8', maxBuffer: 1 << 26 });
  let d = run('diff', [a, b]);
  if (d.error) d = run('git', ['diff', '--no-index', '--no-color', '-U0', a, b]);
  return (d.stdout ?? '').split('\n').filter((l, i, all) => l !== '' || i < all.length - 1).map((l) => l.slice(0, 240));
}
