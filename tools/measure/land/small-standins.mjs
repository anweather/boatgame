#!/usr/bin/env node
// The small things' stand-ins in the open Editor (F51, SmallLevels, SmallStandIns): with the clock and the weather held, before (SmallLevels.Off, as before) and after; home's rocks and ground pictured from either side of their line (its true metres from the island's LODGroup, the LoD bias in) at the game's view and narrowed on its thickest knot of small rocks above the beach, and a sharp narrowed drift across the line looking down on them; a walk through the village from the dock's head through the fire to 170 m inland of it at a person's eyes looking at the fire, at each stop the loose things in view within and past their lines and how many of them (and of their renderers) were drawn (Renderer.isVisible), and the frame's draws; another player's body (a figure made for it) pictured at 100, 300 and 700 m and a sharp drift across 150 m; then the city's scene (Mawas, bone:13, by default) at 11:00: a sharp drift down on the market across the people's 45 m and 150 m lines and a drift down its main street from 700 m to the market (the furniture's lines), and stills of each. A drift's frames are 1920x1080 at a narrowed view (the Game view set to that size, and back after), its largest jump by measure/land/tree-standins-jumps.py, then made into an MP4 and the frames deleted; a contact sheet of the stills (small-standins-sheet.py). --only rocks,walk,body,city. Takes the graphics lock.
import { mkdirSync, rmSync, writeFileSync, appendFileSync } from 'node:fs';
import { execFileSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/land/small-standins.mjs <folder> [--only rocks,walk,body,city] [--at bone:13] [--hour 11] [--keep-frames]';
const args = process.argv.slice(2);
if (!args[0] || args[0] === '--help' || args[0] === '-h') { console.log(usage); process.exit(args[0] ? 0 : 1); }
const out = path.resolve(args[0]);
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 && args[i + 1] ? args[i + 1] : d; };
const only = flag('--only', 'rocks,walk,body,city').split(',');
const cityAt = flag('--at', 'bone:13');
const hour = Number(flag('--hour', '11'));
const keepFrames = args.includes('--keep-frames');
const cityScene = 'Assets/Boat/Scenes/Modules/City.unity';
const worldScene = 'Assets/Boat/Scenes/SailingTest.unity';
const report = path.join(out, 'numbers.txt');
mkdirSync(out, { recursive: true });
writeFileSync(report, '');
const say = (line) => { console.log(line); appendFileSync(report, line + '\n'); };
const ev = async (code, seconds = 120) => editor.text(await editor.evaluate(code, { timeoutSeconds: seconds }));
const modes = [['before', 'true'], ['after', 'false']];

const hold = (source) => `
var helm = UnityEngine.Object.FindFirstObjectByType<Helm>(); if (helm != null) { helm.Aboard(false); if (helm.overview != null) helm.overview.enabled = false; }
var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false;
var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.show = false;
if (Sailor.Mine != null) Sailor.Mine.enabled = false;
if (SkyInScene.Handed.InScene != null) {
  SkyInScene.Handed.InScene.SetHour(${hour}f);
  double held = GameClock.Now;
  GameClock.AskSource("${source}", GameClock.Rank.Measurer, () => held);
  var sky = SkyInScene.Handed.InScene; int seed = sky.seed;
  sky.force = new WeatherCells.Local();
  sky.held = (at, into) => WeatherCells.Hold(seed, at, new WeatherCells.Local(), into);
}
return 1;`;

const quiet = (hide) => `
foreach (var s in PalmStand.Live) s.Hidden = ${hide};
if (Village.Instance != null) foreach (var p in Village.Instance.GetComponentsInChildren<UnityEngine.ParticleSystemRenderer>(true)) p.enabled = !${hide};
return 1;`;

const selectView = (index) => `var gv = asm.GetType("UnityEditor.GameView"); var any = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic; int was = -1;
foreach (var w in UnityEngine.Resources.FindObjectsOfTypeAll(gv)) { was = (int)gv.GetProperty("selectedSizeIndex", any).GetValue(w); gv.GetMethod("SizeSelectionCallback", any).Invoke(w, new object[] { ${index}, null }); }
return was;`;

const fixedView = `
var asm = typeof(UnityEditor.Editor).Assembly;
var sizesType = asm.GetType("UnityEditor.GameViewSizes");
var sizes = typeof(UnityEditor.ScriptableSingleton<>).MakeGenericType(sizesType).GetProperty("instance").GetValue(null);
var group = sizesType.GetMethod("GetGroup").Invoke(sizes, new object[] { (int)UnityEditor.GameViewSizeGroupType.Standalone });
var groupType = group.GetType();
int total = (int)groupType.GetMethod("GetTotalCount").Invoke(group, null), found = -1;
for (int i = 0; i < total && found < 0; i++) { var gs = groupType.GetMethod("GetGameViewSize").Invoke(group, new object[] { i }); var t = gs.GetType(); if ((int)t.GetProperty("width").GetValue(gs) == 1920 && (int)t.GetProperty("height").GetValue(gs) == 1080 && t.GetProperty("sizeType").GetValue(gs).ToString() == "FixedResolution") found = i; }
if (found < 0) {
  var made = System.Activator.CreateInstance(asm.GetType("UnityEditor.GameViewSize"), new object[] { System.Enum.Parse(asm.GetType("UnityEditor.GameViewSizeType"), "FixedResolution"), 1920, 1080, "1920x1080" });
  groupType.GetMethod("AddCustomSize").Invoke(group, new object[] { made });
  found = (int)groupType.GetMethod("GetTotalCount").Invoke(group, null) - 1;
}
${selectView('found')}`;

const stats = 'return UnityEditor.UnityStats.drawCalls + "," + UnityEditor.UnityStats.batches + "," + UnityEditor.UnityStats.triangles;';

async function counts() {
  const rows = [];
  for (let i = 0; i < 4; i++) { await editor.frames(2); rows.push(String(await ev(stats)).split(',').map(Number)); }
  const mean = (k) => Math.round(rows.reduce((s, r) => s + r[k], 0) / rows.length);
  return { draws: mean(0), batches: mean(1), triangles: mean(2) };
}

async function still(file, pre, at, way, metres, over, fov) {
  await ev(`${pre} var old = UnityEngine.Object.FindFirstObjectByType<EyeDrift>(); if (old != null) UnityEngine.Object.Destroy(old.gameObject); EyeDrift.Send(${at}, ${way}, ${metres}f, ${metres}f, 100000f, ${over}f, ${fov}f); return 1;`);
  await editor.seconds(1.5);
  await editor.frames(4);
  await editor.capture(file);
  await editor.frames(2);
  await ev('var d = UnityEngine.Object.FindFirstObjectByType<EyeDrift>(); if (d != null) UnityEngine.Object.Destroy(d.gameObject); UnityEngine.Camera.main.fieldOfView = 60f; return 1;');
}

const sharpRuns = [];

async function drift(pre, r, mode) {
  const frames = path.join(out, 'sharp', `${r.name}-${mode}`);
  rmSync(frames, { recursive: true, force: true });
  mkdirSync(frames, { recursive: true });
  await ev(`UnityEngine.Time.captureFramerate = 30; ${pre} EyeDrift.Send(${r.at}, ${r.way}, ${r.from}f, ${r.to}f, ${r.seconds ?? 6}f, ${r.over}f, ${r.fov}f, @"${frames}"); return 1;`);
  await editor.seconds(4);
  console.log(`  ${r.name} ${mode}: the view ${await ev('var c = UnityEngine.Camera.main; return c.name + " " + c.fieldOfView.ToString("0.0") + " degrees";')}`);
  await editor.until('var d = UnityEngine.Object.FindFirstObjectByType<EyeDrift>(); return d == null || d.Done;', { seconds: 1200, what: 'the sharp drift finished' });
  await editor.frames(5);
  writeFileSync(path.join(out, 'sharp', `${r.name}-${mode}-drift.csv`), String(await ev('var d = UnityEngine.Object.FindFirstObjectByType<EyeDrift>(); var r = d.Rows; UnityEngine.Object.Destroy(d.gameObject); UnityEngine.Time.captureFramerate = 0; UnityEngine.Camera.main.fieldOfView = 60f; return r;')));
  if (!sharpRuns.some((k) => k.name === r.name)) sharpRuns.push(r);
}

function films() {
  const lines = sharpRuns.flatMap((r) => (r.lines ?? [r.line]).map((l) => `${r.name}:${l}:${r.over}:${r.box}`));
  if (lines.length === 0) return;
  say(execFileSync('python3', [path.resolve('tools/measure/land/tree-standins-jumps.py'), path.join(out, 'sharp'), ...lines], { encoding: 'utf8' }).trim());
  for (const r of sharpRuns)
    for (const [mode] of modes) {
      const frames = path.join(out, 'sharp', `${r.name}-${mode}`);
      execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '30', '-i', path.join(frames, 'f%04d.png'), '-pix_fmt', 'yuv420p', '-crf', '20', path.join(out, `${r.name}-${mode}.mp4`)]);
      if (!keepFrames) rmSync(frames, { recursive: true, force: true });
    }
}

const home = `
RaisedIsland Home() {
  var fire = Village.Instance.Fire; RaisedIsland best = null; float bd = float.MaxValue;
  foreach (var b in Islands.Instance.Raised) { if (b.root == null) continue; float d = (b.Centre - new UnityEngine.Vector3(fire.x, 0f, fire.z)).magnitude; if (d < bd) { bd = d; best = b; } }
  return best;
}
var island = Home();
var group = island.root.GetComponent<UnityEngine.LODGroup>();
var middle = group.transform.TransformPoint(group.localReferencePoint);
UnityEngine.Vector3 Knot() {
  var rocks = island.Of<RocksStep.Made>().rocks.rocks; var t = island.root.transform; var best = middle; int most = -1;
  foreach (var a in rocks) { if (a.size.x >= IslandRocks.FarFrom || a.at.y < 7f) continue; int n = 0; foreach (var b in rocks) if (b.size.x < IslandRocks.FarFrom && (b.at - a.at).sqrMagnitude < 400f) n++; if (n > most) { most = n; best = t.TransformPoint(a.at); } }
  return best;
}
var knot = Knot();
var way = knot - middle; way.y = 0f; way.Normalize();
float LineAt(float fov) { var lods = group.GetLODs(); return group.size * UnityEngine.QualitySettings.lodBias / (lods[0].screenRelativeTransitionHeight * 2f * UnityEngine.Mathf.Tan(fov * 0.5f * UnityEngine.Mathf.Deg2Rad)); }
`;

async function rocks() {
  const info = String(await ev(`${home} var k = island.Of<RocksStep.Made>().rocks.rocks; int small = 0; foreach (var r in k) if (r.size.x < IslandRocks.FarFrom) small++;
return (knot - middle).magnitude + "," + knot.y + "," + LineAt(UnityEngine.Camera.main.fieldOfView) + "," + UnityEngine.Camera.main.fieldOfView + "," + UnityEngine.QualitySettings.lodBias + "," + group.size + "," + k.Count + "," + small + "," + group.fadeMode;`)).split(',');
  const [off, knotY, line60, viewFov, bias, size, all, small] = info.slice(0, 8).map(Number);
  const rocksTo = Number(await ev('return SmallLevels.RocksNearTo;'));
  say(`rocks: home's ${all} rocks (${small} under ${2} m, drawn near only); the knot ${off.toFixed(0)} m from the island's middle, ${knotY.toFixed(1)} m up; the line ${line60.toFixed(0)} m (a ${viewFov.toFixed(1)} degree view; SmallLevels.RocksNearTo ${rocksTo} m, the LoD bias ${bias} taken out); the group ${size} m, ${info[8]}`);
  const over = 700;
  const toEye = (d) => Math.sqrt(Math.max(1, d * d - over * over)) - off;
  const fov = 3;
  for (const [mode, offFlag] of modes) {
    await ev(`SmallLevels.Off = ${offFlag}; return 1;`);
    await editor.frames(3);
    for (const d of [line60 - 150, line60 + 150]) {
      const m = toEye(d);
      await still(path.join(out, `rocks-${Math.round(d)}m-${mode}.png`), home, 'knot', 'way', m, over, fov);
    }
    const from = toEye(line60 + 220), to = toEye(line60 - 220);
    await drift(home, { name: 'rocks', at: 'knot', way: 'way', from, to, over, fov, line: Math.round(Math.sqrt(toEye(line60) ** 2 + over * over)), box: 0.35, seconds: 8 }, mode);
  }
  await ev('SmallLevels.Off = false; return 1;');
}

const village = `
var v = Village.Instance;
var plan = IslandPlan.Home(v.seed);
var toSea = new UnityEngine.Vector3(plan.villageWay.x, 0f, plan.villageWay.y).normalized;
var fire = v.Fire;
var dock = v.DockHead;
UnityEngine.Vector3 Ground(UnityEngine.Vector3 p) { if (UnityEngine.Physics.Raycast(p + UnityEngine.Vector3.up * 200f, UnityEngine.Vector3.down, out var hit, 400f, ~0, UnityEngine.QueryTriggerInteraction.Ignore)) return hit.point; return p; }
`;

const looseNow = (stop, of) => `${village}
var a = dock; var b = fire - toSea * 170f; var flat = a + (b - a) * (${stop}f / ${of - 1}f);
var eye = Ground(flat) + UnityEngine.Vector3.up * 1.62f;
var cam = UnityEngine.Camera.main; cam.fieldOfView = 60f;
var toward = fire - eye; toward.y = 0f; if (toward.sqrMagnitude < 1f) toward = -toSea;
cam.transform.SetPositionAndRotation(eye, UnityEngine.Quaternion.LookRotation(toward.normalized));
return 1;`;

const looseCount = `
var cam = UnityEngine.Camera.main; var planes = UnityEngine.GeometryUtility.CalculateFrustumPlanes(cam);
int within = 0, past = 0, pastDrawn = 0, withinDrawn = 0, pastRenderers = 0, withinRenderers = 0;
foreach (var x in LooseThings.Instance.All) {
  if (x == null || !x.gameObject.activeInHierarchy) continue;
  float size = LooseThings.SizeOf(x.gameObject); if (size <= 0f) continue;
  var drawn = x.GetComponentsInChildren<UnityEngine.MeshRenderer>();
  bool inView = false; foreach (var r in drawn) if (UnityEngine.GeometryUtility.TestPlanesAABB(planes, r.bounds)) inView = true;
  if (!inView) continue;
  int seen = 0; foreach (var r in drawn) if (r.isVisible) seen++;
  float d = (x.transform.position - cam.transform.position).magnitude;
  if (d <= SmallLevels.LineOf(size)) { within++; withinRenderers += seen; if (seen > 0) withinDrawn++; } else { past++; pastRenderers += seen; if (seen > 0) pastDrawn++; }
}
return within + "," + withinDrawn + "," + withinRenderers + "," + past + "," + pastDrawn + "," + pastRenderers;`;

async function walk() {
  const kinds = String(await ev(`${village} var by = new System.Collections.Generic.SortedDictionary<string, int>(); foreach (var x in LooseThings.Instance.All) if (x != null) { float d = (x.transform.position - fire).magnitude; if (d > 400f) continue; float s = LooseThings.SizeOf(x.gameObject); var k = x.Kind + " (" + s.ToString("0.0") + " m, line " + SmallLevels.LineOf(s).ToString("0") + " m)"; by[k] = by.TryGetValue(k, out var n) ? n + 1 : 1; } var l = new System.Collections.Generic.List<string>(); foreach (var kv in by) l.Add(kv.Value + " " + kv.Key); return string.Join("; ", l) + " | the walk " + (dock - (fire - toSea * 170f)).magnitude.ToString("0") + " m from the dock's head through the fire to 170 m inland of it, looking at the fire";`));
  say(`walk: the loose things within 400 m of the fire: ${kinds}`);
  const stops = 16;
  for (const [mode, offFlag] of modes) {
    await ev(`SmallLevels.Off = ${offFlag}; return 1;`);
    let past = 0, pastDrawn = 0, pastRenderers = 0, within = 0, withinDrawn = 0;
    for (let i = 0; i < stops; i++) {
      await ev(looseNow(i, stops));
      await editor.seconds(1);
      await editor.frames(3);
      const n = String(await ev(looseCount)).split(',').map(Number);
      const c = await counts();
      within += n[0]; withinDrawn += n[1]; past += n[3]; pastDrawn += n[4]; pastRenderers += n[5];
      say(`walk ${mode} stop ${i}: in view, ${n[0]} loose things within their line (${n[1]} drawn, ${n[2]} renderers), ${n[3]} past it (${n[4]} drawn, ${n[5]} renderers); the frame ${c.draws} draws`);
      if (i === 0 || i === stops - 1) await editor.capture(path.join(out, `walk-stop${i}-${mode}.png`));
    }
    say(`walk ${mode}: over ${stops} stops, ${within} loose things in view within their line (${withinDrawn} drawn), ${past} in view past it (${pastDrawn} drawn, ${pastRenderers} renderers drawn)`);
  }
  await ev('SmallLevels.Off = false; return 1;');
}

const figure = `${village}
var spot = Ground(fire + toSea * 12f);
UnityEngine.GameObject Figure() { var f = UnityEngine.GameObject.Find("F51 figure"); if (f != null) return f; var rb = RobotBody.Make("F51 figure", false, 1); if (rb == null) return null; rb.transform.SetPositionAndRotation(spot, UnityEngine.Quaternion.LookRotation(toSea)); return rb.gameObject; }
var fig = Figure();
var chest = spot + UnityEngine.Vector3.up * 1f;
`;

async function body() {
  if (String(await ev(`${figure} return fig != null ? 1 : 0;`)) !== '1') { say('body: no robot kit, no figure made'); return; }
  const over = 12;
  for (const [mode, offFlag] of modes) {
    await ev(`SmallLevels.Off = ${offFlag}; return 1;`);
    for (const d of [100, 300, 700]) {
      const fov = Math.min(60, (2 * Math.atan(6 / d) * 180) / Math.PI);
      await still(path.join(out, `body-${d}m-${mode}.png`), figure, 'chest', 'toSea', d, over, fov);
    }
    await drift(figure, { name: 'body', at: 'chest', way: 'toSea', from: 200, to: 110, over, fov: 2.5, line: 150, box: 0.3, seconds: 6 }, mode);
  }
  await ev('SmallLevels.Off = false; var f = UnityEngine.GameObject.Find("F51 figure"); if (f != null) UnityEngine.Object.Destroy(f); return 1;');
}

const city = `
var c = CityScene.Instance; var plan = c.Plan;
float G(UnityEngine.Vector2 p) => c.GroundLocal(p);
var market = c.World(new UnityEngine.Vector3(plan.market.x, G(plan.market) + 1f, plan.market.y));
UnityEngine.Vector2 Far() { var main = plan.Main; var best = plan.market; float bd = -1f; if (main != null) foreach (var p in main.way.points) { var q = new UnityEngine.Vector2(p.x, p.z); float d = (q - plan.market).magnitude; if (d > bd) { bd = d; best = q; } } return best; }
var far = Far();
var street = new UnityEngine.Vector3(far.x - plan.market.x, 0f, far.y - plan.market.y).normalized;
var seaward = new UnityEngine.Vector3(plan.seaward.x, 0f, plan.seaward.y).normalized;
`;

async function inCity() {
  if (await editor.playing()) await editor.stopPlay();
  await editor.evaluate(`System.Environment.SetEnvironmentVariable("BOAT_CITY_AT", "${cityAt}"); UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${cityScene}"); return 1;`);
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 1f && CityScene.Instance != null' });
  await editor.until('return CityScene.Instance.Arrived;', { seconds: 400, every: 1000, what: 'the city laid and the player on its quay' });
  await ev(hold('small-standins'));
  await ev(`${city} EyeDrift.Send(market, street, 30f, 30f, 100000f, 15f, 40f); return 1;`);
  await editor.until('var p = UnityEngine.Object.FindFirstObjectByType<CityPeople>(); return p != null && p.shown > 0;', { seconds: 300, every: 1000, what: 'the people of the city out' });
  await ev('var d = UnityEngine.Object.FindFirstObjectByType<EyeDrift>(); if (d != null) UnityEngine.Object.Destroy(d.gameObject); return 1;');
  await editor.frames(30);
  say(`city: ${String(await ev(`${city} var fu = c.Furniture; var by = new int[SmallLevels.SizeClasses.Length + 1]; foreach (var k in fu.tiles.Keys) by[k.size]++; return plan.name + ", its main street's far end " + (far - plan.market).magnitude.ToString("0") + " m from the market; furniture tiles by size class (to 1, 2, 4 m, larger): " + string.Join(", ", by) + "; lines " + SmallLevels.ClassLine(0) + ", " + SmallLevels.ClassLine(1) + ", " + SmallLevels.ClassLine(2) + " m";`))}`);
  const spot = String(await ev(`${city} var p = UnityEngine.Object.FindFirstObjectByType<CityPeople>(); var best = market; int most = -1;
foreach (var a in p.Figures) { int n = 0; foreach (var b in p.Figures) if ((a.at - b.at).sqrMagnitude < 144f) n++; if (n > most) { most = n; best = c.World(new UnityEngine.Vector3(a.at.x, G(a.at) + 1f, a.at.y)); } }
return best.x.ToString(System.Globalization.CultureInfo.InvariantCulture) + "f, " + best.y.ToString(System.Globalization.CultureInfo.InvariantCulture) + "f, " + best.z.ToString(System.Globalization.CultureInfo.InvariantCulture) + "f|" + most + "|" + (best - market).magnitude.ToString("0");`)).split('|');
  say(`city: the crowd's thickest spot (${spot[1]} people within 12 m, the world's clock held so they stand still) ${spot[2]} m from the market`);
  const crowd = `new UnityEngine.Vector3(${spot[0]})`;
  const runs = [
    { name: 'people45', at: crowd, way: 'street', from: 75, to: 25, over: 10, fov: 16, line: 45, box: 0.3, seconds: 8 },
    { name: 'people150', at: crowd, way: 'street', from: 220, to: 110, over: 25, fov: 7, line: 150, box: 0.3, seconds: 8 },
    { name: 'street', at: 'market', way: 'street', from: 700, to: 60, over: 30, fov: 14, lines: [150, 300, 600], box: 0.3, seconds: 14 },
  ];
  for (const [mode, offFlag] of modes) {
    await ev(`SmallLevels.Off = ${offFlag}; return 1;`);
    await editor.frames(3);
    for (const d of [30, 60, 200, 400]) {
      const fov = d <= 60 ? 40 : 14;
      await still(path.join(out, `city-${d}m-${mode}.png`), city, 'market', 'street', d, Math.max(15, d * 0.1), fov);
      const people = String(await ev('var p = UnityEngine.Object.FindFirstObjectByType<CityPeople>(); return p != null ? p.shown + " shown (" + p.near + " near, " + p.far + " far, " + p.fading + " fading)" : "no people";'));
      const c = await counts();
      say(`city ${mode} ${d} m: people ${people}; the frame ${c.draws} draws, ${c.triangles} triangles`);
    }
    for (const r of runs) await drift(city, r, mode);
  }
  await ev('SmallLevels.Off = false; return 1;');
}

let viewWas;
let opened = false;
try {
  await take('small-standins.mjs');
  await editor.ready();
  const world = only.some((o) => ['rocks', 'walk', 'body'].includes(o));
  if (world) {
    await editor.play({ when: 'UnityEngine.Application.isPlaying && SeaInScene.Handed.InScene != null && Islands.Instance != null && Village.Instance != null && UnityEngine.Time.time > 4f' });
    await editor.until('return Islands.Instance == null || Islands.Instance.Ready;', { seconds: 300, what: 'the islands ready' });
    await ev(hold('small-standins'));
    await ev(quiet('true'));
    viewWas ??= Number(await ev(fixedView));
    await editor.frames(10);
    if (only.includes('rocks')) await rocks();
    if (only.includes('walk')) await walk();
    if (only.includes('body')) await body();
    await ev(quiet('false'));
  }
  if (only.includes('city')) {
    opened = true;
    viewWas ??= Number(await ev(fixedView));
    await inCity();
  }
  films();
  console.log(execFileSync('python3', [path.resolve('tools/measure/land/small-standins-sheet.py'), out], { encoding: 'utf8' }).trim());
} catch (e) { editor.fail(e); }
finally {
  if (viewWas !== undefined && viewWas >= 0) await ev(`var asm = typeof(UnityEditor.Editor).Assembly; ${selectView(viewWas)}`).catch(() => { });
  await ev('SmallLevels.Off = false; GameClock.GiveUpSource("small-standins"); GameClock.Hold(false); if (Sailor.Mine != null) Sailor.Mine.enabled = true; return 1;').catch(() => { });
  if (opened) {
    await editor.stopPlay().catch(() => { });
    await editor.evaluate(`System.Environment.SetEnvironmentVariable("BOAT_CITY_AT", null); UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${worldScene}"); return 1;`).catch(() => { });
  }
}
