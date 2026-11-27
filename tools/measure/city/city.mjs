#!/usr/bin/env node
// A great city in its own scene (C38), in the open Editor's Play mode: the city scene (Scenes/Modules/City.unity) opened and played until the city is laid and the player is on the quay; its plan and what was laid (streets, metres, squares, frames); the share of each street class fronted by a building or made thing within 3 m of its edge and the highest a house's foot stands over the ground (C51); then pictures, the player flown to each place and looking (as a view taken as=flown): from the sea 1 km and 300 m off the quay's end, from the quay, down the main street from its highest point, down the back lane on the highest ground, down the lane with the most houses along it (house-lane, C44), standing at eye height in the lane with the most houses on both sides within 15 m (between-houses), along the main street's most built stretch (main-built) and from 250 m above, and five at eye height walking the streets from the quay to the market and on to the house lane (walk-1 to walk-5, C51); into <folder>/<view>.png. --boats lays the raft, the canoe and the ship alongside the quay five times each and has the player, aboard, walk and jump for the quay's deck (20 s each). --walk then walks from the quay along the core's route (CityNetwork.Route) to the place farthest from the market and on to the place farthest from that (CityNetwork.Farthest), by CityWalk: reached or stuck, the metres walked against the plan's, the half-seconds off the streets and in the water. --edges walks along both edges of every raised stretch and door quay (C43: CityPlan.waterfront, a boardwalk's deck aside), 0.4 m in from its street's side: trapped or not, and in the water. The sailing test scene is opened again at the end.
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/city/city.mjs <folder> [--hour 10] [--walk] [--boats] [--no-pictures] [--only a,b] [--edges]';
const args = process.argv.slice(2);
if (!args[0] || args.includes('--help')) { console.log(usage); process.exit(args[0] ? 0 : 1); }
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : d; };
const folder = path.resolve(args[0]);
const hour = Number(flag('--hour', 10));
mkdirSync(folder, { recursive: true });
const inv = 'System.Globalization.CultureInfo.InvariantCulture';
const pre = `var c = CityScene.Instance; var p = c.Plan; var s = Sailor.Mine; var inv = ${inv}; float sea = Sea.Instance != null ? Sea.Instance.level : 0f;`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));
const city = 'Assets/Boat/Scenes/Modules/City.unity';
const world = 'Assets/Boat/Scenes/SailingTest.unity';

const houseLane = 'CityStreet lane = null; int most = -1; foreach (var st in p.streets) { if (st.rank != RoadRank.Lane || st.way.points.Count < 6) continue; int n = 0; foreach (var pl in p.plots) { if (pl.type.role != BuildingRole.House && pl.type.role != BuildingRole.PoorHouse) continue; foreach (var q in st.way.points) if ((new UnityEngine.Vector2(q.x, q.z) - pl.at).sqrMagnitude < 144f) { n++; break; } } if (n > most) { most = n; lane = st; } } lane ??= p.streets[p.streets.Count - 1];';
const views = {
  'sea-3km': 'var e2 = p.quayEnd + p.seaward * 3000f; var eye = c.World(new UnityEngine.Vector3(e2.x, sea + 4f, e2.y)); var at = c.World(new UnityEngine.Vector3(p.centre.x, sea + 30f, p.centre.y));',
  'sea-1km': 'var e2 = p.quayEnd + p.seaward * 1000f; var eye = c.World(new UnityEngine.Vector3(e2.x, sea + 4f, e2.y)); var at = c.World(new UnityEngine.Vector3(p.centre.x, sea + 20f, p.centre.y));',
  'sea-300m': 'var e2 = p.quayEnd + p.seaward * 300f; var eye = c.World(new UnityEngine.Vector3(e2.x, sea + 4f, e2.y)); var at = c.World(new UnityEngine.Vector3(p.centre.x, sea + 10f, p.centre.y));',
  'quay': 'var eye = c.QuayMiddle() + UnityEngine.Vector3.up * 1.7f; var at = c.World(new UnityEngine.Vector3(p.centre.x, c.GroundLocal(p.centre) + 1.7f, p.centre.y));',
  'main-street': 'var m = p.Main ?? p.streets[0]; var pts = m.way.points; int k = 0; float best = float.MinValue; for (int i = 0; i + 4 < pts.Count; i++) { float g = c.GroundLocal(new UnityEngine.Vector2(pts[i].x, pts[i].z)); if (g > best) { best = g; k = i; } } var a = new UnityEngine.Vector2(pts[k].x, pts[k].z); var b2 = new UnityEngine.Vector2(pts[k + 4].x, pts[k + 4].z); if ((b2 - p.quay).sqrMagnitude < (a - p.quay).sqrMagnitude && k >= 4) b2 = new UnityEngine.Vector2(pts[k - 4].x, pts[k - 4].z); var eye = c.World(new UnityEngine.Vector3(a.x, c.GroundLocal(a) + 1.7f, a.y)); var at = c.World(new UnityEngine.Vector3(b2.x, c.GroundLocal(b2) + 1.7f, b2.y));',
  'back-lane': 'CityStreet lane = null; float best = float.MinValue; foreach (var st in p.streets) { if (st.rank != RoadRank.Lane || st.way.points.Count < 4) continue; var q = st.way.points[st.way.points.Count / 2]; float g = c.GroundLocal(new UnityEngine.Vector2(q.x, q.z)); if (g > best) { best = g; lane = st; } } lane ??= p.streets[p.streets.Count - 1]; var pts = lane.way.points; int k = pts.Count / 2 - 1; var a = new UnityEngine.Vector2(pts[k].x, pts[k].z); var b = new UnityEngine.Vector2(pts[pts.Count - 1].x, pts[pts.Count - 1].z); var eye = c.World(new UnityEngine.Vector3(a.x, c.GroundLocal(a) + 1.7f, a.y)); var at = c.World(new UnityEngine.Vector3(b.x, c.GroundLocal(b) + 1.7f, b.y));',
  'sign-1': 'var signs = UnityEngine.GameObject.Find("Street signs").transform; var post = signs.GetChild(UnityEngine.Mathf.Min(signs.childCount - 1, 1 * signs.childCount / 4)); var board = post.Find("Board").position; var eye = board + post.forward * 10f - post.right * 2.5f; eye.y = board.y - 0.7f; var at = board;',
  'sign-2': 'var signs = UnityEngine.GameObject.Find("Street signs").transform; var post = signs.GetChild(UnityEngine.Mathf.Min(signs.childCount - 1, 2 * signs.childCount / 4)); var board = post.Find("Board").position; var eye = board + post.forward * 10f - post.right * 2.5f; eye.y = board.y - 0.7f; var at = board;',
  'sign-3': 'var signs = UnityEngine.GameObject.Find("Street signs").transform; var post = signs.GetChild(UnityEngine.Mathf.Min(signs.childCount - 1, 3 * signs.childCount / 4)); var board = post.Find("Board").position; var eye = board + post.forward * 10f - post.right * 2.5f; eye.y = board.y - 0.7f; var at = board;',
  'yard': 'var sl = p.slip; var laid = sl != null && CityBoats.LayInYard(c, CityBoats.Ship); var f = sl != null ? sl.along.normalized : p.seaward; var side = new UnityEngine.Vector2(f.y, -f.x); var m = sl != null ? (sl.head + sl.foot) * 0.5f : p.quay; var e2 = m + side * 45f + f * 12f; var eye = c.World(new UnityEngine.Vector3(e2.x, UnityEngine.Mathf.Max(c.GroundLocal(e2), sea) + 8f, e2.y)); var at = c.World(new UnityEngine.Vector3(m.x, sea + 2f, m.y));',
  'market': 'var e2 = p.market + p.seaward * (p.marketRadius + 25f); var eye = c.World(new UnityEngine.Vector3(e2.x, c.GroundLocal(e2) + 14f, e2.y)); var at = c.World(new UnityEngine.Vector3(p.market.x, c.GroundLocal(p.market), p.market.y));',
  'door-quay': 'var dq = p.waterfront.Find(x => x.door); var a = dq != null ? dq.line[0] : p.quay; var b = dq != null ? dq.line[dq.line.Count - 1] : p.quayEnd; var d2 = (b - a).normalized; var sd = new UnityEngine.Vector2(d2.y, -d2.x); var e2 = b + d2 * 10f + sd * 6f; var eye = c.World(new UnityEngine.Vector3(e2.x, UnityEngine.Mathf.Max(c.GroundLocal(e2), sea) + 3f, e2.y)); var at = c.World(new UnityEngine.Vector3(a.x, c.GroundLocal(a) + 1.5f, a.y));',
  'house-lane': 'CityStreet lane = null; int most = -1; foreach (var st in p.streets) { if (st.rank != RoadRank.Lane || st.way.points.Count < 6) continue; int n = 0; foreach (var pl in p.plots) { if (pl.type.role != BuildingRole.House && pl.type.role != BuildingRole.PoorHouse) continue; foreach (var q in st.way.points) if ((new UnityEngine.Vector2(q.x, q.z) - pl.at).sqrMagnitude < 144f) { n++; break; } } if (n > most) { most = n; lane = st; } } lane ??= p.streets[p.streets.Count - 1]; var pts = lane.way.points; int k = pts.Count / 4, k2 = UnityEngine.Mathf.Min(pts.Count - 1, k + UnityEngine.Mathf.Max(4, pts.Count / 2)); var a = new UnityEngine.Vector2(pts[k].x, pts[k].z); var b2 = new UnityEngine.Vector2(pts[k2].x, pts[k2].z); var eye = c.World(new UnityEngine.Vector3(a.x, c.GroundLocal(a) + 1.7f, a.y)); var at = c.World(new UnityEngine.Vector3(b2.x, c.GroundLocal(b2) + 1.7f, b2.y));',
  'between-houses': 'UnityEngine.Vector2 best = p.quay; UnityEngine.Vector2 bestTo = p.quay; int most = -1; foreach (var st in p.streets) { if (st.rank != RoadRank.Lane || st.way.points.Count < 4) continue; for (int i = 1; i + 2 < st.way.points.Count; i += 2) { var q = new UnityEngine.Vector2(st.way.points[i].x, st.way.points[i].z); var n2 = new UnityEngine.Vector2(st.way.points[i + 2].x, st.way.points[i + 2].z); var dir = (n2 - q).normalized; var side = new UnityEngine.Vector2(dir.y, -dir.x); int left = 0, right = 0; foreach (var pl in p.plots) { if (pl.type.role != BuildingRole.House && pl.type.role != BuildingRole.PoorHouse) continue; var o = pl.at - q; if (o.sqrMagnitude > 225f) continue; if (UnityEngine.Vector2.Dot(o, side) > 0f) left++; else right++; } int both = UnityEngine.Mathf.Min(left, right) * 10 + left + right; if (both > most) { most = both; best = q; bestTo = q + dir * 25f; } } } var eye = c.World(new UnityEngine.Vector3(best.x, c.GroundLocal(best) + 1.7f, best.y)); var at = c.World(new UnityEngine.Vector3(bestTo.x, c.GroundLocal(bestTo) + 1.5f, bestTo.y));',
  'main-built': 'var m = p.Main ?? p.streets[0]; var pts = m.way.points; int k = 0, most = -1; for (int i = 0; i < pts.Count; i++) { var q = new UnityEngine.Vector2(pts[i].x, pts[i].z); int n = 0; foreach (var pl in p.plots) if ((pl.at - q).sqrMagnitude < 400f) n++; if (n > most) { most = n; k = i; } } int k2 = k + 6 < pts.Count ? k + 6 : UnityEngine.Mathf.Max(0, k - 6); int k0 = k2 > k ? UnityEngine.Mathf.Max(0, k - 6) : UnityEngine.Mathf.Min(pts.Count - 1, k + 6); var a = new UnityEngine.Vector2(pts[k0].x, pts[k0].z); var b2 = new UnityEngine.Vector2(pts[k2].x, pts[k2].z); var eye = c.World(new UnityEngine.Vector3(a.x, c.GroundLocal(a) + 1.7f, a.y)); var at = c.World(new UnityEngine.Vector3(b2.x, c.GroundLocal(b2) + 1.5f, b2.y));',
  'mora-lane': 'var ml = p.streets.Find(st => st.name == "Mora Lane") ?? p.streets[0]; var pts = ml.way.points; var walled = new System.Collections.Generic.List<UnityEngine.Vector2>(); foreach (var e in p.waterfront) if (e.kind == CityEdgeKind.Quay) walled.AddRange(e.line); if (walled.Count == 0) walled.Add(p.quay); int k = 0; float near = float.MaxValue; for (int i = 0; i < pts.Count; i++) { var q = new UnityEngine.Vector2(pts[i].x, pts[i].z); foreach (var w in walled) { float d = (q - w).sqrMagnitude; if (d < near) { near = d; k = i; } } } int k2 = k + 3 < pts.Count ? k + 3 : UnityEngine.Mathf.Max(0, k - 3); var a = new UnityEngine.Vector2(pts[k2].x, pts[k2].z); var b2 = new UnityEngine.Vector2(pts[k].x, pts[k].z); var d2 = (b2 - a).normalized; var e2 = a - d2 * 8f; var eye = c.World(new UnityEngine.Vector3(e2.x, pts[k2].y + 1.7f, e2.y)); var at = c.World(new UnityEngine.Vector3(b2.x, pts[k].y + 0.5f, b2.y));',
  'main-by-water': 'var m = p.Main ?? p.streets[0]; var pts = m.way.points; var low = new System.Collections.Generic.List<int>(); for (int i = 0; i < pts.Count; i++) if (pts[i].y < CityPlans.Freeboard + 0.05f) low.Add(i); int k = low.Count > 0 ? low[low.Count / 2] : 0; int k2 = k + 6 < pts.Count ? k + 6 : UnityEngine.Mathf.Max(0, k - 6); var a = new UnityEngine.Vector2(pts[k2].x, pts[k2].z); var b2 = new UnityEngine.Vector2(pts[k].x, pts[k].z); var eye = c.World(new UnityEngine.Vector3(a.x, pts[k2].y + 1.7f, a.y)); var at = c.World(new UnityEngine.Vector3(b2.x, pts[k].y + 1f, b2.y));',
  'main-down': 'var m = p.Main ?? p.streets[0]; var pts = m.way.points; var q = new UnityEngine.Vector2(pts[pts.Count / 2].x, pts[pts.Count / 2].z); var q2 = new UnityEngine.Vector2(pts[UnityEngine.Mathf.Min(pts.Count - 1, pts.Count / 2 + 2)].x, pts[UnityEngine.Mathf.Min(pts.Count - 1, pts.Count / 2 + 2)].z); var eye = c.World(new UnityEngine.Vector3(q.x, c.GroundLocal(q) + 4f, q.y)); var at = c.World(new UnityEngine.Vector3(q2.x, c.GroundLocal(q2), q2.y));',
  'market-eye': 'var d0 = (p.market - p.quay).normalized; var e2 = p.market - d0 * (p.marketRadius + 6f); var eye = c.World(new UnityEngine.Vector3(e2.x, c.GroundLocal(e2) + 1.7f, e2.y)); var at = c.World(new UnityEngine.Vector3(p.market.x, c.GroundLocal(p.market) + 1.2f, p.market.y));',
  'fish-landing': 'var fl = p.plots.Find(x => x.type.name == "fish landing") ?? p.plots[0]; var fr = fl.front.normalized; var sd = new UnityEngine.Vector2(fr.y, -fr.x); var e2 = fl.Building + fr * (fl.BuildingDepth * 0.5f + 7f) + sd * 6f; var eye = c.World(new UnityEngine.Vector3(e2.x, UnityEngine.Mathf.Max(sea, c.GroundLocal(e2)) + 1.7f, e2.y)); var at = c.World(new UnityEngine.Vector3(fl.Building.x, UnityEngine.Mathf.Max(sea, c.GroundLocal(fl.Building)) + 1.2f, fl.Building.y));',
  ...Object.fromEntries([['walk-1', 0, 0.12], ['walk-2', 0, 0.5], ['walk-3', 0, 0.92], ['walk-4', 1, 0.5], ['walk-5', 1, 0.9]].map(([n, leg, t]) => [n, `${houseLane} var net = new CityNetwork(p); var lp = lane.way.points[lane.way.points.Count / 2]; var r = net.Route(net.Nearest(p.quay), net.Nearest(p.market)); if (${leg} == 1) r = net.Route(net.Nearest(p.market), net.Nearest(new UnityEngine.Vector2(lp.x, lp.z))); float all = 0f; for (int i = 1; i < r.Count; i++) all += (r[i] - r[i - 1]).magnitude; float want = all * ${t}f, run = 0f; int k = 0; while (k + 1 < r.Count && run + (r[k + 1] - r[k]).magnitude < want) { run += (r[k + 1] - r[k]).magnitude; k++; } var a = r[k]; var ahead = a; float gone = 0f; for (int i = k; i + 1 < r.Count && gone < 25f; i++) { gone += (r[i + 1] - r[i]).magnitude; ahead = r[i + 1]; } if ((ahead - a).sqrMagnitude < 1f) ahead = a + (a - r[UnityEngine.Mathf.Max(0, k - 3)]).normalized * 20f; var eye = c.World(new UnityEngine.Vector3(a.x, c.GroundLocal(a) + 1.7f, a.y)); var at = c.World(new UnityEngine.Vector3(ahead.x, c.GroundLocal(ahead) + 1.5f, ahead.y));`])),
  'above': 'var e2 = p.centre - p.seaward * 120f; var eye = c.World(new UnityEngine.Vector3(e2.x, sea + 250f, e2.y)); var at = c.World(new UnityEngine.Vector3(p.centre.x, c.GroundLocal(p.centre), p.centre.y));',
};

let done = false;
try {
  await take('city.mjs');
  await editor.ready();
  if (await editor.playing()) await editor.stopPlay();
  await editor.evaluate(`UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${city}"); return 1;`);
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 1f && CityScene.Instance != null' });
  await editor.until('return CityScene.Instance.Arrived;', { seconds: 300, every: 1000, what: 'the city laid and the player on its quay' });
  console.log(await ev('return string.Format(inv, "the city of {0} ({1}, seed {2}): {3} streets laid, {4:0} m of them, {5} squares, {9:0} m of street under the plan line (should be 0), {11:0} m laid by the plan 0.1 m or more over the ground as drawn, the waterfront: {10}, the quay {6:0} m; over {7} frames; {8} plots in its plan", p.name, p.theme.id, c.seed, c.Paving.streets, c.Paving.metres, c.Paving.squares, (p.quayEnd - p.quay).magnitude + CityPaving.QuayWide * 0.5f, c.LaidFrames, p.plots.Count, c.Paving.wet, c.Waterfront, c.Paving.raised);'));
  console.log(await ev('var m = p.Main ?? p.streets[0]; float gmin = float.MaxValue, gmax = float.MinValue, ymin = float.MaxValue, ymax = float.MinValue; foreach (var q in m.way.points) { float g = c.GroundLocal(new UnityEngine.Vector2(q.x, q.z)); gmin = UnityEngine.Mathf.Min(gmin, g); gmax = UnityEngine.Mathf.Max(gmax, g); ymin = UnityEngine.Mathf.Min(ymin, q.y); ymax = UnityEngine.Mathf.Max(ymax, q.y); } int low = 0, all = 0; foreach (var st in p.streets) foreach (var q in st.way.points) { all++; if (c.GroundLocal(new UnityEngine.Vector2(q.x, q.z)) < sea + 1f) low++; } var a0 = m.way.points[0]; var a1 = m.way.points[m.way.points.Count - 1]; return string.Format(inv, "the main street {0} ({1}, {2:0} m, from ({3:0}, {4:0}) to ({5:0}, {6:0})): its ground {7:0.0} to {8:0.0} m, its way laid {9:0.0} to {10:0.0} m; of all the streets\' points {11} of {12} on ground under 1 m", m.name, m.kind, m.Length, a0.x, a0.z, a1.x, a1.z, gmin, gmax, ymin, ymax, low, all);'));
  console.log(await ev('int drawn = 0; foreach (var q in p.plots) if (CityBlocks.Drawn(q)) drawn++; return string.Format(inv, "buildings: {0} drawn of the plan\'s {1} plots ({2} to draw, the rest street furniture or market), {3} open over water; street signs {4} of the plan\'s {5} street-corner signs", c.Blocks.blocks.Count, p.plots.Count, drawn, c.Blocks.open, c.SignsLaid, p.signs.FindAll(x => x.on == "street corner").Count);'));
  console.log(await ev('int n = 0, under = 0, near = 0; float most = 0f; string where = ""; var diffs = new System.Collections.Generic.List<float>(); foreach (var st in p.streets) { var pts = st.way.points; for (int i = 0; i < pts.Count; i++) { var q = new UnityEngine.Vector2(pts[i].x, pts[i].z); var w = c.World(new UnityEngine.Vector3(q.x, 0f, q.y)); float g = c.GroundLocal(q), laid = g + CityPaving.Above; if (!UnityEngine.Physics.Raycast(new UnityEngine.Vector3(w.x, laid + 20f, w.z), UnityEngine.Vector3.down, out var hit, 40f, ~0, UnityEngine.QueryTriggerInteraction.Ignore)) continue; if (hit.collider.GetComponentInParent<Sailor>() != null || hit.collider.name == "Block") continue; n++; float over = hit.point.y - g; diffs.Add(over); if (over > CityPaving.Above * 0.5f) near++; if (hit.point.y > laid + 0.01f) { under++; if (hit.point.y - laid > most) { most = hit.point.y - laid; where = st.name + " at " + q.ToString("0") + " under " + hit.collider.name; } } } } diffs.Sort(); return string.Format(inv, "the paving against the solid ground under it: of {1} street points the solid is over the paving at {0} (by {2:0.00} m at most, {3}); the solid against the plan\'s ground: middle {4:0.000} m, 99th {5:0.000}, most {6:0.000}; {7} within half the paving\'s lift of it", under, n, most, where, diffs[diffs.Count / 2], diffs[(int)(diffs.Count * 0.99f)], diffs[diffs.Count - 1], near);'));
  await editor.until('return CityScene.Instance.OnStreets.IsCompleted;', { seconds: 600, every: 2000, what: 'the buildings on the streets counted' });
  console.log(await ev('long all = 0, recipes = 0, near = 0, far = 0, unseen = 0; foreach (var mf in c.GetComponentsInChildren<UnityEngine.MeshFilter>()) { if (mf.sharedMesh == null) continue; long t = mf.sharedMesh.triangles.Length / 3; var rd = mf.GetComponent<UnityEngine.Renderer>(); if (rd != null && !rd.enabled) { unseen += t; continue; } all += t; bool fromRecipe = false; string level = ""; for (var up = mf.transform.parent; up != null; up = up.parent) { if (up.name.Contains("recipes")) fromRecipe = true; if (up.name == "Near" || up.name == "Far") level = up.name; } if (!fromRecipe) continue; recipes += t; if (level == "Near") near += t; else if (level == "Far") far += t; } return string.Format(inv, "the city\'s meshes: {0} triangles, {1} of them the buildings from their recipes ({2} near, {3} far: a tile draws one or the other), {4} unseen (the open buildings\' colliders)", all, recipes, near, far, unseen);'));
  console.log(await ev('return string.Format(inv, "fronted (a building or made thing within {0} m of the street edge, by length): {1}; the highest a building foot stands over the ground {2:0} cm, the largest gap left under one {3:0} cm, {4} parts carried down", CityBlocks.FrontedWithin, c.Blocks.FrontedSaid(p), c.Blocks.footOver * 100f, c.Blocks.footGap * 100f, c.Blocks.carried);'));
  console.log(await ev('int planStalls = 0; foreach (var f in p.furniture) if (f.kind == "stall") planStalls++; return string.Format(inv, "the market: {0} stalls under its arches (the plan places {1}; held there: {2}), its square paved out to {3:0} m (its radius {4:0} m)", c.Blocks.marketStalls, planStalls, c.Blocks.stallsHeld, c.Paving.squareReach, p.marketRadius);'));
  console.log(await ev('return "the streets fronted: " + (c.Fronts != null ? c.Fronts.Said() : "none");'));
  console.log(await ev('return "street furniture: " + (c.Furniture != null ? c.Furniture.Said() : "none");'));
  console.log(await ev('return string.Format(inv, "buildings on a street: {0:0.00} m2 (its own width; open shapes over water left out)", c.OnStreets.Result);'));
  await ev(`Sky.Instance.ShiftHour(UnityEngine.Mathf.Repeat(${hour}f - Sky.Instance.hour, 24f)); return 1;`);
  const only = args.includes('--only') ? args[args.indexOf('--only') + 1].split(',') : null;
  for (const [name, where] of Object.entries(args.includes('--no-pictures') ? {} : views).filter(([n]) => !only || only.includes(n))) {
    await ev(`${where} s.enabled = true; s.Fly(true); var look = (at - eye).normalized; s.Strand(eye - UnityEngine.Vector3.up * s.standHeight, UnityEngine.Mathf.Atan2(look.x, look.z) * UnityEngine.Mathf.Rad2Deg); s.TestLook(() => at); return 1;`);
    await editor.frames(30);
    await editor.until('return Islands.Instance.Ready;', { seconds: 60, every: 500, what: 'the island raised' }).catch(() => 0);
    await editor.frames(20);
    await editor.capture(path.join(folder, `${name}.png`));
    console.log(`  ${name} -> ${path.join(folder, name + '.png')}`);
  }
  await ev('s.TestLook(() => null); s.Fly(false); return 1;');
  if (args.includes('--boats')) {
    const onQuay = 'var f = s.transform.position; var loc = new UnityEngine.Vector2(f.x - c.Centre.x, f.z - c.Centre.y); var (qf, qt) = CityPaving.QuayLine(p); var dir = (qt - qf).normalized; float along = UnityEngine.Vector2.Dot(loc - qf, dir), across = UnityEngine.Mathf.Abs(UnityEngine.Vector2.Dot(loc - qf, new UnityEngine.Vector2(dir.y, -dir.x))); bool on = !s.Aboard && !s.Swimming && along >= 0f && along <= (qt - qf).magnitude && across <= CityPaving.QuayWide * 0.5f && f.y > CityPaving.QuayDeck(sea) - 0.3f;';
    for (const boat of ['Raft', 'Canoe', 'Ship']) {
      let ok = 0;
      for (let t = 1; t <= 5; t++) {
        await ev(`s.TestLook(() => null); s.TestMove(UnityEngine.Vector2.zero); s.Fly(false); var b = CityBoats.${boat}; CityBoats.LayAtQuay(c, b); return 1;`);
        await editor.frames(30);
        await ev(`var b = CityBoats.${boat}; s.Board(b, b.transform.position + UnityEngine.Vector3.up * 0.3f); var (qf, qt) = CityPaving.QuayLine(p); var dir = (qt - qf).normalized; var at = c.Berth(0f, out _) - c.World(UnityEngine.Vector3.zero); var mid = new UnityEngine.Vector2(at.x, at.z) - new UnityEngine.Vector2(dir.y, -dir.x) * (CityPaving.QuayWide * 0.5f); var aim = c.World(new UnityEngine.Vector3(mid.x, CityPaving.QuayDeck(sea) + 1.6f, mid.y)); s.TestLook(() => aim); s.TestMove(UnityEngine.Vector2.up); return 1;`);
        let on = false;
        const t0 = Date.now();
        while (Date.now() - t0 < 20000 && !on) {
          await editor.seconds(0.7);
          on = (await ev(`${onQuay} if (!on && (s.Aboard || s.Swimming)) s.TestJump(); return on.ToString();`)) === 'True';
        }
        if (on) ok++;
        else console.log(`  ${boat} ${t}: not ashore: ${await ev('var f = s.transform.position; return string.Format(inv, "aboard {0}, swimming {1}, feet {2:0.00} m (the quay\'s deck {3:0.00})", s.Aboard, s.Swimming, f.y, CityPaving.QuayDeck(sea));')}`);
      }
      const depth = await ev(`var b = CityBoats.${boat}; var at = c.Berth(CityBoats.BerthOff(b), out _); var bounds = new UnityEngine.Bounds(b.transform.position, UnityEngine.Vector3.zero); foreach (var r in b.GetComponentsInChildren<UnityEngine.Renderer>()) bounds.Encapsulate(r.bounds); float least = float.MaxValue; for (int i = -2; i <= 2; i++) { var q = b.transform.position + b.transform.forward * (b.design.length * 0.45f * i / 2f); least = UnityEngine.Mathf.Min(least, sea - Islands.Instance.HeightAt(new UnityEngine.Vector2(q.x, q.z))); } return string.Format(inv, "she reaches {0:0.00} m under the sea, the water {1:0.0} m deep at its shallowest along her", sea - bounds.min.y, least);`).catch((e) => 'not read: ' + e.message);
      console.log(`city boats: the ${boat.toLowerCase()} laid at the quay and stepped ashore from, ${ok} of 5; ${depth}`);
    }
    await ev('s.TestLook(() => null); s.TestMove(UnityEngine.Vector2.zero); return 1;');
  }
  if (args.includes('--walk')) {
    console.log(await ev('s.TestLook(() => null); s.Fly(false); s.Strand(c.QuayMiddle(), c.FacingInland); var net = new CityNetwork(p); var (a, b, metres) = net.Farthest(); var start = net.Nearest(p.quay); var route = net.Route(start, a); float toA = 0f; for (int k = 1; k < route.Count; k++) toA += (route[k] - route[k - 1]).magnitude; var ab = net.Route(a, b); for (int k = 1; k < ab.Count; k++) route.Add(ab[k]); var way = new System.Collections.Generic.List<UnityEngine.Vector3>(); var qe = c.QuayMiddle(); var (qf, qt) = CityPaving.QuayLine(p); way.Add(c.World(new UnityEngine.Vector3(qf.x, c.GroundLocal(qf), qf.y))); foreach (var r in route) way.Add(c.World(new UnityEngine.Vector3(r.x, c.GroundLocal(r), r.y))); CityWalk.Begin(way); return string.Format(inv, "the walk: from the quay to the street nearest it, {0:0} m by the streets to the farthest place from the market, then {1:0} m to the place farthest from that (the plan\'s: {2} points, {3:0} m in all)", toA, metres, way.Count, toA + metres);'));
    const t0 = Date.now();
    let said = '';
    while (Date.now() - t0 < 25 * 60 * 1000) {
      await editor.seconds(10);
      said = await ev('var w = CityWalk.Current; return string.Format(inv, "{0}|{1}|{2}|{3:0}|{4:0}|{5}|{6}|{7}|{8}", w.Done, w.Stuck, w.next, w.way.Count, w.walked, w.samples, w.offStreet, w.wet, w.StuckAt);');
      const [d, st] = said.split('|');
      if (d === 'True' || st === 'True') break;
    }
    const [d, st, next, count, walked, samples, off, wet, stuckAt] = said.split('|');
    if (st === 'True') {
      console.log(await ev('var w = CityWalk.Current; var f = w.StuckAt; var loc = new UnityEngine.Vector2(f.x - c.Centre.x, f.z - c.Centre.y); CityStreet near = null; float nd = float.MaxValue; foreach (var st in p.streets) { float d = st.way.Nearest(loc, out _); if (d < nd) { nd = d; near = st; } } var t = w.way[w.next]; var tl = new UnityEngine.Vector2(t.x - c.Centre.x, t.z - c.Centre.y); var dir = (tl - loc).normalized; var sb = new System.Text.StringBuilder(); for (int k = 0; k <= 6; k++) { var q = loc + dir * (k * 0.5f); sb.Append(c.GroundLocal(q).ToString("0.00", inv)).Append(k < 6 ? " " : ""); } bool hit = UnityEngine.Physics.Raycast(f + UnityEngine.Vector3.up * 0.8f, new UnityEngine.Vector3(dir.x, 0f, dir.y), out var h, 1.5f); return string.Format(inv, "stuck on {0} ({1}, {2:0.0} m off it), the ground ahead every 0.5 m: {3}; {4}", near?.name, near?.kind, nd, sb, hit ? "a collider ahead: " + h.collider.name + " at " + h.distance.ToString("0.00", inv) + " m" : "no collider ahead at the knees");'));
      await editor.capture(path.join(folder, 'walk-stuck.png'));
    }
    console.log(`city walk: ${d === 'True' ? 'reached the far end' : st === 'True' ? `STUCK at ${stuckAt}, point ${next} of ${count}` : `not done in 25 minutes, point ${next} of ${count}`}; ${walked} m walked; off the streets ${off} of ${samples} half-seconds, in the water ${wet}`);
  }
  if (args.includes('--edges')) {
    const n = Number(await ev('int n = 0; foreach (var e in p.waterfront) if (e.kind != CityEdgeKind.Boardwalk && e.line.Count >= 2) n++; return n;'));
    let walks = 0, trapped = 0, wetWalks = 0, metres = 0;
    for (let i = 0; i < n; i++) {
      for (const side of [-1, 1]) {
        const began = await ev(`s.TestLook(() => null); s.Fly(false); CityEdge e = null; int k = 0; foreach (var x in p.waterfront) { if (x.kind == CityEdgeKind.Boardwalk || x.line.Count < 2) continue; if (k++ == ${i}) { e = x; break; } } float half = (e.street != null ? e.street.way.halfWidth : e.half) - 0.4f; var way = new System.Collections.Generic.List<UnityEngine.Vector3>(); for (int j = 0; j < e.line.Count; j++) { var d = e.line[UnityEngine.Mathf.Min(j + 1, e.line.Count - 1)] - e.line[UnityEngine.Mathf.Max(j - 1, 0)]; if (d.sqrMagnitude < 1e-6f) continue; d.Normalize(); var q = e.line[j] + new UnityEngine.Vector2(d.y, -d.x) * (${side} * half); way.Add(c.World(new UnityEngine.Vector3(q.x, c.GroundLocal(q), q.y))); } if (way.Count < 2) return "0"; var f = way[1] - way[0]; s.Strand(way[0] + UnityEngine.Vector3.up * 0.05f, UnityEngine.Mathf.Atan2(f.x, f.z) * UnityEngine.Mathf.Rad2Deg); CityWalk.Begin(way); return way.Count.ToString();`);
        if (began === '0') continue;
        const t0 = Date.now();
        let said = '';
        while (Date.now() - t0 < 3 * 60 * 1000) {
          await editor.seconds(2);
          said = await ev('var w = CityWalk.Current; return string.Format(inv, "{0}|{1}|{2:0}|{3}|{4}", w.Done, w.Stuck, w.walked, w.wet, w.StuckAt);');
          const [d, st] = said.split('|');
          if (d === 'True' || st === 'True') break;
        }
        const [d, st, walked, wet, at] = said.split('|');
        walks++;
        metres += Number(walked);
        if (Number(wet) > 0) wetWalks++;
        if (d !== 'True') {
          trapped++;
          console.log(`  edge ${i} side ${side}: ${st === 'True' ? `STUCK at ${at}` : 'not done in 3 minutes'}, ${walked} m walked`);
          await editor.capture(path.join(folder, `edge-${i}-${side < 0 ? 'left' : 'right'}-stuck.png`));
        }
      }
    }
    console.log(`edges: ${walks} walks along both edges of ${n} raised stretches and door quays, ${metres} m; trapped ${trapped}; in the water on ${wetWalks}`);
  }
  done = true;
} catch (e) { editor.fail(e); }
finally {
  await editor.stopPlay().catch(() => { });
  await editor.evaluate(`UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${world}"); return 1;`).catch(() => { });
}
process.exit(done ? 0 : 1);
