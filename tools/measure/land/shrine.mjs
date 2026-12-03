#!/usr/bin/env node
// The hill path walked in play (B81): Play mode in the open Editor, the player set down where the path leaves the village and walked along it by script (looking a few metres ahead along it, the walk key held) to the shrine at the top. Prints how long it took by the game clock, how far the feet went against the straight line, the steepest stretch the feet climbed or came down, how far they strayed from the path, and whether they got there; "shrine: as meant" or "shrine: NOT as meant".
import * as editor from '../../lib/editor.mjs';

const usage = `node tools/measure/land/shrine.mjs [--most <grade, default 0.75>] [--seconds <limit, default 240>] [--verbose]
    walks the home island's hill path from the village to the shrine and prints the numbers`;

const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? Number(args[i + 1]) : d; };
const most = flag('--most', 0.75);
const limit = flag('--seconds', 240);
const verbose = args.includes('--verbose');
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const pre = 'var s = Sailor.Mine; var plan = IslandPlan.Home(Islands.Instance.seed); var path = plan.path; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up;';
const ev = async (code) => {
  const said = editor.text(await editor.evaluate(`${pre} ${code}`));
  if (verbose) console.log(`    ${code.slice(0, 100).replace(/\s+/g, ' ')} => ${said}`);
  return said;
};

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };

try {
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && Sailor.Mine != null && Islands.Instance != null && Village.Instance != null' });
  await editor.evaluate('SkyInScene.Handed.InScene.SetHour(10f); return 1;');
  const plan = (await ev('return path == null ? "none" : string.Format(inv, "{0:0.00} {1:0.00} {2:0.00} {3:0.00} {4:0.00} {5:0.00} {6:0.0} {7:0.0}", path.points[0].x, path.points[0].z, path.top.x, path.top.y, path.top.z, plan.Height(path.Start), path.length, path.straight);'));
  if (plan === 'none') throw new Error('no hill path on the home island');
  const [sx, sz, tx, ty, tz, sy, length, straight] = plan.split(' ').map(Number);
  await ev(`var at = path.points[0]; at.y = ${sy}f + 0.05f; var to = path.points[4] - path.points[0]; s.Strand(at, UnityEngine.Mathf.Atan2(to.x, to.z) * UnityEngine.Mathf.Rad2Deg); s.TestMove(UnityEngine.Vector2.zero); return 1;`);
  await editor.until(`${pre} return Islands.Instance.Ready;`, { seconds: 120, what: 'the home island built' });
  await wait(1500);
  await ev('int along = 0; s.TestLook(() => path.Ahead(s.transform.position, 3f, ref along) + up * 1.4f); s.TestRun(false); s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;');

  const trail = [];
  const where = async () => (await ev('var p = s.transform.position; float off = path.From(new UnityEngine.Vector2(p.x, p.z)); return string.Format(inv, "{0:0.000} {1:0.000} {2:0.000} {3:0.000} {4:0.000} {5}", GameClock.Time, p.x, p.y, p.z, off, s.Swimming || s.InAir ? 1 : 0);')).split(' ').map(Number);
  const start = await where();
  trail.push(start);
  let reached = false, stuck = false, lastMoved = start[0];
  while (true) {
    await wait(200);
    const p = await where();
    const prev = trail[trail.length - 1];
    if (Math.hypot(p[1] - prev[1], p[3] - prev[3]) > 0.05) lastMoved = p[0];
    trail.push(p);
    if (Math.hypot(p[1] - tx, p[3] - tz) < 5.5) { reached = true; break; }
    if (p[0] - lastMoved > 8) { stuck = true; break; }
    if (p[0] - start[0] > limit) break;
  }
  await ev('s.TestMove(UnityEngine.Vector2.zero); s.TestLook(() => null); return 1;');

  let walked = 0, steepest = 0, steepAt = null, strayed = 0, aloft = 0, runFrom = trail[0];
  for (let i = 1; i < trail.length; i++) {
    const a = trail[i - 1], b = trail[i];
    walked += Math.hypot(b[1] - a[1], b[3] - a[3]);
    strayed = Math.max(strayed, b[4]);
    aloft += b[5];
    const run = Math.hypot(b[1] - runFrom[1], b[3] - runFrom[3]);
    if (run >= 0.6) {
      const grade = Math.abs(b[2] - runFrom[2]) / run;
      if (grade > steepest) { steepest = grade; steepAt = b; }
      runFrom = b;
    }
  }
  const end = trail[trail.length - 1];
  const seconds = end[0] - start[0];
  const line = Math.hypot(tx - start[1], tz - start[3]);
  console.log(`from ${start[1].toFixed(1)}, ${start[3].toFixed(1)} (${start[2].toFixed(1)} m up) to the shrine at ${tx.toFixed(1)}, ${tz.toFixed(1)} (${ty.toFixed(1)} m up)`);
  console.log(`the path as laid: ${length} m, the straight line ${straight} m (${(length / straight).toFixed(2)} times)`);
  console.log(`walked: ${walked.toFixed(0)} m in ${seconds.toFixed(0)} s of the game clock (${(walked / Math.max(seconds, 1e-3)).toFixed(2)} m/s), the straight line ${line.toFixed(0)} m (${(walked / line).toFixed(2)} times)`);
  console.log(`steepest stretch underfoot (over 0.6 m or more): ${steepest.toFixed(2)} (${(Math.atan(steepest) * 180 / Math.PI).toFixed(0)} degrees)${steepAt ? ` at ${steepAt[1].toFixed(1)}, ${steepAt[3].toFixed(1)}` : ''}; strayed at most ${strayed.toFixed(1)} m from the path's middle; ${aloft} of ${trail.length} looks in the air or the water`);
  check(reached, reached ? `reached the shrine (within 5.5 m of its middle, its levelled ground, ${end[2].toFixed(1)} m up)` : stuck ? `stuck at ${end[1].toFixed(1)}, ${end[3].toFixed(1)}` : `not there after ${limit} s`);
  check(steepest <= most, `never steeper than ${most}`);
  check(walked / line >= 1.5, 'it winds: at least 1.5 times the straight line');
  check(strayed < 3, 'stayed on the path');
  console.log(ok ? 'shrine: as meant' : 'shrine: NOT as meant');
  process.exit(ok ? 0 : 1);
} catch (e) { editor.fail(e); }
