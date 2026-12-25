// Looks at the made page through a headless browser and takes its pictures: each way at 1.5, 4 and 9 m, by evening and by night, or any others asked for. A picture is `name:way:who:metres:second[:options]`: the way 1 to 4, whose face is looked at, from how far (in front of the fire's side of them), at which second of the talk; options by commas: night, aside=<degrees the look is off them>, hand=<seconds the hand has been up>, walks (past them, from the side), round=<degrees round them>, at=<x>/<z> (stand there instead), back=<seconds> (turned away for as long). Usage: node tools/three-ways-to-speak/look.mjs <folder> [--out made page] [--size 1920x1080] <picture> ...
import { createServer } from 'node:http';
import { existsSync, mkdirSync, readFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { dirname, extname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), kinds = { '.html': 'text/html', '.js': 'text/javascript', '.css': 'text/css', '.json': 'application/json', '.webp': 'image/webp' };

export function served(folder) {
  return new Promise((done) => {
    const s = createServer((q, r) => {
      const file = join(folder, decodeURIComponent(new URL(q.url, 'http://x').pathname).replace(/\/$/, '/index.html'));
      if (!existsSync(file)) return void r.writeHead(404).end();
      r.writeHead(200, { 'content-type': kinds[extname(file)] ?? 'application/octet-stream' }).end(readFileSync(file));
    }).listen(0, '127.0.0.1', () => done({ at: `http://127.0.0.1:${s.address().port}/`, close: () => s.close() }));
  });
}

export async function opened(folder, size) {
  const { chromium } = createRequire(import.meta.url)('playwright'), site = await served(folder), browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
  const page = await browser.newPage({ viewport: { width: size[0], height: size[1] } }), said = [];
  page.on('console', (m) => ['error', 'warning'].includes(m.type()) && !/GPU stall|swiftshader/i.test(m.text()) && said.push(m.text()));
  page.on('pageerror', (e) => said.push(e.message));
  page.on('request', (q) => !q.url().startsWith(site.at) && !/^(data|blob):/.test(q.url()) && said.push(`asked elsewhere: ${q.url()}`));
  await page.goto(site.at);
  await page.waitForFunction(() => window.ways?.state.ready || /did not come/.test(document.getElementById('wait-said').textContent), null, { timeout: 100000 });
  await page.evaluate(() => (window.ways.state.stops = true));
  return { page, said, close: async () => (await browser.close(), site.close()) };
}

export function posed({ way, who, far, second, ...o }) {
  const { state, made, toWay, ticks } = window.ways, { cast } = made;
  made.anew();
  const { listens, round: r } = made, p = r.by[who];
  toWay(way - 1);
  state.night = state.wantNight = o.night ? 1 : 0;
  const turn = p.turn + ((Number(o.round) || 0) * Math.PI) / 180, [x, z] = o.at ? o.at.split('/').map(Number) : [p.stands[0] + Math.sin(turn) * far, p.stands[2] + Math.cos(turn) * far], eye = [x, made.body.floor(x, z, p.stands[1] + 1) + 1.6, z];
  const aimed = () => {
    const back = Number(o.back) > second - r.now, on = o.walks ? (r.now - second) * 1.4 : 0, from = [eye[0] + on * Math.cos(turn), eye[1], eye[2] - on * Math.sin(turn)], d = p.hang.map((v, i) => v - from[i]);
    return { eye: from, yaw: Math.atan2(d[0], d[2]) + ((Number(o.aside) || 0) * Math.PI) / 180 + (back ? 2.45 : 0), pitch: back ? 0 : Math.atan2(d[1], Math.hypot(d[0], d[2])) };
  };
  const goes = (dt) => {
    const a = aimed(), left = second - r.now, me = { ...a, hand: !!o.hand && left <= Number(o.hand) };
    r.step(dt, me);
    made.writes();
    listens.step(dt, r, me);
    const speaks = way === 3 ? r.lines.find((l) => !r.over(l) && (l.to === 'me' || listens.follows === l.circle)) : null;
    for (const f of cast.step(dt, r, me, speaks?.who ?? null)) f.head ?? f.lay(new Float32Array(400), 0);
    made.own.step(dt, { at: [eye[0], eye[1] - 1.6, eye[2]], ...a, moved: 0, runs: false, hand: me.hand });
  };
  while (r.now < second - 0.5) goes(1 / 30);
  state.hand = !!o.hand;
  for (let i = 0; i < 9; i++) {
    state.held = aimed();
    ticks(1 / 18, performance.now());
  }
  for (let i = 0; i < 60 && state.left; i++) ticks(0, performance.now());
  return { now: r.now, said: r.lines.filter((l) => !r.over(l)).map((l) => `${l.who.name}: ${l.text}`), drawn: made.drawn.counted };
}

async function main() {
  const args = process.argv.slice(2), taken = (n) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : undefined), out = resolve(taken('out') ?? join(here, 'out')), size = (taken('size') ?? '1920x1080').split('x').map(Number), [folder, ...asked] = args;
  mkdirSync(folder, { recursive: true });
  const all = asked.map((a) => {
    const [name, way, who, far, second, more = ''] = a.split(':');
    return { name, way: Number(way), who, far: Number(far), second: Number(second), ...Object.fromEntries(more.split(',').filter(Boolean).map((m) => [m.split('=')[0], m.split('=')[1] ?? true])) };
  }).sort((a, b) => a.second - b.second), lanes = Math.min(3, all.length);
  await Promise.all(Array.from({ length: lanes }, async (_, i) => {
    const { page, said, close } = await opened(out, size);
    for (const one of all.filter((_, k) => k % lanes === i)) {
      const facts = await page.evaluate(posed, one).catch((e) => ({ failed: e.message }));
      await page.screenshot({ path: join(folder, `${one.name}.png`), timeout: 60000 });
      console.log(`look: ${one.name}: ${JSON.stringify(facts)}`);
    }
    if (said.length) console.log(`look: the page said: ${[...new Set(said)].join('\n').slice(0, 1500)}`);
    await close();
  }));
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) await main();
