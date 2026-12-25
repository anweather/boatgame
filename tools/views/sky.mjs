#!/usr/bin/env node
// Screenshots of the sky at fixed moments, for judging clouds: each view fixes the shared clock and the hour, puts the camera somewhere and looks a way; the sky shaders are reimported first and their errors printed.
import { appendFileSync, existsSync, mkdirSync, rmSync, statSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../lib/editor.mjs';
import { root } from '../lib/machine.mjs';
import { readViews, forced, held, flash, fog, worldKm } from '../lib/views.mjs';
import { take } from '../lib/lock.mjs';
import { onExit } from '../lib/steps.mjs';

const usage = `node tools/views/sky.mjs <folder> [views file] [--keep]
  views file (default tools/views/sky/sky-views.txt), one view a line:
    name  clock(s)  hour  x  y  z  yaw(deg, 0 north, 90 east)  pitch(deg up)  [fov  [weather]]
  weather sets the same weather everywhere by hand (Sky.force): the fields of WeatherCells.Local, e.g. high=0.8,humidity=0.2;
    with storm=<km>@<bearing>:<size> a storm at its height held exactly that far off that way from the camera over that
    sky (the storm sites moved with it, so its ground is whole round it; fair cumulus when no field is given);
    with flash=<km>@<bearing> (or bolt=, a strike on the sea) a lightning flash held at full strength that far off that way,
    600 m over the cloud base (Lightning.Held); flash=off: none; the clock's own flashes are not drawn while either is given
    with fog=<0 to 1> a fog bank held over the camera at that amount (Sky.heldFog)
    with world=<km> (or world=flat) the world's radius in the drawing (B175, WorldRadius.Km; a new game's 2,000 km when not given, T27)
  --keep leaves Play mode running, for more shots (default: stopped when done, T09; --stop, as before, is the default).
  --air also writes air.txt in the folder: the air each view was drawn in, as the shaders get it (the scene's fog
    density and colour, _FarAir, _FogLook, _StormMurk), to the last bit, to compare two runs (B166).`;
const all = process.argv.slice(2);
const air = all.includes('--air');
const keep = all.includes('--keep');
const args = all.filter((a) => a !== '--air' && a !== '--keep' && a !== '--stop');
if (!args[0] || args[0] === '--help' || args[0] === '-h') { console.log(usage); process.exit(args[0] ? 0 : 1); }
onExit('sky.mjs', 'measure');
const out = path.resolve(args[0]);
let file = args[1];
file = path.resolve(file ?? path.join(root, 'tools', 'views', 'sky', 'sky-views.txt'));
mkdirSync(out, { recursive: true });
if (air) rmSync(path.join(out, 'air.txt'), { force: true });

const r = async (code) => editor.text(await editor.evaluate(code));

try {
  await take('sky.mjs');
  await editor.ready();
  console.log(await r(`UnityEditor.AssetDatabase.Refresh();
foreach (var p in new[]{"Assets/Boat/Scripts/Sky/Shaders/Sky.shader","Assets/Boat/Scripts/Sky/Shaders/CloudPass.shader"}) UnityEditor.AssetDatabase.ImportAsset(p, UnityEditor.ImportAssetOptions.ForceUpdate);
var sb = new System.Text.StringBuilder();
foreach (var n in new[]{"Boat/Sky","Hidden/Boat/Cloud Pass"}) foreach (var m in UnityEditor.ShaderUtil.GetShaderMessages(UnityEngine.Shader.Find(n))) if (m.severity == UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error) sb.Append(n + ": " + m.message + " (" + m.line + "); ");
return sb.Length == 0 ? "shaders ok" : sb.ToString();`));
  await editor.play({ when: 'UnityEngine.Application.isPlaying && UnityEngine.Time.time > 2' });
  const worldBefore = await r('return Pace.Settings[WorldRadius.Km].ToString(System.Globalization.CultureInfo.InvariantCulture);');
  await r(`var h = UnityEngine.Object.FindFirstObjectByType<Helm>(); h.Aboard(false); h.overview.enabled = false;
var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false;
SkyInScene.Handed.InScene.driveSea = false; return 1;`);
  for (const v of readViews(file, ['name', 'clock', 'hour', 'x', 'y', 'z', 'yaw', 'pitch', 'fov', 'weather'])) {
    const fov = v.fov || '60';
    const weather = v.weather;
    await r(`GameClock.AskSource("sky.mjs", GameClock.Rank.Measurer, () => (double)${v.clock}); SkyInScene.Handed.InScene.SetHour(${v.hour}f); SkyInScene.Handed.InScene.force = ${forced(weather)}; SkyInScene.Handed.InScene.held = ${held(weather, v)}; Lightning.Held = ${flash(weather, v)}; SkyInScene.Handed.InScene.heldFog = ${fog(weather)};
var wp = Pace.Settings; wp[WorldRadius.Km] = ${worldKm(weather)}; Pace.Change(wp);
var c =UnityEngine.Camera.main; c.transform.position = new UnityEngine.Vector3(${v.x}f, ${v.y}f, ${v.z}f);
c.transform.rotation = UnityEngine.Quaternion.Euler(-(${v.pitch}f), ${v.yaw}f, 0f); c.fieldOfView = ${fov}f; return 1;`);
    await editor.frames(30);
    await editor.until('FarShapes.Instance == null || FarShapes.Instance.Ready', { seconds: 60, every: 500, what: 'the far shapes made' }).catch(() => console.log(`far shapes not all made: ${v.name}`));
    await editor.frames(60);
    const shot = path.join(out, `${v.name}.png`);
    if (!(await editor.capture(shot))) console.log(`capture failed: ${v.name}`);
    for (let n = 0; n < 50 && !(existsSync(shot) && statSync(shot).size > 0); n++) await editor.tryEvaluate('return 1;');
    console.log(shot);
    if (air) appendFileSync(path.join(out, 'air.txt'), `${v.name} ${await r(`var i = System.Globalization.CultureInfo.InvariantCulture; System.Func<float, string> f = x => x.ToString("R", i); System.Func<UnityEngine.Vector4, string> w = x => f(x.x) + "," + f(x.y) + "," + f(x.z) + "," + f(x.w);
var c = UnityEngine.RenderSettings.fogColor; var sky = UnityEngine.RenderSettings.skybox;
return "density " + f(UnityEngine.RenderSettings.fogDensity) + " colour " + w(new UnityEngine.Vector4(c.r, c.g, c.b, c.a)) + " farAir " + w(UnityEngine.Shader.GetGlobalVector("_FarAir")) + " fogLook " + w(UnityEngine.Shader.GetGlobalVector("_FogLook")) + " murk " + f(UnityEngine.Shader.GetGlobalFloat("_StormMurk")) + " skyMurk " + f(sky != null ? sky.GetFloat("_StormMurk") : -1f);`)}
`);
  }
  await r(`var wp = Pace.Settings; wp[WorldRadius.Km] = ${worldBefore.replace(/"/g, '')}f; Pace.Change(wp); return 1;`);
  if (!keep) { await r('GameClock.GiveUpSource("sky.mjs"); SkyInScene.Handed.InScene.held = null; SkyInScene.Handed.InScene.heldFog = null; Lightning.Held = null; return 1;'); await editor.stopPlay(); }
} catch (e) { editor.fail(e); }
