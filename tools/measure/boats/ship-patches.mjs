#!/usr/bin/env node
// The ship's patches seen (X15), in the open Editor's Play mode: the ship laid at her pier, the player on her deck looking at its middle; pictures of the deck dry, damp and soaked; a fire lit on the deck and pictured 1, 3 and 10 minutes old at noon and again at night (the hour held, the game 8 times as fast while it burns); a sail alight; then a fire put out a bucket at a time, filmed (--film); and the frames' cost with 500 patches burning (Cost names, the slowest frame in the Editor).
import { execFileSync } from 'node:child_process';
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/boats/ship-patches.mjs <folder> [--only wet,fire,night,sail,buckets,many] [--times 8]';
const args = process.argv.slice(2);
if (!args[0] || args.includes('--help')) { console.log(usage); process.exit(args[0] ? 0 : 1); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const folder = path.resolve(args[0]);
const only = flag('--only', 'wet,fire,night,sail,buckets,many').split(',');
const times = Number(flag('--times', 8));
const inv = 'System.Globalization.CultureInfo.InvariantCulture';
const pre = `var s = Sailor.Mine; var ps = PatchesShown.Instance; var inv = ${inv};`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));
mkdirSync(folder, { recursive: true });

async function shot(name) {
  await editor.frames(12);
  const file = path.join(folder, `${name}.png`);
  await editor.capture(file);
  console.log(`  ${name}: ${await ev('return string.Format(inv, "{0} burning, {1:0.00} h, the world {2:0.0} s", ps.Burning, SkyInScene.Handed.InScene.hour, GameClock.World);')} -> ${file}`);
}

async function stand(lookAt) {
  await ev(`var ship = ps.GetComponent<Boat>(); var mid = ps.DeckMiddle(); var from = ship.transform.TransformPoint(mid + new UnityEngine.Vector3(0f, 0f, 4.5f)); s.Board(ship, from); s.TestMove(UnityEngine.Vector2.zero); var look = ship.transform.TransformPoint(${lookAt}); s.TestLook(() => look); return 1;`);
  await editor.frames(30);
}

async function hour(h) {
  await ev(`SkyInScene.Handed.InScene.SetHour(${h}f); return 1;`);
  await editor.frames(10);
}

async function clear() {
  await ev('PatchPack.Load(ps.Set, null); return 1;');
  await editor.frames(20);
}

async function burnFor(minutes) {
  const w0 = Number(await ev('return GameClock.World.ToString(inv);'));
  await ev(`GameClock.SetMultiplier(${times}f); return 1;`);
  await editor.until(`return GameClock.World >= ${w0 + minutes * 60};`, { seconds: 900, every: 1000, what: `${minutes} minutes of fire` });
  await ev('GameClock.SetMultiplier(1f); return 1;');
}

async function fireSeries(when) {
  await clear();
  await hour(when === 'night' ? 22 : 12);
  await stand('ps.DeckMiddle()');
  console.log(`a fire on the deck's middle at ${when}: ${await ev('return ps.Light(ps.DeckMiddle(), 0.6f) + " lit";')}`);
  let at = 0;
  for (const m of [1, 3, 10]) {
    await burnFor(m - at);
    at = m;
    await shot(`fire-${when}-${m}min`);
  }
}

let done = false;
try {
  await take('ship-patches.mjs');
  await editor.ready();
  if (await editor.playing()) await editor.stopPlay();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Village.Instance != null && Islands.Instance.Ready && OwnRafts.Instance != null' });
  await ev('var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false; OwnRafts.Instance.LayShip(); return 1;');
  await editor.until('return PatchesShown.Instance != null;', { seconds: 30, what: 'the ship laid with her patches' });
  console.log(await ev('return ps.Set.Count + " patches";'));
  await hour(12);
  if (only.includes('wet')) {
    await clear();
    await stand('ps.DeckMiddle()');
    await shot('deck-dry');
    await ev('ps.WetDeck(Wetness.Damp); return 1;');
    await shot('deck-damp');
    await ev('ps.WetDeck(Wetness.Soaked); return 1;');
    await shot('deck-soaked');
  }
  if (only.includes('fire')) await fireSeries('noon');
  if (only.includes('night')) await fireSeries('night');
  if (only.includes('sail')) {
    await clear();
    await hour(16);
    const lit = await ev('int lit = 0; foreach (var skin in ps.Set.Skins) { if (BoatPatches.RoleOf(skin).part != BoatPatches.Part.Sail) continue; int mid = skin.first + skin.Count / 2; lit += ps.Light(ps.Set.PlaceOf(mid), 0.6f); break; } return lit.ToString();');
    await stand('ps.Set.PlaceOf(ps.Set.Skins[0].first) * 0f + new UnityEngine.Vector3(0f, 8f, 0f)');
    await burnFor(1);
    await shot('sail-alight');
    console.log(`  the sail: ${lit} patches lit`);
  }
  if (only.includes('buckets')) {
    await clear();
    await hour(12);
    await stand('ps.DeckMiddle()');
    await ev('ps.Light(ps.DeckMiddle(), 0.9f); return 1;');
    await burnFor(2);
    const frames = path.join(folder, 'buckets');
    mkdirSync(frames, { recursive: true });
    let k = 0;
    for (let b = 0; b < 14; b++) {
      for (let f = 0; f < 4; f++) { await editor.capture(path.join(frames, `${String(k++).padStart(4, '0')}.png`)); await editor.seconds(0.25); }
      const r = await ev('int put = 0; for (int i = 0; i < ps.Set.Count; i++) if (ps.Set.Burning(i)) { put = ps.Douse(ps.Set.PlaceOf(i)); break; } return put + "|" + ps.Burning;');
      console.log(`  bucket ${b + 1}: ${r.split('|')[0]} patches soaked, ${r.split('|')[1]} still burning`);
      if (r.split('|')[1] === '0') break;
    }
    for (let f = 0; f < 8; f++) { await editor.capture(path.join(frames, `${String(k++).padStart(4, '0')}.png`)); await editor.seconds(0.25); }
    const out = path.join(folder, 'fire-put-out-with-buckets.mp4');
    execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '8', '-i', path.join(frames, '%04d.png'), '-vf', 'scale=1280:-2', '-c:v', 'libx264', '-pix_fmt', 'yuv420p', '-crf', '26', out]);
    console.log(`  film: ${out}`);
  }
  if (only.includes('many')) {
    await clear();
    await hour(12);
    await ev('int lit = 0; for (int i = 0; i < ps.Set.Count && lit < 500; i += 3) if (ps.OnDeck(i) && ps.Set.Light(i)) lit++; return lit.ToString();');
    await editor.frames(30);
    const r = await ev('return ps.Burning.ToString();');
    console.log(`many: ${r} patches burning; the costs over 300 frames:`);
    await ev('Cost.Report(); return 1;');
    await editor.frames(300);
    console.log((await ev('return Cost.Report();')).split('\n').filter((l, i) => i < 9 || l.includes('Patches')).join('\n'));
  }
  done = true;
} catch (e) { editor.fail(e); }
finally { await editor.stopPlay().catch(() => { }); }
process.exit(done ? 0 : 1);
