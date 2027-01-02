// The purse the minds are paid from. Before each call the most it can cost is taken out, afterwards the true price put in its place, by the price list (prices.json) and the tokens the answer says were used; whatever is lost, late or unclear stays paid in full. Limits for a month, a day, an hour, a party and an address, and of a common world (commons.mjs) one for all of them together and one for each person; as the month or the day runs low everybody thinks a tier less deep (and as what a party, a person or an hour may spend runs low, the large model is asked no more there, then the middle one neither: `lows`), and at the end nobody thinks at all and the rules answer. What was spent stands in one file a day (`purse-<day>.log`), a sum a line in billionths of a dollar, written before the call and read again before the next: so a server that is killed, begins again or runs twice on one folder counts what all have spent, and a clock that turns back finds its old day. A folder that cannot be read or written pays nothing. For each kind of talk it keeps how long the last ten took to the first word and to the whole line (`timed`). No party and no address is written down, and in memory they are prints with a salt of the day.
import { createHmac, randomBytes } from 'node:crypto';
import { appendFileSync, closeSync, fdatasync, fstatSync, fsyncSync, mkdirSync, openSync, readdirSync, readFileSync, readSync, writeSync } from 'node:fs';
import { rename, rm, writeFile } from 'node:fs/promises';
import { join } from 'node:path';
import { promisify } from 'node:util';

export const Prices = JSON.parse(readFileSync(new URL('prices.json', import.meta.url), 'utf8'));
export const Purses = { month: 50, day: 4, party: 0.5, address: 2, common: 3.2, person: 0.65 }, PerToken = 3.3, Low = 0.25, Scarce = 0.08, Hours = 4;
export const limitsIn = (from = process.env) => Object.fromEntries(['month', 'day', 'hour', 'party', 'address', 'common', 'person'].map((k) => [k, String(from[`MINDS_${k.toUpperCase()}`] ?? '').trim()]).filter(([, v]) => v).map(([k, v]) => [k, /^\d+(\.\d+)?$/.test(v) ? Number(v) : 0]));
const Slow = 5, Timed = 10, Nano = 1e9, KeptDays = 62, Dear = 1.1, Around = 800, Ledger = /^purse-(\d{4}-\d\d-\d\d)\.log$/, Sum = /\n([+-]\d{1,15})\./g, dayOf = (now) => new Date(now).toISOString().slice(0, 10), nanos = (dollars) => Math.ceil(dollars * Nano - 1e-3), syncs = promisify(fdatasync);
export const tokensOf = (letters) => Math.ceil(letters / PerToken);
export const sumsIn = (text) => [...text.matchAll(Sum)].reduce((n, [, v]) => n + Number(v), 0);

export function priceOf(model, { fresh = 0, read = 0, kept = 0, long = 0, out = 0, times = 1 }) {
  const p = Prices[model];
  if (!p) throw new Error(`no price for ${model}`);
  return (times * (fresh * p.in + read * p.read + kept * p.kept + long * p.long + out * p.out)) / 1e6;
}

export const mostOf = (model, { stays, now, out }) => priceOf(model, { long: Math.ceil(Buffer.byteLength(stays.join('')) / 2), fresh: Buffer.byteLength(now) + Around, out, times: Dear });

export function paidFor(model, used) {
  const counted = used && ['fresh', 'read', 'kept', 'out'].every((k) => Number.isFinite(used[k]) && used[k] >= 0) && used.fresh + used.read + used.kept + (used.long ?? 0) + used.out > 0;
  return counted ? priceOf(model, used) : null;
}

export class Purse {
  constructor({ limits = {}, folder = null, clock = () => Date.now(), fails = () => {} } = {}) {
    const all = { ...Purses, ...limits };
    Object.assign(this, { limits: { ...all, hour: all.hour ?? all.day / Hours }, folder, clock, fails, day: '', open: null, broken: false, before: 0, today: 0, own: new Map(), salt: randomBytes(16), counts: {}, slowest: [], times: {} });
  }

  get spent() {
    return { month: (this.before + this.today) / Nano, day: this.today / Nano };
  }

  get keeps() {
    return !!this.folder;
  }

  begins() {
    if (!this.folder) return;
    try {
      mkdirSync(this.folder, { recursive: true });
      const { day, counts } = JSON.parse(readFileSync(join(this.folder, 'purse.json'), 'utf8'));
      this.turns();
      if (day === this.day && counts && typeof counts === 'object') this.counts = counts;
    } catch (e) {
      if (e.code !== 'ENOENT') this.fails(e);
    }
    this.turns();
  }

  turns() {
    const day = dayOf(this.clock());
    if (day !== this.day) {
      const before = day.slice(0, 7) === this.day.slice(0, 7) ? this.before + this.today : 0;
      this.shuts();
      Object.assign(this, { day, before: this.folder ? 0 : before, today: 0, own: new Map(), salt: randomBytes(16), counts: {}, slowest: [], broken: !!this.folder });
    }
    if (!this.folder) return;
    try {
      if (!this.open) this.opens();
      this.reads();
      this.broken = false;
    } catch (e) {
      this.shuts();
      this.broken = true;
      this.fails(e);
    }
  }

  opens() {
    const { day, folder } = this, oldest = dayOf(this.clock() - KeptDays * 86400e3);
    let before = 0;
    for (const f of readdirSync(folder)) {
      const its = Ledger.exec(f)?.[1];
      if (its && its < oldest) rm(join(folder, f), { force: true }).catch(() => {});
      else if (its && its !== day && its.slice(0, 7) === day.slice(0, 7)) before += Math.max(0, sumsIn(readFileSync(join(folder, f), 'utf8')));
    }
    this.open = { file: openSync(join(folder, `purse-${day}.log`), 'a+', 0o600), at: 0, rest: '' };
    this.names(folder);
    Object.assign(this, { before, today: 0 });
  }

  names(folder) {
    const at = openSync(folder, 'r');
    try {
      fsyncSync(at);
    } catch {
    } finally {
      closeSync(at);
    }
  }

  shuts() {
    try {
      if (this.open) closeSync(this.open.file);
    } catch {}
    this.open = null;
  }

  reads() {
    const { open } = this, long = fstatSync(open.file).size;
    if (long < open.at) throw new Error('the purse has been cut short');
    if (long === open.at) return;
    const more = Buffer.alloc(long - open.at), n = readSync(open.file, more, 0, more.length, open.at), text = open.rest + more.toString('latin1', 0, n), end = text.lastIndexOf('.') + 1;
    this.today += sumsIn(text.slice(0, end));
    Object.assign(open, { at: open.at + n, rest: text.slice(end) });
  }

  writes(day, sum) {
    const text = `\n${sum < 0 ? '-' : '+'}${Math.abs(sum)}.`;
    if (!this.folder) {
      if (day === this.day) this.today += sum;
      else if (day.slice(0, 7) === this.day.slice(0, 7)) this.before += sum;
    } else if (day === this.day && this.open) {
      if (writeSync(this.open.file, text) !== text.length) throw new Error('the purse took half a line');
      this.reads();
    } else {
      appendFileSync(join(this.folder, `purse-${day}.log`), text);
      if (day.slice(0, 7) === this.day.slice(0, 7)) this.before += sum;
    }
  }

  async sure() {
    if (this.open) await syncs(this.open.file);
  }

  printed(what, name) {
    return createHmac('sha256', this.salt).update(`${what} ${name}`).digest('base64');
  }

  left() {
    this.turns();
    if (this.broken) return 0;
    return Math.min(...['month', 'day'].map((k) => (this.limits[k] > 0 ? 1 - this.spent[k] / this.limits[k] : 0)));
  }

  sinks() {
    const left = this.left();
    return left <= 0 ? 3 : left < Scarce ? 2 : left < Low ? 1 : 0;
  }

  keysFor({ party, address, common = false, person = null }) {
    return [['hour', new Date(this.clock()).getUTCHours()], [common ? 'common' : 'party', common ? 'all' : party], ['address', address], ...(common && person ? [['person', person]] : [])].map(([k, name]) => [k, this.printed(k, name)]);
  }

  lows(whose) {
    this.turns();
    const left = Math.min(...this.keysFor(whose).map(([k, key]) => (this.limits[k] > 0 ? 1 - (this.own.get(key) ?? 0) / this.limits[k] : 0)));
    return left < Scarce ? 2 : left < Low ? 1 : 0;
  }

  isOver(more = 0) {
    return ['month', 'day'].some((k) => !(Math.round((this.spent[k] + more) * Nano) <= Math.round(this.limits[k] * Nano)));
  }

  takes(most, whose) {
    this.turns();
    const day = this.day, keys = this.keysFor(whose), sum = nanos(most), { own } = this;
    if (this.broken) return this.count('broken'), null;
    if (!(most >= 0) || this.isOver(most) || keys.some(([k, key]) => !((own.get(key) ?? 0) + most <= this.limits[k] + 1e-9))) return this.count('empty'), null;
    try {
      this.writes(day, sum);
      if (this.isOver()) return this.writes(day, -sum), this.count('empty'), null;
    } catch (e) {
      this.shuts();
      this.broken = true;
      return this.fails(e), this.count('broken'), null;
    }
    const puts = (much) => keys.forEach(([, key]) => own.set(key, Math.max(0, (own.get(key) ?? 0) + much)));
    puts(most);
    let open = true;
    return (paid) => {
      if (!open) return;
      open = false;
      if (!Number.isFinite(paid) || paid < 0) return this.count('paid in full'), this.saves();
      if (paid > most) this.count('dearer than thought');
      puts(paid - most);
      try {
        if (nanos(paid) !== sum) this.writes(day, nanos(paid) - sum);
      } catch (e) {
        this.fails(e);
      }
      this.saves();
    };
  }

  count(what, n = 1) {
    this.counts[what] = (this.counts[what] ?? 0) + n;
  }

  took(ms, who) {
    this.slowest = [...this.slowest, { ms: Math.round(ms), who }].sort((a, b) => b.ms - a.ms).slice(0, Slow);
  }

  timed(talk, first, whole) {
    const all = (this.times[talk] ??= []);
    all.push([first ?? whole, whole].map(Math.round));
    if (all.length > Timed) all.shift();
  }

  saysTimes() {
    const of = (list) => ({ middle: list[list.length >> 1], worst: list.at(-1) }), by = (all, i) => of(all.map((t) => t[i]).sort((a, b) => a - b));
    return Object.fromEntries(Object.entries(this.times).map(([talk, all]) => [talk, { of: all.length, 'ms to the first word': by(all, 0), 'ms to the whole line': by(all, 1) }]));
  }

  saysByWords() {
    const out = {};
    for (const [k, v] of Object.entries(this.counts)) {
      const [, by, what] = /^words ([^:]+): (.+)$/.exec(k) ?? [];
      if (by) (out[by] ??= {})[what] = v;
    }
    return out;
  }

  saves() {
    if (!this.folder || this.writing) return void (this.again = !!this.folder);
    const file = join(this.folder, 'purse.json'), text = JSON.stringify({ day: this.day, counts: this.counts });
    this.writing = writeFile(`${file}.new`, text).then(() => rename(`${file}.new`, file)).catch((e) => this.fails(e)).finally(() => {
      this.writing = null;
      if (this.again) (this.again = false), this.saves();
    });
  }

  async ends() {
    while (this.writing) await this.writing;
    this.shuts();
  }

  says() {
    this.turns();
    const dollars = (v) => Math.ceil(v * 1e4 - 1e-6) / 1e4, n = (k) => this.counts[k] ?? 0;
    return { today: dollars(this.spent.day), 'this month': dollars(this.spent.month), 'a day at most': this.limits.day, 'an hour at most': this.limits.hour, 'a month at most': this.limits.month, sunk: this.sinks(), broken: this.broken, calls: n('calls'), refused: n('refused'), late: n('late'), failed: n('failed'), empty: n('empty'), 'paid in full': n('paid in full'), why: Object.fromEntries(Object.entries(this.counts).filter(([k]) => k.startsWith('why '))), 'broken off': n('broken off'), 'asked once more': n('asked once more'), ...Object.fromEntries(['typed', 'chosen', 'walked up', 'by itself', 'thought ahead'].map((how) => [how, Object.fromEntries(Object.entries(this.counts).filter(([k]) => k.startsWith(`${how}: `)).map(([k, v]) => [k.slice(how.length + 2), v]))])), 'by the words and the model': this.saysByWords(), 'how long, the last ten of each kind': this.saysTimes(), slowest: this.slowest };
  }
}
