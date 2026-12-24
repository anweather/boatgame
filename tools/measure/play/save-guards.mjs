#!/usr/bin/env node
// The save kept safe (B445, B446, B447): in a build, in a save folder of its own (never the player's), a first game quit by the menu with no save yet writes one; a game started with a save continues it by itself (a "SAVE continued on launch" line) and its Quit writes the save again; a new game started over a save (-new-game, as a tool or "New game" starts one) and quit by the menu leaves the save as it was, byte for byte; the city of bone's own scene (-city) quit by the menu leaves it as it was. Then in the open Editor's Play mode (the Editor's own save folder): a save made, a load begun and Save pressed while it loads: the save as it was, and the menu says it is still loading.
import { existsSync, readFileSync, statSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { runGame, freshFolder, toolSaves, clearEditorSaves, editorSaves, oldGame, playing } from '../../lib/machine.mjs';

const usage = `node tools/measure/play/save-guards.mjs [--no-editor | --no-build]
    a line a check ("ok" or "NOT"), then "save guards: as meant" or "save guards: NOT as meant"
    --no-editor: the build's cases only (close the Editor first, to spare the memory)
    --no-build: the Editor's case only`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };
const folder = freshFolder(path.join(toolSaves, 'save-guards'));
const save = path.join(folder, 'save.json');
const read = () => (existsSync(save) ? readFileSync(save) : null);
const same = (a, b) => a !== null && b !== null && Buffer.compare(a, b) === 0;

async function run(name, more, seconds) {
  const log = path.join(folder, `${name}.log`);
  const code = await runGame(playing(oldGame, [...more, '-quit-by-menu', String(seconds), '-save-folder', folder, '-logFile', log]), { timeoutSeconds: seconds + 240 });
  const text = existsSync(log) ? readFileSync(log, 'utf8') : '';
  return { code, text, quit: /QUIT BY MENU/.test(text), continued: /SAVE continued on launch/.test(text), loaded: /SAVE loaded/.test(text) };
}

if (!args.includes('--no-build')) try {
  let r = await run('first', ['-aboard'], 25);
  const first = read();
  check(r.quit && first !== null, `a first game quit by the menu with no save yet writes one (${first ? first.length : 0} bytes)`);

  r = await run('new-game', ['-aboard', '-new-game'], 25);
  const afterNew = read();
  check(r.quit && !r.continued && same(first, afterNew), `a new game started over the save and quit by the menu: not continued, the save ${same(first, afterNew) ? 'as it was, byte for byte' : 'WRITTEN OVER'}`);

  r = await run('city', ['-city', '-continue'], 40);
  const afterCity = read();
  check(r.quit && !r.loaded && same(first, afterCity), `the city of bone's own scene quit by the menu: nothing loaded, the save ${same(first, afterCity) ? 'as it was, byte for byte' : 'WRITTEN OVER'}`);

  const t0 = statSync(save).mtimeMs;
  r = await run('continue', ['-aboard', '-continue'], 60);
  const afterContinue = read();
  check(r.quit && r.continued && r.loaded, `a game started with a save continues it by itself (continued ${r.continued}, loaded ${r.loaded})`);
  check(statSync(save).mtimeMs > t0 && afterContinue !== null, 'and its Quit writes the save again');
} catch (e) {
  console.log(`NOT the build's cases: ${e.message ?? e}`);
  ok = false;
}

if (!args.includes('--no-editor')) {
  const pre = 'var menu = UnityEngine.Object.FindFirstObjectByType<PauseMenu>();';
  const ev = async (c) => editor.text(await editor.evaluate(`${pre} ${c}`));
  const edSave = path.join(editorSaves, 'save.json');
  try {
    clearEditorSaves();
    await editor.ready();
    await editor.stopPlay().catch(() => { });
    await editor.openScene();
    await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sailor.Mine != null && Islands.Instance != null && Islands.Instance.Ready' });
    await ev('menu.SaveNow(); return 1;');
    await editor.frames(5);
    const before = existsSync(edSave) ? readFileSync(edSave) : null;
    check(before !== null, `a save made in the Editor (${before ? before.length : 0} bytes)`);
    const said = await ev('menu.LoadNow(); bool was = menu.LoadingSave; menu.SaveNow(); return was + "|" + menu.Said;');
    await editor.frames(5);
    const after = existsSync(edSave) ? readFileSync(edSave) : null;
    const [was, line] = said.split('|');
    check(was === 'True' && same(before, after), `Save pressed while the load is under way (loading ${was}): the save ${same(before, after) ? 'as it was, byte for byte' : 'WRITTEN OVER'}`);
    check(line === 'Not saved: your game is still loading.', `the menu says "${line}"`);
    await editor.until('return !UnityEngine.Object.FindFirstObjectByType<PauseMenu>().LoadingSave;', { seconds: 120, what: 'the load done' });
    const { ours } = await editor.gameErrors();
    check(ours.length === 0, `errors of ours in the console: ${ours.length}${ours.length ? ` (${String(ours[0]).slice(0, 200)})` : ''}`);
  } catch (e) {
    editor.fail(e);
    ok = false;
  } finally {
    await editor.stopPlay().catch(() => { });
    await editor.autoTick(false).catch(() => { });
    clearEditorSaves();
  }
}
console.log(`save guards: ${ok ? 'as meant' : 'NOT as meant'}`);
process.exit(ok ? 0 : 1);
