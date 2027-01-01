// The word under each round sign, and how long it stays there: until whoever plays has used that sign three times, then the picture stands alone, and one long press on it says its word again for a moment. The words themselves are in says.js, the pictures in ring.js. A press on a sign that has lost its word waits for the finger to be lifted, so that a long press only asks and does nothing. Kept in this browser.
import { Says } from './says.js';

export const Enough = 3, Long = 550, Stays = 3500, Near = 46, Slips = 12, Lock = 200, Holds = ['mouse', 'finger', 'plus', 'puts'], Shelf = 'signs used';

export class Learnt {
  constructor(store = null, clock = () => performance.now()) {
    Object.assign(this, { store, clock, again: new Map(), all: {} });
    try {
      const was = JSON.parse(store?.getItem(Shelf) ?? '{}');
      for (const [k, n] of Object.entries(was)) if (Object.hasOwn(Says.signs, k) && Number.isInteger(n) && n > 0) this.all[k] = n;
    } catch {}
  }

  used(mark) {
    if (!Object.hasOwn(Says.signs, mark) || this.knows(mark)) return;
    this.all[mark] = (this.all[mark] ?? 0) + 1;
    try {
      this.store?.setItem(Shelf, JSON.stringify(this.all));
    } catch {}
  }

  knows(mark) {
    return (this.all[mark] ?? 0) >= Enough;
  }

  asked(mark) {
    this.again.set(mark, this.clock() + Stays);
  }

  unasked(mark) {
    this.again.delete(mark);
  }

  wordOf(mark) {
    return !this.knows(mark) || this.clock() < (this.again.get(mark) ?? -1) ? (Says.signs[mark] ?? '') : '';
  }
}

const memory = () => {
  try {
    return globalThis.localStorage ?? null;
  } catch {
    return null;
  }
};

export const learnt = new Learnt(memory()), shown = new Set();
export const worded = (mark) => (learnt.wordOf(mark) ? `<span>${learnt.wordOf(mark)}</span>` : '');

export class Press {
  constructor(mark, e, of = learnt) {
    Object.assign(this, { mark, of, from: e.timeStamp, said: false, timer: setTimeout(() => this.asks(), Long) });
  }

  asks() {
    this.of.asked(this.mark);
    this.said = true;
  }

  isLong(e) {
    return e.timeStamp - this.from >= Long;
  }

  stops() {
    clearTimeout(this.timer);
  }

  ends(e) {
    this.stops();
    const long = this.isLong(e);
    if (long && !this.said) this.asks();
    else if (!long && this.said) this.of.unasked(this.mark);
    return long;
  }
}

export function signAt(x, y, far = Near, of = shown) {
  let best = null;
  for (const says of of) for (const s of says()) {
    const off = Math.hypot(s.at[0] - x, s.at[1] - y);
    if (off < far && (!best || off < best.off)) best = { ...s, off };
  }
  return best;
}

export function listens(on) {
  let press = null, own = false;
  const whereOf = (e) => (on.document.pointerLockElement ? [on.innerWidth / 2, on.innerHeight / 2, Lock] : [e.clientX, e.clientY, Near]), again = (type, e) => {
    own = true;
    e.target.dispatchEvent(new on.PointerEvent(type, { bubbles: true, cancelable: true, pointerId: e.pointerId, pointerType: e.pointerType, isPrimary: e.isPrimary, button: 0, buttons: type === 'pointerdown' ? 1 : 0, clientX: e.clientX, clientY: e.clientY }));
    own = false;
  };
  on.addEventListener('pointerdown', (e) => {
    if (own || e.target.id !== 'view') return;
    const [x, y, far] = whereOf(e), sign = signAt(x, y, far);
    if (press || !sign) return;
    const waits = !sign.held && !Holds.includes(sign.mark) && !learnt.wordOf(sign.mark);
    press = { id: e.pointerId, sign, waits, e, x: e.clientX, y: e.clientY, held: new Press(sign.mark, e) };
    if (waits) e.stopImmediatePropagation();
    if (waits) e.preventDefault();
  }, true);
  on.addEventListener('pointermove', (e) => {
    if (press?.id !== e.pointerId || press.held.isLong(e) || Math.hypot(e.clientX - press.x, e.clientY - press.y) < Slips) return;
    const was = press;
    press = null;
    was.held.ends(e);
    if (was.waits) again('pointerdown', was.e);
  }, true);
  for (const type of ['pointerup', 'pointercancel']) on.addEventListener(type, (e) => {
    if (own || press?.id !== e.pointerId) return;
    const was = press, long = was.held.ends(e);
    press = null;
    if (type === 'pointerup' && !long && !was.sign.held) learnt.used(was.sign.mark);
    if (!was.waits) return;
    e.stopImmediatePropagation();
    if (type === 'pointerup' && !long) again('pointerdown', was.e), again('pointerup', was.e);
  }, true);
  on.addEventListener('keydown', (e) => {
    const sign = e.code === 'KeyE' && !e.repeat && signAt(on.innerWidth / 2, on.innerHeight / 2, Lock);
    if (sign && !sign.held) learnt.used(sign.mark);
  }, true);
}

if (globalThis.document?.addEventListener && globalThis.PointerEvent) listens(globalThis);
