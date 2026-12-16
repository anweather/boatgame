#!/usr/bin/env node
// A burning boat as it looks (X31), in the open Editor's Play mode: the ship laid in open water and woken, fires lit on her deck at her middle and a few metres fore and aft, the game run fast two minutes of the world while they spread, then pictured from 20 m off her beam and 4 m up, by day (12 h) and at night (22 h), from a camera of the tool's own (1920x1080); --film <seconds> also films her from the same eye swinging slowly round her quarter at dusk (19 h), 30 frames a second of the game's own time, into boat-fire.mp4; --fire draws her flames by one of the fire's experiments (X40, World/FireOption); --tonemap ends the frame by one of the tone curve's experiment's curves (#1113, Sky/ToneCurve).
import { execFileSync } from 'node:child_process';
import { mkdirSync, rmSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/boats/boat-fire-look.mjs <folder> [--film <seconds>] [--burn <world seconds>] [--fire a|b|c|d|e] [--tonemap none|neutral|aces|ours]';
const args = process.argv.slice(2);
if (!args[0] || args.includes('--help')) { console.log(usage); process.exit(args[0] ? 0 : 1); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const folder = path.resolve(args[0]);
const film = Number(flag('--film', 0));
const burn = Number(flag('--burn', 120));
const fire = flag('--fire', 'a');
const tonemap = flag('--tonemap', 'ours');
const W = 1920, H = 1080;
const pre = 'var ps = PatchesShown.Instance; var ship = ps != null ? ps.GetComponent<Boat>() : null; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up;';
const r = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`, { timeoutSeconds: 120 }));
const eye = (swing) => `var mid = ship.transform.TransformPoint(ps.DeckMiddle()); var side = UnityEngine.Quaternion.AngleAxis(${swing}f, up) * ship.transform.right; var at = mid + side * 20f + up * 4f; var look = UnityEngine.Quaternion.LookRotation(mid + up * 1.5f - at, up);`;
const shoot = (file, swing) => r(`var g = new UnityEngine.GameObject("X31 camera"); var c = g.AddComponent<UnityEngine.Camera>(); c.CopyFrom(UnityEngine.Camera.main); UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(c).renderPostProcessing = UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(UnityEngine.Camera.main).renderPostProcessing; c.farClipPlane = 20000f; c.fieldOfView = 50f; var rt = new UnityEngine.RenderTexture(${W}, ${H}, 24); c.targetTexture = rt; ${eye(swing)} g.transform.SetPositionAndRotation(at, look); c.Render(); UnityEngine.RenderTexture.active = rt; var tex = new UnityEngine.Texture2D(${W}, ${H}, UnityEngine.TextureFormat.RGB24, false); tex.ReadPixels(new UnityEngine.Rect(0, 0, ${W}, ${H}), 0, 0); tex.Apply(); System.IO.File.WriteAllBytes("${file.split(path.sep).join('/')}", tex.EncodeToJPG(90)); UnityEngine.RenderTexture.active = null; c.targetTexture = null; UnityEngine.Object.Destroy(rt); UnityEngine.Object.Destroy(g); return ps.Burning + " burning";`);

let done = false;
try {
  await take('boat-fire-look');
  mkdirSync(folder, { recursive: true });
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Village.Instance != null && Islands.Instance.Ready && OwnRafts.Instance != null' });
  await editor.gizmos(false);
  await r(`var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false; var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false; FireOption.Choose("${fire}"); ToneCurve.Choose("${tonemap}"); if (PatchesShown.Instance == null) OwnRafts.Instance.LayShip(); SkyInScene.Handed.InScene.SetHour(12f); return 1;`);
  await editor.until('return PatchesShown.Instance != null;', { seconds: 60, what: 'the ship laid with her patches' });
  await editor.frames(30);
  console.log(await r(`var sea = SeaInScene.Handed.InScene;
float Deep(UnityEngine.Vector3 q) => sea.level - (Islands.Instance != null ? Islands.Instance.HeightAt(new UnityEngine.Vector2(q.x, q.z)) : -999f);
var from = ship.transform.position; var at = from; bool found = false;
for (int k = 0; k < 48 && !found; k++) { float a = k * 30f * UnityEngine.Mathf.Deg2Rad; float rr = 150f + 60f * (k / 12); var q = from + new UnityEngine.Vector3(UnityEngine.Mathf.Sin(a), 0f, UnityEngine.Mathf.Cos(a)) * rr; bool deep = true; for (int i = -4; i <= 4 && deep; i++) for (int j = -4; j <= 4 && deep; j++) if (Deep(q + new UnityEngine.Vector3(i * 30f, 0f, j * 30f)) < 15f) deep = false; if (deep) { at = q; found = true; } }
if (!found) return "no deep water"; ship.Afloat.HeldBy = null; ship.Afloat.ShowTie(null, 0f); at.y = sea.level; var turned = UnityEngine.Quaternion.LookRotation(ship.transform.forward - UnityEngine.Vector3.Project(ship.transform.forward, up), up); at = ship.Afloat.Floating(SeaInScene.Handed, at); turned = ship.Afloat.Level(SeaInScene.Handed, at, turned); Castaway.Instance.Place(ship, at, turned); ship.Afloat.Stir();
return string.Format(inv, "the ship laid in open water at ({0:0}, {1:0}), {2:0} m deep", at.x, at.z, Deep(at));`));
  await editor.frames(60);
  console.log(await r('var m = ps.DeckMiddle(); int n = ps.Light(m, 0.8f) + ps.Light(m + new UnityEngine.Vector3(0f, 0f, 5f), 0.6f) + ps.Light(m - new UnityEngine.Vector3(0f, 0f, 6f), 0.6f); return n + " patches lit on her deck";'));
  const w0 = Number(await r('return GameClock.World.ToString(inv);'));
  await r('GameClock.SetMultiplier(8f); return 1;');
  await editor.until(`return GameClock.World >= ${w0 + burn};`, { seconds: 900, every: 1000, what: 'the fire spreading' });
  await r('GameClock.SetMultiplier(1f); return 1;');
  for (const [name, h] of [['day', 12], ['night', 22]]) {
    await r(`SkyInScene.Handed.InScene.SetHour(${h}f); return 1;`);
    await editor.frames(30);
    const file = path.join(folder, `boat-${name}.jpg`);
    console.log(`boat-${name}: ${await shoot(file, 0)} -> ${file}`);
  }
  if (film > 0) {
    const dir = path.join(folder, 'boat-film');
    rmSync(dir, { recursive: true, force: true });
    mkdirSync(dir, { recursive: true });
    await r('SkyInScene.Handed.InScene.SetHour(19f); UnityEngine.Time.captureFramerate = 30; return 1;');
    await editor.frames(30);
    const frames = film * 30;
    for (let n = 0; n < frames; n++) {
      await shoot(path.join(dir, `f${String(n).padStart(5, '0')}.jpg`), -25 + 50 * n / frames);
      await editor.frames(1);
    }
    await r('UnityEngine.Time.captureFramerate = 0; return 1;');
    const out = path.join(folder, 'boat-fire.mp4');
    execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '30', '-i', path.join(dir, 'f%05d.jpg'), '-c:v', 'libx264', '-pix_fmt', 'yuv420p', '-crf', '24', out]);
    console.log(`film: ${out}`);
  }
  done = true;
} catch (e) { editor.fail(e); }
finally { await editor.evaluate('UnityEngine.Time.captureFramerate = 0; GameClock.SetMultiplier(1f); return 1;').catch(() => { }); await editor.stopPlay().catch(() => { }); }
process.exit(done ? 0 : 1);
