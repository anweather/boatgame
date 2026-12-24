// The game's clouds over a place one walks in (clouds.js): begun beside the place so that nobody waits for them, turned so that their sun stands where the place's own does, laid where its painted sky was, and drawn before whatever stands behind them. A place asks for them with `heaven` in places.json: the weather, the moon and how high above the sea its zero lies; `nights`, where its hours go on past dusk into a night under the moon. Once they stand they come over the place's own sky little by little (`much`), or at once while nobody can see it (`unseen`). `#own` in the address keeps the place's own sky.
import { Clouds } from './clouds.js';

const Evening = [[0.6, null], [1, 17.87], [1.25, 18.08], [1.6, 18.25], [1.8, 18.5], [2, 20.5]], WholeAt = 0.98, InCloud = 1600, FadesIn = 9000;

export function eveningHour(t, before) {
  const i = Math.max(1, Evening.findIndex(([at]) => at >= t)), [[from, a], [till, b]] = [Evening[i - 1], Evening[i]];
  return (a ?? before) + ((b - (a ?? before)) * (t - from)) / (till - from);
}

export const askedFor = (facts, hash) => {
  if (/[#&]own\b/.test(hash)) return null;
  const [, weather, lift] = /clouds=(\w+)(?:,(\d+))?/.exec(hash) ?? [];
  return weather ? { ...facts.heaven, weather, lift: Number(lift ?? facts.heaven?.lift ?? 0) } : facts.heaven;
};

export class Heaven {
  constructor(gl, { weather = 'broken', moon = 'full', lift = 0, mountain = null, morning = false, nights = false }) {
    Object.assign(this, { lift, morning, nights, much: 0, above: lift > InCloud, ready: false, wants: { weather, moon }, clouds: new Clouds(gl) });
    if (mountain) this.clouds.mountain = { ...mountain, top: mountain.top + lift };
    this.begun = this.clouds.begins(weather, moon).then(() => (this.ready = true), (e) => console.warn(`the clouds stay painted: ${e.message}`));
  }

  get stands() {
    return this.ready && this.clouds.come > WholeAt;
  }

  hourOf(sun, t, dusk) {
    if (this.led) return this.led();
    if (!this.nights || t <= Evening[0][0]) return this.clouds.like(sun, this.morning);
    const own = this.clouds.like(t < 1 ? sun : dusk, this.morning);
    return { hour: eveningHour(Math.min(t, 2), own.hour), turn: own.turn };
  }

  makes({ eye, way, up, fov, clock, wide, deep, sun, t = 0, dusk = sun }) {
    if (!this.ready || this.rests) return;
    this.clouds.rim = this.rim ?? 0;
    const now = performance.now(), ms = this.last ? now - this.last : 0, key = [...sun, t, this.morning ? 1 : 0].map((v) => v.toFixed(3)).join();
    if (this.sunWas !== key) Object.assign(this, { sunWas: key, as: this.hourOf(sun, t, dusk) });
    this.clouds.makes({ eye: [eye[0], this.above ? Math.max(InCloud, eye[1] + this.lift) : eye[1] + this.lift, eye[2]], way, up, fov, clock, wide, deep, ...(this.clock ? { clock: this.clock() } : {}), hour: this.as.hour, turn: this.as.turn, ms });
    if (this.stands) this.much = this.unseen ? 1 : Math.min(1, this.much + Math.min(ms, 100) / FadesIn);
    this.last = now;
  }

  get shows() {
    return this.stands && !this.rests && this.much > 0;
  }

  behind(much = 1) {
    if (this.ready) this.clouds.behind(much);
    return this.ready;
  }

  veils(seen) {
    if (this.stands && !this.bare) this.clouds.veils(seen);
  }
}
