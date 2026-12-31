// What the room server hears of players and keeps, and nothing of who they are: what somebody would do next, in their own words (`told-<day>.jsonl`, a line each), and how far visits came, as sums alone (`counts-<day>.json`: a name of what is counted, and how many). A day is a day of UTC. What is asked of it is believed only as far as `toldOf` and `wentOf` let it through; a disk that is full or slow costs what was said and nothing else. How to read it: heard.mjs.
import { createHmac, randomBytes } from 'node:crypto';
import { appendFile, mkdir, readdir, readFile, rename, rm, stat, writeFile } from 'node:fs/promises';
import { join } from 'node:path';

export const Stages = ['woke', 'raft', 'cast off', 'squall', 'ashore', 'met', 'near', 'asked'], Faces = ['good', 'so so', 'not good'], Places = ['beach', 'sea', 'village', 'hill', 'near', 'caps', 'mountain', 'salt'];
export const Kinds = ['phone alone', 'phone friends', 'computer alone', 'computer friends'], Shares = ['never', 'under a tenth', 'under half', 'half or more'];
export const WordsLong = 300, MostMinutes = 60, MostSeconds = 6 * 3600, ToldFile = /^told-(\d{4}-\d\d-\d\d)\.jsonl$/, CountsFile = /^counts-(\d{4}-\d\d-\d\d)\.json$/;
export const Room = { day: 256 * 1024, all: 16 * 1024 * 1024, days: 60, waits: 50, writes: 10000 };

const Secret = 'keeper.key', plain = (v) => v !== null && typeof v === 'object' && !Array.isArray(v), whole = (v, most) => (Number.isFinite(v) && v >= 0 ? Math.min(most, Math.floor(v)) : null);

export function cleanedWords(words) {
  const text = String(words).toWellFormed().normalize('NFC').replace(/\s+/g, ' ').replace(/[\p{C}\p{Zl}\p{Zp}]/gu, (c) => (c === '\u200d' ? c : '')).replace(/\/p\/[a-z0-9]{6}(?![a-z0-9])/gi, '/p/...').trim();
  return Array.from(text).slice(0, WordsLong).join('').trim();
}

export function toldOf(said) {
  if (!plain(said) || typeof (said.words ?? '') !== 'string') return null;
  const face = Faces.includes(said.face) ? said.face : null, words = cleanedWords(said.words ?? ''), people = whole(said.people, 64);
  if (!face && !words) return null;
  return { face, words, where: Places.includes(said.where) ? said.where : null, after: Stages.includes(said.after) ? said.after : null, minutes: whole(said.minutes, 24 * 60), people: people || 1, phone: said.phone === true, version: /^[0-9a-f]{7,40}$/.test(said.version) ? said.version.slice(0, 8) : null };
}

const kindOf = (phone, friends) => `${phone ? 'phone' : 'computer'} ${friends ? 'friends' : 'alone'}`;
export const shareOf = (slow, played) => Shares[slow <= 0 ? 0 : slow < played / 10 ? 1 : slow < played / 2 ? 2 : 3];

function stopOf(stop, phone) {
  if (!plain(stop) || !Stages.includes(stop.at)) return null;
  const minutes = whole(stop.minutes, MostMinutes), played = whole(stop.played, MostSeconds), slow = whole(stop.slow, MostSeconds), kind = kindOf(phone, stop.friends === true);
  return minutes === null || played === null || slow === null ? null : [`stopped/${stop.at}/${kind}`, `long/${kind}/${minutes}`, `slow/${kind}/${shareOf(slow, played)}`];
}

export function wentOf(said) {
  if (!plain(said) || !Array.isArray(said.reached) || said.reached.length > Stages.length) return null;
  const phone = said.phone === true, more = new Map(), adds = (name, n) => n && more.set(name, (more.get(name) ?? 0) + n), met = new Set();
  for (const r of said.reached) {
    const minutes = plain(r) ? whole(r.minutes, MostMinutes) : null;
    if (minutes === null || !Stages.includes(r.at) || met.has(r.at)) return null;
    met.add(r.at);
    adds(`reached/${r.at}/${kindOf(phone, r.friends === true)}/${minutes}`, 1);
  }
  const now = stopOf(said.now, phone), was = said.was ? stopOf(said.was, phone) : null, played = whole(said.played, MostSeconds), slow = whole(said.slow, MostSeconds);
  if (!now || (said.was && !was) || played === null || slow === null || slow > played) return null;
  if (said.came !== undefined && said.came !== null) {
    if (!Stages.includes(said.came)) return null;
    adds(`came/${said.came}`, 1);
  }
  for (const name of now) adds(name, 1);
  for (const name of was ?? []) adds(name, -1);
  adds(`played/${phone ? 'phone' : 'computer'}`, played);
  adds(`played slowly/${phone ? 'phone' : 'computer'}`, slow);
  return more;
}

export const dayOf = (at) => new Date(at).toISOString().slice(0, 10);

export class Hears {
  constructor(folder, { room = {}, time = Date.now, fails = () => {} } = {}) {
    Object.assign(this, { folder, room: { ...Room, ...room }, time, fails, sums: {}, day: '', changed: false, waiting: 0, last: Promise.resolve(), size: 0, daySize: 0, broken: true, timer: null });
  }

  async begins() {
    await this.queues(async () => {
      await mkdir(this.folder, { recursive: true });
      await this.turns();
    });
    this.timer = setInterval(() => this.queues(() => this.writes()), this.room.writes);
    this.timer.unref();
  }

  async ends() {
    clearInterval(this.timer);
    await this.last;
    await this.writes().catch(() => this.fails());
  }

  queues(does) {
    this.waiting++;
    const done = this.last.then(does).then((v) => v ?? true, () => (this.fails(), false)).finally(() => this.waiting--);
    this.last = done;
    return done;
  }

  async turns() {
    const day = dayOf(this.time());
    if (day === this.day) return;
    if (this.day) await this.saves().catch(() => this.fails());
    const oldest = dayOf(this.time() - (this.room.days - 1) * 86400e3);
    let size = 0;
    this.daySize = 0;
    for (const f of await readdir(this.folder)) {
      if (/^counts-.*\.new$/.test(f)) await rm(join(this.folder, f), { force: true });
      const its = (ToldFile.exec(f) ?? CountsFile.exec(f))?.[1];
      if (!its) continue;
      if (its < oldest) {
        await rm(join(this.folder, f), { force: true });
        continue;
      }
      const long = (await stat(join(this.folder, f))).size;
      size += long;
      if (its === day && ToldFile.test(f)) this.daySize = long;
    }
    const sums = await readFile(join(this.folder, `counts-${day}.json`), 'utf8').then((t) => JSON.parse(t), () => ({}));
    Object.assign(this, { day, size, changed: false, broken: true, sums: plain(sums) ? sums : {} });
  }

  told(said) {
    if (this.waiting >= this.room.waits) return Promise.resolve(false);
    return this.queues(async () => {
      await this.turns();
      const at = new Date(this.time()).toISOString().slice(0, 16), line = `${JSON.stringify({ at: `${at}Z`, ...said })}\n`, long = Buffer.byteLength(line);
      if (this.daySize + long > this.room.day || this.size + long > this.room.all) return false;
      const text = this.broken && this.daySize ? `\n${line}` : line;
      this.broken = true;
      await appendFile(join(this.folder, `told-${this.day}.jsonl`), text);
      this.broken = false;
      this.daySize += Buffer.byteLength(text);
      this.size += Buffer.byteLength(text);
      return true;
    });
  }

  counts(more) {
    if (this.waiting >= this.room.waits) return false;
    this.queues(async () => {
      await this.turns();
      for (const [name, n] of more) this.sums[name] = (this.sums[name] ?? 0) + n;
      this.changed = true;
    });
    return true;
  }

  async writes() {
    await this.turns();
    await this.saves();
  }

  async saves() {
    if (!this.changed) return;
    const file = join(this.folder, `counts-${this.day}.json`), text = `${JSON.stringify(this.sums)}\n`, was = await stat(file).then((s) => s.size, () => 0);
    if (this.size - was + text.length > this.room.all) return;
    await writeFile(`${file}.new`, text);
    await rename(`${file}.new`, file);
    this.size += text.length - was;
    this.changed = false;
  }
}

export async function secretIn(folder) {
  const fresh = randomBytes(32);
  if (!folder) return fresh;
  const file = join(folder, Secret);
  try {
    const kept = await readFile(file).catch(() => null);
    if (kept?.length === 32) return kept;
    await mkdir(folder, { recursive: true });
    await writeFile(file, fresh, { mode: 0o600 });
  } catch {}
  return fresh;
}

export const keeperOf = (secret, code) => createHmac('sha256', secret).update(code).digest('hex').slice(0, 32);
