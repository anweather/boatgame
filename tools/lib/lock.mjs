// The machine-wide graphics lock (T07): one tool at a time that measures frame times or takes pictures, across every clone on this machine; a file in the user's temp folder naming its holder, freed on exit, and taken over when its holder has died or stopped beating.
import { closeSync, existsSync, openSync, readFileSync, statSync, unlinkSync, utimesSync, writeFileSync, writeSync } from 'node:fs';
import { homedir, hostname, tmpdir } from 'node:os';
import path from 'node:path';
import { randomUUID } from 'node:crypto';
import { root } from './machine.mjs';

export const lockFile = () => process.env.BOAT_GRAPHICS_LOCK
  ?? path.join(process.platform === 'win32' ? path.join(homedir(), 'AppData', 'Local', 'Temp') : tmpdir(), 'boatgame-graphics.lock');

export const lastFile = (file = lockFile()) => `${file}.last`;

export const staleSeconds = 20 * 60;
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

function tryCreate(file, mine) {
  try {
    const fd = openSync(file, 'wx');
    writeSync(fd, JSON.stringify(mine));
    closeSync(fd);
    return true;
  } catch (e) {
    if (e.code === 'EEXIST') return false;
    throw e;
  }
}

function removeIf(file, token) {
  const h = holder(file);
  if (h && h.token === token) { try { unlinkSync(file); } catch { } }
}

let held = null;

export async function take(tool, { file = lockFile(), every = 2000, say = console.log, staleAfter = staleSeconds } = {}) {
  if (held) { held.depth++; return held; }
  const inherited = process.env.BOAT_GRAPHICS_LOCK_TOKEN;
  if (inherited && holder(file)?.token === inherited) { held = { file, token: inherited, depth: 1, inherited: true }; return held; }
  const mine = { folder: root, tool, pid: process.pid, host: hostname(), started: new Date().toISOString(), token: randomUUID() };
  const asked = Date.now();
  let told = null;
  for (;;) {
    if (tryCreate(file, mine)) break;
    const h = holder(file);
    if (stale(h, { staleAfter })) {
      if (h && !h.broken) say(`graphics lock: ${h.folder} (${h.tool}, pid ${h.pid}) left it at ${clock(Date.parse(h.started))} and has gone; taking it`);
      try { unlinkSync(file); } catch { }
      continue;
    }
    const who = h.broken ? 'a holder being written' : `${h.folder} (${h.tool}, pid ${h.pid}) since ${clock(Date.parse(h.started))}`;
    if (who !== told) { say(`graphics lock: waiting for ${who}`); told = who; }
    await sleep(every);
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
  watchExit();
  held = { file, token: mine.token, depth: 1, free, say };
  return held;
}

let watching = false;
function watchExit() {
  if (watching) return;
  watching = true;
  process.on('exit', () => { if (held && !held.inherited) held.free(); });
  for (const signal of ['SIGINT', 'SIGTERM', 'SIGHUP']) process.on(signal, () => { if (held && !held.inherited) held.free(); process.exit(130); });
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
