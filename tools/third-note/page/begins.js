// The third note let into the deep's own page (brief 351): one's hand is the mouse's button or a finger that taps and stays, how high one hums is where one looks; #hand hums by the hand's own height instead, #friend lets a second window in.
import { Friend } from './friend.js';
import { Seen } from './seen.js';
import { Begins, Third } from './third.js';
import { Voices } from './voices.js';

export class ThirdNotePlayed {
  constructor({ deep, folk, lives, body, state, heard, canvas, drawn }) {
    const hash = location.hash;
    Object.assign(this, { deep, body, state, heard, third: new Third({ byHand: hash.includes('hand') }) });
    this.seen = new Seen(deep, folk, lives, this.third);
    this.seen.weaves(drawn);
    if (hash.includes('friend')) this.friend = new Friend(this.third);
    body.at = Begins.eye.map((v, i) => v + (this.friend && i === 0 ? Math.random() * 1.2 : 0));
    Object.assign(state, { yaw: Begins.yaw, pitch: Begins.pitch, hand: false });
    let tapped = 0, finger = null;
    canvas.addEventListener('pointerdown', (e) => e.pointerType !== 'touch' && (state.hand = true));
    addEventListener('pointerup', (e) => e.pointerType !== 'touch' && (state.hand = false));
    addEventListener('blur', () => (state.hand = false));
    canvas.addEventListener('pointerdown', (e) => {
      if (e.pointerType !== 'touch' || e.clientX < innerWidth * 0.45) return;
      if (e.timeStamp - tapped < 380) {
        finger = e.pointerId;
        state.hand = true;
      }
      tapped = e.timeStamp;
    });
    for (const k of ['pointerup', 'pointercancel']) canvas.addEventListener(k, (e) => {
      if (e.pointerId !== finger) return;
      finger = null;
      state.hand = false;
    });
  }

  raises(dy) {
    const o = this.third.own;
    if (!o.byHand || !this.state.hand) return false;
    o.raised = Math.max(0, Math.min(1, o.raised - dy));
    return true;
  }

  busy(eye) {
    return this.third.nearest(eye) < 6 || this.third.own.loud > 0.1;
  }

  get since() {
    const k = this.heard.kept;
    if (k.town === undefined || !this.heard.longs) return null;
    const s = (this.state.time - k.town) % 210;
    return s < this.heard.longs('hum-town') ? s : null;
  }

  step(dt, eye) {
    this.third.step(dt, { eye, pitch: this.state.pitch, pace: Math.hypot(...this.body.going), hand: this.state.hand, town: this.since });
    this.friend?.step(this.state.time, eye, this.state.yaw);
    this.heard.humming = this.third.own.loud;
    this.heard.hushed = (h) => (h.clip === 'hum-town' ? 1 : this.third.hush(this.third.nearest(eye)));
    if (!this.voices && this.heard.sounds) this.voices = new Voices(this.heard.sounds);
    if (this.voices && this.heard.air.state === 'running') this.voices.step(this.heard.air.currentTime + 0.02, this.third, eye, this.state.yaw);
  }
}
