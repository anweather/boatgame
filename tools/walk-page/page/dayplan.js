// A day above the clouds as numbers alone (the page `a-day-above-the-clouds`, day.js draws it): which hour it is at each second one sits, where the light, the storm, the hole in the cloud, one's own shadow and the white hour stand then, where one's eyes rest and where the one beside looks, and what is said. Two days are never alike and none is left to chance: everything that differs comes from the day's own number. It needs no browser.
export const Long = 336, Turn = (16 * Math.PI) / 180, Rest = 1.5;
const Hours = [[0, 4.82], [18, 5.38], [34, 5.72], [58, 6.28], [74, 6.56], [94, 6.74], [116, 6.96], [138, 7.2], [158, 8.7], [178, 10.4], [192, 11.9], [206, 13.6], [232, 16.3], [246, 17.15], [264, 17.8], [282, 18.28], [294, 18.75], [306, 20.4], [316, 24.8], [326, 27.5], [Long, 28.82]];
const Gazes = [[0, 224, -7], [22, 232, -7], [42, 250, -8], [52, 268, -7], [64, 266, -8], [80, 186, -15], [92, 186, -15], [100, 213, -19], [116, 215, -19], [127, 247, -14], [140, 246, -13], [156, 226, -6], [176, 220, -4], [188, 243, -8], [198, 241, -8], [208, 214, -4], [222, 208, -2], [238, 214, -3], [248, 232, -2], [259, 262, 0], [271, 264, 0], [286, 216, -4], [304, 204, -7], [317, 214, 2], [326, 214, 5], [331, 213, 4], [Long, 224, -7]];
const Looks = [[0, 226, -4], [30, 226, -4], [33, 252, -8], [56, 250, -8], [66, 172, -16], [90, 174, -18], [95, 221, -22], [118, 219, -22], [121, 262, -14], [138, 255, -12], [146, 230, -5], [168, 216, 3], [186, 222, 0], [206, 220, -5], [212, 204, 2], [238, 206, 3], [249, 252, -3], [272, 250, -4], [279, 206, 2], [296, 178, -18], [306, 206, 0], [316, 234, 8], [Long, 226, -4]];
const Said = [{ at: 104, lines: ['Rain on the harbour till noon. They don\'t know it yet.', 'Two ships under there, and one of them is lost. The other is following it.', 'I do feel for them below. All that weather, and nobody tells them.'] }, { at: 206, lines: ['Forty jars off one net. The cloud hasn\'t missed it.', 'It pours in, and it pours out. It never says why.', 'It is dry up here. We drink what the nets kept.'] }, { at: 268, lines: ['There goes the sun, under us. We get it last and give it back late.', 'Tomorrow, wind from the cold side after noon. Tell the harbour, they never look up.', 'It is still now. Even the nets have stopped talking.'] }];

export const clamp = (v, lo = 0, hi = 1) => Math.max(lo, Math.min(hi, v));
export const soft = (a, b, v) => {
  const u = clamp((v - a) / (b - a));
  return u * u * (3 - 2 * u);
};
export const between = (a, b, c, d, v) => soft(a, b, v) * (1 - soft(c, d, v));

export function own(day, k) {
  let h = Math.imul(day + 1, 374761393) ^ Math.imul(k + 7, 668265263);
  h = Math.imul(h ^ (h >>> 13), 1274126177);
  return ((h ^ (h >>> 16)) >>> 0) / 4294967296;
}
const strays = (day, k, much) => (own(day, k) * 2 - 1) * much;

export function flowing(keys, s, c = 1) {
  let i = 1;
  while (i < keys.length - 1 && keys[i][0] < s) i++;
  const slope = (k) => {
    if (k <= 0 || k >= keys.length - 1) return null;
    const before = (keys[k][c] - keys[k - 1][c]) / (keys[k][0] - keys[k - 1][0]), after = (keys[k + 1][c] - keys[k][c]) / (keys[k + 1][0] - keys[k][0]);
    return before * after <= 0 ? 0 : (2 * before * after) / (before + after);
  }, [a, b] = [keys[i - 1], keys[i]], wide = b[0] - a[0], flat = (b[c] - a[c]) / wide, m = slope(i - 1) ?? flat, n = slope(i) ?? flat, u = clamp((s - a[0]) / wide);
  return a[c] + (b[c] - a[c]) * (u * u * (3 - 2 * u)) + wide * (m * (u ** 3 - 2 * u * u + u) + n * (u ** 3 - u * u));
}

export const hourAtSecond = (s) => flowing(Hours, s);
export const gazeAt = (s) => [1, 2].map((c) => (flowing(Gazes, s, c) * Math.PI) / 180);
export const looksAt = (s) => {
  const i = Math.max(1, Looks.findIndex(([at]) => at >= s)), [a, b] = [Looks[i - 1], Looks[i]], u = soft(0, 1, clamp((s - a[0]) / (b[0] - a[0])));
  return [1, 2].map((c) => ((a[c] + (b[c] - a[c]) * u) * Math.PI) / 180);
};

export const wayOf = (high, from) => [Math.sin(from) * Math.cos(high), Math.sin(high), Math.cos(from) * Math.cos(high)];
export function sunAt(hour) {
  const a = ((hour - 6) * Math.PI) / 12, lean = (15 * Math.PI) / 180, x = Math.cos(a), y = Math.sin(a) * Math.cos(lean), z = -Math.sin(a) * Math.sin(lean), s = Math.sin(Turn), c = Math.cos(Turn);
  return [x * c - z * s, y, z * c + x * s];
}
export const highOf = (way) => (Math.asin(clamp(way[1], -1, 1)) * 180) / Math.PI;

export function foldedAt(hour) {
  const h = ((hour % 24) + 24) % 24, off = Math.abs(h - 12), keys = [[0, 0], [2.6, 0], [4.9, 0.5], [5.7, 1], [6.35, 1.3], [7.3, 2], [12, 2]], i = keys.findIndex(([at], k) => k > 0 && at >= off), [a, b] = [keys[i - 1], keys[i]];
  return a[1] + ((b[1] - a[1]) * (off - a[0])) / (b[0] - a[0]);
}

export function lampsAt(s) {
  return s < 150 ? 1 - soft(6, 42, s) : soft(286, 304, s);
}

export function dayAt(day, s) {
  const hour = hourAtSecond(s), whiteAt = 181 + strays(day, 1, 3), grown = soft(192, 252, s), noon = s < whiteAt + 8, bearing = ((208 + strays(day, 2, 7)) * Math.PI) / 180, away = 14800 + 1200 * own(day, 3) + 900 * soft(240, Long, s), holeFrom = ((219 + strays(day, 4, 3)) * Math.PI) / 180;
  return {
    day, s, hour, t: foldedAt(hour), sun: sunAt(hour), quiet: 0,
    fog: between(56, 76, 96, 116, s) * (0.86 + 0.14 * own(day, 5)) + 0.8 * between(268, 290, 318, 332, s),
    hole: { much: between(84, 101, 122, 146, s), from: holeFrom, away: 1880 + 160 * own(day, 6), long: 2150, wide: 980 + 180 * own(day, 7) },
    sail: { much: between(90, 100, 124, 140, s), from: holeFrom + 0.05 - 0.0016 * (s - 90), away: 8300 + 500 * own(day, 12), heads: 0.6 + 5 * own(day, 8) },
    glory: between(120, 128, 138, 147, s),
    pours: between(36, 54, 128, 146, s) + 0.8 * between(244, 258, 296, 320, s),
    white: between(whiteAt, whiteAt + 4, whiteAt + 13, whiteAt + 19, s),
    storm: noon ? { from: ((223 + strays(day, 13, 6)) * Math.PI) / 180, away: 9300 + 1400 * own(day, 14), wide: 600 + 1250 * soft(143, 184, s), much: soft(140, 156, s), flashes: 0 } : { from: bearing, away, wide: 700 + (2000 + 500 * own(day, 9)) * grown, much: 1 - soft(Long - 14, Long - 3, s), flashes: 0.62 * soft(280, 292, s) * (1 - soft(Long - 22, Long - 10, s)) },
    clouds: 1000 * own(day, 10) + 1900 * day + s * (9 + 3 * own(day, 11)),
  };
}

export function saidOn(day) {
  return Said.map(({ at, lines }, k) => ({ at: at + strays(day, 20 + k, 2), text: lines[Math.floor(own(day, 30 + k) * lines.length)] }));
}
