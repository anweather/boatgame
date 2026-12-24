// Nobody drowns in the city under the sea (brief 344): when one's breath is gone, one of theirs comes from beside, takes one by the wrist and swims with one to the nearest air, always through open water, by the way the maker spread out from every bell (Maker/Airward.cs). No drawing here, so that its tests can be led from anywhere.
export const Comes = 1.8, Tows = 4.6;

const far = (a, b) => Math.hypot(...a.map((v, i) => v - b[i])), unit = (v) => v.map((c) => c / (Math.hypot(...v) || 1));

export class Rescue {
  constructor(solid, eye, yaw) {
    this.time = 0;
    this.eye = [...eye];
    this.from = [eye[0] - Math.sin(yaw) * 2.2 + Math.cos(yaw) * 3.4, eye[1] + 0.7, eye[2] - Math.cos(yaw) * 2.2 - Math.sin(yaw) * 3.4];
    this.way = [Math.sin(yaw), 0, Math.cos(yaw)];
    const { path, bell } = solid.toAir(eye);
    this.bell = bell;
    this.path = [this.eye, ...path];
    this.long = this.path.slice(1).reduce((n, p, i) => n + far(p, this.path[i]), 0);
    this.gone = 0;
  }

  at(metres) {
    let m = Math.max(0, metres);
    for (let i = 0; i + 1 < this.path.length; i++) {
      const d = far(this.path[i], this.path[i + 1]);
      if (m <= d) return this.path[i].map((v, k) => v + ((this.path[i + 1][k] - v) * m) / (d || 1));
      m -= d;
    }
    return this.path.at(-1);
  }

  step(dt) {
    this.time += dt;
    const t = this.time - Comes;
    if (t > 0) this.gone = Math.min(this.long, this.gone + dt * Math.min(1, t / 1.2) * (0.35 + 0.65 * Math.min(1, (this.long - this.gone) / 4)) * Tows);
    const next = this.at(this.gone), ahead = this.at(this.gone + 1.8), to = far(ahead, next) > 0.4 ? unit(ahead.map((v, i) => v - next[i])) : this.way, k = 1 - Math.exp(-dt * 3);
    this.way = unit(this.way.map((v, i) => v + (to[i] - v) * k));
    this.eye = next;
    return this;
  }

  get holds() {
    return this.time > Comes;
  }

  get near() {
    const s = Math.min(1, this.time / Comes);
    return s * s * (3 - 2 * s);
  }

  get done() {
    return this.gone >= this.long - 0.05;
  }
}
