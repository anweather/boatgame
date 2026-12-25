#!/usr/bin/env node
// A charm in the hand (X28, X29), checked in the open Editor's Play mode at the home charm shelf: a meteor charm taken off the shelf stays in the palm once the hand opens; closing the other hand gathers at it (the glow, the light, the ring widening; from the eyes the full glow covers under 8% of the view, X29, measured by the pixels its ball changes) and letting go once full casts it, once; letting go half way cancels it, no cast; a tap of its own hand drops it on the ground; held and let go it is thrown, farther the longer the hold (three holds at the same look); then each of the four charms (meteor, big wave, lightning, iceberg) gathers and casts the same way. Every hold and release is stepped in the game by its clock (an onBeforeRender hook), so a slow picture moves none of them, and the clock stands still for each picture. With --pictures <folder>: the gather at its start, half way and full (over the shoulder, close by the hand and from the eyes, and at full the game view by ScreenCapture, which holds the hand's icon drawn over it), the cancel, the drop, the throw in flight and where it came down, at --size, and a contact sheet.
import { existsSync, mkdirSync, rmSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';

const usage = `node tools/measure/meteor/charm.mjs [--pictures <folder>] [--size WxH] [--hour <h>] [--verbose]
    each check, then "charm: as meant" or "charm: NOT as meant"
    --pictures: the stills and contact-sheet.jpg; --size: their size (1920x1080); --hour: the hour held, in fair weather, all through (both let go at the end)`;

const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const pictures = flag('--pictures', null);
const [width, height] = flag('--size', '1920x1080').split('x').map(Number);
const hour = flag('--hour', null);
const verbose = args.includes('--verbose');
const only = flag('--only', null);
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const pre = `var inv = System.Globalization.CultureInfo.InvariantCulture; var h = CharmHands.Instance; var shelf = h != null ? h.Home : null; var s = Sailor.Mine;
string F(double v) => v.ToString("0.000", inv);`;
const ev = async (code) => {
  const said = editor.text(await editor.evaluate(`${pre} ${code}`));
  if (verbose) console.log(`    ${code.slice(0, 110).replace(/\s+/g, ' ')} => ${said}`);
  return said;
};

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };

async function frames(setup, step, seconds = 30) {
  await ev(`System.AppDomain.CurrentDomain.SetData("x28.done", null); ${setup}
UnityEngine.Events.UnityAction hook = null; hook = () => { string done = null; ${step} if (done != null) { System.AppDomain.CurrentDomain.SetData("x28.done", done); UnityEngine.Application.onBeforeRender -= hook; } };
UnityEngine.Application.onBeforeRender += hook; return 1;`);
  try {
    await editor.until('return System.AppDomain.CurrentDomain.GetData("x28.done") != null;', { seconds, every: 50 });
  } catch (e) {
    console.log(`     stuck: ${await ev('var c = CharmHands.Held(1) as SpellCharm; var l = CharmHands.Held(0); return (c == null ? "no charm in the right hand" : c.Kind + " aiming " + c.Aiming + " ready " + c.Ready + " stage " + c.Stage + " casts " + c.Casts + " refused " + c.Refused + " onland " + c.OnLand) + "; left " + (l == null ? "free" : l.Kind) + " looking at one " + CharmHands.LookingAtOne + " scale " + UnityEngine.Time.timeScale;')}`);
    throw e;
  }
  return ev('return (string)System.AppDomain.CurrentDomain.GetData("x28.done");');
}
const go = () => ev('UnityEngine.Time.timeScale = 1f; return 1;');

const glowShareOfView = `var c = CharmHands.Held(1) as SpellCharm; var halo = c.Glow.transform.GetChild(0).gameObject; var g = new UnityEngine.GameObject("Glow share"); var cam = g.AddComponent<UnityEngine.Camera>(); cam.CopyFrom(UnityEngine.Camera.main); var rt = new UnityEngine.RenderTexture(${width}, ${height}, 24); cam.targetTexture = rt; var tex = new UnityEngine.Texture2D(${width}, ${height}, UnityEngine.TextureFormat.RGB24, false);
UnityEngine.Color32[] Take() { cam.Render(); UnityEngine.RenderTexture.active = rt; tex.ReadPixels(new UnityEngine.Rect(0, 0, ${width}, ${height}), 0, 0); tex.Apply(); UnityEngine.RenderTexture.active = null; return tex.GetPixels32(); }
var lit = Take(); halo.SetActive(false); var bare = Take(); halo.SetActive(true); int n = 0; for (int i = 0; i < lit.Length; i++) { int d = System.Math.Max(System.Math.Abs(lit[i].r - bare[i].r), System.Math.Max(System.Math.Abs(lit[i].g - bare[i].g), System.Math.Abs(lit[i].b - bare[i].b))); if (d > 20) n++; }
cam.targetTexture = null; UnityEngine.Object.Destroy(rt); UnityEngine.Object.Destroy(tex); UnityEngine.Object.Destroy(g); return F((double)n / lit.Length);`;

const shots = [];
const places = {
  shoulder: 'var e = UnityEngine.Camera.main.transform; var f = e.forward; f.y = 0f; f.Normalize(); var r = new UnityEngine.Vector3(f.z, 0f, -f.x); g.transform.position = e.position - f * 1.6f + r * 0.8f + UnityEngine.Vector3.up * 0.35f; g.transform.rotation = UnityEngine.Quaternion.LookRotation(e.position + f * 8f - UnityEngine.Vector3.up * 1.2f - g.transform.position);',
  close: 'var e = UnityEngine.Camera.main.transform; var f = e.forward; f.y = 0f; f.Normalize(); var r = new UnityEngine.Vector3(f.z, 0f, -f.x); var at = (s.Robot.HandAt(0) + s.Robot.HandAt(1)) * 0.5f; g.transform.position = at + f * 1.6f + r * 0.5f + UnityEngine.Vector3.up * 0.25f; g.transform.rotation = UnityEngine.Quaternion.LookRotation(at - g.transform.position);',
  eyes: '',
  ground: 'var c0 = SpellCharm.Last; var at = c0.transform.position; var e = UnityEngine.Camera.main.transform; var f = e.forward; f.y = 0f; f.Normalize(); var r = new UnityEngine.Vector3(f.z, 0f, -f.x); g.transform.position = at - f * 1.2f + r * 0.9f + UnityEngine.Vector3.up * 1.1f; g.transform.rotation = UnityEngine.Quaternion.LookRotation(at - g.transform.position);',
  landed: 'var c0 = SpellCharm.Last; var at = c0.CameDown; var e = UnityEngine.Camera.main.transform; var f = e.forward; f.y = 0f; f.Normalize(); var r = new UnityEngine.Vector3(f.z, 0f, -f.x); g.transform.position = at - f * 4f + r * 2f + UnityEngine.Vector3.up * 3f; g.transform.rotation = UnityEngine.Quaternion.LookRotation(at - g.transform.position);',
  flight: 'var c0 = SpellCharm.Last; var at = c0.transform.position; var e = UnityEngine.Camera.main.transform; var f = e.forward; f.y = 0f; f.Normalize(); var r = new UnityEngine.Vector3(f.z, 0f, -f.x); g.transform.position = at - f * 1.5f + r * 3f + UnityEngine.Vector3.up * 0.6f; g.transform.rotation = UnityEngine.Quaternion.LookRotation(at - f * 1.2f - g.transform.position);',
};
async function shot(name, place, label) {
  if (!pictures) return;
  const file = path.join(path.resolve(pictures), `${name}.png`).replaceAll('\\', '/');
  const said = await ev(`var g = new UnityEngine.GameObject("Charm still"); var c = g.AddComponent<UnityEngine.Camera>(); c.CopyFrom(UnityEngine.Camera.main); if (${place ? 'true' : 'false'}) { c.cullingMask = ~0; c.fieldOfView = 55f; c.nearClipPlane = 0.05f; } ${places[place ?? 'eyes']}
var rt = new UnityEngine.RenderTexture(${width}, ${height}, 24); c.targetTexture = rt; c.Render(); UnityEngine.RenderTexture.active = rt; var tex = new UnityEngine.Texture2D(${width}, ${height}, UnityEngine.TextureFormat.RGB24, false); tex.ReadPixels(new UnityEngine.Rect(0, 0, ${width}, ${height}), 0, 0); tex.Apply(); UnityEngine.RenderTexture.active = null; System.IO.File.WriteAllBytes("${file}", tex.EncodeToPNG()); c.targetTexture = null; UnityEngine.Object.Destroy(rt); UnityEngine.Object.Destroy(tex); UnityEngine.Object.Destroy(g); return 1;`);
  if (said === '1') shots.push({ file, label: label ?? name });
  console.log(`     still ${file}: ${said === '1' ? 'taken' : 'NOT taken'}`);
}
async function screen(name, label) {
  if (!pictures) return;
  const file = path.join(path.resolve(pictures), `${name}.png`);
  rmSync(file, { force: true });
  await ev(`UnityEngine.ScreenCapture.CaptureScreenshot("${file.replaceAll('\\', '/')}"); return 1;`);
  for (let i = 0; i < 40 && !existsSync(file); i++) await wait(250);
  await wait(500);
  const taken = existsSync(file);
  if (taken) shots.push({ file, label });
  console.log(`     picture ${file}: ${taken ? 'taken' : 'NOT taken'}`);
}

function sheet() {
  if (!pictures || shots.length === 0) return;
  const py = `
import sys, json
from PIL import Image, ImageDraw, ImageFont
shots = json.loads(sys.argv[2])
w, h, cols = 640, 360, 3
rows = (len(shots) + cols - 1) // cols
out = Image.new('RGB', (cols * w, rows * (h + 30)), (24, 24, 24))
d = ImageDraw.Draw(out)
try: font = ImageFont.truetype('/System/Library/Fonts/Helvetica.ttc', 20)
except Exception: font = ImageFont.load_default()
for i, s in enumerate(shots):
    x, y = (i % cols) * w, (i // cols) * (h + 30)
    out.paste(Image.open(s['file']).convert('RGB').resize((w, h)), (x, y + 30))
    d.text((x + 8, y + 4), s['label'], fill=(235, 235, 235), font=font)
out.save(sys.argv[1], quality=85)
`;
  const file = path.join(path.resolve(pictures), 'contact-sheet.jpg');
  spawnSync('python3', ['-I', '-c', py, file, JSON.stringify(shots)], { stdio: 'inherit' });
  console.log(`     sheet ${file}`);
}

const atShelf = async () => {
  await ev('var at = shelf.transform.TransformPoint(new UnityEngine.Vector3(0f, 0f, -1.1f)); s.Strand(at + UnityEngine.Vector3.up * 0.3f, shelf.transform.eulerAngles.y); return 1;');
  await wait(2500);
};
const take = async (slot) => {
  await ev(`var p = shelf.SlotAt(${slot}); s.TestLook(() => p); return 1;`);
  await wait(1200);
  await ev('s.TestHands(false, true); return 1;');
  await wait(500);
  await ev('s.TestHands(false, false); return 1;');
  await wait(400);
};
const lookAtSea = (right, forward) => ev(`var p = shelf.transform.position + shelf.transform.right * ${right}f + shelf.transform.forward * ${forward}f; s.TestLook(() => new UnityEngine.Vector3(p.x, 0f, p.z)); return 1;`);

if (pictures) mkdirSync(pictures, { recursive: true });
try {
  if (await editor.playing()) {
    await editor.stopPlay();
    await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 });
  }
  await editor.play();
  await editor.gizmos(false);
  await ev('SeaInScene.Handed.InScene.flat = true; return 1;');
  if (hour !== null) await ev(`var sky = SkyInScene.Handed.InScene; sky.dayByClock = false; sky.SetHour(${Number(hour)}f); CityWalk.HoldFair(sky); return 1;`);
  await editor.until('return CharmHands.Instance != null && CharmHands.Instance.Home != null;', { seconds: 60 });
  await atShelf();

  if (only !== 'kinds') {
  await take(0);
  const palm = await ev('var c = CharmHands.Held(1) as SpellCharm; return c == null ? "none" : c.Kind + " " + s.Down(1) + " " + F((c.transform.position - s.Robot.HandAt(1)).magnitude) + " " + h.Copies;');
  const [kind, down, off] = palm.split(' ');
  check(kind === 'meteor' && down === 'False' && Number(off) < 0.1, `taken off the shelf, the meteor charm stays in the right palm with the hand let go (${palm})`);

  await lookAtSea(25, 8);
  await wait(1500);
  const stage = async (name, until, label, begin = '') => {
    const said = await frames(`var c = CharmHands.Held(1) as SpellCharm; ${begin}`, `if (c != null && ${until}) { UnityEngine.Time.timeScale = 0f; done = c.Stage + " " + F(c.Gathered) + " " + F(c.Glow.transform.GetChild(0).localScale.x) + " " + F(c.GetComponentInChildren<UnityEngine.Light>().intensity) + " " + c.Casts; }`);
    await shot(`${name}-shoulder`, 'shoulder', `${label}, over the shoulder`);
    await shot(`${name}-close`, 'close', `${label}, by the hand`);
    await shot(`${name}-eyes`, null, `${label}, from the eyes`);
    return said.split(' ');
  };
  const g0 = await stage('1-gather-start', 'c.Gathered >= 0.02f', 'the gather at its start', 's.TestHands(true, false);');
  await go();
  const gHalf = await stage('2-gather-half', 'c.Gathered >= CharmCasting.GatherSeconds * 0.5f', 'the gather half way');
  await go();
  const gFull = await stage('3-gather-full', 'c.Gathered >= CharmCasting.GatherSeconds + 0.15f', 'the gather full');
  const iconsBefore = Number(await ev('return SpellCharm.IconsDrawn.ToString();'));
  const glowShare = Number(await ev(glowShareOfView));
  check(glowShare > 0 && glowShare < 0.08, `from the eyes the full gather's glow covers ${(glowShare * 100).toFixed(1)}% of the view (under 8%)`);
  await screen('3-gather-full-screen', 'the gather full, the game view with the hand icon');
  await wait(500);
  const icons = Number(await ev('return SpellCharm.IconsDrawn.ToString();')) - iconsBefore;
  await go();
  check(icons > 0, `the hand's icon, the charm's symbol, is drawn on the screen while it is held (${icons} draws in half a second)`);
  check(g0[0] === 'Begun' && gHalf[0] === 'Half' && gFull[0] === 'Full' && Number(g0[3]) < Number(gHalf[3]) && Number(gHalf[3]) < Number(gFull[3]) && gFull[4] === '0',
    `closing the empty left hand gathers at the charm, growing: halo ${g0[2]}, ${gHalf[2]}, ${gFull[2]} m (kept off the eyes) and light ${g0[3]}, ${gHalf[3]}, ${gFull[3]} at its start, half way and full, nothing cast yet`);
  const cast = await frames('var c = CharmHands.Held(1) as SpellCharm; s.TestHands(false, false); int f0 = UnityEngine.Time.frameCount;', 'if (UnityEngine.Time.frameCount - f0 >= 3) done = c.Casts + " " + c.Cancels + " " + Meteors.Here.Play.Flying.Count;');
  check(cast === '1 0 1', `letting the left hand go once the gather is full casts it, once (casts, cancels, falling: ${cast})`);
  await wait(3500);

  const cancelled = await frames('var c = CharmHands.Held(1) as SpellCharm; s.TestHands(true, false); float let = -1f;',
    'if (let < 0f && c.Gathered >= CharmCasting.GatherSeconds * 0.5f) { s.TestHands(false, false); let = GameClock.Time; } else if (let >= 0f && GameClock.Time - let >= 0.08f) { UnityEngine.Time.timeScale = 0f; done = c.Casts + " " + c.Cancels + " " + c.Stage; }');
  await shot('4-cancelled-close', 'close', 'let go half way: cancelled, it fizzles');
  await go();
  check(cancelled === '1 1 None', `letting it go half way cancels it, no cast (casts, cancels, stage: ${cancelled})`);

  await ev('var p = s.transform.position + s.transform.forward * 1.5f; s.TestLook(() => p); return 1;');
  await wait(800);
  const dropped = await frames('var c = CharmHands.Held(1) as SpellCharm; s.TestHands(false, true); float t0 = GameClock.Time;',
    'if (t0 >= 0f && GameClock.Time - t0 >= 0.1f) { s.TestHands(false, false); t0 = -1f; } else if (t0 < 0f && (c.Lies || c.Sinking)) done = c.Drops + " " + c.Throws + " " + c.Lies + " " + (CharmHands.Held(1) == null) + " " + F(new UnityEngine.Vector2(c.transform.position.x - s.transform.position.x, c.transform.position.z - s.transform.position.z).magnitude);');
  await wait(300);
  await shot('5-dropped', 'ground', 'a tap drops it at the feet');
  const [drops, throws0, lies, empty, near] = dropped.split(' ');
  check(drops === '1' && throws0 === '0' && lies === 'True' && empty === 'True' && Number(near) < 1.2, `a tap of its own hand drops it on the ground at the feet, ${near} m off (${dropped})`);

  const thrown = [];
  for (const held of [0.4, 0.8, 1.3]) {
    await take(0);
    await ev('var e = UnityEngine.Camera.main.transform.position; var p = e + shelf.transform.right * 30f; s.TestLook(() => p); return 1;');
    await wait(1000);
    const filmed = held === 1.3 && pictures;
    const said = await frames('var c = CharmHands.Held(1) as SpellCharm; s.TestHands(false, true); float t0 = GameClock.Time; float flew = -1f; bool shown = false;',
      `if (t0 >= 0f && GameClock.Time - t0 >= ${held}f) { s.TestHands(false, false); t0 = -1f; } else if (t0 < 0f && c.Flying) { if (flew < 0f) flew = GameClock.Time; if (${filmed ? 'true' : 'false'} && !shown && GameClock.Time - flew >= 0.35f) { shown = true; UnityEngine.Time.timeScale = 0f; done = "flying"; } } else if (t0 < 0f && flew >= 0f && !c.Flying) done = c.Throws + " " + F(new UnityEngine.Vector2(c.CameDown.x - c.ThrownFrom.x, c.CameDown.z - c.ThrownFrom.z).magnitude) + " " + (c.Lies ? "lies" : c.Sinking ? "sinks" : "?");`);
    let result = said;
    if (said === 'flying') {
      await shot('6-thrown-in-flight', 'flight', `held ${held} s and let go: thrown`);
      await go();
      result = await frames('var c = SpellCharm.Last;', 'if (!c.Flying) { UnityEngine.Time.timeScale = 0f; done = c.Throws + " " + F(new UnityEngine.Vector2(c.CameDown.x - c.ThrownFrom.x, c.CameDown.z - c.ThrownFrom.z).magnitude) + " " + (c.Lies ? "lies" : c.Sinking ? "sinks" : "?"); }');
      await shot('7-thrown-came-down', 'landed', `where the ${held} s throw came down`);
      await go();
    }
    const [n, d, where] = result.split(' ');
    thrown.push({ held, n: Number(n), d: Number(d), where });
    console.log(`     held ${held} s: thrown ${d} m, ${where}`);
    await atShelf();
  }
  check(thrown.every((t) => t.n === 1) && thrown[0].d > 1 && thrown[1].d > thrown[0].d + 0.5 && thrown[2].d > thrown[1].d + 0.5,
    `held and let go it is thrown, farther the longer the hold: ${thrown.map((t) => `${t.held} s ${t.d} m`).join(', ')}`);

  }
  const kinds = ['meteor', 'wave', 'lightning', 'iceberg'];
  const casts = [];
  for (let k = 0; k < kinds.length; k++) {
    await take(k);
    await lookAtSea(k === 3 ? 0 : 70, k === 3 ? -120 : 8);
    if (k === 3) console.log(`     the iceberg aimed ${await ev('var e = UnityEngine.Camera.main.transform.position; for (int a = 0; a < 360; a += 10) for (float d = 80f; d <= 140f; d += 20f) { var w = UnityEngine.Quaternion.Euler(0f, a, 0f) * UnityEngine.Vector3.forward; var p = new UnityEngine.Vector3(e.x + w.x * d, 0f, e.z + w.z * d); if (Icebergs.Refusal(Icebergs.Planned(e, p)) == null) { s.TestLook(() => p); return a + " degrees, " + d + " m off, clear"; } } return "nowhere clear";')}`);
    await wait(1500);
    const said = await frames('var c = CharmHands.Held(1) as SpellCharm; s.TestHands(true, false); float let = -1f; string seen = "";',
      'if (let < 0f && c.Stage == CharmCasting.Stage.Full) { seen = c.Glow.Stage.ToString(); s.TestHands(false, false); let = GameClock.Time; } else if (let >= 0f && GameClock.Time - let >= 0.2f) done = c.Kind + " " + seen + " " + c.Casts + " " + c.Cancels;');
    casts.push(said);
    await ev('var c = CharmHands.Held(1) as SpellCharm; if (c != null) UnityEngine.Object.Destroy(c.gameObject); s.TestHands(false, false); return 1;');
    await wait(k === 1 ? 1500 : 3500);
  }
  check(casts.every((c, k) => c === `${kinds[k]} Full 1 0`), `each of the four charms gathers to full and casts once the same way: ${casts.join(', ')}`);

  const errors = (await editor.gameErrors()).ours.filter((e) => /Meteor|Charm|Iceberg|Lightning|Rogue|NullReference/.test(e));
  check(errors.length === 0, `no errors from the charms${errors.length ? `: ${errors[0]}` : ''}`);
} catch (e) { console.error(e?.message ?? String(e)); ok = false; }
finally {
  await ev('UnityEngine.Time.timeScale = 1f; s.TestHands(false, false); s.TestLook(() => null); SeaInScene.Handed.InScene.flat = false; return 1;').catch(() => { });
  if (hour !== null) await ev('var sky = SkyInScene.Handed.InScene; sky.force = null; sky.held = null; sky.dayByClock = true; return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
}
sheet();
console.log(`charm: ${ok ? 'as meant' : 'NOT as meant'}`);
process.exit(ok ? 0 : 1);
