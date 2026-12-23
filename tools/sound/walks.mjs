#!/usr/bin/env node
// A town heard on a walk, with no ears and no speakers: `path <file>` walks the page's own body through the made town in the caps (tools/walk-page/make.mjs), from the quay by the market into a home and up on to a bridge, in sixty seconds, and writes where it was; `mix <path file> <folder> [name hour ...]` plays that walk through the page's own sound.js in headless Chromium, faster than time, and writes one .wav an hour and what was heard each half second.
import { createServer } from 'node:http';
import { existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { dirname, extname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { Worker, isMainThread, parentPort, workerData } from 'node:worker_threads';
import { bodyIn, townOf, way } from '../walk-page/route.mjs';

const root = resolve(dirname(fileURLToPath(import.meta.url)), '../..'), out = join(root, 'tools/walk-page/out'), Seconds = 60, Often = 20, Rate = 44100, Patient = 30000;
const Stops = [{ name: 'the market', at: [292.5, 7.5, 189.5], rests: 3 }, { name: 'a home', at: [274.4, 7.9, 203.1], rests: 7 }, { name: 'the stair', at: [268, 7.3, 197], rests: 0 }, { name: 'the bridge', at: [271, 14.9, 182.5], rests: 6 }];

async function legOf(k) {
  const body = bodyIn(await townOf('cap-landing')), to = Stops[k];
  if (k) {
    body.at = [...Stops[k - 1].at];
    body.ready();
    body.set(...Stops[k - 1].at);
  }
  const r = way(body, [...body.at], to.at, { within: 0.5, greed: 1.8, most: 150000 });
  if (!r.path) throw new Error(`no way to ${to.name}: came to ${r.near}`);
  return r.path;
}

async function path(file) {
  const town = await townOf('cap-landing'), marks = [];
  const all = await Promise.all(Stops.map((_, leg) => new Promise((done, fails) => new Worker(fileURLToPath(import.meta.url), { workerData: { leg } }).once('message', done).once('error', fails))));
  const far = all.flat().reduce((n, p, i, l) => n + (i ? Math.hypot(p[0] - l[i - 1][0], p[2] - l[i - 1][2]) : 0), 0), pace = far / (Seconds - Stops.reduce((n, s) => n + s.rests, 0)), said = [];
  let at = all[0][0], yaw = 0;
  const note = () => {
    const smooth = said.at(-1)?.at ?? at, p = at.map((v, i) => smooth[i] + (v - smooth[i]) * (i === 1 ? 0.35 : 0.5));
    said.push({ t: said.length / Often, at: p, yaw, over: at[1] - town.heightAt(at[0], at[2]) });
  };
  for (let k = 0; k < all.length; k++) {
    let left = 0;
    for (const p of all[k]) {
      let d = Math.hypot(p[0] - at[0], p[2] - at[2]);
      if (d > 1e-3) {
        const to = Math.atan2(p[0] - at[0], p[2] - at[2]);
        yaw += Math.atan2(Math.sin(to - yaw), Math.cos(to - yaw)) * 0.25;
      }
      const a = at, whole = d;
      while (left + d >= pace / Often) {
        d -= pace / Often - left;
        left = 0;
        at = a.map((v, i) => v + (p[i] - v) * (1 - d / whole));
        note();
      }
      left += d;
      at = p;
    }
    marks.push({ name: Stops[k].name, t: said.length / Often });
    for (let i = 0; i < Stops[k].rests * Often; i++) {
      yaw += 0.012 * Math.sin(i / 25);
      note();
    }
  }
  writeFileSync(file, JSON.stringify({ pace, far, marks, said }));
  console.log(`${far.toFixed(0)} m at ${pace.toFixed(2)} m/s; ${marks.map((m) => `${m.name} at ${m.t.toFixed(0)} s`).join(', ')}`);
}

function served() {
  const kinds = { '.js': 'text/javascript', '.json': 'application/json' };
  return new Promise((done) => {
    const s = createServer((q, r) => {
      const name = new URL(q.url, 'http://x').pathname, file = join(out, name);
      if (name === '/') return void r.writeHead(200, { 'content-type': 'text/html' }).end('<!DOCTYPE html><title>heard</title>');
      if (!existsSync(file)) return void r.writeHead(404).end();
      r.writeHead(200, { 'content-type': kinds[extname(file)] ?? 'application/octet-stream' }).end(readFileSync(file));
    }).listen(0, '127.0.0.1', () => done({ at: `http://127.0.0.1:${s.address().port}/`, close: () => s.close() }));
  });
}

async function played({ walk, hour, shape, rate, wet, begins }) {
  const m = await import('/sound.js'), seconds = walk.said.length / 20, context = new OfflineAudioContext(2, Math.ceil(seconds * rate), rate), { town, buffers } = await m.brought(context, 'cap-landing', '/');
  const ears = new m.Ears(context, town, buffers, shape), told = [];
  let failed = null;
  const turn = (i) => {
    const p = walk.said[i], was = walk.said[Math.max(0, i - 1)], at = context.currentTime, moved = Math.hypot(p.at[0] - was.at[0], p.at[2] - was.at[2]);
    if (moved) ears.walk(p.at, p.over, moved, moved * 20 > 2.4, at);
    if (i % 2 === 0) ears.hear([p.at[0], p.at[1] + 1.6, p.at[2]], [Math.sin(p.yaw), 0, Math.cos(p.yaw)], { clock: begins + i / 20, hour, wet }, at);
    if (i % 10 === 0) told.push({ t: i / 20, heard: ears.now.map((h) => [town.sounds[Math.floor(h.own / 97)].name, Number(h.loud.toFixed(3)), Number(h.dull.toFixed(2))]) });
  };
  for (let i = 1; i < walk.said.length; i++) context.suspend(i / 20).then(() => {
    try {
      turn(i);
    } catch (e) {
      failed ??= `at ${i / 20} s: ${e.stack}`;
    }
    context.resume();
  });
  turn(0);
  const b = await context.startRendering();
  if (failed) throw new Error(failed);
  const both = new Float32Array(b.length * 2);
  for (let c = 0; c < 2; c++) b.getChannelData(c).forEach((v, i) => (both[i * 2 + c] = v));
  const bytes = new Uint8Array(both.buffer);
  let text = '';
  for (let i = 0; i < bytes.length; i += 32768) text += String.fromCharCode.apply(null, bytes.subarray(i, i + 32768));
  return { sound: btoa(text), told };
}

function wav(floats) {
  const head = Buffer.alloc(44), size = floats.length;
  head.write('RIFF', 0);
  head.writeUInt32LE(36 + size, 4);
  head.write('WAVEfmt ', 8);
  head.writeUInt32LE(16, 16);
  head.writeUInt16LE(3, 20);
  head.writeUInt16LE(2, 22);
  head.writeUInt32LE(Rate, 24);
  head.writeUInt32LE(Rate * 8, 28);
  head.writeUInt16LE(8, 32);
  head.writeUInt16LE(32, 34);
  head.write('data', 36);
  head.writeUInt32LE(size, 40);
  return Buffer.concat([head, floats]);
}

async function tried(browser, at, asked, name) {
  for (let k = 1; ; k++) {
    const page = await browser.newPage(), late = new Promise((done) => setTimeout(done, Patient, null));
    await page.goto(at);
    const made = await Promise.race([page.evaluate(played, asked), late]);
    page.close().catch(() => {});
    if (made) return made;
    if (k === 3) throw new Error(`${name} stood still three times`);
    console.error(`${name}: the browser stood still for ${Patient / 1000} s, once more`);
  }
}

async function mix(file, folder, ...asked) {
  const walk = JSON.parse(readFileSync(file, 'utf8')), town = await townOf('cap-landing'), site = await served(), { chromium } = createRequire(import.meta.url)('playwright'), browser = await chromium.launch();
  mkdirSync(folder, { recursive: true });
  const hours = asked.length ? Array.from({ length: asked.length / 2 }, (_, i) => [asked[i * 2], Number(asked[i * 2 + 1])]) : [['noon', 11.75], ['dusk', 18.6], ['two-in-the-morning', 2]];
  await Promise.all(hours.map(async ([name, hour], i) => {
    const asked = { walk, hour, wet: 0, begins: 40000 + 700 * i, rate: Rate, shape: { rooms: town.facts.rooms.map(({ at, size, turn, doors }) => ({ at, size, turn, doors })), canopies: town.facts.canopies } };
    const { sound, told } = await tried(browser, site.at, asked, name);
    writeFileSync(join(folder, `${name}.wav`), wav(Buffer.from(sound, 'base64')));
    writeFileSync(join(folder, `${name}.json`), JSON.stringify(told));
    for (const t of told.filter((_, k) => k % 12 === 6)) console.log(`${name} ${t.t}: ${t.heard.map((h) => h.join(' ')).join('; ')}`);
  }));
  await browser.close();
  site.close();
  process.exit(0);
}

const [what, ...rest] = process.argv.slice(2);
if (!isMainThread) parentPort.postMessage(await legOf(workerData.leg));
else if (what === 'path') await path(...rest);
else if (what === 'mix') await mix(...rest);
else throw new Error('walks.mjs path <file> | mix <path file> <folder> [name hour ...]');
