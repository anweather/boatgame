// Where a place's own metres lie in the world the raft sails in: each place of the walk was made in a frame of its own, the cay's turned so that its z runs to the smoke. No drawing here.
export class Frame {
  constructor(at, ahead, middle) {
    Object.assign(this, { at, ahead, side: [ahead[1], -ahead[0]], middle });
  }

  static ofCay = ({ at, ahead }) => new Frame(at, ahead, [160, 160]);
  static ofHome = () => new Frame([-1180, -550], [0, 1], [0, 0]);

  way(x, z) {
    return [this.side[0] * x + this.side[1] * z, this.ahead[0] * x + this.ahead[1] * z];
  }

  here(x, z) {
    const [a, b] = this.way(x - this.at[0], z - this.at[1]);
    return [a + this.middle[0], b + this.middle[1]];
  }

  wayOut(x, z) {
    return [this.side[0] * x + this.ahead[0] * z, this.side[1] * x + this.ahead[1] * z];
  }

  world(x, z) {
    const [a, b] = this.wayOut(x - this.middle[0], z - this.middle[1]);
    return [a + this.at[0], b + this.at[1]];
  }

  get turn() {
    return Math.atan2(this.ahead[0], this.ahead[1]);
  }
}

export function turned([x, y, z, w], frame) {
  const col = [[1 - 2 * (y * y + z * z), 2 * (x * y + z * w), 2 * (x * z - y * w)], [2 * (x * y - z * w), 1 - 2 * (x * x + z * z), 2 * (y * z + x * w)], [2 * (x * z + y * w), 2 * (y * z - x * w), 1 - 2 * (x * x + y * y)]];
  return col.map(([a, b, c]) => {
    const [p, q] = frame.way(a, c);
    return [p, b, q];
  });
}

export const turnedTo = (yaw, was, now) => Math.atan2(...now.way(...was.wayOut(Math.sin(yaw), Math.cos(yaw))));

export class Pose {
  constructor(place, turn, frame) {
    const [x, z] = frame.here(place[0], place[2]);
    Object.assign(this, { at: [x, place[1], z], axes: turned(turn, frame) });
  }

  out(p) {
    const { at, axes } = this;
    return [0, 1, 2].map((k) => at[k] + axes[0][k] * p[0] + axes[1][k] * p[1] + axes[2][k] * p[2]);
  }

  way(v) {
    const { axes } = this;
    return [0, 1, 2].map((k) => axes[0][k] * v[0] + axes[1][k] * v[1] + axes[2][k] * v[2]);
  }

  in(p) {
    const d = p.map((v, k) => v - this.at[k]);
    return this.axes.map((a) => a[0] * d[0] + a[1] * d[1] + a[2] * d[2]);
  }

  get yaw() {
    return Math.atan2(this.axes[2][0], this.axes[2][2]);
  }

  matrix() {
    const [r, u, f] = this.axes;
    return new Float32Array([...r, 0, ...u, 0, ...f, 0, ...this.at, 1]);
  }
}
