// Swimming under the water of a place that says `under`: the game's own swimming and breath (SailorSums, SailorDeeds: look down and swim to go down, let go and one rises, a breath lasts as long as the game says and the last of it takes one up), held off by the walls, the roofs and the reef; bubbles from one's own mouth, the dark that closes in, and what the ears have of it. In a pocket of air one breathes; where no way up is, one comes to again at the last air.
import { nearest } from './body.js';
import { SailorDeeds$, SailorSums$, Vector3$ } from './underrules.js';

const Deepest = 25, Stands = 1.6, Head = 0.16, Swim = 1.2, Haste = 1.9, Round = 0.32, Lost = 7, Shallow = 1.05, soft = (v) => ((v = Math.max(0, Math.min(1, v))), v * v * (3 - 2 * v));
const Bubbles = [[0.08, 1.65], [1.89, 1.6], [3.65, 1.4], [5.21, 1.6], [6.97, 1.4]], near = [0, 0, 0];

export class Heard {
  constructor() {
    const c = (this.context = new AudioContext()), n = c.sampleRate * 19, noise = c.createBuffer(1, n, c.sampleRate), d = noise.getChannelData(0);
    let brown = 0;
    for (let i = 0; i < n; i++) d[i] = (brown += (Math.random() * 2 - 1 - brown) * 0.06) * 2.2;
    for (let i = 0; i < 4000; i++) d[i] = d[i] * (i / 4000) + d[n - 4000 + i] * (1 - i / 4000);
    const from = c.createBufferSource();
    Object.assign(from, { buffer: noise, loop: true, loopEnd: 19 - 4000 / c.sampleRate });
    this.dull = c.createBiquadFilter();
    this.dull.type = 'lowpass';
    this.sea = c.createGain();
    this.sea.gain.value = 0;
    this.out = c.createGain();
    from.connect(this.dull).connect(this.sea).connect(this.out).connect(c.destination);
    from.start();
    this.fetched().catch((e) => console.error(e.message));
  }

  step(under, now, quiet) {
    const { context: c } = this, t = c.currentTime, swell = 0.7 + 0.3 * Math.sin(now * 0.7) * Math.sin(now * 0.23 + 1);
    this.out.gain.setTargetAtTime(quiet ? 0 : 1, t, 0.1);
    this.dull.frequency.setTargetAtTime(under ? 260 : 1500, t, under ? 0.05 : 0.1);
    this.sea.gain.setTargetAtTime((under ? 0.3 : 0.16) * swell, t, 0.15);
  }

  async fetched() {
    const text = await (await fetch('clip-bubbles.json')).json();
    this.bubbles = await this.context.decodeAudioData(Uint8Array.from(atob(text), (s) => s.charCodeAt(0)).buffer);
  }

  breath() {
    if (!this.bubbles) return;
    const c = this.context, s = c.createBufferSource(), dulls = c.createBiquadFilter(), g = c.createGain(), [from, long] = Bubbles[Math.floor(Math.random() * Bubbles.length)];
    s.buffer = this.bubbles;
    s.playbackRate.value = 0.8 + 0.3 * Math.random();
    dulls.frequency.value = 1500;
    g.gain.value = 0.22;
    s.connect(dulls).connect(g).connect(this.out);
    s.start(0, from, long);
    s.onended = () => g.disconnect();
  }
}

export class Diver {
  constructor(under, body, solid, tops = null) {
    Object.assign(this, { under, body, solid, tops, deep: 0, breath: 1, head: 0.35, endless: !under.said.breath, breathFor: under.said.breath || 30, gone: 0, last: null, rises: 0, stroke: 0, moving: 0, dives: false });
  }

  pocket(x, y, z) {
    return (this.under.said.airs ?? []).find((a) => Math.hypot(x - a.at[0], z - a.at[1]) < a.wide && y < (a.top ?? this.under.level) && y > a.level - 1.2) ?? null;
  }

  floats(x, y, z) {
    return this.pocket(x, y, z)?.level ?? this.under.heightAt(x, z);
  }

  bed(x, z) {
    return Math.max(this.under.town.landAt(x, z), this.tops?.(x, z) ?? -1e9);
  }

  kept([x, y, z]) {
    for (let turn = 0; turn < 4; turn++) {
      let most = 0, push = null;
      this.solid.each(x, z, Round, y - Round, y + Round, (a, t) => {
        nearest(a, t, x, y, z, near);
        const off = [x - near[0], y - near[1], z - near[2]], d = Math.hypot(...off);
        if (d < Round && d > 1e-5 && Round - d > most) {
          most = Round - d;
          push = off.map((v) => (v / d) * (Round - d) * 1.001);
        }
      });
      if (!push || most < 0.002) break;
      [x, y, z] = [x + push[0], y + push[1], z + push[2]];
    }
    return [x, y, z];
  }

  step(dt, { ahead, aside, hastes, yaw, pitch, up }) {
    const { body } = this, down = (-pitch * 180) / Math.PI, [x, , z] = body.at, level = this.eyeAt ? this.floats(x, this.eyeAt[1], z) : this.under.heightAt(x, z), depth = this.under.bedAt(x, z);
    this.rises = Math.max(0, this.rises - dt);
    const rising = up || this.rises > 0, starts = body.swims && ahead > 0 && down > 25;
    if (!this.dives && !starts) {
      this.breathes(dt, 0);
      return false;
    }
    if (!this.dives) {
      this.dives = true;
      this.deep = 0;
      this.eyeAt = [x, level + Head, z];
    }
    const pace = hastes ? Haste : Swim, turned = [aside * Math.cos(yaw) + ahead * Math.sin(yaw), ahead * Math.cos(yaw) - aside * Math.sin(yaw)], step = Vector3$.make_Single_Single_Single(turned[0] * pace * dt, 0, turned[1] * pace * dt);
    const spent = !this.endless && this.breath <= 0, sinks = rising ? -Swim : SailorSums$.SwimDown(down, ahead, pace, this.deep, spent ? 0 : 1, false) * (!ahead && !aside && this.endless ? 0.35 : 1);
    const back = this.deep > 0 ? SailorDeeds$.DivedBack(step, down, ahead) : { x: 0, z: 0 }, was = [...this.eyeAt], pocket = this.pocket(x, was[1], z), above = pocket ? pocket.level : level, to = Math.max(0, above + Head - was[1] + sinks * dt);
    let eye = [x + step.x - back.x, above + Head - to, z + step.z - back.z];
    const least = this.bed(eye[0], eye[2]) + 0.5;
    if (eye[1] < least) eye[1] = Math.min(least, was[1] + 1.5 * dt + Math.max(0, least - was[1]) * Math.min(1, dt * 6));
    eye[1] = Math.max(eye[1], this.under.level - Deepest);
    eye = this.kept(eye);
    if (this.under.bedAt(eye[0], eye[2]) < 0.45) eye = [was[0], eye[1], was[2]];
    this.moved = Math.hypot(...eye.map((v, c) => v - was[c]));
    this.moving += (Math.min(1, this.moved / Math.max(dt * pace, 1e-5)) - this.moving) * Math.min(1, dt * 4);
    this.stroke += dt * (0.6 + this.moving * 1.4);
    this.deep = Math.max(0, above + Head - eye[1]);
    this.eyeAt = eye;
    Object.assign(body, { at: [eye[0], eye[1] - Stands, eye[2]], up: 0, stands: false, swims: true });
    const wet = this.deep > Head + 0.02;
    this.breathes(dt, wet ? this.deep : 0);
    if (!wet) this.last = [...eye];
    this.gone = spent && wet ? this.gone + dt : 0;
    if (this.gone > Lost) this.comesTo();
    if (this.deep <= 0.02 && !(ahead > 0 && down > 25)) {
      this.dives = false;
      if (depth < Shallow) Object.assign(body, { swims: false });
      if (pocket) this.dives = true;
      else body.at[1] = this.under.level - Stands + 0.35;
    }
    return true;
  }

  breathes(dt, deep) {
    this.breath = this.endless ? Math.min(1, this.breath + dt / 3) : SailorSums$.Breathed(this.breath, deep, dt, this.breathFor);
    this.under.dark = this.endless ? 0 : soft((0.34 - this.breath) / 0.34) * 0.96;
  }

  comesTo() {
    this.eyeAt = [...(this.last ?? [this.body.home[0], this.under.level + Head, this.body.home[2]])];
    Object.assign(this, { deep: 0, gone: 0, breath: 0.3 });
  }

  eye(dt, yaw) {
    if (!this.dives && !this.body.swims) {
      this.head = 0.35;
      return null;
    }
    this.head += (Head - this.head) * Math.min(1, dt * 3);
    const [x, , z] = this.body.at, sway = 0.025 * Math.sin(this.stroke * 2.2) * this.moving;
    if (!this.dives) return [x, this.under.heightAt(x, z) + this.head, z];
    return [this.eyeAt[0] + sway * Math.cos(yaw), this.eyeAt[1] + 0.018 * Math.sin(this.stroke * 1.4), this.eyeAt[2] - sway * Math.sin(yaw)];
  }
}
