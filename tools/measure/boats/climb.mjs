#!/usr/bin/env node
// The ship's rope ladders climbed by the player (B264), in the open Editor's Play mode: the ship laid, cast off, her sails set and held 100 degrees off the wind in a 1 m swell; the player stands by the main mast's port ladder, looks at it and closes both hands (a rung taken), climbs hand over hand into the crow's nest, looks out, then takes the ladder's head and climbs down onto the main deck. Read back every tenth of a second: each wrist against its rung (the hands guard's 0.08 m; the rung of this frame or of the one before, as the body is laid a frame after the hands are set), the body's nearest to the main mast, how far aft of her course it is, and still aboard; then the eye's height in the nest over the sea. Prints a line a leg and "climb: as meant" or what was not; --film <folder> films the climb from one's own eyes and, again, from beside (third person), as MP4s by ffmpeg, and a picture from the nest. Also the view's largest move in one frame about each step on or off the ladder (B312: eased over Sailor.EaseFor); --as-before snaps them as before B312.
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';
import { encode } from '../../lib/guard.mjs';
import * as jumps from '../../lib/view-jumps.mjs';

const usage = 'node tools/measure/boats/climb.mjs [--film <folder>] [--ladder <n>] [--as-before]';
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const filmAt = args.includes('--film') ? path.resolve(args[args.indexOf('--film') + 1]) : null;
const asBefore = args.includes('--as-before');
const ladder = Number(args.includes('--ladder') ? args[args.indexOf('--ladder') + 1] : 0);
export const WristLimit = 0.08;
const pre = `var inv = System.Globalization.CultureInfo.InvariantCulture; var o = OwnRafts.Instance; var sh = o.ship; var s = Sailor.Mine; UnityEngine.Vector3 Wrist(int i) => s.Robot != null ? s.Robot.HandAt(i) : s.GetComponentInChildren<Arms>(true).Hand(i).position;`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));
const read = `var m = ShipPlan.MainMast; var e = sh.transform.InverseTransformPoint(UnityEngine.Camera.main.transform.position); var f = s.transform.localPosition; float mast = float.MaxValue; for (float k = 0f; k <= 1f; k += 0.1f) { var p = UnityEngine.Vector3.Lerp(f, e, k); mast = UnityEngine.Mathf.Min(mast, new UnityEngine.Vector2(p.x, p.z - m.z).magnitude - m.diameter * 0.5f); } float yardZ = m.z + m.diameter * 0.5f + m.diameter * 0.225f; float aft = yardZ - UnityEngine.Mathf.Max(e.z, f.z); float Gap(int i) => UnityEngine.Mathf.Min((Wrist(i) - s.HandsOnRungs[i]).magnitude, (Wrist(i) - s.HandsOnRungsBefore[i]).magnitude); float w0 = s.OnALadder ? Gap(0) : -1f, w1 = s.OnALadder ? Gap(1) : -1f; return string.Format(inv, "{0}|{1:0.00}|{2:0.000}|{3:0.000}|{4:0.00}|{5:0.00}|{6}|{7:0.00}|{8:0.00}", s.OnALadder ? "on" : "off", s.ClimbedTo, w0, w1, mast, aft, s.boat == sh ? "aboard" : "not aboard", f.y, UnityEngine.Camera.main.transform.position.y - SeaInScene.Handed.InScene.HeightAt(UnityEngine.Camera.main.transform.position));`;

const legs = [];
let worstWrist = 0, nearestMast = Infinity, nearestAft = Infinity, reads = 0, offBoard = 0;
const gaps = [];
async function climb(name, move, until, seconds) {
  await ev(`s.TestHands(true, true); s.TestMove(new UnityEngine.Vector2(0f, ${move}f)); return 1;`);
  const end = Date.now() + seconds * 1000;
  let last = null;
  while (Date.now() < end) {
    const [on, t, w0, w1, mast, aft, aboard, y, eye] = (await ev(read)).split('|');
    last = { on, t: Number(t), y: Number(y), eye: Number(eye) };
    reads++;
    if (aboard !== 'aboard') offBoard++;
    if (on === 'on') {
      worstWrist = Math.max(worstWrist, Number(w0), Number(w1));
      gaps.push(Number(w0), Number(w1));
      if (process.env.CLIMB_TRAIL && (Number(w0) > WristLimit || Number(w1) > WristLimit)) console.log(`  gap at ${t} m: left ${w0}, right ${w1}`);
      nearestMast = Math.min(nearestMast, Number(mast));
      nearestAft = Math.min(nearestAft, Number(aft));
    }
    if (until(last)) break;
    await new Promise((r) => setTimeout(r, 100));
  }
  await ev('s.TestMove(UnityEngine.Vector2.zero); return 1;');
  const done = until(last);
  legs.push(done);
  console.log(`${done ? 'ok  ' : 'NOT '} ${name}: ${last.on === 'on' ? `on the ladder at ${last.t.toFixed(2)} m` : `off it, the feet ${last.y.toFixed(2)} m in her frame`}`);
  return last;
}

async function film(folder, third) {
  mkdirSync(folder, { recursive: true });
  await ev(`Settings.ThirdPerson = ${third ? 'true' : 'false'}; var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); fm.show = false; var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.show = false; fm.Record(@"${path.join(folder, 'frames')}", 60f, 15f); return 1;`);
}

let ok = true, nestEye = NaN;
try {
  await take('climb.mjs');
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sailor.Mine != null && OwnRafts.Instance != null && Village.Instance != null' });
  console.log(await ev('o.LayShip(); sh.Afloat.MakeFast(null, 0f); s.Board(sh); sh.SetSails(1f); var sky = SkyInScene.Handed.InScene; sky.driveSea = false; var w = SeaInScene.Handed.InScene.weather; w.swellHeight = 1f; w.swellLength = 120f; SeaInScene.Handed.InScene.weather = w; var ap = sh.gameObject.AddComponent<Autopilot>(); ap.offWind = 100f; return "aboard, under way";'));
  await ev(`Sailor.Eases = ${asBefore ? 'false' : 'true'}; return 1;`);
  await ev(jumps.install({ frame: 'OwnRafts.Instance.ship.transform', state: 's.OnALadder ? "on the ladder" : s.transform.localPosition.y > 5f ? "in the nest" : "on the deck"' }));
  await editor.seconds(20);
  const rounds = filmAt ? [false, true] : [false];
  for (const third of rounds) {
    await ev(`Settings.ThirdPerson = false; s.TestHands(false, false); s.TestStand(ShipClimb.StepOffAtFoot(${ladder})); return 1;`);
    await editor.seconds(1);
    await ev(`s.TestLook(() => sh.transform.TransformPoint(ShipClimb.Foot(${ladder}) + ShipClimb.Along(${ladder}) * 1.2f)); return 1;`);
    await editor.seconds(1);
    if (filmAt) await film(path.join(filmAt, third ? 'beside' : 'own-eyes'), third);
    await ev('s.TestHands(true, true); return 1;');
    await editor.seconds(0.5);
    await ev(`s.TestLook(() => sh.transform.TransformPoint(ShipClimb.At(${ladder}, s.ClimbedTo + 2.5f))); s.TestHands(true, true); return 1;`);
    const took = await ev('return s.OnALadder ? "took a rung" : "took nothing (looking at " + (s.LookingAt != null ? s.LookingAt.Label : "no handle") + ")";');
    console.log(`${took.startsWith('took a rung') ? 'ok  ' : 'NOT '} by the ladder, looked at it and closed both hands: ${took}`);
    legs.push(took === 'took a rung');
    if (took !== 'took a rung') break;
    const up = await climb('up into the crow\'s nest', 1, (r) => r.on === 'off' && Math.abs(r.y - (-0.6 + 18.3)) < 0.1, 40);
    nestEye = up.eye;
    await ev('s.TestHands(false, false); s.TestLook(() => sh.transform.TransformPoint(new UnityEngine.Vector3(0f, ShipPlan.NestFloor - 3f, 80f))); return 1;');
    await editor.seconds(3);
    if (filmAt && !third) {
      await editor.capture(path.join(filmAt, 'from-the-nest.png'));
      console.log(`from the crow's nest: ${path.join(filmAt, 'from-the-nest.png')}`);
    }
    await ev(`s.TestLook(() => sh.transform.TransformPoint(ShipClimb.Head(${ladder}))); return 1;`);
    await editor.seconds(1);
    await ev('s.TestHands(true, true); return 1;');
    await editor.seconds(0.5);
    await ev(`s.TestLook(() => sh.transform.TransformPoint(ShipClimb.At(${ladder}, s.ClimbedTo - 1f))); s.TestHands(true, true); return 1;`);
    const again = await ev('return s.OnALadder ? "took its head" : "took nothing";');
    console.log(`${again === 'took its head' ? 'ok  ' : 'NOT '} in the nest, looked at the ladder's head and closed both hands: ${again}`);
    legs.push(again === 'took its head');
    if (again === 'took its head') await climb('down onto the main deck', -1, (r) => r.on === 'off' && Math.abs(r.y - -0.6) < 0.1, 40);
    if (filmAt) {
      await editor.until('return !UnityEngine.Object.FindFirstObjectByType<FrameMeter>().IsRecording;', { seconds: 120 }).catch(() => { });
      const folder = path.join(filmAt, third ? 'beside' : 'own-eyes');
      console.log(`the film${third ? ' from beside' : ' from one\'s own eyes'}: ${encode(path.join(folder, 'frames'), path.join(filmAt, third ? 'climb-beside.mp4' : 'climb-own-eyes.mp4'), 15)}`);
    }
  }
  await ev('Settings.ThirdPerson = false; s.TestHands(false, false); return 1;');
  console.log(await ev('s.TestStand(ShipClimb.StepOffAtFoot(0)); s.TestHands(true, true); s.TestClimb(0, 6f); return 1;') && 'let go 6 m up:');
  await editor.seconds(0.5);
  await ev('s.TestHands(false, false); return 1;');
  await editor.seconds(1);
  const dropped = await ev('return (s.OnALadder ? "still on it" : "dropped") + string.Format(inv, ", the feet {0:0.00} m in her frame", s.transform.localPosition.y);');
  console.log(`${dropped.startsWith('dropped') ? 'ok  ' : 'NOT '} both hands let go: ${dropped}`);
  legs.push(dropped.startsWith('dropped'));
  await editor.seconds(1);
  for (const j of jumps.lines(await ev(jumps.read))) console.log(`the view's largest move in one frame, ${j.what}: ${j.most.toFixed(3)} m${asBefore ? ' (as before B312)' : ''}`);
} catch (e) { editor.fail(e); ok = false; } finally {
  await ev(jumps.remove).catch(() => { });
  await ev('Sailor.Eases = true; Settings.ThirdPerson = false; return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
}
ok &&= legs.every(Boolean) && worstWrist <= WristLimit && nearestMast > 0.15 && nearestAft > 0.3 && offBoard === 0;
const sorted = [...gaps].sort((a, b) => a - b), at = (q) => sorted.length ? sorted[Math.min(sorted.length - 1, Math.floor(q * sorted.length))] : NaN;
console.log(`the wrists against their rungs: median ${at(0.5).toFixed(3)} m, 90th ${at(0.9).toFixed(3)}, ${(100 * gaps.filter((g) => g > WristLimit).length / Math.max(1, gaps.length)).toFixed(0)}% over ${WristLimit} m`);
console.log(`over ${reads} reads: the wrists at most ${worstWrist.toFixed(3)} m from their rungs (limit ${WristLimit}); the body at least ${nearestMast.toFixed(2)} m off the main mast and ${nearestAft.toFixed(2)} m aft of her course; ${offBoard} reads not aboard`);
console.log(`the eye in the crow's nest ${Number.isFinite(nestEye) ? nestEye.toFixed(2) : '?'} m over the sea`);
console.log(ok ? 'climb: as meant' : 'climb: NOT as meant');
if (!ok) process.exitCode = 1;
