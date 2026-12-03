#!/usr/bin/env node
// The forced storm (F8) looked at and counted (B07, B78), in Play mode in the open Editor. shots: the raft jumped to the storm and a fixed set of pictures at two hours (one's own view from the deck on a crest and in a trough and looking up, from alongside low, from 30 m up), and a contact sheet. film: ten seconds filmed (tools/views/film.mjs's numbers) and a frame a second on a sheet. flashes: sixty seconds from a fixed moment of the clock, how many times lightning lit the view and how near each strike on the sea came, and how many flashes were drawn a real second (at --speed, F5's hurrying). glow: with the clock held, a flash set by hand a distance off; how much the sky brightens looking away from it and toward it.
import { execFileSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, readFileSync, statSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { filmSummary } from '../../lib/frames.mjs';
import { here as machine, root } from '../../lib/machine.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/weather/storm.mjs shots <folder> [--hours 15,18.5]   pictures of the storm from the deck, alongside and above
node tools/measure/weather/storm.mjs film <folder> [seconds] [--hour 15] [--speed 1] [--many]   a film of the storm from the deck, and a frame a second on a sheet
node tools/measure/weather/storm.mjs bolt <folder> [--hours 15,18.5]      the clock held at the next strike on the sea, a picture looking at it
node tools/measure/weather/storm.mjs flashes [--seconds 60] [--clock 660] [--lit 0.2] [--speed 1] [--times 1] [--many]
    how many times the view was lit over the threshold, and each strike's distance from the view; how many flashes the storms made
    and how many were drawn a real second (--speed: F5's hurrying; --times: Shift F5's; --many: twenty-five storms held round the open sea, not the forced storm)
node tools/measure/weather/storm.mjs glow <folder> [--hours 15,21]
    the clock held, a flash set by hand 3 km off in the forced storm and at the middle of a storm held 20 km off over the open sea:
    how much the sky looking away from it, toward it and up brightens, and pictures`;
const args = process.argv.slice(2);
if (!args[0] || args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(args[0] ? 0 : 1); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const r = async (code, o) => editor.text(await editor.evaluate(code, o));
const wait = (ms) => new Promise((res) => setTimeout(res, ms));

const raft = 'var raft = UnityEngine.GameObject.Find("Log raft").GetComponent<Boat>(); var s = Sailor.Mine; var helm = UnityEngine.Object.FindFirstObjectByType<Helm>();';
const lookOut = `${raft} var f = UnityEngine.Vector3.ProjectOnPlane(raft.transform.forward, UnityEngine.Vector3.up).normalized;`;

async function shaderCheck() {
  console.log(await r(`var sb = new System.Text.StringBuilder();
foreach (var n in new[] { "Boat/Sea", "Boat/Sky", "Hidden/Boat/Cloud Pass", "Boat/Bolt", "Boat/Spray" }) { var sh = UnityEngine.Shader.Find(n); if (sh == null) continue;
foreach (var m in UnityEditor.ShaderUtil.GetShaderMessages(sh)) if (m.severity == UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error) sb.Append(n + ": " + m.message + " (" + m.line + "); "); }
return sb.Length == 0 ? "shaders ok" : sb.ToString();`));
}

async function toStorm() {
  await editor.ready();
  await shaderCheck();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Castaway.Instance != null && Sailor.Mine != null' });
  if (!editor.yes(await editor.tryEvaluate('return Castaway.Instance.CanSkip;'))) {
    await r('Castaway.Instance.Begin(); return 1;');
    await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the start ready on the beach' });
  }
  await r(`var m = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (m != null) m.show = false;
var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false;
${raft} helm.Aboard(true); Castaway.Instance.SkipToStorm(); s.TestTake(Grip.Anchor, UnityEngine.Vector2.zero); return 1;`);
  await editor.seconds(12);
}

async function shot(out, name) {
  const file = path.join(out, `${name}.png`);
  if (!(await editor.capture(file))) console.log(`capture failed: ${name}`);
  for (let n = 0; n < 50 && !(existsSync(file) && statSync(file).size > 0); n++) await editor.tryEvaluate('return 1;');
  console.log(file);
}

const height = `${raft} return raft.transform.position.y - SeaInScene.Handed.InScene.level;`;

async function waitHeight(above, seconds = 60) {
  const end = Date.now() + seconds * 1000;
  for (;;) {
    const h = Number(await r(height));
    if (above > 0 ? h > above : h < above) return h;
    if (Date.now() > end) return h;
    await wait(80);
  }
}

async function overview(name, out, yaw, pitch, distance) {
  await r(`${raft} helm.Aboard(false); var o = helm.overview; o.enabled = true; o.distance = ${distance}f;
var B = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
typeof(BoatCamera).GetField("yaw", B).SetValue(o, ${yaw}f); typeof(BoatCamera).GetField("pitch", B).SetValue(o, ${pitch}f); return 1;`);
  await editor.seconds(3);
  await shot(out, name);
}

async function shots(folder) {
  const out = path.resolve(folder);
  mkdirSync(out, { recursive: true });
  await toStorm();
  for (const hour of String(flag('--hours', '15,18.5')).split(',')) {
    const tag = `h${hour.replace('.', '')}`;
    await r(`SkyInScene.Handed.InScene.SetHour(${hour}f); ${lookOut} helm.Aboard(true); s.TestLook(() => raft.transform.position + f * 300f + UnityEngine.Vector3.up * 2f); return 1;`);
    await editor.seconds(5);
    console.log(`crest ${(await waitHeight(3.5)).toFixed(1)} m`);
    await shot(out, `${tag}-deck-crest`);
    console.log(`trough ${(await waitHeight(-3.5)).toFixed(1)} m`);
    await shot(out, `${tag}-deck-trough`);
    await r(`${lookOut} s.TestLook(() => raft.transform.position + f * 30f + UnityEngine.Vector3.up * 45f); return 1;`);
    await editor.seconds(2);
    await shot(out, `${tag}-sky-up`);
    await overview(`${tag}-alongside-low`, out, 90, 2, 22);
    await overview(`${tag}-above-30m`, out, 30, 48, 90);
    await r(`${raft} helm.Aboard(true); s.TestTake(Grip.Anchor, UnityEngine.Vector2.zero); return 1;`);
  }
  execFileSync(machine.python, [path.join(root, 'tools', 'views', 'sheet.py'), out], { stdio: 'ignore' });
  console.log(path.join(out, 'sheet.png'));
}

async function film(folder, seconds) {
  const out = path.resolve(folder);
  mkdirSync(out, { recursive: true });
  const many = args.includes('--many'), speed = Number(flag('--speed', 1)), hour = Number(flag('--hour', 15));
  if (many) { await toSea(); await r(`${manyStorms} return 1;`); } else await toStorm();
  await r(`SkyInScene.Handed.InScene.SetHour(${hour}f); ${lookOut} s.TestLook(() => raft.transform.position + f * 300f + UnityEngine.Vector3.up * ${many ? 40 : 2}f); return 1;`);
  await editor.seconds(3);
  if (speed !== 1) await r(`GameClock.Speed = ${speed}f; return 1;`);
  await r(`UnityEngine.Object.FindFirstObjectByType<FrameMeter>().Record(@"${out}", ${seconds}f, 30f); return 1;`);
  await editor.until('return !UnityEngine.Object.FindFirstObjectByType<FrameMeter>().IsRecording;', { seconds: seconds * 20 + 120, what: 'the film finished' });
  await r('GameClock.Speed = 1f; GameClock.Ahead = 0.0; SkyInScene.Handed.InScene.held = null; return 1;');
  for (const l of filmSummary(readFileSync(path.join(out, 'frames.csv'), 'utf8'))) console.log(l);
  const each = path.join(out, 'each-second');
  mkdirSync(each, { recursive: true });
  for (let i = 0; i <= seconds; i++) {
    const f = path.join(out, `f${String(i * 30).padStart(4, '0')}.jpg`);
    if (existsSync(f)) copyFileSync(f, path.join(each, `s${String(i).padStart(2, '0')}.jpg`));
  }
  execFileSync(machine.python, ['-c', `import glob, os
from PIL import Image
fs = sorted(glob.glob(os.path.join(r"${each}", "s*.jpg")))
for f in fs: Image.open(f).save(f[:-4] + ".png")`], { stdio: 'ignore' });
  execFileSync(machine.python, [path.join(root, 'tools', 'views', 'sheet.py'), each], { stdio: 'ignore' });
  console.log(path.join(each, 'sheet.png'));
}

async function bolt(folder) {
  const out = path.resolve(folder);
  mkdirSync(out, { recursive: true });
  await toStorm();
  for (const hour of String(flag('--hours', '15,18.5')).split(',')) {
    const tag = `h${hour.replace('.', '')}`;
    await r(`SkyInScene.Handed.InScene.SetHour(${hour}f); return 1;`);
    await editor.seconds(3);
    const at = Number(await r('var l = UnityEngine.Object.FindFirstObjectByType<Lightning>(); return l.NextStrike(GameClock.World + 2.0);'));
    if (!(at > 0)) { console.log('no strike coming'); continue; }
    await r(`GameClock.AskSource("storm.mjs", GameClock.Rank.Measurer, () => ${at} + 0.012 - GameClock.Ahead); return 1;`);
    await editor.seconds(1);
    console.log(await r(`var l = UnityEngine.Object.FindFirstObjectByType<Lightning>(); ${raft} var to = l.Place - raft.transform.position; to.y = 0f;
s.TestLook(() => raft.transform.position + to.normalized * 300f + UnityEngine.Vector3.up * 60f);
return "strike " + to.magnitude.ToString("0") + " m off, brightness " + l.Brightness.ToString("0.00");`));
    await editor.seconds(2);
    await shot(out, `${tag}-strike`);
    await r('GameClock.GiveUpSource("storm.mjs"); return 1;');
  }
}

const hideHud = `var m = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (m != null) m.show = false;
var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false;`;

async function toSea() {
  await editor.ready();
  await shaderCheck();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Castaway.Instance != null && Sailor.Mine != null' });
  if (!editor.yes(await editor.tryEvaluate('return Castaway.Instance.CanSkip;'))) {
    await r('Castaway.Instance.Begin(); return 1;');
    await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the start ready on the beach' });
  }
  await r(`${hideHud} ${raft} helm.Aboard(true); Castaway.Instance.SkipToSea(); s.TestTake(Grip.Anchor, UnityEngine.Vector2.zero); return 1;`);
  await editor.seconds(5);
}

const deck = 'new WeatherCells.Local { humidity = 0.9f, overcast = 0.6f, stratus = 0.7f }';
const manyStorms = `var sky = SkyInScene.Handed.InScene; var deck = ${deck};
sky.held = (at, into) => { WeatherCells.Hold(sky.seed, at, deck, into); Storms.Hold(sky.seed, at, 1f, into);
for (int i = 0; i < Storms.Count(into); i++) { var site = into.sites[i]; site.storm = 1f; site.towers = 1f; site.size = 1f; site.flash = Storms.Flash(1f, 1f, 1f); site.key = 5000 + i; into.sites[i] = site; } };`;

async function flashes() {
  const seconds = Number(flag('--seconds', 60)), clock = Number(flag('--clock', 660)), lit = Number(flag('--lit', 0.2)), speed = Number(flag('--speed', 1));
  const times = Number(flag('--times', 1));
  const many = args.includes('--many');
  if (many) { await toSea(); await r(`${manyStorms} return 1;`); await editor.seconds(3); } else await toStorm();
  await r(`double t0 = UnityEngine.Time.timeAsDouble; GameClock.AskSource("storm.mjs", GameClock.Rank.Measurer, () => ${clock} + (UnityEngine.Time.timeAsDouble - t0)); GameClock.Ahead = 0.0; GameClock.Speed = ${speed}f; GameClock.SetMultiplier(${times}f); Lightning.Watch(${lit}f); return 1;`);
  await editor.until(`return GameClock.World >= ${clock + seconds * speed * times};`, { seconds: seconds * 3 + 120, every: 500, what: 'the clock run on' });
  console.log(`${many ? 'twenty-five storms round the view' : 'the forced storm'}, F5 ${speed} times, Shift F5 ${times} times: ` + await r('return Lightning.Watched();'));
  await r('GameClock.SetMultiplier(1f); GameClock.GiveUpSource("storm.mjs"); GameClock.Speed = 1f; GameClock.Ahead = 0.0; SkyInScene.Handed.InScene.held = null; return 1;');
}

const luminance = (files) => JSON.parse(execFileSync(machine.python, ['-W', 'ignore', '-c', `import sys, json
from PIL import Image
out = []
for f in sys.argv[1:]:
    im = Image.open(f).convert('L'); w, h = im.size
    band = lambda a, b: sum(im.crop((0, int(h * a), w, int(h * b))).getdata()) / (w * (int(h * b) - int(h * a)))
    out.append([band(0, 0.45), band(0.3, 0.45), band(0.45, 0.6)])
print(json.dumps(out))`, ...files], { encoding: 'utf8' }));

async function glowAt(out, tag, px, pz) {
  const pct = (a, b) => `${(((b - a) / Math.max(a, 1)) * 100).toFixed(1)}%`;
  const set = (on, sea = on) => `var cam = UnityEngine.Camera.main.transform.position; var place = new UnityEngine.Vector3(${px}f, SkyInScene.Handed.InScene.cloudBase + 600f, ${pz}f);
float d = UnityEngine.Vector3.Distance(place, cam); float w = 1f / (1f + d * d / (4000f * 4000f)); var tint = new UnityEngine.Color(0.72f, 0.82f, 1f);
UnityEngine.Shader.SetGlobalVector("_FlashColor", ${on ? '(UnityEngine.Vector4)(tint * 2.2f)' : 'UnityEngine.Vector4.zero'});
UnityEngine.Shader.SetGlobalVector("_FlashPlace", new UnityEngine.Vector4(place.x, place.y, place.z, w));
UnityEngine.Shader.SetGlobalVector("_SeaFlash", ${sea ? '(UnityEngine.Vector4)(tint * (w * 1.5f))' : 'UnityEngine.Vector4.zero'});
UnityEngine.Shader.SetGlobalVector("_SeaFlashAt", new UnityEngine.Vector4(place.x, place.z, ${sea ? '1.5f' : '0f'}, Lightning.SeaFlashReach)); return 1;`;
  const to = `var cam0 = UnityEngine.Camera.main.transform.position; var to = new UnityEngine.Vector3(${px}f - cam0.x, 0f, ${pz}f - cam0.z).normalized;`;
  const looks = { away: '-to * 300f + UnityEngine.Vector3.up * 40f', toward: 'to * 300f + UnityEngine.Vector3.up * 40f', up: 'to * 30f + UnityEngine.Vector3.up * 300f' };
  const lines = [];
  for (const [name, look] of Object.entries(looks)) {
    const files = [];
    for (const [on, sea, kind] of [[false, false, 'dark'], [true, false, 'sky-lit'], [true, true, 'lit'], [false, false, 'dark-again']]) {
      await r(`${raft} ${to} s.TestLook(() => UnityEngine.Camera.main.transform.position + ${look}); return 1;`);
      await r(set(on, sea));
      await editor.seconds(1.5);
      await r(set(on, sea));
      const name2 = `${tag}-${name}-${kind}`;
      await shot(out, name2);
      files.push(path.join(out, `${name2}.png`));
    }
    const [a, b, c, e] = luminance(files);
    lines.push(`${name}: the sky ${a[0].toFixed(1)} to ${b[0].toFixed(1)} (${pct(a[0], b[0])}), 10 to 20 degrees up ${pct(a[1], b[1])}, 2 to 10 degrees up (the far sky) ${pct(a[2], b[2])}; with the sea's and the rain's flash too ${pct(a[0], c[0])}; unlit twice ${pct(a[0], e[0])}`);
  }
  return lines.join('; ');
}

const inv = 'System.Globalization.CultureInfo.InvariantCulture';

async function glow(folder) {
  const out = path.resolve(folder);
  mkdirSync(out, { recursive: true });
  const hours = String(flag('--hours', '15,21')).split(',');
  const hold = `${raft} raft.GetComponent<UnityEngine.Rigidbody>().isKinematic = true; UnityEngine.Object.FindFirstObjectByType<Lightning>().enabled = false; double held = GameClock.Now; GameClock.AskSource("storm.mjs", GameClock.Rank.Measurer, () => held); return 1;`;
  const letGo = `${raft} Sky.noProbe = false; raft.GetComponent<UnityEngine.Rigidbody>().isKinematic = false; GameClock.GiveUpSource("storm.mjs"); UnityEngine.Object.FindFirstObjectByType<Lightning>().enabled = true;`;
  await toStorm();
  await r(hold);
  for (const hour of hours) {
    await r(`Sky.noProbe = false; SkyInScene.Handed.InScene.SetHour(${hour}f); return 1;`);
    await editor.seconds(3);
    await r('Sky.noProbe = true; return 1;');
    const [px, pz] = (await r(`var c = UnityEngine.Camera.main.transform.position; return (c.x + 0.8f * 3000f).ToString(${inv}) + " " + (c.z + 0.6f * 3000f).ToString(${inv});`)).split(' ');
    console.log(`in the storm, ${hour}:00, a flash 3 km off: ${await glowAt(out, `storm-h${hour.replace('.', '')}`, px, pz)}`);
  }
  await r(`${letGo} return 1;`);
  await toSea();
  await r(`var sky = SkyInScene.Handed.InScene; var deck = ${deck}; var c = UnityEngine.Camera.main.transform.position; var far = new UnityEngine.Vector2(c.x + 0.8f * 20000f, c.z + 0.6f * 20000f);
sky.held = (at, into) => { WeatherCells.Hold(sky.seed, at, deck, into); Storms.Hold(sky.seed, far, 1f, into); }; return 1;`);
  await editor.seconds(3);
  await r(hold);
  for (const hour of hours) {
    await r(`Sky.noProbe = false; SkyInScene.Handed.InScene.SetHour(${hour}f); return 1;`);
    await editor.seconds(3);
    await r('Sky.noProbe = true; return 1;');
    const found = (await r(`var sys = SkyInScene.Handed.InScene.Systems; var c = UnityEngine.Camera.main.transform.position;
for (int i = 0; i < Storms.Count(sys); i++) if (sys.sites[i].storm >= 1f) { var a = sys.sites[i].at; return a.x.ToString(${inv}) + " " + a.y.ToString(${inv}) + " " + (UnityEngine.Vector2.Distance(a, new UnityEngine.Vector2(c.x, c.z)) / 1000f).ToString("0.0", ${inv}); }
return "none";`)).split(' ');
    if (found[0] === 'none') { console.log('no storm held in sight'); break; }
    console.log(`a storm ${found[2]} km off, ${hour}:00, a flash at its middle: ${await glowAt(out, `far-h${hour.replace('.', '')}`, found[0], found[1])}`);
  }
  await r(`${letGo} SkyInScene.Handed.InScene.held = null; return 1;`);
}

try {
  await take(`storm.mjs ${args[0]}`);
  if (args[0] === 'shots') await shots(args[1] ?? 'storm-shots');
  else if (args[0] === 'film') await film(args[1] ?? 'storm-film', /^\d/.test(args[2] ?? '') ? Number(args[2]) : 10);
  else if (args[0] === 'flashes') await flashes();
  else if (args[0] === 'glow') await glow(args[1] ?? 'storm-glow');
  else if (args[0] === 'bolt') await bolt(args[1] ?? 'storm-bolt');
  else { console.log(usage); process.exit(1); }
  if (args.includes('--stop')) await editor.stopPlay();
} catch (e) {
  editor.fail(e);
}
