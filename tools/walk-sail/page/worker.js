// Sails the raft beside the page, on another of the machine's cores: the game's own C# (sails.js, turned by tools/walk-code), told each frame how long has passed, who stands where and what the hands push, or what the page that sails her said, and answering with one row of numbers to draw by and her word for the others. The ground under the two places' water comes once, as the heights the page draws.
import { bedOf } from './bed.js';
import { blowsAt, puffsNear } from './puffs.js';
import { Aboard$ } from './sails.js';

const Told = 32;
let aboard = null, heads = [], puffs = [], grounds = new Map(), spent = 0;

const bedAt = ({ x, y }) => bedOf(grounds.values(), x, y);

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
  postMessage({ said: out, spent, time: she.boat.time + left, tied: she.boat.step.tied, late: aboard.late, wrong: aboard.alike.wrong, heard: aboard.alike.heard, leapt: aboard.alike.leapt, scrapes: she.scrapes, drawn: she.drawn, puffed: she.puffed, puffs, trip: aboard.squall ? Array.from((aboard.squall.Say(she), aboard.squall.said)) : null, ...more }, [out.buffer]);
}

onmessage = ({ data }) => {
  if (data.begin) {
    const { told, places, further, clock, leg } = data.begin;
    aboard = Aboard$.make(Float32Array.from(told));
    const { she } = aboard;
    heads = [places.slice(0, 2), places.slice(2, 4), ...(further ?? [])];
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
  if (data.reefs) for (const r of data.reefs) aboard.she.Reef(...r.map(Math.fround));
  if (data.posts) for (const [x, z, r] of data.posts) aboard.she.Post(x, z, r);
  if (data.ground) return void grounds.set(data.ground.key, data.ground);
  if (data.ties) aboard.she.TiedAt(...data.ties);
  if (data.lays) {
    aboard.alike.Takes(aboard.she, data.lays);
    aboard.alike.Forgets();
  }
  if (data.castOff) aboard.she.CastOff();
  if (data.puts) aboard.she.Put(...data.puts);
  if (data.leg !== undefined) aboard.she.Begins(data.leg);
  if (data.chooses !== undefined) aboard.she.Chooses(data.chooses);
  if (data.squalls) aboard.Squalls(...data.squalls.map(Math.fround));
  if (data.noSquall) aboard.squall = null;
  if (data.noGusts) heads = null;
  if (data.breaks) aboard.she.boat.step.BreakMast();
  if (data.mends) aboard.she.Whole();
  if (data.furls !== undefined) aboard.she.furled = data.furls;
  if (data.seconds === undefined) return;
  const began = performance.now(), { seconds, now, sailors, steer, haul, sheeted, mateSheet, follows, ashore, ownSheet, tended, rowsToo, words, oars } = data;
  aboard.Follows(follows);
  for (const w of words ?? []) aboard.Hears(w, now);
  for (let i = 0; i < aboard.sailors.length; i++) {
    const s = sailors[i];
    aboard.Stands(i, !!s, s?.x ?? 0, s?.z ?? 0, !!s?.oar);
  }
  if (!follows) aboard.Holds(sheeted);
  Object.assign(aboard, { steer, haul, sheetWanted: mateSheet ?? -1, ashore, ownSheet, tended: !!tended, rowsToo: rowsToo ?? -1 });
  aboard[oars?.how ?? 'Rows'](...(oars?.by ?? [0, 0]).map(Math.fround));
  const { x, z } = aboard.she.boat.body.position, toward = aboard.she.weather.windToward;
  puffs = !heads || aboard.squall?.said[0] ? [] : puffsNear([x, z], aboard.she.boat.time, [toward.x, toward.y], heads);
  aboard.she.blown = blowsAt(puffs, [x, z]);
  aboard.Pass(seconds, now);
  answer(data, began);
};

postMessage({ awake: true });
