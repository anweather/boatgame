#!/usr/bin/env node
// The village builds the canoe, checked in play (B153): Play mode in the open Editor, by the village. The yard waits empty; two timber logs are brought ashore there (each landed and taken: one on the trestles, then the hollowing begins); the world's clock is moved on through the hollowing and the shaping, the shaped hull waits for its resin, five lumps are let go on the shore and taken, it is sealed and launched; saved and loaded on the way; then the player boards the launched canoe and sails it a minute from beside the dock. With --pictures <folder>, a picture of each step from the beach.
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from './lib/editor.mjs';
import { take } from './lib/lock.mjs';
import { setAside, putBack } from './lib/machine.mjs';

const usage = `node tools/canoe.mjs [--pictures <folder>] [--verbose]
    a line a check, then "canoe: as meant" or "canoe: NOT as meant"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, fallback) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : fallback; };
const pictures = flag('--pictures', null);
const verbose = args.includes('--verbose');
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const pre = `var s = Sailor.Mine; var things = LooseThings.Instance; var v = Village.Instance; var y = CanoeYard.Instance; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up; var sea = Sea.Instance; var home = IslandPlan.Home(v.seed);
Boat Canoe() { foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.name == CanoeYard.CanoeName) return b; return null; }
UnityEngine.Vector3 Ground(UnityEngine.Vector3 p) { p.y = home.Height(new UnityEngine.Vector2(p.x, p.z)); return p; }
double Hour() => Pace.Settings.DaySeconds / 24.0;`;
const ev = async (code) => {
  const said = editor.text(await editor.evaluate(`${pre} ${code}`));
  if (verbose) console.log(`    ${code.slice(0, 110).replace(/\s+/g, ' ')} => ${said}`);
  return said;
};
const state = () => ev('return string.Format(inv, "{0} {1:0.00} timber {2} resin {3} canoe {4}", y.Step, y.Share, y.LogsIn, y.LumpsIn, Canoe() == null ? "none" : Canoe().Stowed ? "stowed" : "afloat");');
const gizmos = (on) => editor.evaluate(`var t = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView"); foreach (var w in UnityEngine.Resources.FindObjectsOfTypeAll(t)) t.GetProperty("drawGizmos", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic).SetValue(w, ${on}); return 1;`);
const hours = (h) => ev(`GameClock.Ahead += ${h} * Hour(); return 1;`);

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };

async function look() {
  await ev('var at = Ground(y.transform.position - y.Way * 9f + y.transform.forward * 4f); var to = y.transform.position + up * 0.8f - at; s.Strand(at, UnityEngine.Mathf.Atan2(to.x, to.z) * UnityEngine.Mathf.Rad2Deg); s.TestLook(() => y.transform.position + up * 0.8f); return 1;');
}

async function picture(name) {
  if (!pictures) return;
  await look();
  await gizmos(false);
  await wait(2500);
  const file = path.join(path.resolve(pictures), `${name}.png`);
  await editor.capture(file);
  console.log(`    picture ${file}`);
}

async function bring(id) {
  await ev(`var x = things.Find(${id}); var at = y.transform.position - y.Way * 2f + y.transform.forward * ${id % 2 === 0 ? 3 : -3}f + up * 0.4f; things.DropAt(x, at, UnityEngine.Quaternion.LookRotation(y.transform.forward, up), UnityEngine.Vector3.zero); return 1;`);
  await editor.until(`${pre} return things.Find(${id}) == null;`, { seconds: 30, every: 500, what: `timber ${id} taken` });
}

let kept;
try {
  if (pictures) mkdirSync(path.resolve(pictures), { recursive: true });
  await take('canoe.mjs');
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Castaway.Instance != null && Sailor.Mine != null && Village.Instance != null && CanoeYard.Instance != null' });
  await editor.command('console clear');
  await editor.evaluate('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the skip points ready' });
  await ev('Castaway.Instance.SkipToVillage(); return 1;');
  await wait(4000);
  await ev('Sky.Instance.SetHour(10f); return 1;');

  const begin = await state();
  check(/^Waiting 0\.00 timber 0 resin 0 canoe stowed/.test(begin), `the yard by the dock waits empty, the canoe not yet made: ${begin} (the yard at ${await ev('return y.transform.position.ToString();')})`);
  await picture('1-waiting-empty');
  await bring(70);
  const one = await state();
  check(/^Waiting .* timber 1 resin 0/.test(one), `a timber log landed by the yard is taken, one on the trestles, waiting for the other: ${one}`);
  await picture('2-one-log-waits');
  await bring(71);
  const two = await state();
  check(/^Hollowing .* timber 2/.test(two), `the second log taken, the hollowing begins: ${two}`);
  await hours(3);
  await wait(1000);
  const half = await state();
  check(/^Hollowing 0\.[45]/.test(half), `3 hours on, half hollowed: ${half}`);
  await picture('3-hollowing');
  await hours(5);
  await wait(1000);
  const shaping = await state();
  check(/^Shaping 0\.[45]/.test(shaping), `8 hours after the timber, half shaped: ${shaping}`);
  await picture('4-shaping');
  await hours(6);
  await wait(1000);
  const waits = await state();
  check(/^Shaping 1\.00 timber 2 resin 0 canoe stowed/.test(waits), `14 hours after the timber the shaped hull waits, empty, for its resin: ${waits}`);
  await picture('5-shaped-waits-for-resin');

  kept = setAside();
  await ev('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().SaveNow(); return 1;');
  await wait(1500);
  await ev('y.Load(0, 0, double.NaN, double.NaN); return 1;');
  await wait(500);
  await ev('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().LoadNow(); return 1;');
  await wait(3000);
  const loaded = await state();
  check(loaded === waits, `saved and loaded, the yard as it was: ${loaded}`);

  for (let i = 0; i < 5; i++) await ev(`var x = things.MakeResin(900 + ${i}, y.transform.position - y.Way * 2f + y.transform.forward * (${i} - 2f) * 0.5f + up * 0.3f, UnityEngine.Quaternion.identity); things.DropAt(x, x.transform.position, x.transform.rotation, UnityEngine.Vector3.zero); return 1;`);
  await editor.until(`${pre} return y.LumpsIn >= 5;`, { seconds: 30, every: 500, what: 'five lumps of resin taken' });
  await wait(1000);
  const sealing = await state();
  check(/^Sealing .* resin 5 canoe stowed/.test(sealing), `five lumps of resin let go on the shore are taken, the sealing begins: ${sealing}`);
  await hours(1);
  await wait(1000);
  await picture('6-sealing');
  await hours(1.2);
  await editor.until(`${pre} return Canoe() != null && !Canoe().Stowed;`, { seconds: 30, every: 500, what: 'the canoe launched' });
  await wait(3000);
  const launched = await state();
  const afloat = await ev('var c = Canoe(); var p = c.transform.position; return string.Format(inv, "at ({0:0.0}, {1:0.00}, {2:0.0}), {3:0.00} m over the sea, {4:0} m from the yard, tilted {5:0} deg", p.x, p.y, p.z, p.y - sea.HeightAt(p), UnityEngine.Vector3.Distance(p, y.transform.position), UnityEngine.Vector3.Angle(c.transform.up, up));');
  check(/^Launched .* canoe afloat/.test(launched), `2 hours of sealing on, the canoe launched off the yard: ${launched}; ${afloat}`);
  await picture('7-launched');

  await ev('var c = Canoe(); s.Board(c, c.transform.position); Sky.Instance.driveSea = false; var w = sea.weather; w.windStrength = 2f; var side = UnityEngine.Vector3.Cross(up, y.Way); w.windToward = new UnityEngine.Vector2(side.x, side.z); sea.weather = w; c.Sail.set = 1f; var a = c.gameObject.AddComponent<Autopilot>(); a.offWind = 100f; return 1;');
  await wait(1500);
  await ev('s.TestLook(() => null); s.TestRest(); return 1;');
  await wait(3000);
  console.log(`     (4 s after boarding: ${await ev('return string.Format(inv, "on {0}, swimming {1}, at {2}, the canoe at {3}, its sail {4:0.00}, mast broken {5}", s.boat != null ? s.boat.name : "nothing", s.Swimming, s.transform.position, Canoe().transform.position, Canoe().Sail.set, Canoe().MastBroken);')})`);
  const from = (await ev('var p = Canoe().transform.position; return string.Format(inv, "{0} {1}", p.x, p.z);')).split(' ').map(Number);
  const w0 = Number(await ev('return GameClock.World.ToString(inv);'));
  let tilt = 0;
  for (let i = 0; i < 30; i++) {
    await wait(2000);
    tilt = Math.max(tilt, Number(await ev('return UnityEngine.Vector3.Angle(Canoe().transform.up, up).ToString(inv);')));
  }
  const to = (await ev('var p = Canoe().transform.position; return string.Format(inv, "{0} {1}", p.x, p.z);')).split(' ').map(Number);
  const secs = Number(await ev('return GameClock.World.ToString(inv);')) - w0;
  const gone = Math.hypot(to[0] - from[0], to[1] - from[1]);
  const aboard = await ev('return (s.boat == Canoe()).ToString();');
  check(gone > 20 && aboard === 'True', `aboard the launched canoe, under sail on its autopilot for ${secs.toFixed(0)} s: ${gone.toFixed(0)} m at ${(gone / secs).toFixed(2)} m/s, still aboard ${aboard}, sitting, tilted at most ${tilt.toFixed(0)} deg`);

  const errs = (await editor.errors()).filter((m) => !/Starter Assets|RobotKit|UnityEditor\.Search|Failed to handle \/api\//.test(m));
  check(errs.length === 0, `errors in the console: ${errs.length}${errs.length ? ` (${String(errs[0]).slice(0, 200)})` : ''}`);
} catch (e) {
  console.error(e?.message ?? String(e));
  ok = false;
} finally {
  if (kept) putBack(kept);
  await gizmos(true).catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
console.log(ok ? 'canoe: as meant' : 'canoe: NOT as meant');
process.exit(ok ? 0 : 1);
