#!/usr/bin/env node
// The surf (B06), in Play mode in the open Editor. With no folder: the game begun wrecked on the starting island, then tools/measure/sea/surf.cs (twenty places in its surf, the graphics card's surface against Sea.Sample, at 1 m and 3 m waves, and how far out they break). With "shots <folder>": a picture of each view of tools/views/near/surf-views.txt after the sea has run some seconds in it, and a contact sheet.
import { execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, statSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import * as editor from '../../lib/editor.mjs';
import { here as machine, root } from '../../lib/machine.mjs';
import { readViews } from '../../lib/views.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/sea/surf.mjs [--stop]                       the drawn and the floated-on surf at twenty places, and whether they agree to 5 cm
node tools/measure/sea/surf.mjs shots <folder> [seconds] [views]   pictures of the surf (views: tools/views/near/surf-views.txt)`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const here = path.dirname(fileURLToPath(import.meta.url));

async function check() {
  await editor.evaluate('Castaway.Instance.Begin(); return 1;');
  await editor.until('var p = IslandPlan.Wreck(Islands.Instance.seed); var b = Islands.Instance.BedAt(p.centre); return b.present && UnityEngine.Mathf.Abs(UnityEngine.Shader.GetGlobalVector("_SeaBedRect").x - b.corner.x) < 0.01f;', { seconds: 120, what: 'the starting island built' });
  await editor.seconds(1);
  console.log(editor.text(await editor.evaluate(readFileSync(path.join(here, 'surf.cs'), 'utf8'), { timeoutSeconds: 120 })).trim());
}

async function shots(folder, run, file) {
  const out = path.resolve(folder);
  mkdirSync(out, { recursive: true });
  await editor.evaluate(`var m = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (m != null) m.show = false;
var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false; return 1;`);
  for (const v of readViews(file, ['name', 'clock', 'hour', 'x', 'y', 'z', 'yaw', 'pitch', 'strength', 'tx', 'tz', 'rest'])) {
    await editor.evaluate(`FrameMeter.Set(new BenchView { name = "${v.name}", clock = ${v.clock}, hour = ${v.hour}f, at = new UnityEngine.Vector3(${v.x}f, ${v.y}f, ${v.z}f), yaw = ${v.yaw}f, pitch = ${v.pitch}f, weather = ViewWeather.Fair(${v.strength}f, 0.4f) });
var sea = SeaInScene.Handed.InScene; var w = sea.weather; w.windToward = new UnityEngine.Vector2(${v.tx}f, ${v.tz}f); w.swellHeight = 0f; sea.weather = w; return 1;`);
    await editor.until(`var p = new UnityEngine.Vector2(${v.x}f, ${v.z}f); foreach (var plan in Islands.Instance.Plans) if ((plan.centre - p).magnitude < plan.half + 50f) return Islands.Instance.Ready; return true;`, { seconds: 120, what: `the island by ${v.name} built` });
    const from = await editor.evaluate('return (int)UnityEngine.Time.time;');
    await editor.until(`return (int)UnityEngine.Time.time >= ${from + run};`, { seconds: run * 20 + 60, every: 300 });
    const shot = path.join(out, `${v.name}.png`);
    if (!(await editor.capture(shot))) console.log(`capture failed: ${v.name}`);
    for (let n = 0; n < 50 && !(existsSync(shot) && statSync(shot).size > 0); n++) await editor.tryEvaluate('return 1;');
    console.log(shot);
  }
  execFileSync(machine.python, [path.join(root, 'tools', 'views', 'sheet.py'), out], { stdio: 'ignore' });
  console.log(path.join(out, 'sheet.png'));
}

try {
  if (args[0] === 'shots') await take('surf.mjs shots');
  await editor.ready();
  await editor.play();
  if (args[0] === 'shots') await shots(args[1] ?? 'surf-shots', Number(args[2] ?? 12), path.resolve(args[3] ?? path.join(root, 'tools', 'views', 'near', 'surf-views.txt')));
  else await check();
  if (args.includes('--stop')) await editor.stopPlay();
} catch (e) {
  editor.fail(e);
}
