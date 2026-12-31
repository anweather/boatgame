// The way round for a walk that a sign leads: straight on as long as nothing stands in the way, and once it does, a way about it over the ground one can stand on, looked for in half metres a little each frame while one stands. It says where to walk to next; whoever is wedged where no step leads out is eased back to where they last stood freely. On the page and in tests alike: `solid` and `body` are the walk's own (body.js), `firm` makes what is near a spot ready to be asked.
const Cell = 0.5, Knee = 0.46, Gains = 0.6, Drops = 0.9, Wades = 0.55, Most = 6000, Slice = 3, Stops = 0.6, Hardly = 0.35, Nears = 0.4, Aside = 1.35, Apart = 0.7, Kept = 12, Eases = 2.5, Sides = [[1, 0], [-1, 0], [0, 1], [0, -1], [1, 1], [1, -1], [-1, 1], [-1, -1]];
const flat = (a, b) => Math.hypot(a[0] - b[0], a.at(-1) - b.at(-1));

class Heap {
  list = [];

  push(k, v) {
    const l = this.list;
    let i = l.push([k, v]) - 1;
    for (let p; i && l[(p = (i - 1) >> 1)][0] > l[i][0]; i = p) [l[i], l[p]] = [l[p], l[i]];
  }

  pop() {
    const l = this.list, [top] = l, last = l.pop();
    if (!l.length) return top[1];
    l[0] = last;
    for (let i = 0; ; ) {
      const m = [2 * i + 1, 2 * i + 2].reduce((a, c) => (c < l.length && l[c][0] < l[a][0] ? c : a), i);
      if (m === i) return top[1];
      [l[i], l[m]] = [l[m], l[i]];
      i = m;
    }
  }
}

function walked(body, firm, [x, y, z], dx, dz) {
  const probe = Object.create(body), to = [x + dx, z + dz], long = Math.hypot(dx, dz);
  Object.assign(probe, { at: [x, y, z], stands: true, lifted: null });
  firm(...to);
  probe.slides(dx, dz, Knee);
  const [a, , b] = probe.at, on = ((a - x) * dx + (b - z) * dz) / long;
  if (on < long * Gains) return null;
  const floor = body.floor(a, b, probe.at[1] + 0.1);
  return floor < y - Drops || floor < body.water - Wades ? null : [a, floor, b];
}

export function* looks(body, firm, from, to, within) {
  const open = new Heap(), done = new Set(), keyOf = ([x, y, z]) => `${Math.round((x - from[0]) / Cell)},${Math.round((z - from[2]) / Cell)},${Math.round(y / 1.2)}`, first = { at: [...from], far: 0, was: null };
  let best = first;
  firm(from[0], from[2]);
  open.push(flat(from, to), first);
  for (let tries = 0; open.list.length && tries < Most; tries++) {
    const n = open.pop();
    if (n.by) {
      const by = n.was.at, meant = [by[0] + n.by[0], by[1], by[2] + n.by[1]];
      if (done.has(keyOf(meant))) continue;
      n.at = walked(body, firm, by, ...n.by);
      yield;
      if (!n.at) continue;
    }
    if (done.has(keyOf(n.at))) continue;
    done.add(keyOf(n.at));
    if (flat(n.at, to) < flat(best.at, to)) best = n;
    if (flat(n.at, to) < within) break;
    for (const by of Sides) {
      const step = by.map((k) => k * Cell), goal = [n.at[0] + step[0], n.at[1], n.at[2] + step[1]], far = n.far + Math.hypot(...step) + Math.max(0, body.water - n.at[1]) * 2;
      if (!done.has(keyOf(goal))) open.push(far + flat(goal, to) * 1.1, { by: step, far, was: n });
    }
  }
  const path = [];
  for (let n = best; n.was; n = n.was) path.unshift([n.at[0], n.at[2]]);
  return path;
}

export class WayRound {
  constructor(clock = () => performance.now()) {
    this.clock = clock;
    this.anew();
  }

  anew() {
    Object.assign(this, { stuck: 0, was: null, mark: null, to: null, path: null, search: null, for: 0, trail: [], back: null, pinned: 0 });
  }

  next(body, firm, to, dt, within = 1) {
    if (!this.to || flat(this.to, to) > 2 || (this.was && flat(this.was, body.at) > 3)) this.anew(), (this.to = [...to]);
    this.for += dt;
    if (this.back && !this.eases(body, firm, dt, within)) return (this.was = [...body.at]), null;
    const at = [...body.at];
    this.was = at;
    if (this.mark && flat(this.mark, at) < Hardly) this.stuck += dt;
    else Object.assign(this, { mark: at, stuck: 0 });
    if (!this.pinned && !this.stuck && !(flat(this.trail.at(-1) ?? [1e9, 1e9], at) < Apart)) this.trail = [...this.trail, at].slice(-Kept);
    if (this.stuck > Stops && !this.search && !this.back && !body.swims) this.begins(body, firm, at, to, within);
    if (this.search) this.goesOn();
    if (this.search || this.back) return null;
    while (this.path?.length && flat(this.path[0], at) < Nears) this.path.shift(), (this.pinned = 0);
    if (this.path?.length) return this.path[0];
    this.path = null;
    const on = Math.atan2(to[0] - at[0], to.at(-1) - at[2]) + (this.stuck > Stops ? Aside * (Math.floor(this.for / 4) % 2 ? 1 : -1) : 0);
    return [at[0] + Math.sin(on) * 5, at[2] + Math.cos(on) * 5];
  }

  eases(body, firm, dt, within) {
    const by = this.back.map((v, i) => v - body.at[i]), far = Math.hypot(...by), k = Math.min(1, (Eases * dt) / Math.max(far, 1e-6));
    body.at = body.at.map((v, i) => v + by[i] * k);
    body.up = 0;
    if (k < 1) return false;
    Object.assign(this, { back: null, mark: null, search: looks(body, firm, [...body.at], this.to, within) });
    return true;
  }

  begins(body, firm, at, to, within) {
    this.path = null;
    if (this.pinned++ && this.trail.length) this.back = this.trail.pop();
    else this.search = looks(body, firm, at, to, within);
  }

  goesOn() {
    const till = this.clock() + Slice;
    do {
      const { done, value } = this.search.next();
      if (!done) continue;
      Object.assign(this, { search: null, path: value.length ? value : null, stuck: value.length ? 0 : this.stuck });
      return;
    } while (this.clock() < till);
  }
}
