#!/usr/bin/env node
// The golden views (T43): a fixed set of views (tools/check/golden-views.txt: a place, an hour and a weather each, the shared clock held, seed 1) taken by the built game itself (T52, tools/views/views.mjs; --editor: in the open Editor's Play mode by the same code), each compared region by region (the sky, the horizon's band, the sea or ground below, the near thing) with the approved picture (docs/golden/<view>.jpg), with the approved, the taken and where they differ side by side. Since T159 a rails check between changes (the user, RULINGS 2026-12-12): a view past its limits is MOVED, a note; one gone black or blank, a region far past its limits, or most of the take moved at once is OFF THE RAILS, the only failure. approve takes a new picture as the golden one, by the builder whose change meant to move it; release-sheet sets every view at the last release's tag beside now for the user, once a release.
import { spawnSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, readdirSync, readFileSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../lib/editor.mjs';
import { root, here } from '../lib/machine.mjs';
import { readViews } from '../lib/views.mjs';
import { takeViews, notTaken } from '../views/views.mjs';
import { onExit } from '../lib/steps.mjs';

const usage = `node tools/check/golden.mjs take [folder] [--editor] [--only a,b] [--tamper fog|palm] [--game <arg>]
    takes every view (default folder unity/Builds/golden/take), small JPEGs, from the build (node tools/make/build.mjs first;
    T52: the game takes its own pictures, tools/views/views.mjs) or with --editor in the open Editor's Play mode by the same
    code; --tamper makes a deliberate change first (fog: a fog bank over every view; palm, with --editor: the palm
    nearest the dock moved 4 m), to prove the comparison finds it; --game passes an argument to the build (again for
    each), e.g. --game -force-d3d11 (T115)
node tools/check/golden.mjs compare [folder] [--out <folder>] [--golden <folder>]
    each taken view against docs/golden/: a line a view, its regions' difference, PASS, MOVED (past its limits, or its
    fine detail gone, as a shadow's edge or a leaf's shade is lost while the light stays: a note)
    or OFF THE RAILS (gone black or blank, a region far past its limits, or more than half the views moved at once);
    compare.json and a picture of each view beside its approved one in --out (default <folder>/compare); exits 1 only
    when one is off the rails or not taken;
    --golden compares against another folder of views instead (two takes, to see how much a view moves by itself)
node tools/check/golden.mjs sheet [folder] <out.jpg>
    a contact sheet of a folder of views, for the user to look over
node tools/check/golden.mjs approve <view|all> [folder]
    copies the taken view into docs/golden/ as the approved one: by the builder whose change meant to move it, the before
    and after named in its commit (the user, RULINGS 2026-12-12)
node tools/check/golden.mjs release-sheet <tag> [out.jpg]
    every approved view at the release tag or any commit (from git) beside it now, the PC's and the Mac's sets, one sheet for the user
    before a release (default unity/Builds/golden/release-<tag>.jpg)`;

import { limits } from '../lib/limits.mjs';
export { limits };
export const columns = ['name', 'hour', 'place', 'yaw', 'pitch', 'fov', 'weather', 'with', 'near'];
export const viewsFile = path.join(root, 'tools', 'check', 'golden-views.txt');
export const goldenFolder = (repo, platform = process.platform) => path.join(repo, 'docs', 'golden', ...(platform === 'darwin' ? ['mac'] : []));
export const goldenDir = goldenFolder(root);

export function horizonShare(pitch, fov) {
  return 0.5 + Math.tan((pitch * Math.PI) / 180) / (2 * Math.tan((fov * Math.PI) / 360));
}

export function nearBox(near) {
  return near && near !== '-' ? near.split(',').map(Number) : null;
}

export const looseOf = (weather) => Number(/(?:^|,)loose=([\d.]+)/.exec(weather ?? '')?.[1] ?? 1);

export const rails = { far: 12, dark: 0.3, flat: 0.25, lit: 8, grain: 4, together: 0.5 };

export function offRails(regions, loose = 1) {
  const why = [];
  for (const [k, r] of Object.entries(regions)) {
    if (r.mean > limits.mean * loose * rails.far) why.push(`${k} far past its limits`);
    if (!r.light) continue;
    const [[was, wasSpread], [now, nowSpread]] = r.light;
    if (was > rails.lit && now < was * rails.dark) why.push(`${k} gone black`);
    else if (wasSpread > rails.grain && nowSpread < wasSpread * rails.flat) why.push(`${k} gone blank`);
  }
  return why;
}

export const coarser = (r, loose = 1) => !!r.fine && r.fine[0] >= limits.grained && r.fine[1] < r.fine[0] * (1 - limits.coarser * loose);

export function judged(result, loose = 1) {
  if (result.missing === 'golden') return { ...result, pass: true, unapproved: true };
  if (result.missing) return { ...result, pass: false, why: `no ${result.missing} picture` };
  const moved = Object.entries(result.regions).flatMap(([k, r]) => (r.mean > limits.mean * loose || r.p95 > limits.p95 * loose ? [k] : coarser(r, loose) ? [`${k} coarser, its fine detail ${r.fine[0].toFixed(1)} to ${r.fine[1].toFixed(1)}`] : []));
  const rails = offRails(result.regions, loose);
  return { ...result, pass: rails.length === 0, moved, rails };
}

export function together(results) {
  const compared = results.filter((r) => r.regions);
  const moved = compared.filter((r) => r.moved.length);
  if (compared.length < 4 || moved.length <= compared.length * rails.together) return results;
  const why = `moved with ${moved.length} of ${compared.length} views at once`;
  return results.map((r) => (r.regions && r.moved.length ? { ...r, pass: false, rails: [...r.rails, why] } : r));
}

export const loadViews = (file = viewsFile) => readViews(file, columns);

function viewsJson(views) {
  return views.map((v) => ({ name: v.name, horizon: horizonShare(Number(v.pitch), Number(v.fov)), near: nearBox(v.near), loose: looseOf(v.weather) }));
}

const py = (args) => spawnSync(here.python, [path.join(root, 'tools', 'check', 'golden.py'), ...args], { encoding: 'utf8', maxBuffer: 1 << 26 });

export function tampered(text, tamper) {
  if (tamper !== 'fog') return text;
  return text.split(/\r?\n/).map((l) => {
    if (/^\s*(#|$)/.test(l)) return l;
    const f = l.trim().split(/\s+/);
    if (/(^|,)fog=/.test(f[6])) return l;
    f[6] = f[6] === '-' ? 'fog=0.5' : `${f[6]},fog=0.5`;
    return f.join(' ');
  }).join('\n');
}

const palmMoved = 'var v = Village.Instance; var home = IslandPlan.Home(v.seed); var way = new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized; var side = new UnityEngine.Vector3(way.z, 0f, -way.x); UnityEngine.Transform best = null; float bd = float.MaxValue; foreach (var lg in UnityEngine.Resources.FindObjectsOfTypeAll<UnityEngine.LODGroup>()) { var t = lg.transform; if (t.name != "Palm" || !t.gameObject.scene.IsValid()) continue; float d = (t.position - v.DockHead).magnitude; if (d < bd && d > 30f) { bd = d; best = t; } } best.position += side * 4f; return "the palm nearest the dock moved 4 m";';

async function takeAll(out, only, tamper, inEditor, game = []) {
  if (tamper === 'palm' && !inEditor) throw new Error('--tamper palm moves a palm in the open Editor: give --editor too');
  let file = viewsFile;
  if (tamper === 'fog') {
    file = path.join(root, 'unity', 'Builds', 'golden-views-fog.txt');
    mkdirSync(path.dirname(file), { recursive: true });
    writeFileSync(file, tampered(readFileSync(viewsFile, 'utf8'), 'fog'));
  }
  const r = await takeViews(file, out, { editor: inEditor, only, keep: !!only, before: tamper === 'palm' ? palmMoved : null, game });
  process.stdout.write(r.said);
  if (tamper) console.log(`tampered: ${tamper}`);
  const missing = notTaken(out, r.asked);
  const j = py(['jpg', out]);
  if (j.status !== 0) throw new Error(`golden.py jpg: ${j.stderr}`);
  writeFileSync(path.join(out, 'views.json'), JSON.stringify(viewsJson(loadViews()), null, 1));
  console.log(`${r.pictures.length} pictures from ${inEditor ? 'the Editor' : 'the build'} in ${r.seconds.toFixed(0)} s`);
  if (missing.length) throw new Error(`NOT taken: ${missing.map((m) => `${m.view} (${m.why})`).join(', ')}`);
}

export function releasePairs(tag, folder) {
  mkdirSync(folder, { recursive: true });
  const pairs = [];
  for (const [set, dir] of [['PC', 'docs/golden'], ['Mac', 'docs/golden/mac']]) {
    const now = path.join(root, dir);
    if (!existsSync(now)) continue;
    for (const f of readdirSync(now).filter((n) => n.endsWith('.jpg')).sort()) {
      const was = spawnSync('git', ['show', `${tag}:${dir}/${f}`], { cwd: root, maxBuffer: 1 << 26 });
      const then = path.join(folder, `${set}-${f}`);
      if (was.status === 0) writeFileSync(then, was.stdout);
      pairs.push({ name: `${set} ${f.slice(0, -4)}`, then: was.status === 0 ? then : null, now: path.join(now, f) });
    }
  }
  writeFileSync(path.join(folder, 'pairs.json'), JSON.stringify(pairs, null, 1));
  return pairs;
}

export function untaken(views, taken) {
  return views.filter((v) => !taken(v.name)).map((v) => ({ name: v.name, missing: 'taken' }));
}

export function compareFolders(taken, out, golden = goldenDir) {
  mkdirSync(out, { recursive: true });
  const asked = loadViews();
  const views = asked.filter((v) => existsSync(path.join(taken, `${v.name}.jpg`)));
  const vj = path.join(out, 'views.json');
  writeFileSync(vj, JSON.stringify(viewsJson(views), null, 1));
  const c = py(['compare', taken, golden, out, vj]);
  if (c.status !== 0) throw new Error(`golden.py compare: ${c.stderr}`);
  const loose = Object.fromEntries(views.map((v) => [v.name, looseOf(v.weather)]));
  const results = together([...JSON.parse(c.stdout), ...untaken(asked, (n) => existsSync(path.join(taken, `${n}.jpg`)))].map((r) => judged(r, loose[r.name] ?? 1)));
  writeFileSync(path.join(out, 'compare.json'), JSON.stringify({ limits, results }, null, 1));
  return results;
}

export function sayResult(r) {
  if (r.unapproved) return `NOT APPROVED ${r.name}: no picture the user approved (${path.relative(root, goldenDir)}/${r.name}.jpg), so nothing compared`;
  if (r.missing === 'taken') return `NOT TAKEN ${r.name}: in the views file and no picture taken`;
  if (r.missing) return `MOVED ${r.name}: no ${r.missing} picture`;
  const regions = Object.entries(r.regions).map(([k, x]) => `${k} ${x.mean.toFixed(1)}/${x.p95.toFixed(1)}`).join(', ');
  if (!r.pass) return `OFF THE RAILS ${r.name}: ${regions} (${r.rails.join('; ')})`;
  return `${r.moved.length ? 'MOVED' : 'PASS '} ${r.name}: ${regions}${r.moved.length ? ` (moved: ${r.moved.join(', ')})` : ''}`;
}

async function main() {
  onExit('golden.mjs', 'check');
  const args = process.argv.slice(2);
  const what = args[0];
  if (!what || args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(what ? 0 : 1); }
  const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : d; };
  const plain = args.slice(1).filter((a, i, all) => !a.startsWith('--') && !['--only', '--tamper', '--out', '--golden', '--game'].includes(all[i - 1]));
  const takeDir = path.resolve(plain[0] ?? path.join(root, 'unity', 'Builds', 'golden', 'take'));
  try {
    if (what === 'take') {
      await takeAll(takeDir, flag('--only', null)?.split(','), flag('--tamper', null), args.includes('--editor'), args.flatMap((a, i) => (args[i - 1] === '--game' ? [a] : [])));
      console.log(`taken: ${takeDir}`);
    } else if (what === 'compare') {
      const results = compareFolders(takeDir, path.resolve(flag('--out', path.join(takeDir, 'compare'))), path.resolve(flag('--golden', goldenDir)));
      for (const r of results) console.log(sayResult(r));
      const off = results.filter((r) => !r.pass);
      const moved = results.filter((r) => r.pass && r.moved?.length);
      const waits = results.filter((r) => r.unapproved).length;
      console.log(`\ngolden views: ${results.length - moved.length - off.length - waits} as approved, ${waits} NOT APPROVED, ${moved.length} moved${moved.length ? ` (${moved.map((r) => r.name).join(', ')})` : ''}, ${off.length} off the rails${off.length ? ` (${off.map((r) => r.name).join(', ')})` : ''} (a region moves past a mean delta E of ${limits.mean} or a 95th percentile of ${limits.p95}; off the rails: black, blank, a mean ${rails.far} times its limit, or over half the views moved at once)`);
      process.exit(off.length ? 1 : 0);
    } else if (what === 'sheet') {
      const folder = plain.length > 1 ? path.resolve(plain[0]) : takeDir;
      const out = path.resolve(plain.at(-1) ?? path.join(folder, 'sheet.jpg'));
      const s = py(['sheet', folder, out, 'Golden views: to approve']);
      if (s.status !== 0) throw new Error(s.stderr);
      console.log(out);
    } else if (what === 'approve') {
      const which = plain[0];
      const from = path.resolve(plain[1] ?? path.join(root, 'unity', 'Builds', 'golden', 'take'));
      mkdirSync(goldenDir, { recursive: true });
      const names = which === 'all' ? readdirSync(from).filter((f) => f.endsWith('.jpg') && !f.endsWith('-compare.jpg')).map((f) => f.slice(0, -4)) : [which];
      for (const n of names) { copyFileSync(path.join(from, `${n}.jpg`), path.join(goldenDir, `${n}.jpg`)); console.log(`approved: ${path.relative(root, goldenDir)}/${n}.jpg`); }
    } else if (what === 'release-sheet') {
      const tag = plain[0];
      if (!tag) throw new Error('release-sheet needs a tag, e.g. v0.0.9-alpha');
      const out = path.resolve(plain[1] ?? path.join(root, 'unity', 'Builds', 'golden', `release-${tag}.jpg`));
      const pairs = releasePairs(tag, path.join(path.dirname(out), `release-${tag}`));
      if (!pairs.some((p) => p.then)) throw new Error(`${tag} holds no golden pictures in git (docs/golden/ came in on 2026-12-02): give a later tag or commit`);
      const s = py(['pairs', path.join(path.dirname(out), `release-${tag}`, 'pairs.json'), out, `The golden views: ${tag} beside now (${pairs.length} views)`]);
      if (s.status !== 0) throw new Error(s.stderr);
      console.log(out);
    } else { console.log(usage); process.exit(1); }
  } catch (e) { editor.fail(e); }
}

if (process.argv[1] && path.resolve(process.argv[1]) === path.resolve(new URL(import.meta.url).pathname.replace(/^\/([A-Za-z]:)/, '$1'))) await main();
