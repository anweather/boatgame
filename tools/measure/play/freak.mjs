#!/usr/bin/env node
// A freak wave at the ship in a great storm (B292), in the open Editor's Play mode: the sea held at a great storm's (the sky no longer driving it, its waves settled at once), the ship laid in deep water head to sea (or --beam, beam-on; --steer, under sail with her tiller lashed, open water along her course, the wave aimed by her steady drift; --cone, bow to the sea on her streamed sea anchor, B415) with a player on her deck and her heading held as a helmsman would, turned about her own mast's axis as her rudder turns her (#1511: turned about the world's vertical, a ship pitched 50 to 60 degrees was rolled over by the hold itself) until 4 s after the peak, a freak wave raised as the storm's watch raises one (Meteors.StormRogue with its fate, B490: breaking aboard, or with --rolls rolling under her), peaking where she will be; filmed from the deck looking up the wind, with her heel, the water in her and the crests aboard read every frame.
import { mkdirSync, rmSync, readdirSync, writeFileSync, copyFileSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/play/freak.mjs <folder> [--beam | --steer [--off 50] [--sail 0.3] | --cone [--battened]] [--wind 5.5] [--deep 25] [--spot 0] [--rolls] [--odds 0.55] [--free] [--slosh 0.8]
    films a freak wave at the ship from her deck into <folder> (freak-head.mp4, freak-beam.mp4 or freak-steered.mp4, stills and a log)
    --steer: no hand on her heading but her own; laid --off degrees off the wind with --sail of her canvas ordered and her tiller lashed, as a player holds her
    --cone: head to sea under bare poles, her sea anchor streamed off the bow on its whole line (as a hand on the anchor leaves it); --battened: her hatch battened down by a hand first (B415)
    --rolls: its crest settled to roll under her, not break aboard (B490: the chance is only whether it breaks, settled in its last 15 s); --odds: the odds its crest's white shows while it waits
    --deep: the least depth of water round her (m); --spot: the how-manyth such place from the player (0 the nearest)
    with --cone her drift is measured over 90 s, riding to the cone she surges with each sea
    --free: her heading not held at all; --slosh: the share of the water below that runs to her low side (Bilge.sloshes)`;
const args = process.argv.slice(2);
if (!args[0] || args[0] === '--help' || args[0] === '-h') { console.log(usage); process.exit(args[0] ? 0 : 1); }
const out = path.resolve(args[0]);
const beam = args.includes('--beam');
const cone = args.includes('--cone');
const steer = args.includes('--steer') || cone;
const opt = (k, d) => (args.includes(k) ? Number(args[args.indexOf(k) + 1]) : d);
const off = opt('--off', cone ? 0 : 50), sail = opt('--sail', cone ? 0 : 0.3), deepest = opt('--deep', 25), spot = opt('--spot', 0);
const battened = args.includes('--battened');
const rolls = args.includes('--rolls');
const free = args.includes('--free');
const slosh = args.includes('--slosh') ? Number(args[args.indexOf('--slosh') + 1]) : null;
const odds = opt('--odds', 0.55);
const wind = Number(args[args.indexOf('--wind') + 1] && args.includes('--wind') ? args[args.indexOf('--wind') + 1] : 5.5);
const name = (beam ? 'freak-beam' : steer ? 'freak-steered' : 'freak-head') + (rolls ? '-rolls' : '');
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
var cam = UnityEngine.Camera.main.transform.position; var at = cam; bool found = false; int skip = ${spot};
var wind0 = sea.WindAt(cam); var ahead = UnityEngine.Quaternion.AngleAxis(${off}f, up) * -new UnityEngine.Vector3(wind0.x, 0f, wind0.z).normalized;
for (int k = 0; k < ${steer ? 240 : 48} && !found; k++) { float a = k * 30f * UnityEngine.Mathf.Deg2Rad; float rr = 200f + ${steer ? 150 : 60}f * (k / 12); var q = cam + new UnityEngine.Vector3(UnityEngine.Mathf.Sin(a), 0f, UnityEngine.Mathf.Cos(a)) * rr; bool deep = true; for (int i = -6; i <= 6 && deep; i++) for (int j = -6; j <= 6 && deep; j++) if (Deep(q + new UnityEngine.Vector3(i * 40f, 0f, j * 40f)) < ${deepest}f) deep = false; ${steer ? 'for (int i = 0; i <= 40 && deep; i++) for (int j = -2; j <= 2 && deep; j++) if (Deep(q + ahead * (i * 40f) + new UnityEngine.Vector3(ahead.z, 0f, -ahead.x) * (j * 60f)) < 25f) deep = false; ' : ''}if (deep && skip-- <= 0) { at = q; found = true; } }
if (!found) return "no deep water";
at.y = sea.level; var wnd = sea.WindAt(at); var down = new UnityEngine.Vector3(wnd.x, 0f, wnd.z).normalized; if (down.sqrMagnitude < 0.5f) down = UnityEngine.Vector3.forward;
var heading = ${beam ? 'new UnityEngine.Vector3(down.z, 0f, -down.x)' : steer ? `UnityEngine.Quaternion.AngleAxis(${off}f, up) * -down` : '-down'};
var turned = UnityEngine.Quaternion.LookRotation(heading, up); at = ship.Afloat.Floating(SeaInScene.Handed, at); turned = ship.Afloat.Level(SeaInScene.Handed, at, turned); Castaway.Instance.Place(ship, at, turned); ship.Afloat.Stir();
s.Board(ship, ship.transform.TransformPoint(ShipPlan.Peg + new UnityEngine.Vector3(0.6f, 0f, 0f)));${cone ? ` ship.Step.Orders.Set(0f); ship.Step.ConeOnLine = true; ship.Step.SeaAnchor.Restore(ship.transform.TransformPoint(ship.Step.SeaAnchor.stem) - down * ship.Step.SeaAnchor.line, ship.Step.SeaAnchor.line); ship.Gear.Batten(${battened});` : steer ? ` ship.Step.Orders.Set(${sail}f); ship.Helm.Peg(true);` : ''}
System.AppDomain.CurrentDomain.SetData("b292.down", down);
return string.Format(inv, "the ship at ({0:0}, {1:0}), the wind toward ({2:0.00}, {3:0.00}), she heads ({4:0.00}, {5:0.00}), {6:0} m of water under her", at.x, at.z, down.x, down.z, heading.x, heading.z, Deep(at));`);
  console.log(laid);
  if (slosh !== null) console.log(await r(`${pre} ship.Bilge.sloshes = ${slosh}f; return "the water below sloshes " + ship.Bilge.sloshes.ToString(inv);`));
  if (laid === 'no deep water') throw new Error(laid);
  if (steer) await gameSeconds(40);
  if (steer) await r(`${pre} System.AppDomain.CurrentDomain.SetData("b415.from", ship.transform.position); System.AppDomain.CurrentDomain.SetData("b415.at", GameClock.World); return 1;`);
  await gameSeconds(cone ? 90 : steer ? 30 : 12);
  if (steer) console.log(await r(`${pre} ${hold} var down = (UnityEngine.Vector3)System.AppDomain.CurrentDomain.GetData("b292.down"); var f = ship.transform.forward; f.y = 0f; var v = ship.Body.linearVelocity; v.y = 0f; return string.Format(inv, "${cone ? 'cone streamed {5:0} m, taut {6}; ' : ''}steered a minute: pegged {0}, {1:0} degrees off the wind, way {2:0.0} m/s ahead, {3:0.0} m/s to leeward, heel {4:0}", ship.Helm.Pegged, UnityEngine.Vector3.Angle(f, -down), UnityEngine.Vector3.Dot(v, f.normalized), UnityEngine.Vector3.Dot(v, down), UnityEngine.Mathf.Asin(UnityEngine.Mathf.Clamp(ship.transform.right.y, -1f, 1f)) * UnityEngine.Mathf.Rad2Deg, ship.Step.SeaAnchor.Out, ship.Step.SeaAnchor.Taut);`));
  const raised = await r(`${pre} ${hold} var down = (UnityEngine.Vector3)System.AppDomain.CurrentDomain.GetData("b292.down"); float hs = sea.Waves.SignificantHeight; double toPeak = StormRogues.SecondsToPeak(hs);
if (System.AppDomain.CurrentDomain.GetData("b292.raised") is string once) return once; var watch = UnityEngine.Object.FindFirstObjectByType<StormRoguesComing>(); var drift = watch.Drift(ship);${steer ? ' var from = (UnityEngine.Vector3)System.AppDomain.CurrentDomain.GetData("b415.from"); drift = (ship.transform.position - from) / (float)(GameClock.World - (double)System.AppDomain.CurrentDomain.GetData("b415.at")); drift.y = 0f;' : ''} var at = ship.transform.position + drift * (float)toPeak; int before = m.Rogues.Count; int freaks = m.Freaks;
long rises = m.TickNow; double began = rises / (double)m.TicksPerSecond; m.StormRogue(new UnityEngine.Vector3(at.x, 0f, at.z), new UnityEngine.Vector2(down.x, down.z), hs, rises, new FreakFate(${!rolls}, began, FreakWaves.SettlesAt(began, toPeak), ${odds}f));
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
 if (${steer || free ? 'false' : 'true'} && GameClock.World - t0 < ${toPeak} + 4.0) { var u = ship.Body.rotation * UnityEngine.Vector3.up; var wd = UnityEngine.Quaternion.Euler(0f, want, 0f) * UnityEngine.Vector3.forward; var fp = UnityEngine.Vector3.ProjectOnPlane(ship.Body.rotation * UnityEngine.Vector3.forward, u); var wp = UnityEngine.Vector3.ProjectOnPlane(wd, u); if (wp.sqrMagnitude > 1e-4f) ship.Body.rotation = UnityEngine.Quaternion.AngleAxis(UnityEngine.Vector3.SignedAngle(fp, wp, u), u) * ship.Body.rotation; var av = ship.Body.angularVelocity; ship.Body.angularVelocity = av - UnityEngine.Vector3.Project(av, u); }
 if (i % 3 != 0) continue;

 var sp = ship.transform.position; double world = GameClock.World;
 rec.Add(string.Format(inv, "{0:0.00} {1:0.00} {2:0.00} {3:0.00} {4:0.000} {5} {6:0.00}", world - t0, UnityEngine.Mathf.Asin(UnityEngine.Mathf.Clamp(ship.transform.right.y, -1f, 1f)) * UnityEngine.Mathf.Rad2Deg, UnityEngine.Mathf.Asin(UnityEngine.Mathf.Clamp(ship.transform.forward.y, -1f, 1f)) * UnityEngine.Mathf.Rad2Deg, ship.Bilge != null ? ship.Bilge.Water : 0f, SeaHeightSources.HeightAt(sp, world), m.CrestsAboard, UnityEngine.Vector3.Angle(ship.transform.up, up)) + string.Format(inv, " {0:0.0} {1:0.00} {2:0.00}", new UnityEngine.Vector2(sp.x - (float)wv.X, sp.z - (float)wv.Z).magnitude, SeaHeightSources.BreakingAt(sp, world), SeaHeightSources.Deck.Reach) + string.Format(inv, " {0:0.0}", UnityEngine.Vector3.SignedAngle(-down, new UnityEngine.Vector3(ship.transform.forward.x, 0f, ship.transform.forward.z), up)));
 var eye = ship.transform.TransformPoint(new UnityEngine.Vector3(0f, ship.design.depth + 1.7f, ${beam ? '0f' : 'ship.design.length * 0.2f'})); var look = -down; look.y = 0.02f;
 g.transform.SetPositionAndRotation(eye, UnityEngine.Quaternion.LookRotation(look, up)); c.Render(); UnityEngine.RenderTexture.active = c.targetTexture; tex.ReadPixels(new UnityEngine.Rect(0, 0, ${W}, ${H}), 0, 0); tex.Apply(); System.IO.File.WriteAllBytes("${d}/f" + n.ToString("00000") + ".jpg", tex.EncodeToJPG(85)); n++; }
 UnityEngine.RenderTexture.active = null; UnityEngine.Time.captureFramerate = 0; }
fm.StartCoroutine(Run()); return 1;`);
  await gameSeconds(Math.ceil(toPeak) + 20);
  await r('System.AppDomain.CurrentDomain.SetData("b292.film", false); return 1;');
  await editor.seconds(1);
  await r('UnityEngine.Time.captureFramerate = 0; var g = UnityEngine.GameObject.Find("B292 deck"); if (g != null) UnityEngine.Object.Destroy(g); return 1;');
  const rows = (await r('return string.Join("\\n", (System.Collections.Generic.List<string>)System.AppDomain.CurrentDomain.GetData("b292.rec"));')).split('\n').map((l) => l.split(' ').map(Number));
  writeFileSync(path.join(out, `${name}-log.txt`), 't heel pitch water waveAtShip crestsAboard tilt fromFocus breaking deckReach offWind\n' + rows.map((x) => x.join(' ')).join('\n') + '\n');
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
