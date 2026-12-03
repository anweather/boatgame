#!/usr/bin/env node
// The ship sized to the player (B360), in the open Editor's Play mode: the ship laid alongside her pier, the player aboard standing at her wheel and then at her main deck's rail amidships; the eyes' height over the deck they stand on (the camera's), the waist's (the figure's hips, when the robot figure is in the clone; else half the stature), the wheel's hub and top over the wheel deck, and the rails over their decks, the doors' and the stairs' heights, from ShipPlan; a picture from one's own eyes at the wheel and at the rail into <folder>. --eyes <m> holds the eyes aboard at that height (1.0 is how the ship was before B360, kneeling as on a raft).
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/boats/ship-sized.mjs <folder> [--eyes <m>] [--name after]';
const args = process.argv.slice(2);
if (!args[0] || args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(args[0] ? 0 : 1); }
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : d; };
const folder = path.resolve(args[0]);
const eyes = flag('--eyes', null);
const name = flag('--name', eyes ? 'before' : 'after');
const pre = 'var s = Sailor.Mine; var ship = OwnRafts.Instance.ship; var inv = System.Globalization.CultureInfo.InvariantCulture;';
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`, { timeoutSeconds: 120 }));
const gameSeconds = async (n) => { const t = Number(await ev('return GameClock.Time;')); await editor.until(`return GameClock.Time >= ${t + n}f;`, { seconds: n * 10 + 60, every: 200, what: `${n} s of play` }); };
const read = () => ev(`var cam = UnityEngine.Camera.main.transform.position; var local = ship.transform.InverseTransformPoint(cam); var feet = s.transform.localPosition; var hips = s.GetComponentInChildren<UnityEngine.Animator>(); float waist = -1f; if (hips != null && hips.isHuman) { var hb = hips.GetBoneTransform(UnityEngine.HumanBodyBones.Hips); if (hb != null) waist = ship.transform.InverseTransformPoint(hb.position).y - feet.y; } return string.Format(inv, "{0:0.00}|{1:0.00}|{2:0.00}", local.y - feet.y, waist, feet.y);`);

let done = false;
try {
  await take('ship-sized.mjs');
  await editor.ready();
  await editor.stopPlay().catch(() => { });
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && OwnRafts.Instance != null && Islands.Instance.Ready && Sailor.Mine != null && SkyInScene.Handed.InScene != null' });
  await ev('SkyInScene.Handed.InScene.SetHour(10f); SkyInScene.Handed.InScene.driveSea = false; var w = SeaInScene.Handed.InScene.weather; w.windStrength = 0.5f; SeaInScene.Handed.InScene.weather = w; OwnRafts.Instance.LayShip(); return 1;');
  await gameSeconds(3);
  if (eyes) await ev(`s.standHeight = ${eyes}f; return 1;`);
  await ev('s.Board(ship); return 1;');
  await gameSeconds(1);
  await ev('s.TestLook(() => ship.transform.TransformPoint(ShipPlan.Wheel + new UnityEngine.Vector3(0f, 0.2f, 12f))); return 1;');
  await gameSeconds(1);
  await ev('s.TestGrab(1, Grip.Tiller); return 1;');
  await gameSeconds(2);
  const [atWheel, waistWheel] = (await read()).split('|').map(Number);
  await editor.capture(path.join(folder, `${name}-at-the-wheel.png`));
  await ev('s.TestLetGo(); return 1;');
  await gameSeconds(0.5);
  await ev('var at = ship.transform.TransformPoint(new UnityEngine.Vector3(2.6f, ShipPlan.MainDeck, -1.5f)); s.Board(ship, at); return 1;');
  await gameSeconds(1);
  await ev('var at = ship.transform.TransformPoint(new UnityEngine.Vector3(4.5f, ShipPlan.MainDeck + 1.1f, -0.5f)); s.TestLook(() => at); return 1;');
  await gameSeconds(1.5);
  const [atRail, waistRail, railFeet] = (await read()).split('|').map(Number);
  await editor.capture(path.join(folder, `${name}-at-the-rail.png`));
  const plan = (await ev('return string.Format(inv, "{0:0.00}|{1:0.00}|{2:0.00}|{3:0.00}|{4:0.00}", ShipPlan.WheelAxle, ShipPlan.WheelAxle + ShipPlan.WheelDiameter * 0.5f, ShipPlan.Rail, ShipPlan.Headroom, ShipPlan.Eye);')).split('|').map(Number);
  console.log(`${name}: the eyes over the wheel deck at the wheel ${atWheel.toFixed(2)} m, the waist ${waistWheel < 0 ? `about ${(0.55 * 1.6).toFixed(2)} (no figure)` : waistWheel.toFixed(2)}; the wheel's hub ${plan[0].toFixed(2)}, its top ${plan[1].toFixed(2)}`);
  console.log(`${name}: the eyes over the main deck at the rail ${atRail.toFixed(2)} m (the feet at ${railFeet.toFixed(2)} in her frame), the waist ${waistRail < 0 ? 'no figure' : waistRail.toFixed(2)}; the rails ${plan[2].toFixed(2)} over every deck; headroom ${plan[3].toFixed(2)}; the plan's eye ${plan[4].toFixed(2)}`);
  done = true;
} catch (e) { editor.fail(e); }
finally {
  await editor.evaluate('if (Sailor.Mine != null) Sailor.Mine.standHeight = 1.6f; if (SkyInScene.Handed.InScene != null) SkyInScene.Handed.InScene.driveSea = true; return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
}
process.exit(done ? 0 : 1);
