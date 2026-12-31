// What one takes home from the Smoking Mountain: a red lamp and a float of glass, how they look on their stand, on a line, in a hand and at a raft's mast, and the ones that hang aboard whoever sails her: the lamp burns there from then on, the glass goes with her until it is hung at home (homeline.js).
import { Arms } from './arms.js';
import { dyeOf } from './dyes.js';
import { Glows, shapeOf } from './horizon.js';

const Glass = [0.85, 0.07, 0.03], Iron = [0.09, 0.08, 0.08], Whole = [1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1], Bracket = [0.42, 2.15], Seen = 260;

export function redLamp([x, y, z], put, glows, lights) {
  put([x, y - 0.12, z], [x, y, z], 0.012, Iron, 1);
  put([x, y - 0.16, z], [x, y - 0.11, z], 0.09, Iron, 1);
  put([x, y - 0.38, z], [x, y - 0.12, z], 0.1, Glass.map((v) => v * (0.8 + 0.9 * lights)), 1, true);
  put([x, y - 0.42, z], [x, y - 0.36, z], 0.075, Iron, 1);
  glows.push([x, y - 0.25, z, 0.3, 2.6 * (0.25 + lights), 0.35 * (0.25 + lights), 0.12 * (0.25 + lights)]);
}

const Clear = [0.3, 0.42, 0.42], mixed = (a, b, k) => a.map((v, i) => v + (b[i] - v) * k);

export function glassFloat(at, r, [one, two], glow, lay, glows) {
  const own = one >= 0 ? dyeOf(one) : Clear, other = two >= 0 ? dyeOf(two) : own;
  lay([at[0], at[1] - r, at[2]], [at[0], at[1] + r, at[2]], r, own.map((v) => 0.08 + v * 0.9), 1, true);
  lay([at[0], at[1] - r * 0.12, at[2]], [at[0], at[1] + r * 0.12, at[2]], r * 1.02, other.map((v) => 0.08 + v * 0.9), 1, false);
  if (glow > 0) glows.push([...at, r * 1.2, ...mixed(own, other, 0.4).map((v) => (0.2 + v) * 2.2 * glow)]);
}

export class RedLamps {
  constructor(gl) {
    Object.assign(this, { arms: new Arms(gl), glows: new Glows(gl) });
  }

  shaped(voyage, poses, eye, cargos = []) {
    const limbs = [], glows = [], { mast } = voyage.told, lights = Math.min(1.2, this.lit ?? 0), swings = 0.09 * Math.sin(voyage.clock * 1.4);
    for (const pose of poses) {
      if (Math.hypot(pose.at[0] - eye[0], pose.at[2] - eye[2]) > Seen) continue;
      const put = (a, b, ...rest) => limbs.push([a, b, ...rest]), [near, high] = Bracket, z = mast[2] - 0.12, foot = pose.out([0.02, high + 0.06, z]), end = pose.out([near, high, z]);
      put(foot, end, 0.022, Iron, 0.6);
      redLamp([end[0] + swings * 0.3, end[1], end[2]], put, glows, lights);
    }
    for (const { pose, all } of cargos) {
      if (Math.hypot(pose.at[0] - eye[0], pose.at[2] - eye[2]) > Seen) continue;
      const [near, high] = Bracket, z = mast[2] - 0.12, end = (k) => pose.out([-near - 0.26 * k, high - 0.05, z]), put = (...a) => limbs.push(a);
      put(pose.out([-0.02, high + 0.06, z]), end(all.length - 1), 0.022, Iron, 0.6, false);
      all.forEach((who, k) => {
        const [x, y, w] = end(k), at = [x + swings * 0.3, y - 0.3 - 0.05 * (k % 2), w];
        put([x, y, w], [at[0], at[1] + 0.1, at[2]], 0.01, Iron, 1, false);
        glassFloat(at, 0.12, who, Math.max(0.15, lights), put, glows);
      });
    }
    this.arms.shaped({ pose: { axes: [[1, 0, 0], [0, 1, 0], [0, 0, 1]] }, body: new Float32Array(Whole), shade: (all) => ({ sunHere: all.sunWay, cloth: [1, 0, -1e4, 0], clothSize: [0.1, 0.1, 0.2, 0] }) }, null, [], limbs);
    this.glows.lays(glows);
    return (this.drawn ??= { draw: (all, counted) => {
      this.lit = all.lit;
      this.arms.draw(all, counted);
      this.glows.draw(all, shapeOf(voyage, voyage.fov), Math.max(0.3, Math.min(1.2, all.lit)), counted);
    } });
  }
}
