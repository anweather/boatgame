#!/usr/bin/env node
// The view's motion aboard, seated against kneeling and against the deck under it (B195): Play mode in the open Editor, aboard the raft on the open sea (F9) at 10:00. Frame by frame for a stretch of real time each: kneeling at once, sitting at once (the hurry held off), and sitting with the hurry at its top. For the eyes and for the deck under the feet, the vertical speed and acceleration in real time (RMS and the 95th percentile), and the view's turning against the hull's; the eyes' speed over the deck's. With --film <folder>: then 12 s filmed seated and hurried (FrameMeter, 30 a second) and made into seated-hurried.mp4 with ffmpeg, turned the right way up.
import { spawnSync } from 'node:child_process';
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';

const usage = `node tools/measure/play/seated.mjs [--seconds 20] [--film <folder>] [--verbose]
    a table of the eyes' and the deck's motion kneeling, sitting and sitting hurried, then "seated: as meant"
    (seated, the eyes never move faster than the deck in real time and are steadier; hurried, 95% of frames carry at most 0.25 s of the world and the view takes no more of the hull's turning than at once)`;

const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const seconds = Number(flag('--seconds', 20));
const verbose = args.includes('--verbose');
const film = flag('--film', null);
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const pre = `var s = Sailor.Mine; var inv = System.Globalization.CultureInfo.InvariantCulture; var hurry = UnityEngine.Object.FindAnyObjectByType<Hurrying>(UnityEngine.FindObjectsInactive.Include);`;
const ev = async (code) => {
  const said = editor.text(await editor.evaluate(`${pre} ${code}`));
  if (verbose) console.log(`    ${code.slice(0, 110).replace(/\s+/g, ' ')} => ${said}`);
  return said;
};
const still = 's.TestTake(null, UnityEngine.Vector2.zero); s.TestMove(UnityEngine.Vector2.zero); s.TestRun(false);';

async function record(what) {
  await ev(`var rows = new System.Collections.Generic.List<double[]>(); System.AppDomain.CurrentDomain.SetData("seated.rows", rows);
var clock = System.Diagnostics.Stopwatch.StartNew(); int last = -1;
UnityEditor.EditorApplication.CallbackFunction f = null;
f = () => { if (!UnityEngine.Application.isPlaying || s == null || s.boat == null) { UnityEditor.EditorApplication.update -= f; return; }
  if (UnityEngine.Time.frameCount == last) return; last = UnityEngine.Time.frameCount;
  var cam = s.view.transform; var deck = s.boat.transform.TransformPoint(s.Feet); var hull = s.boat.transform.up; var vu = cam.up;
  rows.Add(new double[] { clock.Elapsed.TotalSeconds, GameClock.Now, cam.position.x, cam.position.y, cam.position.z, deck.x, deck.y, deck.z, hull.x, hull.y, hull.z, vu.x, vu.y, vu.z, GameClock.Multiplier }); };
System.AppDomain.CurrentDomain.SetData("seated.hook", f);
UnityEditor.EditorApplication.update += f; return 1;`);
  await wait(seconds * 1000);
  const out = await ev(`var rows = (System.Collections.Generic.List<double[]>)System.AppDomain.CurrentDomain.GetData("seated.rows");
var f = (UnityEditor.EditorApplication.CallbackFunction)System.AppDomain.CurrentDomain.GetData("seated.hook"); UnityEditor.EditorApplication.update -= f;
var b = new System.Text.StringBuilder(); foreach (var r in rows) { for (int i = 0; i < r.Length; i++) { if (i > 0) b.Append(','); b.Append(r[i].ToString("0.#####", inv)); } b.Append(';'); } return b.ToString();`);
  const rows = out.split(';').filter(Boolean).map((l) => l.split(',').map(Number));
  return stats(what, rows);
}

const rms = (xs) => Math.sqrt(xs.reduce((a, x) => a + x * x, 0) / Math.max(1, xs.length));
const p95 = (xs) => { const s = xs.map(Math.abs).sort((a, b) => a - b); return s[Math.floor(0.95 * (s.length - 1))] ?? 0; };
const angle = (a, b) => { const d = a[0] * b[0] + a[1] * b[1] + a[2] * b[2]; return Math.acos(Math.max(-1, Math.min(1, d / Math.hypot(...a) / Math.hypot(...b)))) * 180 / Math.PI; };

function speeds(t, ys) {
  const v = [], a = [];
  for (let i = 1; i < t.length; i++) v.push({ t: (t[i] + t[i - 1]) / 2, v: (ys[i] - ys[i - 1]) / Math.max(1e-4, t[i] - t[i - 1]) });
  for (let i = 1; i < v.length; i++) a.push((v[i].v - v[i - 1].v) / Math.max(1e-4, v[i].t - v[i - 1].t));
  return { v: v.map((x) => x.v), a };
}

function smooth(t, ys, every = 0.1) {
  const ot = [], oy = [];
  let from = 0;
  for (let at = t[0]; at <= t[t.length - 1]; at += every) {
    while (from < t.length - 1 && t[from + 1] < at) from++;
    const k = Math.min(from + 1, t.length - 1), w = t[k] === t[from] ? 0 : (at - t[from]) / (t[k] - t[from]);
    ot.push(at); oy.push(ys[from] + (ys[k] - ys[from]) * Math.max(0, Math.min(1, w)));
  }
  return { t: ot, y: oy };
}

function stats(what, rows) {
  const t = rows.map((r) => r[0]);
  const eye = smooth(t, rows.map((r) => r[3])), deck = smooth(t, rows.map((r) => r[6]));
  const e = speeds(eye.t, eye.y), d = speeds(deck.t, deck.y);
  const turn = (k) => { const out = []; for (let i = 1; i < rows.length; i++) { const dt = rows[i][0] - rows[i - 1][0]; if (dt > 1e-4) out.push(angle(rows[i].slice(k, k + 3), rows[i - 1].slice(k, k + 3)) / dt); } return out; };
  const fps = rows.length / (t[t.length - 1] - t[0]);
  const times = rows[rows.length - 1][14];
  const r = {
    what, frames: rows.length, fps, times,
    eyeV: rms(e.v), eyeV95: p95(e.v), eyeA: rms(e.a), eyeA95: p95(e.a),
    deckV: rms(d.v), deckV95: p95(d.v), deckA: rms(d.a), deckA95: p95(d.a),
    viewTurn: rms(turn(11)), hullTurn: rms(turn(8)),
    rise: Math.max(...eye.y) - Math.min(...eye.y),
    step95: p95(rows.slice(1).map((x, i) => x[1] - rows[i][1])),
  };
  r.over = r.eyeV / Math.max(1e-6, r.deckV);
  return r;
}

const line = (r) => `| ${r.what} | ${r.times.toFixed(2)} | ${r.eyeV.toFixed(3)} (${r.eyeV95.toFixed(3)}) | ${r.deckV.toFixed(3)} (${r.deckV95.toFixed(3)}) | ${r.eyeA.toFixed(2)} (${r.eyeA95.toFixed(2)}) | ${r.deckA.toFixed(2)} (${r.deckA95.toFixed(2)}) | ${r.over.toFixed(2)} | ${r.viewTurn.toFixed(1)} | ${r.hullTurn.toFixed(1)} | ${r.rise.toFixed(2)} | ${r.fps.toFixed(0)} | ${r.step95.toFixed(3)} |`;

let ok = true;
const check = (good, text) => { console.log(`${good ? 'ok  ' : 'NOT '} ${text}`); ok = ok && good; };

try {
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && Castaway.Instance != null && Sailor.Mine != null && Hurrying.Instance != null' });
  await editor.evaluate('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the skip points ready' });
  await ev('SkyInScene.Handed.InScene.SetHour(10f); return 1;');
  await ev(`${still} Castaway.Instance.SkipToSea(); return 1;`);
  await wait(5000);
  const sea = await ev('return string.Format(inv, "the sea {0:0.00} m (significant), wind level {1:0.0}", SeaInScene.Handed.InScene.Waves.SignificantHeight, SeaInScene.Handed.InScene.weather.windStrength);');
  console.log(`on the open sea at 10:00, aboard the raft: ${sea}; ${seconds} s of real time each`);
  const rows = [];
  rows.push(await record('kneeling, at once'));
  await ev('hurry.enabled = false; GameClock.SetMultiplier(1f); s.TestRest(); return 1;');
  await wait(1500);
  const pose = await ev('return s.Pose + (s.OnEdge ? " on the edge" : " in the middle");');
  rows.push(await record(`sitting (${pose}), at once`));
  await ev('hurry.enabled = true; return 1;');
  await wait(10000);
  console.log(`the hurry after 10 s sitting: ${await ev('return string.Format(inv, "{0:0.00} times, its top {1:0.0}", hurry.hurry.Times, hurry.hurry.Most);')}`);
  rows.push(await record(`sitting (${pose}), hurried`));
  console.log('| aboard | times | eyes up-down m/s RMS (95%) | deck m/s | eyes m/s2 | deck m/s2 | eyes over deck | view turns deg/s | hull turns deg/s | eyes rise and fall m | frames/s | world s a frame (95%) |');
  console.log('|---|---|---|---|---|---|---|---|---|---|---|---|');
  for (const r of rows) console.log(line(r));
  const [kneel, sit, hurried] = rows;
  check(sit.over <= 1.001 && sit.eyeA < sit.deckA, `sitting at once, the eyes' up-down speed ${sit.over.toFixed(2)} times the deck's (no more than 1), their acceleration ${sit.eyeA.toFixed(2)} m/s2 under the deck's ${sit.deckA.toFixed(2)}`);
  check(hurried.over <= 1.001 && hurried.eyeA < hurried.deckA, `sitting hurried, the eyes' up-down speed ${hurried.over.toFixed(2)} times the deck's, their acceleration ${hurried.eyeA.toFixed(2)} m/s2 under the deck's ${hurried.deckA.toFixed(2)}`);
  check(hurried.step95 <= 0.25, `sitting hurried at ${hurried.times.toFixed(2)} times, 95% of frames carry at most ${hurried.step95.toFixed(3)} s of the world (0.25 the most)`);
  const share = (r) => r.viewTurn / Math.max(1e-6, r.hullTurn);
  check(share(hurried) <= share(sit) * 1.05, `sitting hurried, the view turns ${hurried.viewTurn.toFixed(1)} deg/s with the hull's ${hurried.hullTurn.toFixed(1)} (${share(hurried).toFixed(2)} of it), at once ${sit.viewTurn.toFixed(1)} with ${sit.hullTurn.toFixed(1)} (${share(sit).toFixed(2)}): no more of the hull's turning hurried`);
  console.log(`  kneeling for the record: the eyes ${kneel.over.toFixed(2)} times the deck's speed, the view ${kneel.viewTurn.toFixed(1)} deg/s`);
  if (film) {
    const out = path.resolve(film), frames = path.join(out, 'frames');
    mkdirSync(frames, { recursive: true });
    await ev('var t = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView"); foreach (var w in UnityEngine.Resources.FindObjectsOfTypeAll(t)) t.GetProperty("drawGizmos", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic).SetValue(w, false); return 1;');
    await ev(`var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); fm.show = false; var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.show = false; fm.Record(@"${frames}", 12f, 30f); return 1;`);
    await editor.until('return !UnityEngine.Object.FindFirstObjectByType<FrameMeter>().IsRecording;', { seconds: 400, what: 'the film finished' });
    const mp4 = path.join(out, 'seated-hurried.mp4');
    const r = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '30', '-i', path.join(frames, 'f%04d.jpg'), '-c:v', 'libx264', '-pix_fmt', 'yuv420p', '-crf', '28', mp4], { stdio: 'inherit' });
    console.log(r.status === 0 ? `    the film ${mp4} (${await ev('return string.Format(inv, "{0:0.00} times as fast", GameClock.Multiplier);')})` : '    ffmpeg failed: the frames are in ' + frames);
  }
} catch (e) {
  console.error(e?.message ?? String(e));
  ok = false;
} finally {
  await ev('if (hurry != null) hurry.enabled = true; GameClock.SetMultiplier(1f); return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
console.log(ok ? 'seated: as meant' : 'seated: NOT as meant');
process.exit(ok ? 0 : 1);
