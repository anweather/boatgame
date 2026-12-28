// The sea of cloud seen from the high city, hour by hour, and six views from the sea that must not change: draws them with the sky bench, two at a time, and lays them on a sheet. Usage: node tools/sky-bench/above.mjs take <folder> [--set hours|floors|stand|sea|all] [--only a,b] [--size 800x450] [--shaders <a checkout's Sky/Shaders>] [-- <more for every draw>]; node tools/sky-bench/above.mjs sheet <folder> <sheet.jpg> [--set hours] [--wide 640] [--across 3]; node tools/sky-bench/above.mjs same <before> <after>
import { spawn, execFileSync } from 'node:child_process';
import { mkdirSync, readFileSync, existsSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { views as light } from './light.mjs';

const here = dirname(fileURLToPath(import.meta.url));
const high = '--world 1000 --x 60000 --z 0 --eye 2250 --pitch -7 --fov 62 --set _BenchSea=1';
const weathers = { whole: 'humidity=0.6,overcast=0.95', broken: 'humidity=0.8,overcast=0.5', storm: 'storm=14@90:0.7,humidity=0.8,overcast=0.5' };
const at = (hour, yaw, weather = 'whole', month = 0.5) => `--hour ${hour} ${high} --yaw ${yaw} --month ${month} --weather ${weathers[weather]}`;

const hours = {
  dawn: at(6, 'sun'), 'hour-after': at(7, 'sun+180'), noon: at(12, 90), four: at(16, 'sun+180'), 'last-ten': at(17.85, 'sun+110'), sunset: at(18, 'sun'),
  'plus-10': at(18.17, 'sun'), 'plus-20': at(18.35, 'sun'), 'plus-30': at(18.5, 'sun'), moonlight: at(23, 'moon', 'whole', 0.02), moonless: at(23, 90), 'storm-night': `${at(23, 90, 'storm')} --set _FlashColor=1.4,1.5,2,1 --set _FlashPlace=64500,1900,1300,0 --define SKY_FLASH`,
};
const turned = (name, hour, weather) => Object.fromEntries(['sun', 'sun+90', 'sun+180'].map((yaw, i) => [`${name}-${['toward', 'aside', 'away'][i]}`, at(hour, yaw, weather)]));
const floors = {
  'broken-noon': at(12, 90, 'broken'), 'broken-four': at(16, 'sun+180', 'broken'), 'broken-20': at(18.35, 'sun', 'broken'), 'storm-noon': at(12, 90, 'storm'), 'storm-four': at(16, 90, 'storm'), 'storm-sunset': at(17.9, 90, 'storm'), 'storm-10': at(18.15, 90, 'storm'), 'broken-toward': at(16, 'sun', 'broken'),
  ...turned('ten', 18.17), ...turned('twenty', 18.35), ...turned('four', 16), ...turned('sinking', 17.75),
};
const sea = Object.fromEntries(['all-noon', 'all-sunset', 'all-overcast', 'dusk', 'storm-all', 'all-night'].map((n) => [n, light[n] ?? '--hour 23 --x 2469.2 --z 691.1 --yaw 90 --pitch 15 --month 0.03 --weather humidity=0.6,overcast=0.3 --looks all']));
const saddle = (hour, yaw = 74, more = '') => `--hour ${hour} --world 1000 --x 60000 --z 0 --eye 2290 --pitch -4 --fov 62 --set _BenchSea=1 --yaw ${yaw} --month 0.5 --weather ${weathers.whole}${more}`;
const mountain = { 'coast-noon': saddle(12), 'coast-four': saddle(16), 'coast-sunset': saddle(17.8), 'coast-10': saddle(18.17), 'coast-moon': saddle(23).replace('--month 0.5', '--month 0.02') };
const over = (hour, storm, yaw, pitch, more = '', month = 0.5, overcast = 0.95) => `--hour ${hour} --world 1000 --x 60000 --z 0 --eye 2250 --pitch ${pitch} --fov 62 --set _BenchSea=1 --yaw ${yaw} --month ${month} --weather storm=${storm},humidity=0.8,overcast=${overcast}${more}`;
const flash = (...hearts) => ` --set _FlashColor=1.58,1.8,2.2,1 --set _FlashHearts=${hearts.flat().join(',')}`;
const stand = {
  'far-sunset': over(17.9, '26@90:0.8', 88, 4), 'far-night': over(23, '20@90:0.8', 88, 6, flash([78500, 2050, 900, 0.5], [80200, 4600, -500, 1], [79200, 7200, 700, 0.5])), 'near-noon': over(12, '15@90:0.8', 86, 7),
  'over-the-mountain': over(9.5, '11.6@90:0.8', 84, 9), 'under-ones-feet': over(23, '13@90:0.8', 84, -17, flash([62700, 1450, 300, 1], [71500, 4300, -600, 0.12], [70000, 6200, 600, 0.0])), gone: over(16, '19@293:0.8', 293, 0, '', 0.5, 0.33),
};
const Saddle = '61500,2300,500,-0.5,-0.87,260,1100,620';
export const sets = { hours, floors, stand, mountain, sea };

const value = (args, name, fallback) => (args.includes(`--${name}`) ? args[args.indexOf(`--${name}`) + 1] : fallback);
const chosen = (args) => {
  const set = value(args, 'set', 'hours'), all = set === 'all' ? Object.assign({}, ...Object.values(sets)) : sets[set], only = value(args, 'only');
  return Object.entries(only ? Object.fromEntries(only.split(',').map((n) => [n, Object.assign({}, ...Object.values(sets))[n]])) : all);
};

const drawn = (words, env) => new Promise((done, fails) => {
  const p = spawn(process.execPath, [join(here, 'bench.mjs'), 'draw', ...words], { env, stdio: ['ignore', 'pipe', 'pipe'] });
  let said = '';
  for (const s of [p.stdout, p.stderr]) s.on('data', (d) => (said += d));
  p.on('close', (code) => (code ? fails(new Error(said.split('\n').filter((l) => /error/i.test(l)).slice(0, 12).join('\n') || said.slice(-2000))) : done(said)));
});

async function take(args) {
  const split = args.indexOf('--'), more = split < 0 ? [] : args.slice(split + 1), own = split < 0 ? args : args.slice(0, split), folder = resolve(own[0]);
  mkdirSync(folder, { recursive: true });
  const shaders = value(own, 'shaders'), env = { ...process.env, LP_NUM_THREADS: '1', ...(shaders ? { SKY_BENCH_SHADERS: resolve(shaders) } : {}) }, jobs = chosen(own), size = value(own, 'size', '800x450');
  const one = async ([name, words]) => {
    const began = Date.now(), counted = own.includes('--count');
    const said = await drawn([...words.split(' '), '--size', size, ...(counted ? ['--count'] : ['--out', join(folder, `${name}.png`)]), ...more], name.startsWith('coast') ? { ...env, SKY_BENCH_SADDLE: value(own, 'saddle', Saddle) } : env);
    if (!counted) return console.log(name, ((Date.now() - began) / 1000).toFixed(0), 's');
    const c = JSON.parse(said.trim().split('\n').pop());
    console.log(name, Object.entries(c).filter(([, v]) => v?.mean).map(([k, v]) => `${k} ${v.mean.toFixed(1)} (${v.worst})`).join(', '));
  };
  await one(jobs.shift());
  await Promise.all(Array.from({ length: 4 }, async () => {
    for (let job = jobs.shift(); job; job = jobs.shift()) await one(job);
  }));
}

function sheet(args) {
  const [folder, out] = args, wide = value(args, 'wide', '640'), across = value(args, 'across', '3');
  const names = chosen(args).map(([n]) => n).filter((n) => existsSync(join(folder, `${n}.png`)));
  const py = `import sys
from PIL import Image, ImageDraw
f,out,w,k,*n=sys.argv[1:]; w=int(w);k=int(k);h=w*9//16
s=Image.new('RGB',(w*k,(h+16)*-(-len(n)//k)))
d=ImageDraw.Draw(s)
for i,m in enumerate(n):
    x,y=i%k*w,i//k*(h+16)
    d.text((x+4,y+2),m,fill='white')
    s.paste(Image.open(f'{f}/{m}.png').convert('RGB').resize((w,h),Image.LANCZOS),(x,y+16))
s.save(out,quality=88)`;
  execFileSync('python3', ['-c', py, folder, out, wide, across, ...names]);
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const [what, ...rest] = process.argv.slice(2);
  if (what === 'take') await take(rest).catch((e) => {
    console.error(e.message);
    process.exit(1);
  });
  else if (what === 'sheet') sheet(rest);
  else if (what === 'same') process.stdout.write(execFileSync('python3', [join(here, 'light.py'), rest[0], rest[1], value(rest, 'sheet', ''), ...Object.keys(sea)], { encoding: 'utf8' }));
  else console.log(readFileSync(fileURLToPath(import.meta.url), 'utf8').split('\n')[0]);
}
