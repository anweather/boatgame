#!/usr/bin/env node
// The hands on what they hold (B208): Play mode in the open Editor, aboard the raft off the village laid upright, then seated in the village canoe. For each hold in turn (the tiller, both oars, the sheet, the halyard, the anchor's line, the speaking horn; the canoe's two paddles; with --only ship, the ship's wheel, B262) it takes hold and works it, and over a few seconds measures how far each hand of one's own body (the robot figure, or the plain arms without it) is from its grip, and how far the hand moved with the thing in the boat's own frame. With --times <n> (B220): seated aboard (the raft too), the game run n times as fast (the hurry's own easing off), and each line says how fast each hand went in the boat in real time, which is the plain pace's when the bodies do not race; --as-before shows them racing as before B220 (each frame the boat's shown strokes and lines kept on the live ones and the body's motions at the game's pace), for a film to set beside. With --film <folder>: each hold filmed from one's own eyes, then from a camera standing beside, as mp4s (ffmpeg), taking the graphics lock.
import { spawnSync } from 'node:child_process';
import { mkdirSync, readdirSync, rmSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/play/hands.mjs [--film <folder>] [--seconds 4] [--only tiller,oar+oar,...,canoe,ship] [--hold] [--times 4 [--as-before]] [--fps 15] [--trace]
    a line for each hold, then "hands: as meant" (every hand, measured at the wrist, or in the palm of one of the people, within 0.08 m of its grip: a hand's length) or "hands: NOT as meant"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const film = flag('--film', null);
const seconds = Number(flag('--seconds', 4));
const sheetSeconds = Math.max(seconds, 6);
const only = flag('--only', null)?.split(',');
const times = Number(flag('--times', 1));
const fps = Number(flag('--fps', 0));
const trace = args.includes('--trace');
const wait = (ms) => new Promise((r) => setTimeout(r, ms));
const within = 0.08;

const raftHolds = [['Tiller'], ['Oar', 'Oar'], ['Sheet'], ['Halyard'], ['Anchor'], ['Horn']];
const canoeHolds = [['Oar', 'Oar']];
const work = { Sheet: -1, Halyard: 1, Anchor: 1, Horn: 0 };
const push = (h, sign) => h[0] === 'Tiller' ? `${sign}f, 0f` : `0f, ${sign * (work[h[0]] ?? 1)}f`;
const span = (xs) => xs.length ? Math.max(...xs) - Math.min(...xs) : NaN;

const pre = `var s = Sailor.Mine; var inv = System.Globalization.CultureInfo.InvariantCulture; var b = s.boat;
UnityEngine.Vector3 Wrist(int i) => s.Robot != null ? s.Robot.GripAt(i) : s.GetComponentInChildren<Arms>(true).Hand(i).position;
string Aim(int i) { if (s.Robot == null) return ""; var bf = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance; var t = typeof(RobotBody); var aims = (UnityEngine.Vector3?[])t.GetField("hands", bf).GetValue(s.Robot); var up = ((UnityEngine.Transform[])t.GetField("upperArm", bf).GetValue(s.Robot))[i]; var low = ((UnityEngine.Transform[])t.GetField("lowerArm", bf).GetValue(s.Robot))[i]; var hd = ((UnityEngine.Transform[])t.GetField("hand", bf).GetValue(s.Robot))[i]; if (!aims[i].HasValue) return ", no aim"; var aim = aims[i].Value; var h = s.Holding[i]; var (la, lb, _) = h.Boat.Gear.GripLine(h); return string.Format(inv, ", its aim {0:0.000} m off the line, {1:0.000} m from the shoulder, the arm {2:0.000} m long, the wrist {3:0.000} m from the aim, the line's nearest {4:0.000} m from the shoulder, the line {5:0.000} m long", (Grips.Nearest(la, lb, aim) - aim).magnitude, (aim - up.position).magnitude, (low.position - up.position).magnitude + (hd.position - low.position).magnitude, (hd.position - aim).magnitude, (Grips.Nearest(la, lb, up.position) - up.position).magnitude, (lb - la).magnitude) + string.Format(inv, ", lean {0:0.000}, lowered {1:0.000}", typeof(Sailor).GetField("lean", bf).GetValue(s), typeof(Sailor).GetField("lowered", bf).GetValue(s)); }
float GapOf(int i) { var h = s.Holding[i]; if (h == null || b == null) return -1f; var w = Wrist(i); var rope = h.grip == Grip.Sheet && h.side <= 0 && h.Boat != null ? h.Boat.Rig.GetType().GetMethod("SheetNearest") : null; if (rope != null) return (((UnityEngine.Vector3)rope.Invoke(h.Boat.Rig, new object[] { w })) - w).magnitude; var (la, lb, _) = h.Boat != null ? h.Boat.Gear.GripLine(h) : (h.transform.position, h.transform.position, 0f); return (Grips.Nearest(la, lb, w) - w).magnitude; }
string Gap(int i) { var h = s.Holding[i]; if (h == null || b == null) return "-"; var w = Wrist(i); var (la, lb, _) = h.Boat != null ? h.Boat.Gear.GripLine(h) : (h.transform.position, h.transform.position, 0f); var local = b.transform.InverseTransformPoint(w); return string.Format(inv, "{0:0.000},{1:0.000},{2:0.000},{3:0.000}", GapOf(i), local.x, local.y, local.z); }`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));
const name = (hold) => hold.map((g) => g.toLowerCase()).join('+');

async function encode(frames, mp4) {
  const shot = readdirSync(frames).filter((f) => /^f\d+\.jpg$/.test(f)).length;
  const r = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', String(Math.min(30, Math.max(1, shot / seconds)).toFixed(2)), '-i', path.join(frames, 'f%04d.jpg'), '-c:v', 'libx264', '-pix_fmt', 'yuv420p', '-crf', '28', mp4], { stdio: 'inherit' });
  if (r.status === 0) rmSync(frames, { recursive: true, force: true });
  return r.status === 0 ? mp4 : frames;
}

async function record(folder, side) {
  mkdirSync(folder, { recursive: true });
  if (side) await ev(`var cam = new UnityEngine.GameObject("B208 side camera").AddComponent<UnityEngine.Camera>(); cam.depth = 100f; cam.fieldOfView = 50f; cam.nearClipPlane = 0.05f;
var follow = s.transform; UnityEditor.EditorApplication.CallbackFunction f = null;
f = () => { if (cam == null || !UnityEngine.Application.isPlaying || s == null || s.boat == null) { UnityEditor.EditorApplication.update -= f; if (cam != null) UnityEngine.Object.Destroy(cam.gameObject); return; }
  var t = s.boat.transform; var at = s.view.transform.position; var from = at + t.right * 2.2f + t.forward * 0.6f + UnityEngine.Vector3.up * 0.4f; cam.transform.SetPositionAndRotation(from, UnityEngine.Quaternion.LookRotation(at - UnityEngine.Vector3.up * 0.6f - from, UnityEngine.Vector3.up)); };
System.AppDomain.CurrentDomain.SetData("hands.side", f); UnityEditor.EditorApplication.update += f; return 1;`);
  await ev(`var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); fm.show = false; var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.show = false; fm.Record(@"${folder}", ${seconds}f, 30f); return 1;`);
  await editor.until('return !UnityEngine.Object.FindFirstObjectByType<FrameMeter>().IsRecording;', { seconds: seconds * 30 + 120, what: 'the film finished' });
  if (side) await ev(`var f = (UnityEditor.EditorApplication.CallbackFunction)System.AppDomain.CurrentDomain.GetData("hands.side"); UnityEditor.EditorApplication.update -= f; var c = UnityEngine.GameObject.Find("B208 side camera"); if (c != null) UnityEngine.Object.Destroy(c); return 1;`);
}

async function hold(where, h) {
  await ev('s.TestLetGo(); s.TestMove(UnityEngine.Vector2.zero); return 1;');
  if (h[0] === 'Halyard') await ev('if (b.Sail != null) b.Sail.set = 0.2f; return 1;');
  if (h[0] === 'Anchor') await ev('if (b.Anchor != null) b.Anchor.Stow(); return 1;');
  await wait(500);
  const took = await ev(`bool ok = true; ${h.map((g, i) => `ok &= s.TestGrab(${i}, Grip.${g});`).join(' ')} s.TestMove(new UnityEngine.Vector2(${push(h, 1)})); return ok;`);
  if (!editor.yes(took)) return { line: `${where} ${name(h)}: not taken`, ok: false };
  await wait(1500);
  await ev(`var went = new double[6]; float every = ${h[0] === 'Sheet' ? 2.4 : 1.2}f; float flipAt = GameClock.Time + every; int sign = 1; bool flips = ${h[0] !== 'Halyard' && h[0] !== 'Anchor'}; var off = new System.Collections.Generic.List<string>(); float since = UnityEngine.Time.time; var last = new UnityEngine.Vector3?[2]; int frame = -1; UnityEditor.EditorApplication.CallbackFunction f = null;
f = () => { if (!UnityEngine.Application.isPlaying || s == null || s.boat == null) { UnityEditor.EditorApplication.update -= f; return; } if (UnityEngine.Time.frameCount == frame) return; frame = UnityEngine.Time.frameCount;
  for (int i = 0; i < 2; i++) { if (s.Holding[i] == null) { last[i] = null; continue; } var here = s.boat.transform.InverseTransformPoint(Wrist(i)); if (last[i].HasValue) went[i] += (here - last[i].Value).magnitude; last[i] = here; float g = GapOf(i); if (g > ${trace ? 0.05 : within}f && off.Count < 40) off.Add(string.Format(inv, "{0:0.00}s hand {1} {2:0.000} m, its hold {3}, the line {4}{5}", UnityEngine.Time.time - since, i, g, s.Holding[i] != null ? s.Holding[i].Label : "-", b.Sail != null ? b.Sail.set.ToString("0.00", inv) : "-", Aim(i))); went[3 + i] = System.Math.Max(went[3 + i], g); } went[2] += UnityEngine.Time.unscaledDeltaTime; went[5]++; if (flips && GameClock.Time >= flipAt) { sign = -sign; flipAt += every; s.TestMove(sign > 0 ? new UnityEngine.Vector2(${push(h, 1)}) : new UnityEngine.Vector2(${push(h, -1)})); } };
System.AppDomain.CurrentDomain.SetData("hands.went", went); System.AppDomain.CurrentDomain.SetData("hands.off", off); System.AppDomain.CurrentDomain.SetData("hands.wentf", f); UnityEditor.EditorApplication.update += f; return 1;`);
  const rows = [];
  const from = Number(await ev('return GameClock.Time.ToString(inv);'));
  for (;;) {
    const [g0, g1, now] = (await ev('return Gap(0) + " " + Gap(1) + " " + GameClock.Time.ToString(inv);')).split(' ');
    if (Number(now) - from >= (h[0] === 'Sheet' ? sheetSeconds : seconds)) break;
    rows.push([g0, g1]);
    await wait(150);
  }
  const pace = (await ev(`var w = (double[])System.AppDomain.CurrentDomain.GetData("hands.went"); return string.Format(inv, "{0:0.00} {1:0.00} {2:0.00} {3:0.0000} {4:0.0000} {5:0}", w[0] / w[2], w[1] / w[2], GameClock.Multiplier, w[3], w[4], w[5]);`)).split(' ').map(Number);
  if (trace) console.log(await ev('return string.Join("\\n", (System.Collections.Generic.List<string>)System.AppDomain.CurrentDomain.GetData("hands.off"));'));
  let worst = 0;
  const moved = [];
  for (let i = 0; i < h.length; i++) {
    const n = rows.map((r) => r[i].split(',').map(Number)).filter((x) => x.length === 4);
    worst = Math.max(worst, ...n.map((x) => x[0]), pace[3 + i]);
    if (!n.length) {
      await ev('var f = (UnityEditor.EditorApplication.CallbackFunction)System.AppDomain.CurrentDomain.GetData("hands.wentf"); UnityEditor.EditorApplication.update -= f; return 1;');
      return { line: `${where} ${name(h)}: hand ${i} let go`, ok: false };
    }
    moved.push(Math.hypot(span(n.map((x) => x[1])), span(n.map((x) => x[2])), span(n.map((x) => x[3]))));
  }
  if (film) {
    const base = path.join(path.resolve(film), `${where}-${name(h)}`);
    await ev('s.Scripted.look = () => { var m = UnityEngine.Vector3.zero; int n = 0; foreach (var h in s.Holding) if (h != null) { var g = h.HandAt(s.view.transform.position); m += g; n++; } return n > 0 ? m / n : (UnityEngine.Vector3?)null; }; return 1;');
    await record(`${base}-eyes`, false);
    await ev('s.Scripted.look = null; return 1;');
    await record(`${base}-beside`, true);
    console.log(`    films ${await encode(`${base}-eyes`, `${base}-eyes.mp4`)}, ${await encode(`${base}-beside`, `${base}-beside.mp4`)}`);
  }
  await ev('var f = (UnityEditor.EditorApplication.CallbackFunction)System.AppDomain.CurrentDomain.GetData("hands.wentf"); UnityEditor.EditorApplication.update -= f; return 1;');
  const ok = worst <= within;
  return { line: `${where} ${name(h)}: the hands at most ${worst.toFixed(3)} m from their grips; each hand moved ${moved.map((m) => m.toFixed(2)).join(' and ')} m in the boat as it was worked, going ${pace.slice(0, h.length).map((m) => m.toFixed(2)).join(' and ')} m a second of real time at ${pace[2].toFixed(2)} times, every one of ${pace[5]} frames measured${ok ? '' : ' (NOT on the grip)'}`, ok };
}

async function racing() {
  await ev(`var bf = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance; var paced = typeof(Boat).GetField("paced", bf); string[] playables = { "idle", "walk", "run" }; UnityEditor.EditorApplication.CallbackFunction f = null;
f = () => { if (!UnityEngine.Application.isPlaying) { UnityEditor.EditorApplication.update -= f; return; }
  foreach (var boat in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) paced.SetValue(boat, false);
  foreach (var body in UnityEngine.Object.FindObjectsByType<RobotBody>(UnityEngine.FindObjectsSortMode.None)) foreach (var n in playables) { var p = (UnityEngine.Animations.AnimationClipPlayable)typeof(RobotBody).GetField(n, bf).GetValue(body); if (n != "walk") UnityEngine.Playables.PlayableExtensions.SetSpeed(p, 1.0); } };
UnityEditor.EditorApplication.update += f; return 1;`);
  console.log('  as before B220: the strokes, the lines and the body at the game\'s pace');
}

async function hurried() {
  await ev(`var hurry = UnityEngine.Object.FindAnyObjectByType<Hurrying>(UnityEngine.FindObjectsInactive.Include); if (hurry != null) hurry.enabled = false; if (!Rest.Seated(s.Pose)) s.TestRest(); GameClock.SetMultiplier(${times}f); return 1;`);
  await wait(1500);
  console.log(`  seated (${await ev('return s.Pose.ToString();')}), the game ${await ev('return GameClock.Multiplier.ToString(inv);')} times as fast`);
}

let ok = true;
try {
  if (film) await take('hands.mjs');
  await editor.ready();
  if (await editor.playing()) await editor.stopPlay();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sailor.Mine != null && Sailor.Mine.boat != null && Village.Instance != null' });
  console.log(await ev(`var home = IslandPlan.Home(Village.Instance.seed); var way = new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized; var at = Village.Instance.DockHead + way * 70f; at.y = 0.2f; var turn = UnityEngine.Quaternion.LookRotation(new UnityEngine.Vector3(way.z, 0f, -way.x), UnityEngine.Vector3.up);
b.Afloat.MakeFast(null, 0f); b.Anchor.Stow(); b.Body.position = at; b.Body.rotation = turn; b.transform.SetPositionAndRotation(at, turn); b.Body.linearVelocity = b.Body.angularVelocity = UnityEngine.Vector3.zero; s.Board(b, b.transform.TransformPoint(new UnityEngine.Vector3(0f, 0f, 0f)));
return "aboard " + b.name + ", " + (s.Robot != null ? "the robot figure" : "the plain arms");`));
  if (fps > 0) console.log(`  held to ${await ev(`UnityEngine.QualitySettings.vSyncCount = 0; UnityEngine.Application.targetFrameRate = ${fps}; return UnityEngine.Application.targetFrameRate.ToString();`)} frames a second`);
  if (times !== 1) await hurried();
  if (args.includes('--as-before')) await racing();
  for (const h of raftHolds) {
    if (only && !only.includes(name(h))) continue;
    const r = await hold('raft', h);
    console.log(r.line);
    ok &&= r.ok;
  }
  if (!only || only.includes('canoe')) {
    await ev('s.TestLetGo(); s.TestMove(UnityEngine.Vector2.zero); var c = (Boat)CanoeYard.Instance.LaunchNow(); s.Board(c); return 1;');
    await wait(1500);
    await ev('s.TestRest(); return 1;');
    await wait(2500);
    if (times !== 1) await hurried();
    for (const h of canoeHolds) {
      const r = await hold('canoe', h);
      console.log(r.line + ` (seated: ${await ev('return s.Pose.ToString();')})`);
      ok &&= r.ok;
    }
  }
  if (only?.includes('ship')) {
    await ev('s.TestLetGo(); s.TestMove(UnityEngine.Vector2.zero); OwnRafts.Instance.ShipForMe(); return 1;');
    await wait(3000);
    console.log(await ev('var ship = s.boat; if (ship == null || !ship.design.wheel) return "not aboard the ship"; s.Board(ship, ship.transform.TransformPoint(ShipPlan.Helm)); return "aboard " + ship.name + " at her wheel";'));
    await wait(2000);
    const r = await hold('ship', ['Tiller']);
    console.log(r.line + ` (the rudder at ${await ev('return b.Rudder.angle.ToString("0.0", inv) + " degrees, the wheel turned " + b.Gear.WheelTurn.ToString("0", inv);')})`);
    ok &&= r.ok;
  }
  if (!args.includes('--hold')) await ev('s.TestLetGo(); s.TestMove(UnityEngine.Vector2.zero); return 1;');
  if (times !== 1) await ev('var hurry = UnityEngine.Object.FindAnyObjectByType<Hurrying>(UnityEngine.FindObjectsInactive.Include); if (hurry != null) hurry.enabled = true; GameClock.SetMultiplier(1f); return 1;');
} catch (e) {
  console.error(e?.message ?? String(e));
  ok = false;
}
console.log(ok ? 'hands: as meant' : 'hands: NOT as meant');
process.exit(ok ? 0 : 1);
