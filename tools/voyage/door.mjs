// Draws the voyage's last shot, the Evening Door from over the village, by the sea bench in the door's worktree: the island is made once (e1625 land), and each frame has its own eye, hour and waves from shots/8-door.mjs. Usage: node tools/voyage/door.mjs 8-door [--places folder of worktrees] [--rough] [--workers 4] [--size 1280x720] [--go-on] [--frames a,b,c]
import { spawn, spawnSync } from 'node:child_process';
import { existsSync, linkSync, mkdirSync, readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), build = join(here, 'build');
const args = process.argv.slice(2), value = (name, usual) => (args.includes(`--${name}`) ? args.splice(args.indexOf(`--${name}`), 2)[1] : usual), flag = (name) => args.includes(`--${name}`) && args.splice(args.indexOf(`--${name}`), 1).length > 0;
const rough = flag('rough'), goOn = flag('go-on'), places = value('places', resolve(here, '../../..')), workers = Number(value('workers', 4)), size = value('size', '1280x720'), share = value('share'), chosen = value('frames');
process.env.PATH = `/opt/dotnet:${process.env.PATH}`;

const [name] = args, shot = await import(join(here, 'shots', `${name}.mjs`)), count = Math.round(shot.seconds * 24), out = join(build, rough ? `${name}-rough` : name), tree = join(places, shot.tree ?? 'door'), land = join(build, 'door-land');
const frames = Array.from({ length: count }, (_, i) => i).filter((i) => (chosen ? chosen.split(',').includes(String(i)) : !rough || i % 24 === 0 || i === count - 1));

if (share !== undefined) {
  const { draw, options } = await import(join(tree, 'tools/sea-bench/bench.mjs')), own = join(build, `door-land-${share}`), made = JSON.parse(readFileSync(join(land, 'land.json'), 'utf8')), [cx, cz] = made.corner.map((c) => c + made.side / 2);
  rmSync(own, { recursive: true, force: true });
  mkdirSync(own, { recursive: true });
  for (const f of readdirSync(land)) if (f !== 'land.json' && f !== 'made') linkSync(join(land, f), join(own, f));
  for (let i = Number(share); i < frames.length; i += workers) {
    const n = frames[i], file = join(out, `${String(n).padStart(6, '0')}.png`);
    if (existsSync(file)) continue;
    const v = shot.view(n / 24), to = v.at.map((c, k) => c - v.eye[k]), flat = Math.hypot(to[0], to[2]);
    writeFileSync(join(own, 'land.json'), JSON.stringify({ ...made, x: cx + v.eye[0], z: cz + v.eye[2], eye: v.eye[1], yaw: (Math.atan2(to[0], to[2]) * 180) / Math.PI, pitch: (Math.atan2(to[1], flat) * 180) / Math.PI, fire: [...made.fire.slice(0, 3), made.fire[3] * (v.fire ?? 1)] }));
    draw(options(['--land', own, '--out', file, '--fov', v.fov, '--hour', v.hour, '--world', v.world, '--weather', v.weather, '--foam', 'held', '--still', 0, '--size', rough ? '640x360' : size, '--fine', rough ? 1 : 2, '--frames', rough ? 8 : 10, ...Object.entries({ _LandClock: n / 24, ...v.set }).flatMap(([k, x]) => ['--set', `${k}=${x}`])].map(String)));
    if (!rough) rmSync(file.replace('.png', '.json'));
    const kept = join(tree, 'tools/sea-bench/build/behind');
    if (!rough && existsSync(kept) && share === '0') for (const f of readdirSync(kept).filter((k) => !k.includes('-')).slice(0, -12)) rmSync(join(kept, f), { recursive: true, force: true });
  }
  rmSync(own, { recursive: true });
} else {
  mkdirSync(land, { recursive: true });
  const asked = JSON.stringify(shot.land), kept = join(land, 'made');
  if (!existsSync(kept) || readFileSync(kept, 'utf8') !== asked) {
    const r = spawnSync('dotnet', ['core/Experiments/E1625/bin/Release/net8.0/e1625.dll', 'land', 'door', land, ...shot.land.map((w) => String(w).replace('<places>', places))], { cwd: tree, encoding: 'utf8' });
    if (r.status) throw new Error(r.stderr);
    writeFileSync(kept, asked);
  }
  if (!goOn) rmSync(out, { recursive: true, force: true });
  mkdirSync(out, { recursive: true });
  const began = Date.now(), run = (i) => new Promise((done) => {
    const p = spawn('node', [fileURLToPath(import.meta.url), name, '--places', places, '--workers', String(workers), '--size', size, '--share', String(i), ...(rough ? ['--rough'] : []), ...(chosen ? ['--frames', chosen] : [])], { cwd: tree, stdio: ['ignore', 'ignore', 'pipe'], env: { ...process.env, VOYAGE_FOAM: '6', LP_NUM_THREADS: String(Math.max(1, Math.floor(4 / workers))) } });
    let said = '';
    p.stderr.on('data', (d) => (said += d));
    p.on('close', (c) => {
      if (c !== 0) console.log(`voyage: a worker stopped: ${said.slice(0, 1500)}`);
      done(c === 0 ? undefined : i);
    });
  });
  const stopped = (await Promise.all(Array.from({ length: workers }, (_, i) => run(i)))).filter((i) => i !== undefined);
  for (const i of stopped) await run(i);
  console.log(`voyage: ${name}: ${readdirSync(out).length} of ${frames.length} pictures in ${out}, ${((Date.now() - began) / 1000 / frames.length).toFixed(2)} s a frame`);
  if (rough) spawnSync('python3', ['-c', `
import sys
from pathlib import Path
from PIL import Image
fs = sorted(Path(sys.argv[1]).glob('*.png'))
s = Image.new('RGB', (1920, 360 * -(-len(fs) // 3)))
for i, f in enumerate(fs): s.paste(Image.open(f), (i % 3 * 640, i // 3 * 360))
s.save(Path(sys.argv[1]) / 'sheet.jpg', quality=88)
`, out]);
}
