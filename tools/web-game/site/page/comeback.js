// Coming back into a kept world, and keeping it: what this page tells the server while one plays (where one stands and what is in the hand; and whoever has the raft, or is the first of those there, the raft, the hour, the morning, the long mast and the game's own people), and how all of it is laid again when somebody comes back: the raft where she lay unless a friend has her, the hour, the parts already lashed, and oneself on the very spot, or aboard if one was aboard.
import { packed, unpacked } from './folk.js';
import { portOf } from './ports.js';

const Each = 4000, Settles = 3000, Within = 250, Lies = 60, Pipe = 1, Past = 7, wait = (ms) => new Promise((r) => setTimeout(r, ms)), whole = (v) => Math.round(v), Keys = ['the-cay', 'home-village', 'cap-landing', 'cone-landing', 'salt-quarter'], Inland = ['near-village', 'home-hill'];
const far = (a, b) => Math.hypot(a[0] - b[0], a[1] - b[1]), atOf = (raft) => [raft.her[1] / 1000, raft.her[3] / 1000];

async function until(f, ms = 4000) {
  for (const end = performance.now() + ms; performance.now() < end; await wait(50)) if (f()) return true;
  return false;
}

const isCommon = () => !!globalThis.walkSite?.isCommon;

export const isPlace = (key) => Keys.includes(key) || Inland.includes(key);

export function wayBack(world) {
  const mine = world?.mine;
  if (!mine || !isPlace(mine.place)) return null;
  const raft = world.rafts.find((r) => r.id === mine.raft) ?? null;
  if (mine.on && !raft) return { key: 'the-cay', spot: null, on: false, mine, raft: null };
  if (!mine.on) return { key: mine.place, spot: mine.spot, on: false, mine, raft: raft ?? null };
  const tied = (raft.her[19] & 2) > 0, port = Keys.map(portOf).findIndex((p) => p && far(p.head, atOf(raft)) < Lies);
  return { key: port >= 0 ? Keys[port] : tied ? mine.place : 'the-cay', spot: null, on: true, mine, raft };
}

export const isWhole = (world) => !world?.morning || world.morning[1] === 1;

export class Comeback {
  constructor(line) {
    Object.assign(this, { line, world: null, ready: false, said: '', at: -1e9, past: false, gone: 0, raft: 0 });
  }

  begins(world = null) {
    this.world = world;
    Object.assign(this, { past: world?.morning?.[4] === 1, gone: world?.gone ?? 0, raft: world?.mine?.raft ?? 0 });
    setTimeout(() => (this.ready = true), Settles);
  }

  get voyage() {
    return window.walk.voyage;
  }

  heardRaft(id) {
    return [...this.voyage.others.values()].some((o) => o.said.her && o.said.raft === id && performance.now() / 1000 - o.at < 4);
  }

  async lays(back, world, friends) {
    const { voyage: v } = this, { state, body } = window.walk;
    if (Inland.includes(back.key)) return Object.assign(state, { wakes: null, rises: null, low: 1.6, ...(world.hour && !friends ? { t: world.hour[0] / 1000, want: world.hour[0] / 1000, hourTurn: world.hour[1] } : {}) }), 'ashore';
    await until(() => v.pose && v.row);
    v.keptRafts = world.rafts.map((r) => r.id);
    state.waves = 0;
    Object.assign(state, { wakes: null, rises: null, low: 1.6 });
    this.lights(world, friends);
    const near = back.raft ?? [...world.rafts].sort((a, b) => b.at - a.at)[0], here = v.frame.world(...(back.spot ? [back.spot[0], back.spot[2]] : [body.at[0], body.at[2]]));
    if (friends) await until(() => v.others.size > 0, 1500);
    if (near && this.heardRaft(near.id)) {
      if (back.on) return (await Promise.race([v.joins(near.id), wait(12000).then(() => null)])) ?? 'late';
    } else if (near && (back.on || far(atOf(near), here) < Within)) {
      v.comesBack = true;
      v.lays(near);
      await until(() => far([v.row[0], v.row[2]], atOf(near)) < 5 && v.pose, 2500);
      const { row } = v;
      await until(() => v.row !== row && far(v.frame.world(v.pose.at[0], v.pose.at[2]), atOf(near)) < 5, 1500);
      if (back.on) this.boards(back.mine);
      v.comesBack = false;
    }
    this.gives(back, world);
    return back.on ? 'aboard' : 'ashore';
  }

  boards(mine) {
    const { voyage: v } = this, [x, z] = mine.local ?? [0, -0.6];
    v.boards(v.pose.out([x, 0.02, z]), [x, 0.02, z]);
    v.climb = null;
    Object.assign(window.walk.state, { yaw: v.pose.yaw, pitch: -0.02 });
    v.yawWas = null;
  }

  lights(world, friends) {
    const { voyage: v } = this, { morning: m } = v, { state } = window.walk, [laid, isLashed, done, lost, past] = world.morning ?? [0, 0, 0, 0, 0];
    if (!m) return;
    if (m.after) m.gone = world.gone;
    else if (isLashed) m.stood_(), (m.gone = world.gone);
    else m.hears({ me: 0, dawn: [world.gone, laid, -1] });
    m.up = true;
    if (lost) m.lost = true;
    if (past && !m.after) {
      m.asks = false;
      m.squalls = () => {};
      v.worker.postMessage({ noSquall: true });
    }
    if (done && !m.after) m.isDone();
    if (!world.hour || (friends && m.after)) return;
    const [want, turned] = [world.hour[0] / 1000, world.hour[1]];
    if (!m.light) return void Object.assign(state, { t: want, want, hourTurn: turned });
    setTimeout(() => Math.abs(want - state.want) > 0.03 && Object.assign(state, { t: want, want, hourTurn: turned }), 600);
  }

  async gives({ mine }, world) {
    const { voyage: v } = this;
    if (mine.knees && v.ways) v.ways.knees = true;
    if (mine.holds !== undefined && v.touched && !v.drift.of(v.me)) v.drift.sets(mine.holds, 2, v.me);
    if (world.folk?.length) v.keptFolk = world.folk;
    if (mine.has && mine.has[0] === v.key && !v.on && (await until(() => v.thing?.sets, 15000)) && v.key === mine.has[0] && !v.thing.has) v.thing.sets({ has: mine.has[1], made: mine.has[2] });
    if (mine.glass && !v.on && (await until(() => v.ways?.home, 15000))) v.ways.home.has ??= mine.glass;
    const { mast } = world;
    if (mast && v.key === 'home-village' && (await until(() => v.mast?.line && v.mast.round === mast[0], 8000)) && !v.mast.held && v.mast.stamp < mast[2]) Object.assign(v.mast, { stamp: mast[2], ends: [mast.slice(3, 5), mast.slice(5, 7)].map((e) => e.map((x) => x / 100 + 1000)) });
  }

  first(among) {
    const now = performance.now() / 1000;
    return [...this.voyage.others.values()].every(({ said: s, at }) => s.own || !s.me || now - at > 4 || s.me > this.voyage.me || !among(s));
  }

  dawn() {
    const { morning: m } = this.voyage;
    return m && [Math.min(36000, whole(m.gone)), m.tells()[1], m.whole ? 1 : 0, m.done ? 1 : 0, m.lost ? 1 : 0, this.past ? 1 : 0];
  }

  get leads() {
    const { voyage: v } = this, others = [...v.others.values()].filter((o) => !o.said.own && o.said.me && performance.now() / 1000 - o.at < 4);
    return (v.touched && v.crew.captain === v.me) || others.every((o) => o.said.me > v.me);
  }

  own() {
    const { voyage: v } = this, { state, body, key } = window.walk;
    if (Inland.includes(key)) return state.wakes || !body.stands || body.swims ? null : { place: key, on: 0, spot: [...body.at, state.yaw].map((n) => Math.round(n * 100) / 100), raft: this.raft, who: state.who };
    const aboard = v.on === 'raft' || (v.on === 'sea' && v.touched), thing = v.on ? null : v.thing, row = v.row, held = v.drift.of(v.me);
    if (!row || v.on === 'sea' && !v.touched || state.wakes || (!v.on && (!body.stands || body.swims))) return null;
    const along = v.minds?.hands.find((h) => h.comes)?.person.id, glass = v.ways?.home?.has, birds = {};
    for (const k of Keys) {
      try {
        const n = Number(localStorage.getItem(`birds ${k}`)) & 31;
        if (n) birds[k] = n;
      } catch {}
    }
    this.raft = v.touched ? v.raft : 0;
    return {
      ...(isCommon() ? { dawn: this.dawn() } : {}),
      place: key, on: aboard ? 1 : 0, spot: (aboard ? [row[0], row[1], row[2], 0] : [...body.at, state.yaw]).map((n) => Math.round(n * 100) / 100), raft: v.touched ? v.raft : 0, who: state.who, ...(aboard ? { local: v.on === 'raft' ? [v.local[0], v.local[2]].map((n) => Math.round(n * 100) / 100) : [0, -0.6] } : {}),
      ...(held?.is === 2 ? { holds: held.k } : {}), ...(thing?.sets && thing.has > 0 && !(key === 'cone-landing' && thing.has === Pipe) ? { has: [key, thing.has, thing.made ?? -1] } : {}), ...(glass ? { glass } : {}), ...(v.ways?.knees ? { knees: 1 } : {}), ...(along ? { with: along } : {}), birds,
    };
  }

  common() {
    if (!this.voyage) return null;
    const { voyage: v } = this, { state } = window.walk, { morning: m, ways } = v, squall = v.trip, captain = v.touched && v.crew.captain === v.me && v.word;
    this.past ||= !!m?.lost || (squall?.[0] > 0 && squall[1] > Past) || !!m?.after || !!m?.done;
    const out = captain ? { raft: { id: v.raft, her: Array.from(v.word), glass: ways?.cargo.get(v.raft)?.all ?? [], ...(ways?.red.has(v.raft) ? { red: 1 } : {}), ...(ways?.white.has(v.raft) ? { white: 1 } : {}) } } : {};
    if (isCommon()) return this.shared(out);
    if (!this.leads) return captain ? out : null;
    if (m) Object.assign(out, { gone: (this.gone = Math.max(this.gone, Math.min(36000, whole(m.gone)))), morning: [m.tells()[1], m.whole ? 1 : 0, m.done ? 1 : 0, m.lost ? 1 : 0, this.past ? 1 : 0] });
    out.hour = [whole(Math.max(0, Math.min(2, state.want)) * 1000), state.hourTurn];
    if (v.mast && !v.on && v.key === 'home-village') out.mast = v.mast.tells().map((n, i) => (i === 1 ? 0 : n));
    const folk = this.folk();
    if (folk) out.folk = folk;
    return out;
  }

  shared(out) {
    const { voyage: v } = this, folk = this.folk();
    if (v.mast && !v.on && v.key === 'home-village' && this.first((s) => s.place === v.key && !s.on)) out.mast = v.mast.tells().map((n, i) => (i === 1 ? 0 : n));
    if (folk) out.folk = folk;
    return Object.keys(out).length ? out : null;
  }

  folk() {
    const { minds } = this.voyage, own = minds?.hands.filter((h) => h.mine && h.ready) ?? [];
    return !own.length ? null : own.map((h) => ({ s: h.state(), h })).map(({ s, h }) => ({ h: packed({ ...s, with: h.comes ? 1 : 0, mast: null, saw: null }), home: h.home, place: minds.placeAt(s.place), to: minds.placeAt(s.to) }));
  }

  tells(name, now = false) {
    const { line } = this;
    if (!this.ready || !line?.keepsWorlds || !(this.voyage?.here || Inland.includes(window.walk.key)) || !window.walk.body || !window.walk.state.walking || (!now && performance.now() - this.at < Each)) return;
    let part;
    try {
      part = { name, own: this.own(), all: this.common() };
    } catch (e) {
      return void console.warn('not kept:', e.message);
    }
    const said = JSON.stringify(part);
    if (said === this.said || !(part.own || part.all)) return;
    if (line.keeps(part)) Object.assign(this, { said, at: performance.now() });
  }
}

export function folkBack(kept, indexOf, is) {
  const f = kept?.find((o) => o.h[0] === is);
  return f ? { home: f.home, state: { ...unpacked(f.h), home: indexOf(f.home), place: indexOf(f.place), to: indexOf(f.to) } } : null;
}
