#!/usr/bin/env node
// Washing up checked in play (B11): Play mode in the open Editor, the game begun and the raft jumped to the open sea, the whole game 8 times as fast; a swimmer kept 20 m from the raft for five minutes, one hanging on to its side, one standing in the village's shallows and one swimming in its lagoon, the raft far off, for two minutes each: none should be lost; then one put 300 m from the raft: when it was lost, where it came to, and the hour.
import * as editor from './lib/editor.mjs';

const usage = `node tools/washup.mjs [--times 8] [--near 300] [--each 120]
    each case's most seconds adrift and whether it washed up, in game seconds; then the swimmer 300 m off`;

const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? Number(args[i + 1]) : d; };
const times = flag('--times', 8);
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const raft = 'Boat raft = null; foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.design.awash && !b.Stowed) raft = b; var up = UnityEngine.Vector3.up; var s = Sailor.Mine; var w = WashUp.Instance;';
const state = `${raft} var p = s.transform.position; var d = raft.transform.position - p; d.y = 0f;
return string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:0.0}|{1:0.0}|{2}|{3}|{4:0.0}|{5}", GameClock.Time, w.Adrift, w.Times, w.Washing ? 1 : 0, d.magnitude, s.Aboard ? "aboard" : s.HangingOn != null ? "hanging on" : s.Swimming ? "swimming" : "standing");`;

async function read() {
  const [t, adrift, washed, washing, apart, how] = editor.text(await editor.evaluate(state)).split('|');
  return { t: Number(t), adrift: Number(adrift), washed: Number(washed), washing: washing === '1', apart: Number(apart), how };
}

async function hold(name, setUp, seconds, keep = '') {
  await editor.evaluate('Castaway.Instance.SkipToSea(); return 1;');
  await editor.evaluate(`${raft} raft.row = raft.steer = 0f; s.TestTake(null, UnityEngine.Vector2.zero); s.TestRun(false); s.TestLook(() => null); s.TestMove(UnityEngine.Vector2.zero); return 1;`);
  await wait(800);
  await editor.evaluate(`${raft} ${setUp} return 1;`);
  const first = await read();
  let most = 0;
  let last = first;
  const hows = new Set();
  while (last.t - first.t < seconds) {
    await wait(700);
    if (keep) await editor.evaluate(`${raft} ${keep} return 1;`);
    last = await read();
    most = Math.max(most, last.adrift);
    hows.add(last.how);
  }
  const washed = last.washed > first.washed || last.washing;
  console.log(`${name}: ${Math.round(last.t - first.t)} s; most adrift ${most.toFixed(1)} s; ${washed ? 'WASHED UP' : 'not washed up'}; ${[...hows].join(', ')}; ${last.apart.toFixed(0)} m from the raft at the end`);
  return !washed;
}

async function far() {
  await editor.evaluate('Castaway.Instance.SkipToSea(); return 1;');
  await editor.evaluate(`${raft} raft.row = raft.steer = 0f; s.TestTake(null, UnityEngine.Vector2.zero); s.TestLook(() => null); s.TestMove(UnityEngine.Vector2.zero); return 1;`);
  await wait(800);
  await editor.evaluate(`${raft} s.Strand(raft.transform.position + raft.transform.right * 300f - up * 1.5f, s.Yaw); return 1;`);
  const first = await read();
  let last = first;
  while (last.washed === first.washed && last.t - first.t < 240) { await wait(700); last = await read(); }
  while (last.washing) { await wait(500); last = await read(); }
  await editor.evaluate('return 1;');
  const said = editor.text(await editor.evaluate(`${raft} var lost = w.LostAt - w.CameTo; lost.y = 0f; var feet = s.transform.position; var hit = UnityEngine.Physics.Raycast(feet + up * 3f, UnityEngine.Vector3.down, out var g, 10f);
return string.Format(System.Globalization.CultureInfo.InvariantCulture, "lost {0:0.0} s after going over; came to at ({1:0.0}, {2:0.0}), {3:0} m from where lost, on the {4} island ({5}); the feet {6:0.00} m above the sea, {7}; the ground under them {8}; the hour {9}; the raft still {10:0} m from where the swimmer was lost",
w.LostAtTime - ${first.t}f, w.CameTo.x, w.CameTo.z, lost.magnitude, w.CameOn != null ? w.CameOn.kind.ToString() : "no", w.CameOn == IslandPlan.Home(1) ? "the village's" : "another", feet.y - Sea.Instance.HeightAt(feet), s.Swimming ? "swimming" : "standing", hit ? string.Format("{0:0.00} m below the feet", feet.y - g.point.y) : "none", w.HourMoved ? "moved on" : "not moved", (new UnityEngine.Vector2(raft.transform.position.x, raft.transform.position.z) - new UnityEngine.Vector2(w.LostAt.x, w.LostAt.z)).magnitude);`));
  const washed = last.washed > first.washed;
  console.log(`300 m from the raft: ${washed ? said : `never washed up in ${Math.round(last.t - first.t)} s (adrift ${last.adrift} s)`}`);
  return washed;
}

let ok = true;
try {
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sky.Instance != null && UnityEngine.Camera.main != null && Castaway.Instance != null && WashUp.Instance != null' });
  await editor.evaluate('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the start ready on the beach' });
  await editor.evaluate(`GameClock.SetMultiplier(${times}f); return 1;`);
  const shallows = `var home = IslandPlan.Home(1); var way = home.villageWay; var at = home.dockFrom; for (float r = 0f; r < 300f; r += 0.5f) { var q = home.dockFrom + way * r + new UnityEngine.Vector2(way.y, -way.x) * 30f; float h = home.Height(q); if (h < -0.6f && h > -1.0f) { at = q; break; } }`;
  ok = await hold('20 m from the raft', 's.Strand(raft.transform.position + raft.transform.right * 20f - up * 1.5f, s.Yaw);', flag('--near', 300),
    'var off = s.transform.position - raft.transform.position; off.y = 0f; if (off.magnitude > 22f) s.Strand(raft.transform.position + off.normalized * 20f - up * 1.5f, s.Yaw);') && ok;
  ok = await hold('hanging on to the raft', 's.Strand(raft.transform.position + raft.transform.right * 2.5f - up * 1.5f, s.Yaw); s.TestHang(false);', flag('--each', 120)) && ok;
  ok = await hold('standing in the village\'s shallows, the raft far off', `${shallows} s.Strand(new UnityEngine.Vector3(at.x, home.Height(at), at.y), s.Yaw);`, flag('--each', 120)) && ok;
  ok = await hold('swimming in the village\'s lagoon, the raft far off', 'var home = IslandPlan.Home(1); var q = home.DockHead + home.villageWay * 25f; s.Strand(new UnityEngine.Vector3(q.x, -1.5f, q.y), s.Yaw);', flag('--each', 120)) && ok;
  ok = await far() && ok;
} catch (e) {
  editor.fail(e);
  ok = false;
} finally {
  await editor.evaluate('GameClock.SetMultiplier(1f); return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
console.log(ok ? 'washing up: as meant' : 'washing up: NOT as meant');
process.exit(ok ? 0 : 1);
