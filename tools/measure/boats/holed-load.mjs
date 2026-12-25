#!/usr/bin/env node
// A holed ship saved and loaded (B430, B431), in the open Editor's Play mode and its own save folder (never the player's): the ship laid by the dock (OwnRafts.LayShip), her hull holed as a strike on the reef holes it (Bilge.holed raised by Bilge.HoledBy of a 3 m/s strike), saved, her hole mended and her bilge emptied, then the save loaded: her holed again as it was saved (within 0.01 L/s), and the water in her as saved.
import * as editor from '../../lib/editor.mjs';
import { clearEditorSaves } from '../../lib/machine.mjs';

const usage = `node tools/measure/boats/holed-load.mjs
    a line a check ("ok" or "NOT"), then "holed-load: kept" or "holed-load: NOT kept"`;
if (process.argv.includes('--help') || process.argv.includes('-h')) { console.log(usage); process.exit(0); }

const pre = 'var inv = System.Globalization.CultureInfo.InvariantCulture; var menu = UnityEngine.Object.FindFirstObjectByType<PauseMenu>(); var ship = OwnRafts.Instance.ship;';
const r = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));
const gameSeconds = async (n) => { const t = Number(await r('return GameClock.Time;')); await editor.until(`return GameClock.Time >= ${t + n}f;`, { seconds: n * 20 + 120, every: 250, what: `${n} s of play` }); };
const bilge = async () => (await r('return string.Format(inv, "{0:0.000}|{1:0.000}|{2:0.000}", ship.Bilge.holed, ship.Bilge.burnt, ship.Bilge.Water);')).split('|').map(Number);

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };

try {
  clearEditorSaves();
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sailor.Mine != null && OwnRafts.Instance != null && Village.Instance != null' });
  await r('OwnRafts.Instance.LayShip(); return 1;');
  await gameSeconds(2);
  check(editor.yes(await r('return ship != null && !ship.Stowed && ship.Bilge != null && ship.Bilge.Hold > 0f;')), 'the ship laid by the dock, her hull holding water');
  await r('ship.Bilge.holed += Bilge.HoledBy(3f); ship.Bilge.Pour(0.4f); return 1;');
  await gameSeconds(1);
  const [holed, , water] = await bilge();
  console.log(`     struck as at 3 m/s: holed ${holed.toFixed(2)} L/s, ${water.toFixed(3)} m3 in her`);
  check(holed > 0.5, `her hull holed (${holed.toFixed(2)} L/s)`);
  await r('menu.SaveNow(); return 1;');
  await gameSeconds(1);
  const saved = await bilge();
  await r('ship.Bilge.Empty(); return 1;');
  await gameSeconds(1);
  const [mended] = await bilge();
  console.log(`     saved at holed ${saved[0].toFixed(2)} L/s, ${saved[2].toFixed(3)} m3; then mended by hand: holed ${mended.toFixed(2)}`);
  await r('menu.LoadNow(); return 1;');
  await gameSeconds(4);
  const after = await bilge();
  check(Math.abs(after[0] - saved[0]) < 0.01, `loaded: holed ${after[0].toFixed(2)} L/s, as saved (${saved[0].toFixed(2)})`);
  check(after[2] > 0.2, `loaded: ${after[2].toFixed(3)} m3 in her, the saved water and what came in since`);
  const { ours } = await editor.gameErrors();
  check(ours.length === 0, `errors of ours in the console: ${ours.length}${ours.length ? ` (${String(ours[0]).slice(0, 200)})` : ''}`);
} catch (e) { editor.fail(e); ok = false; }
finally {
  await editor.stopPlay().catch(() => { });
  clearEditorSaves();
}
console.log(`holed-load: ${ok ? 'kept' : 'NOT kept'}`);
process.exit(ok ? 0 : 1);
