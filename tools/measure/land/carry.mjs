#!/usr/bin/env node
// Running while carrying, checked in play (B76): Play mode in the open Editor, the game begun wrecked. From the same place and the same way each time, the speed walking and running empty-handed and carrying a log, the mast, and (on the flax's island) a bundle of flax, as a table; running while carrying must be at least 0.75 of running empty. Then the thing is still in hand after the run, a log run to the raft's frame and let go is laid, the mast let go lies where it fell, and the flax let go lies near where it was let go.
import * as editor from '../../lib/editor.mjs';

const usage = `node tools/measure/land/carry.mjs [--least 0.75] [--verbose]
    the speeds as a table and each check, then "carry: as meant" or "carry: NOT as meant"`;

const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? Number(args[i + 1]) : d; };
const least = flag('--least', 0.75);
const verbose = args.includes('--verbose');
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const pre = `var s = Sailor.Mine; var c = Castaway.Instance; var things = LooseThings.Instance; var cam = UnityEngine.Camera.main.transform; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up; var plan = IslandPlan.Wreck(c.seed);
UnityEngine.Vector3 Ground(UnityEngine.Vector3 p) { p.y = UnityEngine.Mathf.Max(plan.Height(new UnityEngine.Vector2(p.x, p.z)), -0.3f) + 0.05f; return p; }
float Yaw(UnityEngine.Vector3 d) => UnityEngine.Mathf.Atan2(d.x, d.z) * UnityEngine.Mathf.Rad2Deg;
UnityEngine.Vector3 Flat(UnityEngine.Vector3 v) { v.y = 0f; return v; }
int Part(int kind) { for (int i = 0; i < c.PartCount; i++) if (c.PartKind(i) == kind && c.PartPlace(i).w == 0f) return i; return -1; }`;
const ev = async (code) => {
  const said = editor.text(await editor.evaluate(`${pre} ${code}`));
  if (verbose) console.log(`    ${code.slice(0, 100).replace(/\s+/g, ' ')} => ${said}`);
  return said;
};

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };
const vec = (p) => `new UnityEngine.Vector3(${p.map((n) => `${n}f`).join(', ')})`;
const where = async () => (await ev('var p = s.transform.position; return string.Format(inv, "{0:0.000} {1:0.000} {2:0.000} {3:0.000}", GameClock.Time, p.x, p.y, p.z);')).split(' ').map(Number);

async function startFrom(code) {
  const t = (await ev(`${code} return string.Format(inv, "{0:0.000} {1:0.000} {2:0.000} {3:0.000}", at.x, at.y, at.z, way);`)).split(' ').map(Number);
  return { at: t.slice(0, 3), way: t[3] };
}

async function speed(start, running, hands) {
  const look = `var ahead = ${vec(start.at)} + UnityEngine.Quaternion.Euler(0f, ${start.way}f, 0f) * UnityEngine.Vector3.forward * 60f + up * 1.6f;`;
  await ev(`${look} s.Strand(${vec(start.at)}, ${start.way}f); s.TestLook(() => ahead); s.TestHands(${hands}); s.TestMove(UnityEngine.Vector2.zero); s.TestRun(false); return 1;`);
  await wait(500);
  await ev(`s.TestRun(${running}); s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;`);
  await wait(300);
  const a = await where();
  await wait(1000);
  const b = await where();
  await ev('s.TestMove(UnityEngine.Vector2.zero); s.TestRun(false); return 1;');
  return Math.hypot(b[1] - a[1], b[3] - a[3]) / (b[0] - a[0]);
}

const rows = [];
async function measure(what, start, hands, emptyHands = 'false, false') {
  const walk = await speed(start, false, emptyHands);
  const run = await speed(start, true, emptyHands);
  return { what, walk, run, emptyHands, hands, start };
}
async function measureCarrying(row, holding) {
  row.carryWalk = await speed(row.start, false, row.hands);
  row.carryRun = await speed(row.start, true, row.hands);
  row.still = await ev(holding);
  rows.push(row);
}

const standBy = (part, metres) => `var p = (UnityEngine.Vector3)c.PartPlace(${part}); var inland = Flat(c.Camp - p).normalized; var at = Ground(p + inland * ${metres}f); var way = Yaw(inland);`;

async function takePart(part) {
  await ev(`${standBy(part, 1.5)} s.Strand(at, Yaw(-inland)); s.TestLook(() => (UnityEngine.Vector3)c.PartPlace(${part})); return 1;`);
  await wait(600);
  await ev('s.TestClose(true); return 1;');
  await wait(700);
  return Number(await ev('return s.Carrying;'));
}

try {
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null && Castaway.Instance != null && LooseThings.Instance != null' });
  await editor.evaluate('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the start ready on the beach' });
  await editor.command('console clear');
  await editor.evaluate('SkyInScene.Handed.InScene.SetHour(10f); return 1;');
  await wait(1500);

  const log = Number(await ev('return Part(1);'));
  const mast = Number(await ev('return Part(2);'));
  const logRow = await measure('a log', await startFrom(`${standBy(log, 3)}`), 'true, false');
  check(await takePart(log) === 1, 'a log taken up');
  await measureCarrying(logRow, 'return s.Carrying == 1 ? "in hand" : "dropped";');

  const laidBefore = Number(await ev('return c.LogsPlaced;'));
  await ev('var flat = Flat(c.Camp - c.Site).normalized; var at = Ground(c.Site + flat * 12f); s.Strand(at, Yaw(-flat)); s.TestLookAndHold(() => c.LogPlace(c.LogsPlaced) + up * 0.3f); s.TestRun(true); s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;');
  await editor.until(`${pre} return Flat(s.transform.position - c.LogPlace(c.LogsPlaced)).magnitude < 3f;`, { seconds: 30, every: 100, what: 'running with the log to the frame' });
  await ev('s.TestMove(UnityEngine.Vector2.zero); s.TestRun(false); return 1;');
  const ran = await ev('return string.Format(inv, "carrying {0}, the ring on the next place {1}", s.Carrying, s.LooseAt.HasValue && (s.LooseAt.Value - c.LogPlace(c.LogsPlaced)).magnitude < 0.05f);');
  await wait(500);
  await ev('s.TestClose(false); return 1;');
  await wait(800);
  const laidAfter = Number(await ev('return c.LogsPlaced;'));
  check(/carrying 1, the ring on the next place True/.test(ran) && laidAfter === laidBefore + 1, `ran 12 m to the frame with a log (${ran}), let go: ${laidBefore} logs laid, then ${laidAfter}`);

  const mastRow = await measure('the mast', await startFrom(`${standBy(mast, 3)}`), 'true, false');
  check(await takePart(mast) === 2, 'the mast taken up');
  await measureCarrying(mastRow, 'return s.Carrying == 2 ? "in hand" : "dropped";');
  await ev('s.TestLook(() => null); return 1;');
  await wait(1500);
  const mastLies = await ev(`var p = c.PartPlace(${mast}); return string.Format(inv, "{0} {1:0.00}", s.Carrying == 0 && p.w == 0f ? "lying" : "not lying", Flat((UnityEngine.Vector3)p - s.transform.position).magnitude);`);
  check(/^lying/.test(mastLies) && Number(mastLies.split(' ')[1]) < 3, `the mast let go after running: ${mastLies.split(' ')[0]}, ${mastLies.split(' ')[1]} m from the feet`);

  await ev('c.SkipToFlax(); s.TestLook(() => null); return 1;');
  await editor.until(`${pre} return Islands.Instance.Ready && FlaxStand.All.Count > 0 && (s.transform.position - c.FlaxStandAt).magnitude < 200f;`, { seconds: 120, what: 'the flax island built' });
  await wait(1500);
  const nearestStand = 'FlaxStand st = null; foreach (var x in FlaxStand.All) if (x.Left > 0 && (st == null || (x.transform.position - c.FlaxStandAt).sqrMagnitude < (st.transform.position - c.FlaxStandAt).sqrMagnitude)) st = x; var isle = Flax.FirstIsland(c.seed);';
  const flaxStart = await startFrom(`${nearestStand} var at = st.transform.position - Flat(st.transform.position - s.transform.position).normalized * 1.3f; at.y = isle.Height(new UnityEngine.Vector2(at.x, at.z)); var way = Yaw(Flat(st.transform.position - s.transform.position).normalized);`);
  const flaxRow = await measure('flax', flaxStart, 'true, false');
  await ev(`${nearestStand} var to = Flat(st.transform.position - ${vec(flaxStart.at)}).normalized; s.Strand(${vec(flaxStart.at)}, Yaw(to)); s.TestLook(() => st.Look); return 1;`);
  await wait(700);
  await ev('s.TestHands(true, false); return 1;');
  await wait(800);
  const pulled = await ev('return things.InHand(0) != null && things.InHand(0).OneHanded && s.Laden[0] ? things.InHand(0).Id.ToString() : "none";');
  check(pulled !== 'none', `a bundle of flax pulled into the left hand (${pulled})`);
  await measureCarrying(flaxRow, 'return things.InHand(0) != null && s.Laden[0] ? "in hand" : "dropped";');
  await ev('s.TestHands(false, false); return 1;');
  await wait(1500);
  const flaxLies = await ev(`var one = things.Find(${pulled === 'none' ? -1 : pulled}); return one == null ? "none 99" : string.Format(inv, "{0} {1:0.00}", one.State, Flat(one.transform.position - s.transform.position).magnitude);`);
  check(!/^Held|^none/.test(flaxLies) && Number(flaxLies.split(' ')[1]) < 2, `the flax let go after running: ${flaxLies.split(' ')[0]}, ${flaxLies.split(' ')[1]} m from the feet`);

  console.log('\n| carrying | walk empty | run empty | walk carrying | run carrying | run carrying / run empty | after the runs |');
  console.log('|---|---|---|---|---|---|---|');
  for (const r of rows) {
    const share = r.carryRun / r.run;
    console.log(`| ${r.what} | ${r.walk.toFixed(2)} | ${r.run.toFixed(2)} | ${r.carryWalk.toFixed(2)} | ${r.carryRun.toFixed(2)} | ${share.toFixed(2)} | ${r.still} |`);
  }
  console.log('(m/s over the ground, from the same place the same way, by the game clock)\n');
  for (const r of rows) {
    const share = r.carryRun / r.run;
    check(share >= least && r.carryRun > r.carryWalk * 1.05 && r.still === 'in hand', `${r.what}: running carrying ${share.toFixed(2)} of running empty (at least ${least}), faster than walking with it, still in hand after`);
  }

  const r = await editor.command('console get', ['--level', 'error'], { timeoutSeconds: 60 });
  let entries = [];
  try { entries = JSON.parse(r.out).entries ?? []; } catch { }
  const errs = entries.filter((e) => !/UnityEditor\.Search|Unity\.Pipeline/.test(e.stackTrace ?? '') && !/^Failed to handle \/api\//.test(e.message ?? '') && !/Starter Assets|RobotKit/.test(e.message ?? '')).map((e) => e.message ?? '');
  check(errs.length === 0, `errors in the console: ${errs.length}${errs.length ? ` (${errs[0].slice(0, 160)})` : ''}`);
} catch (e) {
  editor.fail(e);
  ok = false;
} finally {
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
console.log(ok ? 'carry: as meant' : 'carry: NOT as meant');
process.exit(ok ? 0 : 1);
