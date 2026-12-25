#!/usr/bin/env node
// Loading while an own raft is lashed to the raft (B429), in the open Editor's Play mode and its own save folder (never the player's): the raft in the open sea off the village; three saves are made, one before the first own raft is laid ("none"), one with it laid alongside and not lashed ("apart"), one with the two lashed by 2 beams ("lashed"); then for each the pair is lashed by 2 beams again, the save loaded, and the load is judged: the raft not held still (kinematic) nor stowed, within 0.5 m of where the save had it as the load ends, and the own raft loose for "none" and "apart", lashed by 2 beams for "lashed".
import { copyFileSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { clearEditorSaves, editorSaves } from '../../lib/machine.mjs';

const usage = `node tools/measure/boats/lash-load.mjs
    a line a case ("ok" or "NOT"), then "lash-load: every case cut loose" or "lash-load: NOT every case"`;
if (process.argv.includes('--help') || process.argv.includes('-h')) { console.log(usage); process.exit(0); }

const Within = 0.5;
const pre = `var inv = System.Globalization.CultureInfo.InvariantCulture; var raft = UnityEngine.GameObject.Find("Log raft").GetComponent<Boat>(); var mate = OwnRafts.Instance.rafts[0]; var menu = UnityEngine.Object.FindFirstObjectByType<PauseMenu>();`;
const r = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));
const gameSeconds = async (n) => { const t = Number(await r('return GameClock.Time;')); await editor.until(`return GameClock.Time >= ${t + n}f;`, { seconds: n * 20 + 120, every: 250, what: `${n} s of play` }); };
const saved = path.join(editorSaves, 'save.json');
const keep = (name) => path.join(editorSaves, `lash-load-${name}.json`);

const alongside = 'raft.Body.linearVelocity = UnityEngine.Vector3.zero; raft.Body.angularVelocity = UnityEngine.Vector3.zero; OwnRafts.Instance.Lay(mate, raft.transform.position + raft.transform.right * (raft.design.beam + 1.2f), raft.transform.rotation); return 1;';
const lash = 'var said = ""; for (int n = raft.Lashing.BeamsTo(mate); n < 2; n++) said += BoatLashing.Lash(raft, mate).said + " "; return raft.Lashing.BeamsTo(mate) + "|" + said;';
const state = 'return string.Format(inv, "{0}|{1}|{2}|{3}|{4:0.000}|{5:0.000}|{6:0.000}", raft.Body.isKinematic, raft.Stowed, mate.LashedTo == raft, raft.Lashing.BeamsTo(mate), raft.transform.position.x, raft.transform.position.y, raft.transform.position.z);';

async function begin() {
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sailor.Mine != null && OwnRafts.Instance != null && Village.Instance != null && Castaway.Instance != null' });
  await r('if (!Castaway.Instance.CanSkip) Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 60, what: 'the skip points open' });
  await r('Castaway.Instance.SkipToVillage(); return 1;');
  await gameSeconds(2);
  await r('raft.Afloat.MakeFast(null, 0f); raft.Sail.set = 0f; var to = raft.transform.position + raft.transform.forward * 60f; Castaway.Instance.Place(raft, to, raft.transform.rotation); return 1;');
  await gameSeconds(2);
}

async function save(name) {
  const at = (await r('menu.SaveNow(); return string.Format(inv, "{0:0.000}|{1:0.000}|{2:0.000}", raft.transform.position.x, raft.transform.position.y, raft.transform.position.z);')).split('|').map(Number);
  await gameSeconds(1);
  copyFileSync(saved, keep(name));
  console.log(`saved "${name}" with the raft at (${at.map((v) => v.toFixed(1)).join(', ')})`);
  return at;
}

async function run() {
  await begin();
  const at = {};
  at.none = await save('none');
  await r(alongside);
  await gameSeconds(1);
  at.apart = await save('apart');
  console.log(`lashed for the save: ${await r(lash)}`);
  await gameSeconds(2);
  at.lashed = await save('lashed');
  let all = true;
  for (const name of ['none', 'apart', 'lashed']) {
    if ((await r('return mate.LashedTo == raft;')) !== 'True') { await r(alongside); await gameSeconds(1); }
    const lashed = (await r(lash)).split('|')[0];
    await gameSeconds(1);
    copyFileSync(keep(name), saved);
    await r('menu.LoadNow(); return 1;');
    let read = '';
    for (const end = Date.now() + 120000; !read; ) {
      read = await r(`if (menu.LoadingSave) return ""; ${state.replace(/^return /, 'return ')}`);
      if (!read && Date.now() > end) throw new Error('the load never ended');
    }
    const [kinematic, stowed, isLashed, beams, x, y, z] = read.split('|');
    const off = Math.hypot(Number(x) - at[name][0], Number(z) - at[name][2]);
    const wantLashed = name === 'lashed';
    const good = kinematic === 'False' && stowed === 'False' && off <= Within && (wantLashed ? isLashed === 'True' && Number(beams) === 2 : isLashed === 'False');
    console.log(`${good ? 'ok  ' : 'NOT '} "${name}" loaded over a pair lashed by ${lashed}: the raft ${kinematic === 'True' ? 'held still' : 'free'}, ${stowed === 'True' ? 'stowed' : 'laid'}, ${off.toFixed(2)} m from its saved place; the own raft ${isLashed === 'True' ? `lashed by ${beams} beams` : 'loose'} (want ${wantLashed ? 'lashed by 2' : 'loose'})`);
    all = all && good;
  }
  console.log(`lash-load: ${all ? 'every case cut loose' : 'NOT every case'}`);
  return all;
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
