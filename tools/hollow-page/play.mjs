// Plays the chair's page a move at a time, as somebody at a screen would: `serve <port> [--size 960x540] [--fine 2] [--friend] [--film <folder>] [--log <file>]` holds the page open; `<port> <picture> <moves...>` makes the moves (walk, run, back, left, right <seconds>, turn, look <degrees>, hand, jump, wait <seconds>, friend) and saves what is then on the screen, nothing else told; `<port> facts` says where things are, for tests alone; `<port> stop` ends it. A film keeps twelve pictures a second of all of it.
import { appendFileSync, mkdirSync, writeFileSync } from 'node:fs';
import { createServer } from 'node:http';
import { createRequire } from 'node:module';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { served } from '../walk-page/look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), taken = (n) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : undefined);

export async function begun({ size = [960, 540], fine = 1, film = null, rate = 12, keeps = () => true } = {}) {
  const { chromium } = createRequire(import.meta.url)('playwright'), site = await served(join(here, 'out-chair')), browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }), page = await browser.newPage({ viewport: { width: size[0], height: size[1] }, deviceScaleFactor: fine }), said = [];
  let filmed = 0, begins = 0;
  page.on('console', (m) => m.type() === 'error' && said.push(m.text()));
  page.on('pageerror', (e) => said.push(e.message));
  await page.goto(site.at);
  await page.waitForSelector('.ready', { timeout: 100000 }).catch(() => {});
  if (said.length) throw new Error(said.join('\n').slice(0, 3000));
  await page.evaluate(async (fine) => {
    const w = window.hollow, { frame } = await import('./main.js');
    Object.assign(w.state, { scale: fine, walking: true, began: performance.now() - 60000 });
    document.body.classList.add('walking', 'still');
    document.head.insertAdjacentHTML('beforeend', '<style>.still #ring,.still #word{display:block!important}#first{display:none!important}</style>');
    w.runs = (seconds, keys, turns, looks) => {
      const many = Math.max(1, Math.round(seconds * 30));
      w.state.keys.clear();
      keys.forEach((k) => w.state.keys.add(k));
      w.state.blind = true;
      for (let i = 0; i < many; i++) {
        w.state.yaw += (turns * Math.PI) / 180 / many;
        w.state.pitch = Math.max(-1.3, Math.min(1.3, w.state.pitch + (looks * Math.PI) / 180 / many));
        if (keys.includes('leap') && i === 0) w.state.keys.add('leap');
        frame(1 / 30);
      }
      w.state.keys.clear();
      w.state.blind = false;
    };
    w.shows = (once) => {
      w.state.sees = 2;
      const { me } = w.chair, [x, y, z] = w.body.at;
      if (once && me.head) me.head = [x, y + (w.chair.eye() ?? 1.6) + 0.04, z];
      if (!once) frame(0);
      frame(0);
    };
  }, fine);
  if (film) mkdirSync(film, { recursive: true });
  const pictured = async (to) => {
    await page.evaluate((once) => window.hollow.shows(once), !!film);
    const data = await page.screenshot({ type: /jpg$/.test(to) ? 'jpeg' : 'png', ...(/jpg$/.test(to) && { quality: 88 }), timeout: 90000 });
    writeFileSync(to, data);
  }, runs = async (seconds, keys = [], turns = 0, looks = 0) => {
    if (!film) return page.evaluate((a) => window.hollow.runs(...a), [seconds, keys, turns, looks]);
    begins += seconds;
    const many = Math.max(1, Math.round(begins * rate - filmed));
    for (let i = 0; i < many; i++) {
      await page.evaluate((a) => window.hollow.runs(...a), [seconds / many, keys, turns / many, looks / many]);
      if (keeps(filmed)) await pictured(join(film, `${String(filmed).padStart(5, '0')}.jpg`));
      filmed++;
    }
  };
  const does = async (move) => {
    const [name, much] = move.trim().split(/\s+/), n = /^(turn|look)$/.test(name) ? Math.min(360, Math.max(-360, Number(much ?? 0))) : Math.min(30, Math.max(0, Number(much ?? 1)));
    if (name === 'walk') return runs(n, ['w']);
    if (name === 'run') return runs(n, ['w', 'run']);
    if (name === 'back') return runs(n, ['s']);
    if (name === 'left') return runs(n, ['a']);
    if (name === 'right') return runs(n, ['d']);
    if (name === 'turn') return runs(Math.max(0.15, Math.abs(n) / 150), [], n);
    if (name === 'look') return runs(Math.max(0.15, Math.abs(n) / 150), [], 0, n);
    if (name === 'wait') return runs(n);
    if (name === 'jump') return runs(0.8, ['leap']);
    if (name === 'hand') return page.evaluate(() => void window.hollow.chair.hand()).then(() => runs(0.35));
    if (name === 'go' || name === 'face') {
      const [, a, b, near = 0.6] = move.trim().split(/\s+/), to = async () => page.evaluate(([a, b]) => {
        const { chair: { rule: r }, body, hall, state } = window.hollow, p = { old: [r.oldX, r.oldZ], chair: [r.x, r.z], you: body.at, spot: [hall.at[0], hall.at[2]] }[a] ?? [Number(a), Number(b)], dx = p[0] - body.at[0], dz = p[1] - body.at[2], off = (((Math.atan2(dx, dz) - state.yaw + Math.PI) % (2 * Math.PI)) + 2 * Math.PI) % (2 * Math.PI) - Math.PI;
        return { far: Math.hypot(dx, dz), off: (off * 180) / Math.PI };
      }, [a, b]), least = Number(/^[a-z]/.test(a) ? (b ?? 0.6) : near);
      for (let i = 0; i < 400; i++) {
        const { far, off } = await to();
        if (name === 'face' ? Math.abs(off) < 2 : far < least) return;
        const ahead = name === 'go' && Math.abs(off) < 40, s = name === 'go' ? 0.1 : Math.max(0.1, Math.min(0.4, Math.abs(off) / 220));
        await runs(s, ahead ? ['w'] : [], Math.max(-220 * s, Math.min(220 * s, off * (s > 0.1 ? 1 : 0.5))));
      }
      return;
    }
    if (name === 'again') return page.evaluate(() => window.hollow.goes(...window.hollow.chair.again()));
    if (name === 'friend') return page.evaluate(() => window.hollow.chair.befriends());
    if (name === 'eval') return page.evaluate(`(() => { ${move.trim().slice(5)} })()`).then((v) => v !== undefined && said.push(JSON.stringify(v)));
    if (name === 'at') return page.evaluate((s) => void (window.hollow.state.at = s), Number(much));
    throw new Error(`no move "${name}": walk, run, back, left, right, wait <seconds>; turn, look <degrees> (right and up are more); hand; jump`);
  };
  const facts = () => page.evaluate(() => {
    const { chair: { rule, two }, state, body, hall } = window.hollow, n = (v) => (typeof v === 'number' ? Math.round(v * 100) / 100 : v), kept = {};
    for (const k of ['x', 'z', 'yaw', 'oldX', 'oldZ', 'old', 'mood', 'warm', 'carried', 'holds', 'seated', 'atWall', 'given', 'times', 'late']) kept[k] = n(rule[k]);
    return { s: n(state.at), you: body.at.map(n), looks: n(state.yaw), spot: hall.at.map(n), sway: two && n(two.rule.sway), ...kept };
  });
  return { page, filmed: () => filmed, does, pictured, facts, said, close: async () => (await browser.close(), site.close()) };
}

async function serve(port) {
  const size = (taken('size') ?? '960x540').split('x').map(Number), game = await begun({ size, fine: Number(taken('fine') ?? 1), film: taken('film') });
  const log = taken('log');
  if (args.includes('--friend')) await game.does('friend');
  let last = Promise.resolve();
  createServer((q, a) => {
    let text = '';
    q.on('data', (d) => (text += d));
    q.on('end', () => (last = last.then(async () => {
      try {
        const { to, moves } = JSON.parse(text);
        if (to === 'stop') {
          a.end('ended');
          await game.close();
          process.exit(0);
        }
        if (to === 'facts') return void a.end(JSON.stringify(await game.facts()));
        for (const m of moves) {
          await game.does(m);
          if (log) appendFileSync(log, `${m}\n`);
        }
        await game.pictured(to);
        a.end(game.said.length ? game.said.splice(0).join('\n') : to);
      } catch (e) {
        a.end(`not done: ${e.message}`);
      }
    })));
  }).listen(port, '127.0.0.1', () => console.log(`ready on ${port}`));
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  if (args[0] === 'serve') await serve(Number(args[1]));
  else console.log(await (await fetch(`http://127.0.0.1:${args[0]}`, { method: 'POST', body: JSON.stringify({ to: args[1], moves: args.slice(2) }) })).text());
}
