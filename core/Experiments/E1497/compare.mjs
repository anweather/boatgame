// Experiment #1497: holds each long class's files run (run.mjs's results) against the files a round's picker, the pass record and long.mjs say it reads, and costs the over-picks over the last month's merges into develop.
import { execFileSync } from 'node:child_process';
import { existsSync, readFileSync, readdirSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { load } from '../../../tools/check/picked.mjs';
import { layout, pickProjects, pickLong } from '../../../tools/lib/testprojects.mjs';
import { inputsOf } from '../../../tools/lib/longpass.mjs';
import { longTests, namedBy } from '../../../tools/lib/longnamed.mjs';
import { developTip } from '../../../tools/lib/branches.mjs';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..', '..', '..');
const folder = path.join(root, 'docs/research/experiments/1497-test-map');
const since = process.argv[2] ?? '2026-11-22';

const ctx = load(root);
const L = layout(ctx);
const asked = { ...ctx, layout: L, before: () => null };
const isGame = (f) => !!ctx.s.units.get(f)?.game;
const isCode = (f) => f.endsWith('.cs');
const read = (f) => { try { return readFileSync(path.join(root, f), 'utf8'); } catch { return null; } };
const named = longTests(read);

const picks = new Map();
function pickOf(changed) {
  const key = changed.join('\n');
  if (!picks.has(key)) {
    const r = pickProjects(changed, asked);
    const lr = pickLong(changed, r, asked);
    picks.set(key, { all: !!r.everything, whole: new Set(lr.whole), classes: new Map(lr.classes.map((x) => [x.c, x.p])) });
  }
  return picks.get(key);
}
const picksClass = (pk, c, p) => pk.all || pk.whole.has(p) || pk.classes.has(c);

const runs = readdirSync(path.join(folder, 'runs')).filter((f) => f.endsWith('.json')).map((f) => JSON.parse(readFileSync(path.join(folder, 'runs', f), 'utf8'))).map((r) => ({ ...r, lines: r.files, files: Object.keys(r.files) })).sort((a, b) => a.class.localeCompare(b.class));
const isFiller = (f) => /RuntimeInitializeOnLoadMethod/.test(read(f) ?? '');
const kind = (f, r) => f.startsWith('core/UnityMath/') ? 'the stand-ins for Unity' : isFiller(f) ? `a start-up filler, ${r.lines[f]} lines run` : `${r.lines[f]} lines run`;
const gameFiles = [...ctx.s.units].filter(([, u]) => u.game).map(([f]) => f);

const byRun = new Map(runs.map((r) => [r.class, r]));
const rows = [];
for (const r of runs) {
  const ran = new Set(r.files.filter(isCode));
  const passRecord = new Set(inputsOf(r.file, r.project, ctx, L));
  const misses = [], wholeOnly = [], recordMisses = [], namedMisses = [];
  for (const f of ran) {
    if (f === r.file || !ctx.s.units.has(f) && !existsSync(path.join(root, f))) continue;
    const pk = pickOf([f]);
    if (!pk.classes.has(r.class)) (picksClass(pk, r.class, r.project) ? wholeOnly : misses).push(f);
    if (!passRecord.has(f)) recordMisses.push(f);
    if (isGame(f) && !namedBy(named, [f]).some((x) => x.c === r.class)) namedMisses.push(f);
  }
  const overPicks = gameFiles.filter((g) => !ran.has(g) && pickOf([g]).classes.has(r.class));
  const pickedGame = gameFiles.filter((g) => pickOf([g]).classes.has(r.class));
  rows.push({ class: r.class, project: r.project, seconds: r.seconds, results: r.results, ranGame: [...ran].filter(isGame).length, ranOther: [...ran].filter((f) => !isGame(f)).length, pickedGame: pickedGame.length, misses, wholeOnly, recordMisses, namedMisses: namedMisses.length, overPicks });
}

const g = (...a) => execFileSync('git', ['-C', root, ...a], { encoding: 'utf8', maxBuffer: 1 << 28 });
const merges = g('log', '--first-parent', `--since=${since}`, '--format=%H %cs', developTip).split('\n').filter(Boolean).map((l) => l.split(' '));
const byClass = new Map(rows.map((x) => [x.class, x]));
const ranOf = new Map(runs.map((r) => [r.class, new Set(r.files)]));
const month = { merges: merges.length, picked: 0, needed: 0, overMinutes: 0, missedRuns: 0, all: 0, perClass: new Map(), perMerge: [] };
for (const [sha, day] of merges) {
  const changed = g('diff', '--name-only', '--no-renames', `${sha}^1`, sha).split('\n').filter((f) => f && existsSync(path.join(root, f)));
  if (!changed.length) continue;
  const pk = pickOf(changed);
  if (pk.all) { month.all++; month.perMerge.push({ sha: sha.slice(0, 9), day, all: true }); continue; }
  let over = 0, missed = [];
  for (const r of runs) {
    const picked = picksClass(pk, r.class, r.project);
    const needed = changed.some((f) => ranOf.get(r.class).has(f) || f === r.file) || pk.whole.has(r.project) || (picked && changed.some((f) => !isCode(f)));
    if (picked) month.picked++;
    if (needed) month.needed++;
    if (picked && !needed) {
      over += r.seconds;
      const c = month.perClass.get(r.class) ?? { merges: 0, seconds: 0 };
      month.perClass.set(r.class, { merges: c.merges + 1, seconds: c.seconds + r.seconds });
    }
    if (needed && !picked) missed.push(r.class);
  }
  month.overMinutes += over / 60;
  month.missedRuns += missed.length;
  month.perMerge.push({ sha: sha.slice(0, 9), day, overMinutes: +(over / 60).toFixed(1), missed });
}

const mins = (s) => (s / 60).toFixed(1);
const out = [];
out.push(`${runs.length} long classes measured; ${merges.length} first-parent commits on develop since ${since}.`, '');
out.push('| class | project | run s | tests | game files run | other files run | game files the picker gives | misses | only by whole project | over-picks | pass record misses | long.mjs misses |', '|---|---|---|---|---|---|---|---|---|---|---|---|');
for (const x of rows) out.push(`| ${x.class} | ${x.project.split('/')[1]} | ${x.seconds} | ${x.results ? `${x.results.passed}/${x.results.failed}/${x.results.skipped}` : '?'} | ${x.ranGame} | ${x.ranOther} | ${x.pickedGame} | ${x.misses.length} | ${x.wholeOnly.length} | ${x.overPicks.length} | ${x.recordMisses.length} | ${x.namedMisses} |`);
out.push('', '## Misses: a file the class runs whose change would not pick it', '');
const missList = rows.flatMap((x) => x.misses.map((f) => ({ f, c: x.class, k: kind(f, byRun.get(x.class)) })));
for (const [f, cs] of Object.entries(Object.groupBy(missList, (m) => m.f)).sort()) out.push(`- \`${f}\` (${isFiller(f) ? 'a start-up filler' : f.startsWith('core/UnityMath/') ? 'a stand-in for Unity' : 'used'}): ${cs.map((m) => `${m.c} (${m.k.replace(/^.*?(\d+ lines run)$/, '$1')})`).join(', ')}`);
if (!missList.length) out.push('none');
out.push('', '## Pass record misses: a file the class runs that its hash leaves out', '');
const recList = rows.flatMap((x) => x.recordMisses.map((f) => ({ f, c: x.class })));
for (const [f, cs] of Object.entries(Object.groupBy(recList, (m) => m.f)).sort()) out.push(`- \`${f}\`: ${cs.map((m) => m.c).join(', ')}`);
if (!recList.length) out.push('none');
out.push('', `## The month: ${month.merges} commits, ${month.all} ran everything`, '');
out.push(`- class runs the picker asked for: ${month.picked}; class runs the coverage map would ask for: ${month.needed}`);
out.push(`- over-picked minutes (as measured here, under the collector): ${month.overMinutes.toFixed(1)} in the month, ${(month.overMinutes / Math.max(1, month.merges - month.all)).toFixed(1)} a commit that did not run everything`);
out.push(`- class runs missed by the picker that the map would have asked for: ${month.missedRuns}`, '');
out.push('| class | over-picked in merges | minutes |', '|---|---|---|');
for (const [c, v] of [...month.perClass].sort((a, b) => b[1].seconds - a[1].seconds)) out.push(`| ${c} | ${v.merges} | ${mins(v.seconds)} |`);
out.push('', '| commit | day | over-picked minutes | classes missed |', '|---|---|---|---|');
for (const m of month.perMerge) out.push(`| ${m.sha} | ${m.day} | ${m.all ? 'everything' : m.overMinutes} | ${m.all ? '' : m.missed.join(', ')} |`);
writeFileSync(path.join(folder, 'table.md'), out.join('\n') + '\n');
writeFileSync(path.join(folder, 'compared.json'), JSON.stringify({ rows, month: { ...month, perClass: Object.fromEntries(month.perClass) } }, null, 1) + '\n');
console.log(out.slice(0, rows.length + 4).join('\n'));
console.log(`misses ${missList.length}, pass record misses ${recList.length}, over-picked minutes ${month.overMinutes.toFixed(1)}`);
