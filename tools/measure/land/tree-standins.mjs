#!/usr/bin/env node
// The trees' and plants' stand-ins in the open Editor (F49, TreeLevels, ForestStand, PalmStand, PlantStand): the home island (the palm nearest its dock past 30 m) and the forest island (its standing tree nearest home), each pictured from --at metres (300, 150, 80) out from that place, --over metres up (15), looking at it, without stand-ins (before: TreeLevels.Off, the islands raised again) and with (after), and a contact sheet; the levels weighed (triangles a tree or palm whole and plain, and the frame's draws with the palms drawn and with them hidden); --film drifts the eye in from 320 m to 60 m over each, before and after, and films it, the pops counted by measure/land/survey.py. Takes the graphics lock.
import { mkdirSync, rmSync, writeFileSync } from 'node:fs';
import { execFileSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/land/tree-standins.mjs <folder> [--only home|forest] [--at 300,150,80] [--over 15] [--film] [--seconds 24] [--no-pictures] [--sharp]';
const args = process.argv.slice(2);
if (!args[0] || args[0] === '--help' || args[0] === '-h') { console.log(usage); process.exit(args[0] ? 0 : 1); }
const out = path.resolve(args[0]);
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 && args[i + 1] ? args[i + 1] : d; };
const distances = flag('--at', '300,150,80').split(',').map(Number);
const only = flag('--only', '');
const over = Number(flag('--over', '15'));
const film = args.includes('--film');
const sharp = args.includes('--sharp');
const pictures = !args.includes('--no-pictures');
const seconds = Number(flag('--seconds', '24'));
const places = ['home', 'forest'].filter((p) => !only || only === p);
mkdirSync(out, { recursive: true });

const island = (name, inland = false) => `
RaisedIsland Island() {
  var want = ${name === 'home' ? 'IslandPlan.Home(Islands.Instance.seed)' : 'IslandPlan.Forest(Islands.Instance.seed)'};
  foreach (var b in Islands.Instance.Raised) if (b.root != null && (b.plan.centre - want.centre).sqrMagnitude < 1f) return b;
  return null;
}
var island = Island();
var plan = ${name === 'home' ? 'IslandPlan.Home(Islands.Instance.seed)' : 'IslandPlan.Forest(Islands.Instance.seed)'};
var centre = new UnityEngine.Vector3(plan.centre.x, 0f, plan.centre.y);
UnityEngine.Vector3 Target() {
  if (island == null) return centre;
  var best = centre; float bd = float.MaxValue;
  ${name === 'home'
    ? `var dock = Village.Instance != null ? Village.Instance.DockHead : centre;${inland ? ' dock = centre + (dock - centre) * 0.4f; dock.y = 0f;' : ''}
  foreach (var p in island.Of<PalmsStep.Made>().palms) { var at = island.root.transform.TransformPoint(p.at); float d = (at - dock).magnitude; if (d > 30f && d < bd) { bd = d; best = at; } }`
    : `var home = IslandPlan.Home(Islands.Instance.seed).centre; var toward = new UnityEngine.Vector3(home.x, 0f, home.y);
  foreach (var t in island.Of<ForestStep.Made>().trees) { if (!ForestTrees.Standing(t.kind)) continue; ForestShapes.Stand(t, plan.centre, out var at, out _, out _); float d = (at - toward).magnitude; if (d < bd) { bd = d; best = at; } }`}
  return best;
}
`;

const goTo = (name, metres) => `${island(name)}
if (island == null) {
  var home = IslandPlan.Home(Islands.Instance.seed).centre;
  var off = new UnityEngine.Vector3(home.x, 0f, home.y) - centre; off.y = 0f; off.Normalize();
  var near = centre + off * (plan.radius + 300f) + UnityEngine.Vector3.up * 40f;
  UnityEngine.Camera.main.transform.SetPositionAndRotation(near, UnityEngine.Quaternion.LookRotation(centre - near));
  return 0;
}
var target = Target() + UnityEngine.Vector3.up * 6f;
var way = target - centre; way.y = 0f; way.Normalize();
var eye = target + way * ${metres}f + UnityEngine.Vector3.up * ${over}f;
var cam = UnityEngine.Camera.main;
cam.fieldOfView = 60f;
cam.transform.SetPositionAndRotation(eye, UnityEngine.Quaternion.LookRotation(target - eye));
if (SkyInScene.Handed.InScene != null) SkyInScene.Handed.InScene.SetHour(15.5f);
return island != null ? 1 : 0;`;

const ready = `
var helm = UnityEngine.Object.FindFirstObjectByType<Helm>(); if (helm != null) { helm.Aboard(false); if (helm.overview != null) helm.overview.enabled = false; }
var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false;
var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.show = false;
if (SkyInScene.Handed.InScene != null) {
  SkyInScene.Handed.InScene.SetHour(15.5f);
  double held = GameClock.Now;
  GameClock.AskSource("tree-standins", GameClock.Rank.Measurer, () => held);
  var sky = SkyInScene.Handed.InScene; int seed = sky.seed;
  sky.force = new WeatherCells.Local();
  sky.held = (at, into) => WeatherCells.Hold(seed, at, new WeatherCells.Local(), into);
}
return 1;`;

const sharpRuns = { forest: { from: 300, to: 180, line: 240, over, box: 0.15 }, home: { from: 330, to: 170, line: 280, over: 150, box: 0.3, inland: true } };

const raiseAgain = (off) => `TreeLevels.Off = ${off}; typeof(Islands).GetField("rebuild", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(Islands.Instance, true); return 1;`;

const hidePalms = (hide) => `
foreach (var b in Islands.Instance.Raised) {
  if (b.root == null) continue;
  var g = b.Of<PalmsStep.Made>();
  if (g.stand != null) g.stand.Hidden = ${hide};
  foreach (var t in b.root.GetComponentsInChildren<UnityEngine.Transform>(true)) if (t.name == "Palm") foreach (var r in t.GetComponentsInChildren<UnityEngine.Renderer>(true)) r.forceRenderingOff = ${hide} || !b.shown;
}
return 1;`;

const stats = 'return UnityEditor.UnityStats.drawCalls + "," + UnityEditor.UnityStats.batches + "," + UnityEditor.UnityStats.triangles;';

const weigh = `
var sb = new System.Text.StringBuilder();
ForestStand.Prepare();
foreach (ForestTrees.Kind k in System.Enum.GetValues(typeof(ForestTrees.Kind))) sb.Append("forest " + k + ": whole " + ForestShapes.Of(k, true).tris.Count / 3 + ", plain " + ForestShapes.Of(k, false).tris.Count / 3 + " triangles|");
foreach (var s in PalmStand.Live) { sb.Append("palms: " + s.Count + " on an island, whole " + s.Triangles(0) + " triangles a palm (mean of its shapes), plain " + s.Triangles(1) + "|"); break; }
return sb.ToString();`;

async function counts(label) {
  const rows = [];
  for (let i = 0; i < 5; i++) { await editor.frames(2); rows.push(String(await editor.evaluate(stats)).split(',').map(Number)); }
  const mean = (k) => Math.round(rows.reduce((s, r) => s + r[k], 0) / rows.length);
  return { label, draws: mean(0), batches: mean(1), triangles: mean(2) };
}

async function look(name, metres) {
  for (let tries = 0; Number(await editor.evaluate(goTo(name, metres))) !== 1; tries++) {
    if (tries > 60) throw new Error(`the ${name} island is not raised`);
    await editor.seconds(2);
  }
  await editor.until('return Islands.Instance == null || Islands.Instance.Ready;', { seconds: 120, what: 'the islands ready' });
  await editor.seconds(1.5);
  await editor.evaluate(goTo(name, metres));
  await editor.seconds(1);
}

async function raise(off) {
  await editor.evaluate(raiseAgain(off));
  await editor.frames(3);
  await editor.until('return Islands.Instance == null || Islands.Instance.Ready;', { seconds: 300, what: 'the islands raised again' });
  await editor.seconds(3);
}

try {
  await take('tree-standins.mjs');
  await editor.ready();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && SeaInScene.Handed.InScene != null && Islands.Instance != null && UnityEngine.Time.time > 4f' });
  await editor.evaluate(ready);
  const lines = [];
  for (const [mode, off] of [['before', 'true'], ['after', 'false']]) {
    await raise(off);
    for (const name of places) {
      for (const metres of pictures ? distances : []) {
        await look(name, metres);
        const file = path.join(out, `${name}-${metres}m-${mode}.png`);
        await editor.capture(file);
        console.log(file);
      }
      if (name === 'home') {
        await look(name, 150);
        const drawn = await counts(`home 150 m ${mode}, palms drawn`);
        await editor.evaluate(hidePalms('true'));
        const hidden = await counts(`home 150 m ${mode}, palms hidden`);
        await editor.evaluate(hidePalms('false'));
        const line = `${drawn.label}: ${drawn.draws} draws, ${drawn.batches} batches, ${drawn.triangles} triangles; hidden ${hidden.draws} draws, ${hidden.triangles} triangles; the palms' own ${drawn.draws - hidden.draws} draws, ${drawn.triangles - hidden.triangles} triangles`;
        console.log(line);
        lines.push(line);
      }
      if (film) {
        const films = path.join(out, 'films');
        const frames = path.join(films, `${name}-${mode}-film`);
        rmSync(frames, { recursive: true, force: true });
        mkdirSync(frames, { recursive: true });
        await look(name, 320);
        await editor.evaluate(`UnityEngine.Time.captureFramerate = 30; ${island(name)} var target = Target() + UnityEngine.Vector3.up * 6f; var way = target - centre; EyeDrift.Send(target, way, 320f, 60f, ${seconds}f, ${over}f); return 1;`);
        await editor.seconds(2.5);
        await editor.evaluate(`UnityEngine.Object.FindFirstObjectByType<FrameMeter>().Record(@"${frames}", ${seconds * 6}f, 30f); return 1;`);
        await editor.until('var d = UnityEngine.Object.FindFirstObjectByType<EyeDrift>(); return d == null || d.Done;', { seconds: seconds * 40 + 120, what: 'the drift finished' });
        await editor.until('return !UnityEngine.Object.FindFirstObjectByType<FrameMeter>().IsRecording;', { seconds: seconds * 40 + 120, what: 'the film finished' });
        writeFileSync(path.join(films, `${name}-${mode}-drift.csv`), String(await editor.evaluate('var d = UnityEngine.Object.FindFirstObjectByType<EyeDrift>(); var r = d.Rows; UnityEngine.Object.Destroy(d.gameObject); UnityEngine.Time.captureFramerate = 0; return r;')));
        execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '30', '-i', path.join(frames, 'f%04d.jpg'), '-pix_fmt', 'yuv420p', path.join(films, `${name}-${mode}.mp4`)]);
      }
    }
    for (const name of sharp ? places : []) {
      const r = sharpRuns[name];
      const frames = path.join(out, 'sharp', `${name}-${mode}`);
      rmSync(frames, { recursive: true, force: true });
      mkdirSync(frames, { recursive: true });
      await look(name, r.from);
      await editor.evaluate(`UnityEngine.Time.captureFramerate = 30; ${island(name, r.inland)} var target = Target() + UnityEngine.Vector3.up * 6f; var way = target - centre; EyeDrift.Send(target, way, ${r.from}f, ${r.to}f, 6f, ${r.over}f, 20f, @"${frames}"); return 1;`);
      await editor.until('var d = UnityEngine.Object.FindFirstObjectByType<EyeDrift>(); return d == null || d.Done;', { seconds: 900, what: 'the sharp drift finished' });
      await editor.frames(5);
      writeFileSync(path.join(out, 'sharp', `${name}-${mode}-drift.csv`), String(await editor.evaluate('var d = UnityEngine.Object.FindFirstObjectByType<EyeDrift>(); var r = d.Rows; UnityEngine.Object.Destroy(d.gameObject); UnityEngine.Time.captureFramerate = 0; UnityEngine.Camera.main.fieldOfView = 60f; return r;')));
    }
  }
  if (sharp) console.log(execFileSync('python3', [path.resolve('tools/measure/land/tree-standins-jumps.py'), path.join(out, 'sharp'), ...places.map((n) => `${n}:${sharpRuns[n].line}:${sharpRuns[n].over}:${sharpRuns[n].box}`)], { encoding: 'utf8' }).trim());
  const weighed = String(await editor.evaluate(weigh)).split('|').filter(Boolean);
  console.log(weighed.join('\n'));
  writeFileSync(path.join(out, 'weighed.txt'), [...weighed, ...lines].join('\n') + '\n');
  if (film) console.log(execFileSync('python3', [path.resolve('tools/measure/land/survey.py'), path.join(out, 'films')], { encoding: 'utf8' }).trim());
  if (pictures) console.log(execFileSync('python3', [path.resolve('tools/measure/land/tree-standins-sheet.py'), out, distances.join(',')], { encoding: 'utf8' }).trim());
} catch (e) { editor.fail(e); }
