#!/usr/bin/env node
// A storm's swell before the storm, in play (B115): Play mode in the open Editor, aboard off the village and then at the open sea's skip point (past the home waters, where storms come); at each the storm swells the sea has taken in (Sea.Storms: how high, how long a period, the way they run against the way to their storm, how far off it is), and how high the storm swell's waves stand in what is drawn and floated (SeaWaves, the waves tagged as a storm's).
import * as editor from '../../lib/editor.mjs';

const usage = 'node tools/measure/sea/storm-swell.mjs';
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const r = async (code) => editor.text(await editor.evaluate(code, { timeoutSeconds: 300 }));

const read = `var sea = SeaInScene.Handed.InScene; var st = sea.Storms; var w = sea.Waves; var inv = System.Globalization.CultureInfo.InvariantCulture;
var cam = Sailor.Mine.transform.position; var view = new UnityEngine.Vector2(cam.x, cam.z);
float drawn = 0f; int n = 0; for (int i = 0; i < w.drawn; i++) if (StormSwell.IsStormWave(w.waves[i].tag)) { drawn += w.waves[i].a * w.waves[i].a; n++; }
var sb = new System.Text.StringBuilder(); sb.Append(string.Format(inv, "{0} storm swells, {1} waves drawn, {2:0.00} m high in all (sea {3:0.00} m)", st.count, n, 4f * UnityEngine.Mathf.Sqrt(drawn * 0.5f), w.SignificantHeight));
for (int i = 0; i < st.count; i++) { var s = st.swells[i]; var to = s.storm - view; float runs = UnityEngine.Mathf.Atan2(-s.toward.x, -s.toward.y) * UnityEngine.Mathf.Rad2Deg, bears = UnityEngine.Mathf.Atan2(to.x, to.y) * UnityEngine.Mathf.Rad2Deg;
sb.Append(string.Format(inv, "; from {0:0} deg, the storm bearing {1:0} deg ({2:0} off), {3:0.0} km away, {4:0.00} m, {5:0.0} s period, overhead in {6:0} min of the weather", (runs + 360f) % 360f, (bears + 360f) % 360f, UnityEngine.Mathf.Abs(UnityEngine.Mathf.DeltaAngle(runs, bears)), to.magnitude / 1000f, s.drawn, s.period, (s.overheadAt - Storms.Clock(Pace.WeatherNow, Pace.Settings)) / 60.0)); }
return sb.ToString();`;

try {
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && SeaInScene.Handed.InScene != null && GameClock.Time > 4f' });
  await editor.seconds(6);
  console.log(`off the village: ${await r(read)}`);
  await editor.begun();
  await r('Castaway.Instance.SkipToOpenSea(); return 1;');
  await editor.seconds(8);
  console.log(`at the open sea's skip point: ${await r(read)}`);
  await editor.stopPlay();
} catch (e) { editor.fail(e); }
