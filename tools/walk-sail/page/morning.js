// The first ten minutes on the page, from waking to the hand raised on the dock, laid round the crossing (voyage.js calls it and knows nothing more of it): lying under the palm, the raft's parts in one's hands, the squall that takes the mast, the oars, and somebody at the dock. What a hand finds, what the frame takes, when the squall comes and who raises a hand are the game's own rules (begins.js, sails.js); here they are asked, drawn, heard and counted. #was leaves out the mends that the strangers brought, as the game is without them; #watched shows whoever watches what was done when.
import { Beach$, Greeter$ } from './begins.js';
import { BeachSeen } from './beachseen.js';
import { atHour, dayOf, hourOf } from './day.js';
import { Ring } from './ring.js';
import { Turning, turnedBy } from './turning.js';
import { Watched } from './watched.js';
import { Who } from './friends.js';

const said_ = location.hash, was = said_.includes('was'), watches = said_.includes('watched'), Wakes = 7, Rests = 1.4, SeenFrom = 14, Settled = 20000, Lamplit = 'salt-quarter', Warns = 27, Struck = 3.4, Past = 7, Shows = 3.2, Answers = 5, Seeks = 14, Treks = 16, StrokeLong = 2.4;
const soft = (v) => (v <= 0 ? 0 : v >= 1 ? 1 : v * v * (3 - 2 * v)), Mended = !was, RowSeat = [0, -0.45], Oars = [[-1.05, 0.25, -0.5], [1.05, 0.25, -0.5]], Grip = [0.12, 0.45, -1.5], AtMast = [0, 1.15, 1.4];
const RowSigns = [{ mark: 'oars', ways: 'side up' }, { mark: 'eye', ways: 'side' }];
const around = (a) => Math.atan2(Math.sin(a), Math.cos(a));
const Line = 'It takes everybody\u2019s first mast.', Kept = 'You had the sail down in time.';

const fetches = () => fetch('begins.json').then((r) => (r.ok ? r.json() : null)).catch(() => null), parts = said_.startsWith('#home') ? null : fetches();

export class Morning {
  static async of(voyage, first, joins = false) {
    if ((first.key !== 'the-cay' && !globalThis.walkSite) || said_.includes('crossing')) return null;
    const told = (await parts) ?? (await fetches());
    return told ? new Morning(voyage, first, told, joins) : null;
  }

  constructor(voyage, cay, told, joins) {
    const { crossing, worker, hers } = voyage;
    Object.assign(this, { voyage, state: voyage.page.state, touch: voyage.page.touch, cay, told, raft: hers, ring: new Ring(), watched: new Watched(), hand: null, closes: false, whole: false, stands: null, broke: null, rows: false, greets: -1, met: null, walked: 0, gone: 0, up: false, wavesWas: voyage.page.state.waves });
    this.beach = Beach$.make(told.laid, told.site[0], told.site[1], told.thick, told.length, told.mastForward, Float32Array.from(told.lie));
    this.beach.groundAt = (x, z) => cay.town.heightAt(x, z);
    this.beach.mended = Mended;
    this.greeter = Greeter$.make();
    this.seen = new BeachSeen(cay.drawn.gl, hers, told);
    if (cay.key !== 'the-cay') return void this.isPast();
    this.hoursWere = cay.town.facts.hours;
    dayOf(cay.town.facts);
    for (const h of Object.values(cay.town.facts.hours).flat()) h.clouds = [0.4, 0.5, 2, 1];
    this.light = true;
    document.body.classList.add('morning');
    this.theirs = new Map();
    this.squalls = () => worker.postMessage({ squalls: crossing.home.dockHead });
    if (!joins) this.squalls();
    else {
      this.asks = true;
      this.up = true;
      this.stood_();
    }
    if (watches) addEventListener('keydown', (e) => e.code === 'KeyL' && this.watched.strip());
  }

  isPast() {
    Object.assign(this, { after: true, light: false, theirs: new Map(), asks: false, up: true, squalls: () => {} });
    this.stood_();
    this.isDone();
  }

  isDone() {
    Object.assign(this, { done: true, met: { v: null, t: 99 }, greets: -1, landed: -9 });
    document.body.classList.remove('morning');
  }

  tells() {
    let laid = 0;
    this.beach.things.forEach((x, i) => (laid |= x.laid || this.whole ? 1 << i : 0));
    return [Math.round(this.gone), laid, this.beach.held];
  }

  hears({ me, dawn: [gone, laid, held], on }) {
    if (gone - this.gone > 2) this.gone = gone;
    if (this.whole) return;
    const { beach } = this, was = this.theirs.get(me);
    for (const kind of [1, 2]) beach.things.forEach((x, i) => x.kind === kind && laid & (1 << i) && !x.laid && this.laysTheirs(x, i));
    if (held === beach.held && held >= 0 && me < this.voyage.me) this.drops();
    const x = beach.things[held];
    if (was !== undefined && was !== held && was !== beach.held && !beach.things[was].laid) Object.assign(beach.things[was], { held: false, falls: true, speed: 0 });
    if (x && !x.laid && !on && held !== beach.held) this.theirs.set(me, held);
    else this.theirs.delete(me);
  }

  laysTheirs(x, i) {
    if (!this.beach.raft.Lay(x.kind)) return;
    if (this.beach.held === i) this.drops();
    Object.assign(x, { laid: true, held: false, falls: false });
    this.noise('goes in');
  }

  drops() {
    this.beach.things[this.beach.held].held = false;
    this.beach.held = -1;
    this.hand = this.letting = null;
  }

  carriedBy() {
    for (const [me, i] of this.theirs) {
      const f = [...this.voyage.page.together.friends.values()].find((o) => o.said?.me === me), x = this.beach.things[i];
      if (!f?.at) {
        this.theirs.delete(me);
        if (!x.laid) Object.assign(x, { held: false, falls: true, speed: 0 });
        continue;
      }
      const yaw = f.figure.yaw, a = (yaw + Math.PI / 2) / 2;
      Object.assign(x.at, { x: f.at[0] + 0.42 * Math.sin(yaw), y: f.at[1] + 1.12, z: f.at[2] + 0.42 * Math.cos(yaw) });
      Object.assign(x.turn, { x: 0, y: Math.sin(a), z: 0, w: Math.cos(a) });
      Object.assign(x, { held: true, falls: false });
    }
  }

  get quiet() {
    return !this.done;
  }

  get sees() {
    return Mended;
  }

  get draws() {
    return this.whole ? this.raft : this.seen;
  }

  get carries() {
    return this.beach.held >= 0;
  }

  get mastless() {
    return this.broke !== null;
  }

  get aboard() {
    return this.voyage.on === 'raft';
  }

  get home() {
    return this.voyage.key === 'home-village';
  }

  get afoot() {
    return !this.voyage.on;
  }

  here() {
    return this.voyage.here;
  }

  get body() {
    return this.voyage.page.body();
  }

  fov() {
    return (this.voyage.page.tall() ? 76 : 64) + this.voyage.wide;
  }

  sun(dt = 0) {
    const { state, voyage } = this;
    if (this.turning) return void (this.turning = this.turning.step(dt, this.placesLit(true), state.want) ? this.turning : null);
    if (!this.light) return;
    this.litAt ??= performance.now();
    if (this.sunAt !== undefined && Math.abs(state.want - this.sunAt) > 1e-3) {
      this.light = false;
      const slowly = !!globalThis.walkSite?.isCommon && performance.now() - this.litAt > Settled;
      if (slowly) this.turning = new Turning(this.voyage.places['the-cay'].town.facts.hours, this.sunAt, this.hoursWere);
      for (const { key, facts, turn } of this.placesLit(false)) if (!slowly || key === Lamplit) facts.hours = turnedBy(this.hoursWere, -turn);
      return void (slowly && this.turning.step(0, this.placesLit(true), state.want));
    }
    state.t = state.want = this.sunAt = atHour(hourOf(this.gone));
  }

  placesLit(turning) {
    const { voyage: v } = this;
    return Object.values(v.places).filter((p) => p.town && !(turning && p.key === Lamplit)).map((p) => ({ key: p.key, facts: p.town.facts, turn: (((p.frame ?? v.frames[p.key]).turn - v.frames['the-cay'].turn) * 180) / Math.PI }));
  }

  wakes(dt) {
    const { state } = this;
    if (state.wakes) return true;
    if (!this.up) {
      this.up = true;
      this.watched.did('up');
      this.turnsFrom = state.yaw;
    }
    if (!state.rises) return false;
    state.yaw += Math.atan2(Math.sin(-state.yaw), Math.cos(state.yaw)) * (1 - Math.exp(-dt * 2.4));
    return true;
  }

  screen(p, past = false) {
    const s = this.here().drawn.seen;
    if (!s) return null;
    const w = s[3] * p[0] + s[7] * p[1] + s[11] * p[2] + s[15];
    if (w < 0.05 && past) return [innerWidth / 2 + (s[0] * p[0] + s[4] * p[1] + s[8] * p[2] + s[12] > 0 ? 1e4 : -1e4), innerHeight * 0.7];
    return w < 0.05 ? null : [((s[0] * p[0] + s[4] * p[1] + s[8] * p[2] + s[12]) / w * 0.5 + 0.5) * innerWidth, (0.5 - ((s[1] * p[0] + s[5] * p[1] + s[9] * p[2] + s[13]) / w) * 0.5) * innerHeight];
  }

  ray(at) {
    const { eye, f, r, u } = this.here().drawn.basis, t = Math.tan((this.fov() * Math.PI) / 360), x = ((at[0] / innerWidth) * 2 - 1) * t * (innerWidth / innerHeight), y = (1 - (at[1] / innerHeight) * 2) * t, v = [0, 1, 2].map((k) => f[k] + r[k] * x + u[k] * y), l = Math.hypot(...v);
    return { eye, way: v.map((k) => k / l) };
  }

  lineOf(i) {
    const q = this.beach.said.slice(i * 9, i * 9 + 9), way = [2 * (q[3] * q[5] + q[4] * q[6]), 2 * (q[4] * q[5] - q[3] * q[6]), 1 - 2 * (q[3] * q[3] + q[4] * q[4])], half = 1.9;
    return [-1, -0.5, 0, 0.5, 1].map((k) => [q[0] + way[0] * half * k, q[1] + way[1] * half * k, q[2] + way[2] * half * k]);
  }

  nearest(limit) {
    let best = null;
    const middle = [innerWidth / 2, innerHeight / 2], eye = this.here().drawn.basis.eye;
    for (let i = 0; i < this.beach.things.length; i++) {
      if (this.beach.said[i * 9 + 7] === 2) continue;
      for (const p of this.lineOf(i)) {
        const at = this.screen(p);
        if (!at || at[0] < 0 || at[1] < 0 || at[0] > innerWidth || at[1] > innerHeight || Math.hypot(...p.map((v, k) => v - eye[k])) > 3.1) continue;
        const far = Math.hypot(at[0] - middle[0], at[1] - middle[1]);
        if (far < (best?.far ?? limit)) best = { far, at };
      }
    }
    return best?.at ?? null;
  }

  aims() {
    if (this.hand) return this.hand.at;
    if (document.pointerLockElement) return [innerWidth / 2, innerHeight / 2];
    return this.touch ? this.nearest(1e9) ?? [innerWidth / 2, innerHeight / 2] : this.cursor ?? [innerWidth / 2, innerHeight / 2];
  }

  pressed(t, mouse) {
    const { state } = this;
    if (!this.up || state.rises) return null;
    const at = document.pointerLockElement ? [innerWidth / 2, innerHeight / 2] : [t.x, t.y], taken = this.touch ? 'hand' : null;
    if (this.rows && this.touch) {
      if (this.signAt && Math.hypot(at[0] - this.signAt[0], at[1] - this.signAt[1]) < 44) return this.signed() ? 'hand' : null;
      if (this.risesAt && Math.hypot(at[0] - this.risesAt[0], at[1] - this.risesAt[1]) < 44) return this.lets(), 'hand';
      const side = t.x < innerWidth / 2 ? 'oar' : 'sheet';
      if (!this.pulls?.[side]) this.pulls = { ...this.pulls, [side]: { ...t, x0: t.x, y0: t.y, far: 0 } };
      return 'hand';
    }
    if (this.greets >= 0 && this.handAt && Math.hypot(at[0] - this.handAt[0], at[1] - this.handAt[1]) < (this.touch ? 90 : 320)) {
      this.hand = { id: t.id, at, x: t.x, y: t.y, raises: true };
      this.voyage.page.hint('You raise your hand', 1.6);
      return 'hand';
    }
    if ((this.touch || ['mast', 'back', 'drift'].includes(this.signIs)) && Mended && this.signAt && [this.signAt, ...(this.stoodAt ?? []).filter((o) => o.is === this.signIs).map((o) => o.at)].some(([x, y]) => Math.hypot(at[0] - x, at[1] - y) < (this.touch ? 44 : 60))) return this.signed() ? 'hand' : null;
    if (this.whole || this.voyage.on) return null;
    if (this.touch && this.markAt && Math.hypot(at[0] - this.markAt.at[0], at[1] - this.markAt.at[1]) < 44) {
      this.trek = { ...this.markAt, for: Treks };
      return 'hand';
    }
    if (this.hand?.stays) {
      if (!this.onTheLog(at) && !(this.beach.lays && this.placeAt && Math.hypot(at[0] - this.placeAt[0], at[1] - this.placeAt[1]) < 80)) return null;
      this.letting = { id: t.id, x: t.x, y: t.y, far: 0 };
      return 'hand';
    }
    if (this.hand) {
      if (!this.touch || state.stick || (Mended && !this.walksFrom(t.x, t.y))) return null;
      state.stick = { id: t.id, x0: t.x, y0: t.y, x: t.x, y: t.y };
      return 'hand';
    }
    if (this.touch && !this.under(at)) return null;
    this.hand = { id: t.id, at, x: t.x, y: t.y, x0: t.x, y0: t.y };
    this.closes = true;
    return taken;
  }

  signed() {
    const { voyage } = this;
    if (this.signIs === 'drift') return voyage.ropesIn();
    if (this.signIs === 'mast') return voyage.toTheMast();
    if (this.signIs === 'back') return voyage.turnsBack(this.backFor);
    return voyage.uses(true);
  }

  walksFrom(x, y) {
    return x < innerWidth / 2 && (!this.voyage.page.tall() || y > innerHeight / 2);
  }

  asked() {
    if (this.whole || !this.afoot || this.carries || !this.up) return;
    this.answers = this.gone + Answers;
  }

  next() {
    const { beach } = this, kind = beach.raft.LogsAllIn ? 2 : 1, eye = this.here().drawn.basis.eye, far = (x) => Math.hypot(x.at.x - eye[0], x.at.z - eye[2]);
    return beach.things.map((x, i) => ({ x, i })).filter(({ x }) => x.kind === kind && !x.laid && !x.held).sort((a, b) => far(a.x) - far(b.x))[0] ?? null;
  }

  onTheLog(at) {
    const tops = this.lineOf(this.beach.held).map((p) => this.screen([p[0], p[1] + 0.2, p[2]])).filter(Boolean);
    return tops.length > 0 && at[1] > Math.min(...tops.map((p) => p[1])) - 12;
  }

  under(at) {
    let least = 64;
    for (let i = 0; i < this.beach.things.length; i++) {
      if (this.beach.said[i * 9 + 7] === 2) continue;
      for (const p of this.lineOf(i)) {
        const s = this.screen(p);
        if (s) least = Math.min(least, Math.hypot(s[0] - at[0], s[1] - at[1]));
      }
    }
    return least < 64;
  }

  moved(id, x, y) {
    this.cursor = [x, y];
    for (const t of Object.values(this.pulls ?? {})) if (t?.id === id) {
      t.far += Math.abs(x - t.x) + Math.abs(y - t.y);
      if (t === this.pulls.sheet) {
        this.state.yaw += (x - t.x) * 0.0062;
        this.state.pitch = Math.max(-1.2, Math.min(1.2, this.state.pitch - (y - t.y) * 0.0062));
      }
      Object.assign(t, { x, y });
      return true;
    }
    if (this.letting?.id === id) {
      const l = this.letting;
      l.far = Math.max(l.far, Math.hypot(x - l.x, y - l.y));
      if (l.far < 14) return true;
      this.letting = null;
      if (this.walksFrom(l.x, l.y)) this.state.stick = { id, x0: l.x, y0: l.y, x, y };
      else this.state.look = { id, x, y, far: 99, from: 0 };
      return true;
    }
    if (this.hand?.id !== id || !this.touch) return false;
    if (this.carries) {
      this.state.yaw += (x - this.hand.x) * 0.0062;
      this.state.pitch = Math.max(-1.45, Math.min(1.45, this.state.pitch - (y - this.hand.y) * 0.0062));
    } else if (!this.hand.raises && Math.hypot(x - this.hand.x0, y - this.hand.y0) > 14) {
      const { x0, y0 } = this.hand;
      this.hand = null;
      if (this.walksFrom(x0, y0)) this.state.stick = { id, x0, y0, x, y };
      else this.state.look = { id, x, y, far: 99, from: 0 };
      return true;
    } else this.hand.at = [x, y];
    Object.assign(this.hand, { x, y });
    return true;
  }

  lifted(id) {
    for (const [side, t] of Object.entries(this.pulls ?? {})) if (t?.id === id) {
      this.pulls[side] = null;
      return true;
    }
    if (this.letting?.id === id) {
      this.hand = this.letting = null;
      return true;
    }
    if (this.hand?.id !== id) return false;
    this.hand = Mended && this.touch && (this.carries || this.closes) ? { stays: true, at: this.hand.at } : null;
    return this.touch;
  }

  lets() {
    const held = this.pulls?.oar;
    if (held && this.rows) this.state.stick = { id: held.id, x0: held.x0, y0: held.y0, x: held.x, y: held.y };
    document.body.classList.remove('rowing');
    Object.assign(this, { rows: false, pulls: null, risesAt: null, idle: 0 });
    this.voyage.how = 0;
  }

  get rowsFree() {
    return this.rows && this.touch;
  }

  rowed() {
    const t = this.pulls?.oar, dx = t ? t.x - t.x0 : 0, dy = t ? t.y0 - t.y : 0, far = Math.hypot(dx, dy);
    if (far < 10) return { how: 'RowsTo', by: [0, 0] };
    const yaw = this.state.yaw + Math.atan2(dx, dy), [a, b] = this.voyage.frame.wayOut(Math.sin(yaw), Math.cos(yaw));
    return { how: 'RowsTo', by: [(Math.atan2(a, b) * 180) / Math.PI, Math.min(1, far / 50)] };
  }

  strokes(hard) {
    const now = this.gone;
    document.body.classList.toggle('rowing', hard > 0);
    if (!hard || now < (this.strokeAt ?? 0)) return;
    this.strokeAt = now + StrokeLong;
    this.noise('dips');
    this.noise('pulls');
  }

  risen(dt) {
    const { voyage, state } = this, { row, pose } = voyage, hands = this.voyage.keys;
    const works = !!this.pulls?.oar || ['KeyW', 'KeyA', 'KeyS', 'KeyD', 'ArrowUp', 'ArrowDown', 'ArrowLeft', 'ArrowRight'].some((k) => hands.has(k));
    this.idle = works ? 0 : (this.idle ?? 0) + dt;
    this.risesAt = this.touch ? [innerWidth / 2, innerHeight - 96] : this.idle > 1.2 ? [innerWidth / 2, innerHeight * 0.6] : null;
    if (this.idle < 0.7 || Math.hypot(row[7], row[9]) > 1.2) return false;
    return Math.abs(around(state.yaw - pose.yaw)) > 0.45 && !!voyage.footing(Math.sin(state.yaw), Math.cos(state.yaw));
  }

  step(dt) {
    const { voyage, watched } = this;
    if (!this.state.walking) return;
    this.gone += dt;
    this.sun(dt);
    if (voyage.touched && !this.whole) this.stood_();
    if (this.asks && voyage.on && (voyage.word || voyage.others.size)) {
      this.asks = false;
      if (!voyage.bare) this.squalls();
    }
    const down = this.wakes(dt);
    if (!this.here().drawn.basis) return;
    const [x, , z] = this.body.at;
    if (this.up && this.afoot && this.last) this.walked += Math.min(1, Math.hypot(x - this.last[0], z - this.last[1]));
    this.last = [x, z];
    if (!this.whole) this.hands(dt, down);
    else this.aboards(dt);
    this.squall(dt);
    this.shownPoints();
    this.dock(dt);
    this.taught();
    if (this.done) return;
    const lies = this.aboard && (voyage.tied || ((this.mastless || voyage.sailDown) && !this.rows)), at = voyage.on ? voyage.feet() : this.body.at;
    watched.step(dt, lies ? [voyage.local[0], voyage.local[2]] : this.here().frame.world(at[0], at[2]), this.where());
  }

  stood_() {
    this.whole = true;
    this.voyage.page.been();
    this.ring.gaps([]);
    this.ring.on(null);
  }

  where() {
    const { voyage, beach } = this;
    if (!this.up) return 'lying under the palm';
    if (this.aboard) return this.rows ? 'at the oars' : voyage.works ? 'at the steering oar' : this.mastless ? 'on the raft without a mast' : voyage.sailed ? 'on the raft at sea' : 'on the raft at the beach';
    if (voyage.on === 'sea') return 'swimming';
    if (this.home) return this.greets >= 0 ? 'before somebody with a hand raised' : 'on the dock or in the village';
    return this.whole ? 'on the beach beside the whole raft' : this.carries ? `with ${beach.things[beach.held].kind === 1 ? 'a log' : 'the mast'} in their hands` : beach.looked >= 0 ? 'looking at a part of the raft' : 'on the cay';
  }

  treks(dt) {
    const { trek: t, voyage: v } = this, [x, , z] = this.body.at;
    if (!t) return;
    t.for -= dt;
    if (t.for < 0 || v.ownWay || v.on || this.carries !== t.carries || Math.hypot(x - t.x, z - t.z) < t.near) {
      v.walksOn(false);
      if (!v.ownWay && t.for > 0) this.state.pitch = Math.min(this.state.pitch, -0.3);
      this.trek = null;
      return;
    }
    v.facesBy(t.x, t.z);
    v.walksOn();
  }

  hands(dt, down) {
    this.treks(dt);
    this.markAt = null;
    const { beach, watched, state, voyage } = this, afoot = !voyage.on && !down, { eye, way } = this.ray(this.carries ? [innerWidth / 2, innerHeight / 2] : this.aims()), level = Math.max(-0.12, voyage.pose.at[1] - 0.05), logs = beach.raft.LogsPlaced, early = beach.tooEarly, held = beach.held;
    beach.Step(...eye, ...way, (state.yaw * 180) / Math.PI, this.closes, !!this.hand, afoot, level, dt);
    this.closes = false;
    this.carriedBy();
    if (this.hand?.stays && !this.carries) this.hand = null;
    if (beach.looked >= 0) watched.did('near');
    if (held < 0 && beach.held >= 0) {
      watched.did('closed');
      this.noise('takes');
    }
    if (beach.hand.Knows) watched.did('carried');
    if (beach.tooEarly > early) watched.did('early');
    if (held >= 0 && beach.held < 0) this.noise(beach.said[held * 9 + 7] === 2 ? 'goes in' : 'falls');
    if (beach.raft.LogsPlaced > logs) watched.did(beach.raft.LogsAllIn ? 'logs' : 'log');
    if (beach.Whole) {
      this.stands = 0;
      this.raft.fallen = 1.35;
      watched.did('mast');
      return this.stood_();
    }
    Object.assign(this.seen, { logs: beach.raft.LogsPlaced, level, things: beach.things.map((x, i) => {
      const q = beach.said.slice(i * 9, i * 9 + 7), line = this.lineOf(i), foot = Math.max(-1, this.cay.town.heightAt(q[0], q[2]));
      return { q, at: [q[0], q[1], q[2]], way: line[4].map((v, k) => (v - line[2][k]) / 1.9), foot, state: beach.said[i * 9 + 7], mast: x.kind === 2 };
    }) });
    const v = beach.on, shown = beach.looked >= 0 || (this.carries && beach.lays), gaps = [];
    this.placeAt = shown && this.carries ? this.kept(this.screen([v.x, v.y, v.z], true)) : null;
    this.ring.on(this.placeAt ?? (shown ? this.screen([v.x, v.y, v.z]) : null), this.carries ? (Mended && this.touch ? 'puts' : 'plus') : Mended && !beach.hand.Knows ? (this.touch ? 'finger' : 'mouse') : null);
    const missing = beach.ShowsGaps(this.body.at[0], this.body.at[2]);
    Object.assign(this.seen, { ghosts: Mended && missing, now: this.gone });
    if (missing && !Mended)
      for (let i = beach.raft.LogsPlaced; i < 6; i++) for (let k = -2; k <= 2; k++) {
        const p = beach.PlaceOf(i, k * 0.18);
        gaps.push(this.screen([p.x, p.y, p.z]));
      }
    if (Mended && !this.carries) beach.things.forEach((x, i) => {
      const eye = this.here().drawn.basis.eye, q = beach.said.slice(i * 9, i * 9 + 3);
      if (beach.said[i * 9 + 7] === 0 && i !== beach.looked && Math.hypot(...q.map((v, k) => v - eye[k])) < SeenFrom) gaps.push(this.screen(q));
    });
    const next = Mended && !down && !this.carries ? this.next() : null, wanted = next && this.screen([next.x.at.x, next.x.at.y + 0.2, next.x.at.z], true);
    const placed = beach.raft.LogsPlaced * 2 + (this.carries ? 1 : 0);
    if (placed !== this.placed || down) Object.assign(this, { placed, seeksFrom: this.gone });
    if (wanted && beach.looked < 0) {
      if (this.answers > this.gone || this.gone - this.seeksFrom > Seeks) {
        this.markAt = { at: this.kept(wanted), x: next.x.at.x, z: next.x.at.z, near: 1.5, carries: false };
        this.ring.on(this.markAt.at, this.touch ? 'finger' : 'mouse');
      }
      else if (wanted[0] > 0 && wanted[0] < innerWidth) gaps.push(wanted);
    }
    if (Mended && this.carries && !beach.lays) {
      const { site: [sx, sz] } = this.told;
      this.markAt = { at: this.kept(this.screen([sx, 0.6, sz], true)), x: sx, z: sz, near: 2.6, carries: true };
      this.ring.on(this.markAt.at, this.touch ? 'puts' : 'plus');
    }
    this.ring.gaps(gaps);
    if (Mended && !down) this.keepsOut();
  }

  keepsOut() {
    const { body, told: { site: [x, z] } } = this, dx = body.at[0] - x, dz = body.at[2] - z, wide = 1.5, long = 2.3;
    if (Math.abs(dx) >= wide || Math.abs(dz) >= long) return;
    if (wide - Math.abs(dx) < long - Math.abs(dz)) body.at[0] = x + (Math.sign(dx) || 1) * wide;
    else body.at[2] = z + (Math.sign(dz) || -1) * long;
  }

  aboards(dt) {
    const { voyage, raft, watched } = this, { row, pose } = voyage;
    if (this.stands !== null) {
      this.stands += dt / 1.5;
      raft.fallen = 1.35 * (1 - soft(this.stands));
      if (this.stands >= 1) this.stands = null;
    }
    if (Mended && this.afoot && this.stands !== null) this.turnsToHer(dt);
    if (Mended && this.aboard && (this.rows || voyage.works)) this.standsUp(dt);
    if (this.aboard) watched.did('aboard');
    if (voyage.works) watched.did('oar');
    if (voyage.sailed && Math.hypot(row[7], row[9]) > 0.8 && watched.did('off')) voyage.water.readies();
    const now = performance.now();
    this.stoodAt = [...(this.stoodAt ?? []).filter((o) => now - o.now < 500), ...(this.signAt ? [{ now, is: this.signIs, at: this.signAt }] : [])];
    this.signAt = this.signIs = null;
    const since = voyage.trip?.[0] ? voyage.trip[1] : -999, danger = this.aboard && !this.mastless && !voyage.sailDown && since > -Warns && since < Struck;
    this.warned = danger;
    this.ring.warns(danger);
    if ((this.afoot || voyage.on === 'sea') && !this.home && !this.met) return void this.ring.on((this.signAt = this.boardsAt()), 'steps');
    const waits = voyage.castsAt ? voyage.ashore()[0] : null;
    if (waits) return void this.ring.on(this.screen([waits.at[0], waits.at[1] + 1.95, waits.at[2]], Mended) && this.kept(this.screen([waits.at[0], waits.at[1] + 1.95, waits.at[2]], Mended)), 'hand');
    const calls = voyage.pulls ? null : voyage.calling(), over = calls && this.screen([calls.at[0], calls.at[1] + 1.75, calls.at[2]], Mended);
    if (over) {
      this.signAt = this.kept(over);
      return void this.ring.on(this.signAt, 'hand');
    }
    if (danger && !voyage.climb) {
      const mast = !voyage.goesTo && this.screen(pose.out(AtMast), Mended);
      Object.assign(this, { signIs: 'mast', signAt: mast ? this.kept(mast) : null });
      return void this.ring.on(this.signAt, 'lowers');
    }
    const left = voyage.castsAt || this.rows ? null : voyage.leftBehind(), behind = left && this.screen([left.at[0], left.at[1] + 1.95, left.at[2]], Mended);
    if (behind) {
      Object.assign(this, { signIs: 'back', backFor: left, signAt: this.kept(behind) });
      return void this.ring.on(this.signAt, 'hand');
    }
    const loose = this.rows ? null : voyage.looseNear();
    if (loose?.shown && !calls) {
      const at = this.screen(loose.shown, Mended);
      if (at) {
        Object.assign(this, { signIs: 'drift', signAt: this.kept(at) });
        return void this.ring.on(this.signAt, 'hand');
      }
    }
    if (voyage.holdsLoose(voyage.me)) {
      const f = voyage.present().find((o) => o.said.on === 'raft' && !o.said.works), to = f && this.screen([f.at[0], f.at[1] + 1.2, f.at[2]]);
      return void this.ring.on(to ? this.kept(to) : null, 'puts');
    }
    if (this.rows && voyage.sailDown && since > -999 ? since > Past : this.rows && voyage.sailDown) {
      const mast = (this.idle > 1.2 || (since > Past && since < Past + 9)) && this.screen(pose.out(AtMast));
      if (mast) {
        Object.assign(this, { signIs: 'mast', signAt: this.kept(mast) });
        return void this.ring.on(this.signAt, 'hoists');
      }
    }
    if (this.rows && this.risesAt) return void this.ring.on(this.risesAt, 'rises');
    if (!this.aboard || voyage.works || this.rows || voyage.climb || voyage.goesTo) return void this.ring.on(null);
    const down = voyage.sailDown, atMast = down ? (since === -999 || since > Past || since < -Warns ? 'hoists' : null) : !this.mastless && voyage.local[2] > 0.6 && voyage.sailed ? 'lowers' : null, middle = [innerWidth / 2, innerHeight / 2];
    const spots = [...(this.mastless || down ? Oars.map((p) => [p, 'oars', null]) : [[Grip, 'tiller', null]]), ...(atMast ? [[AtMast, atMast, 'mast']] : [])], near = spots.map(([p, mark, is]) => ({ at: this.screen(pose.out(p), Mended), mark, is })).filter((o) => o.at).map((o) => ({ ...o, far: Math.hypot(o.at[0] - middle[0], o.at[1] - middle[1]) * (o.mark === 'hoists' ? 0.4 : 1) })).sort((a, b) => a.far - b.far)[0];
    Object.assign(this, { signAt: near && Mended ? this.kept(near.at) : (near?.at ?? null), signIs: near?.is ?? null });
    this.ring.on(this.signAt, near?.mark ?? 'tiller');
  }

  boardsAt() {
    const { voyage: { pose } } = this, [x, , z] = pose.in(this.voyage.on ? this.voyage.feet() : this.body.at), far = Math.hypot(x, z);
    if (far > 140) return null;
    const at = this.screen(pose.out([Math.max(-0.9, Math.min(0.9, x)), 0.2, Math.max(-1.6, Math.min(1.6, z))]), Mended);
    return at && this.kept(at);
  }

  turnsToHer(dt) {
    const { state, voyage: { pose } } = this, [x, y, z] = this.body.at, dx = pose.at[0] - x, dz = pose.at[2] - z, off = Math.atan2(Math.sin(Math.atan2(dx, dz) - state.yaw), Math.cos(Math.atan2(dx, dz) - state.yaw)), k = 1 - Math.exp(-dt * 3);
    state.yaw += off * k;
    state.pitch += (Math.atan2(pose.at[1] + 0.9 - y - 1.6, Math.hypot(dx, dz)) - state.pitch) * k;
  }

  standsUp(dt) {
    const { voyage } = this, { row } = voyage, rests = voyage.aground() || (row[25] > 0.5 && this.home && Math.hypot(row[7], row[9]) < 0.35);
    this.rested = rests ? (this.rested ?? 0) + dt : 0;
    const rises = this.rows && this.risen(dt);
    if (this.rested < Rests && !rises) return;
    this.rested = 0;
    voyage.stops();
    this.lets();
  }

  kept([x, y]) {
    const rim = 46;
    return [Math.max(rim, Math.min(innerWidth - rim, x)), Math.max(rim + 38, Math.min(innerHeight - rim, y))];
  }

  takes() {
    const { voyage, state } = this;
    if (this.rows) return this.lets(), true;
    if (!this.mastless && !voyage.sailDown) return false;
    if (voyage.rower) return voyage.says('Somebody has the oars.', 4), true;
    this.rows = true;
    voyage.stops();
    Object.assign(state, { yaw: voyage.pose.yaw, pitch: -0.02, stick: null });
    return true;
  }

  rowsBack() {
    Object.assign(this, { rows: true, idle: 0 });
  }

  get seat() {
    return RowSeat;
  }

  oars(keys) {
    if (!this.rows) return null;
    if (this.touch) {
      const by = this.rowed();
      if (by.by[1]) this.watched.did('rowed');
      return this.strokes(by.by[1]), by;
    }
    const has = (...k) => (k.some((c) => keys.has(c)) ? 1 : 0), ahead = has('KeyW', 'ArrowUp') - has('KeyS', 'ArrowDown'), turn = has('KeyD', 'ArrowRight') - has('KeyA', 'ArrowLeft');
    if (ahead || turn) this.watched.did('rowed');
    this.strokes(Math.max(Math.abs(ahead), Math.abs(turn)));
    return { how: 'Rows', by: [ahead, turn] };
  }

  squall(dt) {
    const { voyage, raft, watched } = this, { water, trip: s, row, pose } = voyage, broken = s?.[12] > 0.5 || voyage.bare;
    const small = s?.[1] < -99, much = small ? 0.35 : 1;
    this.here().drawn.dims = s?.[0] ? 1 - (1 - s[14]) * much : 1;
    voyage.heard.coming = s?.[0] ? Math.max(s[17], s[1] > -30 && s[1] < 0 ? 0.3 * (1 + s[1] / 40) : 0) : 0;
    if (s?.[0]) {
      water.squall = s[5] > 0 ? { at: [s[2], s[3], s[4], Math.min(1, s[5]) * much], way: [s[6], s[7], s[8], s[9]] } : null;
      watched.did(small ? 'patch' : 'band');
      this.creaks(small && s[13] > 0 && s[13] < 3 ? Math.max(0.4, s[11]) : s[11], s[1], dt);
      if (s[10] && this.aboard && !voyage.works && !this.rows && !this.thrown) {
        this.thrown = true;
        voyage.falls(...voyage.frame.way(s[6], s[7]));
        watched.did('sea');
        this.noise('splash');
      }
    }
    if (broken && !this.mastless) {
      this.broke = 0;
      this.lost = true;
      this.whole = true;
      voyage.stops();
      voyage.sheeted = false;
      watched.did('broke');
      this.noise('breaks');
      this.leans = row[13] * pose.axes[0][0] + row[15] * pose.axes[0][2] > 0 ? 1 : -1;
    }
    if (this.mended && this.afoot && Math.hypot(this.body.at[0] - pose.at[0], this.body.at[2] - pose.at[2]) < 14) {
      this.mended = false;
      voyage.page.hint(row[31] > 0.9 && voyage.fair('the-cay') ? 'They have given her a new mast, and the wind blows for the cay now.' : 'They have given her a new mast.', 8);
    }
    if (!this.mastless) return;
    if (!broken) return void Object.assign(this, { broke: null, rows: false, stands: 0, mended: true });
    this.broke = Math.min(1, this.broke + dt / 0.9);
    raft.fallen = -this.leans * 1.22 * this.broke * this.broke;
    const at = this.body.at;
    if (this.met && this.afoot && this.done && Math.hypot(at[0] - pose.at[0], at[2] - pose.at[2]) > 30) voyage.worker.postMessage({ mends: true });
  }

  get trip() {
    return this.voyage.trip?.[0] ? this.voyage.trip : null;
  }

  get ribbon() {
    const s = this.voyage.trip;
    return s?.[0] ? { back: s[15], pulled: s[16] } : null;
  }

  ends() {
    document.body.classList.remove('morning', 'rowing');
    this.ring.over.remove();
    document.getElementById('strip')?.remove();
  }

  dock(dt) {
    const { voyage, state, watched, greeter } = this, { body } = this, life = this.here().life;
    if (this.home && this.afoot && body.stands && !body.swims && body.at[1] > 0.2) watched.did('dock');
    if (!Mended || !this.home || !life) return;
    const at = voyage.on ? voyage.feet() : body.at, folk = life.all.filter((v) => !v.way && v.last && Math.hypot(v.last[0] - at[0], v.last[2] - at[2]) < 14), waved = state.waves !== this.wavesWas;
    this.wavesWas = state.waves;
    greeter.Clear();
    for (const v of folk) greeter.Stands(v.last[0], v.last[2], v.kind === 'stand' || v.kind === 'keep');
    const who = greeter.Step(at[0], at[2], waved || !!this.hand?.raises), one = who >= 0 ? folk[who] : null;
    if (this.met) return this.nods(dt);
    if (greeter.rule.Met) {
      this.met = { v: one, t: 0 };
      this.greets = -1;
      watched.did('met');
      return void this.ring.on(null);
    }
    this.greets = who;
    this.handAt = null;
    if (!one) return void (this.afoot && this.ring.on(null));
    this.acts(one, 'hailing, standing', at);
    const f = one.figure, hail = f.folk.act['hailing, standing'];
    if (f.now === hail.i) f.time = this.highest(f, hail);
    const hand = f.hands?.reduce((a, b) => (a[1] > b[1] ? a : b));
    this.handAt = hand && this.screen([hand[0], hand[1] + 0.08, hand[2]]);
    if (!voyage.works && !this.rows) this.ring.on(this.handAt, this.touch ? 'finger' : 'mouse');
  }

  highest(f, act) {
    if (this.raisedAt !== undefined) return this.raisedAt;
    const row = new Float32Array(f.folk.bones * 12), was_ = [f.time, f.share];
    let best = -1;
    f.share = 1;
    for (let t = 0; t < act.seconds; t += 0.1) {
      f.time = t;
      const high = Math.max(...f.lay(row, 0).hands.map((h) => h[1]));
      if (high > best) [best, this.raisedAt] = [high, t];
    }
    [f.time, f.share] = was_;
    return this.raisedAt;
  }

  acts(v, name, at) {
    v.turn = Math.atan2(at[0] - v.last[0], at[2] - v.last[2]);
    v.eyes = [at[0], at[1] + 1.5, at[2]];
    if (v.p.a?.[0] === name) return;
    v.p = { ...v.p, a: [name] };
    v.beat = -1;
  }

  calls(who) {
    const on = this.voyage.heard.on;
    if (!on || on.state === 'suspended') return;
    const now = on.currentTime, o = on.createOscillator(), g = on.createGain(), high = 210 + 34 * (who % 5);
    o.type = 'sawtooth';
    o.frequency.setValueAtTime(high, now);
    o.frequency.linearRampToValueAtTime(high * 1.28, now + 0.12);
    o.frequency.linearRampToValueAtTime(high * 0.9, now + 0.42);
    g.gain.setValueAtTime(0, now);
    g.gain.linearRampToValueAtTime(0.5, now + 0.05);
    g.gain.linearRampToValueAtTime(0, now + 0.46);
    for (const [at, q] of [[620, 7], [1080, 9]]) {
      const f = on.createBiquadFilter();
      Object.assign(f, { type: 'bandpass' });
      f.frequency.setValueAtTime(at * 0.8, now);
      f.frequency.linearRampToValueAtTime(at, now + 0.15);
      f.Q.value = q;
      o.connect(f).connect(g);
    }
    g.connect(on.destination);
    o.start(now);
    o.stop(now + 0.5);
  }

  cry() {
    const on = this.voyage.heard.on;
    if (!on || on.state === 'suspended') return;
    for (const at of [0, 0.17, 0.34]) {
      const now = on.currentTime + at, o = on.createOscillator(), g = on.createGain();
      o.type = 'triangle';
      o.frequency.setValueAtTime(2900, now);
      o.frequency.linearRampToValueAtTime(2150, now + 0.12);
      g.gain.setValueAtTime(0, now);
      g.gain.linearRampToValueAtTime(0.16, now + 0.02);
      g.gain.linearRampToValueAtTime(0, now + 0.14);
      o.connect(g).connect(on.destination);
      o.start(now);
      o.stop(now + 0.15);
    }
  }

  hearsCall(mate, waves = false) {
    if (!waves) this.pointedBy = { mate, at: this.gone };
    this.calls(2 + mate.who);
  }

  shownPoints() {
    const p = this.pointedBy, own = this.voyage.pointed;
    if (p && this.gone - p.at < Shows && p.mate.pointAt && p.mate.at) {
      const pose = this.voyage.poseOf(p.mate.said.raft), yaw = p.mate.pointAt[0] + (pose?.yaw ?? 0), up = p.mate.pointAt[1], { at } = p.mate, far = 40;
      const seen = this.screen([at[0] + Math.sin(yaw) * Math.cos(up) * far, at[1] + 1.4 + Math.sin(up) * far, at[2] + Math.cos(yaw) * Math.cos(up) * far], true);
      return this.ring.points(seen && this.kept(seen), Who[p.mate.who].mark);
    }
    if (own && this.voyage.clock - own.at < 1.6 && this.voyage.on === 'raft') {
      const { eye } = this.here().drawn.basis;
      return this.ring.points(this.screen([eye[0] + Math.sin(own.yaw) * Math.cos(own.up) * 40, eye[1] + Math.sin(own.up) * 40, eye[2] + Math.cos(own.yaw) * Math.cos(own.up) * 40]), '#fff0c7');
    }
    this.ring.points(null);
  }

  nods(dt) {
    const { met, voyage } = this, { v } = met, at = voyage.on ? voyage.feet() : this.body.at;
    met.t += dt;
    if (!v || this.done) return;
    this.acts(v, met.t < 2.2 ? 'nodding, standing' : met.t < 7 ? 'talking, standing' : met.t < 13 && this.voyage.mast ? 'pointing the way, standing' : 'standing easy', met.t > 7 && met.t < 13 && this.voyage.mast ? [this.voyage.mast.ends[0][0], 1, this.voyage.mast.ends[0][1]] : at);
    this.ring.says(this.screen([v.figure.head[0], v.figure.head[1] + 0.35, v.figure.head[2]]), met.t > 1.6 && met.t < 7 ? (this.lost ? Line : Kept) : null);
    if (met.t < 13) return;
    this.done = true;
    document.body.classList.remove('morning');
    v.eyes = undefined;
    if (!watches) return;
    document.exitPointerLock?.();
    this.watched.strip();
  }

  taught() {
    const { voyage, touch, rows } = this, { row, works, mine } = voyage, over = Mended ? row[16] / 35 : null, out = Mended ? (row[17] / 80) * 2 - 1 : null;
    this.ring.holds(...(rows ? (touch ? RowSigns : [{ mark: 'oars', ways: 'side up', keys: 'WASD' }, null]) : !works ? [null, null] : [mine.oar ? { mark: 'helm', ways: 'side', at: over, asks: touch && !voyage.thumbs.trails && !voyage.thumbs.oar, ...(touch ? {} : { keys: 'AD' }) } : null, mine.sheet ? { mark: 'sail', ways: 'up', up: out, ...(touch ? {} : { keys: 'WS' }) } : null]));
    const stood = this.afoot || (this.aboard && this.mastless && !rows && !works && voyage.footing(Math.sin(this.state.yaw), Math.cos(this.state.yaw))), lands = this.home && this.afoot && this.landed === undefined;
    if (lands) this.landed = this.walked;
    const new_ = !this.whole ? this.walked < 2.5 && this.gone > Wakes : this.home && this.walked < (this.landed ?? 0) + 4;
    this.ring.walks(Mended && stood && new_ ? (touch ? 'thumb' : 'WASD') : null);
    if (touch && Mended && this.whole && stood && this.home && new_) this.ring.holds(null, RowSigns[1]);
  }

  noise(what) {
    const on = this.voyage.heard.on;
    if (!on || on.state === 'suspended') return;
    const now = on.currentTime, [at, falls, long, loud, kind] = { takes: [300, 180, 0.12, 0.16, 'lowpass'], falls: [150, 60, 0.3, 0.6, 'lowpass'], 'goes in': [420, 110, 0.5, 0.7, 'lowpass'], breaks: [2600, 160, 0.9, 1.4, 'bandpass'], splash: [900, 300, 1.2, 0.9, 'lowpass'], hauls: [700, 260, 1.4, 0.3, 'bandpass'], dips: [1400, 500, 0.18, 0.22, 'lowpass'], pulls: [420, 260, 1.1, 0.16, 'lowpass'] }[what], n = Math.floor(on.sampleRate * long), b = on.createBuffer(1, n, on.sampleRate), d = b.getChannelData(0), from = on.createBufferSource(), f = on.createBiquadFilter(), g = on.createGain();
    for (let i = 0; i < n; i++) d[i] = (Math.random() * 2 - 1) * Math.exp((-5 * i) / n);
    from.buffer = b;
    f.type = kind;
    f.frequency.setValueAtTime(at, now);
    f.frequency.exponentialRampToValueAtTime(falls, now + long);
    g.gain.value = loud;
    from.connect(f).connect(g).connect(on.destination);
    from.start();
  }

  creaks(strain, since, dt) {
    const much = this.mastless ? 0 : Math.max(strain, since > -8 && since < 0 ? 0.25 + 0.5 * (since + 8) / 8 : 0);
    this.creaked = (this.creaked ?? 0) - dt;
    const on = this.voyage.heard.on;
    if (much <= 0 || this.creaked > 0 || !on || on.state === 'suspended') return;
    this.creaked = 1.1 - 0.7 * much;
    const now = on.currentTime, o = on.createOscillator(), f = on.createBiquadFilter(), g = on.createGain(), long = 0.35 + 0.3 * much;
    o.type = 'sawtooth';
    o.frequency.setValueAtTime(58, now);
    o.frequency.linearRampToValueAtTime(92 + 60 * much, now + long);
    f.type = 'bandpass';
    f.frequency.value = 640;
    f.Q.value = 5;
    g.gain.setValueAtTime(0, now);
    g.gain.linearRampToValueAtTime(0.5 * much, now + long * 0.4);
    g.gain.linearRampToValueAtTime(0, now + long);
    o.connect(f).connect(g).connect(on.destination);
    o.start(now);
    o.stop(now + long);
  }
}
