// The game's clouds over a place one walks in (clouds.js): begun beside the place so that nobody waits for them, turned so that their sun stands where the place's own does, laid where its painted sky was, and drawn before whatever stands behind them. A place asks for them with `heaven` in places.json: the weather, the moon and how high above the sea its zero lies.
import { Clouds } from './clouds.js';

export const askedFor = (facts, hash) => {
  const [, weather, lift] = /clouds=(\w+)(?:,(\d+))?/.exec(hash) ?? [];
  return weather ? { ...facts.heaven, weather, lift: Number(lift ?? facts.heaven?.lift ?? 0) } : facts.heaven;
};

export class Heaven {
  constructor(gl, { weather = 'broken', moon = 'full', lift = 0, mountain = null, morning = false }) {
    Object.assign(this, { lift, morning, ready: false, wants: { weather, moon }, clouds: new Clouds(gl) });
    if (mountain) this.clouds.mountain = { ...mountain, top: mountain.top + lift };
    this.begun = this.clouds.begins(weather, moon).then(() => (this.ready = true), (e) => console.warn(`the clouds stay painted: ${e.message}`));
  }

  makes({ eye, way, up, fov, clock, wide, deep, sun }) {
    if (!this.ready || this.rests) return;
    Object.assign(this.clouds, { paler: this.paler ?? 0, rim: this.rim ?? 0 });
    const now = performance.now(), key = `${sun.map((v) => v.toFixed(3))}${this.moonlit ? 'moon' : ''}`;
    if (this.sunWas !== key) Object.assign(this, { sunWas: key, as: this.moonlit ? this.clouds.moonlike(sun) : this.clouds.like(sun, this.morning) });
    this.clouds.makes({ eye: [eye[0], eye[1] + this.lift, eye[2]], way, up, fov, clock, wide, deep, hour: this.as.hour, turn: this.as.turn, ms: this.last ? now - this.last : 0 });
    this.last = now;
  }

  get shows() {
    return this.ready && !this.rests && (this.clouds.come ?? 1) >= 1;
  }

  behind() {
    if (this.shows) this.clouds.behind();
    return this.shows;
  }

  veils(seen) {
    if (this.shows && !this.bare) this.clouds.veils(seen);
  }
}
