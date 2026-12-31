// Where one can sail from home besides the cay: each town's landing in the raft's world, the way its street runs from there, and what its page parts are; laid so that the wind out of home serves for all of them. And when the page asks for a town, which is once somebody is on the way there, never before (the shapes of them on the horizon alone come at home); of two such towns only the one that is sailed to is held. Only the web game goes there: the walking page has the towns in its list.
import { dayAt } from './day.js';
import { Frame } from './frames.js';
import { lightsVaults } from './vaultlamps.js';
import { Wish } from './wish.js';
import { Glare } from './saltlight.js';

export const Caps = 'cap-landing', Mountain = 'cone-landing', Salt = 'salt-quarter', Off = 34, Beside = 90, Carries = 3;

const Apart = 0.85, Quay = [[424, 446], [454, 476]], KneeWhite = [238, 234, 230], row = (all, from, to, put) => {
  for (let v = from; v <= to + 0.01; v += Apart) all.push([...put(v), 0.16]);
};

export function piles() {
  const all = [], { from: [x0, z0], to: [x1, z1] } = { from: [293.6, 97.4], to: [306.8, 101.6] }, stem = [297.7, 302.5], shore = 124;
  row(all, x0, x1, (x) => [x, z0]);
  row(all, x0, stem[0], (x) => [x, z1]);
  row(all, stem[1], x1, (x) => [x, z1]);
  for (const x of [x0, x1]) row(all, z0, z1, (z) => [x, z]);
  for (const x of stem) row(all, z1, shore, (z) => [x, z]);
  return all;
}

export function mole() {
  const all = [], [x0, x1] = [446.4, 453.6], [z0, z1] = [257.8, 300];
  row(all, x0, x1, (x) => [x, z0]);
  for (const x of [x0, x1]) row(all, z0, z1, (z) => [x, z]);
  for (const [from, to] of Quay) row(all, from, to, (x) => [x, 299.6]);
  return all;
}

export const Moored = [[243.8, 259.6], [266.4, 283.4]];

export function quay() {
  const all = [], [x0, x1] = [196, 285.6], [z0, z1] = [62.4, 84], gate = [236, 244];
  row(all, x0, x1, (x) => [x, z0]);
  for (const x of [x0, x1]) row(all, z0, z1, (z) => [x, z]);
  row(all, x0, gate[0], (x) => [x, z1]);
  row(all, gate[1], x1, (x) => [x, z1]);
  for (const x of gate) row(all, z1, 131, (z) => [x, z]);
  for (const [a, b] of Moored) {
    row(all, a, b, (x) => [x, 54.8]);
    for (const x of [a, b]) row(all, 54.8, z0, (z) => [x, z]);
  }
  return all;
}

export const Ports = {
  [Caps]: { minds: 0.9, head: [777.7, 159.4], ahead: [0.9659258, -0.2588190], middle: [300, 98.4], foot: [300, 134], shown: 'caps-far.json', lighter: 0.62, posts: piles, thing: () => import('./caps.js').then((m) => m.LampLine) },
  [Mountain]: { head: [325.1, -292.9], ahead: [0.2588190, -0.9659258], middle: [450, 258], foot: [450, 303], shown: 'cone-far.json', lighter: 0.62, posts: mole, minds: 1.25, harbour: 34, lights: lightsVaults, thing: () => import('./cone.js').then((m) => m.Furnace) },
  [Salt]: { head: [760.8, 544.1], ahead: [0.9396926, 0.3420201], middle: [232, 62.4], foot: [240, 84], shown: 'salt-far.json', lighter: 0.62, low: 46, light: true, posts: quay, thing: () => import('./salt.js').then((m) => m.Quay) },
};
export const Towns = Object.keys(Ports), portOf = (key) => (Object.hasOwn(Ports, key) ? Ports[key] : null);

export const furtherOf = (list) => (globalThis.walkSite || globalThis.sailsFurther ? Towns.filter((key) => list.some((p) => p.key === key)) : []);
export const frameOf = (key) => new Frame(Ports[key].head, Ports[key].ahead, Ports[key].middle);
export const isLamp = (v) => Array.isArray(v) && v.length === 2 && v.every((n) => n === 0 || n === 1);
export const isPair = (v) => Array.isArray(v) && v.length === 2 && v.every((n) => Number.isInteger(n) && n >= -1 && n < 16) && v[0] >= 0;
export const isCargo = (v) => Array.isArray(v) && Number.isInteger(v[0]) && v[0] > 0 && v[0] < 1e6 && v.length % 2 === 1 && v.length <= 1 + 2 * Carries && Array.from({ length: (v.length - 1) / 2 }, (_, i) => v.slice(1 + 2 * i, 3 + 2 * i)).every(isPair);
export const isFire = (v) => Array.isArray(v) && v.length === 6 && v.every((n) => Number.isInteger(n) && Math.abs(n) < 1e6) && v[0] >= 0 && v[0] <= 4 && v[1] >= 0 && v[2] >= 0 && v[2] <= 100 && v[3] >= 0;

export const isSalt = (v) => Array.isArray(v) && v.length === 6 && v.every((n) => Number.isInteger(n) && n >= 0 && n < 1e6) && v[0] <= 4 && v[1] <= 2 && v[3] <= 100;

const far = (a, b) => Math.hypot(a[0] - b[0], a[1] - b[1]);

export class Ways {
  constructor(voyage, towns) {
    Object.assign(this, { voyage, towns, other: 'the-cay', things: new Map(), red: new Set(), cargo: new Map(), home: null, wish: new Wish(), white: new Set(), glare: new Glare(voyage) });
  }

  get at() {
    const { voyage: v } = this;
    return v.on === 'sea' ? v.sea : [v.row[0], v.row[2]];
  }

  toward([x, z]) {
    const { told, home: { dockHead: home } } = this.voyage.crossing, along = ([c, d]) => ((x - home[0]) * (c - home[0]) + (z - home[1]) * (d - home[1])) / far(home, [c, d]);
    let to = 'the-cay', most = along(told.slice(10, 12));
    for (const key of this.towns) {
      const by = along(Ports[key].head);
      if (by > most) [to, most] = [key, by];
    }
    return to;
  }

  get worldYaw() {
    const { voyage: v } = this;
    return this.wayOut(v.page.state.yaw);
  }

  wayOut(yaw) {
    return Math.atan2(...this.voyage.frame.wayOut(Math.sin(yaw), Math.cos(yaw)));
  }

  get here() {
    const { voyage: v } = this, { at } = v.page.body();
    return v.on ? this.at : v.frame.world(at[0], at[2]);
  }

  get places() {
    const { voyage: v } = this, [x, z] = this.here, { told, home: { dockHead: home } } = v.crossing;
    return [['the-cay', told.slice(10, 12)], ['home-village', home], ...this.towns.map((key) => [key, Ports[key].head])].map(([key, to]) => ({ key, to, far: far([x, z], to), way: Math.atan2(to[0] - x, to[1] - z) })).filter((p) => p.far > Off * 2);
  }

  wishes(dt) {
    const { voyage: v, wish } = this, { mine } = v;
    if (v.key === 'home-village' && !v.works) wish.looks(dt, this.worldYaw, this.places);
    if (!v.works) wish.goes = null;
    this.settles();
    if (!wish.goes) return;
    const to = this.places.find((p) => p.key === wish.goes)?.to ?? v.headOf(wish.goes), yaw = v.tied ? null : wish.heads(this.at, to, mine.oar || v.crew.oar === 0, !!v.thumbs.oar || ['KeyA', 'KeyD', 'ArrowLeft', 'ArrowRight'].some((k) => v.keys.has(k)), [v.row[7], v.row[9]]);
    if (yaw !== null) v.thumbs.heads(Math.atan2(...v.frame.way(Math.sin(yaw), Math.cos(yaw))));
  }

  settles() {
    const { voyage: v, wish } = this, { way, oar } = v.thumbs;
    if (oar || way === null || !v.mine.oar || v.tied) return void (this.held = null);
    if (this.held !== null) return;
    this.held = way;
    if (!wish.goes) wish.goes = wish.near(this.wayOut(way), this.places);
  }

  leavesFor(key = this.wish.key) {
    const { voyage: v, wish } = this;
    if (!key || v.key !== 'home-village' || key === 'home-village') return;
    if (this.towns.includes(key)) v.worker.postMessage({ chooses: this.towns.indexOf(key) });
    wish.sets(key);
  }

  points(yaw) {
    const { voyage: v, wish } = this, key = wish.points(this.wayOut(yaw), this.places);
    if (!key || !v.mine.oar) return;
    if (v.key === 'home-village' && far(this.at, v.crossing.home.dockHead) < Beside && !v.tied) this.leavesFor(key);
    else wish.sets(key);
  }

  renames(was, id) {
    if (this.red.has(was)) this.red.add(id);
    if (this.cargo.has(was)) this.cargo.set(id, { ...this.cargo.get(was) });
  }

  full(raft) {
    return (this.cargo.get(raft)?.all.length ?? 0) >= Carries;
  }

  puts(raft, all) {
    this.cargo.set(raft, { n: (this.cargo.get(raft)?.n ?? 0) + 1, all });
    this.voyage.told_ = -9;
  }

  loads(raft, glass) {
    if (this.full(raft)) return false;
    this.puts(raft, [...(this.cargo.get(raft)?.all ?? []), glass]);
    return true;
  }

  unloads(raft) {
    const all = this.cargo.get(raft)?.all ?? [];
    if (!all.length) return null;
    this.puts(raft, all.slice(1));
    return all[0];
  }

  tellsCargo(raft) {
    const c = this.cargo.get(raft);
    return c ? [c.n, ...c.all.flat()] : null;
  }

  hearsCargo(raft, [n, ...flat]) {
    if (n <= (this.cargo.get(raft)?.n ?? 0)) return;
    this.cargo.set(raft, { n, all: Array.from({ length: flat.length / 2 }, (_, i) => flat.slice(2 * i, 2 * i + 2)) });
  }

  async atHome(dt) {
    const { voyage: v } = this, p = v.places['home-village'];
    if (v.key !== 'home-village' || !p?.body) return;
    if (this.home) return Object.assign(this.home, { place: p }).step(dt);
    if (this.asksHome) return;
    this.asksHome = true;
    try {
      const { GlassLine } = await import('./homeline.js');
      this.home = new GlassLine(v, p);
    } catch (e) {
      console.error(e);
      setTimeout(() => (this.asksHome = false), 5000);
    }
  }

  step(dt = 0) {
    const { voyage: v } = this;
    if (v.row && v.frame) this.wishes(dt);
    this.atHome(dt);
    if (v.key !== 'the-cay') this.shows();
    if (portOf(v.key)) this.lays(v.key);
    if (this.towns.includes(Salt)) this.glare.step(), this.whitens();
    if ((!v.morning || v.morning.after) && !this.turned && v.page.state.hourTurn > 0) this.turns();
    if ((!v.morning || v.morning.after) && !v.touched && !v.on && v.row) this.theirs();
    if (!v.on || !v.row) return;
    const { at } = this, home = v.crossing.home.dockHead, to = this.toward(at), port = portOf(to);
    this.other = to;
    if (port && v.key !== to && far(at, home) > Off && far(at, port.head) < far(home, port.head) - Off / 2) this.brings(to);
    if (portOf(v.key)) v.brings('home-village');
  }

  whitens() {
    for (const f of this.voyage.page.together.friends.values()) {
      const { figure } = f;
      if (!f.said?.knees || !figure?.wears || figure.kneed || figure.folk.plain) continue;
      const wears = figure.wears.map((c) => c);
      wears[3] = KneeWhite;
      Object.assign(figure, { wears, kneed: true });
      for (const p of Object.values(this.voyage.places)) p.drawn?.crowd?.leaves(figure);
    }
  }

  brings(key) {
    const { voyage: v } = this;
    for (const other of this.towns) if (other !== key && v.forgets(other)) this.seen?.forgets(other);
    this.lays(key);
    v.brings(key);
  }

  theirs() {
    const { voyage: v } = this, here = [v.row[0], v.row[2]], near = [...v.fleet].find(([, o]) => far([o.at[0], o.at[2]], here) < Beside);
    if (near) v.goesWith(near[0]);
  }

  async turns() {
    this.turned = true;
    const { voyage: v } = this;
    for (const p of Object.values(v.places)) if (p.town) p.town.facts.hours = await dayAt(v.frames, p.key, true);
  }

  async shows() {
    if (this.asked) return;
    this.asked = true;
    try {
      const [{ Horizon }, { Lane }, ...told] = await Promise.all([import('./horizon.js'), import('./saltlane.js'), ...this.towns.map((key) => fetch(Ports[key].shown).then((r) => r.json()))]);
      this.seen = new Horizon(this.voyage, this.towns.map((key, i) => ({ ...Ports[key], key, told: told[i] })), this.towns.includes(Salt) ? new Lane(this.voyage) : null);
    } catch (e) {
      console.error(e);
      setTimeout(() => (this.asked = false), 5000);
    }
  }

  lays(key) {
    if (this.things.has(key)) return;
    this.things.set(key, null);
    Ports[key].thing().then((Thing) => this.things.set(key, { Thing, laid: null })).catch((e) => {
      console.error(e);
      setTimeout(() => this.things.delete(key), 5000);
    });
  }

  get thing() {
    const { voyage: v } = this, p = v.places[v.key], own = this.things.get(v.key);
    if (!own || !p?.body) return null;
    own.laid ??= new own.Thing(v, p);
    own.laid.place = p;
    return own.laid;
  }
}
