#!/usr/bin/env node
// The ship holed in play (B375) in the open Editor's Play mode, by the real strikes: laid in open water deep enough for a berg's keel, run onto an iceberg's spur at 8 knots, then a bolt down her soaked main mast, then a meteor onto her deck mid-deck and one near her rail (tearing her deck, and her side over the rail), each with what it broke, charred and lit, her leak and that she stays afloat; after each, stills of what it broke from her deck, from alongside at 5 m and from 30 m. Then a stormy sea over a hole above her waterline (one patch broken by hand, as no strike breaks one there) filmed, the sea coming in as each crest covers it; and a contact sheet.
import { mkdirSync, rmSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/boats/hull-holes.mjs <folder> [--only iceberg,bolt,meteor,storm] [--film-seconds 6] [--size WxH]
    stills of each strike's harm and the storm's film into <folder>, then <folder>/contact-sheet.jpg`;
const args = process.argv.slice(2);
if (!args[0] || args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(args[0] ? 0 : 1); }
const option = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const [filmWidth, filmHeight] = option('--size', '1280x720').split('x').map(Number);
const folder = path.resolve(args[0]);
const only = option('--only', 'iceberg,bolt,meteor,storm').split(',');
const filmSeconds = Number(option('--film-seconds', '6'));

const r = async (code) => editor.text(await editor.evaluate(code, { timeoutSeconds: 180 }));
const pre = `var inv = System.Globalization.CultureInfo.InvariantCulture; var o = OwnRafts.Instance; var ship = o.ship; var sea = SeaInScene.Handed.InScene; var s = Sailor.Mine; var up = UnityEngine.Vector3.up; var ps = ship.GetComponent<PatchesShown>(); var d = System.AppDomain.CurrentDomain; var I = Icebergs.Here; var L = Lightnings.Here; var M = Meteors.Here;
UnityEngine.Vector3 Focus() => ship.transform.TransformPoint((UnityEngine.Vector3)d.GetData("b375.focus")); UnityEngine.Vector3 Out() => ship.transform.right * (((UnityEngine.Vector3)d.GetData("b375.focus")).x < 0f ? -1f : 1f);`;
const gameSeconds = async (n) => { const t = Number(await r('return GameClock.Time;')); await editor.until(`return GameClock.Time >= ${t + n}f;`, { seconds: n * 30 + 120, every: 300, what: `${n} s of play` }); };
let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };

const hullViews = {
  deck: 'var h = Focus(); var f = (UnityEngine.Vector3)d.GetData("b375.focus"); at = ship.transform.TransformPoint(new UnityEngine.Vector3(System.Math.Sign(f.x) * (ship.design.beam * 0.5f + 1.3f), ShipPlan.MainDeck + 1.4f, f.z + 1.6f)); look = UnityEngine.Quaternion.LookRotation(h - at, up); fov = 50f;',
  near: 'var h = Focus(); at = h + Out() * 5f + up * 0.8f; look = UnityEngine.Quaternion.LookRotation(h - at, up); fov = 50f;',
  far: 'var h = Focus(); at = h + Out() * 30f + up * 4f; look = UnityEngine.Quaternion.LookRotation(h + up * 2f - at, up); fov = 45f;',
};
const highViews = {
  deck: 'var h = Focus(); at = ship.transform.TransformPoint(new UnityEngine.Vector3(-2f, ShipPlan.MainDeck + 1.7f, ((UnityEngine.Vector3)d.GetData("b375.focus")).z - 6f)); look = UnityEngine.Quaternion.LookRotation(h - at, up); fov = 60f;',
  near: 'var h = Focus(); at = h + ship.transform.right * 5f - up * 0.5f; look = UnityEngine.Quaternion.LookRotation(h - at, up); fov = 60f;',
  far: 'var h = Focus(); at = ship.transform.position + ship.transform.right * 30f + up * 4f; look = UnityEngine.Quaternion.LookRotation(h - up * 3f - at, up); fov = 50f;',
};

const shoot = (views, view, file) => r(`${pre} var g = new UnityEngine.GameObject("B375 camera"); var c = g.AddComponent<UnityEngine.Camera>(); c.CopyFrom(UnityEngine.Camera.main); c.farClipPlane = 20000f; var rt = new UnityEngine.RenderTexture(${filmWidth}, ${filmHeight}, 24); c.targetTexture = rt; UnityEngine.Vector3 at; UnityEngine.Quaternion look; float fov;
${views[view]} c.fieldOfView = fov; g.transform.SetPositionAndRotation(at, look); c.Render(); UnityEngine.RenderTexture.active = rt; var tex = new UnityEngine.Texture2D(${filmWidth}, ${filmHeight}, UnityEngine.TextureFormat.RGB24, false); tex.ReadPixels(new UnityEngine.Rect(0, 0, ${filmWidth}, ${filmHeight}), 0, 0); tex.Apply(); System.IO.File.WriteAllBytes("${file.replace(/\\/g, '/')}", tex.EncodeToJPG(85)); UnityEngine.RenderTexture.active = null; c.targetTexture = null; UnityEngine.Object.Destroy(rt); UnityEngine.Object.Destroy(g); return 1;`);

async function stills(name, views) {
  for (const v of ['deck', 'near', 'far']) await shoot(views, v, path.join(folder, `${name}-${v}.jpg`));
  console.log(`     stills ${name}-deck/near/far.jpg`);
}

const brokenMiddle = (which) => r(`${pre} var set = ps.Set; var sum = UnityEngine.Vector3.zero; int n = 0; for (int i = 0; i < set.Count; i++) if (set.Broken(i) && (${which})) { sum += set.PlaceOf(i); n++; } if (n > 0) d.SetData("b375.focus", sum / n); return n.ToString();`);

async function lay(spot, heading) {
  return r(`${pre} ship.Afloat.HeldBy = null; ship.Afloat.ShowTie(null, 0f); var at = ${spot}; at.y = sea.level; var turned = UnityEngine.Quaternion.LookRotation(${heading}, up); at = ship.Afloat.Floating(SeaInScene.Handed, at); turned = ship.Afloat.Level(SeaInScene.Handed, at, turned); Castaway.Instance.Place(ship, at, turned); ship.Afloat.Stir(); ship.Body.linearVelocity = UnityEngine.Vector3.zero; ship.Body.angularVelocity = UnityEngine.Vector3.zero;
s.Shock.Up(); s.Board(ship, ship.transform.TransformPoint(new UnityEngine.Vector3(0f, ShipPlan.MainDeck, -6f))); s.TestMove(UnityEngine.Vector2.zero); return string.Format(inv, "({0:0.0}, {1:0.0})", at.x, at.z);`);
}

const clear = () => r(`${pre} ps.DouseAll(); PatchPack.Clear(ps.Set); ship.Bilge.Empty(); ship.SailOf(0).MendMast(); return 1;`);

async function iceberg() {
  await r(`${pre} var aim = ship.transform.position + ship.transform.right * 150f; I.Cast(ship.transform.position, aim); return 1;`);
  await gameSeconds(12);
  const berg = await r(`${pre} return I.Last != null ? "risen" : "none";`);
  check(berg === 'risen', `a berg risen 150 m off her beam (${berg})`);
  const off = 30;
  await r(`${pre} var berg = I.Last; var plan = berg.Plan; var mid = berg.Place; var (sx, sz) = plan.Local(0.0, plan.Spur * (System.Math.Abs(plan.SpurPlace().across) + plan.SpurReach * 0.5 + ${off})); var start = new UnityEngine.Vector3(mid.x + (float)sx, 0f, mid.z + (float)sz); var way = new UnityEngine.Vector3(mid.x - start.x, 0f, mid.z - start.z).normalized; d.SetData("b375.heading", way); d.SetData("b375.start", start); return 1;`);
  console.log(`     the ship laid ${off} m off the spur: ${await lay('(UnityEngine.Vector3)d.GetData("b375.start")', '(UnityEngine.Vector3)d.GetData("b375.heading")')}`);
  await editor.seconds(3);
  await clear();
  const before = Number(await r(`${pre} return I.StrikeLines.Count.ToString();`));
  await r(`${pre} var berg = I.Last; var way = (UnityEngine.Vector3)d.GetData("b375.heading"); int strikes = berg.Strikes; float speed = 8f * 0.5144f;
System.Collections.IEnumerator Hold() { for (int i = 0; i < 3000 && berg != null && berg.Strikes == strikes; i++) { var v = ship.Body.linearVelocity; ship.Body.linearVelocity = new UnityEngine.Vector3(way.x * speed, v.y, way.z * speed); ship.Body.angularVelocity = UnityEngine.Vector3.zero; yield return new UnityEngine.WaitForFixedUpdate(); } }
I.StartCoroutine(Hold()); return 1;`);
  await editor.until(`return Icebergs.Instance.StrikeLines.Count > ${before};`, { seconds: 240, every: 300, what: 'the ship striking the berg at 8 knots' });
  await gameSeconds(4);
  const n = await brokenMiddle('BoatPatches.RoleOf(set.SkinOf(i)).part == BoatPatches.Part.Hull');
  const leak = await r(`${pre} var l = I.LastStrike; var f = (UnityEngine.Vector3)d.GetData("b375.focus"); var w = ship.transform.TransformPoint(f); var sp = ship.transform.Find("Ship's splinters"); return string.Format(inv, "closing {0:0.00} m/s, {1} hull patches broken at ({2:0.00}, {3:0.00}, {4:0.00}), {5:0.00} m from the sea, leaking {6:0.00} L/s, {7} splinters", l.Closing, ${n}, f.x, f.y, f.z, w.y - sea.HeightAt(w), ps.LeakLitres, sp != null ? sp.childCount : 0);`);
  console.log(`     at 8 knots: ${leak}`);
  check(Number(n) >= 1, `the berg at 8 knots breaks her hull (${n} patches)`);
  if (Number(n) >= 1) await stills('iceberg-8kn', hullViews);
}

async function bolt() {
  await clear();
  await r(`${pre} var mast = MastLightning.MastSkin(ps.Set, 0); for (int i = mast.first; i < mast.End; i++) ps.Set.Wet(i, Wetness.Soaked); return 1;`);
  await editor.seconds(1);
  const before = Number(await r(`${pre} return L.Bolts.Count.ToString();`));
  await r(`${pre} var aim = ship.transform.TransformPoint(new UnityEngine.Vector3(12f, 0f, ShipPlan.MainMast.z + 4f)); L.Cast(ship.transform.position - ship.transform.right * 120f, new UnityEngine.Vector3(aim.x, 0f, aim.z)); return 1;`);
  await editor.until(`return Lightnings.Instance.Bolts.Count > ${before};`, { seconds: 120, every: 200, what: 'the bolt' });
  await gameSeconds(6);
  const all = await r(`${pre} return ps.Set.CountOf(ps.Set.Broken).ToString();`);
  const hull = await brokenMiddle('BoatPatches.RoleOf(set.SkinOf(i)).part == BoatPatches.Part.Hull');
  if (Number(hull) === 0) await brokenMiddle('true');
  console.log(`     the bolt down her soaked main mast: ${all} patches burst, ${hull} of them her hull's`);
  check(Number(all) > 0, `the bolt bursts her soaked mast (${all} patches)`);
  await stills('bolt', Number(hull) > 0 ? hullViews : highViews);
}

async function meteor(name, x) {
  await clear();
  await gameSeconds(2);
  await r(`${pre} var local = new UnityEngine.Vector3((float)(${x}), 0f, 3f); var aim = ship.transform.TransformPoint(local); d.SetData("b375.focus", new UnityEngine.Vector3((float)(${x}), ShipPlan.MainDeck, 3f)); d.SetData("b375.meteors", M.Strikes.Count); d.SetData("b375.rideY", ship.transform.position.y); M.Cast(ship.transform.position - ship.transform.right * 60f, new UnityEngine.Vector3(aim.x, 0f, aim.z)); return 1;`);
  await editor.until('return Meteors.Instance.Strikes.Count > (int)System.AppDomain.CurrentDomain.GetData("b375.meteors");', { seconds: 180, every: 300, what: 'the meteor landing' });
  const torn = await r(`${pre} var st = M.LastStrike; var b = st.Boats.Count > 0 ? st.Boats[0] : null; return st.On + " " + (b != null ? b.Torn.Count + " " + b.Heat.Count : "0 0");`);
  await gameSeconds(5);
  const harm = await r(`${pre} var set = ps.Set; int hullBroken = 0, deckBroken = 0; for (int i = 0; i < set.Count; i++) { if (!set.Broken(i)) continue; if (BoatPatches.RoleOf(set.SkinOf(i)).part == BoatPatches.Part.Hull) hullBroken++; else deckBroken++; } return deckBroken + " " + hullBroken + " " + ps.Burning + " " + set.CountOf(set.Scorched) + " " + set.CountOf(set.Smokes) + " " + string.Format(inv, "{0:0.00} {1}", ps.LeakLitres, ps.Leaks);`);
  const [deck, hullN, burning, scorched, smoking, leak, leaks] = harm.split(' ');
  const hull = await brokenMiddle(Number(hullN) > 0 ? 'BoatPatches.RoleOf(set.SkinOf(i)).part == BoatPatches.Part.Hull' : 'true');
  console.log(`     the meteor ${name} (${x === 0 ? 'on her middle line' : '0.4 m inside her rail'}): landed on ${torn.split(' ')[0]}, ${torn.split(' ')[1]} torn and ${torn.split(' ')[2]} heated by the strike; 5 s on ${deck} deck and ${hullN} hull patches broken, ${burning} burning, ${scorched} scorched, ${smoking} smoking; leaking ${leak} L/s from ${leaks} holes`);
  check(Number(deck) > 0, `the meteor ${name} tears her deck (${deck} patches)`);
  check(name !== 'near the rail' || Number(hullN) > 0, `near the rail it tears her side too (${hullN} hull patches)`);
  await stills(name === 'near the rail' ? 'meteor-rail' : 'meteor-mid', Number(hullN) > 0 ? hullViews : highViews);
  await gameSeconds(20);
  const afloat = await r(`${pre} var b = ship.Bilge; return string.Format(inv, "{0:0.00} m3 in her bilge of {1:0.0} ({2:0}%), {3}, leaking {4:0.00} L/s; she rides {5:+0.00;-0.00} m from before", b.Water, b.Hold, b.Fill * 100f, b.Swamped ? "swamped" : "afloat", ps.LeakLitres, ship.transform.position.y - (float)d.GetData("b375.rideY"));`);
  console.log(`     25 s after the meteor ${name}: ${afloat}`);
  check(!afloat.includes('swamped'), `she stays afloat after the meteor ${name}`);
}

async function storm() {
  await clear();
  await r(`${pre} var w = sea.weather; w.windStrength = 12f; sea.weather = w; return 1;`);
  await gameSeconds(20);
  const at = await r(`${pre} var mid = ship.transform.TransformPoint(new UnityEngine.Vector3(0f, 0f, 1.5f)); float wl = ship.transform.InverseTransformPoint(new UnityEngine.Vector3(mid.x, sea.HeightAt(mid), mid.z)).y; var set = ps.Set; int best = -1; float bd = float.MaxValue; foreach (var sk in set.Skins) { if (BoatPatches.RoleOf(sk).part != BoatPatches.Part.Hull || !sk.name.EndsWith(BoatPatches.StarboardSide)) continue; for (int i = sk.first; i < sk.End; i++) { var q = set.PlaceOf(i); float dd = (q.y - wl - 0.45f) * (q.y - wl - 0.45f) + (q.z - 1.5f) * (q.z - 1.5f); if (dd < bd) { bd = dd; best = i; } } } set.Break(best); d.SetData("b375.focus", set.PlaceOf(best)); return string.Format(inv, "{0:0.00} m over her waterline, the wind {1:0.0}", set.PlaceOf(best).y - wl, sea.weather.windStrength);`);
  console.log(`     one hull patch broken by hand ${at}`);
  await gameSeconds(2);
  const dir = path.join(folder, 'storm-frames');
  rmSync(dir, { recursive: true, force: true });
  mkdirSync(dir, { recursive: true });
  const frames = Math.round(filmSeconds * 30);
  await r(`${pre} var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); var g = new UnityEngine.GameObject("B375 film"); var c = g.AddComponent<UnityEngine.Camera>(); c.CopyFrom(UnityEngine.Camera.main); c.enabled = false; c.farClipPlane = 20000f; c.targetTexture = new UnityEngine.RenderTexture(${filmWidth}, ${filmHeight}, 24); var tex = new UnityEngine.Texture2D(${filmWidth}, ${filmHeight}, UnityEngine.TextureFormat.RGB24, false); d.SetData("b375.filmed", 0); d.SetData("b375.under", 0);
System.Collections.IEnumerator Run() { UnityEngine.Time.captureFramerate = 30; int under = 0; for (int n = 0; n < ${frames}; n++) { yield return new UnityEngine.WaitForEndOfFrame(); var h = Focus(); var at = h + Out() * 4f + up * 1.2f - ship.transform.forward * 0.8f; c.fieldOfView = 50f; g.transform.SetPositionAndRotation(at, UnityEngine.Quaternion.LookRotation(h - up * 0.2f - at, up)); c.Render(); UnityEngine.RenderTexture.active = c.targetTexture; tex.ReadPixels(new UnityEngine.Rect(0, 0, ${filmWidth}, ${filmHeight}), 0, 0); tex.Apply(); System.IO.File.WriteAllBytes("${dir.replace(/\\/g, '/')}/f" + n.ToString("00000") + ".jpg", tex.EncodeToJPG(85)); if (ps.Leaks > 0) under++; d.SetData("b375.under", under); d.SetData("b375.filmed", n + 1); } UnityEngine.RenderTexture.active = null; UnityEngine.Time.captureFramerate = 0; UnityEngine.Object.Destroy(g); }
fm.StartCoroutine(Run()); return 1;`);
  await editor.until(`return (int)System.AppDomain.CurrentDomain.GetData("b375.filmed") >= ${frames};`, { seconds: 900, every: 500, what: 'the storm film' });
  const under = Number(await r('return System.AppDomain.CurrentDomain.GetData("b375.under").ToString();'));
  const file = path.join(folder, 'storm-crest-over-hole.mp4');
  const run = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '30', '-i', `${dir}/f%05d.jpg`, '-c:v', 'libx264', '-preset', 'slow', '-crf', '28', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', file], { stdio: 'inherit' });
  spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-i', `${dir}/f%05d.jpg`, '-vf', `select=eq(n\\,${Math.round(frames / 2)})`, '-frames:v', '1', path.join(folder, 'storm-still.jpg')]);
  rmSync(dir, { recursive: true, force: true });
  console.log(`     film ${file}: ${run.status === 0 ? 'made' : 'ffmpeg failed'}; the hole under a crest in ${under} of ${frames} frames`);
  check(under > 0 && under < frames, `a crest covers the hole over her waterline now and then (${under} of ${frames} frames)`);
}

function sheet() {
  const py = `
import sys, os
from PIL import Image, ImageDraw, ImageFont
folder = sys.argv[1]
rows = [r for r in ['iceberg-8kn', 'bolt', 'meteor', 'meteor-mid', 'meteor-rail'] if os.path.exists(os.path.join(folder, r + '-near.jpg'))]
w, h, label = 480, 270, 150
extra = 1 if os.path.exists(os.path.join(folder, 'storm-still.jpg')) else 0
out = Image.new('RGB', (label + 3 * w, (len(rows) + extra) * h + 30), (24, 24, 24))
d = ImageDraw.Draw(out)
try: font = ImageFont.truetype('/System/Library/Fonts/Helvetica.ttc', 24); small = ImageFont.truetype('/System/Library/Fonts/Helvetica.ttc', 18)
except Exception: font = small = ImageFont.load_default()
for c, v in enumerate(['from the deck', 'alongside 5 m', 'alongside 30 m']): d.text((label + c * w + 10, 5), v, fill=(220, 220, 220), font=small)
for r, name in enumerate(rows):
    d.text((12, 30 + r * h + h // 2 - 15), name, fill=(240, 240, 240), font=font)
    for c, v in enumerate(['deck', 'near', 'far']):
        out.paste(Image.open(os.path.join(folder, '%s-%s.jpg' % (name, v))).resize((w, h)), (label + c * w, 30 + r * h))
if extra:
    d.text((12, 30 + len(rows) * h + h // 2 - 15), 'storm', fill=(240, 240, 240), font=font)
    out.paste(Image.open(os.path.join(folder, 'storm-still.jpg')).resize((w, h)), (label, 30 + len(rows) * h))
out.save(os.path.join(folder, 'contact-sheet.jpg'), quality=85)
`;
  spawnSync('python3', ['-I', '-c', py, folder], { stdio: 'inherit' });
  console.log(`     sheet ${path.join(folder, 'contact-sheet.jpg')}`);
}

try {
  await take('hull-holes');
  mkdirSync(folder, { recursive: true });
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && OwnRafts.Instance != null && SeaInScene.Handed.InScene != null' });
  await editor.gizmos(false);
  await r('SkyInScene.Handed.InScene.SetHour(14f); var sea = SeaInScene.Handed.InScene; var w = sea.weather; w.windStrength = 2f; w.windToward = new UnityEngine.Vector2(1f, 0f); sea.weather = w; var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false; var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false; return 1;');
  await editor.seconds(2);
  await r(`${pre} ship.gameObject.SetActive(true); o.ShipForMe(); return 1;`);
  await editor.seconds(2);
  const deep = await r(`${pre} var from = ship.transform.position; for (int dd = 600; dd <= 3000; dd += 300) for (int k = 0; k < 16; k++) { float a = k * UnityEngine.Mathf.PI / 8f; var c = from + new UnityEngine.Vector3(UnityEngine.Mathf.Cos(a), 0f, UnityEngine.Mathf.Sin(a)) * dd; bool good = true; for (int j = 0; j < 24 && good; j++) { float b = j * UnityEngine.Mathf.PI / 12f; for (int rr = 0; rr <= 250 && good; rr += 50) good = Icebergs.Depth(c.x + UnityEngine.Mathf.Cos(b) * rr, c.z + UnityEngine.Mathf.Sin(b) * rr) > 60.0; } if (good) { d.SetData("b375.open", c); return string.Format(inv, "({0:0}, {1:0})", c.x, c.z); } } return "none";`);
  check(deep !== 'none', `open water at least 60 m deep (${deep})`);
  console.log(`     the ship laid there: ${await lay('(UnityEngine.Vector3)d.GetData("b375.open")', 'new UnityEngine.Vector3(1f, 0f, 0f)')}`);
  await editor.seconds(4);
  if (only.includes('iceberg')) await iceberg();
  if (only.some((o) => o !== 'iceberg')) {
    console.log(`     the ship laid again in open water: ${await lay('(UnityEngine.Vector3)d.GetData("b375.open") + new UnityEngine.Vector3(0f, 0f, 400f)', 'new UnityEngine.Vector3(1f, 0f, 0f)')}`);
    await editor.seconds(4);
  }
  if (only.includes('bolt')) await bolt();
  if (only.includes('meteor')) { await meteor('mid-deck', 0); await meteor('near the rail', 'HullPlan.HalfWidthAt(ShipPlan.Lines, 3f, ShipPlan.MainDeck) - 0.4f'); }
  if (only.includes('storm')) await storm();
  sheet();
  const errors = (await editor.gameErrors()).ours.filter((e) => /Patch|Iceberg|Lightning|Meteor|NullReference/.test(e));
  check(errors.length === 0, `no errors${errors.length ? `: ${errors[0]}` : ''}`);
} catch (e) {
  editor.fail(e);
} finally {
  await editor.evaluate('UnityEngine.Time.captureFramerate = 0; return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
}
console.log(`hull holes: ${ok ? 'as meant' : 'NOT as meant'}`);
process.exit(ok ? 0 : 1);
