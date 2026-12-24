// The one voyage of the page (brief 421): from a kilometre off, where the island is whole, along it until daylight opens through it, in with the wind come round behind, under the wedged stone and out into the evening. Where it begins, where one turns in, which way the wind blows and what hour it is on the way, and the gusts that run up the cut from behind, dark on the water before they are felt. No drawing here.
import { edge } from './sums.js';

const mix = (a, b, t) => a + (b - a) * t, turned = (a) => Math.atan2(Math.sin(a), Math.cos(a));
export const Voyage = { Aside: 19, Off: 1000, TurnsIn: 640, Strong: 2.7, Veers: 34, GustEvery: 38, GustRuns: 10.5, GustLong: 34, GustMore: 0.42, Morning: 0.36, AtTheMouth: 0.5, AtTheEnd: 0.84, Evening: 0.955 };

export function voyageOf(isle) {
  const { along, across, opens, stoneAt, beachAt } = isle.facts, V = Voyage, L = isle.longHalf, enters = Math.sign(stoneAt - beachAt), mid = ((opens[0] + opens[1]) * Math.PI) / 360, back = Math.sin(mid) * along[0] + Math.cos(mid) * along[1] > 0 ? 1 : -1, gate = mid + (back === -enters ? 0 : Math.PI);
  const mouth = isle.at(isle.mid(-enters * L), -enters * L), way = [Math.sin(gate), Math.cos(gate)], shore = Math.hypot(...mouth), hand = across[0] * isle.facts.side + 1e-6 > 0 ? 1 : -1;
  const from = gate + (hand * V.Aside * Math.PI) / 180, begins = [Math.sin(from) * (shore + V.Off), Math.cos(from) * (shore + V.Off)], turnsIn = [mouth[0] + way[0] * V.TurnsIn, mouth[1] + way[1] * V.TurnsIn];
  const course = [turnsIn[0] - begins[0], turnsIn[1] - begins[1]], long = Math.hypot(...course), sets = course.map((x) => x / long), inward = [along[0] * enters, along[1] * enters];
  const opened = (x, z) => {
    const b = (Math.atan2(x, z) * 180) / Math.PI, off = (a) => ((((b - a) % 180) + 270) % 180) - 90;
    return Math.hypot(x, z) > shore && off(opens[0]) > -0.4 && off(opens[1]) < 0.4;
  };
  const begun = () => ({ stage: 'along', turnedAt: 0, most: 0, seen: false });
  const goes = (was, x, z, now) => {
    const at = { ...was }, [, v] = isle.inCut(x, z), in_ = v * enters, done = ((x - begins[0]) * sets[0] + (z - begins[1]) * sets[1]) / long;
    if (opened(x, z)) at.seen = true;
    if (at.stage === 'along') {
      at.most = Math.max(at.most, Math.min(1, done));
      if (done > 1.07 || (at.seen && !opened(x, z) && done > 0.85)) Object.assign(at, { stage: 'in', turnedAt: now });
    }
    if (at.stage === 'in' && in_ > -L) at.stage = 'between';
    if (at.stage === 'between' && in_ > L + 90) at.stage = 'out';
    if (at.stage === 'between' || at.stage === 'out') at.most = Math.max(at.most, 1 + (in_ + L) / (2 * L));
    return at;
  };
  const wind = (at, now) => {
    const t = at.stage === 'along' ? 0 : edge(0, V.Veers, now - at.turnedAt), a = Math.atan2(...sets), b = a + turned(Math.atan2(...inward) - a) * t;
    return [Math.sin(b) * V.Strong, Math.cos(b) * V.Strong];
  };
  const hour = (at) => (at.stage === 'along' || at.stage === 'in' ? mix(V.Morning, V.AtTheMouth, at.stage === 'in' ? 1 : at.most) : at.most < 2 ? mix(V.AtTheMouth, V.AtTheEnd, at.most - 1) : mix(V.AtTheEnd, V.Evening, Math.min(1, (at.most - 2) * 2.2)));
  const gust = (now, v) => {
    const t = now % V.GustEvery, front = -enters * (L + 60) + enters * V.GustRuns * t * (2 * L + 240) / (V.GustRuns * V.GustEvery), behind = (front - v) * enters;
    return { v: front - enters * 0.5 * V.GustLong, felt: edge(-4, 3, behind) * (1 - edge(V.GustLong, V.GustLong * 1.8, behind)), dark: 0.9 };
  };
  return { enters, mouth, begins, turnsIn, sets, inward, opened, begun, goes, wind, hour, gust, hand };
}
