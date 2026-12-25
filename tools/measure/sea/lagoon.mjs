#!/usr/bin/env node
// The lagoon's calm (B53), in Play mode in the open Editor, by the home island. With no mode: tools/measure/sea/lagoon.cs (the significant height at a 1 m and a 3 m sea outside at five points across the lagoon, the dock's head, the gap and 200 m outside, and the drawn surface against the floated-on one there). "raft": the raft tied at the dock in a 3 m sea outside for some minutes of game time, its greatest tilt and heave. "shots <folder>": the lagoon from the dock and from the reef at a 3 m sea. "kinds": tools/measure/sea/lagoon-kinds.cs.
import { mkdirSync, readFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/sea/lagoon.mjs [--stop]                      the lagoon's waves against outside at a 1 m and a 3 m sea, and the drawn against the floated-on there (1 cm)
node tools/measure/sea/lagoon.mjs raft [minutes, default 10] [--times 4]   the raft tied at the dock in a 3 m sea outside: its greatest tilt and heave
node tools/measure/sea/lagoon.mjs shots <folder> [seconds, default 12]     the lagoon from the dock and from the reef at a 3 m sea
node tools/measure/sea/lagoon.mjs kinds                         the share of the open sea's waves inside and outside the reef of an atoll, a cay, a high island and an islet (tools/measure/sea/lagoon-kinds.cs)`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const here = path.dirname(fileURLToPath(import.meta.url));
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? Number(args[i + 1]) : d; };
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const holdSea = `var sea = SeaInScene.Handed.InScene; var sky = SkyInScene.Handed.InScene; var plan = IslandPlan.Home(1);
if (sky != null) sky.driveSea = false; sea.past = null;
var w = sea.weather; w.swellHeight = 0f; w.windToward = -plan.villageWay;
float lo = 0.5f, hi = 6f; double fake = GameClock.Now + 1e5;
GameClock.AskSource("lagoon.mjs", GameClock.Rank.Measurer, () => fake);
for (int k = 0; k < 30; k++) { fake += 1.0; w.windStrength = 0.5f * (lo + hi); sea.weather = w; if (sea.Waves.SignificantHeight < 3f) lo = w.windStrength; else hi = w.windStrength; }
GameClock.GiveUpSource("lagoon.mjs");`;

async function toHome() {
  await editor.evaluate('Castaway.Instance.SkipToVillage(); return 1;');
  await editor.until('var h = IslandPlan.Home(Islands.Instance.seed); var b = Islands.Instance.BedAt(h.centre); return b.present && UnityEngine.Mathf.Abs(UnityEngine.Shader.GetGlobalVector("_SeaBedRect").x - b.corner.x) < 0.01f;', { seconds: 120, what: 'the home island built and drawn' });
  await editor.seconds(1);
}

async function check() {
  await toHome();
  console.log(editor.text(await editor.evaluate(readFileSync(path.join(here, 'lagoon.cs'), 'utf8'), { timeoutSeconds: 300 })).trim());
}

async function raft() {
  const minutes = Number(args[1] && !args[1].startsWith('--') ? args[1] : 10), times = flag('--times', 4);
  await toHome();
  await wait(3000);
  const tied = editor.text(await editor.evaluate(`Boat raft = null; foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft) raft = b;
var inv = System.Globalization.CultureInfo.InvariantCulture;
Bollard best = null; float d = float.MaxValue; var bow = raft.transform.TransformPoint(raft.Gear.PainterCleat);
foreach (var post in Bollard.All) { float e = (post.Top - bow).magnitude; if (e < d) { d = e; best = post; } }
var flat = new UnityEngine.Vector3(bow.x - best.Top.x, 0f, bow.z - best.Top.z);
var shift = new UnityEngine.Vector3(best.Top.x, bow.y, best.Top.z) + flat.normalized * 3f - bow;
var p = raft.Body.position + shift; raft.Body.position = p; raft.transform.position = p; raft.Body.linearVelocity = UnityEngine.Vector3.zero; raft.Body.angularVelocity = UnityEngine.Vector3.zero;
raft.Afloat.MakeFast(best, 3f);
${holdSea}
return best.Index + " " + w.windStrength.ToString("0.00", inv);`)).split(' ');
  await wait(4000);
  tied.push(editor.text(await editor.evaluate('var inv = System.Globalization.CultureInfo.InvariantCulture; return SeaInScene.Handed.InScene.Waves.SignificantHeight.ToString("0.00", inv);')));
  console.log(`the raft made fast to post ${tied[0]} on 3 m of line, the sail down; the wind held at ${tied[1]} for a ${tied[2]} m sea outside, onshore; the whole game ${times} times as fast`);
  await editor.evaluate(`GameClock.SetMultiplier(${times}f);
Boat raft = null; foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft) raft = b;
var rows = new System.Collections.Generic.List<UnityEngine.Vector4>();
System.AppDomain.CurrentDomain.SetData("lagoon.rows", rows);
UnityEditor.EditorApplication.CallbackFunction f = null;
double last = -1.0;
f = () => { if (!UnityEngine.Application.isPlaying || raft == null) { UnityEditor.EditorApplication.update -= f; return; } if (GameClock.Now == last) return; last = GameClock.Now; rows.Add(new UnityEngine.Vector4((float)GameClock.Now, UnityEngine.Vector3.Angle(raft.transform.up, UnityEngine.Vector3.up), raft.Body.position.y, raft.Afloat.TiedTo != null ? 1f : 0f)); };
System.AppDomain.CurrentDomain.SetData("lagoon.hook", f);
UnityEditor.EditorApplication.update += f; return 1;`);
  const from = Number(await editor.evaluate('return (float)GameClock.Now;'));
  await editor.until(`return GameClock.Now >= ${from + minutes * 60};`, { seconds: minutes * 60 / times * 3 + 120, every: 2000 });
  const out = editor.text(await editor.evaluate(`var rows = (System.Collections.Generic.List<UnityEngine.Vector4>)System.AppDomain.CurrentDomain.GetData("lagoon.rows");
var f = (UnityEditor.EditorApplication.CallbackFunction)System.AppDomain.CurrentDomain.GetData("lagoon.hook"); UnityEditor.EditorApplication.update -= f; GameClock.SetMultiplier(1f);
var inv = System.Globalization.CultureInfo.InvariantCulture;
float tilt = 0f, lo = 1e9f, hi = -1e9f; double s = 0, ss = 0; int n = 0; bool loose = false;
foreach (var r in rows) { tilt = UnityEngine.Mathf.Max(tilt, r.y); lo = UnityEngine.Mathf.Min(lo, r.z); hi = UnityEngine.Mathf.Max(hi, r.z); s += r.z; ss += (double)r.z * r.z; n++; if (r.w < 0.5f) loose = true; }
double mean = s / n; float sig = 4f * (float)System.Math.Sqrt(System.Math.Max(0.0, ss / n - mean * mean));
return n + " " + tilt.ToString("0.0", inv) + " " + (hi - lo).ToString("0.00", inv) + " " + sig.ToString("0.00", inv) + " " + (loose ? "1" : "0") + " " + (rows[rows.Count - 1].x - rows[0].x).ToString("0", inv);`)).split(' ');
  console.log(`over ${out[5]} s of game time (${out[0]} frames): tipped to ${out[1]} deg at most; heaved ${out[2]} m from lowest to highest, ${out[3]} m as a significant height${out[4] === '1' ? '; the line let go' : ''}`);
}

async function shots(folder, run) {
  const out = path.resolve(folder);
  mkdirSync(out, { recursive: true });
  await toHome();
  await editor.evaluate(`var m = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (m != null) m.show = false;
var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false; return 1;`);
  const views = [
    ['from-the-dock', 'var at = home.DockHead + home.villageWay * 1f; var look = home.villageWay; float up = 2.5f, pitch = 4f;'],
    ['from-the-dock-along', 'var at = home.DockHead; var look = new UnityEngine.Vector2(home.villageWay.y, -home.villageWay.x); float up = 2.5f, pitch = 4f;'],
    ['from-the-reef', `float b = (home.gapBearing + 45f) * UnityEngine.Mathf.Deg2Rad; var dir = new UnityEngine.Vector2(UnityEngine.Mathf.Sin(b), -UnityEngine.Mathf.Cos(b));
var at = home.centre + dir * 150f; float top = -1e9f; for (float r = 150f; r < 320f; r += 1f) { float h = home.Height(home.centre + dir * r); if (h > top) { top = h; at = home.centre + dir * r; } }
var look = (home.DockHead - at).normalized; float up = 3f, pitch = 5f;`],
  ];
  for (const [name, place] of views) {
    await editor.evaluate(`var home = IslandPlan.Home(1); ${place}
float yaw = UnityEngine.Mathf.Atan2(look.x, look.y) * UnityEngine.Mathf.Rad2Deg;
FrameMeter.Set(new BenchView { name = "${name}", clock = 2400, hour = 10.5f, at = new UnityEngine.Vector3(at.x, up, at.y), yaw = yaw, pitch = pitch, weather = ViewWeather.Fair(3f, 0.4f) });
${holdSea} return 1;`);
    await editor.seconds(run);
    const shot = path.join(out, `${name}.png`);
    if (!(await editor.capture(shot))) console.log(`capture failed: ${name}`);
    await editor.frames(5);
    console.log(shot);
  }
}

if (args[0] === 'kinds') {
  try {
    await editor.ready();
    console.log(editor.text(await editor.evaluate(readFileSync(path.join(here, 'lagoon-kinds.cs'), 'utf8'), { timeoutSeconds: 600 })).trim());
  } catch (e) { editor.fail(e); }
  process.exit(0);
}

try {
  if (args[0] === 'shots' || args[0] === 'raft') await take(`lagoon.mjs ${args[0]}`);
  await editor.ready();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null' });
  if (args[0] === 'shots') await shots(args[1] ?? 'lagoon-shots', Number(args[2] && !args[2].startsWith('--') ? args[2] : 12));
  else if (args[0] === 'raft') await raft();
  else await check();
  if (args.includes('--stop') || args[0] === 'raft') await editor.stopPlay();
} catch (e) {
  editor.fail(e);
}
