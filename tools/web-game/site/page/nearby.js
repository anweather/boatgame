// Two signs that stand in the world and not in the menu: "wave" over a friend who is near and in view, until one has waved to them, and "sit down" by the right thumb where there is a seat before one, or when one has stood still for a while. They are drawn as every other sign is, lose their word as every other does, and keep away from the others: while a sign of the game stands, or somebody talks, or the menu is open, neither is there.
import { Sits } from './mates.js';
import { Marks } from './ring.js';
import { learnt, Press, shown, worded } from './signs.js';

export const Nearest = 1.6, Farthest = 9, Waved = 40, Idle = 6, Settles = 0.8;

export function seatAhead(solid, [x, y, z], yaw) {
  const s = Math.sin(yaw), c = Math.cos(yaw);
  return [0.3, 0.42, 0.55, 0.7].some((far) => {
    const px = x + s * far, pz = z + c * far, top = solid.over(px, pz, y + 0.25, y + 0.66);
    return top !== -Infinity && solid.under(px, pz, top + 0.1, top + 1) >= Infinity;
  });
}

export function whomToWave(friends, at, waved, now) {
  return friends.filter((f) => f.at && !f.said?.own && now - (waved.get(f) ?? -1e9) > Waved).map((f) => ({ f, far: Math.hypot(f.at[0] - at[0], f.at[2] - at[2]) })).filter(({ far }) => far > Nearest && far < Farthest).sort((a, b) => a.far - b.far)[0]?.f ?? null;
}

export class Nearby {
  constructor({ inside, waves, sits, looksAt }) {
    Object.assign(this, { inside, looksAt, waved: new WeakMap(), stillSince: 0, was: null });
    this.wave = this.made('wave', () => {
      if (this.friend) this.waved.set(this.friend, performance.now() / 1000);
      waves();
    });
    this.sit = this.made('sit', sits);
    const round = () => (requestAnimationFrame(round), this.step(performance.now() / 1000));
    round();
  }

  made(mark, does) {
    const b = Object.assign(document.createElement('button'), { type: 'button', id: `sign-${mark}`, className: 'sign-near' });
    let press = null, asked = false;
    b.addEventListener('pointerdown', (e) => {
      press?.stops();
      press = new Press(mark, e);
      asked = false;
    });
    b.addEventListener('pointerup', (e) => {
      asked = !!press?.ends(e);
      press = null;
    });
    for (const e of ['pointercancel', 'pointerleave']) b.addEventListener(e, () => (press?.stops(), (press = null)));
    b.addEventListener('contextmenu', (e) => e.preventDefault());
    b.addEventListener('click', () => {
      const was = asked;
      asked = false;
      b.blur();
      if (was) return;
      learnt.used(mark);
      does();
    });
    document.body.append(b);
    return b;
  }

  lays(b, mark, at) {
    b.classList.toggle('on', !!at);
    if (!at) return;
    const text = `<svg viewBox="-14 -14 28 28">${Marks[mark]}</svg>${worded(mark)}`;
    if (b.laid !== text) b.innerHTML = b.laid = text;
    if (at.length) b.style.transform = `translate(${at[0].toFixed(1)}px, ${at[1].toFixed(1)}px)`;
  }

  step(now) {
    const { walk } = window, { body, state, voyage: v, solid, together } = walk ?? {}, busy = !this.inside() || !state?.walking || state.wakes || !body || document.body.matches('.at-menu, .beside') || [...shown].some((says) => says().length);
    if (busy) this.stillSince = now;
    const at = busy ? null : v?.on ? v.feet() : body.at, moved = !at || !this.was || Math.hypot(at[0] - this.was[0], at[2] - this.was[2]) > 0.02;
    this.was = at && [...at];
    if (moved && !v?.on) this.stillSince = now;
    this.friend = at ? whomToWave([...together.friends.values()], at, this.waved, now) : null;
    const over = this.friend && this.looksAt(this.friend), seen = over && over[0] > 50 && over[0] < innerWidth - 50 && over[1] > 90 && over[1] < innerHeight - 90;
    this.lays(this.wave, 'wave', seen ? over : null);
    const still = now - this.stillSince, stands = at && !state.sat && !v?.works && !v?.climb && !v?.thing?.held && (v?.on ? v.on === 'raft' && v.how !== Sits : body.stands && !walk.seated);
    this.lays(this.sit, 'sit', stands && still > Settles && (still > Idle || (!v?.on && this.seatAt(solid, at, state.yaw, now))) ? [] : null);
  }

  seatAt(solid, at, yaw, now) {
    if (now - (this.sought ?? -9) > 0.3) Object.assign(this, { sought: now, seat: seatAhead(solid, at, yaw) });
    return this.seat;
  }
}
