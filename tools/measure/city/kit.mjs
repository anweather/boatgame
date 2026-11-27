#!/usr/bin/env node
// A city's building kit drawn in play, one kind at a time (C45, the user's "one building at a time ... a dedicated scene per building type ... 4 variations"): in the open Editor's Play mode in the city's own scene (Scenes/Modules/City.unity), each building type laid as its recipe's variations side by side (four by default, the variants a street of them takes from the seed, KitBuildings.Variants, --seed 13) and each beside a post 1.8 m high (a person's height), on a bare pad 20 m over the sea 300 m off the quay's end, drawn by City/KitDrawn from KitMesh; a picture of each from the front quarter, a type's row also from its street side and from 100 m, and each variation close from the quarter and its corner, into <folder>/<city>-<kind>.png, -street.png, -100m.png, -<n>.png and -<n>-corner.png; --blueprints (a common type's, KitBlueprints) also its four blueprints and their mirrors side by side (-blueprints.png, -blueprints-street.png) and a street of twenty laid plot against plot as the city picks them, never the same blueprint and hand beside itself (-street20.png from the quarter, -street20-along.png walking down it); --candidates (the bone city's rib house and kelp hut, BoneKit.Candidates) each candidate blueprint alone, 20 m off its front quarter and front, with its guide line or the line it needs in candidates.txt; its triangles and looks printed. The sailing test scene is opened again at the end.
import { mkdirSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/city/kit.mjs <folder> <city> [--types a,b | --no-types] [--furniture [a,b]] [--variations 4] [--seed 13] [--blueprints] [--candidates [--street-of 0,3,2,4]] [--hour 10] [--no-close]';
const args = process.argv.slice(2);
if (args.length < 2 || args.includes('--help')) { console.log(usage); process.exit(args.length < 2 && !args.includes('--help') ? 1 : 0); }
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 && args[i + 1] && !args[i + 1].startsWith('--') ? args[i + 1] : d; };
const folder = path.resolve(args[0]);
const cityId = args[1];
const variations = Number(flag('--variations', 4));
const seed = Number(flag('--seed', 13));
const hour = Number(flag('--hour', 10));
mkdirSync(folder, { recursive: true });
const inv = 'System.Globalization.CultureInfo.InvariantCulture';
const pre = `var c = CityScene.Instance; var p = c.Plan; var s = Sailor.Mine; var inv = ${inv}; float sea = Sea.Instance != null ? Sea.Instance.level : 0f; var kc = KitBuildings.City("${cityId}");`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));
const scene = 'Assets/Boat/Scenes/Modules/City.unity';
const world = 'Assets/Boat/Scenes/SailingTest.unity';
const safe = (n) => n.replace(/[^A-Za-z0-9]+/g, '-').replace(/^-|-$/g, '').toLowerCase();
const q = (n) => n.replace(/\\/g, '\\\\').replace(/"/g, '\\"');

const lay = (make, count, marker, gap = 3) => `var old = UnityEngine.GameObject.Find("Kit pad"); if (old != null) UnityEngine.Object.DestroyImmediate(old);
  var e2 = p.quayEnd + p.seaward * 300f; var pad = new UnityEngine.GameObject("Kit pad").transform; pad.position = c.World(new UnityEngine.Vector3(e2.x, sea + 20f, e2.y));
  var mesh = new KitMesh(); float x = 0f, deep = 0f; var made = new System.Collections.Generic.List<KitRecipe>(); var vs = KitBuildings.Variants(${seed}, ${count}); var near = new System.Collections.Generic.List<int>(); var hands = new System.Collections.Generic.List<bool>();
  for (int v = 0; v < ${count}; v++) { var r = ${make}; if (r == null) continue; mesh.Add(r, new UnityEngine.Vector3(x, 0f, 0f), UnityEngine.Quaternion.identity, hands.Count > made.Count && hands[made.Count]); made.Add(r); x += r.frontage + ${gap}f; deep = UnityEngine.Mathf.Max(deep, r.depth); }
  if (made.Count == 0) return "none";
  ${marker ? 'mesh.Add(new KitSolid(SolidShape.Round, CityLooks.Stone, 0, new UnityEngine.Vector3(x + 0.5f, 0.9f, 0.5f), new UnityEngine.Vector3(0.15f, 1.8f, 0.15f), UnityEngine.Quaternion.identity, 0), UnityEngine.Vector3.zero, UnityEngine.Quaternion.identity); x += 1.5f;' : ''}
  float wide = x - ${gap}f, high = 0f; foreach (var k in mesh.skins) foreach (var vtx in k.vertices) high = UnityEngine.Mathf.Max(high, vtx.y);
  var floor = UnityEngine.GameObject.CreatePrimitive(UnityEngine.PrimitiveType.Cube); floor.name = "Pad"; floor.transform.SetParent(pad, false); floor.transform.localPosition = new UnityEngine.Vector3(wide * 0.5f, -0.1f, deep * 0.5f); floor.transform.localScale = new UnityEngine.Vector3(wide + 8f, 0.2f, deep + 8f);
  floor.GetComponent<UnityEngine.MeshRenderer>().sharedMaterial = KitDrawn.Material(CityLooks.Stone);
  KitDrawn.Draw(pad, "Kit", mesh, false);
  var looks = new System.Collections.Generic.List<string>(); foreach (var k in mesh.skins) looks.Add(k.look);
  var xs = new System.Collections.Generic.List<string>(); float at = 0f; foreach (var r in made) { xs.Add(string.Format(inv, "{0:0.##}:{1:0.##}:{2:0.##}:{3}", at, r.frontage, r.depth, r.variant.ToString().Replace(" ", "_"))); at += r.frontage + ${gap}f; }
  return string.Format(inv, "{0}|{1:0.##}|{2:0.##}|{3:0.##}|{4}|{5}|{6}", made.Count, wide, deep, high, mesh.Triangles, string.Join(" ", looks), string.Join(" ", xs));`;

const look = async (file, cx, cz, wide, deep, high, view = 'quarter') => {
  const reach = Math.max(wide, high * 1.6, 4);
  let dist = reach * 1.1 + deep * 0.5, side = 0.45, up = Math.max(1.7, high * 0.55);
  if (view === 'street') { dist = Math.max(reach * 0.9, 6); side = 0; up = 1.7; }
  if (view === 'corner') { dist = Math.max(reach * 0.7, 5); side = 1; up = 1.7; }
  if (view === 'far') { dist = 100; side = 0.6; up = 12; }
  if (view === 'at20') { dist = 20; side = 0.35; up = 1.7; }
  if (view === 'front20') { dist = 20; side = 0; up = 1.7; }
  if (view === 'across') { await ev(`var pad = UnityEngine.GameObject.Find("Kit pad").transform; var at = pad.position + new UnityEngine.Vector3(${wide * 0.32}f, 1.8f, ${deep * 0.3}f); var eye = pad.position + new UnityEngine.Vector3(${wide * 0.22}f, 1.7f, -14f); s.enabled = true; s.Fly(true); var l = (at - eye).normalized; s.Strand(eye - UnityEngine.Vector3.up * s.standHeight, UnityEngine.Mathf.Atan2(l.x, l.z) * UnityEngine.Mathf.Rad2Deg); s.TestLook(() => at); return 1;`); await editor.frames(40); await editor.capture(file); return; }
  if (view === 'along') { await ev(`var pad = UnityEngine.GameObject.Find("Kit pad").transform; var at = pad.position + new UnityEngine.Vector3(${wide * 0.6}f, 1.6f, ${deep * 0.3}f); var eye = pad.position + new UnityEngine.Vector3(-4f, 1.7f, -2.5f); s.enabled = true; s.Fly(true); var l = (at - eye).normalized; s.Strand(eye - UnityEngine.Vector3.up * s.standHeight, UnityEngine.Mathf.Atan2(l.x, l.z) * UnityEngine.Mathf.Rad2Deg); s.TestLook(() => at); return 1;`); await editor.frames(40); await editor.capture(file); return; }
  await ev(`var pad = UnityEngine.GameObject.Find("Kit pad").transform; var at = pad.position + new UnityEngine.Vector3(${cx}f, ${high * 0.4}f, ${cz}f); var eye = pad.position + new UnityEngine.Vector3(${cx - dist * side}f, ${up}f, ${cz - dist}f);
    s.enabled = true; s.Fly(true); var l = (at - eye).normalized; s.Strand(eye - UnityEngine.Vector3.up * s.standHeight, UnityEngine.Mathf.Atan2(l.x, l.z) * UnityEngine.Mathf.Rad2Deg); s.TestLook(() => at); return 1;`);
  await editor.frames(40);
  await editor.capture(file);
};

let done = false;
try {
  await take('kit.mjs');
  await editor.ready();
  if (await editor.playing()) await editor.stopPlay();
  await editor.evaluate(`UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${scene}"); return 1;`);
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 1f && CityScene.Instance != null' });
  await editor.until('return CityScene.Instance.Arrived;', { seconds: 300, every: 1000, what: 'the city laid and the player on its quay' });
  if ((await ev('return kc != null ? "yes" : "no";')) !== 'yes') throw new Error(`no kit city ${cityId}`);
  await ev(`Sky.Instance.ShiftHour(UnityEngine.Mathf.Repeat(${hour}f - Sky.Instance.hour, 24f)); return 1;`);
  const want = (name) => { const v = flag(name, null); return v ? v.split(',') : null; };
  const types = args.includes('--no-types') ? [] : (want('--types') ?? (await ev('var n = new System.Collections.Generic.List<string>(); foreach (var t in kc.types) n.Add(t.name); return string.Join("|", n);')).split('|'));
  const furniture = !args.includes('--furniture') ? [] : (want('--furniture') ?? (await ev('var n = new System.Collections.Generic.List<string>(); foreach (var f in kc.furniture) n.Add(f.name); return string.Join("|", n);')).split('|'));
  const kinds = [...types.map((t) => ({ name: t, furniture: false })), ...furniture.map((f) => ({ name: f, furniture: true }))];
  if (args.includes('--candidates')) {
    const lines = [];
    for (const t of types) {
      const names = (await ev(`return string.Join("|", BoneKit.Candidates("${q(t)}"));`)).split('|');
      for (let n = 0; n < names.length; n++) {
        const said = await ev(lay(`BoneKit.Candidate("${q(t)}", ${n}, ${seed})`, 1, true));
        const [, w, d, h, tris] = said.split('|');
        const file = path.join(folder, `${cityId}-${safe(t)}-candidate-${n + 1}-${safe(names[n])}`);
        await look(`${file}.png`, Number(w) / 2, Number(d) / 2, Number(w), Number(d), Number(h), 'at20');
        await look(`${file}-front.png`, Number(w) / 2, Number(d) / 2, Number(w), Number(d), Number(h), 'front20');
        const line = await ev(`return BoneKit.CandidateLine("${q(t)}", ${n});`);
        lines.push(`${t} ${n + 1}, ${names[n]} (${Number(w).toFixed(1)} by ${Number(d).toFixed(1)} m, ${Number(h).toFixed(1)} m high, ${tris} triangles): ${line}`);
        console.log(lines[lines.length - 1]);
      }
    }
    const pickFrom = flag('--street-of', null);
    if (pickFrom) {
      const list = pickFrom.split(',').map(Number);
      const t = types[0];
      const pick = `((System.Func<KitRecipe>)(() => { var list = new[] { ${list.join(', ')} }; var bs = new System.Collections.Generic.HashSet<int>(); if (near.Count > 0) bs.Add(near[near.Count - 1]); int l = KitBlueprints.Pick("candidates", 0f, 0f, ${seed} * 100 + v, bs) % (list.Length * KitBlueprints.Hands); if (bs.Contains(l)) l = (l + KitBlueprints.Hands) % (list.Length * KitBlueprints.Hands); near.Add(l); hands.Add(l % KitBlueprints.Hands == 1); return BoneKit.Candidate("${q(t)}", list[l / KitBlueprints.Hands], ${seed} * 100 + v); }))()`;
      const street = await ev(lay(pick, 20, true, 0).replace('return string.Format(inv, "{0}|', 'return string.Join(",", near) + "#" + string.Format(inv, "{0}|'));
      const [laid, rest] = street.split('#');
      const [, sw, sd, sh] = rest.split('|');
      const base = path.join(folder, `${cityId}-${safe(t)}-chosen-street20`);
      await look(`${base}.png`, Number(sw) / 2, Number(sd) / 2, Number(sw), Number(sd), Number(sh));
      await look(`${base}-along.png`, Number(sw) / 2, Number(sd) / 2, Number(sw), Number(sd), Number(sh), 'along');
      await look(`${base}-across.png`, Number(sw) / 2, Number(sd) / 2, Number(sw), Number(sd), Number(sh), 'across');
      lines.push(`a street of twenty from candidates ${list.map((n) => n + 1).join(', ')} and their mirrors (each 2 x its place in that list + mirrored): ${laid}`);
      console.log(lines[lines.length - 1]);
    }
    writeFileSync(path.join(folder, 'candidates.txt'), lines.join('\n') + '\n');
    await ev('var old = UnityEngine.GameObject.Find("Kit pad"); if (old != null) UnityEngine.Object.DestroyImmediate(old); s.TestLook(() => null); s.Fly(false); return 1;');
    done = true;
    kinds.length = 0;
  }
  for (const k of kinds) {
    const make = k.furniture
      ? `KitBuildings.Furniture(kc.id, "${q(k.name)}")`
      : `System.Array.Find(kc.types, t => t.name == "${q(k.name)}") is KitType kt ? KitBuildings.Make(kc, kt, ${seed} + v, vs[v]) : null`;
    const said = await ev(lay(make, k.furniture ? 1 : variations, true));
    if (said === 'none') { console.log(`${cityId} ${k.name}: no recipe`); continue; }
    const [count, wide, deep, high, tris, looks, xs] = said.split('|');
    const base = path.join(folder, `${cityId}-${safe(k.name)}`);
    await look(`${base}.png`, Number(wide) / 2, Number(deep) / 2, Number(wide), Number(deep), Number(high));
    if (!k.furniture) {
      await look(`${base}-street.png`, Number(wide) / 2, Number(deep) / 2, Number(wide), Number(deep), Number(high), 'street');
      await look(`${base}-100m.png`, Number(wide) / 2, Number(deep) / 2, Number(wide), Number(deep), Number(high), 'far');
    }
    if (!k.furniture && !args.includes('--no-close')) {
      let n = 1;
      for (const one of xs.split(' ')) {
        const [x0, w, , said] = one.split(':');
        await look(`${base}-${n}.png`, Number(x0) + Number(w) / 2, Number(deep) / 2, Number(w), Number(deep), Number(high));
        await look(`${base}-${n}-corner.png`, Number(x0) + Number(w) / 2, Number(deep) / 2, Number(w), Number(deep), Number(high), 'corner');
        console.log(`  ${n}: ${said.replace(/_/g, ' ')}`);
        n++;
      }
    }
    if (!k.furniture && args.includes('--blueprints')) {
      const kt = `System.Array.Find(kc.types, t => t.name == "${q(k.name)}")`;
      const eight = await ev(lay(`((System.Func<KitRecipe>)(() => { hands.Add(v % KitBlueprints.Hands == 1); return KitBlueprints.Make(kc.id, "${q(k.name)}", ${kt}.frontage, ${kt}.depth, ${seed} + v, v / KitBlueprints.Hands); }))()`, 8, true));
      const [, ew, ed, eh, etris] = eight.split('|');
      await look(`${base}-blueprints.png`, Number(ew) / 2, Number(ed) / 2, Number(ew), Number(ed), Number(eh));
      await look(`${base}-blueprints-street.png`, Number(ew) / 2, Number(ed) / 2, Number(ew), Number(ed), Number(eh), 'street');
      console.log(`  the four blueprints and their mirrors: ${etris} triangles -> ${base}-blueprints.png`);
      const pick = `((System.Func<KitRecipe>)(() => { var bs = new System.Collections.Generic.HashSet<int>(); if (near.Count > 0) bs.Add(near[near.Count - 1]); var f = ${kt}; int l = KitBlueprints.Pick(f.name, f.frontage, f.depth, ${seed} * 100 + v, bs); near.Add(l); hands.Add(l % KitBlueprints.Hands == 1); return KitBlueprints.Make(kc.id, f.name, f.frontage, f.depth, ${seed} * 100 + v, l / KitBlueprints.Hands); }))()`;
      const street = await ev(lay(pick, 20, true, 0) .replace('return string.Format(inv, "{0}|', 'return string.Join(",", near) + "#" + string.Format(inv, "{0}|'));
      const [laid, rest] = street.split('#');
      const [, sw, sd, sh, stris] = rest.split('|');
      await look(`${base}-street20.png`, Number(sw) / 2, Number(sd) / 2, Number(sw), Number(sd), Number(sh));
      await look(`${base}-street20-along.png`, Number(sw) / 2, Number(sd) / 2, Number(sw), Number(sd), Number(sh), 'along');
      await look(`${base}-street20-across.png`, Number(sw) / 2, Number(sd) / 2, Number(sw), Number(sd), Number(sh), 'across');
      console.log(`  a street of twenty from the seed (blueprint and hand each, as 2 b + mirrored): ${laid}; ${stris} triangles -> ${base}-street20.png`);
    }
    console.log(`${cityId} ${k.furniture ? 'furniture' : 'type'} ${k.name}: ${count} ${k.furniture ? 'piece' : 'variations'}, ${Number(wide).toFixed(1)} m wide in all, ${Number(deep).toFixed(1)} deep, ${Number(high).toFixed(1)} high, ${tris} triangles; looks ${looks} -> ${base}.png`);
  }
  await ev('var old = UnityEngine.GameObject.Find("Kit pad"); if (old != null) UnityEngine.Object.DestroyImmediate(old); s.TestLook(() => null); s.Fly(false); return 1;');
  done = true;
} catch (e) { editor.fail(e); }
finally {
  if (await editor.playing().catch(() => false)) await editor.stopPlay().catch(() => 0);
  await editor.evaluate(`UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${world}"); return 1;`).catch(() => 0);
}
process.exit(done ? 0 : 1);
