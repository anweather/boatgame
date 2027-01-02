// An errand of one of the people, worked out from the clock alone: the plan in tools (errands.json: what each needs, changes, takes, and how it can fail), the steps with where from, where to, begun and done, and from these where he is at any moment, which way he faces, what he does and holds. Whoever looks ends what is over, in order, each step at the time it was over (goesOn), so that nothing is lost when nobody looked for an hour. Here too: whether a plan can be done at all (wrongWith), a plan by rules (planFor), what he does when a step fails (otherWay), calling him back, and what is left to tell when it is over (a tale: only the tools' own words, never the player's). What is really there he learns from `how`, which the keeper of the errand gives (lies.js, and who is where). No clock of its own, no browser, no server.
export const Wonders = 7, Sets = 2.5, MostSteps = 6, MostChanges = 3, Does = ['see', 'fetch', 'ask', 'watch', 'carry'], Gives = ['once', 'other', 'time'], Whys = ['', 'late', 'called'], Distant = ['caps', 'mountain', 'salt', 'cay'];
const Found = ['went', 'saw', 'took', 'wants', 'knows', 'heard', 'came', 'gave', 'lost'], Failed = ['none', 'away', 'nobody', 'nothing', 'told'], far = (a, b) => Math.hypot(a[0] - b[0], a[1] - b[1]), round = (v) => Math.round(v * 100) / 100, last = (all) => all.at(-1) ?? null;

export class Ways {
  constructor(data) {
    Object.assign(this, { data, spots: new Map(data.spots.map((s) => [s.key, s])), at: new Map([...data.spots.map((s) => [s.key, s.at]), ...Object.entries(data.bends)]), next: new Map() });
    for (const [a, b] of data.ways) for (const [p, q] of [[a, b], [b, a]]) this.next.set(p, [...(this.next.get(p) ?? []), q]);
  }

  nearestWay(from) {
    let best = null;
    for (const [a, b] of this.data.ways) {
      const [p, q] = [this.at.get(a), this.at.get(b)], long = far(p, q), u = Math.max(0, Math.min(1, ((from[0] - p[0]) * (q[0] - p[0]) + (from[1] - p[1]) * (q[1] - p[1])) / (long * long))), on = [p[0] + (q[0] - p[0]) * u, p[1] + (q[1] - p[1]) * u], off = far(on, from);
      if (!best || off < best.off) best = { off, on, ends: [a, b] };
    }
    return best;
  }

  route(from, to) {
    const near = this.nearestWay(from), end = this.nearestWay(to), cost = new Map(near.ends.map((k) => [k, far(near.on, this.at.get(k))])), was = new Map(), open = new Set(near.ends);
    while (open.size) {
      const k = [...open].reduce((a, b) => (cost.get(b) < cost.get(a) ? b : a));
      open.delete(k);
      for (const n of this.next.get(k) ?? []) {
        const c = cost.get(k) + far(this.at.get(k), this.at.get(n));
        if (!(c < (cost.get(n) ?? Infinity))) continue;
        cost.set(n, c);
        was.set(n, k);
        open.add(n);
      }
    }
    const isSame = near.ends.join() === end.ends.join(), lastOne = end.ends.reduce((a, b) => (cost.get(b) + far(this.at.get(b), end.on) < cost.get(a) + far(this.at.get(a), end.on) ? b : a)), path = [];
    for (let k = isSame ? null : lastOne; k; k = was.get(k)) path.unshift(this.at.get(k));
    return [from, near.on, ...path, end.on, to].filter((p, i, all) => !i || far(p, all[i - 1]) > 0.05).map((p) => [...p]);
  }

  along(from, to, metres) {
    const path = this.route(from, to);
    let left = Math.max(0, metres);
    for (let i = 1; i < path.length; i++) {
      const [a, b] = [path[i - 1], path[i]], long = far(a, b), yaw = Math.atan2(b[0] - a[0], b[1] - a[1]);
      if (left <= long || i === path.length - 1) return { at: a.map((v, k) => v + (b[k] - v) * Math.min(1, left / long)), yaw };
      left -= long;
    }
    return { at: [...to], yaw: null };
  }

  long(from, to) {
    return this.route(from, to).reduce((n, p, i, all) => n + (i ? far(p, all[i - 1]) : 0), 0);
  }

  spotBy(at, within = 1) {
    return this.data.spots.find((s) => far(s.at, at) < within)?.key ?? null;
  }

  nearest(at, fits = () => true) {
    return this.data.spots.filter(fits).sort((a, b) => far(a.at, at) - far(b.at, at))[0];
  }

  towards(at, yaw) {
    const around = (a) => Math.abs(Math.atan2(Math.sin(a), Math.cos(a))), all = this.data.spots.filter((s) => s.go && far(s.at, at) > 12).map((s) => ({ key: s.key, off: around(Math.atan2(s.at[0] - at[0], s.at[1] - at[1]) - yaw) })).sort((a, b) => a.off - b.off);
    return all[0]?.off < 0.6 ? all[0].key : null;
  }
}

const walksIn = (tool) => ['go', 'carry', 'back'].includes(tool), toolOf = (data, tool) => data.tools.find((t) => t.tool === tool), mayLie = (data, thing, spot) => !!data.tide[thing]?.lies.some(([s]) => s === spot), knowsWhere = 'told';

export function wrongWith(steps, ways, { at = 'seat', holds = null, told = false, since = 0 } = {}) {
  const { data, spots } = ways, n = steps?.length ?? 0;
  if (!Array.isArray(steps) || n < 2 || n > MostSteps) return 'no two to six steps';
  let here = at, pos = spots.get(at)?.at ?? spots.get('seat').at, knows = told, has = holds, long = since, asked = false;
  for (const [i, { tool, with: thing = '' }] of steps.entries()) {
    const t = toolOf(data, tool), spot = spots.get(thing);
    if (!t) return 'no such tool';
    if ((tool === 'tell') !== (i === n - 1) || (tool === 'back') !== (i === n - 2)) return 'not back and then tell at the end';
    if (!t.with && thing) return 'a word too many';
    if (tool === 'go' && !(thing === knowsWhere ? asked || knows : spot)) return thing === knowsWhere ? 'nobody asked yet' : 'no such spot';
    if (tool === 'look' && !(thing === here || (here === 'pier' && Distant.includes(thing)) || (spot?.who && here !== 'seat'))) return 'not to be seen from there';
    if (tool === 'fetch' && (!Object.hasOwn(data.things, thing) || !(here === knowsWhere || mayLie(data, thing, here)))) return 'no such thing there';
    if (tool === 'fetch' && has) return 'his hands are full';
    if (tool === 'carry' && !(spot?.who || thing === 'seat')) return 'nobody to carry it to';
    if (tool === 'carry' && !has) return 'nothing in his hands';
    if (tool === 'watch' && (!Object.hasOwn(data.watched, thing) || here !== 'pier')) return 'not to be watched from there';
    if (tool === 'ask' && !(spot?.who && here === thing)) return 'not beside them';
    if (tool === 'ask') asked = true;
    if (tool === 'fetch') has = thing;
    if (tool === 'carry') has = null;
    const to = walksIn(tool) ? (spot?.at ?? spots.get(tool === 'back' ? 'seat' : 'far').at) : pos;
    long += walksIn(tool) ? ways.long(pos, to) / data.pace : t.takes;
    if (walksIn(tool)) [here, pos] = [thing || 'seat', to];
  }
  return long > data.most ? 'longer than eight minutes' : '';
}

const step = (tool, thing = '') => ({ tool, with: thing }), home = () => [step('back'), step('tell')];
const within = ({ does, thing = '', to = '' }, { data, spots }) => ({ see: () => !!spots.get(thing)?.go || Distant.includes(thing), fetch: () => Object.hasOwn(data.things, thing), ask: () => !!spots.get(thing)?.who, watch: () => Object.hasOwn(data.watched, thing), carry: () => Object.hasOwn(data.things, thing) && !!spots.get(to)?.who }[does]?.() ?? false);
export const isGoal = (goal, ways) => !!goal && typeof goal === 'object' && within(goal, ways);

function placesFor(thing, ways, from, done = []) {
  const all = [...new Set(ways.data.tide[thing].lies.map(([s]) => s))].filter((s) => !done.includes(s));
  return all.sort((a, b) => ways.long(from, ways.at.get(a)) - ways.long(from, ways.at.get(b)));
}

export function planFor({ does, thing, to, halves = false }, ways, from = ways.at.get('seat')) {
  if (does === 'see') return [...(Distant.includes(thing) ? [step('go', 'pier'), step('look', thing)] : halves ? [step('go', 'nets'), step('look', 'nets')] : [step('go', thing), step('look', thing)]), ...home()];
  if (does === 'ask') return [...(halves ? [step('go', 'niloth'), step('look', thing)] : [step('go', thing), step('ask', thing)]), ...home()];
  if (does === 'watch') return [step('go', 'pier'), step('watch', thing), ...home()];
  const [first] = placesFor(thing, ways, from);
  return [step('go', first), step('fetch', thing), ...(does === 'carry' ? [step('carry', to)] : []), ...home()];
}

const isOver = (e, tool, thing) => e.steps.some((s) => s.tool === tool && (!thing || s.with === thing)), firstOf = (e) => e.goal.does === 'carry' && e.goal.to ? [step('carry', e.goal.to)] : [];

export function otherWay(e, ways, how) {
  const { does, thing } = e.goal, at = placeOf(e), failed = last(e.steps), been = e.steps.filter((s) => s.tool === 'fetch').map((s) => s.at);
  if (e.holds || e.halves || e.gives === 'once' || (e.gives === 'other' && e.changes > 0) || e.changes >= MostChanges) return home();
  if (does === 'ask' && failed.why === 'away') return isOver(e, 'ask', 'zer') ? home() : [step('go', 'zer'), step('ask', 'zer'), ...home()];
  if (!['fetch', 'carry'].includes(does)) return home();
  if (!isOver(e, 'ask') && how.isHere('kas') && thing !== 'coconut') return [step('go', 'kas'), step('ask', 'kas'), step('go', knowsWhere), step('fetch', thing), ...firstOf(e), ...home()];
  const [next] = failed.why === 'nothing' ? [] : placesFor(thing, ways, at, been);
  if (next) return [step('go', next), step('fetch', thing), ...firstOf(e), ...home()];
  return thing === 'coconut' || isOver(e, 'fetch', 'coconut') ? home() : [step('go', 'palms'), step('fetch', 'coconut'), ...home()];
}

export const placeOf = (e) => last(e.steps)?.to ?? e.start;

export function begun({ n, who, by, goal, steps, gives = 'time', halves = false, odd = false, minded = false, start }, now) {
  return { n, who, by, goal: { does: goal.does, thing: goal.thing ?? '', to: goal.to ?? '' }, gives, halves, odd, minded, start: start.map(round), begun: now, steps: [], left: steps.map(({ tool, with: thing = '' }) => ({ tool, with: thing })), holds: null, told: '', found: [], changes: 0, why: '', is: 'out', ended: 0 };
}

function targetOf(e, { tool, with: thing }, ways, how) {
  if (tool === 'back') return how.isThere() ? e.start : ways.at.get('seat');
  if (tool === 'go' && thing === knowsWhere) return e.told ? ways.at.get(e.told) : null;
  return walksIn(tool) ? ways.at.get(thing) : placeOf(e);
}

const wayHome = (e, from, ways) => (Math.max(ways.long(from, e.start), ways.long(from, ways.at.get('seat'))) / ways.data.pace) * 1000;

function starts(e, next, at, ways, how) {
  const from = placeOf(e), to = targetOf(e, next, ways, how), { most, pace } = ways.data, till = e.begun + most * 1000, takes = next.tool === 'wonders' ? Wonders : toolOf(ways.data, next.tool).takes, one = { tool: next.tool, with: next.with, from, to: (to ?? from).map(round), begun: at, done: at, at: '', why: '' };
  if (!to) return Object.assign(one, { why: 'told' });
  let long = (walksIn(next.tool) ? ways.long(from, to) / pace : takes) * 1000;
  const rest = till - at - wayHome(e, to, ways);
  if (next.tool === 'watch') long = Math.max(0, Math.min(long, rest));
  if (!['back', 'tell', 'watch'].includes(next.tool) && long > rest) return null;
  return Object.assign(one, { done: Math.round(at + long), at: next.tool === 'go' ? (next.with === knowsWhere ? e.told : next.with) : walksIn(next.tool) ? next.with : (last(e.steps)?.at ?? '') });
}

const finds = (e, what, thing, n = 1, spot = '') => e.found.push([what, thing, n, spot]);
const Doings = {
  go: (e, s) => void finds(e, 'went', s.at),
  look: (e, s, how) => void how.sees(s.with, s.done).forEach(([thing, n]) => finds(e, 'saw', thing, n, s.with)),
  fetch: (e, s, how, ways) => {
    const many = how.takes(s.with, s.at, e.halves ? 1 : ways.data.things[s.with].ties, s.done);
    if (!many) return 'none';
    e.holds = { thing: s.with, n: many };
    finds(e, 'took', s.with, many, s.at);
  },
  carry: (e, s, how) => {
    if (s.with !== 'seat' && !how.isHere(s.with)) return 'away';
    how.puts(s.with === 'seat' ? { spot: 'seat' } : { to: s.with }, s.done);
    finds(e, 'gave', s.with, e.holds.n, e.holds.thing);
    e.holds = null;
  },
  watch: (e, s, how) => {
    const at = how.cameIn(s.begun, s.done);
    if (!at) return 'nobody';
    s.done = at;
    finds(e, 'came', s.with);
  },
  ask: (e, s, how) => {
    if (!how.isHere(s.with)) return 'away';
    const { does, thing } = e.goal;
    if (does === 'ask') {
      const wants = how.wants(thing);
      return void (s.with !== thing ? finds(e, 'heard', thing, 1, s.with) : wants ? finds(e, 'wants', thing, 1, wants) : finds(e, 'wants', thing, 1, ''));
    }
    const spot = Object.hasOwn(how.things, thing) ? how.where(thing, s.done) : null;
    if (!spot) return 'nothing';
    e.told = spot;
    finds(e, 'knows', thing, 1, spot);
  },
};

function drops(e, s, how, ways) {
  if (!e.holds || e.holds.n < 2 || !walksIn(s.tool) || ways.long(s.from, s.to) < 6) return;
  const half = ways.long(s.from, s.to) * 0.55, { at } = ways.along(s.from, s.to, half), { key } = ways.nearest(at, (o) => o.go || o.who);
  how.loses(key, at.map(round), Math.round(s.begun + (half / ways.data.pace) * 1000));
  e.holds.n--;
  finds(e, 'lost', e.holds.thing, 1, key);
}

export function goesOn(e, now, ways, how) {
  const says = [];
  while (e.is === 'out') {
    const s = last(e.steps);
    if (s && !s.over) {
      if (s.tool === 'watch' && now < s.done) {
        const came = how.cameIn(s.begun, now);
        if (!came) break;
      } else if (now < s.done) break;
      s.over = true;
      drops(e, s, how, ways);
      const why = s.why || Doings[s.tool]?.(e, s, how, ways) || '';
      if (why) {
        s.why = why;
        const left = otherWay(e, ways, how);
        e.changes++;
        e.left = left[0].tool === 'back' ? left : [step('wonders'), ...left];
        says.push('failed');
      } else if (s.tool === 'look' && e.minded && !e.changes && !e.holds && e.found.some(([what, thing, , at]) => what === 'saw' && at === s.with && Object.hasOwn(ways.data.things, thing))) {
        e.changes++;
        e.left.unshift(step('wonders'));
        says.push('new');
      }
    }
    const next = e.left.shift();
    if (!next || next.tool === 'tell') {
      Object.assign(e, { is: 'back', ended: last(e.steps)?.done ?? now, left: [] });
      says.push('back');
      break;
    }
    const at = s ? s.done : e.begun + Sets * 1000, one = starts(e, next, at, ways, how);
    if (one) e.steps.push(one);
    else Object.assign(e, { why: 'late', left: home() });
    says.push('step');
  }
  return says;
}

export function callsBack(e, now, ways) {
  const s = last(e.steps);
  if (e.is !== 'out' || e.why === 'called' || s?.tool === 'back') return false;
  if (s && !s.over) Object.assign(s, { to: whereIs(e, now, ways).at.map(round), done: now, over: true, why: 'called' });
  if (!s) e.begun = now - Sets * 1000;
  Object.assign(e, { left: home(), why: 'called' });
  return true;
}

export function changes(e, steps, gives) {
  const s = last(e.steps);
  if (e.is !== 'out' || s?.tool !== 'wonders' || s.over) return false;
  Object.assign(e, { left: steps.map(({ tool, with: thing = '' }) => ({ tool, with: thing })), ...(Gives.includes(gives) ? { gives } : {}) });
  return true;
}

const Hands = { look: 'shading the eyes, standing', watch: 'shading the eyes, standing', fetch: 'hauling', ask: 'talking, standing', wonders: 'chin in hand, standing', wait: 'hands on the hips, standing' };
export function whereIs(e, now, ways) {
  const s = last(e.steps), faces = (key) => ways.spots.get(key)?.yaw ?? null;
  if (!s) return { at: [...e.start], yaw: null, walks: false, does: null, tool: 'sets out', with: '', nth: 0, for: 0 };
  const gone = Math.max(0, Math.min(now, s.done) - s.begun) / 1000, base = { tool: s.tool, with: s.with, nth: e.steps.length, for: gone, does: Hands[s.tool] ?? null };
  if (walksIn(s.tool) && now < s.done) return { ...base, ...ways.along(s.from, s.to, gone * ways.data.pace), walks: true };
  return { ...base, at: [...s.to], yaw: faces(s.at) ?? faces(s.with), walks: false };
}

export function taleOf(e) {
  return { n: e.n, goal: { ...e.goal }, halves: e.halves, odd: e.odd, why: e.why, has: e.holds ? [e.holds.thing, e.holds.n] : null, found: e.found.slice(-16), failed: e.steps.filter((s) => Failed.includes(s.why)).map((s) => [s.tool, s.with, s.why, s.at]).slice(-6), long: Math.max(1, Math.round((e.ended - e.begun) / 60e3)), ended: e.ended };
}

const isPlain = (v) => v !== null && typeof v === 'object' && !Array.isArray(v), word = (v) => typeof v === 'string' && /^[a-z]{0,15}$/.test(v), when = (v) => Number.isSafeInteger(v) && v >= 0, spot = (v) => Array.isArray(v) && v.length === 2 && v.every((n) => Number.isFinite(n) && Math.abs(n) < 1e5), count = (v) => Number.isInteger(v) && v > 0 && v < 100, yes = (v) => v === true;
const goalIn = (v) => (isPlain(v) && Does.includes(v.does) && word(v.thing) && word(v.to ?? '') ? { does: v.does, thing: v.thing, to: v.to ?? '' } : null), foundIn = (v) => (Array.isArray(v) ? v.filter((f) => Array.isArray(f) && f.length === 4 && Found.includes(f[0]) && word(f[1]) && count(f[2]) && word(f[3])).slice(-16) : []);
const isStep = (s) => isPlain(s) && word(s.tool) && word(s.with) && spot(s.from) && spot(s.to) && when(s.begun) && when(s.done) && s.done >= s.begun && word(s.at) && word(s.why), isLeft = (s) => isPlain(s) && word(s.tool) && word(s.with);

export function errandOf(v) {
  const goal = goalIn(v?.goal);
  if (!goal || !Number.isSafeInteger(v.n) || v.n < 1 || !word(v.who) || !/^[0-9a-f]{0,20}$/.test(v.by) || !spot(v.start) || !when(v.begun) || !Array.isArray(v.steps) || v.steps.length > 40 || !v.steps.every(isStep) || !Array.isArray(v.left) || v.left.length > 9 || !v.left.every(isLeft) || v.is !== 'out') return null;
  const holds = isPlain(v.holds) && word(v.holds.thing) && count(v.holds.n) ? { thing: v.holds.thing, n: v.holds.n } : null;
  return { n: v.n, who: v.who, by: v.by, goal, gives: Gives.includes(v.gives) ? v.gives : 'time', halves: yes(v.halves), odd: yes(v.odd), minded: yes(v.minded), start: v.start, begun: v.begun, steps: v.steps.map(({ tool, with: thing, from, to, begun, done, at, why, over }) => ({ tool, with: thing, from, to, begun, done, at, why, ...(over ? { over: true } : {}) })), left: v.left.map(({ tool, with: thing }) => ({ tool, with: thing })), holds, told: word(v.told) ? v.told : '', found: foundIn(v.found), changes: count(v.changes) ? v.changes : 0, why: Whys.includes(v.why) ? v.why : '', is: 'out', ended: 0 };
}

export function taleIn(v) {
  const goal = goalIn(v?.goal);
  if (!goal || !Number.isSafeInteger(v.n) || v.n < 1 || !when(v.ended)) return null;
  return { n: v.n, goal, halves: yes(v.halves), odd: yes(v.odd), why: Whys.includes(v.why) ? v.why : '', has: Array.isArray(v.has) && word(v.has[0]) && count(v.has[1]) ? [v.has[0], v.has[1]] : null, found: foundIn(v.found), failed: Array.isArray(v.failed) ? v.failed.filter((f) => Array.isArray(f) && f.length === 4 && f.every(word) && Failed.includes(f[2])).slice(-6) : [], long: count(v.long) ? v.long : 1, ended: v.ended };
}
