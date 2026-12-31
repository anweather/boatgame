// Sails the raft beside the page, on another of the machine's cores: the game's own C# (sails.js, turned by tools/walk-code), told each frame how long has passed, who stands where and what the hands push, or what the page that sails her said, and answering with one row of numbers to draw by and her word for the others. The ground under the two places' water comes once, as the heights the page draws.
import { Aboard$ } from './sails.js';

const Deep = -30, Told = 32;
let aboard = null, grounds = new Map(), spent = 0;

function bedAt({ x, y }) {
  for (const { frame: f, grids } of grounds.values()) {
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

const bank = ({ waves }) => Array.from({ length: waves.count }, (_, i) => {
  const w = waves.waves.a[i];
  return [w.dir.x, w.dir.y, w.k, w.a, w.q * w.a, w.omega];
});

function answer(asked, began) {
  const { she } = aboard, { waves, gusts } = she;
  aboard.Say(asked.seconds);
  const left = aboard.said[30], n = waves.count, at = Told + aboard.sail.points.length * 3, out = asked.said ?? new Float32Array(at + 64 + 20);
  out.set(aboard.said);
  for (let i = 0; i < n; i++) out[at + i] = (waves.phaseHere[i] + waves.waves.a[i].omega * left) % 6.283185307179586;
  gusts.waves.forEach((g, i) => out.set([g.x, g.y, g.z, g.w], at + 64 + i * 4));
  const more = {};
  if (she.turned) Object.assign(more, { waves: bank(she), wind: [she.weather.windToward.x, she.weather.windToward.y] });
  she.turned = false;
  if (asked.wantsWord && !aboard.follows) more.word = [...aboard.Word()];
  if (asked.heights) more.heights = asked.heights.map(([x, z]) => she.SeaAt(Math.fround(x), Math.fround(z)));
  spent = spent * 0.95 + (performance.now() - began) * 0.05;
  postMessage({ said: out, spent, time: she.boat.time + left, tied: she.boat.step.tied, late: aboard.late, wrong: aboard.alike.wrong, heard: aboard.alike.heard, leapt: aboard.alike.leapt, trip: aboard.squall ? Array.from((aboard.squall.Say(she), aboard.squall.said)) : null, ...more }, [out.buffer]);
}

onmessage = ({ data }) => {
  if (data.begin) {
    const { told, places, further, clock, leg } = data.begin;
    aboard = Aboard$.make(Float32Array.from(told));
    const { she } = aboard;
    she.Lies(...places.map(Math.fround));
    for (const to of further ?? []) she.Further(...to.map(Math.fround));
    if (clock) she.boat.time = clock;
    if (leg) she.Begins(leg);
    she.bedAt = bedAt;
    she.boat.LayOnSea();
    she.turned = false;
    return void postMessage({ ready: true, fold: she.Fold, waves: bank(she) });
  }
  if (!aboard) return;
  if (data.posts) for (const [x, z, r] of data.posts) aboard.she.Post(x, z, r);
  if (data.ground) return void grounds.set(data.ground.key, data.ground);
  if (data.ties) aboard.she.TiedAt(...data.ties);
  if (data.castOff) aboard.she.CastOff();
  if (data.puts) aboard.she.Put(...data.puts);
  if (data.leg !== undefined) aboard.she.Begins(data.leg);
  if (data.chooses !== undefined) aboard.she.Chooses(data.chooses);
  if (data.squalls) aboard.Squalls(...data.squalls.map(Math.fround));
  if (data.noSquall) aboard.squall = null;
  if (data.mends) aboard.she.Whole();
  if (data.furls !== undefined) aboard.she.furled = data.furls;
  if (data.seconds === undefined) return;
  const began = performance.now(), { seconds, now, sailors, steer, haul, sheeted, mateSheet, follows, ashore, ownSheet, words, oars } = data;
  aboard.Follows(follows);
  for (const w of words ?? []) aboard.Hears(w, now);
  for (let i = 0; i < aboard.sailors.length; i++) {
    const s = sailors[i];
    aboard.Stands(i, !!s, s?.x ?? 0, s?.z ?? 0, !!s?.oar);
  }
  if (!follows) aboard.Holds(sheeted);
  Object.assign(aboard, { steer, haul, sheetWanted: mateSheet ?? -1, ashore, ownSheet });
  aboard[oars?.how ?? 'Rows'](...(oars?.by ?? [0, 0]).map(Math.fround));
  aboard.Pass(seconds, now);
  answer(data, began);
};

postMessage({ awake: true });
