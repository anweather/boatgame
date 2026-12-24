// A raft afloat for the page's body to stand on (body.js, decked): where it lies, how it rides a swell and tips, and what of the world is over its deck. It is a plain board of a boat, for trying one's own body on a deck; the game's boats are the game's.
export class Raft {
  constructor([x, y, z], { yaw = 0, half = 1.2, long = 4.6, swell = 0, tips = 0 } = {}) {
    Object.assign(this, { middle: [x, y, z], yaw, half, long, swell, tips, time: 0, tipped: null });
  }

  step(dt) {
    this.time += dt;
  }

  get tilt() {
    const t = this.time;
    return this.tipped ?? [((this.tips * Math.PI) / 180) * Math.sin(t * 1.1), ((this.tips * Math.PI) / 180) * 0.7 * Math.sin(t * 0.83 + 1)];
  }

  get up() {
    const [a, b] = this.tilt, x = -Math.sin(b), z = Math.sin(a), y = Math.sqrt(Math.max(0, 1 - x * x - z * z));
    return [x, y, z];
  }

  down() {
    const [x, y, z] = this.up;
    return [x, -y, z];
  }

  along([x, , z]) {
    const a = (this.yaw * Math.PI) / 180, s = Math.sin(a), c = Math.cos(a);
    return [x * c + z * s, 0, z * c - x * s];
  }

  world([x, y, z]) {
    const [ux, uy, uz] = this.up, w = this.along([x, 0, z]), heave = this.swell * Math.sin(this.time * 0.9);
    return [this.middle[0] + w[0], this.middle[1] + heave + y - (ux * x + uz * z) / uy, this.middle[2] + w[2]];
  }

  inside([x, y, z]) {
    const a = (-this.yaw * Math.PI) / 180, s = Math.sin(a), c = Math.cos(a), dx = x - this.middle[0], dz = z - this.middle[2];
    return [dx * c + dz * s, y, dz * c - dx * s];
  }

  holds(at) {
    const [x, , z] = this.inside(at), [, high] = this.world([x, 0, z]);
    return Math.abs(x) <= this.half && Math.abs(z) <= this.long / 2 && at[1] <= high + 0.05 && at[1] > high - 0.6;
  }
}
