#!/usr/bin/env node
// What a village draws at a distance (lod-r1): in the open Editor, in edit mode, each test ground's village drawn (the test ground's scene, as ground.mjs draws it) or the starting village of the sailing test in Play mode (--home, its own levels, VillageLevels), and a camera stood 3, 15, 60, 250 and 1000 m off its middle (LevelCount: at eye height near, higher far off, looking at it); every renderer its distance level keeps and the view holds counted, its triangles, draws and materials, by the part it is (houses, thatch, furniture inside, yard things, walls and fences, boats, racks and work, plants, stones, the ground). Each test ground counted twice: as before (every level's nearest kept at every distance, the whole drawn when any of it is in view, as one mesh a look drew before lod-r1) and with its levels. Prints a table a village and writes them to <out>. Takes the graphics lock.
import { writeFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import * as editor from '../../lib/editor.mjs';
import { take, release } from '../../lib/lock.mjs';

const usage = 'node tools/measure/city/levels.mjs <out.txt> [--biomes coastal-village,...] [--home]';
const args = process.argv.slice(2);
if (!args[0] || args.includes('--help')) { console.log(usage); process.exit(args[0] ? 0 : 1); }
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 && args[i + 1] && !args[i + 1].startsWith('--') ? args[i + 1] : d; };
const out = path.resolve(args[0]);
const home = args.includes('--home');
const biomes = home && !args.includes('--biomes') ? [] : flag('--biomes', 'coastal-village,field-village,fjord-village,forest-village,mountain-village,tundra-village,valley-quarter').split(',');
const scene = 'Assets/Boat/Scenes/Modules/CityTestGround.unity';
const world = 'Assets/Boat/Scenes/SailingTest.unity';

export const groundPart = `System.Func<UnityEngine.Renderer, string> part = r => {
    var n = r.name; var p = r.transform.parent != null ? r.transform.parent.name : "";
    if (p.StartsWith("Inside ")) return "furniture inside";
    if (p.StartsWith("Cell ")) { if (n.StartsWith("Thatch")) return "thatch"; if (n == "Plain" || n == "Skyline") return "houses"; int c = n.IndexOf(", "); return c > 0 ? n.Substring(0, c) : "houses"; }
    if (n == "Stones") return "stones";
    if (n == "Tufts" || n == "Bark" || n == "Leaves" || n == "Needles" || n == "Hedges") return "plants";
    if (p == "Test ground grass" || n == "Test ground grass") return "plants";
    if (n == "Test ground") return "ground";
    return "other"; };`;

const useGround = (key) => `TestGrounds.Use("${key}");
  foreach (var d in UnityEngine.Object.FindObjectsByType<TestGroundDrawn>(UnityEngine.FindObjectsSortMode.None)) d.Draw();
  foreach (var s in UnityEngine.Object.FindObjectsByType<TestGroundScattered>(UnityEngine.FindObjectsSortMode.None)) s.Draw();
  return 1;`;

const countGround = (key) => `${groundPart}
  var all = new System.Collections.Generic.List<UnityEngine.Renderer>();
  foreach (var s in UnityEngine.Object.FindObjectsByType<TestGroundScattered>(UnityEngine.FindObjectsSortMode.None)) all.AddRange(s.GetComponentsInChildren<UnityEngine.Renderer>());
  var g = UnityEngine.GameObject.Find("Test ground"); if (g != null) all.AddRange(g.GetComponentsInChildren<UnityEngine.Renderer>());
  var built = all.FindAll(r => r.transform.parent != null && r.transform.parent.name.StartsWith("Cell "));
  if (built.Count == 0) return "${key}: no village drawn";
  var b = built[0].bounds; foreach (var r in built) b.Encapsulate(r.bounds);
  var middle = new UnityEngine.Vector3(b.center.x, TestGrounds.Current.Height(b.center.x, b.center.z), b.center.z);
  return LevelCount.Table("${key}", middle, new UnityEngine.Vector3(1f, 0f, 0.35f), all, part, true) + System.Environment.NewLine + LevelCount.Table("${key}", middle, new UnityEngine.Vector3(1f, 0f, 0.35f), all, part);`;

const countHome = `System.Func<UnityEngine.Renderer, string> part = r => {
    var n = (r.name + " " + (r.sharedMaterial != null ? r.sharedMaterial.name : "")).ToLowerInvariant();
    if (n.Contains("thatch") || n.Contains("straw") || n.Contains("frond")) return "thatch";
    if (n.Contains("leaf") || n.Contains("palm") || n.Contains("plant") || n.Contains("grass") || n.Contains("fern")) return "plants";
    if (n.Contains("bed") || n.Contains("mat") || n.Contains("hearth") || n.Contains("lamp") || n.Contains("stool") || n.Contains("shelf")) return "furniture inside";
    return "houses"; };
  var village = UnityEngine.Object.FindFirstObjectByType<Village>();
  if (village == null) return "starting village: none in the scene";
  var all = new System.Collections.Generic.List<UnityEngine.Renderer>(village.GetComponentsInChildren<UnityEngine.Renderer>());
  var b = all[0].bounds; foreach (var r in all) if (!(r is UnityEngine.ParticleSystemRenderer)) b.Encapsulate(r.bounds);
  return LevelCount.Table("starting village", b.center, new UnityEngine.Vector3(1f, 0f, 0.35f), all, part);`;

async function main() {
  await take('levels.mjs');
  const tables = [];
  try {
    await editor.ready();
    if (await editor.playing()) await editor.stopPlay();
    if (biomes.length) {
      await editor.evaluate(`UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${scene}"); return 1;`, { timeoutSeconds: 900 });
      for (const key of biomes) {
        const t0 = Date.now();
        await editor.evaluate(useGround(key), { timeoutSeconds: 900 });
        const table = editor.text(await editor.evaluate(countGround(key), { timeoutSeconds: 300 }));
        console.log(`${table}  (drawn and counted in ${((Date.now() - t0) / 1000).toFixed(0)} s)`);
        tables.push(table);
      }
      await editor.tryEvaluate(useGround('valley'), { timeoutSeconds: 300 });
    }
    if (home) {
      await editor.evaluate(`UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${world}"); return 1;`, { timeoutSeconds: 900 });
      await editor.play();
      await editor.seconds(8);
      const table = editor.text(await editor.evaluate(countHome, { timeoutSeconds: 300 }));
      await editor.stopPlay();
      console.log(table);
      tables.push(table);
    }
  } finally {
    await editor.tryEvaluate(`UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${world}", UnityEditor.SceneManagement.OpenSceneMode.Single); return 1;`, { timeoutSeconds: 120 });
    release();
  }
  writeFileSync(out, tables.join('\n'));
}

const isMain = process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url);
if (isMain) await main();
