#!/usr/bin/env node
// Into every home of the starting village by its door, walked from the fire (C149's review; the canoe shed is walked into when its floor under its roof is reached, its canoe being solid): Play mode in the open Editor, the player stood by the village's fire and walked by script along the plan's ways to each home's door and into its room, then out again the same way; for each home whether it got in, where it stuck, the highest step it met and the feet over the floor inside; "home doors: as meant" when every home was walked into and out of. --only <names, a part of each> walks only those.
import * as editor from '../../lib/editor.mjs';

const usage = `node tools/measure/land/home-doors.mjs [--hour 10] [--only <a,b>] [--verbose]`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const hour = Number(flag('--hour', 10));
const only = flag('--only', null)?.split(',').map((s) => s.trim().toLowerCase()).filter(Boolean) ?? null;
const verbose = args.includes('--verbose');
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const pre = `var s = Sailor.Mine; var inv = System.Globalization.CultureInfo.InvariantCulture; var island = IslandPlan.Home(Islands.Instance.seed); var plan = HomeVillageLaid.PlanOf(island);
float Down(float x, float z) { if (UnityEngine.Physics.Raycast(new UnityEngine.Vector3(x, 60f, z), UnityEngine.Vector3.down, out var hit, 120f, ~0, UnityEngine.QueryTriggerInteraction.Ignore)) return hit.point.y; return island.Height(new UnityEngine.Vector2(x, z)); }`;
const ev = async (code) => {
  const said = editor.text(await editor.evaluate(`${pre} ${code}`));
  if (verbose) console.log(`    ${code.slice(0, 120).replace(/\s+/g, ' ')} => ${said}`);
  return said;
};

const routeCode = (hut) => `var h = plan.huts[${hut}]; var pts = new System.Collections.Generic.List<UnityEngine.Vector2>();
var dw = plan.ways.Find(w => w.kind == HomeWayKind.Door && w.hut == ${hut});
if (dw != null) {
  var line = new System.Collections.Generic.List<UnityEngine.Vector2>(dw.line);
  if ((line[0] - h.DoorOut).sqrMagnitude < (line[line.Count - 1] - h.DoorOut).sqrMagnitude) line.Reverse();
  if (dw.joins >= 0 && dw.joins < plan.ways.Count) {
    var j = plan.ways[dw.joins].line; int a = 0, b = 0;
    for (int k = 0; k < j.Length; k++) { if ((j[k] - plan.hearth).sqrMagnitude < (j[a] - plan.hearth).sqrMagnitude) a = k; if ((j[k] - line[0]).sqrMagnitude < (j[b] - line[0]).sqrMagnitude) b = k; }
    for (int k = a; k != b; k += a < b ? 1 : -1) pts.Add(j[k]);
    pts.Add(j[b]);
  }
  pts.AddRange(line);
}
pts.Add(h.DoorOut);
if (h.raise == HomeRaise.Stilts) pts.Add(h.stepFoot);
pts.Add(h.Door);
pts.Add(h.Door - h.Front * 0.9f);
pts.Add(h.at - h.Front * 0.2f);
var kept = new System.Collections.Generic.List<UnityEngine.Vector2>();
foreach (var p in pts) if ((p - plan.hearth).magnitude > 1.8f || kept.Count > 0) if (kept.Count == 0 || (p - kept[kept.Count - 1]).magnitude > 0.3f) kept.Add(p);
var sb = new System.Text.StringBuilder();
foreach (var p in kept) sb.Append(string.Format(inv, "{0:0.000},{1:0.000};", p.x, p.y));
return sb.ToString();`;

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };

async function stand(at, toward) {
  await ev(`var at = new UnityEngine.Vector3(${at[0]}f, 0f, ${at[1]}f); at.y = Down(at.x, at.z) + 0.05f; float yaw = UnityEngine.Mathf.Atan2(${toward[0] - at[0]}f, ${toward[1] - at[1]}f) * UnityEngine.Mathf.Rad2Deg; s.Strand(at, yaw); s.TestMove(UnityEngine.Vector2.zero); return 1;`);
  await editor.frames(20);
}

async function walk(points) {
  let highest = 0;
  for (let i = 0; i < points.length; i++) {
    const [x, z] = points[i];
    await ev(`var target = new UnityEngine.Vector3(${x}f, s.transform.position.y + 1.5f, ${z}f); s.TestLook(() => new UnityEngine.Vector3(target.x, s.transform.position.y + 1.5f, target.z)); s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;`);
    let best = Infinity, since = Date.now(), last = null;
    for (;;) {
      const said = (await ev(`var f = s.transform.position; return string.Format(inv, "{0:0.000} {1:0.000} {2:0.000} {3:0.000}", (new UnityEngine.Vector2(f.x - ${x}f, f.z - ${z}f)).magnitude, f.x, f.y, f.z);`)).split(' ').map(Number);
      const [d, fx, fy, fz] = said;
      if (last) highest = Math.max(highest, fy - last[2]);
      last = [fx, fz, fy];
      if (d < 0.35 || (i < points.length - 1 && d < 0.6)) break;
      if (d < best - 0.05) { best = d; since = Date.now(); }
      if (Date.now() - since > 5000) {
        await ev('s.TestMove(UnityEngine.Vector2.zero); return 1;');
        return { got: false, at: i, left: d, foot: [fx, fy, fz], highest };
      }
      await wait(60);
    }
  }
  await ev('s.TestMove(UnityEngine.Vector2.zero); return 1;');
  return { got: true, highest };
}

try {
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Village.Instance != null && Village.Instance.Huts.Count > 0 && Islands.Instance.Ready' });
  await ev(`SkyInScene.Handed.InScene.SetHour(${hour}f); var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false; return 1;`);
  const homes = (await ev('var sb = new System.Text.StringBuilder(); foreach (var h in plan.huts) sb.Append(string.Format(inv, "{0}|{1}|{2}|{3}|{4:0.000}|{5}\\n", h.index, h.name, h.form, h.raise, h.floor, h.kept)); return sb.ToString();'))
    .split('\n').filter(Boolean).map((l) => { const [i, name, form, raise, floor, kept] = l.split('|'); return { i: Number(i), name, form, raise, floor: Number(floor), kept: kept === 'True' }; });
  const fire = (await ev('return string.Format(inv, "{0:0.000} {1:0.000}", plan.hearth.x, plan.hearth.y);')).split(' ').map(Number);
  console.log(`the fire at ${fire[0].toFixed(1)}, ${fire[1].toFixed(1)}; ${homes.length} homes`);
  for (const h of homes) {
    if (only && !only.some((o) => h.name.toLowerCase().includes(o))) continue;
    const route = (await ev(routeCode(h.i))).split(';').filter(Boolean).map((p) => p.split(',').map(Number));
    const off = [route[0][0] - fire[0], route[0][1] - fire[1]];
    const len = Math.hypot(off[0], off[1]) || 1;
    const start = [fire[0] + off[0] / len * 1.6, fire[1] + off[1] / len * 1.6];
    await stand(start, route[0]);
    const into = await walk(route);
    const inside = (await ev(`var f = s.transform.position; var h = plan.huts[${h.i}]; return string.Format(inv, "{0:0.00} {1:0.00} {2:0.00}", (new UnityEngine.Vector2(f.x - h.at.x, f.z - h.at.y)).magnitude, f.y - h.floor, h.Outside(new UnityEngine.Vector2(f.x, f.z)));`)).split(' ').map(Number);
    const underItsRoof = h.form === 'Shed' && inside[2] < -0.3 && Math.abs(inside[1]) < 0.15;
    if (!into.got && underItsRoof) console.log(`     ${h.name}: stopped by what it keeps ${into.left.toFixed(2)} m short of its middle, on its floor under its roof (an open shed is walked into when stood under its roof)`);
    if (!into.got && !underItsRoof) {
      check(false, `${h.name} (${h.form}, ${h.raise}): stuck ${into.left.toFixed(2)} m short of way point ${into.at + 1} of ${route.length} at ${into.foot.map((v) => v.toFixed(2)).join(', ')} (${inside[0].toFixed(2)} m from its middle, the feet ${inside[1].toFixed(2)} m over its floor)`);
      continue;
    }
    const back = await walk([...route].reverse().slice(1).concat([start]));
    check(back.got && (h.form === 'Shed' || Math.abs(inside[1]) < 0.15), `${h.name} (${h.form}, ${h.raise}): in ${inside[0].toFixed(2)} m from its middle, the feet ${inside[1].toFixed(2)} m over its floor, the most climbed between two reads ${into.highest.toFixed(2)} m; ${back.got ? 'out again to the fire' : `stuck on the way out ${back.left.toFixed(2)} m short of way point ${back.at + 1} at ${back.foot.map((v) => v.toFixed(2)).join(', ')}`}`);
  }
  await editor.stopPlay();
  console.log(ok ? 'home doors: as meant' : 'home doors: NOT as meant');
  process.exit(ok ? 0 : 1);
} catch (e) { editor.fail(e); }
