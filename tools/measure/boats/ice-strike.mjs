#!/usr/bin/env node
// A boat striking the drifting ice before the ice wall (W05), in Play mode in the open Editor: the boat (the village canoe, or the raft) laid 20 m short of a solid piece of drifting ice (a floe or a bergy bit 6 to 16 m across, clear of the face; 40 m before W06, from where the canoe, her float to port, often veered past it) and driven at it at 3.5 m/s, rowing; where she stops against it, how fast she struck, the hole the strike put in her hull (Bilge.holed) and the hull holed when she has a hold (the raft is awash and is only stopped, as on a reef), whether what stopped her was the ice (IceWallDrawn.IsIce), with pictures from her deck before, at and after the strike. "ice struck: as meant" when she is stopped by the ice and holed.
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';
import fs from 'node:fs';
import path from 'node:path';

const usage = `node tools/measure/boats/ice-strike.mjs [--pictures <folder>] [--speed 3.5] [--x 0] [--off 600] [--hour 15.5] [--boat canoe|raft]`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const speed = Number(flag('--speed', 3.5)), x0 = Number(flag('--x', 0)), off = Number(flag('--off', 600)), hour = Number(flag('--hour', 15.5));
const pictures = flag('--pictures', null);
const canoe = flag('--boat', 'canoe') === 'canoe';

const pre = `var inv = System.Globalization.CultureInfo.InvariantCulture; Boat raft = null; ${canoe ? 'raft = Sailor.Mine.boat as Boat;' : 'foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft) raft = b;'} var drift = UnityEngine.Object.FindFirstObjectByType<IceDriftDrawn>();`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };
const shot = async (name) => { if (pictures) await editor.capture(path.resolve(pictures, `${name}.png`)); };

try {
  if (pictures) fs.mkdirSync(pictures, { recursive: true });
  await take('ice-strike.mjs');
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Islands.Instance != null && Islands.Instance.Ready' });
  await ev(`SkyInScene.Handed.InScene.SetHour(${hour}f); ${canoe ? 'var c = (Boat)CanoeYard.Instance.LaunchNow(); Sailor.Mine.Board(c);' : ''} return 1;`);
  await editor.seconds(1);
  const found = await ev(`var list = new System.Collections.Generic.List<IceDrift.Piece>(); int seed = FarFaces.Islands.Seed; double now = GameClock.World;
IceDrift.Near(seed, new UnityEngine.Vector2(${x0}f, IceWall.Line - ${off}f), now, 500f, null, list);
IceDrift.Piece best = default; float bestAway = 1e9f; bool any = false;
foreach (var p in list) { if (p.size < 6f || p.size > 16f || p.clear < 150f || (p.kind != IceDrift.Kind.Floe && p.kind != IceDrift.Kind.BergyBit)) continue;
  bool clearSouth = true; foreach (var q in list) { if (q.u == p.u && q.z == p.z) continue; float dx = World.Toward(p.x, q.x), dz = q.z - p.z; if (dz < 0f && dz > -60f && UnityEngine.Mathf.Abs(dx) < 0.5f * q.size + 8f) clearSouth = false; }
  float away = UnityEngine.Mathf.Abs(World.Toward(${x0}f, p.x)); if (clearSouth && away < bestAway) { best = p; bestAway = away; any = true; } }
if (!any) return "none";
float x = IceDrift.XAt(best.u, now); var at = new UnityEngine.Vector3(x, 0f, best.z - 0.5f * best.size - 20f);
var pos = raft.Afloat.Floating(SeaInScene.Handed, at); var rot = UnityEngine.Quaternion.LookRotation(UnityEngine.Vector3.forward);
raft.Body.position = pos; raft.transform.position = pos; raft.Body.rotation = rot; raft.transform.rotation = rot;
raft.Body.linearVelocity = UnityEngine.Vector3.zero; raft.Body.angularVelocity = UnityEngine.Vector3.zero; raft.Sail.set = 0f; raft.row = 0f; raft.steer = 0f;
if (Sailor.Mine.boat != raft) Sailor.Mine.Board(raft); Sailor.Mine.TestMove(UnityEngine.Vector2.zero);
return string.Format(inv, "{0} {1:0.0} {2:0.0} {3:0.0} {4}", best.kind, x, best.z, best.size, best.u.ToString("0.00", inv));`);
  if (found === 'none') throw new Error('no floe or bergy bit 6 to 16 m clear of the face near the place');
  const [kind, px, pz, size] = found.split(' ');
  console.log(`the ${canoe ? "canoe" : "raft"} laid 20 m short of a ${kind} ${size} m across at (${px}, ${pz})`);
  await editor.until(`${pre} return drift != null && drift.Solids > 0;`, { seconds: 120, every: 500, what: 'the drifting ice made solid near the raft' });
  await editor.seconds(2);
  await shot('ice-strike-1-before');
  await ev(`raft.Body.linearVelocity = raft.transform.forward * ${speed}f; raft.row = 1f; return 1;`);
  let struck = null, last = null, pictured = false;
  for (let i = 0; i < 80; i++) {
    await editor.seconds(0.25);
    last = (await ev(`var v = raft.Body.linearVelocity; v.y = 0f; var hit = UnityEngine.Physics.OverlapSphere(raft.transform.position + raft.transform.forward * 3f, 3f); bool ice = false; foreach (var c in hit) if (IceWallDrawn.IsIce(c)) ice = true;
return string.Format(inv, "{0:0.00} {1:0.00} {2:0.00} {3:0.00} {4}", v.magnitude, raft.Afloat.StruckBy, GameClock.Time - raft.Afloat.StruckAt, raft.Bilge.holed, ice ? 1 : 0);`)).split(' ').map(Number);
    const [v, by, since, holed, ice] = last;
    if (!pictured && ice) { await shot('ice-strike-2-at'); pictured = true; }
    if (since < 3 && by > 0 && !struck) struck = last;
    if (struck && since > 2.5) break;
  }
  await ev(`raft.row = 0f; return 1;`);
  await editor.seconds(1.5);
  await shot('ice-strike-3-after');
  const [v, by, since, holed, ice] = struck ?? last;
  check(Boolean(struck) && ice === 1, `she struck the ${kind} at ${by.toFixed(2)} m/s (${(by * 1.944).toFixed(1)} knots) and ${ice ? 'the ice' : 'nothing of the ice'} stopped her, ${v.toFixed(2)} m/s left`);
  const hold = Number(await ev(`return raft.Bilge.Hold.ToString(inv);`));
  if (hold > 0) check(holed > 0, `her hull holed: ${holed.toFixed(2)} L/s`);
  else console.log(`     she is awash (no hold), so she is stopped and not holed, as on a reef`);
  const errs = (await editor.gameErrors()).ours;
  check(errs.length === 0, `errors of ours in play: ${errs.length}${errs.length ? ' ' + errs.join('; ') : ''}`);
  await editor.stopPlay();
} catch (e) {
  editor.fail(e);
}
console.log(ok ? 'ice struck: as meant' : 'ice struck: NOT as meant');
process.exit(ok ? 0 : 1);
