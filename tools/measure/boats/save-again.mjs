#!/usr/bin/env node
// A save loaded and saved again at once writes the same save back (B472), in the open Editor's Play mode, in the Editor's own save folder (never the player's): the world set with what a save can hold (the ship laid at her pier, the raft tied to the ship's pier post, an own raft laid with its woven sail and its anchor down and lashed to the raft, the canoe launched and anchored), saved, loaded, saved again the moment the load is done, and the two saves set side by side by SaveCompare; every field that differs is printed and the run fails on any. --bite unties the raft after the load, before the second save, and the run must name it.
import { copyFileSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { clearEditorSaves, editorSaves } from '../../lib/machine.mjs';

const usage = `node tools/measure/boats/save-again.mjs [--bite]
    prints what it set, "the first save: ...", "the second save: ...", each field that differs (SaveCompare), then
    "the same save back" or "DIFFERS: N fields"; --bite unties the raft between the load and the second save, and passes only if that is named`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h') || args.some((a) => a !== '--bite')) { console.log(usage); process.exit(args.includes('--help') || args.includes('-h') ? 0 : 1); }
const bite = args.includes('--bite');

export const Ignored = ['when', 'world', 'hourShift', 'weather', 'castaway.gustAt'];
export const Heave = 2.5, Rock = 0.15, DriesWithinMs = 10000, ChartCrewWithin = 1;
export const Near = { raftAt: 0.5, 'raftAt.y': Heave, raftTurn: Rock, shipAt: 0.5, 'shipAt.y': Heave, shipTurn: Rock, canoeAt: 0.5, 'canoeAt.y': Heave, canoeTurn: Rock, 'ownRafts[].at': 0.5, 'ownRafts[].at.y': Heave, 'ownRafts[].turn': Rock, feet: 0.01, standing: 0.5, 'standing.y': Heave, 'castaway.partTurn[]': 1e-4, yaw: 1, anchorOut: 0.2, shipAnchorOut: 0.2, canoeAnchorOut: 0.2, 'ownRafts[].anchorOut': 0.2, raftWater: 0.05, shipWater: 0.05, canoeWater: 0.05, 'ownRafts[].water': 0.05 };

const pre = 'var inv = System.Globalization.CultureInfo.InvariantCulture; var o = OwnRafts.Instance; var sh = o.ship; var cast = Castaway.Instance; Boat raft = null; foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft) raft = b; var menu = UnityEngine.Object.FindFirstObjectByType<PauseMenu>();';
const r = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));
const gameSeconds = async (n) => { const t = Number(await r('return GameClock.Time;')); await editor.until(`return GameClock.Time >= ${t + n}f;`, { seconds: n * 20 + 120, every: 250, what: `${n} s of play` }); };
const saved = path.join(editorSaves, 'save.json'), first = path.join(editorSaves, 'save-first.json');
const csString = (s) => `@"${s.replace(/"/g, '""')}"`;

async function begin() {
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sailor.Mine != null && OwnRafts.Instance != null && Village.Instance != null && Castaway.Instance != null' });
  await r('if (!Castaway.Instance.CanSkip) Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 60, what: 'the skip points open' });
  await r('Castaway.Instance.SkipToVillage(); return 1;');
  await gameSeconds(2);
  await r('o.LayShip(); return 1;');
  await gameSeconds(2);
}

async function setWorld() {
  console.log(await r(`var post = o.ShipPost(); if (post == null || raft == null) return "no pier post or no raft";
var home = IslandPlan.Home(Village.Instance.seed); var way = new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized; var side = UnityEngine.Vector3.Cross(UnityEngine.Vector3.up, way);
var at = post.Top + way * 3f; at.y = SeaInScene.Handed.Level; cast.Place(raft, at, UnityEngine.Quaternion.LookRotation(way, UnityEngine.Vector3.up)); raft.Afloat.ShowTie(post, 4f); raft.Afloat.HeldBy = post;
return string.Format(inv, "the raft tied to the ship's pier post at ({0:0.0}, {1:0.0})", post.Top.x, post.Top.z);`));
  await gameSeconds(2);
  console.log(await r(`var own = o.rafts.Length > 0 ? o.rafts[0] : null; if (own == null) return "no own raft";
var way = raft.transform.forward; way.y = 0f; way.Normalize(); var side = UnityEngine.Vector3.Cross(UnityEngine.Vector3.up, way);
own.Afloat.LayAt(raft.transform.position + side * (raft.design.beam + 0.6f), raft.transform.rotation); own.Rig.Fit(SailCloth.Woven); own.Sharing.ShowMast(true);
own.Anchor.Restore(own.transform.position + way * 4f + UnityEngine.Vector3.down * 3f, 6f, true);
var (done, said) = BoatLashing.Lash(raft, own); return "an own raft laid beside the raft, its woven sail, its anchor down; lashed: " + (done ? "yes" : "no (" + said + ")");`));
  await gameSeconds(2);
  console.log(await r(`var canoe = CanoeYard.Instance != null ? CanoeYard.Instance.LaunchNow() as Boat : null; if (canoe == null) return "no canoe";
var home = IslandPlan.Home(Village.Instance.seed); var way = new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized;
var at = Village.Instance.DockHead + way * 60f + UnityEngine.Vector3.Cross(UnityEngine.Vector3.up, way) * -30f; at = canoe.Afloat.Floating(SeaInScene.Handed, new UnityEngine.Vector3(at.x, SeaInScene.Handed.Level, at.z));
cast.Place(canoe.Root, at, UnityEngine.Quaternion.LookRotation(way, UnityEngine.Vector3.up)); canoe.Anchor.Restore(at + way * 4f + UnityEngine.Vector3.down * 3f, 6f, true);
return "the canoe launched 60 m off the dock's head and anchored";`));
  await gameSeconds(3);
}

async function saveNow(what) {
  console.log(`${what}, as it is saved: ${await r('var c = CanoeYard.Instance != null ? CanoeYard.Instance.LaunchNow() as Boat : null; if (c == null) return "no canoe"; var at = c.transform.position; return string.Format(inv, "the canoe at height {0:0.00}, the sea under it {1:0.00}", at.y, SeaInScene.Handed.HeightAt(at));')}`);
  await r('menu.SaveNow(); return 1;');
  await gameSeconds(1);
  console.log(`${what}: ${await r(`var s = SaveGame.Read(PauseMenu.Store, "save.json", new UnitySaveJson(), out var said); return s == null ? "NOT read (" + said + ")" : string.Format(inv, "version {0}, the raft tied to {1}, {2} lashings ({5}), the canoe {3}, the ship {4}", s.version, s.tiedTo, s.lashings == null ? 0 : s.lashings.Count, s.canoeLaid ? "laid" : "not laid", s.shipLaid ? "laid" : "not laid", s.lashings == null ? "" : string.Join("; ", s.lashings.ConvertAll(l => l.keep + " to " + l.join + " by " + l.beams)));`)}`);
}

async function run() {
  await begin();
  await setWorld();
  await saveNow('the first save');
  copyFileSync(saved, first);
  await r('menu.LoadNow(); return 1;');
  await editor.until('return !UnityEngine.Object.FindFirstObjectByType<PauseMenu>().LoadingSave;', { seconds: 120, every: 50, what: 'the load' });
  if (bite) console.log(await r('raft.Afloat.ShowTie(null, 0f); raft.Afloat.HeldBy = null; return "--bite: the raft untied after the load";'));
  await saveNow('the second save');
  const ignored = `new System.Collections.Generic.List<string> { ${Ignored.map((p) => `"${p}"`).join(', ')} }`;
  const near = `new System.Collections.Generic.Dictionary<string, double> { ${Object.entries(Near).map(([k, v]) => `{ "${k}", ${v} }`).join(', ')} }`;
  const out = await r(`var store = new FileSaveStore(${csString(editorSaves)}); var a = SaveGame.Read(store, "save-first.json", new UnitySaveJson(), out var sa); var b = SaveGame.Read(store, "save.json", new UnitySaveJson(), out var sb);
if (a == null || b == null) return "NOT read: " + sa + " | " + sb; foreach (var g in new[] { a, b }) foreach (var p in g.patches) p.state = PatchPack.WithoutClock(p.state);
var settled = new System.Collections.Generic.List<string>();
for (int i = 0; i < a.patches.Count && i < b.patches.Count; i++) { var pa = a.patches[i]; var pb = b.patches[i]; if (pa.thing != pb.thing || pa.state == pb.state) continue; var live = PatchThings.Of(pa.thing); if (live == null) continue;
var keep = PatchPack.SaveText(live.set); var sa2 = new PatchState[live.set.Count]; var sb2 = new PatchState[live.set.Count]; PatchPack.Load(live.set, pa.state); for (int k = 0; k < sa2.Length; k++) sa2[k] = live.set.StateOf(k); PatchPack.Load(live.set, pb.state); for (int k = 0; k < sb2.Length; k++) sb2[k] = live.set.StateOf(k); PatchPack.Load(live.set, keep);
int off = -1, most = 0; for (int k = 0; k < sa2.Length; k++) { int d = System.Math.Abs(sb2[k].dryMs - sa2[k].dryMs); most = System.Math.Max(most, d); if (!sa2[k].DriedBy(sb2[k].dryMs - sa2[k].dryMs).Equals(sb2[k]) || d > ${DriesWithinMs}) { off = k; break; } }
if (off < 0) { pb.state = pa.state; settled.Add(string.Format(inv, "{0}'s patches the same but for drying, at most {1} ms on", pa.thing, most)); } }
var ca = (a.chart ?? "").Split('\\n'); var cb = (b.chart ?? "").Split('\\n'); if (ca.Length == cb.Length) { bool same = true; for (int k = 0; k < ca.Length && same; k++) { if (ca[k] == cb[k]) continue; var wa = ca[k].Split(' '); var wb = cb[k].Split(' '); same = wa[0] == "crew" && wb[0] == "crew" && wa.Length == wb.Length; for (int j = 1; same && j < wa.Length; j++) same = System.Math.Abs(double.Parse(wa[j], inv) - double.Parse(wb[j], inv)) <= ${ChartCrewWithin}; } if (same && a.chart != b.chart) { b.chart = a.chart; settled.Add("the chart the same but for its crew line, within ${ChartCrewWithin} m"); } }
foreach (var l in settled) UnityEngine.Debug.Log("SAVE AGAIN " + l); return string.Join("\\n", settled.ConvertAll(l => "~ " + l)) + (settled.Count > 0 ? "\\n" : "") + string.Join("\\n", SaveCompare.Differences(a, b, ${ignored}, ${near}));`);
  const all = out.split('\n').filter(Boolean);
  for (const l of all.filter((x) => x.startsWith('~ '))) console.log(`within: ${l.slice(2)}`);
  const lines = all.filter((x) => !x.startsWith('~ '));
  console.log(await r(`var store = new FileSaveStore(${csString(editorSaves)}); var said = new System.Collections.Generic.List<string>();
foreach (var name in new[] { "save-first.json", "save.json" }) { var g = SaveGame.Read(store, name, new UnitySaveJson(), out var why); if (g == null) continue;
foreach (var p in g.patches) { if (p.state == null || p.state.Length < 2000) continue; var set = BoatPatches.Ship(); if (PatchPack.Load(set, p.state) != null) { said.Add(name + " " + p.thing + ": not a ship's"); continue; }
int wet = 0, soaked = 0, warm = 0, pitched = 0, drying = 0, other = 0; for (int i = 0; i < set.Count; i++) { var st = set.StateOf(i); if (st.Untouched) continue; if (st.wet == Wetness.Soaked) soaked++; else if (st.wet != Wetness.Dry) wet++; if (st.heat > 0) warm++; if (st.pitch > 0) pitched++; if (st.dryMs > 0) drying++; if (st.burnt || st.scorched || st.broken || st.burning) other++; }
said.Add(string.Format(inv, "{0} {1}: damp {2}, soaked {3}, warm {4}, pitched {5}, drying {6}, burnt or broken {7}", name, p.thing, wet, soaked, warm, pitched, drying, other)); } }
return string.Join("\\n", said);`));
  if (out.startsWith('NOT read')) { console.log(out); return false; }
  console.log(`ignored: ${Ignored.join(', ')}; within: ${Object.entries(Near).map(([k, v]) => `${k} ${v}`).join(', ')}`);
  for (const l of lines) console.log(`  ${l}`);
  if (bite) {
    const named = lines.some((l) => /^tiedTo\b/.test(l));
    console.log(named ? `--bite: named the untied raft (${lines.length} field(s) differ)` : `--bite: did NOT name the untied raft`);
    return named;
  }
  console.log(lines.length ? `DIFFERS: ${lines.length} field(s)` : 'the same save back');
  return lines.length === 0;
}

let ok = false;
try {
  clearEditorSaves();
  ok = await run();
  const { ours } = await editor.gameErrors();
  console.log(`errors of ours in the console: ${ours.length}${ours.length ? ` (${String(ours[0]).slice(0, 200)})` : ''}`);
} catch (e) { editor.fail(e); }
finally {
  await editor.stopPlay().catch(() => { });
  clearEditorSaves();
}
process.exit(ok ? 0 : 1);
