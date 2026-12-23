#!/usr/bin/env node
// Experiment #1162, the Unity half: in the open Editor's Play mode, the helm at the ship's wheel 600 m out at sea looks at a swimmer posed by hand 60, 100 and 150 m ahead (the helm turned back to them), fresh, tiring (head lower, strokes slower) and nearly spent (an arm raised over the water); one picture each, to the folder given (node core/Experiments/E1162/pictures.mjs <folder>).
import * as editor from '../../../tools/lib/editor.mjs';
import { take } from '../../../tools/lib/lock.mjs';
import fs from 'node:fs';
import path from 'node:path';

const folder = path.resolve(process.argv[2] ?? 'docs/research/experiments/1162-swimmer-tiring');
fs.mkdirSync(folder, { recursive: true });
const states = [
  { name: 'fresh', head: 0.25, pace: 1.2, arm: false },
  { name: 'tiring', head: 0.17, pace: 0.8, arm: false },
  { name: 'spent', head: 0.1, pace: 0.6, arm: true },
];
const distances = [60, 100, 150];
const pre = 'var ship = OwnRafts.Instance.ship; var s = Sailor.Mine; var sea = SeaInScene.Handed.InScene;';
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));

const poseOf = (d, st) => `var body = UnityEngine.GameObject.Find("E1162 swimmer"); var rb = body != null ? body.GetComponent<RobotBody>() : RobotBody.Make("E1162 swimmer", false, 2);
var back = ship.transform.forward; back.y = 0f; back.Normalize(); var side = UnityEngine.Vector3.Cross(UnityEngine.Vector3.up, back);
var at = ship.transform.position + back * ${d}f + side * ${(d * 0.45).toFixed(1)}f; at.y = sea.HeightAt(at);
var eyes = at + UnityEngine.Vector3.up * (${st.head}f - 0.12f);
var face = (ship.transform.position - at); face.y = 0f; float yaw = UnityEngine.Mathf.Atan2(face.x, face.z) * UnityEngine.Mathf.Rad2Deg;
UnityEngine.Vector3? right = ${st.arm ? 'eyes + UnityEngine.Vector3.up * 0.8f + UnityEngine.Quaternion.Euler(0f, yaw, 0f) * UnityEngine.Vector3.right * 0.25f' : 'null'};
for (int i = 0; i < 40; i++) rb.Pose(eyes, yaw, ${st.pace}f, 0f, true, 0f, null, right);
var cam = UnityEngine.Camera.main; var mark = UnityEngine.GameObject.Find("E1162 eye"); if (mark == null) { mark = new UnityEngine.GameObject("E1162 eye"); mark.transform.SetParent(ship.transform, false); mark.transform.position = cam.transform.position; }
s.enabled = false; var eye = mark.transform.position; cam.fieldOfView = 60f;
cam.transform.SetPositionAndRotation(eye, UnityEngine.Quaternion.LookRotation(at + UnityEngine.Vector3.up * 0.2f - eye));
return string.Format(System.Globalization.CultureInfo.InvariantCulture, "the swimmer at ({0:0.0}, {1:0.00}, {2:0.0}), {3:0.0} m from the helm's eye, its body at y {4:0.00}", at.x, at.y, at.z, (at - eye).magnitude, rb.transform.position.y);`;

try {
  await take('e1162-pictures');
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Islands.Instance != null && Islands.Instance.Ready && OwnRafts.Instance != null' });
  await ev(`SkyInScene.Handed.InScene.SetHour(15.5f); OwnRafts.Instance.LayShip(); return 1;`);
  await editor.seconds(2);
  console.log(await ev(`var from = ship.transform.position; var found = false; var c = from;
for (int d = 600; d <= 3000 && !found; d += 300) for (int k = 0; k < 16 && !found; k++) { float a = k * UnityEngine.Mathf.PI / 8f; c = from + new UnityEngine.Vector3(UnityEngine.Mathf.Cos(a), 0f, UnityEngine.Mathf.Sin(a)) * d; bool deep = true;
  for (int j = 0; j < 24 && deep; j++) for (int r = 0; r <= 400 && deep; r += 50) deep = Icebergs.Depth(c.x + UnityEngine.Mathf.Cos(j * UnityEngine.Mathf.PI / 12f) * r, c.z + UnityEngine.Mathf.Sin(j * UnityEngine.Mathf.PI / 12f) * r) > 60.0; found = deep; }
ship.Afloat.HeldBy = null; ship.Afloat.ShowTie(null, 0f); c.y = SeaInScene.Handed.Level; var at = ship.Afloat.Floating(SeaInScene.Handed, c);
Castaway.Instance.Place(ship, at, ship.Afloat.Level(SeaInScene.Handed, at, ship.transform.rotation)); ship.Afloat.Stir();
s.Board(ship, ship.transform.TransformPoint(ShipPlan.Helm)); s.TestMove(UnityEngine.Vector2.zero); return "ship at " + at + (found ? "" : " (no deep water found)");`));
  await editor.seconds(4);
  for (const d of distances) {
    for (const st of states) {
      const pose = poseOf(d, st);
      await ev(pose);
      await editor.seconds(1.5);
      console.log(await ev(pose));
      await editor.frames(2);
      await ev(pose);
      await editor.frames(1);
      const file = path.join(folder, `helm-${d}m-${st.name}.png`);
      await editor.capture(file);
      console.log(`${d} m ${st.name}: ${file}`);
    }
  }
  const close = `var nearCam = UnityEngine.Camera.main; var swimmerAt = rb.transform.position + UnityEngine.Vector3.up * 1.6f;
var nearFrom = swimmerAt + (ship.transform.position - swimmerAt).normalized * 5f + UnityEngine.Vector3.up * 1.2f; nearCam.transform.SetPositionAndRotation(nearFrom, UnityEngine.Quaternion.LookRotation(swimmerAt - nearFrom)); return 1;`;
  await ev(poseOf(60, states[2]));
  await editor.seconds(1);
  await ev(poseOf(60, states[2]).replace(/return string\.Format[\s\S]*$/, '') + close);
  await editor.frames(1);
  await editor.capture(path.join(folder, 'close-spent.png'));
  console.log('close: the spent swimmer from 5 m');
  const errs = (await editor.gameErrors?.())?.ours ?? [];
  console.log(`errors of ours in play: ${errs.length}`);
  await editor.stopPlay();
} catch (e) {
  editor.fail(e);
}
