#!/usr/bin/env node
// Screenshots of the close water at a wind level set by hand, for judging the sea's look: each view is shot after the sea has run some seconds in it (foam needs the waves to move), then a contact sheet (tools/views/sheet.py).
import { execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, statSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../lib/editor.mjs';
import { here, root } from '../lib/machine.mjs';
import { readViews } from '../lib/views.mjs';
import { take } from '../lib/lock.mjs';

const usage = `node tools/views/water.mjs <folder> [strength 0-6, default 2] [seconds to run each view, default 14] [views file]
  the views (default tools/views/near/water-views.txt), one a line:  name  clock(s)  hour  x  y  z  yaw  pitch`;
const args = process.argv.slice(2);
if (!args[0] || args[0] === '--help' || args[0] === '-h') { console.log(usage); process.exit(args[0] ? 0 : 1); }
const out = path.resolve(args[0]);
const wind = args[1] ?? '2', run = Number(args[2] ?? 14);
const file = path.resolve(args[3] ?? path.join(root, 'tools', 'views', 'near', 'water-views.txt'));
mkdirSync(out, { recursive: true });

const r = async (code) => editor.text(await editor.evaluate(code));

try {
  await take('water.mjs');
  await editor.ready();
  await editor.autoTick(true);
  console.log(await r(`UnityEditor.AssetDatabase.Refresh();
var sb = new System.Text.StringBuilder();
foreach (var m in UnityEditor.ShaderUtil.GetShaderMessages(UnityEngine.Shader.Find("Boat/Sea"))) if (m.severity == UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error) sb.Append(m.message + " (" + m.line + "); ");
return sb.Length == 0 ? "shader ok" : sb.ToString();`));
  await editor.play({ when: 'UnityEngine.Application.isPlaying && UnityEngine.Time.time > 2' });
  await r(`var m = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (m != null) m.show = false;
var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false; return 1;`);
  for (const v of readViews(file, ['name', 'clock', 'hour', 'x', 'y', 'z', 'yaw', 'pitch', 'rest'])) {
    await r(`FrameMeter.Set(new BenchView { name = "${v.name}", clock = ${v.clock}, hour = ${v.hour}f, at = new UnityEngine.Vector3(${v.x}f, ${v.y}f, ${v.z}f), yaw = ${v.yaw}f, pitch = ${v.pitch}f, weather = ViewWeather.Fair(${wind}f, 0.4f) }); return 1;`);
    const from = await editor.evaluate('return (int)UnityEngine.Time.time;');
    await editor.until(`return (int)UnityEngine.Time.time >= ${from + run};`, { seconds: run * 20 + 60, every: 300 });
    const shot = path.join(out, `${v.name}.png`);
    if (!(await editor.capture(shot))) console.log(`capture failed: ${v.name}`);
    for (let n = 0; n < 50 && !(existsSync(shot) && statSync(shot).size > 0); n++) await editor.tryEvaluate('return 1;');
  }
  execFileSync(here.python, [path.join(root, 'tools', 'views', 'sheet.py'), out], { stdio: 'ignore' });
  console.log(path.join(out, 'sheet.png'));
} catch (e) { editor.fail(e); }
