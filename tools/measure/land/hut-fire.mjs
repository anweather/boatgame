#!/usr/bin/env node
// A village hut and the dock burning (X18, X30), in the open Editor's Play mode: the player stood off the first hut looking at it; a fire lit at its wall beside the doorway at noon and pictured 1, 3 and 10 minutes old, the same at night; a third hut from 32 m at 15 h, looking up at its smoke (far, not in the default run: X52); the dock lit at its middle and its scorch; the smokehouse at noon and at dusk; after rain a soaked hut and a dry one lit alike; a burnt hut kept by name, cleared and loaded back and pictured at 1 and 3 minutes; each picture with the burning patches, the roofs gone and the frame's time; and the village's patches' costs over 300 frames with a third hut alight.
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/land/hut-fire.mjs <folder> [--only noon,night,far,dock,smokehouse,rain,kept,cost] [--times 8]';
const args = process.argv.slice(2);
if (!args[0] || args.includes('--help')) { console.log(usage); process.exit(args[0] ? 0 : 1); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const folder = path.resolve(args[0]);
const only = flag('--only', 'noon,night,dock,smokehouse,rain,kept,cost').split(',');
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
  await editor.until('return Islands.Instance == null || Islands.Instance.Ready;', { seconds: 120, every: 500, what: 'the land drawn round her' });
  await editor.frames(90);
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
  if (only.includes('far')) {
    await hour(15);
    await series('hut-far', 'v.Huts[1].middle', 'v.Huts[1].Door + up * 0.3f', [1, 2], 32, 9);
  }
  if (only.includes('dock')) {
    await hour(12);
    const middle = 'vp.Of("the dock").middle';
    await series('dock', middle, middle + ' + up * 0.05f', [1, 3], 7, 0);
    console.log(`dock scorch: ${await ev('var d = vp.Of("the dock"); return VillagePatches.Scorches(d.set) + " scorch marks, " + d.set.CountOf(i => d.set.BurntShare(i) >= 1f) + " burnt through";')}`);
  }
  if (only.includes('smokehouse')) {
    console.log(`smokehouse: ${await ev('if (v.Smokehouse is not { } sh) return "none laid"; return string.Format(inv, "at {0:0.0}, {1:0.0}, {2:0.0} m across, {3} patches", sh.middle.x, sh.middle.z, sh.Across, vp.Of(VillagePatches.Smokehouse).set.Count);')}`);
    await hour(12);
    await ev('var sh = v.Smokehouse.Value; var o = sh.Door - sh.middle; o.y = 0f; var feet = Ground(sh.middle + o.normalized * 7f); s.Strand(feet, Yaw(sh.middle - feet)); s.TestLook(() => sh.middle + up * 1.4f); return 1;');
    await editor.frames(40);
    await shot('smokehouse-noon');
    await hour(18.6);
    await shot('smokehouse-dusk');
  }
  if (only.includes('rain')) {
    await hour(12);
    console.log(`rain: ${await ev('int n = v.Huts.Count; var wet = vp.Of("hut " + (n - 2)); for (int i = 0; i < wet.set.Count; i++) wet.set.Wet(i, Wetness.Soaked); return wet.name + " soaked, hut " + (n - 1) + " dry";')}`);
    await ev('int n = v.Huts.Count; var a = v.Huts[n - 2].middle; var b = v.Huts[n - 1].middle; var mid = (a + b) * 0.5f; var toward = mid - v.Fire; toward.y = 0f; var feet = Ground(v.Fire - toward.normalized * 5f); s.Strand(feet, Yaw(mid - feet)); s.TestLook(() => mid + up * 2.2f); return 1;');
    await editor.frames(40);
    await shot('rain-before');
    console.log(`rain lit: ${await ev('int n = v.Huts.Count; return vp.Light(v.Huts[n - 2].Door + up * 0.3f, 0.8f) + " patches lit on the soaked hut, " + vp.Light(v.Huts[n - 1].Door + up * 0.3f, 0.8f) + " on the dry one";')}`);
    await burnFor(1);
    await shot('rain-1min');
    await burnFor(2);
    await shot('rain-3min');
    console.log(`rain after: ${await ev('int n = v.Huts.Count; var a = vp.Of("hut " + (n - 2)); var b = vp.Of("hut " + (n - 1)); return string.Format("the soaked hut: {0} caught, roof gone {1}; the dry hut: {2} caught, roof gone {3}", a.set.CountOf(a.set.Caught), a.roofGone, b.set.CountOf(b.set.Caught), b.roofGone);')}`);
  }
  if (only.includes('kept')) {
    await hour(12);
    const hut1 = 'v.Huts[1].middle';
    await series('kept', hut1, 'v.Huts[1].Door + up * 0.3f', [3], -10, 1.6);
    const count = 'var b = vp.Of("hut 1"); return b.set.CountOf(i => b.set.BurntShare(i) >= 1f) + " burnt through, roof gone " + b.roofGone;';
    console.log(`kept burnt: ${await ev(count)}`);
    const kept = await ev('var t = new System.Text.StringBuilder(); foreach (var k in PatchThings.Kept()) t.Append(k.thing).Append(\'=\').Append(k.state).Append(\'|\'); return t.ToString();');
    await ev('foreach (var t in PatchThings.All) { PatchPack.Clear(t.set); t.loaded?.Invoke(); } return 1;');
    console.log(`kept cleared: ${await ev(count)}`);
    await shot('kept-cleared');
    const table = kept.split('|').filter(Boolean).map((e) => { const k = e.indexOf('='); return `{ "${e.slice(0, k)}", "${e.slice(k + 1)}" }`; }).join(', ');
    console.log(`kept loaded: ${await ev(`var d = new System.Collections.Generic.Dictionary<string, string> { ${table} }; var said = PatchThings.Load(n => d.TryGetValue(n, out var st) ? new PatchThings.Saved(n, st, null) : null); ${count.replace('return ', 'return said.Count + " not read; " + ')}`)}`);
    await shot('kept-loaded');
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
