#!/usr/bin/env node
// The city's people filmed (C57): in the open Editor's Play mode the city's own scene laid and its people made, the hour set, the player walks the last --leg metres (45) of the way from the quay by the streets into each of: the quay (its first metres), the market's middle (from the street nearest the open end of its aisle between the two rows of stalls, 3 m past the hall's side, straight along the aisle), on to the lane with the most houses and on to the play green nearest it (CityWalk, the core's routes), filmed from its own eyes at --rate pictures a game second (the game's clock a fixed step a frame, so the film runs at the game's pace however slow the Editor draws), into <folder>/<name>.mp4 (ffmpeg) with a still from its middle; at each leg's middle and end it prints how many people are drawn and in view. Takes the graphics lock.
import { mkdirSync, readdirSync, rmSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/city/people-film.mjs <folder> [--hour 10] [--name morning] [--rate 2] [--most 120] [--leg 45]';
const args = process.argv.slice(2);
if (!args[0] || args.includes('--help')) { console.log(usage); process.exit(args[0] ? 0 : 1); }
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : d; };
const folder = path.resolve(args[0]);
const hour = Number(flag('--hour', 10));
const name = flag('--name', `hour-${hour}`);
const rate = Number(flag('--rate', 2));
const most = flag('--most', null);
const legMetres = Number(flag('--leg', 45));
mkdirSync(folder, { recursive: true });
const inv = 'System.Globalization.CultureInfo.InvariantCulture';
const pre = `var c = CityScene.Instance; var p = c.Plan; var s = Sailor.Mine; var inv = ${inv};`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));
const city = 'Assets/Boat/Scenes/Modules/City.unity';
const world = 'Assets/Boat/Scenes/SailingTest.unity';
const step = 10;
const frames = path.join(folder, `frames-${name}`).replace(/\\/g, '/');

const route = `var net = new CityNetwork(p); CityStreet lane = null; int best = -1; foreach (var st in p.streets) { if (st.rank != RoadRank.Lane || st.way.points.Count < 6) continue; int n = 0; foreach (var pl in p.plots) { if (pl.type.role != BuildingRole.House && pl.type.role != BuildingRole.PoorHouse) continue; foreach (var q in st.way.points) if ((new UnityEngine.Vector2(q.x, q.z) - pl.at).sqrMagnitude < 144f) { n++; break; } } if (n > best) { best = n; lane = st; } } var lp = lane.way.points[lane.way.points.Count / 2]; var laneAt = new UnityEngine.Vector2(lp.x, lp.z); var green = p.market; float gd = float.MaxValue; foreach (var ar in p.areas) if (ar.kind == CityOpen.Green && (ar.at - laneAt).sqrMagnitude < gd) { gd = (ar.at - laneAt).sqrMagnitude; green = ar.at; } var mf = c.Blocks.marketFront; var ms = new UnityEngine.Vector2(mf.y, -mf.x); float mo = c.Blocks.marketWide * 0.5f + 3f; var e1 = p.market + ms * mo; var e2 = p.market - ms * mo; var entry = (net.nodes[net.Nearest(e1)] - e1).sqrMagnitude <= (net.nodes[net.Nearest(e2)] - e2).sqrMagnitude ? e1 : e2; var stops = new[] { net.Nearest(p.quay), net.Nearest(entry), net.Nearest(laneAt), net.Nearest(green) }; var r = new System.Collections.Generic.List<UnityEngine.Vector2>(); var marks = new System.Collections.Generic.List<int> { 1 }; for (int k = 0; k + 1 < stops.Length; k++) { var leg = net.Route(stops[k], stops[k + 1]); for (int i = r.Count == 0 ? 0 : 1; i < leg.Count; i++) r.Add(leg[i]); marks.Add(r.Count); } var way = new System.Collections.Generic.List<UnityEngine.Vector3>(); var (qf, _) = CityPaving.QuayLine(p); way.Add(c.World(new UnityEngine.Vector3(qf.x, c.GroundLocal(qf), qf.y))); foreach (var q in r) way.Add(c.World(new UnityEngine.Vector3(q.x, c.GroundLocal(q), q.y)));`;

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
  await ev(`SkyInScene.Handed.InScene.ShiftHour(UnityEngine.Mathf.Repeat(${hour}f - SkyInScene.Handed.InScene.hour, 24f)); return 1;`);
  await editor.frames(30);
  const legOf = (k) => `${route} int to = ${k} == 0 ? 0 : marks[${k}]; int from = to; float gone = 0f; if (${k} == 0) { while (to + 1 < way.Count && gone < ${legMetres}f) { gone += (way[to + 1] - way[to]).magnitude; to++; } } else { while (from > 0 && gone < ${legMetres}f) { gone += (way[from] - way[from - 1]).magnitude; from--; } } var legWay = way.GetRange(from, to - from + 1); if (${k} == 1) { legWay.Add(c.World(new UnityEngine.Vector3(entry.x, c.GroundLocal(entry), entry.y))); legWay.Add(c.World(new UnityEngine.Vector3(p.market.x, c.GroundLocal(p.market), p.market.y))); }`;
  rmSync(frames, { recursive: true, force: true });
  mkdirSync(frames, { recursive: true });
  await ev(`System.Collections.IEnumerator Run() { UnityEngine.Time.captureFramerate = ${step}; int i = 0, k = 0; while (UnityEngine.Time.captureFramerate == ${step} && i < 4000) { yield return new UnityEngine.WaitForEndOfFrame(); if (k++ % ${Math.max(1, Math.round(step / rate))} != 0) continue; var tex = UnityEngine.ScreenCapture.CaptureScreenshotAsTexture(); System.IO.File.WriteAllBytes("${frames}/f" + i.ToString("00000") + ".jpg", tex.EncodeToJPG(80)); UnityEngine.Object.Destroy(tex); i++; } } c.StartCoroutine(Run()); return 1;`);
  let said = '';
  for (const [k, place] of [[0, 'the quay'], [1, 'the market'], [2, 'the house lane'], [3, 'the play green']]) {
    console.log(await ev(`${legOf(k)} SkyInScene.Handed.InScene.ShiftHour(UnityEngine.Mathf.Repeat(${hour}f - SkyInScene.Handed.InScene.hour, 24f)); s.Fly(false); var d0 = legWay[UnityEngine.Mathf.Min(1, legWay.Count - 1)] - legWay[0]; s.Strand(legWay[0], UnityEngine.Mathf.Atan2(d0.x, d0.z) * UnityEngine.Mathf.Rad2Deg); CityWalk.Begin(legWay); return string.Format(inv, "${place}: {0:0} m walked to it from {1:0.00} h", gone, SkyInScene.Handed.InScene.hour);`));
    const t0 = Date.now();
    let mid = false;
    while (Date.now() - t0 < 10 * 60 * 1000) {
      await editor.seconds(3);
      said = await ev('var w = CityWalk.Current; return w == null ? "gone|False|0|1" : string.Format(inv, "{0}|{1}|{2}|{3}", w.Done, w.Stuck, w.next, w.way.Count);');
      const [d, st, next, count] = said.split('|');
      if (!mid && Number(next) >= Number(count) / 2) {
        mid = true;
        console.log(`  half way: ${await ev('return c.People != null ? string.Format(inv, "{0} people drawn ({1} near, {2} far, {5} fading at a door), {3} in view, at {4:0.00} h", c.People.shown, c.People.near, c.People.far, c.People.InView(UnityEngine.Camera.main), SkyInScene.Handed.InScene.hour, c.People.fading) : "no people";')}`);
      }
      if (d === 'True' || st === 'True' || d === 'gone') break;
    }
    console.log(`  ${said.startsWith('True') ? 'reached' : `ended ${said}`}: ${await ev('return c.People != null ? string.Format(inv, "{0} people drawn ({1} near, {2} far, {5} fading at a door), {3} in view, at {4:0.00} h", c.People.shown, c.People.near, c.People.far, c.People.InView(UnityEngine.Camera.main), SkyInScene.Handed.InScene.hour, c.People.fading) : "no people";')}`);
  }
  await editor.evaluate('UnityEngine.Time.captureFramerate = 0; return 1;');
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
