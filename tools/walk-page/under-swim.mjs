// Swims the reef page by its own keys as somebody would, from the beach to the edge and back up, writes what happened each second (how deep, how much breath, what is near) and, with --film, a film of it. Usage: node tools/walk-page/under-swim.mjs <folder> [--film] [--hour 0.5] [--size 960x540] [--rate 24] [--out made page's folder] [--script script] [--seconds 60]; a script is `seconds keys yaw pitch` joined by commas, yaw in degrees from the way out to sea.
import { execFileSync } from 'node:child_process';
import { mkdirSync, rmSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from './look.mjs';

const here = dirname(fileURLToPath(import.meta.url));
export const Tour = '3 W 0 -4,6 W 0 -10,4 W 4 -34,9 W+S 10 -12,4 W 24 4,5 W -4 -6,3 - -30 30,6 W+S -10 -12,3 W 0 45,4 Space 0 20,3 - 6 2';

export async function swum(page, { script = Tour, rate = 24, hour = 0.5, begins = null, clock = 2400, shot = null, endless = false }) {
  await page.evaluate(({ hour, begins, clock, endless }) => {
    const w = window.walk, { under } = w.drawn, [ix, iz] = under.said.inland;
    window.swims = { now: performance.now(), clock, frames: [] };
    window.requestAnimationFrame = (f) => window.swims.frames.push(f);
    Date.now = () => window.swims.clock * 1000;
    Object.assign(w.state, { t: hour, want: hour, share: 1, sure: true });
    w.state.out = Math.atan2(-ix, -iz);
    if (begins) {
      const [sx, , sz] = under.said.shore;
      w.body.set(sx - ix * begins[0] + iz * begins[1], begins[2] ?? undefined, sz - iz * begins[0] - ix * begins[1]);
    }
    if (endless) w.diver.endless = true;
  }, { hour, begins, clock, endless });
  await page.waitForTimeout(80);
  const said = [];
  let frame = 0, yaw = 0, pitch = 0;
  for (const part of script.split(',')) {
    const [seconds, keys, toYaw, toPitch] = part.trim().split(' '), n = Math.round(Number(seconds) * rate);
    for (let i = 0; i < n; i++, frame++) {
      yaw += (Number(toYaw) - yaw) * Math.min(1, 2.2 / rate);
      pitch += (Number(toPitch) - pitch) * Math.min(1, 2.6 / rate);
      const now = await page.evaluate(({ keys, yaw, pitch, rate }) => {
        const w = window.walk, s = window.swims, held = { W: 'KeyW', S: 'ShiftLeft', A: 'KeyA', D: 'KeyD', Space: 'Space' };
        w.state.keys.clear();
        for (const k of keys.split('+')) if (held[k]) w.state.keys.add(held[k]);
        Object.assign(w.state, { yaw: w.state.out + (yaw * Math.PI) / 180, pitch: (pitch * Math.PI) / 180, share: 1 });
        s.now += 1000 / rate;
        s.clock += 1 / rate;
        for (const f of s.frames.splice(0)) f(s.now);
        const { under } = w.drawn, e = under.eye;
        return { eye: e.map((v) => Math.round(v * 100) / 100), deep: Math.round(under.depth * 100) / 100, bed: Math.round(under.bedAt(e[0], e[2]) * 100) / 100, breath: Math.round(w.diver.breath * 100) / 100, dives: w.diver.dives, stands: w.body.stands, bubbles: under.bubbles.length, triangles: Math.round(w.drawn.counted.triangles), draws: w.drawn.counted.draws, dark: Math.round(under.dark * 100) / 100, near: under.shoals?.near?.map((o) => [o.name, Math.round(Math.min(...o.at.map((p) => Math.hypot(p.x - e[0], p.y - e[1], p.z - e[2]))) * 10) / 10]) };
      }, { keys, yaw, pitch, rate });
      if (frame % rate === 0) said.push({ second: frame / rate, ...now });
      if (shot) await shot(frame);
    }
  }
  return said;
}

async function main() {
  const args = process.argv.slice(2), taken = (n) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : undefined), flag = (n) => args.includes(`--${n}`) && args.splice(args.indexOf(`--${n}`), 1).length > 0;
  const film = flag('film'), endless = flag('endless'), hour = Number(taken('hour') ?? 0.5), size = (taken('size') ?? (film ? '960x540' : '320x180')).split('x').map(Number), rate = Number(taken('rate') ?? 24), out = resolve(taken('out') ?? join(here, 'out-under')), script = taken('script'), begins = taken('begins')?.split(',').map(Number), clock = Number(taken('clock') ?? 2400), folder = resolve(args[0]), frames = join(folder, 'frames');
  mkdirSync(frames, { recursive: true });
  const { page, said, close } = await opened(out, 'the-reef', { size });
  await page.addStyleTag({ content: '#bar,#hint,#debug,#birds,#house{display:none!important}' });
  const told = await swum(page, { script, rate, hour, begins, clock, endless, shot: film ? (i) => page.screenshot({ path: join(frames, `${String(i).padStart(5, '0')}.jpg`), type: 'jpeg', quality: 92, timeout: 60000 }) : null });
  writeFileSync(join(folder, 'swim.json'), JSON.stringify(told));
  for (const t of told) console.log(`${t.second} s: ${t.deep} m under of ${t.bed}, breath ${t.breath}, dark ${t.dark}, ${t.dives ? 'dives' : t.stands ? 'stands' : 'swims'}, ${t.triangles.toLocaleString('en')} in ${t.draws}, ${t.bubbles} bubbles; ${(t.near ?? []).map((n) => n.join(' ')).join(', ')}`);
  if (said.length) console.log([...new Set(said)].join('\n').slice(0, 1500));
  await close();
  if (!film) return;
  execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', String(rate), '-i', join(frames, '%05d.jpg'), '-c:v', 'libx264', '-crf', '26', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', join(folder, 'swim.mp4')]);
  rmSync(frames, { recursive: true });
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) await main();
