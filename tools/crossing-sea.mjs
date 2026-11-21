#!/usr/bin/env node
// The crossing's wind and sea in play and in the core side by side (T28): Play mode in the open Editor, the village canoe laid at points along the crossing to the forest island, each read as the player feels it there (the sea's weather, its waves' height); then the core asked at the same seed, hour and place (core/Sailing `sea`, CrossingSea, which QuickRun.Cross sails in).
import * as editor from './lib/editor.mjs';
import * as core from './lib/core.mjs';
import { take } from './lib/lock.mjs';

const usage = `node tools/crossing-sea.mjs [--leg 2700] [--wind 0.3] [--waves 0.2]
    a line a point (play, then the core), then "crossing sea: as meant" or "crossing sea: NOT as meant"
    --leg: the seconds of the world's clock a leg takes (the clock is put on to each point's share of it, as a crossing passes it)
    --wind: the most the wind level may differ; --waves: the most the waves' height may differ, as a share`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, fallback) => { const i = args.indexOf(name); return i >= 0 ? Number(args[i + 1]) : fallback; };
const windMost = flag('--wind', 0.3);
const wavesMost = flag('--waves', 0.2);
const leg = flag('--leg', 2700);
const wait = (ms) => new Promise((r) => setTimeout(r, ms));
const points = [
  ['the village', 'Castaway.CrossingFrom(seed)'],
  ['a quarter over', 'UnityEngine.Vector3.Lerp(Castaway.CrossingFrom(seed), Castaway.ForestLanding(seed), 0.25f)'],
  ['the middle', 'UnityEngine.Vector3.Lerp(Castaway.CrossingFrom(seed), Castaway.ForestLanding(seed), 0.5f)'],
  ['three quarters over', 'UnityEngine.Vector3.Lerp(Castaway.CrossingFrom(seed), Castaway.ForestLanding(seed), 0.75f)'],
  ['off the forest landing', 'Castaway.ForestOff(seed)'],
];

const pre = 'var s = Sailor.Mine; var c = Castaway.Instance; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up; var sea = Sea.Instance; var seed = Village.Instance.seed; Boat Canoe() => CanoeYard.Instance.LaunchNow();';
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };

try {
  await take('crossing-sea.mjs');
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Castaway.Instance != null && Sailor.Mine != null && Village.Instance != null' });
  await editor.evaluate('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the skip points ready' });
  await ev('c.SkipToVillage(); return 1;');
  await wait(3000);
  await ev('Canoe(); return 1;');
  await wait(2000);
  await ev('var r = Canoe(); r.row = 0f; r.Sail.set = 0f; s.Board(r, r.transform.position); s.TestLook(() => null); s.TestRest(); return 1;');
  await wait(2000);
  const seed = await ev('return seed.ToString(inv);');
  const shift = await ev('return Sky.Instance.HourShift.ToString("R", inv);');
  const play = [];
  const w0 = Number(await ev('return GameClock.World.ToString("R", inv);'));
  for (const [i, [name, at]] of points.entries()) {
    await ev(`var by = ${w0 + (leg * i) / (points.length - 1)} - GameClock.World; if (by > 0) GameClock.Ahead += by; return 1;`);
    await ev(`var r = Canoe(); var a = ${at}; var b = Castaway.ForestLanding(seed); var way = b - a; way.y = 0f; var q = r.Floating(sea, a); c.Place(r, q, UnityEngine.Quaternion.LookRotation(way.normalized, up)); r.LayOnSeaAgain(); r.MakeFast(null, 0f); r.Anchor.Stow(); r.row = 0f; return 1;`);
    await wait(4000);
    const off = Number(await ev(`var a = ${at}; var q = Canoe().transform.position; return UnityEngine.Vector2.Distance(new UnityEngine.Vector2(a.x, a.z), new UnityEngine.Vector2(q.x, q.z)).ToString("0.0", inv);`));
    if (!(off < 30)) check(false, `${name}: the canoe is ${off} m from where it was laid`);
    const line = await ev('var w = sea.weather; var q = UnityEngine.Camera.main.transform.position; var t = w.windToward; return string.Format(inv, "{0:R} {1:0.0} {2:0.0} {3:0.000} {4:0.0} {5:0.000} {6:0.000} {7:0.000} {8:0.00}", GameClock.World, q.x, q.z, w.windStrength, UnityEngine.Mathf.Repeat(UnityEngine.Mathf.Atan2(t.x, t.y) * UnityEngine.Mathf.Rad2Deg, 360f), w.SeaStrength, sea.Waves.SignificantHeight, w.swellHeight, Sky.Instance.HourAt(GameClock.World));');
    const [world, x, z, wind, toward, seaLevel, waves, swell, hour] = line.split(' ').map(Number);
    play.push({ name, world, x, z, wind, toward, seaLevel, waves, swell, hour });
  }
  const logged = await editor.command('console get', ['--level', 'error']);
  const all = (JSON.parse(logged.out).entries ?? []).filter((e) => !/Starter Assets|RobotKit|UnityEditor\.Search|Failed to handle \/api\//.test(e.message ?? ''));
  const ofRenderGraph = (e) => /Render Graph Execution error|ZBinningJob/.test(e.message ?? '') || /ReflectionProbeManager/.test(e.stackTrace ?? '');
  const renderGraph = all.filter(ofRenderGraph).length;
  const errs = all.filter((e) => !ofRenderGraph(e)).map((e) => e.message ?? '');
  await editor.stopPlay();
  core.build(core.sailingProject);
  const asked = ['sea', seed, shift, ...play.flatMap((p) => [String(p.world), String(p.x), String(p.z)])];
  const coreLines = core.sail(asked).trim().split('\n');
  console.log(`seed ${seed}, the hour shift ${Number(shift).toFixed(2)}`);
  play.forEach((p, i) => {
    const m = /wind level ([\d.]+) toward (\d+) deg, the sea's level ([\d.]+), the waves ([\d.]+) m, the swell ([\d.]+) m/.exec(coreLines[i] ?? '');
    if (!m) { check(false, `${p.name}: the core did not answer (${coreLines[i]})`); return; }
    const [cw, ct, cs, cv, csw] = m.slice(1).map(Number);
    const windOff = Math.abs(cw - p.wind), wavesOff = Math.abs(cv - p.waves) / Math.max(p.waves, 0.05);
    console.log(`     ${p.name} at (${p.x.toFixed(0)}, ${p.z.toFixed(0)}), ${p.hour.toFixed(2)} h (world ${p.world.toFixed(0)} s)`);
    console.log(`       play: the wind level ${p.wind.toFixed(2)} toward ${p.toward.toFixed(0)} deg, the sea's level ${p.seaLevel.toFixed(2)}, the waves ${p.waves.toFixed(2)} m, the swell ${p.swell.toFixed(2)} m`);
    console.log(`       core: the wind level ${cw.toFixed(2)} toward ${ct} deg, the sea's level ${cs.toFixed(2)}, the waves ${cv.toFixed(2)} m, the swell ${csw.toFixed(2)} m`);
    check(windOff <= windMost && wavesOff <= wavesMost, `${p.name}: the wind ${windOff.toFixed(2)} levels apart (at most ${windMost}), the waves ${(wavesOff * 100).toFixed(0)}% apart (at most ${(wavesMost * 100).toFixed(0)}%)`);
  });
  if (renderGraph) console.log(`     the Render Graph's errors and what they leave (B203's, not counted): ${renderGraph}`);
  check(errs.length === 0, `errors in the console: ${errs.length}${errs.length ? ` (${String(errs[0]).slice(0, 200)})` : ''}`);
} catch (e) {
  console.error(e instanceof core.CoreError ? e.message : e?.message ?? String(e));
  ok = false;
} finally {
  await editor.stopPlay().catch(() => { });
}
console.log(ok ? 'crossing sea: as meant' : 'crossing sea: NOT as meant');
process.exit(ok ? 0 : 1);
