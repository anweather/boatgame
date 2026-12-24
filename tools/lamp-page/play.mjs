// Lets two who cannot sit at the page play a night by words, on two real pages joined by the stand-in room: `serve` keeps them open, `do` hands one of them what one does and gives back what that one saw meanwhile, and a picture. Time goes on only when both have said what they do, by the longer of the two. Nothing is carried between them but what the page itself sends. Usage: node tools/lamp-page/play.mjs serve <port> <folder> [quiet]; node tools/lamp-page/play.mjs do <port> <0 or 1> "<wink 0.3 0.4 1.2; dark 5; open; shut; wait 5; face 40; row 20>"
import { appendFileSync, mkdirSync } from 'node:fs';
import { createServer } from 'node:http';
import { join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from '../walk-page/look.mjs';

const [what, port, ...rest] = process.argv.slice(2), Tick = 1 / 30, Batch = 3;

function planned(text) {
  const out = [];
  for (const part of text.split(';').map((p) => p.trim()).filter(Boolean)) {
    const [k, ...n] = part.split(/\s+/), v = n.map(Number);
    if (k === 'wink') v.forEach((s, i) => out.push([i % 2 ? 'off' : 'hand', s]));
    else if (k === 'open' || k === 'shut') out.push([k, 0.5]);
    else if (k === 'wait') out.push(['wait', v[0] ?? 5]);
    else if (k === 'face') out.push(['face', 0.1, v[0]]);
    else if (k === 'row') out.push(['row', v[0] ?? 10]);
    else throw new Error(`"${k}" is nothing one can do; there is: wink, open, shut, wait, face, row`);
  }
  return out.slice(0, 80);
}

const bearing = (a) => Math.round((((a * 180) / Math.PI) % 360) + 360) % 360;

async function serve(folder, quiet) {
  mkdirSync(folder, { recursive: true });
  const { pages, said } = await opened(join(resolve(fileURLToPath(import.meta.url), '..'), 'out'), '', { size: [960, 540], tabs: 2, standin: { rate: 60, lost: 0, late: 0.06 } }), log = join(folder, 'round.txt');
  for (const p of pages) {
    if (quiet) await p.evaluate(() => (location.hash = 'quiet'));
    await p.waitForSelector('#friends:not(.off)');
    await p.evaluate(() => ((window.held = true), document.querySelector('[data-mode=friends]').click()));
    await p.waitForTimeout(150);
  }
  for (let i = 0; i < 40; i++) for (const p of pages) await p.evaluate(() => window.lamp.frame(1 / 30, false));
  const asked = [null, null];
  let n = 0;
  async function goes() {
    const both = asked.slice(), left = both.map((a) => a.plan.reduce((s, x) => s + x[1], 0)), long = Math.max(...left, 1);
    asked.fill(null);
    both.forEach((a, i) => appendFileSync(log, `${n} player ${i}: ${a.text}\n`));
    for (const [i, p] of pages.entries()) await p.evaluate((plan) => Object.assign(window.lamp, { plan, sinceSaw: window.lamp.game.saw.length, from: window.lamp.game.now, done: 0 }), both[i].plan);
    const steps = Math.ceil(long / Tick);
    for (let s = 0; s < steps; s += Batch) {
      await Promise.all(pages.map((p) => p.evaluate(([k, dt]) => {
        const l = window.lamp, g = l.game;
        for (let j = 0; j < k; j++) {
          const now = l.plan[0];
          g.hand = false;
          g.keys = { x: 0, y: 0 };
          if (now) {
            const [what, , to] = now, fresh = !l.began;
            l.began = true;
            if (what === 'hand') g.hand = true;
            if (what === 'row') g.keys.y = 1;
            if (what === 'face' && fresh) g.yaw = g.look = (to * Math.PI) / 180;
            if ((what === 'open') !== g.lid.rests && (what === 'open' || what === 'shut')) {
              g.kept = g.pitch;
              const lamp = g.lampAt, e = g.eye;
              g.look0 ??= g.look;
              g.pitch = Math.atan2(lamp[1] - e[1], Math.hypot(lamp[0] - e[0], lamp[2] - e[2]));
              g.look = Math.atan2(lamp[0] - e[0], lamp[2] - e[2]);
              g.hand = true;
            }
            if (fresh && g.look0 !== undefined && what !== 'open' && what !== 'shut') g.look0 = undefined;
          }
          l.frame(dt, false);
          if (g.look0 !== undefined) (g.look = g.look0), (g.pitch = -0.03), (g.look0 = undefined);
          l.done += dt;
          if (now && l.done >= now[1] - 1e-6) (l.plan.shift(), (l.done = 0), (l.began = false));
        }
      }, [Batch, Tick])));
      await new Promise((r) => setTimeout(r, 45));
    }
    n++;
    const told = await Promise.all(pages.map((p, i) => p.evaluate(() => {
      const l = window.lamp, g = l.game, o = g.other, near = (at) => ({ d: Math.hypot(at[0] - g.at[0], at[1] - g.at[1]), a: Math.atan2(at[0] - g.at[0], at[1] - g.at[1]) });
      l.frame(1 / 30, true);
      return { now: g.now, from: l.from, saw: g.saw.slice(l.sinceSaw), seen: o.seen, other: near(o.at), lid: g.lid.rests, yaw: g.yaw, at: g.at, met: g.met?.place.said ?? null, bytes: l.friends.bytes, places: window.places.map((q) => ({ id: q.id, ...near(q.at), round: q.round })) };
    }).then(async (t) => {
      const file = join(folder, `${String(n).padStart(3, '0')}-${i}.png`);
      await p.screenshot({ path: file });
      return { ...t, file };
    })));
    told.forEach((t, i) => {
      const lines = [`It is ${t.now.toFixed(1)} s into the night (${(t.now - t.from).toFixed(1)} s went by).`], rows = (kind) => t.saw.filter((x) => (x[2] ?? 'boat') === kind);
      for (const [kind, name] of [['boat', 'the other lamp'], ['hut', 'a light low on the slope of the two hills']]) {
        const s = rows(kind);
        if (s.length) lines.push(`You saw ${name}: ${s.map(([at, on], k) => `${on ? 'came' : 'went dark'} at ${at.toFixed(1)}${s[k + 1] ? ` for ${(s[k + 1][0] - at).toFixed(1)} s` : ''}`).join(', ')}.`);
        else if (kind === 'boat') lines.push(`The other lamp did not change.`);
      }
      lines.push(t.seen ? `You see their lamp now, at bearing ${bearing(t.other.a)}${t.other.d < 200 ? `, near: some ${Math.round(t.other.d / 10) * 10} m` : ', a point'}.` : `You do not see their lamp now.`);
      lines.push(`Against the stars you make out: ${t.places.filter((q) => q.d < { rock: 3000, sisters: 3000, tree: 560, wreck: 620 }[q.id]).map((q) => `${{ rock: 'a tall rock', sisters: 'two hills side by side', tree: 'a low cay with one leaning tree', wreck: "a wreck's ribs and its leaning mast" }[q.id]} at bearing ${bearing(q.a)}, ${Math.round(Math.max(q.d - q.round, 0) / 20) * 20} m off`).join('; ')}.`);
      lines.push(`Your raft faces ${bearing(t.yaw)}. Your lid stays ${t.lid ? 'open' : 'shut'} when you let go of it.`);
      if (t.met) lines.push(`YOU HAVE MET, ${t.met}. The night is over.`);
      const text = `${lines.join('\n')}\nPicture: ${t.file}`;
      appendFileSync(log, `--- to player ${i} (message of ${t.bytes} bytes)\n${text}\n`);
      both[i].answer.end(text);
    });
    if (said.length) appendFileSync(log, `PAGE ERRORS ${said.splice(0).join(' | ')}\n`);
  }
  createServer(async (q, r) => {
    let text = '';
    for await (const c of q) text += c;
    const who = Number(q.url.slice(1));
    try {
      if (asked[who]) return void r.end('You have already said what you do; wait for the answer.');
      asked[who] = { plan: planned(text), text, answer: r };
      if (asked[0] && asked[1]) await goes();
    } catch (e) {
      asked[who] = null;
      r.end(String(e.message));
    }
  }).listen(Number(port), '127.0.0.1', () => console.log('open'));
}

if (what === 'serve') await serve(rest[0], rest[1] === 'quiet');
else console.log(await (await fetch(`http://127.0.0.1:${port}/${rest[0]}`, { method: 'POST', body: rest[1], signal: AbortSignal.timeout(550000) })).text());
