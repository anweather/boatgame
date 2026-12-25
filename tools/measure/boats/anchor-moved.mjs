#!/usr/bin/env node
// A boat moved with her sea anchor streamed (B328): Play mode in the open Editor; before each case every boat afloat with a cone has it streamed to its whole line off her bow, then the case moves boats ("A ship by the dock" with the ship 200 m off it, each of the Debug page's places, a save loaded after the ship was moved 150 m), then each moved boat cast off if tied (the moment she is cast off) and for 10 s of play the largest pull on the line of each boat the case moved more than 20 m, and how far her cone lies past its line's length (stretch allowed); after each case every cone is taken in and a ship left cast off is laid alongside her pier again, so no case begins with a boat left adrift on her cone by the one before. Through the whole run every boat afloat is held to BoatSane each frame (B332: a number, inside the world, no faster than 60 m/s): an "every boat sane" line. Exit 1 if a moved boat's line pulls, her cone lies past its line, or a boat is not sane.
import * as editor from '../../lib/editor.mjs';
import { clearEditorSaves } from '../../lib/machine.mjs';

const usage = `node tools/measure/boats/anchor-moved.mjs
    a line a case: "<case>: moved <boats>; the largest pull on a moved boat's line N kN; a cone past its line by M m"
    then "the largest pull on a moved boat's line in 10 s: N kN; a cone past its line by at most M m; PASS|FAIL (what failed: each case's pull or cone, or the boats not sane)"`;
if (process.argv.includes('--help') || process.argv.includes('-h')) { console.log(usage); process.exit(0); }

const Past = 1;
const r = async (code) => editor.text(await editor.evaluate(code));
const gameSeconds = async (n) => { const t = Number(await r('return GameClock.Time;')); await editor.until(`return GameClock.Time >= ${t + n}f;`, { seconds: n * 20 + 120, every: 250, what: `${n} s of play` }); };
const boats = 'var inv = System.Globalization.CultureInfo.InvariantCulture; var all = new System.Collections.Generic.List<Boat>(); foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.InstanceID)) if (b.Step != null && !b.remote && b.design.seaAnchorArea > 0f) all.Add(b);';

const stream = `${boats} var sea = SeaInScene.Handed.InScene; var was = new System.Collections.Generic.Dictionary<Boat, UnityEngine.Vector3>();
foreach (var b in all) { was[b] = b.transform.position; if (b.Stowed) continue; var a = b.SeaAnchor; var stem = b.transform.TransformPoint(a.stem); var f = b.transform.forward; f.y = 0f; f = f.sqrMagnitude > 1e-4f ? f.normalized : UnityEngine.Vector3.forward; var cone = stem + f * a.line * 0.9f; cone.y = sea.HeightAt(cone) - SeaAnchor.Hang; b.Step.ConeOnLine = true; a.Restore(cone, a.line); }
System.AppDomain.CurrentDomain.SetData("b328.was", was); return all.Count.ToString();`;

const watch = `${boats} var was = (System.Collections.Generic.Dictionary<Boat, UnityEngine.Vector3>)System.AppDomain.CurrentDomain.GetData("b328.was"); var moved = new System.Collections.Generic.List<Boat>();
foreach (var b in all) if (was.TryGetValue(b, out var p) && !b.Stowed && (b.transform.position - p).magnitude > 20f) moved.Add(b);
var most = new float[2]; System.AppDomain.CurrentDomain.SetData("b328.most", most); System.AppDomain.CurrentDomain.SetData("b328.moved", moved);
UnityEngine.Events.UnityAction hook = () => { foreach (var b in all) { if (b == null || b.Stowed || !b.Gear.ConeOnLine || b.SeaAnchor.Out <= 0f) continue; var a = b.SeaAnchor; float far = (a.Cone - b.transform.TransformPoint(a.stem)).magnitude; if (!moved.Contains(b)) continue; most[1] = UnityEngine.Mathf.Max(most[1], far - a.Out * (1f + a.stretch * 4f)); most[0] = UnityEngine.Mathf.Max(most[0], float.IsNaN(a.Pull) ? float.MaxValue : a.Pull); } };
System.AppDomain.CurrentDomain.SetData("b328.hook", hook); UnityEngine.Application.onBeforeRender += hook;
foreach (var b in moved) if (b.Afloat.Resting || b.Afloat.TiedTo != null) { b.Afloat.HeldBy = null; b.Afloat.ShowTie(null, 0f); b.Afloat.Stir(); }
var names = new System.Collections.Generic.List<string>(); foreach (var b in moved) names.Add(b.name); return names.Count > 0 ? string.Join(", ", names) : "none";`;

const unhook = 'var h = (UnityEngine.Events.UnityAction)System.AppDomain.CurrentDomain.GetData("b328.hook"); if (h != null) UnityEngine.Application.onBeforeRender -= h; System.AppDomain.CurrentDomain.SetData("b328.hook", null); return 1;';
const read = 'var m = (float[])System.AppDomain.CurrentDomain.GetData("b328.most"); var inv = System.Globalization.CultureInfo.InvariantCulture; return (m[0] / 1000f).ToString("0.0", inv) + "|" + UnityEngine.Mathf.Max(0f, m[1]).ToString("0.00", inv);';

const sane = `var seen = new System.Collections.Generic.List<string>(); var most = new float[2]; System.AppDomain.CurrentDomain.SetData("b332.seen", seen); System.AppDomain.CurrentDomain.SetData("b332.most", most);
UnityEngine.Events.UnityAction hook = () => { foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) { if (b.Stowed || b.Body == null) continue; most[0]++; var why = BoatSane.Why(b.transform.position, b.Body.linearVelocity, b.Body.angularVelocity); if (why != null && seen.Count < 20) seen.Add(b.name + " " + why + " at " + b.transform.position.ToString("0") + " going " + b.Body.linearVelocity.magnitude.ToString("0.0") + " m/s, clock " + GameClock.Time.ToString("0.0")); if (!float.IsNaN(b.Body.linearVelocity.magnitude)) most[1] = UnityEngine.Mathf.Max(most[1], b.Body.linearVelocity.magnitude); } };
System.AppDomain.CurrentDomain.SetData("b332.sane", hook); UnityEngine.Application.onBeforeRender += hook; return 1;`;
const saneSaid = 'var h = (UnityEngine.Events.UnityAction)System.AppDomain.CurrentDomain.GetData("b332.sane"); if (h != null) UnityEngine.Application.onBeforeRender -= h; var seen = (System.Collections.Generic.List<string>)System.AppDomain.CurrentDomain.GetData("b332.seen"); var most = (float[])System.AppDomain.CurrentDomain.GetData("b332.most"); return string.Format(System.Globalization.CultureInfo.InvariantCulture, "every boat sane: {0} boat frames watched, the fastest {1:0.0} m/s, {2} not sane{3}", most[0], most[1], seen.Count, seen.Count > 0 ? " (" + string.Join("; ", seen) + ")" : "");';

const cases = [
  ['"A ship by the dock"', 'OwnRafts.Instance.ShipForMe();'],
  ['"Jump to the village"', 'Castaway.Instance.SkipToVillage();'],
  ['"Jump to the forest island"', 'Castaway.Instance.SkipToForest();'],
  ['"Jump to the open sea"', 'Castaway.Instance.SkipToOpenSea();'],
  ['"Jump to a storm"', 'Castaway.Instance.SkipToStorm();'],
  ['"Jump to the flax"', 'Castaway.Instance.SkipToFlax();'],
  ['"Jump to a glass sea"', 'Castaway.Instance.SkipToGlass();'],
  ['"Jump to the crossing"', 'Castaway.Instance.SkipToCrossing();'],
  ['"A ship by the dock" again', 'OwnRafts.Instance.ShipForMe();'],
];

let pull = 0, past = 0, failed = false;
const why = [];
async function one(name, act, before) {
  if (before) await before();
  await r(stream);
  await r(`${act} return 1;`);
  await editor.frames(3);
  const moved = await r(watch);
  await gameSeconds(10);
  const [p, x] = (await r(read)).split('|').map(Number);
  await r(unhook);
  await r(`${boats} foreach (var b in all) b.Gear.TakeInAnchors(); var ship = OwnRafts.Instance.ship; if (ship != null && !ship.Stowed && ship.Afloat.TiedTo == null) OwnRafts.Instance.LayShip(); return 1;`);
  pull = Math.max(pull, p);
  past = Math.max(past, x);
  const bad = (moved !== 'none' && p > 0) || x > Past;
  if (bad) { failed = true; why.push(`${name}: ${p > 0 ? `pulled ${p.toFixed(1)} kN` : ''}${p > 0 && x > Past ? ', ' : ''}${x > Past ? `the cone ${x.toFixed(2)} m past its line` : ''}`); }
  console.log(`${name}: moved ${moved}; the largest pull on a moved boat's line ${p.toFixed(1)} kN; a cone past its line by ${x.toFixed(2)} m${bad ? ' FAIL' : ''}`);
}

try {
  clearEditorSaves();
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && Castaway.Instance != null && OwnRafts.Instance != null' });
  await r('if (!Castaway.Instance.CanSkip) Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 60, what: 'the skip points open' });
  await r('Castaway.Instance.SkipToRaft(); var c = CanoeYard.Instance != null ? CanoeYard.Instance.LaunchNow() : null; return 1;');
  await r(sane);
  await gameSeconds(2);
  const shipOff = async () => {
    await r('OwnRafts.Instance.ShipForMe(); return 1;');
    await gameSeconds(1);
    await r('var ship = OwnRafts.Instance.ship; ship.Afloat.HeldBy = null; ship.Afloat.ShowTie(null, 0f); var to = ship.transform.position + ship.transform.right * 200f; Castaway.Instance.Place(ship, to, ship.transform.rotation); ship.Afloat.Stir(); Castaway.Instance.SkipToRaft(); return 1;');
    await gameSeconds(1);
  };
  for (const [name, act] of cases) await one(name, act, name.startsWith('"A ship') ? shipOff : null);
  await one('a save loaded, the ship moved 150 m after it', 'UnityEngine.Object.FindFirstObjectByType<PauseMenu>().LoadNow();', async () => {
    await r('OwnRafts.Instance.ShipForMe(); return 1;');
    await gameSeconds(2);
    await r('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().SaveNow(); return 1;');
    await gameSeconds(1);
    await r('var ship = OwnRafts.Instance.ship; ship.Afloat.HeldBy = null; ship.Afloat.ShowTie(null, 0f); var to = ship.transform.position + ship.transform.right * 150f; Castaway.Instance.Place(ship, to, ship.transform.rotation); ship.Afloat.Stir(); return 1;');
    await gameSeconds(1);
  });
  const saneLine = await r(saneSaid);
  const notSane = saneLine.match(/, (\d+) not sane/);
  if (!notSane || notSane[1] !== '0') { failed = true; why.push(`not sane: ${notSane ? `${notSane[1]} boat frames` : 'no count'} (the sane guard's check)`); }
  console.log(saneLine);
  console.log(`the largest pull on a moved boat's line in 10 s: ${pull.toFixed(1)} kN; a cone past its line by at most ${past.toFixed(2)} m; ${failed ? `FAIL (${why.join('; ')})` : 'PASS'}`);
  const { ours } = await editor.gameErrors();
  console.log(`errors of ours in the console: ${ours.length}${ours.length ? ` (${String(ours[0]).slice(0, 200)})` : ''}`);
} catch (e) { editor.fail(e); }
finally {
  await editor.evaluate(unhook).catch(() => { });
  await editor.stopPlay().catch(() => { });
  clearEditorSaves();
}
process.exit(failed ? 1 : 0);
