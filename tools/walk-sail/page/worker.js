// Sails the raft beside the page, on another of the machine's cores: the game's own C# (sails.js, turned by tools/walk-code), told each frame how long has passed, who stands where and what the hands push, and answering with one row of numbers to draw by. The ground under the two places' water comes once, as the heights the page draws.
import { Aboard$ } from './sails.js';

const Deep = -30, Told = 32;
let aboard = null, grounds = [], spent = 0, asked = 0;

function bedAt({ x, y }) {
  for (const { frame: f, grids } of grounds) {
    const dx = x - f.at[0], dz = y - f.at[1], u = f.side[0] * dx + f.side[1] * dz + f.middle[0], v = f.ahead[0] * dx + f.ahead[1] * dz + f.middle[1];
    for (const g of grids) {
      const a = (u - g.x) / g.step, b = (v - g.z) / g.step;
      if (!(a >= 0 && b >= 0 && a < g.wide - 1 && b < g.deep - 1)) continue;
      const i = a | 0, j = b | 0, s = a - i, t = b - j, k = j * g.wide + i, h = g.heights;
      return (h[k] * (1 - s) + h[k + 1] * s) * (1 - t) + (h[k + g.wide] * (1 - s) + h[k + g.wide + 1] * s) * t;
    }
  }
  return Deep;
}

function answer(said, dt) {
  const { she } = aboard, { body } = she.boat, on = aboard.said[30], began = performance.now();
  aboard.Say(dt);
  const { waves, gusts } = she, n = waves.count, out = said ?? new Float32Array(Told + aboard.sail.points.length * 3 + 64 + 20), left = aboard.said[30];
  out.set(aboard.said);
  const w = body.angularVelocity, half = left * 0.5, q = [w.x * half, w.y * half, w.z * half, 1], [a, b, c, d] = [body.rotation.x, body.rotation.y, body.rotation.z, body.rotation.w];
  const t = [q[3] * a + q[0] * d + q[1] * c - q[2] * b, q[3] * b - q[0] * c + q[1] * d + q[2] * a, q[3] * c + q[0] * b - q[1] * a + q[2] * d, q[3] * d - q[0] * a - q[1] * b - q[2] * c], l = Math.hypot(...t);
  for (let k = 0; k < 4; k++) out[3 + k] = t[k] / l;
  for (const [k, v] of ['x', 'y', 'z'].entries()) out[k] = body.position[v] + body.velocity[v] * left;
  const at = Told + aboard.sail.points.length * 3;
  for (let i = 0; i < n; i++) out[at + i] = (waves.phaseHere[i] + waves.waves.a[i].omega * left) % 6.283185307179586;
  gusts.waves.forEach((g, i) => out.set([g.x, g.y, g.z, g.w], at + 64 + i * 4));
  spent = spent * 0.95 + (performance.now() - began + asked) * 0.05;
  postMessage({ said: out, spent, trip: aboard.squall ? Array.from((aboard.squall.Say(she), aboard.squall.said)) : null, time: she.boat.time, tied: she.boat.step.tied, late: aboard.late, steps: on }, [out.buffer]);
}

onmessage = ({ data }) => {
  if (data.begin) {
    const { told, posts } = data.begin;
    aboard = Aboard$.make(Float32Array.from(told));
    for (const [x, z, r] of posts) aboard.she.Post(x, z, r);
    aboard.she.bedAt = bedAt;
    const { waves } = aboard.she;
    postMessage({ ready: true, fold: aboard.she.Fold, waves: Array.from({ length: waves.count }, (_, i) => {
      const w = waves.waves.a[i];
      return [w.dir.x, w.dir.y, w.k, w.a, w.q * w.a, w.omega];
    }) });
    return;
  }
  if (data.posts) for (const [x, z, r] of data.posts) aboard.she.Post(x, z, r);
  if (data.ground) return void grounds.push(data.ground);
  if (!aboard) return;
  if (data.ties) aboard.she.TiedAt(...data.ties);
  if (data.castOff) aboard.she.CastOff();
  if (data.squalls) aboard.Squalls(...data.squalls);
  if (data.puts) aboard.she.Put(...data.puts);
  if (data.seconds === undefined) return;
  const { seconds, sailors, steer, haul, sheet, oars = [0, 0] } = data;
  sailors.forEach((s, i) => aboard.Stands(i, s.on, s.x, s.z, s.oar));
  aboard.Holds(sheet);
  Object.assign(aboard, { steer, haul });
  aboard.Rows(...oars);
  const began = performance.now();
  aboard.Pass(seconds);
  asked = performance.now() - began;
  answer(data.said, seconds);
};
