#!/usr/bin/env node
// The health of the modules (#1789): each one's score from 1 to 10 and what costs it most, held against tools/work/health-known.txt at every commit (the lint) and kept a line a merge in tools/work/health-scores.txt; --slow asks the compiler for what the text cannot tell (tools/work/health-slow.mjs).
import { execFileSync } from 'node:child_process';
import { readFileSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { root } from '../lib/machine.mjs';
import { KnownFile, Poor, ScoresFile, beginsIn, costsOf, factsIn, healthFindings, healthOf, isGame, kept, keptOf, knownText, overdue, readScores, scoreLine, scoreOf, scoresOf } from './rules/health.mjs';
import { readMap } from './rules/modules.mjs';

const usage = `node tools/work/health.mjs                 each module's score and its numbers, the worst first
node tools/work/health.mjs --check         fails on what this change makes worse (the lint asks the same at every commit)
node tools/work/health.mjs --write <name>  keeps today's numbers where they are no worse, and adds the merge's line to ${ScoresFile}
node tools/work/health.mjs --accept <why>  the curator's: takes today's numbers as they are, worse ones too
node tools/work/health.mjs --slow          the slow mode, by the compiler: minutes, no Unity Editor, no graphics card
node tools/work/health.mjs --replay <day>  the merges since a day played again: which would have been stopped`;

export const formula = 'score = 10 - uses/8 - 0.5 log2(1 + reached in/10) - 0.2 log2(1 + reaches out/10) - 0.5 log2(1 + statics/10) - 300 long/max(lines, 2000) - 0.4 log2(1 + lines x used by/50000), from 1 to 10';

export function healthRule(texts, paths, read, touched) {
  const map = readMap(read('tools/work/modules.txt')), now = healthOf(factsIn(texts), map), known = kept(read(KnownFile));
  return { now, known, ...healthFindings(now, known, beginsIn(paths, texts, map), touched) };
}

const git = (...a) => execFileSync('git', ['-C', root, ...a], { encoding: 'utf8', maxBuffer: 1 << 28 });
const read = (p) => readFileSync(path.join(root, p), 'utf8');

function table({ modules }) {
  const row = (cells) => cells.map((c, i) => (i ? String(c).padStart(i > 8 ? 0 : 8) : String(c).padEnd(14))).join(' ');
  console.log(row(['module', 'score', 'files', 'lines', 'uses', 'used by', 'in', 'out', 'statics', '    long  costs most']));
  for (const [n, m] of [...modules].sort(([, a], [, b]) => scoreOf(a) - scoreOf(b))) console.log(row([n, scoreOf(m).toFixed(1), m.files, m.lines, m.uses.size, m.usedBy.size, m.reachedIn, m.reachesOut, m.statics, `${String(m.long).padStart(8)}  ${Object.entries(costsOf(m)).sort((a, b) => b[1] - a[1]).slice(0, 2).map(([k, c]) => `${k} ${c.toFixed(1)}`).join(', ')}`]));
  console.log(formula);
}

async function main(args) {
  if (args.includes('--help') || args.includes('-h')) { console.log(usage); return 0; }
  if (args[0] === '--slow') return (await import('./health-slow.mjs')).main(args.slice(1));
  if (args[0] === '--replay') return (await import('./rules/health-replay.mjs')).main(args[1] ?? '2026-12-16');
  const paths = git('ls-files', '--cached', '--others', '--exclude-standard').split('\n').filter(Boolean), texts = new Map();
  for (const p of paths) if (isGame(p)) try { texts.set(p, read(p)); } catch { }
  const readOr = (p) => { try { return read(p); } catch (e) { if (e.code === 'ENOENT') return ''; throw e; } };
  const { now, known, errors, better } = healthRule(texts, paths, readOr);
  const scores = scoresOf(now), today = new Date().toISOString().slice(0, 10), rows = readScores(readOr(ScoresFile));
  const accept = args[0] === '--accept', name = args[1];
  if (accept || args[0] === '--write') {
    if (!name) { console.log(usage); return 2; }
    if (!accept && errors.length) { for (const e of errors) console.log(`error: ${e.said}`); return 1; }
    writeFileSync(path.join(root, KnownFile), knownText(keptOf(now, accept ? null : known)));
    const head = readOr(ScoresFile) || `# The scores of the modules (#1789), a line a merge with the scores that moved: node tools/work/health.mjs --write <name>.\n# ${formula}\n`;
    writeFileSync(path.join(root, ScoresFile), `${head}${scoreLine(today, name, scores, rows.at(-1)?.scores)}\n`);
    console.log(`wrote ${KnownFile} and ${ScoresFile}`);
    return 0;
  }
  const late = overdue(rows, scores, today), poor = [...scores].filter(([, s]) => s < Poor);
  if (late.length) console.log(`UNDER ${Poor} FOR A MONTH AND NOT RISEN: ${late.join('; ')}`);
  if (args[0] === '--check') {
    for (const b of better) console.log(`note: health: ${b}`);
    for (const e of errors) console.log(`error: ${e.said}`);
    console.log(errors.length ? `${errors.length} error(s)` : 'no module is worse');
    return errors.length ? 1 : 0;
  }
  table(now);
  console.log(`under ${Poor}, to rise within a month: ${poor.map(([n, s]) => `${n} ${s.toFixed(1)}`).join(', ') || 'none'}`);
  return 0;
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) process.exitCode = await main(process.argv.slice(2));
