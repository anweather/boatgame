#!/usr/bin/env node
// Jumps on the ship's decks (B361), in the open Editor's Play mode: the ship laid alongside her pier, the player put at ten places on her decks (her main deck's middle, at her hatch's edges, at the foot of a stair to the wheel deck, before the cabin's door, the wheel deck's middle and its forward edge over the main deck, the fore deck's after edge, her lower deck, by her main mast), each facing a way, and jumping: whether the jump left her (a dive, or into the air off her), and the jump's way by the rule before B361 (no deck within a step 0.7 m ahead counted as her edge). Then one jump at her starboard rail facing the open sea, which should still go over and dive. Prints a line a place and "ship-jumps: as meant" when no jump on her decks left her.
import * as editor from '../../lib/editor.mjs';

const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log('node tools/measure/boats/ship-jumps.mjs'); process.exit(0); }
const pre = 'var s = Sailor.Mine; var ship = OwnRafts.Instance.ship; var inv = System.Globalization.CultureInfo.InvariantCulture;';
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`, { timeoutSeconds: 120 }));
const gameSeconds = async (n) => { const t = Number(await ev('return GameClock.Time;')); await editor.until(`return GameClock.Time >= ${t + n}f;`, { seconds: n * 10 + 60, every: 200, what: `${n} s of play` }); };

const places = [
  ['the main deck\'s middle', '0f, ShipPlan.MainDeck, 2f', 0],
  ['the hatch\'s after edge, facing it', '0f, ShipPlan.MainDeck, ShipPlan.HatchAft - 0.6f', 0],
  ['the hatch\'s side, facing across it', '1.1f, ShipPlan.MainDeck, ShipPlan.HatchAft + 1f', -90],
  ['the foot of the starboard stair to the wheel deck, facing up it', 'ShipPlan.WheelStairOut, ShipPlan.MainDeck, ShipPlan.WheelStairFoot + 0.3f', 180],
  ['before the cabin\'s bulkhead, facing it', '0.8f, ShipPlan.MainDeck, ShipPlan.Forecastle - 0.6f', 0],
  ['the wheel deck\'s middle', '0f, ShipPlan.WheelDeck, -12.6f', 0],
  ['the wheel deck\'s forward edge, facing the main deck', '0.6f, ShipPlan.WheelDeck, ShipPlan.Break - 0.4f', 0],
  ['the fore deck\'s after edge, facing the main deck', '0.6f, ShipPlan.ForeDeck, ShipPlan.Forecastle + 0.4f', 180],
  ['her lower deck', '0.6f, ShipPlan.LowerDeck, 0f', 0],
  ['by her main mast, facing it', '0f, ShipPlan.MainDeck, ShipPlan.MainMast.z - 0.7f', 0],
];

let ok = true, left = 0, oldEdges = 0;
try {
  await editor.ready();
  await editor.stopPlay().catch(() => { });
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && OwnRafts.Instance != null && Islands.Instance.Ready && Sailor.Mine != null' });
  await ev('OwnRafts.Instance.LayShip(); return 1;');
  await gameSeconds(3);
  const jump = async (name, at, yaw) => {
    await ev(`var p = new UnityEngine.Vector3(${at}); s.Board(ship); s.TestStandAt(p); return 1;`);
    await gameSeconds(0.5);
    const [onDeck, old] = (await ev(`var f = s.transform.localPosition; var way = UnityEngine.Quaternion.Euler(0f, ${yaw}f, 0f) * UnityEngine.Vector3.forward; var probe = f + way * 0.7f; var look = ship.transform.TransformPoint(f + way * 3f + UnityEngine.Vector3.up * 1.4f); s.TestLook(() => look); return string.Format(inv, "{0:0.00}|{1}", f.y, !ShipWalk.SurfaceAt(probe, out _));`)).split('|');
    await gameSeconds(0.4);
    await ev('s.TestJump(); return 1;');
    await gameSeconds(1.6);
    const after = await ev('return (s.boat == ship ? "aboard" : s.Swimming ? "in the sea" : "off her") + "|" + s.Hops;');
    const [where, hops] = after.split('|');
    await ev('s.TestLook(() => null); return 1;');
    return { name, onDeck, old: old === 'True', where, hops: Number(hops) };
  };
  for (const [name, at, yaw] of places) {
    const r = await jump(name, at, yaw);
    if (r.where !== 'aboard') left++;
    if (r.old) oldEdges++;
    console.log(`${r.where === 'aboard' ? 'ok  ' : 'NOT '} ${name} (her deck at ${r.onDeck} m): ${r.where} after the jump${r.old ? '; before B361 her edge, a jump over' : ''}`);
  }
  const side = await jump('her starboard rail, facing the open sea', 'ShipPlan.Beam * 0.5f - 0.6f, ShipPlan.MainDeck, 1f', 90);
  console.log(`${side.where !== 'aboard' ? 'ok  ' : 'NOT '} ${side.name}: ${side.where} after the jump (it should go over)`);
  ok = left === 0 && side.where !== 'aboard';
  const hops = Number(await ev('return s.Hops;'));
  console.log(`ship-jumps: ${left} of ${places.length} jumps on her decks left her (by the rule before B361, ${oldEdges} of ${places.length} were at her edge); hops on her deck ${hops}`);
} catch (e) { editor.fail(e); ok = false; }
finally { await editor.stopPlay().catch(() => { }); }
console.log(ok ? 'ship-jumps: as meant' : 'ship-jumps: NOT as meant');
process.exit(ok ? 0 : 1);
