#!/usr/bin/env node
// The shelf of moulds on the village's beach (B231), checked in play: Play mode in the open Editor, the sea calmed. Three moulds lie on a low shelf at the top of the village's beach by the path from the dock, above the high water, and the wreck's mould lies by the wreck. The player stands by the shelf, takes a mould by hand, stamps a castle with it on a mound on the beach below, takes it again and lets it go looking at the shelf (back in a free place, lying still); then saved, a mould moved, and loaded (the shelf as it was). With --pictures <folder>: the shelf from the dock's walk and close up.
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { clearEditorSaves } from '../../lib/machine.mjs';

const usage = `node tools/measure/land/mould-shelf.mjs [--pictures <folder>] [--verbose]
    each check, then "mould shelf: as meant" or "mould shelf: NOT as meant"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const pictures = flag('--pictures', null);
const verbose = args.includes('--verbose');
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const pre = `var s = Sailor.Mine; var things = LooseThings.Instance; var v = Village.Instance; var sea = SeaInScene.Handed.InScene; var castles = Sandcastles.Instance; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up; var home = IslandPlan.Home(v.seed);
UnityEngine.Vector3 Ground(UnityEngine.Vector3 p) { p.y = UnityEngine.Mathf.Max(home.Height(new UnityEngine.Vector2(p.x, p.z)), 0f); return p; }
UnityEngine.Vector3 Flat(UnityEngine.Vector3 p) { p.y = 0f; return p; }
float Yaw(UnityEngine.Vector3 d) => UnityEngine.Mathf.Atan2(d.x, d.z) * UnityEngine.Mathf.Rad2Deg;
UnityEngine.Vector3 Shelf() { var m = UnityEngine.Vector3.zero; for (int i = 0; i < Moulds.ShelfPlaces; i++) m += Moulds.ShelfAt(i); return m / Moulds.ShelfPlaces; }
int OnShelf() { int n = 0; foreach (var x in things.All) if (x != null && x.IsMould && x.State == LooseState.Free) for (int i = 0; i < Moulds.ShelfPlaces; i++) if ((x.transform.position - Moulds.ShelfAt(i)).magnitude < 0.03f) n++; return n; }
string Where(int id) { var x = things.Find(id); if (x == null) return "none"; float best = 99f; for (int i = 0; i < Moulds.ShelfPlaces; i++) best = UnityEngine.Mathf.Min(best, (x.transform.position - Moulds.ShelfAt(i)).magnitude); return string.Format(inv, "{0} {1:0.000} {2}", x.State, best, x.Moved ? "moved" : "still"); }`;
const ev = async (code) => {
  const said = editor.text(await editor.evaluate(`${pre} ${code}`));
  if (verbose) console.log(`    ${code.slice(0, 110).replace(/\s+/g, ' ')} => ${said}`);
  return said;
};
let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };
const gameSeconds = async (n) => { const t = Number(await ev('return GameClock.Time;')); await editor.until(`return GameClock.Time >= ${t + n}f;`, { seconds: n * 10 + 60, every: 100, what: `${n} s of play` }); };
async function picture(name) {
  if (!pictures) return;
  await editor.gizmos(false);
  await wait(1500);
  await editor.capture(path.join(path.resolve(pictures), `${name}.png`));
  console.log(`    picture ${name}.png`);
}
const village = 'Moulds.FirstId + Moulds.AtTheVillage';

try {
  await editor.ready();
  if (pictures) mkdirSync(path.resolve(pictures), { recursive: true });
  await editor.stopPlay().catch(() => { });
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && Sailor.Mine != null && Village.Instance != null && LooseThings.Instance != null && Sandcastles.Instance != null && Moulds.Shelved' });
  await ev('SkyInScene.Handed.InScene.SetHour(10f); SkyInScene.Handed.InScene.driveSea = false; var w = sea.weather; w.windStrength = 0f; w.gusts = 0f; w.swellHeight = 0f; sea.weather = w; return 1;');
  await gameSeconds(2);
  check(Number(await ev('return OnShelf();')) === 3, `three moulds on the shelf: ${await ev('return OnShelf();')}`);
  const high = await ev(`var m = Shelf(); float g = home.Height(new UnityEngine.Vector2(m.x, m.z)); var dock = new UnityEngine.Vector3(home.dockFrom.x, 0f, home.dockFrom.y); return string.Format(inv, "{0:0.00} {1:0.0}", g - sea.level, Flat(m - dock).magnitude);`);
  const [over, fromDock] = high.split(' ').map(Number);
  check(over > 1.0, `the shelf's ground ${over} m over the still water (the swell and the tide reach about 1 m up the beach), ${fromDock} m from where the dock meets the land`);
  const wreck = await ev('var w = things.Find(Moulds.FirstId + Moulds.ByTheWreck); return w == null ? "no wreck mould in this start" : string.Format(inv, "{0:0} m from the shelf", (w.transform.position - Shelf()).magnitude);');
  console.log(`     the wreck's mould: ${wreck}`);
  await ev(`var dock = new UnityEngine.Vector3(home.dockFrom.x, 0f, home.dockFrom.y); var m = Shelf(); var toSea = Flat(dock - Flat(v.Hearth)).normalized; var feet = Ground(dock + toSea * 6f); feet.y += 0.6f; s.Strand(feet, Yaw(Flat(m - feet))); s.TestLook(() => m); return 1;`);
  await gameSeconds(1.5);
  await picture('1-the-shelf-from-the-dock');
  await ev(`var m = Shelf(); var front = Flat(m - Flat(Moulds.ShelfAt(0))); var out_ = Flat(UnityEngine.Vector3.Cross(up, Moulds.ShelfAt(Moulds.ShelfPlaces - 1) - Moulds.ShelfAt(0)).normalized); var feet = Ground(m + out_ * 1.6f); if ((Flat(feet) - Flat(v.Hearth)).magnitude < (Flat(m) - Flat(v.Hearth)).magnitude) feet = Ground(m - out_ * 1.6f); s.Strand(feet, Yaw(Flat(m - feet))); s.TestLook(() => m); return 1;`);
  await gameSeconds(1.5);
  await picture('2-the-shelf-close-up');
  await ev(`var x = things.Find(${village}); s.TestLookAndHold(() => x.transform.position); return 1;`);
  await gameSeconds(0.5);
  await ev('s.TestHands(true, false); return 1;');
  await gameSeconds(0.8);
  const heldId = Number(await ev('var x = things.InHand(0); return x != null && x.IsMould ? x.Id : -1;'));
  check(heldId >= 0, `a mould taken from the shelf by hand (id ${heldId}); ${await ev('return OnShelf();')} left on the shelf`);
  const mound = await ev(`var m = Shelf(); var dock = new UnityEngine.Vector3(home.dockFrom.x, 0f, home.dockFrom.y); var toSea = Flat(dock - Flat(v.Hearth)).normalized; var at = Ground(m + toSea * 3f); castles.Make(at, false, 0f); var feet = Ground(at - toSea * 1.4f); s.Strand(feet, Yaw(Flat(at - feet))); var top = at + up * 0.3f; s.TestLookAndHold(() => top); return string.Format(inv, "{0:0.00} {1:0.00} {2:0.00}", at.x, at.y, at.z);`);
  await gameSeconds(1);
  const stampedBefore = Number(await ev('return castles.Stamped;'));
  await ev('s.TestHands(false, false); return 1;');
  await gameSeconds(1);
  check(Number(await ev('return castles.Stamped;')) === stampedBefore + 1, `used: let go looking at a mound 3 m down the beach, a castle stamped (${await ev('return castles.Book.Castles;')} castle)`);
  await ev(`var x = things.Find(${heldId}); var p = x.transform.position; var feet = Ground(p + Flat(s.transform.position - p).normalized * 0.8f); s.Strand(feet, Yaw(Flat(p - feet))); s.TestLookAndHold(() => x.transform.position); return 1;`);
  await gameSeconds(0.5);
  await ev('s.TestHands(false, false); return 1;');
  await gameSeconds(0.3);
  await ev('s.TestHands(true, false); return 1;');
  await gameSeconds(0.8);
  check(await ev(`return things.InHand(0) == things.Find(${heldId}) ? "in hand" : "not";`) === 'in hand', 'taken up again from beside the castle');
  await ev(`var m = Shelf(); var out_ = Flat(UnityEngine.Vector3.Cross(up, Moulds.ShelfAt(Moulds.ShelfPlaces - 1) - Moulds.ShelfAt(0)).normalized); var feet = Ground(m + out_ * 1.2f); if ((Flat(feet) - Flat(v.Hearth)).magnitude < (Flat(m) - Flat(v.Hearth)).magnitude) feet = Ground(m - out_ * 1.2f); s.Strand(feet, Yaw(Flat(m - feet))); int k = 0; for (int i = 0; i < Moulds.ShelfPlaces; i++) { bool used = false; foreach (var x in things.All) if (x != null && x.IsMould && (x.transform.position - Moulds.ShelfAt(i)).magnitude < 0.1f) used = true; if (!used) { k = i; break; } } var free = Moulds.ShelfAt(k); s.TestLookAndHold(() => free); return 1;`);
  await gameSeconds(1);
  const ring = await ev('if (!s.LooseAt.HasValue || !s.LoosePuts) return "no aim ring"; float best = 99f; for (int i = 0; i < Moulds.ShelfPlaces; i++) best = UnityEngine.Mathf.Min(best, (s.LooseAt.Value - Moulds.ShelfAt(i)).magnitude); return string.Format(inv, "the aim ring on a shelf place, {0:0.00} m off", best);');
  await ev('s.TestHands(false, false); return 1;');
  await gameSeconds(1.5);
  const back = await ev(`return Where(${heldId});`);
  check(/^Free 0\.0[0-2]\d still$/.test(back) && Number(await ev('return OnShelf();')) === 3, `let go looking at the shelf (${ring}): back on it, ${back} (its state, metres from a shelf place, lying still); ${await ev('return OnShelf();')} on the shelf`);
  await ev(`var m = Shelf(); var dock = new UnityEngine.Vector3(home.dockFrom.x, 0f, home.dockFrom.y); var toSea = Flat(dock - Flat(v.Hearth)).normalized; var feet = Ground(m + toSea * 2.2f); s.Strand(feet, Yaw(Flat(m - feet))); s.TestLook(() => m); return 1;`);
  await gameSeconds(1);
  await picture('3-put-back');
  const list = 'var all = new System.Collections.Generic.List<string>(); foreach (var x in things.All) if (x != null && x.IsMould) all.Add(string.Format(inv, "{0} {1:0.00} {2:0.00} {3:0.00}", x.State, x.transform.position.x, x.transform.position.y, x.transform.position.z)); all.Sort(); return string.Join("; ", all);';
  clearEditorSaves();
  try {
    const before = await ev(list);
    await ev('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().SaveNow(); return 1;');
    await wait(900);
    await ev(`var x = things.Find(${heldId}); x.transform.position += up * 2f; return 1;`);
    await ev('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().LoadNow(); return 1;');
    await wait(3000);
    const loaded = await ev(list);
    check(before === loaded && Number(await ev('return OnShelf();')) === 3, `saved and loaded, the moulds where they were (${await ev('return OnShelf();')} on the shelf):\n       before ${before}\n       after  ${loaded}`);
  } finally {
    clearEditorSaves();
  }
  const { ours, renderGraph } = await editor.gameErrors();
  check(ours.length === 0, `errors in the console: ${ours.length}${ours.length ? ` (${String(ours[0]).slice(0, 160)})` : ''} (the Editor's own render graph errors, B203: ${renderGraph})`);
} catch (e) {
  editor.fail(e);
  ok = false;
} finally {
  await editor.evaluate('if (SkyInScene.Handed.InScene != null) SkyInScene.Handed.InScene.driveSea = true; return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
console.log(ok ? 'mould shelf: as meant' : 'mould shelf: NOT as meant');
process.exit(ok ? 0 : 1);
