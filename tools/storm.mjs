#!/usr/bin/env node
// The forced storm (F8) looked at and counted (B07), in Play mode in the open Editor. shots: the raft jumped to the storm and a fixed set of pictures at two hours (one's own view from the deck on a crest and in a trough and looking up, from alongside low, from 30 m up), and a contact sheet. film: ten seconds filmed (tools/film.mjs's numbers) and a frame a second on a sheet. flashes: sixty seconds from a fixed moment of the clock, how many times lightning lit the view and how near each strike on the sea came.
import { execFileSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, readFileSync, statSync } from 'node:fs';
import path from 'node:path';
import * as editor from './lib/editor.mjs';
import { filmSummary } from './lib/frames.mjs';
import { here as machine, root } from './lib/machine.mjs';
import { take } from './lib/lock.mjs';

const usage = `node tools/storm.mjs shots <folder> [--hours 15,18.5]   pictures of the storm from the deck, alongside and above
node tools/storm.mjs film <folder> [seconds]             a film of the storm from the deck, and a frame a second on a sheet
node tools/storm.mjs bolt <folder> [--hours 15,18.5]      the clock held at the next strike on the sea, a picture looking at it
node tools/storm.mjs flashes [--seconds 60] [--clock 660] [--lit 0.2]
    how many times the view was lit over the threshold, and each strike's distance from the view`;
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

const height = `${raft} return raft.transform.position.y - Sea.Instance.level;`;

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
    await r(`Sky.Instance.SetHour(${hour}f); ${lookOut} helm.Aboard(true); s.TestLook(() => raft.transform.position + f * 300f + UnityEngine.Vector3.up * 2f); return 1;`);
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
  execFileSync(machine.python, [path.join(root, 'tools', 'sheet.py'), out], { stdio: 'ignore' });
  console.log(path.join(out, 'sheet.png'));
}

async function film(folder, seconds) {
  const out = path.resolve(folder);
  mkdirSync(out, { recursive: true });
  await toStorm();
  await r(`Sky.Instance.SetHour(15f); ${lookOut} s.TestLook(() => raft.transform.position + f * 300f + UnityEngine.Vector3.up * 2f); return 1;`);
  await editor.seconds(3);
  await r(`UnityEngine.Object.FindFirstObjectByType<FrameMeter>().Record(@"${out}", ${seconds}f, 30f); return 1;`);
  await editor.until('return !UnityEngine.Object.FindFirstObjectByType<FrameMeter>().IsRecording;', { seconds: seconds * 20 + 120, what: 'the film finished' });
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
for f in fs: Image.open(f).transpose(Image.FLIP_TOP_BOTTOM).save(f[:-4] + ".png")`], { stdio: 'ignore' });
  execFileSync(machine.python, [path.join(root, 'tools', 'sheet.py'), each], { stdio: 'ignore' });
  console.log(path.join(each, 'sheet.png'));
}

async function bolt(folder) {
  const out = path.resolve(folder);
  mkdirSync(out, { recursive: true });
  await toStorm();
  for (const hour of String(flag('--hours', '15,18.5')).split(',')) {
    const tag = `h${hour.replace('.', '')}`;
    await r(`Sky.Instance.SetHour(${hour}f); return 1;`);
    await editor.seconds(3);
    const at = Number(await r('var l = UnityEngine.Object.FindFirstObjectByType<Lightning>(); return l.NextStrike(GameClock.World + 2.0);'));
    if (!(at > 0)) { console.log('no strike coming'); continue; }
    await r(`GameClock.Source = () => ${at} + 0.012 - GameClock.Ahead; return 1;`);
    await editor.seconds(1);
    console.log(await r(`var l = UnityEngine.Object.FindFirstObjectByType<Lightning>(); ${raft} var to = l.Place - raft.transform.position; to.y = 0f;
s.TestLook(() => raft.transform.position + to.normalized * 300f + UnityEngine.Vector3.up * 60f);
return "strike " + to.magnitude.ToString("0") + " m off, brightness " + l.Brightness.ToString("0.00");`));
    await editor.seconds(2);
    await shot(out, `${tag}-strike`);
    await r('GameClock.Source = null; return 1;');
  }
}

async function flashes() {
  const seconds = Number(flag('--seconds', 60)), clock = Number(flag('--clock', 660)), lit = Number(flag('--lit', 0.2));
  await toStorm();
  await r(`double t0 = UnityEngine.Time.timeAsDouble; GameClock.Source = () => ${clock} + (UnityEngine.Time.timeAsDouble - t0); Lightning.Watch(${lit}f); return 1;`);
  await editor.seconds(seconds);
  console.log(await r(`return Lightning.Watched(); `));
  await r('GameClock.Source = null; return 1;');
}

try {
  await take(`storm.mjs ${args[0]}`);
  if (args[0] === 'shots') await shots(args[1] ?? 'storm-shots');
  else if (args[0] === 'film') await film(args[1] ?? 'storm-film', Number(args[2] ?? 10));
  else if (args[0] === 'flashes') await flashes();
  else if (args[0] === 'bolt') await bolt(args[1] ?? 'storm-bolt');
  else { console.log(usage); process.exit(1); }
  if (args.includes('--stop')) await editor.stopPlay();
} catch (e) {
  editor.fail(e);
}
