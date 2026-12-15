#!/usr/bin/env node
// A deck fire at the foot of the ship's main mast left alone (X16), in the open Editor's Play mode: the ship laid in open water and woken (laid at her pier and woken she is thrown and rolled, fire or none), a fire lit on the deck by the mast, the game run fast while it burns; every 30 s of the world a row of the table (burning, the main sail's burnt share, the hull's holes and leaks, the water in her, the mast down), a frame every 5 s of the world for a time-lapse, and the game slowed to its own pace the moment the mast is down to film it falling. --fight <s> has two crew douse the nearest burning patch from that many seconds on.
import { mkdirSync, rmSync, readdirSync, writeFileSync, copyFileSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/boats/mast-fire.mjs <folder> [--times 8] [--minutes 30] [--fight <seconds>]';
const args = process.argv.slice(2);
if (!args[0] || args.includes('--help')) { console.log(usage); process.exit(args[0] ? 0 : 1); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const out = path.resolve(args[0]);
const times = Number(flag('--times', 8));
const minutes = Number(flag('--minutes', 30));
const fight = flag('--fight', null) === null ? -1 : Number(flag('--fight', 0));
const name = fight >= 0 ? 'mast-fire-fought' : 'mast-fire';
const W = 1280, H = 720;
const pre = 'var inv = System.Globalization.CultureInfo.InvariantCulture; var ps = PatchesShown.Instance; var ship = ps != null ? ps.GetComponent<Boat>() : null; var look = ship != null ? ship.GetComponent<ShipLook>() : null;';
const r = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`, { timeoutSeconds: 120 }));

try {
  await take('mast-fire');
  mkdirSync(out, { recursive: true });
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Village.Instance != null && Islands.Instance.Ready && OwnRafts.Instance != null' });
  await editor.gizmos(false);
  await r('var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false; var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false; if (PatchesShown.Instance == null) OwnRafts.Instance.LayShip(); SkyInScene.Handed.InScene.SetHour(15f); System.AppDomain.CurrentDomain.SetData("x16.lit", null); System.AppDomain.CurrentDomain.SetData("x16.laid", null); return 1;');
  await editor.until('return PatchesShown.Instance != null && PatchesShown.Instance.HarmOf() != null;', { seconds: 60, what: 'the ship laid with her patches' });
  await editor.frames(30);
  const laid = await r(`if (System.AppDomain.CurrentDomain.GetData("x16.laid") is string once) return once; var sea = SeaInScene.Handed.InScene; var up = UnityEngine.Vector3.up;
float Deep(UnityEngine.Vector3 q) => sea.level - (Islands.Instance != null ? Islands.Instance.HeightAt(new UnityEngine.Vector2(q.x, q.z)) : -999f);
var from = ship.transform.position; var at = from; bool found = false;
for (int k = 0; k < 48 && !found; k++) { float a = k * 30f * UnityEngine.Mathf.Deg2Rad; float rr = 150f + 60f * (k / 12); var q = from + new UnityEngine.Vector3(UnityEngine.Mathf.Sin(a), 0f, UnityEngine.Mathf.Cos(a)) * rr; bool deep = true; for (int i = -4; i <= 4 && deep; i++) for (int j = -4; j <= 4 && deep; j++) if (Deep(q + new UnityEngine.Vector3(i * 30f, 0f, j * 30f)) < 15f) deep = false; if (deep) { at = q; found = true; } }
if (!found) return "no deep water"; ship.Afloat.HeldBy = null; ship.Afloat.ShowTie(null, 0f); at.y = sea.level; var turned = UnityEngine.Quaternion.LookRotation(ship.transform.forward - UnityEngine.Vector3.Project(ship.transform.forward, up), up); at = ship.Afloat.Floating(SeaInScene.Handed, at); turned = ship.Afloat.Level(SeaInScene.Handed, at, turned); Castaway.Instance.Place(ship, at, turned); ship.Afloat.Stir();
var said = string.Format(System.Globalization.CultureInfo.InvariantCulture, "the ship laid in open water at ({0:0}, {1:0}), {2:0} m deep, woken", at.x, at.z, Deep(at)); System.AppDomain.CurrentDomain.SetData("x16.laid", said); return said;`);
  console.log(laid);
  await editor.frames(120);
  const lit = await r(`if (System.AppDomain.CurrentDomain.GetData("x16.lit") is string once) return once; var m = ShipPlan.MainMast; var at = new UnityEngine.Vector3(0.9f, ShipPlan.MainDeck, m.z + 0.6f); int n = ps.Light(at, 0.7f); var said = n + " lit by the main mast's foot, harm after " + ps.HarmOf().HarmAfter.ToString(inv) + " s"; System.AppDomain.CurrentDomain.SetData("x16.lit", said); return said;`);
  console.log(`fire: ${lit}`);
  const frames = path.join(out, `${name}-frames`);
  rmSync(frames, { recursive: true, force: true });
  mkdirSync(frames, { recursive: true });
  const d = frames.replace(/\\/g, '/');
  await r(`if (UnityEngine.GameObject.Find("X16 eye") != null) return 0; var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>();
var g = new UnityEngine.GameObject("X16 eye"); var c = g.AddComponent<UnityEngine.Camera>(); c.CopyFrom(UnityEngine.Camera.main); c.fieldOfView = 60f; c.farClipPlane = 20000f; c.targetTexture = new UnityEngine.RenderTexture(${W}, ${H}, 24); c.enabled = false;
var tex = new UnityEngine.Texture2D(${W}, ${H}, UnityEngine.TextureFormat.RGB24, false); var harm = ps.HarmOf(); var m = ShipPlan.MainMast;
var rows = new System.Collections.Generic.List<string>(); System.AppDomain.CurrentDomain.SetData("x16.rows", rows); System.AppDomain.CurrentDomain.SetData("x16.film", true); System.AppDomain.CurrentDomain.SetData("x16.fell", -1.0);
double t0 = GameClock.World, nextShot = t0, nextRow = t0, fell = -1.0; GameClock.SetMultiplier(${times}f); var crew = new UnityEngine.Vector3[] { new UnityEngine.Vector3(1.5f, ShipPlan.MainDeck, m.z + 3f), new UnityEngine.Vector3(-1.5f, ShipPlan.MainDeck, m.z - 3f) }; double nextDouse = t0 + ${Math.max(0, fight)};
System.Collections.IEnumerator Run() { int n = 0; while ((bool)System.AppDomain.CurrentDomain.GetData("x16.film")) { yield return new UnityEngine.WaitForEndOfFrame(); double w = GameClock.World; var bilge = ship.Bilge;
 if (${fight >= 0 ? 'true' : 'false'} && w >= nextDouse) { nextDouse = w + 6.0; foreach (var hand in crew) { int best = -1; float bd = float.MaxValue; for (int i = 0; i < ps.Set.Count; i++) if (ps.Set.Burning(i)) { float dd = (ps.Set.PlaceOf(i) - hand).sqrMagnitude; if (dd < bd) { bd = dd; best = i; } } if (best >= 0) ps.Douse(ps.Set.PlaceOf(best)); } }
 if (w >= nextRow) { nextRow += 30.0; rows.Add(string.Format(inv, "{0:0} {1} {2:0.000} {3} {4} {5:0.00} {6} {7:0.0}", w - t0, ps.Burning, harm.SailBurnt(0), harm.Holes, harm.Leaks, bilge != null ? bilge.Water : 0f, harm.MastDown(0) ? 1 : 0, harm.FirstSmoke)); }
 if (fell < 0.0 && harm.MastDown(0)) { fell = w; System.AppDomain.CurrentDomain.SetData("x16.fell", w - t0); GameClock.SetMultiplier(1f); UnityEngine.Time.captureFramerate = 30; }
 bool shoot = fell >= 0.0 ? w - fell < 8.0 : w >= nextShot; if (fell < 0.0 && w >= nextShot) nextShot += 5.0;
 if (fell >= 0.0 && w - fell >= 8.0) { System.AppDomain.CurrentDomain.SetData("x16.film", false); }
 if (!shoot) continue;
 var fw = ship.transform.forward; fw.y = 0f; fw.Normalize(); var rt = new UnityEngine.Vector3(fw.z, 0f, -fw.x); var o = ship.transform.position; var eye = o + rt * -30f + UnityEngine.Vector3.up * 14f + fw * (m.z - 6f); var at = o + rt * 5f + UnityEngine.Vector3.up * 5f + fw * m.z;
 g.transform.SetPositionAndRotation(eye, UnityEngine.Quaternion.LookRotation(at - eye, UnityEngine.Vector3.up)); c.Render(); UnityEngine.RenderTexture.active = c.targetTexture; tex.ReadPixels(new UnityEngine.Rect(0, 0, ${W}, ${H}), 0, 0); tex.Apply(); System.IO.File.WriteAllBytes("${d}/f" + n.ToString("00000") + ".jpg", tex.EncodeToJPG(85)); n++; }
 UnityEngine.RenderTexture.active = null; UnityEngine.Time.captureFramerate = 0; GameClock.SetMultiplier(1f); }
fm.StartCoroutine(Run()); return 1;`);
  await editor.until(`return !(bool)System.AppDomain.CurrentDomain.GetData("x16.film") || GameClock.World > ${0} && (System.AppDomain.CurrentDomain.GetData("x16.rows") as System.Collections.Generic.List<string>).Count > ${minutes * 2};`, { seconds: minutes * 60 / times * 4 + 600, every: 2000, what: 'the mast down or the minutes run out' });
  await r('System.AppDomain.CurrentDomain.SetData("x16.film", false); return 1;');
  await editor.seconds(1);
  await r('UnityEngine.Time.captureFramerate = 0; GameClock.SetMultiplier(1f); var g = UnityEngine.GameObject.Find("X16 eye"); if (g != null) UnityEngine.Object.Destroy(g); return 1;');
  const rows = (await r('return string.Join("\\n", (System.Collections.Generic.List<string>)System.AppDomain.CurrentDomain.GetData("x16.rows"));')).split('\n').filter(Boolean);
  const fell = Number(await r('return ((double)System.AppDomain.CurrentDomain.GetData("x16.fell")).ToString(System.Globalization.CultureInfo.InvariantCulture);'));
  const shown = await r('return look != null ? look.MastFallen(0).ToString() : "no look";');
  const table = ['| minute | burning | main sail burnt | hull holes | leaking | water in her (m3) | main mast down |', '|---|---|---|---|---|---|---|'];
  for (const row of rows) {
    const [t, burning, sail, holes, leaks, water, down] = row.split(' ').map(Number);
    table.push(`| ${(t / 60).toFixed(1)} | ${burning} | ${(sail * 100).toFixed(0)}% | ${holes} | ${leaks} | ${water.toFixed(2)} | ${down ? 'yes' : ''} |`);
  }
  writeFileSync(path.join(out, `${name}-table.md`), table.join('\n') + '\n');
  console.log(table.join('\n'));
  const first = rows.length ? Number(rows[rows.length - 1].split(' ')[7]) : -1;
  console.log(`first smoke at ${first} s of the patches' clock; the main mast ${fell >= 0 ? `down ${(fell / 60).toFixed(1)} minutes in, drawn fallen: ${shown}` : 'still standing'}`);
  const all = readdirSync(frames).sort();
  if (all.length) {
    const file = path.join(out, `${name}.mp4`);
    const made = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '12', '-i', `${frames}/f%05d.jpg`, '-vf', 'scale=1280:-2', '-c:v', 'libx264', '-crf', '26', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', file], { stdio: 'inherit' });
    console.log(`film: ${file} ${made.status === 0 ? `${all.length} frames` : 'ffmpeg failed'}`);
    copyFileSync(path.join(frames, all[all.length - 1]), path.join(out, `${name}-last.jpg`));
  }
} catch (e) { editor.fail(e); }
finally {
  await editor.evaluate('System.AppDomain.CurrentDomain.SetData("x16.film", false); UnityEngine.Time.captureFramerate = 0; GameClock.SetMultiplier(1f); return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
}
