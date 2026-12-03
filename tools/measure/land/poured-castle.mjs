#!/usr/bin/env node
// A castle on a heap poured by hand, and prints that keep the sand (B224), checked in play: Play mode in the open Editor, begun wrecked, the sea calmed. The player sits on the dry sand looking down at it (down at the sand) and, with the sticks and the hands as a player would, digs handfuls from round the edge of the hands' reach and pours them in the middle until the heap stands at least as high as a mould stamps on a heap poured by hand (SandcastleBook.PouredFrom, B236; --until sets another), saying its height after each two handfuls. It stands, steps back, takes the mould and lets it go looking at the heap (a castle stamped on it), walks into it (knocked down), then walks back and forth over the patch. After each, the sand's total volume in the live square (read back from the GPU) against what it was before the first handful; and for the walk, what its prints would have made or lost as they were pressed before B224. With --film <folder>: an MP4 from one's own eyes (frames at 15 a second, played four times as fast) and stills of the heap, the castle and the patch after the walk.
import { mkdirSync, rmSync, readdirSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/land/poured-castle.mjs [--film <folder>] [--handfuls 40] [--until <m>]
    a line for each step, then "poured castle: as meant" or "poured castle: NOT as meant"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const filmTo = flag('--film', null);
const most = Number(flag('--handfuls', '40'));
const untilArg = flag('--until', null);

const pre = `var s = Sailor.Mine; var sea = SeaInScene.Handed.InScene; var isles = Islands.Instance; var soft = SandPatch.Instance; var castles = Sandcastles.Instance; var book = castles.Book; var things = LooseThings.Instance; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up;
float Ground(UnityEngine.Vector3 p) => isles.HeightAt(new UnityEngine.Vector2(p.x, p.z));
UnityEngine.Vector3 Uphill(UnityEngine.Vector3 p) { float e = 0.5f; return new UnityEngine.Vector3(Ground(p + UnityEngine.Vector3.right * e) - Ground(p - UnityEngine.Vector3.right * e), 0f, Ground(p + UnityEngine.Vector3.forward * e) - Ground(p - UnityEngine.Vector3.forward * e)).normalized; }`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));
const P = (p) => `new UnityEngine.Vector3(${p.x}f, ${p.y}f, ${p.z}f)`;
const gameSeconds = async (n) => { const t = Number(await ev('return GameClock.Time;')); await editor.until(`return GameClock.Time >= ${t + n}f;`, { seconds: n * 10 + 60, every: 50, what: `${n} s of play` }); };
const still = 's.TestTake(null, UnityEngine.Vector2.zero); s.TestRun(false); s.TestMove(UnityEngine.Vector2.zero); s.TestAim(UnityEngine.Vector2.zero);';
const mouldId = 'Moulds.FirstId + Moulds.ByTheWreck';

const total = `var rt = UnityEngine.Shader.GetGlobalTexture("_SandPatchTex") as UnityEngine.RenderTexture; var rect = UnityEngine.Shader.GetGlobalVector("_SandPatchRect");
if (rt == null || rect.w < 0.5f) return "none";
var tex = new UnityEngine.Texture2D(rt.width, rt.height, UnityEngine.TextureFormat.RGFloat, false, true);
var was = UnityEngine.RenderTexture.active; UnityEngine.RenderTexture.active = rt; tex.ReadPixels(new UnityEngine.Rect(0, 0, rt.width, rt.height), 0, 0); UnityEngine.RenderTexture.active = was;
var px = tex.GetPixelData<UnityEngine.Vector2>(0); double sum = 0.0; float low = 0f, high = 0f;
for (int k = 0; k < px.Length; k++) { sum += px[k].x; low = UnityEngine.Mathf.Min(low, px[k].x); high = UnityEngine.Mathf.Max(high, px[k].x); }
UnityEngine.Object.Destroy(tex);
return string.Format(inv, "{0:0.0000000} {1:0.000} {2:0.000} {3:0.00} {4:0.00}", sum * SandPatchPlan.Texel * SandPatchPlan.Texel, low, high, soft.Corner.x, soft.Corner.y);`;

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };
let filming = false, start = 0, corner = '';
const framesDir = filmTo ? path.resolve(filmTo, 'frames') : null;
const sand = async () => { const [v, low, high, cx, cz] = (await ev(total)).split(' ').map(Number); return { v, low, high, corner: `${cx} ${cz}` }; };
const cm3 = (v) => `${(v * 1e6).toFixed(1)} cm3`;
const after = async (what, from = start, within = 0.00002) => {
  await gameSeconds(1.5);
  const now = await sand();
  const moved = now.v - from;
  check(Math.abs(moved) < within && now.corner === corner, `${what}: the sand's total ${cm3(moved)} from what it was (a handful is ${cm3(0.0005)}); deepest ${now.low} m, highest ${now.high} m; the square ${now.corner === corner ? 'where it was' : `moved to ${now.corner}`}`);
  return now;
};
const hands = (l, r) => ev(`s.TestHands(${l}, ${r}); return 1;`);

const steer = (l, r) => `var a = s.SandOffset(0); var b = s.SandOffset(1); var ta = new UnityEngine.Vector2(${l[0]}f, ${l[1]}f); var tb = new UnityEngine.Vector2(${r[0]}f, ${r[1]}f);
var ea = ta - a; var eb = tb - b; s.TestMove(UnityEngine.Vector2.ClampMagnitude(ea / 0.4f, 0.6f)); s.TestAim(UnityEngine.Vector2.ClampMagnitude(eb / 0.6f, 0.6f));
return UnityEngine.Mathf.Max(ea.magnitude, eb.magnitude).ToString("0.000", inv);`;
async function handsTo(l, r) {
  let off = 1;
  for (let i = 0; i < 60 && off > 0.02; i++) off = Number(await ev(steer(l, r)));
  await ev(`s.TestMove(UnityEngine.Vector2.zero); s.TestAim(UnityEngine.Vector2.zero); return 1;`);
  return off;
}

const home = [[-0.17, 0.36], [0.17, 0.36]];
const middle = [[-0.025, 0.36], [0.025, 0.36]];
const digAt = (k) => {
  const a = (150 + ((k * 37) % 60)) * Math.PI / 180;
  const r = 0.24;
  return [[home[0][0] + Math.cos(a) * r, home[0][1] + Math.sin(a) * r], [home[1][0] - Math.cos(a) * r, home[1][1] + Math.sin(a) * r]];
};

async function picture(name) {
  if (!filmTo) return;
  await editor.capture(path.join(path.resolve(filmTo), `${name}.png`));
}

try {
  if (filmTo) await take('poured-castle.mjs');
  await editor.ready();
  await editor.stopPlay().catch(() => { });
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null && Castaway.Instance != null && Sailor.Mine != null && Sandcastles.Instance != null && SandPatch.Instance != null && LooseThings.Instance != null' });
  await editor.command('console clear').catch(() => { });
  await ev('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip && Islands.Instance != null && Islands.Instance.Ready;', { seconds: 120, what: 'the start ready on the beach' });
  await ev(`${still} s.TestLook(() => null); SkyInScene.Handed.InScene.SetHour(9.5f); SkyInScene.Handed.InScene.driveSea = false; var w = sea.weather; w.windStrength = 0f; w.gusts = 0f; w.swellHeight = 0f; sea.weather = w; return 1;`);
  await gameSeconds(3);
  const c = await ev(`var home = s.transform.position; var best = UnityEngine.Vector3.zero; float bestD = 1e9f;
for (int i = -40; i <= 40; i++) for (int j = -40; j <= 40; j++) { var q = home + new UnityEngine.Vector3(i * 0.5f, 0f, j * 0.5f); q.y = Ground(q); if (UnityEngine.Mathf.Abs(q.y - (sea.transform.position.y + 1.2f)) > 0.05f) continue; var part = isles.GroundPartAt(new UnityEngine.Vector2(q.x, q.z)); if (part == null) continue; bool sandy = true; for (int a = 0; a < 8 && sandy; a++) { var o = q + new UnityEngine.Vector3(UnityEngine.Mathf.Cos(a * 0.785f), 0f, UnityEngine.Mathf.Sin(a * 0.785f)) * 3f; o.y = Ground(o); sandy = UnityEngine.Mathf.Abs(o.y - q.y) < 0.5f && LandLook.SandAt(new UnityEngine.Vector2(o.x - part.transform.position.x, o.z - part.transform.position.z), o.y, 0.95f) >= 0.6f; } if (!sandy || LandLook.SandAt(new UnityEngine.Vector2(q.x - part.transform.position.x, q.z - part.transform.position.z), q.y, 0.95f) < 0.6f) continue; float d = (q - home).sqrMagnitude; if (d < bestD) { bestD = d; best = q; } }
return bestD > 1e8f ? "none" : string.Format(inv, "{0:0.00} {1:0.000} {2:0.00}", best.x, best.y, best.z);`);
  check(c !== 'none', `a place on the dry sand 1.2 m above the still water, sand 3 m round (${c})`);
  const [x, y, z] = c.split(' ').map(Number);
  const at = { x, y, z };
  await ev(`${still} var q = ${P(at)}; var u = Uphill(q); var feet = q + u * 0.55f; feet.y = Ground(feet); var d = q - feet; s.Strand(feet, UnityEngine.Mathf.Atan2(d.x, d.z) * UnityEngine.Mathf.Rad2Deg); s.TestLook(() => q); return 1;`);
  await gameSeconds(1);
  await ev('s.TestRest(); return 1;');
  await gameSeconds(1.5);
  check(editor.yes(await ev('return s.Digging;')), `sitting looking down at the sand, down at the sand: ${await ev('return s.Pose.ToString() + (s.Digging ? ", digging" : ", not digging");')}`);
  await ev('s.TestLook(() => null); return 1;');
  if (filmTo) {
    rmSync(framesDir, { recursive: true, force: true });
    mkdirSync(framesDir, { recursive: true });
    const dir = framesDir.replace(/\\/g, '/');
    await ev(`var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false; var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.show = false;
System.Collections.IEnumerator Run() { UnityEngine.Time.captureFramerate = 15; int i = 0; while (UnityEngine.Time.captureFramerate == 15 && i < 12000) { yield return new UnityEngine.WaitForEndOfFrame(); var tex = UnityEngine.ScreenCapture.CaptureScreenshotAsTexture(); System.IO.File.WriteAllBytes("${dir}/f" + i.ToString("00000") + ".jpg", tex.EncodeToJPG(80)); UnityEngine.Object.Destroy(tex); i++; } }
fm.StartCoroutine(Run()); return 1;`);
    filming = true;
  }
  await gameSeconds(0.5);
  const first = await sand();
  start = first.v;
  corner = first.corner;
  const bar = Number(untilArg ?? await ev('return SandcastleBook.PouredFrom.ToString(inv);'));
  let poured = 0, high = 0, worst = 0;
  const heights = [];
  for (let k = 0; poured < most && high < bar + 0.02; k++) {
    const [l, r] = digAt(k);
    worst = Math.max(worst, await handsTo(l, r));
    await hands(true, true);
    await gameSeconds(0.15);
    worst = Math.max(worst, await handsTo(middle[0], middle[1]));
    await hands(false, false);
    await gameSeconds(0.6);
    poured += 2;
    high = (await sand()).high;
    heights.push(high);
  }
  console.log(`the heap's height after each two handfuls: ${heights.map((h) => h.toFixed(3)).join(' ')} m`);
  const heap = await after(`${poured} handfuls dug from round the hands' reach and poured in the middle (the hands steered to within ${worst.toFixed(3)} m)`);
  check(heap.high >= bar, `the heap stands ${heap.high} m high after ${poured} handfuls (a mould stamps on a heap poured by hand from ${bar} m)`);
  const top = await ev(`var m = (s.SandHand(0) + s.SandHand(1)) * 0.5f; return string.Format(inv, "{0:0.000} {1:0.000} {2:0.000}", m.x, m.y, m.z);`);
  const [hx, hy, hz] = top.split(' ').map(Number);
  const heapAt = { x: hx, y: hy, z: hz };
  await ev('s.TestJump(); return 1;');
  await gameSeconds(1);
  check(!editor.yes(await ev('return s.Digging;')), `a jump stands up: ${await ev('return s.Pose.ToString();')}`);
  await ev(`${still} var q = ${P(heapAt)}; var u = Uphill(q); var feet = q + u * 1.5f; feet.y = Ground(feet); var d = q - feet; s.Strand(feet, UnityEngine.Mathf.Atan2(d.x, d.z) * UnityEngine.Mathf.Rad2Deg); s.TestLook(() => q + up * 0.2f); return 1;`);
  await gameSeconds(1.5);
  await picture('1-the-heap');
  const stampedBefore = Number(await ev('return castles.Stamped;'));
  await ev(`var q = ${P(heapAt)} + up * 30f; s.TestLook(() => q); return 1;`);
  await gameSeconds(0.5);
  const scoopedBefore = Number(await ev('return castles.Scooped;'));
  await ev('s.TestClose(true); return 1;');
  await gameSeconds(0.3);
  const took = await ev(`var m = things.Find(${mouldId}); if (m == null) return "no mould"; if (m.State != LooseState.Free) return "the mould is " + m.State; if (m.Solid != null) m.Solid.enabled = false; things.TakeLocally(m, 0); return "taken";`);
  check(took === 'taken', `the mould in hand: ${took}`);
  await ev(`var q = ${P(heapAt)}; s.TestLookAndHold(() => q + up * 0.1f); return 1;`);
  await gameSeconds(1);
  check(Number(await ev('return castles.Scooped;')) === scoopedBefore, 'the hand closed looking up, so it scooped nothing');
  const aimed = await ev('return s.LooseAt.HasValue && s.LoosePuts ? "the aim ring on the heap" : "no aim ring";');
  await ev('s.TestClose(false); return 1;');
  await gameSeconds(1.5);
  const castle = await ev(`foreach (var h in book.heaps) if (h.poured && h.castle && SandcastleBook.Flat(h.at, ${P(heapAt)}) < 0.6f) return string.Format(inv, "{0} {1:0.000} {2:0.00}", h.id, h.height, SandcastleBook.Flat(h.at, ${P(heapAt)})); return "none";`);
  check(castle !== 'none' && Number(await ev('return castles.Stamped;')) === stampedBefore + 1 && aimed === 'the aim ring on the heap',
    `the mould let go looking at the heap (${aimed}): ${castle === 'none' ? 'no castle' : `a castle on it, its heap ${castle.split(' ')[1]} m, ${castle.split(' ')[2]} m from the middle`}`);
  await ev(`${still} var q = ${P(heapAt)}; s.TestLook(() => q + up * 0.2f); return 1;`);
  await gameSeconds(1);
  await picture('2-the-castle');
  const stamped = await after('stamped: the castle adds no sand');
  const knockedBefore = Number(await ev('return castles.Knocked;'));
  await ev(`${still} var q = ${P(heapAt)}; s.TestLook(() => q + up * 1.4f); s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;`);
  await editor.until(`${pre} return castles.Knocked > ${knockedBefore} || SandcastleBook.Flat(s.transform.position, ${P(heapAt)}) < 0.1f;`, { seconds: 60, every: 100, what: 'walking into the castle' });
  await ev(`${still} return 1;`);
  const gone = await ev(`foreach (var h in book.heaps) if (h.poured) return "still there"; return "gone";`);
  check(Number(await ev('return castles.Knocked;')) === knockedBefore + 1 && gone === 'gone', `walked into the castle: knocked down ${await ev(`return SandcastleBook.Flat(castles.KnockedFrom, ${P(heapAt)}).ToString("0.00", inv);`)} m from its middle, the poured heap's castle ${gone}`);
  const printsFrom = Number(await ev('int n = -1; foreach (var p in Footprints.Instance.Book.prints) n = UnityEngine.Mathf.Max(n, p.id); return n;'));
  const walkFrom = (await sand()).v;
  const [mx, mz] = (await ev(`var h = ${P(heapAt)}; var m = new UnityEngine.Vector2(soft.Corner.x + SandPatchPlan.Side * 0.5f, soft.Corner.y + SandPatchPlan.Side * 0.5f); return string.Format(inv, "{0:0.00} {1:0.00}", (h.x + m.x) * 0.5f, (h.z + m.y) * 0.5f);`)).split(' ').map(Number);
  const walkAt = { x: mx, y: heapAt.y, z: mz };
  for (let k = 0; k < 12; k++) {
    const a = (k * 150 * Math.PI) / 180;
    const to = `${P(walkAt)} + new UnityEngine.Vector3(${(Math.cos(a) * 1.2).toFixed(3)}f, 0f, ${(Math.sin(a) * 1.2).toFixed(3)}f)`;
    await ev(`${still} var q = ${to}; q.y = Ground(q) + 1.4f; s.TestLook(() => q); s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;`);
    await editor.until(`${pre} return SandcastleBook.Flat(s.transform.position, ${to}) < 0.3f;`, { seconds: 40, every: 100, what: 'a leg of the walk' }).catch(() => { });
  }
  await ev(`${still} return 1;`);
  await gameSeconds(4);
  const was = await ev(`int n = 0; double lost = 0.0; var corner = soft.Corner; foreach (var p in Footprints.Instance.Book.prints) { if (p.id <= ${printsFrom}) continue; n++; var st = SandPatchPlan.Print(p.at, p.forward, p.left); var from = SandPatchPlan.TexelsFrom(st, corner, out int size); for (int x = from.x; x < from.x + size; x++) for (int z = from.y; z < from.y + size; z++) { var w = new UnityEngine.Vector2(corner.x + (x + 0.5f) * SandPatchPlan.Texel, corner.y + (z + 0.5f) * SandPatchPlan.Texel); float press = SandPatchPlan.PrintPressed(w - st.at, st.way, st.left, out float rim); lost += st.amount * (rim * 0.35f - press) * SandPatchPlan.Texel * SandPatchPlan.Texel; } } return string.Format(inv, "{0} {1:0.0000000}", n, lost);`);
  const [prints, before] = was.split(' ').map(Number);
  await after(`walked back and forth over the patch: ${prints} prints, which pressed as before B224 would have made ${cm3(before)}; from before the walk`, walkFrom);
  await after('and from before the first handful', start);
  check(prints >= 20, `the walk laid ${prints} prints`);
  await ev(`${still} var q = ${P(heapAt)}; s.TestLook(() => q); return 1;`);
  await gameSeconds(0.5);
  await picture('3-after-the-walk');
  const { ours: all, renderGraph } = await editor.gameErrors();
  const ours = all.filter((m) => !/Pipeline: unhandled error serving/.test(m));
  check(ours.length === 0, `errors in the console since Play mode began: ${ours.length}${ours.length ? ` (${String(ours[0]).slice(0, 160)})` : ''} (the Editor's own render graph errors, B203: ${renderGraph})`);
} catch (e) {
  editor.fail(e);
  ok = false;
} finally {
  if (filming) await editor.evaluate('UnityEngine.Time.captureFramerate = 0; return 1;').catch(() => { });
  await editor.evaluate('if (SkyInScene.Handed.InScene != null) SkyInScene.Handed.InScene.driveSea = true; return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
if (filmTo) {
  const n = readdirSync(framesDir).filter((f) => f.endsWith('.jpg')).length;
  const out = path.resolve(filmTo, 'poured-castle-eyes.mp4');
  const made = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '30', '-i', `${framesDir}/f%05d.jpg`, '-vf', 'setpts=PTS/2,scale=640:-2', '-c:v', 'libx264', '-preset', 'slow', '-crf', '33', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', out], { stdio: 'inherit' });
  if (made.status === 0) rmSync(framesDir, { recursive: true, force: true });
  console.log(made.status === 0 ? `${out}: ${n} frames, four times as fast` : `ffmpeg failed; the frames are in ${framesDir}`);
}
console.log(ok ? 'poured castle: as meant' : 'poured castle: NOT as meant');
process.exit(ok ? 0 : 1);
