// What can be done on the paper table, as plain sums with no page: where each piece lies, one job after another, what the storm's hand takes away, the two numbers at the end, and the text one sends.
import { Charts, Fire, HomeRows, Households, Landings, LastSet, Numbered, Questions, Signs, Things, signOf } from './kit.js';

export const Square = 80, Tall = 96, Deck = 12, ShoreSquares = 11;
export const Pieces = Object.fromEntries([...Households.map((h) => [h.id, { ...h, squares: h.folk.length, people: true }]), ...Things.map((t) => [t.id, { ...t, people: false }])]);
export const Ids = Object.keys(Pieces);
export const HomeSpots = Object.fromEntries(HomeRows.flatMap((row, r) => row.map((id, i) => [id, { x: row.slice(0, i).reduce((n, other) => n + Pieces[other].squares, 0) * Square, y: r * (Tall + 3) }])));

export const fresh = (chart, set, players) => ({
  chart, set, players, speaks: {}, day: 1, ship: 'home', turned: {}, worn: {}, stays: {}, loaded: [], turn: 0, lastJob: null, lastLanding: 0, crossings: 0, top: Ids.length,
  at: Object.fromEntries(Ids.map((id, i) => [id, { zone: 'home', ...HomeSpots[id], z: i }])),
});
export const copyOf = (state) => JSON.parse(JSON.stringify(state));
export const inZone = (state, zone) => Ids.filter((id) => state.at[id].zone === zone);
export const aboard = (state) => Ids.filter((id) => ['open', 'lower', 'tow'].includes(state.at[id].zone));

export const freeColumn = (state, id, deck, wanted) => {
  const taken = new Set(inZone(state, deck).filter((other) => other !== id).flatMap((other) => Array.from({ length: Pieces[other].squares }, (_, i) => state.at[other].col + i)));
  const size = Pieces[id].squares, columns = Array.from({ length: Deck - size + 1 }, (_, i) => i).filter((c) => Array.from({ length: size }, (_, i) => c + i).every((square) => !taken.has(square)));
  const near = columns.sort((a, b) => Math.abs(a - wanted) - Math.abs(b - wanted))[0];
  return near !== undefined && Math.abs(near - wanted) <= size ? near : -1;
};
export const refusal = (state, id, to) => {
  if ((to.zone === 'open' || to.zone === 'lower') && to.col < 0) return "It doesn't fit there: those squares are taken.";
  if (to.zone === 'tow' && inZone(state, 'tow').some((other) => other !== id)) return 'Something is towed already.';
  return '';
};
const ZoneNames = { home: 'home', open: 'the open deck', lower: 'the lower deck', tow: 'the tow', new: 'the new home', sea: 'the sea' };
const isShip = (zone) => ['open', 'lower', 'tow'].includes(zone);
export const lay = (state, id, to) => {
  const from = state.at[id], was = from.zone;
  state.at[id] = { ...to, z: ++state.top };
  if (was === to.zone) return '';
  let job = '';
  if (was === 'home' && isShip(to.zone)) {
    state.lastJob = state.turn;
    job = `, job ${state.loaded.push(id)} of the day (${state.players[state.turn]})`;
    state.turn = (state.turn + 1) % state.players.length;
  }
  if (to.zone === 'home' && state.loaded.includes(id)) {
    state.loaded = state.loaded.filter((other) => other !== id);
    state.turn = (state.turn + state.players.length - 1) % state.players.length;
    state.lastJob = state.loaded.length ? (state.turn + state.players.length - 1) % state.players.length : null;
  }
  if (to.zone === 'new' && isShip(was)) state.lastLanding = state.day;
  return `${Pieces[id].name}: from ${ZoneNames[was]} to ${ZoneNames[to.zone]}${job}`;
};
export const shoreRows = (state, room) => {
  const rows = [];
  for (const id of inZone(state, 'new').sort((a, b) => state.at[a].z - state.at[b].z)) {
    const size = Pieces[id].squares, row = rows.find((r) => r.used + size <= ShoreSquares);
    if (row) { row.ids.push(id); row.used += size; } else rows.push({ ids: [id], used: size });
  }
  const step = Math.min(Tall + 4, rows.length > 1 ? (room - Tall) / (rows.length - 1) : 0);
  rows.forEach((row, r) => { let x = 0; for (const id of row.ids) { state.at[id] = { zone: 'new', x, y: r * step, z: ++state.top }; x += Pieces[id].squares * Square; } });
};
export const ashore = (state, room) => {
  const ids = aboard(state), home = state.ship === 'home';
  if (!home && ids.some((id) => Pieces[id].people)) state.crossings++;
  for (const id of ids) lay(state, id, home ? { zone: 'home', ...HomeSpots[id] } : { zone: 'new', x: 0, y: 0 });
  if (!home) shoreRows(state, room);
  return ids.length ? `Everything ashore at ${home ? 'home' : 'the new home'}: ${ids.map((id) => Pieces[id].name).join(', ')}` : '';
};
export const nextDay = (state) => {
  state.day++;
  state.loaded = [];
  return `Day ${state.day}: ${Signs[signOf(state.set, state.day)].name}`;
};
export const sweep = (state, where) => {
  const zones = where === 'home' ? ['home'] : ['open', 'tow'], taken = [], tired = [];
  for (const id of Ids.filter((one) => zones.includes(state.at[one].zone))) {
    if (Pieces[id].people) { state.worn[id] = true; tired.push(id); } else { state.at[id] = { zone: 'sea', z: ++state.top }; taken.push(id); }
  }
  const names = (ids) => ids.map((id) => Pieces[id].name).join(', ') || 'nothing';
  return `The storm ${where === 'home' ? 'at home' : 'on the open deck and the tow'}: lost ${names(taken)}; worn ${names(tired)}`;
};
export const sail = (state, place) => {
  const nameOf = (id) => { const p = Charts[state.chart].places.find((one) => one.id === id); return p.under?.replace('|', ' ') ?? p.beside ?? `place ${p.mark}`; };
  const said = `The ship: from ${nameOf(state.ship)} to ${nameOf(place)}`;
  state.ship = place;
  return said;
};
export const landingsAt = (place) => Object.keys(Landings).filter((k) => Landings[k].place === place);
export const chosen = (state) => Object.keys(Landings).filter((k) => state.turned[k]);

export const numbers = (state) => {
  const came = inZone(state, 'new').filter((id) => !Pieces[id].people), stays = Households.filter((h) => state.stays[h.id]);
  const worn = Households.filter((h) => state.worn[h.id] && !state.stays[h.id]).length, saved = came.reduce((n, id) => n + Pieces[id].days, 0), adds = chosen(state).reduce((n, k) => n + Landings[k].adds, 0);
  return { dear: came.filter((id) => Pieces[id].of && !state.stays[Pieces[id].of]).length, of: 8 - stays.length, last: state.lastLanding, worn, adds, saved, roof: state.lastLanding + 30 + 2 * worn + adds - saved, stays: stays.map((h) => h.name) };
};
export const clock = (ms) => { const s = Math.max(0, Math.round(ms / 1000)); return `${Math.floor(s / 60)}:${String(s % 60).padStart(2, '0')}`; };
export const report = (game) => {
  const { state, moves, notes } = game, sum = numbers(state), left = Ids.filter((id) => !Pieces[id].people && state.at[id].zone !== 'new').map((id) => Pieces[id].name);
  const minutes = moves.length ? Math.round((moves.at(-1).t - game.began) / 60000) : 0;
  return [
    'A NEW HOME, the paper prototype on a table in the browser', `Laid out: ${new Date(game.began).toISOString().slice(0, 16).replace('T', ' ')} UTC`,
    `Players: ${state.players.join(', ')}`, `Play: ${state.chart === 'two' ? 'two, the storm first' : 'one, the island known'}; storm ${state.set}; ${minutes} minutes`,
    ...state.players.map((name, i) => `${name} spoke for: ${Households.filter((h) => state.speaks[h.id] === i).map((h) => h.name).join(', ')}`), '',
    `The new home's name: ${notes.name || '-'}`, `Landed at: ${chosen(state).map((k) => Landings[k].name).join(', ') || '-'}`, `Crossings with people aboard: ${state.crossings}`,
    `Dear things brought: ${sum.dear} of ${sum.of}`, `The last roof's day: ${sum.last} + 30 + ${2 * sum.worn} (${sum.worn} worn) + ${sum.adds} (the landing) - ${sum.saved} (the things) = ${sum.roof}`,
    `Not brought: ${left.join(', ') || 'nothing'}`, `Stayed: ${sum.stays.join(', ') || 'nobody'}`, '',
    ...Questions.flatMap(([key, asks], i) => [`${i + 1}. ${asks}`, `   ${(notes[key] || '-').replace(/\n/g, '\n   ')}`]), '', 'THE MOVES (minutes:seconds, the day)',
    ...moves.filter((m) => m.text).map((m) => `${clock(m.t - game.began).padStart(6)}  day ${String(m.day).padStart(2)}  ${m.back ? '(taken back) ' : ''}${m.text}`),
  ].join('\n');
};

const Mark = 'A-NEW-HOME-TABLE:';
export const packed = (game) => Mark + btoa(String.fromCharCode(...new TextEncoder().encode(JSON.stringify({ ...game, past: [] }))));
export const believed = (game) => {
  const s = game?.state, ok = s && Charts[s.chart] && Number.isInteger(s.set) && s.set >= 1 && s.set <= LastSet && Number.isInteger(s.day) && s.day >= 1 && Array.isArray(s.players) && s.players.length > 0 && Array.isArray(s.loaded) && Array.isArray(game.moves) && game.notes && Ids.every((id) => ZoneNames[s.at?.[id]?.zone]);
  return ok ? { ...game, past: Array.isArray(game.past) ? game.past : [] } : null;
};
export const unpacked = (text) => {
  try {
    const found = text.replace(/\s+/g, '').split(Mark)[1];
    return believed(JSON.parse(new TextDecoder().decode(Uint8Array.from(atob(found), (c) => c.charCodeAt(0)))));
  } catch { return null; }
};
export const fireSteps = (state) => [
  { kind: 'opens', text: Fire.opens }, ...Things.map((thing) => ({ kind: 'thing', thing, came: state.at[thing.id].zone === 'new', reader: thing.of === undefined ? null : state.players[state.speaks[thing.of]] })),
  ...(Object.values(state.worn).some(Boolean) ? [{ kind: 'worn', text: Fire.worn }] : []), ...(Object.values(state.stays).some(Boolean) ? [{ kind: 'stayed', text: Fire.stayed }] : []), { kind: 'last', text: Fire.last },
];
export const numberedAt = (place) => Numbered[place];
