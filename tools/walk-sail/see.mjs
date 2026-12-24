// Opens the page one sails on and plays it by script, for its pictures and its tests: walks to the raft, takes hold, steers for the smoke, and photographs what stands before the eye at the seconds asked for. Usage: node tools/walk-sail/see.mjs <folder> [--phone] [--at 5,60,150 (seconds of sailing)] [--look 0,30 (degrees aside)] [--until 420] [--quick 20 (times as fast, unseen in between)] [--put 250,480,-127 (begins there in the world, bows that way)] [--slow 4 (the processor slowed)]
import { createRequire } from 'node:module';
import { createReadStream, existsSync, mkdirSync, statSync } from 'node:fs';
import { createServer } from 'node:http';
import { dirname, extname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), kinds = { '.html': 'text/html', '.js': 'text/javascript', '.css': 'text/css', '.json': 'application/json', '.jpg': 'image/jpeg' };

export function served(folder = join(here, 'out'), port = 0) {
  const site = createServer((q, r) => {
    const file = join(folder, decodeURIComponent(new URL(q.url, 'http://x').pathname).replace(/\/$/, '/index.html'));
    if (!file.startsWith(folder) || !existsSync(file) || !statSync(file).isFile()) return void r.writeHead(404).end();
    r.writeHead(200, { 'content-type': kinds[extname(file)] ?? 'application/octet-stream', 'cache-control': 'no-store', 'content-security-policy': "script-src 'self' 'wasm-unsafe-eval'; worker-src 'self' blob:" });
    createReadStream(file).pipe(r);
  });
  return new Promise((r) => site.listen(port, '127.0.0.1', () => r({ at: `http://127.0.0.1:${site.address().port}/`, close: () => site.close() })));
}

export async function opened({ phone = false, size = phone ? [390, 844] : [1280, 720], scale = 1, slow = 0, share = 1, hash = 'debug,crossing' } = {}) {
  const { chromium } = createRequire(import.meta.url)('playwright'), site = await served(), browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
  const context = await browser.newContext({ viewport: { width: size[0], height: size[1] }, hasTouch: phone, isMobile: phone, deviceScaleFactor: scale }), page = await context.newPage(), said = [];
  page.on('console', (m) => m.type() === 'error' && said.push(m.text()));
  page.on('pageerror', (e) => said.push(`${e.message} ${e.stack?.split('\n')[1] ?? ''}`));
  await page.goto(`${site.at}#${hash}`);
  await page.waitForFunction(() => !document.getElementById('go').disabled || document.getElementById('trouble').classList.contains('on'), null, { timeout: 90000 }).catch((e) => said.push(e.message));
  await page.evaluate((s) => Object.assign(window.sailing.state, { share: s, fixed: true }), share);
  if (slow) await (await context.newCDPSession(page)).send('Emulation.setCPUThrottlingRate', { rate: slow });
  return { page, said, at: site.at, close: async () => (await browser.close(), site.close()) };
}

export const helm = () => {
  const { state, me, keys, crossing } = window.sailing, d = state.said;
  if (!d || !me.holds) return;
  const [hx, hz] = crossing.home.dockHead, [sx, sz] = crossing.home.seaWay, far = Math.hypot(hx - d[0], hz - d[2]), mark = far > 60 ? [hx + sx * 14, hz + sz * 14] : [hx + sx * 3.4, hz + sz * 3.4], q = d.subarray(3, 7), fx = 2 * (q[0] * q[2] + q[1] * q[3]), fz = 1 - 2 * (q[0] * q[0] + q[1] * q[1]);
  const going = Math.hypot(d[7], d[9]) > 0.6 ? Math.atan2(d[7], d[9]) : Math.atan2(fx, fz), to = Math.atan2(mark[0] - d[0], mark[1] - d[2]), off = (Math.atan2(Math.sin(to - going), Math.cos(to - going)) * 180) / Math.PI, wants = Math.max(-30, Math.min(30, off * 0.9 - d[28] * 45));
  for (const [k, on] of [['KeyD', wants - d[16] > 3], ['KeyA', wants - d[16] < -3], ['KeyW', d[29] - d[17] > 4], ['KeyS', d[29] - d[17] < -4]]) on ? keys.add(k) : keys.delete(k);
};

export async function boarded(page) {
  await page.evaluate(() => document.getElementById('go').click());
  await page.evaluate(() => {
    const { me, state } = window.sailing;
    Object.assign(me, { on: 'raft', local: [0.3, 0.02, -1.3], raftYaw: null });
  });
  await page.waitForTimeout(700);
  await page.evaluate(() => window.sailing.takes());
}

async function main() {
  const args = process.argv.slice(2), flag = (n) => args.includes(`--${n}`) && args.splice(args.indexOf(`--${n}`), 1).length > 0, taken = (n, d) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : d);
  const phone = flag('phone'), at = taken('at', '5').split(',').map(Number), looks = taken('look', '0').split(',').map(Number), quick = Number(taken('quick', 1)), put = taken('put'), share = Number(taken('share', phone ? 1 : 0.75)), [folder] = args;
  mkdirSync(folder, { recursive: true });
  const { page, said, close } = await opened({ phone, share });
  if (said.length) console.log(said.join('\n').slice(0, 3000));
  await page.screenshot({ path: join(folder, 'start.png'), timeout: 60000 });
  await boarded(page);
  if (put) await page.evaluate((p) => window.sailing.worker.postMessage({ puts: p }), put.split(',').map(Number));
  await page.addStyleTag({ content: '#debug{display:none!important}' });
  await page.evaluate(([f, q]) => {
    const steers = new Function(`return (${f})`)(), { worker, state } = window.sailing, post = worker.postMessage.bind(worker);
    worker.postMessage = (m, t) => post(m.seconds === undefined ? m : { ...m, seconds: Math.min(0.29, m.seconds * q) }, t);
    state.from = state.time;
    setInterval(steers, 60);
  }, [helm.toString(), quick]).catch(() => null);
  for (const second of at) {
    await page.evaluate(() => (window.sailing.state.blind = true));
    await page.waitForFunction((s) => window.sailing.state.time - window.sailing.state.from >= s, second, { timeout: 110000, polling: 50 }).catch(() => console.log(`never came to ${second} s`));
    await page.evaluate(() => (window.sailing.state.blind = false));
    for (const aside of looks) {
      const facts = await page.evaluate(async (a) => {
        const { me, state, here } = window.sailing;
        me.yaw = state.pose.yaw + (a * Math.PI) / 180;
        me.pitch = 0.0;
        for (let i = 0; i < 3; i++) await new Promise((r) => requestAnimationFrame(r));
        const d = state.said;
        return `${here.key} ${me.on} at ${d[0].toFixed(0)},${d[2].toFixed(0)} ${Math.hypot(d[7], d[9]).toFixed(1)} m/s oar ${d[16].toFixed(0)} sheet ${d[17].toFixed(0)} best ${d[29].toFixed(0)} shiver ${d[21].toFixed(2)}, ${Math.round(here.drawn.counted.triangles)} triangles ${here.drawn.counted.draws} draws, page ${state.ms.toFixed(0)} ms raft ${state.spent.toFixed(1)} ms, late ${state.late}`;
      }, aside);
      const file = join(folder, `s${second}${looks.length > 1 ? `-${aside}` : ''}.png`);
      await page.screenshot({ path: file, timeout: 60000 });
      console.log(`${second} s, ${aside} aside: ${facts}`);
    }
  }
  if (said.length) console.log(said.join('\n').slice(0, 3000));
  await close();
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) await main();
