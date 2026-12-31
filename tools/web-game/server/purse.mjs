// The purse the minds are paid from: before each call its dearest price is taken out, afterwards the true one put in its place, by the price list (prices.json) and the tokens the answer says were used. Limits for a month, a day, a party and an address; as the month or the day runs low everybody thinks a tier less deep, and at the end nobody thinks at all and the rules answer. What was spent is kept in one file, sums alone, so that a server that begins again does not begin with a full purse. No party and no address is written down.
import { readFileSync } from 'node:fs';
import { mkdir, rename, writeFile } from 'node:fs/promises';
import { join } from 'node:path';

export const Prices = JSON.parse(readFileSync(new URL('prices.json', import.meta.url), 'utf8'));
export const Purses = { month: 50, day: 4, party: 0.5, address: 1 }, PerToken = 3.3, Low = 0.25, Scarce = 0.08;
export const limitsIn = (from = process.env) => Object.fromEntries(['month', 'day', 'party', 'address'].filter((k) => from[`MINDS_${k.toUpperCase()}`] && Number(from[`MINDS_${k.toUpperCase()}`]) >= 0).map((k) => [k, Number(from[`MINDS_${k.toUpperCase()}`])]));
const Slow = 5, dayOf = (now) => new Date(now).toISOString().slice(0, 10);
export const tokensOf = (letters) => Math.ceil(letters / PerToken);

export function priceOf(model, { fresh = 0, read = 0, kept = 0, out = 0 }) {
  const p = Prices[model];
  if (!p) throw new Error(`no price for ${model}`);
  return (fresh * p.in + read * p.read + kept * p.kept + out * p.out) / 1e6;
}

export class Purse {
  constructor({ limits = {}, folder = null, clock = () => Date.now(), fails = () => {} } = {}) {
    Object.assign(this, { limits: { ...Purses, ...limits }, folder, clock, fails, month: '', day: '', spent: { month: 0, day: 0 }, own: new Map(), counts: {}, slowest: [] });
    this.turns();
  }

  async begins() {
    if (!this.folder) return;
    try {
      await mkdir(this.folder, { recursive: true });
      const s = JSON.parse(readFileSync(join(this.folder, 'purse.json'), 'utf8'));
      if (s.month === this.month && s.spent.month >= 0) this.spent.month = s.spent.month;
      if (s.day === this.day && s.spent.day >= 0) Object.assign(this, { counts: s.counts ?? {}, spent: { ...this.spent, day: s.spent.day } });
    } catch (e) {
      if (e.code !== 'ENOENT') this.fails(e);
    }
  }

  turns() {
    const day = dayOf(this.clock());
    if (day.slice(0, 7) !== this.month) Object.assign(this, { month: day.slice(0, 7), spent: { ...this.spent, month: 0 } });
    if (day !== this.day) Object.assign(this, { day, spent: { ...this.spent, day: 0 }, own: new Map(), counts: {}, slowest: [] });
  }

  left() {
    this.turns();
    return Math.min(...['month', 'day'].map((k) => (this.limits[k] > 0 ? 1 - this.spent[k] / this.limits[k] : 0)));
  }

  sinks() {
    const left = this.left();
    return left <= 0 ? 3 : left < Scarce ? 2 : left < Low ? 1 : 0;
  }

  takes(most, { party, address }) {
    this.turns();
    const keys = [['party', `party ${party}`], ['address', `address ${address}`]];
    if (this.spent.month + most > this.limits.month || this.spent.day + most > this.limits.day || keys.some(([k, key]) => (this.own.get(key) ?? 0) + most > this.limits[k])) return this.count('empty'), null;
    const day = this.day, month = this.month, puts = (much) => {
      if (month === this.month) this.spent.month = Math.max(0, this.spent.month + much);
      if (day !== this.day) return;
      this.spent.day = Math.max(0, this.spent.day + much);
      for (const [, key] of keys) this.own.set(key, Math.max(0, (this.own.get(key) ?? 0) + much));
    };
    puts(most);
    let open = true;
    return (true_) => {
      if (!open) return;
      open = false;
      puts(true_ - most);
      this.keeps();
    };
  }

  count(what, n = 1) {
    this.counts[what] = (this.counts[what] ?? 0) + n;
  }

  took(ms, who) {
    this.slowest = [...this.slowest, { ms: Math.round(ms), who }].sort((a, b) => b.ms - a.ms).slice(0, Slow);
  }

  keeps() {
    if (!this.folder || this.writing) return void (this.again = !!this.folder);
    const file = join(this.folder, 'purse.json'), text = JSON.stringify({ month: this.month, day: this.day, spent: this.spent, counts: this.counts });
    this.writing = writeFile(`${file}.new`, text).then(() => rename(`${file}.new`, file)).catch((e) => this.fails(e)).finally(() => {
      this.writing = null;
      if (this.again) (this.again = false), this.keeps();
    });
  }

  async ends() {
    while (this.writing) await this.writing;
  }

  says() {
    this.turns();
    const dollars = (v) => Math.round(v * 1e4) / 1e4;
    return { today: dollars(this.spent.day), 'this month': dollars(this.spent.month), 'a day at most': this.limits.day, 'a month at most': this.limits.month, sunk: this.sinks(), calls: this.counts.calls ?? 0, refused: this.counts.refused ?? 0, late: this.counts.late ?? 0, failed: this.counts.failed ?? 0, empty: this.counts.empty ?? 0, why: Object.fromEntries(Object.entries(this.counts).filter(([k]) => k.startsWith('why '))), slowest: this.slowest };
  }
}
