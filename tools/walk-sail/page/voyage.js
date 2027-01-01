// The crossing inside the walk: the raft that lies off the cay, the sea she is sailed on by the game's own sums (worker.js), the two places it lies between, of which the second comes in piece by piece while one sails, and whoever is aboard with one. The walk (walk-page's main.js) asks it each frame where one stands when that is not on land, and what is to be drawn besides the town. What is allowed, who has the oar and which raft is one's own is worked out by the rules (crew.js, made from Rules/).
import { clearOfFaces, follows, kept, rimmed, thumbs, walkingSide } from './screen.js';
import { Says } from './says.js';
import { fetched } from './town.js';
import { Drawn } from './draw.js';
import { Body, Eye, Solid } from './body.js';
import { believed } from './friends.js';
import { Gaze } from './gaze.js';
import { Frame, Pose, turnedTo } from './frames.js';
import { FarIsle, isleOf } from './farisle.js';
import { Water } from './water.js';
import { Raft } from './raft.js';
import { Heard } from './heard.js';
import { LongMast } from './longmast.js';
import { frameOf, furtherOf, portOf, Ways } from './ports.js';
import { boxed } from './airbox.js';
import { Arms } from './arms.js';
import { Drift, landing } from './drift.js';
import { Guest, Passing } from './guest.js';
import { Thumbs } from './thumbs.js';
import { Veil } from './veil.js';
import { Who } from './friends.js';
import { WayRound } from './wayround.js';
import { AtTheOar, atTheOars, believedAtSea, Mate, Other, Rooms, said, secondAtTheOars, Sits, Stands, steppedOn, toldNow, turnAfter } from './mates.js';
import { Ahead } from './ahead.js';
import { Along } from './along.js';
import { Cries, heardAs, Looks } from './looks.js';
import { nearest, ReadiedFrom, reefsOf, SeenFrom } from './reefs.js';
import { Morning } from './morning.js';
import { Day, dayAt, Dusk, secondsAt } from './day.js';
import { Crew$, Deck$, HerWord$, OarInHand$, Places$, Which$ } from './crew.js';

const TwoRafts = 1.2, WaitsForRaft = 12, SharesFor = 12, NearDock = 45, HerDock = 60, Told = 32, TurnsFor = 1.6, DockMinds = 0.9, Clambers = 0.7, LiesOff = 14, Roomy = 6, Crosses = 6.4, Points = 475 * 3, Between = 330, Level = 0.02, Leans = 0.38, SeaDeep = 1.25, SeatHigh = 1.02, BeamHigh = 0.98, Tells = 0.08, PullsFor = 8, TapLong = 700, TapSlips = 24, TapWaits = 1.5, CalledFor = 3, WaitsFor = 45, WaitsNear = 60, StillThere = 10, LeftBehind = 240, Mast = [0.5, 0.95], LowSail = 0.5, PointsFor = 1.8, Deep = 1.7, GoesFor = 25, DropsFor = 0.6, OwnThumb = -5, Beckons = 5, PushedOff = 14, TiesWithin = 6, AfterSleep = 1, Sleeps = 3000, Catches = 25, Slow = 0.8, Nears = 32, RopeRests = 8, FurlsWithin = 6, TendsAnew = 22, Two = 0.44, WarnedFrom = 100, PuffsFrom = 260, LooksOut = 0.02, LineLong = 14, Berth = [160, 191.2], Beach = [161.2, 183.4], NoMast = 8, FullSaid = 20, JustNow = 4, OverFor = 3, Oars = 2, FaceRound = 0.14, BackWithin = 5;
const LooksAbove = 0.46, Hull = 3.4, Under = 0.34, Plume = [8.5, 150, 0.42], Veers = 0.6, Tour = 31, DayLong = 86400, soft = (v) => (v <= 0 ? 0 : v >= 1 ? 1 : v * v * (3 - 2 * v)), flat = ([x, , z]) => ({ x, y: z }), wait = () => new Promise((r) => setTimeout(r, 0));
const dot = ([a, b], [c, d]) => a * c + b * d, around = (a) => Math.atan2(Math.sin(a), Math.cos(a));

const files = ['crossing.json', 'raft.json'], come = new Map();

function json(f) {
  if (!come.has(f)) come.set(f, fetch(f).then((r) => {
    if (!r.ok) throw new Error(`${f} did not come: ${r.status}`);
    return r.json();
  }).catch((e) => (come.delete(f), Promise.reject(e))));
  return come.get(f);
}
if (typeof document !== 'undefined') files.forEach((f) => json(f).catch(() => {}));

function posts({ dockHead, dockFrom, seaWay }) {
  const all = [], [ax, az] = seaWay, side = [az, -ax], long = Math.hypot(dockHead[0] - dockFrom[0], dockHead[1] - dockFrom[1]), put = (along, across) => all.push([dockFrom[0] + ax * along + side[0] * across, dockFrom[1] + az * along + side[1] * across, 0.16]);
  for (let a = 0; a < long - 1.3; a += 1) for (const s of [-1.1, 1.1]) put(a, s);
  for (const a of [long - 1.2, long, long + 1.2]) for (const s of [-3.4, -2.3, 2.3, 3.4]) put(a, s);
  for (let s = -3.4; s <= 3.41; s += 0.85) put(long + 1.25, s);
  return all;
}

const breathing = () => {
  let from = performance.now();
  return () => (performance.now() - from < 5 ? null : wait().then(() => (from = performance.now())));
};

async function eased(steps) {
  const breathes = breathing();
  for (;;) {
    const { done, value } = steps.next();
    if (done) return value;
    const waits = breathes();
    if (waits) await waits;
  }
}

const trims = (row) => (Math.abs(row[29] - row[17]) > 4 ? Math.sign(row[29] - row[17]) : 0);

export class Voyage {
  static room = (key) => Rooms[key];

  static async begun(page, first, share = () => {}, skips = false) {
    const v = new Voyage(page), towns = furtherOf(page.list()), [crossing, told] = await Promise.all(files.map((f) => json(f)));
    share(0.4);
    Object.assign(v, { crossing, told, frames: { 'the-cay': Frame.ofCay(crossing.cay), 'home-village': Frame.ofHome(), ...Object.fromEntries(towns.map((key) => [key, frameOf(key)])) } });
    v.ways = towns.length ? new Ways(v, towns) : null;
    if (v.ways && first.key !== 'the-cay') first.town.facts.hours = await dayAt(v.frames, first.key);
    await v.begins(first);
    v.morning = skips === true ? null : await Morning.of(v, first, !!skips);
    share(1);
    return v;
  }

  constructor(page) {
    Object.assign(this, {
      page, places: {}, toldOf: new Set(), on: null, local: [0, Level, 0], sea: null, keys: page.state.keys, thumbs: new Thumbs(!!globalThis.oarStays, (thumb, oar) => OarInHand$.Push(thumb, oar), (oar, spin, off) => OarInHand$.Trails(oar, spin, off)), heard: new Heard(), drift: new Drift(), round: new WayRound(), day: new Day(), guest: new Guest(), crew: Crew$.fresh(), places_: Places$.fresh(), turn: 0, overFor: 0, fleet: new Map(), others: new Map(), words: [], heights: new Map(), taught: new Set(), hints: [],
      me: 1 + Math.floor(Math.random() * (2 ** 31 - 2)), raft: 0, touched: false, works: false, how: Stands, sits: 0, lean: 0, leant: 0, held: 0, climb: null, stood: null, pulls: 0, pullsTill: 0, taps: new Map(), castsAt: 0, clock: 0, owes: 0, waits: true, sheeted: false, spent: 0, late: 0, sound: null, told_: -9, term: 0, arrived: false, course: 0,
    });
    this.crew.me = this.me;
    this.looks = new Looks(this);
    this.ahead = new Ahead(this);
    this.along = new Along(this);
    this.gaze = page.touch ? new Gaze(page.state, { people: () => this.whoStands(), follows }) : null;
  }

  whoStands() {
    const { minds } = this;
    return (minds?.standing ?? []).filter((o) => o.friend?.figure && (o.at ?? o.spot) && minds.head(o) && !minds.walled(o)).map((o) => ({ id: o.person.id, at: [(o.at ?? o.spot)[0], (o.at ?? o.spot)[2]], head: minds.head(o) }));
  }

  get gazesFreely() {
    return !this.on && !this.climb && !this.minds?.meets && !this.minds?.hold.has && !this.morning?.carries && !this.page.state.wakes && !this.page.state.sat;
  }

  get frame() {
    return this.frames[this.key];
  }

  get here() {
    return this.places[this.key];
  }

  get otherKey() {
    return this.key !== 'home-village' ? 'home-village' : (this.ways?.other ?? 'the-cay');
  }

  get thing() {
    return this.key !== 'home-village' ? (this.ways?.thing ?? null) : this.ways?.home?.held ? this.ways.home : this.mast;
  }

  headOf(key) {
    return portOf(key)?.head ?? this.crossing.home.dockHead;
  }

  async begins(first) {
    const { crossing } = this, home = crossing.home.dockHead, cay = crossing.told.slice(10, 12);
    this.key = this.base = first.key;
    this.worker = new Worker(new URL('worker.js', import.meta.url), { type: 'module' });
    const ready = new Promise((yes, no) => {
      this.worker.onerror = (e) => no(new Error(e.message || Says.failed));
      this.worker.onmessage = ({ data }) => (data.awake ? this.worker.postMessage({ begin: { told: crossing.told, places: [...cay, ...home], further: this.ways?.towns.map((key) => this.headOf(key)) ?? null, clock: Tour + ((Date.now() / 1000) % DayLong), leg: 0 } }) : yes(data));
    });
    const { gl } = first.drawn, data = await ready;
    this.worker.onerror = (e) => console.error(e.message);
    this.worker.onmessage = ({ data: d }) => this.answered(d);
    this.hers = new Raft(gl, this.told);
    this.arms = new Arms(gl);
    this.loose = new Arms(gl);
    this.water = new Water(gl, this.page.small);
    this.water.veil = new Veil(gl);
    this.water.bank(data.waves);
    this.water.fold = data.fold;
    this.reefs = reefsOf({ 'the-cay': cay, ...Object.fromEntries((this.ways?.towns ?? []).map((key) => [key, this.headOf(key)])) }, home);
    this.worker.postMessage({ reefs: this.reefs.flatMap((r) => r.all) });
    this.takes(first);
    if (first.key === 'the-cay' || !this.ways) this.ties(...this.frames['the-cay'].world(...Berth), 1.6, true);
    else this.lies(first.key);
    this.asks(0.0125, 0, 0, performance.now() / 1000);
  }

  lays(raft) {
    const { ways } = this, her = raft.her.map((v, i) => ((i >= HerWord$.Goes && i < HerWord$.Goes + 6) || i === HerWord$.Boom + 1 || i === HerWord$.Boom + 2 ? 0 : v));
    this.worker.postMessage({ lays: her });
    this.touches(raft.id);
    if (raft.red) ways?.red.add(raft.id);
    if (raft.white) ways?.white.add(raft.id);
    if (raft.glass) ways?.cargo.set(raft.id, { n: 1, all: raft.glass });
    this.told_ = -9;
  }

  lies(key) {
    const [x, z] = this.headOf(key), [a, b] = portOf(key) ? this.frames[key].wayOut(0, -1) : this.crossing.home.seaWay, at = [x + a * 3.4, z + b * 3.4];
    this.worker.postMessage({ leg: portOf(key) ? 1 : 0, puts: [...at, (Math.atan2(-a, -b) * 180) / Math.PI] });
    this.ties(x + a * 1.2, z + b * 1.2, 1.8, false);
  }

  takes(place) {
    place.drawn.lightens(portOf(place.key)?.lighter ?? 1);
    this.suits(place);
    const p = (this.places[place.key] = { ...this.places[place.key], ...place, frame: this.frames[place.key] });
    this.key = this.first = place.key;
    this.water.crossed();
    const { frame: f, town } = p;
    this.worker.postMessage({ ground: { key: p.key, frame: { at: f.at, side: f.side, ahead: f.ahead, middle: f.middle }, grids: town.grids.map((g) => ({ x: g.x, z: g.z, step: g.step, wide: g.wide, deep: g.deep, heights: g.heights })) } });
    if (p.key !== 'the-cay') this.stands(p);
    this.leans(p);
    this.sees();
  }

  suits({ key, town, body }) {
    const port = portOf(key);
    port?.lights?.(town);
    (body ?? this.page.body()).minds = port ? (port.minds ?? 0) : key === 'home-village' ? DockMinds : 0;
  }

  leans(p) {
    const [x, z] = this.crossing.told.slice(3, 5), c = Math.cos(Veers), s = Math.sin(Veers);
    p.drawn.smokeWay = p.frame.way(x * c - z * s, x * s + z * c);
    if (p.key === 'the-cay' && p.town.facts.column && p.town.facts.smokes.length) p.town.facts.smokes.at(-1).splice(3, 3, ...Plume);
    p.drawn.drop(p.drawn.smokes);
    p.drawn.smokes = p.drawn.smokeLaid(p.town);
  }

  bringsAfter() {
    Promise.resolve(this.page.folks()).finally(() => this.here && this.brings());
  }

  async brings(key = this.otherKey) {
    this.bringing ??= new Map();
    if (this.places[key]?.drawn) return;
    if (!this.bringing.has(key)) this.bringing.set(key, this.second(key).catch((e) => {
      console.error(e);
      this.bringing?.delete(key);
    }));
    return this.bringing.get(key);
  }

  forgets(key) {
    const p = this.places[key];
    if (!p?.drawn || key === this.key || key === this.first) return false;
    const came = this.bringing?.get(key);
    delete this.places[key];
    this.bringing?.delete(key);
    Promise.resolve(came).then(() => p.whole).then(() => p.drawn.leave());
    return true;
  }

  redLamps() {
    const { ways } = this;
    if (!ways?.red.size) return [];
    return [...(this.touched && ways.red.has(this.raft) && !this.bare ? [this.pose] : []), ...[...this.fleet].filter(([id, o]) => ways.red.has(id) && !(o.word[HerWord$.Is] & NoMast)).map(([, o]) => o.pose)];
  }

  cargos() {
    const cargo = this.ways?.cargo;
    if (!cargo?.size) return [];
    return [...(this.touched && !this.bare ? [[this.raft, this.pose]] : []), ...[...this.fleet].filter(([, o]) => !(o.word[HerWord$.Is] & NoMast)).map(([id, o]) => [id, o.pose])].map(([id, pose]) => ({ pose, all: cargo.get(id)?.all ?? [] })).filter((c) => c.all.length);
  }

  boughs() {
    const white = this.ways?.white;
    if (!white?.size) return [];
    return [...(this.touched && white.has(this.raft) ? [this.pose] : []), ...[...this.fleet].filter(([id]) => white.has(id)).map(([, o]) => o.pose)];
  }

  async second(key) {
    const first = this.here, { page } = this, place = page.list().find((p) => p.key === key), town = await fetched(key, place.parts, () => {}, page.small ? 36 : 0, place.later);
    town.hangs = place.hangs;
    await wait();
    const cay = key === 'the-cay' ? town : first.town, turn = ((this.frames[key].turn - first.frame.turn) * 180) / Math.PI, over = this.frames[key].turn - this.frames[this.base].turn, { facts } = town;
    facts.hours = Object.fromEntries(Object.entries(first.town.facts.hours).map(([k, h]) => [k, Array.isArray(h) ? h.map((o) => ({ ...o, sunFrom: o.sunFrom - turn })) : { ...h, sunFrom: h.sunFrom - turn }]));
    if (key === 'the-cay') facts.vista = null;
    else if (key === 'home-village' && first.key === 'the-cay' && cay.facts.column) {
      const [x, , z] = cay.facts.column, smoke = this.frames[key].here(...first.frame.world(x, z));
      (facts.smokes ??= []).push([smoke[0], 4.6, smoke[1], ...cay.facts.smokes.at(-1).slice(3)]);
    }
    facts.flocks ??= [];
    town.box = await boxed(town, page.small);
    const drawn = new Drawn(page.canvas, page.small, first.drawn), solid = new Solid(town);
    await wait();
    drawn.lightens(portOf(key)?.lighter ?? 1);
    drawn.take(town, key);
    town.box = null;
    drawn.sunWas = null;
    first.drawn.sunWas = first.drawn.nearWas = null;
    await wait();
    const p = { key, place, town, drawn, solid, body: new Body(solid, town.facts.water), skyTurn: [Math.cos(over) - 1, Math.sin(over)] };
    this.suits(p);
    this.places[key] = p;
    p.frame = this.frames[key];
    this.leans(p);
    const { frame: f } = p;
    this.worker.postMessage({ ground: { key, frame: { at: f.at, side: f.side, ahead: f.ahead, middle: f.middle }, grids: town.grids.map((g) => ({ x: g.x, z: g.z, step: g.step, wide: g.wide, deep: g.deep, heights: g.heights })) } });
    if (key !== 'the-cay') await this.stands(p);
    await this.sees();
    p.whole = Promise.all([page.peoples(p).then((came) => p.life ?? Object.assign(p, came)), town.follows?.().then((bytes) => bytes && drawn.comes(bytes)), drawn.paintedFrom(key)].map((x) => Promise.resolve(x).catch((e) => console.error(e))));
  }

  async sees() {
    const cay = this.places['the-cay'], home = this.places['home-village'], towns = (this.ways?.towns ?? []).map((key) => this.places[key]);
    for (const p of towns) {
      if (!p?.drawn || !home || p.farOf === home.town) continue;
      p.farOf = home.town;
      p.far = new FarIsle(p.drawn.gl, await eased(isleOf(home.town, this.frames['home-village'], p.frame, this.page.small ? 8 : 5)));
      await wait();
    }
    if (!cay || !home) return;
    const { gl } = cay.drawn, step = this.page.small ? 8 : 5, [a, b] = [this.frames['the-cay'], this.frames['home-village']];
    if (!cay.far || cay.farOf !== home.town) {
      cay.farOf = home.town;
      const far = new FarIsle(gl, await eased(isleOf(home.town, b, a, step)));
      await wait();
      cay.far = far;
    }
    if (!home.far || home.farOf !== cay.town) {
      home.farOf = cay.town;
      home.far = new FarIsle(gl, await eased(isleOf(cay.town, a, b, 2)));
    }
  }

  async stands(p) {
    const port = portOf(p.key), { solid, drawn, town, frame } = p, dock = this.crossing.home, all = port ? port.posts().map(([x, z, r]) => [...frame.world(x, z), r]) : posts(dock), [mx, mz] = frame.here(...this.headOf(p.key)), wide = port?.harbour ?? 26;
    if (!port) {
      this.mast ??= new LongMast(this, p);
      this.mast.place = p;
    }
    const breathes = breathing();
    for (const c of solid.near(mx, mz, wide)) {
      for (const _ of drawn.nearing(c, solid)) await breathes();
    }
    for (let x = mx - wide; x <= mx + wide; x += 0.6) {
      for (let z = mz - wide; z <= mz + wide; z += 0.6) if (town.heightAt(x, z) <= 0.15 && solid.over(x, z, -0.25, 0.75) !== -Infinity) all.push([...frame.world(x, z), 0.3]);
      await breathes();
    }
    this.standing ??= new Set();
    if (this.standing.has(p.key)) return;
    this.standing.add(p.key);
    this.posts = [...(this.posts ?? []), ...all];
    this.worker.postMessage({ posts: all });
  }

  ties(x, z, slack, byTheStern) {
    this.worker.postMessage({ ties: [x, z, slack, byTheStern] });
  }

  says(html, seconds = 7, once = null) {
    if (!this.morning?.quiet) this.tells_(html, seconds, once);
  }

  tells_(html, seconds = 7, once = null) {
    if (once && this.taught.has(once)) return;
    if (once) this.taught.add(once);
    this.page.hint((html = thumbs(html)), seconds);
    this.saying = { html, on: this.on, works: this.works, until: this.clock + seconds, shown: document.getElementById('hint')?.innerHTML };
  }

  rings(clip, at, loud, other) {
    if (!globalThis.townSound?.rings?.(clip, at, loud)) this.morning?.noise(other);
  }

  unsays() {
    const { saying: s } = this;
    if (!s || (s.on === this.on && s.works === this.works && this.clock < s.until)) return;
    this.saying = null;
    if (this.clock < s.until && document.getElementById('hint')?.innerHTML === s.shown) this.page.hint(s.html, 0);
  }

  answered(d) {
    this.spare = this.row;
    Object.assign(this, { row: d.said, spent: d.spent, tied: d.tied, late: d.late, time: d.time, wrong: d.wrong, scrapes: d.scrapes, drawn: d.drawn, puffed: d.puffed, puffs: d.puffs, trip: d.trip, heardWords: d.heard, leapt: d.leapt, waits: false });
    if (d.word) [this.word, this.wordAt] = [d.word, performance.now() / 1000];
    if (d.waves) this.water.bank(d.waves);
    if (d.heights) d.heights.forEach((h, i) => this.heights.set(this.asked[i], h));
  }

  poseOf(id) {
    return id === this.raft ? this.pose : (this.fleet.get(id)?.pose ?? null);
  }

  helmOf(id) {
    return ((id === this.raft ? this.row[16] : (this.fleet.get(id)?.helm ?? 0)) * Math.PI) / 180;
  }

  sheetOf(id) {
    return id === this.raft ? this.row[17] : (this.fleet.get(id)?.word[HerWord$.Sheet] ?? 0) / 10;
  }

  handsOf(me, id) {
    if (this.steersman && id === this.raft) return { oar: this.steersman === me, sheet: this.steersman === me };
    if (id === this.raft) return { oar: this.crew.oar === me, sheet: this.crew.sheet === me };
    const worked = [...this.page.together.friends.values()].filter((f) => f.said?.raft === id && f.said.works), captain = worked.find((f) => f.said.her) ?? worked[0], other = worked.find((f) => f !== captain);
    return { oar: captain?.said.me === me, sheet: (other ?? captain)?.said.me === me };
  }

  heightFor(who, x, z) {
    this.wanted ??= new Map();
    this.wanted.set(who, [x, z]);
    return this.heights.get(who) ?? 0;
  }

  swimmer(id) {
    if (id === this.me) return this.on === 'sea' ? this.feet() : null;
    for (const f of this.page.together.friends.values()) if (f.said?.me === id && f.said.on === 'sea' && f.at) return f.at;
    return null;
  }

  get seated() {
    return this.how === AtTheOar;
  }

  get low() {
    if (this.on === 'sea') return Eye + 0.04 * Math.sin(this.clock * 2.1);
    return this.how === AtTheOar ? SeatHigh : this.how === Sits ? BeamHigh : Eye;
  }

  before(dt, now) {
    this.real = Math.max(dt, Math.min(0.2, (now - (this.began ?? now)) / 1000));
    this.strode = dt;
    if (now - (this.began ?? now) > Sleeps) this.wokeAt = this.clock;
    this.began = now;
    this.clock += this.real;
    if (!this.row || !this.here) return;
    if (this.on !== 'sea') this.rope = null;
    const { row, page: { state } } = this;
    if (this.on) this.chosen();
    if (this.pose && this.hasCalled()) this.givesHand();
    this.pose = new Pose(row.subarray(0, 3), row.subarray(3, 7), this.frame);
    if (this.on === 'raft') {
      if (this.yawWas != null && !this.morning?.rowsFree) state.yaw += around(this.pose.yaw - this.yawWas);
      this.yawWas = this.pose.yaw;
    } else this.yawWas = null;
    this.steadies(dt);
    this.fleets(dt);
    this.counts();
    if (this.seeks) this.finds();
    this.waitsForThem();
    this.unsays();
    this.drifts(this.real);
    this.keepsPlace();
    if (!this.works) this.gaze?.step(this.real, { at: this.on ? this.feet() : this.page.body().at, eye: this.here.drawn?.basis?.eye, free: this.gazesFreely });
    this.goes_();
    this.floats();
    this.goesOnWithTheDay();
    this.morning?.step(this.real);
    this.ways?.step(this.real);
    if (this.thing !== this.ways?.home) this.thing?.step(this.real);
    this.minds?.step(this.real);
    this.offersLand();
    this.along.step(this.real);
    this.overReefs();
    this.underGusts();
    this.oarIsFree();
    this.sailGoes();
    this.looks.step();
    this.ahead.step(!!this.thumbs.oar || ['KeyA', 'KeyD'].some((k) => this.keys.has(k)));
  }

  goesOnWithTheDay() {
    const { state } = this.page;
    if (!state.walking) return;
    this.day.step(this.real);
    if (this.ownsTheHour && !this.morning?.light) state.t = state.want = this.day.at;
  }

  get ownsTheHour() {
    return this.morning && !this.morning.after ? this.morning.light : !!this.ways && !this.page.state.hourTurn;
  }

  get untilDusk() {
    return Dusk - this.day.gone;
  }

  sitsOut(seconds) {
    this.day.gone += seconds;
  }

  hearsTheHour(t) {
    if (![...this.others.values()].some(({ said: s }) => s.day)) this.day.hears(secondsAt(t));
  }

  chosen() {
    const { dockHead } = this.crossing.home, [x, z] = this.on === 'sea' ? this.sea : [this.row[0], this.row[2]], far = Math.hypot(x - dockHead[0], z - dockHead[1]), to = far < Between - (this.key === 'home-village' ? 0 : 15) ? 'home-village' : (this.ways?.toward([x, z]) ?? 'the-cay');
    if (to === this.key || !this.places[to]?.drawn) return;
    const { state } = this.page, was = this.frame, now = this.frames[to];
    state.yaw = turnedTo(state.yaw, was, now);
    this.thumbs.turns((yaw) => turnedTo(yaw, was, now));
    this.yawWas = null;
    if (this.stood) this.stood = null;
    this.key = to;
    const p = this.places[to];
    p.drawn.sunWas = p.drawn.nearWas = p.drawn.ringWas = null;
    this.water.crossed();
    this.page.settles(p);
  }

  reads(p) {
    const s = believedAtSea(p);
    if (!s) return p?.me === undefined ? believed(p, this.page.together.within) : null;
    if (s.on) return s;
    if (s.place && s.place !== this.key) return { hidden: true, ...s };
    const b = believed(p, this.page.together.within);
    return b ? Object.assign(b, { place: s.place, me: s.me, raft: s.raft, term: s.term, her: s.her, dawn: s.dawn, day: s.day, mast: s.mast, lamp: s.lamp, fire: s.fire, salt: s.salt, red: s.red, folk: s.folk, glass: s.glass, bears: s.bears, white: s.white, knees: s.knees, points: s.points, there: s.there, cry: s.cry, sees: s.sees, pulls: 0, on: null, frame: 'land' }) : null;
  }

  get site() {
    return globalThis.walkSite?.isCommon ? globalThis.walkSite : null;
  }

  joins(raft = 0) {
    this.wantsRaft = raft;
    return new Promise((found) => (this.seeks = found));
  }

  finds() {
    const now = performance.now() / 1000, sailed = [...this.others.values()].filter((o) => o.said.her && now - o.at < 3), { site } = this;
    if (site && sailed.length && !site.roomyIn([...this.others.values()], this.wantsRaft, Places$.Carries)) return this.seeks(null), void (this.seeks = null);
    const { said: s } = (site ? site.roomyIn([...this.others.values()].filter((o) => now - o.at < 3), this.wantsRaft, Places$.Carries) : null) ?? sailed.find((o) => [...this.others.values()].some((p) => p.said.on && p.said.raft === o.said.raft)) ?? {};
    if (!s) return;
    if (!this.touched || this.raft !== s.raft) {
      this.touches(s.raft);
      this.words.push(s.her);
      this.fleet.delete(s.raft);
      this.bringsAfter();
    }
    const { row, pose } = this, x = s.her[HerWord$.At] / 1000, z = s.her[HerWord$.At + 2] / 1000;
    if (Math.hypot(x - row[0], z - row[2]) > 5) return;
    if (this.isFull) this.trails();
    else {
      const { x: a, y: b } = this.aboard.Free();
      this.boards(null, [a, Level, b]);
    }
    Object.assign(this, { climb: null, yawWas: null });
    this.page.state.yaw = pose.yaw;
    this.seeks(this.on);
    this.seeks = null;
  }

  trails() {
    const { row, pose } = this, [a, , b] = pose.out([0.3, 0, -Deck$.HalfLong - 3]);
    this.letsGo();
    Object.assign(this, { on: 'sea', sea: this.frame.world(a, b), goes: [row[7], row[9]], climb: null, goesTo: null, leant: 0, held: 0, told_: -9, towed: this.clock + 4 });
    this.crowded(true);
  }

  crowded(asked = false) {
    if (!asked && this.clock < (this.fullSaid ?? -1)) return;
    this.fullSaid = this.clock + FullSaid;
    this.page.hint(Says.sails[this.on === 'sea' ? 'fullInWater' : 'full'](Places$.Carries), 6);
  }

  get aboard() {
    const { places_: all } = this;
    all.Clears();
    for (const { said: s } of this.mates()) all.Has(s.me, s.turn ?? 0, s.at[0], s.at[2], s.how === AtTheOar);
    if (this.on === 'raft') all.Has(this.me, this.turn, this.local[0], this.local[2], this.how === AtTheOar);
    all.oarWorked = this.touched && !!(this.steersman || this.crew.oar);
    return all;
  }

  get isFull() {
    return this.aboard.Full;
  }

  keepsPlace() {
    if (this.on !== 'raft' || this.aboard.Keeps(this.me, this.turn)) return void (this.overFor = 0);
    this.overFor += this.real;
    if (this.clock - this.boarded < JustNow || this.overFor > OverFor) this.losesPlace();
  }

  losesPlace() {
    const { cameFrom: c, pose } = this, at = pose.out(this.local);
    this.overFor = 0;
    if (!c?.at || c.key !== this.key || Math.hypot(c.at[0] - at[0], c.at[2] - at[2]) >= BackWithin) return this.trails();
    this.here.body.set(...c.at);
    this.leaves(at);
    this.crowded(true);
  }

  get bare() {
    const { crew } = this, her = crew.captain === this.me ? this.word : [...this.others.values()].find((o) => o.said.her && o.said.me === crew.captain && o.said.raft === this.raft)?.said.her;
    return this.touched && !!her && (her[HerWord$.Is] & NoMast) > 0;
  }

  get sailDown() {
    return !!this.row && this.row[22] < LowSail && !this.bare;
  }

  hauls(down) {
    if (!this.touched || this.crew.captain === this.me) this.worker.postMessage({ furls: down });
    else {
      this.asksFurl = [(this.asksFurl?.[0] ?? 0) + 1, down ? 1 : 0];
      this.told_ = -9;
    }
    this.morning?.noise('hauls');
  }

  toTheMast() {
    if (this.on !== 'raft' || this.climb || this.bare || this.goesTo) return false;
    this.letsGo();
    Object.assign(this, { how: Stands, goesTo: { at: { x: this.local[0] < 0 ? -Mast[0] : Mast[0], y: Mast[1] }, down: !this.sailDown } });
    return true;
  }

  steps_(dt) {
    const { goesTo: g, pose, page: { state } } = this, to = Deck$.Kept(Deck$.StepsTo(flat(this.local), g.at, dt)), eases = 1 - Math.exp(-dt * 5);
    this.local = [to.x, Level, to.y];
    state.yaw += around(pose.yaw - state.yaw) * eases;
    state.pitch += ((g.pitch ?? 0.12) - state.pitch) * eases;
    g.for = (g.for ?? 0) + dt;
    if (Math.hypot(to.x - g.at.x, to.y - g.at.y) > 0.2 && g.for < 1.6) return;
    this.goesTo = null;
    if (g.then) return void g.then();
    this.hauledAt = this.clock;
    this.hauls(g.down);
    this.sailsAt = g.down ? 0 : this.clock + 1;
  }

  leftBehind() {
    return this.tied || this.on !== 'raft' || !this.pose ? null : (this.present().filter((f) => (f.said.on === 'sea' || (!f.said.on && !f.said.stays && this.key === 'the-cay')) && Math.hypot(f.at[0] - this.pose.at[0], f.at[2] - this.pose.at[2]) < LeftBehind)[0] ?? null);
  }

  turnsBack(f) {
    const { state } = this.page;
    this.stops();
    if (!this.sailDown) this.hauls(true);
    this.morning.rowsBack();
    Object.assign(state, { yaw: Math.atan2(f.at[0] - this.pose.at[0], f.at[2] - this.pose.at[2]), pitch: -0.05, stick: null });
    state.waves++;
    return true;
  }

  get dockFar() {
    const { dockHead: [x, z] } = this.crossing.home;
    return Math.hypot(this.row[0] - x, this.row[2] - z);
  }

  drifts(dt) {
    const { drift, row, me } = this;
    if (!this.touched || !this.morning) return;
    if (this.crew.captain === me && this.sailed) drift.lays(this.dockFar, [row[0], row[2]], [row[7], row[9]], () => true);
    drift.step(dt, me, (id) => this.mates().some((o) => o.said.me === id));
    if (drift.of(me) && (this.minds ? this.on === 'sea' : this.on !== 'raft')) drift.lets(me, 0.3, 0.6);
    if (drift.fresh) Object.assign(drift, { fresh: false }), (this.told_ = -9);
    if (drift.splashed) Object.assign(drift, { splashed: false }), this.morning.noise('dips');
  }

  holdsLoose(me) {
    return !!this.drift.of(me);
  }

  looseNear() {
    return this.on !== 'raft' || this.works || this.climb || this.goesTo || this.holdsLoose(this.me) ? null : this.drift.near([this.row[0], this.row[2]]);
  }

  loosePlace(o) {
    return this.drift.whereIs(o, {
      sea: (k, x, z) => {
        const [a, b] = this.frame.here(x, z);
        return [a, this.heightFor(`drift ${k}`, x, z) + 0.02, b];
      },
      deck: (x, z) => this.pose.out([x, 0.2, z]),
      hand: (id) => (id === this.me ? this.ownHand : [...this.page.together.friends.values()].find((f) => f.said?.me === id)?.figure.reached) ?? this.pose.out([0, 1, 0]),
    });
  }

  ropesIn() {
    const o = this.looseNear();
    if (!o) return false;
    this.drift.ropes(o, this.me);
    this.morning.noise('hauls');
    return true;
  }

  throws(x, y) {
    const { way } = this.morning.ray([x, y]), { eye } = this.here.drawn.basis, friend = this.mates().find(({ said: s }) => {
      const f = [...this.page.together.friends.values()].find((o) => o.said?.me === s.me), to = f?.at && [f.at[0] - eye[0], f.at[1] + 1 - eye[1], f.at[2] - eye[2]], l = to && Math.hypot(...to);
      return to && !s.works && !this.holdsLoose(s.me) && to.reduce((sum, v, k) => sum + (v / l) * way[k], 0) > 0.93;
    }), { at } = landing(eye, [way[0], Math.min(0.75, way[1] + 0.12), way[2]], 0), [a, b] = this.frame.world(...at);
    this.drift.throws(this.me, a, b, friend?.said.me ?? 0);
    this.morning.noise('takes');
    return true;
  }

  rayAt([x, y]) {
    const { eye, f, r, u } = this.here.drawn.basis, t = Math.tan((this.fov * Math.PI) / 360), a = ((x / innerWidth) * 2 - 1) * t * (innerWidth / innerHeight), b = (1 - (y / innerHeight) * 2) * t, v = [0, 1, 2].map((k) => f[k] + r[k] * a + u[k] * b), l = Math.hypot(...v);
    return { eye, way: v.map((k) => k / l) };
  }

  pointsTo(x, y) {
    if (!this.pose || !this.here?.drawn?.basis) return false;
    const { eye, way } = this.rayAt([x, y]);
    return this.points(this.looks.spot(eye, way), Math.atan2(way[0], way[2]), Math.asin(way[1]));
  }

  pointsAlong(yaw, up = 0) {
    const eye = this.here?.drawn?.basis?.eye;
    if (!eye) return false;
    return this.points(this.looks.spot(eye, [Math.sin(yaw) * Math.cos(up), Math.sin(up), Math.cos(yaw) * Math.cos(up)]), yaw, up);
  }

  points(at, yaw, up, cry = null) {
    const n = (this.pointed?.n ?? 0) + 1, [x, z] = this.frame.world(at[0], at[2]), hand = this.minds?.hand;
    this.pointed = { n, at: this.clock, yaw, up, there: [n, ...[x, at[1], z].map((v) => Math.round(v * 100))], cry: [n, cry ?? this.criesFor(at)] };
    this.told_ = -9;
    this.looks.own(at, n);
    this.ways?.points(yaw);
    this.looks.calls(1);
    if (hand?.comes && hand.friend?.at) hand.looksAlong(Math.atan2(at[0] - hand.friend.at[0], at[2] - hand.friend.at[2]), 3);
    return true;
  }

  criesFor([x, , z]) {
    if (this.on === 'sea' || (!this.on && this.page.body().swims)) return Cries.Help;
    const rests = this.on === 'raft' && (this.morning?.mastless || this.bare) && !this.works && !this.morning?.rows && this.mates().some(({ said: s }) => !s.own && !s.rows);
    return rests && Math.hypot(x - this.pose.at[0], z - this.pose.at[2]) < Hull ? Cries.Row : Cries.None;
  }

  hearsOf({ said: s, at }) {
    const own = this.on ? this.feet() : this.page.body().at, there = at ?? s.at, sails = this.on === 'raft' && s.on === 'raft' && s.raft === this.raft;
    return heardAs(s, { sails, common: !!this.site, far: there ? Math.hypot(there[0] - own[0], there[2] - own[2]) : Infinity });
  }

  asksToRow() {
    const yaw = this.pose.yaw, at = this.pose.out([0, 0.4, -0.4]);
    this.tells_(Says.sails.askedToRow, 3);
    return this.points(at, yaw, 0, Cries.Row);
  }

  get askedToRow() {
    return this.present().some((f) => f.said.raft === this.raft && f.said.cry?.[1] === Cries.Row && f.said.cry[0] === f.said.there?.[0] && [...this.looks.all.values()].some((m) => m.mate === f));
  }

  underGusts() {
    const { water, puffs = [], on } = this, near = puffs.filter(([x, z]) => Math.hypot(x - this.row[0], z - this.row[2]) < PuffsFrom);
    if (on === 'raft' && !this.tied) water.readiesPuffs();
    water.puffs = near.length ? near : null;
    if (on !== 'raft') return;
    const ahead = near.find(([x, z, round, much]) => much > 0.6 && Math.hypot(x - this.row[0], z - this.row[2]) < 90 && dot([x - this.row[0], z - this.row[2]], [this.row[7], this.row[9]]) > 0.8 * Math.hypot(x - this.row[0], z - this.row[2]) * Math.hypot(this.row[7], this.row[9]));
    if (ahead && this.along.place && this.taught.has('the bow') && !this.morning?.warned) this.tells_(Says.sails.gustAhead(this.page.touch), 8, 'a gust');
    if (this.puffed > 0.5 && !this.inGust) this.tells_(Says.sails.gust, 3, `gust ${Math.floor(this.clock / 60)}`);
    this.inGust = this.puffed > (this.inGust ? 0.2 : 0.5);
  }

  overReefs() {
    if (!this.reefs || !this.row) return;
    const near = nearest(this.reefs, [this.row[0], this.row[2]]);
    if (near.far < ReadiedFrom) this.water.readiesReef();
    this.water.reef = near.far < SeenFrom ? near.r.all : null;
    if (near.far < WarnedFrom && this.on === 'raft' && !this.morning?.warned && dot([near.r.at[0] - this.row[0], near.r.at[1] - this.row[2]], [this.row[7], this.row[9]]) > 0) {
      if (!this.mates().some(({ said: s }) => !s.own)) this.tells_(Says.sails.reef, 7, near.r.key);
      else if (this.along.place) this.tells_(Says.sails.reefShow(this.page.touch), 8, near.r.key);
    }
    if (!this.scrapes || this.on !== 'raft') return void (this.scraped = this.scrapes ? this.scraped : null);
    if (this.clock < (this.scraped ?? -1)) return;
    if (this.scraped === null || this.scraped === undefined) this.tells_(Says.sails.scrapes, 6);
    this.scraped = this.clock + 1.3;
    this.morning?.noise('falls');
  }

  looksWith(mate) {
    if (!this.hearsOf(mate)) return;
    const { there: t, points: p } = mate.said, at = t ? [...this.frame.here(t[1] / 100, t[3] / 100), t[2] / 100] : null, yaw = p[1] / 1000 + (mate.said.on === 'raft' ? (this.poseOf(mate.said.raft)?.yaw ?? 0) : 0), up = p[2] / 1000, from = mate.at ?? mate.said.at;
    if (at) return this.looks.hears(mate, [at[0], at[2], at[1]]);
    if (!mate.at) return;
    this.looks.hears(mate, this.looks.spot([from[0], from[1] + 1.5, from[2]], [Math.sin(yaw) * Math.cos(up), Math.sin(up), Math.cos(yaw) * Math.cos(up)]));
  }

  get rowedBy() {
    return this.rowers.find((s) => s.rows)?.rows ?? null;
  }

  offTheFaces(at) {
    const eye = this.here?.drawn?.basis?.eye, tall = innerHeight / 2 / Math.tan((this.fov * Math.PI) / 360);
    return !at || !eye ? at : clearOfFaces(at, this.present().filter((f) => f.figure?.head).map(({ figure: { head } }) => {
      const [x, y] = this.shownAt(head);
      return { x, y, r: (FaceRound / Math.max(0.2, Math.hypot(...head.map((a, k) => a - eye[k])))) * tall };
    }));
  }

  get rowers() {
    return atTheOars(this.mates().map(({ said: s }) => s));
  }

  get oarsTaken() {
    return this.rowers.length >= Oars;
  }

  fleets(dt) {
    const now = performance.now() / 1000, heard = new Map();
    toldNow(this.toldOf, [...this.others.values()]);
    for (const { said: s, at } of this.others.values()) {
      if (!s.her || now - at > 6 || (s.raft === this.raft && this.touched)) continue;
      const known = heard.get(s.raft);
      if (!known || s.term > known.s.term || (s.term === known.s.term && s.me < known.s.me)) heard.set(s.raft, { s, at });
    }
    for (const id of this.fleet.keys()) if (!heard.has(id)) this.fleet.delete(id);
    for (const [id, { s, at }] of heard) {
      let o = this.fleet.get(id);
      if (!o) this.fleet.set(id, (o = new Other(this.hers)));
      o.hears(s.her, at);
      o.step(now, dt, this.heightFor(o, s.her[HerWord$.At] / 1000, s.her[HerWord$.At + 2] / 1000));
      o.pose = new Pose(o.at, o.turn, this.frame);
    }
    if (!this.seeks && !this.comesBack) this.which(now);
  }

  which(now) {
    const { row, crossing } = this, at = this.on === 'sea' ? this.sea : this.on ? null : this.frame.world(this.page.body().at[0], this.page.body().at[2]), far = (x, z) => (at ? Math.hypot(x - at[0], z - at[1]) : 0);
    let near = null, nearest = 1e9;
    for (const [id, o] of this.fleet) if (far(o.at[0], o.at[2]) < nearest) [near, nearest] = [id, far(o.at[0], o.at[2])];
    const to = Which$.Of(!!this.on, this.touched, far(row[0], row[2]), near === null ? 1e9 : nearest);
    if (to === Which$.Joins && this.site && this.morning?.quiet && !this.morning.whole) return;
    this.waitsAt = this.site && !this.on && this.lacksRaft(at) ? (this.waitsAt ?? now) : null;
    if (this.waitsAt !== null && now - this.waitsAt > WaitsForRaft) {
      this.waitsAt = null;
      this.letsGoOfHer();
      this.lies(this.key);
      this.page.hint(Says.sails.anotherRaft, 5);
    }
    if (to === Which$.Joins) {
      this.goesWith(near);
      this.brings();
    } else if (to === Which$.Fresh && this.key === 'the-cay' && (!this.looksAt(this.frame.world(...Berth)) || (this.alone = (this.alone ?? 0) + 1) > 1500)) {
      this.alone = 0;
      this.letsGoOfHer();
      this.worker.postMessage({ puts: crossing.told.slice(10, 13) });
      this.ties(...this.frames['the-cay'].world(...Berth), 1.6, true);
    }
    if (!this.touched) return;
    let twice = false;
    for (const { said: s, at: when } of this.others.values()) {
      if (s.raft !== this.raft || !s.her || now - when > 3 || !this.on || this.crew.captain !== this.me || s.me > this.me || (this.wereAboard?.has(s.me) && s.term !== this.crew.term)) continue;
      if (Which$.Another(Math.hypot(s.her[HerWord$.At] / 1000 - row[0], s.her[HerWord$.At + 2] / 1000 - row[2]))) twice = true;
    }
    this.twiceAt = twice ? (this.twiceAt ?? now) : null;
    if (twice && now - this.twiceAt > TwoRafts) this.numbered(this.free());
  }

  letsGoOfHer() {
    Object.assign(this, { touched: false, raft: 0, crew: Crew$.fresh(), sheeted: false });
    this.crew.me = this.me;
  }

  lacksRaft(at) {
    if (!at || !(portOf(this.key) || this.key === 'home-village')) return false;
    const [x, z] = this.headOf(this.key), near = (a, b, far) => Math.hypot(a - x, b - z) < far;
    return near(at[0], at[1], NearDock) && !near(this.row[0], this.row[2], HerDock) && ![...this.fleet.values()].some((o) => near(o.at[0], o.at[2], HerDock));
  }

  tookOver({ me, term }) {
    return !!this.wereAboard?.has(me) && term > this.crew.term;
  }

  numbered(id) {
    this.ways?.renames(this.raft, id);
    this.raft = id;
  }

  looksAt([x, z]) {
    const [a, b] = this.frame.here(x, z), { state } = this.page, { at } = this.page.body();
    return Math.abs(around(Math.atan2(a - at[0], b - at[2]) - state.yaw)) < 1;
  }

  goesWith(id) {
    const o = this.fleet.get(id);
    this.touches(id);
    if (o) this.words.push(o.word);
    this.fleet.delete(id);
  }

  free() {
    const taken = new Set([...[...this.others.values()].map((o) => o.said.raft), ...(this.keptRafts ?? [])]);
    let id = 1;
    while (taken.has(id)) id++;
    return id;
  }

  touches(id = this.free()) {
    if (this.touched && this.raft === id) return;
    this.wereAboard?.clear();
    this.raft = id;
    this.touched = true;
    this.crew = Crew$.fresh();
    this.crew.me = this.me;
  }

  counts() {
    if (!this.touched) return;
    const now = performance.now() / 1000, { crew } = this;
    this.wakes(now);
    crew.Counts();
    crew.Person(this.me, (this.on === 'raft' && !this.climb?.off) || !!this.helper, this.works || !!this.helper, crew.captain === this.me, crew.term, 0);
    for (const { said: s, at } of this.others.values()) if (s.raft === this.raft) crew.Person(s.me, s.on === 'raft', s.works && !s.helps, !!s.her, s.term, now - at), this.sawAboard(s);
    const was = crew.captain, had = [crew.oar, crew.sheet];
    if (crew.Decides()) this.changes(was);
    if (this.works && this.on === 'raft' && (had[0] !== crew.oar || had[1] !== crew.sheet)) this.told_ = -9;
    this.tiesAfterThem();
  }

  wakes(now) {
    if (this.takesAgainAt && this.clock > this.takesAgainAt) {
      if (this.on === 'raft' && !this.works && !this.climb && this.crew.Hands() < 2 && this.isWithTheCaptain()) this.uses(true);
      if (this.works || this.crew.Hands() > 1 || this.clock > this.takesAgainAt + Catches) this.takesAgainAt = 0;
    }
    if (this.wokeAt === undefined || !this.works || this.on !== 'raft' || this.crew.captain !== this.me) return;
    if (this.clock > this.wokeAt + AfterSleep * 4) return void (this.wokeAt = undefined);
    const over = [...this.others.values()].find(({ said: s, at }) => s.raft === this.raft && s.her && now - at < Crew$.Quiet && this.tookOver(s));
    if (!over) return;
    this.stops();
    this.worker.postMessage({ lays: over.said.her });
    if (!this.site) this.takesAgainAt = this.clock + AfterSleep;
  }

  isWithTheCaptain() {
    const { row, crew } = this;
    if (crew.captain === this.me) return true;
    const said = [...this.others.values()].find(({ said: s }) => s.me === crew.captain && s.raft === this.raft && s.her)?.said;
    return !!said && Math.hypot(said.her[HerWord$.At] / 1000 - row[0], said.her[HerWord$.At + 2] / 1000 - row[2]) < 5;
  }

  sawAboard({ me, on }) {
    const aboard = (this.wereAboard ??= new Set());
    if (on === 'raft') aboard.add(me);
    else if (aboard.delete(me) && !on) this.steppedOffAt = this.clock;
  }

  tiesAfterThem() {
    const { crew, key, row } = this;
    if (this.steppedOffAt === undefined || !row) return;
    if (this.tied || crew.Hands() || this.rowing || key === 'the-cay' || this.clock > this.steppedOffAt + TiesWithin) return void (this.steppedOffAt = undefined);
    if (crew.captain !== this.me || (Math.hypot(row[7], row[9]) >= Slow && !(this.posts ?? []).some(([x, z]) => Math.hypot(x - row[0], z - row[2]) < LineLong))) return;
    this.moors();
    this.steppedOffAt = undefined;
  }

  changes(was) {
    const { crew } = this;
    if (crew.captain === this.me && was && crew.oar === this.me) this.tells_(Says.sails.hasOar(this.page.touch), 6);
    this.told_ = -9;
  }

  get helper() {
    const hand = this.minds?.hand;
    return this.touched && hand?.mine && hand.on && hand.hasHer ? hand : null;
  }

  get steersman() {
    const hand = this.minds?.hand;
    return this.touched && hand?.on && hand.steers && hand.raft === this.raft ? hand.me : 0;
  }

  get mine() {
    const c = this.crew;
    return { oar: this.works && c.oar === this.me, sheet: this.works && c.sheet === this.me };
  }

  mates() {
    return [...this.others.values()].filter(({ said: s, at }) => s.raft === this.raft && this.touched && s.on === 'raft' && performance.now() / 1000 - at < Crew$.Quiet);
  }

  moves(_, vx, vz, jumped, body, high) {
    const dt = this.real;
    if (!this.pose || !this.here) return false;
    if (!this.on) return this.steps(vx, vz, body, high);
    if (this.climb) {
      this.climb.u += dt / 0.75;
      if (this.climb.u >= 1) this.climb = null;
      return true;
    }
    if (this.on === 'sea') this.swims(dt, vx, vz);
    else this.walks(dt, vx, vz);
    return true;
  }

  get walksAshore() {
    return !this.goesFor && !this.ownWay && (this.thing?.walking > 0 || (!!this.minds?.goesTo && !this.minds.goesTo.path));
  }

  steps(vx, vz, body, high) {
    if ((this.morning && !this.morning.whole) || this.walksAshore) return false;
    const local = this.pose.in(body.at), way = this.pose.in([body.at[0] + vx, body.at[1], body.at[2] + vz]);
    if (Math.abs(local[0]) > 4 || Math.abs(local[2]) > 5 || !this.reaches(flat(local), { x: way[0] - local[0], y: way[2] - local[2] }, Level - local[1], body)) return false;
    if (this.isFull) return this.crowded(), false;
    this.boards([body.at[0], high, body.at[2]], local);
    this.says(Says.sails.toOar(this.page.touch), 9, 'aboard');
    return true;
  }

  fair(key) {
    const { row, crossing } = this, to = key === 'the-cay' ? crossing.told.slice(10, 12) : crossing.home.dockHead, dx = to[0] - row[0], dz = to[1] - row[2];
    return row[10] * dx + row[12] * dz > 0.5 * Math.hypot(row[10], row[12]) * Math.hypot(dx, dz);
  }

  reaches(at, by, up, body) {
    return Deck$.Boards(at, by, up) || (this.tied && body.stands && Deck$.StepsAcross(at, by, up));
  }

  keepsOff(body) {
    if (this.on || !this.pose || !body.stands || (this.morning && !this.morning.whole)) return;
    for (const pose of [this.pose, ...(this.mast && this.key === 'home-village' ? [this.mast.raft().pose] : []), ...[...this.fleet.values()].map((o) => o.pose)]) {
      const [x, y, z] = pose.in(body.at), wide = Deck$.HalfWide + 0.18, long = Deck$.HalfLong + 0.18;
      if (Math.abs(x) >= wide || Math.abs(z) >= long || y > 0.3 || y < -1.5) continue;
      const to = pose.out(wide - Math.abs(x) < long - Math.abs(z) ? [(Math.sign(x) || 1) * wide, y, z] : [x, y, (Math.sign(z) || 1) * long]), dx = to[0] - body.at[0], dz = to[2] - body.at[2], most = Math.min(1, 0.06 / Math.hypot(dx, dz));
      body.move(dx * most, dz * most);
    }
  }

  boards(from, local) {
    const on = Deck$.BoardsAt(flat(local)), { on: was } = this, now = performance.now() / 1000, others = [...this.others.values()];
    if (!this.touched) this.touches(steppedOn(others.filter(({ at }) => now - at < Crew$.Quiet), this.key, this.toldOf) || undefined);
    Object.assign(this, { on: 'raft', turn: turnAfter(others, this.raft), overFor: 0, cameFrom: from && { key: this.key, at: was ? null : [...from] }, boarded: this.clock, sailedIn: false, climb: from && { from, u: 0 }, local: [on.x, Level, on.y], yawWas: null, how: Stands, works: false, leant: 0, held: 0, sea: null, told_: -9 });
    this.along.boarded();
    this.bringsAfter();
  }

  walks(dt, vx, vz) {
    const { pose, page } = this, [x, , z] = pose.axes, moving = vx || vz;
    if (this.morning?.rows) {
      this.local = this.local.map((v, i) => v + ([this.morning.seat[0] + this.besideTheRower, Level, this.morning.seat[1]][i] - v) * (1 - Math.exp(-dt * 6)));
      this.how = AtTheOar;
      if (this.rowers.filter(({ me }) => me < this.me).length >= Oars) this.morning.lets();
      return;
    }
    if (this.goesTo) return this.steps_(dt);
    const calls = this.pulls ? this.calling() : null;
    if (calls) {
      const to = Deck$.Kept(Deck$.StepsTo(flat(this.local), calls.local, dt));
      this.local = [to.x, Level, to.y];
      this.how = Stands;
      this.leant = 0;
      const { state } = page, eases = 1 - Math.exp(-dt * 5), [ax, , az] = pose.out(this.local), dx = calls.at[0] - ax, dz = calls.at[2] - az;
      state.yaw += around(Math.atan2(dx, dz) - state.yaw) * eases;
      state.pitch += (Math.max(-0.75, Math.atan2(-1.2, Math.hypot(dx, dz))) - state.pitch) * eases;
      return;
    }
    if (this.works) {
      const seat = Deck$.SeatOf(this.mine.oar || !this.mine.sheet), k = 1 - Math.exp(-dt * 6);
      this.local = [this.local[0] + (seat.x - this.local[0]) * k, Level, this.local[2] + (seat.y - this.local[2]) * k];
      this.how = AtTheOar;
      return;
    }
    if (!moving) {
      const { x: a, y: b } = this.aboard.MakesRoom(this.me, flat(this.local), this.how === Sits, dt);
      this.local = [a, Level, b];
    }
    if (this.how === Sits) {
      if (moving) this.how = Stands;
      return;
    }
    this.how = Stands;
    const to = Deck$.Walked(flat(this.local), { x: (vx * x[0] + vz * x[2]) * dt, y: (vx * z[0] + vz * z[2]) * dt }), over = Deck$.Over(to), on = moving ? this.aboard.Passes(this.me, to) : to;
    this.local = [on.x, Level, on.y];
    const sails = !this.tied && Math.hypot(this.row[7], this.row[9]) > Slow;
    if ((over.x || over.y) && moving && this.lands(vx, vz, sails)) return;
    this.leant = moving ? Deck$.Leaning(this.leant, over, sails ? dt * 0.4 : dt) : 0;
    if (Deck$.FallsIn(this.leant)) return this.falls(vx, vz);
    if (Deck$.NearTheOar(flat(this.local)) && this.oarSeen) this.says(Says.sails.nearOar(page.touch), 8, 'near');
  }

  footing(vx, vz) {
    const l = Math.hypot(vx, vz) || 1, local = this.local, way = this.pose.in([this.pose.at[0] + vx / l, this.pose.at[1], this.pose.at[2] + vz / l]), reach = Math.min(...[[way[0], local[0], Deck$.HalfWide], [way[2], local[2], Deck$.HalfLong]].map(([w, from, half]) => (Math.abs(w) < 1e-3 ? 1e9 : ((w > 0 ? half : -half) - from) / w))), at = this.pose.out([local[0] + way[0] * reach, Level, local[2] + way[2] * reach]);
    return this.ledge(at, vx / l, vz / l);
  }

  ledge(at, ux, uz) {
    const { body, solid, drawn, town } = this.here, { water } = town.facts;
    let wet = null;
    for (const c of solid.near(at[0], at[2], 4)) if (!c.solid) drawn.near(c, solid);
    for (const far of [0.45, 0.7, 0.95, 1.2, 1.45]) {
      const x = at[0] + ux * far, z = at[2] + uz * far, floor = body.floor(x, z, at[1] + 1.7);
      if (floor < at[1] - 1.3 || floor < water - 1.1 || body.held(x, floor, z).deep > 0.03 || solid.under(x, z, floor + 0.5, floor + 1.7) < Infinity) continue;
      if (floor > water - 0.35) return [x, floor, z];
      wet ??= [x, floor, z];
    }
    return wet;
  }

  facesTheTown() {
    if (!(this.clock < this.turnsIn)) return;
    if (this.on || this.ownWay || this.page.state.look) return void (this.turnsIn = 0);
    this.facesBy(...portOf(this.key).foot, 3);
  }

  offersLand() {
    this.facesTheTown();
    if (this.on === 'raft' && !this.tied && this.clock > Math.max(this.offAt ?? 0, this.boarded) + PushedOff) this.sailedIn = true;
    const ring = this.morning?.ring, ways = this.on === 'raft' && !this.climb && (!this.tied || this.sailedIn) && !this.goesTo && this.key !== 'the-cay' && this.clock > (this.offAt ?? 0) + PushedOff, slow = Math.hypot(this.row[7], this.row[9]) < Slow, nears = ways && !slow ? this.nearsHead() : null;
    if (!ring || (!ways && !this.shoreAt && !this.landsSoon)) return;
    if (ways && this.landsSoon) return this.hauledIn(ring);
    if (!ways || (!slow && !nears)) return Object.assign(this, { shore: null, shoreAt: null, landsSoon: null }), ring.offers(null);
    if (slow && this.clock > (this.soughtAt ?? 0) + 0.4) Object.assign(this, { soughtAt: this.clock, shore: this.shoreBy() });
    if (nears) this.shore = null;
    const to = this.shore ?? nears ?? (slow ? this.liesOff() : null), p = to && this.shownAt([to[0], to[1] + 0.9, to[2]]), seen = p && p[0] < 1e8 && p[0] > -40 && p[0] < innerWidth + 40;
    this.shoreAt = !to ? null : this.along.clearOf(this.morning.signAt, seen ? kept([p[0], Math.min(innerHeight * 0.68, p[1])]) : rimmed(this.landLies(to) > 0, innerHeight * 0.45));
    ring.offers(this.shoreAt, 'steps');
  }

  liesOff() {
    const { row, key, crew } = this, [x, z] = this.headOf(key);
    if (this.works || this.tied || (crew.captain && crew.captain !== this.me) || Math.hypot(x - row[0], z - row[2]) > LiesOff) return null;
    const [a, b] = this.frame.here(x, z);
    return [a, this.here.town.facts.water + 1.6, b];
  }

  nearsHead() {
    const { row, key } = this, [x, z] = this.headOf(key), [dx, dz] = [x - row[0], z - row[2]], far = Math.hypot(dx, dz);
    if (!this.mine.oar || far > Nears || row[7] * dx + row[9] * dz <= 0.3 * far) return null;
    const [a, b] = this.frame.here(x, z);
    return [a, this.here.town.facts.water + 1.6, b];
  }

  hauledIn(ring) {
    const { landsSoon: l, row } = this, off = ([x, z]) => Math.hypot(x - row[0], z - row[2]);
    if (this.thumbs.oar || this.clock > l.till) {
      if (l.line) this.worker.postMessage({ castOff: true });
      return void (this.landsSoon = null);
    }
    ring.offers(this.shoreAt, 'steps');
    if (this.clock < (this.soughtAt ?? 0) + 0.4) return;
    this.soughtAt = this.clock;
    this.shore = this.shoreBy();
    if (this.shore && l.only) return this.landsSoon = null, this.moors();
    if (this.shore) return void this.stepsAshore();
    const post = [...(this.posts ?? [])].sort((a, b) => off(a) - off(b))[0];
    if (!post || off(post) > LineLong || (this.crew.captain && this.crew.captain !== this.me)) return;
    l.line = l.line ? Math.max(0.6, l.line - 0.45) : off(post);
    this.ties(post[0], post[1], l.line, false);
  }

  comesIn(only = false) {
    if (!this.landsSoon) this.landsSoon = { till: this.clock + 45, line: 0, only };
    else if (!only) this.landsSoon.only = false;
    this.ways?.wish.sets(this.key);
    return true;
  }

  landLies([x, , z]) {
    const [a, , b] = this.feet();
    return Math.sin(Math.atan2(x - a, z - b) - this.page.state.yaw);
  }

  shoreBy() {
    const { water } = this.here.town.facts, all = Array.from({ length: 12 }, (_, i) => this.footing(...[Math.sin, Math.cos].map((f) => f(this.pose.yaw + (i * Math.PI) / 6)))), firm = all.filter((on) => on && on[1] > water + 0.3).map((on) => this.upOn(on)).map((on) => (this.roomAt(on) < Roomy ? this.across(on) : on)).filter(Boolean).map((on) => ({ on, room: this.roomAt(on) })).sort((a, b) => b.room - a.room).map(({ on }) => on);
    return firm.find((on) => this.shore && Math.hypot(on[0] - this.shore[0], on[2] - this.shore[2]) < 1) ?? firm[0] ?? null;
  }

  across([x, y, z]) {
    const { body } = this.here, [dx, dz] = [x - this.pose.at[0], z - this.pose.at[2]], l = Math.hypot(dx, dz) || 1;
    for (let far = 0.6; far <= Crosses; far += 0.4) {
      const [a, b] = [x + (dx / l) * far, z + (dz / l) * far], floor = body.floor(a, b, y + 1.7);
      if (floor > y - 0.4 && body.held(a, floor, b).deep < 0.03 && this.roomAt([a, floor, b]) >= Roomy) return [a, floor, b];
    }
    return null;
  }

  roomAt([x, y, z]) {
    return [[1, 0], [-1, 0], [0, 1], [0, -1], [2, 0], [-2, 0], [0, 2], [0, -2]].filter(([a, b]) => Math.abs(this.here.body.floor(x + a, z + b, y + 0.6) - y) < 0.35).length;
  }

  upOn([x, y, z]) {
    const { body } = this.here, [dx, dz] = [x - this.pose.at[0], z - this.pose.at[2]], l = Math.hypot(dx, dz) || 1, on = [0.4, 0.8, 1.2].map((k) => [x + (dx / l) * k, z + (dz / l) * k]).map(([a, b]) => [a, body.floor(a, b, y + 1.7), b]).find(([a, h, b]) => h > y + 0.3 && body.held(a, h, b).deep < 0.03);
    return on ?? [x, y, z];
  }

  stepsAshore() {
    const from = this.pose.out(this.local), on = this.shore;
    if (!on) return this.comesIn();
    this.landsSoon = null;
    this.stops();
    this.stepsTo(on, from);
    this.page.state.stick = null;
    this.turnsIn = portOf(this.key) ? this.clock + TurnsFor : 0;
    return true;
  }

  lands(vx, vz, dry = false) {
    const l = Math.hypot(vx, vz) || 1, at = this.pose.out(this.local), on = this.ledge(at, vx / l, vz / l);
    if (!on || (dry && on[1] < this.here.town.facts.water)) return false;
    return this.stepsTo(on, at);
  }

  stepsTo(on, at) {
    const { body, key } = this.here;
    body.set(on[0], on[1] + 0.05, on[2]);
    this.leaves(at);
    const mates = this.mates().filter(({ said: s }) => !s.own);
    if (!mates.length || (key !== 'the-cay' && Math.hypot(this.row[7], this.row[9]) < Slow && !mates.some(({ said: s }) => s.works))) this.moors();
    if (key === 'home-village' && !this.arrived) {
      this.arrived = true;
      this.says(Says.sails.smoke, 9);
    }
    return true;
  }

  leaves(from) {
    this.letsGo();
    if (this.key === 'home-village') this.arrived = true;
    Object.assign(this, { on: null, climb: null, goesTo: null, sea: null, yawWas: null, told_: -9, lean: 0 });
    this.page.lands(from);
  }

  moors() {
    const bow = this.pose.out([0, 0, 1.68]), [x, z] = this.frame.world(bow[0], bow[2]);
    if (this.crew.captain !== this.me && this.touched && this.crew.captain) return;
    if (this.key === 'the-cay' || !this.posts) return this.ties(x, z, 1.5, false);
    const post = [...this.posts].sort((a, b) => Math.hypot(a[0] - x, a[1] - z) - Math.hypot(b[0] - x, b[1] - z))[0], far = Math.hypot(post[0] - x, post[1] - z);
    if (far > 9) return this.ties(x, z, 1.5, false);
    this.ties(post[0], post[1], Math.max(1.4, Math.min(3, far)), false);
  }

  falls(vx, vz) {
    const at = this.pose.out(this.local), l = Math.hypot(vx, vz) || 1, to = [at[0] + (vx / l) * 0.9, at[2] + (vz / l) * 0.9];
    this.letsGo();
    Object.assign(this, { on: 'sea', goesTo: null, sea: this.frame.world(...to), goes: [this.row[7], this.row[9]], climb: { from: at, u: 0 }, leant: 0, held: 0, told_: -9 });
    this.says(this.mates().length ? Says.sails.overboardFriend(this.page.touch) : Says.sails.overboard, 6);
  }

  swims(dt, vx, vz) {
    const held = this.rope?.raft === this.raft ? this.rope.at : null, { pose, here } = this, goes = (this.goes = this.goes.map((g) => g * Math.exp(-dt / Deck$.Carried))), pace = Math.hypot(vx, vz) || 1, [wx, wz] = this.frame.wayOut((vx / pace) * Deck$.Swims * Math.min(1, pace), (vz / pace) * Deck$.Swims * Math.min(1, pace));
    this.rope = null;
    this.sea = (held ? this.frame.world(...pose.out([held.x, 0, held.y]).filter((_, i) => i !== 1)) : this.sea).map((n, i) => n + ([wx, wz][i] + (held ? 0 : goes[i]) + this.row[10 + i * 2] * 0.012) * dt);
    const [x, z] = this.frame.here(...this.sea), local = pose.in([x, pose.at[1], z]), way = pose.in([x + vx, pose.at[1], z + vz]), toward = (vx || vz) && Deck$.Boards(flat(local), { x: way[0] - local[0], y: way[2] - local[2] }, 0.5);
    if (this.clock < (this.towed ?? 0)) {
      this.rope = { raft: this.raft, at: { x: 0.3, y: -Deck$.HalfLong - 2.6 } };
      const [a, , b] = pose.out([0.3, 0, -Deck$.HalfLong - 2.6]);
      this.sea = this.frame.world(a, b);
      return;
    }
    if (this.isHeld(local, dt)) return;
    const inside = Math.abs(local[0]) < Deck$.HalfWide + 0.2 && Math.abs(local[2]) < Deck$.HalfLong + 0.2;
    if (inside) {
      const side = Deck$.HalfWide + 0.22 - Math.abs(local[0]) < Deck$.HalfLong + 0.22 - Math.abs(local[2]) ? [Math.sign(local[0] || 1) * (Deck$.HalfWide + 0.22), local[2]] : [local[0], Math.sign(local[2] || 1) * (Deck$.HalfLong + 0.22)], out = pose.out([side[0], 0, side[1]]);
      this.sea = this.frame.world(out[0], out[2]);
    }
    const roped = Deck$.HoldsTheRope(flat(local));
    if (roped) {
      const to = Deck$.Hauled(flat(local), dt), out = pose.out([to.x, 0, to.y]);
      this.rope = { raft: this.raft, at: to };
      this.sea = this.frame.world(out[0], out[2]);
      this.goes = [this.row[7], this.row[9]];
      this.says(Says.sails.roped, 3, 'roped');
      if (Deck$.AtTheStern(to)) this.held += dt * 2;
    }
    this.held = Deck$.Hauls(this.held, !!toward || (roped && Deck$.AtTheStern(flat(local))), flat(local), dt);
    const crowded = this.isFull;
    if (crowded && this.held > 0.4) this.crowded();
    if (crowded) this.held = Math.min(this.held, 0.5);
    if (Deck$.ClimbsOut(this.held)) return this.boards(this.feet(), local);
    const { town, body } = here, ground = town.heightAt(x, z);
    const head = this.headOf(here.key), byTheDock = here.key !== 'the-cay' && Math.hypot(this.sea[0] - head[0], this.sea[1] - head[1]) < 9 && !Deck$.HoldsTheRope(flat(local)) && !this.held;
    if (ground > town.facts.water - SeaDeep + 0.05 || byTheDock) {
      body.set(x, Math.max(ground, town.facts.water - SeaDeep), z);
      return this.leaves(this.feet());
    }
    if (Deck$.WashesUp(flat(local))) this.washes();
  }

  isHeld(local, dt) {
    const by = [...this.others.values()].find(({ said: s, at }) => s.pulls === this.me && s.on === 'raft' && performance.now() / 1000 - at < Crew$.Quiet)?.said;
    if (!by) return (this.grip = null), false;
    if (by.raft !== this.raft || !this.touched) return this.goesWith(by.raft), false;
    if (this.isFull) return this.crowded(), false;
    const grip = (this.grip ??= { at: flat(local), since: this.clock });
    if (!Deck$.StillHolds(grip.at)) return (this.grip = null), false;
    grip.at = Deck$.Drawn(grip.at, dt);
    const [x, , z] = this.pose.out([grip.at.x, 0, grip.at.y]);
    this.sea = this.frame.world(x, z);
    this.goes = [this.row[7], this.row[9]];
    if (!Deck$.LiftsOut(flat(by.at), grip.at, this.clock - grip.since)) return true;
    this.boards(this.feet(), [grip.at.x, 0, grip.at.y]);
    this.grip = null;
    this.says(Says.sails.outOfWater, 2.5);
    return true;
  }

  get landing() {
    return this.key === 'the-cay' ? Beach : (portOf(this.key)?.foot ?? this.frames[this.key].here(...this.crossing.home.dockFrom));
  }

  goesBack() {
    const { key, here } = this, afloat = !!this.on && !!here?.body, [x, z] = afloat ? this.landing : [0, 0], brings = afloat && this.touched && this.crew.captain === this.me && !this.mates().some(({ said: s }) => !s.own);
    this.away();
    this.told_ = -9;
    if (!afloat) return;
    here.body.home = null;
    here.body.set(x, undefined, z);
    if (!brings) return;
    if (key !== 'the-cay' && this.ways) return this.lies(key);
    this.worker.postMessage({ puts: this.crossing.told.slice(10, 13) });
    this.ties(...this.frames['the-cay'].world(...Berth), 1.6, true);
  }

  washes() {
    const [x, z] = this.landing, { body } = this.here;
    body.set(x, undefined, z);
    this.leaves([x, body.at[1], z]);
    this.says(Says.sails.ashore, 6);
  }

  feet() {
    let at;
    if (this.on === 'raft') at = this.pose.out(this.local);
    else {
      const [x, z] = this.frame.here(...this.sea);
      at = [x, this.heightFor('me', ...this.sea) - SeaDeep, z];
    }
    if (!this.climb) return at;
    const u = soft(this.climb.u);
    return at.map((v, i) => this.climb.from[i] + (v - this.climb.from[i]) * u + (i === 1 ? 0.18 * Math.sin(Math.PI * u) : 0));
  }

  eye(dt, stood, low) {
    if (this.on !== 'raft') return null;
    const { pose, row, page: { state } } = this, aside = around(state.yaw - pose.yaw), seated = this.how === AtTheOar;
    if (this.page.touch && this.works && !this.climb) {
      if (state.look) this.lookedAt = this.clock;
      state.yaw = pose.yaw + Deck$.LooksAhead(aside, this.course, this.lean, this.clock - (this.lookedAt ?? 0), dt);
      if (this.clock - (this.lookedAt ?? 0) > Deck$.LooksBackAfter) state.pitch += (LooksOut - state.pitch) * (1 - Math.exp(-dt * Deck$.LooksBack));
    }
    let lean = 0;
    if (seated || this.how === Sits) {
      const looks = soft(1 - (Math.abs(aside) - 0.5) / 0.6);
      lean = looks * (Math.sign(this.local[0] || 1) * Under - this.local[0]);
      if (Math.abs(aside) > 0.5) lean += 0.35 * Math.sign(aside) * (1 - looks);
    }
    this.lean += (lean - this.lean) * (1 - Math.exp(-dt * 1.6));
    const up = pose.axes[1].map((v, k) => v * Leans + (k === 1 ? 1 - Leans : 0)), l = Math.hypot(...up), side = pose.axes[0];
    return { eye: [stood[0] + side[0] * this.lean + pose.axes[1][0] * low, stood[1] + side[1] * this.lean + low - 0.12 * Math.abs(this.lean), stood[2] + side[2] * this.lean + pose.axes[1][2] * low], roll: up.map((v) => v / l) };
  }

  steadies(dt) {
    const { row, pose } = this, [x, z] = this.frame.way(row[7], row[9]), now = Math.hypot(x, z) < 0.6 ? 0 : Math.max(-0.4, Math.min(0.4, around(Math.atan2(x, z) - pose.yaw)));
    this.course += (now - this.course) * (1 - Math.exp(-dt / 5));
  }

  uses(pressed = false) {
    if (this.helper && this.on === 'raft' && (pressed || Deck$.NearTheOar(flat(this.local)))) {
      this.minds.hand.lets();
      this.counts();
    } else if (pressed && this.steersman && !this.helper && this.on === 'raft') return this.minds.asksOar();
    if (pressed && this.on !== 'raft') return (!this.on && this.stepsOn()) || this.goesToHer();
    if (this.on !== 'raft' || this.climb) return false;
    if (this.goesTo?.then) this.goesTo = null;
    if (this.pulls || this.goesTo) return true;
    if (this.calling()) return this.pullsOut(), true;
    if (this.morning?.rows) return this.morning.takes();
    if (this.works) return this.stops(), true;
    if (this.morning?.takes()) return true;
    if (!pressed && !Deck$.NearTheOar(flat(this.local))) return false;
    if (this.crew.Hands() >= 2) return this.says(Says.sails.handsFull, 4), true;
    const other = this.crew.Hands() === 1;
    Object.assign(this, { works: true, how: AtTheOar, told_: -9 });
    if (this.tied && this.awaits()) Object.assign(this, { castsAt: this.clock + WaitsFor, beckonsAt: 0, sheeted: false });
    else this.casts();
    if (this.holdsLoose(this.me)) this.drift.lets(this.me, -0.3, 0.3);
    this.coached = this.clock + 14;
    Object.assign(this.page.state, { yaw: this.pose.yaw, pitch: 0.02, stick: null });
    const { touch } = this.page;
    if (other) this.tells_(Says.sails.rope(touch), 9, 'the rope');
    else this.says(Says.sails.both(touch), 11, 'hands');
    return true;
  }

  stepsOn() {
    if (!this.pose || !this.morning?.whole || this.isFull) return false;
    const { at } = this.page.body(), local = this.pose.in(at), on = Deck$.Kept(flat(local));
    if (Math.hypot(on.x - local[0], on.y - local[2]) > Deck$.TiedReach || Math.abs(local[1]) > 2.4) return false;
    this.boards([...at], local);
    return true;
  }

  goesToHer() {
    if (!this.pose || !this.morning?.whole) return false;
    if (this.isFull) return this.crowded(true), false;
    this.goesFor = GoesFor;
    return true;
  }

  facesBy(x, z, quick = 7) {
    const { state } = this.page, [a, , b] = this.on ? this.feet() : this.page.body().at;
    state.yaw += around(Math.atan2(x - a, z - b) - state.yaw) * (1 - Math.exp(-this.real * quick));
  }

  walksTo(to, dt = this.real) {
    const { solid, drawn } = this.here, firm = (x, z) => {
      for (const c of solid.near(x, z, 2)) if (!c.solid) drawn.near(c, solid);
    };
    const by = this.round.next(this.page.body(), firm, to, dt);
    const { state } = this.page, at = this.page.body().at, looks = !!this.gaze?.isLooking;
    if (by && !looks) this.facesBy(...by);
    this.walksOn(!!by, by && looks ? around(Math.atan2(by[0] - at[0], by[1] - at[2]) - state.yaw) : 0);
  }

  paced(dt = this.real) {
    return Math.min(dt, this.strode);
  }

  walksOn(on = true, aside = 0) {
    const { state } = this.page;
    if (on) state.stick = { id: OwnThumb, x0: 0, y0: 0, x: 60 * Math.sin(aside), y: -60 * Math.cos(aside) };
    else if (state.stick?.id === OwnThumb) state.stick = null;
  }

  get ownWay() {
    const { state } = this.page;
    return !!(state.stick && state.stick.id !== OwnThumb) || state.keys.size > 0;
  }

  goes_() {
    if (!this.goesFor) return;
    this.goesFor = Math.max(0, this.goesFor - this.paced());
    if (this.on === 'raft' || !this.goesFor || this.ownWay || (!this.on && this.stepsOn())) {
      this.walksOn(false);
      this.goesFor = 0;
      return;
    }
    const at = this.on ? this.feet() : this.page.body().at, local = this.pose.in(at), to = this.pose.out([Math.max(-0.7, Math.min(0.7, local[0])), 0, Math.max(-1.4, Math.min(1.4, local[2]))]);
    if (!this.on) return this.walksTo([to[0], to[2]]);
    this.facesBy(to[0], to[2]);
    this.walksOn();
  }

  floats() {
    if (this.on || !this.here?.body) return;
    const { body, town, key } = this.here, [x, , z] = body.at, ground = town.heightAt(x, z), level = town.facts.water, world = this.frame.world(x, z);
    body.water = level + (ground < level - 0.9 && !town.gorge ? this.heightFor('ashore', ...world) : 0);
    if (key !== 'the-cay') this.clambers(this.real);
    if (key !== 'the-cay' || !this.morning?.whole || !body.swims || ground > level - Deep || !Deck$.Beside(flat(this.pose.in(body.at))) && Math.hypot(...world.map((v, i) => v - this.row[i * 2])) > Deck$.Washed) return;
    Object.assign(this, { on: 'sea', sea: world, goes: [0, 0], held: 0, climb: null, yawWas: null, told_: -9 });
  }

  clambers(dt) {
    const { body, town } = this.here, { state } = this.page, { water } = town.facts, [x, , z] = body.at, pushes = body.swims && (state.stick || state.keys.size > 0), up = pushes && [0.5, 0.8, 1.1].map((far) => [x + Math.sin(state.yaw) * far, z + Math.cos(state.yaw) * far]).map(([a, b]) => [a, body.floor(a, b, water + 1.8), b]).find(([a, h, b]) => h > water + 0.4 && body.held(a, h, b).deep < 0.03);
    this.clung = up ? (this.clung ?? 0) + dt : 0;
    if (this.clung < Clambers) return;
    this.clung = 0;
    const from = [...body.at];
    body.set(up[0], up[1] + 0.05, up[2]);
    this.page.lands(from);
  }

  get handsFull() {
    return !!(this.ways?.home?.has || this.thing?.held || this.thing?.has || this.thing?.hauls || this.mast?.held || this.thing?.walking > 0 || this.mast?.walking > 0);
  }

  get slows() {
    return !this.on && this.key === 'home-village' && this.mast?.held ? this.mast.pace : 1;
  }

  wavesTo(x, y) {
    const near = [...this.page.together.friends.values()].some((f) => {
      const [a, b] = f.at ? [this.shownAt([f.at[0], f.at[1] + 1.6, f.at[2]]), this.shownAt(f.at)] : [];
      return f.at && b[1] - a[1] > 8 && Math.abs(x - a[0]) < Math.max(26, (b[1] - a[1]) * 0.22) && y > a[1] - 20 && y < b[1] + 14;
    });
    if (near) this.page.state.waves++;
    return near;
  }

  ashore() {
    return this.pose ? this.present().filter((f) => f.said.on !== 'raft' && !f.said.stays && Math.hypot(f.at[0] - this.pose.at[0], f.at[2] - this.pose.at[2]) < WaitsNear) : [];
  }

  casts() {
    Object.assign(this, { castsAt: 0, offAt: this.clock });
    if (this.tied) this.worker.postMessage({ castOff: true });
    this.sheeted = this.sailed = !this.morning?.mastless;
    if (this.works && this.sheeted) this.ways?.leavesFor();
  }

  awaits() {
    const ashore = this.ashore().map((f) => f.said.me);
    if (ashore.length) this.sawAshore = { all: ashore, at: this.clock };
    const { all, at } = this.sawAshore ?? { all: [], at: -99 };
    return ashore.length > 0 || (this.clock - at < StillThere && all.some((me) => !this.mates().some((o) => o.said.me === me)));
  }

  waitsForThem() {
    const waits = this.tied && this.awaits();
    if (!this.castsAt) return;
    if (this.clock > this.castsAt || !waits) return this.casts();
    if (this.clock < this.beckonsAt) return;
    this.beckonsAt = this.clock + Beckons;
    this.page.state.waves++;
  }

  stops() {
    if (!this.works) return;
    Object.assign(this, { castsAt: 0, works: false, how: Stands, told_: -9 });
    this.thumbs.oar = this.thumbs.sheet = null;
  }

  sitsDown() {
    if (this.on !== 'raft' || this.works || this.climb) return false;
    if (this.how === Sits) this.how = Stands;
    else {
      const at = Deck$.Forward(flat(this.local)) ? Deck$.BeamOf(flat(this.local)) : flat(this.local);
      this.local = [at.x, Level, at.y];
      this.how = Sits;
    }
    this.told_ = -9;
    return true;
  }

  down(t, mouse) {
    this.heard.begins();
    if (!this.here) return false;
    const inWater = this.hasCalled(), taken = this.touched_(t, mouse);
    if (inWater && mouse) this.reachesTill = this.clock + TapWaits;
    else if (inWater && (taken !== 'hand' || Object.values(this.morning?.pulls ?? {}).some((o) => o?.id === t.id) || this.morning?.rows)) this.taps.set(t.id, { ...t, far: 0 });
    return taken;
  }

  hasCalled() {
    if (this.on === 'raft' && this.swimmers().length) this.calledAt = this.clock;
    return this.on === 'raft' && !this.pulls && this.clock - (this.calledAt ?? -99) < CalledFor;
  }

  givesHand() {
    if (this.pulls || !(this.clock < (this.reachesTill ?? 0)) || !this.calling()) return;
    this.pullsOut();
  }

  touched_(t, mouse) {
    if (this.shoreAt && Math.hypot(t.x - this.shoreAt[0], t.y - this.shoreAt[1]) < 44) return this.stepsAshore(), 'hand';
    if (this.looks.tapped(t.x, t.y)) return 'hand';
    if (this.along.pressed(t)) return 'hand';
    if (this.minds?.pressed(t)) return 'hand';
    if (this.thing?.pressed(t, mouse)) return 'hand';
    const hand = this.morning?.pressed(t, mouse);
    if (hand) return hand;
    if (this.on !== 'raft' || !this.works || mouse) return false;
    if (this.page.tall() && t.y < innerHeight * LooksAbove) return false;
    const { oar, sheet } = this.mine, left = walkingSide(t.x);
    if (left && oar && !this.thumbs.oar) this.thumbs.oar = { ...t, x0: t.x, y0: t.y, far: 0 };
    else if (!left && sheet && !this.thumbs.sheet) this.thumbs.sheet = { ...t, x0: t.x, y0: t.y, far: 0 };
    else return false;
    return true;
  }

  drags(id, x, y) {
    const tap = this.taps.get(id);
    if (tap) Object.assign(tap, { far: Math.max(tap.far, Math.hypot(x - tap.x, y - tap.y)) });
    if (this.morning?.moved(id, x, y)) return true;
    for (const t of [this.thumbs.oar, this.thumbs.sheet]) {
      if (t?.id !== id) continue;
      t.far += Math.abs(x - t.x) + Math.abs(y - t.y);
      if (t === this.thumbs.sheet) this.turnsBy(x - t.x);
      Object.assign(t, { x, y });
      return true;
    }
    return false;
  }

  turnsBy(dx) {
    this.page.state.yaw += dx * follows() * 0.0052;
    if (Math.abs(dx) > 0) this.lookedAt = this.clock;
  }

  up(id, ended, at) {
    const tap = this.taps.get(id);
    this.taps.delete(id);
    if (tap && ended && tap.far < TapSlips && at - tap.at < TapLong) {
      this.reachesTill = this.clock + TapWaits;
      this.givesHand();
    }
    const oar = Object.values(this.morning?.pulls ?? {}).find((t) => t?.id === id);
    if (this.morning?.lifted(id)) {
      if (oar && ended && oar.far < 12 && at - oar.at < 350 && this.calling()) this.uses();
      return true;
    }
    for (const name of ['oar', 'sheet']) {
      const t = this.thumbs[name];
      if (t?.id !== id) continue;
      this.thumbs[name] = null;
      if (ended && t.far < 12 && at - t.at < 350) this.tapped(t.x, t.y, at);
      return true;
    }
    return false;
  }

  tapped(x, y, at) {
    if (this.on === 'raft' && (this.pulls || this.calling())) return this.uses();
    if (!this.on && this.thing?.held) return this.thing.tapped(x, y);
    if (!this.works && this.minds?.tappedOn(x, y)) return true;
    if (!this.on && !this.morning?.carries && this.wavesTo(x, y)) return true;
    if (!this.on) return this.thing?.touched?.(), this.morning?.asked(), false;
    if (this.on !== 'raft') return false;
    const was = this.tapAt ?? -1e9;
    this.tapAt = at;
    if (this.works) {
      if (at - was < 450 || this.aground()) this.uses();
      else this.pointsTo(x, y);
      return true;
    }
    if (this.holdsLoose(this.me)) return this.throws(x, y);
    if (this.pointsAt(x, y)) return this.uses();
    if (this.wavesTo(x, y)) return true;
    return this.pointsTo(x, y);
  }

  present() {
    return [...this.page.together.friends].filter(([peer, f]) => f.at && f.said && performance.now() / 1000 - (this.others.get(peer)?.at ?? -1e9) < Crew$.Quiet).map(([, f]) => f);
  }

  swimmers() {
    return this.present().filter((f) => f.said.on === 'sea');
  }

  calling() {
    if (this.on !== 'raft' || !this.pose || this.climb) return null;
    const far = ({ x, y }) => Math.hypot(x - this.local[0], y - this.local[2]), all = this.swimmers().map((f) => ({ me: f.said.me, at: f.at, local: flat(this.pose.in(f.at)) }));
    if (this.pulls) return all.find((o) => o.me === this.pulls && Deck$.StillHolds(o.local)) ?? null;
    if (this.isFull) return null;
    return all.filter((o) => Deck$.CallsForAHand(o.local)).sort((a, b) => far(a.local) - far(b.local))[0] ?? null;
  }

  letsGo() {
    if (this.morning?.rows) this.morning.lets();
    this.stops();
  }

  pullsOut() {
    Object.assign(this, { reachesTill: 0, returns: this.works, pulls: this.calling().me, pullsTill: this.clock + PullsFor, told_: -9 });
    this.letsGo();
    this.says(Says.sails.reaches, 2);
  }

  pointsAt(x, y) {
    return Math.min(...[-2.5, -2, -1.75, -1.5, -1.3].map((z) => Math.hypot(...this.onScreen([0, 0.12, z]).map((v, k) => v - [x, y][k])))) < 74;
  }

  get oarSeen() {
    const [x, y] = this.onScreen([0, 0.12, -2]);
    return x > 0 && x < innerWidth && y > 0 && y < innerHeight;
  }

  onScreen(p) {
    return this.shownAt(this.pose.out(p));
  }

  shownAt([a, b, c]) {
    const { seen } = this.here.drawn;
    if (!seen) return [1e9, 1e9];
    const w = seen[3] * a + seen[7] * b + seen[11] * c + seen[15];
    return w < 0.05 ? [1e9, 1e9] : [((seen[0] * a + seen[4] * b + seen[8] * c + seen[12]) / w * 0.5 + 0.5) * innerWidth, (0.5 - ((seen[1] * a + seen[5] * b + seen[9] * c + seen[13]) / w) * 0.5) * innerHeight];
  }

  aground() {
    const { row, key } = this;
    return (key === 'home-village' || this.arrived) && row[24] > 0.5 && Math.hypot(row[7], row[9]) < 0.6;
  }

  coaches(speed) {
    const { row, page: { touch } } = this;
    if (!this.pulls && this.calling()) return this.says(Says.sails.friendInWater(touch), 3, `hand ${Math.floor(this.clock / 6)}`);
    if (this.how !== AtTheOar || !this.works) return;
    const grounded = this.aground();
    if ((this.coached ?? 0) > this.clock && !(grounded && !this.beached)) return;
    this.beached = grounded;
    const { dockHead } = this.crossing.home, off = row[17] - row[29], dock = Math.hypot(row[0] - dockHead[0], row[2] - dockHead[1]);
    if (row[31] < 0.4) this.says(Says.sails.windTurns, 8, `turn ${Math.floor(this.clock / 40)}`);
    else if (grounded) this.says(Says.sails.aground(touch), 10);
    else if (dock < 60 && this.key === 'home-village' && !this.arrived) this.says(Says.sails.docks(touch), 10, 'dock');
    else if (this.mine.sheet && row[21] > 0.55) this.says(Says.sails.shakes(touch), 5);
    else if (this.mine.sheet && off < -14 && speed < 2.2) this.says(Says.sails.tooTight(touch), 5, 'out');
    else return;
    this.coached = this.clock + 14;
  }

  oars() {
    const own = this.morning?.oars(this.keys) ?? null;
    this.rowing = own && own.by.some((v, i) => (own.how === 'RowsTo' ? i === 1 : true) && Math.abs(v) > 0.05) ? own : null;
    const theirs = this.rowing || !(this.morning?.mastless || this.sailDown) || this.crew.captain !== this.me ? null : this.rowedBy;
    return theirs ? { how: theirs[0] ? 'RowsTo' : 'Rows', by: theirs[0] ? [theirs[1] / 10, theirs[2] / 100] : [theirs[1] / 100, theirs[2] / 100] } : own;
  }

  get besideTheRower() {
    const [other] = this.rowers;
    return other ? (this.me < other.me ? -Two : Two) : 0;
  }

  rowsWithOne(mates) {
    return secondAtTheOars(mates.slice(0, Places$.Carries - 1).map(({ said: s }) => s), !!this.rowing);
  }

  nameOf(f) {
    return f?.name ? f.name.replace(/[<>&]/g, '') : Says.yourFriend;
  }

  sailGoes() {
    const down = this.on === 'raft' && this.touched && !this.bare ? this.sailDown : null, by = this.clock - (this.furledBy?.at ?? -99) < FurlsWithin ? this.furledBy.me : this.crew.captain, aboard = this.present().filter((f) => f.said.raft === this.raft && f.said.on === 'raft'), other = aboard.find((f) => f.said.me === by) ?? aboard[0];
    if (down !== null && this.wasDown === !down && other && this.clock - (this.hauledAt ?? -99) > 6) this.tells_(Says.sails[!down ? 'sailUp' : this.morning?.trip && this.morning.trip[1] > -30 && this.morning.trip[1] < 8 ? 'sailDownStorm' : 'sailDown'](this.nameOf(other)), 5);
    this.wasDown = down;
  }

  oarIsFree() {
    const held = this.crew.Hands() > 0 || !!this.steersman;
    if (this.oarHeld && !held && !this.tied && !this.bare && !this.sailDown && this.on === 'raft' && !this.letGo && Math.hypot(this.row[7], this.row[9]) > Slow) this.tells_(Says.sails.noOneSteers(this.page.touch), 6);
    if (held) this.letGo = false;
    this.oarHeld = held;
  }

  get tended() {
    const { crew } = this, steers = this.steersman || crew.oar;
    return this.touched && steers !== 0 && crew.sheet !== 0 && crew.sheet !== steers && !this.helper;
  }

  asks(dt, steer, haul, now) {
    this.owes = Math.min(0.3, this.owes + dt);
    if (this.askedOnce && this.waits) return;
    this.askedOnce = this.waits = true;
    const { crew } = this, follows = this.touched && crew.captain !== this.me && crew.captain !== 0, sailors = [this.on === 'raft' ? { x: this.local[0] + this.lean * 0.6, z: this.local[2], oar: this.mine.oar } : null], mates = this.mates().sort((a, b) => a.said.me - b.said.me);
    for (const { said: s } of mates.slice(0, Places$.Carries - 1)) sailors.push({ x: s.at[0] + s.lean * 0.6, z: s.at[2], oar: this.steersman ? s.me === this.steersman : crew.oar === s.me });
    const held = crew.sheet && crew.sheet !== this.me ? mates.find(({ said: s }) => s.me === crew.sheet)?.said.sheet : -1, spare = this.spare, wanted = [...(this.wanted ?? [])];
    this.spare = null;
    this.wanted = null;
    this.asked = wanted.map(([who]) => who);
    for (const who of this.heights.keys()) if (!this.asked.includes(who)) this.heights.delete(who);
    this.worker.postMessage({ seconds: this.owes, oars: this.oars(), now, steer, haul, sheeted: this.sheeted && (this.touched ? crew.sheet !== 0 || crew.captain === 0 : false), mateSheet: held ?? -1, ownSheet: this.mine.sheet || (!!this.helper && (!crew.sheet || crew.sheet === this.me)), follows, tended: this.tended, rowsToo: this.rowsWithOne(mates), ashore: !this.on, words: this.words.splice(0), sailors, said: spare, heights: wanted.length ? wanted.map(([, at]) => at) : null, wantsWord: this.touched && crew.captain === this.me }, spare ? [spare.buffer] : []);
    this.owes = 0;
  }

  after(dt, now, eye, way) {
    const { row, pose, water, here } = this, { oar, sheet } = this.mine, pushed = this.on === 'raft' && this.works ? this.thumbs.pushed(this.keys, row[16], row[28], pose.yaw) : { steer: 0, haul: 0 };
    if (!row || !here) return null;
    const by = this.helper?.steering(row) ?? { steer: oar ? pushed.steer : 0, haul: !sheet ? 0 : this.ropeRests(oar, pushed.haul) ? trims(row) : pushed.haul };
    this.asks(Math.min(0.3, (now - (this.last ?? now)) / 1000), by.steer, by.haul, performance.now() / 1000);
    this.last = now;
    this.dropping = this.morning?.warned && sheet && this.thumbs.sheet && pushed.haul < -0.8 ? (this.dropping ?? 0) + this.real : 0;
    if (this.dropping > DropsFor) this.toTheMast();
    if (this.pulls && (this.clock > this.pullsTill || !this.calling())) {
      Object.assign(this, { pulls: 0, told_: -9 });
      if (this.returns && this.on === 'raft' && !this.climb && this.crew.Hands() < 2) this.uses(true);
      this.returns = false;
    }
    if (this.sailsAt && this.clock > this.sailsAt && !this.sailDown) {
      this.sailsAt = 0;
      if (this.on === 'raft' && !this.tied && !this.climb && !this.goesTo && !this.works && !this.morning?.rows && this.crew.Hands() < 2) this.uses(true);
    }
    const at = Told + Points, speed = Math.hypot(row[7], row[9]), points = row.subarray(Told, at), mate = [...this.page.together.friends.values()].find((f) => f.said?.raft === this.raft && f.figure.sheets);
    this.hers.shaped({ pose, points, turn: row[18], ahead: row[19], helm: row[16], blows: [row[13], 0, row[15]], ribbon: this.morning?.ribbon, now: this.clock, set: this.bare ? 1 : row[22], hand: sheet && this.sits > 0.6 ? [this.local[0] < 0 ? -0.62 : 0.62, 0.42, -1.05] : (mate?.figure.sheets ?? null) });
    if (Math.abs(row[20]) > 0.45) this.full = { points: points.slice(), ahead: row[19] };
    this.sits += ((this.how === AtTheOar ? 1 : 0) - this.sits) * (1 - Math.exp(-dt * 6));
    const end = pose.out([0.35 * Math.sin(this.clock * 0.6), 0, -Deck$.HalfLong - Deck$.Rope]);
    const hauled = this.pulls ? this.calling()?.at : this.grip ? this.feet() : this.swimmer(this.mates().find(({ said: s }) => s.pulls)?.said.pulls);
    this.hers.trailing = hauled ? [hauled[0], hauled[1] + 1.35, hauled[2]] : this.tied || speed < 0.4 ? null : [end[0], this.heightFor('rope', ...this.frame.world(end[0], end[2])) + 0.02, end[2]];
    this.hers.lets = this.on === 'raft' ? this.along.soft : 0;
    water.after = this.hers.lets > 0 ? this.hers : null;
    const also = [this.morning?.draws ?? this.hers];
    if (also[0] === this.hers || this.morning?.whole) also.push(this.armed(eye, oar, sheet), this.loosened());
    const s = this.morning?.trip, bird = this.guested(dt, s).draw(this.hers.gl, this.places['the-cay']?.town?.facts.terns?.shape);
    if (bird) also.push(bird);
    const low = this.passes(dt);
    if (low) also.push(low);
    water.veil.takes(s && water.squall, s?.[1] ?? 0, this.frame);
    for (const o of this.fleet.values()) {
      if (Math.hypot(o.pose.at[0] - eye[0], o.pose.at[2] - eye[2]) > 1500 || also.length > 4) continue;
      const boom = o.word[HerWord$.Boom] / 10;
      (o.raft ??= this.hers.another()).shaped({ pose: o.pose, points: this.full?.points ?? points, turn: -(Math.abs(boom) >= 53 ? boom : (Math.sign(boom) || 1) * 53), ahead: this.full?.ahead ?? row[19], helm: o.helm, blows: [row[13], 0, row[15]], now: this.clock, hand: null });
      also.push(o.raft);
    }
    const { thing } = this;
    if (thing) {
      thing.hands();
      also.push(thing.shaped(this.hers.gl, eye), ...(thing === this.mast ? [this.mast.raft().drawn] : []));
      if (this.key === 'home-village' && this.ways?.home?.seen) {
        const other = thing === this.mast ? this.ways.home : this.mast;
        other?.hands();
        also.push(other.shaped(this.hers.gl, eye), ...(other === this.mast ? [this.mast.raft().drawn] : []));
      }
    }
    const held = this.minds?.hold.draws(this.hers.gl, eye);
    if (held) also.push(held);
    const reds = this.redLamps(), cargos = this.cargos();
    const lamps = reds.length || cargos.length ? this.onceCarried('reds', () => import('./redlamp.js').then((m) => new m.RedLamps(this.hers.gl))) : null;
    if (lamps) also.push(lamps.shaped(this, reds, eye, cargos));
    if (this.ways?.seen && this.key !== 'the-cay') also.push(...this.ways.seen.in(this.key, eye));
    const whites = this.boughs();
    const boughs = whites.length ? this.onceCarried('whites', () => import('./whitebough.js').then((m) => new m.WhiteBoughs(this.hers.gl))) : null;
    if (boughs) also.push(boughs.shaped(this, whites, eye));
    const farOk = here.far && (this.key !== 'the-cay' || !here.drawn.vista || this.swaps(eye, way));
    if (farOk) also.push(here.far);
    water.told({ phases: row.subarray(at, at + 64), gusts: row.subarray(at + 64, at + 84), wind: [row[10], 0, row[12]], frame: this.frame, pose, speed, now: this.clock, share: row[31] });
    this.heard.step({ felt: Math.hypot(row[13], row[15]), speed, shakes: this.sheeted ? row[21] : 0.5, slam: row[27], aboard: this.on === 'raft', near: Math.min(1, 14 / Math.max(14, Math.hypot(pose.at[0] - eye[0], pose.at[2] - eye[2]))), now: this.clock });
    if (this.on) this.coaches(speed);
    this.marks(pushed);
    return { deep: water, also, skyTurn: here.skyTurn ?? [0, 0] };
  }

  ropeRests(oar, haul) {
    if (this.thumbs.sheet || haul || !this.works) this.hauledTo = this.clock;
    return !this.thumbs.sheet && !haul && (oar ? !!this.ways?.wish.goes : this.clock - (this.hauledTo ?? this.clock) > (this.tended ? TendsAnew : RopeRests) && !!this.ways);
  }

  gripOf(helm) {
    const at = OarInHand$.GripAt((helm * 180) / Math.PI);
    return [at.x, OarInHand$.GripHigh, at.y];
  }

  armed(eye, oar, sheet) {
    const { pose, told, hers, page: { state } } = this, { skin, look } = Who[state.who], tint = (c) => c.map((v) => (v / 255) ** 2.2), turn = Math.sin(state.yaw), ahead = Math.cos(state.yaw), side = (s, low = 0.3, back = 0.02) => pose.in([eye[0] + ahead * 0.2 * s - turn * back, eye[1] - low, eye[2] - turn * 0.2 * s - ahead * back]), arms = [], limb = (s, hand, low, along) => arms.push({ shoulder: side(s, low), hand, along, skin: tint(skin), sleeve: tint(look) }), grip = this.gripOf((this.row[16] * Math.PI) / 180);
    if (this.on === 'raft' && !this.climb && this.sits > 0.5) {
      const from = told.pivot.map((v, k) => grip[k] - v), l = Math.hypot(...from);
      if (oar) limb(-1, grip.map((v, k) => v - (from[k] / l) * 0.08), 0.3, from.map((v) => v / l));
      if (sheet && hers.hand) limb(1, [hers.hand[0], hers.hand[1] + 0.12, hers.hand[2] + 0.5], 0.3, [0, -0.3, -0.95]);
    }
    const since = this.clock - (this.pointed?.at ?? -9);
    if (this.on !== 'sea' && !this.climb && since < PointsFor) {
      const { yaw, up } = this.pointed, raised = soft(since / 0.25) * soft((PointsFor - since) / 0.4), far = 0.42 + 0.3 * raised, at = [Math.sin(yaw) * Math.cos(up) * far, Math.sin(up) * far - 0.17 - 0.3 * (1 - raised), Math.cos(yaw) * Math.cos(up) * far];
      limb(1, pose.in(eye.map((v, k) => v + at[k])), 0.36);
    }
    this.ownHand = null;
    if (this.holdsLoose(this.me) && this.on !== 'sea') {
      const at = eye.map((v, k) => v + [turn * 0.74 + ahead * 0.14, -0.46, ahead * 0.74 - turn * 0.14][k]);
      this.ownHand = [at[0], at[1] + 0.07, at[2]];
      limb(1, pose.in(at), 0.36, [0, 0, 1]);
    }
    this.arms.shaped(hers, { from: told.pivot.map((v, k) => v + (grip[k] - v) * 0.3), to: grip, tint: told.looks[4] }, arms);
    return this.arms;
  }

  loosened() {
    const all = this.touched ? [...this.drift.all.values()].flatMap((o) => {
      const at = this.loosePlace(o);
      o.shown = at;
      return at ? Drift.limbs(o.k, this.pose.in(at), this.clock) : [];
    }) : [];
    this.loose.shaped(this.hers, null, [], all);
    return this.loose;
  }

  guested(dt, s) {
    const { guest } = this;
    if (this.touched && this.morning) guest.step(dt, { far: this.dockFar, sails: this.key === 'the-cay' && !this.tied, since: s ? s[1] : -999, squall: s ? { way: s.slice(6, 8) } : null, pose: this.pose, frame: this.frame, clock: this.clock });
    if (guest.cries) this.morning.cry();
    return guest;
  }

  passes(dt) {
    const hand = this.minds?.hand;
    if (hand?.on && hand.ducks > 0 && !this.low_ && this.poseOf(hand.raft)) this.low_ = new Passing(this.poseOf(hand.raft));
    if (!this.low_) return null;
    if (!this.low_.step(dt)) this.low_ = null;
    return this.low_?.draw(this.hers.gl, this.places['the-cay']?.town?.facts.terns?.shape) ?? null;
  }

  swaps(eye, way) {
    const [x, z] = this.frame.here(...this.crossing.home.dockHead), l = Math.hypot(x - eye[0], z - eye[2]);
    if (!this.on && ((x - eye[0]) * way[0] + (z - eye[2]) * way[2]) / l > 0.6) return false;
    this.here.drawn.vista = null;
    return true;
  }

  fills(eye) {
    const p = this.places[this.otherKey];
    if (!p?.drawn || !p.frame || !this.on) return;
    const [x, z] = p.frame.here(...this.frame.world(eye[0], eye[2]));
    p.drawn.fill(p.key === 'home-village' ? [Math.max(1345, x), 2.6, z] : [x, eye[1], z], 2, p.solid);
  }

  marks({ steer, haul }) {
    for (const [id, t, x, y] of [['oar-thumb', this.thumbs.oar, this.thumbs.stays ? steer * 26 : Math.max(-74, Math.min(74, (this.thumbs.oar?.x ?? 0) - (this.thumbs.oar?.x0 ?? 0))), 0], ['sheet-thumb', this.thumbs.sheet, 0, -haul * 26]]) {
      const e = (this[id] ??= document.body.appendChild(Object.assign(document.createElement('i'), { id, className: 'thumb' })));
      e.classList.toggle('on', !!t && this.works);
      if (!t) continue;
      Object.assign(e.style, { left: `${t.x0}px`, top: `${t.y0}px` });
      e.style.setProperty('--x', `${x}px`);
      e.style.setProperty('--y', `${y}px`);
    }
  }

  heardOf(peer, state, now) {
    this.others.set(peer, { said: state, at: now });
    if (state.dawn && this.morning?.quiet && this.mornsWith(peer, state)) this.morning.hears(state);
    if (state.day && !this.site && !this.morning?.quiet && this.page.state.same) this.day.hears(state.day);
    if (state.furls) this.hearsFurl(state);
    if (state.red && state.raft) this.ways?.red.add(state.raft);
    if (state.glass && state.raft) this.ways?.hearsCargo(state.raft, state.glass);
    if (state.white && state.raft) this.ways?.white.add(state.raft);
    if (state.drift && state.raft === this.raft) this.drift.hears(state.drift);
    if (state.raft === this.raft && this.touched && state.her && this.crew.captain === state.me && state.her[0] !== this.wordWas) {
      this.wordWas = state.her[0];
      this.words.push(state.her);
    }
  }

  mornsWith(peer, state) {
    if (!this.site) return true;
    const known = (this.mornings ??= new Set()), whole = state.dawn[1] === (1 << this.morning.beach.things.length) - 1;
    if (this.site.sharesMorning(state, whole && this.clock > SharesFor, known.has(peer) || state.raft === this.raft && this.touched)) known.add(peer);
    return known.has(peer);
  }

  hearsFurl({ me, furls: [n, down] }) {
    const known = (this.furlsOf ??= new Map()), was = known.get(me);
    known.set(me, n);
    if (was === n || (was === undefined && n !== 1)) return;
    this.furledBy = { me, at: this.clock };
    if (this.crew.captain === this.me) this.worker.postMessage({ furls: down === 1 });
  }

  stay(peers) {
    for (const k of this.others.keys()) if (!peers.has(k)) this.others.delete(k);
  }

  tells(common, now) {
    if (now - this.told_ < Tells) return null;
    this.told_ = now;
    if (!this.here) return common;
    const { state } = this.page, sails = this.touched && this.crew.captain === this.me && this.word && this.pose, own = { me: this.me, place: this.key, raft: this.touched ? this.raft : null, term: this.touched ? this.crew.term : null, turn: this.on === 'raft' ? this.turn : null, her: sails ? this.word : null, pulls: this.pulls || null, furls: this.asksFurl ?? null, drift: this.touched ? this.drift.tells(this.crew.captain === this.me) : null, points: this.pointed ? [this.pointed.n, Math.round(around(this.pointed.yaw - (this.on === 'raft' ? this.pose.yaw : 0)) * 1000), Math.round(this.pointed.up * 1000)] : null, there: this.pointed?.there ?? null, cry: this.pointed?.cry?.[1] ? this.pointed.cry : null, sees: this.looks.sees, dawn: this.morning?.quiet ? this.morning.tells() : null, day: this.site || this.morning?.quiet || this.page.state.hourTurn ? null : Math.round(this.day.gone), mast: this.key === 'home-village' && !this.on ? (this.mast?.tells() ?? null) : null, lamp: this.key === 'cap-landing' && !this.on ? (this.thing?.tells() ?? null) : null, fire: this.key === 'cone-landing' && !this.on ? (this.thing?.tells() ?? null) : null, salt: this.key === 'salt-quarter' && !this.on ? (this.thing?.tells() ?? null) : null, white: this.touched && this.ways?.white.has(this.raft) ? 1 : null, knees: this.ways?.knees ? 1 : null, red: this.touched && this.ways?.red.has(this.raft) ? 1 : null, folk: this.minds?.tells() ?? null, glass: this.touched ? (this.ways?.tellsCargo(this.raft) ?? null) : null, bears: this.key === 'home-village' && !this.on ? (this.ways?.home?.has ?? null) : null, rows: this.rowing ? (this.rowing.how === 'RowsTo' ? [1, Math.round(this.rowing.by[0] * 10), Math.round(this.rowing.by[1] * 100)] : [0, ...this.rowing.by.map((v) => Math.round(v * 100))]) : null };
    if (!this.on) return { ...common, ...own, aboard: null, swims: null, by: null };
    const yaw = this.on === 'raft' ? around(state.yaw - this.pose.yaw) : Math.atan2(...this.frame.wayOut(Math.sin(state.yaw), Math.cos(state.yaw)));
    return { ...common, ...own, ...said({ on: this.on, local: this.local, yaw, pitch: state.pitch, how: this.how, works: this.works || !!this.helper, sheet: this.mine.sheet ? this.row[17] : -1, lean: this.lean, sea: this.sea, by: this.besideHer() }) };
  }

  besideHer() {
    if (this.on !== 'sea' || !this.touched) return null;
    const [x, z] = this.frame.here(...this.sea), local = flat(this.pose.in([x, this.pose.at[1], z]));
    return Deck$.Beside(local) ? local : null;
  }

  onceCarried(name, comes) {
    if (this[name] === undefined) {
      this[name] = null;
      comes().then((its) => (this[name] = its), () => (this[name] = undefined));
    }
    return this[name];
  }

  lived(key, came) {
    if (this.places[key]) Object.assign(this.places[key], came);
  }

  get fov() {
    return (this.page.tall() ? 76 : 64) + this.wide;
  }

  get wide() {
    return this.page.tall() ? 14 * this.sits : 2 * this.sits;
  }

  ends() {
    this.drops();
    this.worker.terminate();
    this.morning?.ends();
    this.looks.ends();
    this.ahead.ends();
    for (const id of ['oar-thumb', 'sheet-thumb']) this[id]?.remove();
  }

  drops() {
    this.away();
    for (const p of Object.values(this.places)) if (p.key !== this.first) p.drawn.leave();
    this.places = {};
    if (this.morning) this.morning.light = false;
    this.bringing = null;
  }

  away() {
    this.stops();
    Object.assign(this, { on: null, climb: null, sea: null, goesTo: null });
    this.others.clear();
    this.heard.quiet?.();
  }
}

export { Mate };
