#!/usr/bin/env node
// Typing a join code or an address in the menu leaves the game alone (B448, B449), in Play mode in the open Editor, aboard as the Editor starts: a keyboard made by the Input System presses Backspace, 9, 0, M and holds the dot, first with the menu open on the join code's page, then on the Play together page (where the box for a code or an address is), and checks the raft did not go back to where it started, the hour did not move, the wind still follows the weather and the voice is not muted; then with the menu shut and aboard Backspace, 9 and Tab do nothing (#1394: the test helm's keys are off aboard), and at the test helm (F1's, Helm.Aboard(false)) the same keys do each of those (the keyboard reaches the game), and each is put back.
import * as editor from '../../lib/editor.mjs';

const usage = `node tools/measure/play/join-keys.mjs
    a line for each check, then "join keys: as meant" or "join keys: NOT as meant"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const pre = `var menu = UnityEngine.Object.FindFirstObjectByType<PauseMenu>(); var helm = UnityEngine.Object.FindFirstObjectByType<Helm>(); var sky = SkyInScene.Handed.InScene; var inv = System.Globalization.CultureInfo.InvariantCulture;
UnityEngine.InputSystem.Keyboard Keys() { foreach (var d in UnityEngine.InputSystem.InputSystem.devices) if (d.name.StartsWith("JoinKeys")) return (UnityEngine.InputSystem.Keyboard)d; return null; }`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };

async function hold(keys, frames = 3) {
  const held = keys.map((k) => `UnityEngine.InputSystem.Key.${k}`).join(', ');
  const from = Number(await ev(`UnityEngine.InputSystem.InputSystem.QueueStateEvent(Keys(), new UnityEngine.InputSystem.LowLevel.KeyboardState(${held})); return UnityEngine.Time.frameCount;`));
  while (Number(await ev('return UnityEngine.Time.frameCount;')) < from + frames) await wait(15);
  await ev('UnityEngine.InputSystem.InputSystem.QueueStateEvent(Keys(), new UnityEngine.InputSystem.LowLevel.KeyboardState()); return 1;');
  await editor.frames(2);
  await wait(150);
}

const read = async () => {
  const [x, y, z, hour, drive, muted, open] = (await ev('var p = helm.Boat.transform.position; return string.Format(inv, "{0:0.00} {1:0.00} {2:0.00} {3:0.000} {4} {5} {6}", p.x, p.y, p.z, sky.hour, sky.driveSea ? 1 : 0, NetVoice.Instance.Muted ? 1 : 0, PauseMenu.Open ? 1 : 0);')).split(' ').map(Number);
  return { at: [x, y, z], hour, drive: drive === 1, muted: muted === 1, open: open === 1 };
};

const away = 'var b = helm.Boat; var by = new UnityEngine.Vector3(25f, 0f, 0f); b.Body.position += by; b.transform.position += by; return 1;';
const hourMoved = (a, b) => Math.abs(((b.hour - a.hour + 36) % 24) - 12);
const went = (a, b) => Math.hypot(b.at[0] - a.at[0], b.at[2] - a.at[2]);

async function typed(page) {
  await ev(`menu.Show(true); var f = typeof(PauseMenu).GetField("page", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); f.SetValue(menu, System.Enum.Parse(f.FieldType, "${page}")); return 1;`);
  await editor.frames(3);
  await ev(away);
  await editor.frames(3);
  const before = await read();
  check(before.open && (await ev('return menu.PageName;')) === page, `the menu open on its ${page} page`);
  for (const k of ['Backspace', 'Digit9', 'Digit9', 'Digit0', 'M', 'Digit7', 'Backspace']) await hold([k]);
  await hold(['Period'], 20);
  await hold(['Comma'], 20);
  const after = await read();
  check(went(before, after) < 1, `${page}: the raft stayed where it was (${went(before, after).toFixed(2)} m), not sent back to its start`);
  check(hourMoved(before, after) < 0.05, `${page}: the hour did not move (${before.hour.toFixed(3)} to ${after.hour.toFixed(3)})`);
  check(after.drive, `${page}: the wind still follows the weather (driveSea ${after.drive})`);
  check(!after.muted, `${page}: the voice is not muted (${after.muted ? 'muted' : 'on'})`);
  await ev('menu.Show(false); return 1;');
  await editor.frames(3);
}

try {
  await editor.ready();
  await editor.stopPlay().catch(() => { });
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null && Sailor.Mine != null && Islands.Instance != null && Islands.Instance.Ready' });
  await editor.command('console clear');
  await ev('var k = UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Keyboard>("JoinKeys"); k.MakeCurrent(); if (NetVoice.Instance == null) menu.gameObject.AddComponent<NetVoice>(); sky.driveSea = true; return 1;');
  await editor.frames(3);
  check(editor.yes(await ev('return UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.name.StartsWith("JoinKeys") && helm != null && helm.Boat != null && NetVoice.Instance != null;')), 'a keyboard made by the Input System is the current one, the helm has its boat, the voice is there');

  await typed('Code');
  await typed('Together');

  await ev(away);
  await editor.frames(3);
  let before = await read();
  for (const k of ['Backspace', 'Digit9', 'Digit9', 'Tab']) await hold([k]);
  let after = await read();
  check(went(before, after) < 1, `menu shut, aboard: Backspace leaves the raft where it is (${went(before, after).toFixed(2)} m; #1394, the test helm's keys are off aboard)`);
  check(hourMoved(before, after) < 0.05, `menu shut, aboard: 9 leaves the hour (${before.hour.toFixed(3)} to ${after.hour.toFixed(3)})`);
  check(editor.yes(await ev('return Sailor.Mine.boat == helm.Boat;')), 'menu shut, aboard: Tab leaves the player on the raft');

  await ev('helm.Aboard(false); return 1;');
  await editor.frames(3);
  before = await read();
  await hold(['Backspace']);
  after = await read();
  check(went(before, after) > 10, `menu shut: Backspace sends the raft back to its start (${went(before, after).toFixed(1)} m)`);
  before = after;
  await hold(['Digit9']);
  after = await read();
  check(hourMoved(before, after) > 0.4, `menu shut: 9 turns the hour back (${before.hour.toFixed(3)} to ${after.hour.toFixed(3)})`);
  await hold(['Digit0']);
  await hold(['Period'], 20);
  after = await read();
  check(!after.drive, `menu shut: holding the dot takes the wind from the weather (driveSea ${after.drive})`);
  await hold(['Backslash']);
  await hold(['M']);
  after = await read();
  check(after.muted, `menu shut: M mutes (${after.muted ? 'muted' : 'on'})`);
  await hold(['M']);
  after = await read();
  check(after.drive && !after.muted, `put back: the wind follows the weather (${after.drive}), the voice on (${!after.muted})`);
  await ev('helm.Aboard(true); return 1;');

  const { ours } = await editor.gameErrors();
  check(ours.length === 0, `errors in the console: ${ours.length}${ours.length ? ` (${String(ours[0]).slice(0, 160)})` : ''}`);
} catch (e) {
  editor.fail(e);
  ok = false;
} finally {
  await editor.evaluate(`${pre} var k = Keys(); if (k != null) UnityEngine.InputSystem.InputSystem.RemoveDevice(k); return 1;`).catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
console.log(ok ? 'join keys: as meant' : 'join keys: NOT as meant');
process.exit(ok ? 0 : 1);
