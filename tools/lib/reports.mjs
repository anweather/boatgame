// Reads what the built game writes in a two-player check (its report lines and log lines) and makes the lines tools/make/net.mjs prints.
import { exceptions } from '../check/guards/errors.mjs';

export const failing = (line) => /\bFAIL\b/.test(line);

export const linesOf = (text) => (text ?? '').split(/\r?\n/).filter((l, i, a) => l.length > 0 || i < a.length - 1);

const f = (x, n) => x.toFixed(n);
const signed = (x, n) => (x >= 0 ? '+' : '') + x.toFixed(n);
const pyFloat = (x) => (Number.isInteger(x) ? x.toFixed(1) : String(x));
const pyList = (a) => '[' + a.join(', ') + ']';
const max = (a) => a.reduce((m, x) => Math.max(m, x), -Infinity);
const near = (rows, clock) => rows.reduce((best, r) => (Math.abs(r.clock - clock) < Math.abs(best.clock - clock) ? r : best));

export function raftRows(text) {
  const out = [];
  for (const line of linesOf(text)) {
    const m = /clock=([\d.]+)/.exec(line);
    const raft = /Log raft at \(([-\d.]+),([-\d.]+),([-\d.]+)\) water=([-\d.]+) heading=(\d+) rudder=(-?\d+)/.exec(line);
    const voice = /voice (.*?) others=(\d+) placed=(\d+) heard=([\d.]+)/.exec(line);
    const jumps = /jumps=(-?\d+)/.exec(line);
    if (m && raft) out.push({ clock: parseFloat(m[1]), raft: raft.slice(1).map(Number), players: (line.match(/player \d+/g) ?? []).length, voice: voice ? voice.slice(1) : null, jumps: jumps ? Number(jumps[1]) : NaN, real: Number(/^t=([\d.]+)/.exec(line)?.[1] ?? NaN), times: Number(/ times=([\d.]+)/.exec(line)?.[1] ?? 1) });
  }
  return out;
}

function lerpAt(rows, clock, pick) {
  for (let i = 0; i + 1 < rows.length; i++) {
    const a = rows[i], b = rows[i + 1];
    if (a.clock <= clock && clock <= b.clock && b.clock > a.clock) return pick(a, b, (clock - a.clock) / (b.clock - a.clock));
  }
  return null;
}

export function pennantRows(text) {
  const out = [];
  for (const line of linesOf(text)) {
    const m = /clock=([\d.]+)/.exec(line);
    if (!m) continue;
    const boats = {};
    for (const p of line.matchAll(/\| ([^|]+?) at \([^)]*\) [^|]*?pennant=(-?[\d.]+)\/(-?[\d.]+)( stowed)?/g)) if (!p[4]) {
      const heading = /heading=(-?[\d.]+)/.exec(p[0]), roll = /roll=(-?[\d.]+)/.exec(p[0]);
      boats[p[1]] = { yaw: parseFloat(p[2]), droop: parseFloat(p[3]), heading: heading ? parseFloat(heading[1]) : NaN, roll: roll ? parseFloat(roll[1]) : 0 };
    }
    const w = /wind toward (-?[\d.]+) at ([\d.]+)/.exec(line);
    const who = /^t=[\d.]+ (\w+) /.exec(line);
    const me = /\| player \d+ \(me\) at \(([-\d.]+),[-\d.]+,([-\d.]+)\)/.exec(line);
    if (Object.keys(boats).length) out.push({ clock: parseFloat(m[1]), boats, wind: w ? parseFloat(w[2]) : NaN, windWay: w ? parseFloat(w[1]) : NaN, who: who ? who[1] : '', me: me ? [Number(me[1]), Number(me[2])] : null });
  }
  return out;
}

const pointing = ({ yaw, droop }) => {
  const y = (yaw * Math.PI) / 180, d = (droop * Math.PI) / 180;
  return [Math.sin(y) * Math.cos(d), -Math.sin(d), Math.cos(y) * Math.cos(d)];
};

export const pennantApart = (a, b) => {
  const u = pointing(a), v = pointing(b);
  const dot = Math.max(-1, Math.min(1, u[0] * v[0] + u[1] * v[1] + u[2] * v[2]));
  return (Math.acos(dot) * 180) / Math.PI;
};

export const PennantSwings = 10, PennantSwingsShare = 0.1;

export function pennantFrom(was, then, t, mine) {
  const turn = ((then.yaw - was.yaw + 540) % 360) - 180, at = (u) => ({ yaw: was.yaw + turn * u, droop: was.droop + (then.droop - was.droop) * u });
  if (pennantApart(was, then) <= PennantSwings) return pennantApart(at(t), mine);
  return Math.min(...Array.from({ length: 21 }, (_, k) => pennantApart(at(k / 20), mine)));
}

export const PennantTumbleTurn = 45, PennantTumbleRoll = 60, PennantRowSwing = 30, PennantSameWind = 5, PennantOtherWind = 20, PennantWindUnshared = 10;

const wayApart = (a, b) => Math.abs(((b - a + 540) % 360) - 180);

const overWorld = (p) => ({ yaw: p.yaw + (Number.isFinite(p.heading) ? p.heading : 0), droop: p.droop });

export const tumbling = (a, b) => Math.abs(a.roll) > PennantTumbleRoll || Math.abs(b.roll) > PennantTumbleRoll || Math.abs(((b.heading - a.heading + 540) % 360) - 180) > PennantTumbleTurn;

export const PennantSettles = 2, PennantJoins = 1, PennantSameWindWithin = 250, PennantWindSettles = 5, PennantClockRestarts = 10;

export const windChanges = (rows) => rows.filter((r, i) => i > 0 && (Math.abs(((r.windWay - rows[i - 1].windWay + 540) % 360) - 180) > 5)).map((r) => r.clock);

export function pennant(hostText, clientText, since = 8, calmBelow = 0.5) {
  const host = pennantRows(hostText), client = pennantRows(clientText);
  if (!host.length || !client.length) return { ok: false, n: 0, worst: NaN, lines: ['pennant: no pennant in the reports'] };
  const kinds = { breeze: { n: 0, worst: 0, sum: 0 }, calm: { n: 0, worst: 0, sum: 0 } };
  const rafts = [raftRows(hostText), raftRows(clientText)];
  const jumps = rafts.flatMap((rows) => rows.filter((r, i) => i > 0 && jumped(rows[i - 1], r)).map((r) => r.clock));
  const leaps = [...boatLeaps(twinRows(hostText)), ...boatLeaps(twinRows(clientText))];
  const turned = [...windChanges(host), ...windChanges(client)];
  let settling = 0, joining = 0, apart = 0, swinging = 0, alone = 0, tumbles = 0, unshared = 0, rowSwings = 0, swung = 0;
  const restart = client.reduce((at, c, i) => (i > 0 && c.clock < client[i - 1].clock - PennantClockRestarts ? i : at), 0);
  const joined = client.find((c, i) => i >= restart && c.who === 'client' && c.clock > 0)?.clock ?? -Infinity;
  for (const [i, c] of client.entries()) {
    if (i < restart || c.who === 'alone') { alone++; continue; }
    if (c.clock < since) continue;
    if (jumps.some((j) => c.clock >= j - 1 && c.clock <= j + PennantSettles)) { settling++; continue; }
    if (turned.some((t) => c.clock >= t && c.clock <= t + PennantWindSettles)) { swinging++; continue; }
    const h = lerpAt(host, c.clock, (a, b, t) => ({ a, b, t }));
    if (!h) continue;
    const hostMe = h.a.me ?? h.b.me;
    if (c.me && hostMe && Math.hypot(c.me[0] - hostMe[0], c.me[1] - hostMe[1]) > PennantSameWindWithin) { apart++; continue; }
    if (wayApart(h.a.windWay, h.b.windWay) > PennantSameWind) { swinging++; continue; }
    if (wayApart(c.windWay, h.a.windWay) > PennantOtherWind) { unshared++; continue; }
    const kind = kinds[h.a.wind < calmBelow ? 'calm' : 'breeze'];
    for (const [name, mine] of Object.entries(c.boats)) {
      const wasRow = h.a.boats[name], thenRow = h.b.boats[name];
      if (!wasRow || !thenRow) continue;
      const was = overWorld(wasRow), then = overWorld(thenRow);
      if (leaps.some((j) => j.name === name && c.clock >= j.clock - 1 && c.clock <= j.clock + PennantSettles)) { settling++; continue; }
      if (c.clock < joined + PennantJoins) { joining++; continue; }
      if (tumbling(wasRow, thenRow)) { tumbles++; continue; }
      if (pennantApart(was, then) > PennantRowSwing) { rowSwings++; continue; }
      const d = pennantFrom(was, then, h.t, overWorld(mine));
      if (pennantApart(was, then) > PennantSwings) swung++;
      kind.n++;
      kind.sum += d;
      kind.worst = Math.max(kind.worst, d);
    }
  }
  const n = kinds.breeze.n + kinds.calm.n, worst = Math.max(kinds.breeze.worst, kinds.calm.worst);
  const said = (k, name) => `${name} ${k.n} moments, at most ${f(k.worst, 1)} degrees apart (mean ${f(k.n ? k.sum / k.n : 0, 1)})`;
  const tooMany = swung > Math.max(1, PennantSwingsShare * n);
  return { ok: n > 0 && worst <= 10 && !tooMany && unshared <= PennantWindUnshared, n, worst, kinds, swung, lines: [`pennant: every boat's pennant on the joiner's screen against the host's: ${said(kinds.breeze, 'in a breeze')}; ${said(kinds.calm, 'in a calm')}${settling ? `; ${settling} within ${PennantSettles} s of a jump of the raft left out` : ''}${joining ? `; ${joining} in the joiner's first ${PennantJoins} s in the session left out` : ''}${alone ? `; ${alone} with the joiner out of the session left out` : ''}${swinging ? `; ${swinging} within ${PennantWindSettles} s of the wind turning left out` : ''}${unshared ? `; ${unshared} with the joiner not yet in the host's wind (over ${PennantOtherWind} degrees off it) left out` : ''}${rowSwings ? `; ${rowSwings} with the host's own pennant swinging over ${PennantRowSwing} degrees between its rows left out` : ''}${tumbles ? `; ${tumbles} while a boat tumbles or spins left out (turning over ${PennantTumbleTurn} degrees between the host's rows or rolled past ${PennantTumbleRoll})` : ''}${apart ? `; ${apart} with the players over ${PennantSameWindWithin} m apart left out (each feels the wind at its own place)` : ''}${swung ? `; ${swung} where the host's own pennant turned over ${PennantSwings} degrees between two of its rows held to what lies between them${tooMany ? ` (FAIL, more than one in ${1 / PennantSwingsShare})` : ''}` : ''}${n === 0 && apart > 0 ? ` (FAIL, no moment to compare: the players were over ${PennantSameWindWithin} m apart at every moment the rest left; the run must bring them within reach)` : n > 0 && worst <= 10 ? '' : ' (FAIL, the limit 10)'}${unshared > PennantWindUnshared ? ` (FAIL, the joiner not in the host's wind at ${unshared} moments, over ${PennantWindUnshared})` : ''}`] };
}

export function lastBlade(text) {
  let last = null;
  for (const line of linesOf(text)) {
    const b = /Log raft at .*? rudder=(-?\d+) roll=[-\d.]+ blade=(-?[\d.]+)/.exec(line);
    if (b) last = { rudder: parseInt(b[1], 10), blade: parseFloat(b[2]) };
  }
  return last;
}

export const JumpSpeed = 25, JumpSettles = 2, StallSeconds = 1.5, StallSettles = 1;

function boatLeaps(rows) {
  const out = [];
  for (let i = 1; i < rows.length; i++)
    for (const [name, b] of Object.entries(rows[i].boats)) {
      const a = rows[i - 1].boats[name];
      if (a && flatApart(a.at, b.at) / Math.max(rows[i].clock - rows[i - 1].clock, 1e-3) > JumpSpeed) out.push({ name, clock: rows[i].clock });
    }
  return out;
}

function jumped(a, b) {
  if (!a || b.clock <= a.clock) return false;
  if (Number.isFinite(a.jumps) && Number.isFinite(b.jumps) && a.jumps !== b.jumps) return true;
  return Math.hypot(b.raft[0] - a.raft[0], b.raft[2] - a.raft[2]) / (b.clock - a.clock) > JumpSpeed;
}

export const WorldLeap = 1;

const leapsBetween = (a, b) => Math.abs((b.world - b.clock) - (a.world - a.clock)) > WorldLeap;

function worldLeapsAt(rows, clock) {
  for (let i = 0; i + 1 < rows.length; i++)
    if (rows[i].clock <= clock && clock <= rows[i + 1].clock) return leapsBetween(rows[i], rows[i + 1]);
  return false;
}

function jumpsAt(rows, clock) {
  for (let i = 0; i + 1 < rows.length; i++)
    if (rows[i].clock <= clock && clock <= rows[i + 1].clock) return jumped(rows[i], rows[i + 1]);
  return false;
}

export const Agree = { metres: 2, degrees: 10, rudder: 10, hours: 0.05, lag: 0.25, steady: 1.5, overturning: 45 };

function boatAt(rows, name, clock) {
  for (let i = 0; i + 1 < rows.length; i++) {
    const a = rows[i], b = rows[i + 1], ba = a.boats[name], bb = b.boats[name];
    if (ba && bb && a.clock <= clock && clock <= b.clock && b.clock > a.clock) {
      const t = (clock - a.clock) / (b.clock - a.clock);
      return { at: ba.at.map((x, k) => x + (bb.at[k] - x) * t), heading: ba.heading + turnOf(ba.heading, bb.heading) * t, rolled: Math.abs(turnOf(ba.roll, bb.roll)) };
    }
  }
  return null;
}

export function boatBeside(host, name, clock, mine, limits = Agree) {
  const lag = limits.lag ?? Agree.lag, over = limits.overturning ?? Agree.overturning;
  let apart = Infinity, heading = Infinity, overturning = false;
  for (let k = -10; k <= 10; k++) {
    const h = boatAt(host, name, clock + (lag * k) / 10);
    if (!h) continue;
    apart = Math.min(apart, flatApart(h.at, mine.at));
    if (h.rolled > over) overturning = true;
    heading = Math.min(heading, Math.abs(turnOf(h.heading, mine.heading)));
  }
  return { apart, heading: overturning ? 0 : heading, overturning };
}

function playerAt(rows, id, clock) {
  for (let i = 0; i + 1 < rows.length; i++) {
    const a = rows[i], b = rows[i + 1], pa = a.players[id], pb = b.players[id];
    if (pa && pb && a.clock <= clock && clock <= b.clock && b.clock > a.clock) {
      const t = (clock - a.clock) / (b.clock - a.clock);
      return pa.map((x, k) => x + (pb[k] - x) * t);
    }
  }
  return null;
}

function velocity(a, b, id) {
  const pa = a?.players[id], pb = b?.players[id];
  if (!pa || !pb || b.clock <= a.clock) return null;
  return [(pb[0] - pa[0]) / (b.clock - a.clock), (pb[2] - pa[2]) / (b.clock - a.clock)];
}

export function steadyAt(host, i, id, change = Agree.steady) {
  const v = velocity(host[i], host[i + 1], id), before = velocity(host[i - 1], host[i], id), after = velocity(host[i + 1], host[i + 2], id);
  if (!v || !before || !after) return false;
  return Math.hypot(v[0] - before[0], v[1] - before[1]) <= change && Math.hypot(v[0] - after[0], v[1] - after[1]) <= change;
}

export function twinRows(text) {
  const out = [];
  for (const line of linesOf(text)) {
    const m = /clock=([\d.]+)/.exec(line);
    if (!m) continue;
    const hour = /hour=([\d.]+)/.exec(line);
    const world = /world=([\d.]+)/.exec(line);
    const own = /^t=([\d.]+)/.exec(line);
    const took = / took=([\d.]+)/.exec(line);
    const boats = {}, players = {};
    for (const b of line.matchAll(/\| ([^|]+?) at \(([-\d.]+),([-\d.]+),([-\d.]+)\) water=[-\d.]+ heading=(\d+) rudder=(-?\d+)(?: roll=(-?[\d.]+))?/g)) boats[b[1]] = { at: [Number(b[2]), Number(b[3]), Number(b[4])], heading: Number(b[5]), rudder: Number(b[6]), roll: b[7] === undefined ? 0 : Number(b[7]) };
    for (const p of line.matchAll(/\| player (\d+)(?: \(me\))? at \(([-\d.]+),([-\d.]+),([-\d.]+)\)/g)) players[p[1]] = [Number(p[2]), Number(p[3]), Number(p[4])];
    out.push({ clock: parseFloat(m[1]), world: world ? parseFloat(world[1]) : NaN, own: own ? parseFloat(own[1]) : NaN, took: took ? parseFloat(took[1]) : NaN, hour: hour ? parseFloat(hour[1]) : NaN, boats, players });
  }
  return out;
}

const turnOf = (a, b) => ((b - a + 540) % 360) - 180;
const flatApart = (a, b) => Math.hypot(a[0] - b[0], a[2] - b[2]);

export function offPath(p, a, b) {
  const dx = b[0] - a[0], dz = b[2] - a[2], l = dx * dx + dz * dz;
  const t = l > 0 ? Math.max(0, Math.min(1, ((p[0] - a[0]) * dx + (p[2] - a[2]) * dz) / l)) : 0;
  return Math.hypot(p[0] - (a[0] + dx * t), p[2] - (a[2] + dz * t));
}

export function lastRowNotInTime(rows) {
  const k = rows.findIndex((r, i) => r.clock > 0 && i + 1 < rows.length && rows[i + 1].clock - r.clock - (rows[i + 1].own - r.own) > ClockOffReal);
  return k >= 0 && rows[k].clock < PennantJoins ? k : -1;
}

export function agree(hostText, clientText, limits = Agree) {
  const host = twinRows(hostText), client = twinRows(clientText);
  const rafts = [raftRows(hostText), raftRows(clientText)];
  const worst = { boat: { v: 0 }, heading: { v: 0 }, rudder: { v: 0 }, player: { v: 0 }, hour: { v: 0 } };
  const note = (k, v, what, clock, took) => { if (v > worst[k].v) worst[k] = { v, what, clock, took }; };
  let n = 0;
  const shared = { boats: 0, players: 0, steady: 0 };
  const leapt = (rows, k, pick) => [k - 1, k + 1].some((j) => {
    const o = rows[j], a = o && pick(o), b = pick(rows[k]);
    return a && b && flatApart(a, b) / Math.max(Math.abs(o.clock - rows[k].clock), 1e-3) > JumpSpeed;
  });
  const arrived = {};
  for (const r of host) for (const id of Object.keys(r.players)) arrived[id] ??= r.clock;
  const jumps = {};
  for (const rows of [host, client]) for (let i = 1; i < rows.length; i++) for (const [id, p] of Object.entries(rows[i].players)) {
    const o = rows[i - 1].players[id];
    if (o && flatApart(o, p) / Math.max(rows[i].clock - rows[i - 1].clock, 1e-3) > JumpSpeed) (jumps[id] ??= []).push(rows[i].clock);
  }
  const landing = (id, clock) => (jumps[id] ?? []).some((t) => Math.abs(t - clock) < JumpSettles);
  const notInTime = lastRowNotInTime(client);
  let untimed = 0, held = 0, holding = false, resumed = -Infinity, stalled = 0, stallEnded = -Infinity, worldLeaps = 0;
  for (const [k, c] of client.entries()) {
    if (c.clock <= 0) continue;
    if (k > 0 && client[k - 1].own === c.own && client[k - 1].clock === c.clock) continue;
    if (k > 0 && client[k - 1].clock >= c.clock) { held++; holding = true; continue; }
    if (holding) { holding = false; resumed = c.clock; }
    if (c.clock < resumed + JumpSettles) { held++; continue; }
    if (k > 0 && c.own - client[k - 1].own > StallSeconds) stallEnded = c.clock;
    if (c.clock < stallEnded + StallSettles) { stalled++; continue; }
    if (k <= notInTime) { untimed++; continue; }
    const h = lerpAt(host, c.clock, (a, b, t) => ({ a, b, t }));
    if (!h) continue;
    if (worldLeapsAt(host, c.clock) || (k > 0 && leapsBetween(client[k - 1], c)) || (k + 1 < client.length && leapsBetween(c, client[k + 1]))) { worldLeaps++; continue; }
    if (jumpsAt(rafts[0], c.clock) || rafts[1].some((r, i) => i > 0 && Math.abs(r.clock - c.clock) < 1.5 && jumped(rafts[1][i - 1], r))) continue;
    n++;
    for (const [name, mine] of Object.entries(c.boats)) {
      const was = h.a.boats[name], then = h.b.boats[name];
      if (!was || !then) continue;
      if (flatApart(was.at, then.at) / Math.max(h.b.clock - h.a.clock, 1e-3) > JumpSpeed || leapt(client, k, (r) => r.boats[name]?.at)) continue;
      const beside = boatBeside(host, name, c.clock, mine, limits);
      if (!Number.isFinite(beside.apart)) continue;
      shared.boats++;
      note('boat', beside.apart, name, c.clock, c.took);
      note('heading', beside.heading, name, c.clock);
      note('rudder', Math.max(0, Math.min(was.rudder, then.rudder) - mine.rudder, mine.rudder - Math.max(was.rudder, then.rudder)), name, c.clock);
    }
    for (const [id, mine] of Object.entries(c.players)) {
      const was = h.a.players[id], then = h.b.players[id];
      if (!was || !then || h.a.clock <= arrived[id] || landing(id, c.clock)) continue;
      if (flatApart(was, then) / Math.max(h.b.clock - h.a.clock, 1e-3) > JumpSpeed || leapt(client, k, (r) => r.players[id])) continue;
      shared.players++;
      const i = host.indexOf(h.a);
      if (steadyAt(host, i, id, limits.steady ?? Agree.steady)) {
        shared.steady++;
        const lag = limits.lag ?? Agree.lag;
        const early = playerAt(host, id, c.clock - lag) ?? was, late = playerAt(host, id, c.clock + lag) ?? then;
        note('player', offPath(mine, early, late), `player ${id}`, c.clock);
      } else note('player', offPath(mine, was, then), `player ${id}`, c.clock);
    }
    if (!Number.isNaN(c.hour) && !Number.isNaN(h.a.hour)) note('hour', Math.min(Math.abs(turnOf(h.a.hour * 15, c.hour * 15)), Math.abs(turnOf(h.b.hour * 15, c.hour * 15)), Math.abs(turnOf(h.a.hour * 15, c.hour * 15)) + Math.abs(turnOf(c.hour * 15, h.b.hour * 15)) - Math.abs(turnOf(h.a.hour * 15, h.b.hour * 15)) < 1e-3 ? 0 : Infinity) / 15, 'the hour', c.clock);
  }
  const over = [
    ['boat', limits.metres, 'm'], ['heading', limits.degrees, 'degrees'], ['rudder', limits.rudder, 'degrees'], ['player', limits.metres, 'm'], ['hour', limits.hours, 'h'],
  ].filter(([k, lim]) => worst[k].v > lim);
  const say = (k, unit, d) => `${f(worst[k].v, d)} ${unit}${worst[k].what ? ` (${worst[k].what} at ${f(worst[k].clock, 1)} s${Number.isFinite(worst[k].took) ? `, in a frame of the joiner's that took ${f(worst[k].took, 2)} s` : ''})` : ''}`;
  const none = [shared.boats ? null : 'no boat', shared.players ? null : 'no player'].filter(Boolean);
  const ok = n > 0 && over.length === 0 && none.length === 0;
  return {
    ok, n, worst, shared,
    lines: [`the two copies at ${n} moments, ${shared.boats} boat and ${shared.players} player comparisons (the boats, and ${shared.steady} of the players moving steadily, held within ${limits.lag ?? Agree.lag} s of the host's way): boats at most ${say('boat', 'm', 2)}, headings ${say('heading', 'degrees', 1)}, rudders ${say('rudder', 'degrees', 0)}, players ${say('player', 'm', 2)}, the hour ${say('hour', 'h', 3)}; ${ok ? 'agree' : n === 0 ? 'NOT compared: no moment in both' : none.length ? `NOT compared: ${none.join(' and ')} in both copies` : `NOT agreeing: ${over.map(([k, lim, unit]) => `${k} over ${lim} ${unit}`).join(', ')}`} (limits ${limits.metres} m, ${limits.degrees} and ${limits.rudder} degrees, ${limits.hours} h)${held ? `; ${held} report(s) of the joiner's with its shared clock held, or in the 2 s after it ran on, left out` : ''}${stalled ? `; ${stalled} report(s) of the joiner's within ${StallSettles} s after its own game stopped over ${StallSeconds} s, left out` : ''}; ${untimed} from before the joiner's clock was set to the host's left out${worldLeaps ? `; ${worldLeaps} report(s) across a leap of the world's clock left out` : ''}`],
  };
}

export function raftTicks(text) {
  const out = [];
  for (const line of linesOf(text)) {
    const m = /^RAFT real=([\d.]+) .*?took=([\d.]+) .*?clock=([\d.]+) .*? at \(([-\d.]+),([-\d.]+),([-\d.]+)\) .*?was=\(([-\d.]+),([-\d.]+),([-\d.]+)\)/.exec(line);
    if (!m) continue;
    const n = m.slice(1).map(Number);
    out.push({ real: n[0], took: n[1], clock: n[2], at: n.slice(3, 6), was: n.slice(6, 9) });
  }
  return out;
}

export function raftDrawn(hostText, clientText, limit = Agree.metres) {
  const client = raftTicks(clientText);
  const host = raftTicks(hostText).filter((r, i, a) => i === 0 || r.clock > a[i - 1].clock).map((r) => ({ clock: r.clock, boats: { raft: { at: r.at, heading: 0, roll: 0 } } }));
  const most = { at: { apart: 0 }, was: { apart: 0 } };
  let from = 0, n = 0, over = 0;
  for (const [k, c] of client.entries()) {
    if (c.clock <= 0 || !host.length || c.clock - Agree.lag < host[0].clock || c.clock + Agree.lag > host.at(-1).clock) continue;
    if (k > 0 && c.clock < client[k - 1].clock) from = 0;
    while (from + 1 < host.length && host[from + 1].clock < c.clock - 1) from++;
    let to = from;
    while (to < host.length && host[to].clock < c.clock + 1) to++;
    const near = host.slice(from, to + 1);
    const apart = Object.fromEntries(['at', 'was'].map((w) => [w, boatBeside(near, 'raft', c.clock, { at: c[w], heading: 0 }).apart]));
    if (!Number.isFinite(apart.at)) continue;
    n++;
    for (const w of ['at', 'was']) if (apart[w] > most[w].apart) most[w] = { apart: apart[w], clock: c.clock, took: c.took };
    if (apart.at > limit && k > 0) over += Math.min(c.took, 0.1);
  }
  if (!n) return "the raft frame by frame: no moment in both copies' raft logs";
  const say = (w) => `${f(most[w].apart, 2)} m apart${most[w].apart > 0 ? ` (at ${f(most[w].clock, 1)} s, in a frame that took ${f(most[w].took, 2)} s)` : ''}`;
  return `the raft frame by frame, ${n} frames of the joiner's: as drawn at most ${say('at')}, over ${limit} m for ${f(over, 2)} s in all; as she stood in each frame before it moved her, where a report read her until #1772, at most ${say('was')}`;
}

export const RaftJoins = 2, ClockOffReal = 2;

export function catchingUp(rows) {
  const out = new Set();
  let until = -Infinity;
  for (let k = 1; k < rows.length; k++) {
    const a = rows[k - 1], b = rows[k];
    const off = Math.abs((b.clock - a.clock) - (b.real - a.real) * (Number.isFinite(b.times) ? b.times : 1));
    if (Number.isFinite(off) && off > ClockOffReal) {
      out.add(k - 1);
      out.add(k);
      until = b.clock + RaftJoins;
    } else if (b.clock < until) out.add(k);
  }
  return out;
}

export function compare(hostText, clientText) {
  const host = raftRows(hostText), client = raftRows(clientText);
  if (!host.length || !client.length) return { ok: false, lines: [`no report from ${host.length ? 'the joiner' : 'the host'}`] };
  const lines = [];
  let worst = 0, floats = 0, n = 0, jumps = 0, joining = 0;
  const catching = catchingUp(client);
  for (const [k, c] of client.entries()) {
    const h = lerpAt(host, c.clock, (a, b, t) => a.raft.map((x, i) => x + (b.raft[i] - x) * t));
    if (h === null || c.players < 2) continue;
    if (catching.has(k)) { joining++; continue; }
    if (jumpsAt(host, c.clock) || jumped(client[k - 1], c)) { jumps++; continue; }
    n++;
    worst = Math.max(worst, Math.hypot(c.raft[0] - h[0], c.raft[2] - h[2]));
    floats = Math.max(floats, Math.abs((c.raft[1] - c.raft[3]) - (h[1] - h[3])));
  }
  lines.push(`${n} moments compared: the raft at most ${f(worst, 2)} m apart, its height over its own water at most ${f(floats, 2)} m apart${jumps ? `; ${jumps} across a jump of the raft left out` : ''}${joining ? `; ${joining} with the joiner's clock catching up to the host's, or within ${RaftJoins} s after, left out` : ''}`);
  lines.push(`host sees ${host.at(-1).players} players, client sees ${client.at(-1).players}`);
  lines.push(`the host's rudder with the joiner at the tiller: ${Math.trunc(host.at(-1).raft[5])} degrees (35 is hard over)`);
  const hb = lastBlade(hostText), cb = lastBlade(clientText);
  if (hb && cb) lines.push(`the raft's blade as drawn (+ trailing edge to starboard): the host's ${f(hb.blade, 1)} deg at rudder ${hb.rudder}, the joiner's copy ${f(cb.blade, 1)} deg at rudder ${cb.rudder} (B36)`);
  const cv = client.at(-1).voice;
  if (cv) {
    const heard = max(client.filter((r) => r.voice).map((r) => parseFloat(r.voice[3])));
    lines.push(`voice on the host: ${host.at(-1).voice?.[0]}; on the joiner: ${cv[0]}, ${cv[1]} other voice(s), ${cv[2]} placed at a body; loudest it heard the host: ${f(heard, 4)} (0 is silence)`);
  }
  const a = agree(hostText, clientText);
  lines.push(...a.lines);
  return { ok: a.ok, agree: a, lines, hostPlayers: host.at(-1).players, clientPlayers: client.at(-1).players, rudder: Math.trunc(host.at(-1).raft[5]) };
}

export function warp(texts) {
  const lines = [];
  const strip = (l) => l.replace(/listening=[A-Za-z]* clients=[-0-9]* /, '').slice(0, 250);
  for (const who of ['host', 'client']) {
    const ls = linesOf(texts[who]);
    lines.push(`${who}, before the jump:  ${strip(ls.find((l) => l.includes('clients=')) ?? '')}`);
    lines.push(`${who}, at the end:       ${strip(ls.at(-1) ?? '')}`);
  }
  return [...lines, ...clockRates(texts)];
}

export function clockRows(text) {
  const out = [];
  for (const line of linesOf(text)) {
    const m = /t=([\d.]+) .*?clock=([\d.]+) world=([\d.]+) hour=[-\d.]+ times=([\d.]+)/.exec(line);
    if (m) out.push({ t: parseFloat(m[1]), clock: parseFloat(m[2]), world: parseFloat(m[3]), times: parseFloat(m[4]) });
  }
  return out;
}

export function clockRates(texts) {
  const lines = [];
  for (const who of ['host', 'client']) {
    const fast = clockRows(texts[who]).filter((r) => r.times > 1.5);
    if (fast.length < 3) { lines.push(`${who}: the whole game was never hurried (${fast.length} lines at times 2): FAIL`); continue; }
    const a = fast[1], b = fast.at(-1), real = b.t - a.t;
    lines.push(`${who}: the whole game at x${f(b.times, 0)} for ${f(real, 0)} s of real time: the shared clock ran ${f((b.clock - a.clock) / real, 2)} s a second, the world's ${f((b.world - a.world) / real, 2)}`);
  }
  return lines;
}

export function buildRows(text) {
  const out = [];
  for (const raw of linesOf(text)) {
    const m = /NET BUILD clock=([\d.]+) (\w+) doing=(\S+) \| logs=(\d+) mast=(\w+) done=(\w+) held=(-?\d+) \| parts(.*?) \| carried(.*?)(?: \| raft ([-\d.]+),([-\d.]+),([-\d.]+) stowed=(\w+))?$/.exec(raw.trim());
    if (!m) continue;
    const parts = [...m[8].matchAll(/(\d+):(\d+)@([-\d.]+),([-\d.]+),([-\d.]+)/g)].map((p) => [parseInt(p[1], 10), parseInt(p[2], 10), parseFloat(p[3]), parseFloat(p[4]), parseFloat(p[5])]);
    const carried = [...m[9].matchAll(/(\d+):([\d.]+)/g)].map((p) => [parseInt(p[1], 10), parseFloat(p[2])]);
    out.push({ clock: parseFloat(m[1]), doing: m[3], logs: parseInt(m[4], 10), done: m[6] === 'True', held: parseInt(m[7], 10), parts, carried, raft: m[10] ? [parseFloat(m[10]), parseFloat(m[12])] : null, stowed: m[13] ?? null });
  }
  return out;
}

export function build(hostLog, joinerLog) {
  const host = buildRows(hostLog), joiner = buildRows(joinerLog);
  if (!host.length || !joiner.length) return [`build: FAIL, no NET BUILD lines from ${host.length ? 'the joiner' : 'the host'}`];
  const lines = [];
  const pairs = [];
  for (const j of joiner) { const h = near(host, j.clock); if (Math.abs(h.clock - j.clock) < 0.6) pairs.push([h, j]); }
  let agree = 0, run = 0, longest = 0, worstAt = null;
  for (const [h, j] of pairs) {
    const same = h.parts.length === j.parts.length && h.parts.every((a, i) => a[1] === j.parts[i][1]) && h.logs === j.logs;
    if (same) { agree++; run = 0; } else {
      run++;
      if (run > longest) { longest = run; worstAt = [h.clock, h.parts.map((a) => a[1]), j.parts.map((b) => b[1]), h.logs, j.logs]; }
    }
  }
  lines.push(`build: the two agreed on every part's state and the logs laid at ${agree} of ${pairs.length} moments; the longest disagreement ${f(longest * 0.5, 1)} s` + (worstAt ? ` (at clock ${f(worstAt[0], 1)}: host ${pyList(worstAt[1])} logs ${worstAt[3]}, joiner ${pyList(worstAt[2])} logs ${worstAt[4]})` : ''));
  const prev = new Map();
  let far = 0, n = 0;
  for (const [h, j] of pairs) {
    h.parts.forEach((a, i) => {
      const b = j.parts[i];
      if (!b) return;
      const was = prev.get(a[0]);
      prev.set(a[0], a);
      if (a[1] === 0 && b[1] === 0 && was && was[1] === 0 && Math.hypot(a[2] - was[2], a[3] - was[3], a[4] - was[4]) < 0.05) {
        n++;
        far = Math.max(far, Math.hypot(a[2] - b[2], a[3] - b[3], a[4] - b[4]));
      }
    });
  }
  lines.push(`build: a part lying still, the two had it at most ${f(far, 2)} m apart (${n} looks)`);
  for (const [who, ls] of [['the host', host], ['the joiner', joiner]]) {
    const d = ls.flatMap((l) => l.carried.map((c) => c[1]));
    lines.push(`build: on ${who}'s machine the part the other carried was at most ${f(d.length ? max(d) : 0, 2)} m from the other's eyes (${d.length} looks)`);
  }
  for (const [who, ls] of [['host', host], ['joiner', joiner]]) {
    const l = ls.at(-1);
    lines.push(`build: the ${who} at the end: done=${l.done ? 'True' : 'False'} logs=${l.logs} raft at ${l.raft ? `(${pyFloat(l.raft[0])}, ${pyFloat(l.raft[1])})` : 'None'} stowed=${l.stowed ?? 'None'}`);
  }
  const a = host.at(-1).raft, b = joiner.at(-1).raft;
  if (a && b) lines.push(`build: the raft ${f(Math.hypot(a[0] - b[0], a[1] - b[1]), 2)} m apart at the end`);
  for (const [who, ls] of [['host', host], ['joiner', joiner]]) {
    const took = ls.filter((l) => l.doing.startsWith('took_part_2'));
    if (!took.length) { lines.push(`build: the ${who} never reached for part 2: FAIL`); continue; }
    const t = took[0].clock;
    const after = ls.filter((l) => t + 1.8 < l.clock && l.clock < t + 3.8);
    lines.push(`build: the race, on the ${who}'s machine 2 to 3.5 s after: part 2's state ` + after.map((l) => String(l.parts[2]?.[1])).join(',') + '; in its own hands ' + after.map((l) => String(l.held)).join(','));
  }
  return lines;
}

export const TieGive = 0.5;

export function tie(logs, texts) {
  const lines = [];
  for (const name of Object.keys(logs).sort()) for (const l of linesOf(logs[name])) if (l.includes('NET TIE') || l.includes('NET MOOR')) lines.push(l.slice(0, 120));
  for (const who of ['host', 'client']) {
    const rows = linesOf(texts[who]).filter((l) => l.includes('tied to post')).map((l) => /.*Log raft tied to post (\d*) on ([\d.]*) m, ([\d.]*) m from it.*/.exec(l)).filter(Boolean);
    const most = rows.reduce((m, r) => Math.max(m, parseFloat(r[3]) || 0), 0);
    lines.push(`tie: on the ${who}'s machine the raft was tied in ${rows.length} reports; the line and the bow's distance from the post at most: ${rows.length ? rows.at(-1)[2] : ''} m, ${most} m`);
    if (!rows.length) lines.push(`tie: FAIL, never tied on the ${who}'s machine`);
    else if (most > parseFloat(rows.at(-1)[2]) + TieGive) lines.push(`tie: FAIL, on the ${who}'s machine the bow ${most} m from the post, over its ${rows.at(-1)[2]} m line and ${TieGive} m`);
  }
  return lines;
}

export function save(logs, texts) {
  const lines = [];
  const clocks = {};
  for (const l of linesOf(logs.host)) {
    const m = /NET SAVE (saved|jumped to the open sea|loaded) at clock ([\d.]+)/.exec(l);
    if (m) clocks[m[1]] = parseFloat(m[2]);
  }
  if (!('loaded' in clocks)) lines.push(`save: FAIL, the host never ${'saved' in clocks ? 'loaded' : 'saved'} ${JSON.stringify(clocks)}`);
  else {
    for (const [who, name] of [['host', 'host'], ['joiner', 'client']]) {
      const rows = [];
      for (const l of linesOf(texts[name])) {
        const c = /clock=([\d.]+)/.exec(l);
        const p = /player 1( \(me\))? at \(([-\d.]+),([-\d.]+),([-\d.]+)\) on (\S+)/.exec(l);
        if (c && p) rows.push({ clock: parseFloat(c[1]), x: parseFloat(p[2]), z: parseFloat(p[4]), on: p[5] });
      }
      if (!rows.length) { lines.push(`save: FAIL, on the ${who}'s machine no report placed the joiner`); continue; }
      const atSave = near(rows, clocks.saved);
      const jumped = rows.filter((r) => clocks['jumped to the open sea'] + 2 < r.clock && r.clock < clocks.loaded);
      const end = rows.at(-1);
      const gap = Math.hypot(end.x - atSave.x, end.z - atSave.z);
      lines.push(`save: on the ${who}'s machine the joiner was at (${f(atSave.x, 1)}, ${f(atSave.z, 1)}) ${atSave.on} at the save, ${jumped.length ? jumped.at(-1).on : '?'} after the jump, and at the end at (${f(end.x, 1)}, ${f(end.z, 1)}) ${end.on}: ${f(gap, 1)} m from where it was`);
    }
  }
  for (const name of Object.keys(logs).sort()) for (const l of linesOf(logs[name])) if (/NET PUT BACK|SAVE loaded|SAVE written/.test(l)) lines.push(l.slice(0, 160));
  return lines;
}

export function windRows(text) {
  const out = [];
  for (const l of linesOf(text)) {
    const w = /world=([\d.]+)/.exec(l);
    const m = /wind toward ([\d.]+) at ([\d.]+) breeze (blowing|none|until [\d.]+)/.exec(l);
    if (w && m) out.push({ world: parseFloat(w[1]), toward: parseFloat(m[1]), strength: parseFloat(m[2]), breeze: m[3] });
  }
  return out;
}

const wrap180 = (d) => ((((d + 180) % 360) + 360) % 360) - 180;

export const BreezeMost = { deg: 1, strength: 0.02 };

export function breeze(logs, texts) {
  const host = windRows(texts.host), joiner = windRows(texts.client);
  if (!host.length || !joiner.length) return [`breeze: FAIL, no wind in the reports of ${host.length ? 'the joiner' : 'the host'}`];
  const lines = [];
  const at = (clock) => {
    for (let i = 0; i + 1 < host.length; i++) {
      const a = host[i], b = host[i + 1];
      if (a.world <= clock && clock <= b.world && b.world > a.world) {
        const t = (clock - a.world) / (b.world - a.world);
        const d = wrap180(b.toward - a.toward);
        return [(((a.toward + d * t) % 360) + 360) % 360, a.strength + (b.strength - a.strength) * t, a.breeze, b.breeze, Math.abs(b.strength - a.strength) > BreezeMost.strength];
      }
    }
    return null;
  };
  for (const state of ['blowing', 'until']) {
    let worstA = 0, worstS = 0, n = 0, stepped = 0;
    for (const j of joiner) {
      const h = at(j.world);
      if (h === null || !j.breeze.startsWith(state) || !h[2].startsWith(state) || !h[3].startsWith(state)) continue;
      if (state === 'blowing' && h[4]) { stepped++; continue; }
      n++;
      worstA = Math.max(worstA, Math.abs(wrap180(j.toward - h[0])));
      worstS = Math.max(worstS, Math.abs(j.strength - h[1]));
    }
    const off = worstA > BreezeMost.deg || worstS > BreezeMost.strength;
    lines.push(`breeze: ${state === 'blowing' ? 'while it blows' : 'after it is let go'}: ${n} moments compared, the joiner's wind at most ${f(worstA, 2)} deg and ${f(worstS, 3)} of strength from the host's${stepped ? ` (${stepped} while the host's wind changed between its reports, a gust rising or falling in half a second, left out)` : ''}${off ? `: FAIL, over ${BreezeMost.deg} deg or ${BreezeMost.strength}` : ''}`);
    if (state === 'blowing' && n === 0) lines.push('breeze: FAIL, no moment of the breeze blowing on both copies');
  }
  for (const [who, rs] of [['host', host], ['joiner', joiner]]) {
    const a = rs[0], z = rs.at(-1);
    lines.push(`breeze: the ${who}'s wind: first ${f(a.toward, 1)} deg at ${f(a.strength, 2)} (${a.breeze}), last ${f(z.toward, 1)} deg at ${f(z.strength, 2)} (${z.breeze}) at world ${f(z.world, 0)} s`);
  }
  for (const l of linesOf(logs.host)) if (/NET BREEZE|BREEZE let go|BREEZE \+/.test(l)) lines.push(l.slice(0, 220));
  return lines;
}

export function gust(logs) {
  const at = (text, what) => {
    for (const l of linesOf(text)) {
      const m = new RegExp(what + ' at ([\\d.]+) s').exec(l);
      if (m) return parseFloat(m[1]);
    }
    return null;
  };
  const lines = [];
  const broke = { host: at(logs.host, 'MAST the mast broke'), joiner: at(logs.client, 'MAST the mast broke') };
  const mended = { host: at(logs.host, 'MAST a mast stepped again'), joiner: at(logs.client, 'MAST a mast stepped again') };
  const say = (x) => (x === null ? 'never' : `at ${f(x, 2)} s`);
  const apart = (a, b) => (a === null || b === null ? '' : `: ${f(Math.abs(a - b), 2)} s apart`);
  lines.push(`gust: the mast broke on the host ${say(broke.host)}, on the joiner ${say(broke.joiner)} of the world's clock${apart(broke.host, broke.joiner)}${broke.host === null || broke.joiner === null ? ': FAIL' : ''}`);
  lines.push(`gust: a mast stepped again on the host ${say(mended.host)}, on the joiner ${say(mended.joiner)}${apart(mended.host, mended.joiner)}`);
  const took = at(logs.client, "MAST the village's new mast taken up");
  lines.push(`gust: the joiner took the village's new mast up ${say(took)}`);
  for (const name of ['host', 'client']) for (const l of linesOf(logs[name])) if (/GUST |NET GUST|MAST the village|BREEZE let go/.test(l)) lines.push(`${name === 'host' ? 'host' : 'joiner'}: ${l.slice(0, 200)}`);
  return lines;
}

export function edge(logs, texts) {
  const stood = linesOf(logs.client).some((l) => l.includes('NET EDGE'));
  const rows = [];
  for (const l of linesOf(texts.host)) {
    const m = /clients=(\d+).*?Log raft at .*? roll=([-\d.]+)/.exec(l);
    if (m) rows.push([parseInt(m[1], 10), parseFloat(m[2])]);
  }
  const both = rows.filter(([c]) => c > 1).map(([, r]) => r);
  if (!both.length || !stood) return [!stood ? 'edge: FAIL, the joiner never stood at the edge' : 'edge: FAIL, no report with both players'];
  const before = both.slice(0, 6), after = both.slice(-10);
  const mean = (a) => a.reduce((s, x) => s + x, 0) / a.length;
  return [`edge: the host's raft's roll with the joiner in the middle ${signed(mean(before), 1)} deg (${before.length} looks), at the starboard edge ${signed(mean(after), 1)} deg (${after.length} looks)`];
}

export function playerRows(text, who) {
  const out = [];
  for (const l of linesOf(text)) {
    const c = /clock=([\d.]+)/.exec(l);
    const h = /hour=([-\d.]+)/.exec(l);
    const p = new RegExp(`player ${who}( \\(me\\))? at \\(([-\\d.]+),([-\\d.]+),([-\\d.]+)\\) on (\\S+)`).exec(l);
    if (c && p) out.push({ clock: parseFloat(c[1]), hour: h ? parseFloat(h[1]) : NaN, x: parseFloat(p[2]), y: parseFloat(p[3]), z: parseFloat(p[4]), on: p[5] });
  }
  return out;
}

export function washup(logs, texts) {
  const lines = [];
  for (const [who, name] of [['host', 'host'], ['joiner', 'client']]) {
    const rows = playerRows(texts[name], 1);
    const came = rows.findIndex((r, i) => i > 0 && rows[i - 1].on === '(swimming)' && r.on === '(ashore)');
    if (came < 0) { lines.push(`washup: FAIL, on the ${who}'s machine the joiner never went from swimming to ashore (${rows.length} reports, last on ${rows.at(-1)?.on ?? '?'})`); continue; }
    const a = rows[came - 1], b = rows[came];
    lines.push(`washup: on the ${who}'s machine the joiner was swimming at (${f(a.x, 1)}, ${f(a.z, 1)}) at clock ${f(a.clock, 1)}, then ashore at (${f(b.x, 1)}, ${f(b.z, 1)}, eyes ${f(b.y, 2)}) at ${f(b.clock, 1)}: ${f(Math.hypot(b.x - a.x, b.z - a.z), 0)} m away`);
  }
  const host = playerRows(texts.host, 0);
  if (host.length) {
    const ons = [...new Set(host.map((r) => r.on))];
    let jump = 0;
    for (let i = 1; i < host.length; i++) {
      const d = (((host[i].hour - host[i - 1].hour) % 24) + 24) % 24;
      jump = Math.max(jump, Math.min(d, 24 - d));
    }
    lines.push(`washup: the host was on ${ons.join(', ')} throughout; its hour went from ${f(host[0].hour, 2)} to ${f(host.at(-1).hour, 2)}, at most ${f(jump, 2)} h between reports`);
  }
  for (const name of ['host', 'client']) for (const l of linesOf(logs[name])) if (/WASHUP/.test(l)) lines.push(`${name === 'host' ? 'host' : 'joiner'}: ${l.slice(0, 200)}`);
  return lines.concat(washedThings(logs));
}

export function washedThings(logs) {
  const last = {};
  for (const name of ['host', 'client']) {
    const ls = linesOf(logs[name]).filter((l) => /NET THINGS at clock/.test(l));
    if (ls.length) last[name] = ls.at(-1);
  }
  if (!last.host || !last.client) return last.host || last.client ? ['washup things: only one machine logged its bundles'] : [];
  const read = (l) => {
    const m = /NET THINGS at clock ([\d.]+): bundles (\d+)(.*)$/.exec(l);
    const each = [...(m?.[3] ?? '').matchAll(/\| (\d+) (\w+) \(([-\d.]+), ([-\d.]+), ([-\d.]+)\)/g)].map((b) => ({ id: b[1], state: b[2], x: +b[3], y: +b[4], z: +b[5] }));
    return { clock: m ? +m[1] : NaN, count: m ? +m[2] : NaN, each };
  };
  const host = read(last.host), joiner = read(last.client);
  const lines = [`washup things: the host has ${host.count} bundles at clock ${f(host.clock, 1)}, the joiner ${joiner.count} at ${f(joiner.clock, 1)}${host.count === joiner.count ? '' : ': NOT the same, FAIL'}`];
  for (const h of host.each) {
    const j = joiner.each.find((b) => b.id === h.id);
    const apart = j ? Math.hypot(h.x - j.x, h.y - j.y, h.z - j.z) : NaN;
    lines.push(`washup things: bundle ${h.id} ${h.state} at (${f(h.x, 1)}, ${f(h.y, 2)}, ${f(h.z, 1)}) on the host; ${j ? `${j.state} ${f(apart, 2)} m from there on the joiner${j.state === h.state && apart < 0.3 ? '' : ': NOT the same, FAIL'}` : 'NOT on the joiner'}`);
  }
  for (const j of joiner.each) if (!host.each.some((h) => h.id === j.id)) lines.push(`washup things: bundle ${j.id} on the joiner, NOT on the host, FAIL`);
  return lines;
}

export function glass(logs, texts, after = 8) {
  const lines = [];
  const presses = [];
  for (const l of linesOf(logs.host)) { const m = /NET GLASS pressed at clock ([\d.]+)/.exec(l); if (m) presses.push(parseFloat(m[1])); }
  if (!presses.length) return ['glass: FAIL, the host never pressed the skip point'];
  const rowsOf = (text) => linesOf(text).map((l) => {
    const n = (re) => { const m = re.exec(l); return m ? parseFloat(m[1]) : NaN; };
    const raft = /\| Log raft at \(([-\d.]+),[-\d.]+,([-\d.]+)\)/.exec(l);
    const joiner = /player 1( \(me\))? at \([-\d.]+,[-\d.]+,[-\d.]+\) on ([^|]+?)\s*(\||$)/.exec(l);
    return { clock: n(/clock=([\d.]+)/), hour: n(/hour=([-\d.]+)/), sun: n(/ sun=([-\d.]+)/), wind: n(/windspeed=([-\d.]+)/), calm: n(/ calm=([-\d.]+)/), x: raft ? parseFloat(raft[1]) : NaN, z: raft ? parseFloat(raft[2]) : NaN, on: joiner ? joiner[2] : '-' };
  }).filter((r) => Number.isFinite(r.clock));
  const rows = { host: rowsOf(texts.host), joiner: rowsOf(texts.client) };
  presses.forEach((at, i) => {
    for (const who of ['host', 'joiner']) {
      const r = rows[who].find((x) => x.clock >= at + after);
      if (!r) { lines.push(`glass: press ${i + 1} at ${f(at, 1)}: no report on the ${who}'s machine ${after} s after`); continue; }
      lines.push(`glass: press ${i + 1} at ${f(at, 1)}, the ${who}'s machine at ${f(r.clock, 1)}: hour ${f(r.hour, 2)}, the sun ${f(r.sun, 1)} deg, calm ${f(r.calm, 3)}, the sails' wind ${f(r.wind, 2)} m/s, the raft at (${f(r.x, 0)}, ${f(r.z, 0)}), the joiner on ${r.on}`);
    }
  });
  return lines;
}

export function events(logs, folder, sep = '/') {
  const lines = [];
  for (const name of Object.keys(logs).sort()) {
    const ours = exceptions(logs[name] ?? '');
    if (ours.length) lines.push(`FAIL: ${ours.length} exception(s) of ours in ${folder}${sep}${name}.log, the first: ${ours[0]}`);
    else if (/exception/i.test(logs[name])) lines.push(`an exception, not of ours, in ${folder}${sep}${name}.log`);
  }
  const counts = new Map();
  for (const name of Object.keys(logs)) for (const l of linesOf(logs[name])) if (/NET VOICE|NET STATUS [Cc]ould|NET STATUS No game|NET PULL|NET WARP|NET FASTER|NET STORM/.test(l)) counts.set(l, (counts.get(l) ?? 0) + 1);
  for (const l of [...counts.keys()].sort((a, b) => a.localeCompare(b, 'en'))) lines.push(`${String(counts.get(l)).padStart(7)} ${l}`.slice(0, 200));
  return lines;
}

export function joinCode(logText) {
  const m = /NET JOIN CODE ([A-Z0-9]*)/.exec(logText ?? '');
  return m ? m[1] : '';
}

export function voiceWav() {
  const rate = 48000, count = rate * 20;
  const data = Buffer.alloc(44 + count * 2);
  data.write('RIFF', 0); data.writeUInt32LE(36 + count * 2, 4); data.write('WAVE', 8);
  data.write('fmt ', 12); data.writeUInt32LE(16, 16); data.writeUInt16LE(1, 20); data.writeUInt16LE(1, 22);
  data.writeUInt32LE(rate, 24); data.writeUInt32LE(rate * 2, 28); data.writeUInt16LE(2, 32); data.writeUInt16LE(16, 34);
  data.write('data', 36); data.writeUInt32LE(count * 2, 40);
  for (let n = 0; n < count; n++) {
    const t = n / rate;
    data.writeInt16LE(Math.trunc(12000 * Math.sin(2 * Math.PI * (220 + 300 * (t % 1.5)) * t) * (0.6 + 0.4 * Math.sin(t * 9))), 44 + n * 2);
  }
  return data;
}

export function sail(logs) {
  const lines = [];
  for (const [who, name] of [['host', 'host'], ['joiner', 'client']]) {
    const rows = linesOf(logs[name]).filter((l) => /NET SAIL clock=/.test(l));
    if (!rows.length) { lines.push(`sail: FAIL, no NET SAIL lines on the ${who}'s machine`); continue; }
    const last = rows.at(-1);
    const get = (re, l = last) => re.exec(l)?.[1] ?? '?';
    const sails = [...last.matchAll(/ (\d+):(\w+):(\w+):(-?\d+)@([-\d.]+),([-\d.]+),([-\d.]+)/g)].map((m) => `${m[1]} ${m[2] === 'WovenSail' ? 'woven' : 'old'} ${m[3].toLowerCase()} at (${m[5]}, ${m[6]}, ${m[7]})`);
    const at = (re) => { const i = rows.findIndex((l) => re.test(l)); return i >= 0 ? get(/clock=([\d.]+)/, rows[i]) : '-'; };
    lines.push(`sail: on the ${who}'s machine at the end the rack has ${get(/rack=(-?\d+)/)}, the loom ${get(/woven=(-?\d+)/)} woven, the raft's sail ${get(/raft=(\w+)/)} ${get(/area=([-\d.]+)/)} m2; rolled sails: ${sails.join('; ') || 'none'}; six woven seen at clock ${at(/woven=6 /)}, the woven sail fitted at ${at(/raft=Woven/)}`);
  }
  for (const name of ['host', 'client']) for (const l of linesOf(logs[name])) if (/^(LOOM|SAIL) |NET SAIL (host|joiner) /.test(l)) lines.push(`${name === 'host' ? 'host' : 'joiner'}: ${l.slice(0, 200)}`);
  return lines;
}

export function flax(logs) {
  const lines = [];
  for (const [who, name] of [['host', 'host'], ['joiner', 'client']]) {
    const rows = linesOf(logs[name]).filter((l) => /NET FLAX clock=/.test(l));
    if (!rows.length) { lines.push(`flax: FAIL, no NET FLAX lines on the ${who}'s machine`); continue; }
    const last = rows.at(-1);
    const left = /left=(-?\d+)/.exec(last)?.[1] ?? '?';
    const aboard = /aboard=(-?\d+)/.exec(last)?.[1] ?? '?';
    const bundles = [...last.matchAll(/ (\d+):(\w+):(-?\d+)@([-\d.]+),([-\d.]+),([-\d.]+)/g)].map((m) => `${m[1]} ${m[2].toLowerCase()}${m[2] === 'Held' ? ` by ${m[3]}` : ''} at (${m[4]}, ${m[5]}, ${m[6]})`);
    const firstHeld = rows.findIndex((l) => /:Held:1@/.test(l));
    const firstAboard = rows.findIndex((l) => /aboard=[1-9]/.test(l));
    const clock = (i) => (i >= 0 ? /clock=([\d.]+)/.exec(rows[i])[1] : '-');
    lines.push(`flax: on the ${who}'s machine at the end the stand has ${left} left and ${aboard} bundle(s) lie on the raft: ${bundles.join('; ') || 'none'}; first seen held by the joiner at clock ${clock(firstHeld)}, on the deck at ${clock(firstAboard)}`);
  }
  for (const name of ['host', 'client']) for (const l of linesOf(logs[name])) if (/FLAX pulled|NET FLAX (host|joiner) /.test(l)) lines.push(`${name === 'host' ? 'host' : 'joiner'}: ${l.slice(0, 200)}`);
  const back = linesOf(logs.client).filter((l) => l.includes('taken back into the hand'));
  lines.push(back.length ? `flax: FAIL, the bundle the joiner let go went back into their hand ${back.length} times (#1379): ${back[0].slice(0, 160)}` : 'flax: the bundle the joiner let go stayed let go');
  return lines;
}

export const TowOwnRuns = 10, TowOwnPulls = 3;

export function towOwn(logs) {
  const rows = (log, who) => linesOf(log).map((l) => new RegExp(`NET TOWOWN clock=([\\d.]+) ${who} runs=(\\w+) towed=(\\w+) pull=(-?\\d+) pace=([\\d.]+) apart=(-?[\\d.]+)`).exec(l)).filter(Boolean).map((m) => ({ clock: Number(m[1]), runs: m[2] === 'True', towed: m[3] === 'True', pull: Number(m[4]), pace: Number(m[5]), apart: Number(m[6]) }));
  const joiner = rows(logs.client, 'joiner').filter((r) => r.runs && r.towed), host = rows(logs.host, 'host').filter((r) => r.towed);
  if (!joiner.length) return ['towown: FAIL, the joiner never ran the raft with the log astern'];
  const pulled = joiner.filter((r) => r.pull > 0);
  const ok = joiner.length >= TowOwnRuns && pulled.length >= TowOwnPulls;
  const most = (rs, k) => (rs.length ? Math.max(...rs.map((r) => r[k])) : 0);
  return [`towown: the joiner ran the raft with the log astern ${joiner.length} seconds and felt the line pull at ${pulled.length} of them (at most ${most(joiner, 'pull')} N), her pace at most ${most(joiner, 'pace').toFixed(2)} m/s; the log at most ${most(host, 'apart').toFixed(1)} m from her stern on the host, ${most(joiner, 'apart').toFixed(1)} m on the joiner${ok ? '' : ` (FAIL, at least ${TowOwnRuns} seconds run and ${TowOwnPulls} pulled, #1378)`}`];
}

export function jump(logs) {
  const rowsOf = (text) => new Map(linesOf(text).map((l) => /NET JUMP clock=([\d.]+) \w+ has the joiner (\w+) at ([-\d.]+),([-\d.]+),([-\d.]+)/.exec(l)).filter(Boolean).map((m) => [m[1], { on: m[2], at: [parseFloat(m[3]), parseFloat(m[4]), parseFloat(m[5])] }]));
  const host = rowsOf(logs.host), joiner = rowsOf(logs.client);
  const landed = linesOf(logs.client).filter((l) => /NET JUMP the joiner came down on/.test(l)).map((l) => /came down on (.*)$/.exec(l)[1]);
  if (!landed.length) return ['jump: FAIL, the joiner never jumped'];
  let both = 0, agree = 0, apart = 0;
  const seen = new Set();
  for (const [clock, j] of joiner) {
    const h = host.get(clock);
    if (!h) continue;
    both++;
    if (h.on === j.on) agree++;
    seen.add(`${j.on}/${h.on}`);
    apart = Math.max(apart, Math.hypot(h.at[0] - j.at[0], h.at[2] - j.at[2]));
  }
  return [
    ...landed.map((l, i) => `jump ${i + 1}: the joiner came down on ${l}`),
    `jump: at ${both} moments of the shared clock on both machines, the host had the joiner where it was (raft, ashore, water) at ${agree}, at most ${f(apart, 2)} m apart flat (joiner/host: ${[...seen].sort().join(', ')})`,
  ];
}

export function torch(logs) {
  const rowsOf = (text) => new Map(linesOf(text).map((l) => /NET TORCH clock=([\d.]+) \w+ (.*)$/.exec(l)).filter(Boolean).map((m) => [m[1], new Map(m[2].split(' ').map((t) => t.split(':')).filter((t) => t.length === 5).map(([id, state, slot, flame, at]) => [id, { state, slot, flame: parseFloat(flame), at: at.split(',').map(parseFloat) }]))]));
  const host = rowsOf(logs.host), joiner = rowsOf(logs.client);
  const steps = linesOf(logs.client).filter((l) => /NET TORCH the joiner /.test(l)).map((l) => /the joiner (.*)$/.exec(l)[1]);
  const hostSteps = linesOf(logs.host).filter((l) => /NET TORCH the host /.test(l)).map((l) => /the host (.*)$/.exec(l)[1]);
  const lit = linesOf(logs.host).filter((l) => /TORCH \d+ (lit|out|died)/.test(l)).map((l) => /TORCH (\d+ .*?) at [\d.]+ s of/.exec(l)?.[1]).filter(Boolean);
  if (!steps.length) return ['torch: FAIL, the joiner did nothing'];
  let both = 0, agree = 0, flames = 0, apart = 0;
  const differ = [];
  const seen = new Set();
  for (const [clock, j] of joiner) {
    const h = host.get(clock);
    if (!h) continue;
    both++;
    let same = true;
    for (const [id, a] of j) {
      const b = h.get(id);
      if (!b || b.state !== a.state || b.slot !== a.slot) { same = false; continue; }
      if (Math.abs(a.flame - b.flame) > 0.05) flames++;
      if (a.state !== 'Held') apart = Math.max(apart, Math.hypot(a.at[0] - b.at[0], a.at[2] - b.at[2]));
      seen.add(`${a.state}${a.flame > 0 ? ' burning' : ' out'}`);
    }
    if (same && j.size === h.size) agree++;
    else if (differ.length < 3) differ.push(clock);
  }
  return [
    `torch: the joiner ${steps.join('; ')}`,
    `torch: the host ${hostSteps.join('; ')}`,
    `torch: on the host's machine ${lit.join('; ') || 'no torch lit or put out'}`,
    `torch: at ${both} moments of the shared clock on both machines, every torch in the same state and place at ${agree}${differ.length ? ` (not at ${differ.join(', ')})` : ''}, flames apart by more than 0.05 ${flames} times, those not in a hand at most ${f(apart, 2)} m apart flat; the joiner saw: ${[...seen].sort().join(', ')}`,
  ];
}

export function menuHost(logs) {
  const lines = linesOf(logs.host);
  const opening = lines.map((l) => /NET MENUHOST the host opens the menu (alone|in a session): the world held (True|False)/.exec(l)).find(Boolean);
  if (!opening) return ['menuhost: FAIL, the host never opened its menu'];
  if (opening[1] !== 'alone' || opening[2] !== 'True') return [`menuhost: FAIL, the host opened its menu ${opening[1]} with the world held ${opening[2]}, not alone and held, so the run shows nothing (B450)`];
  const rows = lines.map((l) => /NET MENUHOST real=([\d.]+) the menu open, the world held (True|False), (\d+) in the session, the clock ([\d.]+)/.exec(l)).filter(Boolean).map((m) => ({ real: Number(m[1]), held: m[2] === 'True', count: Number(m[3]), clock: Number(m[4]) }));
  const together = rows.filter((r) => r.count >= 2);
  if (together.length < 2) return [`menuhost: FAIL, the joiner was never in the session while the host's menu was open (${together.length} looks)`];
  const heldTogether = together.filter((r) => r.held).length;
  const real = together.at(-1).real - together[0].real, moved = together.at(-1).clock - together[0].clock;
  const going = heldTogether === 0 && moved >= 0.5 * real;
  return [`menuhost: the host opened its menu alone (the world held), hosted from it and kept it open; with the joiner in the session ${together.length} looks over ${real.toFixed(0)} s: the world held in ${heldTogether}, its clock moved ${moved.toFixed(1)} s${going ? '' : ', FAIL: a friend arrives in a stopped world (B450)'}`];
}

export function shelf(logs) {
  const rows = (text, who) => linesOf(text).map((l) => /NET SHELF clock=(\d+) (host|joiner) sees (\d+) on the shelf; its own hand (\S+), the other's (\S+)/.exec(l)).filter(Boolean).map((m) => ({ clock: Number(m[1]), who, on: Number(m[3]), mine: m[4], other: m[5] }));
  const host = rows(logs.host, 'host'), joiner = rows(logs.client, 'joiner');
  if (!host.length || !joiner.length) return ['shelf: FAIL, no NET SHELF lines from both'];
  const steps = [...linesOf(logs.host), ...linesOf(logs.client)].filter((l) => /NET SHELF the /.test(l)).map((l) => /NET SHELF the (.*)$/.exec(l)[1]);
  const hostTook = host.find((r) => r.mine !== 'none')?.mine ?? 'none';
  const joinerTook = joiner.find((r) => r.mine !== 'none')?.mine ?? 'none';
  const hostSaw = host.find((r) => r.other !== 'none')?.other ?? 'none';
  const joinerSaw = joiner.find((r) => r.other !== 'none')?.other ?? 'none';
  const counts = (rs) => [...new Set(rs.map((r) => r.on))].join(' then ');
  const ends = `${host.at(-1).on} and ${joiner.at(-1).on}`;
  const good = hostTook !== 'none' && joinerTook !== 'none' && hostTook !== joinerTook && joinerSaw === hostTook && hostSaw === joinerTook && host.at(-1).on === 2 && joiner.at(-1).on === 2;
  return [`shelf: ${steps.join('; ')}`, `shelf: the host took mould ${hostTook} (the joiner saw ${joinerSaw} in its hand), the joiner took ${joinerTook} (the host saw ${hostSaw}); on the shelf the host saw ${counts(host)}, the joiner ${counts(joiner)}, at the end ${ends}: ${good ? 'as meant' : 'NOT as meant, FAIL'}`];
}

export function coconuts(logs) {
  const rows = (text, who) => linesOf(text).map((l) => /NET NUTS clock=(\d+) (host|joiner) left=(\d+) drawn=(\d+) nut=(?:none|(\d+):(\w+):(-?\d+)@(-?[\d.]+),(-?[\d.]+),(-?[\d.]+))/.exec(l)).filter((m) => m && m[2] === who).map((m) => ({ clock: Number(m[1]), left: Number(m[3]), drawn: Number(m[4]), id: m[5] ?? null, state: m[6] ?? 'none', by: Number(m[7] ?? -1), at: [m[8], m[9], m[10]].map(Number) }));
  const host = rows(logs.host, 'host'), joiner = rows(logs.client, 'joiner');
  if (!host.length || !joiner.length) return ['coconuts: FAIL, no NET NUTS lines from both'];
  const steps = [...linesOf(logs.host), ...linesOf(logs.client)].filter((l) => /NET NUTS the /.test(l)).map((l) => /NET NUTS the (.*)$/.exec(l)[1]);
  const story = (rs) => {
    const lay = rs.filter((r) => r.left === 1 && r.drawn > 0).at(-1), held = rs.find((r) => r.state === 'Held'), last = rs.at(-1);
    return { lay, held, last, gone: !!lay && !!held && held.left === 0 && last.left === 0 && last.drawn < lay.drawn };
  };
  const h = story(host), j = story(joiner);
  const apart = h.last.id && j.last.id ? Math.hypot(...h.last.at.map((x, k) => x - j.last.at[k])) : NaN;
  const good = h.gone && j.gone && h.held.id === j.held.id && h.held.by === 1 && h.last.state === 'Free' && j.last.state === 'Free' && apart < 0.3;
  const say = (s) => `${s.lay ? 'it lay under its palm' : 'it was never seen lying'}, ${s.held ? `then nut ${s.held.id} was in player ${s.held.by}'s hand` : 'never in a hand'}, ${s.gone ? 'gone from the ground' : 'NOT gone from the ground'}, at the end ${s.last.state}`;
  return [`coconuts: ${steps.join('; ')}`, `coconuts: on the host's machine ${say(h)}`, `coconuts: on the joiner's machine ${say(j)}`, `coconuts: at the end the two have it ${f(apart, 2)} m apart: ${good ? 'as meant' : 'NOT as meant, FAIL'}`];
}

export function castles(logs) {
  const rowsOf = (text) => new Map(linesOf(text).map((l) => /NET CASTLES clock=(\d+) \w+ has (\d+) heaps: (.*); the mould (\w+) (\S+)$/.exec(l)).filter(Boolean).map((m) => [m[1], { heaps: m[3] === '-' ? [] : m[3].split(';').map((t) => { const [id, height, kind, x, z] = t.split(','); return { id, height: parseFloat(height), castle: kind === 'castle', x: parseFloat(x), z: parseFloat(z) }; }), mould: m[4], mouldAt: m[5].split(',').map(Number) }]));
  const host = rowsOf(logs.host), joiner = rowsOf(logs.client);
  const steps = linesOf(logs.client).filter((l) => /NET CASTLES the joiner /.test(l)).map((l) => /the joiner (.*)$/.exec(l)[1]);
  if (!steps.length) return ['castles: FAIL, the joiner did nothing'];
  const story = (rows) => {
    let tallest = 0, castle = false, knocked = false;
    for (const r of rows.values()) for (const h of r.heaps) {
      tallest = Math.max(tallest, h.height);
      if (h.castle) castle = true;
      else if (castle) knocked = true;
    }
    return { tallest, castle, knocked };
  };
  let both = 0, same = 0, apart = 0;
  for (const [clock, j] of joiner) {
    const h = host.get(clock);
    if (!h) continue;
    both++;
    const agree = j.heaps.length === h.heaps.length && j.heaps.every((p, i) => p.id === h.heaps[i].id && p.castle === h.heaps[i].castle && Math.abs(p.height - h.heaps[i].height) < 0.005);
    if (agree) same++;
    for (const p of j.heaps) for (const q of h.heaps) if (q.id === p.id) apart = Math.max(apart, Math.hypot(q.x - p.x, q.z - p.z));
  }
  const sj = story(joiner), sh = story(host);
  const lastJ = [...joiner.values()].at(-1), lastH = [...host.values()].at(-1);
  const say = (st) => `heaped to ${f(st.tallest, 2)} m, ${st.castle ? 'a castle stamped' : 'no castle'}, ${st.knocked ? 'then knocked down' : 'never knocked down'}`;
  const mouldGap = lastJ && lastH ? Math.hypot(lastJ.mouldAt[0] - lastH.mouldAt[0], lastJ.mouldAt[2] - lastH.mouldAt[2]) : NaN;
  return [
    `castles: the joiner ${steps.join(', then ')}`,
    `castles: on the joiner's machine ${say(sj)}; on the host's ${say(sh)}`,
    ...[sj, sh].some((st) => !st.castle || !st.knocked) ? [`castles: FAIL, the castle must be stamped and then knocked down on both machines (NetCastleTest walks the joiner into it)`] : [],
    `castles: at ${same} of ${both} moments of the shared clock both machines had the same heaps (ids, heights, castle or mound), the same heap at most ${f(apart, 2)} m apart`,
    `castles: at the end the joiner had ${lastJ ? lastJ.heaps.length : 0} heaps and the host ${lastH ? lastH.heaps.length : 0}; the mould ${lastJ ? lastJ.mould : '-'} on the joiner's, ${lastH ? lastH.mould : '-'} on the host's, ${f(mouldGap, 2)} m apart`,
  ];
}

export function trunks(logs) {
  const rows = [...linesOf(logs.host), ...linesOf(logs.client)].map((l) => /NET TRUNKS clock=(\d+) (host|joiner) has the joiner (\S+) m from its palm's middle \(round ([\d.]+)\) and the host (\S+) m from its \(round ([\d.]+)\)/.exec(l)).filter(Boolean);
  if (!rows.length) return ['trunks: FAIL, no NET TRUNKS lines'];
  const out = [];
  for (const who of ['host', 'joiner']) {
    const mine = rows.filter((m) => m[2] === who);
    const near = (i, r) => Math.min(...mine.map((m) => Number(m[i])).filter((x) => !Number.isNaN(x)));
    out.push(`trunks: the ${who}'s machine had the joiner ${f(near(3), 2)} m from its palm's middle at the nearest (its round ${mine[0][4]} m) and the host ${f(near(5), 2)} m from its (round ${mine[0][6]} m)`);
  }
  const walks = [...linesOf(logs.host), ...linesOf(logs.client)].filter((l) => /NET TRUNKS the \w+ walks/.test(l)).map((l) => /NET TRUNKS (.*)$/.exec(l)[1]);
  return [...walks.map((w) => `trunks: ${w}`), ...out];
}

export function prints(logs) {
  const rowsOf = (text) => new Map(linesOf(text).map((l) => /NET PRINTS clock=(\d+) \w+ has (\d+) of the joiner's prints, (\d+) being taken; laid here (\d+), taken here (\d+); at (.*)$/.exec(l)).filter(Boolean).map((m) => [m[1], { kept: Number(m[2]), taking: Number(m[3]), laid: Number(m[4]), taken: Number(m[5]), at: m[6] === '-' ? [] : m[6].split(';').map((p) => { const [x, y, z, foot] = p.split(','); return { x: parseFloat(x), y: parseFloat(y), z: parseFloat(z), foot }; }) }]));
  const host = rowsOf(logs.host), joiner = rowsOf(logs.client);
  const steps = linesOf(logs.client).filter((l) => /NET PRINTS the joiner /.test(l)).map((l) => /the joiner (.*)$/.exec(l)[1]);
  if (!steps.length) return ['prints: FAIL, the joiner did nothing'];
  let both = 0, most = 0, mostHost = 0, apart = 0, sum = 0, pairs = 0, unmatched = 0, countGap = 0;
  for (const [clock, j] of joiner) {
    const h = host.get(clock);
    if (!h) continue;
    both++;
    most = Math.max(most, j.kept);
    mostHost = Math.max(mostHost, h.kept);
    countGap = Math.max(countGap, Math.abs(j.kept - h.kept));
    for (const p of j.at) {
      const same = h.at.filter((q) => q.foot === p.foot);
      if (!same.length) { unmatched++; continue; }
      const d = Math.min(...same.map((q) => Math.hypot(q.x - p.x, q.z - p.z)));
      if (d > 0.5) { unmatched++; continue; }
      apart = Math.max(apart, d);
      sum += d;
      pairs++;
    }
  }
  const lastJ = [...joiner.values()].at(-1), lastH = [...host.values()].at(-1);
  return [
    `prints: the joiner ${steps.join(', then ')}`,
    `prints: at ${both} moments of the shared clock on both machines, the joiner had up to ${most} of its prints and the host up to ${mostHost} of them, at most ${countGap} apart in number`,
    `prints: ${pairs} of the joiner's prints matched one of the same foot on the host's machine, ${f(pairs ? sum / pairs : 0, 2)} m apart on average and at most ${f(apart, 2)} m; ${unmatched} not within 0.5 m`,
    `prints: at the end the joiner had laid ${lastJ ? lastJ.laid : 0} and seen the sea take ${lastJ ? lastJ.taken : 0}, keeping ${lastJ ? lastJ.kept : 0}; the host laid ${lastH ? lastH.laid : 0}, saw ${lastH ? lastH.taken : 0} taken and kept ${lastH ? lastH.kept : 0} of the joiner's`,
  ];
}

export const handsRun = { holds: ['tiller', 'oar+oar', 'sheet', 'halyard', 'anchor', 'horn', 'bucket'], most: 0.08, done: 'NET HANDS the joiner lets go: done' };

export const HandsAfter = 2;

export function hands(logs, held = {}, game = '') {
  const said = game ? `hands, ${game}:` : 'hands:';
  const rows = [...linesOf(logs.host), ...linesOf(logs.client)].map((l) => /NET HANDS clock=([\d.]+) (host|joiner) has the joiner holding (\S+): its hands (\S+) and (\S+) m from their grips(?:, going (\S+) and (\S+) m a second)?/.exec(l)).filter(Boolean);
  if (!rows.length) return [`${said} FAIL, no NET HANDS lines`];
  const most = new Map();
  for (const [, clock, who, held, left, right, goL, goR] of rows) {
    const key = `${held}|${who}`;
    const gaps = [left, right].filter((g) => g !== '-').map(Number);
    const m = most.get(key) ?? { held, who, from: Number(clock), n: 0, gap: 0, first: 0, reached: NaN, going: [] };
    if (Number.isNaN(m.reached) && gaps.length && Math.max(...gaps) <= handsRun.most) m.reached = Number(clock) - m.from;
    const judged = Number(clock) >= m.from + HandsAfter || (who === 'joiner' && !Number.isNaN(m.reached));
    if (!judged) m.first = Math.max(m.first, ...gaps);
    else {
      m.n++;
      m.gap = Math.max(m.gap, ...gaps);
      if (goL !== undefined) m.going.push(Math.max(Number(goL), Number(goR)));
    }
    most.set(key, m);
  }
  const pictures = linesOf(logs.host).filter((l) => /NET HANDS a picture: /.test(l)).map((l) => /a picture: (\S+)/.exec(l)[1]);
  const off = (m) => held.most !== undefined && m.gap > held.most;
  const lines = [...most.values()].map((m) => `${said} ${m.held}, ${m.who === 'host' ? "the joiner's body as the host sees it" : "the joiner's own body"}: at most ${f(m.gap, 2)} m from the grip over ${m.n} moments from ${m.who === 'host' ? `${HandsAfter} s after taking hold` : `when it reached the grip, ${HandsAfter} s after taking hold at the latest`} (${f(m.first, 2)} m as it took hold and stepped to it; ${Number.isNaN(m.reached) ? 'the grip never reached' : `on the grip ${f(m.reached, 1)} s after`})${m.going.length ? `, its hands going ${f(m.going.reduce((a, b) => a + b, 0) / m.going.length, 2)} m a second of real time on average` : ''}${off(m) ? `: FAIL, over ${held.most} m` : ''}`);
  for (const h of held.holds ?? []) for (const who of ['host', 'joiner']) {
    const m = most.get(`${h}|${who}`);
    if (!m || m.n === 0) lines.push(`${said} FAIL, ${h} never held a second on the ${who === 'host' ? "host's copy" : "joiner's own"}`);
  }
  if (held.done && !linesOf(logs.client).some((l) => l.includes(held.done))) lines.push(`${said} FAIL, the joiner never finished its holds (no "lets go: done")`);
  lines.push(`${said} pictures ${pictures.join(', ') || 'none'}`);
  const dips = { host: [], joiner: [] };
  for (const l of [...linesOf(logs.host), ...linesOf(logs.client)]) {
    const m = /NET HANDS clock=([\d.]+) (host|joiner) sees the joiner's bucket dip (\d+) times in a second/.exec(l);
    if (m) dips[m[2]].push(Number(m[3]));
  }
  if (dips.host.length || dips.joiner.length) {
    const mean = (a) => (a.length ? a.reduce((x, y) => x + y, 0) / a.length : NaN);
    const h = mean(dips.host), j = mean(dips.joiner);
    lines.push(`${said} the bucket bailing dips ${f(j, 2)} times a second on the joiner's own body (${dips.joiner.join(' ')}), ${f(h, 2)} on the body the host sees (${dips.host.join(' ')}): ${Math.abs(h - j) <= 1 && h > 0 ? 'within one' : 'NOT within one, FAIL'}`);
  }
  return lines;
}

export function sandHands(logs) {
  const lines = [];
  for (const who of ['joiner', 'host']) {
    const rows = linesOf(who === 'host' ? logs.host : logs.client).map((l) => /NET SAND clock=(\d+) (host|joiner): the joiner (digging|not digging), the sand moved (\S+) cm3 deepest (\S+) highest (\S+)/.exec(l)).filter(Boolean);
    if (!rows.length) { lines.push(`sand hands: FAIL, no NET SAND lines from the ${who}`); continue; }
    const digging = rows.filter((r) => r[3] === 'digging');
    const last = rows[rows.length - 1];
    const from = digging.length ? Number(digging[0][4]) : NaN;
    const held = digging.map((r) => Number(r[4]) - from);
    lines.push(`sand hands, the ${who}'s copy: the joiner seen down at the sand in ${digging.length} of ${rows.length} seconds; from when it knelt the sand's total ${Math.min(...held).toFixed(1)} to ${Math.max(...held).toFixed(1)} cm3 (a handful in the hand is -500), at the end ${(Number(last[4]) - from).toFixed(1)}; at the end the deepest ${last[5]} m and the highest ${last[6]} m`);
  }
  const said = linesOf(logs.client).filter((l) => /NET SAND the joiner /.test(l)).map((l) => l.replace(/.*NET SAND the joiner /, ''));
  lines.push(`sand hands: the joiner ${said.filter((w) => !/closes|carries|stops|opens|goes back|rests/.test(w)).join('; ')}`);
  return lines;
}

export const RestMost = { agree: 0.9, eyes: 0.1 };

export function rest(logs) {
  const pose = (t) => { const [p, edge, eyes] = t.split(','); return { p, edge, eyes: parseFloat(eyes) }; };
  const rowsOf = (text) => new Map(linesOf(text).map((l) => /NET REST clock=([\d.]+) \w+ has the joiner (\S+) and the host (\S+)/.exec(l)).filter(Boolean).map((m) => [m[1], { joiner: pose(m[2]), host: pose(m[3]) }]));
  const onHost = rowsOf(logs.host), onJoiner = rowsOf(logs.client);
  const said = [...linesOf(logs.client), ...linesOf(logs.host)].filter((l) => /NET REST the (joiner|host) is /.test(l)).map((l) => /NET REST (the \w+ is .*)$/.exec(l)[1]);
  const pictures = [...linesOf(logs.client), ...linesOf(logs.host)].filter((l) => /NET REST a picture: /.test(l)).map((l) => /a picture: (\S+)/.exec(l)[1]);
  if (!said.length) return ['rest: FAIL, nobody rested'];
  const lines = [`rest: ${said.join('; ')}`];
  for (const who of ['joiner', 'host']) {
    let both = 0, agree = 0, apart = 0;
    const poses = new Set();
    for (const [clock, j] of onJoiner) {
      const h = onHost.get(clock);
      if (!h) continue;
      both++;
      const a = j[who], b = h[who];
      poses.add(`${a.p}${a.edge === 'edge' ? ' on the edge' : ''}`);
      if (a.p === b.p && a.edge === b.edge) {
        agree++;
        apart = Math.max(apart, Math.abs(a.eyes - b.eyes));
      }
    }
    const off = both === 0 || agree < both * RestMost.agree || apart > RestMost.eyes;
    lines.push(`rest: the ${who}'s pose, at ${both} moments of the shared clock on both machines: the same pose and edge at ${agree}, the eyes' height over the feet at most ${f(apart, 2)} m apart where they agreed (it was ${[...poses].join(', ')})${off ? `: FAIL, under ${RestMost.agree * 100}% the same or over ${RestMost.eyes} m apart` : ''}`);
  }
  lines.push(`rest: pictures ${pictures.join(', ') || 'none'}`);
  return lines;
}

export function hurry(logs) {
  const rowsOf = (text) => new Map(linesOf(text).map((l) => /NET HURRY clock=([\d.]+) \w+ times=([\d.]+) raft=\(([-\d.]+),([-\d.]+),([-\d.]+)\) (\w+)(?: lift=([\d.]+) stretch=([\d.]+))?/.exec(l)).filter(Boolean).map((m) => [m[1], { times: parseFloat(m[2]), raft: [3, 4, 5].map((i) => parseFloat(m[i])), pose: m[6], lift: m[7] ? parseFloat(m[7]) : NaN, stretch: m[8] ? parseFloat(m[8]) : NaN }]));
  const onHost = rowsOf(logs.host), onJoiner = rowsOf(logs.client);
  if (!onHost.size || !onJoiner.size) return ['hurry: FAIL, no NET HURRY lines'];
  let liftBoth = 0, liftAgree = 0, liftTop = 1, stretchTop = 1;
  for (const [clock, j] of onJoiner) {
    const h = onHost.get(clock);
    if (!h || Number.isNaN(h.lift) || Number.isNaN(j.lift)) continue;
    liftBoth++;
    if (Math.abs(h.lift - j.lift) < 0.005 && Math.abs(h.stretch - j.stretch) < 0.03) liftAgree++;
    liftTop = Math.max(liftTop, h.lift, j.lift);
    stretchTop = Math.max(stretchTop, h.stretch, j.stretch);
  }
  const shows = liftBoth ? [`hurry: how it shows, at ${liftBoth} moments on both machines: the same pitch lift and stretch at ${liftAgree}; the most ${f(liftTop, 3)} times the pitch and ${f(stretchTop, 2)} times the wake and wind lines`] : [];
  const said = linesOf(logs.host).filter((l) => /HURRY (at the top|stopped)/.test(l)).map((l) => /(HURRY .*)$/.exec(l)[1]);
  let both = 0, agree = 0, apart = 0, top = 1;
  for (const [clock, j] of onJoiner) {
    const h = onHost.get(clock);
    if (!h) continue;
    both++;
    if (Math.abs(h.times - j.times) < 0.01) agree++;
    top = Math.max(top, h.times, j.times);
    apart = Math.max(apart, Math.hypot(...h.raft.map((x, i) => x - j.raft[i])));
  }
  const last = [...onJoiner.values()].pop();
  const toldOf = (text) => linesOf(text).map((l) => /HURRY told: (\w+)/.exec(l)?.[1]).filter(Boolean);
  const toldHost = toldOf(logs.host), toldJoiner = toldOf(logs.client);
  return [
    `hurry: the host ${said.join('; ') || 'never hurried: FAIL'}`,
    `hurry: told on the host ${toldHost.join(', ') || 'nothing'}; on the joiner ${toldJoiner.join(', ') || 'nothing'}${toldHost.join() === toldJoiner.join() ? ' (the same)' : ' (NOT the same, FAIL)'}`,
    `hurry: at ${both} moments of the shared clock on both machines: the same multiplier at ${agree}, the most ${f(top, 2)} times; the raft at most ${f(apart, 2)} m apart`,
    `hurry: at the end the joiner has the game at ${f(last.times, 2)} times`,
    ...shows,
  ];
}

export function villageFire(logs) {
  const rowsOf = (text) => new Map(linesOf(text).map((l) => /NET VILLAGE FIRE clock=(\d+) \w+ (.+?) hash=(\w+) burning=(\d+) burnt=(\d+) roofGone=(\w+) fire=(-?\d+)/.exec(l)).filter(Boolean).map((m) => [m[1], { hut: m[2], hash: m[3], burning: +m[4], burnt: +m[5], roofGone: m[6] === 'True', fire: +m[7] }]));
  const h = rowsOf(logs.host), j = rowsOf(logs.client);
  if (!h.size || !j.size) return ['villagefire: FAIL, no NET VILLAGE FIRE lines'];
  const clocks = [...h.keys()].filter((c) => j.has(c)).sort((a, b) => a - b);
  const lit = clocks.filter((c) => h.get(c).fire >= 0);
  const same = lit.filter((c) => h.get(c).hash === j.get(c).hash).length;
  const last = clocks[clocks.length - 1];
  const at = (s) => { const c = lit.find((k) => h.get(k).fire >= s); return c ? `${s} s: ${h.get(c).hash === j.get(c).hash ? 'the same' : 'not the same'} (burning ${h.get(c).burning} and ${j.get(c).burning}, burnt ${h.get(c).burnt} and ${j.get(c).burnt}, the roof gone ${h.get(c).roofGone} and ${j.get(c).roofGone})` : `${s} s: not reached`; };
  return [
    ...linesOf(logs.host + logs.client).filter((l) => /NET VILLAGE FIRE the /.test(l)).map((l) => `villagefire: ${/(NET VILLAGE FIRE the .*)$/.exec(l)[1]}`),
    `villagefire: ${h.get(last).hut}, host and joiner: ${at(10)}; ${at(60)}; ${at(120)}`,
    `villagefire: from the fire on, the hut's patches the same on both machines at ${same} of ${lit.length} moments of the shared clock (the rest a send behind)`,
    `villagefire: at the end (${last}): host burnt ${h.get(last).burnt}, roof gone ${h.get(last).roofGone}; joiner burnt ${j.get(last).burnt}, roof gone ${j.get(last).roofGone}; ${h.get(last).hash === j.get(last).hash ? 'the same' : 'NOT the same, FAIL'}`,
  ];
}

export const FireBehindPatches = 10, FireBehindShare = 0.05;

export function fire(logs) {
  const rowsOf = (text) => new Map(linesOf(text).map((l) => /NET FIRE clock=(\d+) \w+ hash=(\w+) burning=(\d+) sent=(\d+) taken=(\d+) fire=(-?\d+)/.exec(l)).filter(Boolean).map((m) => [m[1], { hash: m[2], burning: +m[3], sent: +m[4], taken: +m[5], fire: +m[6] }]));
  const h = rowsOf(logs.host), j = rowsOf(logs.client);
  if (!h.size || !j.size) return ['fire: FAIL, no NET FIRE lines'];
  const clocks = [...h.keys()].filter((c) => j.has(c)).sort((a, b) => a - b);
  const burning = clocks.filter((c) => h.get(c).fire >= 0);
  const same = burning.filter((c) => h.get(c).hash === j.get(c).hash).length;
  const stepsOf = (text) => new Map(linesOf(text).map((l) => /NET FIRE step=(\d+) \w+ hash=(\w+) burning=(\d+)/.exec(l)).filter(Boolean).map((m) => [m[1], { hash: m[2], burning: +m[3] }]));
  const hs = stepsOf(logs.host), js = stepsOf(logs.client);
  const both = [...hs.keys()].filter((k) => js.has(k) && hs.get(k).burning > 0);
  const agree = both.filter((k) => hs.get(k).hash === js.get(k).hash).length;
  const aSendBehind = (a, b) => both.length > 0 && agree === both.length && Math.abs(a.burning - b.burning) <= Math.max(FireBehindPatches, FireBehindShare * a.burning);
  const seen = (a, b) => (a.hash === b.hash ? 'the same' : aSendBehind(a, b) ? 'a send behind' : 'NOT the same, FAIL');
  const at = (s) => { const c = burning.find((k) => h.get(k).fire >= s); return c ? `${s} s: ${seen(h.get(c), j.get(c))} (${h.get(c).burning} burning on the host, ${j.get(c).burning} on the joiner)` : `${s} s: not reached`; };
  const first = burning[0], last = burning[burning.length - 1];
  const secs = first && last ? Math.max(1, +last - +first) : 1;
  const sent = last ? h.get(last).sent - (first ? h.get(first).sent : 0) : 0;
  const most = Math.max(0, ...burning.map((c) => h.get(c).burning));
  const near500 = burning.filter((c, i) => i > 0 && h.get(c).burning >= 300 && h.get(c).burning <= 800);
  const rate500 = near500.length ? Math.round(near500.reduce((a, c) => { const i = burning.indexOf(c); return a + h.get(c).sent - h.get(burning[i - 1]).sent; }, 0) / near500.length) : -1;
  return [
    `fire: at the same patch step on both machines (every 40th, while it burned): the same hash at ${agree} of ${both.length}`,
    `fire: bytes a second sent while 300 to 800 burned: ${rate500 < 0 ? 'not seen' : rate500}`,
    ...linesOf(logs.host + logs.client).filter((l) => /NET FIRE the /.test(l)).map((l) => `fire: ${/(NET FIRE the .*)$/.exec(l)[1]}`),
    `fire: while it burned, at ${burning.length} moments of the shared clock the patches' hash the same on both machines at ${same} (the rest a send behind)`,
    `fire: ${at(30)}; ${at(60)}; ${at(120)}`,
    `fire: the host sent ${sent} bytes over ${secs} s of fire, ${Math.round(sent / secs)} a second, the most burning ${most}`,
  ];
}

export function chart(logs) {
  const rowsOf = (text) => new Map(linesOf(text).map((l) => /NET CHART clock=(\d+) \w+ hash=(\w+) length=(\d+) islands=(\d+) redraws=(\d+) held=(\w+) other=(\w+)/.exec(l)).filter(Boolean).map((m) => [m[1], { hash: m[2], length: +m[3], islands: +m[4], held: m[6] === 'True', other: m[7] === 'True' }]));
  const h = rowsOf(logs.host), j = rowsOf(logs.client);
  if (!h.size || !j.size) return ['chart: FAIL, no NET CHART lines'];
  const clocks = [...h.keys()].filter((c) => j.has(c));
  const same = clocks.filter((c) => h.get(c).hash === j.get(c).hash).length;
  const both = clocks.filter((c) => h.get(c).held && j.get(c).held);
  const seen = both.filter((c) => h.get(c).other && j.get(c).other).length;
  const lastH = h.get(clocks[clocks.length - 1]), lastJ = j.get(clocks[clocks.length - 1]);
  return [
    ...linesOf(logs.host + logs.client).filter((l) => /NET CHART the /.test(l)).map((l) => `chart: ${/(NET CHART the .*)$/.exec(l)[1]}`),
    `chart: at ${clocks.length} moments of the shared clock the two machines had the same chart's text at ${same} (the rest within a send of it)`,
    `chart: both holding it at ${both.length} moments; each seeing the other hold it at ${seen} of them`,
    `chart: at the end the host ${lastH.islands} islands, ${lastH.length} characters; the joiner ${lastJ.islands} islands, ${lastJ.length} characters`,
  ];
}

export function games(logs) {
  const lines = (text) => linesOf(text);
  const steps = lines(logs.host + logs.client).filter((l) => /NET GAMES the /.test(l)).map((l) => /(NET GAMES the .*)$/.exec(l)[1]);
  const said = lines(logs.host).filter((l) => /^(POST |BELL )/.test(l.replace(/^.*?(POST |BELL )/, '$1'))).map((l) => l.replace(/^.*?((POST|BELL) )/, '$1'));
  const last = (text) => lines(text).filter((l) => l.includes('NET GAMES clock=')).pop() ?? '(none)';
  return [
    ...steps.map((l) => `games: ${l}`),
    ...said.map((l) => `games: the host: ${l}`),
    `games: the host at the end: ${last(logs.host).replace(/^.*NET GAMES /, '')}`,
    `games: the joiner at the end: ${last(logs.client).replace(/^.*NET GAMES /, '')}`,
  ];
}

export function sleep(logs) {
  const rowsOf = (text) => new Map(linesOf(text).map((l) => /NET SLEEP clock=([\d.]+) world=([-\d.]+) hour=([\d.]+) pose=(\w+) passing=(\w+) pace=([\d.]+) stopped=(\w+)/.exec(l)).filter(Boolean).map((m) => [m[1], { world: parseFloat(m[2]), hour: parseFloat(m[3]), pose: m[4], passing: m[5] === 'True', pace: parseFloat(m[6]), stopped: m[7] }]));
  const onHost = rowsOf(logs.host), onJoiner = rowsOf(logs.client);
  if (!onHost.size || !onJoiner.size) return ['sleep: FAIL, no NET SLEEP lines'];
  const said = linesOf(logs.host + logs.client).filter((l) => /NET SLEEP the |PASSING /.test(l)).map((l) => /((NET SLEEP the|PASSING) .*)$/.exec(l)[1]);
  const clocks = [...onHost.keys()].filter((c) => onJoiner.has(c)).sort((a, b) => parseFloat(a) - parseFloat(b));
  const span = (rows, test) => {
    let real = 0, world = 0, n = 0;
    for (let i = 1; i < clocks.length; i++) {
      const a = clocks[i - 1], b = clocks[i];
      if (!test(onHost.get(a), onJoiner.get(a)) || !test(onHost.get(b), onJoiner.get(b))) continue;
      real += parseFloat(b) - parseFloat(a);
      world += onHost.get(b).world - onHost.get(a).world;
      n++;
    }
    return n ? { real, world } : null;
  };
  const one = span(onHost, (h, j) => j.pose === 'Lying' && h.pose !== 'Lying');
  const both = span(onHost, (h, j) => h.pose === 'Lying' && j.pose === 'Lying' && h.passing);
  let hourApart = 0;
  for (const c of clocks) {
    const d = Math.abs(onHost.get(c).hour - onJoiner.get(c).hour);
    hourApart = Math.max(hourApart, Math.min(d, 24 - d));
  }
  const stand = clocks.find((c, i) => i > 0 && onHost.get(clocks[i - 1]).passing && !onHost.get(c).passing);
  const stood = linesOf(logs.host).map((l) => /NET SLEEP the host stands at ([\d.]+) h, world=([-\d.]+)/.exec(l)).find(Boolean);
  const after = stand ? clocks.filter((c) => parseFloat(c) >= parseFloat(stand)).slice(0, 3).map((c) => `${c} s: host ${f(onHost.get(c).hour, 3)} h, joiner ${f(onJoiner.get(c).hour, 3)} h`) : [];
  return [
    ...said.map((l) => `sleep: ${l}`),
    `sleep: one lying, one standing: ${one ? `the world ran ${f(one.world, 1)} s in ${f(one.real, 1)} s of the shared clock` : 'not seen'}`,
    `sleep: both lying: ${both ? `the world ran ${f(both.world, 1)} s in ${f(both.real, 1)} s of the shared clock (${f(both.world / Math.max(both.real, 0.5), 1)} times)` : 'it never passed: FAIL'}`,
    `sleep: the host stood${stood ? ` at ${stood[1]} h` : ''}; passing ended by ${stand ?? '(never)'} s of the shared clock: ${after.join('; ')}`,
    `sleep: at ${clocks.length} moments of the shared clock the two machines' hours at most ${f(hourApart, 3)} h apart`,
  ];
}

export function own(logs) {
  const rowsOf = (text) => new Map(linesOf(text).map((l) => /NET OWN clock=([\d.]+) \w+ a=\(([\-\d.]+),([\-\d.]+),([\-\d.]+)\) b=\(([\-\d.]+),([\-\d.]+),([\-\d.]+)\) shown=(\d)(\d) apart=([\d.]+) on=(\S+)/.exec(l)).filter(Boolean).map((m) => [m[1], { a: [2, 3, 4].map((i) => parseFloat(m[i])), b: [5, 6, 7].map((i) => parseFloat(m[i])), shown: m[8] + m[9], apart: parseFloat(m[10]), on: m[11] }]));
  const onHost = rowsOf(logs.host), onJoiner = rowsOf(logs.client);
  if (!onHost.size || !onJoiner.size) return ['own: FAIL, no NET OWN lines'];
  let both = 0, apartA = 0, apartB = 0, widest = 0, still = 0, stillApart = 0, was = null;
  for (const [clock, j] of onJoiner) {
    const h = onHost.get(clock);
    if (!h || h.shown !== '11' || j.shown !== '11') continue;
    both++;
    const da = Math.hypot(...h.a.map((x, i) => x - j.a[i])), db = Math.hypot(...h.b.map((x, i) => x - j.b[i]));
    apartA = Math.max(apartA, da);
    apartB = Math.max(apartB, db);
    widest = Math.max(widest, h.apart);
    if (was && Math.hypot(h.a[0] - was.a[0], h.a[2] - was.a[2]) < 0.25 && Math.hypot(h.b[0] - was.b[0], h.b[2] - was.b[2]) < 0.25) {
      still++;
      stillApart = Math.max(stillApart, da, db);
    }
    was = h;
  }
  const said = linesOf(logs.host).concat(linesOf(logs.client)).filter((l) => /NET OWN (the|met|after the load|back aboard|\d+ m apart|a picture)/.test(l)).map((l) => /NET OWN (.*)$/.exec(l)[1]);
  const lastHost = [...onHost.values()].pop(), lastJoiner = [...onJoiner.values()].pop();
  return [
    `own: ${said.join('; ')}`,
    `own: at ${both} moments of the shared clock with both rafts out on both machines: the host's raft at most ${f(apartA, 2)} m apart, the joiner's ${f(apartB, 2)} m; the two rafts at most ${f(widest, 0)} m from each other`,
    `own: at ${still} of those moments both rafts were all but still (under 0.25 m in half a second): there at most ${f(stillApart, 2)} m apart on the two machines`,
    `own: at the end the host is on ${lastHost.on} and the joiner on ${lastJoiner.on}, the rafts ${f(lastHost.apart, 0)} m apart`,
  ];
}

export const Flicker = { turns: 4, most: 0.05 };

export function dockRows(text) {
  const rows = [];
  for (const l of linesOf(text)) {
    const m = /NET DOCK clock=([\d.]+) (\w+) on=(\S+)((?: \| raft\d .*)+)$/.exec(l);
    if (!m) continue;
    const rafts = m[4].split(' | ').filter(Boolean).map((part) => {
      const r = /raft(\d) at=\(([-\d.]+),([-\d.]+),([-\d.]+)\) stowed=(\d) post=(-?\d+) resting=(\d) kinematic=(\d) remote=(\d) crew=(\d+) owner=(\S+) path=([\d.]+) net=([\d.]+) most=([\d.]+) turns=(\d+)/.exec(part);
      return r && { raft: +r[1], at: [2, 3, 4].map((i) => parseFloat(r[i])), stowed: r[5] === '1', post: +r[6], resting: r[7] === '1', kinematic: r[8] === '1', remote: r[9] === '1', crew: +r[10], owner: r[11], path: parseFloat(r[12]), net: parseFloat(r[13]), most: parseFloat(r[14]), turns: +r[15] };
    }).filter(Boolean);
    rows.push({ clock: parseFloat(m[1]), who: m[2], on: m[3], rafts });
  }
  return rows;
}

export const flickers = (r) => !r.stowed && r.turns >= Flicker.turns && r.most > Flicker.most;

export const dockRun = {
  over: 'NET DOCK over',
  story: [
    ['the first joiner strikes the bell', /joiner1 strikes the bell$/],
    ['the second strikes while the berth is taken', /joiner2 strikes the bell while the berth is taken$/],
    ['the second takes the raft', /joiner2 boards Own raft \d at the berth and casts it off$/],
    ['the host tows it off', /the host tows Own raft \d /],
    ['the first strikes again', /joiner1 strikes the bell again, the berth empty$/],
    ['the first takes the second raft', /joiner1 boards Own raft \d at the berth and casts it off$/],
  ],
};

export function dockStory(logs) {
  const said = Object.entries(logs).map(([k, text]) => [k, linesOf(text).map((l) => /NET DOCK ((?!clock=).*)$/.exec(l)?.[1]).filter(Boolean)]);
  const not = dockRun.story.filter(([, says]) => !said.some(([, ls]) => ls.some((l) => says.test(l)))).map(([what]) => what);
  const deaf = said.filter(([, ls]) => !ls.some((l) => /heard the bell rung 2 times and flat 1$/.test(l))).map(([k]) => k);
  if (!not.length && !deaf.length) return 'dock: the story was played whole: the bell rung twice and flat once on every copy, both rafts taken, the first towed off';
  return `dock: FAIL, the story was not played whole${not.length ? `; not done: ${not.join(', ')}` : ''}${deaf.length ? `; the bell not heard rung twice and flat once on ${deaf.join(', ')}` : ''}`;
}

export function dock(logs) {
  const lines = [dockStory(logs)];
  const all = Object.entries(logs).map(([k, text]) => [k, dockRows(text)]).filter(([, rows]) => rows.length);
  if (!all.length) return ['dock: FAIL, no NET DOCK lines'];
  for (const [k, rows] of all) {
    const who = rows[0].who;
    const per = new Map();
    for (const row of rows)
      for (const r of row.rafts) {
        const p = per.get(r.raft) ?? { moments: 0, flicker: 0, mostStep: 0, mostTurns: 0, moored: 0, first: null };
        if (!r.stowed) p.moments++;
        if (r.post >= 0) p.moored++;
        if (flickers(r)) { p.flicker++; p.first ??= row.clock; }
        p.mostStep = Math.max(p.mostStep, r.most);
        p.mostTurns = Math.max(p.mostTurns, r.turns);
        per.set(r.raft, p);
      }
    for (const [raft, p] of [...per].sort((a, b) => a[0] - b[0]))
      lines.push(`dock: ${who} (${k}): own raft ${raft} out ${p.moments} half-seconds, ${p.moored} of them tied at the dock; flickering (turned back ${Flicker.turns}+ times in half a second, a step over ${Flicker.most} m) in ${p.flicker}${p.first !== null ? ` from clock ${p.first}` : ''}; its largest step in a frame ${f(p.mostStep, 3)} m, most turns ${p.mostTurns}`);
    const end = rows.at(-1);
    lines.push(`dock: ${who} at the end on ${end.on}; ${end.rafts.map((r) => `raft ${r.raft} ${r.stowed ? 'stowed' : `at (${f(r.at[0], 1)}, ${f(r.at[2], 1)})${r.post >= 0 ? ` tied to ${r.post}` : ''}, ${r.crew} aboard, owner ${r.owner}${r.resting ? ', resting' : ''}${r.kinematic ? ', kinematic' : ''}`}`).join('; ')}`);
  }
  const host = all.find(([k]) => k === 'host')?.[1] ?? [];
  for (const [k, rows] of all.filter(([key]) => key !== 'host')) {
    let n = 0, worst = 0;
    const byClock = new Map(host.map((r) => [r.clock, r]));
    for (const row of rows) {
      const h = byClock.get(row.clock);
      if (!h) continue;
      for (const r of row.rafts) {
        const hr = h.rafts.find((x) => x.raft === r.raft);
        if (!hr || hr.stowed || r.stowed || hr.path > 2 || r.path > 2) continue;
        n++;
        worst = Math.max(worst, Math.hypot(r.at[0] - hr.at[0], r.at[2] - hr.at[2]));
      }
    }
    lines.push(`dock: ${rows[0].who} (${k}) against the host, at ${n} raft-moments where both had a raft out and moving under 2 m in half a second: at most ${f(worst, 2)} m apart`);
  }
  const said = [];
  for (const [, text] of Object.entries(logs)) for (const l of linesOf(text)) { const m = /NET DOCK ((?!clock=).*)$/.exec(l); if (m) said.push(m[1]); }
  lines.unshift(`dock: ${said.join('; ')}`);
  return lines;
}

export function haul(logs) {
  const rowsOf = (text) => new Map(linesOf(text).map((l) => /NET HAUL clock=([\d.]+) \w+ log=(\w+),(-?\d+),(-?\d+) at=\(([-\d.]+),([-\d.]+),([-\d.]+)\) raft=\(([-\d.]+),([-\d.]+)\) pace=([\d.]+)/.exec(l)).filter(Boolean).map((m) => [m[1], { state: m[2], who: +m[3], slot: +m[4], at: [5, 6, 7].map((i) => parseFloat(m[i])), raft: [8, 9].map((i) => parseFloat(m[i])), pace: parseFloat(m[10]) }]));
  const onHost = rowsOf(logs.host), onJoiner = rowsOf(logs.client);
  if (!onHost.size || !onJoiner.size) return ['haul: FAIL, no NET HAUL lines'];
  const steps = (text, who) => linesOf(text).filter((l) => new RegExp(`NET HAUL ${who} `).test(l) && !/clock=/.test(l)).map((l) => new RegExp(`NET HAUL ${who} (.*)$`).exec(l)[1]);
  const said = [...linesOf(logs.host)].filter((l) => /TIMBER \d+ /.test(l)).map((l) => /(TIMBER \d+ .*)$/.exec(l)[1]);
  let both = 0, agree = 0, apart = 0, lifted = 0, liftedApart = 0;
  for (const [clock, j] of onJoiner) {
    const h = onHost.get(clock);
    if (!h) continue;
    both++;
    if (h.state === j.state && h.who === j.who && h.slot === j.slot) agree++;
    const d = Math.hypot(...h.at.map((x, i) => x - j.at[i]));
    if (h.state === j.state) apart = Math.max(apart, d);
    if (h.state === 'Held' && h.slot >= 0) { lifted++; liftedApart = Math.max(liftedApart, d); }
  }
  const paces = (rows) => [...new Set([...rows.values()].map((r) => r.pace.toFixed(2)))].join(', ');
  return [
    `haul: the host ${steps(logs.host, 'host').join('; ')}`,
    `haul: the joiner ${steps(logs.client, 'joiner').join('; ')}`,
    `haul: ${said.join('; ') || 'nothing taken: FAIL'}`,
    `haul: at ${both} moments of the shared clock on both machines: the same state and holders at ${agree}; the log at most ${f(apart, 2)} m apart where they agreed on its state (lifted by both at ${lifted} moments, at most ${f(liftedApart, 2)} m apart)`,
    `haul: the paces the host had ${paces(onHost)}; the joiner ${paces(onJoiner)}`,
  ];
}

export function canoe(logs) {
  const rowsOf = (text) => new Map(linesOf(text).map((l) => /NET CANOE clock=([\d.]+) \w+ step=(\w+) share=([\d.]+) timber=(\d+) resin=(\d+) canoe=(\w+) at=\(([-\d.]+),([-\d.]+)\)/.exec(l)).filter(Boolean).map((m) => [m[1], { step: m[2], share: parseFloat(m[3]), timber: +m[4], resin: +m[5], canoe: m[6], at: [parseFloat(m[7]), parseFloat(m[8])] }]));
  const onHost = rowsOf(logs.host), onJoiner = rowsOf(logs.client);
  if (!onHost.size || !onJoiner.size) return ['canoe: FAIL, no NET CANOE lines'];
  const did = linesOf(logs.host).filter((l) => /NET CANOE host /.test(l)).map((l) => /NET CANOE host (.*)$/.exec(l)[1]);
  let both = 0, agree = 0, apart = 0;
  const steps = new Set();
  for (const [clock, j] of onJoiner) {
    const h = onHost.get(clock);
    if (!h) continue;
    both++;
    steps.add(h.step);
    if (h.step === j.step && h.timber === j.timber && h.resin === j.resin && h.canoe === j.canoe) agree++;
    if (h.canoe === 'afloat' && j.canoe === 'afloat') apart = Math.max(apart, Math.hypot(h.at[0] - j.at[0], h.at[1] - j.at[1]));
  }
  const last = [...onJoiner.values()].pop();
  return [
    `canoe: the host ${did.join('; ')}`,
    `canoe: at ${both} moments of the shared clock on both machines: the same step, timber, resin and canoe at ${agree} (steps seen: ${[...steps].join(', ')}); the canoe afloat at most ${f(apart, 2)} m apart`,
    `canoe: at the end the joiner sees ${last.step} with the canoe ${last.canoe}`,
  ];
}

export function skips(logs) {
  const after = linesOf(logs.host).map((l) => /NET SKIPS after (.+?): the joiner ([\d.]+) m from the host; (.*)$/.exec(l)).filter(Boolean);
  if (!after.length) return ['skips: FAIL, no NET SKIPS lines'];
  const most = Math.max(...after.map((m) => +m[2]));
  return [...after.map((m) => `skips: after ${m[1]}: ${m[2]} m apart; ${m[3]}`), `skips: at most ${f(most, 1)} m apart after a Debug jump (under 5: ${most < 5 ? 'yes' : 'NO'})`];
}

export function shipRow(logs) {
  const re = /NET SHIPROW clock=([\d.]+) (\w+) ship=(\w+) alongside=(\d) speed=([-\d.]+) port=([-\d.]+) starboard=([-\d.]+) stroke=([\d.]+) sweep=([-\d.]+)/;
  const rowsOf = (text) => new Map(linesOf(text).map((l) => re.exec(l)).filter(Boolean).map((m) => [m[1], { laid: m[3] === 'laid', speed: +m[5], port: +m[6], starboard: +m[7], stroke: +m[8], sweep: +m[9] }]));
  const onHost = rowsOf(logs.host), onJoiner = rowsOf(logs.client);
  if (!onHost.size || !onJoiner.size) return ['shiprow: FAIL, no NET SHIPROW lines'];
  const did = linesOf(logs.host).filter((l) => /NET SHIPROW host /.test(l)).map((l) => /NET SHIPROW host (.*)$/.exec(l)[1]);
  const median = (a) => { const b = [...a].sort((x, y) => x - y); return b.length ? b[Math.floor(b.length / 2)] : NaN; };
  let both = 0, rowed = 0, effortsApart = 0;
  const speedApart = [], sweepApart = [], ahead = [], astern = [];
  for (const [clock, j] of onJoiner) {
    const h = onHost.get(clock);
    if (!h || !h.laid || !j.laid) continue;
    both++;
    if (Math.abs(h.port) < 0.01 && Math.abs(h.starboard) < 0.01) continue;
    rowed++;
    effortsApart = Math.max(effortsApart, Math.abs(h.port - j.port), Math.abs(h.starboard - j.starboard));
    speedApart.push(Math.abs(h.speed - j.speed));
    sweepApart.push(Math.abs(h.sweep - j.sweep));
    if (h.port > 0.5) ahead.push(h.speed); else if (h.port < -0.5) astern.push(h.speed);
  }
  const tail = (a) => a.slice(Math.floor(a.length / 2));
  const mean = (a) => (a.length ? a.reduce((x, y) => x + y, 0) / a.length : NaN);
  const kn = (x) => f(x * 1.944, 2);
  return [
    `shiprow: the host ${did.join('; ')}`,
    `shiprow: at ${both} moments of the shared clock on both machines, rowed at ${rowed}: the oars' efforts at most ${f(effortsApart, 2)} apart; her speed ${kn(median(speedApart))} kn apart in the median (${kn(Math.max(0, ...speedApart))} at most); the first oar's sweep ${f(median(sweepApart), 1)} degrees apart in the median (${f(Math.max(0, ...sweepApart), 1)} at most, of a stroke's ${f(2 * 22, 0)})`,
    `shiprow: rowed ahead, her speed over the second half ${kn(mean(tail(ahead)))} kn on the host, ${kn(mean(tail([...onJoiner.values()].filter((r) => r.port > 0.5).map((r) => r.speed))))} on the joiner; backed, ${kn(mean(tail(astern)))} kn on the host`,
  ];
}

export function shipWheel(logs) {
  const re = /NET SHIPWHEEL clock=([\d.]+) (\w+) ship=(\w+) x=([-\d.]+) z=([-\d.]+) heading=([-\d.]+) sets=([\d.,]+) order=(-?\d+) tied=(\d) held=(\d)(?: nav=([-\d.]+) chart=(\d))?(?: oars=([-\d.]+),([-\d.]+) knots=([\d.]+))?/;
  const rowsOf = (text) => new Map(linesOf(text).map((l) => re.exec(l)).filter(Boolean).map((m) => [m[1], { laid: m[3] === 'laid', x: +m[4], z: +m[5], heading: +m[6], sets: m[7].split(',').map(Number), order: +m[8], tied: m[9] === '1', held: m[10] === '1', nav: m[11] === undefined ? -1 : +m[11], chart: m[12] === '1', oars: m[13] === undefined ? null : [+m[13], +m[14]], knots: m[15] === undefined ? null : +m[15] }]));
  const onHost = rowsOf(logs.host), onJoiner = rowsOf(logs.client);
  if (!onHost.size || !onJoiner.size) return ['shipwheel: FAIL, no NET SHIPWHEEL lines'];
  const did = linesOf(logs.client).filter((l) => /NET SHIPWHEEL joiner /.test(l)).map((l) => /NET SHIPWHEEL joiner (.*)$/.exec(l)[1]);
  let both = 0, placeApart = 0, headingApart = 0, setApart = 0, ordersApart = 0, mostSet = 0, castOff = false, navBoth = 0, navMost = 0, chartBoth = 0, rowedBoth = 0, oarsApart = 0, rowedKnots = 0;
  const orders = [];
  for (const [clock, j] of onJoiner) {
    const h = onHost.get(clock);
    if (!h || !h.laid || !j.laid) continue;
    both++;
    placeApart = Math.max(placeApart, Math.hypot(h.x - j.x, h.z - j.z));
    headingApart = Math.max(headingApart, Math.abs(((h.heading - j.heading + 540) % 360) - 180));
    setApart = Math.max(setApart, ...h.sets.map((v, i) => Math.abs(v - (j.sets[i] ?? 0))));
    if (h.order !== j.order) ordersApart++;
    mostSet = Math.max(mostSet, ...h.sets);
    if (!h.tied) castOff = true;
    if (orders.at(-1) !== h.order) orders.push(h.order);
    if (h.nav >= 0 && j.nav >= 0 && h.nav < 1.5) { navBoth++; navMost = Math.max(navMost, j.nav); if (h.chart && j.chart) chartBoth++; }
    if (h.oars && j.oars && h.oars[0] + h.oars[1] > 0.5) { rowedBoth++; oarsApart = Math.max(oarsApart, Math.abs(h.oars[0] - j.oars[0]), Math.abs(h.oars[1] - j.oars[1])); rowedKnots = Math.max(rowedKnots, h.knots ?? 0); }
  }
  const said = (o) => o < 0 ? 'no order' : `${o}%`;
  return [
    `shipwheel: the joiner ${did.join('; ')}`,
    `shipwheel: at ${both} moments of the shared clock on both machines: her place ${f(placeApart, 2)} m apart at most, her heading ${f(headingApart, 1)} degrees, her sails' set ${f(setApart, 2)}; the order apart at ${ordersApart} of them`,
    `shipwheel: the host's orders in turn: ${orders.map(said).join(', ')}; ${castOff ? 'cast off' : 'never cast off (FAIL)'}; her sails set ${f(mostSet, 2)} at the most`,
    `shipwheel: the host at the navigator's place (within 1.5 m) at ${navBoth} of them, the joiner seeing it there within ${f(navMost, 2)} m; both seeing it hold the chart at ${chartBoth}`,
    `shipwheel: her oars rowed on the host's stroke at the oar place (B371) at ${rowedBoth} of them, the two machines' efforts ${f(oarsApart, 2)} apart at most, her speed up to ${f(rowedKnots, 2)} knots; the host ${linesOf(logs.host).filter((l) => /NET SHIPWHEEL host /.test(l)).map((l) => /NET SHIPWHEEL host (.*)$/.exec(l)[1]).join('; ')}`,
  ];
}

export const KnockHelpedWithin = 8;
export const KnockComesTo = [25, 35];

export function knock(logs, ashore) {
  const joiner = linesOf(logs.client), host = linesOf(logs.host);
  const ups = joiner.map((l) => /NET KNOCK the joiner up: (\w+) after ([\d.]+) s down/.exec(l)).filter(Boolean).map((m) => ({ how: m[1], after: +m[2] }));
  const where = ashore ? 'ashore' : 'on the raft';
  const stood = joiner.some((l) => l.includes(ashore ? 'NET KNOCK the joiner stands ashore' : 'NET KNOCK the joiner stands on the raft'));
  const hostStood = host.some((l) => l.includes(ashore ? 'NET KNOCK the host stands ashore' : 'NET KNOCK the host stands on the raft'));
  const downLines = joiner.filter((l) => /NET KNOCK clock=[\d.]+ joiner: me lying/.test(l) && l.includes(' down '));
  const downAboard = downLines.filter((l) => l.includes('lying aboard')).length, downAshore = downLines.filter((l) => l.includes('lying ashore')).length;
  const closed = host.some((l) => l.includes('NET KNOCK the host closes a hand on the joiner'));
  const [helped, alone] = ups;
  const helpedOk = !!helped && helped.how === 'HelpedUp' && helped.after <= KnockHelpedWithin;
  const aloneOk = !!alone && alone.how === 'CameTo' && alone.after >= KnockComesTo[0] && alone.after <= KnockComesTo[1];
  const placeOk = stood && hostStood && (ashore ? downAshore > 0 && downAboard === 0 : true);
  const ok = helpedOk && aloneOk && placeOk && closed;
  const said = (u) => (u ? `${u.how} after ${f(u.after, 1)} s` : 'never up');
  return [
    `knock: both stood ${where}: ${stood && hostStood ? 'yes' : `NO (the joiner ${stood ? 'did' : 'did not'}, the host ${hostStood ? 'did' : 'did not'})`}${ashore ? `; the joiner's lines while down: ${downAshore} ashore, ${downAboard} aboard` : ''}`,
    `knock: the host ${closed ? 'closed a hand on the joiner' : 'NEVER closed a hand on the joiner'}; the joiner's first fall ${said(helped)} (helped up within ${KnockHelpedWithin} s meant), its second, alone, ${said(alone)} (came to in ${KnockComesTo[0]} to ${KnockComesTo[1]} s meant)`,
    ok ? `knock: a friend knocked down ${where} is helped up by a hand, and alone comes to` : `knock: FAIL (${[!placeOk ? `not both ${where}` : '', !closed ? 'no hand closed' : '', !helpedOk ? `the first fall was not helped up (${said(helped)})` : '', !aloneOk ? `the second fall did not come to alone (${said(alone)})` : ''].filter(Boolean).join('; ')})`,
  ];
}

export function joining(logs) {
  const joiner = linesOf(logs.client);
  const strikes = joiner.filter((l) => l.includes('NET JOINING the joiner strikes the gong while joining'));
  const worked = strikes.filter((l) => / worked here \(listening=True joined=False together=False crew=False keeper=True\)/.test(l)).length;
  const threw = strikes.filter((l) => / threw /.test(l));
  const joined = joiner.find((l) => l.includes('NET JOINING joined:')) ?? '';
  const joinedAsCrew = /joined: listening=True joined=True together=True crew=True keeper=False/.test(joined);
  const ok = strikes.length > 0 && worked === strikes.length && joinedAsCrew;
  return [
    `joining: while joining the joiner struck the gong ${strikes.length} times: ${worked} worked on its own machine as alone, ${threw.length} threw${threw.length ? ` (the first: ${threw[0].replace(/.*while joining: /, '')})` : ''}`,
    `joining: ${joined ? joined.replace(/.*NET JOINING /, '') : 'it NEVER said it joined'}`,
    ok ? 'joining: a joiner still joining plays as alone and sends nothing; once joined it is crew' : `joining: FAIL (${[!strikes.length ? 'no strike while joining (the host came before the joiner\'s gong was made?)' : '', worked !== strikes.length ? `${strikes.length - worked} strikes not worked as alone` : '', !joinedAsCrew ? 'not joined as crew' : ''].filter(Boolean).join('; ')})`,
  ];
}

export function version(logs, texts) {
  const said = (text) => linesOf(text).map((l) => /NET STATUS (.*)$/.exec(l)?.[1]).filter(Boolean);
  const host = said(logs.host), joiner = said(logs.client);
  const refusal = host.map((l) => /^A friend on Boat (.+?) could not join: you have (.+?)\. /.exec(l)).find(Boolean);
  const told = refusal && joiner.some((l) => l.includes(`Boat ${refusal[2]};`) && l.includes(`you have ${refusal[1]}.`));
  const together = Object.values(texts ?? {}).some((t) => raftRows(t).some((r) => r.players >= 2));
  const verdict = refusal && told && !together
    ? `version: the host refused the friend on ${refusal[1]} (it has ${refusal[2]}), the joiner was told both versions, and the two never played together`
    : `version: FAIL (${[refusal ? '' : 'the host never said it refused the older friend', refusal && !told ? 'the joiner was never told both versions' : '', together ? 'the two PLAYED TOGETHER on different versions' : ''].filter(Boolean).join('; ')})`;
  return [`version: the host said: ${host.join('; ') || 'nothing'}`, `version: the joiner said: ${joiner.join('; ') || 'nothing'}`, verdict];
}

export function world(logs, texts) {
  const said = (text) => linesOf(text).map((l) => /NET STATUS (.*)$/.exec(l)?.[1]).filter(Boolean);
  const host = said(logs.host), joiner = said(logs.client);
  const refused = host.some((l) => l.startsWith('A friend could not join: their game was started another way'));
  const told = joiner.some((l) => l.startsWith('You would not see the same world:') && l.includes('start Boat yourself with -nothing-new -people -island-plants'));
  const together = Object.values(texts ?? {}).some((t) => raftRows(t).some((r) => r.players >= 2));
  const verdict = refused && told && !together
    ? 'world: the host refused the friend whose game makes another world, the friend was told what differs and how to start the same, and the two never played together'
    : `world: FAIL (${[refused ? '' : 'the host never said it refused the friend', told ? '' : 'the friend was never told what differs and how to start the same', together ? 'the two PLAYED TOGETHER in two worlds' : ''].filter(Boolean).join('; ')})`;
  return [`world: the host said: ${host.join('; ') || 'nothing'}`, `world: the joiner said: ${joiner.join('; ') || 'nothing'}`, verdict];
}

export function pull(logs) {
  const pulled = linesOf(logs.host).some((l) => l.includes('NET PULL a crew mate out of the water'));
  const aboard = linesOf(logs.client).map((l) => /NET PULLED aboard the (.*)$/.exec(l)?.[1]).find(Boolean);
  const wrong = [!pulled && 'the host never pulled the friend', !aboard && 'the friend never came aboard'].filter(Boolean);
  return [wrong.length ? `pull: FAIL, ${wrong.join('; ')}` : `pull: the host pulled the friend out of the water, aboard the ${aboard}`];
}

export function city(logs) {
  const laidOf = (text) => linesOf(text).map((l) => /CITY laid: (\d+) streets .*?, (\d+) buildings \(/.exec(l)).filter(Boolean).map((m) => `${m[1]} streets, ${m[2]} buildings`).pop();
  const h = laidOf(logs.host), j = laidOf(logs.client);
  if (!h || !j) return [`city: FAIL, ${!h ? 'the host' : 'the joiner'} never laid the city`];
  return [h === j ? `city: both copies laid the same city, ${h}` : `city: FAIL, the host laid ${h}, the joiner ${j}`];
}

export function citySail(logs) {
  const jumped = linesOf(logs.host).map((l) => /CITY SAIL IN (.*off its quay's end.*)$/.exec(l)?.[1]).find(Boolean);
  const laidOf = (text) => linesOf(text).map((l) => /CITY laid in the sailing world: (.+?) of /.exec(l)?.[1]).find(Boolean);
  const h = laidOf(logs.host), j = laidOf(logs.client);
  const wrong = [!jumped && 'the host never jumped off the quay', !h && 'the host never laid the city', !j && 'the joiner never laid the city', h && j && h !== j && `the host laid ${h}, the joiner ${j}`].filter(Boolean);
  return [wrong.length ? `citysail: FAIL, ${wrong.join('; ')}` : `citysail: the crew jumped off ${h}'s quay and both copies laid it`];
}

export const LandMost = 0.5;

export function land(logs) {
  const placesOf = (text, re) => linesOf(text).map((l) => re.exec(l)).filter(Boolean);
  const at = (s) => s.split(',').map(Number);
  const apart = (a, b) => Math.hypot(...at(a).map((x, i) => x - at(b)[i]));
  const notes = placesOf(logs.host, /NET LAND (laid|back|loaded) (\w+) at ([-\d.,]+) ground/);
  const of = (when) => notes.filter((m) => m[1] === when);
  const wrong = [];
  const laid = of('laid');
  if (!laid.length) wrong.push('the host noted nothing on the beach');
  for (const when of ['back', 'loaded']) {
    const now = of(when);
    if (now.length !== laid.length) wrong.push(`${laid.length} things on the beach as laid, ${now.length} ${when}`);
    laid.forEach((m, i) => { const n = now.find((x, k) => x[2] === m[2] && now.filter((y) => y[2] === m[2]).indexOf(x) === laid.filter((y) => y[2] === m[2]).indexOf(m)); if (n && apart(m[3], n[3]) > LandMost) wrong.push(`the ${m[2]} ${f(apart(m[3], n[3]), 1)} m from where it was laid, ${when}`); });
  }
  if (!linesOf(logs.host).some((l) => l.includes("NET LAND 6 km off: the village's island dropped"))) wrong.push("the village's island not dropped 6 km off");
  const said = linesOf(logs.client).join('\n');
  if (!said.includes('NET LAND the joiner pulled a bundle')) wrong.push('the joiner pulled no bundle');
  if (!said.includes('NET LAND the joiner holds the sail')) wrong.push('the joiner never held the sail');
  const far = (text, who) => new Map(placesOf(text, new RegExp(`NET LAND far ${who} (\\d+) \\w+ at ([-\\d.,]+) ground`)).map((m) => [m[1], m[2]]));
  const hf = far(logs.host + logs.client, 'host'), jf = far(logs.host + logs.client, 'joiner');
  const both = [...hf.keys()].filter((k) => jf.has(k));
  if (!both.length) wrong.push('no thing far off seen by both copies');
  const most = Math.max(0, ...both.map((k) => apart(hf.get(k), jf.get(k))));
  if (most > LandMost) wrong.push(`a thing far off ${f(most, 2)} m apart on the two copies`);
  return [wrong.length ? `land: FAIL, ${wrong.join('; ')}` : `land: the beach's ${laid.length} things where they were laid after 6 km and a load, and ${both.length} far off within ${f(most, 2)} m on both copies`];
}

export const StandInsWithin = 0.005;

export function standIns(logs) {
  const rowsOf = (text, who) => new Map(linesOf(text).map((l) => new RegExp(`NET STANDINS ${who} metres=(\\d+) level=(\\S+) plain=(\\S+) block=(\\S+) blocksum=(\\S+)`).exec(l)).filter(Boolean).map((m) => [m[1], m.slice(2, 6).join(' ')]));
  const h = rowsOf(logs.host, 'host'), j = rowsOf(logs.client, 'joiner');
  if (!h.size || !j.size) return [`standins: FAIL, no NET STANDINS lines from ${!h.size ? 'the host' : 'the joiner'}`];
  const parted = (row) => { const at = row.lastIndexOf(' '); return [row.slice(0, at), Number(row.slice(at + 1))]; };
  const alike = (a, b) => {
    if (b === undefined) return false;
    const [what, sum] = parted(a), [other, its] = parted(b);
    return what === other && Math.abs(sum - its) <= StandInsWithin * Math.abs(sum);
  };
  const differ = [...h.keys()].filter((m) => !alike(h.get(m), j.get(m)));
  return [differ.length ? `standins: FAIL, the copies draw her otherwise at ${differ.map((m) => `${m} m (host ${h.get(m)}, joiner ${j.get(m) ?? 'none'})`).join(', ')}` : `standins: both copies draw her the same at ${[...h.keys()].join(', ')} m`];
}

export const GamesSteps = ['strikes the game post', 'holds the game post', 'holds the game post again', 'strikes the race stake', 'holds the race stake', 'strikes the bell'];

export function gamesLeave(logs) {
  const said = (text, who) => linesOf(text).map((l) => new RegExp(`NET GAMES the ${who} (.*)$`).exec(l)?.[1]).filter(Boolean);
  const left = said(logs.client, 'joiner').find((l) => l.startsWith('leaves the session mid-round'));
  const after = said(logs.host, 'host').map((l) => /^after the joiner left: the round (\w+), (\d+) ribbons on the post, the post (.*)$/.exec(l)).find(Boolean);
  const took = linesOf(logs.host).map((l) => /(POST .* took out \d+ gone from the session.*)$/.exec(l)?.[1]).find(Boolean);
  if (!left) return ['gamesleave: FAIL, the joiner never left mid-round'];
  if (!after) return [`gamesleave: the joiner ${left}`, 'gamesleave: FAIL, the host never said what the post did after the joiner left'];
  const ok = after[1] === 'Over' && after[2] === '1' && after[3] === 'lets the crew rest the time away' && !!took;
  return [
    `gamesleave: the joiner ${left}`,
    `gamesleave: the host's post: ${took ?? 'took no one out'}`,
    `gamesleave: after the joiner left the round is ${after[1]}, ${after[2]} ribbon(s) on the post, the post ${after[3]}${ok ? '' : ': FAIL (the round must be over with one ribbon left, the crew free to rest the time away, B434)'}`,
  ];
}

export function gamesPlayed(logs) {
  const stepsOf = (text, who) => linesOf(text).map((l) => new RegExp(`NET GAMES the ${who} (.*)$`).exec(l)?.[1]).filter(Boolean);
  const h = stepsOf(logs.host, 'host'), j = stepsOf(logs.client, 'joiner');
  const tolled = (text) => /tolled=(\d+)/.exec(linesOf(text).filter((l) => l.includes('NET GAMES clock=')).pop() ?? '')?.[1];
  const wrong = [];
  for (const [who, steps] of [['host', h], ['joiner', j]]) {
    const missed = GamesSteps.filter((s) => !steps.includes(s));
    if (missed.length) wrong.push(`the ${who} never ${missed.join(', ')}`);
  }
  const letGo = (steps) => steps.filter((s) => s.startsWith('lets go: ')).join(', ');
  if (letGo(h) !== letGo(j)) wrong.push(`the post's rounds ended ${letGo(h) || 'never'} on the host, ${letGo(j) || 'never'} on the joiner`);
  const hr = tolled(logs.host), jr = tolled(logs.client);
  if (!hr || hr === '0' || hr !== jr) wrong.push(`the bell tolled for the race ${hr ?? 'never'} times on the host, ${jr ?? 'never'} on the joiner`);
  return [wrong.length ? `games: FAIL, ${wrong.join('; ')}` : `games: both played the post's rounds (${letGo(h)}) and the race, the bell tolled ${hr} times on both`];
}

export const SparRounds = 10;

export function spar(logs) {
  const mast = (text, who) => /NET SPAR \w+ 5 s after the step: the mast (\w+)/.exec(linesOf(text).find((l) => l.includes(`NET SPAR ${who} 5 s after the step`)) ?? '')?.[1] ?? 'never said';
  const rounds = linesOf(logs.host).map((l) => /NET SPAR round (\d+): the bundle (.*)$/.exec(l)).filter(Boolean);
  const lost = rounds.filter((m) => m[2] === 'gone').map((m) => m[1]);
  const masts = { host: mast(logs.host, 'host'), joiner: mast(logs.client, 'joiner') };
  const wrong = [
    ...Object.entries(masts).filter(([, m]) => m !== 'stands').map(([who, m]) => `the ${who}'s mast ${m}`),
    rounds.length < SparRounds && `the race ran ${rounds.length} of ${SparRounds} rounds`,
    lost.length && `the bundle gone in round ${lost.join(', ')}`,
  ].filter(Boolean);
  return [wrong.length ? `spar: FAIL, ${wrong.join('; ')}` : `spar: the spar stepped on both copies, and the bundle held by someone in all ${rounds.length} rounds`];
}

export const LashMost = 0.5, LashHeelMost = 10;

export function lash(logs) {
  const lines = [];
  for (const [who, text] of [['host', logs.host], ['joiner', logs.client]]) {
    const said = linesOf(text).map((l) => /NET LASH \w+ (lashed \d+ s|after the load|handed to the joiner|handed back): lashed (\w+), (\d+) beams, the own raft ([\d.]+) m from where it was lashed.*?(?:, run (here|elsewhere), riding (\d), heel (-?[\d.]+) deg)?$/.exec(l)).filter(Boolean);
    const held = said.filter((m) => m[1].startsWith('lashed'));
    const handed = ['handed to the joiner', 'handed back'].map((when) => [when, said.find((m) => m[1] === when)]);
    const runsHere = { 'handed to the joiner': who === 'joiner', 'handed back': who === 'host' };
    const handWrong = handed.flatMap(([when, m]) => !m ? [`never said where she was ${when}`] : [
      (m[2] !== 'True' || m[3] === '0') && `not lashed ${when}`,
      Number(m[4]) > LashMost && `the own raft ${f(Number(m[4]), 2)} m from where it was lashed, ${when}`,
      m[5] !== (runsHere[when] ? 'here' : 'elsewhere') && `run ${m[5] ?? 'nowhere said'} ${when}, not ${runsHere[when] ? 'here' : 'elsewhere'}`,
      m[6] !== (runsHere[when] ? '1' : '0') && `the own raft ${m[6] === '1' ? 'rides on the craft\'s body' : 'is on her own body'} ${when}`,
      Math.abs(Number(m[7] ?? 0)) > LashHeelMost && `the craft heeled ${m[7]} deg ${when}`,
    ].filter(Boolean));
    const load = said.find((m) => m[1] === 'after the load');
    const most = Math.max(0, ...held.map((m) => Number(m[4])));
    const wrong = [
      !held.length && 'never said it was lashed',
      held.some((m) => m[2] !== 'True' || m[3] === '0') && 'not lashed at a moment it should be',
      most > LashMost && `the own raft ${f(most, 2)} m from where it was lashed`,
      !(load && load[2] === 'True') && 'not lashed after the load',
      ...handWrong,
    ].filter(Boolean);
    lines.push(wrong.length ? `lash: FAIL on the ${who}'s copy: ${wrong.join('; ')}` : `lash: on the ${who}'s copy lashed at ${held.length} moments, at most ${f(most, 3)} m from where it was lashed, ${handed.map(([when, m]) => `${when} run ${m[5]}, ${f(Number(m[4]), 3)} m off, heel ${m[7]} deg`).join('; ')}, and lashed after the load`);
  }
  return lines;
}

export function boats(logs) {
  const host = linesOf(logs.host), client = linesOf(logs.client);
  const did = host.map((l) => /NET BOATS host (.*)$/.exec(l)?.[1]).filter(Boolean);
  const said = host.map((l) => /NET BOATS ((before|after) .*)$/.exec(l)?.[1]).filter(Boolean);
  const metres = host.map((l) => /NET BOATS the canoe ([-\d.]+) m from where she was saved/.exec(l)?.[1]).find(Boolean);
  const joiner = client.map((l) => /NET BOATS joiner (aboard [^ ]+(?: [^ ]+)?)/.exec(l)?.[1]).filter(Boolean);
  return [
    `boats: the host ${did.join('; ') || 'did nothing: FAIL'}`,
    ...said.map((l) => `boats: ${l}`),
    `boats: the canoe ${metres ?? '?'} m from where she was saved; the joiner's own last line: ${joiner.at(-1) ?? 'none'}`,
  ];
}

export function shipWater(logs) {
  const re = /NET SHIP clock=([\d.]+) \w+ .* water=([\d.]+) sheet=([-\d.]+|NaN) heel=([\d.]+)/;
  const rows = (text) => new Map(linesOf(text).map((l) => re.exec(l)).filter(Boolean).map((m) => [m[1], { water: +m[2], sheet: Number(m[3]), heel: +m[4] }]));
  const h = rows(logs.host), j = rows(logs.client);
  const apart = { upright: [], heeled: [] };
  for (const [clock, a] of h) {
    const b = j.get(clock);
    if (!b || a.water < 10 || b.water < 10) continue;
    const kind = a.heel < 4 && b.heel < 4 ? 'upright' : a.heel > 12 && b.heel > 12 ? 'heeled' : null;
    if (kind) apart[kind].push(Number.isFinite(a.sheet) && Number.isFinite(b.sheet) ? Math.abs(a.sheet - b.sheet) : Infinity);
  }
  const most = (l) => (l.length ? f(Math.max(...l), 3) : '?');
  const said = [...linesOf(logs.host), ...linesOf(logs.client)].map((l) => /NET SHIP WATER (.*)$/.exec(l)?.[1]).filter(Boolean);
  return [
    `ship: 20 m3 in her, the host's and the joiner's sheet of water at most ${most(apart.upright)} m apart upright (${apart.upright.length} moments) and ${most(apart.heeled)} m heeled 15 degrees (${apart.heeled.length} moments)`,
    ...said.map((l) => `ship: ${l}`),
  ];
}

export function shipAlongside(logs) {
  const posts = (text) => linesOf(text).map((l) => /NET SHIP POSTS \w+ (.*)$/.exec(l)?.[1]).find(Boolean);
  const h = posts(logs.host), j = posts(logs.client);
  const walks = linesOf(logs.client).map((l) => /NET SHIP WALK (\d+): (.*)$/.exec(l)).filter(Boolean);
  const good = walks.filter((m) => /^at her wheel, dry/.test(m[2])).length;
  const seen = linesOf(logs.client).map((l) => /NET SHIP joiner sees her alongside: (.*)$/.exec(l)?.[1]).find(Boolean);
  return [
    `ship: the posts on the host ${h ?? 'not said'}; on the joiner ${j ?? 'not said'}${h && j ? (h === j ? ' (the same)' : ' (NOT the same, FAIL)') : ''}`,
    `ship: the joiner ${seen ? `saw her alongside: ${seen}` : 'never saw her alongside: FAIL'}`,
    `ship: the joiner walked from the dock's head to her wheel, dry, ${good} of ${walks.length}${walks.length ? '' : ' (no walks)'}${walks.filter((m) => !/^at her wheel, dry/.test(m[2])).map((m) => `; walk ${m[1]}: ${m[2]}`).join('')}`,
  ];
}

export function ship(logs) {
  const re = /NET SHIP clock=([\d.]+) \w+ ship=(\w+) mine=(\w+) crew=(\d+) at=\(([-\d.]+),([-\d.]+)\) speed=([\d.]+) set=([\d.]+) heading=(\d+)/;
  const rowsOf = (text) => new Map(linesOf(text).map((l) => re.exec(l)).filter(Boolean).map((m) => [m[1], { ship: m[2], mine: m[3], crew: +m[4], at: [parseFloat(m[5]), parseFloat(m[6])], speed: parseFloat(m[7]), set: parseFloat(m[8]) }]));
  const onHost = rowsOf(logs.host), onJoiner = rowsOf(logs.client);
  if (!onHost.size || !onJoiner.size) return ['ship: FAIL, no NET SHIP lines'];
  const did = linesOf(logs.host).filter((l) => /NET SHIP host /.test(l)).map((l) => /NET SHIP host (.*)$/.exec(l)[1]);
  let both = 0, laid = 0, apart = 0, aboard = 0, sailing = 0, speeds = [];
  for (const [clock, j] of onJoiner) {
    const h = onHost.get(clock);
    if (!h) continue;
    both++;
    if (h.ship !== 'laid' || j.ship !== 'laid') continue;
    laid++;
    apart = Math.max(apart, Math.hypot(h.at[0] - j.at[0], h.at[1] - j.at[1]));
    if (h.mine === 'aboard' && j.mine === 'aboard' && h.crew >= 2 && j.crew >= 2) aboard++;
    if (h.set > 0.9) { sailing++; speeds.push(h.speed); }
  }
  const tail = speeds.slice(Math.floor(speeds.length / 2));
  const mean = tail.length ? tail.reduce((a, b) => a + b, 0) / tail.length : 0;
  return [
    `ship: the host ${did.join('; ')}`,
    `ship: at ${both} moments of the shared clock on both machines; the ship laid on both at ${laid}, at most ${f(apart, 2)} m apart; both players aboard it, as each machine saw it, at ${aboard}`,
    `ship: under sail at ${sailing} moments; its speed over the second half ${f(mean, 2)} m/s (${f(mean * 1.944, 1)} kn)`,
    ...(() => { const end = (text) => linesOf(text).map((l) => / sets=([\d./]+)/.exec(l)?.[1]).filter(Boolean).at(-1); const h = end(logs.host), j = end(logs.client); return h || j ? [`ship: each mast's sail set at the end (middle/fore/aft): ${h ?? '?'} on the host, ${j ?? '?'} on the joiner`] : []; })(),
    ...shipWater(logs),
    ...shipAlongside(logs),
    ...(() => { const gaps = linesOf(logs.host).map((l) => /NET SHIP LADDER host sees the joiner on a ladder: wrists ([\d.]+) ([\d.]+)/.exec(l)).filter(Boolean).map((m) => Math.max(+m[1], +m[2])); return gaps.length ? [`ship: the host saw the joiner on a ladder at ${gaps.length} moments, its wrists at most ${f(Math.max(...gaps), 3)} m from their rungs (the hands guard's 0.08)`] : ['ship: FAIL, the host never saw the joiner on a ladder (NetShipTest has the joiner climb one)']; })(),
  ];
}

export function fly(logs) {
  const rowsOf = (text) => new Map(linesOf(text).map((l) => /NET FLY clock=([\d.]+) \w+ has the joiner at \(([-\d.]+),([-\d.]+),([-\d.]+)\)( flying)?( in the water)?(?: laid (\d+))?/.exec(l)).filter(Boolean).map((m) => [m[1], { at: [+m[2], +m[3], +m[4]], flying: !!m[5], wet: !!m[6], laid: m[7] === undefined ? NaN : +m[7] }]));
  const onHost = rowsOf(logs.host), onJoiner = rowsOf(logs.client);
  if (!onHost.size || !onJoiner.size) return ['fly: FAIL, no NET FLY lines'];
  let flown = 0, apart = 0, highest = -Infinity, seenHighest = -Infinity, put = 0, was = null, seenLaid = Infinity;
  for (const [clock, j] of onJoiner) {
    const h = onHost.get(clock);
    const moved = was ? Math.hypot(j.at[0] - was[0], j.at[1] - was[1], j.at[2] - was[2]) : 0;
    was = j.at;
    if (!h || !j.flying) continue;
    if (moved > 5) { put++; continue; }
    flown++;
    apart = Math.max(apart, Math.hypot(h.at[0] - j.at[0], h.at[1] - j.at[1], h.at[2] - j.at[2]));
    highest = Math.max(highest, j.at[1]);
    seenHighest = Math.max(seenHighest, h.at[1]);
    if (Number.isFinite(h.laid)) seenLaid = Math.min(seenLaid, h.laid);
  }
  const lastJ = [...onJoiner.values()].pop(), lastH = [...onHost.values()].pop();
  const did = linesOf(logs.client).filter((l) => /NET FLY the joiner /.test(l)).map((l) => /NET FLY the joiner (.*)$/.exec(l)[1]);
  const ok = flown > 0 && apart < 1.5 && lastJ.wet && lastH.wet && !lastJ.flying;
  return [
    `fly: the joiner ${did.join('; ') || 'did nothing: FAIL'}`,
    ...linesOf(logs.host).map((l) => /NET FLY CLOSE (.*)$/.exec(l)?.[1]).filter(Boolean).map((l) => `fly: ${l}`),
    `fly: ${flown} moments flying: the joiner's feet as the host has them at most ${f(apart, 2)} m from where the joiner has them; highest ${f(highest, 1)} m (the host saw ${f(seenHighest, 1)} m)${put ? `; ${put} just after the test put the joiner somewhere new left out` : ''}`,
    ...(Number.isFinite(seenLaid) ? [`fly: the joiner's body as the host draws it while flying laid at least ${seenLaid} degrees from upright (its flying pose lies flat, 90; standing 0)`] : []),
    `fly: at the end the joiner ${lastJ.wet ? 'in the water' : 'not in the water'} on its own machine, ${lastH.wet ? 'in the water' : 'not in the water'} on the host's${ok ? '' : ' (NOT as meant, FAIL)'}`,
  ];
}

export function switchRows(text) {
  const re = /NET SWITCHES clock=([\d.]+) (\w+) hour=([-\d.]+) pegged=(\d) heading=(\d+) holds=(\d+) aboard=(\d) gong=(-?\d+) storm=(-?\d+) calm=(-?\d+)/;
  return linesOf(text).map((l) => re.exec(l)).filter(Boolean).map((m) => ({ clock: parseFloat(m[1]), who: m[2], hour: parseFloat(m[3]), pegged: m[4] === '1', heading: +m[5], holds: +m[6], aboard: m[7] === '1', gong: +m[8], storm: +m[9], calm: +m[10] }));
}

export function switches(logs) {
  const host = switchRows(logs.host), joiner = switchRows(logs.client);
  if (!host.length || !joiner.length) return ['switches: FAIL, NOT seen: no NET SWITCHES lines'];
  const did = linesOf(logs.client).map((l) => /NET SWITCHES joiner (.*)$/.exec(l)?.[1]).filter(Boolean);
  const deeds = linesOf(logs.host).map((l) => /DEED (.*)$/.exec(l)?.[1]).filter(Boolean);
  const lines = [`switches: the joiner ${did.join('; ')}`, `switches: the host's deeds: ${deeds.join('; ') || 'none'}`];
  const check = (good, what) => lines.push(`switches: ${good ? 'ok' : 'NOT'} ${what}`);
  const pegged = host.filter((r) => r.pegged);
  const off = pegged.length ? Math.max(...pegged.map((r) => Math.abs(((r.heading - r.holds + 540) % 360) - 180))) : NaN;
  check(pegged.length > 0 && !host.at(-1).pegged, `the host had the peg lashed at ${pegged.length} moments and let go at the end; the raft at most ${Number.isNaN(off) ? '?' : off} degrees off the heading it held`);
  check(joiner.filter((r) => r.pegged).length > 0, `the joiner saw the peg lashed at ${joiner.filter((r) => r.pegged).length} moments`);
  for (const k of ['gong', 'storm', 'calm']) {
    const h = host.at(-1)[k], j = joiner.at(-1)[k];
    check(h === 1 && j === 1, `the ${k === 'gong' ? 'gong' : k === 'storm' ? 'storm shrine' : 'calm stone'} heard ${h} times on the host, ${j} on the joiner`);
  }
  const byClock = new Map(host.map((r) => [r.clock, r]));
  let both = 0, apart = 0;
  for (const r of joiner) { const h = byClock.get(r.clock); if (!h) continue; both++; apart = Math.max(apart, Math.abs(((r.hour - h.hour + 36) % 24) - 12)); }
  const first = host[0].hour, last = host.at(-1).hour;
  check(Math.abs(((last - first + 36) % 24) - 12) > 0.5 && deeds.some((d) => /^the gong/.test(d)), `the gong moved the host's day on: ${f(first, 2)} h to ${f(last, 2)} h`);
  check(deeds.some((d) => /storm called .*it comes/.test(d)) && deeds.some((d) => /storm sent on/.test(d)), 'the host called the storm and sent it on');
  check(both > 0 && apart < 0.1, `the joiner's hour within ${f(apart, 3)} h of the host's at ${both} moments of the shared clock`);
  return lines;
}

export function cityDoors(logs) {
  const out = [];
  const pushed = linesOf(logs.client).map((l) => l.match(/CITY DOOR TEST the crew member pushed doorway (\d+): open (\w+), (\d+) degrees/)).find(Boolean);
  const chosen = (log) => linesOf(log).map((l) => l.match(/CITY DOOR TEST chosen at ([\d.]+) s: doorway (-?\d+)/)).find(Boolean);
  const hc = chosen(logs.host), cc = chosen(logs.client);
  out.push(`the doors' test: the host chose doorway ${hc?.[2] ?? '?'}, the guest ${cc?.[2] ?? '?'} (at ${cc?.[1] ?? '?'} s of the world)`);
  if (!pushed) {
    out.push('FAIL the guest never pushed a door');
    return out;
  }
  const d = pushed[1];
  out.push(`the guest pushed doorway ${d} by hand: open ${pushed[2]}, swung to ${pushed[3]} degrees on its own screen`);
  const told = linesOf(logs.host).some((l) => l.includes(`CITY DOOR ${d} swung open by a crew member`));
  const seen = linesOf(logs.host).map((l) => l.match(new RegExp(`CITY DOOR TEST the host sees doorway ${d} (open|shut) at (\\d+) degrees .* at ([\\d.]+) s`))).filter(Boolean);
  const firstOpen = seen.find((m) => m[1] === 'open');
  out.push(`the host ${told ? 'was asked and swung it' : 'was NOT asked'}; it sees it ${firstOpen ? `open (${firstOpen[2]} degrees at ${firstOpen[3]} s)` : 'never open'}; ${seen.length} sightings`);
  if (!told || !firstOpen || pushed[2] !== 'True') out.push('FAIL the host does not see the guest open the door');
  const hashes = (log) => new Map(linesOf(log).map((l) => l.match(/CITY DOORS at ([\d.]+) s, .*? (\d+) open, (\d+) locked, (\d+) held by a hand, hash (\d+)/)).filter(Boolean).map((m) => [m[1], { open: m[2], locked: m[3], held: m[4], hash: m[5] }]));
  const h = hashes(logs.host), c = hashes(logs.client);
  const both = [...h.keys()].filter((k) => c.has(k)).sort((a, b) => Number(a) - Number(b));
  const from = Number(cc?.[1] ?? 0) + 8.4;
  const after = both.filter((k) => Number(k) >= from);
  const differ = after.filter((k) => h.get(k).hash !== c.get(k).hash);
  out.push(`the doors' states at the same moments: ${both.length} moments on both, ${both.filter((k) => h.get(k).hash === c.get(k).hash).length} alike; of the ${after.length} ten game minutes and more after the push, ${differ.length} differ${after.length ? ` (the last: host ${JSON.stringify(h.get(after[after.length - 1]))}, guest ${JSON.stringify(c.get(after[after.length - 1]))})` : ''}`);
  if (after.length === 0 || differ.length > 0) out.push(`FAIL the two machines' doors ${after.length === 0 ? 'never compared ten game minutes after' : 'differ'}`);
  return out;
}

export const DoorsToldWithin = 6;

export function cityAwayLate(logs) {
  const pushed = linesOf(logs.host).map((l) => /NET CITYLATE the host pushed doorway (\d+) .*: open$/.exec(l)).filter(Boolean).map((m) => m[1]);
  const letGo = linesOf(logs.host).map((l) => /NET CITYLATE the host away, its city let go at ([\d.]+) s of the world, (\d+) swings kept, players (\d+); of its pushes kept:(.*)$/.exec(l)).find(Boolean);
  const taken = new Set(linesOf(logs.client).map((l) => /CITY DOOR (\d+) open, as swung while this machine's doors here were not made/.exec(l)).filter(Boolean).map((m) => m[1]));
  const made = linesOf(logs.client).some((l) => l.includes("NET CITYLATE the joiner's doors made"));
  if (!pushed.length) return { ok: false, lines: ['cityawaylate: FAIL, the host pushed no door open'] };
  if (!letGo) return { ok: false, lines: ['cityawaylate: FAIL, the host\'s city was never let go'] };
  if (letGo[3] !== '1') return { ok: false, lines: [`cityawaylate: FAIL, the joiner was in before the host's city was let go (players ${letGo[3]})`] };
  const kept = letGo[4].trim().split(/\s+/).filter((p) => p.endsWith(':open')).map((p) => p.split(':')[0]);
  if (!kept.length) return { ok: false, lines: [`cityawaylate: FAIL, the host kept none of its ${pushed.length} pushes as it let its city go`] };
  if (!made) return { ok: false, lines: ['cityawaylate: FAIL, the joiner never laid the city with its doors made'] };
  const got = kept.filter((d) => taken.has(d));
  const ok = got.length === kept.length;
  return { ok, lines: [`cityawaylate: the host pushed ${pushed.length} doors (${pushed.join(', ')}), left and kept ${kept.length} still open (${kept.join(', ')}; the others its day had changed since); the joiner, joining after, took ${got.length} of them open as it made its doors${ok ? '' : ` (FAIL, #1401: ${kept.filter((d) => !taken.has(d)).join(', ')} not taken)`}`] };
}

export function doorsAgreeFrom(logs, from, what) {
  const hashes = (log) => new Map(linesOf(log).map((l) => l.match(/CITY DOORS at ([\d.]+) s, .*? (\d+) open, (\d+) locked, (\d+) held by a hand, hash (\d+)/)).filter(Boolean).map((m) => [Number(m[1]), { open: m[2], held: m[4], hash: m[5] }]));
  const h = hashes(logs.host), c = hashes(logs.client);
  if (from === null || from === undefined) return { ok: false, lines: [`${what}: FAIL, the joiner's doors were never made`] };
  const after = [...h.keys()].filter((k) => c.has(k) && k >= from + DoorsToldWithin).sort((a, b) => a - b);
  const differ = after.filter((k) => h.get(k).hash !== c.get(k).hash);
  const ok = after.length >= 3 && differ.length === 0;
  const first = differ.length ? `, first at ${differ[0]} s: the host ${h.get(differ[0]).open} open (${h.get(differ[0]).held} held by a hand), the joiner ${c.get(differ[0]).open} open (${c.get(differ[0]).held})` : '';
  return { ok, lines: [`${what}: the joiner's doors made at ${from} s of the world; from ${DoorsToldWithin} s after, ${after.length} moments on both, ${after.length - differ.length} alike${first}${ok ? '' : ' (FAIL)'}`] };
}

export function cityTwo(logs) {
  const out = [];
  const plans = (log) => linesOf(log).map((l) => l.match(/CITY plan of (.*?) \((\w+), seed (\d+), island (\d+)\): hash (\w+)/)).filter(Boolean).map((m) => `${m[1]} seed ${m[3]} ${m[5]}`);
  const hp = plans(logs.host), cp = plans(logs.client);
  const followed = linesOf(logs.client).some((l) => l.includes('ISLANDS made by the island maker, as the host has them'));
  out.push(`the islands: the joiner ${followed ? 'took the host\'s generated islands' : 'did not switch (it had them, or never followed)'}; the city's plan on the host ${hp.join('; ') || 'none'}, on the joiner ${cp.join('; ') || 'none'}`);
  if (!hp.length || !cp.length || hp[hp.length - 1] !== cp[cp.length - 1]) out.push('FAIL the two machines laid no city or not the same plan');
  const rounds = (log) => new Map(linesOf(log).map((l) => l.match(/CITY DOORS TWO round (\d+) (?:the host|the crew member): pushed (\d+), the host's (\d+) (\w+), the crew member's (\d+) (\w+); every door pushed so far ([01]+)/)).filter(Boolean).map((m) => [Number(m[1]), { host: m[3], hostNow: m[4], crew: m[5], crewNow: m[6], sees: m[7] }]));
  const h = rounds(logs.host), c = rounds(logs.client);
  let hostSeen = 0, crewSeen = 0, alike = 0, n = 0, same = 0;
  const off = [];
  for (const [r, hr] of h) {
    const cr = c.get(r);
    if (!cr) continue;
    n++;
    if (hr.host === cr.host && hr.crew === cr.crew) same++;
    if (hr.hostNow === 'open' && cr.hostNow === 'open') hostSeen++; else off.push(`round ${r} the host's ${hr.host}: ${hr.hostNow} on the host, ${cr.hostNow} on the joiner`);
    if (hr.crewNow === 'open' && cr.crewNow === 'open') crewSeen++; else off.push(`round ${r} the joiner's ${hr.crew}: ${hr.crewNow} on the host, ${cr.crewNow} on the joiner`);
    if (hr.sees === cr.sees) alike++;
  }
  out.push(`the pushes: ${same} of ${n} rounds chose the same two doors on both; the host's ${hostSeen} of ${n} seen open on both machines, the joiner's ${crewSeen} of ${n}; every door pushed so far the same on both after ${alike} of ${n} rounds${off.length ? ` (${off.join('; ')})` : ''}`);
  if (n === 0 || hostSeen < n || crewSeen < n || same < n) out.push('FAIL a push not seen open on both machines');
  for (const [who, log] of [['the host', logs.host], ['the joiner', logs.client]]) {
    const stopped = linesOf(log).map((l) => l.match(/CITY DOORS TWO FAILED: (.*)/)).find(Boolean);
    if (stopped) out.push(`FAIL the rounds stopped on ${who} after ${n} of them: ${stopped[1]}`);
  }
  return out;
}

export function cityAway(logs) {
  const out = [];
  const said = (log, re) => linesOf(log).map((l) => l.match(re)).filter(Boolean);
  for (const m of said(logs.host, /CITY DOORS TWO (away: .*|back: .*)/)) out.push(`the host ${m[1]}`);
  const pairs = (m) => m ? [...m[1].matchAll(/(\d+) (\w+)/g)].map((p) => [Number(p[1]), p[2]]) : [];
  const pushed = said(logs.client, /CITY DOORS TWO away push \d+: the crew member pushed (\d+), (\w+)/).map((m) => [Number(m[1]), m[2]]);
  const kept = new Set(said(logs.host, /CITY DOOR (\d+) swung \w+ by a crew member at the city by .* kept by the host/).map((m) => Number(m[1])));
  const taken = new Map(said(logs.host, /CITY DOOR (\d+) (\w+), as swung while this machine's doors here were not made/).map((m) => [Number(m[1]), m[2]]));
  const crew = new Map(pairs(said(logs.client, /CITY DOORS TWO away check the crew member's:(.*)/).at(-1)));
  const host = new Map(pairs(said(logs.host, /CITY DOORS TWO away check the host's:(.*)/).at(-1)));
  let both = 0, alike = 0;
  const off = [];
  for (const [d, now] of pushed) {
    const h = taken.get(d) ?? (kept.has(d) ? 'kept, not taken' : 'not kept');
    if (now === 'open' && h === 'open') both++; else off.push(`${d}: ${now} on the joiner, ${h} on the host`);
    if (crew.has(d) && crew.get(d) === host.get(d)) alike++;
  }
  out.push(`the joiner pushed ${pushed.length} doors with the host away; the host kept ${kept.size} and took ${taken.size} as its doors were made again; ${both} of ${pushed.length} open on both machines${off.length ? ` (${off.join('; ')})` : ''}`);
  out.push(`at the check (the day goes on: a door's swing holds until its day next changes it): ${alike} of ${pushed.length} the same on both, the joiner's ${[...crew].map(([d, n]) => `${d} ${n}`).join(', ')}`);
  if (pushed.length < 10 || both < pushed.length || alike < pushed.length) out.push('FAIL a door pushed while the host was away not open on both machines, or not the same on both after');
  return out;
}

export function hours(logs) {
  const rowsOf = (text) => new Map(linesOf(text).map((l) => /NET HOURS \w+ world=([\d.]+) home=([-\d.]+) here=([-\d.]+) eye=([-\d]+),([-\d]+) latitude=([-\d.]+) sun=([-\d.]+)/.exec(l)).filter(Boolean).map((m) => [m[1], { home: +m[2], here: +m[3], x: +m[4], z: +m[5], latitude: +m[6], sun: +m[7] }]));
  const onHost = rowsOf(logs.host), onJoiner = rowsOf(logs.client);
  if (!onHost.size || !onJoiner.size) return ['hours: FAIL, no NET HOURS lines', 'hours: FAIL'];
  const turn = (a, b) => { const d = (((a - b) % 24) + 24) % 24; return d > 12 ? d - 24 : d; };
  let homeApart = 0, compared = 0, far = 0, hereOff = 0, own = 0;
  const said = [];
  for (const [world, j] of onJoiner) {
    const h = onHost.get(world);
    if (!h) continue;
    compared++;
    homeApart = Math.max(homeApart, Math.abs(turn(h.home, j.home)));
    for (const r of [h, j]) own = Math.max(own, Math.abs(turn(r.here, r.home + (r.x / 10000))));
    if (j.x - h.x > 25000) {
      far++;
      hereOff = Math.max(hereOff, Math.abs(turn(j.here, h.here) - (j.x - h.x) / 10000));
      if (said.length < 3) said.push(`at ${world} s home ${f(h.home, 2)} h on both: the host at x ${h.x} sees ${f(h.here, 2)} h, the sun ${f(h.sun, 1)} deg; the joiner at x ${j.x} sees ${f(j.here, 2)} h, the sun ${f(j.sun, 1)} deg`);
    }
  }
  const ok = compared > 0 && far > 2 && homeApart < 0.05 && hereOff < 0.05 && own < 0.05;
  return [
    ...said.map((s) => `hours: ${s}`),
    `hours: ${compared} shared moments, ${far} with the joiner 25 km or more east; home's hour at most ${f(homeApart, 3)} h apart, each one's own hour at most ${f(own, 3)} h off home's and an hour a 10 km east, the two own hours at most ${f(hereOff, 3)} h off their distance apart`,
    `hours: ${ok ? 'each sees its own hour' : 'FAIL'}`,
  ];
}

export const IceNearFrom = { 'the drifting ice': { off: 400 }, 'the ice wall': { along: 1600 } };

export function iceNear(logs) {
  const hits = [];
  for (const [log, who] of [[logs.host, 'host'], [logs.client, 'joiner']])
    for (const l of linesOf(log)) {
      const m = new RegExp(`NET ICENEAR ${who} at (the drifting ice|the ice wall): (struck at [\\d.]+ m/s|NOT struck), the hull holed ([\\d.]+) L/s, the host's eye (\\S+) m off, (\\S+) m along, (\\d+) solid ice within \\d+ m of her.*run (here|elsewhere), her hold ([\\d.]+) L`).exec(l);
      if (m) hits.push({ who, what: m[1], struck: m[2] !== 'NOT struck', holed: +m[3], off: +m[4], along: +m[5], solid: +m[6], here: m[7] === 'here', hold: +m[8] });
    }
  const out = linesOf(logs.host).filter((l) => l.includes('NET ICENEAR the host lays')).map((l) => `icenear: ${l.replace(/.*NET ICENEAR /, '')}`);
  for (const [what, far] of Object.entries(IceNearFrom)) {
    const h = hits.find((x) => x.what === what);
    if (!h) { out.push(`icenear: FAIL, ${what}: no push logged`); continue; }
    const said = `${what}, run by the ${h.who} (${h.here ? 'here' : 'elsewhere'}), the host's eye ${h.off} m off and ${h.along} m along, ${h.solid} solid ice near her: ${h.struck ? 'struck' : 'NOT struck'}, holed ${h.holed} L/s${h.hold === 0 ? ' (no hold: stopped, not holed)' : ''}`;
    const apart = far.off ? h.off >= far.off : h.along >= far.along;
    const good = h.who === 'host' && h.here && apart && h.struck && (h.hold === 0 || h.holed > 0);
    out.push(good ? `icenear: ${said}` : `icenear: FAIL (#1380: the host's machine must run her with its eye ${far.off ? `${far.off} m off` : `${far.along} m along the wall`}, and she must strike the ice): ${said}`);
  }
  return out;
}

export const FarStormSea = 2.5, FarStormSky = 0.5;

export function farStorm(logs, swap) {
  const who = swap ? 'host' : 'joiner';
  const log = swap ? logs.host : logs.client;
  const lines = linesOf(log);
  const settled = lines.some((l) => l.includes(`NET FAR ${who} holds on aboard in the storm`));
  const rows = lines.map((l) => new RegExp(`NET FAR ${who} world=([\\d.]+) .*hsRaft=([\\d.]+) .*stormAtRaft=(-?[\\d.]+)`).exec(l)).filter(Boolean).map((m) => ({ world: +m[1], sea: +m[2], sky: +m[3] }));
  const sea = rows.reduce((a, r) => Math.max(a, r.sea), 0);
  const sky = rows.reduce((a, r) => Math.max(a, r.sky), -1);
  const there = settled && rows.length > 0 && sea >= FarStormSea && sky >= FarStormSky;
  const said = `the storm the ${who} went to: ${settled ? 'settled there' : 'NEVER settled there'}, the sea at most ${sea.toFixed(2)} m, the storm over the raft at most ${sky.toFixed(2)} (${rows.length} looks)`;
  return [there ? `far: ${said}` : `far: FAIL, no storm where and when the run went (B503; it needs a sea of ${FarStormSea} m and a storm of ${FarStormSky} over the raft): ${said}`, ...slowFrames(logs)];
}

export function slowFrames(logs) {
  const out = [];
  for (const [who, log] of [['host', logs.host], ['joiner', logs.client]]) {
    const slow = linesOf(log).filter((l) => l.startsWith('FRAME SLOW '));
    if (slow.length) out.push(`far: the ${who}'s ${slow.length} frame(s) over 0.3 s (B504, -frame-watch):`, ...slow.slice(0, 8).map((l) => `  ${l}`));
  }
  return out;
}

export const FarLeaveKeptWithin = 30;

export const HandoverPegWithin = 1, HandoverHoledWithin = 0.01, HandoverHeadingWithin = 25;

const handoverRows = (log, who) => linesOf(log).map((l) => new RegExp(`NET HANDOVER ${who} world=([\\d.]+) runs=(here|there) holed=(-?[\\d.]+) pegged=(\\d) peg=([\\d.]+) heading=([\\d.]+)`).exec(l)).filter(Boolean)
  .map((m) => ({ world: +m[1], here: m[2] === 'here', holed: +m[3], pegged: m[4] === '1', peg: +m[5], heading: +m[6] }));

const turnApart = (a, b) => Math.abs(((a - b) % 360 + 540) % 360 - 180);

export function handover(logs) {
  const out = [];
  const set = /NET HANDOVER the joiner's machine runs the raft: it holes her \(([\d.]+)\), sets her sail and lashes her tiller at ([\d.]+) deg/.exec(logs.client ?? '');
  if (!set) return ['handover: FAIL, the joiner never holed the raft and lashed her tiller'];
  const holed = +set[1], peg = +set[2];
  out.push(`handover: the joiner holed the raft (${holed.toFixed(2)}) and lashed her tiller at ${peg.toFixed(1)} deg`);
  const from = (log, mark) => { const t = log ?? ''; const i = t.indexOf(mark); return i < 0 ? '' : t.slice(i); };
  const host = handoverRows(from(logs.host, 'NET HANDOVER the host swims'), 'host'), joiner = handoverRows(from(logs.client, "NET HANDOVER the joiner's machine runs the raft:"), 'joiner');
  const runs = (rows) => {
    const spells = [];
    for (const r of rows) {
      if (r.here && (!spells.length || spells.at(-1).done)) spells.push({ rows: [], done: false });
      if (r.here) spells.at(-1).rows.push(r);
      else if (spells.length) spells.at(-1).done = true;
    }
    return spells.filter((x) => x.rows.length);
  };
  const judge = (what, rows) => {
    if (!rows || !rows.length) return `handover: FAIL, ${what}: never`;
    const leaks = rows.every((r) => Math.abs(r.holed - holed) <= HandoverHoledWithin);
    const holds = rows.every((r) => r.pegged && turnApart(r.peg, peg) <= HandoverPegWithin);
    const last = rows.at(-1);
    const heads = turnApart(last.heading, peg) <= HandoverHeadingWithin;
    const ok = leaks && holds && heads;
    return `handover: ${what}, ${rows.length} s: holed ${Math.min(...rows.map((r) => r.holed)).toFixed(2)} to ${Math.max(...rows.map((r) => r.holed)).toFixed(2)}, the peg at ${Math.min(...rows.map((r) => r.peg)).toFixed(1)} to ${Math.max(...rows.map((r) => r.peg)).toFixed(1)} deg, heading ${last.heading.toFixed(0)} deg at the end${ok ? '' : ` (FAIL: ${[leaks ? null : 'the leak changed', holds ? null : 'the peg changed', heads ? null : `heading over ${HandoverHeadingWithin} deg off`].filter(Boolean).join(', ')})`}`;
  };
  const hostSpells = runs(host), joinerSpells = runs(joiner);
  out.push(judge("the host's machine took her", hostSpells[0]?.rows));
  out.push(judge("the joiner's machine took her back", joinerSpells[1]?.rows));
  const left = linesOf(logs.host).some((l) => l.includes('NET HANDOVER the joiner has left'));
  const woken = runs(handoverRows(from(logs.host, 'NET HANDOVER the host swims back'), 'host'));
  out.push(left ? judge('after the joiner left, the host swam back and woke her', woken[0]?.rows) : 'handover: FAIL, the host never saw the joiner leave');
  return out;
}

export const MeetStepAtMost = 0.05, MeetOverQuiet = 1.5, MeetSpinAtMost = 3, MeetWaterJumpAtMost = 0.3, MeetAfter = 4, MeetLeapSettles = 5;

const meetRows = (log, who) => linesOf(log).map((l) => new RegExp(`NET MEET ${who} world=([\\d.]+) at=(-?[\\d.]+),(-?[\\d.]+),(-?[\\d.]+) turn=[-\\d.,]+ water=(-?[\\d.]+) runs=(here|there) step=([\\d.]+) spin=([\\d.]+) aboard=(\\d) stage=(\\w+)`).exec(l)).filter(Boolean)
  .map((m) => ({ world: +m[1], x: +m[2], y: +m[3], z: +m[4], water: +m[5], here: m[6] === 'here', step: +m[7], spin: +m[8], aboard: m[9] === '1', stage: m[10] }));

const meetTurns = (rows) => rows.filter((r, i) => i > 0 && r.here !== rows[i - 1].here).map((r) => ({ world: r.world, here: r.here }));

export function meet(logs) {
  const leap = /NET MEET the clock is at ([\d.]+) s/.exec(logs.host ?? '');
  const leapt = !!leap, from = leapt ? +leap[1] + MeetLeapSettles : Infinity;
  const host = meetRows(logs.host, 'host').filter((r) => r.world >= from), joiner = meetRows(logs.client, 'joiner').filter((r) => r.world >= from);
  if (!host.length || !joiner.length) return [`meet: FAIL, no NET MEET lines ${MeetLeapSettles} s after the hour's leap (${host.length} from the host, ${joiner.length} from the joiner)`];
  const hostTurns = meetTurns(host), joinerTurns = meetTurns(joiner);
  const took = hostTurns.find((t) => t.here), gave = took && hostTurns.find((t) => !t.here && t.world > took.world);
  const out = [];
  if (!leapt) out.push('meet: FAIL, the hour never passed (no leap of the shared clock)');
  if (!took) return [...out, "meet: FAIL, the host's machine never took the raft as they met"];
  if (!gave) out.push("meet: FAIL, the joiner's machine never took the raft back as they parted");
  const byWorld = new Map(joiner.map((r) => [r.world.toFixed(2), r]));
  const before = host.filter((r) => r.world < took.world && byWorld.has(r.world.toFixed(2))).at(-1);
  if (before) {
    const j = byWorld.get(before.world.toFixed(2));
    const apart = Math.hypot(before.x - j.x, before.z - j.z), high = Math.abs(before.y - j.y), seas = Math.abs(before.water - j.water);
    out.push(`meet: as they met (${before.world.toFixed(2)} s) the host's copy had her ${apart.toFixed(3)} m from the joiner's, ${high.toFixed(3)} m in height; the sea under her ${seas.toFixed(3)} m apart (host ${before.water.toFixed(3)}, joiner ${j.water.toFixed(3)})`);
  } else out.push('meet: FAIL, no moment both logged before they met');
  const near = (r, turns) => turns.some((t) => r.world >= t.world - 0.5 && r.world <= t.world + MeetAfter);
  const judge = (who, rows, turns) => {
    const at = rows.filter((r) => near(r, turns)), quiet = rows.filter((r) => !near(r, turns));
    const most = (rs, k) => rs.length ? Math.max(...rs.map((r) => r[k])) : 0;
    const step = most(at, 'step'), spin = most(at, 'spin');
    const stepAtMost = Math.max(MeetStepAtMost, most(quiet, 'step') * MeetOverQuiet), spinAtMost = Math.max(MeetSpinAtMost, most(quiet, 'spin') * MeetOverQuiet);
    const ok = step <= stepAtMost && spin <= spinAtMost;
    return `meet: on the ${who}'s machine, round the ${turns.length} handovers the largest move of a frame past her going ${step.toFixed(4)} m and turn ${spin.toFixed(3)} deg (the rest of the run ${most(quiet, 'step').toFixed(4)} m, ${most(quiet, 'spin').toFixed(3)} deg)${ok ? '' : ` (FAIL: over ${stepAtMost.toFixed(4)} m or ${spinAtMost.toFixed(3)} deg)`}`;
  };
  out.push(judge('host', host, hostTurns));
  out.push(judge('joiner', joiner, joinerTurns));
  const off = joiner.filter((r) => !r.aboard);
  out.push(off.length ? `meet: FAIL, the joiner was off her deck at ${off.length} moments, first ${off[0].world.toFixed(2)} s` : `meet: the joiner stayed aboard at every one of ${joiner.length} moments`);
  if (gave) {
    const after = joiner.filter((r) => r.world >= gave.world - 1 && r.world <= gave.world + MeetAfter);
    const quiet = joiner.filter((r) => r.world > gave.world + MeetAfter);
    const jumps = (rs) => rs.slice(1).map((r, i) => Math.abs(r.water - rs[i].water));
    const at = Math.max(0, ...jumps(after)), calm = Math.max(0, ...jumps(quiet));
    const ok = at <= Math.max(MeetWaterJumpAtMost, calm * 1.5);
    out.push(`meet: as they parted the sea under her on the joiner's machine moved at most ${at.toFixed(3)} m a quarter second (after, apart: ${calm.toFixed(3)} m)${ok ? '' : ' (FAIL: it jumped)'}`);
  }
  return out;
}

export const HarpoonLoadsAfterLeast = 2, HarpoonLoadsAfterMost = 6.5, HarpoonWoundKept = 4;

export function harpoonHand(logs) {
  const row = (log, who, when) => linesOf(log).map((l) => new RegExp(`NET HARPOONHAND ${who} ${when}: runs=(here|there) gun=(\\w+) held=([\\w-]+) out=([\\d.]+) wound=([\\d.]+)`).exec(l)).find(Boolean);
  const host = logs.host ?? '', joiner = logs.client ?? '';
  if (/NET HARPOONHAND FAIL/.test(host)) return [`harpoonhand: FAIL, ${/NET HARPOONHAND FAIL (.*)/.exec(host)[1]}`];
  const out = [];
  const judge = (what, m, want) => {
    if (!m) return out.push(`harpoonhand: FAIL, ${what}: never said`);
    const wrong = Object.entries(want).filter(([k, v]) => ({ runs: m[1], gun: m[2], held: m[3] })[k] !== v).map(([k, v]) => `${k} ${({ runs: m[1], gun: m[2], held: m[3] })[k]}, not ${v}`);
    out.push(`harpoonhand: ${what}: run ${m[1]}, the gun ${m[2]}${m[3] !== '-' ? `, holding ${m[3]}` : ''}, ${m[4]} m out${wrong.length ? ` (FAIL: ${wrong.join(', ')})` : ''}`);
  };
  judge("the joiner's machine took her with the line on the raft", row(joiner, 'joiner', 'took her 1'), { runs: 'here', gun: 'Holding', held: 'boat' });
  judge("the host's machine took her back", row(host, 'host', 'B'), { runs: 'here', gun: 'Holding', held: 'boat' });
  const stowed = /NET HARPOONHAND the joiner stows the raft/.test(joiner);
  if (!stowed) out.push('harpoonhand: FAIL, the joiner never stowed the raft');
  judge("the host's machine took her with the raft gone", row(host, 'host', 'C'), { runs: 'here', gun: 'Empty', held: 'none' });
  const wound = row(host, 'host', 'wound');
  const loaded = /NET HARPOONHAND joiner loaded ([\d.]+) s after taking her, wound ([\d.]+) s when it took her/.exec(joiner);
  if (!wound || wound[2] !== 'Empty') out.push(`harpoonhand: FAIL, the host's gun was ${wound ? wound[2] : 'never'} after winding, not Empty`);
  if (!loaded) out.push('harpoonhand: FAIL, the joiner\'s machine never loaded the gun after taking her');
  else {
    const after = +loaded[1], kept = +loaded[2];
    const ok = kept >= HarpoonWoundKept && after >= HarpoonLoadsAfterLeast && after <= HarpoonLoadsAfterMost;
    out.push(`harpoonhand: the joiner's machine took the gun ${kept.toFixed(1)} s wound and loaded it ${after.toFixed(1)} s later${ok ? '' : ` (FAIL: ${kept < HarpoonWoundKept ? 'the winding was not kept' : after < HarpoonLoadsAfterLeast ? 'loaded at once' : 'too slow'})`}`);
  }
  return out;
}

export const HandbackWithin = 0.01, HandbackPegWithin = 1, HandbackHandovers = 4, HandbackSettle = 2;

const handbackRows = (log, who) => linesOf(log).map((l) => {
  const m = new RegExp(`NET HANDBACK ${who} world=([\\d.]+) runs=(here|there)(.*)$`).exec(l);
  if (!m) return null;
  const row = { who, world: +m[1], here: m[2] === 'here' };
  for (const [, k, v] of m[3].matchAll(/(\w+)=([\w.-]+)/g)) row[k] = /^-?[\d.]+$/.test(v) ? +v : v;
  return row;
}).filter(Boolean);

export function handbackSpells(host, joiner) {
  const rows = [...handbackRows(host, 'host'), ...handbackRows(joiner, 'joiner')].sort((a, b) => a.world - b.world);
  const spells = [];
  for (const r of rows) {
    if (!r.here) continue;
    const last = spells.at(-1);
    if (last && last.who === r.who && r.world - last.rows.at(-1).world < 3) last.rows.push(r);
    else spells.push({ who: r.who, rows: [r] });
  }
  return spells.filter((x, i, all) => i === 0 || x.who !== all[i - 1].who || x.rows[0].world - all[i - 1].rows.at(-1).world >= 3);
}

export function handback(logs) {
  const host = logs.host ?? '', joiner = logs.client ?? '';
  const out = [];
  const failed = /NET HANDBACK FAIL (.*)/.exec(host);
  if (failed) out.push(`handback: FAIL, ${failed[1]}`);
  const forget = /NET HANDBACK the machine that takes her over forgets her (\w+)/.exec(host);
  if (forget) out.push(`handback: the machine that takes her over drops her ${forget[1]} (this run must fail)`);
  const spells = handbackSpells(host, joiner);
  const first = spells[0]?.rows.at(-1);
  if (!first) return [...out, 'handback: FAIL, no machine ever ran the ship'];
  const setUp = [first.holed > 0 ? null : 'not holed', first.pegged === 1 ? null : 'tiller not lashed', first.sails > 0 ? null : 'no sail burnt', first.gun === 'Holding' && first.held === 'boat' ? null : `the gun ${first.gun} holding ${first.held}`, first.lashed === 1 && first.riding === 1 ? null : 'the raft not roped alongside (B522)'].filter(Boolean);
  out.push(`handback: the host's machine ran her ${first.who === 'host' ? 'first' : 'NOT first'}: holed ${first.holed}, the tiller ${first.pegged ? `at ${first.peg} deg` : 'free'}, sails burnt ${first.sails}, sheets parted ${first.parted}, the raft ${first.lashed ? `lashed by ${first.beams} beams` : 'loose'}, the gun ${first.gun} holding ${first.held}, ${first.cargo} things aboard${setUp.length ? ` (FAIL: ${setUp.join(', ')})` : ''}`);
  const near = (a, b, d = HandbackWithin) => Math.abs(a - b) <= d;
  for (let i = 1; i < spells.length; i++) {
    const was = spells[i - 1].rows.at(-1), now = spells[i].rows.find((r) => r.world - spells[i].rows[0].world >= HandbackSettle) ?? spells[i].rows.at(-1);
    const lost = [
      !(near(now.holed, was.holed) && near(now.fought, was.fought) && now.burnt >= was.burnt - HandbackWithin) && `leaks ${was.holed}/${was.fought}/${was.burnt} became ${now.holed}/${now.fought}/${now.burnt}`,
      !(now.pegged === was.pegged && near(now.peg, was.peg, HandbackPegWithin)) && `the tiller ${was.pegged ? was.peg : 'free'} became ${now.pegged ? now.peg : 'free'}`,
      !(now.sails >= was.sails - HandbackWithin && now.parted === was.parted) && `sails ${was.sails}/${was.parted} became ${now.sails}/${now.parted}`,
      !(now.lashed === was.lashed && now.beams === was.beams && now.riding === now.lashed) && `the raft ${was.lashed}/${was.beams} became ${now.lashed}/${now.beams}, riding ${now.riding}`,
      !(now.gun === was.gun && now.held === was.held) && `the gun ${was.gun}/${was.held} became ${now.gun}/${now.held}`,
    ].filter(Boolean);
    const notes = [now.cargo !== was.cargo && `things aboard ${was.cargo} became ${now.cargo} (#1404)`, now.burnt > was.burnt + 0.05 && `burnt grew ${was.burnt} to ${now.burnt}`].filter(Boolean);
    out.push(`handback: handover ${i}, the ${spells[i - 1].who}'s machine to the ${spells[i].who}'s at ${now.world.toFixed(0)} s: ${lost.length ? `FAIL: ${lost.join('; ')}` : 'all kept'}${notes.length ? ` (${notes.join('; ')})` : ''}`);
  }
  if (spells.length - 1 < HandbackHandovers) out.push(`handback: FAIL, ${spells.length - 1} handovers seen, not ${HandbackHandovers}`);
  return out;
}

export function chafeFar(logs) {
  const frayed = chafeEvents(logs.host, 'host').find((x) => x.what === 'frayed');
  const near = linesOf(logs.host).map((l) => /NET CHAFE host world=([\d.]+) .*remote=(\d)/.exec(l)).filter((m) => m && frayed && Math.abs(+m[1] - frayed.world) <= 2);
  const there = near.length > 0 && near.every((m) => m[2] === '1');
  return [...chafe(logs), there ? "chafe: the friend's machine ran the raft as her sheet frayed" : "chafe: FAIL, the friend's machine was not running the raft as her sheet frayed"];
}

const reefRows = (log, who) => linesOf(log).map((l) => new RegExp(`NET REEF ${who} world=([\\d.]+) step=\\w+ runs=(here|there) strikes=(\\d+) broken=(\\d+) leak=([\\d.]+) water=([\\d.]+)`).exec(l)).filter(Boolean)
  .map((m) => ({ world: +m[1], here: m[2] === 'here', strikes: +m[3], broken: +m[4], leak: +m[5], water: +m[6] }));

const ReefWaterRises = 0.02, ReefWaterWithin = 0.15, ReefWatched = 12;

export function reef(logs) {
  const host = reefRows(logs.host, 'host'), joiner = reefRows(logs.client, 'joiner');
  const out = [...linesOf(logs.host), ...linesOf(logs.client)].map((l) => /NET REEF (FAIL .*)/.exec(l)).filter(Boolean).map((m) => `reef: ${m[1]}`);
  const holed = joiner.filter((r) => r.here && r.strikes > 0);
  if (holed.length < 2) return [...out, "reef: FAIL, the friend's machine never struck the reef with the ship"];
  const last = holed.at(-1), seen = host.reduce((a, b) => (Math.abs(b.world - last.world) < Math.abs(a.world - last.world) ? b : a), host[0] ?? { world: NaN, strikes: 0, broken: 0, water: 0 });
  const rose = last.water - holed[0].water;
  const hole = last.broken > 0 && seen.broken === last.broken, water = rose >= ReefWaterRises && Math.abs(seen.water - last.water) <= ReefWaterWithin;
  out.push(`reef: ${hole ? '' : 'FAIL, '}${last.broken} patches of the ship broken on the friend's machine, ${seen.broken} on the host's, by ${last.strikes} strikes there and ${seen.strikes} heard by the host`);
  out.push(`reef: ${water ? '' : 'FAIL, '}her water rose ${rose.toFixed(2)} m3 in ${(last.world - holed[0].world).toFixed(0)} s on the friend's machine, to ${last.water.toFixed(2)}, and stood at ${seen.water.toFixed(2)} on the host's`);
  const taken = host.filter((r) => r.here && r.world > last.world), after = joiner.filter((r) => r.world > last.world);
  if (taken.length < ReefWatched) return [...out, `reef: FAIL, the host's machine ran the ship for ${taken.length} s after coming near, not ${ReefWatched}`];
  const again = [taken.at(-1).strikes - seen.strikes, (after.at(-1) ?? last).strikes - last.strikes];
  out.push(`reef: ${again[0] || again[1] ? 'FAIL, ' : ''}as the host's machine took her over, ${again[0]} strikes heard again by the host and ${again[1]} by the friend; ${taken.at(-1).broken} patches still broken`);
  return out;
}

export function farLeave(logs) {
  const lines = linesOf(logs.host);
  const find = (re) => lines.map((l) => re.exec(l)).find(Boolean);
  const left = find(/NET FARLEAVE the joiner has left; just before, the host had (-?\d+) boats and the raft at .*, (\d+) m from the village's dock, run by player (\d+)/);
  const after = find(/NET FARLEAVE AFTER boats before=(-?\d+) after=(\d+) raft=(there|gone) moved=(-?[\d.]+) m/);
  const saved = find(/NET FARLEAVE SAVE read=(yes|no)(?: raftThere=(\d) moved=(-?[\d.]+) m)?/);
  if (!left) return ['farleave: FAIL, the host never saw the joiner leave'];
  const farRun = left[3] !== '0';
  const out = [`farleave: the joiner left with the raft ${left[2]} m from the village's dock, run by player ${left[3]}${farRun ? '' : " (FAIL: the joiner's machine was not running her, so nothing was tested)"}`];
  if (!after) out.push('farleave: FAIL, the host never looked at its boats after the joiner left');
  else {
    const kept = after[3] === 'there' && +after[2] >= +after[1] && +after[4] >= 0 && +after[4] <= FarLeaveKeptWithin;
    out.push(`farleave: the host's boats ${after[1]} before, ${after[2]} after; the raft ${after[3]}${after[3] === 'there' ? `, ${after[4]} m from where it last saw her` : ''}${kept ? '' : ` (FAIL: every boat must stay, the raft within ${FarLeaveKeptWithin} m)`}`);
  }
  if (!saved) out.push('farleave: FAIL, the host never read its save back');
  else {
    const kept = saved[1] === 'yes' && saved[2] === '1' && +saved[3] >= 0 && +saved[3] <= FarLeaveKeptWithin;
    out.push(`farleave: the host's save ${saved[1] === 'yes' ? (saved[2] === '1' ? `holds the raft, ${saved[3]} m from where it last saw her` : 'has NO raft') : 'could not be read'}${kept ? '' : ` (FAIL: the save must hold the raft within ${FarLeaveKeptWithin} m)`}`);
  }
  return out;
}

export const StrainHeardWithin = 0.05, StrainHeardShare = 0.9, StrainCreaks = 0.55;

export function strain(logs) {
  const rows = (log, who) => new Map(linesOf(log).map((l) => new RegExp(`NET STRAIN ${who} world=([\\d.]+) strain=([\\d.]+) creak=([\\d.]+) broken=(\\d)`).exec(l)).filter(Boolean).map((m) => [m[1], { strain: +m[2], creak: +m[3], broken: m[4] === '1' }]));
  const host = rows(logs.host, 'host'), joiner = rows(logs.client, 'joiner');
  const shared = [...host.keys()].filter((k) => joiner.has(k) && !host.get(k).broken && !joiner.get(k).broken);
  const gaps = shared.map((k) => Math.abs(host.get(k).strain - joiner.get(k).strain)).sort((a, b) => a - b);
  const within = gaps.filter((g) => g <= StrainHeardWithin).length;
  const most = (m) => [...m.values()].reduce((a, r) => Math.max(a, r.strain), 0);
  const creaked = (m) => shared.filter((k) => m.get(k).creak > 0).length;
  const good = shared.length > 0 && within >= StrainHeardShare * shared.length && most(joiner) >= StrainCreaks && creaked(joiner) > 0;
  const said = `the mast's strain at ${shared.length} shared moments: within ${StrainHeardWithin} at ${within}, the median gap ${gaps.length ? gaps[gaps.length >> 1].toFixed(3) : '-'}, the most ${gaps.length ? gaps[gaps.length - 1].toFixed(3) : '-'}; the most strain the host ${most(host).toFixed(3)}, the joiner ${most(joiner).toFixed(3)}; the creak heard at ${creaked(host)} moments on the host, ${creaked(joiner)} on the joiner`;
  return [good ? `strain: ${said}` : `strain: FAIL (B493: the joiner must hear the mast creak, its strain within ${StrainHeardWithin} of the host's at ${StrainHeardShare * 100}% of moments): ${said}`];
}

export const MastGlowWithin = 2;

const mastGlowEvents = (log, who) => linesOf(log).map((l) => new RegExp(`NET MASTGLOW ${who} (glow on|strike) (.+?) mast (\\d+) world=([\\d.]+)(?: flash=[\\d.]+)?(?: split=(\\d))?`).exec(l)).filter(Boolean)
  .map((m) => ({ what: m[1], boat: m[2], mast: +m[3], world: +m[4], split: m[5] === '1' }));

const mastGlowRows = (log, who) => linesOf(log).map((l) => new RegExp(`NET MASTGLOW ${who} world=([\\d.]+) flash=([\\d.]+) glowing=(\\S+)`).exec(l)).filter(Boolean)
  .map((m) => ({ world: +m[1], flash: +m[2], glowing: m[3] }));

const pairedWithin = (a, b, within) => a.find((h) => b.some((j) => j.boat === h.boat && j.mast === h.mast && Math.abs(j.world - h.world) <= within));

export function mastLightning(logs) {
  const out = [];
  const host = mastGlowEvents(logs.host, 'host'), joiner = mastGlowEvents(logs.client, 'joiner');
  const glows = (e) => e.filter((x) => x.what === 'glow on'), strikes = (e) => e.filter((x) => x.what === 'strike');
  const laid = linesOf(logs.host).find((l) => l.includes('NET MASTGLOW the host lays the ship'));
  out.push(laid ? `mastlightning: ${laid.slice(laid.indexOf('the host lays'))}` : 'mastlightning: FAIL, the host never laid the ship by a storm');
  for (const l of linesOf(`${logs.host}\n${logs.client}`).filter((x) => x.includes('NET MASTGLOW FAIL'))) out.push(`mastlightning: ${l.slice(l.indexOf('NET MASTGLOW') + 13)}`);
  const glow = pairedWithin(glows(host), glows(joiner), MastGlowWithin);
  out.push(glow
    ? `mastlightning: the glow came on ${glow.boat}'s mast ${glow.mast} on both machines within ${MastGlowWithin} s (the host at ${glow.world.toFixed(2)})`
    : `mastlightning: FAIL, no glow on the same boat and mast on both machines within ${MastGlowWithin} s (the host ${glows(host).length} glows, the joiner ${glows(joiner).length})`);
  const strike = pairedWithin(strikes(host).filter((s) => s.split), strikes(joiner).filter((s) => s.split), MastGlowWithin);
  const told = linesOf(logs.host).some((l) => l.includes('LIGHTNING from the storm down')) && linesOf(logs.client).some((l) => l.includes('LIGHTNING heard from the keeper: struck Mast'));
  out.push(strike && told
    ? `mastlightning: a strike split ${strike.boat}'s mast ${strike.mast} on both machines within ${MastGlowWithin} s (the host at ${strike.world.toFixed(2)})`
    : `mastlightning: FAIL, no strike splitting the same boat's mast on both machines within ${MastGlowWithin} s (the host ${strikes(host).length} strikes, the joiner ${strikes(joiner).length}${told ? '' : '; the host\'s "from the storm down" or the joiner\'s "heard from the keeper" line is missing'})`);
  const hostRows = mastGlowRows(logs.host, 'host'), joinerRows = mastGlowRows(logs.client, 'joiner');
  const outside = [...hostRows, ...joinerRows].filter((r) => r.flash === 0);
  const glowedOutside = outside.filter((r) => r.glowing !== 'none');
  const gameGlows = linesOf(`${logs.host}\n${logs.client}`).map((l) => /LIGHTNING glow on .*flash near her ([\d.]+)/.exec(l)).filter(Boolean).map((m) => +m[1]);
  const flashless = gameGlows.filter((f) => f <= 0);
  const outsideSeen = hostRows.some((r) => r.flash === 0) && joinerRows.some((r) => r.flash === 0);
  out.push(outsideSeen && glowedOutside.length === 0 && flashless.length === 0
    ? `mastlightning: nothing glowed outside the storm (${outside.length} moments with no flash near the ship, none glowing; ${gameGlows.length} glows, each with flash near her)`
    : `mastlightning: FAIL, ${outsideSeen ? `${glowedOutside.length} moments with no flash near the ship glowed and ${flashless.length} glows had no flash near her` : 'a machine never logged a moment out of the storm'}`);
  return out;
}

const chafeEvents = (log, who) => linesOf(log).map((l) => new RegExp(`NET CHAFE ${who} (frayed|parted|whole) (.+?) sheet (\\d+) world=([\\d.]+)`).exec(l)).filter(Boolean)
  .map((m) => ({ what: m[1], boat: m[2], mast: +m[3], world: +m[4] }));

const chafeRows = (log, who) => linesOf(log).map((l) => new RegExp(`NET CHAFE ${who} world=([\\d.]+) chafe=([\\d.]+) frayed=(\\d) parted=(\\d) sheetParted=(\\d)`).exec(l)).filter(Boolean)
  .map((m) => ({ world: +m[1], chafe: +m[2], frayed: m[3] === '1', parted: m[4] === '1', sheetParted: m[5] === '1' }));

export function chafe(logs) {
  const out = [];
  const laid = linesOf(logs.host).find((l) => l.includes('NET CHAFE the host lays the raft'));
  out.push(laid ? `chafe: ${laid.slice(laid.indexOf('the host lays'))}` : 'chafe: FAIL, the host never laid the raft');
  for (const [who, log] of [['host', logs.host], ['joiner', logs.client]]) {
    const e = chafeEvents(log, who), rows = chafeRows(log, who);
    const frayed = e.find((x) => x.what === 'frayed'), parted = e.find((x) => x.what === 'parted');
    const whole = parted ? e.find((x) => x.what === 'whole' && x.world >= parted.world) : null;
    const flogged = !!parted && rows.some((r) => r.world >= parted.world && r.parted && r.sheetParted);
    const setAgain = !!whole && rows.some((r) => r.world >= whole.world && !r.parted && !r.sheetParted);
    const said = `the ${who}: frayed ${frayed ? `at ${frayed.world.toFixed(1)}` : 'NEVER'}, parted ${parted ? `at ${parted.world.toFixed(1)}${flogged ? ', its sail flogging' : ', its sail NOT flogging'}` : 'NEVER'}, whole again ${whole ? `at ${whole.world.toFixed(1)}${setAgain ? ', its sail set again' : ', its sail NOT set again'}` : 'NEVER'}`;
    out.push(frayed && flogged && setAgain ? `chafe: ${said}` : `chafe: FAIL, ${said}`);
  }
  const host = linesOf(logs.host), joiner = linesOf(logs.client);
  const closed = joiner.some((l) => l.includes('NET CHAFE joiner closes an empty hand (empty)'));
  const byHand = joiner.some((l) => l.includes('NET CHAFE joiner: the hand knotted it')) && !joiner.some((l) => l.includes('the hand did NOT knot it'));
  const reached = host.some((l) => /CHAFE .+ sheet \d+: knotted/.test(l) && !l.includes('NET CHAFE'));
  out.push(closed && byHand && reached
    ? "chafe: the joiner's empty hand knotted the parted sheet and the knot reached the host"
    : `chafe: FAIL, the joiner's knot: ${closed ? 'an empty hand closed on the end' : 'NO empty hand closed on the end'}, ${byHand ? 'the hand knotted it' : 'the hand did NOT knot it'}, ${reached ? 'the host knotted it' : 'the host NEVER knotted it'}`);
  return out;
}
