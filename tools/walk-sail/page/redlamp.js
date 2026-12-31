// A red lamp from the Smoking Mountain: how it looks on its stand, in a hand and at a raft's mast, and the ones that hang aboard, which burn there from then on whoever sails her.
import { Arms } from './arms.js';
import { Glows, shapeOf } from './horizon.js';

const Glass = [0.85, 0.07, 0.03], Iron = [0.09, 0.08, 0.08], Whole = [1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1], Bracket = [0.42, 2.15], Seen = 260;

export function redLamp([x, y, z], put, glows, lights) {
  put([x, y - 0.12, z], [x, y, z], 0.012, Iron, 1);
  put([x, y - 0.16, z], [x, y - 0.11, z], 0.09, Iron, 1);
  put([x, y - 0.38, z], [x, y - 0.12, z], 0.1, Glass.map((v) => v * (0.8 + 0.9 * lights)), 1, true);
  put([x, y - 0.42, z], [x, y - 0.36, z], 0.075, Iron, 1);
  glows.push([x, y - 0.25, z, 0.3, 2.6 * (0.25 + lights), 0.35 * (0.25 + lights), 0.12 * (0.25 + lights)]);
}

export class RedLamps {
  constructor(gl) {
    Object.assign(this, { arms: new Arms(gl), glows: new Glows(gl) });
  }

  shaped(voyage, poses, eye) {
    const limbs = [], glows = [], { mast } = voyage.told, lights = Math.min(1.2, this.lit ?? 0), swings = 0.09 * Math.sin(voyage.clock * 1.4);
    for (const pose of poses) {
      if (Math.hypot(pose.at[0] - eye[0], pose.at[2] - eye[2]) > Seen) continue;
      const put = (a, b, ...rest) => limbs.push([a, b, ...rest]), [near, high] = Bracket, z = mast[2] - 0.12, foot = pose.out([0.02, high + 0.06, z]), end = pose.out([near, high, z]);
      put(foot, end, 0.022, Iron, 0.6);
      redLamp([end[0] + swings * 0.3, end[1], end[2]], put, glows, lights);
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
