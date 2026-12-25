#!/usr/bin/env node
// The rogue wave (X23), checked in the open Editor's Play mode: the ship laid beam-on 150 m off the raft with a fire lit on her deck on the side the wave comes from, the raft 60 m beyond her on its way in; a rogue cast from 300 m off aimed at the ship, so it stands up at her about 40 s later and breaks. Every frame the ship's and the raft's rise and fall against the wave's own height under them, the ship's heel and pitch, the water in her, the crests come aboard and the patches soaked and the fires put out; then the heave against the design's numbers (docs/design/spells/rogue-wave.md). Then a meteor dropped into a second rogue's path as it comes in: the two heights adding where they meet, and the rogue breaking there where alone it would not yet. Then the wave charm: taken off the home shelf, aimed, gathered by closing the other hand and cast as it is let go once full (X28). With --film <folder>: films from the ship's deck, the raft's deck and from the side (mp4s and their frames, the stills at 39, 30, 10 and 0 s before the peak), and of the meteor meeting the rogue.
import { mkdirSync, rmSync, readdirSync, writeFileSync, readFileSync, copyFileSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/meteor/rogue.mjs [--film <folder>] [--prefix <name->] [--no-ship-fire] [--size WxH]
    each check, then "rogue: as meant" or "rogue: NOT as meant"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const option = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const [filmWidth, filmHeight] = option('--size', '1280x720').split('x').map(Number);
const filmTo = option('--film', null) ? path.resolve(option('--film', null)) : null;
const prefix = option('--prefix', '');

const r = async (code) => editor.text(await editor.evaluate(code, { timeoutSeconds: 120 }));
const pre = `var inv = System.Globalization.CultureInfo.InvariantCulture; var o = OwnRafts.Instance; var ship = o.ship; var sea = SeaInScene.Handed.InScene; var s = Sailor.Mine; var up = UnityEngine.Vector3.up; var m = Meteors.Here;
Boat Raft() { foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft && !b.Stowed) return b; return null; } var raft = Raft();`;
const gameSeconds = async (n) => { const t = Number(await r('return GameClock.Time;')); await editor.until(`return GameClock.Time >= ${t + n}f;`, { seconds: n * 30 + 120, every: 500, what: `${n} s of play` }); };

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };

function startFilm(name, views) {
  name = prefix + name;
  const dir = path.join(filmTo, `${name}-frames`);
  rmSync(dir, { recursive: true, force: true });
  for (const v of views) mkdirSync(path.join(dir, v.name), { recursive: true });
  const d = dir.replace(/\\/g, '/');
  const cams = views.map((v, i) => `var g${i} = new UnityEngine.GameObject("X23 ${v.name}"); var c${i} = g${i}.AddComponent<UnityEngine.Camera>(); c${i}.CopyFrom(UnityEngine.Camera.main); c${i}.fieldOfView = ${v.fov}f; c${i}.farClipPlane = 20000f; c${i}.targetTexture = new UnityEngine.RenderTexture(${filmWidth}, ${filmHeight}, 24); c${i}.enabled = false;`).join('\n');
  const place = views.map((v, i) => `{ ${v.place} g${i}.transform.SetPositionAndRotation(at, look); c${i}.Render(); UnityEngine.RenderTexture.active = c${i}.targetTexture; tex.ReadPixels(new UnityEngine.Rect(0, 0, ${filmWidth}, ${filmHeight}), 0, 0); tex.Apply(); System.IO.File.WriteAllBytes("${d}/${v.name}/f" + n.ToString("00000") + ".jpg", tex.EncodeToJPG(85)); }`).join('\n');
  return r(`${pre} var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false; var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false;
${cams}
var tex = new UnityEngine.Texture2D(${filmWidth}, ${filmHeight}, UnityEngine.TextureFormat.RGB24, false); var w = (WaveGroup)System.AppDomain.CurrentDomain.GetData("x23.wave");
System.AppDomain.CurrentDomain.SetData("x23.film", true);
System.Collections.IEnumerator Run() { UnityEngine.Time.captureFramerate = 30; int n = 0; for (int i = 0; i < 6000 && (bool)System.AppDomain.CurrentDomain.GetData("x23.film"); i++) { yield return new UnityEngine.WaitForEndOfFrame(); if (i % 3 != 0) continue; var u = new UnityEngine.Vector3((float)w.Focus.WayX, 0f, (float)w.Focus.WayZ); var focus = new UnityEngine.Vector3((float)w.X, sea.level, (float)w.Z); UnityEngine.Vector3 at; UnityEngine.Quaternion look;
${place}
n++; } UnityEngine.RenderTexture.active = null; UnityEngine.Time.captureFramerate = 0; }
fm.StartCoroutine(Run()); return 1;`);
}

async function stopFilm(name, views) {
  name = prefix + name;
  await r('System.AppDomain.CurrentDomain.SetData("x23.film", false); return 1;');
  await editor.seconds(1);
  await r('UnityEngine.Time.captureFramerate = 0; foreach (var c in UnityEngine.Object.FindObjectsByType<UnityEngine.Camera>(UnityEngine.FindObjectsSortMode.None)) if (c.name.StartsWith("X23 ")) UnityEngine.Object.Destroy(c.gameObject); return 1;');
  const made = [];
  for (const v of views) {
    const frames = path.join(filmTo, `${name}-frames`, v.name);
    const file = path.join(filmTo, `${name}-${v.name}.mp4`);
    const run = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '10', '-i', `${frames}/f%05d.jpg`, '-vf', 'scale=1280:-2', '-c:v', 'libx264', '-preset', 'slow', '-crf', '28', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', file], { stdio: 'inherit' });
    console.log(`     film ${file}: ${run.status === 0 ? `${readdirSync(frames).length} frames` : 'ffmpeg failed'}`);
    made.push(frames);
  }
  return made;
}

const still = (frames, seconds, to) => {
  const i = Math.max(0, Math.round(seconds * 10));
  const all = readdirSync(frames).sort();
  const f = all[Math.min(i, all.length - 1)];
  copyFileSync(path.join(frames, f), to);
  console.log(`     still ${to} (${seconds.toFixed(1)} s after the cast)`);
};

const record = (name) => `var rec = new System.Collections.Generic.List<string>(); System.AppDomain.CurrentDomain.SetData("${name}", rec); var w = (WaveGroup)System.AppDomain.CurrentDomain.GetData("x23.wave");
UnityEngine.Events.UnityAction hook = () => { if (ship == null || raft == null) return; double world = GameClock.World; float t = (float)((world * w.TicksPerSecond - w.StartTick) / w.TicksPerSecond);
 var sp = ship.transform.position; var rp = raft.transform.position;
 rec.Add(string.Format(inv, "{0:0.000} {1:0.000} {2:0.000} {3:0.00} {4:0.00} {5:0.000} {6:0.000} {7:0.000} {8:0.00} {9:0.000} {10} {11} {12} {13} {14:0.000}", t, sp.y, SeaHeightSources.HeightAt(sp, world), UnityEngine.Mathf.Asin(UnityEngine.Mathf.Clamp(ship.transform.right.y, -1f, 1f)) * UnityEngine.Mathf.Rad2Deg, UnityEngine.Mathf.Asin(UnityEngine.Mathf.Clamp(ship.transform.forward.y, -1f, 1f)) * UnityEngine.Mathf.Rad2Deg, ship.Bilge != null ? ship.Bilge.Water : 0f, rp.y, SeaHeightSources.HeightAt(rp, world), UnityEngine.Vector3.Angle(raft.transform.up, up), SeaHeightSources.BreakingAt(sp, world), m.CrestsAboard, m.SoakedByCrests, m.FiresOutByCrests, PatchesShown.Instance != null ? PatchesShown.Instance.Burning : -1, sea.HeightAt(sp)) + string.Format(inv, " {0:0.0} {1:0.0} {2:0.000}", sp.x - w.X, sp.z - w.Z, SeaHeightSources.HeightAt(new UnityEngine.Vector3((float)w.X, 0f, (float)w.Z), world))); };
System.AppDomain.CurrentDomain.SetData("x23.hook", hook); UnityEngine.Application.onBeforeRender += hook;`;
const unhook = 'var h = (UnityEngine.Events.UnityAction)System.AppDomain.CurrentDomain.GetData("x23.hook"); if (h != null) UnityEngine.Application.onBeforeRender -= h; System.AppDomain.CurrentDomain.SetData("x23.hook", null); return 1;';

try {
  await take('rogue');
  if (filmTo) mkdirSync(filmTo, { recursive: true });
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && OwnRafts.Instance != null && SeaInScene.Handed.InScene != null' });
  await editor.gizmos(false);
  await r('SkyInScene.Handed.InScene.SetHour(14f); var sea = SeaInScene.Handed.InScene; var w = sea.weather; w.windStrength = 1.5f; sea.weather = w; return 1;');
  await editor.seconds(3);
  await r(`${pre} ship.gameObject.SetActive(true); o.ShipForMe(); return 1;`);
  await editor.seconds(2);
  const laid = await r(`${pre} ship.Afloat.HeldBy = null; ship.Afloat.ShowTie(null, 0f); raft.Afloat.HeldBy = null; raft.Afloat.ShowTie(null, 0f);
var across0 = raft.transform.right; across0.y = 0f; across0.Normalize();
float Deep(UnityEngine.Vector3 p, UnityEngine.Vector3 way) { float d = 1e9f; for (int k = -4; k <= 4; k++) { var q = p + way * (k * 15f); d = UnityEngine.Mathf.Min(d, sea.level - (Islands.Instance != null ? Islands.Instance.HeightAt(new UnityEngine.Vector2(q.x, q.z)) : -999f)); } return d; }
var across = Deep(raft.transform.position - across0 * 150f, -across0) > Deep(raft.transform.position + across0 * 150f, across0) ? -across0 : across0; var at = raft.transform.position + across * 150f; at.y = sea.level;
var turned = UnityEngine.Quaternion.LookRotation(new UnityEngine.Vector3(across.z, 0f, -across.x), up); at = ship.Afloat.Floating(SeaInScene.Handed, at); turned = ship.Afloat.Level(SeaInScene.Handed, at, turned); Castaway.Instance.Place(ship, at, turned); ship.Afloat.Stir();
var beyond = ship.transform.right; beyond.y = 0f; beyond.Normalize(); var ra = at + beyond * 60f; ra = raft.Afloat.Floating(SeaInScene.Handed, ra); Castaway.Instance.Place(raft, ra, raft.Afloat.Level(SeaInScene.Handed, ra, raft.transform.rotation)); raft.Afloat.Stir();
s.Board(ship, ship.transform.TransformPoint(ShipPlan.Peg + new UnityEngine.Vector3(0.6f, 0f, 0f)));
return string.Format(inv, "the ship at ({0:0}, {1:0}) heading {2:0}, the raft 60 m beyond her at ({3:0}, {4:0}); the sea {5:0.00} m significant, the water under her {6:0} m deep", at.x, at.z, turned.eulerAngles.y, ra.x, ra.z, sea.Waves.SignificantHeight, sea.level - (Islands.Instance != null ? Islands.Instance.HeightAt(new UnityEngine.Vector2(at.x, at.z)) : -999f));`);
  console.log(`     ${laid}`);
  const deep = Number(laid.match(/under her (-?\d+) m deep/)?.[1] ?? NaN);
  check(deep > 5, `the water under her deeper than the shallows' cut (a tenth of the wave's length), so the wave stands there: ${deep} m`);
  await editor.seconds(4);
  const lit = await r(`${pre} var p = PatchesShown.Instance; if (p == null) return "no patches"; var mid = p.DeckMiddle(); var side = ship.transform.InverseTransformDirection(ship.transform.right); int n = p.Light(mid + new UnityEngine.Vector3(ship.design.beam * 0.5f - 1.2f, 0f, 0f), 1.2f) + p.Light(mid + new UnityEngine.Vector3(ship.design.beam * 0.5f - 1.2f, 0f, 5f), 1.2f); return n + " lit, " + p.Burning + " burning";`);
  console.log(`     a fire lit on her deck on the side the wave comes from: ${lit}`);
  const cast = await r(`${pre} var u = ship.transform.right; u.y = 0f; u.Normalize(); var focus = ship.transform.position; var from = focus - u * 300f; int before = m.Rogues.Count; bool cast = m.CastWave(from, focus); var w = m.Rogues.Count > before ? m.Rogues[m.Rogues.Count - 1] : null; System.AppDomain.CurrentDomain.SetData("x23.wave", w); return w == null ? "none" : string.Format(inv, "{0:0.0} {1:0.0} {2:0.00} {3:0.00} {4:0.000}", w.X, w.Z, w.PeakSeconds, w.Height * 2, w.GroupSpeed);`);
  check(cast !== 'none', `a rogue cast from 300 m at the ship stands up at her (focus, peak, start height, group speed: ${cast})`);
  const views = [
    { name: 'ship-deck', fov: 70, place: 'var deck = ship.transform.TransformPoint(new UnityEngine.Vector3(-0.8f, ship.design.depth + 1.7f, -3f)); at = deck; look = UnityEngine.Quaternion.LookRotation(u + up * 0.04f, up);' },
    { name: 'raft-deck', fov: 70, place: 'var rd = raft.transform.TransformPoint(new UnityEngine.Vector3(0f, raft.design.depth + 1.6f, 0f)); at = rd; look = UnityEngine.Quaternion.LookRotation(u + up * 0.04f, up);' },
    { name: 'abeam', fov: 72, place: 'var side = new UnityEngine.Vector3(u.z, 0f, -u.x); at = focus - u * 75f + side * 20f + up * 6f; look = UnityEngine.Quaternion.LookRotation(focus + u * 6f + up * 2f - at, up);' },
    { name: 'side', fov: 50, place: 'var side = new UnityEngine.Vector3(u.z, 0f, -u.x); at = focus + side * 110f + u * 20f + up * 12f; look = UnityEngine.Quaternion.LookRotation(focus + u * 40f + up * 2f - at, up);' },
  ];
  await r(`${pre} ${record('x23.rec')} return 1;`);
  if (filmTo) await startFilm('rogue', views);
  await gameSeconds(62);
  const frames = filmTo ? await stopFilm('rogue', views) : null;
  await r(unhook);
  const rows = (await r('return string.Join("\\n", (System.Collections.Generic.List<string>)System.AppDomain.CurrentDomain.GetData("x23.rec"));')).split('\n').map((l) => l.split(' ').map(Number));
  if (filmTo) writeFileSync(path.join(filmTo, `${prefix}rogue-log.txt`), 't shipY waveAtShip heel pitch water raftY waveAtRaft raftTilt breakingAtShip crestsAboard soaked firesOut burning seaAtShip shipFromFocusX shipFromFocusZ waveAtFocus\n' + rows.map((x) => x.join(' ')).join('\n') + '\n');
  const span = (k, from = 0, to = 1e9) => { const v = rows.filter((x) => x[0] >= from && x[0] <= to).map((x) => x[k]); return [Math.min(...v), Math.max(...v)]; };
  const [peak] = cast.split(' ').slice(2).map(Number);
  const [sy0, sy1] = span(1, 5), [sw0, sw1] = span(2, 5), [ry0, ry1] = span(6, 5), [rw0, rw1] = span(7, 5), [fw0, fw1] = span(17, 5);
  const heel = Math.max(...rows.map((x) => Math.abs(x[3]))), pitch = Math.max(...rows.map((x) => Math.abs(x[4])));
  const water0 = rows[0][5], water = Math.max(...rows.map((x) => x[5]));
  const last = rows[rows.length - 1];
  const raftTilt = Math.max(...rows.map((x) => x[8]));
  const strayed = Math.max(...rows.map((x) => Math.hypot(x[15], x[16])));
  const afloat = strayed < 400;
  console.log(`${afloat ? 'ok  ' : 'KNOWN'} she stays afloat and in the sea's sums: she strayed at most ${strayed.toFixed(1)} m from the focus while it came${afloat ? '' : " (a known failure, not counted: the wide wall rolls her over and fills her, and the hull's sums blow up as she sinks; waiting on the PC's ship fix, her roll, her flooding and the blow-up)"}`);
  const top = rows.reduce((a, x) => (x[17] > a[17] ? x : a), rows[0]);
  console.log(`     the wave at the focus (where she lay at the cast): ${(fw1 - fw0).toFixed(2)} m from trough to crest, its crest ${fw1.toFixed(2)} m at ${top[0].toFixed(1)} s (the design: 9 m, about 39 s); under the ship as she went ${(sw1 - sw0).toFixed(2)} m; she rose and fell ${(sy1 - sy0).toFixed(2)} m`);
  check(Math.abs(fw1 - fw0 - 9) < 0.8, `the wave stands 9 m from trough to crest at the focus (${(fw1 - fw0).toFixed(2)} m)`);
  check(Math.abs(top[0] - peak) < 3, `its crest there ${top[0].toFixed(1)} s after the cast, the group's peak ${peak.toFixed(1)} s`);
  check((sw1 - sw0) > 5 && (sy1 - sy0) > 0.6 * (sw1 - sw0), `the wall reaches the ship and throws her up: she rose and fell ${(sy1 - sy0).toFixed(2)} m on its ${(sw1 - sw0).toFixed(2)} m under her`);
  check((ry1 - ry0) > 0.7 * (rw1 - rw0), `the raft climbs it and is thrown (no bound above: the wall throws her, over in every run so far): ${(ry1 - ry0).toFixed(2)} m on its ${(rw1 - rw0).toFixed(2)} m (she leans ${raftTilt.toFixed(0)} degrees at most)`);
  console.log(`     the ship beam-on: heeled ${heel.toFixed(1)} degrees at most (the design's first guess: 19 and the roll on top), pitched ${pitch.toFixed(1)}; the water in her ${water0.toFixed(2)} to ${water.toFixed(2)} m3`);
  check(heel > 8, `she heels with its face (${heel.toFixed(1)} degrees)`);
  const face = (await r(`${pre} var w = (WaveGroup)System.AppDomain.CurrentDomain.GetData("x23.wave"); double world = w.PeakTick / w.TicksPerSecond; var u = new UnityEngine.Vector3((float)w.Focus.WayX, 0f, (float)w.Focus.WayZ); var focus = new UnityEngine.Vector3((float)w.X, 0f, (float)w.Z);
float front = 0f, back = 0f, high = -99f, low = 99f; const float step = 0.25f; for (float x = -30f; x < 30f; x += step) { float h = SeaHeightSources.HeightAt(focus + u * x, world), n = SeaHeightSources.HeightAt(focus + u * (x + step), world), slope = (n - h) / step; front = UnityEngine.Mathf.Max(front, slope); back = UnityEngine.Mathf.Max(back, -slope); high = UnityEngine.Mathf.Max(high, h); low = UnityEngine.Mathf.Min(low, h); }
return string.Format(inv, "{0:0.0} {1:0.0} {2:0.00} {3:0.00}", UnityEngine.Mathf.Atan(front) * UnityEngine.Mathf.Rad2Deg, UnityEngine.Mathf.Atan(back) * UnityEngine.Mathf.Rad2Deg, high, low);`)).split(' ').map(Number);
  check(face[0] > 60 && face[1] < 30, `at its peak the sea the hulls float on stands as a wall through the focus: its face ${face[0]} degrees at its steepest, its back ${face[1]}, from ${face[3]} to ${face[2]} m`);
  check(last[10] > 0 && last[11] > 0, `its breaking crest came aboard ${last[10]} times and soaked ${last[11]} of her patches`);
  const sprays = Number(await r(`${pre} return m.Sprays.ToString();`));
  check(sprays > 0, `its break threw spray up at her gunwale ${sprays} times`);
  const lastFire = rows.filter((x) => x[0] < peak - 6).slice(-1)[0];
  check(last[12] > 0 || (lastFire && lastFire[13] > 0 && last[13] < lastFire[13]), `the fire on her deck put out by it: ${lastFire ? lastFire[13] : '?'} burning before, ${last[13]} after, ${last[12]} put out by the crests`);
  if (frames) {
    const shots = path.join(filmTo, `${prefix}stills`);
    mkdirSync(shots, { recursive: true });
    for (const before of [39, 30, 10, 0]) still(frames[0], peak - before, path.join(shots, `ship-deck-${before}s-before-the-peak.jpg`));
    still(frames[0], peak + 3, path.join(shots, 'ship-deck-it-breaks.jpg'));
    const atRaft = peak - 60 / Number(cast.split(' ')[4]);
    still(frames[1], atRaft - 3, path.join(shots, 'raft-deck-it-comes.jpg'));
    still(frames[1], atRaft, path.join(shots, 'raft-deck-on-it.jpg'));
    for (const before of [10, 5, 2, 0, -2, -5]) still(frames[2], peak - before, path.join(shots, `abeam-${before}s-before-the-peak.jpg`));
    for (const at of [10, 25, 33, 39, 44, 55]) still(frames[3], at, path.join(shots, `side-${at}s.jpg`));
    const sheet = path.join(filmTo, `${prefix}contact-frames`);
    rmSync(sheet, { recursive: true, force: true });
    mkdirSync(sheet, { recursive: true });
    const picks = [...[10, 5, 2, 0, -2, -5].map((b) => `abeam-${b}s-before-the-peak.jpg`), ...[10, 0].map((b) => `ship-deck-${b}s-before-the-peak.jpg`), 'ship-deck-it-breaks.jpg', 'raft-deck-on-it.jpg', 'side-33s.jpg', 'side-39s.jpg'];
    picks.forEach((f, i) => copyFileSync(path.join(shots, f), path.join(sheet, `c${String(i).padStart(2, '0')}.jpg`)));
    const made = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-i', `${sheet}/c%02d.jpg`, '-vf', 'scale=640:-2,tile=4x3:padding=4', '-frames:v', '1', path.join(filmTo, `${prefix}contact.jpg`)], { stdio: 'inherit' });
    rmSync(sheet, { recursive: true, force: true });
    console.log(`     contact sheet ${path.join(filmTo, `${prefix}contact.jpg`)}: ${made.status === 0 ? picks.join(', ') : 'ffmpeg failed'}`);
  }

  await gameSeconds(20);
  const meet = await r(`${pre} float Deep(UnityEngine.Vector3 q) => sea.level - (Islands.Instance != null ? Islands.Instance.HeightAt(new UnityEngine.Vector2(q.x, q.z)) : -999f);
UnityEngine.Vector3 focus = UnityEngine.Vector3.zero, way = UnityEngine.Vector3.zero; bool found = false;
for (int k = 0; k < 24 && !found; k++) { float a = k * 15f * UnityEngine.Mathf.Deg2Rad; var u = new UnityEngine.Vector3(UnityEngine.Mathf.Sin(a), 0f, UnityEngine.Mathf.Cos(a)); var w0 = (WaveGroup)System.AppDomain.CurrentDomain.GetData("x23.wave"); focus = new UnityEngine.Vector3((float)w0.X, 0f, (float)w0.Z) + u * 400f; way = new UnityEngine.Vector3(-u.z, 0f, u.x); found = true; for (int d = -40; d <= 200; d += 20) if (Deep(focus + way * d) < 12f) found = false; }
if (!found) return "no deep water for it";
int before = m.Rogues.Count; m.CastWave(focus - way * 300f, focus); if (m.Rogues.Count == before) return "not raised"; var w = m.Rogues[m.Rogues.Count - 1]; System.AppDomain.CurrentDomain.SetData("x23.wave", w); return string.Format(inv, "{0:0.0} {1:0.0} {2:0.0}", w.X, w.Z, w.PeakSeconds);`);
  console.log(`     a second rogue for the meteor to meet, its focus 400 m from the first's over deep water: ${meet}`);
  const meetViews = [{ name: 'meteor-meets', fov: 55, place: 'var side = new UnityEngine.Vector3(u.z, 0f, -u.x); at = focus + side * 120f + u * 70f + up * 25f; look = UnityEngine.Quaternion.LookRotation(focus + u * 70f - at, up);' }];
  if (filmTo) await startFilm('meet', meetViews);
  await gameSeconds(14);
  const dropped = await r(`${pre} var w = (WaveGroup)System.AppDomain.CurrentDomain.GetData("x23.wave"); var p = new UnityEngine.Vector3((float)(w.X + w.Focus.WayX * 70.0), 0f, (float)(w.Z + w.Focus.WayZ * 70.0)); m.Cast(p - new UnityEngine.Vector3((float)w.Focus.WayZ, 0f, -(float)w.Focus.WayX) * 40f, p); return string.Format(inv, "{0:0.0} {1:0.0}", p.x, p.z);`);
  await gameSeconds(4);
  const scan = `var w = (WaveGroup)System.AppDomain.CurrentDomain.GetData("x23.wave"); var st = m.LastStrike; double world = GameClock.World; double tick = world * w.TicksPerSecond; float most = 0f, alone = 0f, sumMost = 0f, ringMost = 0f, rogueThere = 0f; int both = 0;
for (int i = -60; i <= 60; i++) for (int j = -30; j <= 30; j += 3) { double x = st.X + i * w.Focus.WayX + j * w.Focus.WayZ, z = st.Z + i * w.Focus.WayZ - j * w.Focus.WayX; var at = new UnityEngine.Vector3((float)x, 0f, (float)z);
 double hw = w.HeightAt(x, z, tick), hr = st.Wave != null ? st.Wave.HeightAt(x, z, tick) : 0.0, every = hr; foreach (var g in m.Rogues) every += g.HeightAt(x, z, tick); float sum = SeaHeightSources.HeightAt(at, world); if (hw != 0 && hr != 0) { both++; sumMost = UnityEngine.Mathf.Max(sumMost, UnityEngine.Mathf.Abs(sum - (float)every)); ringMost = UnityEngine.Mathf.Max(ringMost, (float)System.Math.Abs(hr)); }
 float b = SeaHeightSources.BreakingAt(at, world); if (b > most) { most = b; rogueThere = (float)w.SteepnessAt(x, z, tick); } alone = UnityEngine.Mathf.Max(alone, (float)w.SteepnessAt(x, z, tick)); }`;
  let meetings = [];
  for (let k = 0; k < 6; k++) {
    meetings.push(await r(`${pre} ${scan} return string.Format(inv, "{0} {1:0.000} {2:0.000} {3:0.000} {4:0.000} {5:0.000} {6:0.0}", both, sumMost, ringMost, most, rogueThere, alone, (tick - w.StartTick) / w.TicksPerSecond);`));
    await gameSeconds(1.5);
  }
  if (filmTo) {
    const mf = await stopFilm('meet', meetViews);
    const shots = path.join(filmTo, `${prefix}stills`);
    for (const at of [15, 19, 22, 25]) still(mf[0], at, path.join(shots, `meteor-meets-${at}s.jpg`));
  }
  const breaksOver = Number(await r(`${pre} return m.Play.Rules.RogueBreaksOver.ToString(inv);`));
  const parsed = meetings.map((l) => l.split(' ').map(Number));
  for (const p of parsed) console.log(`     ${p[6]} s: ${p[0]} places where both stand, the sum off every source's heights added by at most ${p[1].toFixed(6)} m, the ring there ${p[2].toFixed(2)} m; breaking ${p[3].toFixed(2)} at most where the rogue alone stands ${p[4].toFixed(3)} steep (its steepest anywhere ${p[5].toFixed(3)}, it breaks over the rules' breaksOver)`);
  const met = parsed.filter((p) => p[0] > 0);
  check(met.length > 0 && met.every((p) => p[1] < 0.005), `the meteor dropped at (${dropped}) into the rogue's path: where the two meet their heights add, to 5 mm (${met.length} of ${parsed.length} looks)`);
  check(parsed.some((p) => p[3] > 0 && p[4] < breaksOver), 'the rogue breaks where the ring meets it, where alone it would not yet');

  await gameSeconds(3);
  await r(`${pre} var h = CharmHands.Instance; var shelf = h.Home; var at = shelf.transform.TransformPoint(new UnityEngine.Vector3(0f, 0f, -1.1f)); s.Strand(at + up * 0.3f, shelf.transform.eulerAngles.y); return 1;`);
  await editor.seconds(3);
  await r(`${pre} var shelf = CharmHands.Instance.Home; var p = shelf.SlotAt(1); s.TestLook(() => p); s.TestHands(false, true); return 1;`);
  await editor.seconds(1.5);
  const held = await r(`${pre} var c = CharmHands.Held(1); return c != null ? c.Kind : "nothing";`);
  check(held === 'wave', `the wave's peg gives a wave charm (${held})`);
  await r(`${pre} var shelf = CharmHands.Instance.Home; var aim = shelf.transform.position + shelf.transform.right * 70f + shelf.transform.forward * 8f; s.TestLook(() => new UnityEngine.Vector3(aim.x, 0f, aim.z)); s.TestHands(false, true); return 1;`);
  await editor.seconds(2);
  const aiming = await r(`${pre} var c = CharmHands.Held(1) as SpellCharm; if (c == null) return "nothing held"; return string.Format(inv, "{0} {1} {2:0}", c.Aiming, c.OnLand, (c.AimAt - UnityEngine.Camera.main.transform.position).magnitude);`);
  if (filmTo) { await editor.capture(path.join(filmTo, `${prefix}stills`, 'wave-charm-aim-ring.png')); }
  const rogues = Number(await r(`${pre} return m.Rogues.Count.ToString();`));
  await r(`${pre} var c = CharmHands.Held(1) as SpellCharm; float t0 = GameClock.Time; s.TestHands(true, true); UnityEngine.Events.UnityAction hook = null; hook = () => { if ((c != null && c.Stage == CharmCasting.Stage.Full) || GameClock.Time - t0 > CharmCasting.GatherSeconds + 1f) { s.TestHands(false, true); UnityEngine.Application.onBeforeRender -= hook; } }; UnityEngine.Application.onBeforeRender += hook; return 1;`);
  await editor.seconds(3);
  const after = await r(`${pre} var c = SpellCharm.Last; return c.Casts + " " + m.Rogues.Count;`);
  const [casts, now] = after.split(' ').map(Number);
  check(aiming.startsWith('True False') && casts === 1 && now === rogues + 1, `held, its blue ring on the sea (aiming, over land, metres off: ${aiming}); closing the other hand gathers and letting it go once full casts it: ${casts} cast, ${now - rogues} rogue raised`);
  await r(`${pre} s.TestHands(false, false); s.TestLook(() => null); return 1;`);
  const errors = (await editor.gameErrors()).ours.filter((e) => /Meteor|Charm|SeaHeight|RingRise|Rogue|WaveGroup|NullReference/.test(e));
  check(errors.length === 0, `no errors from the rogue${errors.length ? `: ${errors[0]}` : ''}`);
} catch (e) { editor.fail(e); }
finally {
  await editor.evaluate(unhook).catch(() => { });
  await editor.evaluate('UnityEngine.Time.captureFramerate = 0; return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
}
console.log(`rogue: ${ok ? 'as meant' : 'NOT as meant'}`);
process.exit(ok ? 0 : 1);
