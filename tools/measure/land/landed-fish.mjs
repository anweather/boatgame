#!/usr/bin/env node
// The fish a line lands, pictured on the ship's deck (M10, the material library's fish): in Play mode in the open Editor, the ship laid at her pier, a fish dropped on her main deck as a hauled line drops it, and pictured close in the noon sun and under a grey sky, from beside and from above, into <folder>/fish-<sky>-<view>.jpg.
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/land/landed-fish.mjs <folder> [--hour 12.5] [--size 1600x900]
    pictures a landed fish on the ship's deck in sun and grey into <folder>`;
const args = process.argv.slice(2);
const option = (name, fallback) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : fallback; };
if (!args[0] || args[0].startsWith('--')) { console.log(usage); process.exit(args[0] === '--help' ? 0 : 2); }
const folder = path.resolve(args[0]).replace(/\\/g, '/');
const hour = Number(option('--hour', 12.5));
const [width, height] = option('--size', '1600x900').split('x').map(Number);

const pre = `var inv = System.Globalization.CultureInfo.InvariantCulture;
void Sky(bool grey) { var sky = SkyInScene.Handed.InScene; sky.SetHour(${hour}f); var w = new WeatherCells.Local(); w.overcast = grey ? 0.9f : 0f; w.humidity = grey ? 0.6f : 0.12f; sky.force = w; }
void Shot(string name, UnityEngine.Vector3 at, UnityEngine.Vector3 focus, float fov) { var g = new UnityEngine.GameObject("M10 look"); var c = g.AddComponent<UnityEngine.Camera>(); c.CopyFrom(UnityEngine.Camera.main); c.fieldOfView = fov; c.nearClipPlane = 0.02f; var rt = new UnityEngine.RenderTexture(${width}, ${height}, 24); c.targetTexture = rt; g.transform.SetPositionAndRotation(at, UnityEngine.Quaternion.LookRotation(focus - at)); c.Render(); UnityEngine.RenderTexture.active = rt; var tex = new UnityEngine.Texture2D(${width}, ${height}, UnityEngine.TextureFormat.RGB24, false); tex.ReadPixels(new UnityEngine.Rect(0, 0, ${width}, ${height}), 0, 0); tex.Apply(); UnityEngine.RenderTexture.active = null; System.IO.File.WriteAllBytes("${folder}/" + name + ".jpg", tex.EncodeToJPG(92)); c.targetTexture = null; rt.Release(); UnityEngine.Object.Destroy(rt); UnityEngine.Object.Destroy(tex); UnityEngine.Object.Destroy(g); }`;
const r = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`, { timeoutSeconds: 120 }));

try {
  await take('landed-fish');
  mkdirSync(folder, { recursive: true });
  await editor.ready();
  if (await editor.playing()) await editor.stopPlay();
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Village.Instance != null && Islands.Instance.Ready && OwnRafts.Instance != null && LooseThings.Instance != null' });
  await editor.gizmos(false);
  await r('if (PatchesShown.Instance == null) OwnRafts.Instance.LayShip(); return 1;');
  await editor.until('return PatchesShown.Instance != null;', { seconds: 60 });
  await editor.frames(30);
  await r(`if (System.AppDomain.CurrentDomain.GetData("m10.fish") != null) return 0; var ship = PatchesShown.Instance.GetComponent<Boat>(); var at = ship.transform.TransformPoint(new UnityEngine.Vector3(1.2f, ShipPlan.MainDeck + 0.3f, -4f)); var fish = LooseThings.Instance.MakeNew(LooseKind.Fish, at, ship.transform.rotation * UnityEngine.Quaternion.Euler(0f, 70f, 0f)); System.AppDomain.CurrentDomain.SetData("m10.fish", fish.transform); return 1;`);
  await editor.seconds(3);
  for (const grey of [false, true]) {
    await r(`Sky(${grey}); return 1;`);
    await editor.seconds(4);
    const sky = grey ? 'grey' : 'sun';
    console.log(await r(`var f = (UnityEngine.Transform)System.AppDomain.CurrentDomain.GetData("m10.fish"); var p = f.position; var side = f.right; side.y = 0f; side.Normalize();
Shot("fish-${sky}-beside", p + side * 0.75f + UnityEngine.Vector3.up * 0.32f, p, 40f);
Shot("fish-${sky}-above", p + side * 0.25f + UnityEngine.Vector3.up * 0.9f, p, 40f);
Shot("fish-${sky}-deck", p + side * 2.6f + UnityEngine.Vector3.up * 1.5f - f.forward * 0.6f, p, 45f);
var m = f.GetComponentInChildren<UnityEngine.Renderer>().sharedMaterial; return string.Format(inv, "${sky}: the fish at ({0:0.0}, {1:0.0}, {2:0.0}) drawn in {3}", p.x, p.y, p.z, m.name);`));
  }
  console.log(`pictures: ${folder}/fish-{sun,grey}-{beside,above,deck}.jpg`);
} catch (e) { editor.fail(e); }
finally {
  await editor.stopPlay().catch(() => { });
}
