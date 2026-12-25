#!/usr/bin/env node
// Taking both oars from one rowing place (B318, the user: "it's hard to grab them both"): Play mode in the open Editor, aboard the raft off the village, a gamepad made by the Input System. Each time the player stands 1.2 m aft of the oars facing forward, looks at the rowing place and pulls one trigger: both hands must close on the oars (the left on the port, the right on the starboard) in that one deed, the stick forward rows (both oars pulling), and letting the trigger go leaves them. Beside it the old way, an oar at a time: look at the port oar and pull the left trigger, then the starboard oar and the right. Prints the looks and the frames each way took from the first look to rowing, and the times the rowing place worked; --times n (10), --film <folder> films the first time from one's own eyes.
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';

const usage = `node tools/measure/boats/rowing-place.mjs [--times 10] [--old] [--film <folder>]
    a line a time: the looks, the seconds from the first look to rowing, both oars held and pulling, let go;
    then "rowing place: n of n" (exit 1 under all); --old also times the old way, an oar at a time`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const option = (n, d) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : d; };
const times = Number(option('--times', 10));
const film = option('--film', null);

const pre = `var s = Sailor.Mine; var b = s.boat; var inv = System.Globalization.CultureInfo.InvariantCulture;
void Free() { var si = s.Scripted; si.hold = 0; si.look = null; si.grip = null; si.move = UnityEngine.Vector2.zero; }
UnityEngine.InputSystem.Gamepad Pad() { foreach (var d in UnityEngine.InputSystem.InputSystem.devices) if (d.name.StartsWith("RowPad")) return (UnityEngine.InputSystem.Gamepad)d; return null; }`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));

async function pad(fields) {
  await ev(`UnityEngine.InputSystem.InputSystem.QueueStateEvent(Pad(), new UnityEngine.InputSystem.LowLevel.GamepadState { ${fields} }); return 1;`);
}

const frame = async () => Number(await ev('return GameClock.Frame;'));

async function standAft() {
  await pad('');
  await editor.frames(3);
  await ev(`s.TestLetGo(); Free(); var z = b.Rowing.OarOn(-1).transform.parent.localPosition.z; s.TestStand(new UnityEngine.Vector3(0f, 0f, z - 1.2f)); typeof(Sailor).GetField("yaw", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).SetValue(s, 0f); typeof(Sailor).GetField("pitch", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).SetValue(s, 0f); return 1;`);
  await editor.seconds(1);
}

async function lookAt(what) {
  await ev(`var h = ${what}; s.TestLook(() => h.transform.position); return 1;`);
  await editor.frames(4);
  await ev('Free(); return 1;');
  await editor.frames(2);
  return ev('return s.LookingAt != null ? s.LookingAt.Label : "nothing";');
}

const held = () => ev('return (s.Holding[0] != null ? s.Holding[0].Label : "-") + "/" + (s.Holding[1] != null ? s.Holding[1].Label : "-");');

async function rowsFor(seconds) {
  await pad('leftTrigger = 1f, leftStick = new UnityEngine.Vector2(0f, 1f)');
  await editor.seconds(seconds);
  return ev('return string.Format(inv, "{0:0.00}/{1:0.00}", b.Oars.port, b.Oars.starboard);');
}

let ok = 0;
const tookNew = [], tookOld = [];
try {
  await editor.ready();
  await editor.stopPlay().catch(() => { });
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sailor.Mine != null && Sailor.Mine.boat != null && Islands.Instance != null && Islands.Instance.Ready' });
  await ev(`var p = UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Gamepad>("RowPad"); ${editor.padsAside('p')} return 1;`);
  await editor.seconds(1);
  for (let t = 1; t <= times; t++) {
    await standAft();
    if (film && t === 1) {
      mkdirSync(path.resolve(film), { recursive: true });
      await ev(`var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); fm.show = false; fm.Record(@"${path.resolve(film)}", 9f, 30f); return 1;`);
    }
    const from = await frame();
    const seen = await lookAt('b.Rowing.Place');
    await pad('leftTrigger = 1f');
    let hands = '-/-';
    for (let k = 0; k < 30 && !/oar\/.*oar/.test(hands); k++) { await editor.frames(1); hands = await held(); }
    const rowing = await frame();
    const pulling = await rowsFor(3);
    const still = await held();
    await pad('');
    await editor.seconds(1);
    const after = await held();
    const good = seen === 'rowing place' && hands === 'port oar/starboard oar' && still === hands && /^1\.00\/1\.00$/.test(pulling) && after === '-/-';
    if (good) ok++;
    tookNew.push(rowing - from);
    console.log(`${good ? 'ok  ' : 'NOT '} ${t}: 1 look (at the ${seen}) and the left trigger: hands ${hands}, ${rowing - from} frames of the game from the look; stick forward 3 s: oars ${pulling}, hands ${still}; trigger let go: hands ${after}`);
  }
  if (args.includes('--old')) {
    for (let t = 1; t <= Math.min(times, 3); t++) {
      await standAft();
      const from = await frame();
      await ev('var h = b.Rowing.OarOn(-1); s.TestLookAndHold(() => h.transform.position); return 1;');
      let hands = '-/-';
      for (let k = 0; k < 60 && !/^port oar/.test(hands); k++) { await editor.frames(1); hands = await held(); }
      await ev('var h = b.Rowing.OarOn(1); s.TestLookAndHold(() => h.transform.position); return 1;');
      for (let k = 0; k < 60 && !/oar\/.*oar/.test(hands); k++) { await editor.frames(1); hands = await held(); }
      const rowing = await frame();
      tookOld.push(rowing - from);
      console.log(`old ${t}: 2 looks (the port oar, then the starboard) each with a hand closed: hands ${hands}, ${rowing - from} frames of the game from the first look`);
    }
    await ev('s.TestLetGo(); Free(); return 1;');
  }
  await pad('');
  await ev(`s.TestLetGo(); var p = Pad(); if (p != null) UnityEngine.InputSystem.InputSystem.RemoveDevice(p); ${editor.padsBack} return 1;`);
} catch (e) {
  console.log(`failed: ${e.message}`);
} finally {
  await editor.stopPlay().catch(() => { });
}
const mean = (a) => (a.length ? a.reduce((x, y) => x + y, 0) / a.length : NaN);
if (tookOld.length) console.log(`from the first look to rowing (the tool's own frames between its asks included): the rowing place ${mean(tookNew).toFixed(0)} frames with 1 look and 1 hand; an oar at a time ${mean(tookOld).toFixed(0)} frames with 2 looks and 2 hands`);
console.log(`rowing place: ${ok} of ${times}`);
process.exit(ok === times ? 0 : 1);
