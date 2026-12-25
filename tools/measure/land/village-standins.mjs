#!/usr/bin/env node
// The village's stand-ins in the open Editor (F50, VillageLevels, VillageStandIns): the home village pictured from --at metres (50, 200, 600, 2000) out to sea from its fire, at the game's view and narrowed to about 40 m high, with the clock and the weather held, without stand-ins (before: VillageLevels.Off, the parts drawn one by one as before) and with (after), and a contact sheet; at each distance the village's renderers drawn and the frame's draws and triangles; the levels weighed (parts merged, triangles and draws a level); --film an approach from 2.2 km to 40 m off its shore, before and after, counted by measure/land/survey.py; --sharp a narrowed drift across each line (300 m, 600 m; --lines picks) looking down on the huts from inland at 1920x1080 (the Game view set to that size, and back after), a box of them with no sea in it, the palms and the village's smoke hidden for it (their sway and drift are not the village's), the largest jump by measure/land/tree-standins-jumps.py. Takes the graphics lock.
import { mkdirSync, rmSync, writeFileSync } from 'node:fs';
import { execFileSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/land/village-standins.mjs <folder> [--at 50,200,600,2000] [--film] [--seconds 24] [--sharp] [--lines 300,600] [--no-pictures] [--hour 10]';
const args = process.argv.slice(2);
if (!args[0] || args[0] === '--help' || args[0] === '-h') { console.log(usage); process.exit(args[0] ? 0 : 1); }
const out = path.resolve(args[0]);
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 && args[i + 1] ? args[i + 1] : d; };
const distances = flag('--at', '50,200,600,2000').split(',').map(Number);
const film = args.includes('--film');
const sharp = args.includes('--sharp');
const pictures = !args.includes('--no-pictures');
const seconds = Number(flag('--seconds', '24'));
const hour = Number(flag('--hour', '10'));
mkdirSync(out, { recursive: true });

const place = `
var v = Village.Instance;
var plan = IslandPlan.Home(v.seed);
var toSea = new UnityEngine.Vector3(plan.villageWay.x, 0f, plan.villageWay.y).normalized;
var fire = v.Fire;
`;

const over = (metres) => Math.min(60, Math.max(6, metres * 0.03));

const goTo = (metres, fov) => `${place}
var target = fire + UnityEngine.Vector3.up * 2f;
var eye = fire + toSea * ${metres}f + UnityEngine.Vector3.up * ${over(metres)}f;
var cam = UnityEngine.Camera.main;
cam.fieldOfView = ${fov}f;
cam.transform.SetPositionAndRotation(eye, UnityEngine.Quaternion.LookRotation(target - eye));
return 1;`;

const ready = `
var helm = UnityEngine.Object.FindFirstObjectByType<Helm>(); if (helm != null) { helm.Aboard(false); if (helm.overview != null) helm.overview.enabled = false; }
var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false;
var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.show = false;
if (SkyInScene.Handed.InScene != null) {
  SkyInScene.Handed.InScene.SetHour(${hour}f);
  double held = GameClock.Now;
  GameClock.AskSource("village-standins", GameClock.Rank.Measurer, () => held);
  var sky = SkyInScene.Handed.InScene; int seed = sky.seed;
  sky.force = new WeatherCells.Local();
  sky.held = (at, into) => WeatherCells.Hold(seed, at, new WeatherCells.Local(), into);
}
return Village.Instance != null && Village.Instance.GetComponent<VillageStandIns>() != null ? 1 : 0;`;

const drawn = `int on = 0, all = 0;
foreach (var r in Village.Instance.GetComponentsInChildren<UnityEngine.Renderer>(true)) { all++; if (r.enabled && r.gameObject.activeInHierarchy) on++; }
return on + "," + all;`;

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

const stillAround = (hide) => `
foreach (var s in PalmStand.Live) s.Hidden = ${hide};
foreach (var p in Village.Instance.GetComponentsInChildren<UnityEngine.ParticleSystemRenderer>(true)) p.enabled = !${hide};
return 1;`;

const stats = 'return UnityEditor.UnityStats.drawCalls + "," + UnityEditor.UnityStats.batches + "," + UnityEditor.UnityStats.triangles;';

const weigh = `var s = Village.Instance.GetComponent<VillageStandIns>();
int Tris(System.Collections.Generic.IReadOnlyList<UnityEngine.Renderer> l) { int n = 0; foreach (var r in l) n += r.GetComponent<UnityEngine.MeshFilter>().sharedMesh.triangles.Length / 3; return n; }
return "parts merged " + s.Parts + "|whole " + s.WholeTriangles + " triangles in " + s.Whole.Count + " draws|plain " + s.PlainTriangles + " triangles in " + s.Plain.Count + " draws|block " + s.BlockTriangles + " triangles in " + s.Block.Count + " draws|thatch (instanced, to 600 m) " + BuildingKit.Instance.Roofs + " roofs";`;

const sharpRuns = [
  { name: 'line300', from: 380, to: 150, over: 200, line: 300, box: 0.3, inland: 4, fov: 9 },
  { name: 'line600', from: 560, to: 300, over: 420, line: 600, box: 0.3, inland: 4, fov: 7 },
].filter((r) => flag('--lines', '300,600').split(',').map(Number).includes(r.line));

async function counts() {
  const rows = [];
  for (let i = 0; i < 5; i++) { await editor.frames(2); rows.push(String(await editor.evaluate(stats)).split(',').map(Number)); }
  const mean = (k) => Math.round(rows.reduce((s, r) => s + r[k], 0) / rows.length);
  return { draws: mean(0), batches: mean(1), triangles: mean(2) };
}

async function look(metres, fov) {
  await editor.evaluate(goTo(metres, fov));
  await editor.seconds(1.5);
  await editor.evaluate(goTo(metres, fov));
  await editor.frames(3);
}

const zoom = (metres) => Math.min(60, (2 * Math.atan(20 / metres) * 180) / Math.PI);

let viewWas;
try {
  await take('village-standins.mjs');
  await editor.ready();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && SeaInScene.Handed.InScene != null && Islands.Instance != null && Village.Instance != null && UnityEngine.Time.time > 4f' });
  if (Number(await editor.evaluate(ready)) !== 1) throw new Error('the village has no stand-ins (started with -no-village-standins?)');
  await editor.until('return Islands.Instance == null || Islands.Instance.Ready;', { seconds: 300, what: 'the islands ready' });
  const lines = [];
  for (const [mode, off] of [['before', 'true'], ['after', 'false']]) {
    await editor.evaluate(`VillageLevels.Off = ${off}; return 1;`);
    await editor.frames(3);
    for (const metres of pictures ? distances : []) {
      for (const [kind, fov] of [['', 60], ['-zoom', zoom(metres)]]) {
        await look(metres, fov);
        const file = path.join(out, `village-${metres}m${kind}-${mode}.png`);
        await editor.capture(file);
        console.log(file);
      }
      await look(metres, 60);
      const [on, all] = String(await editor.evaluate(drawn)).split(',').map(Number);
      const c = await counts();
      const line = `${mode} ${metres} m: the village's renderers ${on} drawn of ${all}; the frame ${c.draws} draws, ${c.batches} batches, ${c.triangles} triangles`;
      console.log(line);
      lines.push(line);
    }
    if (film) {
      const films = path.join(out, 'films');
      const frames = path.join(films, `village-${mode}-film`);
      rmSync(frames, { recursive: true, force: true });
      mkdirSync(frames, { recursive: true });
      await look(2200, 60);
      await editor.evaluate(`UnityEngine.Time.captureFramerate = 30; ${place} EyeDrift.Send(fire + UnityEngine.Vector3.up * 2f, toSea, 2200f, 40f, ${seconds}f, 12f); return 1;`);
      await editor.seconds(2.5);
      await editor.evaluate(`UnityEngine.Object.FindFirstObjectByType<FrameMeter>().Record(@"${frames}", ${seconds * 6}f, 30f); return 1;`);
      await editor.until('var d = UnityEngine.Object.FindFirstObjectByType<EyeDrift>(); return d == null || d.Done;', { seconds: seconds * 40 + 120, what: 'the drift finished' });
      await editor.until('return !UnityEngine.Object.FindFirstObjectByType<FrameMeter>().IsRecording;', { seconds: seconds * 40 + 120, what: 'the film finished' });
      writeFileSync(path.join(films, `village-${mode}-drift.csv`), String(await editor.evaluate('var d = UnityEngine.Object.FindFirstObjectByType<EyeDrift>(); var r = d.Rows; UnityEngine.Object.Destroy(d.gameObject); UnityEngine.Time.captureFramerate = 0; return r;')));
      execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '30', '-i', path.join(frames, 'f%04d.jpg'), '-pix_fmt', 'yuv420p', path.join(films, `village-${mode}.mp4`)]);
    }
    if (sharp) { viewWas ??= Number(await editor.evaluate(fixedView)); await editor.evaluate(stillAround('true')); await editor.frames(5); }
    for (const r of sharp ? sharpRuns : []) {
      const frames = path.join(out, 'sharp', `${r.name}-${mode}`);
      rmSync(frames, { recursive: true, force: true });
      mkdirSync(frames, { recursive: true });
      await editor.evaluate(`UnityEngine.Time.captureFramerate = 30; ${place} var at = fire - toSea * ${r.inland}f + UnityEngine.Vector3.up * 2f; EyeDrift.Send(at, -toSea, ${r.from}f, ${r.to}f, 6f, ${r.over}f, ${r.fov}f, @"${frames}"); return 1;`);
      await editor.until('var d = UnityEngine.Object.FindFirstObjectByType<EyeDrift>(); return d == null || d.Done;', { seconds: 900, what: 'the sharp drift finished' });
      await editor.frames(5);
      writeFileSync(path.join(out, 'sharp', `${r.name}-${mode}-drift.csv`), String(await editor.evaluate('var d = UnityEngine.Object.FindFirstObjectByType<EyeDrift>(); var r = d.Rows; UnityEngine.Object.Destroy(d.gameObject); UnityEngine.Time.captureFramerate = 0; UnityEngine.Camera.main.fieldOfView = 60f; return r;')));
    }
    if (sharp) { await editor.evaluate(stillAround('false')); await editor.frames(5); }
  }
  if (viewWas !== undefined && viewWas >= 0) await editor.evaluate(`var asm = typeof(UnityEditor.Editor).Assembly; ${selectView(viewWas)}`);
  if (sharp) console.log(execFileSync('python3', [path.resolve('tools/measure/land/tree-standins-jumps.py'), path.join(out, 'sharp'), ...sharpRuns.map((r) => `${r.name}:${r.line}:${r.over}:${r.box}`)], { encoding: 'utf8' }).trim());
  await editor.evaluate('VillageLevels.Off = false; return 1;');
  const weighed = String(await editor.evaluate(weigh)).split('|').filter(Boolean);
  console.log(weighed.join('\n'));
  writeFileSync(path.join(out, 'weighed.txt'), [...weighed, ...lines].join('\n') + '\n');
  if (film) console.log(execFileSync('python3', [path.resolve('tools/measure/land/survey.py'), path.join(out, 'films')], { encoding: 'utf8' }).trim());
  if (pictures) console.log(execFileSync('python3', [path.resolve('tools/measure/land/village-standins-sheet.py'), out, distances.join(',')], { encoding: 'utf8' }).trim());
} catch (e) { editor.fail(e); }
finally {
  await editor.evaluate('VillageLevels.Off = false; GameClock.GiveUpSource("village-standins"); return 1;').catch(() => { });
}
