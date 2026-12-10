#!/usr/bin/env node
// The city's test ground pictured (C143): in the open Editor, in edit mode (no Play mode), the test ground's scene (Scenes/Modules/CityTestGround.unity: the hand-shaped ground of TestGround, its river's water, the procedural sky, a 1.8 m figure, a camera; TestGroundPart) opened and each view of the views file (tools/measure/city/ground-views.txt) taken at noon and at golden hour (TestGroundLight: the sun held, at golden hour low behind what the eye looks at), the figure stood where the view says (or, --no-figure, put out of every shot), the shadows drawn to 300 m for the picture (the pipeline's own distance put back after; --game-shadows keeps the game's own, C150); each eye's ground read from the scene's collider against the core's height; a contact sheet of them all (ground-sheet.py), and the first view drawn ten times for a frame's time in the Editor; --film the views file's walk filmed at the eyes' height at a walker's pace (1.5 m/s, 24 pictures a second) at golden hour (--film-hour noon) into walk-<hour>.mp4 (ffmpeg) with a still from its middle. Into <folder>/<view>-<hour>.png. The scene is left unsaved and the sailing test opened again. --biome <key> pictures that test ground (TestGrounds: valley, the default, forest, ...) from its own views file (ground-views-<key>.txt), the river valley put back after. --levels-off draws a built village as before its distance levels (TestGroundScattered.LevelsOff, lod-r1). Takes the graphics lock.
import { mkdirSync, readFileSync, rmSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import * as editor from '../../lib/editor.mjs';
import { take, release } from '../../lib/lock.mjs';

const here = path.dirname(fileURLToPath(import.meta.url));
const usage = 'node tools/measure/city/ground.mjs <folder> [--views <file>] [--only a,b] [--hours noon,golden] [--size 1600x900] [--film] [--film-only] [--film-hour golden|noon] [--no-sheet] [--no-figure] [--game-shadows] [--levels-off] [--biome valley|forest|...]';
const isMain = process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url);
const args = isMain ? process.argv.slice(2) : ['.'];
if (isMain && (!args[0] || args.includes('--help'))) { console.log(usage); process.exit(args[0] ? 0 : 1); }
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 && args[i + 1] && !args[i + 1].startsWith('--') ? args[i + 1] : d; };
const folder = path.resolve(args[0]);
const biome = flag('--biome', 'valley');
const viewsFile = path.resolve(flag('--views', path.join(here, biome === 'valley' ? 'ground-views.txt' : `ground-views-${biome}.txt`)));
const only = flag('--only', null)?.split(',');
const hours = flag('--hours', 'noon,golden').split(',');
const [W, H] = flag('--size', '1600x900').split('x').map(Number);
const filmOnly = args.includes('--film-only');
const film = filmOnly || args.includes('--film');
const filmHour = flag('--film-hour', 'golden');
const noFigure = args.includes('--no-figure');
const gameShadows = args.includes('--game-shadows');
let levelsOff = args.includes('--levels-off');
const scene = 'Assets/Boat/Scenes/Modules/CityTestGround.unity';
const world = 'Assets/Boat/Scenes/SailingTest.unity';
const f = (v) => `${Number(v).toFixed(3)}f`;
const slash = (p) => p.replace(/\\/g, '/');

export function readViews(text) {
  const views = [];
  let walk = null;
  for (const raw of text.split('\n')) {
    const line = raw.trim();
    if (!line || line.startsWith('#')) continue;
    const w = line.split(/\s+/);
    if (w[0] === 'walk') { walk = w.slice(1).map((p) => p.split(',').map(Number)); continue; }
    if (w.length !== 9) throw new Error(`a view needs nine columns: ${line}`);
    const [name, ex, ez, eu, ax, az, au, fx, fz] = w;
    views.push({ name, eye: [ex, ez, eu].map(Number), at: [ax, az, au].map(Number), figure: [fx, fz].map(Number) });
  }
  return { views, walk };
}

export function walked(points, pace, rate) {
  const step = pace / rate;
  const out = [];
  let carry = 0;
  for (let i = 1; i < points.length; i++) {
    const [x0, z0] = points[i - 1];
    const [x1, z1] = points[i];
    const len = Math.hypot(x1 - x0, z1 - z0);
    for (let d = carry; d < len; d += step) out.push([x0 + (x1 - x0) * d / len, z0 + (z1 - z0) * d / len]);
    carry = (carry - len) % step;
    carry = carry < 0 ? carry + step : carry;
  }
  out.push(points[points.length - 1]);
  return out;
}

const hold = (hour, fx, fz) => `TestGroundSky.Hold(TestGroundLight.Named("${hour}"), new UnityEngine.Vector3(${f(fx)}, 0f, ${f(fz)}));`;

const shootCode = (file, eye, at, figure, hour, quality = 'png', facing = [at[0] - eye[0], at[1] - eye[1]]) => `
  var cam = UnityEngine.GameObject.Find("Test ground camera").GetComponent<UnityEngine.Camera>();
  var fig = UnityEngine.GameObject.Find("Figure, 1.8 m");
  fig.transform.position = ${noFigure ? 'new UnityEngine.Vector3(0f, -1000f, 0f)' : `new UnityEngine.Vector3(${f(figure[0])}, TestGrounds.Current.Height(${f(figure[0])}, ${f(figure[1])}) + 0.9f, ${f(figure[1])})`};
  var eye = new UnityEngine.Vector3(${f(eye[0])}, TestGrounds.Current.Height(${f(eye[0])}, ${f(eye[1])}) + ${f(eye[2])}, ${f(eye[1])});
  var at = new UnityEngine.Vector3(${f(at[0])}, TestGrounds.Current.Height(${f(at[0])}, ${f(at[1])}) + ${f(at[2])}, ${f(at[1])});
  cam.transform.SetPositionAndRotation(eye, UnityEngine.Quaternion.LookRotation(at - eye));
  ${hold(hour, facing[0], facing[1])}
  var rt = new UnityEngine.RenderTexture(${W}, ${H}, 24); var was = UnityEngine.RenderTexture.active; cam.targetTexture = rt; cam.Render();
  UnityEngine.RenderTexture.active = rt; var tex = new UnityEngine.Texture2D(${W}, ${H}, UnityEngine.TextureFormat.RGB24, false); tex.ReadPixels(new UnityEngine.Rect(0, 0, ${W}, ${H}), 0, 0); tex.Apply();
  cam.targetTexture = null; UnityEngine.RenderTexture.active = was; System.IO.File.WriteAllBytes("${slash(file)}", ${quality === 'png' ? 'tex.EncodeToPNG()' : 'tex.EncodeToJPG(88)'}); UnityEngine.Object.DestroyImmediate(tex); rt.Release(); UnityEngine.Object.DestroyImmediate(rt);`;

const readGround = (x, z) => `{ var g = UnityEngine.GameObject.Find("Test ground").GetComponent<UnityEngine.MeshCollider>(); UnityEngine.RaycastHit hit; float drawn = g.Raycast(new UnityEngine.Ray(new UnityEngine.Vector3(${f(x)}, 500f, ${f(z)}), UnityEngine.Vector3.down), out hit, 1000f) ? hit.point.y : float.NaN; said.Add(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:0.00} m drawn, {1:0.00} the core's", drawn, TestGrounds.Current.Height(${f(x)}, ${f(z)}))); }`;

const useGround = (key) => `TestGrounds.Use("${key}"); TestGroundScattered.LevelsOff = ${levelsOff};
  foreach (var d in UnityEngine.Object.FindObjectsByType<TestGroundDrawn>(UnityEngine.FindObjectsSortMode.None)) d.Draw();
  foreach (var s in UnityEngine.Object.FindObjectsByType<TestGroundScattered>(UnityEngine.FindObjectsSortMode.None)) s.Draw();
  foreach (var g in UnityEngine.Object.FindObjectsByType<TestGroundGrass>(UnityEngine.FindObjectsSortMode.None)) g.Make(new UnityEngine.Vector2(-9999f, -9999f));
  var water = UnityEngine.GameObject.Find("Test ground water").transform; water.position = new UnityEngine.Vector3(water.position.x, TestGrounds.Current.Water, water.position.z);
  return 1;`;

const shadows = (metres) => `var urp = UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset; float was = urp.shadowDistance; urp.shadowDistance = ${f(metres)}; return was.ToString(System.Globalization.CultureInfo.InvariantCulture);`;

async function main() {
  const { views, walk } = readViews(readFileSync(viewsFile, 'utf8'));
  const chosen = views.filter((v) => !only || only.includes(v.name));
  mkdirSync(folder, { recursive: true });
  await take('ground.mjs');
  const t0 = Date.now();
  let kept = null;
  try {
    await editor.ready();
    if (await editor.playing()) await editor.stopPlay();
    await editor.evaluate(`UnityEditor.ShaderUtil.allowAsyncCompilation = false; UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${scene}"); return 1;`, { timeoutSeconds: 900 });
    kept = editor.text(await editor.evaluate(shadows(gameShadows ? 0 : 300).replace('urp.shadowDistance = 0.000f;', '')));
    if (biome !== 'valley') {
      const drawFrom = Date.now();
      await editor.evaluate(useGround(biome), { timeoutSeconds: 900 });
      console.log(`${biome} drawn in ${((Date.now() - drawFrom) / 1000).toFixed(0)} s`);
    }
    if (!filmOnly) {
      for (const v of chosen) {
        for (const hour of hours) {
          const file = path.join(folder, `${v.name}-${hour}.png`);
          const said = editor.text(await editor.evaluate(`var said = new System.Collections.Generic.List<string>(); ${readGround(v.eye[0], v.eye[1])} ${shootCode(file, v.eye, v.at, v.figure, hour)} return string.Join("; ", said);`, { timeoutSeconds: 360 }));
          console.log(`${v.name} at ${hour}: the ground under the eye ${said} -> ${file}`);
        }
      }
      if (chosen.length) {
        const v = chosen[0];
        const ms = editor.text(await editor.evaluate(`var cam = UnityEngine.GameObject.Find("Test ground camera").GetComponent<UnityEngine.Camera>();
          var eye = new UnityEngine.Vector3(${f(v.eye[0])}, TestGrounds.Current.Height(${f(v.eye[0])}, ${f(v.eye[1])}) + ${f(v.eye[2])}, ${f(v.eye[1])});
          var at = new UnityEngine.Vector3(${f(v.at[0])}, TestGrounds.Current.Height(${f(v.at[0])}, ${f(v.at[1])}) + ${f(v.at[2])}, ${f(v.at[1])});
          cam.transform.SetPositionAndRotation(eye, UnityEngine.Quaternion.LookRotation(at - eye));
          var rt = new UnityEngine.RenderTexture(${W}, ${H}, 24); cam.targetTexture = rt; cam.Render(); UnityEngine.GL.Flush();
          var watch = System.Diagnostics.Stopwatch.StartNew(); for (int k = 0; k < 10; k++) cam.Render(); var tex = new UnityEngine.Texture2D(1, 1); UnityEngine.RenderTexture.active = rt; tex.ReadPixels(new UnityEngine.Rect(0, 0, 1, 1), 0, 0); UnityEngine.RenderTexture.active = null;
          double took = watch.Elapsed.TotalMilliseconds / 10.0; cam.targetTexture = null; rt.Release(); UnityEngine.Object.DestroyImmediate(rt); UnityEngine.Object.DestroyImmediate(tex);
          return took.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);`, { timeoutSeconds: 360 }));
        console.log(`a frame of ${v.name} drawn in the Editor: ${ms} ms (ten drawn, the card waited for)`);
      }
      if (!args.includes('--no-sheet')) {
        const made = spawnSync('python', [path.join(here, 'ground-sheet.py'), folder, chosen.map((v) => v.name).join(','), hours.join(',')], { encoding: 'utf8' });
        console.log(made.status === 0 ? `the contact sheet: ${made.stdout.trim()}` : `the sheet failed: ${made.stderr}`);
      }
    }
    if (film) {
      if (!walk) throw new Error(`no walk in ${viewsFile}`);
      const rate = 24, pace = 1.5;
      const at = walked(walk, pace, rate);
      const frames = path.join(folder, `walk-${filmHour}-frames`);
      rmSync(frames, { recursive: true, force: true });
      mkdirSync(frames, { recursive: true });
      const [sx, sz] = walk[0];
      const [ex, ez] = walk[walk.length - 1];
      const ahead = 6;
      const look = (i) => {
        let j = i, gone = 0;
        while (j + 1 < at.length && gone < ahead) { gone += Math.hypot(at[j + 1][0] - at[j][0], at[j + 1][1] - at[j][1]); j++; }
        if (j === i) return [at[i][0] + (ex - sx), at[i][1] + (ez - sz)];
        return at[j];
      };
      const chunk = 120;
      const fig = [ex + 3, ez + 2];
      for (let s = 0; s < at.length; s += chunk) {
        const ns = [];
        for (let i = s; i < Math.min(at.length, s + chunk); i++) {
          const ahd = look(i);
          ns.push(i, at[i][0], at[i][1], 1.7 + 0.03 * Math.sin(i / rate * Math.PI * 2 * 1.8), ahd[0], ahd[1]);
        }
        await editor.evaluate(`var n = new float[] { ${ns.map((v) => f(v)).join(',')} };
          var cam = UnityEngine.GameObject.Find("Test ground camera").GetComponent<UnityEngine.Camera>();
          UnityEngine.GameObject.Find("Figure, 1.8 m").transform.position = new UnityEngine.Vector3(${f(fig[0])}, TestGrounds.Current.Height(${f(fig[0])}, ${f(fig[1])}) + 0.9f, ${f(fig[1])});
          ${hold(filmHour, ex - sx, ez - sz)}
          var rt = new UnityEngine.RenderTexture(${W}, ${H}, 24); var tex = new UnityEngine.Texture2D(${W}, ${H}, UnityEngine.TextureFormat.RGB24, false); var was = UnityEngine.RenderTexture.active;
          for (int k = 0; k < n.Length; k += 6) {
            var eye = new UnityEngine.Vector3(n[k + 1], TestGrounds.Current.Height(n[k + 1], n[k + 2]) + n[k + 3], n[k + 2]);
            var to = new UnityEngine.Vector3(n[k + 4], TestGrounds.Current.Height(n[k + 4], n[k + 5]) + 1.45f, n[k + 5]);
            cam.transform.SetPositionAndRotation(eye, UnityEngine.Quaternion.LookRotation(to - eye));
            cam.targetTexture = rt; cam.Render(); UnityEngine.RenderTexture.active = rt; tex.ReadPixels(new UnityEngine.Rect(0, 0, ${W}, ${H}), 0, 0); tex.Apply();
            cam.targetTexture = null; UnityEngine.RenderTexture.active = was;
            System.IO.File.WriteAllBytes("${slash(frames)}/f" + ((int)n[k]).ToString("00000") + ".jpg", tex.EncodeToJPG(88));
          }
          UnityEngine.Object.DestroyImmediate(tex); rt.Release(); UnityEngine.Object.DestroyImmediate(rt); return 1;`, { timeoutSeconds: 300 });
        process.stdout.write(`\r${Math.min(at.length, s + chunk)} of ${at.length} pictures`);
      }
      process.stdout.write('\n');
      const out = path.join(folder, `walk-${filmHour}.mp4`);
      const made = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', String(rate), '-i', slash(path.join(frames, 'f%05d.jpg')), '-c:v', 'libx264', '-preset', 'slow', '-crf', '24', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', out], { stdio: 'inherit' });
      const mid = path.join(frames, `f${String(Math.floor(at.length / 2)).padStart(5, '0')}.jpg`);
      spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-i', mid, '-q:v', '3', path.join(folder, `walk-${filmHour}.jpg`)], { stdio: 'inherit' });
      console.log(made.status === 0 ? `${out}: ${at.length} pictures, ${(at.length / rate).toFixed(1)} s at ${pace} m/s; its middle walk-${filmHour}.jpg` : `ffmpeg failed; the pictures are in ${frames}`);
      if (made.status === 0) rmSync(frames, { recursive: true, force: true });
    }
  } finally {
    if (kept !== null) {
      await editor.tryEvaluate(shadows(Number(kept)));
      await editor.tryEvaluate(`${hold('noon', 0, 1)} return 1;`);
      const redraw = levelsOff;
      levelsOff = false;
      if (biome !== 'valley' || redraw) await editor.tryEvaluate(useGround('valley'), { timeoutSeconds: 300 });
    }
    await editor.tryEvaluate(`UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${world}", UnityEditor.SceneManagement.OpenSceneMode.Single); return 1;`, { timeoutSeconds: 120 });
    release();
  }
  console.log(`${((Date.now() - t0) / 1000).toFixed(1)} s`);
}

if (isMain) await main();
