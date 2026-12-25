#!/usr/bin/env node
// A sandcastle on the wash's edge (L19): Play mode in the open Editor, the game begun wrecked on the starting island, the sea calmed; a mound scooped on the sand a little above the still water and a castle stamped on it, then the swell back for --seconds (100: about ten waves); every half second the soft sand under the castle is read back (SandPatch.Watch, PeakNear within the tower's foot) and the gap from the tower's lowest point down to the highest sand under it is printed (floating when over 0), with the castle's height in the book. With --pictures <folder>: close and from standing, before the waves and after.
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';

const usage = `node tools/measure/land/castle-wash.mjs [--above 0.3] [--seconds 100] [--swell 1.2] [--pictures <folder>] [--verbose]
    the gap under the castle each half second, then "castle on the wash: the most it floated <cm>, at the end <cm>"`;

const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const pictures = flag('--pictures', null);
const verbose = args.includes('--verbose');
const above = Number(flag('--above', 0.3));
const seconds = Number(flag('--seconds', 100));
const swell = Number(flag('--swell', 1.2));

const pre = `var s = Sailor.Mine; var sea = SeaInScene.Handed.InScene; var isles = Islands.Instance; var castles = Sandcastles.Instance; var book = castles.Book; var things = LooseThings.Instance; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up;
float Ground(UnityEngine.Vector3 p) => isles.HeightAt(new UnityEngine.Vector2(p.x, p.z));
UnityEngine.Vector3 Uphill(UnityEngine.Vector3 p) { float e = 0.5f; return new UnityEngine.Vector3(Ground(p + UnityEngine.Vector3.right * e) - Ground(p - UnityEngine.Vector3.right * e), 0f, Ground(p + UnityEngine.Vector3.forward * e) - Ground(p - UnityEngine.Vector3.forward * e)).normalized; }`;
const ev = async (code) => {
  const said = editor.text(await editor.evaluate(`${pre} ${code}`));
  if (verbose) console.log(`    ${code.slice(0, 110).replace(/\s+/g, ' ')} => ${said}`);
  return said;
};
const still = 's.TestTake(null, UnityEngine.Vector2.zero); s.TestRun(false); s.TestLook(() => null); s.TestMove(UnityEngine.Vector2.zero);';
const hold = (wind, gusts, swell) => `SkyInScene.Handed.InScene.driveSea = false; var w = sea.weather; w.windStrength = ${wind}f; w.gusts = ${gusts}f; w.swellHeight = ${swell}f; sea.weather = w;`;
const P = (p) => `new UnityEngine.Vector3(${p.x}f, ${p.y}f, ${p.z}f)`;
const mouldId = 'Moulds.FirstId + Moulds.ByTheWreck';

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };

async function gameSeconds(n) {
  const from = Number(await ev('return GameClock.Time;'));
  await editor.until(`return GameClock.Time >= ${from + n}f;`, { seconds: n * 10 + 60, every: 300 });
}

const gizmos = editor.gizmos;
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

async function lookFrom(p, back, high) {
  await ev(`${still} var q = ${P(p)}; var u = Uphill(q); var feet = q + u * ${back}f; feet.y = Ground(feet); var d = q - feet; s.Strand(feet, UnityEngine.Mathf.Atan2(d.x, d.z) * UnityEngine.Mathf.Rad2Deg); s.TestLook(() => q + up * ${high}f); return 1;`);
  await editor.frames(5);
}

async function gap(p) {
  return ev(`${heapNear(p)} if (hi < 0) return "gone"; var h = book.heaps[hi]; var soft = SandPatch.Instance; var xz = new UnityEngine.Vector2(h.at.x, h.at.z); soft.Watch(xz);
float sand = Ground(h.at); if (soft.PeakNear(xz, SandcastleBook.TowerRadius, out var top, out float over)) sand = UnityEngine.Mathf.Max(sand, top.y);
float foot = h.at.y + h.height - 0.03f;
return string.Format(inv, "{0} {1:0.000} {2:0.000} {3:0.000} {4}", h.castle ? "castle" : "mound", foot - sand, h.height, sea.HeightAt(h.at) - h.at.y, soft.Shows(h.at) ? "soft" : "plain");`);
}

let worst = -1, last = null, castleAtEnd = 'gone';
try {
  await editor.ready();
  if (pictures) mkdirSync(path.resolve(pictures), { recursive: true });
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null && Castaway.Instance != null && Sailor.Mine != null && Sandcastles.Instance != null && LooseThings.Instance != null && SandPatch.Instance != null' });
  await ev('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip && Islands.Instance != null && Islands.Instance.Ready;', { seconds: 120, what: 'the start ready on the beach' });
  await ev(`${still} SkyInScene.Handed.InScene.SetHour(10f); ${hold(0, 0, 0)} return 1;`);
  await gameSeconds(3);
  const at = await spot(above);
  if (!at) throw new Error(`no place on the sand ${above} m above the still water`);
  console.log(`the place: ${above} m above the still water (${at.x.toFixed(1)}, ${at.z.toFixed(1)})`);
  const a = await scoop(at);
  const sa = await stamp(at);
  if (!sa.h || !sa.h.castle) throw new Error(`no castle stamped (${sa.took}, ${sa.aimed})`);
  console.log(`a castle on a mound ${a.h.height.toFixed(2)} m high`);
  await lookFrom(at, 1.2, 0.1);
  await gameSeconds(1);
  if (pictures) { await gizmos(false); await editor.frames(3); await editor.capture(path.join(path.resolve(pictures), 'close-before.png')); }
  await lookFrom(at, 3.0, 0.0);
  if (pictures) { await editor.frames(3); await editor.capture(path.join(path.resolve(pictures), 'standing-before.png')); }
  await ev(`${hold(2, 0.15, swell)} return 1;`);
  const from = Number(await ev('return GameClock.Time;'));
  for (;;) {
    await gameSeconds(0.5);
    const t = Number(await ev('return GameClock.Time;')) - from;
    const said = await gap(at);
    if (said === 'gone') { console.log(`${t.toFixed(1)} s: the heap is gone`); castleAtEnd = 'gone'; break; }
    const [kind, g, height, water, shown] = said.split(' ');
    last = Number(g);
    if (kind === 'castle') worst = Math.max(worst, last);
    castleAtEnd = kind;
    console.log(`${t.toFixed(1)} s: ${kind}, ${(last * 100).toFixed(1)} cm ${last > 0.005 ? 'floating' : 'sitting'} over the sand (heap ${Number(height).toFixed(3)} m, the sea ${Number(water).toFixed(2)} m over its foot, ${shown})`);
    if (t >= seconds) break;
  }
  if (pictures) {
    await ev(`${hold(0, 0, 0)} return 1;`);
    await lookFrom(at, 1.2, 0.1);
    await gameSeconds(1);
    await editor.capture(path.join(path.resolve(pictures), 'close-after.png'));
    await lookFrom(at, 3.0, 0.0);
    await editor.frames(3);
    await editor.capture(path.join(path.resolve(pictures), 'standing-after.png'));
  }
} catch (e) {
  editor.fail(e);
} finally {
  await editor.evaluate('if (SkyInScene.Handed.InScene != null) SkyInScene.Handed.InScene.driveSea = true; return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
console.log(`castle on the wash: the most it floated ${(Math.max(0, worst) * 100).toFixed(1)} cm, at the end ${last === null ? '-' : (last * 100).toFixed(1)} cm (${castleAtEnd})`);
