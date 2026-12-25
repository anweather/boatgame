#!/usr/bin/env node
// The forest island's waterfall heard (B151), in the open Editor's Play mode: the player held in the air at 10, 50, 300 and 800 m from the waterfall's pool down its stream and out over the cove to sea (1.7 m over the ground or 2 m over the sea), and beside the stream 60 m down; at each the fall's and the stream's levels and everything heard over the seconds asked (the sound meter's own mix, dB), and the way the fall is heard from against its true way.
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/sound/falls.mjs [--seconds 8] [--hour 11]';
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : d; };
const span = Number(flag('--seconds', '8'));
const hour = Number(flag('--hour', '11'));
const inv = 'System.Globalization.CultureInfo.InvariantCulture';
const pre = `var s = Sailor.Mine; var m = SoundMeter.Instance; var inv = ${inv}; var t = IslandPlan.Forest(Village.Instance.seed).tall; var down = -t.FallsWay; var side = new UnityEngine.Vector2(-down.y, down.x); var pool = new UnityEngine.Vector3(t.Pool.x, t.poolLevel + 3f, t.Pool.y);`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`, { timeoutSeconds: 120 }));
const gameSeconds = async (n) => { const t = Number(await ev('return GameClock.Time;')); await editor.until(`return GameClock.Time >= ${t + n}f;`, { seconds: n * 10 + 60, every: 300, what: `${n} s of play` }); };
const stand = (away, aside) => `var xz = t.Pool + down * ${away}f + side * ${aside}f; var plan = IslandPlan.Forest(Village.Instance.seed); float h = UnityEngine.Mathf.Max(plan.Height(xz) + 1.7f, SeaInScene.Handed.Level + 2f); s.enabled = true; s.Fly(true); s.Strand(new UnityEngine.Vector3(xz.x, h, xz.y), 0f); s.TestLook(() => null); s.TestMove(UnityEngine.Vector2.zero); return 1;`;

const rows = [];
async function measure(name, away, aside) {
  await ev(stand(away, aside));
  await gameSeconds(3);
  await ev('SoundMeter.Measuring = true; m.BeginStretch(); return 1;');
  await gameSeconds(span);
  const [falls, stream, all] = (await ev('return string.Format(inv, "{0:0.0}|{1:0.0}|{2:0.0}", m.StretchGroupDb("Falls"), m.StretchGroupDb("Stream"), m.StretchMeanDb);')).split('|').map(Number);
  const bearing = (await ev('return SoundCheck.Bearing("Falls", pool);')).split('|');
  const off = bearing.length > 3 ? Number(bearing[3]) : NaN;
  rows.push({ name, falls, stream, all, off });
  console.log(`  ${name.padEnd(30)} the falls ${falls.toFixed(1)} dB, the stream ${stream.toFixed(1)} dB, all heard ${all.toFixed(1)} dB; heard from ${Number.isNaN(off) ? bearing.join(' ') : `${off.toFixed(1)} deg off its true way`}`);
}

let done = false;
try {
  await take('falls.mjs');
  await editor.ready();
  if (await editor.playing()) await editor.stopPlay();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && Castaway.Instance != null && SoundMeter.Instance != null' });
  await editor.evaluate('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the start ready on the beach' });
  await ev(`SkyInScene.Handed.InScene.SetHour(${hour}f); s.TestTake(null, UnityEngine.Vector2.zero); return 1;`);
  console.log(`the forest island's waterfall, at ${hour}:00, ${span} s at each:`);
  for (const [name, away, aside] of [['at the pool (10 m)', 10, 0], ['50 m down the valley', 50, 0], ['beside the stream, 60 m down', 60, 3], ['300 m, off the cove', 300, 0], ['800 m, at sea', 800, 0]]) {
    await ev(stand(away, aside));
    await editor.until('return Islands.Instance == null || Islands.Instance.Unlaid == 0;', { seconds: 120, every: 500, what: 'the island raised' }).catch(() => { });
    await measure(name, away, aside);
  }
  done = true;
} catch (e) { editor.fail(e); }
finally {
  await editor.evaluate('SoundMeter.Measuring = false; return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
}
process.exit(done ? 0 : 1);
