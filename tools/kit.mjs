#!/usr/bin/env node
// The building kit checked in play (B223): every renderer of the village's built things (the dock, the huts, the shelter, the bench, the canoe yard) draws with a material the kit gave (BuildingKit.Made); prints how many, and any that do not, by name, besides the clearing's earth and the fire's glow (not built) and the loose things (torches, moulds), which are skipped.
import * as editor from './lib/editor.mjs';

const usage = 'node tools/kit.mjs     (Play mode is begun and stopped)';
if (process.argv.includes('--help') || process.argv.includes('-h')) { console.log(usage); process.exit(0); }

const check = `var kit = BuildingKit.Instance; if (kit == null) return "no building kit in the scene";
var made = new System.Collections.Generic.HashSet<UnityEngine.Material>(kit.Made);
var roots = new System.Collections.Generic.List<UnityEngine.Transform> { Village.Instance.transform };
var yard = UnityEngine.Object.FindFirstObjectByType<CanoeYard>(); if (yard != null) roots.Add(yard.transform);
int kitted = 0; var not = new System.Collections.Generic.SortedDictionary<string, int>();
foreach (var root in roots) foreach (var r in root.GetComponentsInChildren<UnityEngine.MeshRenderer>(true)) {
  if (r.GetComponentInParent<Loose>() != null || r.GetComponentInParent<Torch>() != null) continue;
  foreach (var m in r.sharedMaterials) {
    if (m != null && made.Contains(m)) { kitted++; continue; }
    string key = r.name + " (" + (m != null ? m.name : "none") + ")";
    not[key] = not.TryGetValue(key, out int n) ? n + 1 : 1; } }
var sb = new System.Text.StringBuilder(); sb.Append(kitted + " drawn with the kit's materials (" + made.Count + " materials)");
foreach (var kv in not) sb.Append((char)10).Append("not the kit" + (char)39 + "s: " + kv.Key + " x" + kv.Value);
return sb.ToString();`;

try {
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Village.Instance != null && Bollard.All.Count > 0' });
  const out = editor.text(await editor.evaluate(check));
  console.log(out);
  const allowed = /^not the kit's: (Clearing|Glow) /;
  const bad = out.split('\n').filter((l) => l.startsWith("not the kit's") && !allowed.test(l));
  console.log(bad.length ? `${bad.length} built things not from the kit` : 'every built thing from the kit');
  await editor.stopPlay();
  process.exit(bad.length ? 1 : 0);
} catch (e) { editor.fail(e); }
