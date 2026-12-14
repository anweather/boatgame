#!/usr/bin/env node
// The ice wall's calving and a meteor's bite pictured the same way each look round (W27), in Play mode in the open Editor: seed 1's calving at x -105952 (it falls at 2435.6 s of the world's clock) at its crack's first, middle and last stages from 100, 380 and 600 m in sun, and at 380 m under a grey sky, the slab breaking and its ice cloud; then a meteor cast at the face 600 m east of it, its bite at 100, 380 and 600 m in sun and grey, its chunks close and the brash at the foot. With --only ring: the calving's ring wave and then a meteor bite's filmed at real speed (30 frames a second of the game's own time) from 4 m over the sea to one side, the canoe 150 m off the face riding the calving's (ring-wave.mp4: 46 s filmed from 3 s before the fall, the fall's 13 s and the ring's last 16 s at the canoe kept, 29 s) and 110 m off for the bite's, so her meteor reaches the face (ring-wave-bite.mp4: the cast's 9 s and its ring's 18 s at the canoe, 27 s). Pictures at 2560x1440 into <folder>, named by view.
import { mkdirSync, readdirSync, rmSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';
import { clearEditorSaves } from '../../lib/machine.mjs';

const usage = `node tools/measure/meteor/ice-look.mjs <folder> [--only calving|bite|ring] [--views a,b] [--size 2560x1440] [--hour 15.5]
    ring (not in the plain run): the calving's and a meteor bite's ring waves filmed at real speed from low and to one side, the canoe 150 m off riding them, into <folder>/ring-wave.mp4 and ring-wave-bite.mp4`;
const args = process.argv.slice(2);
const option = (name, fallback) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : fallback; };
if (!args[0] || args[0].startsWith('--')) { console.log(usage); process.exit(2); }
const folder = path.resolve(args[0]).replace(/\\/g, '/');
const only = option('--only', null);
const viewsOnly = option('--views', null)?.split(',');
const hour = Number(option('--hour', 15.5));
const [width, height] = option('--size', '2560x1440').split('x').map(Number);
const calveX = -105952, fallsAt = 2435.6, biteX = calveX + 600;

const pre = `var inv = System.Globalization.CultureInfo.InvariantCulture; var canoe = (Sailor.Mine.boat as Boat) ?? (Boat)CanoeYard.Instance.LaunchNow(); if (Sailor.Mine.boat != canoe) Sailor.Mine.Board(canoe); int seed = FarFaces.Islands.Seed;
void Lay(UnityEngine.Vector3 at) { var pos = canoe.Afloat.Floating(SeaInScene.Handed, at); var rot = UnityEngine.Quaternion.LookRotation(UnityEngine.Vector3.forward); canoe.Body.position = pos; canoe.transform.position = pos; canoe.Body.rotation = rot; canoe.transform.rotation = rot; canoe.Body.linearVelocity = UnityEngine.Vector3.zero; canoe.Body.angularVelocity = UnityEngine.Vector3.zero; canoe.row = 0f; canoe.steer = 0f; Sailor.Mine.TestMove(UnityEngine.Vector2.zero); }
void Sky(bool grey) { var sky = SkyInScene.Handed.InScene; sky.SetHour(${hour}f); var w = new WeatherCells.Local(); w.overcast = grey ? 0.9f : 0f; w.humidity = grey ? 0.6f : 0.12f; sky.force = w; }
void Shot(string name, UnityEngine.Vector3 at, UnityEngine.Vector3 focus, float fov) { var g = new UnityEngine.GameObject("W27 look"); var c = g.AddComponent<UnityEngine.Camera>(); c.CopyFrom(UnityEngine.Camera.main); c.fieldOfView = fov; c.farClipPlane = 30000f; var rt = new UnityEngine.RenderTexture(${width}, ${height}, 24); c.targetTexture = rt; g.transform.SetPositionAndRotation(at, UnityEngine.Quaternion.LookRotation(focus - at)); c.Render(); UnityEngine.RenderTexture.active = rt; var tex = new UnityEngine.Texture2D(${width}, ${height}, UnityEngine.TextureFormat.RGB24, false); tex.ReadPixels(new UnityEngine.Rect(0, 0, ${width}, ${height}), 0, 0); tex.Apply(); UnityEngine.RenderTexture.active = null; System.IO.File.WriteAllBytes("${folder}/" + name + ".jpg", tex.EncodeToJPG(92)); c.targetTexture = null; rt.Release(); UnityEngine.Object.Destroy(rt); UnityEngine.Object.Destroy(tex); UnityEngine.Object.Destroy(g); }`;
const r = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`, { timeoutSeconds: 120 }));
const gameSeconds = async (n) => { const t = Number(await r('return GameClock.Time.ToString(inv);')); await editor.until(`return GameClock.Time >= ${t + n}f;`, { seconds: n * 30 + 120, every: 250, what: `${n} s of play` }); };
const wanted = (name) => !viewsOnly || viewsOnly.includes(name);

async function shots(x, list) {
  for (const v of list) {
    if (!wanted(v.name)) continue;
    await r(`float face = IceBreaks.Face(seed, ${x}f, GameClock.World, IceBreaks.SeenNow(seed, ${x}f, 400f, GameClock.World).active); Shot("${v.name}", new UnityEngine.Vector3(${x}f + ${v.side}f, ${v.up}f, face - ${v.off}f), new UnityEngine.Vector3(${x}f + ${v.lookSide ?? 0}f, ${v.lookUp}f, face), ${v.fov}f); return 1;`);
    console.log(`  ${v.name}`);
  }
}

const around = (tag) => [
  { name: `${tag}-100`, off: 100, side: -45, up: 4, lookUp: 42, fov: 60 },
  { name: `${tag}-380`, off: 380, side: 0, up: 5, lookUp: 79, fov: 60 },
  { name: `${tag}-600`, off: 600, side: 0, up: 5, lookUp: 89, fov: 60 },
];

async function calving() {
  await r(`Sky(false); float face = IceWall.FaceZ(seed, ${calveX}f); Lay(new UnityEngine.Vector3(${calveX}f - 200f, 0f, face - 300f)); return 1;`);
  for (const [tag, before] of [['crack-first', 80], ['crack-mid', 45], ['crack-late', 12], ['crack-last', 4]]) {
    await r(`GameClock.MoveWorldTo(${fallsAt - before}); return 1;`);
    await gameSeconds(1.5);
    console.log(`${tag}: ${before} s before the fall`);
    await shots(calveX, around(tag));
  }
  await r(`Sky(true); GameClock.MoveWorldTo(${fallsAt - 12}); return 1;`);
  await gameSeconds(2);
  await shots(calveX, [{ name: 'crack-late-grey-380', off: 380, side: 0, up: 5, lookUp: 79, fov: 60 }]);
  await r(`Sky(false); GameClock.MoveWorldTo(${fallsAt - 6}); return 1;`);
  await gameSeconds(6 + 2.5);
  await shots(calveX, [{ name: 'fall-380', off: 380, side: -120, up: 6, lookUp: 30, fov: 40 }]);
  await gameSeconds(4);
  await shots(calveX, [{ name: 'cloud-380', off: 380, side: -120, up: 6, lookUp: 25, fov: 40 }, { name: 'cloud-100', off: 130, side: -60, up: 5, lookUp: 25, fov: 60 }]);
  await gameSeconds(14);
  await shots(calveX, [{ name: 'blocks-60', off: 75, side: -40, up: 5, lookUp: 6, lookSide: 0, fov: 55 }]);
}

async function bite() {
  await r(`Sky(false); GameClock.MoveWorldTo(${fallsAt + 400}); float face = IceWall.FaceZ(seed, ${biteX}f); Lay(new UnityEngine.Vector3(${biteX}f, 0f, face - 100f)); return 1;`);
  await gameSeconds(4);
  const n0 = Number(await r('return IceStrikes.Bitten.ToString(inv);'));
  await r(`float face = IceWall.FaceZ(seed, ${biteX}f); Meteors.Here.Cast(canoe.transform.position + UnityEngine.Vector3.up * 2f, new UnityEngine.Vector3(${biteX}f, 30f, face - 1f)); return 1;`);
  await editor.until(`return IceStrikes.Bitten > ${n0};`, { seconds: 60, every: 200, what: 'the meteor landing on the wall' });
  console.log(`bitten: ${await r('var b = IceStrikes.LastBite.Value; return string.Format(inv, "{0:0.0} m wide, {1:0.0} m deep", b.width, b.depth);')}`);
  await gameSeconds(1.5);
  await shots(biteX, [{ name: 'bite-break-100', off: 120, side: -50, up: 4, lookUp: 30, fov: 60 }]);
  await gameSeconds(3);
  await shots(biteX, [{ name: 'bite-cloud-380', off: 380, side: -120, up: 6, lookUp: 25, fov: 40 }]);
  await gameSeconds(20);
  await shots(biteX, [{ name: 'bite-chunks-40', off: 55, side: -30, up: 4, lookUp: 4, fov: 55 }]);
  await gameSeconds(50);
  await shots(biteX, around('bite'));
  await r('Sky(true); return 1;');
  await gameSeconds(2);
  await shots(biteX, [{ name: 'bite-grey-380', off: 380, side: -120, up: 6, lookUp: 40, fov: 40 }, { name: 'bite-grey-100', off: 100, side: -45, up: 4, lookUp: 42, fov: 60 }]);
  await r('Sky(false); return 1;');
  await gameSeconds(1);
  await shots(biteX + 150, [{ name: 'brash-near', off: 30, side: 0, up: 3, lookUp: -2, lookSide: 10, fov: 60 }]);
}

async function film(name, seconds, setup, during, keep) {
  const dir = `${folder}/${name}-frames`;
  rmSync(dir, { recursive: true, force: true });
  mkdirSync(dir, { recursive: true });
  await r(setup);
  await gameSeconds(1.5);
  await r(`var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false; var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false;
var g = new UnityEngine.GameObject("W27 film"); var c = g.AddComponent<UnityEngine.Camera>(); c.CopyFrom(UnityEngine.Camera.main); c.fieldOfView = 50f; c.farClipPlane = 30000f; c.targetTexture = new UnityEngine.RenderTexture(1920, 1080, 24); c.enabled = false;
var tex = new UnityEngine.Texture2D(1920, 1080, UnityEngine.TextureFormat.RGB24, false);
System.AppDomain.CurrentDomain.SetData("w27.film", true);
System.Collections.IEnumerator Run() { UnityEngine.Time.captureFramerate = 30; int n = 0; while ((bool)System.AppDomain.CurrentDomain.GetData("w27.film") && n < ${Math.round(seconds * 30)}) { yield return new UnityEngine.WaitForEndOfFrame();
  var eye = (UnityEngine.Vector3)System.AppDomain.CurrentDomain.GetData("w27.eye"); var focus = (UnityEngine.Vector3)System.AppDomain.CurrentDomain.GetData("w27.focus");
  g.transform.SetPositionAndRotation(eye, UnityEngine.Quaternion.LookRotation(focus - eye)); c.Render(); UnityEngine.RenderTexture.active = c.targetTexture; tex.ReadPixels(new UnityEngine.Rect(0, 0, 1920, 1080), 0, 0); tex.Apply(); System.IO.File.WriteAllBytes("${dir}/f" + n.ToString("00000") + ".jpg", tex.EncodeToJPG(90)); n++; }
  System.AppDomain.CurrentDomain.SetData("w27.film", false); UnityEngine.RenderTexture.active = null; UnityEngine.Time.captureFramerate = 0; UnityEngine.Object.Destroy(g); }
fm.StartCoroutine(Run()); return 1;`);
  if (during) await during();
  await editor.until('return !(bool)System.AppDomain.CurrentDomain.GetData("w27.film");', { seconds: seconds * 40 + 120, every: 500, what: `the film ${name}` });
  const frames = readdirSync(dir).length;
  const cut = keep ? ['-vf', `select='${keep.map(([a, b]) => `between(t,${a},${b})`).join('+')}',setpts=N/30/TB`] : [];
  const run = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '30', '-i', `${dir}/f%05d.jpg`, ...cut, '-c:v', 'libx264', '-preset', 'slow', '-crf', '22', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', `${folder}/${name}.mp4`], { stdio: 'inherit' });
  const shown = keep ? Math.round(keep.reduce((t, [a, b]) => t + b - a, 0) * 30) : frames;
  console.log(`${name}.mp4: ${run.status === 0 ? `${shown} of ${frames} frames, ${(shown / 30).toFixed(1)} s${keep ? `, kept ${keep.map(([a, b]) => `${a}-${b} s`).join(' and ')}` : ''}` : 'ffmpeg failed'}`);
}

async function ring() {
  const at = (x, off) => `float face = IceWall.FaceZ(seed, ${x}f); Lay(new UnityEngine.Vector3(${x}f + 40f, 0f, face - ${off}f)); System.AppDomain.CurrentDomain.SetData("w27.eye", new UnityEngine.Vector3(${x}f + 15f, 3.5f, face - ${off + 55}f)); System.AppDomain.CurrentDomain.SetData("w27.focus", new UnityEngine.Vector3(${x}f + 10f, 10f, face - 10f));`;
  await film('ring-wave', 46, `Sky(false); GameClock.MoveWorldTo(${fallsAt - 4.5}); ${at(calveX, 150)} return 1;`, null, [[0, 13], [30, 46]]);
  await film('ring-wave-bite', 34, `Sky(false); GameClock.MoveWorldTo(${fallsAt + 400}); ${at(biteX, 110)} return 1;`, async () => {
    await gameSeconds(2);
    await r(`float face = IceWall.FaceZ(seed, ${biteX}f); Meteors.Here.Cast(canoe.transform.position + UnityEngine.Vector3.up * 2f, new UnityEngine.Vector3(${biteX}f, 30f, face - 1f)); return 1;`);
  }, [[0, 9], [16, 34]]);
}

try {
  mkdirSync(folder, { recursive: true });
  await take('ice-look.mjs');
  clearEditorSaves();
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Islands.Instance != null && Islands.Instance.Ready' });
  await editor.evaluate(`SkyInScene.Handed.InScene.SetHour(${hour}f); var c = (Boat)CanoeYard.Instance.LaunchNow(); Sailor.Mine.Board(c); Meteors.Here.ToString(); return 1;`);
  await editor.seconds(1);
  if (!only || only === 'calving') await calving();
  if (!only || only === 'bite') await bite();
  if (only === 'ring') await ring();
  const errs = (await editor.gameErrors()).ours;
  console.log(`errors of ours in play: ${errs.length}${errs.length ? ' ' + errs.join('; ') : ''}`);
  await editor.stopPlay();
  clearEditorSaves();
} catch (e) {
  editor.fail(e);
}
