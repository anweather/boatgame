#!/usr/bin/env node
// The ship's levels walked by the player (B261), in the open Editor's Play mode: the ship laid at her mooring and cast off, her sails set and held 100 degrees off the wind in a 1 m swell, the player walks from the rowers' place on the lower deck up the hatch, aft up a stair to the wheel, forward up a stair to the fore deck, to the bow, back down and into the cabin, each step read back: on a deck or a stair (ShipWalk.SurfaceAt) and still aboard. Prints a line a leg and "the walk: every step on a deck" or the steps that were not; --film <folder> films it from one's own eyes (FrameMeter.Record, an MP4 by ffmpeg), and a picture from the crow's nest (stood there: the rope ladders are not yet climbed).
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';
import { encode } from '../../lib/guard.mjs';

const usage = 'node tools/measure/boats/ship-walk.mjs [--film <folder>]';
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const filmAt = args.includes('--film') ? path.resolve(args[args.indexOf('--film') + 1]) : null;
const pre = 'var inv = System.Globalization.CultureInfo.InvariantCulture; var o = OwnRafts.Instance; var sh = o.ship; var s = Sailor.Mine;';
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));
const v = (p) => `new UnityEngine.Vector3(${p.map((x) => `${x}f`).join(', ')})`;

const legs = [
  ['beside the main mast', 'new UnityEngine.Vector3(1.2f, ShipPlan.LowerDeck, ShipPlan.RowingPlaces[0].z)'],
  ["to the hatch's foot", 'new UnityEngine.Vector3(0f, ShipPlan.LowerDeck, ShipPlan.Hatch.foot.z + 0.3f)'],
  ['up the hatch', 'new UnityEngine.Vector3(0f, ShipPlan.MainDeck, ShipPlan.Hatch.head.z - 0.4f)'],
  ["to the wheel deck's stair", 'new UnityEngine.Vector3(ShipPlan.WheelStairOut, ShipPlan.MainDeck, ShipPlan.Break + 3.8f)'],
  ['up to the wheel deck', 'new UnityEngine.Vector3(ShipPlan.WheelStairOut, ShipPlan.WheelDeck, ShipPlan.Break - 0.5f)'],
  ['to the wheel', 'ShipPlan.Helm'],
  ['back to the stair', 'new UnityEngine.Vector3(ShipPlan.WheelStairOut, ShipPlan.WheelDeck, ShipPlan.Break - 0.3f)'],
  ['down to the main deck', 'new UnityEngine.Vector3(ShipPlan.WheelStairOut, ShipPlan.MainDeck, ShipPlan.Break + 3.9f)'],
  ['forward past the masts', 'new UnityEngine.Vector3(1.85f, ShipPlan.MainDeck, ShipPlan.Forecastle - 3.05f)'],
  ['up to the fore deck', 'new UnityEngine.Vector3(1.85f, ShipPlan.ForeDeck, ShipPlan.Forecastle + 0.5f)'],
  ['to the bow', 'new UnityEngine.Vector3(0f, ShipPlan.ForeDeck, ShipPlan.ForeDeckEnd - 0.8f)'],
  ['back to the stair', 'new UnityEngine.Vector3(1.85f, ShipPlan.ForeDeck, ShipPlan.Forecastle + 0.3f)'],
  ['down to the main deck', 'new UnityEngine.Vector3(1.85f, ShipPlan.MainDeck, ShipPlan.Forecastle - 3.15f)'],
  ["to the cabin's door", 'new UnityEngine.Vector3(0f, ShipPlan.MainDeck, ShipPlan.Forecastle - 0.6f)'],
  ['into the cabin', 'new UnityEngine.Vector3(0f, ShipPlan.MainDeck, ShipPlan.Forecastle + 1.2f)'],
];

let bad = 0, steps = 0, missed = 0;
try {
  await take('ship-walk.mjs');
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sailor.Mine != null && OwnRafts.Instance != null && Village.Instance != null' });
  console.log(await ev('o.LayShip(); sh.Afloat.MakeFast(null, 0f); s.Board(sh); sh.SetSails(1f); var sky = SkyInScene.Handed.InScene; sky.driveSea = false; var w = SeaInScene.Handed.InScene.weather; w.swellHeight = 1f; w.swellLength = 120f; SeaInScene.Handed.InScene.weather = w; var ap = sh.gameObject.AddComponent<Autopilot>(); ap.offWind = 100f; s.TestStand(ShipPlan.RowingPlaces[0]); return "aboard at " + s.transform.localPosition.ToString("0.00");'));
  await editor.seconds(20);
  if (filmAt) {
    mkdirSync(filmAt, { recursive: true });
    await ev(`var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); fm.show = false; var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.show = false; fm.Record(@"${path.join(filmAt, 'frames')}", 100f, 15f); return 1;`);
  }
  for (const [name, to] of legs) {
    let got = null;
    for (let i = 0; i < 120; i++) {
      const r = await ev(`var to = ${to}; var f = s.transform.localPosition; var way = new UnityEngine.Vector3(to.x - f.x, 0f, to.z - f.z); if (way.sqrMagnitude > 0.01f) { var ahead = f + way.normalized * 6f + UnityEngine.Vector3.up * (1.45f + (to.y - f.y) * 0.5f); s.TestLook(() => sh.transform.TransformPoint(ahead)); } var flat = new UnityEngine.Vector2(to.x - f.x, to.z - f.z).magnitude; bool on = s.boat == sh && ShipWalk.SurfaceAt(f + UnityEngine.Vector3.up * 0.01f, out float y) && UnityEngine.Mathf.Abs(y - f.y) < 0.05f; s.TestMove(flat < 0.3f ? UnityEngine.Vector2.zero : new UnityEngine.Vector2(0f, flat < 1f ? 0.5f : 1f)); return string.Format(inv, "{0:0.00}|{1}|{2:0.00}|{3:0.00}|{4:0.00}|{5}", flat, on ? "on" : "OFF", f.x, f.y, f.z, s.boat == sh ? "aboard" : "not aboard");`);
      const [flat, on, x, y, z, aboard] = r.split('|');
      steps++;
      if (on !== 'on') { bad++; console.log(`  NOT on a deck at (${x}, ${y}, ${z}), ${aboard}`); }
      got = { flat: Number(flat), x, y, z };
      if (Number(flat) < 0.3) break;
    }
    console.log(`${got.flat < 0.35 ? 'ok  ' : 'NOT '} ${name}: at (${got.x}, ${got.y}, ${got.z}), ${got.flat.toFixed(2)} m from the mark`);
    if (got.flat >= 0.35) missed++;
  }
  await ev('s.TestMove(UnityEngine.Vector2.zero); return 1;');
  if (filmAt) {
    await editor.until('return !UnityEngine.Object.FindFirstObjectByType<FrameMeter>().IsRecording;', { seconds: 400 }).catch(() => { });
    const mp4 = encode(path.join(filmAt, 'frames'), path.join(filmAt, 'ship-walk.mp4'), 15);
    console.log(`the film: ${mp4}`);
    await ev(`s.TestStand(new UnityEngine.Vector3(0.6f, ShipPlan.NestFloor, ShipPlan.MainMast.z)); s.TestLook(() => sh.transform.TransformPoint(new UnityEngine.Vector3(0f, ShipPlan.NestFloor - 4f, 60f))); return 1;`);
    await editor.seconds(3);
    await editor.capture(path.join(filmAt, 'from-the-nest.png'));
    console.log(`from the crow's nest (stood there, the ladders not climbed): ${path.join(filmAt, 'from-the-nest.png')}`);
  }
} catch (e) { editor.fail(e); } finally {
  await editor.stopPlay().catch(() => { });
}
console.log(`the walk: ${bad ? `NOT every step on a deck (${bad} of ${steps} reads off one)` : `every step on a deck or a stair and aboard (${steps} reads)`}; ${legs.length - missed} of ${legs.length} marks reached within 0.35 m`);
if (bad || missed) process.exitCode = 1;
