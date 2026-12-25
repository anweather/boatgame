#!/usr/bin/env node
// The swell felt in the raft (H02) and the raft's way in it (B112), in Play mode in the open Editor: the raft on the open sea in the weather's own swell (SeaWaves.FarSwell), the weather held. First the sail down and the wind's waves stilled, the raft held at each heading to the swell (its turn about the vertical locked, nothing else), its roll and pitch over --seconds; then under its own sail (and with --woven the woven one) before the wind with the helm amidships, the swell put on the quarter, abeam and astern and taken away, what it made good down the wind and its heading at the end. With a folder, a picture from the raft looking along the swell's way with the swell ahead and abeam.
import { existsSync, mkdirSync, statSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/sea/swell.mjs [folder] [--seconds 40] [--wind 1] [--woven] [--no-way] [--no-feel]
  --seconds: game seconds each heading and each sail is measured over; --wind: the wind's level for the sailing part; --woven: each sailing case with the woven sail too; --no-way, --no-feel: leave out a part`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? Number(args[i + 1]) : d; };
const folder = args[0] && !args[0].startsWith('--') ? path.resolve(args[0]) : null;
const seconds = flag('--seconds', 40), wind = flag('--wind', 1);
const r = async (code) => editor.text(await editor.evaluate(code));

const raft = `var inv = System.Globalization.CultureInfo.InvariantCulture; Boat raft = null; foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft) raft = b;
var body = raft.GetComponent<UnityEngine.Rigidbody>(); var sea = SeaInScene.Handed.InScene;`;

const meter = `${raft}
var acc = new double[6]; System.AppDomain.CurrentDomain.SetData("swell.acc", acc);
var old = (UnityEngine.Events.UnityAction)System.AppDomain.CurrentDomain.GetData("swell.hook"); if (old != null) UnityEngine.Application.onBeforeRender -= old;
UnityEngine.Events.UnityAction hook = () => { if (raft == null) return; var e = raft.transform.eulerAngles; double roll = UnityEngine.Mathf.DeltaAngle(0f, e.z), pitch = UnityEngine.Mathf.DeltaAngle(0f, e.x);
  acc[0] += 1; acc[1] += roll * roll; acc[2] += pitch * pitch; acc[3] = System.Math.Max(acc[3], System.Math.Abs(roll)); acc[4] = System.Math.Max(acc[4], System.Math.Abs(pitch)); };
System.AppDomain.CurrentDomain.SetData("swell.hook", hook); UnityEngine.Application.onBeforeRender += hook; return 1;`;
const read = `var acc = (double[])System.AppDomain.CurrentDomain.GetData("swell.acc"); var inv = System.Globalization.CultureInfo.InvariantCulture;
return string.Format(inv, "roll {0:0.00} deg rms ({1:0.0} at most), pitch {2:0.00} deg rms ({3:0.0} at most)", System.Math.Sqrt(acc[1] / acc[0]), acc[3], System.Math.Sqrt(acc[2] / acc[0]), acc[4]);`;
const unhook = 'var h = (UnityEngine.Events.UnityAction)System.AppDomain.CurrentDomain.GetData("swell.hook"); if (h != null) UnityEngine.Application.onBeforeRender -= h; System.AppDomain.CurrentDomain.SetData("swell.hook", null); return 1;';

async function shoot(name, turn) {
  if (!folder) return;
  await r(`var s = SeaInScene.Handed.InScene.weather.swellToward; float yaw = (UnityEngine.Mathf.Atan2(-s.x, -s.y) * UnityEngine.Mathf.Rad2Deg + ${turn}f) * UnityEngine.Mathf.Deg2Rad;
var d = new UnityEngine.Vector3(UnityEngine.Mathf.Sin(yaw), -0.06f, UnityEngine.Mathf.Cos(yaw)); Sailor.Mine.TestLook(() => UnityEngine.Camera.main.transform.position + d * 100f); return 1;`);
  await editor.seconds(2);
  await editor.frames(3);
  const shot = path.join(folder, `${name}.png`);
  if (!(await editor.capture(shot))) console.log(`capture failed: ${name}`);
  for (let n = 0; n < 50 && !(existsSync(shot) && statSync(shot).size > 0); n++) await editor.tryEvaluate('return 1;');
}

try {
  if (folder) { mkdirSync(folder, { recursive: true }); await take('swell.mjs'); }
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null && Castaway.Instance != null' });
  await r('if (!Castaway.Instance.CanSkip) Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 60, what: 'the skip points open' });
  await r(`var m = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (m != null) m.show = false; var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false; return 1;`);
  await r('Castaway.Instance.SkipToSea(); SkyInScene.Handed.InScene.SetHour(10f); return 1;');
  await editor.seconds(2);
  const swell = await r(`${raft} var w = sea.weather; float from = UnityEngine.Mathf.Atan2(-w.swellToward.x, -w.swellToward.y) * UnityEngine.Mathf.Rad2Deg;
return string.Format(inv, "the swell {0:0.00} m crest to trough, {1:0} m long ({2:0.0} s), from {3:0} degrees; the wind level {4:0.0} from {5:0} degrees",
  w.swellHeight, w.swellLength, SeaWaves.Period(w.swellLength), (from + 360f) % 360f, w.windStrength, (UnityEngine.Mathf.Atan2(-w.windToward.x, -w.windToward.y) * UnityEngine.Mathf.Rad2Deg + 360f) % 360f);`);
  console.log(swell);

  if (!args.includes('--no-feel')) {
    console.log(`The raft held at each heading to the swell, its sail down, the wind's waves stilled (${seconds} s each):`);
    await r(`${raft} SkyInScene.Handed.InScene.driveSea = false; var w = sea.weather; w.windStrength = 0f; w.gusts = 0f; sea.weather = w; raft.Sail.set = 0f; Sailor.Mine.TestTake(Grip.Tiller, UnityEngine.Vector2.zero); return 1;`);
    await editor.seconds(20);
    for (const [name, turn] of [['ahead', 0], ['on the bow', 45], ['abeam', 90], ['on the quarter', 135], ['astern', 180]]) {
      await r(`${raft} var s = sea.weather.swellToward; float yaw = UnityEngine.Mathf.Atan2(-s.x, -s.y) * UnityEngine.Mathf.Rad2Deg + ${turn}f;
body.constraints = UnityEngine.RigidbodyConstraints.None; body.rotation = UnityEngine.Quaternion.Euler(0f, yaw, 0f); body.angularVelocity = UnityEngine.Vector3.zero; body.linearVelocity = UnityEngine.Vector3.zero;
body.constraints = UnityEngine.RigidbodyConstraints.FreezeRotationY; return 1;`);
      await editor.seconds(8);
      await r(meter);
      await editor.seconds(seconds);
      console.log(`  swell ${name}: ${await r(read)}`);
      if (turn === 0) await shoot('swell-ahead', 0);
      if (turn === 90) { await shoot('swell-abeam', 0); await shoot('swell-abeam-bow', 90); }
    }
    await r(unhook);
    await r('Sailor.Mine.TestLook(() => null); return 1;');
    await r(`${raft} body.constraints = UnityEngine.RigidbodyConstraints.None; return 1;`);
  }

  if (!args.includes('--no-way')) {
    console.log(`The raft before the wind under its own sail, the helm amidships, wind level ${wind} (${seconds} s each after 15 s to get going):`);
    const felt = await r(`var w = SeaInScene.Handed.InScene.weather; var inv = System.Globalization.CultureInfo.InvariantCulture; return string.Format(inv, "{0} {1}", w.swellHeight, w.swellLength);`);
    const [h, len] = felt.split(' ').map(Number);
    const cloths = args.includes('--woven') ? ['Own', 'Woven'] : ['Own'];
    for (const [name, off, height] of [['no swell', 0, 0], ['the swell astern', 0, h], ['the swell on the quarter', 45, h], ['the swell abeam', 90, h]]) for (const cloth of cloths) {
      await r('Castaway.Instance.SkipToSea(); return 1;');
      await editor.seconds(1);
      await r(`${raft} SkyInScene.Handed.InScene.driveSea = false; var w = sea.weather; w.windStrength = ${wind}f; w.gusts = 0f; w.windToward = new UnityEngine.Vector2(0f, 1f);
w.swellHeight = ${height}f; w.swellLength = ${len}f; float a = (90f + ${off}f) * UnityEngine.Mathf.Deg2Rad; w.swellToward = new UnityEngine.Vector2(UnityEngine.Mathf.Cos(a), UnityEngine.Mathf.Sin(a)); sea.weather = w;
raft.Rig.Fit(SailCloth.${cloth}); raft.Sail.set = 1f; Sailor.Mine.TestTake(Grip.Tiller, UnityEngine.Vector2.zero);
body.rotation = UnityEngine.Quaternion.LookRotation(UnityEngine.Vector3.forward); body.linearVelocity = UnityEngine.Vector3.zero; body.angularVelocity = UnityEngine.Vector3.zero; return 1;`);
      await editor.seconds(15);
      const from = (await r(`${raft} var p = raft.transform.position; return string.Format(inv, "{0} {1} {2}", p.x, p.z, GameClock.Time);`)).split(' ').map(Number);
      await editor.seconds(seconds);
      const to = (await r(`${raft} var p = raft.transform.position; return string.Format(inv, "{0} {1} {2} {3}", p.x, p.z, GameClock.Time, UnityEngine.Mathf.DeltaAngle(0f, raft.transform.eulerAngles.y));`)).split(' ').map(Number);
      const t = to[2] - from[2];
      console.log(`  ${name}${cloths.length > 1 ? `, the ${cloth === 'Own' ? "raft's own" : 'woven'} sail` : ''}: ${((to[1] - from[1]) / t).toFixed(2)} m/s down the wind, ${((to[0] - from[0]) / t).toFixed(2)} across it, heading ${to[3].toFixed(0)} degrees off the wind at the end`);
    }
    await r(`${raft} raft.Rig.Fit(SailCloth.Own); return 1;`);
  }
  console.log('done');
} catch (e) { editor.fail(e); }
