// The page's own workings: the seed, one world or two side by side, the time, and the drawer's five leaves (ask, the island, a passage, the world in numbers, the layers). What it says is what the game's code told it.
import { Chart, Layers } from './chart.js';
import { World, makersHere } from './hands.js';
import { answers, factsOf, read } from './ask.js';
import { bearing, going, goingToTown, wind } from './going.js';

const $ = (s, from = document) => from.querySelector(s), esc = (s) => String(s ?? '').replace(/[&<>"']/g, (c) => `&#${c.charCodeAt(0)};`);
const list = (all) => all.filter(Boolean).join(', '), one = (n) => Number(n).toFixed(1), metres = (m) => (m >= 950 ? `${one(m / 1000)} km` : `${Math.round(m)} m`);
const Leaves = { ask: 'Ask', island: 'Island', passage: 'Passage', world: 'Numbers', layers: 'Layers' };
const Tries = ['an island with a gorge near home', 'the nearest three with a fresh rockfall', 'a village on a cliff', 'a hill lake', 'a lighthouse', 'a hot spring', 'the dinosaurs', 'a big jungle with a waterfall', 'higher than 300 m', 'an abandoned whaling station'];
const Boats = ['the raft', 'the ship'];
const kept = (() => {
  try {
    return JSON.parse(localStorage.getItem('world-chart')) ?? {};
  } catch {
    return {};
  }
})();
const keep = () => {
  try {
    localStorage.setItem('world-chart', JSON.stringify({ seeds: panes.map((p) => p.world?.seed), on: panes[0].chart.on, asked }));
  } catch {}
};

const panes = [];
let pane, leaf = 'ask', asked = '', at = 0, plotting = false, running = 0;

function newPane(sea) {
  const said = document.createElement('output');
  sea.append(said);
  const p = { sea, said, chart: new Chart($('canvas', sea), tapped), island: null, found: null, voyage: null };
  p.chart.settled = () => finer(p);
  if (kept.on) Object.assign(p.chart.on, kept.on);
  if (panes[0]) p.chart.on = panes[0].chart.on;
  sea.addEventListener('pointerdown', () => {
    if (pane === p) return;
    pane = p;
    leaves();
  });
  panes.push(p);
  return p;
}

async function make(p, seed) {
  p.world?.end();
  const world = (p.world = new World(seed, Math.max(1, Math.floor(makersHere() / panes.length))));
  Object.assign(p, { island: null, found: null, voyage: null });
  p.chart.world = null;
  p.chart.draw();
  p.said.textContent = `Making world ${seed}`;
  try {
    await world.begin((share) => ($('.bar i').style.width = `${Math.min(1, share) * 100}%`));
  } catch (e) {
    $('#doing').textContent = p.said.textContent = `World ${seed} could not be made: ${e.message}`;
    return;
  }
  if (p.world !== world) return;
  $('#wait').classList.add('gone');
  p.chart.show(world);
  world.heard.add((what, about) => heard(p, what, about));
  moment(p);
  progress(p);
  keep();
  leaves();
}

function progress(p) {
  const { made, islands } = p.world;
  p.said.textContent = made.size < islands.size ? `World ${p.world.seed}: ${made.size} of ${islands.size} islands made` : panes.length > 1 ? `World ${p.world.seed}` : '';
}

let later;
function heard(p, what, about) {
  if (what === 'trouble') p.said.textContent = `A helper stopped: ${about}`;
  if (what !== 'ground') p.chart.draw();
  if (what !== 'island') return;
  progress(p);
  if (p !== pane) return;
  if (leaf === 'island' && p.island?.key === about) return leaves();
  clearTimeout(later);
  if ((leaf === 'ask' && p.found) || leaf === 'world') later = setTimeout(() => (leaf === 'ask' ? find(p) : leaves()), 350);
}

function finer(p) {
  if (!p.world?.told) return;
  const v = p.chart.view, wide = Math.min(p.chart.w, p.chart.h);
  let best = null, least = Infinity;
  for (const i of p.world.islands.values()) {
    if (i.land * 2 * v.scale < wide * 0.3) continue;
    const off = Math.hypot(p.chart.near(i.x) - v.x, i.z - v.z);
    if (off < least) [best, least] = [i, off];
  }
  if (best && least * v.scale < wide) p.world.finer(best.key).catch(() => {});
}

async function moment(p) {
  const world = p.world;
  if (!world?.told || p.asking) {
    p.again = true;
    return;
  }
  p.asking = true;
  const when = at;
  try {
    const wantsWind = p.chart.on.wind;
    const [day, winds] = await Promise.all([world.chart.ask('day', { at: when }), wantsWind ? world.chart.ask('winds', { at: when }) : null]);
    if (p.world === world) {
      p.chart.day = day;
      p.chart.winds = winds;
      p.chart.draw();
    }
  } catch {}
  p.asking = false;
  if (p.again || when !== at) {
    p.again = false;
    if (p.world === world || p.world?.told) moment(p);
  }
}

function clock(world = pane.world?.told, when = at) {
  const day = world?.day ?? 1200, hours = (when / day) * 24 + (world?.startHour ?? 7), h = hours % 24;
  return `Day ${Math.floor(hours / 24) + 1}, ${String(Math.floor(h)).padStart(2, '0')}:${String(Math.floor((h % 1) * 60)).padStart(2, '0')}`;
}

function setTime(when) {
  at = Math.max(0, Math.min(35999, when));
  $('#hour').value = at;
  $('#when').textContent = clock();
  for (const p of panes) moment(p);
}

function tapped(chart, island, where) {
  pane = panes.find((p) => p.chart === chart);
  if (plotting) {
    chart.points.push(island ? { x: island.x, z: island.z, name: island.name } : { ...where, name: `the sea at ${(where.x / 1000).toFixed(0)}, ${(where.z / 1000).toFixed(0)}` });
    chart.draw();
    return voyage(pane);
  }
  if (!island) return;
  choose(pane, island.key);
}

function choose(p, key, closer = false) {
  const i = p.world.islands.get(key);
  p.island = i;
  p.chart.chosen = key;
  p.world.first([key]);
  if (closer) p.chart.go(i.x, i.z, Math.max(2500, i.land * 5));
  p.chart.draw();
  show('island');
}

function show(which) {
  leaf = which;
  document.body.classList.remove('low');
  leaves();
}

const places = (w) => [
  { name: 'home', names: ['home', 'the village', 'home village'], x: w.told.dock[0], z: w.told.dock[1] },
  ...[...w.islands.values()].sort((a, b) => !!b.city - !!a.city).map((i) => ({ name: i.name, names: list([i.name, i.cityKind, i.city && `${i.city} city`]).split(', '), x: i.x, z: i.z })),
];

async function find(p, fresh = false) {
  const { world, chart } = p, q = read(asked, places(world)), run = (p.run = (p.run ?? 0) + 1);
  const from = q.near?.here ? { name: 'the middle of the chart', x: chart.view.x, z: chart.view.z } : (q.near ?? places(world)[0]);
  const far = (i) => bearing(from, i, world.told.around);
  if (fresh) world.order((i) => far(i).km);
  let hits = [];
  for (const i of world.islands.values()) {
    const why = answers(q, i, world.made.get(i.key));
    if (why && (why.length || q.rockfall || q.near)) hits.push({ i, why, ...far(i), at: why.find((f) => f.at)?.at });
  }
  hits.sort((a, b) => a.km - b.km);
  if (q.cliff && !hits.length && world.made.size === world.islands.size) {
    const under = { ...q, under: true };
    for (const i of world.islands.values()) {
      const why = answers(under, i, world.made.get(i.key));
      if (why?.length) hits.push({ i, why, ...far(i), at: why.find((f) => f.at)?.at });
    }
    hits.sort((a, b) => a.km - b.km);
    q.instead = 'None stands on a cliff in this world. The nearest to it, at the foot of one:';
  }
  p.found = { q, from, hits, looking: false };
  if (q.rockfall) {
    p.found.looking = true;
    const good = [];
    const tries = hits.slice(0, Math.max(12, q.most * 4));
    p.found.hits = [];
    const work = tries.map((h) => () => world.rockfall(h.i.key).then((r) => r.fresh >= 100 && good.push({ ...h, at: { x: r.x, z: r.z }, why: [...h.why, { what: `${Math.round(r.fresh)} m² of fresh fallen rock, ${Math.round(r.old)} m² grown over` }] }), () => {}));
    const next = async () => {
      while (work.length && good.length < q.most && p.run === run) {
        await work.shift()();
        if (p.run !== run) return;
        p.found.hits = good.sort((a, b) => a.km - b.km);
        marks(p);
        if (pane === p && leaf === 'ask') leaves();
      }
    };
    marks(p);
    leaves();
    await Promise.all(Array.from({ length: Math.min(3, world.makers) }, next));
    if (p.run !== run) return;
    p.found.looking = false;
  }
  marks(p);
  if (pane === p && leaf === 'ask') leaves();
}

function marks(p) {
  p.chart.marks = p.found.hits.slice(0, p.found.q.most).map((h, k) => ({ n: k + 1, x: h.at?.x ?? h.i.x, z: h.at?.z ?? h.i.z }));
  p.chart.draw();
}

async function voyage(p) {
  const { chart, world } = p, points = chart.points.flatMap((q) => [q.x, q.z]), run = (p.sail = (p.sail ?? 0) + 1);
  chart.passage = null;
  p.voyage = points.length < 4 ? null : { boat: p.voyage?.boat ?? 0, doing: 'Reading the coasts on the way', told: [] };
  show('passage');
  if (!p.voyage) return chart.draw();
  const v = p.voyage, leaves_ = at;
  for (const boat of [v.boat, 1 - v.boat]) {
    try {
      const told = await world.passage(points, boat, leaves_, (n) => {
        if (p.sail !== run) return;
        v.doing = n ? `Reading the coasts on the way: ${n} to make first` : 'Sailing it';
        if (pane === p && leaf === 'passage') leaves();
      });
      if (p.sail !== run) return;
      v.told[boat] = told;
    } catch (e) {
      if (p.sail !== run) return;
      v.told[boat] = { cannot: e.message };
    }
    chart.passage = v.told[v.boat]?.way ? v.told[v.boat] : null;
    chart.draw();
    if (pane === p && leaf === 'passage') leaves();
  }
  v.doing = '';
  if (pane === p && leaf === 'passage') leaves();
}

const draw = {
  ask() {
    const f = pane.found, w = pane.world;
    const some = f?.hits.slice(0, f.q.most) ?? [], left = w?.told ? w.islands.size - w.made.size : 0;
    return `<form class="ask" id="asking"><input type="text" id="question" value="${esc(asked)}" placeholder="an island with a gorge near home" aria-label="Ask the world"><button class="go">Ask</button></form>
    ${f ? `<p class="soft" style="margin-top:10px">${f.looking ? 'Breaking the cliffs, nearest first. ' : ''}${f.q.instead ? `${esc(f.q.instead)} ` : ''}${f.hits.length ? `${f.hits.length} found${some.length < f.hits.length ? `, the nearest ${some.length}` : ''}, from ${esc(f.from.name)}.` : f.looking || left ? 'None yet.' : 'This world has none.'} ${left ? `${left} islands still to be made.` : ''}</p>
    <ol class="list">${some.map((h, k) => `<li><button data-island="${h.i.key}"><i>${k + 1}</i><b>${esc(h.i.name)}, ${esc(h.i.kind.toLowerCase())}</b><span>${one(h.km)} km ${wind(h.bearing)}</span><small>${esc(list([...new Set(h.why.map((x) => `${x.what}${x.at?.site?.cliff !== undefined && f.q.cliff ? `, ${Math.round(x.at.site.high)} m up, a ${Math.round(x.at.site.cliffTall)} m cliff beside it` : ''}`))]))}</small></button></li>`).join('')}</ol>` : ''}
    <h3>Try</h3><div class="row tries">${Tries.map((t) => `<button type="button" data-try="${esc(t)}">${esc(t)}</button>`).join('')}</div>
    <p class="soft">Ask for a kind of island, a place, a sight, a plant, an animal or a good; say near what (home, a city, an island's name, here), how many, how high.</p>`;
  },
  island() {
    const i = pane.island, w = pane.world;
    if (!i) return `<h2>No island chosen</h2><p style="margin-top:10px">Tap one on the chart.</p>`;
    const m = w.made.get(i.key), g = going(w.told, i), off = bearing({ x: w.told.dock[0], z: w.told.dock[1] }, i, w.told.around);
    const town = w.told.towns.length && i.key === 1 ? `<h3>The towns that can be stood near here</h3><ul class="sites">${w.told.towns.map((t) => `<li>${esc(t.key.replace(/-/g, ' '))}<small><code>${esc(goingToTown(t).start)}</code></small></li>`).join('')}</ul>` : '';
    const site = (s) => `<li><button type="button" data-x="${s.x}" data-z="${s.z}">${esc(s.home ? `a ${s.home}` : s.name)}</button><small>${esc(list([s.rooms > 1 && `${s.rooms} ${s.home ? 'houses' : 'rooms'}`, s.home && `${s.people} people${s.lived ? '' : ', not lived in yet'}`, s.high > 1 && `${Math.round(s.high)} m up`, s.cliff < 60 && `by a ${Math.round(s.cliffTall)} m cliff`, s.gives, ...(s.parts ?? [])]))}</small></li>`;
    const said = (name, all) => (all?.length ? `<dt>${name}</dt><dd>${esc(list(all))}</dd>` : '');
    return `<h2>${esc(i.name)}</h2><p class="soft">${esc(i.city ? `${i.cityKind}, on ${i.kind.toLowerCase()}` : i.handed ? 'made by hand, in every world' : `${i.kind}, ${i.scale.toLowerCase()}`)}</p>
    <div class="row"><button type="button" data-do="closer">Look closer</button><button type="button" data-do="sail" class="go">Passage from home</button></div>
    ${i.oddity ? `<p>${esc(i.oddity[0].toUpperCase() + i.oddity.slice(1))}.</p>` : ''}
    <dl class="facts"><dt>From home</dt><dd>${one(off.km)} km ${wind(off.bearing)}</dd>
    <dt>High</dt><dd>${Math.round(m?.highest ?? i.peak ?? i.high)} m</dd>${i.ha ? `<dt>Land</dt><dd>${one(i.ha / 100)} km², ${esc(i.form.toLowerCase())}</dd>` : ''}
    ${m?.cliffs?.length ? `<dt>Cliffs</dt><dd>${m.rock ? `${esc(m.rock)}, ` : ''}the tallest ${Math.round(m.cliffs[0].tall)} m</dd>` : m ? '<dt>Cliffs</dt><dd>none over 6 m</dd>' : ''}
    ${m?.gorge ? `<dt>Gorge</dt><dd>falls of ${Math.round(m.gorge.drop)} m; the bridge ${Math.round(m.gorge.below)} m over the pool</dd>` : ''}
    ${m?.lakes?.length ? `<dt>Lakes</dt><dd>${esc(list(m.lakes.map((l) => `one ${Math.round(l.high)} m up, ${one(l.area / 1e4)} ha`)))}</dd>` : ''}
    ${i.legends ? `<dt>Legends</dt><dd>${esc(list(i.legends))}</dd>` : ''}
    ${m?.ship ? `<dt>The ship</dt><dd>${m.ship.quay ? 'lies at the quay' : `anchors in ${one(m.ship.depth)} m, ${Math.round(m.ship.row)} m to row`}</dd>` : ''}
    ${m?.landings ? `<dt>Landings</dt><dd>${m.landings.length}</dd>` : ''}
    ${said('Grows', m?.plants)}${said('Lives there', m?.animals)}${said('Seen ashore', m?.ashore)}${said('Goods', m?.goods)}${said('Fish', m?.fish)}${said('Stones', m?.stones)}</dl>
    ${m?.wrong ? `<p>The game's code could not make this one: ${esc(m.wrong)}</p>` : m ? '' : '<p class="soft" style="margin-top:12px">Being made now.</p>'}
    ${m?.sites?.length ? `<h3>What stands on it</h3><ul class="sites">${m.sites.map(site).join('')}</ul>` : ''}
    ${m?.sights?.length ? `<h3>Sights</h3><ul class="sites">${m.sights.map((s) => `<li>${s.sky ? esc(s.name) : `<button type="button" data-x="${s.x}" data-z="${s.z}">${esc(s.name)}</button>`}</li>`).join('')}</ul>` : ''}
    ${m?.asks?.length ? `<h3>What its people would ask on day 1</h3><ul class="sites">${m.asks.map((a) => `<li>${esc(a.words)}<small>${esc(list([a.kind, a.pays, a.where && `at ${a.where}`]))}</small></li>`).join('')}</ul><p class="soft">By the game's ask rules; in play only home's board is up yet.</p>` : ''}
    <h3>Go there in the game</h3>${g.note ? `<p>${esc(g.note)}</p>` : ''}<p>Start with <code>${esc(g.start)}</code></p><p>then on the Debug page: ${esc(g.row)}</p>
    <p class="soft">World ${w.told.seed}, island ${i.key}.</p>
    ${m?.looks?.length ? `<h3>New parts seen on it</h3><p>${m.looks.map((l) => `<code>${esc(l)}</code>`).join(' ')}</p>` : ''}${town}`;
  },
  passage() {
    const c = pane.chart, v = pane.voyage, t = v?.told[v.boat];
    const head = `<div class="row"><button type="button" data-do="plot" aria-pressed="${plotting}">${plotting ? 'Tap the chart, then press here' : 'Plot a passage'}</button>${c.points?.length ? '<button type="button" data-do="back">Take back a point</button><button type="button" data-do="turn">The other way</button><button type="button" data-do="clear">Clear</button>' : ''}</div>`;
    if (!v) return `<h2>A passage</h2><p style="margin:10px 0">Tap two points or more, islands or open sea. She leaves at the time shown under the chart.</p>${head}${c.points?.length ? `<p>From ${esc(c.points[0].name)}. Tap where to.</p>` : ''}`;
    const boat = (b) => {
      const p = v.told[b];
      return `<button type="button" data-boat="${b}" aria-pressed="${v.boat === b}"><span>By ${Boats[b]}</span><br>${!p ? '<span class="soft">working</span>' : p.cannot ? '<span class="soft">cannot</span>' : `<span class="big">${Math.round(p.hurried)}<small> min</small></span>`}</button>`;
    };
    let told = v.doing && !t ? `<p class="soft">${esc(v.doing)}</p>` : '';
    if (t?.cannot) told = `<p>${esc(t.cannot[0].toUpperCase() + t.cannot.slice(1))}.</p>`;
    else if (t) {
      const all = Math.max(t.plain, 0.1), share = (a, b) => `left:${(a / all) * 100}%;width:${((b - a) / all) * 100}%`;
      const nights = [], turns = t.met.filter((m) => m.kind === 'light');
      let dark = turns.length ? turns[0].what === 'day breaks' : t.dark > t.plain / 2, from = 0;
      for (const m of [...turns, { minute: all }]) {
        if (dark) nights.push([from, m.minute]);
        [dark, from] = [!dark, m.minute];
      }
      const met = [...t.met.filter((m) => m.kind !== 'light'), ...t.passed.map((q) => ({ kind: 'passed', minute: q.minute, what: `${q.name} ${q.off < 5 ? 'reached' : `passed ${metres(q.off)} off`}` }))].sort((a, b) => a.minute - b.minute);
      const e = t.empty[0];
      told = `<p>${one(t.km)} km. ${Math.round(t.plain)} minutes if nobody hurries the time, ${one(t.plain / (pane.world.told.day / 60))} of the game's days, ${Math.round((t.dark / all) * 100)}% of it dark.</p>
      <p>Leaves ${clock(undefined, t.leaves)}, there ${clock(undefined, t.arrives)}.${t.headwind > 1 ? ` ${Math.round(t.headwind)} minutes against the wind.` : ''}${t.becalmed > 1 ? ` ${Math.round(t.becalmed)} becalmed.` : ''}${Math.abs(t.carried) > 0.3 ? ` The streams ${t.carried > 0 ? 'carry' : 'set'} her ${one(Math.abs(t.carried))} km ${t.carried > 0 ? 'on' : 'back'}.` : ''}</p>
      <div class="ribbon" title="Day and night along the way; red where nothing is in sight">${nights.map(([a, b]) => `<span class="night" style="${share(a, b)}"></span>`).join('')}${t.empty.map((q) => `<span class="bare" style="${share(q.from, q.to)}"></span>`).join('')}</div>
      <p class="soft">Day and night along the way; red is empty sea.</p>
      <h3>${e ? `Nothing in sight for ${Math.round(e.to - e.from)} minutes, from kilometre ${one(e.kmFrom)}` : 'Something is in sight all the way'}</h3>
      <ul class="told">${met.map((m) => `<li class="${m.kind}"><span>${Math.round(m.minute)} min</span><span>${esc(m.what)}</span></li>`).join('')}</ul>`;
    }
    return `<h2>${esc(c.points.map((q) => q.name).join(' to '))}</h2><div class="two">${boat(0)}${boat(1)}</div><p class="soft" style="margin-bottom:10px">Minutes of play with the time hurried where the game lets a seated crew hurry it.</p>${told}${head}`;
  },
  world() {
    const shown = panes.filter((p) => p.world?.told).map((p) => numbers(p.world, p.chart.day));
    if (!shown.length) return '';
    const rows = [...new Set(shown.flatMap((s) => [...s.rows.keys()]))];
    return `<table><thead><tr><th>World</th>${shown.map((s) => `<th>${s.seed}</th>`).join('')}</tr></thead><tbody>${rows.map((r) => `<tr><td>${esc(r)}</td>${shown.map((s) => `<td>${esc(s.rows.get(r) ?? '0')}</td>`).join('')}</tr>`).join('')}</tbody></table>
    ${shown.map((s) => `<h3>World ${s.seed}: what a crew can reach in the first hours</h3><ul class="sites">${s.first.map((q) => `<li><button type="button" data-island="${q.i.key}" data-seed="${s.seed}">${esc(q.i.name)}, ${esc(q.i.kind.toLowerCase())}</button><small>${one(q.km)} km, by ${q.by}${q.draw ? `: ${esc(q.draw)}` : ''}</small></li>`).join('')}</ul>`).join('')}`;
  },
  layers() {
    return `<div class="layers">${Layers.map(([k, name]) => `<label><input type="checkbox" data-layer="${k}"${pane.chart.on[k] ? ' checked' : ''}>${esc(name)}</label>`).join('')}</div><p class="soft" style="margin-top:14px">The game keeps a depth only near its islands, down to about 30 m; the open sea has none to show. With shallows on, red is under 2 m, where the game stops a hurried boat, and yellow down to 10 m.</p>`;
  },
};

function numbers(w, day) {
  const t = w.told, all = t.islands, made = [...w.made.values()], rows = new Map(), left = w.islands.size - w.made.size;
  const count = (f) => all.filter(f).length, sites = (f) => made.reduce((n, m) => n + (m.sites ?? []).filter(f).length, 0), having = (f) => made.filter(f).length;
  const say = (name, n) => rows.set(name, n), soon = (n) => (left ? `${n} so far` : `${n}`);
  say('Islands', all.length + t.handed.length);
  say('Land', `${Math.round(all.reduce((n, i) => n + i.ha, 0) / 100)} km²`);
  say('Great cities', all.filter((i) => i.city).map((i) => i.city).join(', '));
  say('The nearest city', (() => {
    const c = all.filter((i) => i.city).map((i) => ({ i, km: bearing({ x: t.dock[0], z: t.dock[1] }, i, t.around).km })).sort((a, b) => a.km - b.km)[0];
    return c ? `${c.i.name}, ${one(c.km)} km` : 'none';
  })());
  say('Furthest from any shore', `${one(t.emptiest.off / 1000)} km`);
  say('Small villages', soon(sites((s) => s.home === 'small village')));
  say('Hamlets', soon(sites((s) => s.home === 'hamlet')));
  say('Farmsteads', soon(sites((s) => s.home === 'farmstead')));
  say('Gorges with falls', soon(having((m) => m.gorge)));
  say('Islands with hill lakes', soon(having((m) => m.lakes?.length)));
  say('Islands with a cliff over 50 m', soon(having((m) => m.cliffs?.[0]?.tall > 50)));
  say('Nobody lives there', soon(having((m) => m.sites && !m.sites.some((s) => s.home) && !w.islands.get(m.key).city && !w.islands.get(m.key).handed)));
  say('Sleeping giants', count((i) => i.legends?.includes('a sleeping giant')));
  say("The giant bird's islands", count((i) => i.legends?.includes("the giant bird's shadow")));
  say('Islands of glowing tracks', count((i) => i.legends?.includes('the tracks that glow')));
  if (w.creatures) say('Whirlpools', w.creatures.pools.length);
  if (day) say('Schools of whales at sea', day.whales.length);
  if (day) say('Traders under way', day.traders.filter((q) => !q.docked).length);
  const kinds = {};
  for (const i of all) kinds[i.kind] = (kinds[i.kind] ?? 0) + 1;
  for (const [k, n] of Object.entries(kinds).sort((a, b) => b[1] - a[1])) say(k, n);
  const dock = { x: t.dock[0], z: t.dock[1] };
  const first = [...w.islands.values()].filter((i) => i.key !== 1).map((i) => ({ i, km: Math.max(0, bearing(dock, i, t.around).km - i.land / 1000), draw: w.made.get(i.key)?.draw })).filter((q) => q.km <= t.canoeReach).sort((a, b) => a.km - b.km).map((q) => ({ ...q, by: q.km <= t.raftReach ? 'raft' : 'canoe' }));
  return { seed: t.seed, rows, first };
}

let drawnLeaf;
function leaves() {
  $('#tabs').innerHTML = Object.entries(Leaves).map(([k, name]) => `<button type="button" role="tab" data-leaf="${k}" aria-selected="${leaf === k}">${name}</button>`).join('');
  const body = $('#body'), top = drawnLeaf === leaf ? body.scrollTop : 0, typing = document.activeElement?.id === 'question' ? [$('#question').value, $('#question').selectionStart] : null;
  body.innerHTML = draw[leaf]();
  body.scrollTop = top;
  drawnLeaf = leaf;
  if (typing && $('#question')) {
    $('#question').value = typing[0];
    $('#question').focus();
    $('#question').setSelectionRange(typing[1], typing[1]);
  }
}

function ask(question) {
  asked = question.trim();
  keep();
  if (!asked) return;
  for (const p of panes) if (p.world?.told) find(p, true);
}

$('#body').addEventListener('submit', (e) => {
  e.preventDefault();
  ask($('#question').value);
  $('#question')?.blur();
});
$('#drawer').addEventListener('click', (e) => {
  const b = e.target.closest('button'), p = pane, d = b?.dataset;
  if (!d) return;
  if (d.leaf) {
    if (leaf === d.leaf) document.body.classList.toggle('low');
    else show(d.leaf);
  } else if (d.try) {
    asked = d.try;
    leaves();
    ask(d.try);
  } else if (d.island) {
    if (d.seed) pane = panes.find((q) => q.world.seed === Number(d.seed)) ?? pane;
    choose(pane, Number(d.island), true);
  } else if (d.x) p.chart.go(Number(d.x), Number(d.z), 900);
  else if (d.boat) {
    p.voyage.boat = Number(d.boat);
    p.chart.passage = p.voyage.told[p.voyage.boat]?.way ? p.voyage.told[p.voyage.boat] : null;
    p.chart.draw();
    leaves();
  } else if (d.do === 'closer') p.chart.go(p.island.x, p.island.z, Math.max(700, p.island.land * 2.6));
  else if (d.do === 'sail') {
    const [x, z] = p.world.told.dock;
    p.chart.points = [{ x, z, name: 'Home' }, { x: p.island.x, z: p.island.z, name: p.island.name }];
    const to = p.chart.near(p.island.x) - p.chart.near(x);
    p.chart.go(x + to / 2, (z + p.island.z) / 2, Math.max(6000, Math.hypot(to, p.island.z - z) * 1.5));
    voyage(p);
  } else if (d.do === 'plot') {
    plotting = !plotting;
    if (plotting && p.voyage) p.chart.points = [];
    if (plotting) p.voyage = p.chart.passage = null;
    p.chart.draw();
    leaves();
  } else if (d.do === 'clear' || d.do === 'back' || d.do === 'turn') {
    p.chart.points = d.do === 'clear' ? [] : d.do === 'back' ? p.chart.points.slice(0, -1) : p.chart.points.reverse();
    voyage(p);
  }
});
$('#drawer').addEventListener('change', (e) => {
  const k = e.target.dataset.layer;
  if (!k) return;
  for (const p of panes) {
    p.chart.on[k] = e.target.checked;
    p.chart.draw();
    if (k === 'wind') moment(p);
  }
  keep();
});
$('#seed').addEventListener('submit', (e) => {
  e.preventDefault();
  const seed = Number.parseInt($('#number').value, 10);
  if (!Number.isInteger(seed) || Math.abs(seed) > 2147483647) return;
  $('#number').blur();
  make(pane, seed);
});
$('#beside').addEventListener('click', () => {
  const pair = panes.length === 1;
  $('#beside').setAttribute('aria-pressed', pair);
  $('#charts').classList.toggle('pair', pair);
  if (pair) {
    const sea = document.createElement('section');
    sea.className = 'sea';
    sea.innerHTML = '<canvas tabindex="0" aria-label="The chart of the second world"></canvas>';
    $('#charts').append(sea);
    pane = newPane(sea);
    const seed = panes[0].world.seed + 1;
    $('#number').value = seed;
    show('world');
    make(pane, seed);
  } else {
    const gone = panes.pop();
    gone.world?.end();
    gone.sea.remove();
    pane = panes[0];
    $('#number').value = pane.world.seed;
    progress(pane);
    leaves();
  }
});
$('#zoom').addEventListener('click', (e) => {
  const k = [...$('#zoom').children].indexOf(e.target);
  if (k === 0) pane.chart.zoom(1.6);
  if (k === 1) pane.chart.zoom(1 / 1.6);
  if (k === 2) pane.chart.whole();
});
$('#hour').addEventListener('input', (e) => setTime(Number(e.target.value)));
$('#play').addEventListener('click', () => {
  clearInterval(running);
  running = running ? 0 : setInterval(() => setTime(at + 25 >= 35999 ? 0 : at + 25), 250);
  $('#play').textContent = running ? '❚❚' : '▶';
});

pane = newPane($('.sea'));
asked = kept.asked ?? '';
$('#number').value = Number.isInteger(kept.seeds?.[0]) ? kept.seeds[0] : 1;
leaves();
make(pane, Number($('#number').value));
window.chartPage = { panes, factsOf, setTime, ask, choose };
