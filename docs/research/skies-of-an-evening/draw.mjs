// The typical picture of each kind of sky, drawn by the sea bench over the sky bench's sky (README.md beside it says how the two were fitted together): `node draw.mjs <bench's root> <picked minutes> <looks.json> <out folder> <on|off> [kind ...]` (SKIES_LOOKS=_CloudFluff,_CloudGold keeps only those looks, under any other word than on or off). It sets the new looks' numbers as Sky.cs would for that light, and with a low sun the two sums the looks change in the light (the sky's light on the clouds, the deep sky's brightness).
import { execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync } from 'node:fs';
import { join, resolve } from 'node:path';

const [benchRoot, picked, looksFile, out, how, ...only] = process.argv.slice(2);
const root = resolve(benchRoot);
const looks = JSON.parse(readFileSync(looksFile, 'utf8'));
const lum = (c) => 0.2126 * c[0] + 0.7152 * c[1] + 0.0722 * c[2];
const size = process.env.SKIES_SIZE ?? '1280x720', turn = Number(process.env.SKIES_TURN ?? 0), pitch = (name) => process.env.SKIES_PITCH ?? (/^moonlit/.test(name) ? '19' : '11'), fov = process.env.SKIES_FOV ?? '60';

function inputsOf(l) {
  const folder = join(root, 'tools/sky-bench/build/inputs', `seed${l.seed}-w${l.world}-h${l.hour}-x${l.x}-z${l.z}-e1.7`);
  if (!existsSync(join(folder, 'inputs.json')))
    execFileSync(process.env.DOTNET ?? '/opt/dotnet/dotnet', [join(root, 'tools/sky-bench/build/skyinputs/skyinputs.dll'), folder, l.seed, l.world, l.hour, l.x, l.z, '1.7', ''].map(String));
  return JSON.parse(readFileSync(join(folder, 'inputs.json'), 'utf8')).globals;
}

function lightChanged(g, untinted) {
  if (untinted <= 0) return {};
  const night = g._Night[0], glow = g._NightGlow.map((c) => c * night), s = g._SunColor, white = lum(s);
  const tinted = s.map((c) => c + (white - c) * untinted);
  const horizon = [0, 1, 2].map((i) => (g._HorizonColor[i] - glow[i]) / s[i]);
  const deep = [...g._SkyDeep];
  deep[2] = lum(horizon.map((c, i) => c * tinted[i]));
  return { _AmbientTop: [0, 1, 2].map((i) => ((g._AmbientTop[i] - glow[i] * 0.8) / s[i]) * tinted[i] + glow[i] * 0.8), _SkyDeep: deep };
}

const bearing = (v) => (Math.atan2(v[0], v[2]) * 180) / Math.PI;

function yawOf(name, g) {
  if (/^moonlit/.test(name)) return bearing(g._MoonDir);
  if (/^low/.test(name)) return bearing(g._TrueSun) + 15;
  return /^day|^rain_by_day|^fog_by_day/.test(name) ? bearing(g._TrueSun) + 60 : 30;
}

mkdirSync(out, { recursive: true });
for (const l of looks) {
  if (only.length && !only.some((o) => l.name.startsWith(o))) continue;
  const to = join(resolve(out), `${l.name}-${how}${turn ? `-${turn}` : ''}.png`);
  if (existsSync(to)) continue;
  const chosen = Object.fromEntries(Object.entries(l.looks).filter(([n]) => !process.env.SKIES_LOOKS || process.env.SKIES_LOOKS.split(',').includes(n)));
  const g = inputsOf(l), sets = how === 'off' ? {} : { ...chosen, ...(chosen._SunsetBlue ? lightChanged(g, l.untinted) : {}) };
  const args = [join(root, 'tools/sea-bench/bench.mjs'), 'draw', '--out', to, '--seed', l.seed, '--world', l.world, '--hour', l.hour, '--x', l.x, '--z', l.z, '--eye', '1.7',
    '--yaw', yawOf(l.name, g) + turn, '--pitch', pitch(l.name), '--fov', fov, '--size', size, '--foam-seconds', process.env.SKIES_FOAM ?? '6', ...Object.entries(sets).flatMap(([n, v]) => ['--set', `${n}=${v.join(',')}`])];
  const began = Date.now();
  execFileSync(process.execPath, args.map(String), { stdio: ['ignore', 'pipe', 'inherit'] });
  console.log(`${l.name} ${how}: ${((Date.now() - began) / 1000).toFixed(0)} s; ${l.weather}`);
}
