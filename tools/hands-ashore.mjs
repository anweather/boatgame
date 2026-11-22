#!/usr/bin/env node
// The hands on what they carry (B217): Play mode in the open Editor, the game begun wrecked. Each loose thing a hand takes in turn (a log of the raft and the mast, both hands, then a log laid at its place on the frame; a bundle of flax, a rolled sail, a torch, a sandcastle mould, a lump of resin, each in one hand; a timber log hauled by its end; the village's new mast), held standing and then walking, and over a few seconds how far each wrist of one's own body (the robot figure, or the plain arms without it) is from the drawn thing's surface (its cylinders, boxes and balls as drawn, not the grip the code works out). Ends "hands ashore: as meant" when every holding wrist stays within 0.08 m (a hand's length) of what it holds. With --film <folder>: each held thing filmed walking, from one's own eyes and from a camera beside, as mp4s (ffmpeg), taking the graphics lock.
import { spawnSync } from 'node:child_process';
import { mkdirSync, readdirSync, rmSync } from 'node:fs';
import path from 'node:path';
import * as editor from './lib/editor.mjs';
import { take } from './lib/lock.mjs';

const usage = `node tools/hands-ashore.mjs [--film <folder>] [--seconds 3] [--only log,mast,...]
    a line for each thing held, then "hands ashore: as meant" or "hands ashore: NOT as meant"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const film = flag('--film', null);
const seconds = Number(flag('--seconds', 3));
const only = flag('--only', null)?.split(',');
const within = 0.08;
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const pre = `var s = Sailor.Mine; var c = Castaway.Instance; var things = LooseThings.Instance; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up; var plan = IslandPlan.Wreck(c.seed);
UnityEngine.Vector3 Ground(UnityEngine.Vector3 p) { p.y = UnityEngine.Mathf.Max(plan.Height(new UnityEngine.Vector2(p.x, p.z)), -0.3f) + 0.05f; return p; }
float Yaw(UnityEngine.Vector3 d) => UnityEngine.Mathf.Atan2(d.x, d.z) * UnityEngine.Mathf.Rad2Deg;
UnityEngine.Vector3 Flat(UnityEngine.Vector3 v) { v.y = 0f; return v; }
int Part(int kind) { for (int i = 0; i < c.PartCount; i++) if (c.PartKind(i) == kind && c.PartPlace(i).w == 0f) return i; return -1; }
UnityEngine.Vector3 Wrist(int i) => s.Robot != null ? s.Robot.HandAt(i) : s.GetComponentInChildren<Arms>(true).Hand(i).position;
float Off(UnityEngine.Transform thing, UnityEngine.Vector3 p) { float best = 99f; foreach (var r in thing.GetComponentsInChildren<UnityEngine.MeshFilter>()) { if (r.sharedMesh == null) continue; var t = r.transform; var l = t.InverseTransformPoint(p); UnityEngine.Vector3 near; string n = r.sharedMesh.name;
  if (n.StartsWith("Cylinder")) { var flat = new UnityEngine.Vector2(l.x, l.z); if (flat.magnitude > 0.5f) flat = flat.normalized * 0.5f; near = new UnityEngine.Vector3(flat.x, UnityEngine.Mathf.Clamp(l.y, -1f, 1f), flat.y); }
  else if (n.StartsWith("Sphere")) near = l.magnitude > 0.5f ? l.normalized * 0.5f : l;
  else near = new UnityEngine.Vector3(UnityEngine.Mathf.Clamp(l.x, -0.5f, 0.5f), UnityEngine.Mathf.Clamp(l.y, -0.5f, 0.5f), UnityEngine.Mathf.Clamp(l.z, -0.5f, 0.5f));
  best = UnityEngine.Mathf.Min(best, (t.TransformPoint(near) - p).magnitude); } return best; }`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));

async function encode(frames, mp4) {
  const shot = readdirSync(frames).filter((f) => /^f\d+\.jpg$/.test(f)).length;
  const r = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', String(Math.min(30, Math.max(1, shot / seconds)).toFixed(2)), '-i', path.join(frames, 'f%04d.jpg'), '-vf', process.platform === 'darwin' ? 'vflip' : 'null', '-c:v', 'libx264', '-pix_fmt', 'yuv420p', '-crf', '28', mp4], { stdio: 'inherit' });
  if (r.status === 0) rmSync(frames, { recursive: true, force: true });
  return r.status === 0 ? mp4 : frames;
}

async function record(folder, side) {
  mkdirSync(folder, { recursive: true });
  if (side) await ev(`var cam = new UnityEngine.GameObject("B217 side camera").AddComponent<UnityEngine.Camera>(); cam.depth = 100f; cam.fieldOfView = 50f; cam.nearClipPlane = 0.05f; UnityEditor.EditorApplication.CallbackFunction f = null;
f = () => { if (cam == null || !UnityEngine.Application.isPlaying || s == null) { UnityEditor.EditorApplication.update -= f; if (cam != null) UnityEngine.Object.Destroy(cam.gameObject); return; }
  var at = s.view.transform.position; var turn = UnityEngine.Quaternion.Euler(0f, s.view.transform.eulerAngles.y, 0f); var from = at + turn * new UnityEngine.Vector3(2.2f, -0.2f, 1.2f); cam.transform.SetPositionAndRotation(from, UnityEngine.Quaternion.LookRotation(at - up * 0.6f - from, up)); };
System.AppDomain.CurrentDomain.SetData("ashore.side", f); UnityEditor.EditorApplication.update += f; return 1;`);
  await ev(`var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); fm.show = false; var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.show = false; fm.Record(@"${folder}", ${seconds}f, 30f); return 1;`);
  await editor.until('return !UnityEngine.Object.FindFirstObjectByType<FrameMeter>().IsRecording;', { seconds: seconds * 30 + 120, what: 'the film finished' });
  if (side) await ev('var f = (UnityEditor.EditorApplication.CallbackFunction)System.AppDomain.CurrentDomain.GetData("ashore.side"); UnityEditor.EditorApplication.update -= f; var c2 = UnityEngine.GameObject.Find("B217 side camera"); if (c2 != null) UnityEngine.Object.Destroy(c2); return 1;');
}

async function sample(what, thing, hands) {
  await ev(`var worst = new double[3]; int frame = -1; UnityEditor.EditorApplication.CallbackFunction f = null;
f = () => { if (!UnityEngine.Application.isPlaying || s == null) { UnityEditor.EditorApplication.update -= f; return; } if (UnityEngine.Time.frameCount == frame) return; frame = UnityEngine.Time.frameCount; var t = ${thing}; if (t == null) { worst[2] = 1; return; }
  foreach (int i in new[] { ${hands} }) worst[i] = System.Math.Max(worst[i], Off(t, Wrist(i))); };
System.AppDomain.CurrentDomain.SetData("ashore.worst", worst); System.AppDomain.CurrentDomain.SetData("ashore.f", f); UnityEditor.EditorApplication.update += f; return 1;`);
  await wait(seconds * 500);
  await ev('s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;');
  await wait(seconds * 500);
  if (film) {
    const base = path.join(path.resolve(film), what.toLowerCase().replace(/[^a-z]+/g, '-').replace(/-+$/, ''));
    await record(`${base}-eyes`, false);
    await record(`${base}-beside`, true);
    console.log(`    films ${await encode(`${base}-eyes`, `${base}-eyes.mp4`)}, ${await encode(`${base}-beside`, `${base}-beside.mp4`)}`);
  }
  await ev('s.TestMove(UnityEngine.Vector2.zero); return 1;');
  const w = (await ev('var f = (UnityEditor.EditorApplication.CallbackFunction)System.AppDomain.CurrentDomain.GetData("ashore.f"); UnityEditor.EditorApplication.update -= f; var w = (double[])System.AppDomain.CurrentDomain.GetData("ashore.worst"); return string.Format(inv, "{0:0.000} {1:0.000} {2}", w[0], w[1], w[2]);')).split(' ').map(Number);
  const used = hands.split(',').map(Number);
  const worst = Math.max(...used.map((i) => w[i]));
  const ok = w[2] === 0 && worst <= within;
  return { line: `${what}: ${used.map((i) => `${i === 0 ? 'left' : 'right'} wrist at most ${w[i].toFixed(3)} m`).join(', ')} from it, standing and walking${w[2] ? ' (it left the hand)' : ''}${ok ? '' : ' (NOT on it)'}`, ok };
}

const todo = (name) => !only || only.includes(name);
const strandOpen = 'var flat = Flat(c.Camp - c.Site).normalized; s.Strand(Ground(c.Site + flat * 14f), Yaw(flat)); s.TestLook(() => null); s.TestMove(UnityEngine.Vector2.zero);';

let ok = true;
const report = (r) => { console.log(r.line); ok &&= r.ok; };
try {
  if (film) await take('hands-ashore.mjs');
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sky.Instance != null && UnityEngine.Camera.main != null && Castaway.Instance != null && LooseThings.Instance != null' });
  await editor.evaluate('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the start ready on the beach' });
  await editor.evaluate('Sky.Instance.SetHour(10f); return 1;');
  await wait(1500);
  console.log(`  ${await ev('return s.Robot != null ? "the robot figure" : "the plain arms";')}`);

  for (const [name, kind] of [['log', 1], ['mast', 2]]) {
    if (!todo(name)) continue;
    const part = Number(await ev(`return Part(${kind});`));
    await ev(`var p = (UnityEngine.Vector3)c.PartPlace(${part}); var inland = Flat(c.Camp - p).normalized; s.Strand(Ground(p + inland * 1.5f), Yaw(-inland)); s.TestLook(() => (UnityEngine.Vector3)c.PartPlace(${part})); return 1;`);
    await wait(600);
    await ev('s.TestClose(true); return 1;');
    await wait(800);
    if (Number(await ev('return s.Carrying;')) !== kind) { report({ line: `${name}: not taken up`, ok: false }); continue; }
    await ev('var inland = Flat(c.Camp - s.transform.position).normalized; s.TestLookAndHold(() => s.view.transform.position + inland * 20f); return 1;');
    console.log(`  the measure itself: a point 1 m over the ${name}'s middle reads ${await ev('var t = things.InHand(0).transform; return Off(t, t.position + up * 1f).ToString("0.000", inv);')} m from it, the wrists now ${await ev('var t = things.InHand(0).transform; return Off(t, Wrist(0)).ToString("0.000", inv) + " and " + Off(t, Wrist(1)).ToString("0.000", inv);')}`);
    report(await sample(`the raft's ${name}`, '(things.InHand(0) != null ? things.InHand(0).transform : null)', '0,1'));
    if (name === 'log') {
      await ev('var flat = Flat(c.Camp - c.Site).normalized; s.Strand(Ground(c.Site + flat * 6f), Yaw(-flat)); s.TestLookAndHold(() => c.LogPlace(c.LogsPlaced) + up * 0.3f); return 1;');
      const laid = Number(await ev('return c.LogsPlaced;'));
      report(await sample('a log carried to its place on the frame', '(things.InHand(0) != null ? things.InHand(0).transform : null)', '0,1'));
      await ev('s.TestClose(false); return 1;');
      await wait(800);
      const now = Number(await ev('return c.LogsPlaced;'));
      report({ line: `  let go at its place: ${laid} logs laid, then ${now}`, ok: now === laid + 1 });
    } else {
      await ev('s.TestClose(false); return 1;');
      await wait(800);
    }
    await ev('s.TestLook(() => null); return 1;');
  }

  const one = [
    ['flax', 'var x = things.MakeThing(LooseKind.Flax, 900, s.transform.position, UnityEngine.Quaternion.identity);'],
    ['sail', 'var x = things.MakeRolledSail(SailCloth.Own, s.transform.position, UnityEngine.Quaternion.identity);'],
    ['torch', 'var x = things.Find(50) ?? things.Find(100);'],
    ['mould', 'var x = things.Find(61) ?? things.Find(60);'],
    ['resin', 'var x = things.MakeThing(LooseKind.Resin, 901, s.transform.position, UnityEngine.Quaternion.identity);'],
  ];
  for (const [name, make] of one) {
    if (!todo(name)) continue;
    for (const hand of [0, 1]) {
      await ev(`${strandOpen} return 1;`);
      await wait(300);
      const got = await ev(`${make} if (x == null) return "none"; things.TakeInHand(x, ${hand}); s.TestHands(${hand === 0}, ${hand === 1}); System.AppDomain.CurrentDomain.SetData("ashore.x", x); return x.Kind.ToString();`);
      if (got === 'none') { report({ line: `${name}: none to take`, ok: false }); break; }
      await wait(600);
      report(await sample(`${name} (${got}) in the ${hand === 0 ? 'left' : 'right'} hand`, '((Loose)System.AppDomain.CurrentDomain.GetData("ashore.x")).transform', String(hand)));
      await ev('s.TestHands(false, false); return 1;');
      await wait(800);
    }
  }

  if (todo('timber')) {
    await ev(`${strandOpen} return 1;`);
    await wait(300);
    const got = await ev(`Loose x = null; foreach (var t in things.All) if (t != null && t.IsTimber && t.State == LooseState.Free) { x = t; break; } if (x == null) return "none";
var turn = UnityEngine.Quaternion.Euler(0f, s.view.transform.eulerAngles.y, 0f); x.transform.SetPositionAndRotation(s.transform.position + turn * new UnityEngine.Vector3(0.4f, 0.3f, -3.4f), turn); things.TakeTimberBy(x, LooseThings.Me, s.view.transform.position); s.TestHands(true, true); System.AppDomain.CurrentDomain.SetData("ashore.x", x); return x.Id.ToString();`);
    if (got === 'none') report({ line: 'timber: none on this map to haul', ok: true });
    else {
      await wait(800);
      report(await sample(`a timber log hauled by its end (${got})`, '((Loose)System.AppDomain.CurrentDomain.GetData("ashore.x")).transform', '0,1'));
      await ev('var x = (Loose)System.AppDomain.CurrentDomain.GetData("ashore.x"); things.ReleaseTimberBy(x, LooseThings.Me); s.TestHands(false, false); return 1;');
      await wait(800);
    }
  }

  if (todo('village-mast')) {
    const got = await ev(`var m = VillageMast.Instance; if (m == null || m.State != 0) return "none"; var foot = m.Stands - m.StandsTurned * UnityEngine.Vector3.forward * (VillageMast.Length * 0.5f); var away = Flat(Village.Instance.DockHead - foot).normalized; s.Strand(foot - away * 1.2f, Yaw(away)); s.TestLook(() => m.transform.position); return "ok";`);
    if (got === 'none') report({ line: 'the village\'s new mast: not standing', ok: false });
    else {
      await wait(800);
      await ev('s.TestClose(true); return 1;');
      await wait(800);
      if (Number(await ev('return s.Carrying;')) !== 2) report({ line: 'the village\'s new mast: not taken up', ok: false });
      else {
        await ev('var away = Flat(s.transform.position - Village.Instance.DockHead).normalized; s.TestLookAndHold(() => s.view.transform.position + away * 20f); return 1;');
        report(await sample('the village\'s new mast', 'VillageMast.Instance.transform', '0,1'));
      }
      await ev('s.TestClose(false); s.TestLook(() => null); return 1;');
      await wait(800);
    }
  }
} catch (e) {
  editor.fail(e);
  ok = false;
} finally {
  await editor.stopPlay().catch(() => { });
}
console.log(ok ? 'hands ashore: as meant' : 'hands ashore: NOT as meant');
process.exit(ok ? 0 : 1);
