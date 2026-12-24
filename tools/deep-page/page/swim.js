// A swimmer: goes where one looks, up with the jump, carried by whatever current one is in, held off by rock and coral, floating head and shoulders out where there is a bell of air. No drawing here, so that its tests can swim it.
export const Wide = 0.3, Pace = 1.2, Hurry = 2.8;

export class Swimmer {
  constructor(solid, at) {
    this.solid = solid;
    this.at = [...at];
    this.going = [0, 0, 0];
    this.breath = 1;
    this.dry = null;
  }

  step(dt, { ahead = 0, side = 0, up = 0, yaw = 0, pitch = 0, hurry = false }) {
    const cp = Math.cos(pitch), pace = hurry ? Hurry : Pace, wish = [(Math.sin(yaw) * cp * ahead + Math.cos(yaw) * side) * pace, (Math.sin(pitch) * ahead + up) * pace, (Math.cos(yaw) * cp * ahead - Math.sin(yaw) * side) * pace];
    const run = this.solid.runs(this.at), back = this.solid.turnsBack?.(this.at) ?? [0, 0, 0], ease = 1 - Math.exp(-dt * 2.6);
    this.run = run;
    for (let i = 0; i < 3; i++) this.going[i] += (wish[i] + run.flow[i] + back[i] - this.going[i]) * ease;
    const steps = Math.max(1, Math.ceil((Math.hypot(...this.going) * dt) / 0.12));
    for (let s = 0; s < steps; s++) {
      for (let i = 0; i < 3; i++) this.at[i] += (this.going[i] * dt) / steps;
      for (let k = 0; k < 3; k++) {
        const d = this.solid.off(this.at);
        if (d >= Wide) break;
        const n = this.solid.out(this.at);
        for (let i = 0; i < 3; i++) this.at[i] += n[i] * (Wide - d);
        const into = this.going[0] * n[0] + this.going[1] * n[1] + this.going[2] * n[2];
        if (into < 0) for (let i = 0; i < 3; i++) this.going[i] -= n[i] * into;
      }
    }
    this.dry = this.solid.bell(this.at) ?? null;
    const top = this.dry ? this.dry.at[1] + (this.dry.sits ?? 0.62) : -0.35;
    if (this.at[1] > top) {
      this.at[1] += (top - this.at[1]) * Math.min(1, dt * 5);
      if (this.going[1] > 0) this.going[1] *= 0.6;
    }
    return this;
  }
}
