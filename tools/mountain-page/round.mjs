// Walks the whole round of the one mountain by the page itself, in a clock of its own that goes as fast as the page can reckon and draws nothing: from the quay up on foot, in the hoist to the street, up the ladder way and over the crown to its lake, back to the bench, down on the boards at the Lip, off it with the wing, into the raft and home to the quay; on the way one waves, sits, and lies down. Says what was done and how long each part takes at a walk. Usage: node tools/mountain-page/round.mjs [--out made page's folder] [--from quay|hanging|crown|lip (begins there)].
import { readFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { served } from '../walk-page/look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), taken = (n, usual) => (args.includes(`--${n}`) ? args[args.indexOf(`--${n}`) + 1] : usual), out = resolve(taken('out', join(here, 'out'))), begins = taken('from', 'quay');
const crownWays = JSON.parse(readFileSync(join(here, '../walk-page/build/peak-crown/folk.json'), 'utf8')).heights.map(({ name, line }) => ({ name, line }));

function clocked() {
  const real = { now: performance.now.bind(performance), date: Date.now, turn: window.requestAnimationFrame.bind(window) }, own = (window.quick = { on: false, step: 50, now: 0, waits: [], each: null });
  performance.now = () => (own.on ? own.now : real.now());
  Date.now = () => (own.on ? own.date + own.now - own.from : real.date());
  window.requestAnimationFrame = (f) => (own.on ? own.waits.push(f) : real.turn((n) => (own.on ? own.waits.push(f) : f(n))));
  const { port1, port2 } = new MessageChannel(), beats = async () => {
    if (!own.on) return;
    const till = real.now() + 40;
    while (own.on && real.now() < till) {
      own.now += own.step;
      own.each?.();
      for (let i = 0; i < 6; i++) await null;
      for (const f of own.waits.splice(0)) {
        try {
          f(own.now);
        } catch (e) {
          if (!own.wrong) console.log(`round: ${(own.wrong = e.stack)}`);
        }
      }
    }
    port2.postMessage(0);
  };
  port1.onmessage = beats;
  own.goes = () => {
    Object.assign(own, { now: real.now(), date: real.date(), on: true });
    own.from = own.now;
    port2.postMessage(0);
  };
}

async function rounded([crownWays, begins]) {
  const w = window.walk, { state } = w, m = w.mountain, { quick } = window, said = [], turn = () => new Promise((r) => (quick.each = () => ((quick.each = null), r()))), seconds = () => (quick.now - quick.from) / 1000;
  Object.assign(Object.getPrototypeOf(m.pieces[0].drawn), { fill: () => 0, laid: () => null });
  for (const k of ['drawArrays', 'drawElements', 'drawArraysInstanced', 'drawElementsInstanced', 'clear']) WebGL2RenderingContext.prototype[k] = () => {};
  quick.goes();
  const holds = async (key, s) => {
    state.keys.add(key);
    for (const till = seconds() + s; seconds() < till; ) await turn();
    state.keys.delete(key);
  }, rests = (s) => holds('none', s), presses = async (code) => {
    window.dispatchEvent(new KeyboardEvent('keydown', { code, bubbles: true }));
    await turn();
    window.dispatchEvent(new KeyboardEvent('keyup', { code, bubbles: true }));
  };
  const goes = async (points, until = () => false) => {
    for (const [x, , z] of points) {
      let best = 1e9, since = seconds();
      for (;;) {
        const [a, , b] = w.body.at, far = Math.hypot(x - a, z - b);
        if (until()) return void state.keys.delete('KeyW');
        if (far < 0.35) break;
        state.yaw = Math.atan2(x - a, z - b);
        state.keys.add('KeyW');
        await turn();
        if (far < best - 0.05) [best, since] = [far, seconds()];
        if (seconds() - since > 14) {
          state.keys.delete('KeyW');
          const by = (w.life?.all ?? []).filter((v) => v.at && Math.hypot(v.at[0] - a, v.at[2] - b) < 3).map((v) => `${v.act ?? 'somebody'} at ${v.at.map((q) => q.toFixed(1))}`);
          throw new Error(`stuck ${far.toFixed(2)} m from ${x}, ${z}, at ${w.key} ${w.body.at.map((v) => v.toFixed(2))}; near one: ${by.join('; ') || 'nobody'}`);
        }
      }
    }
    state.keys.delete('KeyW');
  };
  const along = (ways, from, to) => {
    const nodes = ways.flatMap(({ line }, i) => line.flatMap((p, k) => {
      const q = line[k + 1], n = q ? Math.max(1, Math.round(Math.hypot(q[0] - p[0], q[2] - p[2]) / 2)) : 1;
      return Array.from({ length: n }, (_, j) => ({ at: q ? p.map((v, c) => v + ((q[c] - v) * j) / n) : p, i }));
    })), near = (a) => nodes.reduce((b, n) => (Math.hypot(...n.at.map((v, c) => (v - a[c]) * (c === 1 ? 3 : 1))) < Math.hypot(...b.at.map((v, c) => (v - a[c]) * (c === 1 ? 3 : 1))) ? n : b)), first = near(from), last = near(to), open = new Set([first]);
    first.far = 0;
    while (open.size) {
      const n = [...open].reduce((a, b) => (a.far < b.far ? a : b));
      open.delete(n);
      n.done = true;
      if (n === last) break;
      for (const [k, o] of nodes.entries()) {
        const gap = Math.hypot(o.at[0] - n.at[0], o.at[2] - n.at[2]), next = o.i === n.i && Math.abs(k - nodes.indexOf(n)) === 1;
        if (o.done || (!next && (gap > 3.2 || Math.abs(o.at[1] - n.at[1]) > 0.9))) continue;
        const far = n.far + (next ? gap : 1 + gap * 5) + 0.01;
        if (far < (o.far ?? 1e9)) {
          Object.assign(o, { far, was: n });
          open.add(o);
        }
      }
    }
    const line = [];
    for (let n = last; n; n = n.was) line.unshift(n.at);
    if (line[0] !== first.at) throw new Error(`no way from ${from} to ${to}: the nearest are ${first.at.map((v) => v.toFixed(1))} and ${last.at.map((v) => v.toFixed(1))}`);
    return line;
  };
  let since = 0;
  const tell = said.push.bind(said);
  said.push = (...l) => (console.log(`round: ${l}`), tell(...l));
  const part = (name) => {
    said.push(`${name}: ${(seconds() - since).toFixed(0)} s, in ${w.key} at ${w.body.at.map((v) => v.toFixed(1))}`);
    since = seconds();
  }, did = (name, right) => said.push(`  ${right ? 'did' : 'DID NOT'}: ${name}`);
  const town = () => m.of('peak-hanging').town.facts.peak, street = (from, to) => along(town().ways.filter((q) => q.name !== 'the ladder way'), from, to), ladder = town().ways.filter((q) => q.name === 'the ladder way').flatMap((q) => q.line);
  try {
    if (begins === 'quay') {
      const waved = state.waves;
      await presses('KeyF');
      did('wave', state.waves === waved + 1);
      const { way } = m.pieces[0].town.facts.peak, line = [];
      for (let k = 12; k < way.length; k += 3) line.push(way.slice(k, k + 3));
      await goes(line, () => m.hoist.rides);
      part('on foot from the quay through the cloud to the shoulder');
      if (!m.hoist.rides) await goes([[1097, 406, 662], [1097, 406, 668]], () => m.hoist.rides);
      await rests(52);
      did('ride in the hoist', w.key === 'peak-hanging' && m.hoist.down < 0.03);
      await goes([[154, 4, 86], [154, 4, 92]]);
      part('the hoist');
    } else w.goes({ hanging: 'boards', crown: 'crown', lip: 'lip' }[begins]);
    if (begins !== 'crown' && begins !== 'lip') {
      await goes([...street(w.body.at, ladder[0]), ...ladder], () => w.key === 'peak-crown');
      await goes([[250, 4, 178]]);
      part('the street and the ladder way to the crown');
    }
    if (begins !== 'lip') {
      await goes(along(crownWays, w.body.at, [272, 96.2, 374]));
      did('cross the rope bridges and climb to the lake', w.body.at[1] > 94);
      part('over the crown to its lake');
      await presses('KeyC');
      await rests(4);
      did('sit down by the lake', w.body.own.pose > 0 || !!state.sat);
      await holds('KeyW', 1);
      await goes(along(crownWays, w.body.at, [250, 4.2, 178]));
      await goes([[250, 4, 176], [250, 4, 172]], () => w.key === 'peak-hanging');
      await goes([...ladder].reverse().filter((p) => p[2] < w.body.at[2] - 0.5 || p[1] < w.body.at[1] - 1));
      part('back to the street');
      await goes(street(w.body.at, [63.4, 27.02, 73.4]));
      await presses('KeyC');
      await rests(4);
      did('sit on the bench', w.body.own.pose > 0 || !!state.sat);
      await holds('KeyW', 1);
      part('the bench');
      await goes([[61.6, 27, 73.9], [62.9, 27, 73.9], ...street([63.6, 27, 75.4], [34, 20.05, 111])]);
    }
    await goes([[34, 20.05, 111]]);
    await presses('KeyC');
    await rests(3);
    await presses('KeyC');
    await rests(2);
    state.pitch = -1.1;
    await rests(6);
    said.push(`  the pose on the boards, looking down: ${w.body.own.pose}, eyes ${state.low.toFixed(2)} m up`);
    did('lie down', w.body.own.pose === 3);
    state.pitch = 0;
    await holds('KeyW', 1.5);
    part('the Lip');
    await goes([[31.1, 20, 111.75]], () => !!w.wing);
    await rests(2);
    quick.step = 0.1;
    for (let i = 0; !w.wing && i < 400; i++) {
      await turn();
      await new Promise((r) => setTimeout(r, 20));
    }
    quick.step = 50;
    did('take the wing', !!w.wing);
    if (!w.wing) throw new Error('no wing');
    const { steers } = await import('./wing.js'), { wing } = w, mind = (wing.auto ??= { over: 0 });
    wing.flownBy = (own, dt) => steers(own, [wing.raft.at[0], wing.raft.at[1]], wing.air, dt, mind);
    state.keys.add('KeyW');
    for (const till = seconds() + 900; w.wing === wing && wing.w.stage !== 3 && seconds() < till; ) await turn();
    state.keys.delete('KeyW');
    const { raft } = wing, off = Math.hypot(wing.w.at.x - raft.at[0], wing.w.at.z - raft.at[1]);
    did(`come down by the raft, ${off.toFixed(0)} m from it after ${wing.spent.toFixed(0)} s in the air`, wing.w.stage === 3 && off < 150);
    part('the wing');
    state.keys.add('KeyW');
    for (const till = seconds() + 240; w.wing === wing && wing.swum && !(wing.swum.aboard >= 1) && seconds() < till; ) {
      state.yaw = Math.atan2(raft.at[0] - wing.swum.at[0], raft.at[1] - wing.swum.at[1]);
      await turn();
    }
    state.keys.delete('KeyW');
    did('climb into the raft', !wing.swum || wing.swum.aboard >= 1);
    await rests(3);
    for (let i = 0; w.wing && i < 8; i++) {
      await presses('Space');
      await rests(3);
    }
    did('stand on the quay one came from', w.key === 'the-way-up' && !w.wing && Math.hypot(w.body.at[0] - 84, w.body.at[2] - 45.5) < 8);
    part('the swim to the raft, and home to the quay');
  } catch (e) {
    said.push(`  DID NOT go on: ${e.message}`);
  }
  quick.on = false;
  return [...said, `the whole round: ${Math.floor(seconds() / 60)} min ${Math.round(seconds() % 60)} s`];
}

const { chromium } = createRequire(import.meta.url)('playwright'), site = await served(out), browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }), page = await browser.newPage({ viewport: { width: 160, height: 90 } }), wrong = [];
page.on('pageerror', (e) => wrong.push(e.message));
await page.addInitScript(clocked);
await page.route('**/clouds/**', (r) => r.abort());
await page.goto(`${site.at}#the-way-up`);
await page.waitForFunction(() => window.walk?.mountain?.whole && window.walk.mountain.pieces.every((p) => !p.town.shapes.some((s) => s.late)), null, { timeout: 90000 });
if (args.includes('--tell')) page.on('console', (m) => m.text().startsWith('round:') && console.log(m.text()));
const beats = args.includes('--tell') && setInterval(async () => console.log(`round: ${await page.evaluate(() => `${((quick.now - quick.from) / 1000).toFixed(0)} s, ${walk.key} at ${walk.body.at.map((v) => v.toFixed(1))}`).catch(() => '')}`), 10000);
const lines = await page.evaluate(rounded, [crownWays, begins]);
clearInterval(beats);
console.log([...lines, ...new Set(wrong)].join('\n'));
if (lines.some((l) => /DID NOT/.test(l))) process.exitCode = 1;
await browser.close();
site.close();
