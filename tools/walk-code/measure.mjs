// Measures the ways the game's C# runs in the browser, with the quay served (serve.mjs): on a bare page how long each takes to come at 10 Mbit/s on a processor four times slower, what a hundred people cost a frame, what stays in memory and whether its numbers are .NET's; and on the quay itself how long until the first step. Usage: node tools/walk-code/measure.mjs bare|quay [way] (ways: hand, turned, net, net&packed, ahead)
import { readFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { join } from 'node:path';
import { here } from './make.mjs';

const { chromium } = createRequire(import.meta.url)('playwright'), [what, only] = process.argv.slice(2);
const browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
const middle = (all) => all.sort((a, b) => a - b)[all.length >> 1];

async function opened(slow, wide) {
  const context = await browser.newContext({ viewport: wide ?? { width: 390, height: 700 } }), page = await context.newPage(), cdp = await context.newCDPSession(page), sent = { bytes: 0 };
  page.on('pageerror', (e) => console.log('trouble:', e.message));
  await cdp.send('Network.enable');
  cdp.on('Network.loadingFinished', (e) => (sent.bytes += e.encodedDataLength));
  if (slow) {
    await cdp.send('Network.emulateNetworkConditions', { offline: false, latency: 40, downloadThroughput: 1.25e6, uploadThroughput: 1.25e6 });
    await cdp.send('Emulation.setCPUThrottlingRate', { rate: 4 });
  }
  return { context, page, cdp, sent };
}

const comes = (way) => {
  history.replaceState(null, '', way.includes('packed') ? '?packed' : '?');
  const t = performance.now();
  if (way === 'turned') return import('./same.js').then((m) => ((window.game = m), m.SolidFolk$.Round, performance.now() - t));
  return import(way === 'ahead' ? './ahead.js' : './net.js').then((m) => m.begun()).then((n) => ((window.net = n), n.door.Round(), performance.now() - t));
};

const hundred = (way) => {
  const each = (n, one) => {
    for (let i = 0; i < 200; i++) one(i);
    const all = [];
    for (let k = 0; k < 9; k++) {
      const t = performance.now();
      for (let i = 0; i < n; i++) one(i);
      all.push((performance.now() - t) / n);
    }
    return all.sort((a, b) => a - b)[4];
  };
  const flat = [];
  for (let k = 0; k < 100; k++) flat.push((k % 10) * 0.9 + 0.3, 0, Math.floor(k / 10) * 0.9 + 0.3);
  if (way !== 'turned') {
    const d = window.net.door;
    return { walker: each(200, (i) => (d.Stand(flat), d.Step(4 + (i % 9) * 0.1, 0, 4, 0.02, 0, 0.01))), everybody: each(20, () => (d.Stand(flat), d.Everybody())) };
  }
  const { SolidFolk$: S, Vector3$: V } = window.game, v = (x, y, z) => V.make_Single_Single_Single(Math.fround(x), Math.fround(y), Math.fround(z)), key = {};
  const all = () => {
    const out = [];
    for (let i = 0; i < 300; i += 3) out.push(v(flat[i], flat[i + 1], flat[i + 2]));
    return out;
  };
  return {
    walker: each(200, (i) => (S.Stand(key, all()), S.Step(v(4 + (i % 9) * 0.1, 0, 4), v(0.02, 0, 0.01)).x)),
    everybody: each(20, () => {
      const people = all(), by = v(0.02, 0, 0.01);
      S.Stand(key, people);
      let sum = 0;
      for (const p of people) sum += S.Step(p, by).x;
      return sum;
    }),
  };
};

if (what === 'bare')
  for (const way of ['turned', 'net', 'net&packed', 'ahead'].filter((w) => !only || w === only)) {
    const took = [];
    let sent;
    for (let k = 0; k < 3; k++) {
      const o = await opened(true);
      await o.page.goto('http://127.0.0.1:8150/bare.html');
      o.sent.bytes = 0;
      took.push(await o.page.evaluate(comes, way));
      await o.page.waitForTimeout(200);
      sent = o.sent.bytes;
      await o.context.close();
    }
    const { page, cdp, context } = await opened(false), heap = async () => (await cdp.send('HeapProfiler.collectGarbage'), (await cdp.send('Runtime.getHeapUsage')));
    await page.goto('http://127.0.0.1:8150/bare.html');
    const was = await heap(), quick = await page.evaluate(comes, way), now = await heap(), wasm = await page.evaluate(() => window.net?.held() ?? 0);
    const said = await page.evaluate((w) => Array.from(new Int32Array(Float32Array.from(w === 'turned' ? window.game.Thousand$.All() : Array.from(window.net.door.Same())).buffer)), way);
    const cost = await page.evaluate(hundred, way);
    await cdp.send('Emulation.setCPUThrottlingRate', { rate: 4 });
    const slow = await page.evaluate(hundred, way);
    const net = new Int32Array(new Uint8Array(readFileSync(join(here, 'build/net.bin'))).buffer), off = [...net.keys()].filter((i) => net[i] !== said[i]).length;
    console.log(JSON.stringify({ way, sentKB: Math.round(sent / 1024), comesSlowMs: Math.round(middle(took)), comesHereMs: Math.round(quick), heapKB: Math.round((now.usedSize - was.usedSize) / 1024), wasmMB: wasm / 1048576, hundred: cost, hundredSlow: slow, notDotnets: `${off} of ${net.length}` }));
    await context.close();
  }

if (what === 'quay') {
  const all = {};
  for (let k = 0; k < 3; k++)
    for (const way of ['hand', 'turned', 'net'].filter((w) => !only || w === only)) {
      const { page, context } = await opened(true, { width: 260, height: 460 });
      await page.goto(`http://127.0.0.1:8150/?by=${way}`);
      await page.waitForFunction(() => window.quay?.state.waited !== undefined, null, { timeout: 60000, polling: 50 });
      const got = await page.evaluate(() => [quay.state.ready + quay.state.waited, quay.state.waited]);
      (all[way] ??= []).push(got);
      await context.close();
    }
  for (const [way, got] of Object.entries(all)) console.log(way, 'can walk after ms:', got.map((g) => Math.round(g[0])).join(' '), ' waited for the code alone:', got.map((g) => Math.round(g[1])).join(' '));
}
await browser.close();
