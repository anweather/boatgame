// The three rumours on the walk's page: what each moment's clock says (the hour, who speaks when, what is there and when it is gone), told alike to every friend by how many seconds have gone, and what is drawn for it besides the place. Nothing is pointed at: no mark, no sound. The walk (main.js) asks here once a frame when a place's facts have a `rumour`.
import { hourIn } from './evening.js';
import { beatsOf, Hummed } from './talk.js';
import { lastsFor } from './words.js';
import { Aboard, Deck, Stern, wavesOf } from './deck.js';
import { FarPeak, breadfruit, scrap, thingsOf } from './peak.js';
import { Mouth, Start, Stops, Torch, hill, smokeFrom } from './hollow.js';
import { Goes, Least, Patience, Stays, Stopper, bucket, lampsAt, looksAt } from './deep.js';
import { patterned } from './stone.js';
import { Shape, Thing, soft } from './shapes.js';

const Day = 86400, Apart = 0.35, json = async (f) => {
  const r = await fetch(f);
  if (!r.ok) throw new Error(`${f} did not come: ${r.status}`);
  return r.json();
}, placedAt = ([x, y, z], yaw = 0, tips = 0) => {
  const s = Math.sin(yaw), c = Math.cos(yaw), t = Math.sin(tips), k = Math.cos(tips);
  return new Float32Array([c, 0, -s, 0, s * t, k, c * t, 0, s * k, -t, c * k, 0, x, y, z, 1]);
};

class Moment {
  constructor(page, said) {
    Object.assign(this, page, { said, from: Date.now() / 1000, set: 0, turn: 0, spoken: new Set(), rows: 0, left: null, also: [], after: [] });
  }

  get now() {
    return Date.now() / 1000;
  }

  get second() {
    return this.held?.second ?? this.set + this.now - this.from;
  }

  get clock() {
    return this.held?.clock ?? this.now % Day;
  }

  begins() {
    Object.assign(this, { from: this.now, set: 0 });
  }

  again() {
    Object.assign(this, { from: this.now, set: 0, turn: this.turn + 1, rows: 0, left: null, looked: undefined, taken: false });
    this.spoken.clear();
    this.state.wakes = this.drawn.town.facts.wakes ?? null;
    if (this.state.wakes) Object.assign(this.state, { yaw: this.state.wakes.yaw, pitch: this.state.wakes.pitch, low: 0.34, rises: null });
  }

  hour() {
    return hourIn(this.said, Math.max(0, this.second));
  }

  before(dt) {
    this.dt = dt;
    if (!this.state.held || this.held) this.state.t = this.state.want = this.hour();
    this.speaks();
  }

  speaks() {
    const { second } = this, talking = window.townTalk?.now, { life } = window.walk;
    for (const [i, s] of this.said.says.entries()) {
      if (this.spoken.has(i) || second < s.at) continue;
      if (second > s.at + 9) {
        this.spoken.add(i);
        continue;
      }
      const v = life?.all.find((o) => o.n === s.who);
      if (!talking || talking.life !== life || !v?.figure.head || talking.making.length) continue;
      this.spoken.add(i);
      const own = talking.own(v), made = beatsOf(s.text, talking.data.murmur, own?.[1] ?? 0, s.who * 31 + s.text.length);
      talking.making.push({ v, made, pen: talking.words.written(made.words), then: (m) => talking.words.says(v, m.page, Math.max(s.lasts ?? 0, lastsFor(s.text, m.seconds))), mine: null, softly: 1, at: performance.now(), sound: new Hummed(made.beats, { build: v.figure.build, seed: v.n + 11, sleepy: false }) });
    }
  }

  moves() {
    return false;
  }

  tells() {
    return { rumour: [Math.round(this.second * 100) / 100, this.turn, Math.round(this.rows * 100) / 100, this.left === null ? -1 : Math.round(this.left * 100) / 100, this.looks ? 1 : 0] };
  }

  heard([gone, turn, rows, left, looks]) {
    if (this.held) return;
    if (looks) this.looked = this.second;
    if (turn < this.turn || (turn === this.turn && gone < this.second + Apart)) {
      if (turn === this.turn) this.rows = Math.max(this.rows, rows);
      return;
    }
    if (turn > this.turn) this.spoken.clear();
    Object.assign(this, { set: gone, from: this.now, turn, rows: turn > this.turn ? rows : Math.max(this.rows, rows), left: left < 0 ? null : left });
  }

  shows() {
    const kept = { draw: (all) => (this.all = all) };
    return { also: [kept, ...this.also] };
  }

  ended() {
    for (const o of this.after) o(this.all, this.drawn.counted);
  }

  uses() {}

  ends() {
    delete this.together.makes;
  }
}

class Dawn extends Moment {
  async made() {
    const { drawn: { gl, town }, solid, said, small } = this, [x, z] = said.tree, tree = breadfruit([x, town.heightAt(x, z), z], { toward: said.toward, small }), { wood, leaves } = thingsOf(gl, tree), { cloth, cord } = scrap(), cell = { lo: [x - 6, 0, z - 6], hi: [x + 6, 30, z + 6] };
    solid.binned(cell, new Thing(gl, tree.solid).triangles());
    const gathers = solid.gathers.bind(solid);
    solid.gathers = () => {
      gathers();
      solid.wide.push(cell);
    };
    solid.wide.push(cell);
    town.facts.ladders = [tree.ladder];
    this.peak = new FarPeak(gl, await json('peak.json'));
    this.scrap = [new Thing(gl, cloth, 'TWOSIDED'), new Thing(gl, cord)];
    this.scrap[0].smooth = 0.45;
    this.tree = tree;
    this.also = [this.peak, wood, leaves, ...this.scrap];
    const kas = tree.on(1.92, -0.35);
    for (const h of ['noon', 'dusk']) for (const p of town.facts.life[h]) if (p.n === said.climber) p.at = kas;
    return this;
  }

  shows() {
    const { said, second, clock, drawn: { town } } = this, [a, b] = said.fades, [x, z] = said.scrap.at, [dx, dz] = said.scrap.sea;
    this.peak.shown = soft((second + 6) / 6) * (1 - soft((second - a) / (b - a)));
    const wash = 0.5 + 0.5 * Math.sin(clock * 0.82), far = 0.55 * wash, px = x + dx * far, pz = z + dz * far, y = Math.max(town.heightAt(px, pz), town.facts.water + 0.02 + 0.03 * Math.sin(clock * 1.7)) + 0.012;
    for (const t of this.scrap) {
      t.shows = second > said.scrap.from;
      t.body = placedAt([px, y, pz], Math.atan2(dx, dz) + 0.5 + 0.16 * Math.sin(clock * 0.82 + 1), 0.05);
    }
    return super.shows();
  }
}

class AtSea extends Moment {
  aboard = true;

  launched(more) {
    this.origin = [this.said.at[0], 0, this.said.at[1]];
    this.deck = new Deck({ drawn: this.drawn, small: this.small, at: this.said.at, ...more });
    this.together.makes = (folk, who) => new Aboard(folk, who, this.deck, this.origin);
  }

  before(dt) {
    super.before(dt);
    this.floats(dt);
    this.deck.step(dt, this.clock);
    this.body.at = this.deck.stood();
    this.body.stands = true;
  }

  floats() {}

  moves(dt, vx, vz) {
    this.deck.walks(dt, vx, vz);
    this.body.at = this.deck.stood();
    this.state.high = this.body.at[1];
    this.state.air = 0;
    return true;
  }

  feet() {
    return this.deck.stood();
  }

  get roll() {
    return this.deck.pose.axes[1];
  }

  tells() {
    return { ...super.tells(), at: this.deck.feet.map((v, k) => Math.round((v + this.origin[k]) * 1000) / 1000) };
  }

  shows(eye, way) {
    const { also } = super.shows();
    return { also: [...also, this.deck.raft], deep: this.deck.water };
  }
}

class Noon extends AtSea {
  async made() {
    const { drawn, small } = this, { gl } = drawn, { far, near, cave } = hill(small);
    this.launched({ told: await json('raft.json'), waves: wavesOf(0.62, 0.3), calm: 0.3, kinds: ['CAVED'], lantern: true });
    this.rock = [far, near, cave].map((s) => new Thing(gl, s, 'ROCK'));
    const [broken, hollows, grains] = ['broken', 'hollows', 'grain'].map((k) => patterned(gl, k));
    gl.enable(gl.DEPTH_TEST);
    for (const t of this.rock) t.stone = { broken, hollows, grains };
    this.torch = new Torch(gl);
    this.also = [...this.rock, this.torch];
    this.after = [(all, counted) => this.torch.burns(all, counted)];
    drawn.town.facts.smokes = Array.from({ length: 22 }, (_, i) => [...smokeFrom(), 1.5 + i * 0.035, 196 + i * 1.7, 0.26, 0.8, 0, ((i * 0.618) % 1) / 21]);
    drawn.drop(drawn.smokes);
    drawn.smokes = drawn.smokeLaid(drawn.town);
    drawn.smokeWay = [0.8, 0.45];
    return this;
  }

  floats(dt) {
    const { deck, state } = this, { feet } = deck, most = Mouth[1] - Start + Stops;
    if (this.held?.rows !== undefined) this.rows = this.held.rows;
    else if (this.taken) this.rows = Math.min(most, this.rows + deck.rows(dt, state.sat ? 0 : Math.max(0, this.pulls ?? 0) * soft((most - this.rows) / 6 + 0.15), this.clock));
    else deck.speed *= Math.exp(-dt * 0.4);
    if (!this.taken && deck.speed > 0.02) this.rows = Math.min(most, this.rows + deck.speed * dt);
    if (this.taken) deck.feet = feet.map((v, k) => v + ([Stern[0], 0.02, Stern[1]][k] - v) * (1 - Math.exp(-dt * 6)));
    this.pulls = 0;
    this.z = this.rows + Start;
    deck.at = [Mouth[0], this.z];
  }

  moves(dt, vx, vz) {
    if (!this.taken) return super.moves(dt, vx, vz);
    this.pulls = this.state.ahead ?? 0;
    if (this.pulls < -0.3) this.taken = false;
    this.body.at = this.deck.stood();
    this.state.high = this.body.at[1];
    return true;
  }

  uses() {
    const { feet } = this.deck;
    if (!this.taken && Math.hypot(feet[0] - Stern[0], feet[2] - Stern[1]) > 1.4) return false;
    this.taken = !this.taken;
    return true;
  }

  shows(eye, way) {
    const z = eye[2] - Mouth[1], leans = 0.95 * soft((z + 9) / 14), dark = soft((z - 1) / 9), f = way, l = Math.hypot(f[0], f[2]) || 1, r = [f[2] / l, 0, -f[0] / l], { torch, deck } = this, thick = [0.012 * Math.sin(this.clock * 0.7), 0, 0.02 * Math.sin(this.clock * 0.9)];
    torch.holds({ eye, f, r }, this.held ? 1 : this.dt, [0.72 * leans + thick[0], 0, 0.62 * leans + thick[2]], dark, this.clock, deck.speed);
    for (const t of this.rock) t.torch = torch.light;
    deck.raft.near = { lantern: torch.light, covered: 1 - 0.985 * soft((this.z - Mouth[1]) / 9) };
    deck.water.more = { calm: 0.3, torch: torch.light, caveAt: [Mouth[0], 0, Mouth[1] - 1, 10] };
    return super.shows(eye, way);
  }
}

class Night extends AtSea {
  async made() {
    const { drawn, small } = this, { gl } = drawn, { pail, bow } = bucket(), lamp = new Shape(), line = new Shape();
    this.launched({ told: await json('raft.json'), waves: wavesOf(0.8, 1.1), calm: 0.42, kinds: ['LAMPED'], lantern: true, turn: -14 });
    lamp.turned([0, 0, 0], [[0.02, 0], [0.075, 0.01], [0.085, 0.05], [0.05, 0.085], [0.02, 0.09]], [0.32, 0.17, 0.08], 10);
    lamp.turned([0, 0.09, 0], [[0.004, 0], [0.013, 0.014], [0.009, 0.036], [0.001, 0.058]], [9, 4.6, 1.3], 7);
    const slack = new Shape();
    slack.tube(Array.from({ length: 12 }, (_, i) => [0.012 * Math.sin(i * 0.8), 0.62 - i * 0.12, 0.05 + 0.1 * Math.sin(Math.min(1.5, i * 0.35))]), 0.013, [0.42, 0.33, 0.2], 6);
    const taut = new Shape();
    taut.tube(Array.from({ length: 16 }, (_, i) => [0.012 * Math.sin(i * 0.8), 0.66 - i * 0.03 - 0.0105 * i * i, i * 0.19]), 0.013, [0.42, 0.33, 0.2], 6);
    this.ropes = [new Thing(gl, slack), new Thing(gl, taut)];
    line.tube(Array.from({ length: 34 }, (_, i) => [0.075 * Math.cos(i * 0.62) * 0.62, 0.6 - i * 0.0042, 0.075 * 0.62 * Math.sin(i * 0.62)]), 0.012, [0.42, 0.33, 0.2], 5);
    line.tube([[0, -0.1, 0], [0, 0.3, 0], [0.01, 0.72, 0]], (u) => 0.036 - 0.004 * u, [0.3, 0.2, 0.11], 7);
    Object.assign(this, { lamp: new Thing(gl, lamp), line: new Thing(gl, line), pail: [new Thing(gl, pail), new Thing(gl, bow, 'TWOSIDED')] });
    this.pail[1].smooth = 0.05;
    this.also = [this.lamp, this.line, ...this.ropes, ...this.pail];
    return this;
  }

  hour() {
    if (this.left === null) return this.said.marks[0][1];
    return hourIn(this.said, this.second - this.left - Goes);
  }

  sees(eye, way) {
    if (this.held || this.left !== null) return;
    const { second } = this;
    this.looks = looksAt(eye, way, this.lights[Stopper].at.map((v, k) => v + (k === 1 ? 0 : [this.deck.at[0], 0, this.deck.at[1]][k])), second);
    if (this.looks || second < Stays + 7) this.looked = second;
    if (second > Stays + 7 + Least && second - this.looked > Patience) this.left = second;
  }

  before(dt) {
    if (this.held) this.left = this.held.left ?? null;
    super.before(dt);
    const singer = window.walk.life?.all.find((v) => v.n === this.said.singer);
    if (!singer) return;
    singer.stands = this.deck.pose.out(this.said.seat);
    singer.turn = this.deck.pose.yaw + this.said.turned;
  }

  shows(eye, way) {
    const { second, deck } = this, { pose } = deck;
    this.lights = lampsAt(second, this.held, this.left);
    this.sees(eye, way);
    const shine = this.left === null ? 1 : 1 - soft((second - this.left - Goes - 6) / 6), at = pose.out(this.said.lamp), light = [at[0], at[1] + 0.13, at[2], 0.5 * shine * (0.94 + 0.06 * Math.sin(this.clock * 8.3) * Math.sin(this.clock * 3.1))], deep = new Float32Array(28), swings = 0.05 * Math.sin(this.clock * 1.3), bowAt = pose.out([0.6, 0, 1.76]);
    this.lights.forEach(({ at: p, much }, i) => deep.set([p[0] + deck.at[0], p[1], p[2] + deck.at[1], much * 1.5], i * 4));
    deck.water.more = { calm: 0.42, deepLamps: deep };
    deck.raft.near = { lantern: light, covered: 1 };
    this.lamp.body = placedAt(at);
    this.line.body = placedAt(bowAt);
    this.line.torch = this.lamp.torch = light;
    const tied = this.left !== null && second > this.left + Goes + 3;
    for (const [i, t] of this.ropes.entries()) Object.assign(t, { body: this.line.body, torch: light, shows: tied === !!i });
    for (const t of this.pail) {
      t.shows = tied;
      t.body = placedAt([bowAt[0], bowAt[1] + 0.02, bowAt[2] + 0.5], 2.6 + swings, swings);
    }
    return super.shows(eye, way);
  }
}

const Kinds = { dawn: Dawn, noon: Noon, night: Night };

export const rumourOf = (page, said) => new Kinds[said.kind](page, said).made();
