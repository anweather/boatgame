#!/usr/bin/env node
// The strokes' sound and the bailing hurried (B225): Play mode in the open Editor, seated at --times n (default 4) with the hurry's own easing off, first rowing the raft off the village, then paddling the village canoe, then bailing it. For each it counts, over --seconds of real time, the strokes drawn (BoatRowing.ShownStroke), the strokes in the live world (Oars.Strokes) and the oars' dip sounds played (Voices' tracked shots, the sound meter held off so none is pruned), and for bailing the bucket's dips as drawn (its low points under the eyes, and the shown bailing clock's turns) against the plain pace's (one each scoop period of real time). Ends "deeds: as meant" when each side dips once to each stroke drawn and the bucket dips at the plain pace within 15%. --as-before keeps the boat's shown strokes and bailing on the live ones each frame (as before B220), to set beside.
import * as editor from '../../lib/editor.mjs';

const usage = `node tools/measure/play/hurried-deeds.mjs [--times 4] [--seconds 12] [--as-before]
    a line for the raft's oars, the canoe's paddles and the canoe's bucket, then "deeds: as meant" or "deeds: NOT as meant"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const times = Number(flag('--times', 4));
const seconds = Number(flag('--seconds', 12));
const asBefore = args.includes('--as-before');
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const pre = 'var s = Sailor.Mine; var inv = System.Globalization.CultureInfo.InvariantCulture; var b = s.boat;';
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));

async function hurried() {
  await ev(`var hurry = UnityEngine.Object.FindAnyObjectByType<Hurrying>(UnityEngine.FindObjectsInactive.Include); if (hurry != null) hurry.enabled = false; if (!Rest.Seated(s.Pose)) s.TestRest(); GameClock.SetMultiplier(${times}f); return 1;`);
  await wait(1500);
}

async function racing() {
  await ev(`var paced = typeof(BoatRowing).GetField("paced", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); UnityEditor.EditorApplication.CallbackFunction f = null;
f = () => { if (!UnityEngine.Application.isPlaying) { UnityEditor.EditorApplication.update -= f; return; } foreach (var boat in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) paced.SetValue(boat.Rowing, false); };
UnityEditor.EditorApplication.update += f; return 1;`);
}

async function measure(what) {
  await ev(`var m = new double[8]; float shownWas = -1f, liveWas = -1f, bailWas = -1f, lowWas = 0f; bool falling = false; int frame = -1; UnityEditor.EditorApplication.CallbackFunction f = null;
if (SoundMeter.Instance != null) SoundMeter.Instance.enabled = false; Voices.Shots.Clear(); Voices.Tracking = true;
f = () => { if (!UnityEngine.Application.isPlaying || s == null || s.boat == null) { UnityEditor.EditorApplication.update -= f; return; } if (UnityEngine.Time.frameCount == frame) return; frame = UnityEngine.Time.frameCount; var bt = s.boat;
  float shown = bt.Rowing.ShownStroke, live = bt.Oars != null ? bt.Oars.Strokes : 0f, bail = UnityEngine.Mathf.Repeat(bt.Rowing.ShownBailClock / bt.Bilge.scoopPeriod, 1f);
  if (shownWas >= 0f && shown < shownWas - 0.5f) m[0] += 1;
  if (liveWas >= 0f) m[1] += UnityEngine.Mathf.Max(0f, live - liveWas);
  if (bailWas >= 0f && bail < bailWas - 0.5f) m[5] += 1;
  shownWas = shown; liveWas = live; bailWas = bail;
  UnityEngine.Transform pail = null; foreach (var h in s.Holding) if (h != null && h.grip == Grip.Bucket) pail = h.transform;
  if (pail != null) { float y = pail.position.y - s.view.transform.position.y; if (falling && y > lowWas + 0.02f) { m[3] += 1; falling = false; lowWas = y; } else if (!falling && y < lowWas - 0.02f) { falling = true; lowWas = y; } else if (falling ? y < lowWas : y > lowWas) lowWas = y; }
  m[2] += UnityEngine.Time.unscaledDeltaTime; m[4] = GameClock.Multiplier; m[6] = bt.Bilge.scoopPeriod; };
System.AppDomain.CurrentDomain.SetData("deeds.m", m); System.AppDomain.CurrentDomain.SetData("deeds.f", f); UnityEditor.EditorApplication.update += f; return 1;`);
  await wait(seconds * 1000);
  const r = (await ev(`var f = (UnityEditor.EditorApplication.CallbackFunction)System.AppDomain.CurrentDomain.GetData("deeds.f"); UnityEditor.EditorApplication.update -= f; Voices.Tracking = false; if (SoundMeter.Instance != null) SoundMeter.Instance.enabled = true; var m = (double[])System.AppDomain.CurrentDomain.GetData("deeds.m"); int dips = 0; foreach (var shot in Voices.Shots) if (shot.clip != null && shot.clip.name.StartsWith("Oar: dip")) dips++; Voices.Shots.Clear();
return string.Format(inv, "{0} {1:0.00} {2:0.00} {3} {4} {5:0.00} {6} {7:0.00}", m[0], m[1], m[2], m[3], dips, m[4], m[5], m[6]);`)).split(' ').map(Number);
  const [drawn, live, real, bucketDips, dips, at, bailCycles, period] = r;
  return { what, drawn, live, real, bucketDips, dips, at, bailCycles, period };
}

let ok = true;
try {
  await editor.ready();
  if (await editor.playing()) await editor.stopPlay();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sailor.Mine != null && Sailor.Mine.boat != null && Village.Instance != null' });
  await ev(`var home = IslandPlan.Home(Village.Instance.seed); var way = new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized; var at = Village.Instance.DockHead + way * 70f; at.y = 0.2f; var turn = UnityEngine.Quaternion.LookRotation(new UnityEngine.Vector3(way.z, 0f, -way.x), UnityEngine.Vector3.up);
b.Afloat.MakeFast(null, 0f); b.Anchor.Stow(); b.Body.position = at; b.Body.rotation = turn; b.transform.SetPositionAndRotation(at, turn); b.Body.linearVelocity = b.Body.angularVelocity = UnityEngine.Vector3.zero; s.Board(b, b.transform.TransformPoint(UnityEngine.Vector3.zero)); return 1;`);
  await hurried();
  if (asBefore) {
    await racing();
    console.log('  as before B220: the shown strokes and bailing kept on the live ones');
  }
  const rows = [];
  const row = async (what, grab, move) => {
    await ev('s.TestLetGo(); s.TestMove(UnityEngine.Vector2.zero); return 1;');
    await wait(500);
    await ev(`${grab} s.TestMove(new UnityEngine.Vector2(0f, ${move}f)); return 1;`);
    await wait(1500);
    rows.push(await measure(what));
  };
  await row('raft oars', 's.TestGrab(0, Grip.Oar); s.TestGrab(1, Grip.Oar);', 1);
  await ev('s.TestLetGo(); s.TestMove(UnityEngine.Vector2.zero); var c = (Boat)CanoeYard.Instance.LaunchNow(); s.Board(c); return 1;');
  await wait(1500);
  await ev('s.TestRest(); return 1;');
  await wait(2500);
  await hurried();
  await row('canoe paddles', 's.TestGrab(0, Grip.Oar); s.TestGrab(1, Grip.Oar);', 1);
  await row('canoe bucket', 's.TestGrab(0, Grip.Bucket);', 1);
  await ev('s.TestLetGo(); s.TestMove(UnityEngine.Vector2.zero); var hurry = UnityEngine.Object.FindAnyObjectByType<Hurrying>(UnityEngine.FindObjectsInactive.Include); if (hurry != null) hurry.enabled = true; GameClock.SetMultiplier(1f); return 1;');
  for (const r of rows) {
    const perReal = (n) => (n / r.real).toFixed(2);
    if (r.what.endsWith('bucket')) {
      const plain = r.real / r.period;
      const good = [r.bucketDips, r.bailCycles].every((n) => Math.abs(n - plain) <= Math.max(1, plain * 0.15));
      ok &&= good;
      console.log(`${r.what}: at ${r.at.toFixed(2)} times over ${r.real.toFixed(1)} s, the bucket dipped ${r.bucketDips} times as drawn (${perReal(r.bucketDips)} a second; the plain pace ${(1 / r.period).toFixed(2)}, the live world ${(r.at / r.period).toFixed(2)}); its shown clock went round ${r.bailCycles} times${good ? '' : ' (NOT at the plain pace)'}`);
    } else {
      const good = r.drawn >= 2 && Math.abs(r.dips / 2 - r.drawn) <= 1;
      ok &&= good;
      console.log(`${r.what}: at ${r.at.toFixed(2)} times over ${r.real.toFixed(1)} s, ${r.drawn} strokes drawn (${perReal(r.drawn)} a second), ${r.live.toFixed(1)} in the live world (${perReal(r.live)}), ${r.dips} dip sounds over the two sides (${(r.dips / 2 / Math.max(1, r.drawn)).toFixed(2)} a side to each stroke drawn)${good ? '' : ' (NOT one to each stroke drawn)'}`);
    }
  }
} catch (e) {
  console.error(e?.message ?? String(e));
  ok = false;
}
console.log(ok ? 'deeds: as meant' : 'deeds: NOT as meant');
process.exit(ok ? 0 : 1);
