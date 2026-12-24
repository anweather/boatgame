// The first ten minutes on the page, from waking to the hand raised on the dock, laid round the crossing (sail.js calls it and knows nothing more of it): lying under the palm, the raft's parts in one's hands, the squall that takes the mast, the oars, and somebody at the dock. What a hand finds, what the frame takes, when the squall comes and who raises a hand are the game's own rules (begins.js, sails.js); here they are asked, drawn, heard and counted. #was leaves out the mends that the strangers brought, as the game is without them; #watched shows whoever watches what was done when.
import { Beach$, Greeter$ } from './begins.js';
import { BeachSeen } from './beachseen.js';
import { atHour, dayOf, hourOf } from './day.js';
import { Ring } from './ring.js';
import { Watched } from './watched.js';

const said_ = location.hash, was = said_.includes('was'), watches = said_.includes('watched'), Lies = 0.34, Rises = 2.6, Wakes = [160, 181.9], LooksUp = { yaw: 3.66, pitch: 1.02 };
const soft = (v) => (v <= 0 ? 0 : v >= 1 ? 1 : v * v * (3 - 2 * v)), Mended = !was, RowSeat = [0, -0.45], Oars = [[-1.05, 0.25, -0.5], [1.05, 0.25, -0.5]], Grip = [0.12, 0.45, -1.5];
const Line = 'It takes everybody\u2019s first mast.';

export const dawns = !said_.includes('crossing');
export { dayOf };

export class Morning {
  static async begun(all) {
    const told = await (await fetch('begins.json')).json();
    return new Morning(all, told);
  }

  constructor(all, told) {
    const { cay, me, raft, worker, crossing } = all;
    Object.assign(this, all, { told, ring: new Ring(), watched: new Watched(), lying: true, rises: null, hand: null, closes: false, whole: false, stands: null, trip: null, broke: null, greets: -1, met: null, walked: 0, gone: 0 });
    this.beach = Beach$.make(told.laid, told.site[0], told.site[1], told.thick, told.length, told.mastForward, Float32Array.from(told.lie));
    this.beach.groundAt = (x, z) => cay.town.heightAt(x, z);
    this.greeter = Greeter$.make();
    this.seen = new BeachSeen(cay.drawn.gl, raft, told);
    cay.body.set(Wakes[0], undefined, Wakes[1]);
    Object.assign(me, LooksUp, { high: cay.body.at[1] });
    worker.postMessage({ squalls: crossing.home.dockHead });
    if (watches) addEventListener('keydown', (e) => e.code === 'KeyL' && this.watched.strip());
  }

  get draws() {
    return this.whole ? this.raft : this.seen;
  }

  get light() {
    return atHour(hourOf(this.state.begun ? this.gone : 0));
  }

  get carries() {
    return this.beach.held >= 0;
  }

  eye() {
    const { me, cay } = this, [x, , z] = cay.body.at, low = this.lying ? Lies : Lies + (0.8 - Lies) * soft(this.rises * 2.2) + 0.8 * soft(this.rises * 2.2 - 1.2);
    return { eye: [x, cay.body.at[1] + low, z], way: [Math.sin(me.yaw) * Math.cos(me.pitch), Math.sin(me.pitch), Math.cos(me.yaw) * Math.cos(me.pitch)], fov: this.fov() };
  }

  wakes(dt, [vx, vz]) {
    const { me, state } = this;
    if (this.lying && (vx || vz || me.jumped)) {
      Object.assign(this, { lying: false, rises: 0, from: { yaw: me.yaw, pitch: me.pitch } });
      this.watched.did('up');
    }
    if (!this.lying) {
      const was_ = soft(this.rises * 1.5);
      this.rises += dt / Rises;
      const by = soft(this.rises * 1.5) - was_, { yaw, pitch } = this.from;
      me.yaw += Math.atan2(Math.sin(-yaw), Math.cos(yaw)) * by;
      me.pitch += (-0.08 - pitch) * by;
      if (this.rises >= 1) {
        state.held = this.rises = null;
        me.jumped = false;
        return;
      }
    }
    state.held = this.eye();
  }

  screen(p) {
    const s = this.here().drawn.seen;
    if (!s) return null;
    const w = s[3] * p[0] + s[7] * p[1] + s[11] * p[2] + s[15];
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

  pressed(e) {
    if (this.lying || this.rises !== null) return false;
    const at = document.pointerLockElement ? [innerWidth / 2, innerHeight / 2] : [e.clientX, e.clientY], greets = this.greets >= 0 && this.handAt && Math.hypot(at[0] - this.handAt[0], at[1] - this.handAt[1]) < (this.touch ? 90 : 110);
    if (greets) {
      this.hand = { id: e.pointerId, at, raises: true };
      return !document.pointerLockElement && this.touch;
    }
    if (this.whole || this.me.on === 'raft') return false;
    if (this.touch && !this.carries) {
      let least = 64;
      for (let i = 0; i < this.beach.things.length; i++) {
        if (this.beach.said[i * 9 + 7] === 2) continue;
        for (const p of this.lineOf(i)) {
          const s = this.screen(p);
          if (s) least = Math.min(least, Math.hypot(s[0] - at[0], s[1] - at[1]));
        }
      }
      if (least >= 64) return false;
    }
    if (this.hand) {
      if (this.touch && !this.me.stick) {
        this.me.stick = { id: e.pointerId, x0: e.clientX, y0: e.clientY, x: e.clientX, y: e.clientY, from: e.timeStamp, far: 0 };
        return true;
      }
      return false;
    }
    this.hand = { id: e.pointerId, at, x: e.clientX, y: e.clientY };
    this.closes = true;
    return this.touch;
  }

  moved(e) {
    this.cursor = [e.clientX, e.clientY];
    if (this.hand?.id !== e.pointerId || !this.touch) return false;
    if (this.carries) this.turnBy(e.clientX - this.hand.x, e.clientY - this.hand.y, 0.0062);
    else this.hand.at = [e.clientX, e.clientY];
    Object.assign(this.hand, { x: e.clientX, y: e.clientY });
    return true;
  }

  lifted(e) {
    if (this.hand?.id === e.pointerId) this.hand = null;
  }

  step(dt, wish) {
    const { me, state, watched } = this;
    if (state.begun) this.gone += dt;
    if (this.lying || this.rises !== null) this.wakes(state.begun ? dt : 0, state.begun ? wish : [0, 0]);
    if (!state.begun || !this.here().drawn.basis) return;
    if (!this.lying) this.walked += Math.hypot(...wish) * dt;
    if (!this.whole) this.hands(dt);
    else this.aboard(dt);
    this.squall(dt);
    this.dock(dt);
    this.taught();
    const at = me.on === 'raft' ? state.pose.out(me.local) : this.here().body.at;
    if (!this.done) watched.step(dt, this.here().frame.world(at[0], at[2]), this.where());
  }

  where() {
    const { me, state, beach } = this;
    if (this.lying) return 'lying under the palm';
    if (me.on === 'home') return this.greets >= 0 ? 'before somebody with a hand raised' : 'on the dock or in the village';
    if (me.on === 'raft') return me.rows ? 'at the oars' : me.holds ? 'at the steering oar' : this.broke !== null ? 'on the raft without a mast' : state.sailed ? 'on the raft at sea' : 'on the raft at the beach';
    return this.whole ? 'on the beach beside the whole raft' : this.carries ? `with ${beach.things[beach.held].kind === 1 ? 'a log' : 'the mast'} in their hands` : beach.looked >= 0 ? 'looking at a part of the raft' : 'on the cay';
  }

  hands(dt) {
    const { me, beach, watched, state } = this, afoot = me.on === 'cay' && !this.lying && this.rises === null, { eye, way } = this.ray(this.carries ? [innerWidth / 2, innerHeight / 2] : this.aims()), level = Math.max(-0.12, state.pose.at[1] - 0.05), logs = beach.raft.LogsPlaced, early = beach.tooEarly, held = beach.held;
    beach.Step(...eye, ...way, (me.yaw * 180) / Math.PI, this.closes, !!this.hand, afoot, level, dt);
    this.closes = false;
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
      this.whole = true;
      this.stands = 0;
      watched.did('mast');
      this.ring.gaps([]);
      this.ring.on(null);
      return;
    }
    Object.assign(this.seen, { logs: beach.raft.LogsPlaced, level, things: beach.things.map((x, i) => {
      const q = beach.said.slice(i * 9, i * 9 + 7), line = this.lineOf(i), foot = Math.max(-1, this.cay.town.heightAt(q[0], q[2]));
      return { q, at: [q[0], q[1], q[2]], way: line[4].map((v, k) => (v - line[2][k]) / 1.9), foot, state: beach.said[i * 9 + 7], mast: x.kind === 2 };
    }) });
    const v = beach.on, shown = beach.looked >= 0 || (this.carries && beach.lays), gaps = [];
    this.ring.on(shown ? this.screen([v.x, v.y, v.z]) : null, this.carries ? 'plus' : Mended && !beach.hand.Knows ? (this.touch ? 'finger' : 'mouse') : null);
    if (beach.ShowsGaps(this.cay.body.at[0], this.cay.body.at[2]))
      for (let i = beach.raft.LogsPlaced; i < 6; i++) for (let k = -2; k <= 2; k++) {
        const p = beach.PlaceOf(i, k * 0.18);
        gaps.push(this.screen([p.x, p.y, p.z]));
      }
    this.ring.gaps(gaps);
  }

  aboard(dt) {
    const { me, state, raft, water, watched } = this;
    if (this.stands !== null) {
      this.stands += dt / 1.5;
      raft.fallen = 1.35 * (1 - soft(this.stands));
      if (this.stands >= 1) this.stands = null;
    }
    if (me.on === 'raft') watched.did('aboard');
    if (me.holds && !me.rows) watched.did('oar');
    if (state.sailed && Math.hypot(state.said[7], state.said[9]) > 0.8 && watched.did('off')) water.readies();
    if (me.on !== 'raft' || me.holds || me.climb) return void this.ring.on(null);
    const row = this.broke !== null, spots = row ? Oars : [Grip], near = spots.map((p) => this.screen(state.pose.out(p))).filter(Boolean).sort((a, b) => Math.hypot(a[0] - innerWidth / 2, a[1] - innerHeight / 2) - Math.hypot(b[0] - innerWidth / 2, b[1] - innerHeight / 2))[0];
    this.spot = near;
    this.ring.on(near, row ? 'oars' : 'tiller');
  }

  takes() {
    const { me, state } = this;
    if (this.broke === null || me.on !== 'raft' || me.holds) return false;
    Object.assign(me, { holds: true, rows: true, stick: null, sits: 0 });
    Object.assign(me, { yaw: state.pose.yaw, pitch: -0.02 });
    return true;
  }

  get seat() {
    return this.me.rows ? RowSeat : null;
  }

  oars(keys) {
    if (!this.me.rows) return [0, 0];
    const has = (...k) => (k.some((c) => keys.has(c)) ? 1 : 0), of = (t) => (t ? Math.max(-1, Math.min(1, (t.y0 - t.y) / 46)) : 0), { oar, sheet } = this.thumbs, ahead = has('KeyW', 'ArrowUp') - has('KeyS', 'ArrowDown') + (of(oar) + of(sheet)) / 2, turn = has('KeyD', 'ArrowRight') - has('KeyA', 'ArrowLeft') + (of(oar) - of(sheet)) / 2;
    if (ahead || turn) this.watched.did('rowed');
    return [ahead, turn];
  }

  squall(dt) {
    const { me, state, raft, water, watched } = this, s = state.trip, broken = state.said[31] > 0.5;
    if (s && s[0]) {
      const place = this.here().frame, at = [s[2], s[3]];
      water.squall = s[5] > 0 ? { at: [...at, s[4], s[5]], way: [s[6], s[7], s[8], s[9]] } : null;
      watched.did('band');
      this.creaks(s[11], s[1]);
      if (s[10] && me.on === 'raft' && !me.holds && !this.thrown) this.falls(place, [s[6], s[7]]);
    }
    if (broken && this.broke === null) {
      this.broke = 0;
      Object.assign(me, { holds: false, sheeted: false });
      this.thumbs.oar = this.thumbs.sheet = null;
      watched.did('broke');
      this.noise('breaks');
      this.leans = state.said[13] * raft.pose.axes[0][0] + state.said[15] * raft.pose.axes[0][2] > 0 ? 1 : -1;
    }
    if (this.broke !== null) {
      this.broke = Math.min(1, this.broke + dt / 0.9);
      raft.fallen = -this.leans * 1.22 * this.broke * this.broke;
    }
  }

  falls(frame, downwind) {
    const { me, state, home, watched } = this, place = this.here(), [x, , z] = state.pose.out(me.local), way = frame.way(...downwind), at = [x + way[0] * 2.4, z + way[1] * 2.4];
    this.thrown = true;
    place.body.at = [at[0], -1, at[1]];
    Object.assign(place.body, { up: 0, stands: false, swims: true, kept: null });
    Object.assign(me, { on: place === home ? 'home' : 'cay', high: -0.4, climb: { from: state.pose.out([me.local[0], 1.6, me.local[2]]), u: 0 }, raftYaw: null });
    watched.did('sea');
    this.noise('splash');
  }

  dock(dt) {
    const { me, state, home, watched, greeter } = this;
    if (me.on === 'home' && !home.body.swims && home.body.stands && home.body.at[1] > 0.2) watched.did('dock');
    if (!home.life || this.here() !== home) return;
    const at = me.on === 'raft' ? state.pose.out(me.local) : home.body.at, folk = home.life.all.filter((v) => !v.way && v.last && Math.hypot(v.last[0] - at[0], v.last[2] - at[2]) < 14);
    if (!Mended) return;
    greeter.Clear();
    for (const v of folk) greeter.Stands(v.last[0], v.last[2], v.kind === 'stand' || v.kind === 'keep');
    const who = greeter.Step(at[0], at[2], !!this.hand?.raises), one = who >= 0 ? folk[who] : null;
    if (this.met) this.nods(dt);
    if (greeter.rule.Met && !this.met) {
      this.met = { v: one, t: 0 };
      this.greets = -1;
      watched.did('met');
      this.ring.on(null);
      return;
    }
    if (this.met) return;
    this.greets = who;
    this.handAt = null;
    if (!one) return void (me.on === 'home' && this.ring.on(null));
    this.acts(one, 'hailing, standing', at);
    const f = one.figure, hail = f.folk.act['hailing, standing'];
    if (f.now === hail.i) f.time = this.highest(f, hail);
    const hand = one.figure.hands?.reduce((a, b) => (a[1] > b[1] ? a : b));
    this.handAt = hand && this.screen([hand[0], hand[1] + 0.08, hand[2]]);
    if (!me.holds) this.ring.on(this.handAt, this.touch ? 'finger' : 'mouse');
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

  nods(dt) {
    const { met, me, state, home } = this, { v } = met, at = me.on === 'raft' ? state.pose.out(me.local) : home.body.at;
    met.t += dt;
    if (!v) return;
    this.acts(v, met.t < 2.2 ? 'nodding, standing' : met.t < 9 ? 'talking, standing' : 'standing easy', at);
    this.ring.says(this.screen([v.figure.head[0], v.figure.head[1] + 0.35, v.figure.head[2]]), met.t > 1.6 && met.t < 9 ? Line : null);
    if (met.t > 11 && !this.done) {
      this.done = true;
      if (watches) {
        document.exitPointerLock?.();
        this.watched.strip();
      }
    }
  }

  taught() {
    const { me, touch } = this, rows = me.rows, keys = touch ? null : 'yes';
    this.ring.holds(...(!me.holds ? [null, null] : rows ? (touch ? [{ mark: 'oars', ways: 'up' }, { mark: 'oars', ways: 'up' }] : [{ mark: 'oars', ways: 'side up', keys: 'WASD' }, null]) : touch ? [{ mark: 'tiller', ways: 'side' }, { mark: '', ways: 'up' }] : [{ mark: 'tiller', ways: 'side', keys: keys && 'AD' }, { mark: '', ways: 'up', keys: 'WS' }]));
    this.ring.walks(Mended && this.gone > 5 && this.walked < 2.5 && me.on === 'cay' ? (touch ? 'thumb' : 'WASD') : null);
  }

  noise(what) {
    const on = this.heard.on;
    if (!on || on.state === 'suspended') return;
    const now = on.currentTime, [at, falls, long, loud, kind] = { takes: [300, 180, 0.12, 0.16, 'lowpass'], falls: [150, 60, 0.3, 0.6, 'lowpass'], 'goes in': [420, 110, 0.5, 0.7, 'lowpass'], breaks: [2600, 160, 0.9, 1.4, 'bandpass'], splash: [900, 300, 1.2, 0.9, 'lowpass'] }[what], n = Math.floor(on.sampleRate * long), b = on.createBuffer(1, n, on.sampleRate), d = b.getChannelData(0), from = on.createBufferSource(), f = on.createBiquadFilter(), g = on.createGain();
    for (let i = 0; i < n; i++) d[i] = (Math.random() * 2 - 1) * Math.exp((-5 * i) / n);
    from.buffer = b;
    f.type = kind;
    f.frequency.setValueAtTime(at, now);
    f.frequency.exponentialRampToValueAtTime(falls, now + long);
    g.gain.value = loud;
    from.connect(f).connect(g).connect(on.destination);
    from.start();
  }

  creaks(strain, since) {
    const much = this.broke !== null ? 0 : Math.max(strain, since > -8 && since < 0 ? 0.25 + 0.5 * (since + 8) / 8 : 0);
    this.creaked = (this.creaked ?? 0) - 1 / 60;
    const on = this.heard.on;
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
