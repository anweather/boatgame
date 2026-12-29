#!/usr/bin/env node
// A boat hook in play (B294, D24): in Play mode in the open Editor the player takes the hook from the village dock, stands at the dock's head, and a canoe set drifting at the head is met: once left alone (the player looking away) and once fended with the hook; then the hook laid slow along the canoe and swung fast across it. Prints the canoe's gap and speed each second, the fends, the most push and each strike's blow; films the fended run and the swings from beside the dock into <folder>.
import { mkdirSync, readdirSync, copyFileSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/play/fend.mjs <folder> [--drift 60]
    fends a drifting canoe off the village dock with the boat hook, then swings it slow and fast, into <folder> (fend.mp4, swing.mp4, stills)`;
const args = process.argv.slice(2);
if (!args[0] || args[0].startsWith('--')) { console.log(usage); process.exit(args[0] === '--help' ? 0 : 2); }
const out = path.resolve(args[0]).replace(/\\/g, '/');
const option = (name, fallback) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : fallback; };
const drift = Number(option('--drift', 60));
const W = 1280, H = 720;

const pre = `var inv = System.Globalization.CultureInfo.InvariantCulture; var s = Sailor.Mine; var things = LooseThings.Instance; var v = Village.Instance; var up = UnityEngine.Vector3.up; var d = System.AppDomain.CurrentDomain;
UnityEngine.Vector3 Flat(UnityEngine.Vector3 p) { p.y = 0f; return p; }
float Yaw(UnityEngine.Vector3 w) => UnityEngine.Mathf.Atan2(w.x, w.z) * UnityEngine.Mathf.Rad2Deg;
Loose Hook() => things.Find(Poles.FirstId);
UnityEngine.Vector3 ToSea() => Flat(v.transform.Find("Dock").forward).normalized;
UnityEngine.Vector3 End() => v.DockHead + ToSea() * 1.3f;
Boat Canoe() => d.GetData("b294.canoe") as Boat;`;
const r = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`, { timeoutSeconds: 120 }));
const gameSeconds = async (n) => { const t = Number(await r('return GameClock.Time.ToString(inv);')); await editor.until(`return GameClock.Time >= ${t + n}f;`, { seconds: n * 30 + 120, every: 250, what: `${n} s of play` }); };

const film = (name) => r(`if (d.GetData("b294.film") is bool on && on) return 0; var frames = "${out}/${name}-frames"; if (System.IO.Directory.Exists(frames)) System.IO.Directory.Delete(frames, true); System.IO.Directory.CreateDirectory(frames); d.SetData("b294.film", true);
var g = new UnityEngine.GameObject("B294 film"); var c = g.AddComponent<UnityEngine.Camera>(); c.CopyFrom(UnityEngine.Camera.main); c.fieldOfView = 50f; c.targetTexture = new UnityEngine.RenderTexture(${W}, ${H}, 24); c.enabled = false; var tex = new UnityEngine.Texture2D(${W}, ${H}, UnityEngine.TextureFormat.RGB24, false);
System.Collections.IEnumerator Run() { UnityEngine.Time.captureFramerate = 30; int n = 0; for (int i = 0; i < 20000 && (bool)d.GetData("b294.film"); i++) { yield return new UnityEngine.WaitForEndOfFrame(); var side = UnityEngine.Vector3.Cross(up, ToSea()).normalized; var look = End() + ToSea() * 1.2f; var eye = End() - ToSea() * 2.5f + side * 4.5f + up * 2.6f; g.transform.SetPositionAndRotation(eye, UnityEngine.Quaternion.LookRotation(look - eye)); c.Render(); UnityEngine.RenderTexture.active = c.targetTexture; tex.ReadPixels(new UnityEngine.Rect(0, 0, ${W}, ${H}), 0, 0); tex.Apply(); System.IO.File.WriteAllBytes(frames + "/f" + (n++).ToString("00000") + ".jpg", tex.EncodeToJPG(88)); }
 UnityEngine.RenderTexture.active = null; UnityEngine.Time.captureFramerate = 0; UnityEngine.Object.Destroy(g); }
PolesHeld.Here.StartCoroutine(Run()); return 1;`);
const stopFilm = async (name) => {
  await r('d.SetData("b294.film", false); return 1;');
  await editor.frames(5);
  const frames = path.join(out, `${name}-frames`);
  const all = readdirSync(frames).sort();
  spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '30', '-i', `${frames}/f%05d.jpg`, '-c:v', 'libx264', '-crf', '26', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', path.join(out, `${name}.mp4`)], { stdio: 'inherit' });
  for (const [k, f] of [[0.15, 'a'], [0.5, 'b'], [0.85, 'c']]) copyFileSync(path.join(frames, all[Math.floor(all.length * k)]), path.join(out, `${name}-${f}.jpg`));
  console.log(`film: ${out}/${name}.mp4, ${all.length} frames`);
};

async function drifting(fend) {
  await r(`var c = Canoe(); var side = UnityEngine.Vector3.Cross(up, ToSea()).normalized; var at = End() + ToSea() * 3.2f; at = c.Afloat.Floating(SeaInScene.Handed, at); Castaway.Instance.Place(c, at, UnityEngine.Quaternion.LookRotation(side, up)); c.Afloat.Stir(); c.Body.angularVelocity = UnityEngine.Vector3.zero;
if (d.GetData("b294.drifting") == null) { d.SetData("b294.drifting", true); System.Collections.IEnumerator Push() { while ((bool)d.GetData("b294.drifting")) { yield return new UnityEngine.WaitForFixedUpdate(); var cc = Canoe(); if (cc != null && d.GetData("b294.wind") is bool on && on) cc.Body.AddForce(-ToSea() * ${drift}f); } } PolesHeld.Here.StartCoroutine(Push()); }
d.SetData("b294.wind", true); return 1;`);
  await r(`var feet = End() - ToSea() * 0.45f; s.Strand(feet, Yaw(ToSea())); ${fend ? 'var eyeAt = feet + up * 1.6f; s.TestLookAndHold(() => { var c = Canoe(); var near = c.GetComponentInChildren<UnityEngine.Collider>().ClosestPoint(eyeAt); return near - up * 0.1f; });' : 's.TestLookAndHold(() => End() - ToSea() * 6f + up * 1.5f);'} return 1;`);
  const rows = [];
  const fendsBefore = Number(await r('return PolesHeld.Here.Fends.ToString();'));
  for (let t = 0; t <= 20; t++) {
    rows.push(await r(`var c = Canoe(); float gap = UnityEngine.Vector3.Dot(c.transform.position - End(), ToSea()); float toward = -UnityEngine.Vector3.Dot(c.Body.linearVelocity, ToSea()); var h = Hook(); var along = h.transform.forward; var grip = h.transform.position - along * (h.Pole.length * 0.5f - Poles.GripFromButt - h.Back); var hs = UnityEngine.Physics.SphereCastAll(grip, Poles.Thick * 0.5f, along, h.Pole.length - Poles.GripFromButt, ~0, UnityEngine.QueryTriggerInteraction.Ignore); var said = ""; foreach (var x in hs) said += x.collider.name + string.Format(inv, " {0:0.00}, ", x.distance); return string.Format(inv, "| {0} | {1:0.00} | {2:0.00} | {3} | {4:0} | {5} {6:0.00} | {7} pitch {8:0} |", ${t}, gap, toward, PolesHeld.Here.Fends - ${fendsBefore}, PolesHeld.Here.MostPush, h.State, h.Back, said, UnityEngine.Mathf.Asin(-along.y) * UnityEngine.Mathf.Rad2Deg);`));
    if (t < 12) await gameSeconds(1);
  }
  await r('d.SetData("b294.wind", false); return 1;');
  return rows;
}

try {
  await take('fend');
  mkdirSync(out, { recursive: true });
  await editor.ready();
  if (await editor.playing()) await editor.stopPlay();
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && UnityEngine.Camera.main != null && Village.Instance != null && LooseThings.Instance != null && Sailor.Mine != null && CanoeYard.Instance != null' });
  await editor.until(`return Islands.Instance != null && Islands.Instance.Ready && LooseThings.Instance.Find(${1010}) != null;`, { seconds: 120, what: 'the village and its hook' });
  await editor.gizmos(false);
  await r('SkyInScene.Handed.InScene.SetHour(11f); return 1;');
  console.log(await r(`var h = Hook(); var p = h.transform.position; var feet = p + UnityEngine.Vector3.Cross(up, h.transform.forward).normalized * 0.7f; feet.y = p.y - Poles.Thick * 0.5f; s.Strand(feet, Yaw(Flat(p - feet))); s.TestLook(() => Hook().transform.position); return string.Format(inv, "the hook lies at ({0:0.0}, {1:0.0}, {2:0.0}), {3}", p.x, p.y, p.z, h.State);`));
  await editor.seconds(1);
  await r('s.TestHands(true, false); return 1;');
  await editor.seconds(1);
  const held = await r('var h = Hook(); return string.Format(inv, "{0} in hand {1} by {2}", h.State, h.Hand, h.Who);');
  console.log(`taken: ${held}`);
  if (!held.startsWith('Held')) throw new Error(`the hook was not taken: ${held}`);
  console.log(await r('if (d.GetData("b294.canoe") == null) d.SetData("b294.canoe", (Boat)CanoeYard.Instance.LaunchNow()); var c = Canoe(); return string.Format(inv, "the canoe {0}, {1:0} kg", c.name, c.Body.mass);'));
  await editor.seconds(2);

  console.log(`\nLeft alone, the canoe blown toward the dock's head by ${drift} N (the player looking away):\n`);
  console.log('| s | gap to the head (m) | speed toward it (m/s) | fends | most push (N) | the hook, drawn back (m) |\n|---|---|---|---|---|---|');
  for (const row of await drifting(false)) console.log(row);

  await film('fend');
  console.log(`\nFended with the hook, the same drift:\n`);
  console.log('| s | gap to the head (m) | speed toward it (m/s) | fends | most push (N) | the hook, drawn back (m) |\n|---|---|---|---|---|---|');
  for (const row of await drifting(true)) console.log(row);
  await stopFilm('fend');

  await film('swing');
  for (const [name, degreesPerSecond] of [['slow', 20], ['fast', 600]]) {
    const aim = (down) => `var c = Canoe(); var col = c.GetComponentInChildren<UnityEngine.Collider>(); var near = col.ClosestPoint(feet + up * 1.6f); near.y = col.bounds.max.y; return near + up * (1.2f - ${down} * 1.3f);`;
    await r(`var feet = End() - ToSea() * 0.45f; s.Strand(feet, Yaw(ToSea())); s.TestLookAndHold(() => { ${aim('0f')} }); return 1;`);
    const settleFrom = await r('return PolesHeld.Here.Strikes.ToString();');
    await gameSeconds(1);
    await r(`var c = Canoe(); var at = End() + ToSea() * 1.0f; at = c.Afloat.Floating(SeaInScene.Handed, at); Castaway.Instance.Place(c, at, UnityEngine.Quaternion.LookRotation(UnityEngine.Vector3.Cross(up, ToSea()).normalized, up)); c.Afloat.Stir(); c.Body.linearVelocity = UnityEngine.Vector3.zero; c.Body.angularVelocity = UnityEngine.Vector3.zero; return 1;`);
    await gameSeconds(0.3);
    const before = await r('return PolesHeld.Here.Strikes.ToString();');
    const fendsBefore = await r('return PolesHeld.Here.Fends.ToString();');
    console.log(`  raising the hook before the ${name} chop: ${Number(before) - Number(settleFrom)} strikes`);
    await r(`var feet = End() - ToSea() * 0.45f; double t0 = GameClock.Time;
s.TestLookAndHold(() => { float down = ${degreesPerSecond} > 100 ? 1f : UnityEngine.Mathf.Clamp01((float)(GameClock.Time - t0) * ${degreesPerSecond}f / 40f); ${aim('down')} }); return 1;`);
    await gameSeconds(degreesPerSecond < 100 ? 8 : 3);
    console.log(await r(`return string.Format(inv, "${name} chop onto her gunwale at ${degreesPerSecond} degrees a second: {0} strikes{1} (a knock from {2:0} J), {3} fends, the look {4:0} deg down, she lies {5:0.00} m out, top {6:0.00}, kinematic {7}", PolesHeld.Here.Strikes - ${before}, PolesHeld.Here.Strikes > ${before} ? string.Format(inv, ", the blow {0:0.0} J", PolesHeld.Here.LastBlow) : "", HeldPole.KnocksFrom, PolesHeld.Here.Fends - ${fendsBefore}, UnityEngine.Camera.main.transform.eulerAngles.x, UnityEngine.Vector3.Dot(Canoe().transform.position - End(), ToSea()), Canoe().GetComponentInChildren<UnityEngine.Collider>().bounds.max.y, Canoe().Body.isKinematic);`));
  }
  await stopFilm('swing');
} catch (e) { editor.fail(e); }
finally {
  await editor.evaluate('System.AppDomain.CurrentDomain.SetData("b294.drifting", false); System.AppDomain.CurrentDomain.SetData("b294.film", false); UnityEngine.Time.captureFramerate = 0; return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
}
