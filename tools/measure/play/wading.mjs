#!/usr/bin/env node
// Wading and swimming in waist-deep water, checked in play (B86): Play mode in the open Editor, the game begun wrecked. On the starting island's shore, in a calm, in the start's own sea and on a fair day's swell, the player stands and walks along the shore 0.8, 1.0 and 1.2 m deep (the still water's depth) for 30 s of the game's clock and the switches between wading and swimming are counted, with the water's depth at the feet as the waves pass. Then it walks straight out from 0.6 m deep until it swims and back until it wades: the depth each happened at. With --old the margin is taken away (the switch as it was before B86: at 1.25 m, by the water's height at that moment).
import * as editor from '../../lib/editor.mjs';

const usage = `node tools/measure/play/wading.mjs [--seconds 30] [--old] [--verbose]
    a table of switches between wading and swimming, the depth going out and coming back, then
    "wading: as meant" or "wading: NOT as meant"`;

const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? Number(args[i + 1]) : d; };
const seconds = flag('--seconds', 30);
const old = args.includes('--old');
const verbose = args.includes('--verbose');
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const pre = `var s = Sailor.Mine; var c = Castaway.Instance; var sea = SeaInScene.Handed.InScene; var isles = Islands.Instance; var inv = System.Globalization.CultureInfo.InvariantCulture;
float Ground(UnityEngine.Vector3 p) => isles.HeightAt(new UnityEngine.Vector2(p.x, p.z));
UnityEngine.Vector3 Uphill(UnityEngine.Vector3 p) { float e = 0.5f; return new UnityEngine.Vector3(Ground(p + UnityEngine.Vector3.right * e) - Ground(p - UnityEngine.Vector3.right * e), 0f, Ground(p + UnityEngine.Vector3.forward * e) - Ground(p - UnityEngine.Vector3.forward * e)).normalized; }`;
const ev = async (code) => {
  const said = editor.text(await editor.evaluate(`${pre} ${code}`));
  if (verbose) console.log(`    ${code.slice(0, 110).replace(/\s+/g, ' ')} => ${said}`);
  return said;
};
const still = 's.TestTake(null, UnityEngine.Vector2.zero); s.TestRun(false); s.TestLook(() => null); s.TestMove(UnityEngine.Vector2.zero);';
const hold = (wind, gusts, swell) => `SkyInScene.Handed.InScene.driveSea = false; var w = sea.weather; w.windStrength = ${wind}f; w.gusts = ${gusts}f; w.swellHeight = ${swell}f; sea.weather = w;`;
const sample = 'var p = s.transform.position; float g = Ground(p); var q = s.SwitchedWhere; return string.Format(inv, "{0:0.000} {1:0.000} {2:0.000} {3:0.000} {4} {5} {6:0.000}", GameClock.Time, sea.HeightAt(p) - g, sea.level - g, s.SettledDepth, s.Swimming ? 1 : 0, s.SwimChanges, sea.level - Ground(q));';
const read = async () => (await ev(sample)).split(' ').map(Number);

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };

async function gameSeconds(n) {
  const from = Number(await ev('return GameClock.Time;'));
  await editor.until(`return GameClock.Time >= ${from + n}f;`, { seconds: n * 10 + 60, every: 500 });
}

async function stay(name, depth, walking) {
  const placed = await ev(`${still} return SoundCheck.Wade(${depth}f);`);
  if (!walking) await ev('s.TestMove(UnityEngine.Vector2.zero); return 1;');
  await gameSeconds(1.5);
  const first = await read();
  const rows = [first];
  while (rows[rows.length - 1][0] - first[0] < seconds) {
    await wait(150);
    rows.push(await read());
  }
  const last = rows[rows.length - 1];
  const range = (k) => `${Math.min(...rows.map((r) => r[k])).toFixed(2)} to ${Math.max(...rows.map((r) => r[k])).toFixed(2)}`;
  const switches = last[5] - first[5];
  const perMinute = (switches * 60) / (last[0] - first[0]);
  const stillLow = Math.min(...rows.map((r) => r[2])), stillHigh = Math.max(...rows.map((r) => r[2]));
  return { name, depth, walking, placed, switches, perMinute, span: last[0] - first[0], water: range(1), still: range(2), settled: range(3), stillLow, stillHigh, swimming: rows.filter((r) => r[4] === 1).length / rows.length };
}

async function outAndBack() {
  await ev(`${still} return SoundCheck.Wade(0.6f);`);
  await ev('var p = s.transform.position; var down = -Uphill(p); s.Strand(p, UnityEngine.Mathf.Atan2(down.x, down.z) * UnityEngine.Mathf.Rad2Deg); s.TestLook(() => s.transform.position - Uphill(s.transform.position) * 8f + UnityEngine.Vector3.up * 1.5f); s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;');
  const from = await read();
  let r = from, swamAt = null, feetAt = null, t0 = from[0];
  while (r[0] - t0 < 60 && swamAt === null) { await wait(100); r = await read(); if (r[4] === 1) swamAt = r; }
  if (swamAt) {
    await ev('s.TestLook(() => s.transform.position + Uphill(s.transform.position) * 8f + UnityEngine.Vector3.up * 1.5f); return 1;');
    t0 = r[0];
    while (r[0] - t0 < 60 && feetAt === null) { await wait(100); r = await read(); if (r[4] === 0) feetAt = r; }
  }
  await ev(`${still} return 1;`);
  return { swamAt, feetAt, switches: r[5] - from[5] };
}

try {
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null && Castaway.Instance != null && Sailor.Mine != null' });
  await ev('c.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip && Islands.Instance != null && Islands.Instance.Ready;', { seconds: 120, what: 'the start ready on the beach' });
  await ev(`${still} SkyInScene.Handed.InScene.SetHour(10f); ${old ? 's.swimMargin = 0f; s.waterSettles = 0.0001f;' : ''} return 1;`);
  await editor.command('console clear');
  const margin = await ev('return string.Format(inv, "swimming deeper than {0:0.00} m, margin {1:0.00} m, the water taken over {2:0.0} s", s.swimDepth, s.swimMargin, s.waterSettles);');
  console.log(margin);

  const seas = [
    ['a calm (no wind, no swell)', hold(0, 0, 0)],
    ["the start's own sea", 'SkyInScene.Handed.InScene.driveSea = true;'],
    ['a fair day (wind 2, swell 0.6 m)', hold(2, 0.15, 0.6)],
  ];
  const rows = [];
  for (const [name, setUp] of seas) {
    await ev(`${setUp} return 1;`);
    await gameSeconds(3);
    for (const depth of [0.8, 1.0, 1.2])
      for (const walking of [false, true]) {
        const row = await stay(name, depth, walking);
        rows.push(row);
        console.log(`${name}, ${depth.toFixed(1)} m, ${walking ? 'walking' : 'standing'}: ${row.switches} switches in ${row.span.toFixed(0)} s (${row.perMinute.toFixed(1)} a minute), swimming ${(row.swimming * 100).toFixed(0)}% of the time; the water at the feet ${row.water} m, still ${row.still} m, settled ${row.settled} m (${row.placed})`);
      }
    const trip = await outAndBack();
    const at = (x) => (x ? `${x[6].toFixed(2)} m still water where it changed (read ${x[2].toFixed(2)} m a moment later)` : 'never');
    console.log(`${name}, out from 0.6 m and back: swam at ${at(trip.swamAt)}; found its feet at ${at(trip.feetAt)}; ${trip.switches} switches`);
    rows.push({ name, trip });
  }
  if (!old) {
    for (const r of rows.filter((x) => !x.trip)) {
      const truly = [1.25 - 0.2, 1.25 + 0.2].some((edge) => r.stillLow < edge && r.stillHigh > edge);
      check(r.switches === 0 || truly, `${r.name}, ${r.depth.toFixed(1)} m ${r.walking ? 'walking' : 'standing'}: ${r.switches} switches${truly ? ' (the still depth itself crossed a margin)' : ''}`);
    }
    for (const { name, trip } of rows.filter((x) => x.trip)) {
      check(trip.swamAt && trip.swamAt[6] > 1.25 && trip.swamAt[6] < 1.65, `${name}: going out, swims by ${trip.swamAt ? trip.swamAt[6].toFixed(2) : '-'} m deep`);
      check(trip.feetAt && trip.feetAt[6] > 0.85 && trip.feetAt[6] < 1.25, `${name}: coming back, finds its feet by ${trip.feetAt ? trip.feetAt[6].toFixed(2) : '-'} m deep`);
      check(trip.switches === 2, `${name}: once into swimming and once out: ${trip.switches} switches`);
    }
  }
  const errs = (await editor.errors()).filter((m) => !/Starter Assets|RobotKit|UnityEditor\.Search|Failed to handle \/api\//.test(m));
  check(errs.length === 0, `errors in the console: ${errs.length}${errs.length ? ` (${String(errs[0]).slice(0, 160)})` : ''}`);
} catch (e) {
  editor.fail(e);
  ok = false;
} finally {
  await editor.evaluate('if (SkyInScene.Handed.InScene != null) SkyInScene.Handed.InScene.driveSea = true; return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
console.log(old ? 'wading: as it was (no checks)' : ok ? 'wading: as meant' : 'wading: NOT as meant');
process.exit(ok ? 0 : 1);
