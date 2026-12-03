#!/usr/bin/env node
// The world's own switches (B254), checked in play: Play mode in the open Editor, begun at the village. The player is stood by the village's gong, looks at it (the ring shows on it) and closes a hand four times: the day moves on to dawn, noon, dusk and night in turn. Then at the shrine on the hill: a hand closed on the storm shrine's bowl calls the seed's next storm, and the world's clock is moved on 5 and then on to 9 and 10.5 minutes (the wind, how much of a storm is overhead and how far off the nearest is, read at each, looking out to sea: the home waters have none until the offering opens them); then a hand on the calm stone sends it on, and a minute later the wind is read again. Last, the menu's Debug page's time and storm rows are taken and read the same way (they call the same deeds). With --film <folder>: a still at each step, from one's own eyes.
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/land/switches.mjs [--film <folder>]
    a line for each step and check, then "switches: as meant" or "switches: NOT as meant"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const filmTo = flag('--film', null);

const pre = `var s = Sailor.Mine; var v = Village.Instance; var sea = SeaInScene.Handed.InScene; var sky = SkyInScene.Handed.InScene; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up;
var plan = IslandPlan.Home(v.seed); var way = new UnityEngine.Vector3(plan.villageWay.x, 0f, plan.villageWay.y).normalized;
WorldSwitch W(int k) => WorldSwitch.Of((WorldSwitch.Kind)k);`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));
const gameSeconds = async (n) => { const t = Number(await ev('return GameClock.Time;')); await editor.until(`return GameClock.Time >= ${t + n}f;`, { seconds: n * 10 + 60, every: 100, what: `${n} s of play` }); };

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };
const picture = async (name) => { if (filmTo) await editor.capture(path.join(path.resolve(filmTo), `${name}.png`)); };
const hour = async () => Number(await ev('return sky.hour.ToString("0.00", inv);'));
const weather = async () => ev('var here = new UnityEngine.Vector2(s.transform.position.x, s.transform.position.z); var sy = sky.Systems; float best = float.MaxValue; for (int i = 0; i < sy.cellCount; i++) { var c = sy.cells[i]; if (c.fate && c.intensity >= 0.3f) best = UnityEngine.Mathf.Min(best, (c.at - here).magnitude); } for (int i = 0; i < Storms.Count(sy); i++) { var st = sy.sites[i]; if (st.towers >= 0.3f) best = UnityEngine.Mathf.Min(best, (st.at - here).magnitude); } return string.Format(inv, "wind level {0:0.0}, a storm overhead {1:0.00}, the nearest storm {2}", sea.weather.windStrength, sky.StormAt(here), best < 60000f ? (best / 1000f).ToString("0.0", inv) + " km off" : "none within 60 km");');

async function work(kind, back = 1.1) {
  await ev(`var w = W(${kind}); var to = w.At - s.transform.position; to.y = 0f; var feet = w.At - (to.sqrMagnitude > 0.01f ? to.normalized : way) * ${back}f; feet.y = Islands.Instance.HeightAt(new UnityEngine.Vector2(feet.x, feet.z)) + 0.05f; var dir = w.At - feet; s.Strand(feet, UnityEngine.Mathf.Atan2(dir.x, dir.z) * UnityEngine.Mathf.Rad2Deg); s.TestLook(() => W(${kind}).At); return 1;`);
  await gameSeconds(1.5);
  const ring = await ev(`return s.LooseAt.HasValue ? (s.LooseAt.Value - W(${kind}).At).magnitude.ToString("0.00", inv) : "none";`);
  const heard = Number(await ev(`return W(${kind}).Heard;`));
  await ev('s.TestHands(false, true); return 1;');
  await gameSeconds(0.4);
  await ev('s.TestHands(false, false); return 1;');
  await gameSeconds(1.5);
  return { ring, heard: Number(await ev(`return W(${kind}).Heard;`)) - heard };
}

try {
  if (filmTo) await take('switches.mjs');
  await editor.ready();
  await editor.stopPlay().catch(() => { });
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null && Sailor.Mine != null && Village.Instance != null && WorldSwitch.Of(WorldSwitch.Kind.Gong) != null' });
  await editor.command('console clear');
  await ev('sky.ShiftHour(SwitchPlan.Nearest(sky.hour, 3f)); return 1;');
  check(Number(await ev('return (W(0) != null ? 1 : 0) + (W(1) != null ? 1 : 0) + (W(2) != null ? 1 : 0);')) === 3, 'the gong, the storm shrine and the calm stone are built');

  const hours = [await hour()];
  for (const name of ['dawn', 'noon', 'dusk', 'night']) {
    const { ring, heard } = await work(0, 1.2);
    hours.push(await hour());
    await picture(`gong-${hours.length - 1}-${name}`);
    const want = Object.fromEntries([['dawn', 6], ['noon', 12], ['dusk', 18.5], ['night', 23]])[name];
    check(ring !== 'none' && heard === 1 && Math.abs(hours.at(-1) - want) < 0.2, `the gong struck (the ring ${ring} m off it, heard ${heard}): ${hours.at(-2).toFixed(2)} h to ${hours.at(-1).toFixed(2)} h, ${name}`);
  }

  await ev('sky.ShiftHour(SwitchPlan.Nearest(sky.hour, 11f)); var w = sea.weather; sky.driveSea = true; return 1;');
  await gameSeconds(2);
  const before = await weather();
  const storm = await work(1);
  await ev('s.TestLook(() => s.transform.position + way * 200f + up * 20f); return 1;');
  await gameSeconds(1);
  await picture('storm-0-called');
  check(storm.ring !== 'none' && storm.heard === 1, `an offering at the storm shrine (the ring ${storm.ring} m off the bowl, heard ${storm.heard}); before: ${before}`);
  const seen = [];
  for (const m of [5, 9, 10.5]) {
    await ev(`GameClock.Ahead += ${(m - (seen.length ? [5, 9, 10.5][seen.length - 1] : 0)) * 60}.0; return 1;`);
    await gameSeconds(4);
    seen.push(`${m} min on: ${await weather()}`);
    await picture(`storm-${m}-min-on`);
  }
  console.log(`     ${seen.join('; ')}`);
  const over = (line) => Number(/a storm overhead ([\d.]+)/.exec(line)[1]);
  const at5 = /nearest storm ([\d.]+) km/.exec(seen[0]);
  check(over(seen.at(-1)) >= 0.3 && at5 && Number(at5[1]) > 3, `the storm comes: ${seen[0]} (on the horizon), ${seen.at(-1)} (here)`);

  const calm = await work(2);
  await ev('s.TestLook(() => s.transform.position + way * 200f + up * 20f); return 1;');
  await ev('GameClock.Ahead += 90.0; return 1;');
  await gameSeconds(4);
  const after = await weather();
  await picture('calm-sent');
  check(calm.ring !== 'none' && calm.heard === 1 && Number(/wind level ([\d.]+)/.exec(after)[1]) < 1, `the calm stone touched (the ring ${calm.ring} m off it, heard ${calm.heard}); 90 s on: ${after}`);

  const labels = await ev('var rows = DebugMenu.Rows(() => { }); var names = new System.Collections.Generic.List<string>(); foreach (var r in rows) names.Add(r.label); return string.Join("|", names);');
  check(['Time: noon', 'A storm in 10 minutes', 'Send the storm on'].every((l) => labels.split('|').includes(l)), `the Debug page's rows: ${labels.split('|').join(', ')}`);
  await ev('foreach (var r in DebugMenu.Rows(() => { })) if (r.label == "Time: noon") r.take(); return 1;');
  await gameSeconds(1);
  const noon = await hour();
  check(Math.abs(noon - 12) < 0.2, `the Debug page's "Time: noon": ${noon.toFixed(2)} h`);
  await ev('foreach (var r in DebugMenu.Rows(() => { })) if (r.label == "A storm in 10 minutes") r.take(); return 1;');
  await ev('GameClock.Ahead += 630.0; return 1;');
  await gameSeconds(4);
  const debugStorm = await weather();
  check(over(debugStorm) >= 0.3, `the Debug page's "A storm in 10 minutes", 10.5 min on: ${debugStorm}`);
  await ev('foreach (var r in DebugMenu.Rows(() => { })) if (r.label == "Send the storm on") r.take(); return 1;');
  await ev('GameClock.Ahead += 90.0; return 1;');
  await gameSeconds(4);
  const debugCalm = await weather();
  check(Number(/wind level ([\d.]+)/.exec(debugCalm)[1]) < 1, `the Debug page's "Send the storm on", 90 s on: ${debugCalm}`);

  const { ours } = await editor.gameErrors();
  check(ours.length === 0, `errors in the console: ${ours.length}${ours.length ? ` (${String(ours[0]).slice(0, 160)})` : ''}`);
} catch (e) {
  editor.fail(e);
  ok = false;
} finally {
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
console.log(ok ? 'switches: as meant' : 'switches: NOT as meant');
process.exit(ok ? 0 : 1);
