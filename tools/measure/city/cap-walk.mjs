#!/usr/bin/env node
// The town in the caps filmed and pictured in the open Editor (no Play mode): the test ground's scene with ground key cap-landing, lit as the kit bench lights it (the shade under each cap, its lamps and its rooms' lights by CapTownShown, a sky of two colours and a glow) at any hour between late afternoon (0) and dusk (1), its people stood where noon or dusk has them. `film <path.csv> <out.mp4>` draws the walk core/Experiments/CapWalk wrote, each frame twice as wide and high and halved, 30 a second, and keeps one frame in every two seconds beside the film (<out>-looked/); `views <folder> [--only landing-low,...]` takes the study's own eyes (docs/design/studies/city-from-ground/quarters/cap/town/views.json), `at <folder> <name> <x,y,z> <x,y,z> <fov> <light> [noon|dusk]` one eye anywhere. --keep leaves the scene open for the next run (seconds instead of half a minute), --draft draws at the film's own size. Takes the graphics lock.
import { copyFileSync, mkdirSync, readFileSync, rmSync, readdirSync, writeFileSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take, release } from '../../lib/lock.mjs';

const args = process.argv.slice(2);
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 ? args.splice(i, 2)[1] : d; };
const said = (n) => { const i = args.indexOf(n); return i >= 0 && args.splice(i, 1).length > 0; };
const [W, H] = flag('--size', '1920x1080').split('x').map(Number);
const only = flag('--only', null)?.split(',');
const every = Number(flag('--every', '1'));
const from = Number(flag('--from', '0')), to = Number(flag('--to', '1e9'));
const rateOf = flag('--rate', '1900k');
const draft = said('--draft'), keep = said('--keep'), afresh = said('--afresh');
const scene = 'Assets/Boat/Scenes/Modules/CityTestGround.unity', world = 'Assets/Boat/Scenes/SailingTest.unity';
const slash = (p) => path.resolve(p).replace(/\\/g, '/');
const f = (v) => `${Number(v).toFixed(4)}f`;

const lights = [
  // light, sun high, sun from, sun rgb, strength, sky rgb, side rgb, ground rgb, high rgb, low rgb, round rgb, haze metres, lamps, fire, lamp, windows, small, bounce
  [0.00, 19, 232, 1, 0.80, 0.56, 1.95, 0.62, 0.7, 0.8, 0.55, 0.56, 0.55, 0.35, 0.33, 0.3, 0.33, 0.46, 0.68, 0.90, 0.78, 0.66, 0.7, 0.42, 0.22, 800, 0.4, 0.5, 0.5, 0.9, 0.3, 0.05],
  [0.35, 13, 236, 1, 0.72, 0.46, 1.90, 0.62, 0.7, 0.8, 0.55, 0.56, 0.55, 0.35, 0.33, 0.3, 0.32, 0.42, 0.62, 0.95, 0.72, 0.55, 0.9, 0.5, 0.25, 700, 0.6, 0.55, 0.55, 0.9, 0.33, 0.05],
  [0.65, 7, 246, 1, 0.56, 0.36, 1.25, 0.5, 0.53, 0.66, 0.47, 0.45, 0.48, 0.28, 0.25, 0.25, 0.25, 0.3, 0.5, 0.82, 0.52, 0.47, 0.85, 0.42, 0.22, 800, 1.0, 0.7, 0.7, 0.8, 0.36, 0.045],
  [1.00, 4, 262, 0.5, 0.42, 0.62, 0.30, 0.3, 0.29, 0.44, 0.3, 0.26, 0.37, 0.16, 0.14, 0.17, 0.15, 0.17, 0.33, 0.46, 0.32, 0.42, 0.42, 0.2, 0.16, 900, 1.5, 0.9, 0.9, 0.4, 0.42, 0.03],
];
const studied = { noon: -1, morning: -1, dawn: -1, low: 0.35, dusk: 1 };
const byDay = {
  noon: [0, 52, 205, 1, 0.96, 0.88, 1.75, 0.62, 0.7, 0.8, 0.55, 0.56, 0.55, 0.35, 0.33, 0.3, 0.34, 0.52, 0.78, 0.72, 0.82, 0.88, 0.12, 0.1, 0.06, 900, 0.25, 0.4, 0.3, 1, 0.25, 0.06],
};

const helpers = `
  System.Func<float, UnityEngine.Color, UnityEngine.Color> mul = (k, c) => new UnityEngine.Color(c.r * k, c.g * k, c.b * k, 1f);
  System.Action<float[], UnityEngine.Vector3, UnityEngine.Vector3> hold = (k, eye, way) => {
    UnityEngine.Color C(int i) => new UnityEngine.Color(k[i], k[i + 1], k[i + 2], 1f);
    float high = k[1] * UnityEngine.Mathf.Deg2Rad, round = k[2] * UnityEngine.Mathf.Deg2Rad;
    var toSun = new UnityEngine.Vector3(UnityEngine.Mathf.Sin(round) * UnityEngine.Mathf.Cos(high), UnityEngine.Mathf.Sin(high), UnityEngine.Mathf.Cos(round) * UnityEngine.Mathf.Cos(high));
    var sun = UnityEngine.RenderSettings.sun;
    sun.transform.rotation = UnityEngine.Quaternion.LookRotation(-toSun);
    sun.color = C(3); sun.intensity = k[6];
    UnityEngine.RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
    UnityEngine.RenderSettings.ambientSkyColor = C(7); UnityEngine.RenderSettings.ambientEquatorColor = C(10); UnityEngine.RenderSettings.ambientGroundColor = C(13);
    var sky = UnityEngine.RenderSettings.skybox;
    sky.SetColor("_High", C(16)); sky.SetColor("_Low", C(19)); sky.SetColor("_Round", C(22)); sky.SetVector("_Sun", toSun);
    var level = new UnityEngine.Vector3(way.x, 0.03f, way.z).normalized;
    float facing = UnityEngine.Mathf.Clamp01(UnityEngine.Vector3.Dot(level, toSun));
    var haze = C(19).linear + mul(0.55f * UnityEngine.Mathf.Pow(facing, 6f), C(22).linear);
    UnityEngine.RenderSettings.fog = true; UnityEngine.RenderSettings.fogMode = UnityEngine.FogMode.Exponential; UnityEngine.RenderSettings.fogDensity = 1f / k[25]; UnityEngine.RenderSettings.fogColor = haze.gamma;
    UnityEngine.Shader.SetGlobalColor("_TestGroundSkyLow", C(19)); UnityEngine.Shader.SetGlobalColor("_TestGroundSkyHigh", C(16));
    var day = C(10).linear + mul(0.35f, C(7).linear) + mul(0.05f * k[6], C(3).linear);
    day = new UnityEngine.Color(day.r * 0.85f, day.g * 0.96f, day.b * 1.15f, 1f); CanopyLight.Burn(k[26], k[30], mul(k[29], day), k[31]);
    UnityEngine.Shader.SetGlobalVector("_TestGroundSkyRound", (UnityEngine.Vector4)C(22).linear); UnityEngine.Shader.SetGlobalFloat("_TestGroundTrodden", 1f);
    CapTownShown.Near(eye, k[27], k[28]);
  };
  System.Func<float, float[]> between = (l) => {
    var all = new float[][] { ${lights.map((k) => `new float[] { ${k.map(f).join(',')} }`).join(', ')} };
    int i = 0; while (i < all.Length - 2 && all[i + 1][0] <= l) i++;
    float t = UnityEngine.Mathf.Clamp01((l - all[i][0]) / (all[i + 1][0] - all[i][0]));
    var k = new float[all[i].Length]; for (int j = 0; j < k.Length; j++) k[j] = UnityEngine.Mathf.Lerp(all[i][j], all[i + 1][j], t); return k;
  };
  CapFolkShown folk = null; foreach (var c in UnityEngine.Resources.FindObjectsOfTypeAll<CapFolkShown>()) if (c != null && c.gameObject.scene.IsValid()) folk = c;
  var cam = UnityEngine.GameObject.Find("Test ground camera").GetComponent<UnityEngine.Camera>();
  int W = ${W}, H = ${H}, times = ${draft ? 1 : 2};
  var big = new UnityEngine.RenderTexture(W * times, H * times, 24, UnityEngine.RenderTextureFormat.ARGB32, UnityEngine.RenderTextureReadWrite.sRGB); var small = new UnityEngine.RenderTexture(W, H, 0, UnityEngine.RenderTextureFormat.ARGB32, UnityEngine.RenderTextureReadWrite.sRGB);
  big.filterMode = UnityEngine.FilterMode.Bilinear; var tex = new UnityEngine.Texture2D(W, H, UnityEngine.TextureFormat.RGB24, false); var was = UnityEngine.RenderTexture.active;
  System.Action<UnityEngine.Vector3, UnityEngine.Vector3, float, float[], string> shoot = (eye, look, fov, k, file) => {
    cam.transform.SetPositionAndRotation(eye, UnityEngine.Quaternion.LookRotation(look - eye)); cam.fieldOfView = fov; cam.nearClipPlane = 0.06f; cam.farClipPlane = 3000f;
    hold(k, eye, look - eye);
    cam.targetTexture = big; cam.Render(); cam.targetTexture = null;
    UnityEngine.Graphics.Blit(big, small); UnityEngine.RenderTexture.active = small; tex.ReadPixels(new UnityEngine.Rect(0, 0, W, H), 0, 0); tex.Apply(); UnityEngine.RenderTexture.active = was;
    System.IO.File.WriteAllBytes(file, file.EndsWith(".png") ? tex.EncodeToPNG() : tex.EncodeToJPG(95));
  };`;
const done = ' UnityEngine.Object.DestroyImmediate(tex); big.Release(); small.Release(); UnityEngine.Object.DestroyImmediate(big); UnityEngine.Object.DestroyImmediate(small); ';

const lay = `
  UnityEditor.ShaderUtil.allowAsyncCompilation = false;
  TestGrounds.Use("cap-landing");
  foreach (var d in UnityEngine.Object.FindObjectsByType<TestGroundDrawn>(UnityEngine.FindObjectsSortMode.None)) d.Draw();
  foreach (var s in UnityEngine.Object.FindObjectsByType<TestGroundScattered>(UnityEngine.FindObjectsSortMode.None)) s.Draw();
  foreach (var g in UnityEngine.Object.FindObjectsByType<TestGroundGrass>(UnityEngine.FindObjectsSortMode.None)) g.Make(new UnityEngine.Vector2(-9999f, -9999f));
  var water = UnityEngine.GameObject.Find("Test ground water").transform; water.position = new UnityEngine.Vector3(water.position.x, TestGrounds.Current.Water, water.position.z);
  UnityEngine.GameObject.Find("Figure, 1.8 m").transform.position = new UnityEngine.Vector3(0f, -1000f, 0f);
  var plan = TestGroundVillages.Plan("cap-landing");
  CapTownShown.Show(new CapTownLight(plan, TestGrounds.Current.Height), UnityEngine.Vector3.zero);
  int glowing = 0; foreach (var s in UnityEngine.Object.FindObjectsByType<TestGroundScattered>(UnityEngine.FindObjectsSortMode.None)) glowing += CapTownShown.Glowing(s.transform);
  UnityEngine.RenderSettings.skybox = new UnityEngine.Material(UnityEngine.Shader.Find("Boat/Cap sky")) { name = "Cap sky", hideFlags = UnityEngine.HideFlags.DontSave };
  var urp = UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset; UnityEditor.SessionState.SetFloat("cap-walk shadows", urp.shadowDistance); urp.shadowDistance = 260f;
  var l = CapTownShown.Light;
  return l.canopies.Count + " caps, " + l.lamps.Count + " lamps, " + l.rooms.Count + " rooms, " + l.grid.crowded + " cells over full, " + glowing + " things that glow";`;

const stood = (hour, eyes = []) => `
  foreach (var c in UnityEngine.Resources.FindObjectsOfTypeAll<CapFolkShown>()) if (c != null) UnityEngine.Object.DestroyImmediate(c.gameObject);
  var by = new float[] { ${eyes.map(f).join(',')} };
  var eyes = new System.Collections.Generic.List<UnityEngine.Vector4>(); for (int i = 0; i < by.Length; i += 4) eyes.Add(new UnityEngine.Vector4(by[i], by[i + 1], by[i + 2], by[i + 3]));
  var plan = TestGroundVillages.Plan("cap-landing");
  var shown = CapFolkShown.Of(null, "Folk at ${hour.toLowerCase()}", new CapTown(CapLanding.Plan, plan).Folk(CapHour.${hour}, plan), eyes);
  foreach (var t in shown.GetComponentsInChildren<UnityEngine.Transform>()) t.gameObject.hideFlags = UnityEngine.HideFlags.DontSave;
  return shown.Walking;`;

async function laid() {
  const open = editor.text(await editor.evaluate(`return UnityEngine.SceneManagement.SceneManager.GetActiveScene().path + (UnityEngine.RenderSettings.skybox != null ? "|" + UnityEngine.RenderSettings.skybox.name : "") + (CapTownShown.Light != null ? "|lit" : "");`));
  if (!afresh && open.includes('CityTestGround') && open.includes('Cap sky') && open.includes('lit')) return;
  const t = Date.now();
  if (await editor.playing()) await editor.stopPlay();
  await editor.evaluate(`UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${scene}"); return 1;`, { timeoutSeconds: 900 });
  console.log(`the town laid in ${((Date.now() - t) / 1000).toFixed(0)} s: ${editor.text(await editor.evaluate(lay, { timeoutSeconds: 900 }))}; ${((Date.now() - t) / 1000).toFixed(0)} s`);
}

async function views(folder) {
  const set = JSON.parse(readFileSync('docs/design/studies/city-from-ground/quarters/cap/town/views.json', 'utf8'));
  mkdirSync(folder, { recursive: true });
  for (const { name, ...v } of set.views) for (const light of v.lights) {
    if (only && !only.includes(`${name}-${light}`)) continue;
    if (!(light in studied) || (studied[light] < 0 && !byDay[light])) continue;
    const [ex, eu, ez] = v.eye, [ax, au, az] = v.at;
    const k = studied[light] >= 0 ? `between(${f(studied[light])})` : `new float[] { ${byDay[light].map(f).join(',')} }`;
    await editor.evaluate(stood(light === 'dusk' ? 'Dusk' : 'Noon'), { timeoutSeconds: 300 });
    await editor.evaluate(`${helpers} System.Func<float, float, float> up = (x, z) => x < 0f || z < 0f || x > TestGrounds.Current.Size || z > TestGrounds.Current.Size ? TestGrounds.Current.Water : UnityEngine.Mathf.Max(TestGrounds.Current.Water, TestGrounds.Current.Height(x, z));
      shoot(new UnityEngine.Vector3(${f(ex)}, up(${f(ex)}, ${f(ez)}) + ${f(eu)}, ${f(ez)}), new UnityEngine.Vector3(${f(ax)}, up(${f(ax)}, ${f(az)}) + ${f(au)}, ${f(az)}), ${f(v.fov)}, ${k}, "${slash(path.join(folder, `${name}-${light}.jpg`))}"); ${done} return 1;`, { timeoutSeconds: 600 });
    console.log(path.join(folder, `${name}-${light}.jpg`));
  }
}

async function one(folder, name, eye, look, fov, light, hour = 'noon') {
  mkdirSync(folder, { recursive: true });
  const [a, b] = [eye, look].map((p) => `new UnityEngine.Vector3(${p.split(',').map(f).join(', ')})`);
  const file = path.join(folder, `${name}.jpg`);
  await editor.evaluate(stood(hour === 'dusk' ? 'Dusk' : 'Noon', [...eye.split(',').map(Number), 0]), { timeoutSeconds: 300 });
  await editor.evaluate(`${helpers} shoot(${a}, ${b}, ${f(fov)}, between(${f(light)}), "${slash(file)}"); ${done} return 1;`, { timeoutSeconds: 600 });
  console.log(file);
}

async function film(csv, out) {
  const rows = readFileSync(csv, 'utf8').trim().split('\n').slice(1).map((l) => l.split(','));
  const frames = `${out}-frames`;
  const mine = rows.map((r, i) => ({ i, shot: r[0], n: r.slice(2).map(Number) })).filter((r) => r.i >= from && r.i <= to && r.i % every === 0);
  if (from === 0) rmSync(frames, { recursive: true, force: true });
  mkdirSync(frames, { recursive: true });
  const hours = JSON.parse(readFileSync(`${csv}.hours.json`, 'utf8'));
  const t = Date.now(), chunk = 60, began = 40;
  let peopled = '';
  for (let s = 0; s < mine.length;) {
    if (mine[s].shot !== peopled) {
      peopled = mine[s].shot;
      const by = rows.map((r, i) => [r, i]).filter(([r]) => r[0] === peopled).filter((_, i) => i % 15 === 0).flatMap(([r, i]) => [r[4], r[5], r[6], began + i / 30].map(Number));
      await editor.evaluate(stood(hours[peopled], by), { timeoutSeconds: 300 });
    }
    const shot = mine[s].shot, part = [];
    while (s < mine.length && mine[s].shot === shot && part.length < chunk) part.push(mine[s++]);
    await editor.evaluate(`${helpers} var n = new float[] { ${part.flatMap((r) => [r.i, ...r.n]).map(f).join(',')} };
      for (int k = 0; k < n.Length; k += 9) { folk.Step(${f(began)} + n[k] / 30f); shoot(new UnityEngine.Vector3(n[k + 3], n[k + 4], n[k + 5]), new UnityEngine.Vector3(n[k + 6], n[k + 7], n[k + 8]), n[k + 2], between(n[k + 1]), "${slash(frames)}/f" + ((int)(n[k] + 0.5f)).ToString("00000") + ".jpg"); } ${done} return 1;`, { timeoutSeconds: 900 });
    process.stdout.write(`\r${s} of ${mine.length} frames, ${((Date.now() - t) / 1000).toFixed(0)} s`);
  }
  process.stdout.write('\n');
  made(csv, out);
}

function made(csv, out) {
  const rows = readFileSync(csv, 'utf8').trim().split('\n').slice(1), frames = `${out}-frames`, looked = `${out.replace(/\.mp4$/, '')}-looked`;
  const rate = 30 / every, all = readdirSync(frames).filter((n) => /^f\d+\.jpg$/.test(n)).sort(), long = all.length / rate, list = path.join(frames, 'all.txt'), passes = path.join(frames, 'pass');
  writeFileSync(list, all.map((n) => `file '${n}'\nduration ${(1 / rate).toFixed(6)}`).join('\n') + '\n');
  for (const p of [1, 2]) {
    const r = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-f', 'concat', '-safe', '0', '-i', list, '-vf', `fps=${rate},fade=t=in:st=0:d=0.4,fade=t=out:st=${(long - 1).toFixed(2)}:d=1,format=yuv420p`, '-c:v', 'libx264', '-preset', 'slow', '-b:v', rateOf, '-maxrate', '4200k', '-bufsize', '8400k', '-pass', String(p), '-passlogfile', passes, '-movflags', '+faststart', ...(p === 1 ? ['-f', 'null', '-'] : [out])], { encoding: 'utf8' });
    if (r.status !== 0) throw new Error(`ffmpeg: ${r.stderr}`);
  }
  rmSync(looked, { recursive: true, force: true });
  mkdirSync(looked, { recursive: true });
  for (let i = 0; i < all.length; i += Math.round(2 * rate)) copyFileSync(path.join(frames, all[i]), path.join(looked, all[i]));
  console.log(`${out}: ${long.toFixed(1)} s of ${rows.length} frames; ${readdirSync(looked).length} to look at in ${looked}`);
}

const [what, ...rest] = args;
if (what === 'join') made(...rest);
else {
  await take('cap-walk.mjs');
  const began = Date.now();
  try {
    await editor.ready();
    await laid();
    if (what === 'views') await views(rest[0]);
    else if (what === 'at') await one(...rest);
    else if (what === 'film') await film(rest[0], rest[1]);
    else throw new Error('cap-walk.mjs film|views|at|join: its first line says how');
  } finally {
    if (!keep) {
      await editor.tryEvaluate(`CapTownShown.Hide(); TestGrounds.Use("valley"); var urp = UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset; float was = UnityEditor.SessionState.GetFloat("cap-walk shadows", 0f); if (was > 0f) urp.shadowDistance = was; UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${world}", UnityEditor.SceneManagement.OpenSceneMode.Single); return 1;`, { timeoutSeconds: 120 });
    }
    release();
  }
  console.log(`${((Date.now() - began) / 1000).toFixed(1)} s`);
}
