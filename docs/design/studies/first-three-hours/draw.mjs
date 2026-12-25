// Draws the storyboard of the first three hours (storyboard.mjs): `node docs/design/studies/first-three-hours/draw.mjs <folder> [--only 1,12] [--part 0/2] [--size 1280x720] [--first-day-waits] [--hours hours.json (each picture's hour, by its number)] [--dark-nights] [--night-at-sea (all of docs/design/studies/a-night-at-sea: the eye used to the dark, the lamp on the pole from the first evening on, home's great lamp over the sea)] [--first-lamp (the camp's lamp, carried from the first evening on: -first-lamp; the friend looks ahead, and 21 stands in the wood by a resin tree, a torch in hand)]`, each picture by its bench at the voyage's own second, place and hour, under the seed's own sky; the village's light is measured from that sky.
import { execFileSync } from 'node:child_process';
import { mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { tools } from '../../../../tools/sky-bench/bench.mjs';
import { skyOf } from '../../../../tools/ashore-bench/bench.mjs';
import { skyAndLand } from '../../../../tools/ashore-bench/lib.mjs';
import { story, waiting } from './storyboard.mjs';

process.env.BENCH_AS_PLAYED = '1';
const atSea = process.argv.includes('--night-at-sea'), nights = process.argv.includes('--dark-nights') || atSea ? ['--dark-nights', 1] : [];
if (atSea) process.env.BENCH_NIGHT_EYE = '1';
const stars = process.argv.includes('--many-stars') || atSea ? ['--many-stars'] : [], firstLamp = process.argv.includes('--first-lamp'), LampFrom = firstLamp ? 0 : 17, homesLamp = { at: [122, 305], high: 25.5, kind: 'fire' }, night = (hour) => hour > 17.6 || hour < 6.4;
const inTheWood = '1.5:200.5:1.65>-6:184:2.8', looksAhead = { dye: 1, hips: [0.62, 0.36, 0.68], yaw: 8, lean: 9, left: [0.42, 0.5, 1.02], right: [0.8, 0.44, 1.05], footLeft: [0.46, 0.03, 1.18], footRight: [0.8, 0.03, 1.16], headYaw: -16 };
const ownHands = { own: true, dye: 0, hips: [0.36, 0.36, -1.62], yaw: 0, lean: 8, left: [0.03, 0.5, -1.25], right: [0.5, 0.55, -1.1], footLeft: [0.2, 0.02, -1.0], footRight: [0.52, 0.02, -0.98] };
const root = resolve(dirname(fileURLToPath(import.meta.url)), '../../../..'), Side = 1280;
const shown = (v) => Math.max(0, Math.min(1, v <= 0.0031308 ? 12.92 * v : 1.055 * v ** (1 / 2.4) - 0.055));
const bench = (which, args, env = {}) => execFileSync(process.execPath, [join(root, `tools/${which}/bench.mjs`), ...args.map(String)], { cwd: root, encoding: 'utf8', maxBuffer: 1 << 26, env: { ...process.env, ...env } });

function meanOf(pixels, face, from, to) {
  const sum = [0, 0, 0];
  let many = 0;
  for (let y = from; y < to; y += 8) for (let x = 0; x < Side; x += 8) {
    const i = (y * Side * 5 + face * Side + x) * 4;
    for (const c of [0, 1, 2]) sum[c] += pixels[i + c];
    many++;
  }
  return sum.map((v) => v / many);
}

export function villageLight(s) {
  const sky = skyOf(tools(), { seed: 1, world: String(s.world), spot: s.at.join(','), hour: String(s.hour), weather: '', looks: skyAndLand('all') });
  const pixels = new Float32Array(new Uint8Array(readFileSync(sky.file)).buffer), around = (from, to) => [0, 1, 2, 3].map((f) => meanOf(pixels, f, from, to)).reduce((a, b) => a.map((v, i) => v + b[i] / 4), [0, 0, 0]);
  const top = meanOf(pixels, 4, 0, Side), middle = around(100, 400), high = top.map((v, i) => (v + middle[i]) / 2), low = around(560, 636), side = around(200, 636), lit = sky.sunLight.map((v, i) => Math.min(v, sky.landSun[i])), strength = Math.max(...lit, 1e-4), [x, y, z] = sky.sun;
  const text = (c) => c.map((v) => shown(v).toFixed(3)).join(','), dark = Math.max(...high) < 0.05, burn = dark || s.hour > 17.6 || s.hour < 6.4;
  return {
    sun: `${((Math.asin(y) * 180) / Math.PI).toFixed(1)},${(((Math.atan2(x, z) * 180) / Math.PI + 360) % 360).toFixed(1)}`, 'sun-strength': strength.toFixed(4), 'sun-colour': text(lit.map((v) => v / strength)),
    high: text(high), low: text(low), sky: text(high), side: text(side), ground: text(side.map((v, i) => 0.3 * v + 0.05 * lit[i])), haze: s.thick ? `${s.thick},3` : '4200', shade: 0.5,
    lit: dark ? 2 : burn ? 0.5 : 0.25, ...(burn ? { lamps: dark ? 16 : 5 } : {}), ...(dark ? { stars: '1,0' } : {}), sea: dark ? '0.03,0.06,0.09,0.01,0.02,0.04,3.4' : '0.30,0.78,0.72,0.03,0.24,0.36,3.4',
  };
}

function drawCay(s, out, size) {
  const [along, inland, up, face, pitch, fov] = s.stood, stage = firstLamp ? `${s.stage}+${s.stage === 'afloat' ? 'raft' : night(s.hour) ? 'frame' : 'stick'}` : s.stage;
  return bench('sea-bench', ['draw', '--beach', 'cay', '--along', along, '--inland', inland, '--up', up, '--face', face, '--pitch', pitch, '--fov', fov, '--stage', stage, '--world', s.world, '--hour', s.hour, '--breeze', 1, '--wind-to', 215, '--set', '_BeachLook=1', '--foam-seconds', 6, ...nights, ...stars, ...(atSea && night(s.hour) ? ['--lights', JSON.stringify([homesLamp])] : []), '--size', size, '--out', out]);
}

function drawRaft(s, out, size, folder) {
  const turn = ((s.look.bearing - s.heading) * Math.PI) / 180, far = 5, at = [s.eye[0] + far * Math.sin(turn), s.eye[1] + far * Math.tan((s.look.pitch * Math.PI) / 180), s.eye[2] + far * Math.cos(turn)];
  const file = join(folder, `${s.name}.craft.json`);
  const lamp = atSea && s.minute > LampFrom && night(s.hour), helm = !s.look.aft && !s.look.fore;
  writeFileSync(file, JSON.stringify({ boat: 'raft', heading: s.heading, speed: s.speed ?? 2.8, hour: String(s.hour), world: String(s.world), weather: '', fov: s.fov ?? 70, eye: s.eye, at, people: lamp && helm ? [...(firstLamp ? [looksAhead] : s.people), ownHands] : s.people, ...(atSea && night(s.hour) && { lights: [homesLamp] }), ...(lamp && { lamp: 1, swing: [7, -4] }), raft: { ...(lamp && { lamp: 1 }), steps: s.steps, days: Math.max(1, Math.round(s.world / 1200)), boom: s.look.aft ? 60 : 74, fill: 0.75, tuck: 1.7, mark: 0 }, more: { spray: '1' } }));
  const met = s.met ? ['--crossing', s.met, '--crossing-bearing', s.look.bearing - 12, '--crossing-metres', s.metres] : [];
  return bench('sea-bench', ['draw', '--craft', file, '--x', s.at[0], '--z', s.at[1], '--world', s.world, '--hour', s.hour, '--size', size, '--foam-seconds', 8, ...nights, ...stars, ...(s.isles ? ['--isles', s.isles] : []), ...met, ...(s.breeze ? ['--breeze', 1, '--wind-to', 215] : []), ...(s.gust === undefined ? [] : ['--gust', s.gust]), '--out', out]);
}

function drawVillage(s, out, size, folder) {
  const measured = villageLight(s), light = Object.entries(measured).flatMap(([k, v]) => [`--${k}`, v]), leaning = Math.min(5, Math.max(1, 0.8 / Math.sin((Math.max(5, Number(measured.sun.split(',')[0])) * Math.PI) / 180))).toFixed(2);
  const said = bench('kit-bench', ['scene', 'home-village', s.name, folder, '--eye', s.eye.join(','), '--at', s.look.join(','), '--fov', s.fov, '--reach', 300, '--size', size, '--hour', s.hour, '--bias', leaning, ...light, ...(s.trade ? ['--trade', s.trade] : [])], { BENCH_PEOPLE: 'unity/Assets/Boat/People/Whole' });
  execFileSync('cp', [join(folder, `home-village-${s.name}-given.png`), out]);
  return said;
}

function drawAshore(s, out, size, folder) {
  const said = bench('ashore-bench', ['draw', 1, s.isle, folder, '--name', s.name, '--eyes', firstLamp && s.name === 'resin-by-night' ? inTheWood : s.eyes, '--plants', '--weather', '', '--world', s.world, '--spot', s.at.join(','), '--hour', s.hour, '--size', size, '--fov', s.fov ?? 66, ...(atSea && night(s.hour) && (s.name === 'the-view-by-night' || firstLamp && s.name === 'resin-by-night') ? ['--torch', '0.45,-0.05,0.75'] : [])]);
  execFileSync('cp', [/ashore-bench: (\S+\.png)/.exec(said)[1], out]);
  return said;
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const args = process.argv.slice(2), value = (n, otherwise) => (args.includes(`--${n}`) ? args[args.indexOf(`--${n}`) + 1] : otherwise);
  const folder = resolve(args[0]), only = value('only')?.split(',').map(Number), [part, parts] = value('part', '0/1').split('/').map(Number), size = value('size', '1280x720'), hours = value('hours') ? JSON.parse(readFileSync(resolve(value('hours')), 'utf8')) : {};
  mkdirSync(folder, { recursive: true });
  let failed = 0;
  for (const s of story.map((v) => (args.includes('--first-day-waits') ? waiting(v) : v)).map((v) => ({ ...v, hour: hours[v.n] ?? v.hour })).filter((v) => !only || only.includes(v.n)).filter((_, i) => i % parts === part)) {
    const began = Date.now(), stem = `${String(s.n).padStart(2, '0')}-${s.name}`, png = join(folder, `${stem}.png`);
    try {
      ({ cay: drawCay, raft: drawRaft, village: drawVillage, ashore: drawAshore })[s.bench](s, png, size, folder);
      execFileSync('python3', ['-c', 'import sys; from PIL import Image; Image.open(sys.argv[1]).convert("RGB").save(sys.argv[2], quality=90, optimize=True)', png, join(folder, `${stem}.jpg`)]);
      console.log(`${stem}: ${((Date.now() - began) / 1000).toFixed(0)} s`);
    } catch (e) {
      failed++;
      console.log(`${stem} failed: ${String(e.stderr ?? e.message).slice(-600)}`);
    }
  }
  process.exit(failed ? 1 : 0);
}
