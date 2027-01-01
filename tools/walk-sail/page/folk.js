// What pages tell one another of the game's own people, in small whole numbers beside what each says of its own sailor: where one of them is and what their hands do (a row a person, told by the one page that keeps them), whom somebody is talking with or walking up to, what one of them has just done and said to a player (a line longer than a row may hold goes beside the rows, with the row's number, and the row has what an older page can show), and what a player asks of one whom another page keeps. Here it is packed, unpacked and checked; who keeps whom is the web game's (web-game/site/page/keeping.js).
export const Gestures = ['', 'pointing the way, standing', 'nodding, standing', 'talking, standing', 'hailing, standing', 'shading the eyes, standing', 'clapping, on a seat', 'hauling', 'cheering, standing', 'hands on the hips, standing', 'hammering', 'chin in hand, standing', 'chin in hand, on a seat'];
export const Jobs = ['', 'walk', 'mast', 'line', 'fire', 'steer', 'row', 'saw'], Long = 42, Most = 2, Told = 4, LineLong = 90, LongLine = 220;
const big = 2 ** 31, whole = (v) => Number.isInteger(v) && Math.abs(v) < big, id = (v) => typeof v === 'string' && /^[a-z]{0,12}$/.test(v), flat = (v, n) => Array.from({ length: n }, (_, i) => Math.round(v?.[i] ?? 0));

export function packed(s) {
  return [s.is, s.term, s.age, s.s * 1000, s.place, s.home, s.raft, ...s.at.map((v) => v * 100), s.yaw * 1000, s.sits ? 1 : 0, s.with, s.who, s.band, s.waves, s.pulls, Jobs.indexOf(s.job ?? ''), s.to, s.hauls ? 1 : 0, s.lamp, s.strokes, s.ducks ? 1 : 0, s.steers ? 1 : 0, ...(s.rows ? [1, s.rows[1], s.rows[2]] : [0, 0, 0]), s.points[0], s.points[1] * 1000, s.act[0], s.act[1], s.mast ? 1 : 0, ...flat(s.mast, 7), ...flat(s.saw, 3)].map((v) => Math.round(v));
}

export function unpacked(v) {
  const [is, term, age, s, place, home, raft, x, y, z, yaw, sits, by, who, band, waves, pulls, job, to, hauls, lamp, strokes, ducks, steers, rows, way, hard, n, points, act, name, mast] = v;
  return { is, term, age, s: s / 1000, place, home, raft, at: [x / 100, y / 100, z / 100], yaw: yaw / 1000, sits: !!sits, with: by, who, band, waves, pulls, job: Jobs[job] || null, to, hauls: !!hauls, lamp, strokes, ducks: !!ducks, steers: !!steers, rows: rows ? [1, way, hard] : null, points: [n, points / 1000], act: [act, name], mast: mast ? v.slice(32, 39) : null, saw: v.slice(39, 42) };
}

const isRow = (v) => Array.isArray(v) && v.length === Long && v.every(whole) && v[0] >= 0 && v[0] < Most && v[1] >= 0 && v[4] >= 0 && v[4] < 12 && v[5] >= 0 && v[5] < 12 && v[13] >= 0 && v[13] < 8 && v[14] >= -1 && v[14] < 16 && v[17] >= 0 && v[17] < Jobs.length && v[18] >= 0 && v[18] < 12 && v[30] >= 0 && v[30] < Gestures.length && (v[6] === 0 || (Math.abs(v[7]) < 250 && Math.abs(v[9]) < 300));
const isSaid = (v) => Array.isArray(v) && v.length === 6 && whole(v[0]) && id(v[1]) && id(v[2]) && id(v[3]) && whole(v[4]) && typeof v[5] === 'string' && v[5].length <= LineLong;
const isLong = (v) => Array.isArray(v) && v.length === 2 && whole(v[0]) && typeof v[1] === 'string' && v[1].length <= LongLine;
const isAsked = (v) => Array.isArray(v) && v.length === 4 && whole(v[0]) && id(v[1]) && id(v[2]) && id(v[3]);

export const isFolk = (v) => !!v && typeof v === 'object' && Array.isArray(v.h) && v.h.length <= Most && v.h.every(isRow) && id(v.m ?? '') && id(v.c ?? '') && Array.isArray(v.e ?? []) && (v.e ?? []).length <= Told && (v.e ?? []).every(isSaid) && (v.o === undefined || isAsked(v.o)) && (v.l === undefined || isLong(v.l));
