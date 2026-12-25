// What can be done on the paper table, as plain sums with no page: where each piece lies, one job after another, what the storm's hand takes away, the two numbers at the end, and the text one sends.
import { clock, fromText, toText } from './text.js';
import { Charts, Fire, HomeRows, Households, Landings, LastSet, OnTheLedge, Questions, Signs, Things, signOf } from './kit.js';

export const Square = 80, Tall = 96, Deck = 12, ShoreWide = 860;
export const Pieces = Object.fromEntries([...Households.map((h) => [h.id, { ...h, squares: h.folk.length, people: true }]), ...Things.map((t) => [t.id, { ...t, people: false }])]);
export const Ids = Object.keys(Pieces);
export const HomeSpots = Object.fromEntries(HomeRows.flatMap((row, r) => row.map((id, i) => [id, { x: row.slice(0, i).reduce((n, other) => n + Pieces[other].squares, 0) * Square, y: r * (Tall + 3) }])));

export const fresh = (chart, set, players) => ({
  chart, set, players, speaks: {}, day: 1, ship: 'home', cameHome: 0, landing: null, turned: {}, worn: {}, stays: {}, loaded: [], turn: 0, lastJob: null, lastLanding: 0, crossings: 0, top: Ids.length,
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
  const loads = was === 'home' && isShip(to.zone), shifts = state.ship === 'home' && isShip(was) && isShip(to.zone), carriesOff = state.ship === 'home' && isShip(was) && to.zone === 'home' && (state.cameHome !== state.day || state.loaded.includes(id));
  if (loads || shifts || carriesOff) {
    state.lastJob = state.turn;
    job = `, job ${state.loaded.push(id)} of the day (${state.players[state.turn]})`;
    state.turn = (state.turn + 1) % state.players.length;
  }
  if (to.zone === 'new' && isShip(was)) state.lastLanding = state.day;
  return `${Pieces[id].name}: from ${ZoneNames[was]} to ${ZoneNames[to.zone]}${job}`;
};
const rowsOf = (state, squares) => {
  const rows = [];
  for (const id of inZone(state, 'new').sort((a, b) => state.at[a].z - state.at[b].z)) {
    const size = Pieces[id].squares, row = rows.find((r) => r.used + size <= squares);
    if (row) { row.ids.push(id); row.used += size; } else rows.push({ ids: [id], used: size });
  }
  return rows;
};
export const shoreLay = (state, room) => {
  const sizes = [.9, .8, .7, .62, .55, .5].map((scale) => ({ scale, rows: rowsOf(state, Math.floor(ShoreWide / (Square * scale))) })), { scale, rows } = sizes.find((one) => one.rows.length * (Tall + 5) * one.scale <= room) ?? sizes.at(-1), at = {};
  rows.forEach((row, r) => { let x = 0; for (const id of row.ids) { at[id] = [x, r * (Tall + 5) * scale]; x += Pieces[id].squares * Square * scale; } });
  return { scale, at };
};
export const ashore = (state) => {
  const taken = signOf(state.set, state.day) === 'storm' && aboard(state).some((id) => state.at[id].zone !== 'lower' && !(Pieces[id].people && state.worn[id])) ? `${sweep(state, 'open')}. ` : '', ids = aboard(state), home = state.ship === 'home';
  if (!home && ids.some((id) => Pieces[id].people)) state.crossings++;
  for (const id of ids) lay(state, id, home ? { zone: 'home', ...HomeSpots[id] } : { zone: 'new' });
  return ids.length || taken ? `${taken}Everything ashore at ${home ? 'home' : 'the new home'}: ${ids.map((id) => Pieces[id].name).join(', ') || 'nothing'}` : '';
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
  if (place === 'home') state.cameHome = state.day;
  return said;
};
export const landingsAt = (place) => Object.keys(Landings).filter((k) => Landings[k].place === (place === '7' ? 'AB' : place));
export const land = (state, k) => { state.turned[k] = true; state.landing = k; return `Landing chosen, its card turned: ${Landings[k].name}`; };
export const lookPast = (state, k) => { state.turned[k] = true; return `Sailed past to look, its card turned: ${Landings[k].name}. ${nextDay(state)}`; };
export const placesOf = (state) => Charts[state.chart].places.filter((p) => !p.after || state.turned[p.after]);

export const numbers = (state) => {
  const came = inZone(state, 'new').filter((id) => !Pieces[id].people), stays = Households.filter((h) => state.stays[h.id]);
  const worn = Households.filter((h) => state.worn[h.id] && !state.stays[h.id]).length, saved = came.reduce((n, id) => n + Pieces[id].days, 0), adds = Landings[state.landing]?.adds ?? 0;
  return { dear: came.filter((id) => Pieces[id].of && !state.stays[Pieces[id].of]).length, of: 8 - stays.length, last: state.lastLanding, worn, adds, saved, roof: state.lastLanding + 30 + 2 * worn + adds - saved, stays: stays.map((h) => h.name) };
};
export const report = (game) => {
  const { state, moves, notes } = game, sum = numbers(state), left = Ids.filter((id) => !Pieces[id].people && state.at[id].zone !== 'new').map((id) => Pieces[id].name);
  const minutes = moves.length ? Math.round((moves.at(-1).t - game.began) / 60000) : 0;
  return [
    'A NEW HOME, the paper prototype on a table in the browser', `Laid out: ${new Date(game.began).toISOString().slice(0, 16).replace('T', ' ')} UTC`,
    `Players: ${state.players.join(', ')}`, `Play: ${state.chart === 'two' ? 'two, the storm first' : 'one, the island known'}; storm ${state.set}; ${minutes} minutes`,
    ...state.players.map((name, i) => `${name} spoke for: ${Households.filter((h) => state.speaks[h.id] === i).map((h) => h.name).join(', ')}`), '',
    `The new home's name: ${notes.name || '-'}`, `Landed at: ${Landings[state.landing]?.name ?? '-'}`, `Crossings with people aboard: ${state.crossings}`,
    `Dear things brought: ${sum.dear} of ${sum.of}`, `The last roof's day: ${sum.last} + 30 + ${2 * sum.worn} (${sum.worn} worn) + ${sum.adds} (the landing) - ${sum.saved} (the things) = ${sum.roof}`,
    `Not brought: ${left.join(', ') || 'nothing'}`, `Stayed: ${sum.stays.join(', ') || 'nobody'}`, '',
    ...Questions.flatMap(([key, asks], i) => [`${i + 1}. ${asks}`, `   ${(notes[key] || '-').replace(/\n/g, '\n   ')}`]), '', 'THE MOVES (minutes:seconds, the day)',
    ...moves.filter((m) => m.text).map((m) => `${clock(m.t - game.began).padStart(6)}  day ${String(m.day).padStart(2)}  ${m.back ? '(taken back) ' : ''}${m.text}`),
  ].join('\n');
};

const Mark = 'A-NEW-HOME-TABLE:';
export const packed = (game) => toText(Mark, { ...game, past: [] });
const brought = (state) => {
  const old = state.landing === undefined, south = old && state.chart === 'two' && ['AB', 'C'].includes(state.ship), landing = old ? Object.keys(Landings).find((k) => state.turned?.[k]) ?? null : state.landing;
  return { cameHome: 0, ...state, landing, ship: old && state.chart === 'two' && state.ship === 'AB' ? '7' : state.ship, turned: { ...state.turned, ...(south || (old && landing && state.chart === 'two') ? { 7: true } : {}) } };
};
export const believed = (game) => {
  const s = game?.state, ok = s && Charts[s.chart] && Number.isInteger(s.set) && s.set >= 1 && s.set <= LastSet && Number.isInteger(s.day) && s.day >= 1 && Array.isArray(s.players) && s.players.length > 0 && Array.isArray(s.loaded) && Array.isArray(game.moves) && game.notes && Ids.every((id) => ZoneNames[s.at?.[id]?.zone]);
  return ok ? { ...game, state: brought(s), past: Array.isArray(game.past) ? game.past.map(brought) : [] } : null;
};
export const unpacked = (text) => believed(fromText(Mark, text));
const ofTheLedge = (state) => (state.landing === 'B' ? OnTheLedge : {});
export const fireSteps = (state) => [
  { kind: 'opens', text: ofTheLedge(state).opens ?? Fire.opens }, ...Things.map((thing) => ({ kind: 'thing', thing: { ...thing, ...ofTheLedge(state)[thing.id] }, came: state.at[thing.id].zone === 'new', reader: thing.of === undefined ? null : state.players[state.speaks[thing.of]] })),
  ...(Object.values(state.worn).some(Boolean) ? [{ kind: 'worn', text: Fire.worn }] : []), ...(Object.values(state.stays).some(Boolean) ? [{ kind: 'stayed', text: Fire.stayed }] : []), { kind: 'last', text: Fire.last },
];
