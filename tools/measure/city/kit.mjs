#!/usr/bin/env node
// A city's building kit drawn one kind at a time on the city's workbench (C45, T111; the user's "one building at a time ... a dedicated scene per building type ... 4 variations"): in the open Editor, in edit mode (no Play mode), the workbench scene (Scenes/Modules/CityWorkbench.unity: the building kit, a lit pad, a 1.8 m figure, a camera; WorkbenchPart) opened, each building type laid as its recipe's variations side by side (four by default, seeds 1 to 4, KitBuildings.Make; --mirrored also each mirrored beside it) and each piece of furniture alone, drawn by the city's look (KitMesh, KitDrawn) and rendered by the workbench camera from the front quarter, one picture of them all and one of each variation close, into <folder>/<city>-<kind>.png and <city>-<kind>-<n>.png; its triangles and looks printed, and the seconds it took. The scene is left as it was (nothing saved) and the sailing test opened again.
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';

const usage = 'node tools/measure/city/kit.mjs <folder> <city> [--types a,b | --no-types] [--furniture [a,b]] [--variations 4] [--mirrored] [--no-close]';
const args = process.argv.slice(2);
if (args.length < 2 || args.includes('--help')) { console.log(usage); process.exit(args.length < 2 && !args.includes('--help') ? 1 : 0); }
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 && args[i + 1] && !args[i + 1].startsWith('--') ? args[i + 1] : d; };
const folder = path.resolve(args[0]);
const cityId = args[1];
const variations = Number(flag('--variations', 4));
const mirrored = args.includes('--mirrored');
mkdirSync(folder, { recursive: true });
const inv = 'System.Globalization.CultureInfo.InvariantCulture';
const pre = `var inv = ${inv}; var kc = KitBuildings.City("${cityId}");`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));
const bench = 'Assets/Boat/Scenes/Modules/CityWorkbench.unity';
const world = 'Assets/Boat/Scenes/SailingTest.unity';
const safe = (n) => n.replace(/[^A-Za-z0-9]+/g, '-').replace(/^-|-$/g, '').toLowerCase();
const q = (n) => n.replace(/\\/g, '\\\\').replace(/"/g, '\\"');
const t0 = Date.now();

const lay = (make, count) => `var old = UnityEngine.GameObject.Find("Kit"); if (old != null) UnityEngine.Object.DestroyImmediate(old);
  var root = new UnityEngine.GameObject("Kit"); root.hideFlags = UnityEngine.HideFlags.DontSave;
  var mesh = new KitMesh(); float x = 0f, deep = 0f; var xs = new System.Collections.Generic.List<string>();
  for (int v = 0; v < ${count}; v++) { var r = ${make}; if (r == null) continue; for (int m = 0; m < ${mirrored ? 2 : 1}; m++) { mesh.Add(r, new UnityEngine.Vector3(x, 0f, 0f), UnityEngine.Quaternion.identity, m == 1); xs.Add(string.Format(inv, "{0:0.##}:{1:0.##}", x, r.frontage)); x += r.frontage + 3f; deep = UnityEngine.Mathf.Max(deep, r.depth); } }
  if (xs.Count == 0) return "none";
  float wide = x - 3f, high = 0f; foreach (var k in mesh.skins) foreach (var vtx in k.vertices) high = UnityEngine.Mathf.Max(high, vtx.y);
  var drawn = KitDrawn.Draw(root.transform, "Kit", mesh, false); foreach (var t in root.GetComponentsInChildren<UnityEngine.Transform>()) t.gameObject.hideFlags = UnityEngine.HideFlags.DontSave;
  var looks = new System.Collections.Generic.List<string>(); foreach (var k in mesh.skins) looks.Add(k.look);
  return string.Format(inv, "{0}|{1:0.##}|{2:0.##}|{3:0.##}|{4}|{5}|{6}", xs.Count, wide, deep, high, mesh.Triangles, string.Join(" ", looks), string.Join(" ", xs));`;

const shoot = async (file, cx, cz, wide, deep, high) => {
  const reach = Math.max(wide, high * 1.6, 4);
  const dist = reach * 1.25 + deep * 0.5;
  const out = file.replace(/\\/g, '/');
  return ev(`var cam = UnityEngine.GameObject.Find("Workbench camera").GetComponent<UnityEngine.Camera>();
    var at = new UnityEngine.Vector3(${cx}f, ${high * 0.4}f, ${cz}f); var eye = new UnityEngine.Vector3(${cx - dist * 0.45}f, ${Math.max(1.7, high * 0.6 + dist * 0.12)}f, ${cz - dist}f);
    cam.transform.SetPositionAndRotation(eye, UnityEngine.Quaternion.LookRotation(at - eye));
    var rt = new UnityEngine.RenderTexture(1280, 720, 24); var was = UnityEngine.RenderTexture.active; cam.targetTexture = rt; cam.Render();
    UnityEngine.RenderTexture.active = rt; var tex = new UnityEngine.Texture2D(1280, 720, UnityEngine.TextureFormat.RGB24, false); tex.ReadPixels(new UnityEngine.Rect(0, 0, 1280, 720), 0, 0); tex.Apply();
    cam.targetTexture = null; UnityEngine.RenderTexture.active = was; System.IO.File.WriteAllBytes("${out}", tex.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(tex); rt.Release(); UnityEngine.Object.DestroyImmediate(rt); return "ok";`);
};

let done = false;
try {
  await editor.ready();
  if (await editor.playing()) await editor.stopPlay();
  await editor.evaluate(`UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${bench}"); return 1;`);
  if ((await ev('return kc != null ? "yes" : "no";')) !== 'yes') throw new Error(`no kit city ${cityId}`);
  const want = (name) => { const v = flag(name, null); return v ? v.split(',') : null; };
  const types = args.includes('--no-types') ? [] : (want('--types') ?? (await ev('var n = new System.Collections.Generic.List<string>(); foreach (var t in kc.types) n.Add(t.name); return string.Join("|", n);')).split('|'));
  const furniture = !args.includes('--furniture') ? [] : (want('--furniture') ?? (await ev('var n = new System.Collections.Generic.List<string>(); foreach (var f in kc.furniture) n.Add(f.name); return string.Join("|", n);')).split('|'));
  const kinds = [...types.map((t) => ({ name: t, furniture: false })), ...furniture.map((f) => ({ name: f, furniture: true }))];
  for (const k of kinds) {
    const started = Date.now();
    const make = k.furniture
      ? `KitBuildings.Furniture(kc.id, "${q(k.name)}")`
      : `System.Array.Find(kc.types, t => t.name == "${q(k.name)}") is KitType kt ? KitBuildings.Make(kc, kt, 1 + v, v) : null`;
    const said = await ev(lay(make, k.furniture ? 1 : variations));
    if (said === 'none') { console.log(`${cityId} ${k.name}: no recipe`); continue; }
    const [count, wide, deep, high, tris, looks, xs] = said.split('|');
    const base = path.join(folder, `${cityId}-${safe(k.name)}`);
    const shot = await shoot(`${base}.png`, Number(wide) / 2, Number(deep) / 2, Number(wide), Number(deep), Number(high));
    if (shot !== 'ok') throw new Error(`picture: ${shot}`);
    if (!k.furniture && !args.includes('--no-close')) {
      let n = 1;
      for (const one of xs.split(' ')) {
        const [x0, w] = one.split(':').map(Number);
        await shoot(`${base}-${n}.png`, x0 + w / 2, Number(deep) / 2, w, Number(deep), Number(high));
        n++;
      }
    }
    console.log(`${cityId} ${k.furniture ? 'furniture' : 'type'} ${k.name}: ${count} ${k.furniture ? 'piece' : 'laid'}, ${Number(wide).toFixed(1)} m wide in all, ${Number(deep).toFixed(1)} deep, ${Number(high).toFixed(1)} high, ${tris} triangles; looks ${looks}; ${((Date.now() - started) / 1000).toFixed(1)} s -> ${base}.png`);
  }
  await ev('var old = UnityEngine.GameObject.Find("Kit"); if (old != null) UnityEngine.Object.DestroyImmediate(old); return 1;');
  done = true;
  console.log(`in all ${((Date.now() - t0) / 1000).toFixed(1)} s`);
} catch (e) { editor.fail(e); }
finally {
  await editor.evaluate(`UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${world}"); return 1;`).catch(() => 0);
}
process.exit(done ? 0 : 1);
