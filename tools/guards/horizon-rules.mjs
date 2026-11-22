// Guards (T54): the horizon's four rules read from the built game's own pictures of the horizon set (tools/horizon-views.txt, T53, taken by node tools/views.mjs): never black, never flat, the sea meets the haze, the same with a near thing (the sums: horizon_rules.py beside this file). Each is a guard whose number is how many views break it, its limits set from the 74 deck-height pictures the audit of 2026-11-22 found clean, so that those pass; a failing view's picture and a heat map of where it failed are kept in the guard's folder. Views marked high (3,000 m) are measured and listed but not counted: D20 leaves above 500 m to a simpler level of detail made later. Run alone: node tools/guards/horizon-rules.mjs [--from <folder of a take>] [--out <folder>] prints every view against each rule; --keep <folder> keeps each rule's failing pictures and heat maps; --tamper <folder> paints a black wave on the line, a flat grey band under it and a smear beside the figure on that take's own pictures and says each fails.
import { spawnSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { root, here } from '../lib/machine.mjs';
import { takeViews } from '../views.mjs';

const own = path.dirname(fileURLToPath(import.meta.url));
export const viewsFile = path.join(root, 'tools', 'horizon-views.txt');

export const limits = {
  black: 0.004,
  flat: 0.018,
  gapDay: 0.55,
  brighterNight: 40,
  near: 8,
};

export const rules = ['black', 'flat', 'haze', 'near'];

export const isDay = (p) => p.sun > 0.05;

export function judge(p, m) {
  const r = {};
  const seen = m.seen;
  if (p.layer !== 'all') return r;
  if (seen && isDay(p) && m.black && (p.with ?? '-') === '-') r.black = { value: m.black.share, max: limits.black };
  r.flat = { value: m.flat, max: limits.flat };
  if (seen && m.meets) {
    if (!isDay(p)) r.haze = { value: m.meets.brighter, max: limits.brighterNight, what: 'the sea brighter than the sky' };
    else if (m.meets.gap !== undefined) r.haze = { value: m.meets.gap, max: limits.gapDay, what: 'the step not yet come at the line' };
  }
  if (m.near) r.near = { value: m.near.value, max: limits.near };
  for (const k of Object.keys(r)) r[k].pass = r[k].value <= r[k].max;
  return r;
}

export function table(pictures, measures) {
  const byName = new Map(measures.map((m) => [m.name, m]));
  const views = new Map();
  for (const p of pictures) {
    const m = byName.get(p.name);
    if (!m) continue;
    const j = judge(p, m);
    const v = views.get(p.view) ?? { view: p.view, high: p.high, pictures: [], rules: {} };
    v.pictures.push(p.name);
    for (const [k, x] of Object.entries(j)) {
      const was = v.rules[k];
      if (!was || x.value / x.max > was.value / was.max) v.rules[k] = { ...x, picture: p.name };
    }
    views.set(p.view, v);
  }
  return [...views.values()];
}

export function guardResult(rows, rule) {
  const judged = rows.filter((v) => v.rules[rule]);
  const counted = judged.filter((v) => !v.high);
  const failed = counted.filter((v) => !v.rules[rule].pass);
  const highFailed = judged.filter((v) => v.high && !v.rules[rule].pass);
  const num = (x) => (Math.abs(x) >= 10 ? x.toFixed(1) : x.toFixed(4));
  const lines = failed.map((v) => `${v.view}: ${num(v.rules[rule].value)} (limit ${num(v.rules[rule].max)}; ${v.rules[rule].picture})`);
  if (highFailed.length) lines.push(`and over 500 m (not counted, D20): ${highFailed.map((v) => v.view).join(', ')}`);
  const passing = counted.filter((v) => v.rules[rule].pass).sort((a, b) => b.rules[rule].value / b.rules[rule].max - a.rules[rule].value / a.rules[rule].max)[0];
  if (passing) lines.push(`the nearest to its limit of those that pass: ${passing.view} ${num(passing.rules[rule].value)}`);
  return { value: failed.length, max: 0, lines: [`${counted.length} views judged, ${failed.length} over the limit`, ...lines], failed };
}

const py = (args) => spawnSync(here.python, [path.join(own, 'horizon_rules.py'), ...args], { encoding: 'utf8', maxBuffer: 1 << 26 });

export function measureFolder(folder) {
  const pictures = JSON.parse(readFileSync(path.join(folder, 'pictures.json'), 'utf8'));
  const items = pictures.map((p) => ({ ...p, file: path.join(folder, p.file), without: p.without ? path.join(folder, p.without) : null, outline: p.outline ? path.join(folder, p.outline) : null }));
  const list = path.join(folder, 'measure-items.json'), out = path.join(folder, 'measures.json');
  writeFileSync(list, JSON.stringify(items, null, 1));
  const r = py(['measure', list, out]);
  if (r.status !== 0) throw new Error(`horizon_rules.py: ${(r.stderr || r.stdout).trim().split('\n').pop()}`);
  return { pictures, items, measures: JSON.parse(readFileSync(out, 'utf8')) };
}

export async function horizonSet(ctx) {
  if (ctx.shared?.horizonSet) return ctx.shared.horizonSet;
  const folder = ctx.from ?? path.join(ctx.out, 'horizon-set');
  let seconds = null;
  if (!ctx.from) seconds = (await takeViews(viewsFile, folder)).seconds;
  const set = { folder, seconds, ...measureFolder(folder) };
  set.rows = table(set.pictures, set.measures);
  if (ctx.shared) ctx.shared.horizonSet = set;
  return set;
}

function keep(set, rule, failed, folder) {
  mkdirSync(folder, { recursive: true });
  const byName = new Map(set.items.map((i) => [i.name, i]));
  const measured = new Map(set.measures.map((m) => [m.name, m]));
  for (const v of failed) {
    const pic = v.rules[rule].picture, item = byName.get(pic);
    copyFileSync(item.file, path.join(folder, `${pic}.png`));
    const it = path.join(folder, `${pic}-item.json`), mr = path.join(folder, `${pic}-measure.json`);
    writeFileSync(it, JSON.stringify(item));
    writeFileSync(mr, JSON.stringify(measured.get(pic)));
    py(['heat', it, mr, rule, path.join(folder, `${pic}-${rule}-heat.jpg`)]);
  }
}

const guard = (rule, what) => ({
  name: `horizon-${rule}`,
  task: 'T54',
  what,
  unit: 'views over the limit',
  editor: false,
  build: true,
  order: 55,
  async run(ctx) {
    const set = await horizonSet(ctx);
    const r = guardResult(set.rows, rule);
    keep(set, rule, r.failed, ctx.folder);
    return { value: r.value, max: r.max, lines: [...r.lines, `pictures: ${set.folder}${set.seconds ? `, taken in ${set.seconds.toFixed(0)} s` : ''}`], film: r.failed.length ? ctx.folder : undefined };
  },
});

export default [
  guard('black', 'never black: by day, no dark wave shapes within 3 degrees of the horizon (the share darker than a third of the haze above it)'),
  guard('flat', 'never flat: no patch under the horizon without change from row to row, a smear or a blank block (the largest, as a share of the picture)'),
  guard('haze', 'the sea meets the haze: the step in brightness across the horizon by day, and the sea no brighter than the sky above it at night'),
  guard('near', 'the same with a near thing: the horizon round a player, a palm, a sail and a mast with it and without it, the worst of three rocking pictures'),
];

export function tamperProof(folder, out) {
  mkdirSync(out, { recursive: true });
  const pictures = JSON.parse(readFileSync(path.join(folder, 'pictures.json'), 'utf8'));
  const deck = pictures.find((p) => p.name === 'hz-1200-fair');
  const near = pictures.find((p) => p.name === 'near-figure-noon-1');
  const rows = [];
  for (const [base, kind] of [[deck, 'black'], [deck, 'flat'], [near, 'near']]) {
    const t = py(['tamper', path.join(folder, base.file), base.outline ? path.join(folder, base.outline) : '-', out, JSON.stringify(base.rows), String(base.fov)]);
    if (t.status !== 0) throw new Error(`horizon_rules.py tamper: ${t.stderr}`);
    const file = path.join(out, `tamper-${kind}-of-${base.name}.png`);
    copyFileSync(path.join(out, `tamper-${kind}.png`), file);
    const item = { ...base, name: `tamper-${kind}`, file, without: base.without ? path.join(folder, base.without) : null, outline: base.outline ? path.join(folder, base.outline) : null };
    const clean = { ...item, name: `clean-${kind}`, file: path.join(folder, base.file) };
    const list = path.join(out, `tamper-${kind}.json`), res = path.join(out, `tamper-${kind}-measure.json`);
    writeFileSync(list, JSON.stringify([clean, item]));
    const m = py(['measure', list, res]);
    if (m.status !== 0) throw new Error(`horizon_rules.py measure: ${m.stderr}`);
    const [mc, mt] = JSON.parse(readFileSync(res, 'utf8'));
    const rule = kind === 'black' ? 'black' : kind === 'flat' ? 'flat' : 'near';
    const jc = judge(clean, mc)[rule], jt = judge(item, mt)[rule];
    rows.push({ kind, clean: jc, tampered: jt });
    writeFileSync(path.join(out, `${item.name}-item.json`), JSON.stringify(item));
    writeFileSync(path.join(out, `${item.name}-m.json`), JSON.stringify(mt));
    py(['heat', path.join(out, `${item.name}-item.json`), path.join(out, `${item.name}-m.json`), rule, path.join(out, `${item.name}-heat.jpg`)]);
  }
  return rows;
}

async function main() {
  const args = process.argv.slice(2);
  const flag = (n) => { const i = args.indexOf(n); return i >= 0 ? path.resolve(args[i + 1]) : null; };
  if (args.includes('--tamper')) {
    const folder = flag('--tamper'), out = flag('--out') ?? path.join(folder, 'tampered');
    for (const r of tamperProof(folder, out)) console.log(`${r.kind}: clean ${r.clean ? `${r.clean.value.toFixed(4)} ${r.clean.pass ? 'PASS' : 'FAIL'}` : '-'}, tampered ${r.tampered ? `${r.tampered.value.toFixed(4)} ${r.tampered.pass ? 'PASS' : 'FAIL'}` : 'not measured'} (limit ${limits[r.kind]})`);
    console.log(`the tampered pictures and their heat maps: ${out}`);
    return;
  }
  const out = flag('--out') ?? path.join(root, 'unity', 'Builds', 'horizon-rules');
  const set = await horizonSet({ out, from: flag('--from'), shared: null });
  const cell = (v, k) => { const x = v.rules[k]; if (!x) return '-'; const n = Math.abs(x.value) >= 10 ? x.value.toFixed(1) : x.value.toFixed(4); return `${x.pass ? '' : 'FAIL '}${n}`; };
  const lines = [`| view | never black | never flat | meets the haze | with a near thing |`, '|---|---|---|---|---|', ...set.rows.map((v) => `| ${v.view}${v.high ? ' (high)' : ''} | ${rules.map((k) => cell(v, k)).join(' | ')} |`)];
  writeFileSync(path.join(set.folder, 'table.md'), lines.join('\n') + '\n');
  for (const l of lines) console.log(l);
  for (const k of rules) {
    const r = guardResult(set.rows, k);
    console.log(`${k}: ${r.lines.join('; ')}`);
    if (flag('--keep')) keep(set, k, r.failed, path.join(flag('--keep'), k));
  }
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) await main();
