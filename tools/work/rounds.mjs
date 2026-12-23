#!/usr/bin/env node
// Round times on a prototype line (#1542, docs/work/prototype-mode.md): a look branch's commits whose subjects begin "#<issue> round <n>", each round's minutes since the one before, the median, a round over 30 minutes and a median doubled against the first five flagged; with the step log (tools/lib/steps.mjs) each round split into build, measure and learn, and the time summed by tool; --checks the merge's checks, how many need the engine, with seconds each.
import { execFileSync } from 'node:child_process';
import { existsSync, readFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { readRounds, roundTimes, readSteps, roundParts, stepTotals, checksCount } from '../lib/prototype.mjs';
import { logPath } from '../lib/steps.mjs';
import { developTip } from '../lib/branches.mjs';

const root = join(dirname(fileURLToPath(import.meta.url)), '..', '..');
const usage = `node tools/work/rounds.mjs [branch] [--base <commit>] [--most 30] [--log <file>]
  each round's minutes since the one before (commits "#<issue> round <n>" since the branch left ${developTip}), the median,
  a round over --most minutes and a median doubled against the first five flagged; with the step log (${logPath({})})
  each round's build, measure and learn, and the time by tool
node tools/work/rounds.mjs --checks   the merge's checks: how many need the engine and how many run without it, seconds each`;

const git = (...a) => execFileSync('git', ['-C', root, ...a], { encoding: 'utf8', maxBuffer: 1 << 28 });

export function readCommits(text) {
  return String(text).split('\n').filter(Boolean).map((l) => {
    const [commit, seconds, ...subject] = l.split('\t');
    return { commit, at: Number(seconds) * 1000, subject: subject.join('\t') };
  });
}

const mmss = (s) => `${Math.floor(s / 60)}:${String(Math.round(s % 60)).padStart(2, '0')}`;

export function report({ branch, commits, steps = null, most = 30 }) {
  const out = [];
  const rounds = readRounds(commits);
  if (!rounds.length) return [`${branch}: no round commits ("#<issue> round <n>: ...")`];
  const t = roundTimes(rounds, { most });
  out.push(`${branch}: ${rounds.length} rounds`);
  for (const r of t.rows) out.push(`  round ${String(r.round).padStart(3)} #${r.issue}  ${r.minutes === null ? '   first' : `${r.minutes.toFixed(1).padStart(6)} min`}  ${r.commit.slice(0, 9)} ${r.subject.slice(0, 70)}`);
  out.push(`median ${t.median === null ? '-' : t.median.toFixed(1)} min a round; the first five rounds' ${t.early === null ? '-' : t.early.toFixed(1)} min`);
  if (steps) {
    const mine = steps.filter((s) => !s.branch || s.branch === branch);
    const parts = roundParts(rounds, mine);
    out.push('the loop by round (minutes:seconds): build, measure (pictures and checks), learn (the wait to the next round)');
    for (const p of parts) out.push(`  round ${String(p.round).padStart(3)}  build ${mmss(p.build).padStart(6)}  measure ${mmss(p.measure).padStart(6)}  learn ${mmss(p.learn).padStart(6)}  of ${mmss(p.total)}`);
    const sum = (k) => parts.reduce((a, p) => a + p[k], 0);
    const all = sum('total') || 1;
    out.push(`the loop in all: build ${mmss(sum('build'))} (${Math.round((100 * sum('build')) / all)}%), measure ${mmss(sum('measure'))} (${Math.round((100 * sum('measure')) / all)}%), learn ${mmss(sum('learn'))} (${Math.round((100 * sum('learn')) / all)}%)`);
    const from = rounds[0].at;
    for (const r of stepTotals(mine.filter((s) => s.at >= from))) out.push(`  ${r.key}: ${r.runs} runs, ${mmss(r.seconds)} in all, median ${Math.round(r.median)} s`);
  } else out.push('no step log here: build, measure and learn not split');
  for (const f of t.flags) out.push(`FLAG: ${f}`);
  return out;
}

function flag(args, name) {
  const at = args.indexOf(name);
  return at >= 0 ? args[at + 1] : undefined;
}

async function main() {
  const args = process.argv.slice(2);
  const logFile = flag(args, '--log') ?? logPath();
  const steps = existsSync(logFile) ? readSteps(readFileSync(logFile, 'utf8')) : null;
  if (args.includes('--checks')) {
    const { checksOf } = await import('./merge.mjs');
    const c = checksCount(checksOf(), steps ?? []);
    console.log(`the merge's checks (tools/work/merge.mjs): ${c.total}; ${c.engine} need the engine, ${c.plain} run without it`);
    for (const r of c.rows) console.log(`  ${r.name}: ${r.needsEngine ? 'needs the engine' : 'no engine'}, ${r.seconds === null ? 'no time in the log' : `median ${Math.round(r.seconds)} s`}`);
    return;
  }
  const valued = new Set(['--base', '--most', '--log']);
  const plain = args.filter((a, i) => !a.startsWith('--') && !valued.has(args[i - 1]));
  if (plain.length > 1 || args.some((a) => a.startsWith('--') && !valued.has(a) && a !== '--checks')) { console.log(usage); process.exit(1); }
  const branch = plain[0] ?? git('rev-parse', '--abbrev-ref', 'HEAD').trim();
  const base = flag(args, '--base') ?? git('merge-base', branch, developTip).trim();
  const commits = readCommits(git('log', '--reverse', '--format=%H%x09%ct%x09%s', `${base}..${branch}`));
  for (const l of report({ branch: branch.replace(/^origin\//, ''), commits, steps, most: Number(flag(args, '--most') ?? 30) })) console.log(l);
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) main();
