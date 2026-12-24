// Lets somebody who cannot sit at the page play the diving bell's round by words, a moment at a time: `serve` keeps the page open, `do` hands it what one does, steps the round by as long as that takes, and gives back a picture and what was heard. Two players are two tabs in the stand-in room; time goes on only when both have said what they do. Usage: node tools/bell-page/play.mjs serve <port> <folder> [below | above | friends]; node tools/bell-page/play.mjs do <port> <player 0 or 1> "<aim 400 300; walk 2; hold L; pull R; wait 5; let L>"
import { mkdirSync } from 'node:fs';
import { createServer } from 'node:http';
import { join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from '../walk-page/look.mjs';

const [what, port, ...rest] = process.argv.slice(2), Size = [960, 600], Tick = 1 / 15, Idle = 150000;

function told(g) {
  const r = g.r, w = (window.heard_ ??= { knocks: 0, lines: [], last: {} }), once = (k, on, line) => {
    if (on && !w.last[k]) w.lines.push(line);
    w.last[k] = on;
  }, deck = g.place === 0, c = r.cord;
  const times = ['', 'once', 'twice', 'three times', 'four times'], ends = () => {
    if (w.run && w.from === (deck ? 1 : 0)) w.lines.push(`you felt the cord give to your hand, ${times[w.run] ?? `${w.run} times`}`);
    if (w.run && w.from !== (deck ? 1 : 0)) w.lines.push(deck ? `at ${Math.floor(r.now / 60)}:${String(Math.floor(r.now % 60)).padStart(2, '0')} the clapper by the rail knocks ${times[w.run] ?? `${w.run} times`}` : g.place === 1 ? `at ${Math.floor(r.now / 60)}:${String(Math.floor(r.now % 60)).padStart(2, '0')} the cord jerks ${times[w.run] ?? `${w.run} times`}` : null);
    w.run = 0;
  };
  if (c.pulls !== w.pulls) {
    if (w.run && w.from !== c.from) ends();
    w.run = (w.run ?? 0) + c.pulls - (w.pulls ?? 0);
    w.pulls = c.pulls;
    w.from = c.from;
  } else if (w.run && c.since > 1.7) ends();
  once('air', !deck && r.barrel.lets > 0.1, 'air rushes into the bell and the water in her drops');
  once('lost', r.barrel.lost > 0.1, deck ? 'a boil of white bubbles comes up' : 'a great rush of bubbles goes up past you');
  once('scrape', !deck && (r.slack > 0.1 || r.strain > 0.02), 'lead grinds on rock and the bell leans');
  once('slack', deck && r.slack > 0.3, 'the bell rope goes slack and quiet');
  once('empty', !deck && r.barrel.by === g.id && r.barrel.air < 0.02, 'the barrel gurgles, empty');
  once('took', deck && r.barrel.state === 1, "the barrel's rope jerks: somebody below has hold of it");
  once('full', deck && r.barrel.air < 0.02, "the barrel's rope pulls heavy and dead: it is empty of air");
  const wet = r.crew.reduce((n, m) => n + (m.id === g.id ? 0 : m.woke), 0);
  once(`wet${wet}`, deck && wet > 0, 'a splash and coughing behind you: whoever was below is on deck again');
  once('top', r.rope.paid < 0.03 && r.now > 30, deck ? 'a heavy thump: she is up against the yard' : 'a heavy thump overhead: you are up');
  once('near', g.place === 1 && r.barrel.depth > r.rim - 0.4 && r.barrel.depth < r.rim + 1.6, 'something wooden knocks on the rim below your feet');
  once('hauled', !deck && r.rope.going < -0.1, 'far up, the capstan clacks, and she rises');
  once('fray', deck && r.rope.Worn > 0.45, 'the rope creaks, higher than before, up at the yard');
  once('crack', r.rope.Worn > 0.75, 'CRACK, from up the rope');
  once('part', r.rope.parted, 'the rope parts');
  once('breath', g.place === 1 && r.air.Foul > 0.28, 'you breathe short and quick');
  once('heart', g.place === 2 && g.man.body.breath < 0.65, 'your heart thumps in your ears');
  once('ears', g.man.body.Hurts > 0.1, 'your ears hurt and everything sounds dull');
  once('wind', deck && r.now > 290, 'the wind gets up a little and there is a dark line on the horizon');
  once('swell', r.now > 380, deck ? 'the deck begins to heave' : 'the bell heaves up and down on her rope');
  once('woke', g.wakes > 0.1, 'you wake on deck, coughing');
  once('stuck', deck && g.hands.some((h) => h.hold === 1) && g.keys.y > 0 && Math.abs(r.rope.going) < 0.01 && r.rope.paid > 0.05, 'the bar will not move, she is too heavy or fast');
  if (window.bell.scene && document.getElementById('says') && !document.getElementById('says').classList.contains('off')) once('say' + document.getElementById('says').textContent, true, `the mate says: ${document.getElementById('says').textContent}`);
}

function doing(g, [k, a, b], left) {
  const dirs = { walk: ['y', 1], back: ['y', -1], left: ['x', -1], right: ['x', 1] };
  g.keys = { x: 0, y: 0, up: k === 'up' };
  if (dirs[k]) g.keys[dirs[k][0]] = dirs[k][1];
  const hand = (v) => (/^r/i.test(v ?? 'L') ? 1 : 0);
  if (!left.begun) {
    left.begun = true;
    if (k === 'aim') {
      const f = Math.tan(((g.place === 1 ? 80 : 68) * Math.PI) / 360), dx = ((Number(a) - 480) / 300) * f, dy = ((300 - Number(b)) / 300) * f;
      g.looks(Math.atan(dx), 0);
      g.pitch = Math.max(-1.5, Math.min(1.45, g.pitch + Math.atan(dy)));
    }
    if (k === 'turn') g.looks((Number(a) * Math.PI) / 180, (-Number(b ?? 0) * Math.PI) / 180);
    if (k === 'hold' || k === 'pull') g.press(hand(a));
    if (k === 'let') g.let(hand(a));
  }
  if (k === 'pull' && left.s < 0.25) g.let(hand(a));
}

async function serve() {
  const [folder, mode = 'below'] = rest, many = mode === 'friends' ? 2 : 1;
  mkdirSync(folder, { recursive: true });
  const o = await opened(join(resolve(fileURLToPath(import.meta.url), '..'), 'out'), '', { size: Size, tabs: many, standin: many > 1 ? { rate: 60 } : null }), players = o.pages.map((page) => ({ page, todo: [], since: Date.now(), shots: 0 }));
  for (const { page } of players) {
    await page.evaluate(() => (window.held = true));
    if (many > 1) await page.waitForSelector('#friends:not(.off)');
    await page.evaluate((m) => document.querySelector(`[data-mode=${m}]`).click(), mode);
    await page.evaluate(`window.told_ = ${told}; window.doing_ = ${doing}`);
  }
  let now = 0;
  const lasts = { aim: 0.1, turn: 0.1, hold: 0.3, let: 0.2, pull: 0.55 };
  (async () => {
    for (;;) {
      const all = players.every((p) => p.todo.length || Date.now() - p.since > Idle) && players.some((p) => p.todo.length);
      if (!all) {
        await new Promise((d) => setTimeout(d, 25));
        continue;
      }
      await Promise.all(players.map(async (p) => {
        const t = p.todo[0];
        const news = await p.page.evaluate(([a, left, dt]) => {
          const had = window.heard_?.lines.filter(Boolean).length ?? 0;
          const g = window.bell.game;
          window.left_ = left.begun ? window.left_ : left;
          window.left_.s = left.s;
          if (a) window.doing_(g, a, window.left_);
          window.bell.frame(dt / 2, false);
          window.bell.frame(dt / 2, false);
          window.told_(g);
          return window.heard_.lines.filter(Boolean).length > had;
        }, [t?.a ?? null, t ? { begun: t.begun, s: t.s } : { begun: true, s: 0 }, Tick]);
        if (!t) return;
        t.begun = true;
        t.s -= Tick;
        if (news && p.todo.every((x) => x.a[0] === 'wait' || x.a[0] === 'walk' && x.s > 1.5)) {
          p.cut = p.todo.length > 1 || t.s > 0.5;
          p.todo.length = 0;
        } else if (t.s <= 0.001) p.todo.shift();
        if (!p.todo.length) {
          p.since = Date.now();
          p.done?.();
        }
      }));
      now += Tick;
      if (many > 1) await new Promise((d) => setTimeout(d, 25));
    }
  })();
  createServer(async (q, a) => {
    let text = '';
    for await (const c of q) text += c;
    const p = players[Number(q.url.slice(1))];
    if (!p) return void a.writeHead(404).end();
    if (p.todo.length) return void a.writeHead(409).end('still doing the last');
    const acts = text.split(';').map((s) => s.trim().split(/\s+/)).filter((s) => s[0]), known = ['aim', 'turn', 'walk', 'back', 'left', 'right', 'up', 'hold', 'let', 'pull', 'wait'], odd = acts.find((s) => !known.includes(s[0]));
    if (odd) return void a.writeHead(400).end(`not known: ${odd[0]}; known: ${known.join(', ')}`);
    await new Promise((done) => {
      p.done = done;
      p.cut = false;
      p.todo = acts.map((s) => ({ a: s, s: lasts[s[0]] ?? Math.min(40, Number(s[1] ?? 1)) }));
      if (!p.todo.length) done();
    });
    const said = await p.page.evaluate(() => {
      window.bell.frame(0.001, true);
      const g = window.bell.game, lines = window.heard_.lines.splice(0).filter(Boolean), names = ['nothing', 'a capstan bar', 'the brake lever', "the yard's rope", "the barrel's rope", 'the cord', 'the barrel', 'the thing', 'a bucket with a glass bottom'], t = g.target();
      return { heard: lines, hands: g.hands.map((h, k) => `${k ? 'right' : 'left'}: ${names[h.hold]}`), aimedAt: t ? names[t.hold] : 'nothing in reach', over: g.r.ended ? document.getElementById('told').textContent || 'the round is ending' : undefined };
    });
    if (p.cut) said.cut = 'you heard something and stopped short of the end of what you had begun (your hands are as they were)';
    const file = join(resolve(folder), `player${q.url.slice(1)}-${String(p.shots++).padStart(3, '0')}.jpg`);
    await p.page.screenshot({ path: file, type: 'jpeg', quality: 80, timeout: 60000 });
    a.end(JSON.stringify({ picture: file, minutes: (now / 60).toFixed(1), ...said }, null, 1));
  }).listen(Number(port), '127.0.0.1', () => console.log('ready'));
}

if (what === 'serve') await serve();
else {
  const [player, words] = rest, a = await fetch(`http://127.0.0.1:${port}/${player}`, { method: 'POST', body: words ?? '' });
  console.log(await a.text());
}
