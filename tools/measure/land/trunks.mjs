#!/usr/bin/env node
// Trees are solid, checked in play (L15): Play mode in the open Editor; on the home island (palms, screwpines) and the forest island (timber, pine, spruce, aspen, resin trees, young spruces) the player is set on the ground 3.5 m from each of --each trunks of every kind, looks at it and walks at it for 5 s; how near its middle the feet came, and whether they went into it (inside its round, or past its middle: the walker looks at the trunk as it goes, so with nothing in the way it walks to its middle and stays there). --before walks with the trunks not solid (SolidTrunks.On false), as before L15; --flying flies at each at 1 m over its foot. Ends "stopped at n of m" (exit 1 if any went through while solid).
import * as editor from '../../lib/editor.mjs';

const usage = `node tools/measure/land/trunks.mjs [--each 10] [--before] [--kinds Palm,Screwpine,Timber,Pine,Spruce,Aspen,Resin,Sapling]
    a line a trunk, a line a kind, then "stopped at n of m"; also the solid rounds alive and those within 30 m of the player`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const option = (n, d) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : d; };
const each = Number(option('--each', 10));
const before = args.includes('--before');
const kinds = option('--kinds', 'Palm,Screwpine,Timber,Pine,Spruce,Aspen,Resin,Sapling').split(',');
const wait = (ms) => new Promise((r) => setTimeout(r, ms));
const r = async (code) => editor.text(await editor.evaluate(`var inv = System.Globalization.CultureInfo.InvariantCulture; var s = Sailor.Mine; var up = UnityEngine.Vector3.up; ${code}`));
const forestKinds = new Set(['Timber', 'Pine', 'Spruce', 'Aspen', 'Resin', 'Sapling']);

let stopped = 0, walked = 0, through = 0;
try {
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Castaway.Instance != null && Islands.Instance != null' });
  await r('if (!Castaway.Instance.CanSkip) Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 60, what: 'the skip points open' });
  await r(`SolidTrunks.On = ${!before}; SkyInScene.Handed.InScene.SetHour(12f); return 1;`);
  let where = '';
  for (const kind of kinds) {
    const place = forestKinds.has(kind) ? 'forest' : 'home';
    if (place !== where) {
      await r(place === 'forest' ? 'Castaway.Instance.SkipToForest(); return 1;' : 'Castaway.Instance.SkipToVillage(); return 1;');
      await editor.seconds(3);
      await editor.until('return Islands.Instance.Ready;', { seconds: 300, what: 'the islands raised' });
      where = place;
    }
    const found = Number(await r(`return SolidTrunks.Feet("${kind}", ${each}).Count;`));
    if (found === 0) { console.log(`${kind}: none found`); continue; }
    let kindStopped = 0, nearest = 99, farthest = 0;
    for (let i = 0; i < found; i++) {
      const set = await r(`var t = SolidTrunks.Feet("${kind}", ${each})[${i}]; var isl = Islands.Instance; UnityEngine.Vector3 best = UnityEngine.Vector3.zero; float bestRise = 99f; UnityEngine.Vector2 way = UnityEngine.Vector2.zero;
for (int k = 0; k < 16; k++) { float a = k * UnityEngine.Mathf.PI / 8f; var w = new UnityEngine.Vector2(UnityEngine.Mathf.Cos(a), UnityEngine.Mathf.Sin(a)); var from = t.at - w * 3.5f; float g = isl.HeightAt(from), rise = UnityEngine.Mathf.Abs(g - t.bottom); bool clear = true;
 foreach (var o in SolidTrunks.Within(new UnityEngine.Vector3(from.x, g, from.y), 5f)) { if ((o.at - t.at).sqrMagnitude < 0.01f) continue; var d = o.at - from; float along = UnityEngine.Vector2.Dot(d, w), off = (d - w * along).magnitude; if (along > -0.6f && along < 3.5f && off < o.radius + 0.6f) clear = false; }
 if (clear && rise < bestRise) { bestRise = rise; best = new UnityEngine.Vector3(from.x, g + 0.05f, from.y); way = w; } }
if (bestRise > 1.5f) return "none";
s.Strand(best, UnityEngine.Mathf.Atan2(way.x, way.y) * UnityEngine.Mathf.Rad2Deg); var aim = new UnityEngine.Vector3(t.at.x, t.bottom + 1.5f, t.at.y); s.TestLook(() => aim); s.TestRun(false); s.TestMove(UnityEngine.Vector2.zero);
System.AppDomain.CurrentDomain.SetData("l15.t", new float[] { t.at.x, t.at.y, t.radius, way.x, way.y, 99f, -99f });
UnityEngine.Events.UnityAction hook = () => { var m = (float[])System.AppDomain.CurrentDomain.GetData("l15.t"); var p = s.transform.position; var d = new UnityEngine.Vector2(p.x - m[0], p.z - m[1]); m[5] = UnityEngine.Mathf.Min(m[5], d.magnitude); m[6] = UnityEngine.Mathf.Max(m[6], UnityEngine.Vector2.Dot(d, new UnityEngine.Vector2(m[3], m[4]))); };
var old = (UnityEngine.Events.UnityAction)System.AppDomain.CurrentDomain.GetData("l15.hook"); if (old != null) UnityEngine.Application.onBeforeRender -= old; System.AppDomain.CurrentDomain.SetData("l15.hook", hook); UnityEngine.Application.onBeforeRender += hook;
return string.Format(inv, "{0:0.0} {1:0.0} {2:0.00} {3:0.00}", t.at.x, t.at.y, t.radius, bestRise);`);
      if (set === 'none') { console.log(`  ${kind} ${i + 1}: no clear ground 3.5 m off it`); continue; }
      await wait(600);
      await r('var m = (float[])System.AppDomain.CurrentDomain.GetData("l15.t"); m[5] = 99f; m[6] = -99f; s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;');
      await wait(5000);
      const got = (await r('s.TestMove(UnityEngine.Vector2.zero); var m = (float[])System.AppDomain.CurrentDomain.GetData("l15.t"); var p = s.transform.position; return string.Format(inv, "{0:0.00} {1:0.00} {2:0.00}", m[5], m[6], new UnityEngine.Vector2(p.x - m[0], p.z - m[1]).magnitude);')).split(' ').map(Number);
      const [x, z, radius] = set.split(' ').map(Number);
      const went = got[1] > 0.05 || got[0] < radius;
      walked++;
      if (went) through++; else { stopped++; kindStopped++; }
      nearest = Math.min(nearest, got[0]);
      farthest = Math.max(farthest, got[0]);
      console.log(`  ${kind} ${i + 1} at (${x}, ${z}), its round ${radius.toFixed(2)} m: the feet came ${got[0].toFixed(2)} m from its middle at the nearest, ${went ? `went INTO it (${got[1] > 0 ? `${got[1].toFixed(2)} m past its middle` : `${(radius - got[0]).toFixed(2)} m inside its round`})` : 'stopped'}; ended ${got[2].toFixed(2)} m off`);
    }
    console.log(`${kind}: stopped at ${kindStopped} of ${found}, the feet ${nearest.toFixed(2)} to ${farthest.toFixed(2)} m from the middle at the nearest`);
  }
  console.log(await r('return string.Format(inv, "solid rounds alive: {0}; within 30 m of the player: {1}", SolidTrunks.Count, SolidTrunks.Near(s.transform.position, 30f));'));
  console.log(`${before ? 'BEFORE (not solid): ' : ''}stopped at ${stopped} of ${walked}, through ${through}`);
} catch (e) { editor.fail(e); }
finally {
  await editor.evaluate('var h = (UnityEngine.Events.UnityAction)System.AppDomain.CurrentDomain.GetData("l15.hook"); if (h != null) UnityEngine.Application.onBeforeRender -= h; SolidTrunks.On = true; return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
}
process.exit(!before && through > 0 ? 1 : 0);
