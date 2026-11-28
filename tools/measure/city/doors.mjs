#!/usr/bin/env node
// The city's doors and furnished rooms (C64), in the open Editor's Play mode: the city's own scene laid, its people made and its doors and rooms (CityIndoorsShown) made, the hour set (--hour, 16.5 by default); its doorways, rooms and furnishing's triangles said; --rooms: four rooms of each furnished kind nearest the market (a rib house by each of its forms) pictured from just outside their door, opened for the picture (<folder>/rooms/<kind>-<n>.png, what each holds said); --film: a stretch of the lane with the most houses walked as a player's own feet go, then a kelp hut's, two rib houses' and the oil seller's doors opened by hand and gone into and a locked door tried (CityDoorsFilm.Film, the walk-in's own way), filmed from the player's eyes at --rate pictures a game second into <folder>/<name>.mp4 (ffmpeg), played four times as fast.
import { mkdirSync, readdirSync, rmSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/city/doors.mjs <folder> [--hour 16.5] [--rooms] [--film] [--name doors] [--rate 4]';
const args = process.argv.slice(2);
if (!args[0] || args.includes('--help')) { console.log(usage); process.exit(args[0] ? 0 : 1); }
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : d; };
const folder = path.resolve(args[0]);
const hour = Number(flag('--hour', 16.5));
const name = flag('--name', 'doors');
const rate = Number(flag('--rate', 4));
mkdirSync(folder, { recursive: true });
const inv = 'System.Globalization.CultureInfo.InvariantCulture';
const pre = `var c = CityScene.Instance; var p = c.Plan; var s = Sailor.Mine; var d = CityIndoorsShown.Instance; var inv = ${inv};`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`, { timeoutSeconds: 120 }));
const city = 'Assets/Boat/Scenes/Modules/City.unity';
const world = 'Assets/Boat/Scenes/SailingTest.unity';
const step = 10;
const setHour = `Sky.Instance.ShiftHour(UnityEngine.Mathf.Repeat(${hour}f - Sky.Instance.hour, 24f));`;

let code = 0;
try {
  await take('doors.mjs');
  await editor.ready();
  if (await editor.playing()) await editor.stopPlay();
  await editor.evaluate(`UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${city}"); return 1;`);
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 1f && CityScene.Instance != null' });
  await editor.until('return CityScene.Instance.Arrived;', { seconds: 300, every: 1000, what: 'the city laid' });
  await editor.until('return CityIndoorsShown.Instance != null && (CityIndoorsShown.Instance.Ready || CityIndoorsShown.Instance.Said.StartsWith("failed"));', { seconds: 300, every: 2000, what: 'the doors and rooms made' });
  console.log(`the doors and rooms: ${await ev('return d.Said;')}`);
  await ev(`${setHour} return 1;`);
  await editor.frames(30);
  if (args.includes('--rooms')) {
    const dir = path.join(folder, 'rooms');
    mkdirSync(dir, { recursive: true });
    const kinds = JSON.parse(await ev('var by = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<(int, float)>>(); for (int i = 0; i < c.Blocks.kits.Count; i++) { var k = c.Blocks.kits[i]; if (d.Indoors.RoomOf(i) == null || CityDoorsFilm.FirstDoorway(c, i) < 0) continue; string kind = k.recipe.type + (KitBlueprints.Has(k.recipe.type) && k.recipe.type == "rib house" ? (k.recipe.variant.tall == 1 ? " tall" : " low") + (k.recipe.variant.extra == 1 ? " with its back room" : "") : ""); if (!by.TryGetValue(kind, out var l)) by[kind] = l = new System.Collections.Generic.List<(int, float)>(); l.Add((i, (new UnityEngine.Vector2(k.corner.x, k.corner.z) - p.market).sqrMagnitude)); } var parts = new System.Collections.Generic.List<string>(); foreach (var kv in by) { kv.Value.Sort((a, b) => a.Item2.CompareTo(b.Item2)); var ids = new System.Collections.Generic.List<string>(); for (int j = 0; j < kv.Value.Count && j < 4; j++) ids.Add(kv.Value[j].Item1.ToString()); parts.Add("\\"" + kv.Key + "\\": [" + string.Join(",", ids) + "]"); } return "{" + string.Join(",", parts) + "}";'));
    for (const [kind, ids] of Object.entries(kinds)) {
      for (let n = 0; n < ids.length; n++) {
        const what = await ev(`string said = CityDoorsFilm.LookIn(c, ${ids[n]}, out var eye, out var at); ${setHour} s.enabled = true; s.Fly(true); var look = (at - eye).normalized; s.Strand(eye - UnityEngine.Vector3.up * s.standHeight, UnityEngine.Mathf.Atan2(look.x, look.z) * UnityEngine.Mathf.Rad2Deg); s.TestLook(() => at); return said;`);
        await editor.frames(45);
        const file = path.join(dir, `${kind.replace(/ /g, '-')}-${n + 1}.png`);
        await editor.capture(file);
        console.log(`  ${path.basename(file)}: ${what}`);
      }
    }
    await ev('s.TestLook(() => null); s.Fly(false); return 1;');
  }
  if (args.includes('--film')) {
    const frames = path.join(folder, `frames-${name}`).replace(/\\/g, '/');
    rmSync(frames, { recursive: true, force: true });
    mkdirSync(frames, { recursive: true });
    await ev(`${setHour} s.Fly(false); return 1;`);
    await ev(`System.Collections.IEnumerator Run() { UnityEngine.Time.captureFramerate = ${step}; int i = 0, k = 0; while (UnityEngine.Time.captureFramerate == ${step} && i < 6000) { yield return new UnityEngine.WaitForEndOfFrame(); if (k++ % ${Math.max(1, Math.round(step / rate))} != 0) continue; var tex = UnityEngine.ScreenCapture.CaptureScreenshotAsTexture(); System.IO.File.WriteAllBytes("${frames}/f" + i.ToString("00000") + ".jpg", tex.EncodeToJPG(80)); UnityEngine.Object.Destroy(tex); i++; } } c.StartCoroutine(Run()); CityWalk.Begin(new System.Collections.Generic.List<UnityEngine.Vector3>()).StartCoroutine(CityDoorsFilm.Film(c)); return 1;`);
    const t0 = Date.now();
    await editor.seconds(2);
    while (Date.now() - t0 < 20 * 60 * 1000) {
      await editor.seconds(5);
      if ((await ev('return CityDoorsFilm.filming.ToString();')) === 'False') break;
    }
    for (const line of (await ev('return CityDoorsFilm.said;')).split(' ~ ').filter(Boolean)) console.log(`  ${line}`);
    await editor.evaluate('UnityEngine.Time.captureFramerate = 0; return 1;');
    await new Promise((r) => setTimeout(r, 1000));
    const n = readdirSync(frames).length;
    const out = path.join(folder, `${name}.mp4`);
    const made = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', String(rate * 4), '-i', `${frames}/f%05d.jpg`, '-vf', 'scale=960:-2', '-c:v', 'libx264', '-preset', 'slow', '-crf', '28', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', out], { stdio: 'inherit' });
    console.log(made.status === 0 ? `${out}: ${n} pictures, ${rate} a game second, played four times as fast` : `ffmpeg failed; the pictures are in ${frames}`);
    if (made.status !== 0) code = 1;
  }
} catch (e) {
  console.error(e.message);
  code = 1;
} finally {
  await editor.evaluate('UnityEngine.Time.captureFramerate = 0; return 1;').catch(() => 0);
  if (await editor.playing().catch(() => false)) await editor.stopPlay().catch(() => 0);
  await editor.evaluate(`UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${world}"); return 1;`).catch(() => 0);
}
process.exit(code);
