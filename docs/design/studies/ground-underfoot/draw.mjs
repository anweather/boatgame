// The pictures of the ground near the eye (#1709, -ground-underfoot), before and after: ten places on the ashore bench and a town's lane on the kit bench, looked at down at the feet, 3 m and 15 m ahead, in the morning, at noon and after rain. Usage, from the repository's root: node docs/design/studies/ground-underfoot/draw.mjs <folder> [--only pines,cay] [--times morning,noon,rain] [--size 1920x1080] [--sides was,now] [--at-once 3]
import { spawn } from 'node:child_process';
import { mkdirSync, rmSync } from 'node:fs';
import { join } from 'node:path';

const args = process.argv.slice(2), given = (name, plain) => { const i = args.indexOf(`--${name}`); return i < 0 ? plain : args.splice(i, 2)[1]; };
const looks = (eye) => ['feet', '3', '15'].map((l) => `${eye}~${l}`);
const places = [
  { name: 'cay', seed: 1, key: 'cay', eye: '0:8:1.65>3:14:0' },
  { name: 'village', seed: 1, key: 'home', eye: '846:128:1.65>834:120:0.5' },
  { name: 'hill-path', seed: 1, key: 'home', eye: 'path60' },
  { name: 'home-wood', seed: 1, key: 'home', eye: 'wood' },
  { name: 'pine-wood', seed: 1, key: 537067584, eye: 'by14-RedPine' },
  { name: 'pine-landing', seed: 1, key: 537067584, eye: 'landing' },
  { name: 'jungle-edge', seed: 1, key: 536936432, eye: 'in100' },
  { name: 'jungle-wood', seed: 1, key: 536936432, eye: 'by10-ButtressTree' },
  { name: 'mangrove', seed: 2, key: 536936432, eye: 'landing' },
  { name: 'moor', seed: 5, key: 536936544, eye: 'in100' },
  { name: 'downs', seed: 1, key: 536936480, eye: 'in100' },
  { name: 'ash-garden', seed: 5, key: 536543184, eye: 'in100' },
  { name: 'dry-reef', seed: 3, key: 536018912, eye: 'in100' },
];
const times = { morning: ['--hour', '7.6'], noon: ['--hour', '12'], rain: ['--hour', '10', '--weather', 'humidity=0.7,overcast=0.75', '--set', '_TroddenWet=1,0.7,0,1'] };
const only = given('only', '').split(',').filter(Boolean), when = given('times', 'morning,noon,rain').split(','), size = given('size', '1920x1080'), sides = given('sides', 'was,now').split(','), atOnce = Number(given('at-once', '3')), out = args[0];
const jobs = places.filter((p) => !only.length || only.includes(p.name)).flatMap((p) => sides.map((side) => ({ ...p, side })));

const draw = ({ name, seed, key, eye, side }, t) => new Promise((done) => {
  const laid = join(out, 'laid', `${name}-${side}`);
  mkdirSync(join(out, side), { recursive: true });
  const words = ['tools/ashore-bench/bench.mjs', 'draw', seed, key, join(out, side), '--name', `${name}-${t}`, '--laid', laid, '--plants', '--cut-leaves', '--trodden', '--size', size, '--eyes', looks(eye).join(','), '--set', '_BeachLook=1,0,0,0', ...times[t], ...(side === 'now' ? ['--underfoot'] : [])];
  const run = spawn('node', words.map(String), { stdio: ['ignore', 'ignore', 'inherit'] });
  run.on('close', (code) => { console.log(`${name} ${t} ${side}: ${code ? 'failed' : 'drawn'}`); done(); });
});
await Promise.all(Array.from({ length: Math.min(atOnce, jobs.length) }, async () => {
  for (let j; (j = jobs.shift());) {
    for (const t of when) await draw(j, t);
    rmSync(join(out, 'laid', `${j.name}-${j.side}`), { recursive: true, force: true });
  }
}));
