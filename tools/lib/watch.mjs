// Watches the PC beside a timing (tools/measure/bench.mjs, tools/measure/watched.mjs): once a second the card's load, temperature, clock, power, memory and what holds it back (one nvidia-smi), the processor's whole load and its busiest thread, on Windows its clock and the other programs that take over 5% of it (one typeperf, every five seconds, for reading every program costs a little), into <results>.pc.csv; then says for each view whether the card or the processor held it back, by its milliseconds and never by the load, for one full thread of 16 reads as 6%. The processor's temperature is left out: Windows gives it only to a driver with administrator rights, and a falling clock tells the same. On a machine that lacks one of the sources its columns stay empty. The results do not say when a view began, so the watching is of the whole run.
import { spawn } from 'node:child_process';
import { appendFileSync, writeFileSync } from 'node:fs';
import os from 'node:os';
import { benchRows } from './nightly.mjs';

export const head = 'time,card_load,card_temp,card_mhz,card_watts,card_memory_mb,card_held,cpu_load,cpu_busiest,cpu_mhz,free_memory_mb,others';
const cardFields = 'utilization.gpu,temperature.gpu,clocks.gr,power.draw,memory.used,clocks_event_reasons.active';
const idleBit = 0x1, heatBits = 0x20 | 0x40, powerBits = 0x4 | 0x80, eitherBit = 0x8;
const ours = /^(_total|idle|boat|nvidia-smi|typeperf|conhost|memory compression)$/i;
export const even = 0.1, falls = 0.05, takesMuch = 5, loaded = 50, countersEvery = 5;

export const pcFile = (results) => `${results.replace(/\.csv$/i, '')}.pc.csv`;

export function cardLine(line) {
  const v = line.split(',').map((c) => c.trim());
  if (v.length !== 6 || !Number.isFinite(Number(v[0]))) return null;
  const n = (c) => (Number.isFinite(Number(c)) ? Number(c) : null);
  return { load: n(v[0]), temp: n(v[1]), mhz: n(v[2]), watts: n(v[3]), memory: n(v[4]), held: heldBy(Number(v[5])) };
}

export function heldBy(bits) {
  if (!Number.isFinite(bits)) return '';
  if (bits & idleBit) return 'idle';
  return [bits & heatBits ? 'heat' : '', bits & powerBits ? 'power' : '', bits & eitherBit ? 'heat-or-power' : ''].filter(Boolean).join('+');
}

const quoted = (line) => [...line.matchAll(/"([^"]*)"/g)].map((m) => m[1]);

export function countersOf(header, threads) {
  const names = quoted(header).slice(1).map((n) => ({ program: /\\Process\((.*)\)\\/i.exec(n)?.[1], clock: /% Processor Performance/i.test(n) }));
  return (line) => {
    const cells = quoted(line).slice(1);
    if (cells.length !== names.length) return null;
    const took = {};
    let clock = null;
    names.forEach((n, i) => {
      const x = parseFloat(cells[i]);
      if (!Number.isFinite(x)) return;
      if (n.clock) clock = x;
      const program = n.program?.replace(/#\d+$/, '').replaceAll(',', ' ');
      if (program && !ours.test(program)) took[program] = (took[program] ?? 0) + x / threads;
    });
    return { clock, others: Object.entries(took).filter(([, share]) => share >= takesMuch).sort((a, b) => b[1] - a[1]).map(([name, share]) => `${name} ${share.toFixed(0)}%`) };
  };
}

export function loadBetween(before, now) {
  const busy = now.map((c, i) => {
    const spent = Object.keys(c.times).reduce((sum, k) => sum + c.times[k] - before[i].times[k], 0);
    return spent > 0 ? 100 * (1 - (c.times.idle - before[i].times.idle) / spent) : 0;
  });
  return { load: busy.reduce((a, b) => a + b, 0) / Math.max(busy.length, 1), busiest: Math.max(0, ...busy) };
}

export function rowOf(time, card, cpu, clock, free, others) {
  const say = (x, digits = 0) => (x === null || x === undefined ? '' : x.toFixed(digits));
  return [time, say(card?.load), say(card?.temp), say(card?.mhz), say(card?.watts), say(card?.memory), card?.held ?? '', say(cpu.load), say(cpu.busiest), say(clock), say(free), others.join('; ')].join(',');
}

function listen(program, args, line) {
  let left = '';
  const child = spawn(program, args, { stdio: ['ignore', 'pipe', 'ignore'], windowsHide: true });
  child.on('error', () => {});
  child.stdout.on('data', (d) => {
    const parts = (left + d).split(/\r?\n/);
    left = parts.pop();
    parts.filter(Boolean).forEach(line);
  });
  return child;
}

export function watchPc(results, { every = 1000, platform = process.platform } = {}) {
  const file = pcFile(results), threads = os.cpus().length, base = os.cpus()[0]?.speed ?? 0;
  let card = null, counters = null, seen = { clock: null, others: [] }, before = os.cpus();
  writeFileSync(file, `${head}\n`);
  const children = [listen('nvidia-smi', [`--query-gpu=${cardFields}`, '--format=csv,noheader,nounits', '-l', '1'], (l) => { card = cardLine(l) ?? card; })];
  if (platform === 'win32') {
    children.push(listen('typeperf', ['-si', String(countersEvery), '\\Processor Information(_Total)\\% Processor Performance', '\\Process(*)\\% Processor Time'], (l) => {
      if (l.startsWith('"(PDH')) counters = countersOf(l, threads);
      else if (counters) seen = counters(l) ?? seen;
    }));
  }
  const timer = setInterval(() => {
    const now = os.cpus();
    appendFileSync(file, `${rowOf(new Date().toTimeString().slice(0, 8), card, loadBetween(before, now), seen.clock === null ? null : base * seen.clock / 100, os.freemem() / 1048576, seen.others)}\n`);
    before = now;
  }, every);
  const stop = () => { clearInterval(timer); for (const c of children) if (c.exitCode === null) c.kill(); process.removeListener('exit', stop); return file; };
  process.on('exit', stop);
  return stop;
}

export function readWatched(text) {
  const [keys, ...rows] = text.split(/\r?\n/).filter(Boolean).map((l) => l.split(','));
  const at = (r, k) => r[keys.indexOf(k)] ?? '';
  const n = (r, k) => (at(r, k) === '' ? null : Number(at(r, k)));
  return rows.map((r) => ({ load: n(r, 'card_load'), temp: n(r, 'card_temp'), mhz: n(r, 'card_mhz'), watts: n(r, 'card_watts'), held: at(r, 'card_held'), cpuLoad: n(r, 'cpu_load'), cpuBusiest: n(r, 'cpu_busiest'), cpuMhz: n(r, 'cpu_mhz'), free: n(r, 'free_memory_mb'), others: at(r, 'others').split('; ').filter(Boolean) }));
}

export function heldBack(card, processor) {
  if (!(card > 0) || !(processor > 0)) return '?';
  if (Math.abs(card - processor) <= even * Math.max(card, processor)) return 'BOTH';
  return card > processor ? 'CARD' : 'PROCESSOR';
}

export function viewsHeld(csv) {
  const rows = csv.split(/\r?\n/).filter((l) => l && !l.startsWith('#')).map((l) => l.split(','));
  const at = Object.fromEntries((rows[0] ?? []).map((k, i) => [k, i]));
  return Object.keys(benchRows(csv)).map((view) => {
    const r = rows.find((x) => x[0] === view), [fps, main, render, card] = ['fps', 'main_ms', 'render_ms', 'gpu_ms'].map((k) => Number(r[at[k]]));
    return { view, fps, main, render, card, word: heldBack(card, Math.max(main, render)) };
  });
}

const middle = (list) => [...list].sort((a, b) => a - b)[list.length >> 1];
const known = (rows, k) => rows.map((r) => r[k]).filter((x) => x !== null);
const span = (list, unit) => (list.length ? `${middle(list).toFixed(0)}${unit} (${Math.min(...list).toFixed(0)} to ${Math.max(...list).toFixed(0)})` : 'not known');

export function saidOf(views, rows) {
  const count = (w) => views.filter((v) => v.word === w).length, busy = rows.filter((r) => r.load >= loaded && r.held !== 'idle');
  const lines = views.map((v) => `  ${v.word.padEnd(9)} ${v.view.padEnd(16)} ${v.fps.toFixed(0).padStart(4)} frames  card ${v.card.toFixed(1)} ms, main thread ${v.main.toFixed(1)}, drawing thread ${v.render.toFixed(1)}`);
  lines.push(`held back: the card in ${count('CARD')} views, the processor in ${count('PROCESSOR')}, both alike in ${count('BOTH')}`);
  const temps = known(rows, 'temp'), reasons = [...new Set(busy.flatMap((r) => r.held.split('+')).filter(Boolean))];
  lines.push(temps.length ? `the card: at most ${Math.max(...temps)} degrees, ${span(known(busy, 'mhz'), ' MHz')} at work, ${span(known(busy, 'watts'), ' W')}, ${reasons.length ? `held back by ${reasons.map((r) => r.replaceAll('-', ' ')).join(' and ')} in ${busy.filter((r) => r.held).length} of ${busy.length} seconds` : 'never held back by heat or power'}` : 'the card: this machine does not tell');
  const most = {};
  for (const r of rows) for (const o of r.others) {
    const [, name, share] = /^(.*) (\d+)%$/.exec(o) ?? [];
    if (name) most[name] = { seconds: (most[name]?.seconds ?? 0) + 1, share: Math.max(most[name]?.share ?? 0, Number(share)) };
  }
  const others = Object.entries(most).sort((a, b) => b[1].seconds - a[1].seconds).slice(0, 4).map(([name, m]) => `${name} (up to ${m.share}%, ${m.seconds} of ${rows.length} seconds)`);
  lines.push(`the processor: ${span(known(rows, 'cpuLoad'), '%')} of the whole, its busiest thread ${span(known(rows, 'cpuBusiest'), '%')}, ${span(known(rows, 'cpuMhz'), ' MHz')}, ${rows.length ? `at least ${Math.min(...known(rows, 'free')).toFixed(0)} MB free` : 'not watched'}; other programs over ${takesMuch}%: ${others.join(', ') || 'none'}`);
  const clocks = known(busy, 'mhz'), best = Math.max(...clocks), slow = clocks.filter((c) => c < best * (1 - falls)).length;
  if (clocks.length > 2 && slow > 0) lines.push(`WARNING: the card's clock fell over ${falls * 100}% below its best (${best} MHz) in ${slow} of its ${clocks.length} seconds at work, to ${Math.min(...clocks)} MHz: do not hold these times against another run's`);
  return lines;
}
