#!/usr/bin/env node
// A village hut and the dock burning (X18), in the open Editor's Play mode: the player stood off the first hut looking at it; a fire lit at its wall beside the doorway at noon and pictured 1, 3 and 10 minutes old, the same at night; the dock lit at its middle and pictured at 1 and 3 minutes; each picture with the burning patches, the roofs gone and the frame's time; and the village's patches' costs over 300 frames with a third hut alight.
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/land/hut-fire.mjs <folder> [--only noon,night,dock,cost] [--times 8]';
const args = process.argv.slice(2);
if (!args[0] || args.includes('--help')) { console.log(usage); process.exit(args[0] ? 0 : 1); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const folder = path.resolve(args[0]);
const only = flag('--only', 'noon,night,dock,cost').split(',');
const times = Number(flag('--times', 8));
const pre = `var s = Sailor.Mine; var vp = VillagePatches.Instance; var v = Village.Instance; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up; var home = IslandPlan.Home(v.seed);
UnityEngine.Vector3 Ground(UnityEngine.Vector3 p) { p.y = UnityEngine.Mathf.Max(home.Height(new UnityEngine.Vector2(p.x, p.z)), 0f); return p; }
float Yaw(UnityEngine.Vector3 d) => UnityEngine.Mathf.Atan2(d.x, d.z) * UnityEngine.Mathf.Rad2Deg;`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));
mkdirSync(folder, { recursive: true });

async function shot(name) {
  await editor.frames(40);
  const file = path.join(folder, `${name}.png`);
  await editor.capture(file);
  console.log(`  ${name}: ${await ev('return string.Format(inv, "{0} burning, the roofs gone {1}, {2:0.00} h, a frame {3:0.0} ms", vp.Burning, System.Linq.Enumerable.Count(vp.Buildings, b => b.roofGone), SkyInScene.Handed.InScene.hour, UnityEngine.Time.smoothDeltaTime * 1000f);')} -> ${file}`);
}

async function hour(h) {
  await ev(`SkyInScene.Handed.InScene.SetHour(${h}f); return 1;`);
  await editor.frames(10);
}

async function burnFor(minutes) {
  const w0 = Number(await ev('return GameClock.World.ToString(inv);'));
  await ev(`GameClock.SetMultiplier(${times}f); return 1;`);
  await editor.until(`return GameClock.World >= ${w0 + minutes * 60};`, { seconds: 900, every: 1000, what: `${minutes} minutes of fire` });
  await ev('GameClock.SetMultiplier(1f); return 1;');
}

async function standOff(target, metres, height) {
  await ev(`var at = ${target}; var away = at - v.Fire; away.y = 0f; away = away.sqrMagnitude > 0.01f ? away.normalized : UnityEngine.Vector3.forward; var feet = Ground(at + away * ${metres}f); s.Strand(feet, Yaw(at - feet)); s.TestLook(() => at + up * ${height}f); return 1;`);
  await editor.frames(40);
}

async function series(name, target, light, minutes, metres, height) {
  await standOff(target, metres, height);
  await shot(`${name}-before`);
  console.log(`${name}: ${await ev(`return vp.Light(${light}, 0.8f) + " patches lit";`)}`);
  let at = 0;
  for (const m of minutes) {
    await burnFor(m - at);
    at = m;
    await shot(`${name}-${m}min`);
  }
}

let done = false;
try {
  await take('hut-fire.mjs');
  await editor.ready();
  if (await editor.playing()) await editor.stopPlay();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Village.Instance != null && Islands.Instance.Ready && VillagePatches.Instance != null && Sailor.Mine != null' });
  await ev('var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false; return 1;');
  await editor.frames(240);
  console.log(`the village: ${await ev('int n = 0; foreach (var b in vp.Buildings) n += b.set.Count; return vp.Buildings.Count + " buildings, " + n + " patches";')}`);
  const hut = 'v.Huts[0].middle';
  const door = 'v.Huts[0].Door + up * 0.3f';
  if (only.includes('noon')) {
    await hour(12);
    await series('hut-noon', hut, door, [1, 3, 10], 9, 1.6);
  }
  if (only.includes('night')) {
    await hour(22);
    await series('hut-night', 'v.Huts[2].middle', 'v.Huts[2].Door + up * 0.3f', [1, 3], -7, 1.6);
  }
  if (only.includes('dock')) {
    await hour(12);
    const middle = 'vp.Buildings[vp.Buildings.Count - 1].middle';
    await series('dock', middle, middle + ' + up * 0.05f', [1, 3], 7, 0);
  }
  if (only.includes('cost')) {
    await hour(12);
    console.log(`cost: ${await ev('return vp.Light(v.Huts[3].Door + up * 0.3f, 0.8f) + " patches lit";')}`);
    await burnFor(0.3);
    await ev('Cost.Report(); return 1;');
    await editor.frames(300);
    console.log((await ev('return Cost.Report();')).split('\n').filter((l, i) => i < 9 || l.includes('VillagePatches')).join('\n'));
  }
  done = true;
} catch (e) { editor.fail(e); }
finally { await editor.stopPlay().catch(() => { }); }
process.exit(done ? 0 : 1);
