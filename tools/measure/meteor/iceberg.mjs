#!/usr/bin/env node
// The iceberg charm (X25, docs/design/spells/iceberg.md), checked in the open Editor's Play mode: the ship laid in water deep enough for a berg's keel, a berg cast 150 m off her: it rises in 8 s with its ring, refused within 15 m of her; its size against hers (its waterline's length and width, its top and its keel, drawn, against her length, beam and main mast's truck), its triangles at each level and its colliders; it drifts down the keeper's wind at 2% of it. Then the ship run onto its spur at 3 knots (a scrape: no patch broken) and at 8 knots (one patch broken at the contact, her leak, those standing thrown down, how fast she comes off it); then the iceberg charm off the home shelf: its outline, grey near a boat, gathered by closing the other hand and cast as it is let go once full (X28); then the berg calved early: its pieces part and sink and it is gone. With --film <folder>: stills of the berg beside the ship (from her deck and from above), films of each strike and of the calving, and a contact sheet.
import { mkdirSync, rmSync, readdirSync, copyFileSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/meteor/iceberg.mjs [--film <folder>] [--only size|strike|charm|calve] [--size WxH]
    each check, then "iceberg: as meant" or "iceberg: NOT as meant"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const option = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const [filmWidth, filmHeight] = option('--size', '1280x720').split('x').map(Number);
const filmTo = option('--film', null) ? path.resolve(option('--film', null)) : null;
const only = option('--only', null);
const doing = (part) => !only || only === part;

const r = async (code) => editor.text(await editor.evaluate(code, { timeoutSeconds: 120 }));
const pre = `var inv = System.Globalization.CultureInfo.InvariantCulture; var o = OwnRafts.Instance; var ship = o.ship; var sea = SeaInScene.Handed.InScene; var s = Sailor.Mine; var up = UnityEngine.Vector3.up; var I = Icebergs.Here; var berg = I.Last; var plan = berg != null ? berg.Plan : null; var ps = PatchesShown.Instance;
UnityEngine.Vector3 Focus() => (UnityEngine.Vector3)System.AppDomain.CurrentDomain.GetData("x25.focus");`;
const gameSeconds = async (n) => { const t = Number(await r('return GameClock.Time;')); await editor.until(`return GameClock.Time >= ${t + n}f;`, { seconds: n * 30 + 120, every: 300, what: `${n} s of play` }); };

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };
const stills = [];

function startFilm(name, views) {
  if (!filmTo) return null;
  const dir = path.join(filmTo, `${name}-frames`);
  rmSync(dir, { recursive: true, force: true });
  for (const v of views) mkdirSync(path.join(dir, v.name), { recursive: true });
  const d = dir.replace(/\\/g, '/');
  const cams = views.map((v, i) => `var g${i} = new UnityEngine.GameObject("X25 ${v.name}"); var c${i} = g${i}.AddComponent<UnityEngine.Camera>(); c${i}.CopyFrom(UnityEngine.Camera.main); c${i}.fieldOfView = ${v.fov}f; c${i}.farClipPlane = 20000f; c${i}.targetTexture = new UnityEngine.RenderTexture(${filmWidth}, ${filmHeight}, 24); c${i}.enabled = false;`).join('\n');
  const place = views.map((v, i) => `{ ${v.place} g${i}.transform.SetPositionAndRotation(at, look); c${i}.Render(); UnityEngine.RenderTexture.active = c${i}.targetTexture; tex.ReadPixels(new UnityEngine.Rect(0, 0, ${filmWidth}, ${filmHeight}), 0, 0); tex.Apply(); System.IO.File.WriteAllBytes("${d}/${v.name}/f" + n.ToString("00000") + ".jpg", tex.EncodeToJPG(85)); }`).join('\n');
  return r(`${pre} var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false; var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false;
${cams}
var tex = new UnityEngine.Texture2D(${filmWidth}, ${filmHeight}, UnityEngine.TextureFormat.RGB24, false);
System.AppDomain.CurrentDomain.SetData("x25.film", true); var shot = new System.Collections.Generic.List<int>(); System.AppDomain.CurrentDomain.SetData("x25.frames", shot);
System.Collections.IEnumerator Run() { UnityEngine.Time.captureFramerate = 30; int n = 0; for (int i = 0; i < 3000 && (bool)System.AppDomain.CurrentDomain.GetData("x25.film"); i++) { yield return new UnityEngine.WaitForEndOfFrame(); var focus = Focus(); var b = Icebergs.Instance != null ? Icebergs.Instance.Last : null; var bp = b != null ? b.Place : focus; UnityEngine.Vector3 at; UnityEngine.Quaternion look;
${place}
shot.Add(Icebergs.Instance != null ? Icebergs.Instance.StrikeLines.Count : 0); n++; } UnityEngine.RenderTexture.active = null; UnityEngine.Time.captureFramerate = 0; }
fm.StartCoroutine(Run()); return 1;`);
}

async function stopFilm(name, views) {
  if (!filmTo) return null;
  await r('System.AppDomain.CurrentDomain.SetData("x25.film", false); return 1;');
  await editor.seconds(1);
  await r('UnityEngine.Time.captureFramerate = 0; foreach (var c in UnityEngine.Object.FindObjectsByType<UnityEngine.Camera>(UnityEngine.FindObjectsSortMode.None)) if (c.name.StartsWith("X25 ")) UnityEngine.Object.Destroy(c.gameObject); return 1;');
  const made = [];
  made.strikes = (await r('return string.Join(" ", (System.Collections.Generic.List<int>)System.AppDomain.CurrentDomain.GetData("x25.frames"));')).split(' ').map(Number);
  for (const v of views) {
    const frames = path.join(filmTo, `${name}-frames`, v.name);
    const file = path.join(filmTo, `${name}-${v.name}.mp4`);
    const run = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '30', '-i', `${frames}/f%05d.jpg`, '-vf', 'scale=1280:-2', '-c:v', 'libx264', '-preset', 'slow', '-crf', '28', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', file], { stdio: 'inherit' });
    console.log(`     film ${file}: ${run.status === 0 ? `${readdirSync(frames).length} frames` : 'ffmpeg failed'}`);
    made.push(frames);
  }
  return made;
}

const still = (made, view, seconds, name, fromStrike = true) => {
  if (!made) return;
  const frames = made[view];
  const all = readdirSync(frames).sort();
  const first = fromStrike ? made.strikes.findIndex((b) => b > made.strikes[0]) : 0;
  const at = (first < 0 ? 0 : first) + Math.round(seconds * 30);
  const f = all[Math.min(Math.max(0, at), all.length - 1)];
  const to = path.join(filmTo, 'stills', name);
  copyFileSync(path.join(frames, f), to);
  stills.push(to);
  console.log(`     still ${to} (${seconds.toFixed(2)} s${fromStrike ? ' from the strike' : ''}, frame ${at})`);
};

const shipViews = [
  { name: 'deck', fov: 65, place: 'at = ship.transform.TransformPoint(new UnityEngine.Vector3(0f, ShipPlan.MainDeck + 1.7f, -4f)); look = UnityEngine.Quaternion.LookRotation(bp + up * 8f - at, up);' },
  { name: 'above', fov: 50, place: 'var mid = (ship.transform.position + bp) * 0.5f; var side = UnityEngine.Vector3.Cross(up, bp - ship.transform.position).normalized; at = mid + side * 110f + up * 70f; look = UnityEngine.Quaternion.LookRotation(mid - at, up);' },
];

async function lay(spot) {
  return r(`${pre} ship.Afloat.HeldBy = null; ship.Afloat.ShowTie(null, 0f); var at = ${spot}; at.y = sea.level; var turned = UnityEngine.Quaternion.LookRotation((UnityEngine.Vector3)System.AppDomain.CurrentDomain.GetData("x25.heading"), up); at = ship.Afloat.Floating(SeaInScene.Handed, at); turned = ship.Afloat.Level(SeaInScene.Handed, at, turned); Castaway.Instance.Place(ship, at, turned); ship.Afloat.Stir(); ship.Body.linearVelocity = UnityEngine.Vector3.zero; ship.Body.angularVelocity = UnityEngine.Vector3.zero;
s.Shock.Up(); s.Board(ship, ship.transform.TransformPoint(new UnityEngine.Vector3(0f, ShipPlan.MainDeck, -2f))); s.TestMove(UnityEngine.Vector2.zero); return string.Format(inv, "({0:0.0}, {1:0.0})", at.x, at.z);`);
}

async function strikeAt(knots, name) {
  await r(`${pre} PatchPack.Clear(ps.Set); ship.Bilge.Empty(); return 1;`);
  await editor.seconds(1);
  const off = 30;
  await r(`${pre} var mid = berg.Place; var (sx, sz) = plan.Local(0.0, plan.Spur * (System.Math.Abs(plan.SpurPlace().across) + plan.SpurReach * 0.5 + ${off})); var start = new UnityEngine.Vector3(mid.x + (float)sx, 0f, mid.z + (float)sz); var way = new UnityEngine.Vector3(mid.x - start.x, 0f, mid.z - start.z).normalized; System.AppDomain.CurrentDomain.SetData("x25.heading", way); System.AppDomain.CurrentDomain.SetData("x25.start", start); System.AppDomain.CurrentDomain.SetData("x25.focus", start + way * ${off}f); return 1;`);
  console.log(`     the ship laid ${off} m off the spur's edge, heading for the berg's middle: ${await lay('(UnityEngine.Vector3)System.AppDomain.CurrentDomain.GetData("x25.start")')}`);
  await editor.seconds(3);
  const before = Number(await r(`${pre} return I.StrikeLines.Count.ToString();`));
  const knocks = Number(await r(`${pre} return s.Shock.Knocks.ToString();`));
  const film = startFilm(name, shipViews);
  if (film) await film;
  await r(`${pre} var way = (UnityEngine.Vector3)System.AppDomain.CurrentDomain.GetData("x25.heading"); int strikes = berg.Strikes; float speed = ${knots}f * 0.5144f;
System.Collections.IEnumerator Hold() { for (int i = 0; i < 3000 && berg != null && berg.Strikes == strikes; i++) { var v = ship.Body.linearVelocity; ship.Body.linearVelocity = new UnityEngine.Vector3(way.x * speed, v.y, way.z * speed); ship.Body.angularVelocity = UnityEngine.Vector3.zero; yield return new UnityEngine.WaitForFixedUpdate(); } }
I.StartCoroutine(Hold()); return 1;`);
  await editor.until(`return Icebergs.Instance.StrikeLines.Count > ${before};`, { seconds: 240, every: 300, what: `the ship striking the berg at ${knots} knots` });
  await gameSeconds(4);
  const frames = await stopFilm(name, shipViews);
  const got = await r(`${pre} var l = I.LastStrike; var f = ship.GetComponent<PatchesShown>(); return l.Closing.ToString("0.00", inv) + " " + l.Litres.ToString("0.000", inv) + " " + l.Broken + " " + l.After.ToString("0.00", inv) + " " + Icebergs.Leaking(ship).ToString("0.00", inv) + " " + ps.Set.CountOf(ps.Set.Broken) + " " + s.Shock.Knocks + " " + (ship.transform.InverseTransformPoint(l.At).z).ToString("0.0", inv) + " " + (l.At.y - sea.HeightAt(l.At)).ToString("0.0", inv) + " " + ship.transform.position.y.ToString("0.0", inv);`);
  const [closing, litres, broken, after, holed, brokenAll, knocksNow, alongHer, underSea, shipY] = got.split(' ');
  console.log(`     at ${knots} knots: closing ${closing} m/s, ${litres} L/s, ${broken} patches broken (${brokenAll} on her), her holes leaking ${holed} L/s, contact ${alongHer} m along her and ${underSea} m from the sea, she comes off at ${after} m/s, thrown down ${Number(knocksNow) - knocks}`);
  return { closing: Number(closing), litres: Number(litres), broken: Number(broken), after: Number(after), holed: Number(holed), thrown: Number(knocksNow) - knocks, shipY: Number(shipY), frames };
}

try {
  await take('iceberg');
  if (filmTo) mkdirSync(path.join(filmTo, 'stills'), { recursive: true });
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && OwnRafts.Instance != null && SeaInScene.Handed.InScene != null' });
  await editor.gizmos(false);
  await r('SkyInScene.Handed.InScene.SetHour(13f); var sea = SeaInScene.Handed.InScene; var w = sea.weather; w.windStrength = 2f; w.windToward = new UnityEngine.Vector2(1f, 0f); sea.weather = w; return 1;');
  await editor.seconds(3);
  await r(`${pre} ship.gameObject.SetActive(true); o.ShipForMe(); return 1;`);
  await editor.seconds(2);
  const deep = await r(`${pre} var from = ship.transform.position; for (int d = 600; d <= 3000; d += 300) for (int k = 0; k < 16; k++) { float a = k * UnityEngine.Mathf.PI / 8f; var c = from + new UnityEngine.Vector3(UnityEngine.Mathf.Cos(a), 0f, UnityEngine.Mathf.Sin(a)) * d; bool good = true; for (int j = 0; j < 24 && good; j++) { float b = j * UnityEngine.Mathf.PI / 12f; for (int rr = 0; rr <= 250 && good; rr += 50) good = Icebergs.Depth(c.x + UnityEngine.Mathf.Cos(b) * rr, c.z + UnityEngine.Mathf.Sin(b) * rr) > 60.0; } if (good) { System.AppDomain.CurrentDomain.SetData("x25.open", c); return string.Format(inv, "({0:0}, {1:0}), {2} m off, {3:0} m deep", c.x, c.z, d, Icebergs.Depth(c.x, c.z)); } } return "none";`);
  console.log(`     open water deep enough for a berg's keel: ${deep}`);
  check(deep !== 'none', `open water at least 60 m deep for 250 m round (${deep})`);
  await r(`${pre} System.AppDomain.CurrentDomain.SetData("x25.heading", new UnityEngine.Vector3(1f, 0f, 0f)); return 1;`);
  console.log(`     the ship laid there: ${await lay('(UnityEngine.Vector3)System.AppDomain.CurrentDomain.GetData("x25.open")')}`);
  await editor.seconds(4);

  const refusedNear = await r(`${pre} var aim = ship.transform.position + ship.transform.right * 30f; var p = Icebergs.Planned(ship.transform.position, aim); return Icebergs.Refusal(p) ?? "clear";`);
  check(refusedNear.startsWith('within 15 m of'), `a berg aimed 30 m off her beam is refused (${refusedNear})`);
  const before = Number(await r(`${pre} return I.Refusals + " " + I.Raised;`).then((t) => t.split(' ')[1]));
  await r(`${pre} var aim = ship.transform.position + ship.transform.right * 150f; System.AppDomain.CurrentDomain.SetData("x25.focus", aim); I.Cast(ship.transform.position, aim); return 1;`);
  const rise = filmTo ? startFilm('rise', shipViews) : null;
  if (rise) await rise;
  await gameSeconds(1);
  const rising = await r(`${pre} return I.Raised + " " + (berg.Place.y).ToString("0.0", inv) + " " + plan.Risen(Icebergs.TickNow);`);
  await gameSeconds(9);
  const risen = await r(`${pre} var sea0 = sea.HeightAt(berg.Place); return (berg.Place.y - sea0).ToString("0.00", inv) + " " + plan.Risen(Icebergs.TickNow) + " " + SeaHeightSources.Count;`);
  await gameSeconds(14);
  const riseFrames = await stopFilm('rise', shipViews);
  const [raised, yRising] = rising.split(' ');
  const [overSea, isRisen, sources] = risen.split(' ');
  console.log(`     cast 150 m off her beam: 1 s in, ${raised} raised, its middle ${yRising} m; 10 s in, its middle ${overSea} m from the sea, risen ${isRisen}, ${sources} sources in the sea`);
  check(Number(raised) === before + 1 && Number(yRising) < -5 && isRisen === 'True' && Math.abs(Number(overSea)) < 1.5 && Number(sources) >= 1, `it rises from under the sea in 8 s and sends its ring (1 s: ${yRising} m; 10 s: ${overSea} m off the sea, ${sources} rings)`);
  if (riseFrames) {
    for (const [f, k] of [[0, 'deck'], [1, 'above']]) {
      still(riseFrames, f, 3, `rise-${k}-3s.jpg`, false);
      still(riseFrames, f, 9, `rise-${k}-9s.jpg`, false);
      still(riseFrames, f, 20, `berg-beside-ship-${k}.jpg`, false);
    }
  }

  if (doing('size')) {
    const size = await r(`${pre} float along = 0f, back = 0f, wide = 0f, narrow = 0f, top = -99f, keel = 99f; var mid = berg.Place; var way = new UnityEngine.Vector3((float)plan.WayX, 0f, (float)plan.WayZ); var side = new UnityEngine.Vector3(-way.z, 0f, way.x);
foreach (var mf in berg.GetComponentsInChildren<UnityEngine.MeshFilter>(true)) { if (mf.name != "Whole") continue; foreach (var v in mf.sharedMesh.vertices) { var w = mf.transform.TransformPoint(v) - mid; top = UnityEngine.Mathf.Max(top, w.y); keel = UnityEngine.Mathf.Min(keel, w.y); } }
foreach (var mc in berg.GetComponentsInChildren<UnityEngine.MeshCollider>(true)) { if (mc.sharedMesh.name != "Iceberg lump hull") continue; foreach (var v in mc.sharedMesh.vertices) { var w = mc.transform.TransformPoint(v) - mid; if (w.y < -3f || w.y > 0f) continue; float a = UnityEngine.Vector3.Dot(w, way), c = UnityEngine.Vector3.Dot(w, side); along = UnityEngine.Mathf.Max(along, a); back = UnityEngine.Mathf.Min(back, a); wide = UnityEngine.Mathf.Max(wide, c); narrow = UnityEngine.Mathf.Min(narrow, c); } }
var truck = LightningTargets.HeadOf(ship, 0); float truckOver = truck.y - sea.HeightAt(truck);
int cols = berg.GetComponentsInChildren<UnityEngine.MeshCollider>(true).Length;
return string.Format(inv, "{0:0.0} {1:0.0} {2:0.0} {3:0.0} {4:0.0} {5:0.0} {6:0.0} {7} {8} {9} {10} {11} {12:0.0}", along - back, wide - narrow, top, -keel, ship.design.length, ship.design.beam, truckOver, berg.Triangles(IcebergFacets.Level.Whole), berg.Triangles(IcebergFacets.Level.Plain), berg.Triangles(IcebergFacets.Level.Block), cols, plan.Lumps.Length, (berg.Place - ship.transform.position).magnitude);`);
    const [len, wid, top, keel, shipLen, shipBeam, truck, tw, tp, tb, cols, lumps, apart] = size.split(' ');
    console.log(`     the berg drawn: ${len} m long and ${wid} m across at its waterline, its top ${top} m over its waterline, ${keel} m under it; ${lumps} lumps, ${cols} colliders; ${tw} triangles whole, ${tp} plain, ${tb} block`);
    console.log(`     the ship: ${shipLen} m long, ${shipBeam} m across, her main mast's truck ${truck} m over the sea; the berg ${(Number(len) / Number(shipLen)).toFixed(2)} times her length, ${apart} m off`);
    check(Math.abs(Number(len) / Number(shipLen) - 3) < 0.4 && Number(top) > Number(truck) && Number(top) <= 24.5 && Math.abs(Number(keel) - 42) < 3, `about three times her length (${len} m to her ${shipLen}), its top over her truck (${top} m to ${truck}), 40 m down (${keel} m to its foot)`);
    const levels = await r(`${pre} var cam = UnityEngine.Camera.main.transform; var keep = cam.position; var said = ""; foreach (var d in new[] { 100f, 450f, 1000f }) { cam.position = berg.Place + new UnityEngine.Vector3(d, 10f, 0f); System.Reflection.MethodInfo lu = typeof(IcebergBody).GetMethod("LateUpdate", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); lu.Invoke(berg, null); said += d + ":" + (berg.Showing(IcebergFacets.Level.Whole) ? "whole" : berg.Showing(IcebergFacets.Level.Plain) ? "plain" : "block") + " "; } cam.position = keep; return said.Trim();`);
    check(levels === '100:whole 450:plain 1000:block', `drawn whole within 300 m, plain to 600, a block past that (${levels})`);
    const drift0 = await r(`${pre} var p = plan.At(Icebergs.TickNow, Icebergs.Depth); return p.x.ToString("0.000", inv) + " " + p.z.ToString("0.000", inv) + " " + GameClock.Time.ToString("0.0", inv) + " " + plan.AgroundBy((long)Icebergs.TickNow) + " " + sea.weather.Wind.x.ToString("0.00", inv) + " " + sea.weather.Wind.z.ToString("0.00", inv);`);
    await gameSeconds(30);
    const drift1 = await r(`${pre} var p = plan.At(Icebergs.TickNow, Icebergs.Depth); return p.x.ToString("0.000", inv) + " " + p.z.ToString("0.000", inv) + " " + GameClock.Time.ToString("0.0", inv);`);
    const [x0, z0, t0, ag, wx, wz] = drift0.split(' ').map((v, i) => (i === 3 ? v : Number(v)));
    const [x1, z1, t1] = drift1.split(' ').map(Number);
    const moved = Math.hypot(x1 - x0, z1 - z0), meant = Math.hypot(wx, wz) * 0.02 * (t1 - t0);
    console.log(`     its drift: ${moved.toFixed(2)} m in ${(t1 - t0).toFixed(1)} s down a wind of (${wx}, ${wz}) m/s; 2% of it is ${meant.toFixed(2)} m; aground ${ag}`);
    check(ag === 'False' && Math.abs(moved - meant) < 0.35 + meant * 0.1 && (x1 - x0) * wx + (z1 - z0) * wz > 0, `it drifts down the wind at 2% of it (${moved.toFixed(2)} m to ${meant.toFixed(2)})`);
  }

  if (doing('strike')) {
    const slow = await strikeAt(3, 'strike-3kn');
    const fast = await strikeAt(8, 'strike-8kn');
    check(slow.closing > 1.3 && slow.closing < 1.8 && slow.broken === 0 && slow.holed < 0.2, `at 3 knots (${slow.closing} m/s) a scrape: ${slow.litres} L/s, no patch broken, ${slow.holed} L/s let in, she comes off at ${slow.after} m/s`);
    check(fast.closing > 3.8 && fast.closing < 4.4 && fast.broken === 1 && fast.holed > 3, `at 8 knots (${fast.closing} m/s) one patch broken at the contact (${fast.broken}), her holes leaking ${fast.holed} L/s`);
    check(slow.thrown === 0 && fast.thrown === 1, `a scrape throws nobody down; at 8 knots one standing on her deck is thrown (${slow.thrown}, ${fast.thrown})`);
    const afloat = Math.abs(fast.shipY) < 100;
    console.log(`${afloat ? 'ok  ' : 'KNOWN'} she stays afloat after striking at 8 knots (her middle at ${fast.shipY} m)${afloat ? '' : ' (a known failure, not counted: as she fills the hull\'s sums blow up; waiting on the PC\'s ship fix)'}`);
    check(Math.abs(fast.after - fast.closing * 0.3) < 0.4, `at 8 knots she stops dead and comes off it at ${fast.after.toFixed(2)} m/s (0.3 of her closing speed is ${(fast.closing * 0.3).toFixed(2)})`);
    if (slow.frames) { still(slow.frames, 0, 0, 'strike-3kn-deck.jpg'); still(slow.frames, 1, 0, 'strike-3kn-above.jpg'); }
    if (fast.frames) { still(fast.frames, 0, -0.5, 'strike-8kn-deck-before.jpg'); still(fast.frames, 0, 0.3, 'strike-8kn-deck.jpg'); still(fast.frames, 1, 0, 'strike-8kn-above.jpg'); still(fast.frames, 1, 3, 'strike-8kn-above-after.jpg'); }
  }

  if (doing('charm')) {
    await r(`${pre} var h = CharmHands.Instance; var shelf = h.Home; var at = shelf.transform.TransformPoint(new UnityEngine.Vector3(0f, 0f, -1.1f)); s.Strand(at + up * 0.3f, shelf.transform.eulerAngles.y); return 1;`);
    await editor.seconds(3);
    await r(`${pre} var shelf = CharmHands.Instance.Home; var p = shelf.SlotAt(3); s.TestLook(() => p); s.TestHands(false, true); return 1;`);
    await editor.seconds(1.5);
    const held = await r(`${pre} var c = CharmHands.Held(1); return c != null ? c.Kind : "nothing";`);
    check(held === 'iceberg', `the iceberg's peg gives an iceberg charm (${held})`);
    await r(`${pre} var shelf = CharmHands.Instance.Home; var aim = shelf.transform.position + shelf.transform.forward * -120f; s.TestLook(() => new UnityEngine.Vector3(aim.x, 0f, aim.z)); s.TestHands(false, true); return 1;`);
    await editor.seconds(2);
    const aiming = await r(`${pre} var c = CharmHands.Held(1) as SpellCharm; if (c == null) return "nothing held"; return c.Aiming + " " + (c.Refused ?? "clear").Replace(' ', '_') + " " + (c.AimAt - UnityEngine.Camera.main.transform.position).magnitude.ToString("0", inv);`);
    if (filmTo) { const f = path.join(filmTo, 'stills', 'iceberg-charm-outline.png'); await editor.capture(f); stills.push(f); }
    console.log(`     held and aimed off the home shore: ${aiming}`);
    const raisedBefore = Number(await r(`${pre} return I.Raised.ToString();`));
    await r(`${pre} var c = CharmHands.Held(1) as SpellCharm; float t0 = GameClock.Time; s.TestHands(true, true); UnityEngine.Events.UnityAction hook = null; hook = () => { if ((c != null && c.Stage == CharmCasting.Stage.Full) || GameClock.Time - t0 > CharmCasting.GatherSeconds + 1f) { s.TestHands(false, true); UnityEngine.Application.onBeforeRender -= hook; } }; UnityEngine.Application.onBeforeRender += hook; return 1;`);
    await editor.seconds(2.5);
    const after = await r(`${pre} var c = SpellCharm.Last; return c.Casts + " " + I.Raised + " " + I.Refusals + " " + I.LastRefusal.Replace(' ', '_');`);
    const [casts, raisedNow] = after.split(' ').map(Number);
    const outlined = aiming.startsWith('True');
    check(outlined && ((aiming.includes('clear') && casts === 1 && raisedNow === raisedBefore + 1) || (!aiming.includes('clear') && casts === 0 && raisedNow === raisedBefore)), `held, its outline lies on the sea where it will rise, white or grey (${aiming}); closing the other hand gathers and letting it go once full casts it where it is clear (${after})`);
    await gameSeconds(3);
    await r(`${pre} s.TestHands(false, false); s.TestLook(() => null); return 1;`);
  }

  if (doing('calve')) {
    await r(`${pre} foreach (var b in I.Bergs) if (b != I.Bergs[0]) b.Plan.CalveAt((long)Icebergs.TickNow); var first = I.Bergs[0]; System.AppDomain.CurrentDomain.SetData("x25.focus", first.Place); System.AppDomain.CurrentDomain.SetData("x25.heading", new UnityEngine.Vector3(1f, 0f, 0f)); return 1;`);
    const calveViews = [{ name: 'side', fov: 55, place: 'var f = Focus(); at = f + new UnityEngine.Vector3(170f, 40f, 60f); look = UnityEngine.Quaternion.LookRotation(f - up * 5f - at, up);' }];
    const film = startFilm('calving', calveViews);
    if (film) await film;
    await editor.seconds(0.5);
    const start = await r(`${pre} var b = I.Bergs[0]; b.Plan.CalveAt((long)Icebergs.TickNow + 6); return b.Plan.CalvesAt + " " + b.Plan.GoneAt;`);
    await gameSeconds(35);
    const mid = await r(`${pre} var b = I.Bergs.Count > 0 ? I.Bergs[0] : null; return b == null ? "gone" : b.PiecesFell + " " + b.Plan.SinkShare(Icebergs.TickNow).ToString("0.00", inv);`);
    await gameSeconds(40);
    const end = await r(`${pre} return I.Bergs.Count.ToString();`);
    const frames = await stopFilm('calving', calveViews);
    console.log(`     calved early (ticks ${start}): 35 s on ${mid}; 75 s on ${end} bergs left`);
    check(mid.startsWith('True') && end === '0', `calved, its pieces part and sink, its colliders gone, and in a minute it is gone (${mid}; ${end} left)`);
    if (frames) { still(frames, 0, 1, 'calving-1s.jpg', false); still(frames, 0, 12, 'calving-11s.jpg', false); still(frames, 0, 40, 'calving-sinking.jpg', false); }
  }

  if (filmTo && stills.length) {
    const sheet = path.join(filmTo, 'contact-frames');
    rmSync(sheet, { recursive: true, force: true });
    mkdirSync(sheet, { recursive: true });
    const picks = stills.filter((f) => f.endsWith('.jpg')).slice(0, 16);
    picks.forEach((f, i) => copyFileSync(f, path.join(sheet, `c${String(i).padStart(2, '0')}.jpg`)));
    const made = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-i', `${sheet}/c%02d.jpg`, '-vf', 'scale=640:-2,tile=4x4:padding=4', '-frames:v', '1', path.join(filmTo, 'contact-sheet.jpg')], { stdio: 'inherit' });
    console.log(`     contact sheet ${path.join(filmTo, 'contact-sheet.jpg')}: ${made.status === 0 ? picks.map((p) => path.basename(p)).join(', ') : 'ffmpeg failed'}`);
  }
  const errors = (await editor.gameErrors()).ours.filter((e) => /Iceberg|Charm|Meteor|Patch|NullReference|Shock/.test(e));
  check(errors.length === 0, `no errors from the iceberg${errors.length ? `: ${errors[0]}` : ''}`);
} catch (e) { editor.fail(e); }
finally {
  await editor.evaluate('System.AppDomain.CurrentDomain.SetData("x25.film", false); UnityEngine.Time.captureFramerate = 0; return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
}
console.log(`iceberg: ${ok ? 'as meant' : 'NOT as meant'}`);
process.exit(ok ? 0 : 1);
