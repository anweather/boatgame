// A small made yard for the page's own body, with no town and no browser: level ground, stairs of 0.18 m, a rough stair, a slope, a table, a quay over deep water with a beach beside it and a raft off its end. The body's tests and its trials walk here. Everything in it is boxes laid as triangles; the ground and the sea are heights.
import { Body, Solid } from './page/body.js';
import { Raft } from './page/raft.js';

const box = ([x0, y0, z0], [x1, y1, z1]) => {
  const p = [[x0, y0, z0], [x1, y0, z0], [x1, y0, z1], [x0, y0, z1], [x0, y1, z0], [x1, y1, z0], [x1, y1, z1], [x0, y1, z1]];
  return [[0, 1, 2], [0, 2, 3], [4, 6, 5], [4, 7, 6], [0, 5, 1], [0, 4, 5], [1, 6, 2], [1, 5, 6], [2, 7, 3], [2, 6, 7], [3, 4, 0], [3, 7, 4]].flatMap((t) => t.flatMap((i) => p[i]));
};

export const Yard = {
  stairs: { foot: [6, 1, 0], head: [9.6, 2.98, 0] },
  rough: { foot: [6, 1, 6], head: [8, 2.4, 6] },
  slope: { foot: [-6, 1, 0], head: [-12, 4, 0] },
  table: [0, 1, 6],
  quay: { on: [0, 1, -8], end: [0, 1, -14] },
  raft: { middle: [0, 0.3, -17] },
  beach: { dry: [12, 0.6, -10], deep: [12, -4, -26] },
};

export const heightAt = (x, z) => {
  if (z > -9 || x < 4) return z < -9 ? -6 : x < -6 ? 1 + Math.min(3, (-6 - x) * 0.5) : 1;
  return Math.max(-6, 1 - (-9 - z) * 0.3);
};

export function yard(rides = {}) {
  const boxes = [];
  for (let k = 0; k < 11; k++) boxes.push(box([6.4 + k * 0.28, 1, -1.5], [12, 1.18 + k * 0.18, 1.5]));
  for (let k = 0; k < 4; k++) boxes.push(box([6.4 + k * 0.34, 1, 5], [12, 1.35 + k * 0.35, 7]));
  boxes.push(box([-0.8, 1.68, 5.6], [0.8, 1.75, 6.8]), box([-1.5, -7, -14], [1.5, 1, -8.9]));
  const all = new Float32Array(boxes.flat()), cell = { lo: [-60, -10, -60], hi: [60, 10, 60] };
  const solid = new Solid({ facts: { cell: 16 }, cells: [cell], heightAt });
  solid.binned(cell, all);
  const body = new Body(solid, 0);
  body.set(0, 1, 0);
  body.raft = new Raft(Yard.raft.middle, rides);
  return Object.assign(body, { boxes });
}

export function walked(body, seconds, does, seen = () => {}, dt = 1 / 60) {
  for (let i = 0; i * dt < seconds - 1e-9; i++) {
    const { to = null, way = [0, 0], runs = false, jumps = false, pitch = 0, rests = false } = does(i * dt, body) ?? {}, far = to && Math.hypot(to[0] - body.at[0], to[1] - body.at[2]);
    const heading = to ? (far < 0.05 ? [0, 0] : [(to[0] - body.at[0]) / far, (to[1] - body.at[2]) / far]) : way, moves = !!(heading[0] || heading[1]);
    if (body.own.pose < 2 && !body.down && !body.own.diving) body.turns(moves ? Math.atan2(heading[0], heading[1]) : (body.own.yaw * Math.PI) / 180, pitch);
    body.raft?.step(dt);
    const leaps = body.rests(dt, rests, moves, runs && moves, jumps);
    if (!body.down && body.own.pose < 2) {
      const [vx, vz] = body.strides(dt, heading, runs);
      body.step(dt, vx * dt, vz * dt, leaps);
    }
    seen(i * dt, body, body.shown + body.eyes(dt));
  }
  return body;
}
