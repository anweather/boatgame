#!/usr/bin/env node
// Soft sand, checked in play (B209): Play mode in the open Editor, begun wrecked, the sea calmed. The player scoops a mound on the sand (the hollows it is dug from round it), walks through it leaving prints, walks 40 m away along the beach (the square of soft sand moves on and keeps what was dug) and comes back; then the swell comes back over a scoop low on the beach. Prints the sand's height (over the beach's ground) at each step, from the GPU's square, and with --film <folder> films it (frames and an MP4, the camera over the player's shoulder).
import { mkdirSync, rmSync, readdirSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/land/sand.mjs [--film <folder>] [--verbose]
    scoop, walk through, go and come back, the sea over it; then "sand: as meant" or "sand: NOT as meant"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const filmTo = flag('--film', null);
const verbose = args.includes('--verbose');

const pre = `var s = Sailor.Mine; var sea = SeaInScene.Handed.InScene; var isles = Islands.Instance; var castles = Sandcastles.Instance; var book = castles.Book; var soft = SandPatch.Instance; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up;
float Ground(UnityEngine.Vector3 p) => isles.HeightAt(new UnityEngine.Vector2(p.x, p.z));
UnityEngine.Vector3 Uphill(UnityEngine.Vector3 p) { float e = 0.5f; return new UnityEngine.Vector3(Ground(p + UnityEngine.Vector3.right * e) - Ground(p - UnityEngine.Vector3.right * e), 0f, Ground(p + UnityEngine.Vector3.forward * e) - Ground(p - UnityEngine.Vector3.forward * e)).normalized; }`;
const ev = async (code) => {
  const said = editor.text(await editor.evaluate(`${pre} ${code}`));
  if (verbose) console.log(`    ${code.slice(0, 110).replace(/\s+/g, ' ')} => ${said}`);
  return said;
};
const still = 's.TestClose(false); s.TestTake(null, UnityEngine.Vector2.zero); s.TestRun(false); s.TestLook(() => null); s.TestMove(UnityEngine.Vector2.zero);';
const hold = (wind, gusts, swell) => `SkyInScene.Handed.InScene.driveSea = false; var w = sea.weather; w.windStrength = ${wind}f; w.gusts = ${gusts}f; w.swellHeight = ${swell}f; sea.weather = w;`;
const P = (p) => `new UnityEngine.Vector3(${p.x}f, ${p.y}f, ${p.z}f)`;
const gameSeconds = async (n) => { const t = Number(await ev('return GameClock.Time;')); await editor.until(`return GameClock.Time >= ${t + n}f;`, { seconds: n * 10 + 60, every: 100, what: `${n} s of play` }); };

const readSand = (points) => `var rt = UnityEngine.Shader.GetGlobalTexture("_SandPatchTex") as UnityEngine.RenderTexture; var rect = UnityEngine.Shader.GetGlobalVector("_SandPatchRect");
if (rt == null || rect.w < 0.5f) return "none";
var tex = new UnityEngine.Texture2D(rt.width, rt.height, UnityEngine.TextureFormat.RGFloat, false, true);
var was = UnityEngine.RenderTexture.active; UnityEngine.RenderTexture.active = rt; tex.ReadPixels(new UnityEngine.Rect(0, 0, rt.width, rt.height), 0, 0); UnityEngine.RenderTexture.active = was;
var px = tex.GetPixelData<UnityEngine.Vector2>(0); var said = new System.Collections.Generic.List<string>();
foreach (var p in new UnityEngine.Vector3[] { ${points.map(P).join(', ')} }) { int i = UnityEngine.Mathf.FloorToInt((p.x - rect.x) * rect.z * rt.width), j = UnityEngine.Mathf.FloorToInt((p.z - rect.y) * rect.z * rt.height); said.Add(i < 0 || j < 0 || i >= rt.width || j >= rt.height ? "out" : px[j * rt.width + i].x.ToString("0.000", inv)); }
float low = 0f, high = 0f; for (int k = 0; k < px.Length; k++) { low = UnityEngine.Mathf.Min(low, px[k].x); high = UnityEngine.Mathf.Max(high, px[k].x); }
UnityEngine.Object.Destroy(tex);
return string.Join(" ", said) + " | " + low.ToString("0.000", inv) + " " + high.ToString("0.000", inv);`;

const spot = async (above, from = null) => {
  const c = await ev(`var home = ${from ? P(from) : 's.transform.position'}; var best = UnityEngine.Vector3.zero; float bestD = 1e9f;
for (int i = -40; i <= 40; i++) for (int j = -40; j <= 40; j++) { var q = home + new UnityEngine.Vector3(i * 0.5f, 0f, j * 0.5f); q.y = Ground(q); if (UnityEngine.Mathf.Abs(q.y - (sea.transform.position.y + ${above}f)) > 0.03f) continue; if (LandLook.SandAt(new UnityEngine.Vector2(q.x - isles.GroundPartAt(new UnityEngine.Vector2(q.x, q.z)).transform.position.x, q.z - isles.GroundPartAt(new UnityEngine.Vector2(q.x, q.z)).transform.position.z), q.y, 0.95f) < 0.6f) continue; float d = (q - home).sqrMagnitude; if (d < bestD) { bestD = d; best = q; } }
return bestD > 1e8f ? "none" : string.Format(inv, "{0:0.00} {1:0.000} {2:0.00}", best.x, best.y, best.z);`);
  if (c === 'none') return null;
  const [x, y, z] = c.split(' ').map(Number);
  return { x, y, z };
};
const standBy = async (p, back) => { await ev(`${still} var q = ${P(p)}; var u = Uphill(q); var feet = q + u * ${back}f; feet.y = Ground(feet); var d = q - feet; s.Strand(feet, UnityEngine.Mathf.Atan2(d.x, d.z) * UnityEngine.Mathf.Rad2Deg); s.TestLook(() => q); return 1;`); await editor.frames(5); };

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };
let filming = false;
const framesDir = filmTo ? path.resolve(filmTo, 'frames') : null;

try {
  await take('sand.mjs');
  await editor.ready();
  await editor.stopPlay().catch(() => { });
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null && Castaway.Instance != null && Sailor.Mine != null && Sandcastles.Instance != null && SandPatch.Instance != null' });
  await ev('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip && Islands.Instance != null && Islands.Instance.Ready;', { seconds: 120, what: 'the start ready on the beach' });
  await ev(`${still} SkyInScene.Handed.InScene.SetHour(9.5f); ${hold(0, 0, 0)} return 1;`);
  await editor.command('console clear');
  await gameSeconds(3);
  check((await ev('return soft.Live ? "live" : "not";')) === 'live', 'the soft sand is live on the beach');

  const at = await spot(0.9);
  check(at !== null, `a place on the sand 0.9 m above the still water${at ? ` (${at.x}, ${at.z})` : ''}`);
  if (filmTo) {
    rmSync(framesDir, { recursive: true, force: true });
    mkdirSync(framesDir, { recursive: true });
    const dir = framesDir.replace(/\\/g, '/');
    await ev(`var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false;
System.Collections.IEnumerator Run() { UnityEngine.Time.captureFramerate = 15; int i = 0; while (UnityEngine.Time.captureFramerate == 15 && i < 4000) { yield return new UnityEngine.WaitForEndOfFrame(); var tex = UnityEngine.ScreenCapture.CaptureScreenshotAsTexture(); System.IO.File.WriteAllBytes("${dir}/f" + i.ToString("00000") + ".jpg", tex.EncodeToJPG(85)); UnityEngine.Object.Destroy(tex); i++; } }
fm.StartCoroutine(Run()); return 1;`);
    filming = true;
  }
  await standBy(at, 1.4);
  await gameSeconds(1);
  const before = await ev(readSand([at]));
  const scoopFrom = Number(await ev('return castles.Scooped;'));
  await ev(`var q = ${P(at)}; s.TestLook(() => q); s.TestClose(true); return 1;`);
  await editor.until(`${pre} return castles.Scooped >= ${scoopFrom + 6};`, { seconds: 90, every: 100, what: 'six scoops' });
  await ev(`${still} return 1;`);
  await gameSeconds(3);
  const heapAt = await ev(`int hi = -1; float best = 1e9f; for (int i = 0; i < book.heaps.Count; i++) { float d = SandcastleBook.Flat(book.heaps[i].at, ${P(at)}); if (d < best) { best = d; hi = i; } } var h = book.heaps[hi]; return string.Format(inv, "{0:0.00} {1:0.000} {2:0.00} {3:0.00}", h.at.x, h.at.y, h.at.z, h.height);`);
  const [hx, hy, hz, hh] = heapAt.split(' ').map(Number);
  const heap = { x: hx, y: hy, z: hz };
  const toward = await ev(`var d = s.transform.position - ${P(heap)}; d.y = 0f; d.Normalize(); return string.Format(inv, "{0:0.000} {1:0.000}", d.x, d.z);`);
  const [dx, dz] = toward.split(' ').map(Number);
  const r = 0.3 + hh * 1.4;
  const moat = { x: heap.x + dx * (r + 0.25), y: heap.y, z: heap.z + dz * (r + 0.25) };
  const farSide = { x: heap.x - dx * (r + 0.25), y: heap.y, z: heap.z - dz * (r + 0.25) };
  const dug = (await ev(readSand([heap, moat, farSide]))).split(/[ |]+/).map(Number);
  console.log(`     before: ${before}; after six scoops: the middle ${dug[0]} m, the near side's hollow ${dug[1]} m, the far side ${dug[2]} m; the lowest and highest in the square ${dug[3]} and ${dug[4]} m`);
  check(dug[0] > hh * 0.7 && dug[0] < hh * 1.2, `the mound stands in the sand: ${dug[0]} m at its middle (the heap ${hh} m)`);
  check(dug[1] < -0.02 && dug[1] < dug[2], `dug from round it, deeper on the scooper's side: ${dug[1]} m near, ${dug[2]} m far`);

  await ev(`var q = ${P(heap)} - UnityEngine.Vector3.up * 0.5f; var away = ${P(heap)} + (${P(heap)} - s.transform.position) * 6f; s.TestLook(() => away); s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;`);
  await gameSeconds(4);
  await ev(`${still} return 1;`);
  const prints = Number(await ev('return soft.Stamped;'));
  check(prints > 4, `walked through it: ${prints} touches pressed into the sand so far`);

  const along = await ev(`var a = Uphill(${P(heap)}); var side = new UnityEngine.Vector3(a.z, 0f, -a.x); var far = ${P(heap)} + side * 40f; far.y = Ground(far); return string.Format(inv, "{0:0.00} {1:0.000} {2:0.00}", far.x, far.y, far.z);`);
  const [fx, fy, fz] = along.split(' ').map(Number);
  await ev(`var at2 = new UnityEngine.Vector3(${fx}f, ${fy}f, ${fz}f); s.Strand(at2, 0f); return 1;`);
  await gameSeconds(3);
  const away = await ev(readSand([heap]));
  check(away.startsWith('out'), `40 m along the beach the square has moved on: the mound's place ${away.split(' ')[0]}`);
  await standBy(heap, 2.2);
  await gameSeconds(3);
  const back = (await ev(readSand([heap, moat]))).split(/[ |]+/).map(Number);
  check(back[0] > dug[0] * 0.7 && back[1] < -0.01, `back again: the mound ${back[0]} m and the hollow ${back[1]} m, kept in the lasting sand`);

  const low = await spot(0.05, heap);
  check(low !== null, 'a place just above the still water');
  if (low) {
    await standBy(low, 1.4);
    const f2 = Number(await ev('return castles.Scooped;'));
    await ev(`var q = ${P(low)}; s.TestLook(() => q); s.TestClose(true); return 1;`);
    await editor.until(`${pre} return castles.Scooped >= ${f2 + 3};`, { seconds: 60, every: 100, what: 'three scoops low down' });
    await ev(`${still} return 1;`);
    await gameSeconds(1);
    const lowDug = Number((await ev(readSand([low]))).split(' ')[0]);
    await standBy(low, 3.5);
    await ev(`${hold(2, 0.15, 1.2)} return 1;`);
    await gameSeconds(30);
    const washed = Number((await ev(readSand([low]))).split(' ')[0]);
    check(Math.abs(washed) < Math.abs(lowDug) * 0.5, `the sea over it: the low mound ${lowDug} m, after 30 s of waves ${washed} m`);
  }
  const errs = (await editor.errors()).filter((m) => !/Starter Assets|RobotKit|UnityEditor\.Search|Failed to handle \/api\//.test(m));
  check(errs.length === 0, `errors in the console: ${errs.length}${errs.length ? ` (${String(errs[0]).slice(0, 160)})` : ''}`);
} catch (e) {
  editor.fail(e);
  ok = false;
} finally {
  if (filming) await editor.evaluate('UnityEngine.Time.captureFramerate = 0; return 1;').catch(() => { });
  await editor.evaluate('if (SkyInScene.Handed.InScene != null) SkyInScene.Handed.InScene.driveSea = true; return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
if (filmTo) {
  const n = readdirSync(framesDir).filter((f) => f.endsWith('.jpg')).length;
  const out = path.resolve(filmTo, 'sand.mp4');
  const made = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '30', '-i', `${framesDir}/f%05d.jpg`, '-vf', 'scale=960:-2', '-c:v', 'libx264', '-preset', 'slow', '-crf', '30', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', out], { stdio: 'inherit' });
  console.log(made.status === 0 ? `${out}: ${n} frames, twice as fast` : `ffmpeg failed; the frames are in ${framesDir}`);
}
console.log(ok ? 'sand: as meant' : 'sand: NOT as meant');
process.exit(ok ? 0 : 1);
