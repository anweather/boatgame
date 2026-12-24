// Pictures and films of the black river from a person's eyes on the raft, by the page itself in a headless browser (tools/black-river-page/out). Usage: node tools/black-river-page/look.mjs pictures <folder> [--only name,name] [--size 1280x720] | films <folder> [--only name] [--every seconds (one sheet of stills that far apart, not a film)] [--size 960x540].
import { execFileSync } from 'node:child_process';
import { mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { served } from '../walk-page/look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), views = JSON.parse(readFileSync(join(here, 'views.json'), 'utf8'));
const args = process.argv.slice(2), taken = (n, d) => (args.includes(n) ? args[args.indexOf(n) + 1] : d), [what, folder] = args, only = taken('--only')?.split(','), size = taken('--size', what === 'films' ? '960x540' : '1280x720').split('x').map(Number), scale = Number(taken('--scale', 1));

export async function opened({ size: [width, height] = size, scale: s = scale, standin = false, people = false } = {}) {
  const { chromium } = createRequire(import.meta.url)('playwright'), site = await served(join(here, 'out')), browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
  const page = await (await browser.newContext({ viewport: { width, height }, deviceScaleFactor: s })).newPage(), said = [];
  page.on('console', (m) => m.type() === 'error' && said.push(m.text()));
  page.on('pageerror', (e) => said.push(e.message));
  await page.addInitScript('window.keepsPicture = true');
  if (standin) await page.addInitScript(readFileSync(join(here, '../walk-page/standin/room.js'), 'utf8'));
  await page.goto(site.at);
  await page.waitForFunction((p) => window.black?.trouble || (window.black?.ready && (!p || window.black.people)), people, { timeout: 60000 }).catch((e) => { throw new Error(`${said.join('\n')}\n${e.message}`); });
  const trouble = await page.evaluate(() => window.black.trouble);
  if (trouble) throw new Error(trouble);
  await page.evaluate(() => {
    window.black.state.stopped = true;
    document.getElementById('first').remove();
  });
  return { page, said, close: async () => (await browser.close(), site.close()) };
}

async function pictures() {
  mkdirSync(folder, { recursive: true });
  const all = views.pictures.filter((v) => !only || only.includes(v.name)), lanes = [0, 1, 2].map((k) => all.filter((_, i) => i % 3 === k)).filter((l) => l.length);
  await Promise.all(lanes.map(async (lane) => {
    const { page, said, close } = await opened();
    if (lane.some((v) => v.friend || v.town)) await page.waitForFunction((t) => window.black.people && (!t || window.black.town || !window.black.awaits), lane.some((v) => v.town), { timeout: 40000 });
    for (const v of lane) {
      const t = await page.evaluate((view) => {
        const h = window.black, { state, crew, raft, lamp, run, step, frame, sized, v3 } = h, from = performance.now(), [x, z, turn] = view.raft, rad = Math.PI / 180;
        sized();
        Object.assign(raft, { at: v3([x, run.Level(x, view.y ?? 1.5, z), z]), yaw: turn * rad, spin: 0, mast: view.mast ?? 0, mastBroken: !!view.broken, tied: !!view.tied, half: !!view.half, over: !!view.half, falls: 0, lean: 0, dip: 0, knocked: 0 });
        Object.assign(raft.vel, { x: 0, y: 0 });
        if (view.tied) raft.horn = v3(view.tied);
        const held = view.held ?? [0, 0];
        Object.assign(lamp, { lit: view.lit !== 0, lost: !!view.half, holder: held.includes(1) ? crew : null, hangs: !view.lies, lies: v3([view.lies?.[0] ?? 0, 0, view.lies?.[1] ?? 0]) });
        Object.assign(crew, { on: v3([view.on?.[0] ?? 0, 0, view.on?.[1] ?? -0.7]), left: held[0], right: held[1], polesFree: !held.includes(2), paddleFree: !held.includes(3), ropeFree: !held.includes(4), high: view.high ?? 1.72, yaw: view.yaw * rad, pitch: (view.pitch ?? 0) * rad, beat: 0, where: view.feet ? 1 : 0 });
        crew.body.high = view.high ?? 1.72;
        if (view.feet) Object.assign(crew.body, { at: v3(view.feet), high: 1.72, swims: false, grounded: true });
        Object.assign(state, { yaw: view.yaw * rad, pitch: (view.pitch ?? 0) * rad, walking: false, clock: 20 + Math.abs(x), torch: view.torch ? 500 : 0, touch: view.lit === 0 ? 0.05 : 0, roll: 0, eyeY: undefined, shake: 0 });
        h.mates.splice(1);
        h.together?.friends.clear();
        if (view.friend) {
          const [fx, fz, fyaw, high, l, r, does] = view.friend;
          h.together.hears('friend', { who: 1, at: [0, 0, 0], on: [fx, fz], look: [fyaw * rad, 0], high: high, held: [l, r], where: 0, gear: [-2, 1, 1, 0, 0, 0, 0, 0, 0], asks: [0, 0, 0, 0, 0], long: 0, raft: [] });
          const m = h.mates[1];
          Object.assign(m, { yaw: fyaw * rad, does: does ?? 0, beat: 0.3 });
          if (l === 1 || r === 1) lamp.holder = m;
          if (does === 4) m.hold = v3([raft.Out(fx, 0, fz).x, raft.at.y + (view.roof ?? 0.6), raft.Out(fx, 0, fz).z]);
          for (let i = 0; i < 40; i++) h.together.shown(1 / 30);
        }
        if (view.works) {
          const a = { ahead: 1, side: 0, yaw: view.yaw * rad, pitch: (view.pitch ?? 0) * rad, left: true, right: true, jump: false };
          for (let i = 0; i < 18; i++) crew.Step(1 / 30, a);
          crew.high = view.high ?? crew.high;
        }
        for (let i = 0; i < 90; i++) step(1 / 15);
        state.exposure = 0;
        frame(9);
        frame(9);
        return Math.round(performance.now() - from);
      }, v);
      await page.locator('#view').screenshot({ path: join(folder, `${v.name}.png`), timeout: 60000 });
      console.log(`${v.name}: ${t} ms, ${await page.evaluate(() => `${Math.round(window.black.river.counted.triangles / 1000)} thousand triangles, ${window.black.river.counted.draws} draws`)}`);
    }
    if (said.length) console.log(said.join('\n').slice(0, 3000));
    await close();
  }));
}

async function films() {
  mkdirSync(folder, { recursive: true });
  const all = views.films.filter((v) => !only || only.includes(v.name)), seldom = Number(taken('--every', 0)), rate = seldom ? 1 / seldom : 24;
  await Promise.all(all.map(async (film) => {
    const work = mkdtempSync(join(tmpdir(), 'river-film-')), { page, said, close } = await opened({ people: true });
    await page.waitForFunction(() => window.black.town || window.black.trouble || !window.black.awaits, null, { timeout: 40000 });
    await page.evaluate((f) => {
      const h = window.black, { state, crew, raft, run, v3 } = h, w = h.pilot(h.BlackRiver$[f.way ?? 'RightWay']);
      h.sized();
      if (f.from) {
        const [x, z, turn] = f.from;
        Object.assign(raft, { at: v3([x, run.Level(x, 1.5, z), z]), yaw: (turn * Math.PI) / 180, mast: 0 });
        w.yaw = state.yaw = raft.yaw;
        w.leg = f.leg ?? 0;
      }
      Object.assign(state, { walking: true, film: w });
      state.nods = (t) => [0.34 * Math.sin(t * 0.23) * Math.sin(t * 0.09 + 1), 0.13 * Math.sin(t * 0.31) * Math.sin(t * 0.13)];
      for (let i = 0; i < 30 * (f.skip ?? 0); i++) h.step(1 / 30);
    }, film);
    const frames = Math.round(film.seconds * rate);
    let i = 0;
    for (; i < frames; i++) {
      const picture = await page.evaluate((dt) => {
        const h = window.black;
        for (let left = dt; left > 1e-4; left -= 1 / 24) h.step(Math.min(left, 1 / 24));
        h.frame(Math.min(dt, 1));
        return document.getElementById('view').toDataURL('image/jpeg', 0.9);
      }, 1 / rate);
      writeFileSync(join(work, `${String(i).padStart(5, '0')}.jpg`), Buffer.from(picture.split(',')[1], 'base64'));
    }
    if (seldom >= 1) execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-i', join(work, '%05d.jpg'), '-vf', 'scale=480:-1,tile=5x6', join(folder, `${film.name}-%d.jpg`)]);
    else execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', String(rate), '-i', join(work, '%05d.jpg'), '-c:v', 'libx264', '-crf', '25', '-pix_fmt', 'yuv420p', join(folder, `${film.name}.mp4`)]);
    console.log(`${film.name}: ${i} pictures, at ${await page.evaluate(() => window.black.arr(window.black.raft.at).map((v) => v.toFixed(1)).join(', '))}${said.length ? `\n${said.join('\n')}` : ''}`);
    rmSync(work, { recursive: true });
    await close();
  }));
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) await (what === 'films' ? films() : pictures());
