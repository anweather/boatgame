#!/usr/bin/env node
// The third person view at a house (P02), checked in play: the city's own scene played in the open Editor, third person set, and the player walked into a house's door, stood with its back to the house looking level and down, turned all the way round at its corner, and walked along its long wall; every sample of where the camera draws from is tested against every building as drawn (its walls' box and its roof, eaves and all), and the feet against its walls. --film <folder>: an MP4 of the walk and a still of its middle, from the drawn camera.
import { mkdirSync, readdirSync, rmSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/play/house-view.mjs [--film <folder>] [--keep-open]
    the house walked to, a line a stage, then "house view: as meant" or "house view: NOT as meant"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const film = flag('--film', null);
const city = 'Assets/Boat/Scenes/Modules/City.unity';
const world = 'Assets/Boat/Scenes/SailingTest.unity';

const pre = `var c = CityScene.Instance; var p = c.Plan; var s = Sailor.Mine; var cam = UnityEngine.Camera.main.transform; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up;
UnityEngine.Vector3 Flat(UnityEngine.Vector3 d) { d.y = 0f; return d; }
float Yaw(UnityEngine.Vector3 d) => UnityEngine.Mathf.Atan2(d.x, d.z) * UnityEngine.Mathf.Rad2Deg;
System.Collections.Generic.List<(CityPlot plot, CityBlocks.Block block)> Houses() { var l = new System.Collections.Generic.List<(CityPlot, CityBlocks.Block)>(); int j = 0; foreach (var q in p.plots) { if (!CityBlocks.Drawn(q) || q.BuildingWidth < 0.5f || q.BuildingDepth < 0.5f) continue; if (j < c.Blocks.blocks.Count) l.Add((q, c.Blocks.blocks[j++])); } return l; }
int In(CityPlot q, CityBlocks.Block b, UnityEngine.Vector3 at, float margin) { var f = q.front.normalized; var sd = new UnityEngine.Vector2(f.y, -f.x); var loc = new UnityEngine.Vector2(at.x - c.Centre.x, at.z - c.Centre.y) - q.Building; float u = UnityEngine.Mathf.Abs(UnityEngine.Vector2.Dot(loc, sd)), v = UnityEngine.Mathf.Abs(UnityEngine.Vector2.Dot(loc, f)); float w = q.BuildingWidth * 0.5f, d = q.BuildingDepth * 0.5f, top = b.centre.y + b.size.y * 0.5f, foot = b.centre.y - b.size.y * 0.5f; if (!b.open && u < w - margin && v < d - margin && at.y > foot && at.y < top - margin) return 1; if (CityBlocks.FlatRoof(q)) return u < w + 0.2f - margin && v < d + 0.2f - margin && at.y > top && at.y < top + 0.4f ? 2 : 0; float e = 0.3f; if (u > w + e - margin || v > d + e - margin || at.y < top) return 0; float roof = top + (d + e - v) * (d * CityBlocks.RoofPitch) / (d + e); return at.y < roof - margin ? 2 : 0; }
int InAny(UnityEngine.Vector3 at, float margin) { foreach (var (q, b) in Houses()) { int k = In(q, b, at, margin); if (k != 0) return k; } return 0; }`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`, { timeoutSeconds: 180 }));

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };

let framesDir = null;
async function startFilm() {
  if (!film) return;
  framesDir = path.resolve(film, 'frames-house');
  rmSync(framesDir, { recursive: true, force: true });
  mkdirSync(framesDir, { recursive: true });
  const dir = framesDir.replace(/\\/g, '/');
  await editor.evaluate(`var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>();
System.Collections.IEnumerator Run() { UnityEngine.Time.captureFramerate = 30; int i = 0, k = 0; while (UnityEngine.Time.captureFramerate == 30 && i < 3000) { yield return new UnityEngine.WaitForEndOfFrame(); if (k++ % 3 != 0) continue; var tex = UnityEngine.ScreenCapture.CaptureScreenshotAsTexture(); System.IO.File.WriteAllBytes("${dir}/f" + i.ToString("00000") + ".jpg", tex.EncodeToJPG(80)); UnityEngine.Object.Destroy(tex); i++; } }
fm.StartCoroutine(Run()); return 1;`);
}
async function stopFilm() {
  if (!film) return;
  await editor.evaluate('UnityEngine.Time.captureFramerate = 0; return 1;');
  await new Promise((r) => setTimeout(r, 800));
  const frames = readdirSync(framesDir).sort();
  const out = path.resolve(film, 'house.mp4');
  const made = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '10', '-i', `${framesDir}/f%05d.jpg`, '-vf', 'scale=640:-2', '-c:v', 'libx264', '-preset', 'slow', '-crf', '32', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', out], { stdio: 'inherit' });
  for (const [name, at] of [['house-start', 0.1], ['house-door', 0.3], ['house-middle', 0.5], ['house-wall', 0.85]]) {
    const f = frames[Math.floor(frames.length * at)];
    if (f) spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-i', path.join(framesDir, f), '-vf', 'scale=640:-2', '-q:v', '5', path.resolve(film, `${name}.jpg`)], { stdio: 'inherit' });
  }
  console.log(made.status === 0 ? `    ${out}: ${frames.length} frames` : `    ffmpeg failed; the frames are in ${framesDir}`);
  if (made.status === 0) rmSync(framesDir, { recursive: true, force: true });
}

const sample = 'var d = s.DrawnFrom; var f = s.transform.position; int feet = 0; foreach (var (q, b) in Houses()) if (!b.open && In(q, b, f + up * 0.5f, 0.05f) == 1) feet = 1; return string.Format(inv, "{0} {1} {2:0.00}", InAny(d, 0.02f), feet, s.DrawnBack);';
const rows = [];
async function watch(stage, seconds) {
  const all = [];
  const frames = Math.round(seconds * 10);
  for (let i = 0; i < frames; i++) {
    await editor.frames(3);
    const [cam, feet, back] = (await ev(sample)).split(' ');
    all.push({ stage, cam: Number(cam), feet: Number(feet), back: Number(back) });
  }
  const walls = all.filter((r) => r.cam === 1).length, roofs = all.filter((r) => r.cam === 2).length, feet = all.filter((r) => r.feet).length;
  console.log(`     ${stage}: ${all.length} samples, the camera in a wall ${walls}, in a roof ${roofs}, the feet inside a house's walls ${feet}; the camera ${Math.min(...all.map((r) => r.back)).toFixed(2)} to ${Math.max(...all.map((r) => r.back)).toFixed(2)} m back`);
  rows.push(...all);
}

let done = false;
try {
  if (film) await take('house-view.mjs');
  await editor.ready();
  if (await editor.playing()) await editor.stopPlay();
  await editor.evaluate(`UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${city}"); return 1;`);
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 1f && CityScene.Instance != null' });
  await editor.until('return CityScene.Instance.Arrived;', { seconds: 300, every: 1000, what: 'the city laid and the player on its quay' });
  await ev('SkyInScene.Handed.InScene.ShiftHour(UnityEngine.Mathf.Repeat(10f - SkyInScene.Handed.InScene.hour, 24f)); var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.show = false; var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false; Settings.ThirdPerson = true; return 1;');
  const house = await ev(`var quay = c.QuayMiddle(); float best = float.MaxValue; int pick = -1; var hs = Houses(); float sea = SeaInScene.Handed.InScene.level;
for (int i = 0; i < hs.Count; i++) { var (q, b) = hs[i]; if (b.open || CityBlocks.FlatRoof(q) || q.BuildingDepth - q.BuildingWidth < 3f) continue; var f = q.front.normalized; var door = q.Building + f * (q.BuildingDepth * 0.5f + 6f); var dw = c.World(new UnityEngine.Vector3(door.x, c.GroundLocal(door), door.y)); if (c.GroundLocal(door) < sea + 0.8f || InAny(dw + up, 0f) != 0) continue; float dist = (dw - quay).magnitude; if (dist < best) { best = dist; pick = i; } }
var (hq, hb) = hs[pick]; return string.Format(inv, "{0} {1:0.0} {2:0.0} {3:0} {4}", pick, hq.BuildingWidth, hq.BuildingDepth, best, hq.type.name);`);
  const [pick, w, d, far, ...name] = house.split(' ');
  console.log(`the house: ${name.join(' ')}, ${w} m wide and ${d} m deep, ${far} m from the quay's middle (number ${pick})`);
  const H = `var (hq, hb) = Houses()[${pick}]; var hf = hq.front.normalized; var F = new UnityEngine.Vector3(hf.x, 0f, hf.y); var S = new UnityEngine.Vector3(hf.y, 0f, -hf.x); UnityEngine.Vector3 At(float side, float front) { var l = hq.Building + new UnityEngine.Vector2(S.x, S.z) * side + hf * front; return c.World(new UnityEngine.Vector3(l.x, c.GroundLocal(l) + 0.05f, l.y)); } float hw = hq.BuildingWidth * 0.5f, hd = hq.BuildingDepth * 0.5f;`;
  await ev(`${H} s.Strand(At(0f, hd + 6f), Yaw(-F)); s.TestMove(UnityEngine.Vector2.zero); s.TestLook(() => At(0f, 0f) + up * 1.5f); return 1;`);
  await editor.until('return Islands.Instance.Ready;', { seconds: 120, every: 500, what: 'the island raised' }).catch(() => 0);
  await editor.frames(30);
  await startFilm();
  await ev('s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;');
  await watch('walked into the door', 5);
  await ev(`${H} s.TestMove(UnityEngine.Vector2.zero); s.TestLook(() => s.transform.position + F * 10f + up * 1.5f); return 1;`);
  await watch('the back to the house, looking out level', 2);
  await ev(`${H} s.TestLook(() => s.transform.position + F * 3f - up * 2f); return 1;`);
  await watch('the back to the house, looking down', 2);
  await ev(`${H} var at = At(hw + 0.45f, hd + 0.45f); s.Strand(at, Yaw(-F)); s.TestLook(() => null); return 1;`);
  await editor.frames(10);
  for (let a = 0; a < 360; a += 45) {
    await ev(`${H} var dir = UnityEngine.Quaternion.Euler(0f, ${a}f, 0f) * F; s.TestLook(() => s.transform.position + dir * 10f + up * 0.5f); return 1;`);
    await watch(`at its corner, looking ${a} degrees round`, 0.6);
  }
  await ev(`${H} s.Strand(At(hw + 0.6f, hd - 0.5f), Yaw(-F)); s.TestLook(() => s.transform.position - F * 10f - S * 4f + up * 1f); s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;`);
  await watch('along its long wall, looking ahead and a little toward it', 5);
  await ev('s.TestMove(UnityEngine.Vector2.zero); return 1;');
  await stopFilm();

  const walls = rows.filter((r) => r.cam === 1).length, roofs = rows.filter((r) => r.cam === 2).length, feet = rows.filter((r) => r.feet).length;
  check(walls + roofs === 0, `the camera inside a building as drawn: ${walls + roofs} of ${rows.length} samples (${walls} in a wall, ${roofs} in a roof)`);
  check(feet === 0, `the feet inside a house's drawn walls: ${feet} of ${rows.length} samples`);
  const errs = (await editor.gameErrors()).ours.filter((m) => !/NightSky/.test(m));
  check(errs.length === 0, `errors in the console (but the known Sky.NightSky one): ${errs.length}${errs.length ? ` (${String(errs[0]).slice(0, 160)})` : ''}`);
  done = true;
} catch (e) {
  console.error(e?.message ?? String(e));
} finally {
  if (film) await editor.evaluate('UnityEngine.Time.captureFramerate = 0; return 1;').catch(() => { });
  await editor.evaluate('Settings.Load(); return 1;').catch(() => { });
  if (!args.includes('--keep-open')) {
    await editor.stopPlay().catch(() => { });
    await editor.evaluate(`UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${world}"); return 1;`).catch(() => { });
  }
}
console.log(done && ok ? 'house view: as meant' : 'house view: NOT as meant');
process.exit(done && ok ? 0 : 1);
