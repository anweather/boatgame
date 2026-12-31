// The kept worlds on the server's disk: one file a world, `<code>.json`, written whole beside itself and then moved into its place, at most every few seconds while somebody plays, at once when the last one leaves and when the server ends. Of all worlds only code, size and day are held in memory; a world is read when somebody opens it. The file before the last ten minutes stands beside it as `<code>.before` and is taken when the newer one cannot be read; what could not be read is put aside as `<code>.sick`, never thrown away before its time. A world written by a newer version that this one may not open is put aside too (`<code>.least<n>`), and the copy the newer version left for this one is taken; it goes back the same way. A common world (commons.mjs, `stays`) is never cleared away. Gone after so many days without anybody (found so twice, an hour apart, for a clock may be wrong for a while), or when nobody has it any more.
import { copyFile, mkdir, open, readdir, readFile, rename, rm, stat } from 'node:fs/promises';
import { join } from 'node:path';
import { isCode } from './parties.mjs';
import { Least, lightened, Version, worldOf } from './world.mjs';

export const Room = { world: 200e3, all: 500e6, common: 1e6, most: 50000, days: 90, writes: 5000, looks: 500, before: 600e3, sweeps: 3600e3 }, Day = 86400e3;
const FileOf = /^([34679A-Z]{6})\.(json|before|sick|new|copy|least\d+)$/;

export class Worlds {
  constructor(folder, { room = {}, time = Date.now, fails = () => {}, format = { version: Version, least: Least } } = {}) {
    Object.assign(this, { folder, room: { ...Room, ...room }, time, fails, format, on: false, all: new Map(), size: 0, waits: new Map(), wrote: new Map(), copied: new Map(), from: new Map(), opening: new Map(), last: Promise.resolve(), sweptAt: 0, doomed: new Set(), stays: () => false });
  }

  at(code, kind = 'json') {
    return join(this.folder, `${code}.${kind}`);
  }

  async begins() {
    try {
      await mkdir(this.folder, { recursive: true });
      for (const f of await readdir(this.folder)) {
        const [, code, kind] = FileOf.exec(f) ?? [];
        if (!isCode(code)) continue;
        if (kind === 'new' || kind === 'copy') await rm(join(this.folder, f), { force: true });
        else await this.counts(code, kind);
      }
      const probe = join(this.folder, 'tried');
      await (await open(probe, 'w')).close();
      await rm(probe);
      this.on = true;
      await this.sweeps();
    } catch {
      this.fails();
    }
    if (this.on) this.timer = setInterval(() => this.looks(), this.room.looks);
    this.timer?.unref();
    return this;
  }

  async counts(code, kind = 'json') {
    const s = await stat(this.at(code, kind)).catch(() => null), own = this.all.get(code) ?? { sizes: {}, played: 0 };
    this.size += (s?.size ?? 0) - (own.sizes[kind] ?? 0);
    if (s) own.sizes[kind] = s.size;
    else delete own.sizes[kind];
    if (s && (kind === 'json' || !own.played)) own.played = kind === 'json' ? s.mtimeMs : Math.max(own.played, s.mtimeMs);
    if (Object.keys(own.sizes).length) this.all.set(code, own);
    else this.all.delete(code);
  }

  has(code) {
    return this.all.has(code);
  }

  get full() {
    return this.size >= this.room.all || this.all.size >= this.room.most;
  }

  queues(does) {
    const done = this.last.then(does).catch(() => (this.fails(), null));
    this.last = done;
    return done;
  }

  opens(code) {
    if (!this.on || !this.has(code)) return Promise.resolve(null);
    if (!this.opening.has(code)) this.opening.set(code, this.queues(() => this.reads(code)).finally(() => this.opening.delete(code)));
    return this.opening.get(code);
  }

  async read(code, kind) {
    const text = await readFile(this.at(code, kind), 'utf8').catch(() => null);
    if (text === null) return { none: true };
    try {
      const raw = JSON.parse(text);
      if (Number.isInteger(raw?.least) && raw.least > this.format.version && raw.code === code) return { newer: raw.least };
      const world = worldOf(raw, code, this.format);
      return world ? { world, least: raw.least } : { sick: true };
    } catch {
      return { sick: true };
    }
  }

  async moves(code, from, to) {
    await rename(this.at(code, from), this.at(code, to));
    await this.counts(code, from);
    await this.counts(code, to);
  }

  async reads(code) {
    const now = await this.read(code, 'json');
    if (now.world) return this.took(code, now);
    if (now.newer) await this.moves(code, 'json', `least${now.newer}`);
    if (now.sick) {
      this.fails();
      await this.moves(code, 'json', 'sick');
    }
    const kinds = Object.keys(this.all.get(code)?.sizes ?? {}).filter((k) => k.startsWith('least')).map((k) => Number(k.slice(5))).filter((n) => n <= this.format.version).sort((a, b) => b - a);
    for (const kind of [...(now.newer ? [] : ['before']), ...kinds.map((n) => `least${n}`), ...(now.newer ? ['before'] : [])]) {
      const old = await this.read(code, kind);
      if (old.world) return this.took(code, old);
    }
    return null;
  }

  async peeks(code) {
    if (!this.on || !this.has(code)) return null;
    for (const kind of ['json', 'before']) {
      const { world } = await this.read(code, kind);
      if (world) return world;
    }
    return null;
  }

  took(code, { world, least }) {
    this.from.set(code, least);
    return world;
  }

  keeps(code, snap, now = false) {
    if (!this.on || (!this.has(code) && this.full && !this.stays(code))) return false;
    this.waits.set(code, snap);
    if (now) this.wrote.delete(code);
    return true;
  }

  looks() {
    const now = this.time();
    for (const [code] of this.waits) if (!(Math.abs(now - (this.wrote.get(code) ?? -1e15)) < this.room.writes)) this.writes(code);
    if (now - this.sweptAt >= this.room.sweeps || now < this.sweptAt) this.queues(() => this.sweeps());
  }

  writes(code) {
    const snap = this.waits.get(code);
    if (!snap) return this.last;
    this.waits.delete(code);
    this.wrote.set(code, this.time());
    return this.queues(() => this.lays(code, snap));
  }

  async lays(code, snap) {
    const world = snap();
    if (!world) return;
    const text = lightened(world, world.common ? this.room.common : this.room.world), had = this.all.get(code)?.sizes.json, long = text ? Buffer.byteLength(text) : Infinity;
    if (long > (had ?? 0) && this.size - (had ?? 0) + long > this.room.all) return this.fails();
    const file = await open(this.at(code, 'new'), 'w', 0o600);
    try {
      await file.writeFile(text);
      await file.sync();
    } finally {
      await file.close();
    }
    if (had !== undefined) await this.copies(code);
    await rename(this.at(code, 'new'), this.at(code));
    await this.counts(code);
  }

  async copies(code) {
    const now = this.time(), least = this.from.get(code);
    if (least !== undefined && least < this.format.least) await this.copy(code, `least${least}`);
    this.from.delete(code);
    if (Math.abs(now - (this.copied.get(code) ?? -1e15)) < this.room.before) return;
    this.copied.set(code, now);
    await this.copy(code, 'before');
  }

  async copy(code, to) {
    await copyFile(this.at(code), this.at(code, 'copy'));
    await rename(this.at(code, 'copy'), this.at(code, to));
    await this.counts(code, to);
  }

  async settles(code) {
    if (this.waits.has(code)) await this.writes(code);
    await this.last;
  }

  forgets(code) {
    for (const m of [this.wrote, this.copied, this.from]) m.delete(code);
  }

  async goes(code) {
    this.waits.delete(code);
    this.forgets(code);
    this.doomed.delete(code);
    for (const kind of Object.keys(this.all.get(code)?.sizes ?? {})) {
      await rm(this.at(code, kind), { force: true });
      await this.counts(code, kind);
    }
  }

  removes(code) {
    this.waits.delete(code);
    return this.queues(() => this.goes(code));
  }

  async sweeps() {
    this.sweptAt = this.time();
    const old = this.sweptAt - this.room.days * Day;
    for (const [code, { played }] of [...this.all]) {
      const { world } = played > old || this.waits.has(code) ? {} : await this.read(code, 'json');
      if (this.stays(code) || played > old || this.waits.has(code) || world?.played > old) this.doomed.delete(code);
      else if (!this.doomed.has(code)) this.doomed.add(code);
      else await this.goes(code);
    }
  }

  async ends() {
    clearInterval(this.timer);
    for (const code of [...this.waits.keys()]) this.writes(code);
    await this.last;
  }
}
