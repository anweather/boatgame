#!/usr/bin/env node
// A boat driven from her two places (B369, B371, D52), checked in play for each boat: Play mode in the open Editor, a fresh wind (level 2 by hand) at 10:00, the player aboard the ship at her pier (her wheel), the village canoe launched at the village (her tiller) or the raft off the village (her tiller), taking the helm. Forward held (a second: about half her sail wanted; held on: full sail, cast off, her sails hauled up and trimmed by her crew), out of harbour away from the land for a leg, then laid in open water (no island within 3 km) for a reach across the wind, a tack through it (the canoe put about from her reach with all her way on: her helm hard a-lee at once until the wind is within 10 degrees of her bow, then steered for the other reach; the raft, square-sailed, wears round before the wind instead; the others luffed 20 s first; the wind's least and most angle off her bow say she crossed it, not gybed; stalled head to wind, the player goes to her oar place and she is rowed round, the ship's and the canoe's crew on his stroke, the raft by the player alone, then back to the helm), a run before it, the helm let go (she holds her course), and laid again where her leg out of harbour ended to come in, the wind turned to blow straight out at her (across her way home for the raft, whom one player alone cannot row into a fresh wind): furled with back held at the helm, then to her oar place and rowed in against the wind, steered at where she lay (more than 45 degrees off it, turned on the spot with no stroke), and the nearest she came. The tool holds the helm or the oar place and moves it as a player's keys would (A, D, W, S). Prints the things aboard a player can take (each grip the look finds) before B369 and now, and the places taken (2: the helm and the oar place). --film <folder>: an MP4 from behind the player (third person), a picture a second of play, and a still of each leg, with how much of the view the player's own head and hat take from the drawn camera in each filmed frame and still (P04: `head-<boat>.csv`, the frames and stills over a tenth).
import { mkdirSync, rmSync, readdirSync, existsSync, readFileSync, writeFileSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/boats/helm-sail.mjs --boat ship|canoe|raft [--film <folder>] [--leg 60] [--size WxH] [--film-rate n] [--keep-frames]
    a line a leg, then "helm-sail <boat>: as meant" or "helm-sail <boat>: NOT as meant"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const [filmWidth, filmHeight] = flag('--size', '1280x720').split('x').map(Number);
const filmEvery = Math.max(1, Math.round(15 / Number(flag('--film-rate', '1'))));
const filmTo = flag('--film', null);
const leg = Number(flag('--leg', '60'));
const kind = flag('--boat', 'ship');
if (!['ship', 'canoe', 'raft'].includes(kind)) { console.log(usage); process.exit(2); }
const look = { ship: [0, 9, 6], canoe: [0, 1.6, 12], raft: [0, 1.6, 12] }[kind];
const comeWithin = { ship: 120, canoe: 30, raft: 30 }[kind];
const homeWind = { ship: 0, canoe: 0, raft: 90 }[kind];
const handsCamera = null;
const openFrom = 3000, openClear = 3000;

const pre = `var s = Sailor.Mine; var sea = SeaInScene.Handed.InScene; var inv = System.Globalization.CultureInfo.InvariantCulture; var ship = (Boat)System.AppDomain.CurrentDomain.GetData("helm.boat"); var dom = System.AppDomain.CurrentDomain;`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`, { timeoutSeconds: 120 }));
const gameSeconds = async (n) => { const t = Number(await ev('return GameClock.Time;')); await editor.until(`return GameClock.Time >= ${t + n}f;`, { seconds: n * 10 + 60, every: 200, what: `${n} s of play` }); };

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };
let filming = false;
const framesDir = filmTo ? path.resolve(filmTo, 'frames') : null;
const stills = [];
const picture = async (name) => {
  if (!filmTo) return;
  await editor.capture(path.join(path.resolve(filmTo), `${kind}-${name}.png`));
  const share = Number(await ev(`${headShare} return HeadShare().ToString(inv);`));
  stills.push(share);
  console.log(`  still ${name}: the head and hat ${(share * 100).toFixed(1)}% of the view`);
};
const aim = (off) => ev(`dom.SetData("wheel.off", ${off === null ? 'float.NaN' : `${off}f`}); return 1;`);
const hold = async (way, seconds) => {
  await ev(`dom.SetData("wheel.lever", ${way}f); return 1;`);
  await gameSeconds(seconds);
  await ev('dom.SetData("wheel.lever", 0f); return 1;');
};
const touched = new Set();
const hints = [];
const toOars = async () => {
  await ev('s.TestLetGo(); return 1;');
  await gameSeconds(0.5);
  const took = await ev(`${kind === 'raft' ? 'return s.TestTakeTheOars() ? "1" : "0";' : 'return s.TestGrab(0, Grip.Rowing) ? "1" : "0";'}`);
  await ev('dom.SetData("oars.stroke", 1f); return 1;');
  touched.add('the oar place');
  hints.push(await ev('var h = s.Holding[0] != null ? s.Holding[0] : s.Holding[1]; return (h != null ? (h.SailStillSet ? "set|" : "furled|") + h.Use : "none|") + string.Format(inv, "|{0:0.00}", WheelOrders.MostSet(ship.Step.Sails));'));
  return took === '1';
};
const toHelm = async () => {
  await ev('s.TestLetGo(); return 1;');
  await gameSeconds(0.5);
  const took = await ev('return s.TestGrab(0, Grip.Tiller) ? "1" : "0";');
  touched.add(kind === 'ship' ? 'the wheel' : 'the tiller');
  return took === '1';
};
const state = async () => {
  const r = (await ev(`var v = ship.Body.linearVelocity; v.y = 0f; var wd = sea.weather.Wind; var from = -new UnityEngine.Vector3(wd.x, 0f, wd.z).normalized; var fwd = UnityEngine.Vector3.ProjectOnPlane(ship.transform.forward, UnityEngine.Vector3.up).normalized;
float set = 0f, sheet = 0f; for (int m = 0; m < ship.MastCount; m++) { set += ship.SailOf(m).set / ship.MastCount; sheet += ship.SailOf(m).sheet / ship.MastCount; }
return string.Format(inv, "{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}|{9}|{10}", v.magnitude * 1.94384f, UnityEngine.Vector3.SignedAngle(from, fwd, UnityEngine.Vector3.up), set, sheet, ship.Helm.CrewRowing, ship.Helm.SailOrdered, ship.Afloat.TiedTo != null, ship.Helm.Pegged, PegPlan.Heading(ship.transform.forward), s.boat == ship, s.AtTheOars || s.Holding[0] != null && s.Holding[0].grip == Grip.Rowing);`)).split('|');
  return { knots: Number(r[0]), off: Number(r[1]), set: Number(r[2]), sheet: Number(r[3]), rowing: r[4] === 'True', order: Number(r[5]), tied: r[6] === 'True', pegged: r[7] === 'True', heading: Number(r[8]), aboard: r[9] === 'True', atOars: r[10] === 'True' };
};
const said = (x) => `${x.knots.toFixed(2)} kn, ${Math.abs(x.off).toFixed(0)} degrees off the wind, her sails set ${x.set.toFixed(2)} (sheets ${x.sheet.toFixed(0)} degrees, ${x.order}% wanted), ${x.rowing ? 'her crew rowing' : x.atOars ? 'rowed by the player' : 'not rowed'}`;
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

const headShare = `float HeadShare() { var me = Sailor.Mine; var cam = me.view; var robot = me.Robot; if (robot == null || cam == null || !me.ThirdPersonNow) return -1f; var anim = robot.GetComponentInChildren<UnityEngine.Animator>(); var head = anim != null ? anim.GetBoneTransform(UnityEngine.HumanBodyBones.Head) : null; if (head == null) return 0f;
  var b = new UnityEngine.Bounds(head.position, UnityEngine.Vector3.one * 0.3f); foreach (var r in robot.GetComponentsInChildren<UnityEngine.Renderer>()) if (r.name == "Hat seen" && r.enabled) b.Encapsulate(r.bounds);
  float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue; for (int c = 0; c < 8; c++) { var p = b.center + UnityEngine.Vector3.Scale(b.extents, new UnityEngine.Vector3((c & 1) == 0 ? -1 : 1, (c & 2) == 0 ? -1 : 1, (c & 4) == 0 ? -1 : 1)); var q = ThirdPersonView.Seen(cam, p); if (q.z <= 0.01f) return 1f; x0 = UnityEngine.Mathf.Min(x0, q.x); x1 = UnityEngine.Mathf.Max(x1, q.x); y0 = UnityEngine.Mathf.Min(y0, q.y); y1 = UnityEngine.Mathf.Max(y1, q.y); }
  float w = UnityEngine.Mathf.Clamp(x1, 0, cam.pixelWidth) - UnityEngine.Mathf.Clamp(x0, 0, cam.pixelWidth), h = UnityEngine.Mathf.Clamp(y1, 0, cam.pixelHeight) - UnityEngine.Mathf.Clamp(y0, 0, cam.pixelHeight); return UnityEngine.Mathf.Max(0f, w) * UnityEngine.Mathf.Max(0f, h) / (cam.pixelWidth * (float)cam.pixelHeight); }`;
const steerer = `
System.Collections.IEnumerator Steer() {
  while (UnityEngine.Application.isPlaying && dom.GetData("wheel.run") is bool run && run) {
    yield return null;
    var me = Sailor.Mine; if (me == null || ship == null) continue;
    float lever = dom.GetData("wheel.lever") is float l ? l : 0f;
    float off = dom.GetData("wheel.off") is float o ? o : float.NaN;
    if (dom.GetData("wheel.to") is UnityEngine.Vector2 to) { var wd0 = sea.weather.Wind; var from0 = -new UnityEngine.Vector3(wd0.x, 0f, wd0.z); var toward = new UnityEngine.Vector3(to.x - ship.transform.position.x, 0f, to.y - ship.transform.position.z); off = UnityEngine.Vector3.SignedAngle(from0, toward, UnityEngine.Vector3.up); }
    bool atWheel = me.Holding[0] != null && me.Holding[0].grip == Grip.Tiller;
    bool atOars = me.AtTheOars || me.Holding[0] != null && me.Holding[0].grip == Grip.Rowing;
    if (!atWheel && !atOars) continue;
    if (atOars) lever = dom.GetData("oars.stroke") is float st ? st : 1f;
    float x = 0f;
    if (!float.IsNaN(off)) {
      var wd = sea.weather.Wind; var from = -new UnityEngine.Vector3(wd.x, 0f, wd.z);
      if (from.sqrMagnitude < 1e-4f) from = UnityEngine.Vector3.forward;
      var want = UnityEngine.Quaternion.Euler(0f, off, 0f) * from.normalized;
      var fwd = UnityEngine.Vector3.ProjectOnPlane(ship.transform.forward, UnityEngine.Vector3.up).normalized;
      float error = UnityEngine.Vector3.SignedAngle(fwd, want, UnityEngine.Vector3.up);
      float rate = ship.Body.angularVelocity.y * UnityEngine.Mathf.Rad2Deg;
      float wanted = Rudder.Most * UnityEngine.Mathf.Clamp(error / 25f - rate / 40f, -1f, 1f);
      if (dom.GetData("wheel.alee") is bool alee && alee) {
        float toWind = UnityEngine.Vector3.SignedAngle(fwd, from.normalized, UnityEngine.Vector3.up);
        if (UnityEngine.Mathf.Abs(toWind) < 10f) dom.SetData("wheel.alee", false); else wanted = Rudder.Most * UnityEngine.Mathf.Sign(toWind);
      }
      x = atOars ? UnityEngine.Mathf.Clamp(error / 30f - rate / 30f, -1f, 1f) : UnityEngine.Mathf.Clamp((wanted - ship.Rudder.set) / 4f, -1f, 1f);
      if (atOars && UnityEngine.Mathf.Abs(error) > 45f) lever = 0f;
    }
    me.TestMove(new UnityEngine.Vector2(x, lever));
  }
}`;

try {
  if (filmTo) await take('helm-sail.mjs');
  await editor.ready();
  await editor.stopPlay().catch(() => { });
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && OwnRafts.Instance != null && Islands.Instance.Ready && Sailor.Mine != null && SkyInScene.Handed.InScene != null' });
  const find = {
    ship: 'OwnRafts.Instance.LayShip(); var b = OwnRafts.Instance.ship;',
    canoe: 'var b = (Boat)CanoeYard.Instance.LaunchNow();',
    raft: 'Boat b = null; foreach (var x in Every<Boat>.All) if (x.IsTheRaft) b = x;',
  }[kind];
  const found = editor.text(await editor.evaluate(`SkyInScene.Handed.InScene.SetHour(10f); SkyInScene.Handed.InScene.driveSea = false; var w = SeaInScene.Handed.InScene.weather; w.windStrength = 2f; w.gusts = 0f; SeaInScene.Handed.InScene.weather = w; ${find} System.AppDomain.CurrentDomain.SetData("helm.boat", b); return b != null ? b.name : "none";`, { timeoutSeconds: 120 }));
  if (found.trim() === 'none') throw new Error(`no ${kind} to sail`);
  await gameSeconds(3);
  await ev('s.Board(ship); return 1;');
  await gameSeconds(2);
  await ev('for (int m = 0; m < ship.MastCount; m++) ship.SailOf(m).set = 0f; return 1;');
  const takes = (await ev('var all = new System.Collections.Generic.List<string>(); var mine = new System.Collections.Generic.List<string>(); foreach (var h in ship.Handles) { var n = h.Label + (h.side > 0 && (h.grip == Grip.Sheet || h.grip == Grip.Halyard) ? " " + h.side : ""); all.Add(n); if (WheelOrders.PlayersTake(ship.design, h.grip)) mine.Add(n); } return string.Join(", ", all) + "|" + string.Join(", ", mine) + "|" + ship.name;')).split('|');
  console.log(`  ${takes[2]}: before B369 a player could take ${takes[0]}`);
  console.log(`  ${takes[2]}: now a player can take ${takes[1]}`);
  check(!/sheet|halyard/.test(takes[1]) && /rowing|paddling/.test(takes[1]) && (kind === 'raft' || !/(port|starboard) (oar|paddle)/.test(takes[1])), `no sheet or halyard${kind === 'raft' ? '' : ' or single oar'} is a player's place, and her oar place is (B371)`);
  const home = (await ev('return string.Format(inv, "{0}|{1}", ship.transform.position.x, ship.transform.position.z);')).split('|').map(Number);
  await ev(`s.TestLook(() => ship.transform.TransformPoint(new UnityEngine.Vector3(${look[0]}f, ${look[1]}f, ${look[2]}f))); return 1;`);
  await gameSeconds(1);
  const took = await ev('return s.TestGrab(0, Grip.Tiller) ? "1" : "0";');
  touched.add(kind === 'ship' ? 'the wheel' : 'the tiller');
  check(took === '1', `aboard, the ${kind === 'ship' ? 'wheel' : 'tiller'} taken`);
  const start = await state();
  console.log(`  at the start: ${start.tied ? 'tied' : 'free'}, ${said(start)}`);
  const awayFromLand = Number(await ev(`var near = new System.Collections.Generic.List<IslandPlan>(); var p = new UnityEngine.Vector2(ship.transform.position.x, ship.transform.position.z); IslandPlan.Near(Islands.Instance.seed, p, 3000f, near); var c = p - UnityEngine.Vector2.up; float best = float.MaxValue; foreach (var i in near) { float d = (i.centre - p).magnitude; if (d < best) { best = d; c = i.centre; } } var away = new UnityEngine.Vector3(p.x - c.x, 0f, p.y - c.y); var wd = sea.weather.Wind; var from = -new UnityEngine.Vector3(wd.x, 0f, wd.z); float off = UnityEngine.Vector3.SignedAngle(from, away, UnityEngine.Vector3.up); if (UnityEngine.Mathf.Abs(off) < 70f) off = off < 0f ? -70f : 70f; return off.ToString(inv);`));
  await ev(`dom.SetData("wheel.run", true); dom.SetData("wheel.lever", 0f); dom.SetData("wheel.off", float.NaN); ${steerer} s.StartCoroutine(Steer()); return 1;`);
  if (filmTo) {
    rmSync(framesDir, { recursive: true, force: true });
    mkdirSync(framesDir, { recursive: true });
    const dir = framesDir.replace(/\\/g, '/');
    await ev(`Settings.ThirdPerson = true; var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false; var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.show = false;
${handsCamera ? `var shipLook = ship.GetComponentInChildren<ShipLook>(); var mid = UnityEngine.Vector3.zero; foreach (var h in shipLook.Hands.hands) mid += h.rest / shipLook.Hands.hands.Length; var cg = new UnityEngine.GameObject("Hands camera"); cg.transform.SetParent(shipLook.transform, false); cg.transform.localPosition = mid + new UnityEngine.Vector3(${handsCamera[0]}f, ${handsCamera[1]}f, ${handsCamera[2]}f); cg.transform.LookAt(shipLook.transform.TransformPoint(mid)); var cam = cg.AddComponent<UnityEngine.Camera>(); cam.fieldOfView = 70f; var rt = new UnityEngine.RenderTexture(${filmWidth}, ${filmHeight}, 24); cam.targetTexture = rt;` : ''}
System.Collections.IEnumerator Run() { UnityEngine.Time.captureFramerate = 15; int i = 0, k = 0; while (UnityEngine.Time.captureFramerate == 15 && i < 12000) { yield return new UnityEngine.WaitForEndOfFrame(); if (k++ % ${filmEvery} != 0) continue; ${handsCamera ? `UnityEngine.RenderTexture.active = rt; var tex = new UnityEngine.Texture2D(${filmWidth}, ${filmHeight}, UnityEngine.TextureFormat.RGB24, false); tex.ReadPixels(new UnityEngine.Rect(0, 0, ${filmWidth}, ${filmHeight}), 0, 0); tex.Apply(); UnityEngine.RenderTexture.active = null;` : 'var tex = UnityEngine.ScreenCapture.CaptureScreenshotAsTexture();'} System.IO.File.WriteAllBytes("${dir}/f" + i.ToString("00000") + ".jpg", tex.EncodeToJPG(80)); UnityEngine.Object.Destroy(tex); System.IO.File.AppendAllText("${dir}/head.csv", HeadShare().ToString("0.0000", inv) + System.Environment.NewLine); i++; } }
${headShare}
fm.StartCoroutine(Run()); return 1;`);
    filming = true;
  }
  await picture('1-at-the-wheel');
  const heldFrom = Number(await ev('dom.SetData("wheel.lever", 1f); return GameClock.Time.ToString(inv);'));
  await editor.until(`return GameClock.Time >= ${heldFrom + 0.6}f;`, { seconds: 60, every: 50, what: 'forward held' });
  const [heldTo, wantedThen] = (await ev('return string.Format(inv, "{0}|{1}", GameClock.Time, ship.Helm.SailWanted);')).split('|').map(Number);
  const rate = wantedThen / (heldTo - heldFrom);
  await hold(1, 2.5);
  await gameSeconds(4);
  const made = await state();
  check(made.order >= 99 && !made.tied && rate > 0.3 && rate < 0.7, `forward held: ${(wantedThen * 100).toFixed(0)}% of her sail wanted after ${(heldTo - heldFrom).toFixed(2)} s, ${rate.toFixed(2)} a second; held on, full (${made.order}%), ${made.tied ? 'still tied' : 'free'}; four seconds on her sails set ${made.set.toFixed(2)}`);
  await picture('2-sail-made');
  const outOf = await sail('2b-out-of-harbour', awayFromLand, leg);
  const fromHome = Number(await ev(`return new UnityEngine.Vector2(ship.transform.position.x - ${home[0]}f, ship.transform.position.z - ${home[1]}f).magnitude.ToString(inv);`));
  check(outOf.set > 0.9 && fromHome > 30, `out of harbour, ${awayFromLand.toFixed(0)} degrees off the wind away from the land: ${said(outOf)}, ${fromHome.toFixed(0)} m from where she lay`);
  const outAt = (await ev('return string.Format(inv, "{0}|{1}|{2}", ship.transform.position.x, ship.transform.position.z, ship.transform.eulerAngles.y);')).split('|').map(Number);
  await aim(null);
  await ev('s.TestLetGo(); return 1;');
  await gameSeconds(0.5);
  const open = (await ev(`var near = new System.Collections.Generic.List<IslandPlan>(); var dock = ship.transform.position; int seed = Islands.Instance.seed; UnityEngine.Vector2 found = new UnityEngine.Vector2(float.NaN, 0f);
for (float r = ${openFrom}f; r <= ${openFrom * 4}f && float.IsNaN(found.x); r += 1000f) for (int k = 0; k < 24 && float.IsNaN(found.x); k++) { float a = k * 15f * UnityEngine.Mathf.Deg2Rad; var q = new UnityEngine.Vector2(dock.x + r * UnityEngine.Mathf.Sin(a), dock.z + r * UnityEngine.Mathf.Cos(a)); IslandPlan.Near(seed, q, ${openClear}f, near); if (near.Count == 0) found = q; }
if (float.IsNaN(found.x)) return "none";
var turned = UnityEngine.Quaternion.LookRotation(UnityEngine.Vector3.ProjectOnPlane(ship.transform.forward, UnityEngine.Vector3.up).normalized);
ship.Afloat.Stir(); ship.Afloat.HeldBy = null; var floating = ship.Afloat.Floating(SeaInScene.Handed, new UnityEngine.Vector3(found.x, 0f, found.y));
Castaway.Instance.Place(ship, floating, ship.Afloat.Level(SeaInScene.Handed, floating, turned)); ship.Afloat.LayOnSeaAgain(); if (s.boat != ship) s.Board(ship); 
return (new UnityEngine.Vector2(ship.transform.position.x, ship.transform.position.z) - found).magnitude < 5f ? string.Format(inv, "{0:0},{1:0}", found.x, found.y) : "not moved";`)).trim();
  await gameSeconds(3);
  await ev('s.TestGrab(0, Grip.Tiller); return 1;');
  await gameSeconds(1);
  const outThere = await state();
  check(/^-?\d+,-?\d+$/.test(open) && outThere.aboard, `laid in open water, no island within ${openClear} m, for her legs at her speed: ${open}, ${outThere.aboard ? 'aboard' : 'NOT aboard'}`);
  const reach = await sail('3-a-reach', 90, leg);
  check(!reach.rowing && reach.set > 0.95 && reach.knots > (kind === 'ship' ? 3 : 1), `a reach across the wind: ${said(reach)}`);
  const putAbout = kind === 'canoe' ? 0 : 20;
  if (kind !== 'canoe') await aim(20);
  let rowedInTack = false, inIrons = null, backAt = null, leastOff = 180, mostOff = 0;
  for (let t = 0; t < leg * 2.5; t += 2) {
    if (t === putAbout) await (kind === 'canoe' ? ev('dom.SetData("wheel.alee", true); return 1;') : Promise.resolve());
    if (t === putAbout) await aim(-90);
    await gameSeconds(2);
    const x = await state();
    leastOff = Math.min(leastOff, Math.abs(x.off));
    if (t > putAbout) mostOff = Math.max(mostOff, Math.abs(x.off));
    if (!rowedInTack && t >= 20 && Math.abs(x.off) < 60 && (x.knots < (kind === 'ship' ? 1.5 : 0.8) || t >= 40 && x.off > -5)) {
      inIrons = x;
      rowedInTack = await toOars();
    } else if (rowedInTack && backAt === null && x.off < -60) {
      backAt = x;
      await toHelm();
    }
    if (backAt !== null && Math.abs(x.off + 90) < 20) break;
  }
  if (rowedInTack && backAt === null) await toHelm();
  await gameSeconds(10);
  const tacked = await state();
  await picture('4-tacked');
  const wears = kind === 'raft';
  check(Math.abs(tacked.off + 90) < 25 && (wears || leastOff < 30 && mostOff < 135), `${wears ? 'wore round before the wind to the other reach (a square sail cannot tack' : 'tacked through the wind to the other reach (through the wind, not gybed'}: the wind ${leastOff.toFixed(0)} degrees off her bow at the nearest, ${mostOff.toFixed(0)} at the most once put about)${rowedInTack ? `: head to wind from the helm alone she stalled or would not cross it (${inIrons.knots.toFixed(2)} kn, ${Math.abs(inIrons.off).toFixed(0)} degrees off the wind), the player went to her oar place and ${kind === 'raft' ? 'rowed her' : 'her crew rowed her on his stroke'} round, then back to the helm at ${backAt ? Math.abs(backAt.off).toFixed(0) : '?'} degrees off` : ': under sail alone'}; now ${said(tacked)} (signed ${tacked.off.toFixed(0)})`);
  const run = await sail('5-a-run', 180, leg);
  check(!run.rowing && run.set > 0.95 && run.knots > (kind === 'ship' ? 2 : 0.8), `a run before the wind: ${said(run)}`);
  await aim(null);
  await ev('s.TestLetGo(); return 1;');
  await gameSeconds(1);
  const left = await state();
  await gameSeconds(20);
  const after = await state();
  const drift = Math.abs(((after.heading - left.heading + 540) % 360) - 180);
  check(left.pegged && drift < 15, `the helm let go: she ${left.pegged ? 'holds her course' : 'does NOT hold her course'}, ${drift.toFixed(1)} degrees off it 20 s on`);
  hints.length = 0;
  await toOars();
  await ev('dom.SetData("oars.stroke", 0f); return 1;');
  await gameSeconds(3);
  const atOarsSet = await state();
  console.log(`  to her oar place with her sail set: 3 s on her sails set ${atOarsSet.set.toFixed(2)} (${atOarsSet.order}% wanted)`);
  await ev(`ship.Helm.Peg(false); ship.Afloat.Stir(); var turned = UnityEngine.Quaternion.Euler(0f, ${outAt[2]}f + 180f, 0f); var floating = ship.Afloat.Floating(SeaInScene.Handed, new UnityEngine.Vector3(${outAt[0]}f, 0f, ${outAt[1]}f)); Castaway.Instance.Place(ship, floating, ship.Afloat.Level(SeaInScene.Handed, floating, turned)); ship.Afloat.LayOnSeaAgain(); if (s.boat != ship) s.Board(ship); return 1;`);
  await gameSeconds(2);
  await ev(`var w = sea.weather; var outward = new UnityEngine.Vector2(${outAt[0] - home[0]}f, ${outAt[1] - home[1]}f).normalized; var r = ${homeWind}f * UnityEngine.Mathf.Deg2Rad; w.windToward = new UnityEngine.Vector2(outward.x * UnityEngine.Mathf.Cos(r) - outward.y * UnityEngine.Mathf.Sin(r), outward.x * UnityEngine.Mathf.Sin(r) + outward.y * UnityEngine.Mathf.Cos(r)); sea.weather = w; return 1;`);
  await toHelm();
  await hold(-1, 2.5);
  const furled = await state();
  await ev('ship.Rudder.set = 0f; return 1;');
  await gameSeconds(3);
  const rowedTook = await toOars();
  await ev(`dom.SetData("wheel.to", new UnityEngine.Vector2(${home[0]}f, ${home[1]}f)); return 1;`);
  const dist = async () => Number(await ev(`return new UnityEngine.Vector2(ship.transform.position.x - ${home[0]}f, ship.transform.position.z - ${home[1]}f).magnitude.ToString(inv);`));
  let nearest = await dist(), rowedIn = false, worstOff = 180, speedSum = 0, speedN = 0;
  const laidOut = nearest;
  for (let t = 0; t < leg * 8 && nearest > 12; t += 2) {
    await gameSeconds(2);
    const d = await dist();
    nearest = Math.min(nearest, d);
    const x = await state();
    rowedIn ||= x.rowing || x.atOars;
    worstOff = Math.min(worstOff, Math.abs(x.off));
    speedSum += x.knots;
    speedN++;
  }
  await ev('dom.SetData("oars.stroke", 0f); return 1;');
  const inAt = await state();
  await picture('6-come-in');
  check(furled.order === 0 && rowedTook && rowedIn && nearest < comeWithin, `rowed in ${homeWind ? 'with the wind across her way' : 'against the wind'}: the wind turned to blow ${homeWind ? `across her way home (${homeWind} degrees off straight out: the raft rowed alone into a fresh wind makes too little way, the user's answer)` : 'straight out at her'}, held back at the helm to furl (${furled.order}% wanted), the tiller put amidships, to her oar place (${kind === 'raft' ? 'rowed by the player alone' : 'her crew rowing on his stroke'}), laid ${laidOut.toFixed(0)} m out, the nearest ${nearest.toFixed(0)} m at ${(speedSum / Math.max(1, speedN)).toFixed(2)} kn on the mean, the wind ${worstOff.toFixed(0)} degrees off her bow at its nearest; now ${said(inAt)}`);
  const [setHint, furledHint] = [hints[0] ?? '', hints[hints.length - 1] ?? ''];
  check(hints.length >= 2 && atOarsSet.set > 0.9 && setHint.startsWith('set|') && /still set/.test(setHint) && furledHint.startsWith('furled|') && !/still set/.test(furledHint), `the oar place's hint, taken with her sail set: "${setHint.split('|')[1] ?? ''}"; taken furled (her sails set ${furledHint.split('|')[2] ?? '?'}): "${furledHint.split('|')[1] ?? ''}" (the sail stays the helm's: nothing furls it at the oars, her sails set ${atOarsSet.set.toFixed(2)} 3 s after)`);
  check(touched.size === 2, `the places the player took to sail her out, about and in: ${touched.size} (${[...touched].join(', ')})`);
  const ours = (await editor.gameErrors()).ours.filter((e) => !/^Pipeline: unhandled error serving/.test(String(e)));
  check(ours.length === 0, `errors in the console: ${ours.length}${ours.length ? ` (${String(ours[0]).slice(0, 160)})` : ''}`);
} catch (e) {
  editor.fail(e);
  ok = false;
} finally {
  await editor.evaluate('System.AppDomain.CurrentDomain.SetData("wheel.run", false); System.AppDomain.CurrentDomain.SetData("wheel.to", null); System.AppDomain.CurrentDomain.SetData("wheel.alee", null); System.AppDomain.CurrentDomain.SetData("oars.stroke", null); UnityEngine.Time.captureFramerate = 0; Settings.Load(); if (SkyInScene.Handed.InScene != null) SkyInScene.Handed.InScene.driveSea = true; return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
if (filming) {
  const n = readdirSync(framesDir).filter((f) => f.endsWith('.jpg')).length;
  const out = path.resolve(filmTo, `helm-sail-${kind}.mp4`);
  const made = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '10', '-i', `${framesDir}/f%05d.jpg`, '-vf', 'scale=960:-2', '-c:v', 'libx264', '-preset', 'slow', '-crf', '30', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', out], { stdio: 'inherit' });
  const shares = existsSync(path.join(framesDir, 'head.csv')) ? readFileSync(path.join(framesDir, 'head.csv'), 'utf8').split(/\r?\n/).filter(Boolean).map(Number).filter((x) => x >= 0) : [];
  const big = shares.filter((x) => x > 0.1).length;
  const sorted = [...shares].sort((a, b) => a - b);
  console.log(`  the head and hat from the drawn camera (P04): over a tenth of the view in ${big} of ${shares.length} filmed frames and ${stills.filter((x) => x > 0.1).length} of ${stills.length} stills; the most ${(Math.max(0, ...shares) * 100).toFixed(1)}% (stills ${(Math.max(0, ...stills) * 100).toFixed(1)}%), the median ${((sorted[Math.floor(sorted.length / 2)] ?? 0) * 100).toFixed(1)}%`);
  if (shares.length) writeFileSync(path.resolve(filmTo, `head-${kind}.csv`), shares.join('\n') + '\n');
  if (made.status === 0 && !args.includes('--keep-frames')) rmSync(framesDir, { recursive: true, force: true });
  console.log(made.status === 0 ? `${out}: ${n} frames, a picture a second of play shown ten a second` : `ffmpeg failed; the frames are in ${framesDir}`);
}
console.log(ok ? `helm-sail ${kind}: as meant` : `helm-sail ${kind}: NOT as meant`);
process.exit(ok ? 0 : 1);
