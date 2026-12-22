#!/usr/bin/env node
// Hurrying a passage, checked in play (B131, and how it shows, B176): Play mode in the open Editor, aboard the raft. On the open sea (F9) the player sits: the whole game eases up to its top speed (how long it took, in real seconds); then the first trip's gust is called up there and its band stops it; standing and sitting again, it hurries again 600 m off the village's dock facing it, and the raft jumped to 140 m off stops it (land ahead); back on the open sea, standing up stops it. Each stop: why, the time and place, and how long the drop to once took. With nobody sitting it never hurries. At the top every sound's pitch is lifted and the wake and the wind lines stretched; standing, back to their own.
import * as editor from '../../lib/editor.mjs';

const usage = `node tools/measure/play/hurry.mjs [--verbose]
    a line a check, then "hurry: as meant" or "hurry: NOT as meant"`;

const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const verbose = args.includes('--verbose');
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const pre = `var s = Sailor.Mine; var h = Hurrying.Instance; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up;
Boat Raft() { foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft && !b.Stowed) return b; return null; }`;
const ev = async (code) => {
  const said = editor.text(await editor.evaluate(`${pre} ${code}`));
  if (verbose) console.log(`    ${code.slice(0, 110).replace(/\s+/g, ' ')} => ${said}`);
  return said;
};
const still = 's.TestTake(null, UnityEngine.Vector2.zero); s.TestMove(UnityEngine.Vector2.zero); s.TestRun(false);';
const times = async () => Number(await ev('return GameClock.Multiplier.ToString(inv);'));
const stoppedLine = async () => (await ev('var p = h.StoppedAt; return string.Format(inv, "{0} at ({1:0}, {2:0}), the world clock {3:0.0} s, {4:00.00} h, held {5}", h.Reason, p.x, p.z, h.StoppedWhen, SkyInScene.Handed.InScene.hour, h.hurry.Held);'));

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };

async function sit() {
  await ev(`${still} return 1;`);
  await wait(800);
  await ev('s.TestRest(); return 1;');
  await wait(600);
  return ev('return s.Pose.ToString();');
}

async function stand() {
  await ev('s.TestJump(); return 1;');
  await wait(600);
  return ev('return s.Pose.ToString();');
}

async function toTop(what) {
  const from = Date.now();
  await editor.until('var h = Hurrying.Instance; return h != null && h.hurry.Times >= h.hurry.Most - 0.01f && GameClock.Multiplier >= h.hurry.Most - 0.06f;', { seconds: 30, every: 100, what });
  return (Date.now() - from) / 1000;
}

async function toOnce(what) {
  const from = Date.now();
  await editor.until('return GameClock.Multiplier <= 1f;', { seconds: 30, every: 50, what });
  return (Date.now() - from) / 1000;
}

const village = 'var v = Village.Instance; var home = IslandPlan.Home(v.seed); var way = new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized; var turn = UnityEngine.Quaternion.LookRotation(-way, up);';
const off = (metres) => `${village} var r = Raft(); var at = r.Afloat.Floating(SeaInScene.Handed, v.DockHead + way * ${metres}f); Castaway.Instance.Place(at, r.Afloat.Level(SeaInScene.Handed, at, turn)); r.Afloat.LayOnSeaAgain();`;

try {
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && Castaway.Instance != null && Sailor.Mine != null && Hurrying.Instance != null && Village.Instance != null' });
  await editor.command('console clear');
  await editor.evaluate('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the skip points ready' });
  await ev('SkyInScene.Handed.InScene.SetHour(10f); return 1;');

  await ev(`${still} Castaway.Instance.SkipToSea(); return 1;`);
  await wait(4000);
  const standing = await times();
  check(standing === 1, `on the open sea, standing: the game at ${standing} times`);
  const pose = await sit();
  const took = await toTop('the top speed, sitting');
  const most = Number(await ev('return h.hurry.Most.ToString(inv);'));
  check(pose === 'Sitting', `sitting (${pose}): the game at its top, ${most.toFixed(2)} times${most < 4 ? ' (eased from 4: this machine\'s frames could not keep up, B195)' : ''}, ${took.toFixed(1)} s after sitting`);
  const why = async () => ev('var b = Raft(); var v = b.Body.linearVelocity; return string.Format(inv, "times {0:0.00}, most {1:0.00}, ceiling {2:0.00}, the top asked {3:0.00}, land nearest {4:0} m, a boat nearest {5:0} m, the raft at {6:0.00} m/s", GameClock.Multiplier, h.hurry.Most, h.hurry.Ceiling, h.Top, h.LandNear, h.BoatNear, new UnityEngine.Vector2(v.x, v.z).magnitude);');
  if (verbose) for (let k = 0; k < 6; k++) { console.log(`    ${k * 0.5} s on: ${await why()}`); await wait(500); }
  else await wait(3000);
  const [still3, most3] = (await ev('return GameClock.Multiplier.ToString(inv) + " " + h.hurry.Most.ToString(inv);')).split(' ').map(Number);
  check(still3 >= 2 && Math.abs(still3 - most3) <= 0.05, `still at the top 3 s on (${still3} times, its top then ${most3.toFixed(2)}${most3 < most - 0.05 ? `, eased from ${most.toFixed(2)}: this machine's frames could not keep up, B195` : ''}; ${await why()})`);
  const shown = 'var loops = 0; var lifted = 0; foreach (var v in Voices.Loops) if (v.source != null && v.ownPitch > 0f) { loops++; if (UnityEngine.Mathf.Abs(v.source.pitch / v.ownPitch - Voices.Lift) < 0.002f) lifted++; } return string.Format(inv, "{0:0.000} {1:0.00} {2} {3} {4:0.000} {5:0.00}", Voices.Lift, Hurry.Stretch(GameClock.Multiplier), lifted, loops, Hurry.Lift(GameClock.Multiplier), GameClock.Multiplier);';
  const atTop = (await ev(shown)).split(' ');
  check(Math.abs(Number(atTop[0]) - Number(atTop[4])) < 0.005 && Number(atTop[0]) > 1.03 && Number(atTop[1]) >= 1.5 && atTop[2] === atTop[3], `how it shows at the top (${atTop[5]} times): every sound's pitch ${atTop[0]} times its own (${atTop[2]} of ${atTop[3]} loops), the wake and the wind lines ${atTop[1]} times as long`);

  await ev('var r = Raft(); Castaway.Instance.GustFollow(GameClock.World + 30.0, new UnityEngine.Vector2(r.transform.position.x, r.transform.position.z)); return 1;');
  const gustFrom = Date.now();
  const gustDrop = await toOnce('the gust stopping it');
  const gust = await stoppedLine();
  const band = await ev('return string.Format(inv, "{0:0.0} s before the gust, the band {1:0.00}", SkyInScene.Handed.InScene.gustStrikes - h.StoppedWhen, SkyInScene.Handed.InScene.GustComing);');
  check(/^Warning /.test(gust), `the gust's band coming: stopped, ${gust}; ${band}; once again ${gustDrop.toFixed(1)} s of real time after the gust was called (${((Date.now() - gustFrom) / 1000).toFixed(1)})`);
  await wait(3000);
  check(await times() === 1, `held at once while the crew stays sitting (${await times()} times)`);
  await ev('Castaway.Instance.SkipTheGust(); return 1;');

  await stand();
  await ev(`${off(600)} return 1;`);
  await wait(3000);
  const pose2 = await sit();
  const took2 = await toTop('the top speed, 600 m off the dock');
  check(pose2 === 'Sitting', `stood and sat again, 600 m off the village's dock facing it: the top again ${took2.toFixed(1)} s after sitting`);
  await ev(`${off(140)} return 1;`);
  const landDrop = await toOnce('land ahead stopping it');
  const land = await stoppedLine();
  check(/^Land /.test(land), `the raft jumped to 140 m off the dock: stopped, ${land}; once ${landDrop.toFixed(1)} s on`);

  await stand();
  await ev(`${still} Castaway.Instance.SkipToSea(); return 1;`);
  await wait(3000);
  await sit();
  await toTop('the top speed, on the open sea again');
  await wait(2000);
  const standFrom = Date.now();
  const pose3 = await stand();
  const standDrop = await toOnce('standing stopping it');
  const stood = await stoppedLine();
  check(pose3 === 'Up' && /^Standing /.test(stood) && standDrop < 1.6, `standing up (${pose3}): stopped, ${stood}; once ${((Date.now() - standFrom) / 1000).toFixed(1)} s after the jump key`);
  await wait(3000);
  check(await times() === 1, `standing, it stays at once (${await times()} times)`);
  const after = (await ev(shown)).split(' ');
  check(Number(after[0]) === 1 && Number(after[1]) === 1 && after[2] === after[3], `stood: the pitch ${after[0]} times its own (${after[2]} of ${after[3]} loops), the wake and the wind lines ${after[1]} times`);

  const errs = (await editor.errors()).filter((m) => !/Starter Assets|RobotKit|UnityEditor\.Search|Failed to handle \/api\//.test(m));
  check(errs.length === 0, `errors in the console: ${errs.length}${errs.length ? ` (${String(errs[0]).slice(0, 160)})` : ''}`);
} catch (e) {
  console.error(e?.message ?? String(e));
  ok = false;
} finally {
  await editor.evaluate('GameClock.SetMultiplier(1f); return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
console.log(ok ? 'hurry: as meant' : 'hurry: NOT as meant');
process.exit(ok ? 0 : 1);
