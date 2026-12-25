#!/usr/bin/env node
// Hands in the sand (B216), checked in play: Play mode in the open Editor, begun wrecked, the sea calmed. The player sits on the dry sand looking down at it (down at the sand), and with the sticks and the hands as a player would: digs four handfuls from in front of the knees and pours them into a wall to the left, pushes a channel with the open right hand, pats the wall's top (a quick tap), carries a double handful, then stands. After each, the sand's total volume in the live square (read back from the GPU) against what it was, and the deepest and highest sand. With --film <folder>: an MP4 from one's own eyes (frames at 15 a second, played at 30).
import { mkdirSync, rmSync, readdirSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/land/sand-hands.mjs [--film <folder>]
    a line for each step, then "sand hands: as meant" or "sand hands: NOT as meant"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const filmTo = flag('--film', null);

const pre = `var s = Sailor.Mine; var sea = SeaInScene.Handed.InScene; var isles = Islands.Instance; var soft = SandPatch.Instance; var inv = System.Globalization.CultureInfo.InvariantCulture;
float Ground(UnityEngine.Vector3 p) => isles.HeightAt(new UnityEngine.Vector2(p.x, p.z));
UnityEngine.Vector3 Uphill(UnityEngine.Vector3 p) { float e = 0.5f; return new UnityEngine.Vector3(Ground(p + UnityEngine.Vector3.right * e) - Ground(p - UnityEngine.Vector3.right * e), 0f, Ground(p + UnityEngine.Vector3.forward * e) - Ground(p - UnityEngine.Vector3.forward * e)).normalized; }`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));
const P = (p) => `new UnityEngine.Vector3(${p.x}f, ${p.y}f, ${p.z}f)`;
const gameSeconds = async (n) => { const t = Number(await ev('return GameClock.Time;')); await editor.until(`return GameClock.Time >= ${t + n}f;`, { seconds: n * 10 + 60, every: 50, what: `${n} s of play` }); };
const still = 's.TestTake(null, UnityEngine.Vector2.zero); s.TestRun(false); s.TestMove(UnityEngine.Vector2.zero); s.TestAim(UnityEngine.Vector2.zero);';

const total = `var rt = UnityEngine.Shader.GetGlobalTexture("_SandPatchTex") as UnityEngine.RenderTexture; var rect = UnityEngine.Shader.GetGlobalVector("_SandPatchRect");
if (rt == null || rect.w < 0.5f) return "none";
var tex = new UnityEngine.Texture2D(rt.width, rt.height, UnityEngine.TextureFormat.RGFloat, false, true);
var was = UnityEngine.RenderTexture.active; UnityEngine.RenderTexture.active = rt; tex.ReadPixels(new UnityEngine.Rect(0, 0, rt.width, rt.height), 0, 0); UnityEngine.RenderTexture.active = was;
var px = tex.GetPixelData<UnityEngine.Vector2>(0); double sum = 0.0; float low = 0f, high = 0f;
for (int k = 0; k < px.Length; k++) { sum += px[k].x; low = UnityEngine.Mathf.Min(low, px[k].x); high = UnityEngine.Mathf.Max(high, px[k].x); }
UnityEngine.Object.Destroy(tex);
return string.Format(inv, "{0:0.0000000} {1:0.000} {2:0.000}", sum * SandPatchPlan.Texel * SandPatchPlan.Texel, low, high);`;

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };
let filming = false, start = 0;
const framesDir = filmTo ? path.resolve(filmTo, 'frames') : null;
const sand = async () => { const [v, low, high] = (await ev(total)).split(' ').map(Number); return { v, low, high }; };
const after = async (what) => {
  await gameSeconds(1.5);
  const now = await sand();
  const moved = now.v - start;
  check(Math.abs(moved) < 0.00005, `${what}: the sand's total ${(moved * 1e6).toFixed(1)} cm3 from what it was (a handful is ${0.0005 * 1e6} cm3); deepest ${now.low} m, highest ${now.high} m`);
  return now;
};
const hands = (l, r) => ev(`s.TestHands(${l}, ${r}); return 1;`);
const stick = (x, y) => ev(`s.TestMove(new UnityEngine.Vector2(${x}f, ${y}f)); return 1;`);
const aim = (x, y) => ev(`s.TestAim(new UnityEngine.Vector2(${x}f, ${y}f)); return 1;`);

try {
  if (filmTo) await take('sand-hands.mjs');
  await editor.ready();
  await editor.stopPlay().catch(() => { });
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null && Castaway.Instance != null && Sailor.Mine != null && Sandcastles.Instance != null && SandPatch.Instance != null' });
  await ev('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip && Islands.Instance != null && Islands.Instance.Ready;', { seconds: 120, what: 'the start ready on the beach' });
  await ev(`${still} s.TestLook(() => null); SkyInScene.Handed.InScene.SetHour(9.5f); SkyInScene.Handed.InScene.driveSea = false; var w = sea.weather; w.windStrength = 0f; w.gusts = 0f; w.swellHeight = 0f; sea.weather = w; return 1;`);
  await gameSeconds(3);
  const c = await ev(`var home = s.transform.position; var best = UnityEngine.Vector3.zero; float bestD = 1e9f;
for (int i = -40; i <= 40; i++) for (int j = -40; j <= 40; j++) { var q = home + new UnityEngine.Vector3(i * 0.5f, 0f, j * 0.5f); q.y = Ground(q); if (UnityEngine.Mathf.Abs(q.y - (sea.transform.position.y + 1.2f)) > 0.05f) continue; var part = isles.GroundPartAt(new UnityEngine.Vector2(q.x, q.z)); if (part == null || LandLook.SandAt(new UnityEngine.Vector2(q.x - part.transform.position.x, q.z - part.transform.position.z), q.y, 0.95f) < 0.6f) continue; float d = (q - home).sqrMagnitude; if (d < bestD) { bestD = d; best = q; } }
return bestD > 1e8f ? "none" : string.Format(inv, "{0:0.00} {1:0.000} {2:0.00}", best.x, best.y, best.z);`);
  check(c !== 'none', `a place on the dry sand 1.2 m above the still water (${c})`);
  const [x, y, z] = c.split(' ').map(Number);
  const at = { x, y, z };
  await ev(`${still} var q = ${P(at)}; var u = Uphill(q); var feet = q + u * 0.55f; feet.y = Ground(feet); var d = q - feet; s.Strand(feet, UnityEngine.Mathf.Atan2(d.x, d.z) * UnityEngine.Mathf.Rad2Deg); s.TestLook(() => q); return 1;`);
  await gameSeconds(1);
  await ev('s.TestRest(); return 1;');
  await gameSeconds(1.5);
  check(editor.yes(await ev('return s.Digging;')), `sitting looking down at the sand, down at the sand: ${await ev('return s.Pose.ToString() + (s.Digging ? ", digging" : ", not digging");')}`);
  await ev('s.TestLook(() => null); return 1;');
  if (filmTo) {
    rmSync(framesDir, { recursive: true, force: true });
    mkdirSync(framesDir, { recursive: true });
    const dir = framesDir.replace(/\\/g, '/');
    await ev(`var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false; var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.show = false;
System.Collections.IEnumerator Run() { UnityEngine.Time.captureFramerate = 15; int i = 0; while (UnityEngine.Time.captureFramerate == 15 && i < 4000) { yield return new UnityEngine.WaitForEndOfFrame(); var tex = UnityEngine.ScreenCapture.CaptureScreenshotAsTexture(); System.IO.File.WriteAllBytes("${dir}/f" + i.ToString("00000") + ".jpg", tex.EncodeToJPG(85)); UnityEngine.Object.Destroy(tex); i++; } }
fm.StartCoroutine(Run()); return 1;`);
    filming = true;
  }
  await gameSeconds(0.5);
  start = (await sand()).v;
  for (let i = 0; i < 4; i++) {
    await hands(true, false);
    await gameSeconds(0.3);
    await stick(-1, 0.15 * (i - 1.5));
    await gameSeconds(0.45);
    await stick(0, 0);
    await hands(false, false);
    await gameSeconds(0.8);
    await stick(1, -0.15 * (i - 1.5));
    await gameSeconds(0.45);
    await stick(0, 0);
  }
  const dug = await after('four handfuls dug and poured into a wall to the left');
  check(dug.low < -0.02 && dug.high > 0.02, `a hollow ${dug.low} m and a wall ${dug.high} m`);
  await aim(0, -3);
  await gameSeconds(0.2);
  await aim(0, 0);
  for (let i = 0; i < 3; i++) {
    await aim(0, 1.2);
    await gameSeconds(0.5);
    await aim(0, -1.2);
    await gameSeconds(0.5);
  }
  await aim(0, 0);
  await after('a channel pushed with the open right hand');
  await stick(-1, 0);
  await gameSeconds(0.45);
  await stick(0, 0);
  for (let i = 0; i < 3; i++) {
    await hands(true, false);
    await hands(false, false);
    await gameSeconds(0.4);
  }
  await after('the wall patted three times');
  await stick(1, 0);
  await aim(-2, 0);
  await gameSeconds(0.3);
  await stick(0, 0);
  await aim(0, 0);
  await hands(true, true);
  await gameSeconds(0.4);
  const carried = Number(await ev('return s.Sand.Carried.ToString("0.0000000", inv);'));
  check(Math.abs(carried - 0.001) < 1e-6, `a double handful carried: ${(carried * 1e6).toFixed(0)} cm3`);
  await stick(0, 1);
  await aim(0, 2);
  await gameSeconds(0.4);
  await stick(0, 0);
  await aim(0, 0);
  await hands(false, false);
  await after('the double handful poured ahead');
  await ev('s.TestJump(); return 1;');
  await gameSeconds(1);
  check(!editor.yes(await ev('return s.Digging;')), `a jump stands up and gives the sticks back: ${await ev('return s.Pose.ToString();')}`);
  const { ours: all, renderGraph } = await editor.gameErrors();
  const ours = all.filter((m) => !/Pipeline: unhandled error serving/.test(m));
  check(ours.length === 0, `errors in the console: ${ours.length}${ours.length ? ` (${String(ours[0]).slice(0, 160)})` : ''} (the Editor's own render graph errors, B203: ${renderGraph})`);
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
  const out = path.resolve(filmTo, 'sand-hands-eyes.mp4');
  const made = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '30', '-i', `${framesDir}/f%05d.jpg`, '-vf', `scale=960:-2${process.platform === 'darwin' ? '' : ''}`, '-c:v', 'libx264', '-preset', 'slow', '-crf', '30', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', out], { stdio: 'inherit' });
  if (made.status === 0) rmSync(framesDir, { recursive: true, force: true });
  console.log(made.status === 0 ? `${out}: ${n} frames, twice as fast` : `ffmpeg failed; the frames are in ${framesDir}`);
}
console.log(ok ? 'sand hands: as meant' : 'sand hands: NOT as meant');
process.exit(ok ? 0 : 1);
