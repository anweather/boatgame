#!/usr/bin/env node
// The ship's harpoon gun in play (B297): Play mode in the open Editor, the ship 400 m off the village at rest, the player taking the gun on her fore deck in the right hand (so a scripted look leaves the left open), standing to port of it with the log raft 35 m off her starboard bow; the player looks above the raft by the harpoon's fall and closes the other hand: the harpoon's flight, where it holds; then the player's look follows the raft (the gun turning with it), the ship is given 3 m/s ahead (kept each 2 s by the measure, the player's hands being on the gun) and the raft is towed on the line, her heel toward it and the line's pull each 2 s; the other hand closed again cuts the line, and the raft falls astern; held while empty, the gun is wound and loaded again. --film records it.
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/boats/harpoon.mjs [--tow 20] [--film <folder>]';
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : d; };
const tow = Number(flag('--tow', 20));
const film = flag('--film', null);
const pre = `var ship = OwnRafts.Instance.ship; var raft = UnityEngine.GameObject.Find("Log raft").GetComponent<Boat>(); var s = Sailor.Mine; var gun = ship.Harpoon; var inv = System.Globalization.CultureInfo.InvariantCulture;`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));

const state = () => ev(`var r = raft.transform.position - ship.transform.TransformPoint(gun.MuzzleLocal); float heel = UnityEngine.Mathf.Asin(UnityEngine.Mathf.Clamp(UnityEngine.Vector3.Dot(ship.transform.up, ship.transform.right), -1f, 1f)) * UnityEngine.Mathf.Rad2Deg;
  return string.Format(inv, "{0}|{1:0.0}|{2:0.00}|{3:0}|{4:0.00}|{5:0.00}|{6:0.0}|{7}", gun.Now, r.magnitude, -heel, gun.Gun.Pull, UnityEngine.Vector3.Dot(ship.Body.linearVelocity, ship.transform.forward), raft.Body.linearVelocity.magnitude, gun.Gun.Out, gun.Gun.Held != null ? "held" : "-");`);

const said = (r) => { const [now, apart, heel, pull, ahead, raftGoing, out, held] = r.split('|'); return { now, apart: +apart, heel: +heel, pull: +pull, ahead: +ahead, raftGoing: +raftGoing, out: +out, held }; };

let ok = true;
const fail = (why) => { ok = false; console.log(`NOT ${why}`); };
try {
  await take('harpoon.mjs');
  await editor.ready();
  if (await editor.playing()) await editor.stopPlay();
  await editor.evaluate(`if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().path != "${editor.scene}") UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${editor.scene}"); return 1;`);
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && OwnRafts.Instance != null && Islands.Instance.Ready && Sailor.Mine != null && UnityEngine.GameObject.Find("Log raft") != null' });
  await ev('var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false; SkyInScene.Handed.InScene.SetHour(10f); OwnRafts.Instance.LayShip(); return 1;');
  await editor.frames(60);
  await ev(`ship.row = 0f; ship.Afloat.MakeFast(null, 0f); raft.Afloat.MakeFast(null, 0f); var from = CastawayPlaces.CrossingFrom(Islands.Instance.seed); var to = CastawayPlaces.ForestOff(Islands.Instance.seed); var face = to - from; face.y = 0f;
    var at = new UnityEngine.Vector3(from.x, 0f, from.z) + face.normalized * 400f; var turn = UnityEngine.Quaternion.LookRotation(face);
    ship.Body.isKinematic = true; ship.Body.position = at; ship.Body.rotation = turn; ship.transform.SetPositionAndRotation(at, turn);
    var r = ship.transform.TransformPoint(new UnityEngine.Vector3(35f, 0f, 14f)); r.y = 0f; raft.Afloat.Stir(); raft.Body.isKinematic = true; raft.Body.position = r; raft.Body.rotation = turn; raft.transform.SetPositionAndRotation(r, turn);
    s.Board(ship, ship.transform.TransformPoint(BoatHarpoon.Swivel + new UnityEngine.Vector3(0f, 0f, -1.6f))); return 1;`);
  await editor.frames(10);
  await ev(`ship.Body.isKinematic = false; raft.Body.isKinematic = false; foreach (var b in new[] { ship, raft }) { b.Body.linearVelocity = UnityEngine.Vector3.zero; b.Body.angularVelocity = UnityEngine.Vector3.zero; } s.TestStand(BoatHarpoon.Swivel + new UnityEngine.Vector3(-1.0f, -1.1f, -1.3f)); return 1;`);
  await editor.seconds(3);
  await ev('s.TestLook(() => { float t = (raft.GetComponent<UnityEngine.Collider>().bounds.center - ship.transform.TransformPoint(gun.MuzzleLocal)).magnitude / HarpoonGun.Speed; return raft.GetComponent<UnityEngine.Collider>().bounds.center + UnityEngine.Vector3.up * (0.5f * Throwing.Gravity * t * t); }); return 1;');
  await editor.frames(5);
  const took = await ev('return s.TestGrab(1, Grip.HarpoonGun) ? "took" : "could not take";');
  await editor.seconds(1.5);
  await editor.frames(5);
  console.log(`the gun: ${took}, aimed ${await ev('return string.Format(inv, "{0:0} deg off her bow, {1:0} deg up", gun.Yaw, gun.Pitch);')}`);
  if (film) {
    mkdirSync(path.resolve(film), { recursive: true });
    await ev(`var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); fm.show = false; fm.Record(@"${path.resolve(film)}", ${tow + 22}f, 30f); return 1;`);
  }
  const before = said(await state());
  await ev('s.Scripted.hold = 2; return 1;');
  await editor.seconds(0.3);
  await ev('s.Scripted.hold = 3; return 1;');
  let flight = null;
  for (let k = 0; k < 40; k++) {
    await editor.frames(3);
    flight = said(await state());
    if (process.env.HARPOON_PATH) console.log(await ev('var h = gun.Gun.Harpoon.at; var r = raft.transform.position; return string.Format(inv, "harpoon ({0:0.0}, {1:0.0}, {2:0.0}) the raft ({3:0.0}, {4:0.0}, {5:0.0}) bounds y {6:0.00}..{7:0.00}, the gun at {8:0} deg {9:0} up", h.x, h.y, h.z, r.x, r.y, r.z, raft.GetComponent<UnityEngine.Collider>().bounds.min.y, raft.GetComponent<UnityEngine.Collider>().bounds.max.y, gun.Yaw, gun.Pitch);'));
    if (flight.now !== 'Flying') break;
  }
  console.log(`fired at the raft ${before.apart} m off: the harpoon ${flight.now === 'Holding' ? 'holds' : flight.now}, ${flight.held}, the line ${flight.out} m out`);
  if (flight.now !== 'Holding') fail('the harpoon did not hold in the raft');
  await editor.seconds(2);
  const ahead = 'ship.Body.linearVelocity = ship.transform.forward * 3f; return 1;';
  await ev('s.Scripted.look = () => raft.transform.position; return 1;');
  await ev(ahead);
  let most = { heel: 0, pull: 0, apart: 0 };
  for (let t = 2; t <= tow; t += 2) {
    await editor.seconds(2);
    const r = said(await state());
    await ev(ahead);
    most = { heel: Math.max(most.heel, r.heel), pull: Math.max(most.pull, r.pull), apart: Math.max(most.apart, r.apart) };
    console.log(`  ${t} s towing: ${r.now}, the raft ${r.apart} m off going ${r.raftGoing} m/s, the ship ${r.ahead} m/s ahead, heeled ${r.heel} deg toward the line, the line's pull ${r.pull} N`);
  }
  const towed = said(await state());
  console.log(`towed ${tow} s: the raft kept within ${most.apart} m (the line 60 m), going ${towed.raftGoing} m/s; the ship heeled at most ${most.heel} deg toward the line, the pull at most ${most.pull} N`);
  if (most.apart > 64) fail('the raft got further off than the line');
  if (towed.raftGoing < 0.3) fail('the raft was not towed');
  if (most.pull <= 0) fail('the line never pulled');
  await ev('s.Scripted.hold = 2; return 1;');
  await editor.seconds(0.3);
  await ev('s.Scripted.hold = 3; return 1;');
  await editor.seconds(1);
  const cut = said(await state());
  await editor.seconds(9);
  const after = said(await state());
  console.log(`cut: ${cut.now}, the pull ${cut.pull} N; 10 s after the raft is ${after.apart} m off, ${after.now === 'Loaded' ? 'the gun loaded again' : `the gun ${after.now}`}`);
  if (cut.now !== 'Empty' && cut.now !== 'Loaded') fail('the cut did not free the line');
  if (cut.pull !== 0 || after.pull !== 0) fail('the line pulled after the cut');
  if (after.apart <= towed.apart) fail('the raft did not fall astern once cut');
  await editor.seconds(2);
  const loaded = said(await state());
  console.log(`held 12 s after the cut: the gun ${loaded.now}`);
  if (loaded.now !== 'Loaded') fail('the gun was not loaded again while held');
  await ev('s.TestLetGo(); return 1;');
} catch (e) { ok = false; editor.fail(e); }
finally { await editor.stopPlay().catch(() => { }); }
console.log(`harpoon: ${ok ? 'ok' : 'NOT ok'}`);
process.exit(ok ? 0 : 1);
