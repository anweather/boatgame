#!/usr/bin/env node
// The surf in a great city (S03), in the open Editor's Play mode: the city's own scene (Mawas, bone:13, by default) played, the player stood at its quay, 100 m in from the quay toward the market, in the market and on its wall, then the sailing scene's starting beach for comparison (as tools/measure/sound/sound.mjs stands there), at 11:00; at each the surf's level and everything heard over 10 s of play (the sound meter's own mix, dB), and the land between the ears and the breaking water. --before: as before S03, the city's land sheltering nothing. --record <folder>: city-walk.wav, the walk from the quay to the market as heard.
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/sound/city-surf.mjs [--at bone:13] [--before] [--record <folder>] [--seconds 10]';
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : d; };
const at = flag('--at', 'bone:13');
const record = flag('--record', null);
const before = args.includes('--before');
const span = Number(flag('--seconds', '10'));
const city = 'Assets/Boat/Scenes/Modules/City.unity';
const world = 'Assets/Boat/Scenes/SailingTest.unity';
const inv = 'System.Globalization.CultureInfo.InvariantCulture';
const pre = `var c = CityScene.Instance; var p = c != null ? c.Plan : null; var s = Sailor.Mine; var m = SoundMeter.Instance; var inv = ${inv};`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`, { timeoutSeconds: 120 }));
const gameSeconds = async (n) => { const t = Number(await ev('return GameClock.Time;')); await editor.until(`return GameClock.Time >= ${t + n}f;`, { seconds: n * 10 + 60, every: 300, what: `${n} s of play` }); };
const standCity = (where) => `${where} var g = c.World(new UnityEngine.Vector3(e2.x, c.GroundLocal(e2), e2.y)); s.enabled = true; s.Fly(false); s.Strand(g, 0f); s.TestLook(() => null); s.TestMove(UnityEngine.Vector2.zero); return 1;`;

const rows = [];
async function measure(name) {
  await gameSeconds(3);
  await ev('SoundMeter.Measuring = true; m.BeginStretch(); return 1;');
  await gameSeconds(span);
  const [surf, all] = (await ev('return string.Format(inv, "{0:0.0}|{1:0.0}", m.StretchGroupDb("Surf"), m.StretchMeanDb);')).split('|').map(Number);
  const between = await ev('var e = UnityEngine.Camera.main.transform.position; return Sounds.LandBetween != null ? "" : "no city";');
  rows.push({ name, surf, all });
  console.log(`  ${name.padEnd(34)} the surf ${surf.toFixed(1)} dB, all heard ${all.toFixed(1)} dB${between ? ` (${between})` : ''}`);
}

let done = false;
try {
  await take('city-surf.mjs');
  await editor.ready();
  if (await editor.playing()) await editor.stopPlay();
  await editor.evaluate(`System.Environment.SetEnvironmentVariable("BOAT_CITY_AT", "${at}"); UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${city}"); return 1;`);
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 1f && CityScene.Instance != null' });
  await editor.until('return CityScene.Instance.Arrived && SoundMeter.Instance != null;', { seconds: 300, every: 1000, what: 'the city laid and the player on its quay' });
  await ev('SkyInScene.Handed.InScene.ShiftHour(UnityEngine.Mathf.Repeat(11f - SkyInScene.Handed.InScene.hour, 24f)); return 1;');
  if (before) await ev('Sounds.LandBetween = null; return 1;');
  console.log(`${before ? "before S03 (the city's land shelters nothing): " : ''}the city of ${await ev('return p.name;')}:`);
  const quay = 'var q = c.QuayMiddle(); var e2 = new UnityEngine.Vector2(q.x - c.Centre.x, q.z - c.Centre.y);';
  const inward = 'var q = c.QuayMiddle(); var q2 = new UnityEngine.Vector2(q.x - c.Centre.x, q.z - c.Centre.y); var e2 = q2 + (p.market - q2).normalized * 100f;';
  const market = 'var e2 = p.market;';
  const wall = 'var rl = p.wall != null && p.wall.runs.Count > 0 ? p.wall.runs[0].line : null; var e2 = rl != null ? rl[rl.Count / 2] : p.market;';
  for (const [name, where] of [['its quay', quay], ['100 m in from the quay', inward], ['its market', market], ['on its wall', wall]]) {
    await ev(standCity(where));
    await measure(name);
  }
  if (record) {
    await ev(standCity(quay));
    await gameSeconds(2);
    await ev(`m.Record(@"${path.resolve(record, 'city-walk.wav').replace(/\\/g, '/')}", 40f); return 1;`);
    for (let k = 1; k <= 40; k++) {
      await ev(`var q = c.QuayMiddle(); var q2 = new UnityEngine.Vector2(q.x - c.Centre.x, q.z - c.Centre.y); var e2 = UnityEngine.Vector2.Lerp(q2, p.market, ${k / 40}f); var g = c.World(new UnityEngine.Vector3(e2.x, c.GroundLocal(e2), e2.y)); s.Strand(g, 0f); return 1;`);
      await gameSeconds(1);
    }
    console.log(`  recorded ${path.resolve(record, 'city-walk.wav')}: the quay to the market in 40 s`);
  }
  await editor.stopPlay();
  await editor.evaluate(`System.Environment.SetEnvironmentVariable("BOAT_CITY_AT", null); UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${world}"); return 1;`);
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && Castaway.Instance != null && SoundMeter.Instance != null' });
  await editor.evaluate('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the start ready on the beach' });
  await ev('SkyInScene.Handed.InScene.SetHour(11f); s.TestTake(null, UnityEngine.Vector2.zero); s.TestLook(() => null); s.TestMove(UnityEngine.Vector2.zero); return 1;');
  await measure('the starting beach');
  done = true;
} catch (e) { editor.fail(e); }
finally {
  await editor.evaluate('SoundMeter.Measuring = false; return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.evaluate(`System.Environment.SetEnvironmentVariable("BOAT_CITY_AT", null); if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().path != "${world}") UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${world}"); return 1;`).catch(() => { });
}
process.exit(done ? 0 : 1);
