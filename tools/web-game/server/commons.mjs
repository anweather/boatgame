// The common worlds: where everybody lands who opens the plain address. There is one of them, and while it is full the next is open as well; none is ever cleared away for its age. Their codes stand in `common.json` beside the worlds, in the order they were opened; a list that cannot be read is made again from the worlds themselves. Whoever comes is given the one they were in, if there is room and somebody in it or nobody anywhere, else the first with room. The owner begins afresh by taking the list away (`fresh`, or the file itself before a new start): what was common then is a world like any other, for whoever has a key of it.
import { mkdir, readFile, rename, writeFile } from 'node:fs/promises';
import { join } from 'node:path';
import { isCode } from './parties.mjs';

export const Listed = 'common.json', Most = 40;

export class Commons {
  constructor(worlds, { seats = 8, fails = () => {} } = {}) {
    Object.assign(this, { worlds, seats, fails, all: [], last: Promise.resolve() });
  }

  get at() {
    return join(this.worlds.folder, Listed);
  }

  async begins() {
    const text = await readFile(this.at, 'utf8').catch(() => null);
    this.worlds.stays = (code) => this.has(code);
    if (text === null) return this;
    try {
      const { all } = JSON.parse(text);
      this.all = [...new Set(all.filter(isCode))].slice(0, Most);
    } catch {
      this.fails();
      await this.gathers();
    }
    return this;
  }

  async gathers() {
    const found = [];
    for (const code of this.worlds.all.keys()) {
      const world = await this.worlds.peeks(code);
      if (world?.common) found.push({ code, n: world.common });
    }
    this.all = found.sort((a, b) => a.n - b.n).map(({ code }) => code).slice(0, Most);
    return this.keeps();
  }

  has(code) {
    return this.all.includes(code);
  }

  numberOf(code) {
    return this.all.indexOf(code) + 1;
  }

  adds(code) {
    this.all.push(code);
    this.keeps();
  }

  fresh() {
    this.all = [];
    return this.keeps();
  }

  keeps() {
    const text = JSON.stringify({ all: this.all });
    this.last = this.last.then(async () => {
      await mkdir(this.worlds.folder, { recursive: true });
      await writeFile(`${this.at}.new`, text, { mode: 0o600 });
      await rename(`${this.at}.new`, this.at);
    }).catch(() => this.fails());
    return this.last;
  }

  picks(been, manyIn, not = '') {
    const all = this.all.filter((code) => code !== not).map((code) => ({ code, many: manyIn(code), at: been.get(code) ?? 0 })).filter((c) => c.many < this.seats), own = all.filter((c) => c.at).sort((a, b) => (b.many > 0) - (a.many > 0) || b.at - a.at)[0];
    return (own ?? all[0])?.code ?? null;
  }
}
