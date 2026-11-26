#!/usr/bin/env node
// The foam's look in a great storm, a gale and a fresh sea (F34): Play mode in the open Editor, the view held over the open sea from the deck (3 m, looking down 12 degrees), from 30 m up (looking down 55) or straight down from 40 m and 150 m (--looks), the weather held (FrameMeter.Set), the foam left to build for --settle seconds, then a picture of each; --eval runs C# before each sea is set (a layer of the foam switched off).
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';

const usage = `node tools/measure/sea/foam-grid.mjs <folder> [--seas storm,gale,fresh] [--settle 50] [--eval "<C#>"] [--tag <name>] [--looks deck,above,down40,down150]
    <folder>/<tag><sea>-deck.png and <tag><sea>-above.png for each sea`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h') || !args[0]) { console.log(usage); process.exit(args[0] ? 0 : 1); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const folder = path.resolve(args[0]);
const seas = flag('--seas', 'storm,gale,fresh').split(',');
const settle = Number(flag('--settle', 50));
const before = flag('--eval', '');
const tag = flag('--tag', '');
const weather = { storm: 'ViewWeather.StormOverhead', gale: 'ViewWeather.Fair(4.5f, 0.8f)', fresh: 'ViewWeather.Fair(3f, 0.4f)' };
const allLooks = { deck: { up: 3, pitch: -12 }, above: { up: 30, pitch: -55 }, down40: { up: 40, pitch: -89.9 }, down150: { up: 150, pitch: -89.9 } };
const looks = Object.fromEntries(flag('--looks', 'deck,above').split(',').map((k) => [k, allLooks[k]]));
const wait = (ms) => new Promise((r) => setTimeout(r, ms));
const set = (sea, look) => editor.evaluate(`${before}
var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false; var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false;
var w = ${weather[sea]}; float yaw = UnityEngine.Mathf.Atan2(w.windToward.x, w.windToward.y) * UnityEngine.Mathf.Rad2Deg + 90f;
FrameMeter.Set(new BenchView { name = "f34", clock = 2400, hour = 12f, at = new UnityEngine.Vector3(-8000f, ${look.up}f, 12000f), yaw = yaw, pitch = ${look.pitch}f, weather = w }); return 1;`);

let ok = false;
try {
  mkdirSync(folder, { recursive: true });
  await editor.ready();
  if (await editor.playing()) await editor.stopPlay();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SeaFoam.Instance != null' });
  for (const sea of seas) {
    let first = true;
    for (const [name, look] of Object.entries(looks)) {
      await set(sea, look);
      await wait((first ? settle : 8) * 1000);
      first = false;
      const file = path.join(folder, `${tag}${sea}-${name}.png`);
      await editor.capture(file);
      console.log(file);
    }
  }
  ok = true;
} catch (e) { editor.fail(e); }
finally { await editor.stopPlay().catch(() => { }); }
process.exit(ok ? 0 : 1);
