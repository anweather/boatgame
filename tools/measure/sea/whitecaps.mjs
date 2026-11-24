#!/usr/bin/env node
// How much of the open sea is in whitecaps at each wind level (B218, B221): Play mode in the open Editor, the view held 400 m off the village's dock 3 m up (FrameMeter.Set) in a fair sky (ViewWeather.Fair) at each wind level, the wind blowing onshore, then tools/measure/sea/foam.cs: the share of the sea round the view that is thick foam and thin foam or more. With --pictures <folder>: from over the dock's foot looking out along it at levels 2, 3 and 4.
import { mkdirSync, readFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import * as editor from '../../lib/editor.mjs';

const usage = `node tools/measure/sea/whitecaps.mjs [--levels 1,2,3,4,5,6] [--settle 50] [--pictures <folder>]
    a line for each wind level: the wind, the sea, where crests fold, the thick and the thin-or-more foam's shares`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const levels = flag('--levels', '1,2,3,4,5,6').split(',').map(Number);
const settle = Number(flag('--settle', 50));
const pictures = flag('--pictures', null);
const wait = (ms) => new Promise((r) => setTimeout(r, ms));
const foam = readFileSync(path.join(path.dirname(fileURLToPath(import.meta.url)), 'foam.cs'), 'utf8').split('\n').filter((l) => !l.startsWith('//')).join('\n');

const set = (level, far) => editor.evaluate(`var home = IslandPlan.Home(Village.Instance.seed); var way = new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized; var at = Village.Instance.DockHead + way * ${far}f + UnityEngine.Vector3.up * 3f; float yaw = UnityEngine.Mathf.Atan2(way.x, way.z) * UnityEngine.Mathf.Rad2Deg;
var w = ViewWeather.Fair(${level}f, 0.4f); w.windToward = new UnityEngine.Vector2(-way.x, -way.z);
var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false; var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false;
FrameMeter.Set(new BenchView { name = "whitecaps", clock = 2400, hour = 11f, at = at, yaw = yaw, pitch = -6f, weather = w }); return 1;`);

try {
  await editor.ready();
  if (await editor.playing()) await editor.stopPlay();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Village.Instance != null && SeaFoam.Instance != null' });
  for (const level of levels) {
    await set(level, 400);
    await wait(settle * 1000);
    console.log(`level ${level}: ${editor.text(await editor.evaluate(foam, { timeoutSeconds: 120 }))}`);
  }
  if (pictures) {
    mkdirSync(path.resolve(pictures), { recursive: true });
    for (const level of [2, 3, 4]) {
      await set(level, -20);
      await wait(30000);
      await editor.capture(path.join(path.resolve(pictures), `beach-level-${level}.png`));
      console.log(`  the picture beach-level-${level}.png`);
    }
  }
  await editor.stopPlay();
} catch (e) {
  console.error(e?.message ?? String(e));
  process.exit(1);
}
