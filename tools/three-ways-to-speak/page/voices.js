// What is heard: each line as the game's wordless murmur from the mouth that says it (Hummed, the walk page's), nearer or farther, dull behind one's back and for a talk one does not follow, with the fire and the shore under it all. Nothing sounds before the first click, as browsers ask.
import { Hummed, loudAt } from './walk/talk.js';

const Builds = { man: 0, woman: 1, old: 6, oldWoman: 7 }, Rate = 24000;

export class Voices {
  constructor(fire) {
    Object.assign(this, { fireStands: fire, all: new Set(), making: [] });
  }

  async begins() {
    if (this.context) return void this.context.resume();
    const c = (this.context = new AudioContext());
    this.out = c.createGain();
    this.out.gain.value = 0.9;
    this.out.connect(c.destination);
    const said = await fetch('sounds.json').then((r) => r.json());
    for (const [name, loud] of [['fire', 0.5], ['shore', 0.14]]) {
      const b = await c.decodeAudioData(Uint8Array.from(atob(said[name].bytes), (x) => x.charCodeAt(0)).buffer), s = c.createBufferSource(), g = c.createGain();
      Object.assign(s, { buffer: b, loop: true, loopStart: said[name].loop[0], loopEnd: said[name].loop[0] + said[name].loop[1] });
      g.gain.value = 0;
      this[`${name}Loop`] = { g, loud };
      if (name === 'fire') {
        const p = (this.fireAt = c.createPanner());
        p.rolloffFactor = 0;
        s.connect(g).connect(p).connect(this.out);
      } else s.connect(g).connect(this.out);
      s.start();
    }
  }

  says(line, now) {
    if (!this.context) return;
    const woman = /Zer|Riramu|Sano|Zenogok/.test(line.who.name), build = line.who.old ? (woman ? Builds.oldWoman : Builds.old) : woman ? Builds.woman : Builds.man;
    this.making.push({ line, at: now, made: new Hummed(line.beats, { build, seed: line.who.n * 31 + line.id }) });
  }

  plays(line, data, late) {
    const c = this.context, b = c.createBuffer(1, data.length, Rate), source = c.createBufferSource(), gain = c.createGain(), dull = c.createBiquadFilter(), turn = c.createPanner();
    b.copyToChannel(data, 0);
    source.buffer = b;
    dull.type = 'lowpass';
    turn.panningModel = 'HRTF';
    turn.rolloffFactor = 0;
    gain.gain.value = 0;
    source.connect(dull).connect(gain).connect(turn).connect(this.out);
    const one = { line, source, gain, dull, turn, fresh: true };
    this.all.add(one);
    source.onended = () => {
      this.all.delete(one);
      for (const n of [source, gain, dull, turn]) n.disconnect();
    };
    source.start(0, Math.max(0, late));
  }

  step(round, me, follows) {
    const c = this.context;
    if (!c) return;
    const until = performance.now() + 2.5;
    while (this.making.length && performance.now() < until) {
      const m = this.making[0];
      if (!m.made.run(until)) break;
      this.making.shift();
      if (!round.over(m.line)) this.plays(m.line, m.made.data, round.now - m.at);
    }
    const at = c.currentTime, l = c.listener, put = (p, v, by = 0.04) => p.setTargetAtTime(v, at, by);
    if (l.positionX) {
      put(l.positionX, me.eye[0]), put(l.positionY, me.eye[1]), put(l.positionZ, -me.eye[2]);
      put(l.forwardX, Math.sin(me.yaw)), put(l.forwardY, 0), put(l.forwardZ, -Math.cos(me.yaw));
    } else {
      l.setPosition(me.eye[0], me.eye[1], -me.eye[2]);
      l.setOrientation(Math.sin(me.yaw), 0, -Math.cos(me.yaw), 0, 1, 0);
    }
    if (this.shoreLoop) {
      const far = Math.hypot(...this.fireStands.map((v, i) => v - me.eye[i]));
      this.placed ??= this.places();
      put(this.fireLoop.g.gain, (this.fireLoop.loud * 2.2) / Math.max(2.2, far), 0.2);
      put(this.shoreLoop.g.gain, this.shoreLoop.loud, 0.5);
    }
    for (const o of this.all) {
      const head = o.line.who.head, far = Math.hypot(...head.map((v, i) => v - me.eye[i])), off = follows(o.line), loud = loudAt(far) * (off ? 0.55 : 1) * 1.4, by = o.fresh ? 0.001 : 0.08;
      if (o.line.cut !== null && !o.hushed) {
        o.hushed = true;
        o.source.stop(at + 0.3);
      }
      put(o.gain.gain, o.hushed ? 0 : loud, by);
      put(o.dull.frequency, off ? 1100 : 9000, by);
      put(o.turn.positionX, head[0], by), put(o.turn.positionY, head[1], by), put(o.turn.positionZ, -head[2], by);
      o.fresh = false;
    }
  }

  places() {
    const [x, y, z] = this.fireStands, p = this.fireAt;
    if (p.positionX) [p.positionX.value, p.positionY.value, p.positionZ.value] = [x, y, -z];
    else p.setPosition(x, y, -z);
    return true;
  }

  quiet(on) {
    if (this.out) this.out.gain.setTargetAtTime(on ? 0 : 0.9, this.context.currentTime, 0.05);
  }
}
