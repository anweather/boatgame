// A film from a raft's deck, drawn without Unity by the sea bench's own passes: the sky at keys along a day (each a whole sky of the sky bench: clouds kept over many frames, probe, haze, shadows) laid one into the next, and the sea, its waves and the raft drawn anew each frame at its own moment. `node film.mjs <plan.json> <folder> keys|frames <part> <parts>`: plan { width, height, seed, x, z, yaw, pitch, fov, weather, looks, more, sets, cloudFrames, keys: [{ world, hour }], frames: [{ world, key }] }, key a number between two of the keys.
import { existsSync, mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { join, resolve } from 'node:path';
import { behindOf, compiled, spvOf } from './bench.mjs';
import { drawn, seasMade } from './moments.mjs';
import { inputs as skyInputs, tools } from '../sky-bench/bench.mjs';
import { linearToRgb, png } from '../sky-bench/lib.mjs';

const [planFile, folderAsked, what, part = '0', parts = '1'] = process.argv.slice(2);
const plan = JSON.parse(readFileSync(planFile, 'utf8')), folder = resolve(folderAsked), t = tools();
const mine = (list) => list.map((v, i) => ({ ...v, i })).filter((v) => v.i % Number(parts) === Number(part));
const skyWeather = plan.weather.split(',').filter((p) => p && !/^(wind|loose)=/.test(p)).join(',');
const skyOf = (k) => skyInputs(t, { seed: plan.seed, world: k.world.toFixed(2), hour: k.hour.toFixed(4), x: plan.x, z: plan.z, eye: '1.7', weather: skyWeather, looks: plan.looks, month: plan.month ?? '' });

const seaMany = (jobs, tag) => seasMade(t, plan, jobs, join(folder, `many-${tag}.txt`));

mkdirSync(folder, { recursive: true });
const keyJson = (i) => join(folder, 'keys', `${i}.json`);
if (what === 'keys') {
  mkdirSync(join(folder, 'keys'), { recursive: true });
  const todo = mine(plan.keys).filter((k) => !existsSync(keyJson(k.i)));
  for (const k of todo) {
    const began = Date.now(), skyFolder = skyOf(k), into = join(folder, `k${k.i}`);
    seaMany([{ into, sky: skyFolder, world: k.world, hour: k.hour }], `k${part}`);
    const sky = JSON.parse(readFileSync(join(skyFolder, 'inputs.json'), 'utf8')), sea = JSON.parse(readFileSync(join(into, 'sea.json'), 'utf8'));
    const reflects = compiled(t, sky.keyword);
    const v = { ...plan, frames: plan.cloudFrames, sets: plan.sets };
    const b = behindOf(t, reflects, spvOf(sky.keyword), v, sky, sea, skyFolder, join(folder, `run${part}`));
    const { textures, ...rest } = sky;
    writeFileSync(keyJson(k.i), JSON.stringify({ folder: b.folder, globals: b.globals, skyFolder, keyword: sky.keyword }));
    rmSync(into, { recursive: true, force: true });
    console.log(`key ${k.i} hour ${k.hour.toFixed(3)} in ${((Date.now() - began) / 1000).toFixed(1)} s`);
  }
} else {
  const png0 = (i) => join(folder, 'frames', `${String(i).padStart(5, '0')}.png`);
  mkdirSync(join(folder, 'frames'), { recursive: true });
  const all = mine(plan.frames).filter((f) => !existsSync(png0(f.i)));
  const keys = new Map(), key = (i) => {
    if (!keys.has(i)) {
      if (keys.size > 6) keys.delete(keys.keys().next().value);
      const k = JSON.parse(readFileSync(keyJson(i), 'utf8')), f32 = (n) => new Float32Array(new Uint8Array(readFileSync(join(k.folder, n))).buffer);
      keys.set(i, { ...k, sky: JSON.parse(readFileSync(join(k.skyFolder, 'inputs.json'), 'utf8')), pictures: { behind: f32('sky.f32'), probe: f32('probe.f32'), shadows: f32('shadow.f32') } });
    }
    return keys.get(i);
  };
  const lerp = (a, b, s) => (typeof a === 'number' && typeof b === 'number' ? a + (b - a) * s : Array.isArray(a) && Array.isArray(b) && a.length === b.length ? a.map((x, i) => lerp(x, b[i], s)) : a);
  const mixed = (a, b, s) => Object.fromEntries(Object.keys(a).map((n) => [n, n in b ? lerp(a[n], b[n], s) : a[n]]));
  const picture = (a, b, s) => (s === 0 ? a : a.map((x, i) => x + (b[i] - x) * s));
  const batch = plan.batch ?? 12;
  for (let at = 0; at < all.length; at += batch) {
    const began = Date.now(), now = all.slice(at, at + batch), run = join(folder, `run${part}`);
    const jobs = now.map((f) => {
      const a = Math.min(Math.floor(f.key), plan.keys.length - 2), s = f.key - a, ka = plan.keys[a], kb = plan.keys[a + 1];
      return { ...f, a, s, hour: ka.hour + (kb.hour - ka.hour) * s, sky: key(a).skyFolder, into: join(folder, `f${part}-${f.i}`) };
    });
    seaMany(jobs, `f${part}`);
    const made = (Date.now() - began) / 1000;
    const toned = drawn(t, plan, run, jobs.map((j) => {
      const a = key(j.a), b = key(j.a + 1);
      return {
        into: j.into, keyword: a.keyword, regions: a.sky.textures, regionsIn: a.skyFolder, globals: { ...mixed(a.sky.globals, b.sky.globals, j.s) }, seen: mixed(a.globals, b.globals, j.s),
        pictures: Object.fromEntries(['behind', 'probe', 'shadows'].map((n) => [n, picture(a.pictures[n], b.pictures[n], j.s)])),
      };
    }));
    jobs.forEach((j, n) => {
      writeFileSync(png0(j.i), png(plan.width, plan.height, linearToRgb(toned[n], plan.width, plan.height)));
      rmSync(j.into, { recursive: true, force: true });
    });
    console.log(`frames ${jobs[0].i} to ${jobs.at(-1).i} in ${((Date.now() - began) / 1000).toFixed(1)} s (inputs ${made.toFixed(1)})`);
  }
}
