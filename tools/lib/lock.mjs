// The machine-wide graphics lock (T07): one tool at a time that measures frame times or takes pictures, across every clone on this machine; a file in the user's temp folder naming its holder, freed on exit, and taken over when its holder has died or stopped beating.
import { closeSync, existsSync, mkdirSync, openSync, readdirSync, readFileSync, statSync, unlinkSync, utimesSync, writeFileSync, writeSync } from 'node:fs';
import { homedir, hostname, tmpdir } from 'node:os';
import path from 'node:path';
import { randomUUID } from 'node:crypto';
import { root } from './machine.mjs';

export const lockFile = () => process.env.BOAT_GRAPHICS_LOCK
  ?? path.join(process.platform === 'win32' ? path.join(homedir(), 'AppData', 'Local', 'Temp') : tmpdir(), 'boatgame-graphics.lock');

export const lastFile = (file = lockFile()) => `${file}.last`;

export const queueDir = (file = lockFile()) => `${file}.queue`;

export const staleSeconds = 20 * 60;
export const queueStaleSeconds = 60;
const beatSeconds = 30;
const sleep = (ms) => new Promise((r) => setTimeout(r, ms));
const clock = (ms) => new Date(ms).toTimeString().slice(0, 8);
const minutes = (s) => (s >= 60 ? `${Math.floor(s / 60)} min ${String(s % 60).padStart(2, '0')} s` : `${s} s`);

export function alive(pid) {
  try { process.kill(pid, 0); return true; } catch (e) { return e.code === 'EPERM'; }
}

export function holder(file = lockFile()) {
  try {
    const h = JSON.parse(readFileSync(file, 'utf8'));
    return { ...h, beat: statSync(file).mtimeMs };
  } catch (e) {
    if (e.code === 'ENOENT') return null;
    try { return { broken: true, beat: statSync(file).mtimeMs }; } catch { return null; }
  }
}

export function stale(h, { now = Date.now(), isAlive = alive, staleAfter = staleSeconds } = {}) {
  if (!h) return true;
  if (now - h.beat > staleAfter * 1000) return true;
  if (h.broken) return now - h.beat > 10 * 1000;
  if (h.host === hostname() && !isAlive(h.pid)) return true;
  return false;
}

export const refusalPatienceMs = 5000;
export const refusedForNow = (e, platform = process.platform) => platform === 'win32' && ['EPERM', 'EACCES', 'EBUSY'].includes(e?.code);

export function tryCreate(file, mine, { open = openSync, platform = process.platform } = {}) {
  let fd;
  try {
    fd = open(file, 'wx');
  } catch (e) {
    if (e.code === 'EEXIST') return 'held';
    if (refusedForNow(e, platform)) return e;
    throw e;
  }
  writeSync(fd, JSON.stringify(mine));
  closeSync(fd);
  return 'taken';
}

const pause = (ms) => Atomics.wait(new Int32Array(new SharedArrayBuffer(4)), 0, 0, ms);

export function unlinkPatiently(file, { unlink = unlinkSync, platform = process.platform, patience = refusalPatienceMs } = {}) {
  const giveUp = Date.now() + patience;
  for (;;) {
    try { unlink(file); return true; } catch (e) {
      if (e.code === 'ENOENT') return true;
      if (!refusedForNow(e, platform) || Date.now() > giveUp) return false;
      pause(10);
    }
  }
}

function removeIf(file, token) {
  const h = holder(file);
  if (h && h.token === token) unlinkPatiently(file);
}

function entryOf(dir, name) {
  try {
    const e = JSON.parse(readFileSync(path.join(dir, name), 'utf8'));
    return { ...e, name, beat: statSync(path.join(dir, name)).mtimeMs };
  } catch { return null; }
}

export function queue(file = lockFile(), { now = Date.now(), isAlive = alive, staleAfter = queueStaleSeconds } = {}) {
  const dir = queueDir(file);
  let names = [];
  try { names = readdirSync(dir).filter((n) => n.endsWith('.json')).sort(); } catch { return []; }
  const live = [];
  for (const n of names) {
    const e = entryOf(dir, n);
    const gone = !e || now - e.beat > staleAfter * 1000 || (e.host === hostname() && !isAlive(e.pid));
    if (gone) { try { unlinkSync(path.join(dir, n)); } catch { } continue; }
    live.push(e);
  }
  return live;
}

function join(file, mine, asked) {
  const dir = queueDir(file);
  mkdirSync(dir, { recursive: true });
  const name = `${String(asked).padStart(15, '0')}-${String(mine.pid).padStart(8, '0')}-${mine.token}.json`;
  writeFileSync(path.join(dir, name), JSON.stringify(mine));
  const leave = () => { try { unlinkSync(path.join(dir, name)); } catch { } };
  const beat = () => { try { const t = new Date(); utimesSync(path.join(dir, name), t, t); } catch { } };
  return { name, leave, beat };
}

let held = null;
let waiting = null;

export async function take(tool, { file = lockFile(), every = 2000, say = console.log, staleAfter = staleSeconds, mostMinutes = Infinity } = {}) {
  if (held) { held.depth++; return held; }
  const inherited = process.env.BOAT_GRAPHICS_LOCK_TOKEN;
  if (inherited && holder(file)?.token === inherited) { held = { file, token: inherited, depth: 1, inherited: true }; return held; }
  const mine = { folder: root, tool, pid: process.pid, host: hostname(), started: new Date().toISOString(), token: randomUUID() };
  const asked = Date.now();
  let told = null;
  let refusedSince = null;
  const place = join(file, mine, asked);
  waiting = place;
  watchExit();
  try {
    for (;;) {
      place.beat();
      if (told && Date.now() - asked >= mostMinutes * 60000) { say(`graphics lock: not taken in ${minutes(Math.round((Date.now() - asked) / 1000))}, given up`); return null; }
      const ahead = queue(file).filter((e) => e.name < place.name);
      if (!ahead.length) {
        const made = tryCreate(file, mine);
        if (made === 'taken') break;
        if (made instanceof Error) {
          refusedSince ??= Date.now();
          if (Date.now() - refusedSince > refusalPatienceMs) throw made;
          await sleep(Math.min(every, 25));
          continue;
        }
      }
      refusedSince = null;
      const h = holder(file);
      if (!h && ahead.length) {
        const first = ahead[0];
        const who = `${first.folder} (${first.tool}, pid ${first.pid}), which asked first`;
        if (who !== told) { say(`graphics lock: waiting for ${who}`); told = who; }
        await sleep(every);
        continue;
      }
      if (!h) continue;
      if (stale(h, { staleAfter })) {
        if (h && !h.broken) say(`graphics lock: ${h.folder} (${h.tool}, pid ${h.pid}) left it at ${clock(Date.parse(h.started))} and has gone; taking it`);
        unlinkPatiently(file);
        continue;
      }
      const who = h.broken ? 'a holder being written' : `${h.folder} (${h.tool}, pid ${h.pid}) since ${clock(Date.parse(h.started))}`;
      if (who !== told) { say(`graphics lock: waiting for ${who}`); told = who; }
      await sleep(every);
    }
  } finally {
    place.leave();
    waiting = null;
  }
  const waited = Math.round((Date.now() - asked) / 1000);
  say(`graphics lock: taken at ${clock(Date.now())}${told ? `, after waiting ${minutes(waited)}` : ''} (${file})`);
  process.env.BOAT_GRAPHICS_LOCK_TOKEN = mine.token;
  const beat = setInterval(() => { try { const t = new Date(); utimesSync(file, t, t); } catch { } }, beatSeconds * 1000);
  beat.unref();
  const free = () => {
    clearInterval(beat);
    removeIf(file, mine.token);
    try { writeFileSync(lastFile(file), JSON.stringify({ folder: mine.folder, tool, pid: mine.pid, started: mine.started, freed: new Date().toISOString() })); } catch { }
  };
  held = { file, token: mine.token, depth: 1, free, say };
  return held;
}

let watching = false;
function watchExit() {
  if (watching) return;
  watching = true;
  process.on('exit', () => { waiting?.leave(); if (held && !held.inherited) held.free(); });
  for (const signal of ['SIGINT', 'SIGTERM', 'SIGHUP']) process.on(signal, () => { waiting?.leave(); if (held && !held.inherited) held.free(); process.exit(130); });
}

export function release() {
  if (!held || --held.depth > 0) return;
  const h = held;
  held = null;
  if (h.inherited) return;
  h.free();
  delete process.env.BOAT_GRAPHICS_LOCK_TOKEN;
  h.say(`graphics lock: freed at ${clock(Date.now())}`);
}

export const lockedHere = (file = lockFile()) => existsSync(file) && holder(file)?.token === held?.token;

export function heldBesides(folder, minutes, { file = lockFile(), now = Date.now() } = {}) {
  const same = (f) => f && path.resolve(f).toLowerCase() === path.resolve(folder).toLowerCase();
  const h = holder(file);
  if (h && !h.broken && !stale(h, { now }) && !same(h.folder)) return `${h.folder} (${h.tool}) holds it now`;
  try {
    const l = JSON.parse(readFileSync(lastFile(file), 'utf8'));
    const ago = (now - Date.parse(l.freed)) / 60000;
    if (!same(l.folder) && ago < minutes) return `${l.folder} (${l.tool}) held it until ${Math.round(ago)} min ago`;
  } catch { }
  return null;
}
