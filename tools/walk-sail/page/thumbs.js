// What two thumbs or the keys push while one has hold: the left the steering oar, side to side, which follows the thumb and holds her on the way she was left pointing when it is let go, or on the way to a place one has looked at or pointed to (OarInHand, wish.js); the right the sheet, out to ease and in to haul. `stays` is the other way that was tried, and the game's own: the thumb only pushes, and the oar stays where it is left. No button is added.
const Steady = 0.04, Rests = 9, Whole = 52, Across = 74;

export class Thumbs {
  constructor(stays = false, push = null, trail = () => 0) {
    Object.assign(this, { oar: null, sheet: null, way: null, stays: stays || !push, push, trail });
  }

  turns(to) {
    if (this.way !== null) this.way = to(this.way);
  }

  heads(yaw) {
    if (yaw !== null && !this.oar) Object.assign(this, { way: yaw, trails: true });
  }

  off(spin, yaw) {
    if (this.oar || !this.trails) this.way = null;
    else if (this.way === null && Math.abs(spin) < Steady) this.way = yaw;
    return this.way === null ? 0 : Math.atan2(Math.sin(yaw - this.way), Math.cos(yaw - this.way));
  }

  steers(angle, much, spin, off) {
    return this.stays ? much : this.oar ? this.push((this.oar.x - this.oar.x0) / Across, angle) : this.trails ? this.trail(angle, spin, off) : 0;
  }

  pushed(keys, angle = 0, spin = 0, yaw = 0) {
    if (['KeyA', 'KeyD', 'ArrowLeft', 'ArrowRight'].some((k) => keys.has(k))) this.trails = false;
    else if (this.oar) this.trails = true;
    const has = (...k) => (k.some((c) => keys.has(c)) ? 1 : 0), of = (t, along) => {
      if (!t) return 0;
      const far = along === 'x' ? t.x - t.x0 : t.y0 - t.y, much = (Math.abs(far) - Rests) / Whole;
      return much <= 0 ? 0 : Math.sign(far) * Math.min(1, much);
    };
    return { steer: Math.max(-1, Math.min(1, has('KeyD', 'ArrowRight') - has('KeyA', 'ArrowLeft') + this.steers(angle, of(this.oar, 'x'), spin, this.off(spin, yaw)))), haul: Math.max(-1, Math.min(1, has('KeyW', 'ArrowUp') - has('KeyS', 'ArrowDown') + of(this.sheet, 'y'))) };
  }
}
