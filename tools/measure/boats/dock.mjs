#!/usr/bin/env node
// A raft at the village dock in a storm (B102), in Play mode in the open Editor: the storm skip point's storm (F8's hurricane sea) forced over the village with the raft tied at the dock on 3 m of line, or laid there untied; frame by frame its tilt and roll, its bow's distance from the post (untied: from where it lay), whether it capsized or the line let go, and whether the player stayed aboard.
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/boats/dock.mjs [minutes, default 6] [--untied] [--times 4] [--line 3]
    the raft made fast to the nearest dock post on --line m of line (or, --untied, laid there free), the player aboard
    with empty hands, and the storm skip point's storm forced over the village for some minutes of game time: the
    greatest tilt and roll, the bow's greatest distance from the post (untied: the raft's from where it lay), the
    highest sea, whether it ever capsized (tipped past 90 deg) or the line let go, and when the player went off it`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? Number(args[i + 1]) : d; };
const wait = (ms) => new Promise((r) => setTimeout(r, ms));
const minutes = Number(args[0] && !args[0].startsWith('--') ? args[0] : 6), times = flag('--times', 4), line = flag('--line', 3);
const untied = args.includes('--untied');
const raft = 'Boat raft = null; foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft) raft = b;';

async function run() {
  await editor.evaluate('Castaway.Instance.SkipToVillage(); return 1;');
  await editor.until('var h = IslandPlan.Home(Islands.Instance.seed); var b = Islands.Instance.BedAt(h.centre); return b.present;', { seconds: 120, what: 'the home island built' });
  await wait(3000);
  const tied = editor.text(await editor.evaluate(`${raft} var inv = System.Globalization.CultureInfo.InvariantCulture;
Bollard best = null; float d = float.MaxValue; var bow = raft.transform.TransformPoint(raft.Gear.PainterCleat);
foreach (var post in Bollard.All) { float e = (post.Top - bow).magnitude; if (e < d) { d = e; best = post; } }
var flat = new UnityEngine.Vector3(bow.x - best.Top.x, 0f, bow.z - best.Top.z);
var shift = new UnityEngine.Vector3(best.Top.x, bow.y, best.Top.z) + flat.normalized * ${line}f - bow;
var p = raft.Body.position + shift; raft.Body.position = p; raft.transform.position = p; raft.Body.linearVelocity = UnityEngine.Vector3.zero; raft.Body.angularVelocity = UnityEngine.Vector3.zero;
raft.Afloat.MakeFast(${untied ? 'null, 0f' : `best, ${line}f`});
if (Sailor.Mine != null) Sailor.Mine.TestTake(null, UnityEngine.Vector2.zero);
return best.Index + " " + (Sailor.Mine != null && Sailor.Mine.boat == raft ? "1" : "0");`)).split(' ');
  await wait(3000);
  await editor.evaluate(`Castaway.Instance.Storm(true); GameClock.SetMultiplier(${times}f);
${raft} Bollard post = Bollard.At(${tied[0]});
var start = raft.Body.position;
var rows = new System.Collections.Generic.List<float[]>();
System.AppDomain.CurrentDomain.SetData("dock.rows", rows);
UnityEditor.EditorApplication.CallbackFunction f = null;
double last = -1.0;
f = () => { if (!UnityEngine.Application.isPlaying || raft == null) { UnityEditor.EditorApplication.update -= f; return; } if (GameClock.Now == last) return; last = GameClock.Now;
  var up = raft.transform.up; var fwd = raft.transform.forward; var side = UnityEngine.Vector3.Cross(UnityEngine.Vector3.up, fwd).normalized;
  float roll = UnityEngine.Mathf.Abs(UnityEngine.Mathf.Asin(UnityEngine.Mathf.Clamp(UnityEngine.Vector3.Dot(up, side), -1f, 1f)) * UnityEngine.Mathf.Rad2Deg);
  float off = raft.Afloat.TiedTo != null ? (raft.Afloat.TiedTo.Top - raft.transform.TransformPoint(raft.Gear.PainterCleat)).magnitude : ${untied ? '(new UnityEngine.Vector2(raft.Body.position.x - start.x, raft.Body.position.z - start.z)).magnitude' : '-1f'};
  rows.Add(new float[] { (float)GameClock.Now, UnityEngine.Vector3.Angle(up, UnityEngine.Vector3.up), roll, off, Sailor.Mine != null && Sailor.Mine.boat == raft ? 1f : 0f, SeaInScene.Handed.InScene.Waves.SignificantHeight, SeaInScene.Handed.InScene.weather.windStrength }); };
System.AppDomain.CurrentDomain.SetData("dock.hook", f);
UnityEditor.EditorApplication.update += f; return 1;`);
  console.log(`the raft ${untied ? `laid untied ${line} m off post ${tied[0]}` : `made fast to post ${tied[0]} on ${line} m of line`}, the sail down, the player ${tied[1] === '1' ? 'aboard, hands empty' : 'NOT aboard'}; the storm skip point's storm forced over the village; the whole game ${times} times as fast`);
  const from = Number(await editor.evaluate('return (float)GameClock.Now;'));
  await editor.until(`return GameClock.Now >= ${from + minutes * 60};`, { seconds: minutes * 60 / times * 3 + 120, every: 2000 });
  const out = editor.text(await editor.evaluate(`var rows = (System.Collections.Generic.List<float[]>)System.AppDomain.CurrentDomain.GetData("dock.rows");
var f = (UnityEditor.EditorApplication.CallbackFunction)System.AppDomain.CurrentDomain.GetData("dock.hook"); UnityEditor.EditorApplication.update -= f; GameClock.SetMultiplier(1f); Castaway.Instance.Storm(false);
var inv = System.Globalization.CultureInfo.InvariantCulture;
float tilt = 0f, roll = 0f, off = 0f, sea = 0f, wind = 0f, offAt = -1f, capsizedAt = -1f, looseAt = -1f; int n = 0;
float t0 = rows[0][0], over15 = 0f, over20 = 0f;
for (int i = 0; i < rows.Count; i++) { var r = rows[i]; float dt = i > 0 ? r[0] - rows[i - 1][0] : 0f;
  tilt = UnityEngine.Mathf.Max(tilt, r[1]); roll = UnityEngine.Mathf.Max(roll, r[2]); off = UnityEngine.Mathf.Max(off, r[3]); sea = UnityEngine.Mathf.Max(sea, r[5]); wind = UnityEngine.Mathf.Max(wind, r[6]); n++;
  if (r[1] > 15f) over15 += dt; if (r[1] > 20f) over20 += dt;
  if (offAt < 0f && r[4] < 0.5f) offAt = r[0] - t0; if (capsizedAt < 0f && r[1] > 90f) capsizedAt = r[0] - t0; if (looseAt < 0f && r[3] < 0f) looseAt = r[0] - t0; }
return string.Join(" ", n, (rows[rows.Count - 1][0] - t0).ToString("0", inv), tilt.ToString("0.0", inv), roll.ToString("0.0", inv), off.ToString("0.00", inv), sea.ToString("0.00", inv), wind.ToString("0.00", inv), offAt.ToString("0", inv), capsizedAt.ToString("0", inv), looseAt.ToString("0", inv), over15.ToString("0.0", inv), over20.ToString("0.0", inv));`)).split(' ');
  const [n, span, tilt, roll, off, sea, wind, offAt, capsizedAt, looseAt, over15, over20] = out;
  console.log(`over ${span} s of game time (${n} frames): the wind up to wind level ${wind}, the sea up to ${sea} m (significant, the open sea's)`);
  console.log(`  tipped to ${tilt} deg at most (${over15} s past 15 deg, ${over20} s past 20), rolled to ${roll} deg at most`);
  console.log(`  ${untied ? `drifted up to ${off} m from where it lay` : `its bow up to ${off} m from the post`}; ${Number(capsizedAt) >= 0 ? `CAPSIZED at ${capsizedAt} s` : 'never capsized'}; ${untied ? 'untied' : Number(looseAt) >= 0 ? `the line LET GO at ${looseAt} s` : 'the line held'}`);
  console.log(`  ${tied[1] !== '1' ? 'no player aboard' : Number(offAt) >= 0 ? `the player off it at ${offAt} s` : 'the player aboard throughout'}`);
}

try {
  await take('dock.mjs');
  await editor.ready();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null' });
  await run();
  await editor.stopPlay();
} catch (e) {
  editor.fail(e);
}
