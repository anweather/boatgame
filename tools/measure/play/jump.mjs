#!/usr/bin/env node
// Jumping between the dock and the boat, checked in play (B79): Play mode in the open Editor, begun aboard the raft off the village. The raft laid alongside the dock's head and tied: a jump from the raft's edge onto the dock and from the dock's edge onto the raft, each with empty hands and carrying (flax from the raft, the village's new mast from the dock), and again with the raft moving on waves; from the dock's head with no boat there, a jump's height and how far out it meets the water; in open water the dive off the raft as before. For each: where the feet came down, how high they rose, how far they went, and whether the player ever dived or had its feet inside the dock.
import * as editor from '../../lib/editor.mjs';

const usage = `node tools/measure/play/jump.mjs [--verbose]
    a table of the jumps and each check, then "jump: as meant" or "jump: NOT as meant"`;

const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const verbose = args.includes('--verbose');
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const pre = `var s = Sailor.Mine; var c = Castaway.Instance; var v = Village.Instance; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up;
var home = IslandPlan.Home(v.seed); var way = new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized; var side = new UnityEngine.Vector3(way.z, 0f, -way.x);
var raft = UnityEngine.GameObject.Find("Log raft").GetComponent<Boat>();
var face = v.DockHead + way * 1.3f; float half = HullShape.HalfWidth(raft.design, 0f);
float Yaw(UnityEngine.Vector3 d) => UnityEngine.Mathf.Atan2(d.x, d.z) * UnityEngine.Mathf.Rad2Deg;
UnityEngine.Vector3 Flat(UnityEngine.Vector3 x) { x.y = 0f; return x; }
Bollard Post() { Bollard post = null; foreach (var p in Bollard.All) if (p.above > 1f && (post == null || UnityEngine.Vector3.Dot(p.Top - v.DockHead, side) > 0f)) post = p; return post; }`;
const ev = async (code) => {
  const said = editor.text(await editor.evaluate(`${pre} ${code}`));
  if (verbose) console.log(`    ${code.slice(0, 100).replace(/\s+/g, ' ')} => ${said}`);
  return said;
};

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };

const alongside = 'var at = face + way * (half + 0.35f); at.y = 0.2f; c.Place(at, UnityEngine.Quaternion.LookRotation(side, up)); raft.Afloat.ShowTie(Post(), 3f);';
const offshore = 'var at = face + way * 40f; at.y = 0.2f; c.Place(at, UnityEngine.Quaternion.LookRotation(side, up)); raft.Afloat.ShowTie(null, 0f);';

async function geometry() {
  const g = (await ev('var p = face - way * 0.3f; var hits = UnityEngine.Physics.RaycastAll(p + up * 3f, UnityEngine.Vector3.down, 6f); float top = -100f; foreach (var h in hits) if (h.rigidbody == null && h.point.y > top) top = h.point.y; return string.Format(inv, "{0:0.000} {1:0.000} {2:0.000} {3:0.000} {4:0.000} {5:0.000} {6:0.000} {7:0.000}", face.x, face.z, way.x, way.z, side.x, side.z, top, half);')).split(' ').map(Number);
  return { face: [g[0], g[1]], way: [g[2], g[3]], side: [g[4], g[5]], boards: g[6], half: g[7] };
}

function trail(text) {
  return [...text.matchAll(/([\d.]+)s feet (-?[\d.]+) (-?[\d.]+) (-?[\d.]+), ground (-?[\d.]+), water (-?[\d.]+);/g)].map((m) => m.slice(1).map(Number)).map(([t, x, y, z, ground, water]) => ({ t, x, y, z, ground, water }));
}

function intoDock(frames, geo) {
  let worst = 0;
  for (const f of frames) {
    const dx = f.x - geo.face[0], dz = f.z - geo.face[1];
    const inward = -(dx * geo.way[0] + dz * geo.way[1]);
    const across = Math.abs(dx * geo.side[0] + dz * geo.side[1]);
    if (inward > 0.05 && inward < 2.55 && across < 3.45) worst = Math.max(worst, geo.boards - f.y);
  }
  return worst;
}

const rows = [];
async function jump(what, setUp, go, after = 2500) {
  let again = '';
  for (let n = 0; n < 3; n++) {
    await ev(`${setUp} return 1;`);
    await wait(1800);
    if (!/^raft/.test(what) || (await ev('return s.Aboard ? 1 : 0;')) === '1') break;
    again = `off the raft before the jump (${await ev('return GameClock.Time - s.Overboard < 3f ? "slid off" : s.Swimming ? "in the water" : "on the dock";')}), laid again`;
  }
  const before = (await ev('s.TestTrail = new System.Text.StringBuilder(); return s.JumpedFrom.ToString("F3") + "|" + s.Aboard;')).split('|');
  await ev(`${go} s.TestJump(); return 1;`);
  await wait(120);
  await ev('s.TestMove(UnityEngine.Vector2.zero); return 1;');
  let dived = false;
  const until = Date.now() + after;
  while (Date.now() < until) {
    if (await ev('return s.Diving ? 1 : 0;') === '1') dived = true;
    await wait(100);
  }
  const r = (await ev(`var p = s.transform.position; var on = s.Aboard ? (s.boat == raft ? "the raft" : s.boat.design.name) : s.Swimming ? "the water" : "the dock"; return string.Format(inv, "{0}|{1:0.000} {2:0.000} {3:0.000} {4:0.000} {5:0.000} {6:0.000} {7:0.000}|{8}", on, s.JumpedFrom.x, s.JumpedFrom.y, s.JumpedFrom.z, s.JumpTop, p.x, p.y, p.z, s.TestTrail.ToString());`)).split('|');
  await ev('s.TestTrail = null; return 1;');
  const [fx, fy, fz, top, px, py, pz] = r[1].split(' ').map(Number);
  const frames = trail(r[2]);
  const last = frames.at(-1) ?? { x: px, y: py, z: pz };
  const left = (await ev('return s.JumpedFrom.ToString("F3");')) !== before[0];
  return { what, again, left, wasAboard: before[1] === 'True', on: r[0], rose: top - fy, went: Math.hypot(last.x - fx, last.z - fz), from: [fx, fy, fz], landed: [px, py, pz], frames, dived: dived || /over the water/.test(r[2]), trailText: r[2] };
}

const onRaftEdge = `var toDock = raft.transform.InverseTransformDirection(-way); toDock.y = 0f; s.Board(raft, raft.transform.TransformPoint(toDock.normalized * 5f)); var look = face - way * 1.3f + up * 1.2f; s.TestLook(() => look);`;
const onDockEdge = `s.Strand(face - way * 0.35f + up * 0.02f, Yaw(way)); var look = raft.transform.position + up * 0.2f; s.TestLook(() => look);`;
const onDockEnd = `s.Strand(face - way * 0.35f + up * 0.02f, Yaw(way)); var look = face + way * 8f + up * 1.6f; s.TestLook(() => look);`;
const forward = 's.TestMove(new UnityEngine.Vector2(0f, 1f));';

async function waves(on) {
  if (on) await ev('SkyInScene.Handed.InScene.driveSea = false; var w = SeaInScene.Handed.InScene.weather; w.windStrength = 4f; w.swellHeight = 0.6f; w.swellLength = 30f; w.swellToward = new UnityEngine.Vector2(way.x, way.z); SeaInScene.Handed.InScene.weather = w; return 1;');
  else await ev('SkyInScene.Handed.InScene.driveSea = true; return 1;');
}

async function heave() {
  const ys = [];
  let most = 0;
  for (let i = 0; i < 12; i++) {
    const [y, tilt] = (await ev('return string.Format(inv, "{0:0.000} {1:0.0}", raft.transform.position.y, UnityEngine.Vector3.Angle(raft.transform.up, up));')).split(' ').map(Number);
    ys.push(y);
    most = Math.max(most, tilt);
    await wait(250);
  }
  return { heave: Math.max(...ys) - Math.min(...ys), tilt: most };
}

async function giveFlax() {
  return ev('var x = LooseThings.Instance.MakeBundle(190, s.transform.position + up, UnityEngine.Quaternion.identity); LooseThings.Instance.TakeLocally(x, 0); s.TestHands(true, false); return LooseThings.Instance.InHand(0) != null ? "in hand" : "not";');
}

async function takeMast() {
  await ev('var m = VillageMast.Instance; var p = m.transform.position; var to = Flat(p - v.DockHead).normalized; var at = p - to * 1.2f; at.y = UnityEngine.Mathf.Max(at.y, 0f); s.Strand(new UnityEngine.Vector3(at.x, 3f, at.z), Yaw(to)); return 1;');
  await wait(1200);
  await ev('var m = VillageMast.Instance; s.TestLook(() => m.transform.position); return 1;');
  await wait(600);
  await ev('s.TestClose(true); return 1;');
  await wait(800);
  return Number(await ev('return s.Carrying;'));
}

try {
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null && Castaway.Instance != null && Village.Instance != null && Sailor.Mine != null' });
  await editor.evaluate('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the start ready' });
  await editor.evaluate('Castaway.Instance.SkipToVillage(); return 1;');
  await editor.until('return Islands.Instance.Ready && Sailor.Mine.Aboard;', { seconds: 120, what: 'aboard at the village' });
  await editor.command('console clear');
  await editor.evaluate('SkyInScene.Handed.InScene.SetHour(10f); return 1;');
  await ev(`${alongside} return 1;`);
  await wait(3000);
  const geo = await geometry();
  console.log(`the dock's boards at ${geo.boards.toFixed(2)} m, the raft ${(geo.half * 2).toFixed(2)} m across, laid alongside the head's seaward side`);

  rows.push(await jump('raft to dock', `${alongside} ${onRaftEdge}`, ''));
  rows.push(await jump('dock to raft', `${alongside} ${onDockEdge}`, forward));
  rows.push(await jump('raft to dock, walking at it', `${alongside} ${onRaftEdge}`, forward));
  rows.push(await jump('dock, a standing jump along it', `${alongside} s.Strand(face - way * 0.6f + up * 0.02f, Yaw(side)); var look = face - way * 0.6f + side * 8f + up * 1.6f; s.TestLook(() => look);`, ''));

  const flax = await giveFlaxAboard();
  rows.push(await jump('raft to dock, flax in hand', `${alongside} ${onRaftEdge} s.TestHands(true, false);`, ''));
  rows.at(-1).note = `flax ${flax}, after: ${await ev('return LooseThings.Instance.InHand(0) != null ? "in hand" : "not in hand";')}`;
  await ev('s.TestHands(false, false); return 1;');
  await wait(600);

  await ev(`${alongside} ${onRaftEdge} return 1;`);
  await wait(1800);
  await ev('s.TestRun(true); s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;');
  let ranDived = false;
  for (let i = 0; i < 15; i++) { if (await ev('return s.Diving ? 1 : 0;') === '1') ranDived = true; await wait(100); }
  await ev('s.TestRun(false); s.TestMove(UnityEngine.Vector2.zero); return 1;');
  await wait(1200);
  const ran = await ev('return s.Aboard ? "aboard" : s.Swimming ? "in the water" : "on the dock";');
  check(!ranDived && ran !== 'in the water', `running at the dock's side from the raft's edge for 1.5 s, no jump: ${ranDived ? 'dived' : 'no dive'}, ${ran}`);

  const mast = await takeMast();
  rows.push(await jump('dock to raft, the mast in hand', `${alongside} ${onDockEdge.replace('s.TestLook(', 's.TestLookAndHold(')}`, forward));
  rows.at(-1).note = `carrying ${mast === 2 ? 'the mast' : `(${mast})`} before; after: carrying ${await ev('return s.Carrying;')}, the mast ${await ev('var m = VillageMast.Instance; return m.State == 0 ? "lying" : m.Used ? "stepped" : "held";')}`;
  await ev('s.TestLook(() => null); return 1;');

  await waves(true);
  await ev(`${alongside} return 1;`);
  await wait(4000);
  const moved = await heave();
  console.log(`waves: the raft rising and falling ${moved.heave.toFixed(2)} m over 3 s, tipped to ${moved.tilt.toFixed(0)} degrees`);
  for (let n = 0; n < 5; n++) {
    rows.push(await jump(`raft to dock, waves ${n + 1}`, `${alongside} ${onRaftEdge}`, ''));
    rows.push(await jump(`dock to raft, waves ${n + 1}`, `${alongside} ${onDockEdge}`, forward));
    await wait(700 + n * 450);
  }
  await waves(false);

  await ev(`${offshore} return 1;`);
  await wait(1500);
  rows.push(await jump('dock end, no boat', onDockEnd, forward, 3000));

  await ev(`${offshore} return 1;`);
  await wait(2500);
  const dive = await jump('raft in open water, walking at the edge', `var toSea = raft.transform.InverseTransformDirection(way); toSea.y = 0f; s.Board(raft, raft.transform.TransformPoint(toSea.normalized * 5f)); var look = raft.transform.position + way * 10f; s.TestLook(() => look);`, forward, 3000);
  rows.push(dive);

  console.log('\n| jump | left from, under the boards (m) | came down on | rose (m) | went (m) | dived | feet inside the dock (m) | |');
  console.log('|---|---|---|---|---|---|---|---|');
  for (const r of rows) console.log(`| ${r.what} | ${r === dive ? '-' : (geo.boards - r.from[1]).toFixed(2)} | ${r.on} | ${r === dive ? '-' : r.rose.toFixed(2)} | ${r === dive ? '-' : r.went.toFixed(2)} | ${r.dived ? 'yes' : 'no'} | ${intoDock(r.frames, geo).toFixed(2)} | ${[r.note, r.again, /^raft/.test(r.what) && !r.wasAboard ? 'NOT aboard before the jump' : ''].filter(Boolean).join('; ')} |`);
  console.log('(feet from where they left; "went" is to where they came down, or met the water)\n');

  for (const r of rows.filter((x) => x !== dive)) {
    const want = /to dock|standing/.test(r.what) ? 'the dock' : /to raft/.test(r.what) ? 'the raft' : 'the water';
    check(r.left && (!/^raft/.test(r.what) || r.wasAboard) && r.on === want && !r.dived && intoDock(r.frames, geo) < 0.05, `${r.what}: ${r.left ? '' : 'NO JUMP (off before it), '}came down on ${r.on} (meant ${want}), no dive, feet never inside the dock`);
  }
  const end = rows.find((r) => r.what === 'dock end, no boat');
  check(end.rose > 0.8 && end.went > 2, `from the dock's end with no boat: rose ${end.rose.toFixed(2)} m, met the water ${end.went.toFixed(2)} m out`);
  check(dive.dived && dive.on === 'the water', `open water: a dive off the raft as before (dived ${dive.dived}, in ${dive.on})`);

  const errs = (await editor.errors()).filter((e) => !/Starter Assets|RobotKit|^Failed to handle \/api\//.test(e));
  check(errs.length === 0, `errors in the console: ${errs.length}${errs.length ? ` (${errs[0].slice(0, 160)})` : ''}`);
} catch (e) {
  editor.fail(e);
  ok = false;
} finally {
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
console.log(ok ? 'jump: as meant' : 'jump: NOT as meant');
process.exit(ok ? 0 : 1);

async function giveFlaxAboard() {
  await ev(`${alongside} ${onRaftEdge} return 1;`);
  await wait(800);
  return giveFlax();
}
