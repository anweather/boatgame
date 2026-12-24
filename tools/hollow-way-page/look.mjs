// Pictures and films of the way in, from a person's eyes, by the page itself in a headless browser (tools/hollow-way-page/out). Usage: node tools/hollow-way-page/look.mjs pictures <folder> [--only name,name] [--size 1280x720] | films <folder> [--only name] [--every seconds (one sheet of stills that far apart, not a film)].
import { execFileSync } from 'node:child_process';
import { mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { served } from '../walk-page/look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), views = JSON.parse(readFileSync(join(here, 'views.json'), 'utf8'));
const args = process.argv.slice(2), taken = (n, d) => (args.includes(n) ? args[args.indexOf(n) + 1] : d), [what, folder] = args, only = taken('--only')?.split(','), size = taken('--size', what === 'films' ? '960x540' : '1280x720').split('x').map(Number), scale = Number(taken('--scale', 1));

export async function opened({ size: [width, height] = size, scale: s = scale, standin = false, people = false, town = false } = {}) {
  const { chromium } = createRequire(import.meta.url)('playwright'), site = await served(join(here, 'out')), browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
  const page = await (await browser.newContext({ viewport: { width, height }, deviceScaleFactor: s })).newPage(), said = [];
  page.on('console', (m) => m.type() === 'error' && said.push(m.text()));
  page.on('pageerror', (e) => said.push(e.message));
  await page.addInitScript('window.keepsPicture = true');
  if (!town) await page.addInitScript('window.alone = true');
  if (standin) await page.addInitScript(readFileSync(join(here, '../walk-page/standin/room.js'), 'utf8'));
  await page.goto(site.at);
  await page.waitForFunction((p) => window.hollow?.trouble || (window.hollow?.ready && (!p || window.hollow.people)), people, { timeout: 25000 }).catch((e) => { throw new Error(`${said.join('\n')}\n${e.message}`); });
  await page.evaluate(() => window.hollow.state && (window.hollow.state.stopped = true));
  if (town) await page.waitForFunction(() => window.hollow.town, null, { timeout: 90000 }).catch((e) => { throw new Error(`the town: ${said.join('\n')}\n${e.message}`); });
  const trouble = await page.evaluate(() => window.hollow.trouble);
  if (trouble) said.push(trouble);
  await page.evaluate(() => {
    window.hollow.state.stopped = true;
    document.getElementById('first').remove();
  });
  return { page, said, close: async () => (await browser.close(), site.close()) };
}

async function pictures() {
  mkdirSync(folder, { recursive: true });
  const all = views.pictures.filter((v) => !only || only.includes(v.name)), far = all.filter((v) => v.eye[0] > 296), rest = all.filter((v) => v.eye[0] <= 296), lanes = [far, ...[0, 1, 2].map((k) => rest.filter((_, i) => i % 3 === k))].filter((l) => l.length);
  await Promise.all(lanes.map(async (lane) => {
    const { page, said, close } = await opened({ town: lane.some((v) => v.eye[0] > 296) });
    if (lane.some((v) => v.friend)) await page.waitForFunction(() => window.hollow.people, null, { timeout: 30000 });
    for (const v of lane) {
      const t = await page.evaluate((view) => {
        const { state, body, rock, frame, sized, v3 } = window.hollow, h = window.hollow, from = performance.now();
        sized();
        Object.assign(body, { at: v3([view.eye[0], view.eye[1] - 1.6, view.eye[2]]), high: view.high ?? 1.72, turned: view.turned ?? 0 });
        body.climbed = view.climbed ?? 0;
        Object.assign(state, { grips: null, trails: 0, pose: { eye: view.eye, yaw: (view.yaw * Math.PI) / 180, pitch: ((view.pitch ?? 0) * Math.PI) / 180, torch: view.torch !== 0 }, torch: view.torch === 0 ? 0 : 500, clock: 3.4 + view.eye[0], shaft: view.shaft ?? 0.9, stones: view.stones ?? [] });
        h.together?.friends.clear();
        if (view.friend) {
          const [x, y, z, turn, doing, tall] = view.friend, f = h.together.makes(h.folk, 1), said = { at: [x, y, z], yaw: (turn * Math.PI) / 180, pitch: 0, doing, who: 1, waves: 0, torch: 1, tall, laid: [], high: 0.42 };
          for (let i = 0; i < 40; i++) f.heard({ ...said, s: i / 30 }, h.together.clock() - 1.4 + i / 30);
          h.together.friends.set('friend', f);
        }
        body.holds = view.hold ? rock.net.holds.find((x) => x.name === view.hold) : null;
        body.teeth = !!view.hold;
        frame(2);
        frame(2);
        if (view.eye[0] > 296) for (let i = 0; i < 3; i++) frame(2);
        return Math.round(performance.now() - from);
      }, v);
      await page.locator('#view').screenshot({ path: join(folder, `${v.name}.png`), timeout: 60000 });
      console.log(`${v.name}: ${t} ms, ${await page.evaluate(() => `${Math.round(window.hollow.cave.counted.triangles / 1000)} thousand triangles, ${window.hollow.cave.counted.draws} draws`)}`);
    }
    if (said.length) console.log(said.join('\n').slice(0, 3000));
    await close();
  }));
}

async function films() {
  mkdirSync(folder, { recursive: true });
  const all = views.films.filter((v) => !only || only.includes(v.name)), seldom = Number(taken('--every', 0)), rate = seldom ? 1 / seldom : 24;
  await Promise.all(all.map(async (film) => {
    const work = mkdtempSync(join(tmpdir(), 'hollow-film-')), { page, said, close } = await opened({ town: !!film.town });
    await page.evaluate((f) => {
      const h = window.hollow, { state, body, v3 } = h;
      h.sized();
      body.at = v3(f.from);
      Object.assign(state, { walking: true, torch: f.torch ?? 600, yaw: (f.yaw * Math.PI) / 180, pitch: 0, eyeY: undefined, exposure: f.torch === 0 ? 1.2 : 3 });
      const w = h.walker();
      w.yaw = state.yaw;
      for (const leg of f.through) Array.isArray(leg) ? w.To_Single_Single_Single(...leg) : w.Through(leg, false);
      state.film = w;
      state.filmsTown = !!f.town;
      state.nod = (t) => 0.1 * Math.sin(t * 0.5) * Math.sin(t * 0.21) - 0.06;
      for (let i = 0; i < 30 * (f.skip ?? 0); i++) h.step(1 / 30);
    }, film);
    const frames = Math.round(film.seconds * rate);
    for (let i = 0; i < frames; i++) {
      const picture = await page.evaluate((dt) => {
        const h = window.hollow;
        for (let left = dt; left > 1e-4; left -= 1 / 24) {
          if (!h.town?.inside) h.step(Math.min(left, 1 / 24));
          h.goesOut();
        }
        if (h.town?.inside) h.town.all.state.yaw += dt * 0.06;
        h.frame(dt);
        return document.getElementById('view').toDataURL('image/jpeg', 0.92);
      }, 1 / rate);
      writeFileSync(join(work, `${String(i).padStart(5, '0')}.jpg`), Buffer.from(picture.split(',')[1], 'base64'));
    }
    if (seldom) execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-i', join(work, '%05d.jpg'), '-vf', 'scale=400:-1,tile=4x5', '-frames:v', '1', join(folder, `${film.name}.jpg`)]);
    else execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', String(rate), '-i', join(work, '%05d.jpg'), '-c:v', 'libx264', '-crf', '24', '-pix_fmt', 'yuv420p', join(folder, `${film.name}.mp4`)]);
    console.log(`${film.name}: ${frames} pictures, at ${await page.evaluate(() => window.hollow.arr(window.hollow.body.at).map((v) => v.toFixed(1)).join(', '))}${said.length ? `\n${said.join('\n')}` : ''}`);
    rmSync(work, { recursive: true });
    await close();
  }));
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) await (what === 'films' ? films() : pictures());
