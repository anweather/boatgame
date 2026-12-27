// Guards (T54, T58): the horizon's rules read from the built game's own pictures of the horizon set (tools/views/far/horizon-views.txt, T53, taken by node tools/views/views.mjs): never black, never untextured, no blank block standing on the horizon, the sea meets the haze, the same with a near thing (the sums: horizon_rules.py beside this file; each limit and where it comes from: tools/CLAUDE.md, "Guards"). Every picture is judged, a near thing's with its outline masked out and its picture without the thing as a plain view, and a view by its worst picture. Each rule is a guard whose number is how many views break it that tools/check/guards/horizon-known.txt does not list, how many it lists that now pass (to be taken out), and how many views were asked and not taken or not all made; a failing view's picture and a heat map of where it failed are kept in the guard's folder. Views marked high (3,000 m) are measured and listed but not counted: D20 leaves above 500 m to a simpler level of detail made later. Run alone: node tools/check/guards/horizon-rules.mjs [--from <folder of a take>] [--out <folder>] prints every view against each rule; --keep <folder> keeps each rule's failing pictures and heat maps; --tamper <folder> paints the review's faults (docs/design/studies/audit-2026-11-22/review-batch1.md) on that take's own pictures and says which rules each fails.
import { spawnSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { root, here } from '../../lib/machine.mjs';
import { takeViews, viewNames, missingViews } from '../../views/views.mjs';

export { missingViews };

const own = path.dirname(fileURLToPath(import.meta.url));
export const viewsFile = path.join(root, 'tools', 'views', 'far', 'horizon-views.txt');
export const knownFile = path.join(own, 'horizon-known.txt');

export const limits = {
  black: 0.002,
  flatLit: 8,
  flatDark: 200,
  block: 0.2,
  gap: 0.5,
  off: 0.9,
  brighter: 4,
  ring: 16,
  everywhere: 2,
};

export const rules = ['black', 'flat', 'haze', 'near', 'block'];

export const farBandExcused = { from: 0.3, to: 2.0, past: 7000, sunPast: 5000, lights: 'at night, and looking into the sun (the sun within 15 degrees of the line and in the picture)', why: 'from 0.3 degrees under the line to 2, or to where the sea is 7 km off where that is lower (2.9 degrees from 500 m on the 2,000 km world): past about 7 km the sea is smaller than a pixel along the view and, with no daylight on it or under the sun\'s glare, shows no wave a pixel could resolve: an honest smooth band, not a smear; into the sun from 5 km (sunPast), the glare washing the ripples smooth nearer than at night (T158)', ruling: 'RULINGS.md, F23: the far band is ignored at night and into the sun (the user, 2026-12-07); into the sun from about 5 km, not 7 (the user, 2026-12-11, T158)' };

export const landNotCounted = { same: 3, why: 'a far island at night is a silhouette, darker than the sea round it, and right: black and flat count only the sea, the pixels under the line that change when the sea is not drawn (the view\'s -nosea picture, nosea=1), the land left out: a far island at night, a near bush in front of the line (T158)', ruling: 'RULINGS.md, F23: black counts sea and sky, not land (the user, 2026-12-07)' };

export const fogBandAccepted = { views: ['hz-1000-fog', 'hz-1600-fog'], block: 0.35, ruling: "RULINGS.md, the fog's even band at the line is accepted (the user, 2026-12-02, F25)" };

const blockLimit = (view) => (fogBandAccepted.views.includes(view) ? fogBandAccepted.block : limits.block);

export const regime = (sun) => (sun > 0.2 ? 'day' : sun < -0.2 ? 'night' : 'low');

const worst = (cands) => cands.filter((c) => c.value !== null && c.value !== undefined).sort((a, b) => b.value / b.max - a.value / a.max)[0];

export function judge(p, m) {
  const r = {};
  if (p.layer !== 'all') return r;
  if (m.black) r.black = { value: m.black.share, max: limits.black, what: 'the share of the sea under the line that is black' };
  if (m.flat) r.flat = worst([
    { value: m.flat.lit, max: limits.flatLit, what: 'square degrees of sea with no texture' },
    { value: m.flat.dark, max: limits.flatDark, what: 'square degrees of sea with no texture, too dark to hold any' },
  ]);
  if (m.block !== undefined && m.block !== null) r.block = { value: m.block, max: blockLimit(p.view), what: `degrees a block of one flat colour stands on the line, over half a degree, across the width${fogBandAccepted.views.includes(p.view) ? `; its even fog band allowed to ${fogBandAccepted.block} by ${fogBandAccepted.ruling}` : ''}` };
  if (m.meets) {
    const h = worst([
      { value: m.meets.gap, max: limits.gap, what: 'degrees under the line before the sea begins' },
      { value: m.meets.off, max: limits.off, what: 'degrees of a band under the line paler or darker than both the haze and the sea' },
      ...(regime(p.sun) === 'day' ? [] : [{ value: m.meets.brighter, max: limits.brighter, what: 'how much brighter the sea is than the sky over it' }]),
    ]);
    if (h) r.haze = h;
  }
  if (m.near) {
    const n = worst([
      { value: m.near.ring, max: limits.ring, what: 'the worst difference with and without the thing round its outline' },
      { value: m.near.everywhere, max: limits.everywhere, what: 'the median difference with and without the thing everywhere else' },
    ]);
    if (n) r.near = n;
  }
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

export const machineMark = (platform = process.platform) => ({ win32: 'pc', darwin: 'mac' })[platform] ?? null;

export function readKnown(text, mark = machineMark()) {
  const known = new Map();
  known.noisy = new Set();
  known.upTo = new Map();
  for (const raw of (text ?? '').split(/\r?\n/)) {
    const l = raw.trim();
    if (!l || l.startsWith('#')) continue;
    const [view, rule, ...rest] = l.split(/\s+/);
    const only = /^@(pc|mac)$/.exec(rest[0] ?? '');
    if (only && only[1] !== mark) continue;
    const said = only ? rest.slice(1) : rest;
    const noisy = said[0] === 'noisy', upTo = said[0] === 'to' ? Number(said[1]) : NaN;
    if (said[0] === 'to' && !(upTo > 0)) throw new Error(`horizon-known.txt: ${l}: "to" wants the limit after it`);
    if (noisy || upTo > 0) known.noisy.add(`${view} ${rule}`);
    if (upTo > 0) known.upTo.set(`${view} ${rule}`, upTo);
    known.set(`${view} ${rule}`, said.slice(noisy ? 1 : upTo > 0 ? 2 : 0).join(' '));
  }
  return known;
}

export const loadKnown = (file = knownFile) => readKnown(existsSync(file) ? readFileSync(file, 'utf8') : '');

const num = (x) => (Math.abs(x) >= 10 ? x.toFixed(1) : x.toFixed(4));

export function guardResult(rows, rule, { known = new Map(), missing = [] } = {}) {
  const judged = rows.filter((v) => v.rules[rule]);
  const counted = judged.filter((v) => !v.high);
  const failed = counted.filter((v) => !v.rules[rule].pass);
  const isKnown = (v) => known.has(`${v.view} ${rule}`);
  const isNoisy = (v) => known.noisy?.has(`${v.view} ${rule}`) ?? false;
  const over = (v) => v.rules[rule].value > (known.upTo?.get(`${v.view} ${rule}`) ?? Infinity);
  const unexpected = failed.filter((v) => !isKnown(v) || over(v));
  const stillKnown = failed.filter((v) => isKnown(v) && !isNoisy(v));
  const noisy = counted.filter(isNoisy);
  const mended = [...known.keys()].filter((k) => k.endsWith(` ${rule}`) && !known.noisy?.has(k)).map((k) => k.slice(0, -rule.length - 1)).filter((view) => counted.some((v) => v.view === view && v.rules[rule].pass));
  const highFailed = judged.filter((v) => v.high && !v.rules[rule].pass);
  const say = (v) => `${v.view}: ${num(v.rules[rule].value)} (limit ${num(known.upTo?.get(`${v.view} ${rule}`) ?? v.rules[rule].max)}, ${v.rules[rule].what}; ${v.rules[rule].picture})`;
  const lines = [`${counted.length} views judged, ${failed.length} over the limit, ${stillKnown.length} of them known and ${failed.filter(isNoisy).length} noisy (horizon-known.txt)`];
  for (const v of unexpected) lines.push(`NEW ${say(v)}`);
  for (const view of mended) lines.push(`MENDED ${view}: passes now; take it out of horizon-known.txt`);
  for (const m of missing) lines.push(`NOT TAKEN ${m.view}: ${m.why}`);
  if (stillKnown.length) lines.push(`known, still failing: ${stillKnown.map((v) => `${v.view} ${num(v.rules[rule].value)}`).join(', ')}`);
  if (noisy.length) lines.push(`noisy, either way: ${noisy.map((v) => `${v.view} ${num(v.rules[rule].value)} ${v.rules[rule].pass ? 'passes' : 'fails'}`).join(', ')}`);
  if (highFailed.length) lines.push(`and over 500 m (not counted, D20): ${highFailed.map((v) => v.view).join(', ')}`);
  const passing = counted.filter((v) => v.rules[rule].pass).sort((a, b) => b.rules[rule].value / b.rules[rule].max - a.rules[rule].value / a.rules[rule].max)[0];
  if (passing) lines.push(`the nearest to its limit of those that pass: ${passing.view} ${num(passing.rules[rule].value)}`);
  return { value: unexpected.length + mended.length + missing.length, max: 0, lines, failed, unexpected, mended };
}

const py = (args) => spawnSync(here.python, [path.join(own, 'horizon_rules.py'), ...args], { encoding: 'utf8', maxBuffer: 1 << 26 });

export function withoutPictures(pictures) {
  const out = [];
  for (const p of pictures) {
    out.push(p);
    if (p.without) out.push({ ...p, name: `${p.name}-without`, file: p.without, without: null, outline: null, with: '-' });
  }
  return out;
}

export function measureFolder(folder, { asked = null } = {}) {
  const listed = JSON.parse(readFileSync(path.join(folder, 'pictures.json'), 'utf8'));
  const askedFile = path.join(folder, 'views-asked.txt');
  const names = asked ?? viewNames(readFileSync(existsSync(askedFile) ? askedFile : viewsFile, 'utf8'));
  const said = existsSync(path.join(folder, 'views.txt')) ? readFileSync(path.join(folder, 'views.txt'), 'utf8') : '';
  const missing = missingViews(names, listed, said, (f) => existsSync(path.join(folder, f)));
  const gone = new Set(missing.map((m) => m.view));
  const pictures = withoutPictures(listed.filter((p) => !gone.has(p.view)));
  const items = pictures.map((p) => ({ ...p, file: path.join(folder, p.file), without: p.without ? path.join(folder, p.without) : null, outline: p.outline ? path.join(folder, p.outline) : null, nosea: p.nosea ? path.join(folder, p.nosea) : null, farBand: [farBandExcused.to, farBandExcused.past, farBandExcused.sunPast], landSame: landNotCounted.same }));
  const list = path.join(folder, 'measure-items.json'), out = path.join(folder, 'measures.json');
  writeFileSync(list, JSON.stringify(items, null, 1));
  const r = py(['measure', list, out]);
  if (r.status !== 0) throw new Error(`horizon_rules.py: ${(r.stderr || r.stdout).trim().split('\n').pop()}`);
  return { pictures, items, measures: JSON.parse(readFileSync(out, 'utf8')), missing };
}

export async function horizonSet(ctx) {
  if (ctx.shared?.horizonSet) return ctx.shared.horizonSet;
  const folder = ctx.from ?? path.join(ctx.out, 'horizon-set');
  let seconds = null;
  if (!ctx.from) seconds = (await takeViews(viewsFile, folder)).seconds;
  const set = { folder, seconds, ...measureFolder(folder) };
  set.rows = table(set.pictures, set.measures);
  set.known = loadKnown();
  if (ctx.shared) ctx.shared.horizonSet = set;
  return set;
}

function keep(set, rule, failed, folder) {
  mkdirSync(folder, { recursive: true });
  const byName = new Map(set.items.map((i) => [i.name, i]));
  for (const v of failed) {
    const pic = v.rules[rule].picture, item = byName.get(pic);
    copyFileSync(item.file, path.join(folder, `${pic}.png`));
    const it = path.join(folder, `${pic}-item.json`);
    writeFileSync(it, JSON.stringify(item));
    py(['heat', it, rule, path.join(folder, `${pic}-${rule}-heat.jpg`)]);
  }
}

const guard = (rule, what) => ({
  name: `horizon-${rule}`,
  task: rule === 'block' ? 'T58' : 'T54',
  what,
  unit: 'views new, mended or not taken',
  editor: false,
  build: true,
  order: 55,
  async run(ctx) {
    const set = await horizonSet(ctx);
    const r = guardResult(set.rows, rule, { known: set.known, missing: set.missing });
    keep(set, rule, r.failed, ctx.folder);
    return { value: r.value, max: r.max, lines: [...r.lines, `pictures: ${set.folder}${set.seconds ? `, taken in ${set.seconds.toFixed(0)} s` : ''}`], film: r.failed.length ? ctx.folder : undefined };
  },
});

export default [
  guard('black', 'never black: no black within 3 degrees under the horizon, by day against the haze above on its bearing, at night against the night sea round it'),
  guard('flat', 'never untextured: no patch of sea under the horizon with no variation in any direction, a smear, a flat band or a smooth gradient'),
  guard('haze', 'the sea meets the haze: no gap of sky under the line, no band paler or darker than both, and at dusk, dawn and night the sea no brighter than the sky over it'),
  guard('near', 'the same with a near thing: the horizon round a player, a palm, a sail and a mast with it and without it, the worst of three rocking pictures, and nothing else changed'),
  guard('block', 'no blank block: no block of one flat colour standing on the horizon'),
];

export function tamperProof(folder, out) {
  mkdirSync(out, { recursive: true });
  const list = path.join(out, 'tampered.json');
  const t = py(['tamper', folder, out, list]);
  if (t.status !== 0) throw new Error(`horizon_rules.py tamper: ${t.stderr}`);
  const items = JSON.parse(readFileSync(list, 'utf8'));
  const res = path.join(out, 'tampered-measures.json');
  const m = py(['measure', list, res]);
  if (m.status !== 0) throw new Error(`horizon_rules.py measure: ${m.stderr}`);
  const measures = JSON.parse(readFileSync(res, 'utf8'));
  return items.map((it, i) => {
    const j = judge(it, measures[i]);
    const failing = Object.entries(j).filter(([, x]) => !x.pass).map(([k]) => k);
    if (failing.length) {
      const f = path.join(out, `${it.name}-item.json`);
      writeFileSync(f, JSON.stringify(it));
      py(['heat', f, failing[0], path.join(out, `${it.name}-${failing[0]}-heat.jpg`)]);
    }
    return { name: it.name, what: it.what, base: it.base, judged: j, failing };
  });
}

export const cell = (v, k) => { const x = v.rules[k]; if (!x) return '-'; return `${x.pass ? '' : 'FAIL '}${num(x.value)}`; };

async function main() {
  const args = process.argv.slice(2);
  const flag = (n) => { const i = args.indexOf(n); return i >= 0 ? path.resolve(args[i + 1]) : null; };
  if (args.includes('--tamper')) {
    const folder = flag('--tamper'), out = flag('--out') ?? path.join(folder, 'tampered');
    const rows = tamperProof(folder, out);
    console.log(`| fault | on | ${rules.join(' | ')} |\n|---|---|${rules.map(() => '---').join('|')}|`);
    for (const r of rows) console.log(`| ${r.name.replace('tamper-', '')}: ${r.what} | ${r.base} | ${rules.map((k) => (r.judged[k] ? `${r.judged[k].pass ? 'pass' : 'FAIL'} ${num(r.judged[k].value)}` : '-')).join(' | ')} |`);
    const passed = rows.filter((r) => !r.failing.length);
    console.log(passed.length ? `PASSED EVERY RULE: ${passed.map((r) => r.name).join(', ')}` : `each of the ${rows.length} faults fails at least one rule`);
    console.log(`the tampered pictures and their heat maps: ${out}`);
    process.exit(passed.length ? 1 : 0);
  }
  const out = flag('--out') ?? path.join(root, 'unity', 'Builds', 'horizon-rules');
  const set = await horizonSet({ out, from: flag('--from'), shared: null });
  const lines = [`| view | never black | never untextured | meets the haze | with a near thing | no blank block |`, '|---|---|---|---|---|---|', ...set.rows.map((v) => `| ${v.view}${v.high ? ' (high)' : ''} | ${rules.map((k) => cell(v, k)).join(' | ')} |`)];
  writeFileSync(path.join(set.folder, 'table.md'), lines.join('\n') + '\n');
  for (const l of lines) console.log(l);
  let red = 0;
  for (const k of rules) {
    const r = guardResult(set.rows, k, { known: set.known, missing: set.missing });
    red += r.value;
    console.log(`${k}: ${r.value ? 'FAIL' : 'PASS'} ${r.value}; ${r.lines.join('; ')}`);
    if (flag('--keep')) keep(set, k, r.failed, path.join(flag('--keep'), k));
  }
  process.exit(red ? 1 : 0);
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) await main();
