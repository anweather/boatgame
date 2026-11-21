#!/usr/bin/env node
// The hands on what they hold (B208): Play mode in the open Editor, aboard the raft off the village laid upright, then seated in the village canoe. For each hold in turn (the tiller, both oars, the sheet, the halyard, the anchor's line, the speaking horn; the canoe's two paddles) it takes hold and works it, and over a few seconds measures how far each hand of one's own body (the robot figure, or the plain arms without it) is from its grip, and how far the hand moved with the thing in the boat's own frame. With --film <folder>: each hold filmed from one's own eyes, then from a camera standing beside, as mp4s (ffmpeg), taking the graphics lock.
import { spawnSync } from 'node:child_process';
import { mkdirSync, rmSync } from 'node:fs';
import path from 'node:path';
import * as editor from './lib/editor.mjs';
import { take } from './lib/lock.mjs';

const usage = `node tools/hands.mjs [--film <folder>] [--seconds 4] [--only tiller,oar+oar,...,canoe] [--hold]
    a line for each hold, then "hands: as meant" (every hand, measured at the wrist, within 0.08 m of its grip: a hand's length) or "hands: NOT as meant"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const film = flag('--film', null);
const seconds = Number(flag('--seconds', 4));
const only = flag('--only', null)?.split(',');
const wait = (ms) => new Promise((r) => setTimeout(r, ms));
const within = 0.08;

const raftHolds = [['Tiller'], ['Oar', 'Oar'], ['Sheet'], ['Halyard'], ['Anchor'], ['Horn']];
const canoeHolds = [['Oar', 'Oar']];
const work = { Sheet: -1, Halyard: 1, Anchor: 1, Horn: 0 };
const push = (h, sign) => h[0] === 'Tiller' ? `${sign}f, 0f` : `0f, ${sign * (work[h[0]] ?? 1)}f`;
const span = (xs) => xs.length ? Math.max(...xs) - Math.min(...xs) : NaN;

const pre = `var s = Sailor.Mine; var inv = System.Globalization.CultureInfo.InvariantCulture; var b = s.boat;
UnityEngine.Vector3 Wrist(int i) => s.Robot != null ? s.Robot.HandAt(i) : s.GetComponentInChildren<Arms>(true).Hand(i).position;
string Gap(int i) { var h = s.Holding[i]; if (h == null || b == null) return "-"; var w = Wrist(i); var (la, lb, _) = h.Boat != null ? h.Boat.GripLine(h) : (h.transform.position, h.transform.position, 0f); var on = Grips.Nearest(la, lb, w); var local = b.transform.InverseTransformPoint(w); return string.Format(inv, "{0:0.000},{1:0.000},{2:0.000},{3:0.000}", (on - w).magnitude, local.x, local.y, local.z); }`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));
const name = (hold) => hold.map((g) => g.toLowerCase()).join('+');

async function encode(frames, mp4) {
  const r = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '30', '-i', path.join(frames, 'f%04d.jpg'), '-vf', process.platform === 'darwin' ? 'vflip' : 'null', '-c:v', 'libx264', '-pix_fmt', 'yuv420p', '-crf', '28', mp4], { stdio: 'inherit' });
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
  const rows = [];
  const until = Date.now() + seconds * 1000;
  let flip = Date.now() + 1200, sign = 1;
  while (Date.now() < until) {
    if (Date.now() > flip && h[0] !== 'Halyard' && h[0] !== 'Anchor') {
      sign = -sign;
      flip = Date.now() + 1200;
      await ev(`s.TestMove(new UnityEngine.Vector2(${push(h, sign)})); return 1;`);
    }
    rows.push((await ev('return Gap(0) + " " + Gap(1);')).split(' '));
    await wait(150);
  }
  let worst = 0;
  const moved = [];
  for (let i = 0; i < h.length; i++) {
    const n = rows.map((r) => r[i].split(',').map(Number)).filter((x) => x.length === 4);
    worst = Math.max(worst, ...n.map((x) => x[0]));
    if (!n.length) return { line: `${where} ${name(h)}: hand ${i} let go`, ok: false };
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
  const ok = worst <= within;
  return { line: `${where} ${name(h)}: the hands at most ${worst.toFixed(3)} m from their grips; each hand moved ${moved.map((m) => m.toFixed(2)).join(' and ')} m in the boat as it was worked${ok ? '' : ' (NOT on the grip)'}`, ok };
}

let ok = true;
try {
  if (film) await take('hands.mjs');
  await editor.ready();
  if (await editor.playing()) await editor.stopPlay();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sailor.Mine != null && Sailor.Mine.boat != null && Village.Instance != null' });
  console.log(await ev(`var home = IslandPlan.Home(Village.Instance.seed); var way = new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized; var at = Village.Instance.DockHead + way * 70f; at.y = 0.2f; var turn = UnityEngine.Quaternion.LookRotation(new UnityEngine.Vector3(way.z, 0f, -way.x), UnityEngine.Vector3.up);
b.MakeFast(null, 0f); b.Anchor.Stow(); b.Body.position = at; b.Body.rotation = turn; b.transform.SetPositionAndRotation(at, turn); b.Body.linearVelocity = b.Body.angularVelocity = UnityEngine.Vector3.zero; s.Board(b, b.transform.TransformPoint(new UnityEngine.Vector3(0f, 0f, 0f)));
return "aboard " + b.name + ", " + (s.Robot != null ? "the robot figure" : "the plain arms");`));
  for (const h of raftHolds) {
    if (only && !only.includes(name(h))) continue;
    const r = await hold('raft', h);
    console.log(r.line);
    ok &&= r.ok;
  }
  if (!only || only.includes('canoe')) {
    await ev('s.TestLetGo(); s.TestMove(UnityEngine.Vector2.zero); var c = CanoeYard.Instance.LaunchNow(); s.Board(c); return 1;');
    await wait(1500);
    await ev('s.TestRest(); return 1;');
    await wait(2500);
    for (const h of canoeHolds) {
      const r = await hold('canoe', h);
      console.log(r.line + ` (seated: ${await ev('return s.Pose.ToString();')})`);
      ok &&= r.ok;
    }
  }
  if (!args.includes('--hold')) await ev('s.TestLetGo(); s.TestMove(UnityEngine.Vector2.zero); return 1;');
} catch (e) {
  console.error(e?.message ?? String(e));
  ok = false;
}
console.log(ok ? 'hands: as meant' : 'hands: NOT as meant');
process.exit(ok ? 0 : 1);
