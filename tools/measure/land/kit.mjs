#!/usr/bin/env node
// The building kit checked in play (B223, B232): every renderer of the built and carried things (the village's dock, huts, shelter, bench, rack, loom, mast and shrine, the canoe yard, every boat, the wreck's parts and one of each loose thing) draws with a material the kit gave (BuildingKit.Made), and every one of the village's built things (and the torches and moulds) is a kit part, no bare cube, cylinder or sphere (BuildingKit.IsPart, B233), and so is every drawn piece of the boats, the wreck and the carried things (B237: a hidden one, a plain hull or collider kept, is counted apart); prints how many, any that do not, by name, and what is left out on purpose because it is not a structure (the clearing's earth, fire, flame and glow, the bilge's water and the hull's mask).
import * as editor from '../../lib/editor.mjs';

const usage = 'node tools/measure/land/kit.mjs     (Play mode is begun, the wreck laid out, one of each loose thing made, and Play stopped)';
if (process.argv.includes('--help') || process.argv.includes('-h')) { console.log(usage); process.exit(0); }

const make = `var things = LooseThings.Instance; var at = new UnityEngine.Vector3(5000f, 50f, 5000f);
foreach (var kind in new[] { LooseKind.Flax, LooseKind.OldSail, LooseKind.WovenSail, LooseKind.Torch, LooseKind.Mould, LooseKind.Timber, LooseKind.Resin })
{ var x = things.MakeThing(kind, 90000 + (int)kind, at, UnityEngine.Quaternion.identity); x.Body.isKinematic = true; at.x += 5f; }
return 1;`;

const check = `var kit = BuildingKit.Instance; if (kit == null) return "no building kit in the scene";
var made = new System.Collections.Generic.HashSet<UnityEngine.Material>(kit.Made);
var roots = new System.Collections.Generic.List<UnityEngine.Transform> { Village.Instance.transform };
var yard = UnityEngine.Object.FindFirstObjectByType<CanoeYard>(); if (yard != null) roots.Add(yard.transform);
foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsInactive.Include, UnityEngine.FindObjectsSortMode.None)) roots.Add(b.transform);
foreach (var x in LooseThings.Instance.All) if (x != null) roots.Add(x.transform);
foreach (var n in new[] { "Wreck's parts", "Shrine", "Loom", "Loom's fire", "Flax rack", "Village's new mast" }) { var g = UnityEngine.GameObject.Find(n); if (g != null) roots.Add(g.transform); }
var built = new System.Collections.Generic.List<UnityEngine.Transform> { Village.Instance.transform };
if (yard != null) built.Add(yard.transform);
foreach (var n in new[] { "Shrine", "Loom", "Flax rack", "Village's new mast" }) { var g = UnityEngine.GameObject.Find(n); if (g != null) built.Add(g.transform); }
foreach (var x in LooseThings.Instance.All) if (x != null && (x.Kind == LooseKind.Torch || x.Kind == LooseKind.Mould)) built.Add(x.transform);
var shapes = new System.Collections.Generic.HashSet<string> { "Cube", "Cylinder", "Sphere", "Capsule", "Quad", "Plane" };
var bare = new System.Collections.Generic.SortedDictionary<string, int>(); int bareElsewhere = 0;
var inBuilt = new System.Collections.Generic.HashSet<UnityEngine.Transform>();
foreach (var root in built) foreach (var t in root.GetComponentsInChildren<UnityEngine.Transform>(true)) inBuilt.Add(t);
foreach (var root in roots) foreach (var f in root.GetComponentsInChildren<UnityEngine.MeshFilter>(true)) {
  if (f.sharedMesh == null || !shapes.Contains(f.sharedMesh.name) || BuildingKit.IsPart(f.transform) || f.GetComponent<UnityEngine.MeshRenderer>() == null || f.name == "Clearing") continue;
  if (!inBuilt.Contains(f.transform) && !(f.GetComponent<UnityEngine.MeshRenderer>().enabled && f.gameObject.activeInHierarchy)) { bareElsewhere++; continue; }
  string key = f.name + " (" + f.sharedMesh.name + ")"; bare[key] = bare.TryGetValue(key, out int b) ? b + 1 : 1; }
var seen = new System.Collections.Generic.HashSet<UnityEngine.Renderer>();
int kitted = 0; var not = new System.Collections.Generic.SortedDictionary<string, int>();
foreach (var root in roots) foreach (var r in root.GetComponentsInChildren<UnityEngine.Renderer>(true)) {
  if (r is UnityEngine.ParticleSystemRenderer || !seen.Add(r)) continue;
  foreach (var m in r.sharedMaterials) {
    if (m != null && made.Contains(m)) { kitted++; continue; }
    string key = r.name + " (" + (m != null ? m.name : "none") + ")";
    not[key] = not.TryGetValue(key, out int n) ? n + 1 : 1; } }
var sb = new System.Text.StringBuilder(); sb.Append(kitted + " drawn with the kit's materials (" + made.Count + " materials, " + roots.Count + " things)");
foreach (var kv in not) sb.Append((char)10).Append("not the kit" + (char)39 + "s: " + kv.Key + " x" + kv.Value);
foreach (var kv in bare) sb.Append((char)10).Append("a bare shape, not a kit part: " + kv.Key + " x" + kv.Value);
sb.Append((char)10).Append("bare shapes hidden in the boats (never drawn, B237: their colliders and plain looks): " + bareElsewhere);
return sb.ToString();`;

try {
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Village.Instance != null && Bollard.All.Count > 0' });
  await editor.evaluate('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.Begun && !Castaway.Instance.Waiting && UnityEngine.GameObject.Find("Wreck\'s parts") != null;', { seconds: 120, what: 'the wreck laid out' });
  await editor.evaluate(make);
  await editor.frames(5);
  const out = editor.text(await editor.evaluate(check));
  const onPurpose = /^not the kit's: (Clearing|Glow|Flame|Fire|Water|Lid|Bilge|Mask)\b/;
  const lines = out.split('\n');
  for (const l of lines) console.log(onPurpose.test(l) ? l.replace("not the kit's", 'left out on purpose (not a structure)') : l);
  const bad = lines.filter((l) => (l.startsWith("not the kit's") && !onPurpose.test(l)) || l.startsWith('a bare shape'));
  console.log(bad.length ? `${bad.length} built or carried things not from the kit` : 'every built and carried thing from the kit');
  await editor.stopPlay();
  process.exit(bad.length ? 1 : 0);
} catch (e) { editor.fail(e); }
