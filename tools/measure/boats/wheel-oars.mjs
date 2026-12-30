#!/usr/bin/env node
// The wheel steers the oars (B343) in play: Play mode in the open Editor, the ship laid and taken off her pier to open water off the village, at rest. One rower rows (Boat.row 1) with the wheel hard over, then with it centred, each for the seconds asked from rest; a line every 5 s: her heading turned, the ground covered, her speed through the water and the wheel's share (Oars.WheelShare); then how far she went before her heading turned 90 degrees (in her lengths), against the wheel centred, and her speed when the wheel's share fell under 0.05.
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/boats/wheel-oars.mjs [--seconds 60]';
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : d; };
const seconds = Number(flag('--seconds', 60));
const inv = 'System.Globalization.CultureInfo.InvariantCulture';
const pre = `var ship = OwnRafts.Instance.ship; var inv = ${inv};`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));

async function run(wheel) {
  await ev(`ship.row = 0f; ship.Afloat.MakeFast(null, 0f); var from = CastawayPlaces.CrossingFrom(Islands.Instance.seed); var to = CastawayPlaces.ForestOff(Islands.Instance.seed); var face = to - from; face.y = 0f; var at = new UnityEngine.Vector3(from.x, 0f, from.z) + face.normalized * 400f; var turn = UnityEngine.Quaternion.LookRotation(face); ship.Body.isKinematic = true; ship.Body.position = at; ship.Body.rotation = turn; ship.transform.SetPositionAndRotation(at, turn); ship.Body.linearVelocity = UnityEngine.Vector3.zero; ship.Body.angularVelocity = UnityEngine.Vector3.zero; return 1;`);
  await editor.frames(10);
  await ev(`ship.Body.isKinematic = false; ship.Step.Rudder.set = ${wheel}f * Rudder.Most; ship.Step.Rudder.angle = ship.Step.Rudder.set; ship.row = 1f; return 1;`);
  const start = (await ev('var p = ship.transform.position; return string.Format(inv, "{0}|{1}|{2}|{3}", p.x, p.z, ship.transform.eulerAngles.y, GameClock.Time);')).split('|').map(Number);
  const rows = [];
  let quarter = null, faded = null;
  for (let t = 1; t <= seconds; t++) {
    await editor.seconds(1);
    const r = (await ev('var p = ship.transform.position; var v = ship.Body.linearVelocity; float speed = UnityEngine.Mathf.Abs(UnityEngine.Vector3.Dot(v, ship.transform.forward)); return string.Format(inv, "{0}|{1}|{2}|{3}|{4}|{5}|{6}", p.x, p.z, ship.transform.eulerAngles.y, speed, Oars.WheelShare(speed), ship.Step.Oars.port, ship.Step.Oars.starboard);')).split('|').map(Number);
    const turned = Math.abs(((r[2] - start[2] + 540) % 360) - 180);
    const ground = Math.hypot(r[0] - start[0], r[1] - start[1]);
    rows.push({ t, turned, ground, speed: r[3], share: r[4], port: r[5], starboard: r[6] });
    if (quarter === null && turned >= 90) quarter = { t, ground };
    if (faded === null && r[4] < 0.05) faded = { t, speed: r[3] };
    if (t % 5 === 0) console.log(`  ${t} s: turned ${turned.toFixed(0)} degrees, ${ground.toFixed(0)} m from the start, ${(r[3] * 1.944).toFixed(2)} kn through the water, the wheel's share ${r[4].toFixed(2)}, the oars port ${r[5].toFixed(2)} starboard ${r[6].toFixed(2)}`);
  }
  await ev('ship.row = 0f; return 1;');
  return { rows, quarter, faded };
}

let done = false;
try {
  await take('wheel-oars.mjs');
  await editor.ready();
  if (await editor.playing()) await editor.stopPlay();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && OwnRafts.Instance != null && Islands.Instance.Ready' });
  await ev('OwnRafts.Instance.LayShip(); return 1;');
  await editor.frames(60);
  const length = Number(await ev('return ship.design.length.ToString(inv);'));
  console.log(`the wheel hard over, one rower rowing from rest (her length ${length.toFixed(1)} m):`);
  const over = await run(1);
  console.log('the wheel centred, one rower rowing from rest:');
  const centred = await run(0);
  const said = (x) => x.quarter ? `turned 90 degrees in ${x.quarter.t} s and ${x.quarter.ground.toFixed(0)} m (${(x.quarter.ground / length).toFixed(1)} of her lengths)` : `not turned 90 degrees in ${seconds} s (${x.rows.at(-1).turned.toFixed(0)} by the end)`;
  console.log(`wheel-oars: the wheel hard over, ${said(over)}; the wheel's share under 0.05 ${over.faded ? `at ${(over.faded.speed * 1.944).toFixed(2)} kn (${over.faded.t} s)` : 'never'}`);
  console.log(`wheel-oars: the wheel centred, ${said(centred)}`);
  done = true;
} catch (e) { editor.fail(e); }
finally { await editor.stopPlay().catch(() => { }); }
process.exit(done ? 0 : 1);
