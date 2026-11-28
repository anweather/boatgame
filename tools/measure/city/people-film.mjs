#!/usr/bin/env node
// The city's people filmed (C57): in the open Editor's Play mode the city's own scene laid and its people made, the hour set, the player walks from the quay by the streets to the market, on to the lane with the most houses and on to the play green nearest it (CityWalk, the core's routes), filmed from its own eyes at --rate pictures a game second (the game's clock a fixed step a frame, so the film runs at the game's pace however slow the Editor draws), into <folder>/<name>.mp4 (ffmpeg) with a still from its middle; each tenth of the way it prints how many people are drawn and in view. Takes the graphics lock.
import { mkdirSync, readdirSync, rmSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/city/people-film.mjs <folder> [--hour 10] [--name morning] [--rate 2] [--most 120]';
const args = process.argv.slice(2);
if (!args[0] || args.includes('--help')) { console.log(usage); process.exit(args[0] ? 0 : 1); }
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : d; };
const folder = path.resolve(args[0]);
const hour = Number(flag('--hour', 10));
const name = flag('--name', `hour-${hour}`);
const rate = Number(flag('--rate', 2));
const most = flag('--most', null);
mkdirSync(folder, { recursive: true });
const inv = 'System.Globalization.CultureInfo.InvariantCulture';
const pre = `var c = CityScene.Instance; var p = c.Plan; var s = Sailor.Mine; var inv = ${inv};`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));
const city = 'Assets/Boat/Scenes/Modules/City.unity';
const world = 'Assets/Boat/Scenes/SailingTest.unity';
const step = 10;
const frames = path.join(folder, `frames-${name}`).replace(/\\/g, '/');

const route = `var net = new CityNetwork(p); CityStreet lane = null; int best = -1; foreach (var st in p.streets) { if (st.rank != RoadRank.Lane || st.way.points.Count < 6) continue; int n = 0; foreach (var pl in p.plots) { if (pl.type.role != BuildingRole.House && pl.type.role != BuildingRole.PoorHouse) continue; foreach (var q in st.way.points) if ((new UnityEngine.Vector2(q.x, q.z) - pl.at).sqrMagnitude < 144f) { n++; break; } } if (n > best) { best = n; lane = st; } } var lp = lane.way.points[lane.way.points.Count / 2]; var laneAt = new UnityEngine.Vector2(lp.x, lp.z); var green = p.market; float gd = float.MaxValue; foreach (var ar in p.areas) if (ar.kind == CityOpen.Green && (ar.at - laneAt).sqrMagnitude < gd) { gd = (ar.at - laneAt).sqrMagnitude; green = ar.at; } var stops = new[] { net.Nearest(p.quay), net.Nearest(p.market), net.Nearest(laneAt), net.Nearest(green) }; var r = new System.Collections.Generic.List<UnityEngine.Vector2>(); for (int k = 0; k + 1 < stops.Length; k++) { var leg = net.Route(stops[k], stops[k + 1]); for (int i = r.Count == 0 ? 0 : 1; i < leg.Count; i++) r.Add(leg[i]); } var way = new System.Collections.Generic.List<UnityEngine.Vector3>(); var (qf, _) = CityPaving.QuayLine(p); way.Add(c.World(new UnityEngine.Vector3(qf.x, c.GroundLocal(qf), qf.y))); foreach (var q in r) way.Add(c.World(new UnityEngine.Vector3(q.x, c.GroundLocal(q), q.y)));`;

let code = 0;
try {
  await take('people-film.mjs');
  await editor.ready();
  if (await editor.playing()) await editor.stopPlay();
  await editor.evaluate(`UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${city}"); return 1;`);
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 1f && CityScene.Instance != null' });
  await editor.until('return CityScene.Instance.Arrived;', { seconds: 300, every: 1000, what: 'the city laid' });
  await editor.until('return CityFaces.People != null && CityFaces.People.Ready;', { seconds: 180, every: 1000, what: 'the people made' });
  if (most) await ev(`CityPeople.Most = ${Number(most)}; return 1;`);
  await ev(`Sky.Instance.ShiftHour(UnityEngine.Mathf.Repeat(${hour}f - Sky.Instance.hour, 24f)); return 1;`);
  await editor.frames(30);
  console.log(await ev(`${route} s.Fly(false); s.Strand(way[0], c.FacingInland); CityWalk.Begin(way); float m = 0f; for (int i = 1; i < way.Count; i++) m += (way[i] - way[i - 1]).magnitude; return string.Format(inv, "the walk: {0} points, {1:0} m, from the quay to the market, the lane with the most houses and its nearest green, at {2:0.0} h", way.Count, m, Sky.Instance.hour);`));
  rmSync(frames, { recursive: true, force: true });
  mkdirSync(frames, { recursive: true });
  await ev(`System.Collections.IEnumerator Run() { UnityEngine.Time.captureFramerate = ${step}; int i = 0, k = 0; while (UnityEngine.Time.captureFramerate == ${step} && i < 4000) { yield return new UnityEngine.WaitForEndOfFrame(); if (k++ % ${Math.max(1, Math.round(step / rate))} != 0) continue; var tex = UnityEngine.ScreenCapture.CaptureScreenshotAsTexture(); System.IO.File.WriteAllBytes("${frames}/f" + i.ToString("00000") + ".jpg", tex.EncodeToJPG(80)); UnityEngine.Object.Destroy(tex); i++; } } c.StartCoroutine(Run()); return 1;`);
  const t0 = Date.now();
  let said = '';
  let tenth = 0;
  while (Date.now() - t0 < 40 * 60 * 1000) {
    await editor.seconds(5);
    said = await ev('var w = CityWalk.Current; return w == null ? "gone|False|0|1" : string.Format(inv, "{0}|{1}|{2}|{3}", w.Done, w.Stuck, w.next, w.way.Count);');
    const [d, st, next, count] = said.split('|');
    if (Number(next) / Number(count) >= tenth / 10) {
      console.log(`  ${Math.round((100 * Number(next)) / Number(count))}% of the way: ${await ev('return c.People != null ? string.Format(inv, "{0} people drawn ({1} near, {2} far), {3} in view, at {4:0.00} h", c.People.shown, c.People.near, c.People.far, c.People.InView(UnityEngine.Camera.main), Sky.Instance.hour) : "no people";')}`);
      tenth = Math.floor((10 * Number(next)) / Number(count)) + 1;
    }
    if (d === 'True' || st === 'True' || d === 'gone') break;
  }
  await editor.evaluate('UnityEngine.Time.captureFramerate = 0; return 1;');
  console.log(`the walk: ${said.startsWith('True') ? 'reached the green' : `ended ${said}`}`);
  await new Promise((r) => setTimeout(r, 1000));
  const n = readdirSync(frames).length;
  const out = path.join(folder, `${name}.mp4`);
  const made = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', String(rate * 4), '-i', `${frames}/f%05d.jpg`, '-vf', 'scale=960:-2', '-c:v', 'libx264', '-preset', 'slow', '-crf', '30', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', out], { stdio: 'inherit' });
  const mid = readdirSync(frames).sort()[Math.floor(n / 2)];
  if (mid) spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-i', path.join(frames, mid), '-q:v', '4', path.join(folder, `${name}.jpg`)], { stdio: 'inherit' });
  console.log(made.status === 0 ? `${out}: ${n} pictures, ${rate} a game second, played four times as fast` : `ffmpeg failed; the pictures are in ${frames}`);
  if (made.status !== 0) code = 1;
} catch (e) {
  console.error(e.message);
  code = 1;
} finally {
  await editor.evaluate('UnityEngine.Time.captureFramerate = 0; return 1;').catch(() => 0);
  if (await editor.playing().catch(() => false)) await editor.stopPlay().catch(() => 0);
  await editor.evaluate(`UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${world}"); return 1;`).catch(() => 0);
}
process.exit(code);
