#!/usr/bin/env node
// The golden views (T43): a fixed set of views (tools/check/golden-views.txt: a place, an hour and a weather each, the shared clock held, seed 1) taken by the built game itself (T52, tools/views/views.mjs; --editor: in the open Editor's Play mode by the same code), each compared region by region (the sky, the horizon's band, the sea or ground below, the near thing) with the picture the user approved (docs/golden/<view>.jpg); a view moved past its limit fails, with the approved, the taken and where they differ side by side. approve takes a new picture as the golden one, only after the user has seen it.
import { spawnSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, readdirSync, readFileSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../lib/editor.mjs';
import { root, here } from '../lib/machine.mjs';
import { readViews } from '../lib/views.mjs';
import { takeViews, notTaken } from '../views/views.mjs';

const usage = `node tools/check/golden.mjs take [folder] [--editor] [--only a,b] [--tamper fog|palm] [--game <arg>]
    takes every view (default folder unity/Builds/golden/take), small JPEGs, from the build (node tools/make/build.mjs first;
    T52: the game takes its own pictures, tools/views/views.mjs) or with --editor in the open Editor's Play mode by the same
    code; --tamper makes a deliberate change first (fog: a fog bank over every view; palm, with --editor: the palm
    nearest the dock moved 4 m), to prove the comparison finds it; --game passes an argument to the build (again for
    each), e.g. --game -force-d3d11 (T115)
node tools/check/golden.mjs compare [folder] [--out <folder>] [--golden <folder>]
    each taken view against docs/golden/: a line a view, its regions' difference, PASS or MOVED; compare.json and a
    picture of each view beside its approved one in --out (default <folder>/compare); exits 1 when any moved;
    --golden compares against another folder of views instead (two takes, to see how much a view moves by itself)
node tools/check/golden.mjs sheet [folder] <out.jpg>
    a contact sheet of a folder of views, for the user to look over
node tools/check/golden.mjs approve <view|all> [folder]
    copies the taken view into docs/golden/ as the approved one: only after the user has seen and approved it`;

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

export function judged(result, loose = 1) {
  if (result.missing === 'golden') return { ...result, pass: true, unapproved: true };
  if (result.missing) return { ...result, pass: false, why: `no ${result.missing} picture` };
  const moved = Object.entries(result.regions).filter(([, r]) => r.mean > limits.mean * loose || r.p95 > limits.p95 * loose).map(([k]) => k);
  return { ...result, pass: moved.length === 0, moved };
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
  const results = [...JSON.parse(c.stdout), ...untaken(asked, (n) => existsSync(path.join(taken, `${n}.jpg`)))].map((r) => judged(r, loose[r.name] ?? 1));
  writeFileSync(path.join(out, 'compare.json'), JSON.stringify({ limits, results }, null, 1));
  return results;
}

export function sayResult(r) {
  if (r.unapproved) return `NOT APPROVED ${r.name}: no picture the user approved (${path.relative(root, goldenDir)}/${r.name}.jpg), so nothing compared`;
  if (r.missing === 'taken') return `NOT TAKEN ${r.name}: in the views file and no picture taken`;
  if (r.missing) return `MOVED ${r.name}: no ${r.missing} picture`;
  const regions = Object.entries(r.regions).map(([k, x]) => `${k} ${x.mean.toFixed(1)}/${x.p95.toFixed(1)}`).join(', ');
  return `${r.pass ? 'PASS ' : 'MOVED'} ${r.name}: ${regions}${r.pass ? '' : ` (moved: ${r.moved.join(', ')})`}`;
}

async function main() {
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
      const moved = results.filter((r) => !r.pass);
      const waits = results.filter((r) => r.unapproved).length;
      console.log(`\ngolden views: ${results.length - moved.length - waits} as approved, ${waits} NOT APPROVED, ${moved.length} moved${moved.length ? ` (${moved.map((r) => r.name).join(', ')})` : ''} (a region moves past a mean delta E of ${limits.mean} or a 95th percentile of ${limits.p95})`);
      process.exit(moved.length ? 1 : 0);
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
    } else { console.log(usage); process.exit(1); }
  } catch (e) { editor.fail(e); }
}

if (process.argv[1] && path.resolve(process.argv[1]) === path.resolve(new URL(import.meta.url).pathname.replace(/^\/([A-Za-z]:)/, '$1'))) await main();
