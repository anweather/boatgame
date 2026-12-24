// The game's own clouds (clouds.js by heaven.js) over the wing's way down (brief 334), when the address asks for them (great): their floor at 1,500 m lies where the page's cloud ends, they take over from the light ones of peak.js once they have come, and their own small picture of how far off the cloud stands says whether the eye is in it, which the wing's rule, the drops and the white ask.
import { Heaven } from './heaven.js';
import { Base } from './below.js';

const Lift = 1500 - Base, Near = 0.075, Every = 4;

export class Great {
  constructor(gl, shared = null, over = [0, 0, 0]) {
    Object.assign(this, { gl, over, within: 0, met: 0, n: 0, heaven: shared });
    if (shared) return void Object.assign(shared, { lift: Lift, rests: false, bare: false, above: false, morning: false });
    try {
      this.heaven = new Heaven(gl, { weather: 'whole', moon: 'full', lift: Lift });
    } catch (e) {
      console.warn(`the clouds stay light: ${e.message}`);
    }
  }

  get shows() {
    return !!this.heaven?.ready && (this.heaven.clouds.come ?? 1) >= 1;
  }

  top(y) {
    return this.within > 0.25 ? y + 60 + 200 * this.within : Math.min(y - 60, 1e4);
  }

  makes(seen) {
    if (!this.heaven?.ready) return;
    this.heaven.makes({ ...seen, eye: seen.eye.map((v, i) => (i === 1 ? v : v + this.over[i])) });
    if (++this.n % Every === 0) this.feels();
    this.within += (this.met - this.within) * 0.06;
  }

  feels() {
    const { gl } = this, { targets, write } = this.heaven.clouds, far = targets?.[`far${write}`];
    if (!far) return;
    const w = Math.max(1, far.wide >> 1), h = Math.max(1, far.deep >> 1), four = (this.four ??= new Float32Array(w * h * 4));
    if (four.length !== w * h * 4) return void (this.four = null);
    gl.bindFramebuffer(gl.FRAMEBUFFER, far.into);
    gl.readPixels(far.wide >> 2, far.deep >> 2, w, h, gl.RGBA, gl.FLOAT, four);
    gl.bindFramebuffer(gl.FRAMEBUFFER, null);
    let close = 0;
    for (let i = 0; i < four.length; i += 4) if (four[i + 1] > 0.4 && four[i] / four[i + 1] < Near) close++;
    this.met = Math.min(1, Math.max(0, (close / (w * h) - 0.35) / 0.4));
  }

  behind({ eye, back, seen }) {
    this.heaven.behind();
    const way = [back[12], back[13], back[14]], up = [back[4], back[5], back[6]];
    this.heaven.veils({ eye, way, seen, up });
  }
}
