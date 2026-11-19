#!/usr/bin/env node
// Screenshots of the sky at fixed moments, for judging clouds: each view fixes the shared clock and the hour, puts the camera somewhere and looks a way; the sky shaders are reimported first and their errors printed.
import { existsSync, mkdirSync, statSync } from 'node:fs';
import path from 'node:path';
import * as editor from './lib/editor.mjs';
import { root } from './lib/machine.mjs';
import { readViews, forced, held, flash } from './lib/views.mjs';
import { take } from './lib/lock.mjs';

const usage = `node tools/sky.mjs <folder> [views file] [--stop]
  views file (default tools/sky-views.txt), one view a line:
    name  clock(s)  hour  x  y  z  yaw(deg, 0 north, 90 east)  pitch(deg up)  [fov  [weather]]
  weather sets the same weather everywhere by hand (Sky.force): the fields of WeatherCells.Local, e.g. high=0.8,humidity=0.2;
    with storm=<km>@<bearing>:<size> a storm at its height held exactly that far off that way from the camera over that
    sky (the storm sites moved with it, so its ground is whole round it; fair cumulus when no field is given);
    with flash=<km>@<bearing> (or bolt=, a strike on the sea) a lightning flash held at full strength that far off that way,
    600 m over the cloud base (Lightning.Held); flash=off: none; the clock's own flashes are not drawn while either is given
  --stop leaves Play mode stopped (default: left running, for more shots).`;
const args = process.argv.slice(2);
if (!args[0] || args[0] === '--help' || args[0] === '-h') { console.log(usage); process.exit(args[0] ? 0 : 1); }
const out = path.resolve(args[0]);
let file = args[1], stop = args[2];
if (file === '--stop') { stop = '--stop'; file = undefined; }
file = path.resolve(file ?? path.join(root, 'tools', 'sky-views.txt'));
mkdirSync(out, { recursive: true });

const r = async (code) => editor.text(await editor.evaluate(code));

try {
  await take('sky.mjs');
  await editor.ready();
  console.log(await r(`UnityEditor.AssetDatabase.Refresh();
foreach (var p in new[]{"Assets/Boat/Shaders/Sky.shader","Assets/Boat/Shaders/CloudPass.shader"}) UnityEditor.AssetDatabase.ImportAsset(p, UnityEditor.ImportAssetOptions.ForceUpdate);
var sb = new System.Text.StringBuilder();
foreach (var n in new[]{"Boat/Sky","Hidden/Boat/Cloud Pass"}) foreach (var m in UnityEditor.ShaderUtil.GetShaderMessages(UnityEngine.Shader.Find(n))) if (m.severity == UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error) sb.Append(n + ": " + m.message + " (" + m.line + "); ");
return sb.Length == 0 ? "shaders ok" : sb.ToString();`));
  await editor.play({ when: 'UnityEngine.Application.isPlaying && UnityEngine.Time.time > 2' });
  await r(`var h = UnityEngine.Object.FindFirstObjectByType<Helm>(); h.Aboard(false); h.overview.enabled = false;
var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false;
Sky.Instance.driveSea = false; return 1;`);
  for (const v of readViews(file, ['name', 'clock', 'hour', 'x', 'y', 'z', 'yaw', 'pitch', 'fov', 'weather'])) {
    const fov = v.fov || '60';
    const weather = v.weather;
    await r(`GameClock.Source = () => (double)${v.clock}; Sky.Instance.SetHour(${v.hour}f); Sky.Instance.force = ${forced(weather)}; Sky.Instance.held = ${held(weather, v)}; Lightning.Held = ${flash(weather, v)};
var c = UnityEngine.Camera.main; c.transform.position = new UnityEngine.Vector3(${v.x}f, ${v.y}f, ${v.z}f);
c.transform.rotation = UnityEngine.Quaternion.Euler(-(${v.pitch}f), ${v.yaw}f, 0f); c.fieldOfView = ${fov}f; return 1;`);
    await editor.frames(30);
    await editor.frames(60);
    const shot = path.join(out, `${v.name}.png`);
    if (!(await editor.capture(shot))) console.log(`capture failed: ${v.name}`);
    for (let n = 0; n < 50 && !(existsSync(shot) && statSync(shot).size > 0); n++) await editor.tryEvaluate('return 1;');
    console.log(shot);
  }
  if (stop === '--stop') { await r('GameClock.Source = null; Sky.Instance.held = null; Lightning.Held = null; return 1;'); await editor.stopPlay(); }
} catch (e) { editor.fail(e); }
