#!/usr/bin/env node
// Wet sand and footprints, checked in play (B94): Play mode in the open Editor, the game begun wrecked on the starting island, a fair day's swell. Up a line of the beach from under the water to above the waves' reach: how long ago the drawn wet sand says the sea was at each place (WetSand), held against the sea's own height there sampled through the same time (Sea.HeightAt). Then the sea is calmed and the band the waves no longer reach dries back: its wetness at 30, 60 and 90 s. Then, with the swell back, the player walks along the beach above the waves and then along the wash, and stands: the prints laid on each line and those the sea took. With --pictures <folder>: the waterline as a wave runs up and as it draws back; a line of footprints, then after the waves; the band drying after the calm; each also with wet sand and prints off (as before B94).
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from './lib/editor.mjs';

const usage = `node tools/beach.mjs [--pictures <folder>] [--verbose]
    the beach's line, the drying, the prints, then "beach: as meant" or "beach: NOT as meant"`;

const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const pictures = flag('--pictures', null);
const verbose = args.includes('--verbose');
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const pre = `var s = Sailor.Mine; var sea = Sea.Instance; var isles = Islands.Instance; var wet = WetSand.Instance; var prints = Footprints.Instance; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up;
float Ground(UnityEngine.Vector3 p) => isles.HeightAt(new UnityEngine.Vector2(p.x, p.z));
UnityEngine.Vector3 Uphill(UnityEngine.Vector3 p) { float e = 0.5f; return new UnityEngine.Vector3(Ground(p + UnityEngine.Vector3.right * e) - Ground(p - UnityEngine.Vector3.right * e), 0f, Ground(p + UnityEngine.Vector3.forward * e) - Ground(p - UnityEngine.Vector3.forward * e)).normalized; }`;
const ev = async (code) => {
  const said = editor.text(await editor.evaluate(`${pre} ${code}`));
  if (verbose) console.log(`    ${code.slice(0, 110).replace(/\s+/g, ' ')} => ${said}`);
  return said;
};
const still = 's.TestTake(null, UnityEngine.Vector2.zero); s.TestRun(false); s.TestLook(() => null); s.TestMove(UnityEngine.Vector2.zero);';
const hold = (wind, gusts, swell) => `Sky.Instance.driveSea = false; var w = sea.weather; w.windStrength = ${wind}f; w.gusts = ${gusts}f; w.swellHeight = ${swell}f; sea.weather = w;`;

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };

async function gameSeconds(n) {
  const from = Number(await ev('return GameClock.Time;'));
  await editor.until(`return GameClock.Time >= ${from + n}f;`, { seconds: n * 10 + 60, every: 500 });
}

const gizmos = (on) => editor.evaluate(`var t = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView"); foreach (var w in UnityEngine.Resources.FindObjectsOfTypeAll(t)) t.GetProperty("drawGizmos", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic).SetValue(w, ${on}); return 1;`);
const lookOn = (on) => ev(`wet.drawn = ${on}; prints.drawn = ${on}; return 1;`);
async function picture(name, { before = true } = {}) {
  if (!pictures) return;
  await gizmos(false);
  await editor.frames(3);
  await editor.capture(path.join(path.resolve(pictures), `${name}.png`));
  console.log(`    picture ${name}.png`);
  if (!before) return;
  await lookOn(false);
  await editor.frames(3);
  await editor.capture(path.join(path.resolve(pictures), `${name}-before.png`));
  await lookOn(true);
  console.log(`    picture ${name}-before.png (wet sand and prints off)`);
}

const P = (p) => `new UnityEngine.Vector3(${p.x}f, ${p.y}f, ${p.z}f)`;

async function profile() {
  const said = await ev(`var p = s.transform.position; for (int i = 0; i < 400 && Ground(p) > sea.level - 0.4f; i++) p -= Uphill(p) * 0.5f; var sb = new System.Text.StringBuilder(); for (int i = 0; i < 300; i++) { float g = Ground(p); if (g > sea.level + 1.9f) break; sb.Append(string.Format(inv, "{0:0.000},{1:0.000},{2:0.000};", p.x, g, p.z)); var u = Uphill(p); var q = p; while (Ground(q) < g + 0.1f && (q - p).magnitude < 6f) q += u * 0.05f; p = q; } return sb.ToString();`);
  return said.split(';').filter(Boolean).map((t) => { const [x, y, z] = t.split(',').map(Number); return { x, y, z }; });
}

async function sinceAlong(points) {
  const said = await ev(`var sb = new System.Text.StringBuilder(); foreach (var q in new[] { ${points.map((p) => `new UnityEngine.Vector2(${p.x}f, ${p.z}f)`).join(', ')} }) sb.Append(string.Format(inv, "{0:0.0} ", wet.SinceAt(q))); return sb.ToString();`);
  return said.trim().split(' ').map(Number);
}

async function highestWater(points, seconds) {
  const highest = points.map(() => -Infinity);
  const from = Number(await ev('return GameClock.Time;'));
  let now = from;
  while (now - from < seconds) {
    const said = await ev(`var sb = new System.Text.StringBuilder(); sb.Append(string.Format(inv, "{0:0.000}", GameClock.Time)); foreach (var q in new[] { ${points.map(P).join(', ')} }) sb.Append(string.Format(inv, " {0:0.000}", sea.HeightAt(q) - q.y)); return sb.ToString();`);
    const v = said.split(' ').map(Number);
    now = v[0];
    for (let i = 0; i < points.length; i++) highest[i] = Math.max(highest[i], v[i + 1]);
    await wait(60);
  }
  return highest;
}

async function walk(above, seconds) {
  await ev(`${still} var from = s.transform.position; UnityEngine.Vector3 best = from; float nearest = float.MaxValue; for (float r = 1f; r <= 60f; r += 1f) for (int k = 0; k < 72; k++) { float a = k * UnityEngine.Mathf.PI * 2f / 72f; var p = from + new UnityEngine.Vector3(UnityEngine.Mathf.Cos(a), 0f, UnityEngine.Mathf.Sin(a)) * r; if (UnityEngine.Mathf.Abs(Ground(p) - sea.level - ${above}f) > 0.04f || Uphill(p).sqrMagnitude < 0.5f) continue; if (r < nearest) { nearest = r; best = p; } } best.y = Ground(best); var u0 = Uphill(best); var along = new UnityEngine.Vector3(-u0.z, 0f, u0.x); s.Strand(best, UnityEngine.Mathf.Atan2(along.x, along.z) * UnityEngine.Mathf.Rad2Deg); float keep = sea.level + ${above}f; s.TestLook(() => { var p = s.transform.position; var u = Uphill(p); var t = new UnityEngine.Vector3(-u.z, 0f, u.x); if (UnityEngine.Vector3.Dot(t, s.transform.forward) < 0f) t = -t; float low = UnityEngine.Mathf.Clamp(2f * (keep - Ground(p)), -1f, 1f); return p + (t + u * low * 0.5f).normalized * 8f + up * 1.5f; }); s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;`);
  const before = Number(await ev('return prints.Laid;'));
  await gameSeconds(seconds);
  await ev(`${still} return 1;`);
  const after = Number(await ev('return prints.Laid;'));
  const line = await ev(`var sb = new System.Text.StringBuilder(); foreach (var p in prints.Book.prints) if (p.id >= ${before} && p.id < ${after}) sb.Append(string.Format(inv, "{0:0.000},{1:0.000},{2:0.000};", p.at.x, p.at.y, p.at.z)); return sb.ToString();`);
  return { from: before, to: after, laid: after - before, at: line.split(';').filter(Boolean).map((t) => { const [x, y, z] = t.split(',').map(Number); return { x, y, z }; }) };
}

async function keptOf(line) {
  return Number(await ev(`int kept = 0; foreach (var p in prints.Book.prints) if (p.id >= ${line.from} && p.id < ${line.to} && float.IsNaN(p.taken)) kept++; return kept;`));
}

try {
  await editor.ready();
  if (pictures) mkdirSync(path.resolve(pictures), { recursive: true });
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sky.Instance != null && UnityEngine.Camera.main != null && Castaway.Instance != null && Sailor.Mine != null && WetSand.Instance != null && Footprints.Instance != null' });
  await ev('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip && Islands.Instance != null && Islands.Instance.Ready;', { seconds: 120, what: 'the start ready on the beach' });
  await ev(`${still} Sky.Instance.SetHour(10f); ${hold(2, 0.15, 1.2)} return 1;`);
  await editor.command('console clear');
  await gameSeconds(4);

  const points = await profile();
  check(points.length >= 6, `a line up the beach: ${points.length} places from ${points.length ? points[0].y.toFixed(2) : '-'} to ${points.length ? points.at(-1).y.toFixed(2) : '-'} m`);
  const highest = await highestWater(points, 40);
  const since = await sinceAlong(points);
  const level = Number(await ev('return sea.level;'));
  let agree = 0, judged = 0;
  const rows = points.map((p, i) => {
    const reached = highest[i] > 0.04, missed = highest[i] < -0.04;
    const wetNow = since[i] >= 0 && since[i] < 40;
    if (reached || missed) { judged++; if (reached === wetNow) agree++; }
    return `${(p.y - level).toFixed(2)} m: the sea at most ${highest[i].toFixed(2)} m over it, wet sand says ${since[i] >= 999 ? 'never' : `${since[i].toFixed(1)} s ago`}`;
  });
  for (const r of rows) console.log(`    ${r}`);
  check(judged > 0 && agree === judged, `the wet sand is where the sea reached in the last 40 s, and dry where it did not: ${agree} of ${judged} places (within 4 cm of the water's highest left out)`);
  const reach = points.filter((p, i) => highest[i] > 0.02).map((p) => p.y - level);
  console.log(`    the waves reached ${reach.length ? Math.max(...reach).toFixed(2) : '-'} m above the still water`);

  const looking = 'var p = s.transform.position; var u = Uphill(p); var t = new UnityEngine.Vector3(-u.z, 0f, u.x); var at = p + t * 4f - u * 5f; at.y = sea.level; s.TestLook(() => at); return 1;';
  if (pictures) {
    await walk(0.6, 0.1);
    await ev(`${still} ${looking}`);
    const mark = [...points].reverse().find((p, i, a) => highest[points.indexOf(p)] > 0.08) ?? points[1];
    await editor.until(`return Sea.Instance.HeightAt(${P(mark)}) > ${mark.y + 0.04}f;`, { seconds: 120, every: 100, what: 'a wave running up' });
    await picture('waterline-wave-up', { before: false });
    await editor.until(`return Sea.Instance.HeightAt(${P(mark)}) < ${mark.y - 0.03}f;`, { seconds: 120, every: 100, what: 'the wave drawing back' });
    await gameSeconds(1.5);
    await picture('waterline-drawn-back');
  }

  await ev(`${hold(0, 0, 0)} return 1;`);
  const wasWet = points.map((p, i) => highest[i] > 0.02 && p.y - level > 0.12);
  const drying = [];
  for (const t of [30, 60, 90]) {
    await gameSeconds(t - (drying.length ? [30, 60, 90][drying.length - 1] : 0));
    const now = await sinceAlong(points);
    const band = now.filter((x, i) => wasWet[i]);
    drying.push(band);
    const wetness = band.map((x) => Math.pow(Math.max(0, 1 - x / 75), 1.5));
    console.log(`    ${t} s after the calm, the band the waves no longer reach: since ${band.map((x) => x.toFixed(0)).join(', ')} s, wetness ${wetness.map((x) => x.toFixed(2)).join(', ')}`);
    if (t === 30 && pictures) await picture('drying-30s');
  }
  check(drying[0].length > 0 && drying[0].every((x) => x >= 25 && x < 75), `30 s after the calm the band is drying, not dry: ${drying[0].map((x) => x.toFixed(0)).join(', ')} s`);
  check(drying[2].length > 0 && drying[2].every((x) => x >= 85), `90 s after, it is dry again: ${drying[2].map((x) => x.toFixed(0)).join(', ')} s`);

  await ev(`${hold(2, 0.15, 1.2)} return 1;`);
  await gameSeconds(20);
  const high = await walk(1.0, 12);
  const low = await walk(0.08, 10);
  const lowLook = `var q = ${low.at.length ? P(low.at.at(-1)) : 's.transform.position'}; var u = Uphill(q); s.Strand(q + u * 4f, 0f); var t = new UnityEngine.Vector3(-u.z, 0f, u.x); var at = q - t * 1.5f; s.TestLook(() => at); return 1;`;
  if (pictures) {
    await ev(`${still} ${lowLook}`);
    await picture('prints-in-the-wash');
  }
  check(high.laid >= 10, `walking 12 s along the beach 1.0 m above the still water: ${high.laid} prints`);
  check(low.laid >= 5, `walking 10 s along the wash 0.08 m above it: ${low.laid} prints`);
  if (pictures) {
    await ev(`${still} var q = ${high.at.length ? P(high.at[Math.floor(high.at.length / 2)]) : 's.transform.position'}; var u = Uphill(q); s.Strand(q + u * 3.5f, 0f); s.TestLook(() => q); return 1;`);
    await picture('prints');
  }
  await gameSeconds(45);
  const highKept = await keptOf(high), lowKept = await keptOf(low);
  check(highKept === high.laid, `45 s on, above the waves: ${highKept} of ${high.laid} prints kept`);
  check(lowKept <= Math.floor(low.laid * 0.2), `45 s on, in the wash: ${lowKept} of ${low.laid} prints kept, the rest taken by the sea (taken all told: ${await ev('return prints.Taken;')})`);
  if (pictures) {
    await ev(`${still} ${lowLook}`);
    await gameSeconds(1);
    await picture('prints-in-the-wash-after-the-waves', { before: false });
  }
  const errs = (await editor.errors()).filter((m) => !/Starter Assets|RobotKit|UnityEditor\.Search|Failed to handle \/api\//.test(m));
  check(errs.length === 0, `errors in the console: ${errs.length}${errs.length ? ` (${String(errs[0]).slice(0, 160)})` : ''}`);
} catch (e) {
  editor.fail(e);
  ok = false;
} finally {
  await editor.evaluate('if (WetSand.Instance != null) WetSand.Instance.drawn = true; if (Footprints.Instance != null) Footprints.Instance.drawn = true; if (Sky.Instance != null) Sky.Instance.driveSea = true; return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
console.log(ok ? 'beach: as meant' : 'beach: NOT as meant');
process.exit(ok ? 0 : 1);
