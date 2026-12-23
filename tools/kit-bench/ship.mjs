// The ship made as a home pictured (ShipMade, its study docs/design/studies/ship-made/): every view of her the study keeps, each a scene of the kit bench from a person's eye in her own frame (x to starboard, z forward, y up from her gunwale's middle), taken all together as a round. Usage: node tools/kit-bench/ship.mjs <folder> [names or parts of names ...] [--fine 1] [--size 1600x900] [--jobs 2]; the names alone: node tools/kit-bench/ship.mjs list.
import { spawn } from 'node:child_process';
import { mkdirSync, renameSync, rmSync, statSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url));
const lights = {
  noon: '--sun 52,215 --sun-strength 1.75 --sun-colour 1,0.95,0.86 --high 0.3,0.5,0.76 --low 0.72,0.82,0.88 --glow 0.35,0.3,0.2 --haze 1500,150',
  low: '--sun 13,250 --sun-colour 1,0.7,0.43 --sun-strength 2 --high 0.31,0.42,0.63 --low 0.95,0.74,0.56 --glow 0.95,0.52,0.25 --haze 1100,120 --lit 0.6',
  dusk: '--sun 4,290 --sun-colour 1,0.58,0.4 --sun-strength 0.35 --sky 0.27,0.33,0.44 --side 0.25,0.27,0.33 --ground 0.12,0.12,0.15 --high 0.12,0.22,0.38 --low 0.6,0.48,0.44 --glow 0.7,0.34,0.16 --haze 1100,150 --lit 2.4',
  night: '--sun 34,140 --sun-colour 0.5,0.62,0.9 --sun-strength 0.22 --sky 0.12,0.15,0.25 --side 0.1,0.12,0.19 --ground 0.05,0.055,0.08 --high 0.03,0.045,0.1 --low 0.09,0.12,0.2 --glow 0.05,0.06,0.1 --haze 1100,150 --lit 2.4',
  inside: '--sun 40,205 --sun-strength 2.1 --sun-colour 1,0.93,0.82 --sky 0.92,0.96,1 --side 0.9,0.88,0.84 --ground 0.68,0.62,0.55 --high 0.42,0.6,0.82 --low 0.85,0.9,0.92 --glow 0.35,0.3,0.2 --haze 1500,150 --lit 1.1',
  lamps: '--sun 34,140 --sun-colour 0.5,0.62,0.9 --sun-strength 0.2 --sky 0.3,0.29,0.35 --side 0.27,0.25,0.29 --ground 0.19,0.17,0.17 --high 0.03,0.045,0.1 --low 0.09,0.12,0.2 --glow 0.05,0.06,0.1 --lit 2.6',
};
const scene = (key, eye, at, fov, light, ...more) => ({ key, eye, at, fov, light, more });

export const views = {
  'raft-noon': scene('ship-raft-crew', '16.5,-0.95,20.5', '1.2,3.6,4.4', 62, 'noon', '--sun', '44,78'),
  'raft-low': scene('ship-raft-crew', '16.5,-0.95,20.5', '1.2,3.6,4.4', 62, 'low', '--sun', '15,110'),
  'raft-new-noon': scene('ship-new-raft-crew', '16.5,-0.95,20.5', '1.2,3.6,4.4', 62, 'noon', '--sun', '44,78'),
  'planks-noon': scene('ship-raft-crew', '7.6,-1.2,5.4', '3.2,-0.9,0.4', 62, 'noon', '--sun', '46,120'),
  'greylag-low': scene('ship-crew', '6.2,-0.4,20.5', '0.6,1.2,13.2', 58, 'low', '--sun', '18,60'),
  'mark-noon': scene('ship-port-way-crew', '-9,-0.7,40', '-0.5,7,3', 40, 'noon', '--sun', '40,340'),
  'three-hundred-noon': scene('ship-port-way-crew', '-222,-0.9,202', '0,5.6,1.5', 7.6, 'noon', '--sun', '44,275', '--haze', '3000,250'),
  'three-hundred-low': scene('ship-port-way-crew', '-205,-0.9,219', '0,5.6,1.5', 7.6, 'low', '--sun', '12,262', '--haze', '2600,250'),
  'under-way-noon': scene('ship-port-way-crew', '-27,-0.7,29', '0,6.6,2.5', 50, 'noon', '--sun', '44,275'),
  'gangway-noon': scene('ship-furled-pier', '-6.0,0.72,8.0', '-2.75,0.5,0.4', 70, 'noon', '--sun', '50,285'),
  'gangway-dusk': scene('ship-furled-pier', '-6.0,0.72,8.0', '-2.75,0.5,0.4', 70, 'dusk'),
  'come-aboard-low': scene('ship-furled-pier-deckhands', '-2.75,1.02,3.1', '0.9,0.6,-6.5', 76, 'low', '--sun', '20,300'),
  'wheel-noon': scene('ship-deckhands', '-0.45,3.85,-12.95', '0.3,2.2,-4', 72, 'noon'),
  'wheel-dusk': scene('ship-furled', '-0.45,3.85,-12.95', '0.3,2.2,-4', 72, 'dusk'),
  'main-deck-noon': scene('ship-furled-deckhands', '2.2,1.05,7.0', '-0.9,0.35,-5.5', 76, 'noon'),
  'cabin-door-noon': scene('ship-furled', '0.1,1.0,8.22', '0.02,0.42,12.3', 72, 'inside'),
  'cabin-door-night': scene('ship-furled-home', '0.1,1.0,8.22', '0.02,0.42,12.3', 72, 'lamps'),
  'cabin-berth-night': scene('ship-furled', '-1.12,0.45,11.0', '1.0,0.3,8.7', 80, 'lamps'),
  'cabin-stove-night': scene('ship-furled', '-0.25,1.0,11.75', '0.75,0.05,8.6', 78, 'lamps'),
  'stern-room-noon': scene('ship-furled-table', '0.3,1.0,-8.42', '-0.1,0.45,-13.6', 72, 'inside'),
  'stern-room-night': scene('ship-furled-table', '0.3,1.0,-8.42', '-0.1,0.45,-13.6', 72, 'lamps'),
  'lower-deck-work': scene('ship-oars-below', '-0.95,-1.2,6.4', '0.35,-1.75,-5', 80, 'inside'),
  'lower-deck-night': scene('ship-furled-slung', '-0.95,-1.2,6.4', '0.35,-1.75,-5', 80, 'lamps'),
  'hammocks-night': scene('ship-furled-slung', '-0.9,-1.2,0.6', '-2.2,-1.75,3.9', 74, 'lamps'),
  'stores-noon': scene('ship-oars-below', '0.2,-1.2,3.2', '-0.35,-1.9,8', 78, 'inside'),
  'galley-night': scene('ship-furled-below', '-0.6,-1.2,-5.4', '2.0,-1.95,-8.1', 76, 'lamps'),
  'hold-night': scene('ship-furled', '-0.35,-1.2,2.75', '0.05,-3.4,3.75', 72, 'lamps'),
  'nest-noon': scene('ship-crew', '0.3,12.05,1.9', '-0.6,0,7.6', 82, 'noon'),
  'stern-dusk': scene('ship-furled', '-7.5,-1.1,-36', '0.1,0.9,-13', 33, 'dusk'),
  'stern-night': scene('ship-furled', '6.5,-1.1,-35', '0,0.9,-13', 33, 'night'),
  'last-night-deck': scene('ship-last-furled-guests', '2.7,1.15,-3.7', '-0.5,0.35,4.6', 78, 'dusk'),
  'last-night-bell': scene('ship-last-furled-guests', '-1.9,1.05,7.4', '0.7,0.5,0.4', 78, 'night'),
  'last-night-below': scene('ship-last-furled-slung-guestsbelow', '-0.95,-1.2,6.4', '0.35,-1.75,-5', 80, 'lamps'),
  'last-night-sea': scene('ship-last-furled-guests', '16,-1,20', '0,2.4,0', 58, 'dusk'),
  'slip-1-keel': scene('ship-slip-keel-wrights', '-13.5,-4.05,19.5', '0,-1.2,0', 66, 'noon', '--sun', '40,300'),
  'slip-2-ribs': scene('ship-slip-ribs-wrights', '-13.5,-4.05,19.5', '0,-1.2,0', 66, 'noon', '--sun', '40,300'),
  'slip-3-planks': scene('ship-slip-planks-wrights', '-13.5,-4.05,19.5', '0,-1.2,0', 66, 'noon', '--sun', '40,300'),
  'slip-4-masts': scene('ship-slip-masts-wrights', '-17,-4.05,24.5', '0,2.6,0', 70, 'noon', '--sun', '40,300'),
  'slip-5-sails': scene('ship-slip-wrights', '-17,-4.05,24.5', '0,3.6,0', 74, 'low', '--sun', '18,310'),
};

function take(name, v, folder, extra) {
  const apart = join(folder, `.${name}`);
  const laid = [...lights[v.light].split(' '), ...v.more, ...extra], given = {};
  for (let i = 0; i < laid.length; i += 2) given[laid[i]] = laid[i + 1];
  const args = [join(here, 'bench.mjs'), 'scene', v.key, 'x', apart, '--eye', v.eye, '--at', v.at, '--fov', String(v.fov), '--bias', '3', ...Object.entries(given).flat()];
  return new Promise((done) => {
    const p = spawn(process.execPath, args), said = [];
    for (const s of [p.stdout, p.stderr]) s.on('data', (d) => said.push(d));
    p.on('close', (code) => {
      const text = Buffer.concat(said).toString();
      if (code === 0) {
        renameSync(join(apart, `${v.key}-x-given.png`), join(folder, `${name}.png`));
        rmSync(apart, { recursive: true });
      }
      console.log(`${name}: ${code === 0 ? `${/in ([\d.]+) s/.exec(text)?.[1]} s; ${/ship: .*/.exec(text)?.[0]}` : text}`);
      done(code);
    });
  });
}

async function main([out, ...rest]) {
  if (out === 'list') return void console.log(Object.keys(views).join('\n'));
  const folder = resolve(out), extra = [], asked = [];
  let jobs = 2;
  for (let i = 0; i < rest.length; i++) {
    if (rest[i] === '--jobs') jobs = Number(rest[++i]);
    else if (rest[i].startsWith('--')) extra.push(rest[i], rest[++i]);
    else asked.push(rest[i]);
  }
  if (!extra.includes('--size')) extra.push('--size', '1600x900');
  mkdirSync(folder, { recursive: true });
  const names = Object.keys(views).filter((n) => !asked.length || asked.some((a) => n.includes(a)));
  let failed = await take(names[0], views[names[0]], folder, extra), next = 1;
  await Promise.all(Array.from({ length: jobs }, async () => {
    while (next < names.length) {
      const n = names[next++];
      failed += await take(n, views[n], folder, extra);
    }
  }));
  process.exit(failed ? 1 : 0);
}

if (process.argv[1] && statSync(process.argv[1]).isFile() && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) await main(process.argv.slice(2));
