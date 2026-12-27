// The by-hand islands' pictures (#1625): `node core/Experiments/E1625/pictures.mjs <folder> [--draft] [--only sail:beach,door] [--at-once 3] [--rock <folder of rock.bin>[,<level>]]` draws each island's seven views (the Evening Door's in the broken rock e1660 make keeps, #1660, when told where), and the steps of coming home to the Evening Door (coming), one eye where the rock's fineness changes (levels) through the sea bench (tools/sea-bench, its machine set up as its README says) and its map; tools/make/by-hand.py letters them and lays the sheets. A name with an hour after it (`coming:fallbeach@17.5`) is that view then. A view is where the eye stands (east, up from the ground or the sea, north), what it looks at (its height from the sea), the lens and the hour; once the sun is down the game takes its disc out of the sky, which the bench must be told (set).
import { execFile } from 'node:child_process';
import { mkdirSync, rmSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { promisify } from 'node:util';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../../..');
const run = promisify(execFile);

export const views = {
  sail: {
    air: { eye: [-1090, 560, -420], at: [-60, 60, 10], fov: 50, hour: 12.6, with: 'ship' },
    dawn: { eye: [8000, 9, 60], at: [0, 130, 40], fov: 22, hour: 6.55 },
    near: { eye: [2000, 7, -260], at: [0, 100, -60], fov: 38, hour: 7.6 },
    landing: { eye: [-800, 7, 90], at: [0, 95, 30], fov: 55, hour: 16 },
    beach: { eye: [-353, 1.7, -66], at: [-150, 70, 90], fov: 62, hour: 16.6, with: 'ship people:-338,-34 people:-336,-32.6' },
    camp: { eye: [-282, 1.7, 57], at: [-600, 14, 34], fov: 62, hour: 17.25, with: 'ship people:-290,38 people:-291,36.5 people:-300,50' },
    high: { eye: [262, 1.7, 134], at: [70, 80, -420], fov: 70, hour: 17, with: 'ship people:249,121 people:248,119.6' },
  },
  sisters: {
    air: { eye: [330, 560, -1010], at: [0, 40, -20], fov: 50, hour: 11.2, with: 'ship' },
    dawn: { eye: [0, 9, -8000], at: [0, 130, 0], fov: 22, hour: 6.8 },
    near: { eye: [120, 7, -2100], at: [0, 105, 0], fov: 38, hour: 8.4 },
    landing: { eye: [-40, 7, -620], at: [0, 92, 60], fov: 58, hour: 10 },
    beach: { eye: [-60, 1.7, -136], at: [6, 58, 100], fov: 66, hour: 10.5, with: 'ship people:-36,-104 people:-34.6,-103' },
    camp: { eye: [-60, 1.7, -78], at: [14, 46, 130], fov: 66, hour: 9.5, with: 'ship people:-44,-50 people:-42.6,-51 people:-30,-44' },
    high: { eye: [45, 1.7, 139], at: [-20, 60, -160], fov: 70, hour: 16.8, with: 'ship people:40,137.5' },
  },
  door: {
    air: { eye: [700, 600, -640], at: [-30, 20, 20], fov: 50, hour: 12.4, with: 'ship' },
    dawn: { eye: [-8000, 9, -20], at: [0, 130, -10], fov: 22, hour: 6.12 },
    near: { eye: [-2100, 7, 60], at: [0, 90, 0], fov: 38, hour: 16.8 },
    landing: { eye: [-470, 7, -22], at: [0, 118, -4], fov: 72, hour: 16.5, with: 'ship' },
    beach: { eye: [228, 1.7, 14], at: [-300, 48, 0], fov: 62, hour: 17.25, with: 'ship people:217,2 people:216,0.6' },
    camp: { eye: [262, 1.7, 26], at: [120, 46, 190], fov: 66, hour: 9.6, with: 'ship people:246,42 people:245,43.4 people:252,60' },
    high: { eye: [-316, 1.7, -22], at: [-700, 60, 150], fov: 66, hour: 17.2, with: 'people:-324,-8 people:-324.4,-9.6' },
  },
  coming: {
    dawn: { eye: [-8000, 6.1, -10], at: [0, 130, -10], fov: 22, hour: 5.99, with: 'afloat' },
    dawnbare: { eye: [-8000, 6.1, -10], at: [0, 500, -10], fov: 60, hour: 5.99, with: 'afloat ship:90,0.9,3.22,9.4' },
    near: { eye: [-2300, 6.1, 40], at: [0, 95, -5], fov: 40, hour: 15.6, with: 'afloat' },
    under: { eye: [-349, 6.75, -11.2], at: [-262, 58, -9], fov: 80, hour: 16.4, with: 'afloat ship:90,-1.2,3.85,-10.6' },
    opening: { eye: [-236, 6.1, -12], at: [240, 60, 26], fov: 66, hour: 16.6, with: 'afloat ship:90,0.9,3.22,9.4' },
    beach: { eye: [203, 1.4, -4], at: [268, 9, -44], fov: 64, hour: 16.8, with: 'afloat day:0.02' },
    fire: { eye: [-262, 6.1, -14], at: [266, 26, -44], fov: 22, hour: 18.3, with: 'afloat day:0.1', set: '_SunDisc=0' },
    evening: { eye: [331, 5.2, -24], at: [-300, 62, -8], fov: 62, hour: 17.76, with: 'day:24 ship' },
    three: { eye: [-3000, 6.1, -300], at: [0, 105, 0], fov: 22, hour: 15.6, with: 'afloat' },
    true1: { eye: [-1300, 6.1, 60], at: [0, 118, 10], fov: 34, hour: 15.6, with: 'afloat' },
    true3: { eye: [-3300, 6.1, -300], at: [0, 105, 0], fov: 22, hour: 15.6, with: 'afloat' },
    true8: { eye: [-8300, 6.1, -300], at: [0, 105, 0], fov: 14, hour: 15.6, with: 'afloat' },
    crest: { eye: [-262, 1.7, -200], at: [-318, 212, -262], fov: 62, hour: 15, with: '' },
    one: { eye: [-1350, 6.1, 60], at: [0, 118, 10], fov: 34, hour: 15.6, with: 'afloat' },
    raft: { eye: [-750, 2.4, -60], at: [-330, 122, 10], fov: 56, hour: 15.6, with: 'afloat' },
    off: { eye: [-690, 6.1, -60], at: [-330, 88, 10], fov: 58, hour: 15.6, with: 'afloat' },
    gully: { eye: [-640, 6.1, 330], at: [-330, 82, 190], fov: 58, hour: 15.2, with: 'afloat' },
    arch: { eye: [-520, 6.1, -14], at: [-330, 62, -8], fov: 62, hour: 16.6, with: 'afloat' },
    steps: { eye: [-440, 3.2, -44], at: [-360, 22, -72], fov: 62, hour: 16.2, with: 'afloat' },
    wall: { eye: [-30, 5, 90], at: [-110, 82, 230], fov: 64, hour: 11.5, with: 'afloat' },
    sunset: { eye: [-60, 6.1, -13], at: [-300, 58, -10], fov: 66, hour: 17.76, with: 'afloat ship:270,0.9,3.22,9.4' },
    south: { eye: [-420, 6.1, -760], at: [-150, 100, -360], fov: 50, hour: 14.2, with: 'afloat' },
    top: { eye: [-287, 1.7, -141], at: [-320, 168, -20], fov: 70, hour: 15, with: '' },
    smoke: { eye: [-700, 6.1, -10], at: [0, 95, -10], fov: 40, hour: 9.5, with: 'afloat day:24 ship:90,0.9,3.22,9.4' },
    vault: { eye: [-349, 3.2, -11.2], at: [-300, 52, -32], fov: 80, hour: 16.4, with: 'afloat' },
    offnoon: { eye: [-690, 6.1, -60], at: [-330, 70, 0], fov: 50, hour: 12.2, with: 'afloat' },
    offlow: { eye: [-690, 6.1, -60], at: [-330, 70, 0], fov: 50, hour: 17.5, with: 'afloat' },
    back: { eye: [-120, 6.1, -30], at: [-300, 56, -4], fov: 62, hour: 17.4, with: 'afloat' },
    stand: { eye: [-373, 3.7, -60], at: [-318, 24, -30], fov: 72, hour: 15.6, with: 'afloat' },
    far: { eye: [-2390, 6.1, 66], at: [0, 118, 10], fov: 22, hour: 15.6, with: 'afloat' },
    left: { eye: [-760, 6.1, 440], at: [-330, 80, 150], fov: 50, hour: 15.6, with: 'afloat' },
    right: { eye: [-760, 6.1, -480], at: [-330, 80, -170], fov: 50, hour: 14.2, with: 'afloat' },
    foot: { eye: [-438, 3.2, -128], at: [-330, 34, -240], fov: 66, hour: 15.6, with: 'afloat' },
    home: { eye: [203, 1.7, -4], at: [-60, 74, 210], fov: 66, hour: 11.5, with: 'afloat' },
    fallbeach: { eye: [203, 1.7, -4], at: [132, 40, 210], fov: 40, hour: 11.5, with: 'afloat' },
    fallbay: { eye: [70, 4, 60], at: [132, 42, 212], fov: 52, hour: 11.5, with: 'afloat' },
    fallunder: { eye: [146.5, 1.7, 197], at: [129, 26, 206], fov: 78, hour: 11.5, with: '' },
    fallbehind: { eye: [139, 10.2, 218.5], at: [118, 13, 196], fov: 80, hour: 11.5, with: 'afloat' },
    fallfoot: { eye: [112, 1.7, 199], at: [133, 14, 209], fov: 62, hour: 16.5, with: '' },
    falllip: { eye: [100, 60, 170], at: [136, 62, 218], fov: 44, hour: 14, with: 'afloat' },
    edge: { eye: [-316, 1.7, -22], at: [-352, 112, 120], fov: 70, hour: 15, with: '' },
    scar: { eye: [-452, 6.1, 372], at: [-364, 26, 333], fov: 62, hour: 15.6, with: 'afloat' },
    scarfoot: { eye: [-404, 3.2, 352], at: [-364, 24, 333], fov: 74, hour: 15.6, with: 'afloat' },
    scarin: { eye: [-130, 4, 76], at: [-232, 30, 143], fov: 60, hour: 10, with: 'afloat' },
    six: { eye: [-960, 6.1, -40], at: [-330, 104, 0], fov: 44, hour: 12.4, with: 'afloat' },
    sixgrey: { eye: [-960, 6.1, -40], at: [-330, 104, 0], fov: 44, hour: 13, with: 'afloat', weather: 'humidity=0.8,overcast=0.8,mid=0.6' },
    morning: { eye: [203, 1.7, -4], at: [-240, 92, 40], fov: 60, hour: 8, with: 'afloat' },
    halfway: { eye: [-229, 1.7, -239], at: [-300, 170, 80], fov: 70, hour: 11, with: '' },
    nine: { eye: [-1260, 2.3, -40], at: [-330, 96, 0], fov: 40, hour: 15.6, with: 'afloat' },
    three00: { eye: [-660, 2.3, -30], at: [-330, 74, 0], fov: 64, hour: 15.6, with: 'afloat' },
    sixty: { eye: [-436, 2.3, -52], at: [-366, 36, -96], fov: 72, hour: 15.6, with: 'afloat' },
    floor: { eye: [-312, 2.3, -11], at: [-296, 60, -44], fov: 84, hour: 15.6, with: 'afloat' },
    crest: { eye: [-560, 150, -110], at: [-312, 205, -80], fov: 26, hour: 15.6, with: 'afloat' },
    blow: { eye: [-560, 2.3, -90], at: [-340, 60, -120], fov: 60, hour: 15.6, with: 'afloat wind:3,-8', weather: 'humidity=0.35,wind=7' },
    village: { eye: [331, 5.2, -24], at: [-300, 62, -8], fov: 62, hour: 17.76, with: 'day:24' },
    causeway: { eye: [-399, 6.2, -73], at: [-352, 24, 10], fov: 66, hour: 15.6, with: 'afloat' },
  },
  levels: {
    near: { eye: [-462, 6.1, 66], at: [-372, 40, 66], fov: 60, hour: 15.6, with: 'afloat' },
    middle: { eye: [-552, 6.1, 66], at: [-372, 70, 66], fov: 60, hour: 15.6, with: 'afloat' },
    far: { eye: [-812, 6.1, 66], at: [-372, 90, 40], fov: 60, hour: 15.6, with: 'afloat' },
    farthest: { eye: [-2390, 6.1, 66], at: [-372, 100, 0], fov: 60, hour: 15.6, with: 'afloat' },
  },
};

const lands = { coming: 'door', levels: 'door' };

const env = { ...process.env, PATH: `/opt/dotnet:${process.env.PATH}` }, most = { cwd: root, env, maxBuffer: 1 << 26 };

async function drawn(folder, island, name, draft, rock) {
  const [plainName, hour] = name.split('@'), v = { ...views[island][plainName], ...(hour && { hour }) }, land = join(folder, `land-${island}-${name}`), out = join(folder, `${island}-${name}.png`);
  mkdirSync(land, { recursive: true });
  try {
    const told = await run('dotnet', [process.env.E1625 ?? join(here, 'bin/Release/net8.0/e1625.dll'), 'land', lands[island] ?? island, land, ...v.eye.map(String), ...v.at.map(String), `${v.with ?? ''}${rock && (lands[island] ?? island) === 'door' ? ` rock:${rock}` : ''}${process.argv.includes('--as-game') ? ' asgame birds' : ''}`, ...(process.argv.includes('--truly') ? ['-true-size'] : [])], most);
    if (process.env.E1625_SAID) console.log(told.stdout);
    await run('node', ['tools/sea-bench/bench.mjs', 'draw', '--land', land, '--out', out, '--fov', String(v.fov), '--hour', String(v.hour), '--weather', v.weather ?? 'humidity=0.35,wind=2', ...(v.set ? ['--set', v.set] : []), '--foam', 'held', '--still', '200', '--size', draft ? '720x405' : '1600x900', '--fine', draft ? '1' : '2', '--frames', draft ? '12' : '40'], most);
  } finally {
    rmSync(land, { recursive: true, force: true });
  }
  console.log(`e1625: ${out}`);
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const [given, ...args] = process.argv.slice(2), value = (name) => (args.includes(name) ? args[args.indexOf(name) + 1] : undefined);
  const folder = resolve(given), draft = args.includes('--draft'), only = value('--only')?.split(','), jobs = [];
  mkdirSync(folder, { recursive: true });
  if (!args.includes('--built')) await run('dotnet', ['build', here, '-c', 'Release', '-v', 'q', '-nologo'], most);
  for (const island of Object.keys(views))
    for (const name of Object.keys(views[island])) if (!only || only.includes(island) || only.some((o) => o.split('@')[0] === `${island}:${name}`)) for (const o of (only ?? ['']).filter((o) => o.includes(':') && o.split('@')[0] === `${island}:${name}`).concat(!only || only.includes(island) ? [''] : [])) jobs.push([island, o.includes('@') ? `${name}@${o.split('@')[1]}` : name]);
  await Promise.all(Array.from({ length: Number(value('--at-once') ?? 3) }, async () => {
    for (let job = jobs.shift(); job; job = jobs.shift()) await drawn(folder, ...job, draft, value('--rock')).catch((e) => {
      process.exitCode = 1;
      console.error(`e1625: ${job.join(' ')}: ${e.stderr || e.message}`);
    });
  }));
}
