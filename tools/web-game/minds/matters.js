// The matters of the people: what somebody has to tell and when they tell it (matters.json: what it is, its door, what opens it, what it leaves behind). The game alone works out here which of them stand open for a player, from facts it keeps of that player (been there, did this, gave that, sat down, said nothing, what was opened before) and two of the moment (the hour, which a page is believed, and a friend who is there), and deals two of the open ones at most, those that fit the most conditions first. A mind is told of a seen or a felt closed one that there is something and no more, and of a hidden one nothing; which one somebody meant, a mind may say (`uses`), whether it opens, it may not (touchedBy). What was opened, when and by which way is kept, never a word of what was typed; so are a silence and a walking off in the middle of a sentence, and each is brought up once. A late matter comes due by another mouth or at another place. No browser, no server.
export const Most = 2, Doors = ['seen', 'felt', 'hidden', 'late'], Lefts = ['silent', 'off'], Here = ['home', 'cay'], Settles = 15 * 60e3, Hour = 3600e3, Day = 24 * Hour;
const OfTheHour = /^hour /, tests = new Map();

export function matches(pattern, text = '') {
  if (!tests.has(pattern)) tests.set(pattern, new RegExp(pattern, 'i'));
  return tests.get(pattern).test(String(text).replace(/[\u2018\u2019]/g, "'"));
}

export const nothing = () => ({ open: {}, hinted: {}, left: {} });
export const lifeOf = ({ rows = [], been = [], falls = 0, matters = null }) => ({ rows, been, falls, matters: { ...nothing(), ...matters } });

export function factsIn(life, { hour, friends = 0 } = {}, now = Date.now()) {
  const out = new Set(), { rows, falls, matters } = life, been = new Set([...life.been, ...rows.filter((r) => r[2] === 'sailed').map((r) => r[3])]);
  for (const place of been) out.add(`been ${place}`).add(Here.includes(place) ? `been ${place}` : 'been away');
  for (const [, who, what, thing, at] of rows) {
    if (what === 'granted') out.add(`did ${who} ${thing}`);
    if (what === 'gave') out.add(`gave ${who} ${thing}`);
    if (what === 'sat') out.add(`sat ${who}`);
    if (what !== 'saw' && (what !== 'met' || now - at > Settles)) out.add(`known ${who}`);
  }
  for (const [who, l] of Object.entries(matters.left)) for (const how of Lefts) if (l[how]) out.add(`${how} ${who}`);
  for (const id of Object.keys(matters.open)) out.add(`opened ${id}`);
  for (const [is, fact] of [[falls > 0, 'fell in'], [friends > 0, 'with friend'], [!!hour, `hour ${hour}`]]) if (is) out.add(fact);
  return out;
}

export const wayInto = (matter, facts) => matter.ways.filter((w) => w.if.every((f) => facts.has(f))).sort((a, b) => b.if.length - a.if.length)[0] ?? null;

function doorFor(m, mine, facts, { hinted }, isBusy) {
  const shut = mine.filter((x) => ['seen', 'felt'].includes(x.door) && !wayInto(x, facts)), asked = m.why === 'words' ? shut.find((x) => matches(x.hears, m.words)) : null, next = isBusy ? null : shut.find((x) => !hinted[x.id]);
  const one = asked ?? (['spoken', 'words'].includes(m.why) && !m.fresh ? next : null);
  return one ? { id: one.id, door: one.door, asked: !!asked } : null;
}

function lateFor(m, world, { open }, now) {
  const one = [...world.matters.values()].find(({ id, later }) => later?.by === m.who && later.place === m.place && open[id] && !open[id][3] && now - open[id][0] >= later.hours * Hour);
  return one && !m.afloat ? one.id : null;
}

function leftFor(m, { left }) {
  const { silent = [0, 0], off = [0, 0], said = 0 } = left[m.who] ?? {}, how = silent[1] > off[1] ? 'silent' : 'off', at = Math.max(silent[1], off[1]);
  return m.why === 'spoken' && at > said && (!said || at - said > Day) ? how : null;
}

export function dealFor(m, life, world, now = Date.now()) {
  if (!world.matters?.size || !m.spoken || m.stands?.stage === 'wronged') return null;
  const mine = [...world.matters.values()].filter((x) => x.who === m.who && !life.matters.open[x.id]), facts = factsIn(life, m, now), ways = mine.map((x) => ({ x, way: wayInto(x, facts) })).filter(({ way }) => way), meant = ({ x }) => (m.why === 'words' && matches(x.hears, m.words) ? 1 : 0);
  const ready = ways.sort((a, b) => meant(b) - meant(a) || b.way.if.length - a.way.if.length || b.x.weight - a.x.weight).map(({ x, way }) => ({ id: x.id, way: way.id })), tells = m.chose?.do === 'open' ? (ready.find(({ id }) => id === m.chose.with) ?? null) : null, late = lateFor(m, world, life.matters, now), left = late ? null : leftFor(m, life.matters);
  return { open: ready.filter((o) => o !== tells).slice(0, Most), tells, shut: late || left || tells ? null : doorFor(m, mine, facts, life.matters, ready.length > 0), late, left, told: Object.entries(life.matters.open).filter(([id]) => world.matters.get(id)?.who === m.who).sort(([, a], [, b]) => a[0] - b[0]).map(([id]) => id).slice(-Most), closed: mine.filter((x) => x.id !== tells?.id && !(m.why === 'words' && ready.slice(0, Most).some(({ id }) => id === x.id))).map(({ id }) => id) };
}

export function withMatters(m, life, world, now) {
  const matters = dealFor(m, life, world, now), brings = m.hint || m.news || m.wears;
  if (!matters) return m;
  if (matters.late || matters.left) Object.assign(m, { news: null, wears: null, ...(m.hint?.step < 3 ? { hint: null } : {}) });
  else if (brings && matters.shut && !matters.shut.asked) matters.shut = null;
  return Object.assign(m, { matters });
}

export const wayOf = (world, { id, way }) => world.matters.get(id).ways.find((w) => w.id === way);

export function givesAway(text, m, world) {
  return !!text && !!m.matters?.closed.some((id) => matches(world.matters.get(id).says, text));
}

export const givesAnyAway = (text, m, world) => givesAway(text, m, world) || [...(m.matters?.open ?? []), m.matters?.tells].some((o) => o && matches(world.matters.get(o.id).says, text));

export function touchedBy({ say, uses }, m, world) {
  const { matters: d } = m, is = (id, says) => uses === id || matches(says, say);
  if (!d || !say) return {};
  if (d.tells) return is(d.tells.id, world.matters.get(d.tells.id).says) ? { opened: d.tells.id } : { why: 'left out' };
  const late = d.late && is(d.late, world.matters.get(d.late).later.says) ? { late: d.late } : {}, open = m.why === 'words' ? d.open.find(({ id }) => is(id, world.matters.get(id).says)) : null;
  return { ...late, ...(open ? { opened: open.id } : {}), ...(d.shut && uses === d.shut.id ? { hinted: d.shut.id } : {}), ...(d.left ? { recalled: m.who } : {}) };
}

export const trusted = ({ offers = [], late = null }, world) => ({ open: offers.filter((o) => o?.do === 'open' && world.matters.has(o.with)).map((o) => ({ id: o.with, way: world.matters.get(o.with).ways[0].id })), tells: null, shut: null, late: world.matters.get(late)?.later ? late : null, left: null, told: [], closed: [] });

export function opens(matters, id, life, world, { now, typed = false, friends = 0 }) {
  const matter = world.matters.get(id), claimed = new Set([...factsIn(life, { friends }, now), ...(matter?.ways ?? []).flatMap((w) => w.if.filter((f) => OfTheHour.test(f)))]), way = matter && !matters.open[id] && wayInto(matter, claimed);
  return way ? { ...matters, open: { ...matters.open, [id]: [now, way.id, typed ? 'typed' : 'tapped', 0] } } : matters;
}

export function marks(matters, [what, thing, n = 0], life, world, now, friends = 0) {
  const { open, hinted, left } = matters, was = left[thing] ?? {};
  if (what === 'opened') return opens(matters, thing, life, world, { now, typed: n === 1, friends });
  if (what === 'late' && open[thing] && !open[thing][3]) return { ...matters, open: { ...open, [thing]: [...open[thing].slice(0, 3), now] } };
  if (what === 'hinted' && world.matters.has(thing)) return { ...matters, hinted: { ...hinted, [thing]: now } };
  if (!world.leaves[thing]) return matters;
  if (Lefts.includes(what)) return { ...matters, left: { ...left, [thing]: { ...was, [what]: [(was[what]?.[0] ?? 0) + 1, now] } } };
  return what === 'recalled' ? { ...matters, left: { ...left, [thing]: { ...was, said: now } } } : matters;
}
export const Marks = ['opened', 'late', 'hinted', 'recalled', ...Lefts];

export function joined(a, b) {
  const both = (x = {}, y = {}, pick) => Object.fromEntries([...new Set([...Object.keys(x), ...Object.keys(y)])].map((k) => [k, x[k] && y[k] ? pick(x[k], y[k]) : (x[k] ?? y[k])]));
  return { open: both(a.open, b.open, (x, y) => [...x.slice(0, 3), Math.max(x[3], y[3])]), hinted: both(a.hinted, b.hinted, Math.max), left: both(a.left, b.left, (x, y) => ({ ...y, ...x })) };
}

export function mattersIn(v, world = null) {
  const plain = (o) => (o !== null && typeof o === 'object' && !Array.isArray(o) ? Object.entries(o).slice(0, 48) : []), when = (n) => Number.isSafeInteger(n) && n >= 0, word = (s) => typeof s === 'string' && /^[a-z]{1,15}$/.test(s), own = (k) => word(k) && (!world || world.matters.has(k)), times = (t) => Array.isArray(t) && t.length === 2 && t.every(when) && t[0] > 0;
  return {
    open: Object.fromEntries(plain(v?.open).filter(([k, o]) => own(k) && Array.isArray(o) && o.length === 4 && when(o[0]) && word(o[1]) && ['typed', 'tapped'].includes(o[2]) && when(o[3]))), hinted: Object.fromEntries(plain(v?.hinted).filter(([k, at]) => own(k) && when(at))),
    left: Object.fromEntries(plain(v?.left).filter(([k]) => word(k)).map(([k, l]) => [k, { ...(times(l?.silent) ? { silent: l.silent } : {}), ...(times(l?.off) ? { off: l.off } : {}), ...(when(l?.said) ? { said: l.said } : {}) }]).filter(([, l]) => Object.keys(l).length)),
  };
}

function gainedFrom(world, has, matters) {
  const out = [], places = [...world.places.values()].filter((p) => p.reach === 'sails').map((p) => p.key), people = [...world.people.values()], all = (...list) => list.every((f) => has.has(f)), learnt = (word) => ['burns', 'second'].includes(word) ? has.has('been caps') : people.some((p) => has.has(`been ${p.place}`) && (Object.values(p.topics).some((t) => t.learns === word) || p.wants.some((w) => Object.values(w.learns ?? {}).includes(word))));
  out.push('with friend', 'fell in', ...['morning', 'day', 'evening', 'night'].map((h) => `hour ${h}`), ...places.map((k) => `been ${k}`), ...(places.some((k) => !Here.includes(k)) ? ['been away'] : []));
  for (const { id, place, wants } of people.filter((p) => has.has(`been ${p.place}`))) {
    out.push(`known ${id}`, `sat ${id}`, `gave ${id} coconut`, `gave ${id} driftwood`, ...(world.leaves[id] ? Lefts.map((how) => `${how} ${id}`) : []));
    for (const w of wants) if (has.has(`been ${w.place ?? place}`) && (!w.needs || all(`did ${id} ${w.needs}`)) && (w.kind !== 'told' || learnt(w.word))) out.push(`did ${id} ${w.id}`);
  }
  for (const x of matters) if (has.has(`been ${world.people.get(x.who)?.place}`) && x.ways.some((w) => all(...w.if))) out.push(`opened ${x.id}`);
  return out;
}

export function reachable(world, matters = [...world.matters.values()]) {
  const has = new Set(['been home']);
  for (let was = -1; was !== has.size; ) {
    was = has.size;
    for (const fact of gainedFrom(world, has, matters)) has.add(fact);
  }
  return matters.map((x) => {
    const lacks = (list) => list.filter((f) => !has.has(f)), ways = x.ways.map((w) => ({ ...w, lacks: lacks(w.if) })), mouth = x.later && (!world.people.has(x.later.by) || world.people.get(x.later.by).place !== x.later.place);
    return { matter: x, ways, never: ways.every((w) => w.lacks.length > 0) || !!mouth, leaves: [`opened ${x.id}`, ...(x.later ? [`due: ${x.later.by}, at ${x.later.place}, ${x.later.hours ? `after ${x.later.hours} hours` : 'as soon as one comes there'}`] : [])] };
  });
}

export const openedBy = (world, fact) => [...world.matters.values()].filter((x) => x.ways.some((w) => w.if.includes(fact))).map((x) => x.id);
