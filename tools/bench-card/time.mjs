// The clock of the three benches: --time draws thirty frames after ten to warm up and says what each part of one took on the driver's own clock, the middle and the worst tenth; --beside <commit or folder> draws the same view with another version's shaders in the same run, frame by frame by turns, so that a warm card favours neither.
import { execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, renameSync, rmSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { build, cardOf, cardSaid, hostRun } from './machine.mjs';
import { byTurns } from './steps.mjs';

const root = resolve(dirname(fileURLToPath(import.meta.url)), '../..');
const inside = 'unity/Assets/Boat/Scripts';
export const Warming = 10, Timed = 30, Frames = Warming + Timed;

export function timeAsked(args) {
  const rest = [...args], i = rest.indexOf('--beside'), beside = i < 0 ? null : rest.splice(i, 2)[1];
  if (i >= 0 && (!beside || beside.startsWith('--'))) throw new Error('--beside needs a commit or a folder');
  const at = rest.findIndex((a, k) => a === '--time' && !(rest[k + 1] !== undefined && Number.isFinite(Number(rest[k + 1])))), time = at >= 0 && rest.splice(at, 1).length > 0;
  return { rest, time: time || beside !== null, beside };
}

export function scriptsOf(said, into = join(build, 'beside')) {
  if (existsSync(said)) {
    const whole = join(resolve(said), inside);
    if (existsSync(whole)) return whole;
    if (existsSync(join(said, 'Sky/Shaders'))) return resolve(said);
    throw new Error(`${said} is neither a checkout of the game nor its Assets/Boat/Scripts`);
  }
  let sha;
  try {
    sha = execFileSync('git', ['rev-parse', '--verify', '--end-of-options', `${said}^{commit}`], { cwd: root, encoding: 'utf8', stdio: ['ignore', 'pipe', 'ignore'] }).trim();
  } catch {
    throw new Error(`--beside ${said}: no such folder, and no such commit here (fetch it first)`);
  }
  const folder = join(into, sha.slice(0, 12)), making = `${folder}-${process.pid}`;
  if (existsSync(folder)) return join(folder, inside);
  mkdirSync(making, { recursive: true });
  try {
    execFileSync('git', [`--work-tree=${making}`, 'checkout', sha, '--', `:(glob)${inside}/**/Shaders/**`], { cwd: root, env: { ...process.env, GIT_INDEX_FILE: join(making, 'index') }, stdio: ['ignore', 'ignore', 'pipe'] });
    renameSync(making, folder);
  } finally {
    rmSync(making, { recursive: true, force: true });
  }
  return join(folder, inside);
}

export function framesRead(text) {
  const seen = new Map(), rows = text.split('\n').filter(Boolean).map((l) => l.split(' '));
  for (const [round, range, scope, part, ms] of rows) {
    const frames = seen.get(scope) ?? seen.set(scope, new Map()).get(scope), key = `${round} ${range}`;
    const frame = frames.get(key) ?? frames.set(key, {}).get(key);
    frame[part] = (frame[part] ?? 0) + Number(ms);
  }
  return Object.fromEntries([...seen].map(([scope, frames]) => [scope, [...frames.values()]]));
}

export function summed(values) {
  const v = [...values].sort((a, b) => a - b), n = v.length, half = Math.floor(n / 2), worst = v.slice(n - Math.max(1, Math.round(n / 10)));
  return { middle: n % 2 ? v[half] : (v[half - 1] + v[half]) / 2, worst: worst.reduce((a, b) => a + b, 0) / worst.length };
}

export function partsOf(frames, warming = Warming) {
  const kept = frames.slice(warming), names = [...new Set(kept.flatMap((f) => Object.keys(f)))].filter((n) => n !== 'whole');
  if (!kept.length) throw new Error(`${frames.length} frames are too few to time after ${warming} to warm up`);
  const out = Object.fromEntries(names.map((n) => [n, summed(kept.map((f) => f[n] ?? 0))]));
  if (names.length) out['all parts'] = summed(kept.map((f) => names.reduce((a, n) => a + (f[n] ?? 0), 0)));
  out['the whole frame, waited for'] = summed(kept.map((f) => f.whole));
  return out;
}

const ms = (v) => (v === undefined ? '-' : v.toFixed(v < 10 ? 3 : 1));

export function table(times) {
  const { new: ours, old } = times, names = [...new Set([...Object.keys(old ?? {}), ...Object.keys(ours)])].sort((a, b) => /^(all|the) /.test(a) - /^(all|the) /.test(b));
  const change = (n) => (ours[n] && old[n]?.middle > 0 ? `${ours[n].middle >= old[n].middle ? '+' : ''}${((ours[n].middle / old[n].middle - 1) * 100).toFixed(1)}%` : '-');
  const rows = old
    ? [['ms a frame', 'old', 'new', 'change', 'old worst', 'new worst'], ...names.map((n) => [n, ms(old[n]?.middle), ms(ours[n]?.middle), change(n), ms(old[n]?.worst), ms(ours[n]?.worst)])]
    : [['ms a frame', 'middle', 'worst tenth'], ...names.map((n) => [n, ms(ours[n].middle), ms(ours[n].worst)])];
  const wide = rows[0].map((_, c) => Math.max(...rows.map((r) => r[c].length)));
  return rows.map((r) => r.map((v, c) => (c ? v.padStart(wide[c]) : v.padEnd(wide[c]))).join('  ')).join('\n');
}

export function timeTable(rows) {
  const names = Object.keys(rows), parts = [...new Set(names.flatMap((n) => Object.keys(rows[n].times.new)))], { card } = rows[names[0]], old = Boolean(rows[names[0]].times.old);
  const cell = (t, p) => (old ? `${ms(t.old[p]?.middle)} to ${ms(t.new[p]?.middle)}` : ms(t.new[p]?.middle));
  const worst = (t) => ms(t.new['all parts']?.worst ?? t.new['the whole frame, waited for'].worst);
  return [`On ${cardSaid(card)}, ms a frame${old ? ', old to new' : ''}:`, '', `| view | ${parts.join(' | ')} | worst tenth of all |${old ? ' picture moved, of 255 |' : ''}`, `|---|${'---|'.repeat(parts.length + 1 + old)}`,
    ...names.map((n) => `| ${n} | ${parts.map((p) => cell(rows[n].times, p)).join(' | ')} | ${worst(rows[n].times)} |${old ? ` ${rows[n].moved.most} |` : ''}`)].join('\n');
}

export function timesTaken(t, folder, versions) {
  for (const { seq } of versions) seq.filled();
  writeFileSync(join(folder, 'manifest.txt'), byTurns(versions.map(({ name, seq }) => ({ name, lines: seq.lines })), Frames).join('\n') + '\n');
  hostRun(t, folder);
  const frames = framesRead(readFileSync(join(folder, 'times.txt'), 'utf8')), card = cardOf(folder);
  return { card, times: Object.fromEntries(versions.map(({ name }) => [name, partsOf(frames[name])])) };
}

export function saidOf({ card, times }, beside) {
  return [`on ${cardSaid(card)}: ${Timed} frames after ${Warming} to warm up${beside ? `, by turns with ${beside}` : ''}`, table(times), ...(card.card ? [] : ['(the software driver: these say the clock works, not what a card would take)'])].join('\n');
}

export function movedBetween(a, b) {
  let most = 0, sum = 0, differ = 0;
  for (let i = 0; i < a.length; i++) {
    const d = Math.abs(a[i] - b[i]);
    if (d > most) most = d;
    if (d) differ++;
    sum += d;
  }
  return { most, mean: sum / Math.max(a.length, 1), share: differ / Math.max(a.length, 1) };
}
