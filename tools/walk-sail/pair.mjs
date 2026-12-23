// Two browsers side by side on one raft with a bad line between them (150 ms late, one message in ten lost, stopped once for two seconds): one steers, the other has the rope; the oar changes hands; one sits forward and points, falls in and is pulled out; and at last the one who sails her closes the page. Takes a picture from both at the same moments and writes down, frame by frame, where each had her, so that the curves of what lies between them can be drawn. Usage: node tools/walk-sail/pair.mjs <folder> [--good (a line with nothing wrong)] [--phone] [--quiet (no pictures)] [--numbers (nothing drawn, so that both run at sixty frames a second)] [--fine (sharper pictures, fewer frames)] [--only board,rope,change,stop,point,fall,close]
import { mkdirSync, writeFileSync } from 'node:fs';
import { join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { aboard, Bad, blind, browsed, facts, lets, shot, steers, until } from './see.mjs';

const args = process.argv.slice(2), flag = (n) => args.includes(`--${n}`) && args.splice(args.indexOf(`--${n}`), 1).length > 0, taken = (n) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : null);
const good = flag('good'), phone = flag('phone'), quiet = flag('quiet'), numbers = flag('numbers'), fine = flag('fine') ? 0.85 : 0.4, only = taken('only')?.split(','), [folder] = args;

export const notes = (page) => page.evaluate(() => {
  const { voyage: v, together } = window.walk, rows = (window.noted = []), was = v.after.bind(v);
  v.after = (dt, now, eye, way) => {
    const f = [...together.friends.values()][0], d = v.row, on = f?.at && f.said?.on === 'raft', local = on ? v.pose.in(f.at) : null, own = v.on === 'raft' ? v.local : null;
    rows.push([Date.now() / 1000, v.time, d[0], d[1], d[2], d[3], d[4], d[5], d[6], own ? own[0] : 9, own ? own[2] : 9, ...(local ?? [9, 9, 9]), v.crew.captain === v.me ? 1 : 0, v.wrong ?? 0, f?.leans ?? 0]);
    return was(dt, now, eye, way);
  };
});

export function apart(a, b) {
  const at = (rows, s) => {
    let i = rows.findIndex((r) => r[1] >= s);
    if (i < 1) return null;
    const p = rows[i - 1], q = rows[i], u = (s - p[1]) / (q[1] - p[1] || 1);
    return p.map((v, k) => v + (q[k] - v) * u);
  };
  return b.flatMap((r) => {
    const o = at(a, r[1]);
    return o && Math.abs(o[0] - r[0]) < 5 ? [{ t: r[0], along: Math.hypot(r[2] - o[2], r[4] - o[4]), up: r[3] - o[3], behind: o[0] - r[0], turn: 2 * Math.acos(Math.min(1, Math.abs(r[5] * o[5] + r[6] * o[6] + r[7] * o[7] + r[8] * o[8]))) * 57.3, stood: o[9] < 9 && r[11] < 9 ? Math.hypot(r[11] - r[16] - o[9], r[13] - o[10]) : null, deck: r[12], sails: r[14] }] : [];
  });
}

const r3 = (v) => Math.round(v * 1000) / 1000;
export const summed = (d) => {
  const by = (f) => d.map(f).filter((v) => v !== null && Number.isFinite(v)).sort((x, y) => x - y), told = (l) => ({ half: r3(l[l.length >> 1] ?? 0), most19of20: r3(l[Math.floor(l.length * 0.95)] ?? 0), worst: r3(l.at(-1) ?? 0) });
  return { frames: d.length, alongTheWater: told(by((x) => x.along)), upAndDown: told(by((x) => Math.abs(x.up))), turnDegrees: told(by((x) => x.turn)), secondsBehind: told(by((x) => Math.abs(x.behind))), whereTheOtherStands: told(by((x) => x.stood)) };
};

export function curves(d, marks) {
  const w = 1100, h = 110, t0 = d[0].t, long = d.at(-1).t - t0, all = [['her place, how far apart along the water: 0 to 0.3 m', (x) => x.along, 0, 0.3], ['her height, how far apart: -0.1 to 0.1 m', (x) => x.up, -0.1, 0.1], ['her turn, how far apart: 0 to 5 degrees', (x) => x.turn, 0, 5], ['the other seen over the deck: -0.1 to 0.1 m', (x) => (x.deck < 9 ? x.deck - 0.02 : 0), -0.1, 0.1]], X = (t) => ((t - t0) / long) * w;
  return `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 ${w} ${all.length * (h + 30) + 20}" font-family="sans-serif" font-size="13"><rect width="100%" height="100%" fill="#fff"/>${all.map(([name, of, lo, hi], k) => `<text x="4" y="${k * (h + 30) + 16}">${name}</text><rect y="${k * (h + 30) + 22}" width="${w}" height="${h}" fill="#f1f5f7"/><polyline fill="none" stroke="#1f6f8b" stroke-width="1.3" points="${d.map((x) => `${X(x.t).toFixed(1)},${(k * (h + 30) + 22 + h * (1 - (Math.max(lo, Math.min(hi, of(x))) - lo) / (hi - lo))).toFixed(1)}`).join(' ')}"/>`).join('')}${marks.filter(([, t]) => t >= t0).map(([name, t], i) => `<line x1="${X(t).toFixed(1)}" x2="${X(t).toFixed(1)}" y1="22" y2="${all.length * (h + 30)}" stroke="#c0562a" stroke-dasharray="3 3"/><text x="${(X(t) + 3).toFixed(1)}" y="${all.length * (h + 30) + 12 - (i % 2) * 0}" fill="#c0562a" font-size="11">${name}</text>`).join('')}</svg>`;
}

async function main() {
  mkdirSync(folder, { recursive: true });
  const size = phone ? [390, 844] : [800, 450], b = await browsed(good ? { rate: 30 } : Bad), one = await b.opens({ phone, size, share: fine, name: 'one' }), two = await b.opens({ phone, size, share: fine, name: 'two' }), marks = [], wants = (n) => !only || only.includes(n);
  const both = async (name) => {
    marks.push([name, Date.now() / 1000]);
    if (!quiet && !numbers) await Promise.all([shot(one, join(folder, `${name}-one.png`)), shot(two, join(folder, `${name}-two.png`))]);
    console.log(name, '\n  one', JSON.stringify(await facts(one)), '\n  two', JSON.stringify(await facts(two)));
  }, looks = (page, yaw, pitch) => page.evaluate(([y, p]) => Object.assign(window.walk.state, { yaw: window.walk.voyage.pose.yaw + y, pitch: p }), [yaw, pitch]), pause = (ms) => one.waitForTimeout(ms);
  for (const [p, who] of [[one, 0], [two, 3]]) await p.evaluate((w) => (window.walk.state.who = w), who);
  await until(one, () => window.walk.together.friends.size > 0, null, 15000);
  await aboard(one);
  await steers(one);
  await until(two, () => window.walk.voyage.touched && window.walk.voyage.others.size, null, 8000);
  await pause(800);
  await aboard(two, [0.2, 0.02, 0.2], false);
  if (numbers) await Promise.all([blind(one), blind(two)]);
  await Promise.all([notes(one), notes(two)]);
  await pause(2500);
  await looks(one, 0.1, -0.05);
  await looks(two, Math.PI - 0.1, -0.25);
  await pause(400);
  if (wants('board')) await both('board');
  if (wants('rope')) {
    await two.evaluate(() => {
      const { voyage: v } = window.walk;
      v.local = [-0.5, 0.02, -0.9];
      v.uses();
    });
    await steers(two);
    await pause(3500);
    await looks(one, -1.35, -0.2);
    await looks(two, 1.35, -0.2);
    await pause(500);
    await both('rope');
  }
  if (wants('change')) {
    marks.push(['lets go', Date.now() / 1000]);
    await one.evaluate(() => window.walk.voyage.uses());
    await pause(1500);
    await one.evaluate(() => {
      window.walk.voyage.local = [-0.5, 0.02, -1.1];
      window.walk.voyage.uses();
    });
    await pause(3000);
    await looks(one, 1.35, -0.2);
    await looks(two, -1.35, -0.2);
    await pause(400);
    await both('change');
  }
  if (wants('stop')) {
    marks.push(['stops 2 s', Date.now() / 1000]);
    for (const p of [one, two]) await p.evaluate(() => {
      window.standin.stopped = true;
      setTimeout(() => (window.standin.stopped = false), 2000);
    });
    await pause(2600);
    await both('stop');
    await pause(1500);
  }
  if (wants('point')) {
    await lets(one);
    await one.evaluate(() => {
      const { voyage: v } = window.walk;
      if (v.works) v.uses();
      Object.assign(v, { local: [0.5, 0.02, 1.2] });
      v.sitsDown();
    });
    await two.evaluate(() => window.walk.voyage.works || window.walk.voyage.uses());
    await looks(one, 0.5, 0.02);
    await looks(two, 0.12, -0.12);
    await pause(1200);
    await one.evaluate(() => window.walk.state.waves++);
    await pause(900);
    await both('point');
    await pause(1500);
  }
  if (wants('fall')) {
    await lets(one);
    await lets(two);
    await two.evaluate(() => {
      const { voyage: v } = window.walk;
      if (v.works) v.uses();
      v.local = [0.75, 0.02, 0.1];
      window.reaches = setInterval(() => {
        const f = [...window.walk.together.friends.values()][0], at = v.feet(), to = f?.at ?? v.pose.out([4, 0, 0]);
        Object.assign(window.walk.state, { yaw: Math.atan2(to[0] - at[0], to[2] - at[2]), pitch: v.on === 'raft' && f?.said?.on === 'sea' ? -0.5 : -0.15 });
        if (v.reachable() && window.mayReach) v.uses(), (window.mayReach = false);
      }, 60);
    });
    await pause(5000);
    await one.evaluate(() => {
      const { voyage: v, state } = window.walk;
      Object.assign(v, { local: [1.02, 0.02, 0.9], how: 0 });
      const x = v.pose.axes[0];
      v.falls(x[0], x[2]);
      window.swims = setInterval(() => {
        const at = v.feet(), to = v.pose.out([0.7, 0, -0.3]);
        Object.assign(state, { yaw: Math.atan2(to[0] - at[0], to[2] - at[2]), pitch: 0.12 });
        const local = v.pose.in(at), near = Math.abs(local[0]) < 1.9 && Math.abs(local[2]) < 1.9;
        if (v.on === 'sea' && near && !window.mayClimb) return void state.keys.delete('KeyW');
        v.on === 'sea' ? state.keys.add('KeyW') : (state.keys.clear(), clearInterval(window.swims));
      }, 60);
    });
    await pause(1500);
    await both('fall');
    await two.evaluate(() => (window.mayReach = true));
    await until(two, () => window.walk.voyage.pulls, null, 6000);
    await one.evaluate(() => (window.mayClimb = true));
    await both('hand');
    console.log('pulled out:', await until(one, () => window.walk.voyage.on === 'raft', null, 12000));
    await pause(1500);
    await both('out');
  }
  const [a, c] = await Promise.all([one, two].map((p) => p.evaluate(() => window.noted)));
  const d = apart(a, c);
  writeFileSync(join(folder, 'curves.svg'), curves(d, marks));
  writeFileSync(join(folder, 'apart.json'), JSON.stringify(summed(d), null, 1));
  console.log(JSON.stringify(summed(d)), `frames a second: ${(a.length / (a.at(-1)[0] - a[0][0])).toFixed(1)}, ${(c.length / (c.at(-1)[0] - c[0][0])).toFixed(1)}`);
  if (wants('close')) {
    const sails = await one.evaluate(() => window.walk.voyage.crew.captain === window.walk.voyage.me), [gone, stays] = sails ? [one, two] : [two, one], before = await facts(stays);
    await gone.close();
    await stays.waitForTimeout(4500);
    console.log('the one who sailed her has gone\n  before', JSON.stringify(before), '\n  after ', JSON.stringify(await facts(stays)));
  }
  for (const e of new Set(b.said)) console.log('trouble', e.slice(0, 400));
  await b.close();
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) await main();
