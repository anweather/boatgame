#!/usr/bin/env node
// The pace on foot checked in play (B100): Play mode in the open Editor, on the home island. The speed on flat open ground and on the hill path's flat stretch in the village, against the walking pace (open ground as before, the path a little quicker), each over 4 m once 6 m under way, the open ground's run begun 4 m back from the fire's seats (T46: it began at the fire, still gathering pace when it met a hut's wall 10 m ahead); then the time from where the path leaves the village to the shrine's levelled ground by the path (looking a few metres ahead along it) and by the straight line (looking at the top), walking and running, empty-handed and carrying a spare torch from the rack by the fire (one a climb), as a table. Since B245 (the user: no slowing in grass, a climb at most about 5%) the slowest footing either way must be at least --least (0.95) of the walking pace, and flat open ground and the path within 2% of it. Ends "footing: as meant" or "footing: NOT as meant".
import * as editor from './lib/editor.mjs';

const usage = `node tools/footing.mjs [--least 0.95] [--seconds <limit a climb, default 300>] [--walk-only] [--verbose]
    flat speeds, then the climbs to the shrine by the path and straight up as a table, then each check`;

const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? Number(args[i + 1]) : d; };
const least = Number(flag('--least', 0.95));
const limit = flag('--seconds', 300);
const walkOnly = args.includes('--walk-only');
const verbose = args.includes('--verbose');
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const pre = `var s = Sailor.Mine; var plan = IslandPlan.Home(Islands.Instance.seed); var path = plan.path; var things = LooseThings.Instance; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up;
UnityEngine.Vector3 On(UnityEngine.Vector2 xz) => new UnityEngine.Vector3(xz.x, plan.Height(xz) + 0.05f, xz.y);
float Yaw(UnityEngine.Vector3 d) => UnityEngine.Mathf.Atan2(d.x, d.z) * UnityEngine.Mathf.Rad2Deg;`;
const ev = async (code) => {
  const said = editor.text(await editor.evaluate(`${pre} ${code}`));
  if (verbose) console.log(`    ${code.slice(0, 100).replace(/\s+/g, ' ')} => ${said}`);
  return said;
};

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };
const where = async () => (await ev('var p = s.transform.position; return string.Format(inv, "{0:0.000} {1:0.000} {2:0.000} {3:0.000} {4:0.000} {5}", GameClock.Time, p.x, p.y, p.z, s.Going, s.Laden[0] ? 1 : 0);')).split(' ').map(Number);

const UpToPace = 6, Clear = 4;

async function pace(placeAndWay, running, hands) {
  await ev(`${placeAndWay} s.Strand(at, Yaw(to)); var ahead = at + to.normalized * 60f + up * 1.6f; s.TestLook(() => ahead); s.TestHands(${hands}); s.TestRun(false); s.TestMove(UnityEngine.Vector2.zero); return 1;`);
  await wait(500);
  await ev(`s.TestRun(${running}); s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;`);
  const from = await where();
  const after = async (p0, metres) => {
    let p = p0;
    for (const end = Date.now() + 4000; Date.now() < end && Math.hypot(p[1] - p0[1], p[3] - p0[3]) < metres; ) {
      await wait(50);
      p = await where();
    }
    return p;
  };
  const a = await after(from, UpToPace);
  const b = await after(a, Clear);
  await ev('s.TestMove(UnityEngine.Vector2.zero); s.TestRun(false); return 1;');
  return { speed: Math.hypot(b[1] - a[1], b[3] - a[3]) / (b[0] - a[0]), going: b[4] };
}

async function climb(byPath, running, hands) {
  await ev(`var at = path.points[0]; at.y = plan.Height(path.Start) + 0.05f; var to = path.points[4] - path.points[0]; s.Strand(at, Yaw(to)); s.TestHands(${hands}); s.TestMove(UnityEngine.Vector2.zero); s.TestRun(false); return 1;`);
  await wait(800);
  const look = byPath ? 'int along = 0; s.TestLook(() => path.Ahead(s.transform.position, 3f, ref along) + up * 1.4f);' : 'var top = path.top + up * 1.4f; s.TestLook(() => top);';
  await ev(`${look} s.TestHands(${hands}); s.TestRun(${running}); s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;`);
  const top = (await ev('return string.Format(inv, "{0:0.000} {1:0.000}", path.top.x, path.top.z);')).split(' ').map(Number);
  const start = await where();
  let last = start, lastMoved = start[0], movedFrom = start, dropped = null, sidesteps = 0, aside = 0, walked = 0, slowest = 9, end = start, reached = false;
  while (true) {
    await wait(250);
    const p = await where();
    const step = Math.hypot(p[1] - last[1], p[3] - last[3]);
    walked += step;
    if (Math.hypot(p[1] - movedFrom[1], p[3] - movedFrom[3]) > 0.3) { lastMoved = p[0]; movedFrom = p; }
    if (p[5] === 0 && dropped === null && hands.startsWith('true')) dropped = p;
    if (!byPath && p[0] - lastMoved > 1.5 && p[0] >= aside) {
      sidesteps++;
      aside = p[0] + 2.5;
      await ev(`s.TestMove(new UnityEngine.Vector2(${sidesteps % 2 ? 1 : -1}f, 0.2f)); return 1;`);
      await wait(1000);
      await ev('s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;');
    }
    slowest = Math.min(slowest, p[4]);
    last = end = p;
    if (Math.hypot(p[1] - top[0], p[3] - top[1]) < 5.5) { reached = true; break; }
    if (p[0] - lastMoved > 8 || p[0] - start[0] > limit) break;
  }
  await ev(`s.TestMove(UnityEngine.Vector2.zero); s.TestRun(false); s.TestLook(() => null); s.TestHands(${hands}); return 1;`);
  return { seconds: end[0] - start[0], walked, reached, slowest, at: end, dropped, sidesteps };
}

let nextSpare = 52;
async function takeTorch() {
  const id = nextSpare++;
  const near = await ev(`var x = things.Find(${id}); if (x == null) return "none"; var p = x.transform.position; var to = p - Village.Instance.Hearth; to.y = 0f; to.Normalize(); var feet = On(new UnityEngine.Vector2(p.x - to.x * 0.7f, p.z - to.z * 0.7f)); var d = p - feet; d.y = 0f; s.Strand(feet, Yaw(d)); s.TestLook(() => things.Find(${id}).transform.position); return "near";`);
  if (near !== 'near') return false;
  await wait(900);
  await ev('s.TestHands(true, false); return 1;');
  await wait(900);
  return (await ev('return things.InHand(0) != null && s.Laden[0] ? "laden" : "empty";')) === 'laden';
}

try {
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sky.Instance != null && Sailor.Mine != null && Islands.Instance != null && Village.Instance != null && LooseThings.Instance != null' });
  await editor.evaluate('Sky.Instance.SetHour(10f); return 1;');
  if ((await ev('return path == null ? "none" : "path";')) !== 'path') throw new Error('no hill path on the home island');
  await ev('s.Strand(On(path.Start), 0f); s.TestMove(UnityEngine.Vector2.zero); return 1;');
  await editor.until(`${pre} return Islands.Instance.Ready && Torch.All.Count >= 6;`, { seconds: 120, what: 'the home island and the torches built' });
  await wait(1500);
  await editor.command('console clear');

  const landSpeed = Number(await ev('return s.landSpeed.ToString(inv);'));
  const runs = Number(await ev('return s.runs.ToString(inv);'));
  const openGround = 'const float RunUp = 4f; var at = path.points[0]; var side = path.Side(0); var aside = new UnityEngine.Vector2(at.x, at.z) - (path.Start - plan.village).normalized * 6f - side.normalized * RunUp; at = On(aside); var to = new UnityEngine.Vector3(side.x, 0f, side.y);';
  const flatPath = 'var at = On(path.Start); var to = path.points[6] - path.points[0]; to.y = 0f;';
  const flat = [];
  for (const [what, place] of [['open ground in the village', openGround], ['the path leaving the village', flatPath]])
    for (const running of [false, true]) {
      const p = await pace(place, running, 'false, false');
      flat.push({ what, running, ...p, share: p.speed / (landSpeed * (running ? runs : 1)) });
    }
  console.log('\n| flat ground | moving | m/s | of the walking or running pace | footing |');
  console.log('|---|---|---|---|---|');
  for (const f of flat) console.log(`| ${f.what} | ${f.running ? 'running' : 'walking'} | ${f.speed.toFixed(2)} | ${f.share.toFixed(3)} | ${f.going.toFixed(3)} |`);


  const rows = [];
  const kinds = walkOnly ? [[false, false]] : [[false, false], [true, false], [false, true], [true, true]];
  for (const [running, carrying] of kinds) {
    if (carrying && !(await takeTorch())) { check(false, 'a spare torch from the rack by the fire in hand for the climb'); continue; }
    const hands = carrying ? 'true, false' : 'false, false';
    const byPath = await climb(true, running, hands);
    if (carrying && !(await takeTorch())) { check(false, 'a spare torch from the rack by the fire in hand for the climb'); continue; }
    const straight = await climb(false, running, hands);
    const lost = [byPath.dropped, straight.dropped].find((d) => d);
    const still = !carrying ? '' : lost ? `dropped at ${lost[1].toFixed(1)}, ${lost[3].toFixed(1)}` : 'in hand';
    if (carrying) { await ev('s.TestHands(false, false); return 1;'); await wait(1200); }
    rows.push({ running, carrying, byPath, straight, still });
  }

  console.log('\n| to the shrine | by the path (s, m walked) | straight up (s, m walked) | the path quicker by | slowest footing by the path | slowest footing straight up | sidesteps round things straight up |');
  console.log('|---|---|---|---|---|---|---|');
  for (const r of rows) {
    const by = 1 - r.byPath.seconds / r.straight.seconds;
    console.log(`| ${r.running ? 'running' : 'walking'}, ${r.carrying ? `carrying a torch (${r.still})` : 'empty-handed'} | ${r.byPath.seconds.toFixed(1)}, ${r.byPath.walked.toFixed(0)}${r.byPath.reached ? '' : ' (not there)'} | ${r.straight.seconds.toFixed(1)}, ${r.straight.walked.toFixed(0)}${r.straight.reached ? '' : ` (not there: stopped at ${r.straight.at[1].toFixed(1)}, ${r.straight.at[3].toFixed(1)})`} | ${(by * 100).toFixed(0)}% | ${r.byPath.slowest.toFixed(3)} | ${r.straight.slowest.toFixed(3)} | ${r.straight.sidesteps} |`);
  }
  console.log('(seconds by the game clock, from where the path leaves the village to within 5.5 m of the shrine)\n');

  for (const f of flat) {
    if (f.what.startsWith('open')) check(Math.abs(f.share - 1) <= 0.02, `${f.what}, ${f.running ? 'running' : 'walking'}: ${f.share.toFixed(3)} of the pace (as before, within 2%)`);
    else check(Math.abs(f.share - 1) <= 0.02, `${f.what}, ${f.running ? 'running' : 'walking'}: ${f.share.toFixed(3)} of the pace (as open ground since B245, within 2%)`);
  }
  for (const r of rows) {
    const what = `${r.running ? 'running' : 'walking'}, ${r.carrying ? 'carrying' : 'empty-handed'}`;
    check(r.byPath.reached && r.straight.reached, `${what}: reached the shrine both ways`);
    check(Math.min(r.byPath.slowest, r.straight.slowest) >= least - 0.005, `${what}: the slowest footing ${r.byPath.slowest.toFixed(3)} by the path and ${r.straight.slowest.toFixed(3)} straight up, at least ${least} (B245: grass never slows, a climb at most 5%)`);
    if (r.carrying) check(r.still === 'in hand', `${what}: the torch still in hand after`);
  }
  const errs = (await editor.errors()).filter((e) => !/Starter Assets|RobotKit|^Failed to handle \/api\//.test(e));
  check(errs.length === 0, `errors in the console: ${errs.length}${errs.length ? ` (${String(errs[0]).slice(0, 160)})` : ''}`);
} catch (e) {
  console.error(e instanceof editor.EditorError ? e.message : e?.stack ?? String(e));
  ok = false;
} finally {
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
console.log(ok ? 'footing: as meant' : 'footing: NOT as meant');
process.exit(ok ? 0 : 1);
