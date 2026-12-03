#!/usr/bin/env node
// The city's evening filmed standing still (C61, K36's Unity half): in the open Editor's Play mode the city's own scene laid and its people made, the player stood at one place (--at main-street: the main street's middle looking along it; inn: 12 m before the inn's door looking at its tables and lamp; green: 12 m from the play green with most children at play), the sky's hour moved from --from to --to a --step of game minutes at a time and a picture taken at each, the people out of doors, sitting, standing with a cup and the inn's lamps lit counted each hour; the pictures made into an MP4 (ffmpeg) and a still at each whole hour; --city another city than Mawas (CityScene's -city-at). Takes the graphics lock.
import { mkdirSync, rmSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/city/evening-film.mjs <folder> [--at main-street|inn|green] [--from 17] [--to 20] [--step 2] [--name n] [--most 200] [--city <theme>:<seed>]';
const args = process.argv.slice(2);
if (!args[0] || args.includes('--help')) { console.log(usage); process.exit(args[0] ? 0 : 1); }
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : d; };
const folder = path.resolve(args[0]);
const at = flag('--at', 'main-street');
const from = Number(flag('--from', 17));
const to = Number(flag('--to', 20));
const step = Number(flag('--step', 2));
const name = flag('--name', `${at}-${from}-${to}`);
const most = flag('--most', null);
const asked = flag('--city', '');
mkdirSync(folder, { recursive: true });
const inv = 'System.Globalization.CultureInfo.InvariantCulture';
const pre = `var c = CityScene.Instance; var p = c.Plan; var s = Sailor.Mine; var inv = ${inv};`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));
const city = 'Assets/Boat/Scenes/Modules/City.unity';
const world = 'Assets/Boat/Scenes/SailingTest.unity';
const places = {
  'main-street': 'var m = p.Main ?? p.streets[0]; var pts = m.way.points; int k = UnityEngine.Mathf.Clamp(pts.Count / 2, 0, UnityEngine.Mathf.Max(0, pts.Count - 6)); var a = new UnityEngine.Vector2(pts[k].x, pts[k].z); var b2 = new UnityEngine.Vector2(pts[k + 5].x, pts[k + 5].z); var eye = c.World(new UnityEngine.Vector3(a.x, c.GroundLocal(a) + 1.7f, a.y)); var at = c.World(new UnityEngine.Vector3(b2.x, c.GroundLocal(b2) + 1.4f, b2.y));',
  inn: 'var inn = p.plots.Find(x => x.type.name == "inn") ?? p.plots[0]; var fr = inn.front.sqrMagnitude > 1e-6f ? inn.front.normalized : UnityEngine.Vector2.up; var door = inn.Building + fr * (inn.BuildingDepth * 0.5f); var mid = door + fr * 3f; int nt = 0; var sum = UnityEngine.Vector2.zero; foreach (var f in p.furniture) if ((f.kind == "inn table" || f.kind == "inn lamp" || f.kind == "inn fire") && (f.at - door).sqrMagnitude < 625f) { sum += f.at; nt++; } if (nt > 0) mid = (sum / nt + door) * 0.5f; var off = (mid - door).sqrMagnitude > 0.25f ? (mid - door).normalized : fr; var sd = new UnityEngine.Vector2(off.y, -off.x); var e2 = door + fr * 11f + sd * 3f; var eye = c.World(new UnityEngine.Vector3(e2.x, c.GroundLocal(e2) + 2.2f, e2.y)); var at = c.World(new UnityEngine.Vector3(mid.x, c.GroundLocal(mid) + 0.8f, mid.y));',
  green: 'var fs = c.People != null ? c.People.Figures : null; var ga = p.market; int gm = -1; foreach (var ar in p.areas) { if (ar.kind != CityOpen.Green) continue; int n = 0; if (fs != null) foreach (var f in fs) if (f.pose == CityPose.Playing && (f.at - ar.at).sqrMagnitude < 400f) n++; if (n > gm) { gm = n; ga = ar.at; } } var gd = (p.market - ga).sqrMagnitude > 1f ? (p.market - ga).normalized : UnityEngine.Vector2.up; var e2 = ga + gd * 12f; var eye = c.World(new UnityEngine.Vector3(e2.x, c.GroundLocal(e2) + 1.6f, e2.y)); var at = c.World(new UnityEngine.Vector3(ga.x, c.GroundLocal(ga) + 0.7f, ga.y));',
};
if (!places[at]) { console.log(usage); process.exit(1); }
const counted = 'var fs = c.People != null ? c.People.Figures : null; var innPlot = p.plots.Find(x => x.type.name == "inn"); var innDoor = innPlot != null ? innPlot.Building + (innPlot.front.sqrMagnitude > 1e-6f ? innPlot.front.normalized : UnityEngine.Vector2.up) * (innPlot.BuildingDepth * 0.5f) : p.quay; int all = 0, sit = 0, cup = 0, play = 0, atInn = 0; if (fs != null) foreach (var f in fs) { all++; if (f.pose == CityPose.Playing) play++; if ((f.at - innDoor).sqrMagnitude > 625f) continue; atInn++; if (f.pose == CityPose.Sitting) sit++; if (f.pose == CityPose.Standing && f.thing == "cup") cup++; } return string.Format(inv, "{0:00.00} h: {1} people drawn, {5} in view, {4} at play; within 25 m of the inn door {8}: {2} sitting, {3} standing with a cup; inn lights {6} lit {7}", SkyInScene.Handed.InScene.hour, all, sit, cup, play, c.People != null ? c.People.InView(UnityEngine.Camera.main) : 0, c.Lamps != null ? c.Lamps.Count : 0, c.Lamps != null && c.Lamps.Lit, atInn);';
let code = 0;
try {
  await take('evening-film.mjs');
  await editor.ready();
  if (await editor.playing()) await editor.stopPlay();
  await editor.evaluate(`System.Environment.SetEnvironmentVariable("BOAT_CITY_AT", "${asked}"); UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${city}"); return 1;`);
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 1f && CityScene.Instance != null' });
  await editor.until('return CityScene.Instance.Arrived;', { seconds: 300, every: 1000, what: 'the city laid' });
  await editor.until('return CityFaces.People != null && CityFaces.People.Ready;', { seconds: 180, every: 1000, what: 'the people made' });
  if (most) await ev(`CityPeople.Most = ${Number(most)}; return 1;`);
  await ev(`SkyInScene.Handed.InScene.ShiftHour(UnityEngine.Mathf.Repeat(${from}f - SkyInScene.Handed.InScene.hour, 24f)); return 1;`);
  await editor.frames(30);
  await ev(`${places[at]} s.enabled = true; s.Fly(true); var look = (at - eye).normalized; s.Strand(eye - UnityEngine.Vector3.up * s.standHeight, UnityEngine.Mathf.Atan2(look.x, look.z) * UnityEngine.Mathf.Rad2Deg); s.TestLook(() => at); return 1;`);
  await editor.frames(30);
  await editor.until('return Islands.Instance.Ready;', { seconds: 60, every: 500, what: 'the island raised' }).catch(() => 0);
  const frames = path.join(folder, `frames-${name}`);
  rmSync(frames, { recursive: true, force: true });
  mkdirSync(frames, { recursive: true });
  const n = Math.round((to - from) * 60 / step);
  for (let i = 0; i <= n; i++) {
    const hour = from + (i * step) / 60;
    await ev(`SkyInScene.Handed.InScene.ShiftHour(UnityEngine.Mathf.Repeat(${hour}f - SkyInScene.Handed.InScene.hour, 24f)); return 1;`);
    await editor.frames(8);
    await editor.capture(path.join(frames, `f${String(i).padStart(5, '0')}.png`));
    if ((i * step) % 60 === 0) {
      console.log(`  ${await ev(counted)}`);
      await editor.capture(path.join(folder, `${name}-${String(Math.round(hour * 100)).padStart(4, '0')}.png`));
    }
  }
  await ev('s.TestLook(() => null); s.Fly(false); return 1;');
  const out = path.join(folder, `${name}.mp4`);
  const made = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '15', '-i', path.join(frames, 'f%05d.png').replace(/\\/g, '/'), '-vf', 'scale=960:-2', '-c:v', 'libx264', '-preset', 'slow', '-crf', '28', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', out], { stdio: 'inherit' });
  console.log(made.status === 0 ? `${out}: ${n + 1} pictures, ${step} game minutes apart` : `ffmpeg failed; the pictures are in ${frames}`);
  if (made.status !== 0) code = 1;
} catch (e) {
  console.error(e.message);
  code = 1;
} finally {
  await editor.evaluate('System.Environment.SetEnvironmentVariable("BOAT_CITY_AT", null); return 1;').catch(() => 0);
  if (await editor.playing().catch(() => false)) await editor.stopPlay().catch(() => 0);
  await editor.evaluate(`UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${world}"); return 1;`).catch(() => 0);
}
process.exit(code);
