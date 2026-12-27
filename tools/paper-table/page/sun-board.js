// The sun board (P2, H04) on the paper table: the crew's side, to share in the call, where the board and the strips turn on one pin; and the chart holder's sheet, which stays on that player's own screen.
import { closeCard, copyText, el, ok, safe, setRoom, show, svg, tell, turnRules, undoKey } from './common.js';
import { Print, SunRules } from './print.js';
import { Asks, Clouds, FirstHour, Hex, LastHour, Signs, believed, crewTable, holderSheet, markOf, markWords, nextHour, packed, report, slide, snip, unpacked } from './sun-board-sums.js';

const Kept = 'sun-board-table', MostPast = 300, table = el('table'), fitted = setRoom(1920, 970);
const SignArt = {
  rock: '<path class="solid" d="M-3 2L-1.6 -1L-.2 2ZM.2 2.4L1.8 -1.2L3.4 2.4ZM-1.2 -1L0 -3.6L1.2 -1Z"/>', hill: Print.hill, palm: Print.palm, cross: '<path class="fine" d="M-2 -2L2 2M2 -2L-2 2"/>',
};
let game = null, keepsHere = true, holding = null;

const remember = () => { try { localStorage.setItem(Kept, JSON.stringify(game)); keepsHere = true; } catch { keepsHere = false; } };
const recall = () => { try { return believed(JSON.parse(localStorage.getItem(Kept))); } catch { return null; } };
const act = (change) => {
  game.past.push(JSON.parse(JSON.stringify(game.state)));
  if (game.past.length > MostPast) game.past.shift();
  game.moves.push({ t: Date.now(), text: change(game.state) ?? '' });
  draw();
  remember();
};
const undo = () => {
  if (!game?.past.length) return;
  game.state = game.past.pop();
  const last = game.moves.findLast((m) => !m.back);
  if (last) last.back = true;
  draw();
  remember();
};
const within = (node, e) => { const p = new DOMPoint(e.clientX, e.clientY).matrixTransform(node.getScreenCTM().inverse()); return [p.x, p.y]; };
const follow = (e, node, onMove, onEnd) => {
  if (holding || e.button) return;
  e.preventDefault();
  e.stopPropagation();
  holding = node;
  node.setPointerCapture(e.pointerId);
  const done = () => { node.removeEventListener('pointermove', onMove); node.removeEventListener('pointerup', done); node.removeEventListener('pointercancel', done); holding = null; onEnd(); };
  node.addEventListener('pointermove', onMove); node.addEventListener('pointerup', done); node.addEventListener('pointercancel', done);
};

const bar = (title) => `<span class="day">${title}</span>${game.role === 'crew' && game.state.hour < LastHour ? '<button class="tab" id="hour">Next hour</button>' : ''}<span class="gap"></span><button class="tab" id="undo" ${game.past.length ? '' : 'disabled'}>Take back</button><button class="tab" id="showrules">Rules</button>${game.role === 'crew' ? '<button class="tab" id="score">Score sheet</button>' : ''}<button class="tab" id="keep">Keep</button>`;
const wireBar = () => {
  el('undo').onclick = undo; el('showrules').onclick = openRules; el('keep').onclick = () => show(keepCard());
  if (el('hour')) el('hour').onclick = () => act(nextHour);
  if (el('score')) el('score').onclick = () => show(scoreCard());
};
const openRules = () => turnRules(SunRules.crew, 'Turn the board and the strips by taking hold of them near the rim.');

const Pieces = { board: 'The board', shadow: 'The shadow strip', pointer: 'The notch strip' };
const turning = { board: (a) => a, shadow: (a) => a - 90, pointer: (a) => a - 90 };
const setCrew = () => {
  table.innerHTML = `<div id="sunbar" class="sheet"></div>
<svg id="deck" class="sheet printed" viewBox="-64 -73 128 137">${Print.deck}<g id="board" class="turns" data-turn="board"></g><g id="shadow" class="turns strip" data-turn="shadow">${Print.shadow}</g><g id="pointer" class="turns strip" data-turn="pointer">${Print.pointer}</g><circle r="1.5" fill="#555"/></svg>
<div id="knife" class="sheet"><span>Ashore, the notch strip on what you see:</span><button class="tab" id="cutnotch">Cut a notch at the strip</button></div>
<div id="crewchart" class="sheet paper"><svg class="printed" viewBox="-1 -1 192 152"><defs>${Print.patterns}</defs>${Print.crewChart}<g id="drawn"></g><g id="ownDisc" class="disc"><circle class="back" r="${2 * Hex}"/>${Print.smallDisc}</g></svg></div>
<div id="eachhour" class="sheet paper"><b>Each hour</b>${SunRules.short}</div><div id="clouds" class="sheet paper"></div>
<div id="rest" class="sheet">On the chart, drag to draw a line and tap for a dot. The small disc is yours to lay on it: an hour's sail ends at its rim.</div>`;
  el('deck').querySelectorAll('[data-turn]').forEach((node) => node.addEventListener('pointerdown', (e) => turnPiece(e, node)));
  const chart = el('crewchart').firstElementChild;
  chart.addEventListener('pointerdown', (e) => pencil(e, chart));
  el('ownDisc').addEventListener('pointerdown', (e) => moveDisc(e, el('ownDisc'), chart, 'disc'));
  el('cutnotch').onclick = () => show(notchCard());
};
const turnPiece = (e, node) => {
  const key = node.dataset.turn, angle = (m) => { const [x, y] = within(el('deck'), m); return Math.atan2(y, x) * 180 / Math.PI; };
  const began = game.state.turns[key];
  let last = angle(e), now = began;
  node.classList.add('held');
  follow(e, node, (m) => { const a = angle(m); now += ((a - last + 540) % 360) - 180; last = a; node.setAttribute('transform', `rotate(${turning[key](now)})`); }, () => {
    node.classList.remove('held');
    if (Math.abs(now - began) > .2) act((state) => { state.turns[key] = now; return key === 'board' ? 'The board turned' : `${Pieces[key]} laid at mark ${markWords(markOf(now))}`; });
  });
};
const pencil = (e, chart) => {
  const points = [within(chart, e)];
  el('drawn').insertAdjacentHTML('beforeend', '<polyline class="pencil-line"/>');
  const line = el('drawn').lastElementChild;
  follow(e, chart, (m) => { points.push(within(chart, m)); line.setAttribute('points', points.join(' ')); }, () => {
    const long = points.some(([x, y]) => Math.hypot(x - points[0][0], y - points[0][1]) > 1.2);
    act((state) => { state.lines.push((long ? points : points.slice(0, 1)).map((p) => p.map((n) => Math.round(n * 10) / 10))); return long ? 'A line on the chart' : 'A dot on the chart'; });
  });
};
const moveDisc = (e, node, chart, key) => {
  const start = within(chart, e), from = game.state[key] ?? discHome[key];
  let now = from;
  follow(e, node, (m) => { const at = within(chart, m); now = [from[0] + at[0] - start[0], from[1] + at[1] - start[1]]; node.setAttribute('transform', `translate(${now})`); }, () => { if (now !== from) act((state) => { state[key] = now; return ''; }); });
};
const discHome = { disc: [172, 128], small: [213, 124], big: [226, 160] };
const drawCrew = () => {
  const s = game.state;
  el('sunbar').innerHTML = bar(`It is ${s.hour} h`);
  wireBar();
  el('board').innerHTML = Print.board + s.notches.map((n) => `<g transform="rotate(${n.at * 6})"><path class="notch" d="M-1.7 -50.6L0 -46.4L1.7 -50.6Z"/><g transform="translate(0 -40)">${SignArt[n.sign]}</g></g>`).join('');
  for (const key of Object.keys(Pieces)) el(key).setAttribute('transform', `rotate(${turning[key](s.turns[key])})`);
  el('drawn').innerHTML = s.lines.map((l) => (l.length > 1 ? `<polyline class="pencil-line" points="${l.join(' ')}"/>` : `<circle class="dot" cx="${l[0][0]}" cy="${l[0][1]}" r="1.3"/>`)).join('');
  el('ownDisc').setAttribute('transform', `translate(${s.disc ?? discHome.disc})`);
  const covered = Clouds.length - s.seen;
  el('clouds').innerHTML = Clouds.slice(0, s.seen).map(([hour, words], i) => `<div class="cloud ${hour === s.hour ? 'now' : ''}" style="top:${8 + i * 65}px"><b>${hour}</b><svg class="sky printed" viewBox="8.6 ${i * 7.73 + .7} 9.4 6.4">${Print.clouds}</svg><span>${words}</span><svg class="shadow printed" viewBox="52.4 ${i * 7.73 + .7} 11 6.4">${Print.clouds}</svg></div>`).join('') + (covered ? `<button id="cover" style="top:${10 + s.seen * 65}px;height:${covered * 65}px">${covered > 1 ? 'The cover: tap to slide it one card, when you look out' : 'The cover'}</button>` : '');
  if (el('cover')) el('cover').onclick = () => act(slide);
};

const setHolder = () => {
  const rows = Array.from({ length: LastHour - FirstHour - 1 }, (_, i) => FirstHour + 1 + i), unit = 1290 / 257;
  table.innerHTML = `<div id="truechart" class="sheet paper"><svg class="printed" viewBox="0 0 257 190">${Print.trueChart}<g id="dots"></g><g id="big" class="disc"><circle class="back" r="${3 * Hex}"/>${Print.bigDisc}</g><g id="small" class="disc"><circle class="back" r="${2 * Hex}"/>${Print.smallDisc}</g></svg>${rows.flatMap((hour, r) => [0, 1].map((side) => `<input id="h-${hour}-${side}" aria-label="Heading at ${hour} h, ${side ? 'after they turn' : 'at the start'}" inputmode="decimal" style="left:${(219.8 + side * 19) * unit}px;top:${(27.4 + r * 6.41) * unit}px">`)).join('')}</div>
<div id="holder" class="sheet paper"><div class="row" id="sunbar2"></div><p><b>Only you look at this page: don't share it in the call.</b> The crew share theirs. Tap the chart for a dot; lay the discs by dragging them.</p>${SunRules.holder}</div>`;
  const chart = el('truechart').firstElementChild;
  chart.addEventListener('pointerdown', (e) => { const [x, y] = within(chart, e); if (x > 191) return; act((state) => { state.dots.push([Math.round(x * 10) / 10, Math.round(y * 10) / 10]); return 'A dot on the true chart'; }); });
  for (const key of ['small', 'big']) el(key).addEventListener('pointerdown', (e) => moveDisc(e, el(key), chart, key));
  rows.forEach((hour) => [0, 1].forEach((side) => { el(`h-${hour}-${side}`).onchange = (e) => act((state) => { (state.headings[hour] ??= ['', ''])[side] = e.target.value; return `${hour} h, the heading ${side ? 'after they turn' : 'at the start'}: ${e.target.value}`; }); }));
};
const drawHolder = () => {
  const s = game.state;
  el('sunbar2').innerHTML = bar('').replace('<span class="day"></span>', '').replace('<span class="gap"></span>', '');
  wireBar();
  el('dots').innerHTML = s.dots.map(([x, y], i) => `${i ? `<path class="pencil-line" d="M${s.dots[i - 1]}L${x} ${y}"/>` : ''}<circle class="dot" cx="${x}" cy="${y}" r="1.2"/>`).join('');
  for (const key of ['small', 'big']) el(key).setAttribute('transform', `translate(${s[key] ?? discHome[key]})`);
  el('truechart').querySelectorAll('input').forEach((input) => { const [, hour, side] = input.id.split('-'); if (document.activeElement !== input) input.value = s.headings[hour]?.[side] ?? ''; });
};
const draw = () => { if (game) (game.role === 'crew' ? drawCrew : drawHolder)(); };

const notchCard = () => ({ aside: true, html: `<h2>Cut a notch</h2><p>The rim is marked where the notch strip's edge lies on it now. Which sign goes beside the V?</p><div class="row printed">${Object.entries(Signs).map(([key, name]) => `<button class="tab" data-sign="${key}">${svg('-5 -5 10 10', SignArt[key], 'printed').replace('<svg', '<svg width="54" height="54" style="display:block;margin:auto"')}${name}</button>`).join('')}</div><div class="row">${ok('No notch')}</div>`, wire: (card) => card.querySelectorAll('[data-sign]').forEach((b) => { b.onclick = () => { closeCard(); act((state) => snip(state, b.dataset.sign)); }; }) });
const scoreCard = () => ({
  html: `<h2>The score sheet</h2><p>Fill it in together. Ask the chart holder where you really were, and lay the two charts side by side.</p><div class="qs">${Asks.map(([key, asks], i) => `<label for="q-${key}">${i + 1}. ${asks}</label><textarea id="q-${key}">${safe(game.notes[key] ?? '')}</textarea>`).join('')}</div><div class="row"><button class="tab" id="copyall">Copy it all, to send</button><span class="far">${ok()}</span></div><textarea id="alltext" readonly hidden style="height:9em;margin-top:.6em"></textarea>`,
  wire: () => {
    const grow = (box) => { box.style.height = 'auto'; box.style.height = `${box.scrollHeight + 4}px`; };
    Asks.forEach(([key]) => { grow(el(`q-${key}`)); el(`q-${key}`).oninput = (e) => { grow(e.target); game.notes[key] = e.target.value; remember(); }; });
    el('copyall').onclick = () => copyText(report(game), el('alltext'));
  },
});
const keepCard = () => ({
  html: `<h2>Keep the table</h2><p>${keepsHere ? 'This browser keeps the table by itself: close the page, open it again, and it lies as you left it.' : '<b>This browser does not keep the table by itself.</b> Copy it as text before you close the page.'}</p><div class="row"><button class="tab" id="copytable" data-first>Copy the table as text</button><button class="tab" id="layout">Lay out the text below</button></div><textarea id="tabletext" style="height:6em;margin-top:.6em" placeholder="Paste a copied table here to lay it out again"></textarea><div class="row">${game.role === 'holder' ? '<button class="tab" id="copymoves">Copy the headings and moves</button>' : ''}<button class="tab" id="clear">Clear the table</button><span class="far">${ok()}</span></div>`,
  wire: () => {
    el('copytable').onclick = () => copyText(packed(game), el('tabletext'));
    if (el('copymoves')) el('copymoves').onclick = () => copyText(report(game), el('tabletext'));
    el('layout').onclick = () => { const found = unpacked(el('tabletext').value); if (found) begin(found); else tell("That text isn't a whole table."); };
    el('clear').onclick = () => show({ html: `<h2>Clear the table?</h2><p>This play goes away, with its moves and answers.</p><div class="row">${ok('No, keep it')}<button class="tab" id="really">Clear it</button></div>`, wire: () => { el('really').onclick = () => { try { localStorage.removeItem(Kept); } catch { keepsHere = false; } game = null; table.innerHTML = ''; open(); }; } });
  },
});
const begin = (found) => { game = found; closeCard(); (game.role === 'crew' ? setCrew : setHolder)(); draw(); remember(); };
const open = () => show({
  html: `<h2>The sun board</h2><p>A crew in one canoe, one player or two deciding together, and a <b>chart holder</b>, who knows where they really are. About 20 minutes. Everybody opens this page.</p><button class="pick paper" id="ascrew"><b>We are the crew.</b> <span class="small">Share this screen in the call. The board, its strips, the cloud cards and your own chart lie here.</span></button><button class="pick paper" id="asholder"><b>I hold the chart.</b> <span class="small">The true chart, which gives everything away: keep it on your own screen, and never share it.</span></button>`,
  wire: () => {
    el('ascrew').onclick = () => begin({ role: 'crew', state: crewTable(), past: [], moves: [], notes: {}, began: Date.now() });
    el('asholder').onclick = () => begin({ role: 'holder', state: holderSheet(), past: [], moves: [], notes: {}, began: Date.now() });
  },
});
addEventListener('keydown', (e) => { if (undoKey(e) && el('cards').hidden) undo(); if (e.key === 'Escape') { if (!el('rules').hidden) el('rules').hidden = true; else if (game) closeCard(); } });
const found = recall();
if (found) begin(found); else open();
