#!/usr/bin/env node
// Sandcastles, checked in play (B99): Play mode in the open Editor, the game begun wrecked on the starting island. With the sea calmed, the player holds an empty hand on the sand just above the still water (a mound heaps up, a scoop at a time), takes the mould from by the wreck and lets it go looking at the mound (a castle, the mould lying beside it); does the same higher up the beach, above the waves' reach; walks into the low castle (knocked down to its mound); then the swell comes back: the wave takes the low mound, and the high castle stays. With --pictures <folder>: the mound, the castle, the castle knocked down, the low place after the waves, and the high castle after them.
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from './lib/editor.mjs';

const usage = `node tools/sandcastle.mjs [--pictures <folder>] [--verbose]
    scoop, stamp, knock down, the sea takes it; then "sandcastle: as meant" or "sandcastle: NOT as meant"`;

const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const pictures = flag('--pictures', null);
const verbose = args.includes('--verbose');

const pre = `var s = Sailor.Mine; var sea = Sea.Instance; var isles = Islands.Instance; var castles = Sandcastles.Instance; var book = castles.Book; var things = LooseThings.Instance; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up;
float Ground(UnityEngine.Vector3 p) => isles.HeightAt(new UnityEngine.Vector2(p.x, p.z));
UnityEngine.Vector3 Uphill(UnityEngine.Vector3 p) { float e = 0.5f; return new UnityEngine.Vector3(Ground(p + UnityEngine.Vector3.right * e) - Ground(p - UnityEngine.Vector3.right * e), 0f, Ground(p + UnityEngine.Vector3.forward * e) - Ground(p - UnityEngine.Vector3.forward * e)).normalized; }`;
const ev = async (code) => {
  const said = editor.text(await editor.evaluate(`${pre} ${code}`));
  if (verbose) console.log(`    ${code.slice(0, 110).replace(/\s+/g, ' ')} => ${said}`);
  return said;
};
const still = 's.TestTake(null, UnityEngine.Vector2.zero); s.TestRun(false); s.TestLook(() => null); s.TestMove(UnityEngine.Vector2.zero);';
const hold = (wind, gusts, swell) => `Sky.Instance.driveSea = false; var w = sea.weather; w.windStrength = ${wind}f; w.gusts = ${gusts}f; w.swellHeight = ${swell}f; sea.weather = w;`;
const P = (p) => `new UnityEngine.Vector3(${p.x}f, ${p.y}f, ${p.z}f)`;
const mouldId = 'Moulds.FirstId + Moulds.ByTheWreck';

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };

async function gameSeconds(n) {
  const from = Number(await ev('return GameClock.Time;'));
  await editor.until(`return GameClock.Time >= ${from + n}f;`, { seconds: n * 10 + 60, every: 300 });
}

const gizmos = (on) => editor.evaluate(`var t = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView"); foreach (var w in UnityEngine.Resources.FindObjectsOfTypeAll(t)) t.GetProperty("drawGizmos", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic).SetValue(w, ${on}); return 1;`);
async function picture(name) {
  if (!pictures) return;
  await gizmos(false);
  await editor.frames(3);
  await editor.capture(path.join(path.resolve(pictures), `${name}.png`));
  console.log(`    picture ${name}.png`);
}

const vec = (t) => { const [x, y, z] = t.split(',').map(Number); return { x, y, z }; };

async function spot(above, avoid) {
  const said = await ev(`var from = s.transform.position; UnityEngine.Vector3 best = from; float nearest = float.MaxValue; for (float r = 2f; r <= 70f; r += 1f) for (int k = 0; k < 72; k++) { float a = k * UnityEngine.Mathf.PI * 2f / 72f; var p = from + new UnityEngine.Vector3(UnityEngine.Mathf.Cos(a), 0f, UnityEngine.Mathf.Sin(a)) * r; if (UnityEngine.Mathf.Abs(Ground(p) - sea.level - ${above}f) > 0.03f || Uphill(p).sqrMagnitude < 0.5f) continue; ${avoid ? `if (new UnityEngine.Vector2(p.x - ${avoid.x}f, p.z - ${avoid.z}f).magnitude < 6f) continue;` : ''} var u = Uphill(p); var feet = p + u * 1.4f; if (Ground(feet) - Ground(p) > 0.6f) continue; if (r < nearest) { nearest = r; best = p; } } if (nearest == float.MaxValue) return "none"; best.y = Ground(best); return string.Format(inv, "{0:0.000},{1:0.000},{2:0.000}", best.x, best.y, best.z);`);
  return said === 'none' ? null : vec(said);
}

async function standBy(p, back = 1.4) {
  await ev(`${still} var q = ${P(p)}; var u = Uphill(q); var feet = q + u * ${back}f; feet.y = Ground(feet); var d = q - feet; s.Strand(feet, UnityEngine.Mathf.Atan2(d.x, d.z) * UnityEngine.Mathf.Rad2Deg); s.TestLook(() => q); return 1;`);
  await editor.frames(5);
}

const heapNear = (p) => `int hi = -1; float hd = 1f; for (int i = 0; i < book.heaps.Count; i++) { float d = SandcastleBook.Flat(book.heaps[i].at, ${P(p)}); if (d < hd) { hd = d; hi = i; } }`;
async function heap(p) {
  const said = await ev(`${heapNear(p)} if (hi < 0) return "none"; var h = book.heaps[hi]; return string.Format(inv, "{0} {1:0.000} {2} {3:0.00}", h.id, h.height, h.castle ? "castle" : "mound", hd);`);
  if (said === 'none') return null;
  const [id, height, kind, off] = said.split(' ');
  return { id: Number(id), height: Number(height), castle: kind === 'castle', off: Number(off) };
}

async function scoop(p) {
  await standBy(p);
  const before = Number(await ev('return castles.Scooped;'));
  const from = Number(await ev('return GameClock.Time;'));
  await ev('s.TestClose(true); return 1;');
  await editor.until(`${pre} ${heapNear(p)} return hi >= 0 && book.heaps[hi].height >= SandcastleBook.Tallest - 0.001f;`, { seconds: 120, every: 200, what: 'the mound heaped to its tallest' });
  const took = Number(await ev('return GameClock.Time;')) - from;
  await gameSeconds(1);
  const h = await heap(p);
  const scoops = Number(await ev('return castles.Scooped;')) - before;
  return { h, took, scoops };
}

async function stamp(p) {
  await ev('s.TestClose(true); return 1;');
  await gameSeconds(0.3);
  const took = await ev(`var m = things.Find(${mouldId}); if (m == null) return "no mould"; if (m.State != LooseState.Free) return "the mould is " + m.State; if (m.Solid != null) m.Solid.enabled = false; things.TakeLocally(m, 0); return "taken";`);
  if (took !== 'taken') return { took };
  await gameSeconds(0.5);
  const h = await heap(p);
  await ev(`var q = ${P(p)} + up * ${h ? h.height : 0.3}f; s.TestLookAndHold(() => q); return 1;`);
  await editor.frames(5);
  const aimed = await ev('return s.LooseAt.HasValue && s.LoosePuts ? "the aim ring on the mound" : "no aim ring";');
  await ev('s.TestClose(false); return 1;');
  await gameSeconds(1.5);
  const mould = await ev(`var m = things.Find(${mouldId}); return string.Format(inv, "{0} {1:0.00}", m.State, SandcastleBook.Flat(m.transform.position, ${P(p)}));`);
  return { took, aimed, mould, h: await heap(p) };
}

try {
  await editor.ready();
  if (pictures) mkdirSync(path.resolve(pictures), { recursive: true });
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sky.Instance != null && UnityEngine.Camera.main != null && Castaway.Instance != null && Sailor.Mine != null && Sandcastles.Instance != null && LooseThings.Instance != null' });
  await ev('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip && Islands.Instance != null && Islands.Instance.Ready;', { seconds: 120, what: 'the start ready on the beach' });
  await ev(`${still} Sky.Instance.SetHour(10f); ${hold(0, 0, 0)} return 1;`);
  await editor.command('console clear');
  await gameSeconds(3);
  check(await ev(`return things.Find(${mouldId}) != null ? "yes" : "no";`) === 'yes', 'a mould lies by the wreck');

  const low = await spot(0.12);
  check(low !== null, `a place on the sand 0.12 m above the still water${low ? ` (${low.x.toFixed(1)}, ${low.z.toFixed(1)})` : ''}`);
  const a = await scoop(low);
  check(a.h && a.h.height >= 0.359 && a.scoops === 6 && Math.abs(a.h.height - 0.36) < 1e-3, `an empty hand held on the sand: a mound ${a.h ? a.h.height.toFixed(2) : '-'} m high after ${a.scoops} scoops in ${a.took.toFixed(1)} s, ${a.h ? a.h.off.toFixed(2) : '-'} m from where the hand was`);
  check(Number(await ev('return book.heaps.Count;')) === 1, `one mound, not one a scoop: ${await ev('return book.heaps.Count;')}`);
  await ev(`${still} return 1;`);
  await picture('mound');
  const sa = await stamp(low);
  check(sa.h && sa.h.castle && sa.aimed === 'the aim ring on the mound', `the mould taken (${sa.took}) and let go looking at the mound (${sa.aimed}): ${sa.h ? (sa.h.castle ? 'a castle' : 'still a mound') : 'no heap'}; the mould ${sa.mould} m from the castle`);
  await ev(`${still} return 1;`);
  await picture('castle');

  const high = await spot(0.9, low);
  check(high !== null, `a place higher up, 0.9 m above the still water${high ? ` (${high.x.toFixed(1)}, ${high.z.toFixed(1)})` : ''}`);
  const b = await scoop(high);
  const sb = await stamp(high);
  check(b.h && sb.h && sb.h.castle, `a second castle there: ${b.scoops} scoops, ${sb.h && sb.h.castle ? 'stamped' : 'not stamped'}`);
  await ev(`${still} return 1;`);

  const knockedBefore = Number(await ev('return castles.Knocked;'));
  await standBy(low, 2.6);
  await ev(`var q = ${P(low)} + up * 1.4f; s.TestLook(() => q); s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;`);
  await editor.until(`${pre} ${heapNear(low)} return hi < 0 || !book.heaps[hi].castle || SandcastleBook.Flat(s.transform.position, ${P(low)}) < 0.1f;`, { seconds: 60, every: 100, what: 'walking into the castle' });
  const walkedTo = Number(await ev(`return SandcastleBook.Flat(castles.KnockedFrom, ${P(low)});`));
  await ev(`${still} return 1;`);
  const k = await heap(low);
  check(k && !k.castle && Number(await ev('return castles.Knocked;')) === knockedBefore + 1, `walked into the castle: knocked down ${walkedTo.toFixed(2)} m from its middle, a mound ${k ? k.height.toFixed(2) : '-'} m high left`);
  await standBy(low, 2.2);
  await picture('knocked-down');

  const washedBefore = Number(await ev('return castles.Washed;'));
  await standBy(high, 2.4);
  await ev(`${hold(2, 0.15, 1.2)} return 1;`);
  const waveFrom = Number(await ev('return GameClock.Time;'));
  await editor.until(`${pre} ${heapNear(low)} return hi < 0;`, { seconds: 400, every: 300, what: 'the sea taking the low mound' }).catch(() => { });
  const gone = await heap(low);
  const waveTook = Number(await ev('return GameClock.Time;')) - waveFrom;
  check(gone === null && Number(await ev('return castles.Washed;')) === washedBefore + 1, `the swell back (1.2 m): ${gone === null ? `the sea took the low mound ${waveTook.toFixed(0)} s on` : `the low mound still there, ${gone.height.toFixed(2)} m`}`);
  await gameSeconds(Math.max(0, 40 - waveTook));
  const kept = await heap(high);
  check(kept && kept.castle && Math.abs(kept.height - b.h.height) < 1e-3, `above the wash, 40 s of waves on: ${kept ? (kept.castle ? `the castle stands, its mound ${kept.height.toFixed(2)} m` : 'only a mound') : 'gone'}`);
  if (pictures) {
    await ev(`${still} return 1;`);
    await picture('high-castle-after-the-waves');
    await standBy(low, 2.2);
    await picture('low-place-after-the-waves');
  }
  const errs = (await editor.errors()).filter((m) => !/Starter Assets|RobotKit|UnityEditor\.Search|Failed to handle \/api\//.test(m));
  check(errs.length === 0, `errors in the console: ${errs.length}${errs.length ? ` (${String(errs[0]).slice(0, 160)})` : ''}`);
} catch (e) {
  editor.fail(e);
  ok = false;
} finally {
  await editor.evaluate('if (Sky.Instance != null) Sky.Instance.driveSea = true; return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
console.log(ok ? 'sandcastle: as meant' : 'sandcastle: NOT as meant');
process.exit(ok ? 0 : 1);
