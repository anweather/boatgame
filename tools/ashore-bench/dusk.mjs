// Six places, the chalk city's fields and the oaks of the downs at seven hours as the leaves are lit today and with -woods-at-dusk: `node tools/ashore-bench/dusk.mjs <folder> [--places jungle,pines] [--hours 17.5,18.2] [--light] [--lamp 5,1,0.5] [--try _LeafDusk=0.6,0,0.32,0]` draws each, or with --light says how much light each thing gives back for its colour over what level open ground takes from the same sky.
import { mkdirSync, writeFileSync } from 'node:fs';
import { join, resolve } from 'node:path';
import { spawnSync } from 'node:child_process';
import { dllOf, draw, skyOf } from './bench.mjs';
import { options, skyAndLand } from './lib.mjs';
import { tools } from '../sky-bench/bench.mjs';

const Looks = `${skyAndLand('all')},high-clouds,clear-evening`;
export const Hours = ['12', '17.5', '18.2', '18.6', '19.5', '0', '5.5'];
export const Places = {
  jungle: ['1', '537460720', '--plants', '--underfoot', '--eyes', 'landing,wood'],
  pines: ['1', '537460770', '--plants', '--underfoot', '--eyes', 'landing,wood'],
  moor: ['1', '537591904', '--plants', '--underfoot', '--eyes', 'landing,in100'],
  palms: ['1', '537591840', '--plants', '--underfoot', '--eyes', 'landing,wood'],
  chalk: ['1', '536674352', '--plants', '--trodden', '--land-first', '--houses', '--city', 'lived', '--eyes', 'landing,wood'],
  fields: ['1', '536674352', '--plants', '--trodden', '--houses', '--city', 'lived', '--eyes', 'by-Oak,in100'],
  oaks: ['1', '536936480', '--plants', '--underfoot', '--eyes', 'by14-Oak,wood'],
  home: ['1', 'home', '--plants', '--eyes', 'shore,path120'],
};

const args = process.argv.slice(2);
const take = (name, plain) => (args.includes(name) ? args.splice(args.indexOf(name), 2)[1] : plain);
const has = (name) => args.includes(name) && args.splice(args.indexOf(name), 1).length > 0;
const places = take('--places', Object.keys(Places).join(',')).split(','), hours = take('--hours', Hours.join(',')).split(','), size = take('--size', '640x360'), light = has('--light'), tried = {}, eyes = take('--eyes'), month = take('--month'), lamp = take('--lamp');
for (let t = take('--try'); t; t = take('--try')) tried[t.split('=')[0]] = t.split('=')[1].split(',').map(Number);
Object.assign(process.env, { BENCH_NIGHT_EYE: '1', BENCH_CLEAR_EVENING: '1' });
const out = resolve(args[0]), t = tools();
mkdirSync(out, { recursive: true });
for (const place of places) {
  const said = [];
  for (const hour of hours) {
    const words = [...Places[place], join(out, place), '--name', `${place}-${hour}`, '--hour', hour, '--looks', Looks, '--size', size, '--laid', join(out, `laid-${place}`), ...(light ? ['--light'] : []), ...(month ? ['--month', month] : []), ...(lamp ? ['--lamp', lamp] : [])];
    if (eyes) words[words.indexOf('--eyes') + 1] = eyes;
    const o = options(words), sun = skyOf(t, o).trueSun;
    const lit = JSON.parse(spawnSync(t.dotnet, [dllOf(t), 'leaves-lit', String(sun[1])], { encoding: 'utf8', env: t.env }).stdout);
    Object.assign(lit.new, tried);
    for (const p of draw({ ...o, dusk: lit }).pictures) said.push({ place, hour, eye: p.eye, light: p.light });
  }
  if (light) writeFileSync(join(out, `${place}.json`), JSON.stringify(said));
  console.log(`dusk: ${place} ${hours.join(' ')}`);
}
