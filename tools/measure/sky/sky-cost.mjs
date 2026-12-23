#!/usr/bin/env node
// Where the sky's milliseconds go (#1647), in an open Editor's Play mode: the frame by the clock at all-sunset and all-noon with one thing changed at a time. It lives on the branch measure/1647-mac-sky with the switches it uses (Sky.SkipShadow, CloudFeature.SkipLine and SkipTrace, the _Measure numbers and the keywords BARE and BARE_FLUFF), never in develop.
// node tools/measure/sky/sky-cost.mjs 1280x720 "" out.json all-sunset,all-noon off,fluff      (the second: only the rows whose names begin so, e.g. "a.,e.,t.")
import { writeFileSync, readdirSync } from 'node:fs';
import * as editor from '../../lib/editor.mjs';
const patient = async (f) => { for (let k = 0; ; k++) try { return await f(); } catch (e) { if (k > 40 || !/timed out|timeout|abort|fetch failed/i.test(String(e))) throw e; await new Promise((z) => setTimeout(z, 3000)); } };
const say = async (code) => patient(async () => editor.text(await editor.evaluate(code)));
const frames = (n) => patient(() => editor.frames(n));
const [, , size = '960x540', only = '', out = '/dev/null', viewsAsked = 'all-sunset,all-noon', looksAsked = 'off,fluff'] = process.argv;
const [W, H] = size.split('x').map(Number);
const views = { 'all-noon': [12, [455.7, 1.7, 372.2], [348, 261], 70, 0.5, 0.2, 0.3], 'all-sunset': [17.8, [-83.4, 2, -4321.3], [352, 269.3], 70, 0.5, 0.3, 0.3] };
const feature = 'foreach (var f in UnityEngine.Resources.FindObjectsOfTypeAll<CloudFeature>()) f.scale =';
const reset = `Sky.noProbe = false; Sky.SkipShadow = false; CloudFeature.SkipLine = CloudFeature.SkipTrace = false; ${feature} 0.5f; foreach (var n in new[] { "_MeasureLight", "_MeasureRain", "_MeasureRays", "_MeasureMarch", "_MeasureDense" }) UnityEngine.Shader.SetGlobalFloat(n, 0f); var c = UnityEngine.Camera.main; c.cullingMask = -1; var pp = c.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>(); pp.renderPostProcessing = true; CirrusCombed.On = false; UnityEngine.Shader.DisableKeyword("BARE"); UnityEngine.Shader.DisableKeyword("BARE_FLUFF");`;
const g = (n) => `UnityEngine.Shader.SetGlobalFloat("${n}", 1f);`;
const cases = { 'a. as it is': '', 'b. the reflection probe not drawn again': 'Sky.noProbe = true;', "c. the clouds' shadow picture not drawn again": 'Sky.SkipShadow = true;', "d. the haze line's pass not drawn": 'CloudFeature.SkipLine = true;', 'e. the cloud trace not run, its last picture kept': 'CloudFeature.SkipTrace = true;', 'f. the trace at half its size again each way': `${feature} 0.25f;`, 'g. the march toward the light cut to one step': g('_MeasureLight'), 'h. the sea and all else hidden, the sky only': 'c.cullingMask = 0;', 'i. the glow and other post effects off': 'pp.renderPostProcessing = false;', 'j. the rain march in the trace off': g('_MeasureRain'), "k. the sun's rays in the trace off": g('_MeasureRays'), 'l. the cloud march itself off (rain and rays still on)': g('_MeasureMarch'), 'm. the high wisps on (-cirrus-combed)': 'CirrusCombed.On = true;', 'n. b, c, d and e together': 'Sky.noProbe = true; Sky.SkipShadow = true; CloudFeature.SkipLine = CloudFeature.SkipTrace = true;', 'o. n with the sky only and no post effects': 'Sky.noProbe = true; Sky.SkipShadow = true; CloudFeature.SkipLine = CloudFeature.SkipTrace = true; c.cullingMask = 0; pp.renderPostProcessing = false;', 'p. at most 110 steps a ray': 'UnityEngine.Shader.SetGlobalFloat("_MeasureMarch", 111f);', 'q. at most 55 steps a ray': 'UnityEngine.Shader.SetGlobalFloat("_MeasureMarch", 56f);', 'r. at most 28 steps a ray': 'UnityEngine.Shader.SetGlobalFloat("_MeasureMarch", 29f);', 's. every step taken, the heaps left out': g('_MeasureDense'), 't. as it is, the unused looks compiled out': 'UnityEngine.Shader.EnableKeyword(CloudFluff.Strength > 0f ? "BARE_FLUFF" : "BARE");', 'u. t at half its size again each way': `UnityEngine.Shader.EnableKeyword(CloudFluff.Strength > 0f ? "BARE_FLUFF" : "BARE"); ${feature} 0.25f;`, 'a again': '' };
const events = () => readdirSync('/Library/Logs/DiagnosticReports').filter((f) => /gpuEvent/.test(f)).length;
if (!(await editor.playing())) await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Village.Instance != null && Islands.Instance != null && SkyInScene.Handed.InScene != null', seconds: 300 });
await say(`CloudFluff.Strength = CloudSea.Strength = Sky.GoldStrength = Sky.RimStrength = Sky.SunsetBlueStrength = 0f; GameClock.AskSource("quick", GameClock.Rank.Measurer, () => 2400.0); var h = UnityEngine.Object.FindFirstObjectByType<Helm>(); if (h != null) { h.Aboard(false); h.overview.enabled = false; }
var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false; UnityEngine.QualitySettings.vSyncCount = 0; UnityEngine.Application.targetFrameRate = -1;
var rt = new UnityEngine.RenderTexture(${W}, ${H}, 32, UnityEngine.RenderTextureFormat.DefaultHDR) { name = "timing" }; UnityEngine.Camera.main.targetTexture = rt; return 1;`);
async function timed(n = 48) {
  await frames(24); const from = await say('UnityEngine.FrameTimingManager.CaptureFrameTimings(); return UnityEngine.Time.realtimeSinceStartupAsDouble.ToString("R", System.Globalization.CultureInfo.InvariantCulture) + " " + UnityEngine.Time.frameCount;'); await frames(n); const till = await say('return UnityEngine.Time.realtimeSinceStartupAsDouble.ToString("R", System.Globalization.CultureInfo.InvariantCulture) + " " + UnityEngine.Time.frameCount;');
  const [t0, f0] = from.split(' ').map(Number), [t1, f1] = till.split(' ').map(Number), clock = ((t1 - t0) * 1000) / Math.max(1, f1 - f0);
  const r = await say(`UnityEngine.FrameTimingManager.CaptureFrameTimings(); var t = new UnityEngine.FrameTiming[${n}]; uint n = UnityEngine.FrameTimingManager.GetLatestTimings(${n}, t); var sb = new System.Text.StringBuilder(); for (int i = 0; i < n; i++) sb.Append(t[i].gpuFrameTime.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + " "); return sb.ToString();`);
  const a = r.trim().split(/\s+/).map(Number).filter((x) => x > 0).sort((x, y) => x - y); return { clock, mean: a.reduce((x, y) => x + y, 0) / Math.max(1, a.length), median: a[a.length >> 1], n: a.length };
}
const all = {};
for (const v of viewsAsked.split(',')) for (const look of looksAsked.split(',')) {
  const [hour, p, e, fov, hum, over, cir] = views[v];
  await say(`${reset} CloudFluff.Strength = ${look === 'fluff' ? 1 : 0}f; var sky = SkyInScene.Handed.InScene; sky.SetHour(${hour}f); sky.force = new WeatherCells.Local { humidity = ${hum}f, overcast = ${over}f, cirrus = ${cir}f }; c.transform.position = new UnityEngine.Vector3(${p.map((x) => x + 'f').join(', ')}); c.transform.rotation = UnityEngine.Quaternion.Euler(${e[0]}f, ${e[1]}f, 0f); c.fieldOfView = ${fov}f; return 1;`);
  await frames(40);
  for (let k = 0; k < 300; k++) { if (/false/i.test(await say('return UnityEditor.ShaderUtil.anythingCompiling.ToString();').catch(() => 'true'))) break; await new Promise((z) => setTimeout(z, 500)); }
  const rows = (all[`${v}, ${look}`] = {});
  for (const [name, code] of Object.entries(cases)) {
    if (only && !only.split(',').some((o) => name.startsWith(o))) continue;
    await say(`${reset} ${code} return 1;`);
    if (/EnableKeyword/.test(code)) { await frames(4); for (let k = 0; k < 600; k++) { if (/false/i.test(await say('return UnityEditor.ShaderUtil.anythingCompiling.ToString();'))) break; await new Promise((z) => setTimeout(z, 500)); } }
    const r = await timed(); rows[name] = r; console.log(`${v} ${look} | ${name}: mean ${r.mean.toFixed(1)}, median ${r.median?.toFixed(1)} ms (${r.n} frames), by the clock ${r.clock.toFixed(1)} ms a frame`);
    if (events() > Number(process.env.EVENTS ?? 1e9)) { console.log('the card failed, stopped'); process.exit(1); }
  }
}
await say(`${reset} CloudFluff.Strength = 0f; c.targetTexture = null; return 1;`);
writeFileSync(out, JSON.stringify({ size, all }, null, 1)); process.exit(0);
