#!/usr/bin/env node
// The sea anchor streamed by a hand while the ship lies beam-on in a great storm (B314, as B309's capsize take): Play mode in the open Editor, the storm skip point's sea, the ship laid beam-on, a hand on the anchor's line paying the cone out to its 36 m and the player then at the peg; every quarter second for the first 10 s the line out, the cone over or under the sea, how wet it is, its pull and whether the hand holds, then every 10 s her head off the sea, her deck's tilt, the pull and the water in her; at the end the largest pull and tilt, when, and her head off the sea on average over the last 4 minutes. --minutes n (10), --off d lays her d degrees off head to sea (90, beam-on), --floating lays her afloat on the sea there and level with it (else at the sea's level, as B309 laid her), --upright afloat there but upright, as the core lays her (CoreBoat.Afloat.LayOnSea), --hold-heading her heading held as the core's table holds it (her body's turn about the vertical frozen), --no-cone leaves the cone stowed (she lies beam-on as laid, the same lines), --look-open looks at the cone with the hands open as B309's take did (the hand lets go), --wind w, --gusts g (the storm's own: 1), --swell h,length (the storm's own: 6,260), --core-sea the core's great storm's sea (wind 5.5, no gusts, a 1.29 m swell 101 m long along the wind: QuickRun.Seas), --closely s the quarter-second lines for that many seconds (10), --film <folder> films it (from off her bow for the first 20 s, then from astern).
import { mkdirSync, rmSync, readdirSync, writeFileSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/boats/sea-anchor.mjs [--minutes 10] [--no-cone] [--floating | --upright] [--hold-heading] [--off 90] [--look-open] [--wind w] [--gusts g] [--swell h,length] [--core-sea] [--film <folder>] [--log <file>]
    the first 10 s a line each quarter second, then a line each 10 s, then
    "largest pull ... rolled at most ... off the sea over the last 4 minutes ... lived|OVER" (exit 1 if over)`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const option = (n, d) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : d; };
const minutes = Number(option('--minutes', 10));
const lookOpen = args.includes('--look-open');
const noCone = args.includes('--no-cone');
const floating = args.includes('--floating');
const upright = args.includes('--upright');
const holdHeading = args.includes('--hold-heading');
const offSea = Number(option('--off', 90));
const coreSea = args.includes('--core-sea');
const wind = option('--wind', coreSea ? '5.5' : null);
const gusts = option('--gusts', coreSea ? '0' : null);
const swell = option('--swell', coreSea ? '1.29,101' : null);
const filmTo = option('--film', null);
const logTo = option('--log', null);
const closely = Number(option('--closely', 10));

const r = async (code) => editor.text(await editor.evaluate(code));
const ship = `var inv = System.Globalization.CultureInfo.InvariantCulture; var ship = OwnRafts.Instance.ship; var sea = SeaInScene.Handed.InScene; var s = Sailor.Mine; var up = UnityEngine.Vector3.up;`;
const log = [];
const say = (l) => { console.log(l); log.push(l); };
const gameSeconds = async (n) => { const t = Number(await r('return GameClock.Time;')); await editor.until(`return GameClock.Time >= ${t + n}f;`, { seconds: n * 20 + 120, every: 250, what: `${n} s of play` }); };

let frames = null;
async function film() {
  const out = path.resolve(filmTo);
  mkdirSync(out, { recursive: true });
  frames = path.join(out, 'sea-anchor-frames');
  rmSync(frames, { recursive: true, force: true });
  mkdirSync(frames, { recursive: true });
  const dir = frames.replace(/\\/g, '/');
  await r(`${ship} var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); fm.show = false; var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false;
var main = UnityEngine.Camera.main; var go = new UnityEngine.GameObject("B314 film camera"); var cam = go.AddComponent<UnityEngine.Camera>(); cam.CopyFrom(main); cam.depth = main.depth + 10; cam.farClipPlane = 20000f;
float t0 = GameClock.Time; System.AppDomain.CurrentDomain.SetData("b314.film", true);
System.Collections.IEnumerator Follow() { while (go != null) { var f = ship.transform.forward; f.y = 0f; f.Normalize(); var rt = new UnityEngine.Vector3(f.z, 0f, -f.x); var p = ship.transform.position;
 if (GameClock.Time - t0 < 20f) { var stem = ship.transform.TransformPoint(ship.SeaAnchor.stem); cam.fieldOfView = 50f; go.transform.position = stem + f * 14f + rt * 16f + up * 5f; go.transform.LookAt(stem + f * 5f); }
 else { cam.fieldOfView = 55f; go.transform.position = p - f * 50f + rt * 30f + up * 22f; go.transform.LookAt(p + f * 18f); } yield return null; } }
System.Collections.IEnumerator Run() { UnityEngine.Time.captureFramerate = 30; for (int i = 0; i < 40000 && (bool)System.AppDomain.CurrentDomain.GetData("b314.film"); i++) { int every = GameClock.Time - t0 < 20f ? 2 : 10; for (int k = 1; k < every; k++) yield return null; yield return new UnityEngine.WaitForEndOfFrame(); var tex = UnityEngine.ScreenCapture.CaptureScreenshotAsTexture(); System.IO.File.WriteAllBytes("${dir}/f" + i.ToString("00000") + ".jpg", tex.EncodeToJPG(85)); UnityEngine.Object.Destroy(tex); } UnityEngine.Time.captureFramerate = 0; }
fm.StartCoroutine(Follow()); fm.StartCoroutine(Run()); return 1;`);
}

function mp4() {
  const file = path.join(path.resolve(filmTo), 'sea-anchor-beam-on.mp4');
  const made = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '15', '-i', `${frames}/f%05d.jpg`, '-vf', 'scale=1280:-2', '-c:v', 'libx264', '-preset', 'slow', '-crf', '28', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', file], { stdio: 'inherit' });
  say(made.status === 0 ? `${file}: ${readdirSync(frames).length} frames` : `ffmpeg failed; frames in ${frames}`);
}

let over = false;
try {
  await take('sea-anchor');
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && Castaway.Instance != null && OwnRafts.Instance != null' });
  await r('if (!Castaway.Instance.CanSkip) Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 60, what: 'the skip points open' });
  await r('Castaway.Instance.SkipToStorm(); SkyInScene.Handed.InScene.SetHour(14f); return 1;');
  if (wind) await r(`var sea = SeaInScene.Handed.InScene; var w = sea.weather; w.windStrength = ${Number(wind)}f; sea.weather = w; return 1;`);
  if (gusts) await r(`var sea = SeaInScene.Handed.InScene; var w = sea.weather; w.gusts = ${Number(gusts)}f; sea.weather = w; return 1;`);
  if (swell) { const [h, l] = swell.split(',').map(Number); await r(`var sea = SeaInScene.Handed.InScene; var w = sea.weather; w.swellHeight = ${h}f; w.swellLength = ${l}f; w.swellToward = w.windToward; sea.weather = w; return 1;`); }
  await editor.seconds(3);
  await r(`${ship} ship.gameObject.SetActive(true); OwnRafts.Instance.ShipForMe(); return 1;`);
  await editor.seconds(2);
  await r(`${ship} ship.Afloat.HeldBy = null; ship.Afloat.ShowTie(null, 0f); Boat theRaft = null; foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft && !b.Stowed) theRaft = b;
var wt = sea.weather.windToward; var from0 = -new UnityEngine.Vector3(wt.x, 0f, wt.y).normalized; var across = (UnityEngine.Quaternion.Euler(0f, ${offSea}f, 0f) * from0).normalized; var at = theRaft.transform.position + across * 120f; at.y = sea.level;
var turned = UnityEngine.Quaternion.LookRotation(across, up); ${floating ? 'at = ship.Afloat.Floating(SeaInScene.Handed, at); turned = ship.Afloat.Level(SeaInScene.Handed, at, turned);' : upright ? 'at = ship.Afloat.Floating(SeaInScene.Handed, at);' : ''} Castaway.Instance.Place(ship, at, turned); ship.Afloat.Stir(); ${holdHeading ? 'ship.Body.constraints = UnityEngine.RigidbodyConstraints.FreezeRotationY;' : ''} return 1;`);
  await editor.seconds(2);
  await r(`${ship} s.Board(ship, ship.transform.TransformPoint(ship.Anchor.cleat + new UnityEngine.Vector3(0f, 0f, -1.2f))); return 1;`);
  await editor.seconds(1.5);
  say(await r(`${ship} return string.Format(inv, "the ship laid ${offSea} degrees off head to sea, the wind level {0:0.0}, the sea {1:0.0} m significant; aboard {2}; the water under her {3:0} m; the cone bends on: {4}; the line pulls at her stem {5:0.00} m over her waterline, the post {6:0.00}; gusts {7:0.0}, the swell {8:0.0} m {9:0} m long; her mass {10:0} kg, its middle {11}, her inertia {12} turned {13}", sea.weather.windStrength, sea.Waves.SignificantHeight, s.boat == ship, sea.level - (Islands.Instance != null ? Islands.Instance.HeightAt(new UnityEngine.Vector2(ship.transform.position.x, ship.transform.position.z)) : -999f), ship.Step.BendsOnTheCone(ship.design, ship.transform.TransformPoint(ship.Anchor.cleat)), ship.SeaAnchor.stem.y - BoatStep.WaterlineOf(ship.design), ship.Anchor.cleat.y - BoatStep.WaterlineOf(ship.design), sea.weather.gusts, sea.weather.swellHeight, sea.weather.swellLength, ship.Body.mass, ship.Body.centerOfMass.ToString("0.00"), ship.Body.inertiaTensor.ToString("0"), ship.Body.inertiaTensorRotation.eulerAngles.ToString("0.0"));`));
  if (filmTo) await film();
  await r(`${ship} var rec = new System.Collections.Generic.List<string>(); var most = new float[6]; System.AppDomain.CurrentDomain.SetData("b314.rec", rec); System.AppDomain.CurrentDomain.SetData("b314.most", most);
float t0 = GameClock.Time, next = 0f; most[5] = t0; float letGo = -1f; bool tookIt = false;
int ring = HullPlan.HalfSection * 2 + 1;
UnityEngine.Events.UnityAction hook = () => { if (ship == null) return; float t = GameClock.Time - t0; var a = ship.SeaAnchor; float tilt = UnityEngine.Vector3.Angle(ship.transform.up, up); float bsum = 0f, bmost = 0f; for (int st = 0; st <= HullPlan.Stations; st++) { float x1 = ship.Hull.Water.BreakingOf(st * ring), x2 = ship.Hull.Water.BreakingOf(st * ring + ring - 1); bsum += x1 + x2; bmost = UnityEngine.Mathf.Max(bmost, UnityEngine.Mathf.Max(x1, x2)); } float bmean = bsum / (2f * (HullPlan.Stations + 1)); float osum = 0f; for (int st = 0; st <= HullPlan.Stations; st++) { osum += sea.BreakingAt(ship.Hull.Water.CornerOf(st * ring)) + sea.BreakingAt(ship.Hull.Water.CornerOf(st * ring + ring - 1)); } float omean = osum / (2f * (HullPlan.Stations + 1)); var e0 = ship.Hull.Water.CornerOf(0); var eLast = ship.Hull.Water.CornerOf(ring - 1); var eMid = ship.Hull.Water.CornerOf((HullPlan.Stations / 2) * ring);
 if (a.Pull > most[0]) { most[0] = a.Pull; most[1] = t; } if (tilt > most[2]) { most[2] = tilt; most[3] = t; } if (t >= 60f && tilt > most[4]) most[4] = tilt;
 bool held = s.Holding[0] != null && s.Holding[0].grip == Grip.Anchor; if (held) tookIt = true; if (tookIt && !held && letGo < 0f && t < 10f && a.Out < 35.9f) { letGo = t; rec.Add(string.Format(inv, "  the hand let go of the line at {0:0.00} s", t)); }
 if (t >= next && t < ${closely}.01f) { next += 0.25f; float sh = sea.HeightAt(a.Cone); rec.Add(string.Format(inv, "t {0,5:0.00} s: {1,4:0.0} m out, the cone {2,5:0.0} m {3} the sea, wet {4:0.00}, taut {5}, pull {6,6:0.0} kN; the hand holds {7}, working {8:0.0}; deck tilt {9:0} degrees, water in her {10:0.0} m3, the wind {11:0.0} m/s, rolling {12:0} deg/s, her windage {13:0} kN, the sea under her middle {14:0.0} m over its level, breaking at her gunwale {15:0.000} (most {16:0.00}), the crests {17:0.0} m/s, asked again {18:0.000}, edge 0 at {19} and {20}, mid-station {21}, her middle {22}", t, a.Out, UnityEngine.Mathf.Abs(a.Cone.y - sh), a.Cone.y >= sh ? "over" : "under", a.Wet, a.Taut, a.Pull / 1000f, held, s.Anchoring, tilt, ship.Bilge.Water, sea.WindAt(ship.transform.position).magnitude, UnityEngine.Vector3.Dot(ship.Body.angularVelocity, ship.transform.forward) * UnityEngine.Mathf.Rad2Deg, ship.Step.WindageForce.magnitude / 1000f, sea.HeightAt(ship.transform.position) - sea.level, bmean, bmost, ship.Hull.Water.CrestVelocity.magnitude, omean, ship.transform.InverseTransformPoint(e0).ToString("0.0"), ship.transform.InverseTransformPoint(eLast).ToString("0.0"), ship.transform.InverseTransformPoint(eMid).ToString("0.0"), ship.transform.position.ToString("0"))); } };
System.AppDomain.CurrentDomain.SetData("b314.hook", hook); UnityEngine.Application.onBeforeRender += hook; return 1;`);
  if (!noCone) {
    say(`the hand on the anchor's line: ${await r(`${ship} return s.TestGrab(0, Grip.Anchor).ToString();`)}`);
    await r(`${ship} s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;`);
  } else say('the cone left stowed');
  if (lookOpen) await r(`${ship} s.TestLook(() => ship.Gear.ConeOnLine && ship.SeaAnchor.Out > 1f ? ship.SeaAnchor.Cone : ship.transform.position + ship.transform.forward * 30f); return 1;`);
  const off = `var wt = sea.weather.windToward; var from = -new UnityEngine.Vector3(wt.x, 0f, wt.y).normalized; var f = ship.transform.forward; f.y = 0f; float off = UnityEngine.Vector3.SignedAngle(from, f.normalized, up);`;
  await gameSeconds(Math.max(10.5, closely + 0.5));
  for (const l of (await r('return string.Join("\\n", (System.Collections.Generic.List<string>)System.AppDomain.CurrentDomain.GetData("b314.rec"));')).split('\n')) say(l);
  for (let t = 0; t < 30; t += 2) {
    const o = Number(await r(`${ship} return ship.SeaAnchor.Out.ToString(inv);`));
    if (o >= 35.9 || noCone) break;
    if (lookOpen) await r(`${ship} bool held = s.Holding[0] != null && s.Holding[0].grip == Grip.Anchor; if (!held && s.boat == ship) { s.TestLetGo(); s.TestGrab(0, Grip.Anchor); s.TestMove(new UnityEngine.Vector2(0f, 1f)); } return 1;`);
    await gameSeconds(2);
  }
  say(await r(`${ship} return string.Format(inv, "all out: {0:0.0} m at {1:0} s", ship.SeaAnchor.Out, GameClock.Time - ((float[])System.AppDomain.CurrentDomain.GetData("b314.most"))[5]);`));
  await r(`${ship} s.TestMove(UnityEngine.Vector2.zero); s.TestLetGo(); s.Board(ship, ship.transform.TransformPoint(ShipPlan.Peg + new UnityEngine.Vector3(0.6f, 0f, 0f))); return 1;`);
  let sum = 0, n = 0, most = 0;
  const end = minutes * 60;
  for (;;) {
    await gameSeconds(10);
    const line = await r(`${ship} ${off} var m = (float[])System.AppDomain.CurrentDomain.GetData("b314.most"); float t = GameClock.Time - m[5]; return string.Format(inv, "{0:0.0}|{1:0.0}|t {2,4:0} s: her head {3:0} degrees off the sea, deck tilt {4:0}, the cone {5:0.0} m out, taut {6}, pull {7:0.0} kN, water in her {8:0.0} m3", t, off, t, off, UnityEngine.Vector3.Angle(ship.transform.up, up), ship.SeaAnchor.Out, ship.SeaAnchor.Taut, ship.SeaAnchor.Pull / 1000f, ship.Bilge.Water);`);
    const [t, o, rest] = line.split('|');
    say(rest);
    if (Number(t) >= end - 240) { sum += Math.abs(Number(o)); most = Math.max(most, Math.abs(Number(o))); n++; }
    if (Number(t) >= end) break;
  }
  const fin = await r(`${ship} var m = (float[])System.AppDomain.CurrentDomain.GetData("b314.most"); return string.Format(inv, "largest pull {0:0.0} kN at {1:0} s; deck tilted at most {2:0} degrees at {3:0} s, {4:0} from 60 s on; water in her {5:0.0} m3|{6}", m[0] / 1000f, m[1], m[2], m[3], m[4], ship.Bilge.Water, UnityEngine.Vector3.Angle(ship.transform.up, up) > 90f || m[4] > 90f);`);
  const [said, wasOver] = fin.split('|');
  over = wasOver === 'True';
  say(`${said}; her head off the sea over the last 4 minutes ${(sum / n).toFixed(1)} degrees on average, ${most.toFixed(0)} at most; ${over ? 'OVER' : 'lived'}`);
  if (filmTo) { await r('System.AppDomain.CurrentDomain.SetData("b314.film", false); return 1;'); await editor.seconds(1); await r('UnityEngine.Time.captureFramerate = 0; return 1;'); mp4(); }
  const { ours } = await editor.gameErrors();
  say(`errors of ours in the console: ${ours.length}${ours.length ? ` (${String(ours[0]).slice(0, 200)})` : ''}`);
} catch (e) { editor.fail(e); }
finally {
  await editor.evaluate('var h = (UnityEngine.Events.UnityAction)System.AppDomain.CurrentDomain.GetData("b314.hook"); if (h != null) UnityEngine.Application.onBeforeRender -= h; UnityEngine.Time.captureFramerate = 0; return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
  if (logTo) writeFileSync(logTo, log.join('\n') + '\n');
}
process.exit(over ? 1 : 0);
