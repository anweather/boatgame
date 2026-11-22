#!/usr/bin/env node
// The golden views (T43): a fixed set of views (tools/golden-views.txt: a place, an hour and a weather each, the shared clock held, seed 1) taken in the open Editor, each compared region by region (the sky, the horizon's band, the sea or ground below, the near thing) with the picture the user approved (docs/golden/<view>.jpg); a view moved past its limit fails, with the approved, the taken and where they differ side by side. approve takes a new picture as the golden one, only after the user has seen it.
import { spawnSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import * as editor from './lib/editor.mjs';
import { root, here } from './lib/machine.mjs';
import { readViews, forced, held, flash, fog } from './lib/views.mjs';
import { take as lock } from './lib/lock.mjs';

const usage = `node tools/golden.mjs take [folder] [--only a,b] [--tamper fog|palm]
    takes every view (default folder unity/Builds/golden/take), small JPEGs; --tamper makes a deliberate change first
    (fog: a fog bank over every view; palm: the palm nearest the dock moved 4 m), to prove the comparison finds it
node tools/golden.mjs compare [folder] [--out <folder>] [--golden <folder>]
    each taken view against docs/golden/: a line a view, its regions' difference, PASS or MOVED; compare.json and a
    picture of each view beside its approved one in --out (default <folder>/compare); exits 1 when any moved;
    --golden compares against another folder of views instead (two takes, to see how much a view moves by itself)
node tools/golden.mjs sheet [folder] <out.jpg>
    a contact sheet of a folder of views, for the user to look over
node tools/golden.mjs approve <view|all> [folder]
    copies the taken view into docs/golden/ as the approved one: only after the user has seen and approved it`;

export const limits = { mean: 3.5, p95: 14 };
export const columns = ['name', 'hour', 'place', 'yaw', 'pitch', 'fov', 'weather', 'with', 'near'];
export const viewsFile = path.join(root, 'tools', 'golden-views.txt');
export const goldenDir = path.join(root, 'docs', 'golden');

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

export function placeCode(place) {
  const [kind, rest = ''] = place.split(':');
  const n = rest.split(',').map(Number);
  const ground = (v) => `Ground(${v})`;
  switch (kind) {
    case 'sea': return `at = v.DockHead + way * ${n[0]}f + side * ${n[2] ?? 0}f; at.y = sea + ${n[1]}f;`;
    case 'dock': return `at = v.DockHead + way * ${n[0]}f; at.y = ${ground('at')} + ${n[1]}f;`;
    case 'hill': return `island = new UnityEngine.Vector3(home.village.x, 0f, home.village.y); var dv = island - home.path.top; dv.y = 0f; at = home.path.top + dv.normalized * ${n[0] || 0}f; at.y = ${ground('at')} + 1.7f;`;
    case 'hut': return `var h = v.Huts[${n[0]}]; at = h.middle + up * (HutPlan.FloorUp + 1.6f); door = h.Door - h.middle;`;
    case 'deck': return `var raft = OwnRafts.Instance.rafts[0]; var rat = v.DockHead + way * 60f; OwnRafts.Instance.Lay(raft, rat, UnityEngine.Quaternion.LookRotation(way, up)); if (raft.Sail != null) raft.Sail.set = 1f; at = raft.transform.position - way * 1.6f; at.y = sea + 1.9f; bow = way;`;
    case 'palm': return `UnityEngine.Transform best = null; float bd = float.MaxValue; foreach (var lg in UnityEngine.Resources.FindObjectsOfTypeAll<UnityEngine.LODGroup>()) { var t = lg.transform; if (t.name != "Palm" || !t.gameObject.scene.IsValid()) continue; float d = (t.position - v.DockHead).magnitude; if (d < bd && d > 30f) { bd = d; best = t; } } if (best == null) return "no palm"; at = best.position - way * 7f; at.y = ${ground('at')} + 1.7f; island = best.position;`;
    case 'forest': case 'wreck': return `var plan = IslandPlan.${kind === 'forest' ? 'Forest' : 'Wreck'}(v.seed); var c2 = plan.centre; var toVillage = (home.village - c2).normalized; var a2 = c2 + toVillage * ${n[0]}f; at = new UnityEngine.Vector3(a2.x, sea + ${n[1]}f, a2.y); island = new UnityEngine.Vector3(c2.x, 0f, c2.y);`;
    case 'xyz': return `at = new UnityEngine.Vector3(${n[0]}f, ${n[1]}f, ${n[2]}f);`;
    default: throw new Error(`no such place: ${place}`);
  }
}

export function yawCode(yaw) {
  const m = /^([a-z]+|-?[\d.]+)([+-][\d.]+)?$/.exec(yaw);
  if (!m) throw new Error(`no such yaw: ${yaw}`);
  const off = Number(m[2] ?? 0);
  const dir = {
    out: 'way', in: '-way', sun: '-UnityEngine.RenderSettings.sun.transform.forward', village: 'new UnityEngine.Vector3(home.village.x, at.y, home.village.y) - at',
    island: 'island - at', bow: 'bow', door: 'door',
  }[m[1]];
  return dir ? `var dir = ${dir}; dir.y = 0f; float yaw = UnityEngine.Mathf.Atan2(dir.x, dir.z) * UnityEngine.Mathf.Rad2Deg + ${off}f;` : `float yaw = ${Number(m[1]) + off}f;`;
}

const pre = `var v = Village.Instance; var home = IslandPlan.Home(v.seed); var up = UnityEngine.Vector3.up; var way = new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized; var side = new UnityEngine.Vector3(way.z, 0f, -way.x); float sea = Sea.Instance != null ? Sea.Instance.level : 0f; var inv = System.Globalization.CultureInfo.InvariantCulture;
float Ground(UnityEngine.Vector3 p) { float best = home.Height(new UnityEngine.Vector2(p.x, p.z)); foreach (var hit in UnityEngine.Physics.RaycastAll(p + up * 60f, UnityEngine.Vector3.down, 120f)) if (hit.rigidbody == null && hit.point.y > best) best = hit.point.y; return UnityEngine.Mathf.Max(best, sea); }
UnityEngine.Vector3 at = UnityEngine.Vector3.zero, island = UnityEngine.Vector3.zero, bow = way, door = way;`;

const figureCode = (kind) => `var body = UnityEngine.GameObject.Find("Golden figure"); RobotBody rb = body != null ? body.GetComponent<RobotBody>() : RobotBody.Make("Golden figure", false, 2); if (rb == null) return 0; var cam = UnityEngine.Camera.main.transform; var f = cam.forward; f.y = 0f; f.Normalize(); var r = new UnityEngine.Vector3(f.z, 0f, -f.x);
var eyes = ${kind === 'beside' ? 'cam.position + r * 1.5f + f * 2.5f' : 'cam.position + f * 4f'}; eyes.y = cam.position.y - 0.1f; var face = ${kind === 'beside' ? '-f + r * 0.3f' : 'r'}; rb.Pose(eyes, UnityEngine.Mathf.Atan2(face.x, face.z) * UnityEngine.Mathf.Rad2Deg, 0f, 0f, false, 0f, null, null); foreach (var rr in rb.GetComponentsInChildren<UnityEngine.Renderer>(true)) rr.enabled = true; return 1;`;
const figureGone = 'var body = UnityEngine.GameObject.Find("Golden figure"); if (body != null) foreach (var rr in body.GetComponentsInChildren<UnityEngine.Renderer>(true)) rr.enabled = false; return 1;';

export const loadViews = (file = viewsFile) => readViews(file, columns);

function viewsJson(views) {
  return views.map((v) => ({ name: v.name, horizon: horizonShare(Number(v.pitch), Number(v.fov)), near: nearBox(v.near), loose: looseOf(v.weather) }));
}

const py = (args) => spawnSync(here.python, [path.join(root, 'tools', 'golden.py'), ...args], { encoding: 'utf8', maxBuffer: 1 << 26 });

async function takeAll(out, only, tamper) {
  const r = async (code) => editor.text(await editor.evaluate(code, { timeoutSeconds: 120 }));
  if (!only) rmSync(out, { recursive: true, force: true });
  mkdirSync(out, { recursive: true });
  await lock('golden.mjs');
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Village.Instance != null && Islands.Instance != null && Sky.Instance != null', seconds: 300 });
  await r(`var h = UnityEngine.Object.FindFirstObjectByType<Helm>(); h.Aboard(false); h.overview.enabled = false; var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false; var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false; return 1;`);
  if (tamper === 'palm') console.log(`tampered: ${await r(`${pre} UnityEngine.Transform best = null; float bd = float.MaxValue; foreach (var lg in UnityEngine.Resources.FindObjectsOfTypeAll<UnityEngine.LODGroup>()) { var t = lg.transform; if (t.name != "Palm" || !t.gameObject.scene.IsValid()) continue; float d = (t.position - v.DockHead).magnitude; if (d < bd && d > 30f) { bd = d; best = t; } } best.position += side * 4f; return "the palm nearest the dock moved 4 m";`)}`);
  const views = loadViews().filter((v) => !only || only.includes(v.name));
  for (const v of views) {
    const weather = (v.weather === '-' ? '' : v.weather).split(',').filter((p) => !p.startsWith('wind=') && !p.startsWith('loose=')).join(',') + (tamper === 'fog' && !/(^|,)fog=/.test(v.weather) ? ',fog=0.5' : '');
    const wind = /(?:^|,)wind=([\d.]+)/.exec(v.weather)?.[1];
    await r(`GameClock.Source = () => 2400.0; Sky.Instance.SetHour(${v.hour}f); return 1;`);
    await editor.frames(3);
    const where = await r(`${pre} ${placeCode(v.place)} ${yawCode(v.yaw)} var c = UnityEngine.Camera.main; c.transform.SetPositionAndRotation(at, UnityEngine.Quaternion.Euler(-(${v.pitch}f), yaw, 0f)); c.fieldOfView = ${v.fov}f; return string.Format(inv, "{0:0.0},{1:0.0},{2:0.0},{3:0.0}", at.x, at.y, at.z, yaw);`);
    if (where.startsWith('no ')) { console.log(`${v.name}: ${where}`); continue; }
    const [x, y, z] = where.split(',');
    const eye = { x, y, z };
    const w = weather.replace(/^,/, '');
    await r(`GameClock.Source = () => 2400.0; Sky.Instance.SetHour(${v.hour}f); Sky.Instance.force = ${forced(w)}; Sky.Instance.held = ${held(w, eye)}; Lightning.Held = ${flash(w, eye)}; Sky.Instance.heldFog = ${fog(w)};
${wind ? `Sky.Instance.driveSea = false; var sw = Sea.Instance.weather; sw.windStrength = ${wind}f; Sea.Instance.weather = sw;` : 'Sky.Instance.driveSea = true;'} return 1;`);
    await r(v.with === 'figure' || v.with === 'beside' ? figureCode(v.with) : figureGone);
    await editor.frames(30);
    await editor.until('return FarShapes.Instance == null || FarShapes.Instance.Ready;', { seconds: 60, every: 500, what: 'the far shapes made' }).catch(() => console.log(`far shapes not all made: ${v.name}`));
    await editor.until('return Islands.Instance == null || Islands.Instance.Ready;', { seconds: 60, every: 500, what: 'the islands made' }).catch(() => console.log(`islands not all made: ${v.name}`));
    await editor.frames(90);
    if (v.place === 'deck') await r(`var raft = OwnRafts.Instance.rafts[0]; var t = raft.transform.Find("Look") ?? raft.transform; var c = UnityEngine.Camera.main; var home = IslandPlan.Home(Village.Instance.seed); var f = new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized; var p = t.position - f * 1.6f; p.y = Sea.Instance.level + 1.9f; c.transform.SetPositionAndRotation(p, UnityEngine.Quaternion.Euler(-(${v.pitch}f), UnityEngine.Mathf.Atan2(f.x, f.z) * UnityEngine.Mathf.Rad2Deg, 0f)); return t.position.ToString();`);
    if (v.place === 'deck') await editor.frames(2);
    const shot = path.join(out, `${v.name}.png`);
    if (!(await editor.capture(shot))) console.log(`capture failed: ${v.name}`);
    for (let n = 0; n < 50 && !(existsSync(shot) && statSync(shot).size > 0); n++) await editor.tryEvaluate('return 1;');
    console.log(`${v.name}: at ${x}, ${y}, ${z} looking ${Number(where.split(',')[3]).toFixed(0)} degrees`);
  }
  await r('GameClock.Source = null; Sky.Instance.force = null; Sky.Instance.held = null; Lightning.Held = null; Sky.Instance.heldFog = null; Sky.Instance.driveSea = true; var body = UnityEngine.GameObject.Find("Golden figure"); if (body != null) UnityEngine.Object.Destroy(body); return 1;');
  await editor.stopPlay();
  const j = py(['jpg', out]);
  if (j.status !== 0) throw new Error(`golden.py jpg: ${j.stderr}`);
  writeFileSync(path.join(out, 'views.json'), JSON.stringify(viewsJson(loadViews()), null, 1));
}

export function compareFolders(taken, out, golden = goldenDir) {
  mkdirSync(out, { recursive: true });
  const views = loadViews().filter((v) => existsSync(path.join(taken, `${v.name}.jpg`)));
  const vj = path.join(out, 'views.json');
  writeFileSync(vj, JSON.stringify(viewsJson(views), null, 1));
  const c = py(['compare', taken, golden, out, vj]);
  if (c.status !== 0) throw new Error(`golden.py compare: ${c.stderr}`);
  const loose = Object.fromEntries(views.map((v) => [v.name, looseOf(v.weather)]));
  const results = JSON.parse(c.stdout).map((r) => judged(r, loose[r.name] ?? 1));
  writeFileSync(path.join(out, 'compare.json'), JSON.stringify({ limits, results }, null, 1));
  return results;
}

export function sayResult(r) {
  if (r.unapproved) return `WAITS ${r.name}: no approved picture yet (docs/golden/${r.name}.jpg)`;
  if (r.missing) return `MOVED ${r.name}: no ${r.missing} picture`;
  const regions = Object.entries(r.regions).map(([k, x]) => `${k} ${x.mean.toFixed(1)}/${x.p95.toFixed(1)}`).join(', ');
  return `${r.pass ? 'PASS ' : 'MOVED'} ${r.name}: ${regions}${r.pass ? '' : ` (moved: ${r.moved.join(', ')})`}`;
}

async function main() {
  const args = process.argv.slice(2);
  const what = args[0];
  if (!what || args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(what ? 0 : 1); }
  const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : d; };
  const plain = args.slice(1).filter((a, i, all) => !a.startsWith('--') && !['--only', '--tamper', '--out', '--golden'].includes(all[i - 1]));
  const takeDir = path.resolve(plain[0] ?? path.join(root, 'unity', 'Builds', 'golden', 'take'));
  try {
    if (what === 'take') {
      await takeAll(takeDir, flag('--only', null)?.split(','), flag('--tamper', null));
      console.log(`taken: ${takeDir}`);
    } else if (what === 'compare') {
      const results = compareFolders(takeDir, path.resolve(flag('--out', path.join(takeDir, 'compare'))), path.resolve(flag('--golden', goldenDir)));
      for (const r of results) console.log(sayResult(r));
      const moved = results.filter((r) => !r.pass);
      const waits = results.filter((r) => r.unapproved).length;
      console.log(`\ngolden views: ${results.length - moved.length - waits} as approved, ${waits} not yet approved, ${moved.length} moved${moved.length ? ` (${moved.map((r) => r.name).join(', ')})` : ''} (a region moves past a mean delta E of ${limits.mean} or a 95th percentile of ${limits.p95})`);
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
      for (const n of names) { copyFileSync(path.join(from, `${n}.jpg`), path.join(goldenDir, `${n}.jpg`)); console.log(`approved: docs/golden/${n}.jpg`); }
    } else { console.log(usage); process.exit(1); }
  } catch (e) { editor.fail(e); }
}

if (process.argv[1] && path.resolve(process.argv[1]) === path.resolve(new URL(import.meta.url).pathname.replace(/^\/([A-Za-z]:)/, '$1'))) await main();
