// The people by the fire as bodies: who sits, who stands, what the one who speaks does with their hands and the ones who listen with their heads, how somebody shows that they have been looked at (a turn of the head and a lift of the chin), how they answer a raised hand with their own, and one's own body with its hand.
import { Figure, RunStride, Stride } from './walk/people.js';
import { luck, turnTo } from './round.js';

const Does = {
  sit: { says: ['talking, on a seat', 'talking, on a seat', 'shrugging, on a seat', 'telling them no, on a seat'], waits: ['hands in the lap, on a seat', 'hands on the knees, on a seat', 'a cup in the hand, on a seat', 'elbows on the knees'] },
  floor: { says: ['talking, on the ground'], waits: ['hands in the lap, on the ground', 'arms round the knees, knees up'] },
  stand: { says: ['talking, standing', 'talking, standing', 'shrugging, standing', 'pointing the way, standing'], waits: ['listening, standing', 'hands on the hips, standing', 'standing easy'] },
};
const Changes = 0.5, Lift = 0.34, LiftFor = 0.7, HailFor = 1.7;
const clamp = (v, lo = 0, hi = 1) => Math.max(lo, Math.min(hi, v)), soft = (u) => ((u = clamp(u)), u * u * (3 - 2 * u)), eased = (dt, by) => 1 - Math.exp(-dt * by);

function wearsOf(folk, who) {
  const build = folk.builds.findIndex((b) => b.name === who.b), wears = [...who.w];
  wears[5] = wears[6] = who.w[5];
  return [build, wears];
}

export class Cast {
  constructor(folk, people, faces, floorAt) {
    this.people = people;
    for (const p of people) {
      const who = faces[p.n], [build, wears] = wearsOf(folk, who), up = p.at[1] ?? floorAt(p.at[0], p.at[2]);
      p.figure = new Figure(folk, build, wears, { hat: !!who.hat, face: who.f, size: who.z });
      p.stands = [p.at[0], up, p.at[2]];
      Object.assign(p.figure, { at: p.stands, yaw: p.turn, lit: 0 });
      p.kindNow = p.kind;
      p.last = p.stands;
      p.vel = [0, 0, 0];
      p.head = [p.stands[0], up + (p.kind === 'stand' ? 1.55 : p.kind === 'sit' ? 1.15 : 0.8), p.stands[2]];
      p.hang = [...p.head];
      p.wait = null;
    }
  }

  act(p, round) {
    const line = round.speaking(p), does = Does[p.kind];
    if (line) {
      if (p.wait !== line.id) {
        p.wait = line.id;
        const no = /^No\b/.test(line.text) && does.says.find((a) => a.startsWith('telling them no'));
        p.does = no || does.says[Math.floor(luck(p.n, line.id, 3) * does.says.length)];
        p.doesFor = p.figure.folk.act[p.does].loops ? Infinity : p.figure.folk.act[p.does].seconds;
        p.doesAt = round.now;
      } else if (round.now - p.doesAt > p.doesFor) p.does = does.says[0];
      return p.does;
    }
    const beat = `w${Math.floor((round.now + p.n * 3.1) / 9)}`;
    if (p.wait !== beat) [p.wait, p.does] = [beat, does.waits[Math.floor(luck(p.n, Math.floor((round.now + p.n * 3.1) / 9), 4) * does.waits.length)]];
    if (round.mine?.who === p) return does.waits[0];
    return p.does;
  }

  step(dt, round, me, lights) {
    for (const p of this.people) {
      const f = p.figure, name = this.act(p, round), one = f.folk.act[name], mine = round.mine?.who === p;
      f.does(name, one.loops ? luck(p.n, 12) * 5 : 0, p.seat);
      f.time += dt;
      if (f.share < 1) {
        f.wasTime += dt;
        f.share = Math.min(1, f.share + dt / Changes);
      }
      const things = f.folk.acts[f.now];
      f.things = things.thing + things.other * 16;
      const eyes = me.eye, talker = p.circle && round.lines.find((l) => l.circle === p.circle && !round.over(l)), line = round.speaking(p);
      const at = mine || p.minds ? eyes : line ? (line.to === 'me' ? eyes : line.to.head) : talker ? talker.who.head : null;
      const way = at ? Math.atan2(at[0] - p.stands[0], at[2] - p.stands[2]) : p.turn, bends = p.kind === 'stand' ? (mine ? 9 : 0.35) : mine ? 0.7 : 0.25, body = p.turn + clamp(turnTo(p.turn, way), -bends, bends) * (at ? 1 : 0);
      f.yaw += turnTo(f.yaw, body) * eased(dt, 4);
      let yaw = 0, pitch = 0;
      if (at) {
        yaw = clamp(turnTo(f.yaw, Math.atan2(at[0] - p.head[0], at[2] - p.head[2])), -1.2, 1.2);
        pitch = clamp(Math.atan2(at[1] - p.head[1], Math.hypot(at[0] - p.head[0], at[2] - p.head[2])), -0.5, 0.55);
      }
      f.headYaw += (yaw - f.headYaw) * eased(dt, 7);
      const lifts = p.sees !== null && round.now - p.sees < LiftFor ? Math.sin((Math.PI * (round.now - p.sees)) / LiftFor) : 0, nods = line ? 0.05 * Math.sin(round.now * 5.1) * Math.sin(round.now * 1.7) : 0;
      p.pitch = (p.pitch ?? 0) + (pitch - (p.pitch ?? 0)) * eased(dt, 7);
      f.headPitch = p.pitch + lifts * Lift + nods;
      const since = round.now - (p.hails ?? -99), hail = f.folk.act['hailing, standing'];
      f.over = since < HailFor ? hail.i : -1;
      f.overTime = Math.min(since * 1.25, hail.seconds * 0.55);
      f.overShare = since < HailFor ? soft(since / 0.35) * soft((HailFor - since) / 0.45) : 0;
      f.mouth = line ? this.mouth(line, round.now) : 0;
      const lit = lights === p ? 1 : 0;
      f.lit += (lit - f.lit) * eased(dt, 5);
      if (f.head) p.head = f.head;
      for (let k = 0; k < 3; k++) p.hang[k] += (p.head[k] - p.hang[k]) * eased(dt, 1.6);
      if (!p.settled && f.head) [p.settled, p.hang] = [true, [...f.head]];
    }
    return this.people.map((p) => p.figure);
  }

  mouth(line, now) {
    const t = now - line.from, b = line.beats.find((o) => t >= o.at && t < o.at + o.seconds);
    return b ? Math.sin((Math.PI * (t - b.at)) / b.seconds) * (0.55 + 0.45 * Math.min(1, b.loud)) : 0;
  }
}

const Upper = 18, Fore = 19, Palm = 20;
const less = (a, b) => a.map((v, i) => v - b[i]), plus = (a, b, k = 1) => a.map((v, i) => v + b[i] * k), dot = (a, b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2], unit = (a) => plus([0, 0, 0], a, 1 / (Math.hypot(...a) || 1)), cross = (a, b) => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]];

export class Own {
  constructor(folk, who) {
    const [build, wears] = wearsOf(folk, who), f = new Figure(folk, build, wears, { size: 1 });
    Object.assign(this, { figure: f, hand: 0, phase: 0, joints: f.frame.joints });
    f.lit = 0;
    f.lay = (into, row) => {
      Figure.prototype.lay.call(f, into, row);
      if (this.hand > 0.01) this.raises(into, row);
      return f;
    };
  }

  bone(into, row, i, [x, y], from, to) {
    const z = cross(x, y), a = this.joints[from];
    for (let r = 0; r < 3; r++) {
      const m = [x[r], y[r], z[r]];
      into.set([...m, to[r] - dot(m, a)], row + i * 12 + r * 4);
    }
  }

  raises(into, row) {
    const at = (i) => [0, 1, 2].map((r) => dot([0, 1, 2].map((c) => into[row + i * 12 + r * 4 + c]), this.joints[i]) + into[row + i * 12 + r * 4 + 3]), { ahead, right, up, eye } = this.view, u = soft(this.hand), low = at(Palm), wave = Math.sin(this.time * 7) * 0.09 * Math.exp(-this.held * 1.6), shoulder = at(Upper);
    const want = plus(plus(plus(eye, ahead, 0.42), right, 0.25 + wave * 0.35), up, -0.165), hand = plus(low, less(want, low), u), a = Math.hypot(...less(this.joints[Fore], this.joints[Upper])), b = Math.hypot(...less(this.joints[Palm], this.joints[Fore]));
    let to = less(hand, shoulder), far = Math.hypot(...to);
    if (far > (a + b) * 0.995) [to, far] = [plus([0, 0, 0], to, ((a + b) * 0.995) / far), (a + b) * 0.995];
    const wrist = plus(shoulder, to), way = unit(to), along = (a * a - b * b + far * far) / (2 * far), out = Math.sqrt(Math.max(0, a * a - along * along)), hint = plus([0, -1, 0], right, 0.5), bend = unit(plus(hint, way, -dot(hint, way))), elbow = plus(plus(shoulder, way, along), bend, out);
    const frame = (x, y) => [x, unit(plus(y, x, -dot(y, x)))], back = plus([0, 0, 0], ahead, -1), fingers = unit(plus(plus(unit(less(wrist, elbow)), up, 3 * u), right, wave * 3 * u));
    this.bone(into, row, Upper, frame(unit(less(elbow, shoulder)), plus([0, 0, 0], bend, -1)), Upper, shoulder);
    this.bone(into, row, Fore, frame(unit(less(wrist, elbow)), plus(back, up, 0.4)), Fore, elbow);
    this.bone(into, row, Palm, frame(fingers, plus(plus(back, right, 0.15), up, 0.8 * (1 - u))), Palm, wrist);
  }

  step(dt, { at, eye, yaw, pitch, moved, runs, hand }) {
    const f = this.figure, name = moved > 0.02 ? (runs ? 'chasing' : 'walking') : 'standing easy', one = f.folk.act[name], s = Math.sin(yaw), c = Math.cos(yaw), sp = Math.sin(pitch), cp = Math.cos(pitch);
    f.does(name, 0);
    f.share = Math.min(1, f.share + dt / 0.3);
    f.wasTime += dt;
    this.phase += moved / ((runs ? RunStride : Stride) * f.frame.share);
    f.time = moved > 0.02 ? this.phase * one.seconds : f.time + dt;
    f.at = [at[0] - s * 0.12, at[1], at[2] - c * 0.12];
    f.yaw = yaw;
    this.hand = clamp(this.hand + ((hand ? 1 : 0) - this.hand) * eased(dt, hand ? 11 : 7));
    this.held = hand ? (this.held ?? 0) + dt : 0;
    this.time = (this.time ?? 0) + dt;
    this.view = { eye, ahead: [s * cp, sp, c * cp], right: [c, 0, -s], up: [-s * sp, cp, -c * sp] };
    return f;
  }
}
