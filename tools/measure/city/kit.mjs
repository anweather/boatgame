#!/usr/bin/env node
// A city's building kit drawn one kind at a time on the city's workbench (C45, C44, T111; the user's "one building at a time ... a dedicated scene per building type ... 4 variations"): in the open Editor, in edit mode (no Play mode), the workbench scene (Scenes/Modules/CityWorkbench.unity: the building kit, a lit pad, a 1.8 m figure, a camera; WorkbenchPart) opened, each building type laid as its recipe's variations side by side (four by default, the variants a street of them takes from the seed, KitBuildings.Variants, or a common type's four blueprints each on the least plot it fits, KitBlueprints.PlotFor; --mirrored also each mirrored beside it) and each piece of furniture alone, drawn by the city's look (KitMesh, KitDrawn) and rendered by the workbench camera (shaders compiled before each picture, not in the background, so a first picture is never drawn with a stand-in): from the front quarter, down the street, from 100 m, and each variation close and from its corner; --blueprints a common type's four blueprints and their mirrors (KitBlueprints) and a street of twenty from the seed, along it and across it; --candidates the candidate blueprints for the user (BoneKit.Candidates), each alone from 20 m and from the front, with --street-of a street of twenty from those chosen; --bones the bone parts alone (a rib arch from KitParts.Arch, the vertebra stool, the bone bollard, the jaw gate) beside the figure; into <folder>/<city>-<kind>*.png (candidates.txt beside them), its triangles and looks printed, and the seconds it took. The scene is left as it was (nothing saved) and the sailing test opened again.
import { mkdirSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';

const usage = 'node tools/measure/city/kit.mjs <folder> <city> [--types a,b | --no-types] [--furniture [a,b]] [--variations 4] [--seed 13] [--mirrored] [--blueprints] [--candidates [--street-of 0,3,2,4]] [--bones] [--mixed [a,b,c]] [--no-close]';
const args = process.argv.slice(2);
if (args.length < 2 || args.includes('--help')) { console.log(usage); process.exit(args.length < 2 && !args.includes('--help') ? 1 : 0); }
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 && args[i + 1] && !args[i + 1].startsWith('--') ? args[i + 1] : d; };
const folder = path.resolve(args[0]);
const cityId = args[1];
const variations = Number(flag('--variations', 4));
const seed = Number(flag('--seed', 13));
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

const lay = (make, count, gap = 3) => `var old = UnityEngine.GameObject.Find("Kit"); if (old != null) UnityEngine.Object.DestroyImmediate(old);
  var root = new UnityEngine.GameObject("Kit"); root.hideFlags = UnityEngine.HideFlags.DontSave;
  var mesh = new KitMesh(); float x = 0f, deep = 0f; var made = new System.Collections.Generic.List<KitRecipe>(); var vs = KitBuildings.Variants(${seed}, ${count}); var near = new System.Collections.Generic.List<int>(); var hands = new System.Collections.Generic.List<bool>(); var xs = new System.Collections.Generic.List<string>();
  for (int v = 0; v < ${count}; v++) { var r = ${make}; if (r == null) continue; bool hand = hands.Count > made.Count && hands[made.Count]; made.Add(r); for (int m = 0; m < ${mirrored ? 2 : 1}; m++) { mesh.Add(r, new UnityEngine.Vector3(x, 0f, 0f), UnityEngine.Quaternion.identity, hand != (m == 1)); xs.Add(string.Format(inv, "{0:0.##}:{1:0.##}:{2:0.##}:{3}", x, r.frontage, r.depth, (r.type + ": " + r.variant.ToString() + (hand != (m == 1) ? ", mirrored" : "")).Replace(" ", "_"))); x += r.frontage + ${gap}f; deep = UnityEngine.Mathf.Max(deep, r.depth); } }
  if (xs.Count == 0) return "none";
  float wide = x - ${gap}f, high = 0f; foreach (var k in mesh.skins) foreach (var vtx in k.vertices) high = UnityEngine.Mathf.Max(high, vtx.y);
  var pad = UnityEngine.GameObject.Find("Workbench pad"); if (pad != null) { float px1 = UnityEngine.Mathf.Max(50f, wide + 25f), pz1 = UnityEngine.Mathf.Max(30f, deep + 20f); pad.transform.position = new UnityEngine.Vector3((px1 - 10f) * 0.5f, -0.1f, (pz1 - 25f) * 0.5f); pad.transform.localScale = new UnityEngine.Vector3(px1 + 10f, 0.2f, pz1 + 25f); }
  KitDrawn.Draw(root.transform, "Kit", mesh, false); foreach (var t in root.GetComponentsInChildren<UnityEngine.Transform>()) t.gameObject.hideFlags = UnityEngine.HideFlags.DontSave;
  var looks = new System.Collections.Generic.List<string>(); foreach (var k in mesh.skins) looks.Add(k.look);
  return string.Join(",", near) + "#" + string.Format(inv, "{0}|{1:0.##}|{2:0.##}|{3:0.##}|{4}|{5}|{6}", xs.Count, wide, deep, high, mesh.Triangles, string.Join(" ", looks), string.Join(" ", xs));`;

const laid = async (make, count, gap) => {
  const said = await ev(lay(make, count, gap));
  if (said === 'none') return null;
  const [picked, rest] = said.split('#');
  const [n, wide, deep, high, tris, looks, xs] = rest.split('|');
  return { picked, n: Number(n), wide: Number(wide), deep: Number(deep), high: Number(high), tris, looks, xs };
};

const render = (file, eye, at) => ev(`var cam = UnityEngine.GameObject.Find("Workbench camera").GetComponent<UnityEngine.Camera>();
    var at = new UnityEngine.Vector3(${at[0]}f, ${at[1]}f, ${at[2]}f); var eye = new UnityEngine.Vector3(${eye[0]}f, ${eye[1]}f, ${eye[2]}f);
    cam.transform.SetPositionAndRotation(eye, UnityEngine.Quaternion.LookRotation(at - eye));
    var rt = new UnityEngine.RenderTexture(1280, 720, 24); var was = UnityEngine.RenderTexture.active; cam.targetTexture = rt; cam.Render();
    UnityEngine.RenderTexture.active = rt; var tex = new UnityEngine.Texture2D(1280, 720, UnityEngine.TextureFormat.RGB24, false); tex.ReadPixels(new UnityEngine.Rect(0, 0, 1280, 720), 0, 0); tex.Apply();
    cam.targetTexture = null; UnityEngine.RenderTexture.active = was; System.IO.File.WriteAllBytes("${file.replace(/\\/g, '/')}", tex.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(tex); rt.Release(); UnityEngine.Object.DestroyImmediate(rt); return "ok";`);

const shoot = async (file, cx, cz, wide, deep, high, view = 'quarter') => {
  let said;
  if (view === 'across') said = await render(file, [wide * 0.22, 1.7, -14], [wide * 0.32, 1.8, deep * 0.3]);
  else if (view === 'along') said = await render(file, [-4, 1.7, -2.5], [wide * 0.6, 1.6, deep * 0.3]);
  else if (view === 'across-middle') said = await render(file, [wide * 0.5, 1.7, -14], [wide * 0.5, 2.2, deep * 0.3]);
  else if (view === 'street-corner') said = await render(file, [wide + 6, 1.7, -8], [wide * 0.7, 2, deep * 0.3]);
  else {
    const reach = Math.max(wide, high * 1.6, 4);
    let dist = reach * 1.25 + deep * 0.5, side = 0.45, up = Math.max(1.7, high * 0.6 + dist * 0.12);
    if (view === 'street') { dist = Math.max(reach * 0.9, 6); side = 0; up = 1.7; }
    if (view === 'corner') { dist = Math.max(reach * 0.7, 5); side = 1; up = 1.7; }
    if (view === 'far') { dist = 100; side = 0.6; up = 12; }
    if (view === 'at20') { dist = 20; side = 0.35; up = 1.7; }
    if (view === 'front20') { dist = 20; side = 0; up = 1.7; }
    said = await render(file, [cx - dist * side, up, cz - dist], [cx, high * 0.4, cz]);
  }
  if (said !== 'ok') throw new Error(`picture ${file}: ${said}`);
};

let done = false;
try {
  await editor.ready();
  if (await editor.playing()) await editor.stopPlay();
  await editor.evaluate(`UnityEditor.ShaderUtil.allowAsyncCompilation = false; UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${bench}"); return 1;`);
  if ((await ev('return kc != null ? "yes" : "no";')) !== 'yes') throw new Error(`no kit city ${cityId}`);
  const want = (name) => { const v = flag(name, null); return v ? v.split(',') : null; };
  const types = args.includes('--no-types') ? [] : (want('--types') ?? (await ev('var n = new System.Collections.Generic.List<string>(); foreach (var t in kc.types) n.Add(t.name); return string.Join("|", n);')).split('|'));
  const furniture = !args.includes('--furniture') ? [] : (want('--furniture') ?? (await ev('var n = new System.Collections.Generic.List<string>(); foreach (var f in kc.furniture) n.Add(f.name); return string.Join("|", n);')).split('|'));
  const kinds = [...types.map((t) => ({ name: t, furniture: false })), ...furniture.map((f) => ({ name: f, furniture: true }))];
  if (args.includes('--bones')) {
    const bones = [
      ['rib arch', 'new System.Func<KitRecipe>(() => { var r = new KitRecipe("bone", "rib arch", BuildingRole.House, false, 5f, 1f, 1); KitParts.Arch(r, "bone.rib", "bone.vertebra", 0.5f, 4.5f, 0.5f, 0.3f, 0f, 0.4f, 3f, 0.3f); return r; })()'],
      ['vertebra stool', 'KitBuildings.Furniture("bone", "vertebra stool")'],
      ['bone bollard', 'KitBuildings.Furniture("bone", "bone bollard")'],
      ['jaw gate', 'KitBuildings.Furniture("bone", "jaw gate")'],
    ];
    for (const [name, make] of bones) {
      const one = await laid(make, 1);
      const base = path.join(folder, `bones-${safe(name)}`);
      await shoot(`${base}.png`, one.wide / 2, one.deep / 2, Math.max(one.wide, 3), one.deep, Math.max(one.high, 1.8));
      console.log(`bone ${name}: ${one.wide.toFixed(1)} by ${one.deep.toFixed(1)} m, ${one.high.toFixed(1)} m high, ${one.tris} triangles -> ${base}.png`);
    }
    kinds.length = 0;
  }
  if (args.includes('--mixed')) {
    const singles = (flag('--mixed', null) ?? 'oil seller,fishmonger,baleen maker').split(',');
    const at = singles.map((_, i) => 3 + Math.round(i * 14 / Math.max(1, singles.length - 1)));
    const make = `((System.Func<KitRecipe>)(() => {
      var singles = new[] { ${singles.map((n) => `"${q(n)}"`).join(', ')} }; var at = new[] { ${at.join(', ')} }; int s = ${seed} * 100 + v;
      string type = null; for (int i = 0; i < at.Length; i++) if (at[i] == v) type = singles[i];
      if (type == null && v == 13) type = "workshop";
      if (type == null) type = Seeded.Unit(s, 7001) < ${(73 / (222 + 73)).toFixed(3)}f ? "kelp hut" : "rib house";
      var kt = System.Array.Find(kc.types, t => t.name == type); if (kt == null) return null;
      if (KitBlueprints.Has(type)) {
        var bs = new System.Collections.Generic.HashSet<int>(); if (near.Count > 0 && near[near.Count - 1] >= 0) bs.Add(near[near.Count - 1]);
        var all = KitBlueprints.PlotFor(type, -1, kt.frontage, kt.depth); int l = KitBlueprints.Pick(type, all.x, all.y, s, bs);
        near.Add(l); hands.Add(l % KitBlueprints.Hands == 1); var p = KitBlueprints.PlotFor(type, l / KitBlueprints.Hands, kt.frontage, kt.depth);
        return KitBlueprints.Make(kc.id, type, p.x, p.y, s, l / KitBlueprints.Hands);
      }
      near.Add(-1); hands.Add(Seeded.Unit(s, 7002) < 0.5f); return KitBuildings.Make(kc, kt, s, KitBuildings.Variants(s, 1)[0]);
    }))()`;
    const street = await laid(make, 20, 0.4);
    const base = path.join(folder, `${cityId}-mixed-street`);
    await shoot(`${base}-across.png`, street.wide / 2, street.deep / 2, street.wide, street.deep, street.high, 'across');
    await shoot(`${base}-across-middle.png`, street.wide / 2, street.deep / 2, street.wide, street.deep, street.high, 'across-middle');
    await shoot(`${base}-along.png`, street.wide / 2, street.deep / 2, street.wide, street.deep, street.high, 'along');
    await shoot(`${base}-corner.png`, street.wide / 2, street.deep / 2, street.wide, street.deep, street.high, 'street-corner');
    await shoot(`${base}.png`, street.wide / 2, street.deep / 2, street.wide, street.deep, street.high);
    const laidOut = street.xs.split(' ').map((e) => e.split(':').slice(3).join(':').replace(/_/g, ' '));
    console.log(`a mixed street of ${street.n}, ${street.wide.toFixed(0)} m, ${street.tris} triangles (rib houses' blueprint and hand as 2 b + mirrored, -1 another type: ${street.picked}):`);
    laidOut.forEach((w, i) => console.log(`  ${i + 1}. ${w}`));
    console.log(`  -> ${base}-across.png, -across-middle, -along, -corner and the quarter`);
    kinds.length = 0;
  }
  if (args.includes('--candidates')) {
    const lines = [];
    for (const t of types) {
      const names = (await ev(`return string.Join("|", BoneKit.Candidates("${q(t)}"));`)).split('|');
      for (let n = 0; n < names.length; n++) {
        const one = await laid(`BoneKit.Candidate("${q(t)}", ${n}, ${seed})`, 1);
        const file = path.join(folder, `${cityId}-${safe(t)}-candidate-${n + 1}-${safe(names[n])}`);
        await shoot(`${file}.png`, one.wide / 2, one.deep / 2, one.wide, one.deep, one.high, 'at20');
        await shoot(`${file}-front.png`, one.wide / 2, one.deep / 2, one.wide, one.deep, one.high, 'front20');
        const line = await ev(`return BoneKit.CandidateLine("${q(t)}", ${n});`);
        lines.push(`${t} ${n + 1}, ${names[n]} (${one.wide.toFixed(1)} by ${one.deep.toFixed(1)} m, ${one.high.toFixed(1)} m high, ${one.tris} triangles): ${line}`);
        console.log(lines[lines.length - 1]);
      }
    }
    const pickFrom = flag('--street-of', null);
    if (pickFrom) {
      const list = pickFrom.split(',').map(Number);
      const t = types[0];
      const pick = `((System.Func<KitRecipe>)(() => { var list = new[] { ${list.join(', ')} }; var bs = new System.Collections.Generic.HashSet<int>(); if (near.Count > 0) bs.Add(near[near.Count - 1]); int l = KitBlueprints.Pick("candidates", 0f, 0f, ${seed} * 100 + v, bs) % (list.Length * KitBlueprints.Hands); if (bs.Contains(l)) l = (l + KitBlueprints.Hands) % (list.Length * KitBlueprints.Hands); near.Add(l); hands.Add(l % KitBlueprints.Hands == 1); return BoneKit.Candidate("${q(t)}", list[l / KitBlueprints.Hands], ${seed} * 100 + v); }))()`;
      const street = await laid(pick, 20, 0);
      const base = path.join(folder, `${cityId}-${safe(t)}-chosen-street20`);
      await shoot(`${base}.png`, street.wide / 2, street.deep / 2, street.wide, street.deep, street.high);
      await shoot(`${base}-along.png`, street.wide / 2, street.deep / 2, street.wide, street.deep, street.high, 'along');
      await shoot(`${base}-across.png`, street.wide / 2, street.deep / 2, street.wide, street.deep, street.high, 'across');
      lines.push(`a street of twenty from candidates ${list.map((n) => n + 1).join(', ')} and their mirrors (each 2 x its place in that list + mirrored): ${street.picked}`);
      console.log(lines[lines.length - 1]);
    }
    writeFileSync(path.join(folder, 'candidates.txt'), lines.join('\n') + '\n');
    kinds.length = 0;
  }
  for (const k of kinds) {
    const started = Date.now();
    const kt = `System.Array.Find(kc.types, t => t.name == "${q(k.name)}")`;
    const blueprinted = !k.furniture && (await ev(`return KitBlueprints.Has("${q(k.name)}") ? "yes" : "no";`)) === 'yes';
    const plotOf = (b) => `KitBlueprints.PlotFor("${q(k.name)}", ${b}, ${kt}.frontage, ${kt}.depth)`;
    const make = k.furniture
      ? `KitBuildings.Furniture(kc.id, "${q(k.name)}")`
      : blueprinted
        ? `((System.Func<KitRecipe>)(() => { int b = v % KitBlueprints.Count; var p = ${plotOf('b')}; return KitBlueprints.Make(kc.id, "${q(k.name)}", p.x, p.y, ${seed} + v, b); }))()`
        : `${kt} is KitType kt ? KitBuildings.Make(kc, kt, ${seed} + v, vs[v]) : null`;
    const one = await laid(make, k.furniture ? 1 : variations);
    if (!one) { console.log(`${cityId} ${k.name}: no recipe`); continue; }
    const base = path.join(folder, `${cityId}-${safe(k.name)}`);
    await shoot(`${base}.png`, one.wide / 2, one.deep / 2, one.wide, one.deep, one.high);
    if (!k.furniture) {
      await shoot(`${base}-street.png`, one.wide / 2, one.deep / 2, one.wide, one.deep, one.high, 'street');
      await shoot(`${base}-100m.png`, one.wide / 2, one.deep / 2, one.wide, one.deep, one.high, 'far');
    }
    if (!k.furniture && !args.includes('--no-close')) {
      let n = 1;
      for (const each of one.xs.split(' ')) {
        const [x0, w, , said] = each.split(':');
        await shoot(`${base}-${n}.png`, Number(x0) + Number(w) / 2, one.deep / 2, Number(w), one.deep, one.high);
        await shoot(`${base}-${n}-corner.png`, Number(x0) + Number(w) / 2, one.deep / 2, Number(w), one.deep, one.high, 'corner');
        console.log(`  ${n}: ${said.replace(/_/g, ' ')}`);
        n++;
      }
    }
    if (!k.furniture && args.includes('--blueprints')) {
      const eight = await laid(`((System.Func<KitRecipe>)(() => { hands.Add(v % KitBlueprints.Hands == 1); var p = ${plotOf('v / KitBlueprints.Hands')}; return KitBlueprints.Make(kc.id, "${q(k.name)}", p.x, p.y, ${seed} + v, v / KitBlueprints.Hands); }))()`, 8);
      await shoot(`${base}-blueprints.png`, eight.wide / 2, eight.deep / 2, eight.wide, eight.deep, eight.high);
      await shoot(`${base}-blueprints-street.png`, eight.wide / 2, eight.deep / 2, eight.wide, eight.deep, eight.high, 'street');
      console.log(`  the four blueprints and their mirrors: ${eight.tris} triangles -> ${base}-blueprints.png`);
      const pick = `((System.Func<KitRecipe>)(() => { var bs = new System.Collections.Generic.HashSet<int>(); if (near.Count > 0) bs.Add(near[near.Count - 1]); var f = ${kt}; var all = KitBlueprints.PlotFor(f.name, -1, f.frontage, f.depth); int l = KitBlueprints.Pick(f.name, all.x, all.y, ${seed} * 100 + v, bs); near.Add(l); hands.Add(l % KitBlueprints.Hands == 1); var p = ${plotOf('l / KitBlueprints.Hands')}; return KitBlueprints.Make(kc.id, f.name, p.x, p.y, ${seed} * 100 + v, l / KitBlueprints.Hands); }))()`;
      const street = await laid(pick, 20, 0);
      await shoot(`${base}-street20.png`, street.wide / 2, street.deep / 2, street.wide, street.deep, street.high);
      await shoot(`${base}-street20-along.png`, street.wide / 2, street.deep / 2, street.wide, street.deep, street.high, 'along');
      await shoot(`${base}-street20-across.png`, street.wide / 2, street.deep / 2, street.wide, street.deep, street.high, 'across');
      console.log(`  a street of twenty from the seed (blueprint and hand each, as 2 b + mirrored): ${street.picked}; ${street.tris} triangles -> ${base}-street20.png`);
    }
    console.log(`${cityId} ${k.furniture ? 'furniture' : 'type'} ${k.name}: ${one.n} ${k.furniture ? 'piece' : 'laid'}, ${one.wide.toFixed(1)} m wide in all, ${one.deep.toFixed(1)} deep, ${one.high.toFixed(1)} high, ${one.tris} triangles; looks ${one.looks}; ${((Date.now() - started) / 1000).toFixed(1)} s -> ${base}.png`);
  }
  await ev('var old = UnityEngine.GameObject.Find("Kit"); if (old != null) UnityEngine.Object.DestroyImmediate(old); return 1;');
  done = true;
  console.log(`in all ${((Date.now() - t0) / 1000).toFixed(1)} s`);
} catch (e) { editor.fail(e); }
finally {
  await editor.evaluate(`UnityEditor.ShaderUtil.allowAsyncCompilation = true; UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${world}"); return 1;`).catch(() => 0);
}
process.exit(done ? 0 : 1);
