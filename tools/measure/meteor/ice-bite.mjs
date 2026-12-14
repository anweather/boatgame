#!/usr/bin/env node
// A meteor on the ice (W07), in Play mode in the open Editor: the village canoe laid before the ice wall's face, a meteor cast from her at the face: the bite (IceStrikes, IceBreaks), the face's solid moved back by it (a ray from the canoe along her bow), the bite's chunks among the drifting ice; the game saved, the bite cleared and the game loaded, the bite back; then the world's clock run on fast (the hour held) until the bite has filled back and the face's solid stands where it stood. Then the canoe laid before the nearest berg and a meteor cast at it: the berg gone from the drifting ice and its fragments drifting on. With --film <folder>: a film of each (from the canoe and from aside) and stills for a sheet.
import { mkdirSync, rmSync, readdirSync, copyFileSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';
import { clearEditorSaves } from '../../lib/machine.mjs';

const usage = `node tools/measure/meteor/ice-bite.mjs [--film <folder>] [--x -105952] [--off 100] [--hour 15.5] [--hurry 4] [--size 1280x720] [--only wall|berg]
    each check, then "ice bite: as meant" or "ice bite: NOT as meant"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const option = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const x0 = Number(option('--x', -105952)), off = Number(option('--off', 100)), hour = Number(option('--hour', 15.5)), hurry = Number(option('--hurry', 4));
const [filmWidth, filmHeight] = option('--size', '1280x720').split('x').map(Number);
const filmTo = option('--film', null) ? path.resolve(option('--film', null)) : null;
const only = option('--only', null);

const pre = `var inv = System.Globalization.CultureInfo.InvariantCulture; var canoe = Sailor.Mine.boat as Boat; var wall = UnityEngine.Object.FindFirstObjectByType<IceWallDrawn>(); var drift = UnityEngine.Object.FindFirstObjectByType<IceDriftDrawn>(); int seed = FarFaces.Islands.Seed;
UnityEngine.Vector3 Focus() => (UnityEngine.Vector3)System.AppDomain.CurrentDomain.GetData("w07.focus");
float Ray(UnityEngine.Vector3 from) { float best = -1f; foreach (var h in UnityEngine.Physics.RaycastAll(from, UnityEngine.Vector3.forward, 2000f, ~0, UnityEngine.QueryTriggerInteraction.Ignore)) if (IceWallDrawn.IsIce(h.collider) && (best < 0f || h.distance < best)) best = h.distance; return best; }
void Lay(UnityEngine.Vector3 at) { var pos = canoe.Afloat.Floating(SeaInScene.Handed, at); var rot = UnityEngine.Quaternion.LookRotation(UnityEngine.Vector3.forward); canoe.Body.position = pos; canoe.transform.position = pos; canoe.Body.rotation = rot; canoe.transform.rotation = rot; canoe.Body.linearVelocity = UnityEngine.Vector3.zero; canoe.Body.angularVelocity = UnityEngine.Vector3.zero; canoe.row = 0f; canoe.steer = 0f; Sailor.Mine.TestMove(UnityEngine.Vector2.zero); }`;
const r = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`, { timeoutSeconds: 120 }));
const gameSeconds = async (n) => { const t = Number(await r('return GameClock.Time.ToString(inv);')); await editor.until(`return GameClock.Time >= ${t + n}f;`, { seconds: n * 30 + 120, every: 300, what: `${n} s of play` }); };

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };

function startFilm(name, views) {
  if (!filmTo) return null;
  const dir = path.join(filmTo, `${name}-frames`);
  rmSync(dir, { recursive: true, force: true });
  for (const v of views) mkdirSync(path.join(dir, v.name), { recursive: true });
  const d = dir.replace(/\\/g, '/');
  const cams = views.map((v, i) => `var g${i} = new UnityEngine.GameObject("W07 ${v.name}"); var c${i} = g${i}.AddComponent<UnityEngine.Camera>(); c${i}.CopyFrom(UnityEngine.Camera.main); c${i}.fieldOfView = ${v.fov}f; c${i}.farClipPlane = 30000f; c${i}.targetTexture = new UnityEngine.RenderTexture(${filmWidth}, ${filmHeight}, 24); c${i}.enabled = false;`).join('\n');
  const place = views.map((v, i) => `{ ${v.place} g${i}.transform.SetPositionAndRotation(at, UnityEngine.Quaternion.LookRotation(focus - at)); c${i}.Render(); UnityEngine.RenderTexture.active = c${i}.targetTexture; tex.ReadPixels(new UnityEngine.Rect(0, 0, ${filmWidth}, ${filmHeight}), 0, 0); tex.Apply(); System.IO.File.WriteAllBytes("${d}/${v.name}/f" + n.ToString("00000") + ".jpg", tex.EncodeToJPG(85)); }`).join('\n');
  return r(`var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false; var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false;
${cams}
var tex = new UnityEngine.Texture2D(${filmWidth}, ${filmHeight}, UnityEngine.TextureFormat.RGB24, false);
System.AppDomain.CurrentDomain.SetData("w07.film", true); System.AppDomain.CurrentDomain.SetData("w07.hurry", 0.0); var marks = new System.Collections.Generic.List<string>(); System.AppDomain.CurrentDomain.SetData("w07.frames", marks);
System.Collections.IEnumerator Run() { UnityEngine.Time.captureFramerate = 30; int n = 0; for (int i = 0; i < 9000 && (bool)System.AppDomain.CurrentDomain.GetData("w07.film"); i++) { yield return new UnityEngine.WaitForEndOfFrame();
  double fast = (double)System.AppDomain.CurrentDomain.GetData("w07.hurry"); if (fast > 0.0) { GameClock.MoveWorldTo(GameClock.World + fast); SkyInScene.Handed.InScene.SetHour(${hour}f); }
  var focus = Focus(); UnityEngine.Vector3 at;
${place}
  marks.Add(string.Format(inv, "{0} {1:0.0} {2}", IceStrikes.Bitten + IceStrikes.Shattered, GameClock.World, fast > 0.0 ? 1 : 0)); n++; }
  UnityEngine.RenderTexture.active = null; UnityEngine.Time.captureFramerate = 0; }
fm.StartCoroutine(Run()); return 1;`);
}

async function stopFilm(name, views) {
  if (!filmTo) return null;
  await r('System.AppDomain.CurrentDomain.SetData("w07.film", false); return 1;');
  await editor.seconds(1);
  await r('UnityEngine.Time.captureFramerate = 0; foreach (var c in UnityEngine.Object.FindObjectsByType<UnityEngine.Camera>(UnityEngine.FindObjectsSortMode.None)) if (c.name.StartsWith("W07 ")) UnityEngine.Object.Destroy(c.gameObject); return 1;');
  const marks = (await r('return string.Join("|", (System.Collections.Generic.List<string>)System.AppDomain.CurrentDomain.GetData("w07.frames"));')).split('|').map((m) => m.split(' ').map(Number));
  const made = { marks, frames: {} };
  for (const v of views) {
    const frames = path.join(filmTo, `${name}-frames`, v.name);
    const file = path.join(filmTo, `${name}-${v.name}.mp4`);
    const run = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '30', '-i', `${frames}/f%05d.jpg`, '-vf', 'scale=1280:-2', '-c:v', 'libx264', '-preset', 'slow', '-crf', '26', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', file], { stdio: 'inherit' });
    console.log(`     film ${file}: ${run.status === 0 ? `${readdirSync(frames).length} frames` : 'ffmpeg failed'}`);
    made.frames[v.name] = frames;
  }
  return made;
}

function still(made, view, frame, name) {
  if (!made) return;
  const all = readdirSync(made.frames[view]).sort();
  const f = all[Math.min(Math.max(0, frame), all.length - 1)];
  mkdirSync(path.join(filmTo, 'stills'), { recursive: true });
  copyFileSync(path.join(made.frames[view], f), path.join(filmTo, 'stills', `${name}.jpg`));
}

const struckAt = (made) => made ? made.marks.findIndex((m) => m[0] > made.marks[0][0]) : -1;

async function wallPart() {
  const laid = await r(`float face = IceWall.FaceZ(seed, ${x0}f); var at = new UnityEngine.Vector3(${x0}f, 0f, face - ${off}f); Lay(at);
System.AppDomain.CurrentDomain.SetData("w07.focus", new UnityEngine.Vector3(${x0}f, 30f, face)); return string.Format(inv, "{0:0.0} {1:0.0}", face, at.z);`);
  const [face, z] = laid.split(' ').map(Number);
  console.log(`the canoe laid ${off} m before the ice wall's face at x ${x0} (the face at z ${face})`);
  await editor.until(`${pre} return wall != null && wall.Shown && wall.Solidified;`, { seconds: 120, every: 500, what: 'the wall solid near the canoe' });
  await gameSeconds(3);
  const eye = `new UnityEngine.Vector3(${x0}f, 6f, ${z}f)`;
  const before = Number(await r(`return Ray(${eye}).ToString(inv);`));
  check(before > 0, `a ray from the canoe along her bow meets the face's solid ${before.toFixed(1)} m ahead`);
  const views = [
    { name: 'canoe', fov: 55, place: `at = canoe.transform.position + UnityEngine.Vector3.up * 3f - canoe.transform.forward * 6f;` },
    { name: 'aside', fov: 45, place: `at = focus + new UnityEngine.Vector3(-260f, 30f, -230f);` },
  ];
  const film = startFilm('wall', views);
  if (film) await film;
  await gameSeconds(2);
  await r(`var aim = Focus() + UnityEngine.Vector3.back * 1f; Meteors.Here.Cast(canoe.transform.position + UnityEngine.Vector3.up * 2f, aim); return 1;`);
  await editor.until('return IceStrikes.Bitten > 0;', { seconds: 60, every: 200, what: 'the meteor landing on the wall' }).catch(() => { });
  const bite = await r(`var b = IceStrikes.LastBite; if (b == null) return "none"; var v = b.Value; return string.Format(inv, "{0:0.0} {1:0.0} {2:0.0} {3}", v.width, v.depth, IceBreaks.FillsIn(v.depth), IceBreaks.ChunkCount(v));`);
  check(bite !== 'none', `the meteor bit the face: ${bite === 'none' ? 'no bite' : `${bite.split(' ')[0]} m wide, ${bite.split(' ')[1]} m deep, to fill in ${(Number(bite.split(' ')[2]) / 60).toFixed(1)} min, ${bite.split(' ')[3]} chunks`}`);
  if (bite === 'none') return;
  const depth = Number(bite.split(' ')[1]);
  await gameSeconds(12);
  const after = Number(await r(`return Ray(${eye}).ToString(inv);`));
  const dented = Number(await r('return wall.Dented.ToString(inv);'));
  check(after - before > 0.6 * depth, `the face's solid moved back ${(after - before).toFixed(1)} m (the bite ${depth.toFixed(1)} m deep), ${dented} of its columns dented`);
  const broken = Number(await r('return drift.Broken.ToString(inv);'));
  check(broken >= Number(bite.split(' ')[3]), `the drifting ice drawn holds ${broken} pieces of broken ice (the bite's chunks among them)`);
  const text = await r('return IceBreaks.Text();');
  await r('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().SaveNow(); return 1;');
  await gameSeconds(1);
  await r('IceBreaks.Clear(); return 1;');
  await gameSeconds(3);
  const cleared = Number(await r(`return Ray(${eye}).ToString(inv);`));
  await r('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().LoadNow(); return 1;');
  await gameSeconds(4);
  const loaded = await r('return IceBreaks.Text();');
  await r(`float face2 = IceWall.FaceZ(seed, ${x0}f); Lay(new UnityEngine.Vector3(${x0}f, 0f, face2 - ${off}f)); return 1;`);
  await gameSeconds(4);
  const reloaded = Number(await r(`return Ray(${eye}).ToString(inv);`));
  check(loaded === text && text.length > 0, `saved and loaded, the bite is back (${loaded === text ? 'the same text' : `"${loaded}" against "${text}"`}); cleared, the face stood ${cleared.toFixed(1)} m ahead, loaded ${reloaded.toFixed(1)} m`);
  await r(`System.AppDomain.CurrentDomain.SetData("w07.hurry", ${hurry}.0); return 1;`);
  const fill = Number(bite.split(' ')[2]);
  const t0 = Number(await r('return GameClock.World.ToString(inv);'));
  if (!filmTo) await r(`GameClock.MoveWorldTo(GameClock.World + ${fill + 30}); SkyInScene.Handed.InScene.SetHour(${hour}f); return 1;`);
  await editor.until(`return GameClock.World > ${t0 + fill + 30};`, { seconds: 900, every: 1000, what: 'the bite filling back' });
  await r('System.AppDomain.CurrentDomain.SetData("w07.hurry", 0.0); return 1;');
  await gameSeconds(4);
  const filled = Number(await r(`return Ray(${eye}).ToString(inv);`));
  const dentedAfter = Number(await r(`var seen = IceBreaks.SeenNow(seed, ${x0}f, 200f, GameClock.World); float most = 0f; for (float dx = -40f; dx <= 40f; dx += 2.5f) most = UnityEngine.Mathf.Max(most, seen.Dent(${x0}f + dx)); return most.ToString(inv);`));
  check(Math.abs(filled - before) < 1.5 && dentedAfter < 0.5, `${((fill + 30) / 60).toFixed(1)} min of play later the bite has filled back: the face's solid ${filled.toFixed(1)} m ahead (${before.toFixed(1)} before the bite), the face dented at most ${dentedAfter.toFixed(2)} m within 40 m of the bite`);
  const made = await stopFilm('wall', views);
  if (made) {
    const s = struckAt(made);
    still(made, 'canoe', s - 75, 'wall-1-before');
    still(made, 'aside', s + 20, 'wall-2-strike');
    still(made, 'aside', s + 150, 'wall-3-bite');
    still(made, 'canoe', s + 300, 'wall-4-chunks');
    const fast = made.marks.findIndex((m) => m[2] === 1);
    const span = made.marks.filter((m) => m[2] === 1).length;
    if (fast > 0) {
      still(made, 'aside', fast + Math.round(span / 2), 'wall-5-filling');
      still(made, 'aside', fast + span + 30, 'wall-6-filled');
    }
  }
}

async function bergPart() {
  await r('if (!(Sailor.Mine.boat is Boat)) { var c = (Boat)CanoeYard.Instance.LaunchNow(); Sailor.Mine.Board(c); } return 1;');
  await gameSeconds(1);
  const found = await r(`var list = new System.Collections.Generic.List<IceDrift.Piece>(); double now = GameClock.World; var here = new UnityEngine.Vector2(${x0 + 2000}f, IceWall.Line - 1500f);
IceDrift.Near(seed, here, now, 1500f, null, list, IceBreaks.SeenNow(seed, here.x, 2000f, now));
IceDrift.Piece best = default; bool any = false; float bestAway = 1e9f;
foreach (var p in list) { if (p.kind != IceDrift.Kind.Berg || p.clear < 120f) continue; float away = UnityEngine.Vector2.Distance(here, new UnityEngine.Vector2(p.x, p.z)); if (away < bestAway) { best = p; bestAway = away; any = true; } }
if (!any) return "none";
float x = IceDrift.XAt(best.u, now); Lay(new UnityEngine.Vector3(x, 0f, best.z - 0.5f * best.size - 110f));
System.AppDomain.CurrentDomain.SetData("w07.focus", new UnityEngine.Vector3(x, 0.5f * best.top, best.z));
return string.Format(inv, "{0:0.0} {1:0.0} {2:0.0} {3}", x, best.z, best.size, IceBreaks.KeyOf(best));`);
  if (found === 'none') { check(false, 'no berg near'); return; }
  const [bx, bz, size, key] = found.split(' ');
  console.log(`the canoe laid 110 m before a berg ${size} m across at (${bx}, ${bz})`);
  await editor.until(`${pre} return drift != null && drift.Has(${key});`, { seconds: 200, every: 500, what: 'the berg drawn' }).catch(() => { });
  await gameSeconds(3);
  const views = [
    { name: 'canoe', fov: 50, place: `at = canoe.transform.position + UnityEngine.Vector3.up * 3f - canoe.transform.forward * 6f;` },
    { name: 'aside', fov: 45, place: `at = Focus() + new UnityEngine.Vector3(-150f, 35f, -120f); focus = Focus() + new UnityEngine.Vector3(-0.15f * (float)(GameClock.World - (double)System.AppDomain.CurrentDomain.GetData("w07.since")), 0f, 0f);` },
  ];
  await r('System.AppDomain.CurrentDomain.SetData("w07.since", GameClock.World); return 1;');
  const film = startFilm('berg', views);
  if (film) await film;
  await gameSeconds(2);
  await r(`var f = Focus(); var aim = new UnityEngine.Vector3(f.x - 0.15f * (float)(GameClock.World + 2.0 - (double)System.AppDomain.CurrentDomain.GetData("w07.since")), f.y, f.z); Meteors.Here.Cast(canoe.transform.position + UnityEngine.Vector3.up * 2f, aim); return 1;`);
  await editor.until('return IceStrikes.Shattered > 0;', { seconds: 60, every: 200, what: 'the meteor landing on the berg' }).catch(() => { });
  const shattered = await r('var s = IceStrikes.LastShatter; return s == null ? "none" : string.Format(inv, "{0} {1:0.0} {2}", s.Value.piece.kind, s.Value.piece.size, IceBreaks.KeyOf(s.Value.piece));');
  check(shattered !== 'none' && shattered.split(' ')[2] === key, `the meteor shattered ${shattered === 'none' ? 'nothing' : `the ${shattered.split(' ')[0]} ${shattered.split(' ')[1]} m across`}`);
  await gameSeconds(10);
  const gone = await r(`return drift.Has(${key}) ? "there" : "gone";`);
  const broken = Number(await r('return drift.Broken.ToString(inv);'));
  check(gone === 'gone' && broken > 0, `the berg is ${gone} from the drifting ice drawn, ${broken} broken pieces drawn (its fragments among them)`);
  await gameSeconds(12);
  const made = await stopFilm('berg', views);
  if (made) {
    const s = struckAt(made);
    still(made, 'aside', s - 50, 'berg-1-before');
    still(made, 'aside', s + 15, 'berg-2-strike');
    still(made, 'aside', s + 400, 'berg-3-fragments');
  }
}

try {
  if (filmTo) mkdirSync(filmTo, { recursive: true });
  await take('ice-bite.mjs');
  clearEditorSaves();
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Islands.Instance != null && Islands.Instance.Ready' });
  await editor.evaluate(`SkyInScene.Handed.InScene.SetHour(${hour}f); var c = (Boat)CanoeYard.Instance.LaunchNow(); Sailor.Mine.Board(c); Meteors.Here.ToString(); return 1;`);
  await editor.seconds(1);
  if (!only || only === 'wall') await wallPart();
  if (!only || only === 'berg') await bergPart();
  const errs = (await editor.gameErrors()).ours;
  check(errs.length === 0, `errors of ours in play: ${errs.length}${errs.length ? ' ' + errs.join('; ') : ''}`);
  await editor.stopPlay();
  clearEditorSaves();
} catch (e) {
  editor.fail(e);
}
console.log(ok ? 'ice bite: as meant' : 'ice bite: NOT as meant');
process.exit(ok ? 0 : 1);
