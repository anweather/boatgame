// The shaders the Mac's driver keeps for the game (unity/docs/first-met.md), set aside so that a run starts as on a machine that never had it. The player's own store is moved once, under one name, never deleted, and moved back when the tool ends, also when it falls over; with one still aside from a run that was killed, nothing is begun until it is put back.
import { execFileSync } from 'node:child_process';
import { existsSync, renameSync, rmSync } from 'node:fs';
import path from 'node:path';

const asideName = (kept) => `${kept}.aside`;

export function driverStoreOf(id, caches = execFileSync('getconf', ['DARWIN_USER_CACHE_DIR'], { encoding: 'utf8' }).trim()) {
  return path.join(caches, id, 'com.apple.metal');
}

export function driverStore(kept, { atEnd = (f) => process.on('exit', f), say = console.log } = {}) {
  const aside = asideName(kept);
  let taken = false;
  const restore = () => {
    if (!taken) return false;
    if (existsSync(kept)) rmSync(kept, { recursive: true, force: true });
    renameSync(aside, kept);
    taken = false;
    say(`the driver's store is back at ${kept}`);
    return true;
  };
  const empty = () => {
    if (taken) { rmSync(kept, { recursive: true, force: true }); return true; }
    if (existsSync(aside)) throw new Error(`an older store is still aside, from a run that was killed: ${aside}\nput it back first: node tools/measure/play/forms.mjs put-back`);
    if (!existsSync(kept)) { say(`nothing to put aside at ${kept}`); return false; }
    renameSync(kept, aside);
    taken = true;
    atEnd(restore);
    return true;
  };
  return { empty, restore };
}

export function restoreLeft(kept) {
  const aside = asideName(kept);
  if (!existsSync(aside)) return 'none is aside';
  if (existsSync(kept)) {
    const later = `${kept}.made-since`;
    if (existsSync(later)) throw new Error(`${later} is in the way: look at it and move it`);
    renameSync(kept, later);
    renameSync(aside, kept);
    return `put back; what was made since lies at ${later}`;
  }
  renameSync(aside, kept);
  return 'put back';
}
