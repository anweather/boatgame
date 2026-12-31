// What the phone tools share: the made page of the crossing opened as a phone of 390 by 844 opens it, with the books of hooks.js kept from the first call, each program known by its shader's name, and the four places of the speed test to stand in. The page is tools/walk-sail/out with this branch's own files laid over it.
import { execFileSync } from 'node:child_process';
import { cpSync, existsSync, mkdirSync, readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { served } from '../../walk-sail/see.mjs';

export const here = dirname(fileURLToPath(import.meta.url)), root = join(here, '../../..'), Phone = [390, 844], Places = ['cay', 'sea', 'dock', 'fire'], Further = ['pier', 'street', 'mole', 'furnace', 'quay', 'way', 'far', 'lane'];
const made = join(root, 'tools/walk-sail/out'), own = ['tools/walk-page/page', 'tools/walk-sail/page'];

export function laid({ from = null, to = join(here, 'out') } = {}) {
  if (!existsSync(join(made, 'the-cay'))) throw new Error('make the page first: node tools/walk-sail/make.mjs');
  if (!existsSync(join(to, 'the-cay')) || !existsSync(join(to, 'cap-landing')) || !existsSync(join(to, 'cone-landing')) || !existsSync(join(to, 'salt-quarter'))) {
    mkdirSync(to, { recursive: true });
    cpSync(made, to, { recursive: true, filter: (f) => !/((?<!cap-|cone-)landing|(?<!salt-)quarter|garden|cap-wood|greylag|gorge|bones|evening-door|fjord-town)(\/|$)/.test(f.slice(made.length)) });
  }
  const work = join(here, 'build', from ? 'was' : 'now');
  rmSync(work, { recursive: true, force: true });
  mkdirSync(work, { recursive: true });
  if (from) execFileSync('sh', ['-c', `git archive ${from} ${own.join(' ')} | tar x -C "${work}"`], { cwd: root });
  else for (const f of own) cpSync(join(root, f), join(work, f), { recursive: true });
  for (const folder of own) for (const f of readdirSync(join(work, folder))) if (/\.(js|html)$/.test(f)) cpSync(join(work, folder, f), join(to, f));
  if (from) cpSync(join(root, own[0], 'speed.js'), join(to, 'speed.js'));
  const css = [join(work, own[0], 'page.css'), join(work, own[1], 'sail.css'), join(work, own[1], 'morning.css')].map((f) => readFileSync(f, 'utf8')).join('');
  writeFileSync(join(to, 'page.css'), css);
  return to;
}

async function loads(page, test) {
  for (let i = 0; i < 3000; i++) if (await page.evaluate(`(async () => { for (let i = 0; i < 5; i++) await window.pump('timers'); return !!(${test})(); })()`)) return;
  throw new Error(`the page did not load: ${test} ${await page.evaluate(() => JSON.stringify([window.walk?.state.walking, window.walk?.key, document.getElementById('trouble-said')?.textContent, window.held.timers.length, !!window.walk?.voyage]))}`);
}

function goesFurther() {
  const { through: t } = window, lands = async (key, off, [x, z]) => {
    const { voyage: v } = t;
    if (v.key === key) return;
    if (v.key !== 'home-village') await t.dock();
    v.ways.lays?.(key);
    await v.brings(key);
    const f = v.frames[key], [a, b] = f.world(f.middle[0], f.middle[1] - off);
    if (!v.on) v.boards(v.pose.out([0.3, 0.02, -1.3]), [0.3, 0.02, -1.3]);
    v.worker.postMessage({ castOff: true, puts: [a, b, (f.turn * 180) / Math.PI] });
    for (let i = 0; i < 100 && v.key !== key; i++) await new Promise((r) => setTimeout(r, 100));
    const at = v.pose.out(v.local);
    v.here.body.set(x, undefined, z);
    v.leaves(at);
    v.moors();
  }, stands = async (at, to, hour) => {
    t.stands(...at, to, hour);
    for (let i = 0; i < 100 && !t.walk.life; i++) await new Promise((r) => setTimeout(r, 100));
    t.walk.state.pitch = 0.05;
  };
  t.pier = async () => (await lands('cap-landing', 12, [299.6, 100.5]), await stands([299.6, 100.5], [300, 165], 0.5));
  t.street = async () => (await t.pier(), t.stands(300, 150, [300, 200], 1));
  t.mole = async () => (await lands('cone-landing', 12, [449.6, 262]), await stands([449.6, 262], [450, 330], 0.5));
  t.furnace = async () => (await t.mole(), t.stands(452, 300, [458, 330], 1));
  t.lane = () => t.far('salt-quarter');
  t.far = async (key = 'cone-landing') => {
    await t.dock();
    const { voyage: v } = t, [x, z] = v.frame.here(...v.headOf(key)), at = v.here.body.at;
    for (let i = 0; i < 100 && !v.ways?.seen; i++) await new Promise((r) => setTimeout(r, 100));
    t.farTo = [x, z];
    Object.assign(t.walk.state, { yaw: Math.atan2(x - at[0], z - at[2]), pitch: 0.05 });
  };
  t.quay = async () => (await lands('salt-quarter', 12, [239, 66]), await stands([239, 66], [241, 120], 0.5));
  t.way = async () => (await t.quay(), t.stands(240, 90, [240, 180], 1));
  const steps = t.step.bind(t);
  t.step = () => {
    const to = { pier: [300, 165], street: [300, 260], mole: [450, 330], furnace: [458, 400], quay: [241, 120], way: [240, 180], far: t.farTo, lane: t.farTo }[t.now];
    if (!to) return steps();
    if (!['far', 'lane'].includes(t.now)) t.walk.state.keys.add('KeyW');
    t.turns(...to, 0.02);
  };
}

export async function opened({ folder = join(here, 'out'), scale = 1, bare = false, share = 1, size = Phone, hash = 'the-cay,crossing', before = '', slow = 1, phone = true, still = false, further = false } = {}) {
  const { chromium } = createRequire(import.meta.url)('playwright'), site = await served(folder), browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist', '--enable-precise-memory-info'] });
  const context = await browser.newContext({ viewport: { width: size[0], height: size[1] }, hasTouch: phone, isMobile: phone, deviceScaleFactor: scale }), page = await context.newPage(), said = [];
  page.on('console', (m) => m.type() === 'error' && said.push(m.text()));
  page.on('pageerror', (e) => said.push(`${e.message} ${e.stack?.split('\n')[1] ?? ''}`));
  await page.addInitScript(`${readFileSync(join(here, 'hooks.js'), 'utf8')}\nwindow.sailsFurther = ${further};\nbooks.bare = ${bare};\n${still ? readFileSync(join(here, 'still.js'), 'utf8') : ''}\n${before}`);
  await page.goto(`${site.at}#${hash}`);
  if (still) await loads(page, () => window.walk?.state.walking && window.walk.folk);
  else await page.waitForFunction(() => window.walk?.state.walking || document.getElementById('trouble')?.classList.contains('on'), null, { timeout: 60000, polling: 100 });
  await page.evaluate(async (share) => {
    const { Through } = await import('/speed.js');
    window.through = new Through(window.walk);
    if (share !== null) Object.defineProperty(window.walk.state, 'share', { get: () => window.share, set: () => {}, configurable: true });
    window.share = share;
    window.walk.drawn.measure?.holds?.(true);
    for (const f of ['shaders', 'afar', 'alive', 'people', 'ropes', 'terns', 'water', 'raft', 'beachseen', 'flora', 'letters', ...(window.sailsFurther ? ['caps', 'horizon'] : [])]) {
      const own = await import(`/${f}.js`), found = [...Object.entries(own)].filter(([, s]) => typeof s?.vert === 'string');
      for (const [n, s] of found) window.books.names.set([s.vert, s.frag].map((t) => `#version 300 es\nprecision highp float;\nprecision highp int;\n${t}`).join('\n'), f === 'shaders' ? n : found.length > 1 ? `${f} ${n}` : f);
    }
  }, share);
  if (further) await page.evaluate(goesFurther);
  if (still) {
    await page.evaluate(() => void window.walk.voyage.brings());
    await loads(page, () => {
      const { voyage: v } = window.walk, home = v.places['home-village'];
      return home?.life && home.drawn.paint && v.places['the-cay'].far && home.far && !home.town.shapes.some((s) => s.late);
    });
    await page.evaluate(() => window.settles());
  }
  if (slow > 1) await (await context.newCDPSession(page)).send('Emulation.setCPUThrottlingRate', { rate: slow });
  return { page, said, close: async () => (await browser.close(), site.close()) };
}
