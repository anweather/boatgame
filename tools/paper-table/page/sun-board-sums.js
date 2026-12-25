// The sun board on the paper table, as plain sums with no page: the cloud cards as printed, the marks round the deck, notches in the board's rim, and the text one sends.
import { clock, fromText, toText } from './text.js';

export const Clouds = [
  [8, 'Clear over the haze. The wind holds steady.'], [9, 'Sun. The wind begins to go round.'], [10, 'Cloud covers the sun. The wind goes round fast.'], [11, 'The sun, through a gap. The wind still goes round.'],
  [12, 'The sun overhead. The wind still goes round.'], [13, 'Cloud covers the sun. The wind still goes round.'], [14, 'Sun. The wind holds steady.'], [15, 'Sun. The wind begins to go round again.'],
  [16, 'Sun, getting low. The wind still goes round.'], [17, 'Cloud covers the sun. The wind goes round fast.'], [18, 'The sun sets. The birds fly home.'],
];
export const FirstHour = 8, LastHour = 18;
export const Asks = [
  ['fun', 'Is it fun to cut a notch and line up the shadow? The first time, and the last: a grin, fine, or a chore?'],
  ['way', 'Does it find the way? The lone rock and the low island: found at which hour, or missed?'],
  ['choice', 'Is it a real choice when to use it? Why, those times?'],
  ['argued', 'A rule you argued over, or had to make up?'],
  ['change', 'The one change before the next play?'],
  ['again', 'Would you cut another notch now, for nothing? Play it again?'],
];
export const Signs = { rock: 'A rock', hill: 'A hill', palm: 'A palm', cross: 'A cross' };
export const Hex = 9.02;

export const round60 = (mark) => ((mark % 60) + 60) % 60;
export const markOf = (degrees) => round60(Math.round(degrees / 3) / 2);
export const markWords = (mark) => `${Math.floor(mark)}${mark % 1 ? '½' : ''}`;
export const crewTable = () => ({ hour: FirstHour, seen: 3, turns: { board: 150, shadow: 290, pointer: 60 }, notches: [], lines: [], disc: null });
export const holderSheet = () => ({ dots: [], small: null, big: null, headings: {} });
export const nextHour = (state) => { state.hour = Math.min(LastHour, state.hour + 1); state.seen = Math.max(state.seen, Math.min(Clouds.length, state.hour - FirstHour + 3)); return `It is ${state.hour} h`; };
export const slide = (state) => { state.seen = Math.min(Clouds.length, state.seen + 1); return `The cover slid on: ${Clouds[state.seen - 1][0]} h is seen`; };
export const snip = (state, sign) => { state.notches.push({ at: round60((state.turns.pointer - state.turns.board) / 6), sign }); return `A notch cut, with ${Signs[sign].toLowerCase()} beside it, at mark ${markWords(markOf(state.turns.pointer))}`; };
export const notchNow = (state, i) => round60(state.notches[i].at + state.turns.board / 6);

const Mark = 'SUN-BOARD-TABLE:';
export const believed = (game) => (game && ['crew', 'holder'].includes(game.role) && Array.isArray(game.moves) && game.notes && (game.role === 'crew' ? Array.isArray(game.state?.notches) && Array.isArray(game.state.lines) && game.state.turns && Number.isInteger(game.state.hour) && Number.isInteger(game.state.seen) : Array.isArray(game.state?.dots) && game.state.headings) ? { ...game, past: Array.isArray(game.past) ? game.past : [] } : null);
export const packed = (game) => toText(Mark, { ...game, past: [] });
export const unpacked = (text) => believed(fromText(Mark, text));
export const report = (game) => [
  `THE SUN BOARD, on a table in the browser (${game.role === 'crew' ? "the crew's table" : "the chart holder's sheet"})`, `Laid out: ${new Date(game.began).toISOString().slice(0, 16).replace('T', ' ')} UTC; ${game.moves.length ? Math.round((game.moves.at(-1).t - game.began) / 60000) : 0} minutes`, '',
  ...(game.role === 'crew' ? [`Notches cut: ${game.state.notches.length}`, '', ...Asks.flatMap(([key, asks], i) => [`${i + 1}. ${asks}`, `   ${(game.notes[key] || '-').replace(/\n/g, '\n   ')}`])] : ['The headings, at the start of the hour and after they turned:', ...Object.entries(game.state.headings).map(([hour, [start, after]]) => `  ${hour} h: ${start || '-'}, ${after || '-'}`)]),
  '', 'THE MOVES (minutes:seconds)', ...game.moves.filter((m) => m.text).map((m) => `${clock(m.t - game.began).padStart(6)}  ${m.back ? '(taken back) ' : ''}${m.text}`),
].join('\n');
