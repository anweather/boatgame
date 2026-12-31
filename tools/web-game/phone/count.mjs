// Counts what a phone of 390 by 844 is asked for at the four places (the cay, at sea with the village coming in, home's dock, by the fire at dusk): triangles and draws by thing, how many times each dot is worked out, by what and with how many sums, what lies on the card, what is sent a frame, and the milliseconds of script with the processor as it is and slowed four and six times. The sums, hard sums and readings of a dot are those truly taken, every choice as it falls (sums.mjs has each shader count itself). Usage: node tools/web-game/phone/count.mjs [--was <commit> (that commit's page)] [--only cay,sea (pier and street too: the landing of the town in the caps and its street at dusk; mole and furnace: the Smoking Mountain's from the mole's head, and its landing at dusk; quay and way: the White Salt City's from the quay, and its causeway at dusk; far: home's dock looking to the mountain, lane: to the salt barges)] [--json file]
import { writeFileSync } from 'node:fs';
import { join } from 'node:path';
import { Further, Places, here, laid, opened } from './lib.mjs';
import { counting, shadersOf } from './sums.mjs';

const args = process.argv.slice(2), taken = (n) => (args.includes(`--${n}`) ? args[args.indexOf(`--${n}`) + 1] : null), was = taken('was'), only = taken('only')?.split(',') ?? Places, further = only.some((p) => Further.includes(p)), folder = laid(was ? { from: was, to: join(here, 'out-was') } : {});
const Things = { sea: ['fair', 'dark', 'water', 'surf', 'water fair', 'water dark'], sky: ['sky'], sand: ['ground', 'holedGround'], paint: ['town', 'room', 'vista', 'shine'], people: ['person', 'people', 'blob', 'under'], plants: ['grass', 'leaves', 'flora'], raft: ['raft solid', 'raft cloth', 'rope', 'ropes'], 'smoke and halos': ['smoke', 'halo'] };

const timed = `(() => {
  const real = requestAnimationFrame;
  window.scripts = [];
  window.requestAnimationFrame = (f) => real((now) => {
    const from = performance.now();
    f(now);
    window.scripts.push(performance.now() - from);
  });
})();`;

async function asks(share) {
  const { page, said, close } = await opened({ folder, share, further, before: timed }), slows = await page.context().newCDPSession(page), out = {};
  for (const p of only) {
    await page.evaluate(async (p) => {
      window.books.blind = true;
      await window.through.goes(p);
      for (let i = 0, still = 0; i < 400 && still < 10; i++) {
        await new Promise((r) => requestAnimationFrame(r));
        still = window.walk.state.left === 0 && !window.walk.drawn.opening ? still + 1 : 0;
      }
      window.step = setInterval(() => window.through.step(), 30);
    }, p);
    const taken = (await page.evaluate(async () => {
      const { books, walk } = window, b = walk.drawn, start = { sent: books.sent, calls: books.calls }, n = 60;
      books.draws.clear();
      let shade = 0;
      for (let i = 0; i < n; i++) {
        await new Promise((r) => requestAnimationFrame(r));
        shade += b.shadowed?.triangles ?? 0;
      }
      const by = [...books.draws].map(([name, d]) => [name, d.draws / n, d.triangles / n, d.corners / n]), held = {};
      for (const { bytes, what } of books.held.values()) held[what.split(' ')[0]] = (held[what.split(' ')[0]] ?? 0) + bytes;
      return { by, held, big: [...books.held.values()].sort((x, y) => y.bytes - x.bytes).slice(0, 8), sent: (books.sent - start.sent) / n, calls: (books.calls - start.calls) / n, heap: performance.memory.usedJSHeapSize };
    }));
    taken.script = {};
    for (const rate of [1, 4, 6]) {
      await slows.send('Emulation.setCPUThrottlingRate', { rate });
      taken.script[rate] = await page.evaluate(async () => {
        const { scripts } = window;
        await new Promise((r) => setTimeout(r, 400));
        scripts.length = 0;
        for (let i = 0; i < 70; i++) await new Promise((r) => requestAnimationFrame(r));
        const all = scripts.slice(0, -1).filter((x) => x > 0.05).sort((x, y) => x - y);
        return [all[Math.floor(all.length / 2)], all[Math.floor(all.length * 0.95)]];
      });
    }
    await slows.send('Emulation.setCPUThrottlingRate', { rate: 1 });
    await page.evaluate(() => clearInterval(window.step));
    out[p] = taken;
  }
  await close();
  return { out, said };
}

async function dots() {
  const head = '#version 300 es\nprecision highp float;\nprecision highp int;\n', shaders = {};
  writeFileSync(join(folder, 'package.json'), '{ "type": "module" }');
  for (const { frag } of Object.values(await shadersOf(folder))) {
    const text = counting(frag);
    if (text) shaders[head + frag] = text;
  }
  const { page, said, close } = await opened({ folder, share: 1, bare: true, still: true, further, before: `window.countingShaders = ${JSON.stringify(shaders)};` }), out = {};
  for (const p of only) {
    out[p] = await page.evaluate(async ([p, Things]) => {
      const { books, walk } = window, turn = () => window.pump(), things = [...Object.keys(Things), 'other'], thingOf = (n) => Object.keys(Things).find((t) => Things[t].includes(n)) ?? 'other', share = {};
      window.share = 0.2;
      await window.goes(p, 60);
      window.share = 1;
      await turn();
      const { gl, canvas } = walk.drawn, read = () => {
        const d = new Uint8Array(canvas.width * canvas.height * 4), sum = [0, 0, 0];
        gl.readPixels(0, 0, canvas.width, canvas.height, gl.RGBA, gl.UNSIGNED_BYTE, d);
        for (let i = 0; i < d.length; i += 4) for (let c = 0; c < 3; c++) sum[c] += d[i + c];
        return sum.map((s) => s / (canvas.width * canvas.height));
      }, now = walk.drawn, real = now.frame.bind(now);
      let last = null;
      now.frame = (o) => (last = o, real(o));
      await turn();
      await turn();
      walk.state.walking = false;
      const draws = () => {
        gl.bindFramebuffer(gl.FRAMEBUFFER, null);
        gl.clearColor(0, 0, 0, 1);
        gl.clear(gl.COLOR_BUFFER_BIT);
        real(last);
      };
      for (let k = 0; k < things.length; k += 3) {
        const three = things.slice(k, k + 3);
        books.counting = (n) => [0, 1, 2].map((c) => (thingOf(n) === three[c] ? 1 : 0));
        draws();
        read().forEach((s, c) => three[c] && (share[three[c]] = s));
      }
      const work = {};
      for (const t of things) {
        if (!share[t]) continue;
        books.counting = (n) => thingOf(n) === t;
        draws();
        const [sums, hard, reads] = read();
        work[t] = [sums * 32, hard * 4, reads];
      }
      books.counting = null;
      delete now.frame;
      walk.state.walking = true;
      return { share, work };
    }, [p, Things]);
  }
  await close();
  return { out, said };
}

const [a, b] = await Promise.all([asks(0.5), dots()]), n = (v, k = 0) => v.toLocaleString('en', { maximumFractionDigits: k, minimumFractionDigits: k }), all = {};
for (const p of only) {
  const x = a.out[p], y = b.out[p], sum = (k) => x.by.filter(([name]) => name).reduce((s, r) => s + r[k], 0);
  all[p] = { ...x, ...y };
  console.log(`\n${p}: ${n(sum(2))} triangles in ${n(sum(1))} draws; ${n(x.calls)} calls and ${n(x.sent / 1e3, 1)} KB sent a frame; script ${[1, 4, 6].map((r) => `x${r} ${n(x.script[r][0], 1)} (${n(x.script[r][1], 1)})`).join(', ')} ms; ${n(Object.values(x.held).reduce((s, v) => s + v, 0) / 1e6, 1)} MB on the card (${Object.entries(x.held).map(([k, v]) => `${k} ${n(v / 1e6, 1)}`).join(', ')}); the page's own memory ${n(x.heap / 1e6)} MB`);
  console.log(`  dots worked out for each dot shown: ${n(Object.values(y.share).reduce((s, v) => s + v, 0), 2)} (${Object.entries(y.share).map(([k, v]) => `${k} ${n(v, 2)}`).join(', ')})`);
  const works = [0, 1, 2].map((c) => Object.values(y.work).reduce((s, w) => s + w[c], 0));
  console.log(`  for each dot shown ${n(works[0])} sums, ${n(works[1], 1)} hard sums, ${n(works[2], 1)} readings (${Object.entries(y.work).map(([k, w]) => `${k} ${n(w[0])}/${n(w[1], 1)}/${n(w[2], 1)}`).join(', ')})`);
  console.log(`  by program: ${x.by.sort((r, s) => s[2] - r[2]).map(([name, d, t]) => `${name} ${n(t / 1e3, 1)}k/${n(d, 1)}`).join(', ')}`);
  console.log(`  largest: ${x.big.map((o) => `${o.what} ${n(o.bytes / 1e6, 1)}`).join(', ')}`);
}
const said = [...a.said, ...b.said];
if (said.length) console.log(`trouble: ${[...new Set(said)].join('\n').slice(0, 2000)}`);
if (taken('json')) writeFileSync(taken('json'), JSON.stringify(all, null, 1));
