// The paper table itself: lays out the sheets, lets one mouse or a finger move the pieces, brings up the card that is read aloud, takes moves back, keeps the game, and ends in the score sheet.
import { Charts, Fire, Heart, Households, Landings, LastSet, Numbered, People, Plays, Questions, Rules, Ship, Signs, Verse, Words, signOf } from './kit.js';
import { Ids, Pieces, Square, Tall, aboard, ashore, believed, chosen, copyOf, fireSteps, freeColumn, fresh, inZone, landingsAt, lay, nextDay, numbers, packed, refusal, report, sail, sweep, unpacked } from './moves.js';

const Wide = 1920, High = 970, Kept = 'a-new-home-table', Inks = ['#2d6f8a', '#9c5a1e', '#4e7a35', '#7b4a86'], ShoreTop = 34, ShoreRoom = 298, MostPast = 400;
const Origin = { open: [34, 210], lower: [34, 334], tow: [688, 499], home: [1028, 42], new: [1028, 546 + ShoreTop], sea: [1160, 899] };
const el = (id) => document.getElementById(id), room = el('room'), table = el('table'), rules = el('rules'), cards = el('cards');
const safe = (text) => String(text).replace(/[&<>"]/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' })[c]);
const svg = (box, inside, kind = '') => `<svg class="${kind}" viewBox="${box}" aria-hidden="true">${inside}</svg>`;
const heart = svg('-2 -2.9 4 4.4', Heart, 'heart');
let game = null, scale = 1, waiting = [], keepsHere = true, held = null;

const remember = () => { if (!game) return; try { localStorage.setItem(Kept, JSON.stringify(game)); keepsHere = true; } catch { keepsHere = false; } };
const recall = () => { try { return believed(JSON.parse(localStorage.getItem(Kept))); } catch { return null; } };
const speaker = (id) => { const p = Pieces[id], who = game.state.speaks[p.people ? id : p.of]; return who === undefined ? null : who; };
const chip = (i) => `<span class="chip" style="background:${Inks[i]}">${safe(game.state.players[i])}</span>`;
let wordTimer = 0;
const tell = (text) => { el('word').textContent = text; el('word').classList.add('on'); clearTimeout(wordTimer); wordTimer = setTimeout(() => el('word').classList.remove('on'), 2600); };
const act = (change) => {
  const before = copyOf(game.state), said = change(game.state);
  game.past.push(before);
  if (game.past.length > MostPast) game.past.shift();
  game.moves.push({ t: Date.now(), day: game.state.day, text: said, quiet: !said });
  game.moves = game.moves.filter((m) => m.text || m.quiet);
  draw();
  remember();
};
const undo = () => {
  if (!game?.past.length) return;
  game.state = game.past.pop();
  const last = game.moves.findLast((m) => !m.back);
  if (last) last.back = true;
  waiting = [];
  closeCard();
  draw();
  remember();
  if (last?.text) tell(`Taken back: ${last.text}`);
};

const pieceInside = (p) => {
  const wide = p.squares * Square, ticks = Array.from({ length: p.squares - 1 }, (_, i) => `<i class="tick" style="left:${(i + 1) * Square}px"></i>`).join('');
  if (!p.people) return `<span class="name">${p.short ?? p.name}</span>${ticks}${svg(p.squares > 3 ? '-10 -5 20 10' : '-8.6 -5 17.2 10', p.art, 'art')}${p.of ? heart : ''}<span class="days">${p.days} ${p.days === 1 ? 'day' : 'days'}</span>`;
  const folk = p.folk.map((kind, i) => `<g transform="translate(${7.5 + 15 * i} 9)">${People[kind]}</g>`).join('');
  return `<span class="name ${p.squares === 2 ? 'two' : ''}">${p.short ?? p.name}</span>${ticks}${p.squares === 1 ? heart : ''}<svg class="folk" width="${wide}" viewBox="0 0 ${p.squares * 15} 9.4" aria-hidden="true">${folk}</svg><span class="dear"><span style="color:var(--red)">&hearts;</span> ${p.dearName}</span>`;
};
const setTable = () => {
  const deck = (id, top) => `<div class="deck" id="${id}" style="top:${top}px"></div>`;
  table.innerHTML = `<div id="bar" class="sheet"></div><div id="storm" class="sheet paper"></div>
<div id="ship" class="sheet">${svg('0 0 1004 274', '<path d="M5 3Q0 160 22 252Q500 288 982 252Q1004 160 1000 -2Q960 3 900 3H106Q40 4 5 3Z" fill="#f7f1e1" stroke="#211b14" stroke-width="3.5"/>')}
<span class="label" style="top:2px">OPEN DECK, 12 squares. In a foul sea its things are lost, its people worn.</span>${deck('open', 28)}
<span class="label" style="top:125px">LOWER DECK, 12 squares. Always dry.</span>${deck('lower', 152)}<span class="label right" style="top:125px" id="tally"></span></div>
<div id="chart" class="sheet paper"></div><div id="tow" class="sheet paper slot"><h3>Towed astern: one canoe</h3><div class="hole"></div></div><div id="aside"></div><div id="landings"></div>
<div id="home" class="sheet shore"><h3>Home</h3></div><div id="new" class="sheet shore"><h3 id="newname">The new home</h3></div><div id="sea" class="sheet"><h3>Lost</h3></div>
<div id="pieces"></div><div id="sailor" aria-label="the ship">${svg('2 0 26 14', Ship.replace('class="ln"', 'class="ln" style="fill:#fffaf0;stroke-width:.45"'))}</div>`;
  for (const id of Ids) {
    const p = Pieces[id], node = document.createElement('div');
    node.id = `piece-${id}`;
    node.className = `piece paper s${p.squares} ${p.people ? 'people' : 'thing'}`;
    node.style.width = `${p.squares * Square}px`;
    node.innerHTML = pieceInside(p);
    node.title = p.name;
    node.addEventListener('pointerdown', (e) => lift(e, id));
    el('pieces').append(node);
  }
  el('sailor').addEventListener('pointerdown', liftShip);
};
const where = (id) => {
  const at = game.state.at[id], [x, y] = Origin[at.zone];
  if (at.zone === 'open' || at.zone === 'lower') return [x + at.col * Square, y];
  if (at.zone === 'tow') return [x, y];
  if (at.zone === 'sea') { const all = inZone(game.state, 'sea').sort((a, b) => game.state.at[a].z - game.state.at[b].z); return [x + all.indexOf(id) * 62, y]; }
  return [x + at.x, y + at.y];
};
const put = (node, x, y, more = '') => { node.style.transform = `translate(${x}px, ${y}px) ${more}`; };
const lean = (id) => (['home', 'new'].includes(game.state.at[id].zone) ? `rotate(${((Ids.indexOf(id) * 7) % 5 - 2) * .18}deg)` : '');

const drawPieces = () => {
  const s = game.state;
  for (const id of Ids) {
    const node = el(`piece-${id}`), at = s.at[id], who = speaker(id);
    node.style.zIndex = at.z;
    node.classList.toggle('sunk', at.zone === 'sea');
    node.querySelectorAll('.who, .pencil').forEach((old) => old.remove());
    if (who !== null && Pieces[id].people && s.players.length > 1) node.insertAdjacentHTML('beforeend', `<span class="who" style="background:${Inks[who]}">${safe(Pieces[id].squares < 3 ? s.players[who].slice(0, Pieces[id].squares === 1 ? 1 : 7) : s.players[who])}</span>`);
    if (s.stays[id] || s.worn[id]) node.insertAdjacentHTML('beforeend', `<span class="pencil">${s.stays[id] ? 'staying' : 'worn'}</span>`);
    put(node, ...where(id), lean(id));
  }
};
const drawStorm = () => {
  const s = game.state, first = s.day <= 15 ? 1 : 15 * Math.floor((s.day - 1) / 15) + 1;
  const tiles = Array.from({ length: 15 }, (_, i) => first + i).map((day, i) => {
    const open = day <= s.day, sign = Signs[signOf(s.set, day)];
    return `<div class="tile ${day === s.day ? 'today' : ''}" style="left:${8 + i * 66}px"><b class="n">${day}</b>${day === s.day ? '<span id="coin"></span>' : ''}${open ? `${svg('-6 -5 12 10', sign.art)}<span class="words">${sign.tile.map((w) => `<span>${w}</span>`).join('')}</span>` : ''}</div>`;
  });
  const covered = first + 14 - s.day;
  el('storm').innerHTML = tiles.join('') + (covered ? `<button id="strip" style="width:${covered * 66 + 4}px">${covered > 6 ? 'THE STRIP: slide it one day to the right each morning' : covered > 2 ? 'THE STRIP' : ''}</button>` : '');
  el('strip')?.addEventListener('click', morning);
};
const drawChart = () => {
  const s = game.state, chart = Charts[s.chart], at = Object.fromEntries(chart.places.map((p) => [p.id, p]));
  const lines = chart.lines.map((l) => { const [a, b] = l.split(' ').map((id) => at[id]); return `<path class="ln" style="stroke-width:2" d="M${a.x} ${a.y}L${b.x} ${b.y}"/>`; });
  const places = chart.places.map((p) => {
    const under = p.under ? p.under.split('|').map((w, i) => `<text x="${p.x}" y="${p.y + 52 + i * 22}">${w}</text>`).join('') : '', beside = p.beside ? `<text x="${p.x + 38}" y="${p.y + 6}" style="text-anchor:start">${p.beside}</text>` : '';
    return `<g ${Numbered[p.id] && s.turned[p.id] ? `class="can" data-card="${p.id}"` : ''}><circle class="place ${s.turned[p.id] ? 'turned' : ''}" cx="${p.x}" cy="${p.y}" r="30"/>${p.mark ? `<text class="mark" x="${p.x}" y="${p.y + 9}">${p.mark}</text>` : ''}${under}${beside}</g>`;
  });
  el('chart').innerHTML = `<h3>${chart.title}</h3>${svg('0 0 656 288', lines.join('') + places.join(''))}${s.chart === 'one' ? '<p style="position:absolute;left:14px;bottom:0;margin:8px 0">Drag the ship along the line, one step a day.</p>' : ''}`;
  el('chart').querySelectorAll('[data-card]').forEach((g) => g.addEventListener('click', () => show(numberedCard(g.dataset.card))));
  const p = at[s.ship], sailor = el('sailor');
  sailor.style.left = `${12 + p.x - 52}px`;
  sailor.style.top = `${464 + p.y - 74}px`;
};
const drawLandings = () => {
  el('landings').innerHTML = Object.entries(Landings).map(([k, l], i) => `<button class="sheet paper landing ${game.state.turned[k] ? 'turned' : ''}" data-landing="${k}" style="left:${12 + i * 338}px"><b>${k}. ${l.name}${game.state.turned[k] ? '' : `, ${l.far}`}</b>${game.state.turned[k] ? l.back : l.front}</button>`).join('');
  el('landings').querySelectorAll('button').forEach((b) => b.addEventListener('click', () => show(landingCard([b.dataset.landing]))));
};
const drawBar = () => {
  const s = game.state;
  el('bar').innerHTML = `<span class="day">Day ${s.day}</span><button class="tab" id="next">Next day</button><span class="gap"></span><button class="tab" id="undo" ${game.past.length ? '' : 'disabled'}>Take back</button><button class="tab" id="showrules">Rules</button><button class="tab" id="firstfire">The first fire</button><button class="tab" id="score">Score sheet</button><button class="tab" id="keep">Keep</button>`;
  el('next').onclick = morning; el('undo').onclick = undo; el('showrules').onclick = toggleRules; el('firstfire').onclick = askFire; el('score').onclick = () => show(scoreCard()); el('keep').onclick = () => show(keepCard());
  const next = s.players.length > 1 ? `, next: ${safe(s.players[s.turn])}` : '';
  el('tally').innerHTML = `Jobs today: ${s.loaded.length}${next}${aboard(s).length ? ' &nbsp;<button class="tab" id="ashore" style="padding:0 .5em">Everything ashore</button>' : ''}`;
  if (el('ashore')) el('ashore').onclick = () => { act((state) => ashore(state, ShoreRoom)); const [k] = chosen(game.state); if (k && game.state.ship !== 'home') show({ ...landingCard([k]), aside: true }); };
  el('newname').textContent = game.notes.name ? `The new home: ${game.notes.name}` : 'The new home';
  el('aside').innerHTML = s.chart === 'two' ? `<div id="verse" class="sheet paper"><b>The song's last verse</b>${Verse.join('<br>')}</div>` : '<div id="hint" class="sheet">Drag the pieces with the mouse or a finger. Tap a household to hear it again, or to pencil on it that it is worn or staying.</div>';
};
const draw = () => { table.classList.toggle('bare', !game); if (!game) return; drawBar(); drawStorm(); drawChart(); drawLandings(); drawPieces(); };

const spot = (e) => { const r = table.getBoundingClientRect(); return [(e.clientX - r.left) / scale, (e.clientY - r.top) / scale]; };
const inBox = (id, x, y, slack = 0) => { const r = el(id).getBoundingClientRect(), t = table.getBoundingClientRect(); return x >= (r.left - t.left) / scale - slack && x <= (r.right - t.left) / scale + slack && y >= (r.top - t.top) / scale - slack && y <= (r.bottom - t.top) / scale + slack; };
const target = (id, x, y) => {
  const wide = Pieces[id].squares * Square, cx = x + wide / 2, cy = y + Tall / 2;
  for (const deck of ['open', 'lower']) if (inBox(deck, cx, cy, 13)) return { zone: deck, col: freeColumn(game.state, id, deck, Math.max(0, Math.min(12 - Pieces[id].squares, Math.round((x - Origin[deck][0]) / Square)))) };
  if (inBox('tow', cx, cy)) return { zone: 'tow' };
  if (inBox('sea', cx, cy)) return { zone: 'sea' };
  for (const shore of ['home', 'new']) if (inBox(shore, cx, cy)) return { zone: shore, x: Math.max(0, Math.min(880 - wide, x - Origin[shore][0])), y: Math.max(0, Math.min((shore === 'home' ? 492 : ShoreRoom) - Tall, y - Origin[shore][1])) };
  return null;
};
const light = (to) => { for (const zone of ['open', 'lower', 'tow', 'home', 'new', 'sea']) el(zone).classList.toggle('lit', to?.zone === zone); };
const carry = (e, node, onMove, onDrop) => {
  if (held || e.button) return;
  e.preventDefault();
  const start = spot(e);
  held = { moved: false };
  if (!cards.hidden) closeCard();
  node.setPointerCapture(e.pointerId);
  const moving = (m) => { const now = spot(m), dx = now[0] - start[0], dy = now[1] - start[1]; if (!held.moved && Math.hypot(dx, dy) < 7) return; held.moved = true; onMove(dx, dy); };
  const done = (m) => {
    node.removeEventListener('pointermove', moving); node.removeEventListener('pointerup', done); node.removeEventListener('pointercancel', done);
    const moved = held.moved && m.type === 'pointerup', now = spot(m), tapped = !held.moved;
    held = null;
    onDrop(moved, tapped, now[0] - start[0], now[1] - start[1]);
  };
  node.addEventListener('pointermove', moving); node.addEventListener('pointerup', done); node.addEventListener('pointercancel', done);
};
const lift = (e, id) => {
  const node = el(`piece-${id}`), [x, y] = where(id), sunk = game.state.at[id].zone === 'sea';
  carry(e, node, (dx, dy) => { node.classList.add('held'); node.classList.toggle('sunk', false); node.style.zIndex = 100000; put(node, x + dx - (sunk ? 20 : 0), y + dy - 5, 'rotate(-1.2deg) scale(1.05)'); light(target(id, x + dx, y + dy)); }, (moved, tapped, dx, dy) => {
    node.classList.remove('held');
    light(null);
    if (tapped) { const p = Pieces[id]; if (p.people) show(householdCard(id)); else tell(`${p.name}: ${p.squares} ${p.squares === 1 ? 'square' : 'squares'}, saves ${p.days} ${p.days === 1 ? 'day' : 'days'}${p.of ? `, dear to ${Pieces[p.of].name.replace(/^The /, 'the ')}` : ''}`); draw(); return; }
    const to = moved ? target(id, x + dx, y + dy) : null, no = to ? refusal(game.state, id, to) : '';
    if (!to || no) { if (no) tell(no); draw(); return; }
    act((state) => lay(state, id, to));
  });
};
const liftShip = (e) => {
  const node = el('sailor');
  carry(e, node, (dx, dy) => { node.classList.add('held'); node.style.setProperty('--dx', `${dx}px`); node.style.setProperty('--dy', `${dy}px`); }, (moved, tapped, dx, dy) => {
    node.classList.remove('held');
    if (!moved) return;
    const places = Charts[game.state.chart].places, from = places.find((p) => p.id === game.state.ship), near = places.map((p) => [Math.hypot(p.x - from.x - dx, p.y - from.y - dy), p.id]).sort((a, b) => a[0] - b[0])[0];
    if (near[0] > 80 || near[1] === game.state.ship) return;
    arrive(near[1]);
  });
};
const arrive = (place) => {
  const isNew = Numbered[place] && !game.state.turned[place];
  act((state) => { const said = sail(state, place); if (isNew) state.turned[place] = true; return said; });
  const here = landingsAt(place);
  if (isNew) show(numberedCard(place));
  else if (here.length && !chosen(game.state).length) show(landingCard(here, true));
};
const morning = () => {
  closeCard();
  act(nextDay);
  show(signCard());
};

const show = (card) => {
  cards.hidden = false;
  cards.classList.toggle('dim', !card.aside);
  cards.innerHTML = `<section class="card paper" role="dialog" tabindex="-1">${card.html}</section>`;
  card.wire?.(cards.firstElementChild);
  cards.querySelectorAll('[data-close]').forEach((b) => { b.onclick = closeCard; });
  (cards.querySelector('[data-first]') ?? cards.firstElementChild).focus({ preventScroll: true });
};
const closeCard = () => { cards.hidden = true; cards.innerHTML = ''; if (waiting.length) show(waiting.shift()()); };
const ok = (word = 'Back to the table') => `<button class="tab" data-close data-first>${word}</button>`;

const firstSeen = (s, key) => { let day = s.day; while (day > 1 && signOf(s.set, day - 1) === key) day--; return day; };
const signCard = () => {
  const s = game.state, key = signOf(s.set, s.day), sign = Signs[key], second = key === 'storm' && signOf(s.set, s.day - 1) === 'storm';
  if (key !== 'storm') return { aside: true, html: `<div class="big">${svg('-6 -5 12 10', sign.art)}<div><h2>Day ${s.day}</h2><p class="aloud">${sign.says}</p></div></div><p>${sign.strikes}${key === 'fair' ? '' : ` You first saw it on day ${firstSeen(s, key)}.`}</p><div class="row">${ok()}</div>` };
  const toSweep = [['home', 'At home', ['home']], ['open', 'On the open deck and the tow', ['open', 'tow']]].filter(([, , zones]) => Ids.some((id) => zones.includes(s.at[id].zone) && !(Pieces[id].people && s.worn[id])));
  return {
    html: `<div class="big">${svg('-6 -5 12 10', sign.art)}<div><h2>Day ${s.day}: the storm${second ? ', the second day' : ''}</h2><p class="aloud">${sign.says}</p></div></div>${Words.storm}${toSweep.length ? '<p class="small">Your hands do it: take what is lost to the strip marked "Lost", and tap a household to pencil "worn" on it. Or let one sweep of the hand do it:</p>' : ''}<div class="row">${toSweep.map(([zone, words]) => `<button class="tab" data-sweep="${zone}">${words}</button>`).join('')}<span class="far">${ok()}</span></div>`,
    wire: (card) => card.querySelectorAll('[data-sweep]').forEach((b) => { b.onclick = () => { act((state) => sweep(state, b.dataset.sweep)); b.disabled = true; }; }),
  };
};
const numberedCard = (n) => ({ aside: true, html: `<h2>${n}. ${Numbered[n][0]}</h2><p class="aloud">${Numbered[n][1]}</p><div class="row">${ok()}</div>` });
const landingCard = (keys, arrived) => ({
  html: `${arrived ? `<p><b>Landing.</b> ${Words.landing}</p>` : ''}${keys.map((k) => { const l = Landings[k], up = game.state.turned[k]; return `<h2>${k}. ${l.name}, ${l.far}</h2><p class="aloud">${up ? l.back : l.front}</p>${up ? '' : `<p><button class="tab" data-turn="${k}">We land here: turn its card over</button></p>`}`; }).join('')}<div class="row">${ok(arrived ? 'Not here' : 'Back to the table')}</div>`,
  wire: (card) => card.querySelectorAll('[data-turn]').forEach((b) => { b.onclick = () => { act((state) => { state.turned[b.dataset.turn] = true; return `Turned over: ${Landings[b.dataset.turn].name}`; }); show(landingCard([b.dataset.turn])); }; }),
});
const householdCard = (id) => {
  const h = Pieces[id], s = game.state, who = speaker(id);
  return {
    html: `<h2>${h.name} ${who === null ? '' : chip(who)}</h2><p>${h.squares} ${h.squares === 1 ? 'person' : 'people'}. Dear to them: ${Pieces[h.dear].name.replace(/^The /, 'the ')}.</p><p class="aloud">&ldquo;${h.says}&rdquo;</p><div class="row"><button class="tab" data-pencil="worn">${s.worn[id] ? 'Rub out "worn"' : 'Pencil "worn"'}</button><button class="tab" data-pencil="stays">${s.stays[id] ? 'They come after all' : '"We\'re staying"'}</button><span class="far">${ok()}</span></div>`,
    wire: (card) => card.querySelectorAll('[data-pencil]').forEach((b) => { b.onclick = () => { const key = b.dataset.pencil; act((state) => { state[key][id] = !state[key][id]; return `${h.name}: ${key === 'worn' ? 'worn' : 'staying'}${state[key][id] ? '' : ', rubbed out'}`; }); closeCard(); }; }),
  };
};

const askFire = () => show({ html: `<h2>The first fire</h2><p>Keep this sheet face down until everyone who is going has landed.</p><div class="row">${ok('Leave it face down')}<button class="tab" id="turnfire">Turn it over</button></div>`, wire: () => { el('turnfire').onclick = () => { act(() => 'The first fire is read'); show(fireCard(0)); }; } });
const fireCard = (at, other = false) => {
  const steps = fireSteps(game.state), step = steps[at], nav = `<div class="row">${at ? '<button class="tab" data-to="-1">Back</button>' : ''}<button class="tab" data-to="1" data-first>${at === steps.length - 1 ? 'To the two numbers' : step.kind === 'thing' ? 'It has been read: next' : 'Next'}</button><span class="far small">${at + 1} of ${steps.length}</span></div>`;
  const came = step.came !== other;
  const inside = step.kind === 'thing'
    ? `<div class="big">${svg('-10 -5 20 10', step.thing.art)}<h2>${step.thing.name}${step.thing.of ? ' <span style="color:var(--red)">&hearts;</span>' : ''}</h2></div><p>${step.reader === null || step.reader === undefined ? "Everybody's. Whoever likes reads:" : `${safe(step.reader)} reads, for ${Pieces[step.thing.of].name.replace(/^The /, 'the ')}:`}</p><p class="aloud" style="font-size:1.25em">${safe(came ? step.thing.came : step.thing.left)}</p><p class="small">(${came ? 'It came.' : 'It was left.'} <button data-other style="text-decoration:underline">${came ? 'No, it was left' : 'No, it came'}</button>)</p>`
    : step.kind === 'last' ? `<h2>The first fire</h2><p>${step.text}</p><input id="homename" maxlength="60" placeholder="The new home's name" value="${safe(game.notes.name ?? '')}">`
      : `<h2>The first fire</h2>${step.kind === 'opens' ? '<p><b>Somebody reads:</b></p>' : ''}<p class="${step.kind === 'opens' ? 'aloud' : ''}">${step.text}</p>${step.kind === 'opens' ? '<p>Go round the table. For each thing, whoever speaks for its household reads one line. The last four are everybody\'s; the fire is last.</p>' : ''}${step.kind === 'worn' ? `<p>${Households.filter((h) => game.state.worn[h.id]).map((h) => h.name).join(', ')}.</p>` : ''}`;
  return {
    html: inside + nav,
    wire: (card) => {
      card.querySelectorAll('[data-to]').forEach((b) => { b.onclick = () => { const to = at + Number(b.dataset.to); show(to >= steps.length ? numbersCard() : fireCard(to)); }; });
      const turn = card.querySelector('[data-other]');
      if (turn) turn.onclick = () => show(fireCard(at, !other));
      if (el('homename')) el('homename').oninput = (e) => { game.notes.name = e.target.value; remember(); drawBar(); };
    },
  };
};
const numbersCard = () => {
  const n = numbers(game.state), field = (id, value) => `<input class="n" type="number" id="${id}" value="${value}">`;
  return {
    html: `<h2>Two numbers, which don't add up to one score</h2><p><b>Dear things</b> brought over, of ${n.of}: <b style="font-size:1.5em">${n.dear}</b></p><p><b>The last roof's day</b>, as the table lies. Put right what isn't:</p><table><tr><td>the day of your last landing</td><td>${field('n-last', n.last)}</td></tr><tr><td>plus 30</td><td>30</td></tr><tr><td>plus 2 for each worn household</td><td>${field('n-worn', n.worn)} &times; 2</td></tr><tr><td>plus what your landing adds</td><td>${field('n-adds', n.adds)}</td></tr><tr><td>less the days printed on the things you brought</td><td>${field('n-saved', n.saved)}</td></tr></table><p style="font-size:1.3em"><b>The last roof is on day <span id="n-roof"></span>.</b></p><div class="row"><button class="tab" id="toscore" data-first>To the score sheet</button></div>`,
    wire: () => {
      const value = (id) => Number(el(id).value) || 0, sum = () => { const roof = value('n-last') + 30 + 2 * value('n-worn') + value('n-adds') - value('n-saved'); el('n-roof').textContent = roof; return roof; };
      sum();
      ['n-last', 'n-worn', 'n-adds', 'n-saved'].forEach((id) => { el(id).oninput = () => { game.notes.roof = sum(); remember(); }; });
      el('toscore').onclick = () => show(scoreCard());
    },
  };
};
const copyText = async (text, box) => {
  box.value = text;
  box.hidden = false;
  try { await navigator.clipboard.writeText(text); tell('Copied. Paste it into a message.'); return; } catch { box.focus(); box.select(); }
  tell(document.execCommand('copy') ? 'Copied. Paste it into a message.' : 'Select the text below and copy it yourself.');
};
const scoreCard = () => {
  const n = numbers(game.state), roof = game.notes.roof ?? n.roof;
  return {
    html: `<h2>The score sheet</h2><p>Fill it in together. Dear things: <b>${n.dear} of ${n.of}</b>. The last roof: <b>${n.last ? `day ${roof}` : 'nobody has landed yet'}</b>.</p><div class="qs">${Questions.map(([key, asks], i) => `<label for="q-${key}">${i + 1}. ${asks}</label><textarea id="q-${key}">${safe(game.notes[key] ?? '')}</textarea>`).join('')}</div><div class="row"><button class="tab" id="copyall">Copy it all, to send</button><button class="tab" id="again">Play again</button><span class="far">${ok()}</span></div><textarea id="alltext" readonly hidden style="height:9em;margin-top:.6em"></textarea>`,
    wire: (card) => {
      card.scrollTop = 0;
      const grow = (box) => { box.style.height = 'auto'; box.style.height = `${box.scrollHeight + 4}px`; };
      Questions.forEach(([key]) => { grow(el(`q-${key}`)); el(`q-${key}`).oninput = (e) => { grow(e.target); game.notes[key] = e.target.value; remember(); }; });
      el('copyall').onclick = () => copyText(report(game), el('alltext'));
      el('again').onclick = () => show(clearCard());
    },
  };
};
const keepCard = () => ({
  html: `<h2>Keep the table</h2><p>${keepsHere ? 'This browser keeps the table by itself: close the page, open it again, and it lies as you left it.' : '<b>This browser does not keep the table by itself.</b> Copy it as text before you close the page.'}</p><div class="row"><button class="tab" id="copytable" data-first>Copy the table as text</button><button class="tab" id="layout">Lay out the text below</button></div><textarea id="tabletext" style="height:7em;margin-top:.6em" placeholder="Paste a copied table here to lay it out again"></textarea><div class="row"><button class="tab" id="again">Clear the table</button><span class="far"><button class="tab" data-close>Back to the table</button></span></div>`,
  wire: () => {
    el('copytable').onclick = () => copyText(packed(game), el('tabletext'));
    el('layout').onclick = () => layOut(el('tabletext').value);
    el('again').onclick = () => show(clearCard());
  },
});
const layOut = (text) => {
  const found = unpacked(text);
  if (!found) { tell("That text isn't a whole table."); return; }
  begin(found);
  tell('The table lies as it was.');
};
const clearCard = () => ({ html: `<h2>Clear the table?</h2><p>This play goes away, with its moves and answers. Copy the score sheet first if you want to send it.</p><div class="row">${ok('No, keep it')}<button class="tab" id="clear">Clear it and lay out a new one</button></div>`, wire: () => { el('clear').onclick = () => { const names = game.state.players; game = null; try { localStorage.removeItem(Kept); } catch { keepsHere = false; } openTable(names); }; } });

const begin = (found) => { game = found; waiting = []; cards.hidden = true; cards.innerHTML = ''; draw(); remember(); if (Object.keys(game.state.speaks).length < Households.length) show(shareCard()); };
const openTable = (names = []) => {
  draw();
  let play = 'one', number = '';
  const card = () => ({
    html: `<h2>A new home</h2>${Words.village}<p class="small">Two to four players, all on one side, about 25 minutes. One of you shares this screen and moves the pieces; everybody talks. There is a paper table here and no computer player: you keep the rules yourselves.</p><div class="names">${[0, 1, 2, 3].map((i) => `<input id="name-${i}" maxlength="14" aria-label="Player ${i + 1}" placeholder="${i ? `Player ${i + 1}, if there is one` : 'Your name'}" value="${safe(names[i] ?? '')}">`).join('')}</div><div style="margin-top:.8em">${Object.entries(Plays).map(([key, p]) => `<button class="pick paper ${play === key ? 'on' : ''}" data-play="${key}"><b>${p.name}.</b> <span class="small">${p.words}</span></button>`).join('')}</div>${play === 'more' ? `<p>The storm's number, 3 to ${LastSet}: <input class="n" id="number" type="number" min="3" max="${LastSet}" value="${number}"></p>` : ''}<div class="row"><button class="tab" id="layit">Lay it out</button><button class="tab" id="readrules">Read the rules first</button><button class="tab" id="fromtext">From a copied table</button></div><textarea id="oldtext" hidden style="height:5em;margin-top:.6em" placeholder="Paste the copied table here"></textarea>`,
    wire: (node) => {
      const read = () => { names = [0, 1, 2, 3].map((i) => el(`name-${i}`).value.trim()); number = el('number')?.value ?? number; };
      node.querySelectorAll('[data-play]').forEach((b) => { b.onclick = () => { read(); play = b.dataset.play; show(card()); }; });
      el('readrules').onclick = toggleRules;
      el('fromtext').onclick = () => { const box = el('oldtext'); if (box.hidden) { box.hidden = false; box.focus(); } else layOut(box.value); };
      el('oldtext').oninput = (e) => { if (unpacked(e.target.value)) layOut(e.target.value); };
      el('layit').onclick = () => {
        read();
        const set = play === 'one' ? 1 : play === 'two' ? 2 : Number(number), players = names.filter(Boolean);
        if (!Number.isInteger(set) || (play === 'more' && (set < 3 || set > LastSet))) { tell(`Say a whole number from 3 to ${LastSet}.`); return; }
        rules.hidden = true;
        begin({ state: fresh(play === 'two' ? 'two' : 'one', set, players.length ? players : ['Everybody']), past: [], moves: [], notes: {}, began: Date.now() });
      };
    },
  });
  show(card());
};
const shareCard = (last) => {
  const s = game.state, given = Object.keys(s.speaks).length, done = given === Households.length, now = given % s.players.length;
  if (s.players.length === 1 && !done) { for (const h of Households) s.speaks[h.id] = 0; return shareCard(last); }
  return {
    html: `<h2>${done ? 'Everybody has a voice' : `Share out the households, one at a time`}</h2><p>${done ? 'Each player reads aloud what theirs say.' : `${chip(now)} chooses one to speak for, and reads aloud what they say.`}</p><div class="share">${Households.map((h) => `<button class="pick paper" data-take="${h.id}" ${s.speaks[h.id] === undefined ? '' : 'disabled'}><b>${h.name}</b>, ${h.folk.length} ${s.speaks[h.id] === undefined ? '' : chip(s.speaks[h.id])}<br><span class="aloud">&ldquo;${h.says}&rdquo;</span><br><span style="color:var(--red)">&hearts;</span> ${Pieces[h.dear].name}, ${Pieces[h.dear].squares} ${Pieces[h.dear].squares === 1 ? 'square' : 'squares'}</button>`).join('')}</div><div class="row">${done ? '<button class="tab" id="start" data-first>Uncover day 1</button>' : ''}</div>`,
    wire: (card) => {
      card.style.width = 'min(52em, 96vw)';
      card.querySelectorAll('[data-take]').forEach((b) => { b.onclick = () => { s.speaks[b.dataset.take] = now; remember(); draw(); show(shareCard(b.dataset.take)); }; });
      if (el('start')) el('start').onclick = () => { game.began = Date.now(); game.moves.push({ t: Date.now(), day: 1, text: `Day 1: ${Signs[signOf(s.set, 1)].name}` }); remember(); show(signCard()); };
    },
  };
};

const toggleRules = () => {
  if (!rules.hidden) { rules.hidden = true; return; }
  rules.innerHTML = `<nav><button class="tab" id="shut">Shut the rules</button>${Rules.map(([name], i) => `<button class="tab" data-rule="${i}">${name}</button>`).join('')}</nav><p>On this table the first fire (sheet 5) is the button of that name above the storm, and jobs are counted beside the lower deck. Nothing stops you doing what the rules don't allow.</p>${Rules.map(([name, words], i) => `<h2 id="rule-${i}">${name}</h2>${words}`).join('')}`;
  rules.hidden = false;
  rules.style.zIndex = cards.hidden ? 40 : 55;
  el('shut').onclick = toggleRules;
  rules.querySelectorAll('[data-rule]').forEach((b) => { b.onclick = () => { rules.scrollTop = el(`rule-${b.dataset.rule}`).offsetTop - rules.querySelector('nav').offsetHeight; }; });
};

const wood = () => {
  const c = document.createElement('canvas'), w = (c.width = 960), h = (c.height = 485), g = c.getContext('2d'), image = g.createImageData(w, h);
  const grain = (x, y, n) => Math.sin(y * .9 + 5 * Math.sin(x * .004 + n) + 1.4 * Math.sin(x * .017 + y * .08 + n * 3)) * .5 + Math.sin(y * 3.7 + 2 * Math.sin(x * .009 + n * 5)) * .25;
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) {
    const board = Math.floor(y / 81), edge = y % 81 < 1 ? -34 : 0, k = grain(x, y * .42, board * 2.3) * 9 + ((board * 37) % 17) - 8 + edge, i = 4 * (y * w + x);
    image.data.set([126 + k, 86 + k * .85, 52 + k * .65, 255], i);
  }
  g.putImageData(image, 0, 0);
  room.style.backgroundImage = `url(${c.toDataURL('image/jpeg', .85)})`;
};
const fit = () => {
  scale = Math.max(.42, Math.min(innerWidth / Wide, innerHeight / High));
  room.style.width = `${Wide * scale}px`;
  room.style.height = `${High * scale}px`;
  table.style.transform = `scale(${scale})`;
  document.documentElement.style.setProperty('--read', `${Math.max(17, Math.min(30, 25 * Math.min(innerWidth / Wide, innerHeight / High)))}px`);
};
addEventListener('resize', fit);
let finger = null;
addEventListener('touchstart', (e) => { const t = e.touches[0], button = e.target.closest?.('button'); finger = button && e.touches.length === 1 ? { button, x: t.clientX, y: t.clientY } : null; }, { passive: true });
addEventListener('touchend', (e) => {
  const t = e.changedTouches[0], down = finger;
  finger = null;
  if (!down || !down.button.isConnected || down.button.disabled || Math.hypot(t.clientX - down.x, t.clientY - down.y) > 12) return;
  e.preventDefault();
  down.button.click();
}, { passive: false });
addEventListener('keydown', (e) => {
  const typing = /INPUT|TEXTAREA/.test(e.target.tagName);
  if ((e.ctrlKey || e.metaKey) && e.key === 'z' && !typing && game && cards.hidden) { e.preventDefault(); undo(); }
  if (e.key === 'Escape') { if (!rules.hidden) toggleRules(); else if (game && !cards.hidden && Object.keys(game.state.speaks).length === Households.length) closeCard(); }
});
wood();
fit();
setTable();
const found = recall();
if (found) begin(found); else openTable();
