#!/usr/bin/env node
// The ship sailed from her wheel (B359), checked in play: Play mode in the open Editor, the ship laid alongside her pier in a fresh wind (level 2 by hand) at 10:00, the player aboard taking her wheel and nothing else. Forward twice (half sail, full sail: her painter cast off, her sails hauled up and trimmed by her crew), then the wheel steered by the tool as a player would, A and D, to a reach across the wind, a tack through it (her crew rowing and her sails in while she heads into it), a run before it, furled with back twice, and a calm (the wind 0 by hand) rowed at half sail; the wheel let go after the run and her heading read (her crew hold it). Once her sails are made she is laid in open water (B365: no island within 3 km, the first such place 3 to 12 km from her pier), so her legs at her speed since B362 (about 16 knots) never reach land. Each leg prints her speed, her sails' set and trim, whether she is rowed, and the things the player touched (1: the wheel). --film <folder>: an MP4 from behind the player (third person) a picture a second of play, and a still of each leg; --look x,y,z the point in her frame the player looks at (0,9,6: her sails); --hands-camera x,y,z films from a camera of its own that far from the middle of the hands at her lines in her frame, looking at them (B363), in place of the player's view.
import { mkdirSync, rmSync, readdirSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/boats/wheel-sail.mjs [--film <folder>] [--leg 60] [--look 0,9,6] [--hands-camera 10,8,-2]
    a line a leg, then "wheel-sail: as meant" or "wheel-sail: NOT as meant"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const filmTo = flag('--film', null);
const leg = Number(flag('--leg', '60'));
const look = flag('--look', '0,9,6').split(',').map(Number);
const handsCamera = flag('--hands-camera', null)?.split(',').map(Number) ?? null;
const openFrom = 3000, openClear = 3000;

const pre = `var s = Sailor.Mine; var sea = SeaInScene.Handed.InScene; var inv = System.Globalization.CultureInfo.InvariantCulture; var ship = OwnRafts.Instance.ship; var dom = System.AppDomain.CurrentDomain;`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`, { timeoutSeconds: 120 }));
const gameSeconds = async (n) => { const t = Number(await ev('return GameClock.Time;')); await editor.until(`return GameClock.Time >= ${t + n}f;`, { seconds: n * 10 + 60, every: 200, what: `${n} s of play` }); };

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };
let filming = false;
const framesDir = filmTo ? path.resolve(filmTo, 'frames') : null;
const picture = async (name) => { if (filmTo) await editor.capture(path.join(path.resolve(filmTo), `${name}.png`)); };
const aim = (off) => ev(`dom.SetData("wheel.off", ${off === null ? 'float.NaN' : `${off}f`}); return 1;`);
const press = async (way, times = 1) => {
  for (let i = 0; i < times; i++) {
    await ev(`dom.SetData("wheel.lever", ${way}f); return 1;`);
    await gameSeconds(0.3);
    await ev('dom.SetData("wheel.lever", 0f); return 1;');
    await gameSeconds(0.4);
  }
};
const state = async () => {
  const r = (await ev(`var v = ship.Body.linearVelocity; v.y = 0f; var wd = sea.weather.Wind; var from = -new UnityEngine.Vector3(wd.x, 0f, wd.z).normalized; var fwd = UnityEngine.Vector3.ProjectOnPlane(ship.transform.forward, UnityEngine.Vector3.up).normalized;
float set = 0f, sheet = 0f; for (int m = 0; m < ship.MastCount; m++) { set += ship.SailOf(m).set / ship.MastCount; sheet += ship.SailOf(m).sheet / ship.MastCount; }
return string.Format(inv, "{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}|{9}", v.magnitude * 1.94384f, UnityEngine.Vector3.SignedAngle(from, fwd, UnityEngine.Vector3.up), set, sheet, ship.Helm.CrewRowing, ship.Helm.SailOrdered, ship.Afloat.TiedTo != null, ship.Helm.Pegged, PegPlan.Heading(ship.transform.forward), s.boat == ship);`)).split('|');
  return { knots: Number(r[0]), off: Number(r[1]), set: Number(r[2]), sheet: Number(r[3]), rowing: r[4] === 'True', order: Number(r[5]), tied: r[6] === 'True', pegged: r[7] === 'True', heading: Number(r[8]), aboard: r[9] === 'True' };
};
const said = (x) => `${x.knots.toFixed(2)} kn, ${Math.abs(x.off).toFixed(0)} degrees off the wind, her sails set ${x.set.toFixed(2)} (sheets ${x.sheet.toFixed(0)} degrees), ${x.rowing ? 'her crew rowing' : 'not rowed'}`;
const sail = async (name, off, seconds) => {
  await aim(off);
  let sum = 0, n = 0, last = null;
  for (let t = 0; t < seconds; t += 5) {
    await gameSeconds(5);
    last = await state();
    if (t >= seconds / 2) { sum += last.knots; n++; }
  }
  console.log(`  ${name}: ${said(last)}; the second half's mean ${(sum / n).toFixed(2)} kn`);
  await picture(name);
  return { ...last, mean: sum / n };
};

const steerer = `
System.Collections.IEnumerator Steer() {
  while (UnityEngine.Application.isPlaying && dom.GetData("wheel.run") is bool run && run) {
    yield return null;
    var me = Sailor.Mine; if (me == null || ship == null) continue;
    float lever = dom.GetData("wheel.lever") is float l ? l : 0f;
    float off = dom.GetData("wheel.off") is float o ? o : float.NaN;
    bool atWheel = me.Holding[0] != null && me.Holding[0].grip == Grip.Tiller;
    if (!atWheel) continue;
    float x = 0f;
    if (!float.IsNaN(off)) {
      var wd = sea.weather.Wind; var from = -new UnityEngine.Vector3(wd.x, 0f, wd.z);
      if (from.sqrMagnitude < 1e-4f) from = UnityEngine.Vector3.forward;
      var want = UnityEngine.Quaternion.Euler(0f, off, 0f) * from.normalized;
      var fwd = UnityEngine.Vector3.ProjectOnPlane(ship.transform.forward, UnityEngine.Vector3.up).normalized;
      float error = UnityEngine.Vector3.SignedAngle(fwd, want, UnityEngine.Vector3.up);
      float rate = ship.Body.angularVelocity.y * UnityEngine.Mathf.Rad2Deg;
      float wanted = Rudder.Most * UnityEngine.Mathf.Clamp(error / 25f - rate / 40f, -1f, 1f);
      x = UnityEngine.Mathf.Clamp((wanted - ship.Rudder.set) / 4f, -1f, 1f);
    }
    me.TestMove(new UnityEngine.Vector2(x, lever));
  }
}`;

try {
  if (filmTo) await take('wheel-sail.mjs');
  await editor.ready();
  await editor.stopPlay().catch(() => { });
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && OwnRafts.Instance != null && Islands.Instance.Ready && Sailor.Mine != null && SkyInScene.Handed.InScene != null' });
  await ev('SkyInScene.Handed.InScene.SetHour(10f); SkyInScene.Handed.InScene.driveSea = false; var w = sea.weather; w.windStrength = 2f; w.gusts = 0f; sea.weather = w; OwnRafts.Instance.LayShip(); return 1;');
  await gameSeconds(3);
  await ev('s.Board(ship); return 1;');
  await gameSeconds(2);
  await ev('for (int m = 0; m < ship.MastCount; m++) ship.SailOf(m).set = 0f; return 1;');
  await ev(`s.TestLook(() => ship.transform.TransformPoint(new UnityEngine.Vector3(${look[0]}f, ${look[1]}f, ${look[2]}f))); return 1;`);
  await gameSeconds(1);
  const touched = [];
  const took = await ev('return s.TestGrab(0, Grip.Tiller) ? "1" : "0";');
  touched.push('the wheel');
  check(took === '1', 'aboard at her pier, the wheel taken');
  const start = await state();
  check(start.tied, `alongside her pier, tied: ${said(start)}`);
  await ev(`dom.SetData("wheel.run", true); dom.SetData("wheel.lever", 0f); dom.SetData("wheel.off", float.NaN); ${steerer} s.StartCoroutine(Steer()); return 1;`);
  if (filmTo) {
    rmSync(framesDir, { recursive: true, force: true });
    mkdirSync(framesDir, { recursive: true });
    const dir = framesDir.replace(/\\/g, '/');
    await ev(`Settings.ThirdPerson = true; var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false; var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.show = false;
${handsCamera ? `var shipLook = ship.GetComponentInChildren<ShipLook>(); var mid = UnityEngine.Vector3.zero; foreach (var h in shipLook.Hands.hands) mid += h.rest / shipLook.Hands.hands.Length; var cg = new UnityEngine.GameObject("Hands camera"); cg.transform.SetParent(shipLook.transform, false); cg.transform.localPosition = mid + new UnityEngine.Vector3(${handsCamera[0]}f, ${handsCamera[1]}f, ${handsCamera[2]}f); cg.transform.LookAt(shipLook.transform.TransformPoint(mid)); var cam = cg.AddComponent<UnityEngine.Camera>(); cam.fieldOfView = 70f; var rt = new UnityEngine.RenderTexture(1280, 720, 24); cam.targetTexture = rt;` : ''}
System.Collections.IEnumerator Run() { UnityEngine.Time.captureFramerate = 15; int i = 0, k = 0; while (UnityEngine.Time.captureFramerate == 15 && i < 12000) { yield return new UnityEngine.WaitForEndOfFrame(); if (k++ % 15 != 0) continue; ${handsCamera ? 'UnityEngine.RenderTexture.active = rt; var tex = new UnityEngine.Texture2D(1280, 720, UnityEngine.TextureFormat.RGB24, false); tex.ReadPixels(new UnityEngine.Rect(0, 0, 1280, 720), 0, 0); tex.Apply(); UnityEngine.RenderTexture.active = null;' : 'var tex = UnityEngine.ScreenCapture.CaptureScreenshotAsTexture();'} System.IO.File.WriteAllBytes("${dir}/f" + i.ToString("00000") + ".jpg", tex.EncodeToJPG(80)); UnityEngine.Object.Destroy(tex); i++; } }
fm.StartCoroutine(Run()); return 1;`);
    filming = true;
  }
  await picture('1-at-the-wheel');
  await press(1, 2);
  await gameSeconds(4);
  const made = await state();
  check(made.order === 2 && !made.tied, `forward twice: ${['furled', 'half sail', 'full sail'][made.order] ?? 'no order'}, ${made.tied ? 'still tied' : 'cast off'}; four seconds on her sails set ${made.set.toFixed(2)}`);
  await picture('2-sail-made');
  await ev('s.TestLetGo(); return 1;');
  await gameSeconds(0.5);
  const open = (await ev(`var near = new System.Collections.Generic.List<IslandPlan>(); var dock = ship.transform.position; int seed = Islands.Instance.seed; UnityEngine.Vector2 found = new UnityEngine.Vector2(float.NaN, 0f);
for (float r = ${openFrom}f; r <= ${openFrom * 4}f && float.IsNaN(found.x); r += 1000f) for (int k = 0; k < 24 && float.IsNaN(found.x); k++) { float a = k * 15f * UnityEngine.Mathf.Deg2Rad; var q = new UnityEngine.Vector2(dock.x + r * UnityEngine.Mathf.Sin(a), dock.z + r * UnityEngine.Mathf.Cos(a)); IslandPlan.Near(seed, q, ${openClear}f, near); if (near.Count == 0) found = q; }
if (float.IsNaN(found.x)) return "none";
var turned = UnityEngine.Quaternion.LookRotation(UnityEngine.Vector3.ProjectOnPlane(ship.transform.forward, UnityEngine.Vector3.up).normalized);
ship.Afloat.Stir(); ship.Afloat.HeldBy = null; var floating = ship.Afloat.Floating(SeaInScene.Handed, new UnityEngine.Vector3(found.x, 0f, found.y));
Castaway.Instance.Place(ship, floating, ship.Afloat.Level(SeaInScene.Handed, floating, turned)); ship.Afloat.LayOnSeaAgain(); if (s.boat != ship) s.Board(ship); ship.SetSails(1f);
return (new UnityEngine.Vector2(ship.transform.position.x, ship.transform.position.z) - found).magnitude < 5f ? string.Format(inv, "{0:0},{1:0}", found.x, found.y) : "not moved";`)).trim();
  await gameSeconds(3);
  await ev('s.TestGrab(0, Grip.Tiller); return 1;');
  await gameSeconds(1);
  const outThere = await state();
  check(/^-?\d+,-?\d+$/.test(open) && outThere.aboard, `laid in open water, no island within ${openClear} m, for her legs at her speed: ${open}, ${outThere.aboard ? 'aboard' : 'NOT aboard'}`);
  const reach = await sail('3-a-reach', 90, leg);
  check(!reach.rowing && reach.set > 0.95 && reach.knots > 3, `a reach across the wind: ${said(reach)}`);
  await aim(20);
  let rowedInTack = false, tackSet = 1;
  for (let t = 0; t < leg * 2.5; t += 2) {
    if (t === 20) await aim(-90);
    await gameSeconds(2);
    const x = await state();
    if (x.rowing) { rowedInTack = true; tackSet = Math.min(tackSet, x.set); }
  }
  const tacked = await state();
  await picture('4-tacked');
  check(rowedInTack && Math.abs(tacked.off + 90) < 25, `tacked through the wind to the other reach: her crew rowed through the wind (her sails in to ${tackSet.toFixed(2)}); now ${said(tacked)} (signed ${tacked.off.toFixed(0)})`);
  const run = await sail('5-a-run', 180, leg);
  check(!run.rowing && run.set > 0.95 && run.knots > 2, `a run before the wind: ${said(run)}`);
  await aim(null);
  await ev('s.TestLetGo(); return 1;');
  await gameSeconds(1);
  const left = await state();
  await gameSeconds(30);
  const after = await state();
  const drift = Math.abs(((after.heading - left.heading + 540) % 360) - 180);
  check(left.pegged && drift < 10, `the wheel let go: her crew ${left.pegged ? 'hold her course' : 'do NOT hold her course'}, ${drift.toFixed(1)} degrees off it 30 s on`);
  await ev('s.TestGrab(0, Grip.Tiller); return 1;');
  await gameSeconds(1);
  await press(-1, 2);
  await gameSeconds(12);
  const furled = await state();
  check(furled.order === 0 && furled.set < 0.05 && !furled.rowing, `back twice: furled, her sails set ${furled.set.toFixed(2)}, ${furled.rowing ? 'rowed' : 'not rowed'}`);
  await picture('6-furled');
  await ev('var w = sea.weather; w.windStrength = 0f; sea.weather = w; return 1;');
  await press(1, 1);
  const calm = await sail('7-a-calm-rowed', 0, leg);
  check(calm.rowing && calm.mean > 1.5, `a calm, forward once (half sail): ${said(calm)}`);
  check(touched.length === 1, `the things the player touched to sail her out and about: ${touched.length} (${touched.join(', ')}); before B359 eight: the painter, three halyards, three sheets and the wheel`);
  const { ours } = await editor.gameErrors();
  check(ours.length === 0, `errors in the console: ${ours.length}${ours.length ? ` (${String(ours[0]).slice(0, 160)})` : ''}`);
} catch (e) {
  editor.fail(e);
  ok = false;
} finally {
  await editor.evaluate('System.AppDomain.CurrentDomain.SetData("wheel.run", false); UnityEngine.Time.captureFramerate = 0; Settings.Load(); if (SkyInScene.Handed.InScene != null) SkyInScene.Handed.InScene.driveSea = true; return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
if (filming) {
  const n = readdirSync(framesDir).filter((f) => f.endsWith('.jpg')).length;
  const out = path.resolve(filmTo, 'wheel-sail.mp4');
  const made = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '10', '-i', `${framesDir}/f%05d.jpg`, '-vf', 'scale=960:-2', '-c:v', 'libx264', '-preset', 'slow', '-crf', '30', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', out], { stdio: 'inherit' });
  if (made.status === 0) rmSync(framesDir, { recursive: true, force: true });
  console.log(made.status === 0 ? `${out}: ${n} frames, a picture a second of play shown ten a second` : `ffmpeg failed; the frames are in ${framesDir}`);
}
console.log(ok ? 'wheel-sail: as meant' : 'wheel-sail: NOT as meant');
process.exit(ok ? 0 : 1);
