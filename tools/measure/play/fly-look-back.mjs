#!/usr/bin/env node
// Flying and looking about (P03), in Play mode in the open Editor, in third person (--first: in first person): flown 20 m over the sea off the village's dock, then a scene each: flying ahead, the look turned back, flying up and down with the look, strafing, flying backward, and low over the sea looking up. Each scene samples how far the drawn camera is from one's own body (the line from the feet to the eyes, less ThirdPerson.BodyRoom) and whether the body is drawn, and fails if it is drawn with the camera in it. With --film <folder>: an MP4 a scene (ffmpeg) and a still of each.
import { mkdirSync, readdirSync, rmSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/play/fly-look-back.mjs [--first] [--film <folder>] [--only ahead,back,up,down,side,backward,low] [--verbose]
    a line a scene, then "fly look back: as meant" or "fly look back: NOT as meant"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const film = flag('--film', null);
const only = flag('--only', null)?.split(',');
const verbose = args.includes('--verbose');
const first = args.includes('--first');
const want = (name) => !only || only.includes(name);

const pre = `var s = Sailor.Mine; var sea = SeaInScene.Handed.InScene; var cam = UnityEngine.Camera.main.transform; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up;`;
const ev = async (code) => {
  const said = editor.text(await editor.evaluate(`${pre} ${code}`, { timeoutSeconds: 120 }));
  if (verbose) console.log(`    ${code.slice(0, 110).replace(/\s+/g, ' ')} => ${said}`);
  return said;
};
const gameSeconds = async (n) => { const t = Number(await ev('return GameClock.Time;')); await editor.until(`return GameClock.Time >= ${t + n}f;`, { seconds: n * 20 + 60, every: 100, what: `${n} s of play` }); };

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };
const sample = `var d = s.DrawnFrom; bool drawn = false; foreach (var r in s.Robot.GetComponentsInChildren<UnityEngine.SkinnedMeshRenderer>()) drawn |= r.enabled && !r.forceRenderingOff && r.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
return string.Format(inv, "{0:0.000} {1:0.000} {2:0.000} {3}", ThirdPerson.OffTheBody(d, cam.position, s.Robot.transform.position) - ThirdPerson.BodyRoom, s.DrawnBack, d.y - sea.HeightAt(d), drawn ? 1 : 0);`;

let framesDir = null;
async function startFilm(name) {
  if (!film) return;
  framesDir = path.resolve(film, `frames-${name}`);
  rmSync(framesDir, { recursive: true, force: true });
  mkdirSync(framesDir, { recursive: true });
  const dir = framesDir.replace(/\\/g, '/');
  await ev(`var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>();
System.Collections.IEnumerator Run() { UnityEngine.Time.captureFramerate = 30; int i = 0, k = 0; while (UnityEngine.Time.captureFramerate == 30 && i < 3000) { yield return new UnityEngine.WaitForEndOfFrame(); if (k++ % 3 != 0) continue; var tex = UnityEngine.ScreenCapture.CaptureScreenshotAsTexture(); System.IO.File.WriteAllBytes("${dir}/f" + i.ToString("00000") + ".jpg", tex.EncodeToJPG(80)); UnityEngine.Object.Destroy(tex); i++; } }
fm.StartCoroutine(Run()); return 1;`);
}
async function stopFilm(name) {
  if (!film) return;
  await editor.evaluate('UnityEngine.Time.captureFramerate = 0; return 1;');
  await new Promise((r) => setTimeout(r, 800));
  const n = readdirSync(framesDir).length;
  const out = path.resolve(film, `${name}.mp4`);
  const made = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '10', '-i', `${framesDir}/f%05d.jpg`, '-vf', 'scale=640:-2', '-c:v', 'libx264', '-preset', 'slow', '-crf', '30', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', out], { stdio: 'inherit' });
  const still = path.resolve(film, `${name}.jpg`);
  const mid = readdirSync(framesDir).sort()[Math.floor(n * 0.6)];
  if (mid) spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-i', path.join(framesDir, mid), '-vf', 'scale=640:-2', '-q:v', '6', still], { stdio: 'inherit' });
  console.log(made.status === 0 ? `    ${out}: ${n} frames` : `    ffmpeg failed; the frames are in ${framesDir}`);
  rmSync(framesDir, { recursive: true, force: true });
}

async function watch(seconds, each = 0.1) {
  const rows = [];
  for (let t = 0; t < seconds; t += each) {
    await gameSeconds(each);
    const [clear, back, overSea, drawn] = (await ev(sample)).split(' ').map(Number);
    rows.push({ clear, back, overSea, drawn: drawn === 1 });
  }
  return rows;
}

const scenes = [
  ['ahead', 'flying ahead, looking ahead', '0f', '0f', '0f, 1f', 20],
  ['back', 'flying ahead, the look turned back', '180f', '0f', '0f, 1f', 20],
  ['up', 'flying with the look turned up', '0f', '-70f', '0f, 1f', 20],
  ['down', 'flying with the look turned down', '0f', '60f', '0f, 1f', 40],
  ['side', 'flying sideways, looking ahead', '0f', '0f', '1f, 0f', 20],
  ['backward', 'flying backward, looking ahead', '0f', '0f', '0f, -1f', 20],
  ['low', 'low over the sea, the look turned up', '0f', '-70f', '0f, 0.3f', 1.2],
];

let kept = null;
try {
  if (film) await take('fly-look-back.mjs');
  await editor.ready();
  await editor.stopPlay().catch(() => { });
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null && Village.Instance != null && Sailor.Mine != null && Islands.Instance.Ready' });
  await editor.command('console clear');
  await ev('SkyInScene.Handed.InScene.SetHour(10f); var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.show = false; var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false; return 1;');
  kept = await ev(`var was = Settings.ThirdPerson; Settings.ThirdPerson = ${!first}; return was ? "1" : "0";`);
  await ev('s.Fly(true); return 1;');
  for (const [name, what, turn, pitch, move, high] of scenes) {
    if (!want(name)) continue;
    await ev(`s.TestMove(UnityEngine.Vector2.zero); var d = Village.Instance.DockHead; var off = new UnityEngine.Vector3(d.x, 0f, d.z) - Village.Instance.transform.position; off.y = 0f; var o = off.normalized; var at = d + o * 60f; at.y = sea.HeightAt(at) + ${high}f - s.standHeight; float yaw = UnityEngine.Mathf.Atan2(o.x, o.z) * UnityEngine.Mathf.Rad2Deg; s.Strand(at, yaw); var look = UnityEngine.Quaternion.Euler(${pitch}, yaw + ${turn}, 0f) * UnityEngine.Vector3.forward; s.TestLook(() => cam.position + look * 1000f); return 1;`);
    await gameSeconds(0.6);
    await ev(`s.TestMove(new UnityEngine.Vector2(${move})); return 1;`);
    await startFilm(name);
    const rows = await watch(name === 'low' ? 1.5 : 3);
    await stopFilm(name);
    const least = Math.min(...rows.map((r) => r.clear));
    const backs = rows.map((r) => r.back);
    const into = rows.filter((r) => r.drawn && r.clear < 0).length;
    check(into === 0, `${name}, ${what}: the body drawn in ${rows.filter((r) => r.drawn).length} of ${rows.length} samples, with the camera in it in ${into}; the camera ${least.toFixed(2)} m clear of it at the least, ${Math.min(...backs).toFixed(2)} to ${Math.max(...backs).toFixed(2)} m back, ${Math.min(...rows.map((r) => r.overSea)).toFixed(2)} m over the sea at the least`);
  }
  await ev('s.TestMove(UnityEngine.Vector2.zero); s.TestLook(() => null); s.Fly(false); return 1;');
  const errs = (await editor.gameErrors()).ours.filter((m) => !/NightSky/.test(m));
  check(errs.length === 0, `errors in the console (but the known Sky.NightSky one at Play's start, B250): ${errs.length}${errs.length ? ` (${String(errs[0]).slice(0, 160)})` : ''}`);
} catch (e) {
  console.error(e?.message ?? String(e));
  ok = false;
} finally {
  if (film) await editor.evaluate('UnityEngine.Time.captureFramerate = 0; return 1;').catch(() => { });
  if (kept !== null) await editor.evaluate(`Settings.ThirdPerson = ${kept === '1'}; return 1;`).catch(() => { });
  await editor.stopPlay().catch(() => { });
}
console.log(ok ? 'fly look back: as meant' : 'fly look back: NOT as meant');
process.exit(ok ? 0 : 1);
