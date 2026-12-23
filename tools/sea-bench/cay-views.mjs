// The starting cay's storyboard drawn by the sea bench, each of cay-views.txt at its own hour or at dusk: node tools/sea-bench/cay-views.mjs <folder> [--only 1,6] [--dusk] [--hour 18.3] [--size 1920x1080] [--fine 1] [--at-once 2] [--foam-seconds 6] [--sheet name.jpg].
import { execFile, execFileSync } from 'node:child_process';
import { mkdirSync, readFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url));
export const DuskFrom = 18.1;

export function viewsOf(text) {
  return text.split('\n').filter((l) => l.trim() && !l.startsWith('#')).map((l) => {
    const [name, side, ahead, up, face, pitch, fov, hour, stage] = l.trim().split(/\s+/);
    return { name, side, ahead, up, face, pitch, fov, hour, stage };
  });
}

export function argsOf(v, dusk, out) {
  return ['draw', '--beach', 'cay', '--along', v.side, '--inland', v.ahead, '--up', v.up, '--face', v.face, '--pitch', v.pitch, '--fov', v.fov, '--stage', v.stage,
    '--hour', dusk ?? v.hour, '--weather', 'humidity=0.3,wind=1.6', '--wind-to', '215', '--set', '_BeachLook=1', '--out', out];
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const own = process.argv.slice(2), value = (n, otherwise) => (own.includes(`--${n}`) ? own[own.indexOf(`--${n}`) + 1] : otherwise);
  const folder = resolve(own[0]), only = value('only')?.split(','), dusk = own.includes('--dusk') ? value('hour', String(DuskFrom)) : value('hour');
  mkdirSync(folder, { recursive: true });
  const views = viewsOf(readFileSync(join(here, 'cay-views.txt'), 'utf8')).filter((v) => !only || only.includes(v.name.split('-')[0]));
  const jobs = views.map((v) => [v.name, argsOf(v, dusk, join(folder, `${v.name}${dusk ? '-dusk' : ''}.png`))]), all = jobs.map((j) => j[1].at(-1));
  let failed = 0;
  const next = () => {
    const job = jobs.shift();
    if (!job) return Promise.resolve();
    return new Promise((done) => execFile(process.execPath, [join(here, 'bench.mjs'), ...job[1], '--size', value('size', '960x540'), '--fine', value('fine', '1'), '--foam-seconds', value('foam-seconds', '6')], { maxBuffer: 1 << 26 }, (e, out, err) => {
      if (e) failed++;
      console.log(e ? `${job[0]}: ${err}` : `${job[0]}: ${out.split('\n')[0].replace(/.* in /, 'in ')}`);
      done();
    })).then(next);
  };
  const rest = jobs.splice(1);
  await next();
  jobs.push(...rest);
  await Promise.all(Array.from({ length: Math.min(Number(value('at-once', '2')), rest.length) }, next));
  if (value('sheet')) execFileSync('python3', ['-c', 'import sys;from PIL import Image\nw=960;ims=[Image.open(f).convert("RGB") for f in sys.argv[2:]];h=w*ims[0].height//ims[0].width;s=Image.new("RGB",(w*2,h*((len(ims)+1)//2)))\nfor i,m in enumerate(ims): s.paste(m.resize((w,h),1),(i%2*w,i//2*h))\ns.save(sys.argv[1],quality=88)', join(folder, value('sheet')), ...all]);
  process.exit(failed ? 1 : 0);
}
