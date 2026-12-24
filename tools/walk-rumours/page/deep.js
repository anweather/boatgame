// A night over deep water: where each pale light under the raft is at a second of the night, the one that stops and stays while somebody looks, and in the morning the bucket that went overboard, on the anchor's line, tied with a bow.
import { Shape, mix, soft } from './shapes.js';

export const Comes = 26, Passes = 74, Stays = 41, Least = 12, Patience = 4.5, Goes = 9;
const Row = [[-3.4, -9.5, 0, 0.8], [2.6, -11, 5, 0.95], [-0.8, -8, 11, 1], [4.8, -12.5, 15, 0.7], [-5.6, -10.5, 19, 0.85], [1.2, -13, 25, 0.75]], Quick = 1.25, From = 30;
export const Stopper = 2;

export function lampsAt(second, held, left = null) {
  return Row.map(([x, y, late, much], i) => {
    const t = second - Comes, z = From - (t * Quick - late), wander = 0.7 * Math.sin(second * 0.31 + i * 2), breath = 0.82 + 0.18 * Math.sin(second * 0.9 + i * 1.7), pass = { at: [x + wander, y + 0.5 * Math.sin(second * 0.24 + i), z], much: much * breath * soft((From + 6 - z) / 14) * soft((z + 38) / 16) };
    if (i !== Stopper || second < Stays) return pass;
    const u = soft((second - Stays) / 7), away = left === null ? 0 : soft((second - left) / Goes), round = second * 0.22, near = [-1.75 + 0.35 * Math.sin(round), -3.1 + 0.25 * Math.sin(second * 0.5), 0.25 + 0.55 * Math.cos(round)], stood = From - ((Stays - Comes) * Quick - late);
    return { at: [mix(mix(x + wander, near[0], u), -9, away), mix(mix(y, near[1], u), -17, away), mix(mix(stood, near[2], u), -15, away)], much: much * breath * mix(1, 1.15, u) * (1 - soft((away - 0.35) / 0.65)) };
  });
}

export const looksAt = (eye, way, at, second) => {
  const d = at.map((v, k) => v - eye[k]), far = Math.hypot(...d);
  return second > Stays && (d[0] * way[0] + d[1] * way[1] + d[2] * way[2]) / far > 0.8;
};

export function bucket() {
  const pail = new Shape(), bow = new Shape(), wood = [0.27, 0.175, 0.1], band = [0.36, 0.27, 0.15], ribbon = [0.3, 0.37, 0.24];
  pail.turned([0, 0, 0], [[0.02, 0.012], [0.115, 0], [0.122, 0.02], [0.145, 0.24], [0.133, 0.24], [0.108, 0.03], [0.01, 0.028]], (i, j) => wood.map((c) => c * (j > 3 ? 0.55 : 0.75 + 0.35 * ((i * 5) % 7) / 7)), 21);
  for (const [r, y] of [[0.127, 0.05], [0.142, 0.19]]) pail.tube(Array.from({ length: 25 }, (_, i) => [r * Math.cos(i * 0.2618), y, r * Math.sin(i * 0.2618)]), 0.0075, band, 5);
  pail.tube(Array.from({ length: 13 }, (_, i) => [0.142 * Math.cos((i / 12) * Math.PI), 0.225 + 0.2 * Math.sin((i / 12) * Math.PI), 0]), 0.0068, band, 6);
  const loop = (side) => Array.from({ length: 13 }, (_, i) => {
    const a = (i / 12) * Math.PI * 2;
    return [side * (0.085 - 0.085 * Math.cos(a)), 0.43 + 0.055 * Math.sin(a) + 0.026 * (1 - Math.cos(a)), 0.014 + 0.013 * Math.sin(a * 0.5)];
  });
  const strip = (line, wide) => bow.sheet(line.length - 1, 1, (i, j) => ({ p: [line[j][0], line[j][1], line[j][2] + (i - 0.5) * wide], colour: ribbon.map((c) => c * (0.85 + 0.2 * Math.abs(Math.sin(j)))) }));
  for (const side of [-1, 1]) {
    strip(loop(side), 0.024);
    strip(Array.from({ length: 8 }, (_, i) => [side * (0.008 + 0.0105 * i), 0.425 - 0.031 * i, 0.016 + 0.009 * Math.sin(i * 1.3 + side)]), 0.022);
  }
  bow.turned([0, 0.412, 0.012], [[0.003, 0], [0.018, 0.008], [0.02, 0.02], [0.014, 0.032], [0.003, 0.036]], ribbon, 9);
  return { pail, bow };
}
