// Waits for a player to be built for as long as the Editor's own log says it is still compiling shaders, and says which (tools/make/build.mjs): one pass of the clouds once took a quarter of an hour, and a tool that gives up at a fixed time leaves the Editor building with nobody to stamp what it makes.
import { closeSync, existsSync, openSync, readSync, statSync } from 'node:fs';

const started = /^\s*Compiling (?:compute )?shader "([^"]+)"(?: (?:pass|kernel) "([^"]*)")?(?: \((\w+)\))?/;
const over = /^\s*(?:finished in [\d.]+ seconds|Prepared data for serialisation)/;
const stages = { vp: 'vertex', fp: 'fragment', gp: 'geometry', hp: 'hull', dp: 'domain' };

export function compilingIn(log) {
  let now = null;
  for (const line of log.split(/\r?\n/)) {
    const m = started.exec(line);
    if (m) now = `${m[1]}${m[2] ? `, ${m[2]}` : ''}${m[3] ? ` (${stages[m[3]] ?? m[3]})` : ''}`;
    else if (over.test(line)) now = null;
  }
  return now;
}

export const logSize = (file) => (file && existsSync(file) ? statSync(file).size : 0);

export function logSince(file, from) {
  if (!file || !existsSync(file)) return '';
  const size = statSync(file).size, start = size < from ? 0 : from, bytes = Buffer.alloc(size - start), open = openSync(file, 'r');
  try { readSync(open, bytes, 0, bytes.length, start); } finally { closeSync(open); }
  return bytes.toString('utf8');
}

const wait = (ms) => new Promise((r) => setTimeout(r, ms));

export async function builtOrQuiet({ ready, log, alive, say = console.log, quietSeconds = 900, sayEvery = 60, every = 5000, now = Date.now, sleep = wait }) {
  let compiling = null, since = now(), said = 0, busy = now(), size = -1;
  for (;;) {
    if (await ready()) return;
    if (!alive()) throw new Error('the Editor closed before the build was done: its log says why');
    const text = log(), at = now(), here = compilingIn(text);
    if (here !== compiling) { compiling = here; since = at; said = 0; }
    if (here || text.length !== size) busy = at;
    size = text.length;
    if (here && (!said || at - said >= sayEvery * 1000)) { say(`still compiling a shader: ${here}, ${Math.round((at - since) / 1000)} s so far`); said = at; }
    if (at - busy > quietSeconds * 1000) throw new Error(`the Editor has not answered for ${quietSeconds} s and its log names no shader being compiled: the build did not finish`);
    await sleep(every);
  }
}
