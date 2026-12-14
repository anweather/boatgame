#!/usr/bin/env node
// A freak wave at the ship in a great storm (B292), in the open Editor's Play mode: the sea held at a great storm's (the sky no longer driving it, its waves settled at once), the ship laid in deep water head to sea (or --beam, beam-on) with a player on her deck and her heading held as a helmsman would (turned about the vertical alone) until 4 s after the peak, a freak wave raised as the storm's watch raises one (Meteors.StormRogue, freak), peaking where she will be; filmed from the deck looking up the wind, with her heel, the water in her and the crests aboard read every frame.
import { mkdirSync, rmSync, readdirSync, writeFileSync, copyFileSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/play/freak.mjs <folder> [--beam] [--wind 5.5]
    films a freak wave at the ship from her deck into <folder> (freak-head.mp4 or freak-beam.mp4, stills and a log)`;
const args = process.argv.slice(2);
if (!args[0] || args[0] === '--help' || args[0] === '-h') { console.log(usage); process.exit(args[0] ? 0 : 1); }
const out = path.resolve(args[0]);
const beam = args.includes('--beam');
const wind = Number(args[args.indexOf('--wind') + 1] && args.includes('--wind') ? args[args.indexOf('--wind') + 1] : 5.5);
const name = beam ? 'freak-beam' : 'freak-head';
const W = 1280, H = 720;

const r = async (code) => editor.text(await editor.evaluate(code, { timeoutSeconds: 120 }));
const pre = `var inv = System.Globalization.CultureInfo.InvariantCulture; var ship = OwnRafts.Instance.ship; var sea = SeaInScene.Handed.InScene; var s = Sailor.Mine; var up = UnityEngine.Vector3.up; var m = Meteors.Here;`;
const hold = `SkyInScene.Handed.InScene.driveSea = false; var hw = sea.weather; if (hw.windStrength != ${wind}f) { hw.windStrength = ${wind}f; hw.seaBelow = 0f; sea.weather = hw; sea.SettleWaves(); }`;
const gameSeconds = async (n) => { const t = Number(await r('return GameClock.Time;')); await editor.until(`${pre} ${hold} return GameClock.Time >= ${t + n}f;`, { seconds: n * 40 + 120, every: 500, what: `${n} s of play` }); };

try {
  await take('freak');
  mkdirSync(out, { recursive: true });
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && OwnRafts.Instance != null && SeaInScene.Handed.InScene != null' });
  await editor.gizmos(false);
  await r(`${pre} SkyInScene.Handed.InScene.SetHour(13f); ${hold} System.AppDomain.CurrentDomain.SetData("b292.raised", null); return 1;`);
  await editor.seconds(3);
  await r(`${pre} ship.gameObject.SetActive(true); OwnRafts.Instance.ShipForMe(); return 1;`);
  await gameSeconds(4);
  const storm = await r(`${pre} return string.Format(inv, "{0:0.00} {1:0.00} {2}", sea.weather.SeaStrength, sea.Waves.SignificantHeight, StormRoguesComing.Great(sea.weather.SeaStrength));`);
  console.log(`storm: the sea's strength, its significant height, great: ${storm}`);
  const laid = await r(`${pre} ship.Afloat.HeldBy = null; ship.Afloat.ShowTie(null, 0f);
float Deep(UnityEngine.Vector3 q) => sea.level - (Islands.Instance != null ? Islands.Instance.HeightAt(new UnityEngine.Vector2(q.x, q.z)) : -999f);
var cam = UnityEngine.Camera.main.transform.position; var at = cam; bool found = false;
for (int k = 0; k < 48 && !found; k++) { float a = k * 30f * UnityEngine.Mathf.Deg2Rad; float rr = 200f + 60f * (k / 12); var q = cam + new UnityEngine.Vector3(UnityEngine.Mathf.Sin(a), 0f, UnityEngine.Mathf.Cos(a)) * rr; bool deep = true; for (int i = -6; i <= 6 && deep; i++) for (int j = -6; j <= 6 && deep; j++) if (Deep(q + new UnityEngine.Vector3(i * 40f, 0f, j * 40f)) < 25f) deep = false; if (deep) { at = q; found = true; } }
if (!found) return "no deep water";
at.y = sea.level; var wnd = sea.WindAt(at); var down = new UnityEngine.Vector3(wnd.x, 0f, wnd.z).normalized; if (down.sqrMagnitude < 0.5f) down = UnityEngine.Vector3.forward;
var heading = ${beam ? 'new UnityEngine.Vector3(down.z, 0f, -down.x)' : '-down'};
var turned = UnityEngine.Quaternion.LookRotation(heading, up); at = ship.Afloat.Floating(SeaInScene.Handed, at); turned = ship.Afloat.Level(SeaInScene.Handed, at, turned); Castaway.Instance.Place(ship, at, turned); ship.Afloat.Stir();
s.Board(ship, ship.transform.TransformPoint(ShipPlan.Peg + new UnityEngine.Vector3(0.6f, 0f, 0f)));
System.AppDomain.CurrentDomain.SetData("b292.down", down);
return string.Format(inv, "the ship at ({0:0}, {1:0}), the wind toward ({2:0.00}, {3:0.00}), she heads ({4:0.00}, {5:0.00}), {6:0} m of water under her", at.x, at.z, down.x, down.z, heading.x, heading.z, Deep(at));`);
  console.log(laid);
  if (laid === 'no deep water') throw new Error(laid);
  await gameSeconds(12);
  const raised = await r(`${pre} ${hold} var down = (UnityEngine.Vector3)System.AppDomain.CurrentDomain.GetData("b292.down"); float hs = sea.Waves.SignificantHeight; double toPeak = StormRogues.SecondsToPeak(hs);
if (System.AppDomain.CurrentDomain.GetData("b292.raised") is string once) return once; var watch = UnityEngine.Object.FindFirstObjectByType<StormRoguesComing>(); var at = ship.transform.position + watch.Drift(ship) * (float)toPeak; int before = m.Rogues.Count; int freaks = m.Freaks;
m.StormRogue(new UnityEngine.Vector3(at.x, 0f, at.z), new UnityEngine.Vector2(down.x, down.z), hs, m.TickNow, true);
if (m.Rogues.Count == before) return "none"; var w = m.Rogues[m.Rogues.Count - 1]; System.AppDomain.CurrentDomain.SetData("b292.wave", w);
var said = string.Format(inv, "{0:0.0} {1:0.0} {2} {3:0.00}", toPeak, hs, m.Freaks - freaks, w.Length); System.AppDomain.CurrentDomain.SetData("b292.raised", said); return said;`);
  if (raised === 'none') throw new Error('no freak wave raised');
  const [toPeak, hs, freakCount] = raised.split(' ').map(Number);
  console.log(`raised: a freak wave peaking in ${toPeak} s, the sea ${hs} m (freaks raised ${freakCount})`);

  const frames = path.join(out, `${name}-frames`);
  rmSync(frames, { recursive: true, force: true });
  mkdirSync(frames, { recursive: true });
  const d = frames.replace(/\\/g, '/');
  await r(`${pre} if (UnityEngine.GameObject.Find("B292 deck") != null) return 0; var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false; var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false;
var g = new UnityEngine.GameObject("B292 deck"); var c = g.AddComponent<UnityEngine.Camera>(); c.CopyFrom(UnityEngine.Camera.main); c.fieldOfView = 70f; c.farClipPlane = 20000f; c.targetTexture = new UnityEngine.RenderTexture(${W}, ${H}, 24); c.enabled = false;
var tex = new UnityEngine.Texture2D(${W}, ${H}, UnityEngine.TextureFormat.RGB24, false); var down = (UnityEngine.Vector3)System.AppDomain.CurrentDomain.GetData("b292.down");
var wv = (WaveGroup)System.AppDomain.CurrentDomain.GetData("b292.wave"); var rec = new System.Collections.Generic.List<string>(); System.AppDomain.CurrentDomain.SetData("b292.rec", rec); System.AppDomain.CurrentDomain.SetData("b292.film", true); double t0 = GameClock.World;
System.Collections.IEnumerator Run() { UnityEngine.Time.captureFramerate = 30; int n = 0; var want = UnityEngine.Quaternion.LookRotation(${beam ? 'new UnityEngine.Vector3(down.z, 0f, -down.x)' : '-down'}, up).eulerAngles.y;
for (int i = 0; i < 9000 && (bool)System.AppDomain.CurrentDomain.GetData("b292.film"); i++) { yield return new UnityEngine.WaitForEndOfFrame();
 if (GameClock.World - t0 < ${toPeak} + 4.0) { var e = ship.Body.rotation.eulerAngles; ship.Body.rotation = UnityEngine.Quaternion.Euler(e.x, want, e.z); var av = ship.Body.angularVelocity; av.y = 0f; ship.Body.angularVelocity = av; }
 if (i % 3 != 0) continue;

 var sp = ship.transform.position; double world = GameClock.World;
 rec.Add(string.Format(inv, "{0:0.00} {1:0.00} {2:0.00} {3:0.00} {4:0.000} {5} {6:0.00}", world - t0, UnityEngine.Mathf.Asin(UnityEngine.Mathf.Clamp(ship.transform.right.y, -1f, 1f)) * UnityEngine.Mathf.Rad2Deg, UnityEngine.Mathf.Asin(UnityEngine.Mathf.Clamp(ship.transform.forward.y, -1f, 1f)) * UnityEngine.Mathf.Rad2Deg, ship.Bilge != null ? ship.Bilge.Water : 0f, SeaHeightSources.HeightAt(sp, world), m.CrestsAboard, UnityEngine.Vector3.Angle(ship.transform.up, up)) + string.Format(inv, " {0:0.0} {1:0.00} {2:0.00}", new UnityEngine.Vector2(sp.x - (float)wv.X, sp.z - (float)wv.Z).magnitude, SeaHeightSources.BreakingAt(sp, world), SeaHeightSources.Deck.Reach));
 var eye = ship.transform.TransformPoint(new UnityEngine.Vector3(0f, ship.design.depth + 1.7f, ${beam ? '0f' : 'ship.design.length * 0.2f'})); var look = -down; look.y = 0.02f;
 g.transform.SetPositionAndRotation(eye, UnityEngine.Quaternion.LookRotation(look, up)); c.Render(); UnityEngine.RenderTexture.active = c.targetTexture; tex.ReadPixels(new UnityEngine.Rect(0, 0, ${W}, ${H}), 0, 0); tex.Apply(); System.IO.File.WriteAllBytes("${d}/f" + n.ToString("00000") + ".jpg", tex.EncodeToJPG(85)); n++; }
 UnityEngine.RenderTexture.active = null; UnityEngine.Time.captureFramerate = 0; }
fm.StartCoroutine(Run()); return 1;`);
  await gameSeconds(Math.ceil(toPeak) + 20);
  await r('System.AppDomain.CurrentDomain.SetData("b292.film", false); return 1;');
  await editor.seconds(1);
  await r('UnityEngine.Time.captureFramerate = 0; var g = UnityEngine.GameObject.Find("B292 deck"); if (g != null) UnityEngine.Object.Destroy(g); return 1;');
  const rows = (await r('return string.Join("\\n", (System.Collections.Generic.List<string>)System.AppDomain.CurrentDomain.GetData("b292.rec"));')).split('\n').map((l) => l.split(' ').map(Number));
  writeFileSync(path.join(out, `${name}-log.txt`), 't heel pitch water waveAtShip crestsAboard tilt fromFocus breaking deckReach\n' + rows.map((x) => x.join(' ')).join('\n') + '\n');
  const file = path.join(out, `${name}.mp4`);
  const made = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '10', '-i', `${frames}/f%05d.jpg`, '-vf', 'scale=1280:-2', '-c:v', 'libx264', '-preset', 'slow', '-crf', '28', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', file], { stdio: 'inherit' });
  const all = readdirSync(frames).sort();
  for (const before of [20, 10, 5, 0, -4]) {
    const i = Math.max(0, Math.min(all.length - 1, Math.round((toPeak - before) * 10)));
    copyFileSync(path.join(frames, all[i]), path.join(out, `${name}-${before}s.jpg`));
  }
  const tilt = Math.max(...rows.map((x) => x[6]));
  const heel = Math.max(...rows.map((x) => Math.abs(x[1])));
  const water0 = rows[0][3], water = Math.max(...rows.map((x) => x[3]));
  const crests = rows[rows.length - 1][5] - rows[0][5];
  const wave = rows.map((x) => x[4]);
  const broke = Math.max(...rows.map((x) => x[8])), reach = Math.max(...rows.map((x) => x[9]));
  const peakRow = rows[Math.min(rows.length - 1, Math.round(toPeak * 10))];
  console.log(`film: ${file} ${made.status === 0 ? `${all.length} frames` : 'ffmpeg failed'}`);
  console.log(`the wave under her: ${Math.min(...wave).toFixed(1)} to ${Math.max(...wave).toFixed(1)} m; she heeled ${heel.toFixed(0)} degrees at most, tilted ${tilt.toFixed(0)} from upright; water in her ${water0.toFixed(2)} to ${water.toFixed(2)} m3; crests aboard ${crests}; breaking at her ${broke.toFixed(2)} at most, the deck break's reach ${reach.toFixed(2)} m; at the peak she was ${peakRow ? peakRow[7] : '?'} m from its focus; ${tilt > 90 ? 'CAPSIZED' : 'upright'}`);
} catch (e) { editor.fail(e); }
finally {
  await editor.evaluate('System.AppDomain.CurrentDomain.SetData("b292.film", false); UnityEngine.Time.captureFramerate = 0; return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
}
