// The moments the page opens at, looked for in the passages themselves by the game's rules, so that each shows what it is named for: which world and passage, how many seconds out, where the raft lies, how she heads and where one looks.
const deg = 180 / Math.PI, turnTo = (a, b) => ((((b - a) % 360) + 540) % 360) - 180;

export function placed(R) {
  const by = R.PassageSigns_Settings$.Usual, at2 = (x, y) => R.Vector2$.make(x, y), worlds = [], pace = 1.7;
  for (let seed = 1; seed <= 24; seed++) for (let n = 0; n < 6; n++) worlds.push(R.WayPassage$.make(seed, n));
  const see = (p, at, t) => R.PassageSigns$.At(p, at, t, by), home = (p, at, t) => R.PassageSigns$.OfHome(p, at, t, by), bearing = (v) => R.WayPassage$.Bearing(v);
  const along = (p, far, aside = 0) => { const w = R.WayPassage$.Way(p.bearing); return at2(p.start.x + w.x * far + w.y * aside, p.start.y + w.y * far - w.x * aside); };
  const seek = (id, name, wants, looks = (p) => p.bearing, from = [0, 9500], aside = 0, step = 60) => {
    let best = null;
    for (const p of worlds) for (let far = from[0]; far < Math.min(from[1], p.length - 1500); far += step) for (const day of [0, 1200, 2400]) {
      const t = far / pace + day * (from[1] < 3000 ? 1 : 0), at = along(p, far, aside), s = see(p, at, t), h = home(p, at, t), good = wants(p, s, h, at, t);
      if (good > (best?.good ?? 0)) best = { good, p, at, t, s, h };
    }
    if (!best) throw new Error(`no passage shows ${id}`);
    const { p, at, t, s, h } = best;
    return { id, name, seed: p.seed, number: p.number, seconds: t, at: [at.x, at.y], heading: p.bearing, look: looks(p, s, h) };
  };
  const steady = (p) => Math.abs(Math.sin(p.bearing / deg));
  const first = worlds.find((p) => p.cloud && p.reach > 1700 && see(p, p.start, 0).sun > 0.9 && Array.from({ length: 20 }, (_, i) => p.currents.StreamShare(along(p, i * 500))).some((v) => v > 0.5)) ?? worlds[0];
  return [
    { id: 'slip', name: 'The slip at home', seed: first.seed, number: first.number, seconds: 0, at: [first.start.x, first.start.y], heading: first.bearing, look: first.bearing, moored: true },
    seek('evening', 'An evening off home', (p, s, h) => (h.birds > 0.95 && h.land > 0.8 && s.overcast < 0.5 && s.sunWay.y > 0.05 && s.sunWay.y < 0.2 ? h.cloud + 1 - s.overcast + 0.5 * Math.cos(turnTo(bearing(h.way), 270) / deg) : 0), (p, s, h) => bearing(h.way), [150, 1100], 0, 50),
    seek('noon', 'Open sea', (p, s, h) => (h.land < 0.01 && s.land < 0.01 && s.sun > 0.95 && s.hour > 8 && s.hour < 9.6 ? 2 - s.overcast - s.cloud : 0), (p) => p.bearing, [3000, 8000]),
    seek('foam', 'The line of foam', (p, s) => (s.foamAway < 52 && s.foamAway > 22 && s.sun > 0.9 && s.sunWay.y > 0.3 && s.stream < 0.5 && s.landAway > 3000 && Math.abs(turnTo(bearing(s.foamWay), p.bearing)) < 50 ? 2 - s.overcast - s.foamAway / 400 : 0), (p, s) => bearing(s.foamWay), [2500, 9000], 0, 10),
    seek('cloud', 'The cloud that stays', (p, s) => (s.cloud > 0.9 && s.land < 0.01 && s.green > 0.9 && s.overcast < 0.45 ? 1 + s.cloud - s.overcast : 0), (p, s) => bearing(s.isleWay), [4000, 9500]),
    seek('dusk', 'Birds at dusk', (p, s) => (s.birds > 0.9 && s.land < 0.01 && s.sunWay.y > 0.02 && s.sunWay.y < 0.14 && s.overcast < 0.55 ? 1 + 0.6 * Math.cos(turnTo(bearing(s.isleWay), 262) / deg) - s.overcast : 0), (p, s) => bearing(s.isleWay), [4500, 9500]),
    seek('night', 'Night, the star that stays', (p, s) => (s.star > 0.99 && s.night > 0.99 && s.land < 0.01 ? 2 - s.overcast - s.northBank - 0.3 * steady(p) : 0), () => 0, [3000, 8000]),
    seek('grey', 'Grey, only the swell', (p, s) => (s.overcast > 0.93 && s.sunWay.y > 0.3 && s.northBank > 0.4 && s.land < 0.01 && s.cloud < 0.01 ? s.overcast + 1 - p.reach / 3000 : 0), (p) => p.bearing, [2500, 8500]),
    seek('raised', 'The island raised', (p, s) => (s.land > 0.75 && s.sun > 0.9 && s.landAway > 1000 && s.sunWay.y < 0.7 ? s.land + 1 - s.overcast + (p.cloud ? 0.5 : 0) : 0), (p, s) => bearing(s.isleWay), [5500, 11500]),
  ];
}
