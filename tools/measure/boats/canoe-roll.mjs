#!/usr/bin/env node
// The village canoe's roll in play beside the core's (B202): Play mode in the open Editor, the open sea at 10:00 as swell.mjs has it, the village canoe (its outrigger lashed) laid there with the player sitting aft, its sail down and no paddling, held at each heading to the swell (its turn about the vertical locked, nothing else), its roll and pitch over --seconds; once with the wind's waves stilled and once at wind level 2.5 from the south (the crossing's own was 2.0 to 2.8). sailing.mjs roll prints the core's lines for the same.
import * as editor from '../../lib/editor.mjs';

const usage = `node tools/measure/boats/canoe-roll.mjs [--seconds 40]
    a line a heading, the wind's waves on and stilled, as the core's "B202" lines (node tools/check/sailing.mjs roll)`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? Number(args[i + 1]) : d; };
const seconds = flag('--seconds', 40);
const r = async (code) => editor.text(await editor.evaluate(code));

const canoe = `var inv = System.Globalization.CultureInfo.InvariantCulture; var canoe = CanoeYard.Instance.LaunchNow(); var body = canoe.Body; var sea = Sea.Instance; var s = Sailor.Mine;`;
const meter = `${canoe}
var acc = new double[6]; System.AppDomain.CurrentDomain.SetData("roll.acc", acc);
var old = (UnityEngine.Events.UnityAction)System.AppDomain.CurrentDomain.GetData("roll.hook"); if (old != null) UnityEngine.Application.onBeforeRender -= old;
UnityEngine.Events.UnityAction hook = () => { if (canoe == null) return; var t = canoe.transform; double roll = UnityEngine.Mathf.Atan2(t.right.y, t.up.y) * UnityEngine.Mathf.Rad2Deg, pitch = UnityEngine.Mathf.Asin(UnityEngine.Mathf.Clamp(-t.forward.y, -1f, 1f)) * UnityEngine.Mathf.Rad2Deg;
  acc[0] += 1; acc[1] += roll * roll; acc[2] += pitch * pitch; acc[3] = System.Math.Max(acc[3], System.Math.Abs(roll)); acc[4] = System.Math.Max(acc[4], System.Math.Abs(pitch)); if (Sailor.Mine.boat != canoe || !Rest.Seated(Sailor.Mine.Pose)) acc[5] += 1; };
System.AppDomain.CurrentDomain.SetData("roll.hook", hook); UnityEngine.Application.onBeforeRender += hook; return 1;`;
const read = `var acc = (double[])System.AppDomain.CurrentDomain.GetData("roll.acc"); var inv = System.Globalization.CultureInfo.InvariantCulture;
return string.Format(inv, "roll {0:0.00} deg rms ({1:0.0} at most), pitch {2:0.00} deg rms ({3:0.0} at most), the paddler seated aboard {4:0}% of frames", System.Math.Sqrt(acc[1] / acc[0]), acc[3], System.Math.Sqrt(acc[2] / acc[0]), acc[4], 100.0 * (1.0 - acc[5] / acc[0]));`;
const unhook = 'var h = (UnityEngine.Events.UnityAction)System.AppDomain.CurrentDomain.GetData("roll.hook"); if (h != null) UnityEngine.Application.onBeforeRender -= h; System.AppDomain.CurrentDomain.SetData("roll.hook", null); return 1;';
const said = `var w = sea.weather; return string.Format(inv, "the swell {0:0.00} m crest to trough, {1:0} m long, from {2:0} degrees; the wind level {3:0.0} from {4:0} degrees",
  w.swellHeight, w.swellLength, (UnityEngine.Mathf.Atan2(-w.swellToward.x, -w.swellToward.y) * UnityEngine.Mathf.Rad2Deg + 360f) % 360f, w.windStrength, (UnityEngine.Mathf.Atan2(-w.windToward.x, -w.windToward.y) * UnityEngine.Mathf.Rad2Deg + 360f) % 360f);`;

async function aboard() {
  await r(`${canoe} var raft = Castaway.Instance; Boat theRaft = null; foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft && !b.Stowed) theRaft = b;
var at = theRaft.transform.position + UnityEngine.Vector3.right * 40f; at = canoe.Floating(sea, at); Castaway.Instance.Place(canoe, at, UnityEngine.Quaternion.identity);
canoe.row = 0f; canoe.Sail.set = 0f; return 1;`);
  await editor.seconds(1);
  await r(`${canoe} s.Board(canoe, canoe.transform.TransformPoint(new UnityEngine.Vector3(0f, 0.2f, -canoe.design.length * 0.25f))); s.TestLook(() => null); return 1;`);
  await editor.seconds(1.5);
  await r('Sailor.Mine.TestRest(); return 1;');
  await editor.seconds(2);
  return r(`${canoe} return string.Format(inv, "aboard {0}, {1}, the outrigger lashed {2}", s.boat == canoe, s.Pose, canoe.Lashed.Count);`);
}

try {
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sky.Instance != null && Castaway.Instance != null && CanoeYard.Instance != null' });
  await r('if (!Castaway.Instance.CanSkip) Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 60, what: 'the skip points open' });
  await r(`var m = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (m != null) m.show = false; var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false; return 1;`);
  for (const wind of [0, 2.5]) {
    await r('Castaway.Instance.SkipToSea(); Sky.Instance.SetHour(10f); return 1;');
    await editor.seconds(2);
    await r(`${canoe} Sky.Instance.driveSea = false; var w = sea.weather; w.windStrength = ${wind}f; w.gusts = 0f; w.windToward = new UnityEngine.Vector2(0f, 1f); sea.weather = w; return 1;`);
    console.log(`B202 the village canoe in play, seated, held at each heading, ${wind > 0 ? `the wind's waves at level ${wind.toFixed(1)}` : "the wind's waves stilled"}: ${await r(`${canoe} ${said}`)}; ${await aboard()}`);
    await editor.seconds(15);
    for (const [name, turn] of [['ahead', 0], ['on the bow', 45], ['abeam', 90], ['on the quarter', 135], ['astern', 180]]) {
      await r(`${canoe} var sw = sea.weather.swellToward; float yaw = UnityEngine.Mathf.Atan2(-sw.x, -sw.y) * UnityEngine.Mathf.Rad2Deg + ${turn}f;
body.constraints = UnityEngine.RigidbodyConstraints.None; body.rotation = UnityEngine.Quaternion.Euler(0f, yaw, 0f); body.angularVelocity = UnityEngine.Vector3.zero; body.linearVelocity = UnityEngine.Vector3.zero;
body.constraints = UnityEngine.RigidbodyConstraints.FreezeRotationY; return 1;`);
      await editor.seconds(8);
      await r(meter);
      await editor.seconds(seconds);
      console.log(`  swell ${name}: ${await r(read)}`);
    }
    await r(unhook);
    await r(`${canoe} body.constraints = UnityEngine.RigidbodyConstraints.None; s.TestLook(() => null); return 1;`);
  }
  console.log('done');
} catch (e) { editor.fail(e); }
finally {
  await editor.stopPlay().catch(() => { });
}
