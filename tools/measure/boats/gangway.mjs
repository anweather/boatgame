#!/usr/bin/env node
// The gangway (B306), in the open Editor's Play mode: the ship laid alongside her pier, the player put on the dock's head walks out along the pier, up the gangway (its head boards her), across her main deck and up the port stair to her wheel, then back down, out through the gangway's port onto it, down it and along the pier to the dock's head; --times (10) walks in a calm and as many in a 1 m swell. A walk is good when the player reached the wheel aboard her and came back to the dock's head, never swimming; a step on the way not reached in its time is named but walked on from. Prints a line a walk and "gangway: as meant" with how many of each were good, or "gangway: NOT as meant"; and the view's largest move in one frame stepping aboard her off the gangway and off her onto it (B312: eased over Sailor.EaseFor; --as-before snaps it as before B312), leaving out the tool's own moves of the player to the dock's head (over 20 m).
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';
import * as jumps from '../../lib/view-jumps.mjs';

const usage = 'node tools/measure/boats/gangway.mjs [--times <n>] [--swell-only] [--as-before]';
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const asBefore = args.includes('--as-before');
const Teleport = 20;
const times = Number(args.includes('--times') ? args[args.indexOf('--times') + 1] : 10);
const pre = 'var inv = System.Globalization.CultureInfo.InvariantCulture; var o = OwnRafts.Instance; var sh = o.ship; var s = Sailor.Mine; var g = Gangway.Instance;';
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));
const state = 'var p = s.transform.position; return string.Format(inv, "{0}|{1}|{2:0.00}|{3:0.00}|{4:0.00}", s.boat == sh ? "aboard" : s.boat != null ? "other" : "afoot", s.Swimming ? "swimming" : "dry", p.x, p.y, p.z);';

async function walkTo(target, done, seconds, onShip) {
  const end = Date.now() + seconds * 1000;
  let last = null, wet = false;
  while (Date.now() < end) {
    const [where, dry, x, y, z] = (await ev(`var to = ${target}; s.TestLook(() => to + UnityEngine.Vector3.up * 1.5f); var f = s.transform.position; var flat = new UnityEngine.Vector2(to.x - f.x, to.z - f.z).magnitude; s.TestMove(new UnityEngine.Vector2(0f, flat < 0.8f ? 0.5f : 1f)); ${state}`)).split('|');
    last = { where, x: Number(x), y: Number(y), z: Number(z) };
    if (dry === 'swimming') wet = true;
    if (await done(last)) break;
    await new Promise((r) => setTimeout(r, 60));
  }
  await ev('s.TestMove(UnityEngine.Vector2.zero); return 1;');
  return { last, wet, ok: last && await done(last) };
}

const near = (expr, within) => async () => Number(await ev(`var to = ${expr}; var f = s.transform.position; return new UnityEngine.Vector2(to.x - f.x, to.z - f.z).magnitude.ToString("0.00", inv);`)) < within;
const onShip = (local) => `sh.transform.TransformPoint(${local})`;

async function oneWalk() {
  await ev('s.Strand(Village.Instance.DockHead + UnityEngine.Vector3.up * 0.3f, 0f); return 1;');
  await editor.seconds(1);
  const steps = [];
  const before = 'g.Foot - sh.transform.forward * 2f';
  steps.push(await walkTo(before, near(before, 0.6), 40));
  steps.push(await walkTo('g.Foot', near('g.Foot', 0.35), 10));
  steps.push(await walkTo('g.Head + (g.Head - g.Foot).normalized * 1.5f', async (l) => l.where === 'aboard', 20));
  const legs = [['new UnityEngine.Vector3(-ShipPlan.WheelStairOut, ShipPlan.MainDeck, ShipPlan.Break + 3.8f)', 0.4], ['new UnityEngine.Vector3(-ShipPlan.WheelStairOut, ShipPlan.WheelDeck, ShipPlan.Break - 0.5f)', 0.4], ['ShipPlan.Helm', 0.5]];
  for (const [p, w] of legs) steps.push(await walkTo(onShip(p), near(onShip(p), w), 25));
  const atWheel = (await ev('return s.boat == sh ? "aboard" : "not";')) === 'aboard';
  const back = [['new UnityEngine.Vector3(-ShipPlan.WheelStairOut, ShipPlan.WheelDeck, ShipPlan.Break - 0.3f)', 0.4], ['new UnityEngine.Vector3(-ShipPlan.WheelStairOut, ShipPlan.MainDeck, ShipPlan.Break + 3.9f)', 0.4], ['new UnityEngine.Vector3(g.Side * (ShipParts.Half(ShipPlan.GangwayPort) - 1.4f), ShipPlan.MainDeck, ShipPlan.GangwayPort)', 0.5]];
  for (const [p, w] of back) steps.push(await walkTo(onShip(p), near(onShip(p), w), 25));
  steps.push(await walkTo(onShip('g.PortLocal + new UnityEngine.Vector3(g.Side * 3f, 0f, 0f)'), async (l) => l.where === 'afoot', 15));
  steps.push(await walkTo('g.Foot', near('g.Foot', 0.5), 20));
  steps.push(await walkTo('g.Foot - sh.transform.forward * 2f', near('g.Foot - sh.transform.forward * 2f', 0.6), 10));
  const home = 'Village.Instance.DockHead';
  steps.push(await walkTo(home, near(home, 1.2), 40));
  const wet = steps.some((x) => x.wet);
  const bad = steps.findIndex((x) => !x.ok);
  const home_ = steps.at(-1).ok;
  return { ok: !wet && atWheel && home_, wet, bad, atWheel, last: steps.at(-1).last };
}

let good = { calm: 0, swell: 0 }, ran = { calm: 0, swell: 0 };
try {
  await take('gangway.mjs');
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sailor.Mine != null && OwnRafts.Instance != null && Village.Instance != null' });
  await editor.until('return Bollard.All.Count > 0;', { seconds: 30, what: 'the dock built' });
  console.log(await ev('o.LayShip(); g = Gangway.Instance; return string.Format(inv, "laid alongside her pier: the pier {0:0} m, the gangway {1:0.0} m from ({2:0.0}, {3:0.0}, {4:0.0}), she {5}", o.Pier.length, (g.Head - g.Foot).magnitude, g.Foot.x, g.Foot.y, g.Foot.z, sh.Afloat.Alongside ? "held alongside" : "NOT held");'));
  await ev(`Sailor.Eases = ${asBefore ? 'false' : 'true'}; return 1;`);
  await ev(jumps.install({ frame: null, state: 's.boat == OwnRafts.Instance.ship ? "aboard her" : "off her"' }));
  for (const sea of args.includes('--swell-only') ? ['swell'] : ['calm', 'swell']) {
    console.log(await ev(`var sky = SkyInScene.Handed.InScene; sky.driveSea = false; var w = SeaInScene.Handed.InScene.weather; w.swellHeight = ${sea === 'swell' ? '1f' : '0f'}; w.swellLength = 120f; w.windStrength = ${sea === 'swell' ? '1.5f' : '0f'}; SeaInScene.Handed.InScene.weather = w; return "${sea}: the swell " + w.swellHeight.ToString("0.0", inv) + " m";`));
    await editor.seconds(5);
    for (let n = 1; n <= times; n++) {
      const r = await oneWalk();
      ran[sea]++;
      if (r.ok) good[sea]++;
      console.log(`${r.ok ? 'ok  ' : 'NOT '} ${sea}, walk ${n}: ${r.atWheel ? 'at her wheel' : 'never at her wheel'}${r.wet ? ', IN THE WATER' : ''}${r.bad >= 0 ? `, step ${r.bad + 1} not reached in its time (walked on)` : ''}; back at (${r.last.x}, ${r.last.y}, ${r.last.z})`);
    }
  }
  const most = {};
  for (const j of jumps.lines(await ev(jumps.read))) if (j.most < Teleport) most[j.what] = Math.max(most[j.what] ?? 0, j.most);
  for (const [what, m] of Object.entries(most)) console.log(`the view's largest move in one frame, ${what} (the gangway): ${m.toFixed(3)} m${asBefore ? ' (as before B312)' : ''}`);
} catch (e) { editor.fail(e); } finally {
  await ev(jumps.remove).catch(() => { });
  await ev('Sailor.Eases = true; return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
}
const all = good.calm === ran.calm && good.swell === ran.swell && ran.calm + ran.swell > 0;
console.log(`gangway: ${all ? 'as meant' : 'NOT as meant'}: dock to wheel and back ${good.calm} of ${ran.calm} in a calm, ${good.swell} of ${ran.swell} in a 1 m swell`);
if (!all) process.exitCode = 1;
