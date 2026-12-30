// How far one visit came, for the sums of whoever makes the game: which stages of the voyage were reached and after how many minutes of the page being looked at, alone or with friends, and for how long it stood under thirty frames a second (twenty-nine here: a phone that saves its battery draws thirty and is not slow). A visit has no number and no name; what tells() gives holds only what is new since it was last asked, and where the visit stands now in place of where it stood then (`was`), so that a page may tell it each time it is put away and nobody is counted twice. kept() is for the same window, read anew.
export const Stages = ['woke', 'raft', 'cast off', 'squall', 'ashore', 'met', 'near', 'asked'];
const Smooth = 29, Off = 15, MostMinutes = 60, count = (v) => (Number.isFinite(v) && v > 0 ? v : 0);

export function stagesIn(walk) {
  const { key, voyage, body, life } = walk, { morning, on, row } = voyage ?? {}, told = voyage?.crossing?.told, there = new Set(), afoot = !!body?.stands && !body.swims && !on;
  if (morning?.whole) there.add('raft');
  if (on === 'raft' && row && told && Math.hypot(row[0] - told[10], row[2] - told[11]) > Off) there.add('raft').add('cast off');
  if (on === 'raft' && morning?.mastless) there.add('squall');
  if (key === 'home-hill' || (key === 'home-village' && afoot && body.at[1] > 0.2)) there.add('ashore');
  if (morning?.met || (!on && life?.all?.some((v) => v.talk && v.last && Math.hypot(v.last[0] - body.at[0], v.last[2] - body.at[2]) < 6))) there.add('met');
  if (key === 'near-village') there.add('near');
  return there;
}

export class Went {
  constructor({ phone = false, kept = null } = {}) {
    Object.assign(this, { phone, met: [], fresh: [], at: 'woke', came: null, looked: false, friends: false, played: 0, slow: 0, saidPlayed: 0, saidSlow: 0, was: null, from: null, frames: 0 });
    if (kept) this.recalls(kept);
    else this.reaches('woke');
  }

  recalls({ met, at, played, slow, was }) {
    const all = Array.isArray(met) ? met.filter((s) => Stages.includes(s)) : [];
    if (!all.includes('woke') || !Stages.includes(at)) return this.reaches('woke');
    Object.assign(this, { met: all, at, looked: true, played: count(played), slow: count(slow), was: was ?? null });
    Object.assign(this, { saidPlayed: this.played, saidSlow: this.slow });
  }

  get minutes() {
    return Math.min(MostMinutes, Math.floor(this.played / 60));
  }

  reaches(stage) {
    if (this.met.includes(stage)) return;
    this.met.push(stage);
    this.at = stage;
    this.fresh.push({ at: stage, minutes: this.minutes, friends: this.friends });
  }

  sees(there, friends) {
    this.friends = friends;
    if (!this.looked) {
      this.looked = true;
      const before = Stages.filter((s) => there.has(s));
      this.met.push(...before);
      if (before.length) this.came = this.at = before.at(-1);
      for (const f of this.fresh) f.friends = friends;
    }
    for (const s of Stages) if (there.has(s)) this.reaches(s);
  }

  frame(now) {
    this.from ??= now;
    this.frames++;
    const long = (now - this.from) / 1000;
    if (long < 1) return;
    this.played += long;
    if ((this.frames - 1) / long < Smooth) this.slow += long;
    this.from = now;
    this.frames = 1;
  }

  rests() {
    this.from = null;
    this.frames = 0;
  }

  tells() {
    const played = Math.floor(this.played - this.saidPlayed), slow = Math.min(played, Math.floor(this.slow - this.saidSlow));
    if (!this.fresh.length && played < 1) return null;
    const now = { at: this.at, minutes: this.minutes, friends: this.friends, played: Math.floor(this.played), slow: Math.floor(this.slow) }, message = { phone: this.phone, reached: this.fresh, came: this.came, was: this.was, now, played, slow };
    Object.assign(this, { fresh: [], came: null, was: now, saidPlayed: this.saidPlayed + played, saidSlow: this.saidSlow + slow });
    return message;
  }

  kept() {
    if (!this.was) return null;
    const untold = this.fresh.map((f) => f.at);
    return { met: this.met.filter((s) => !untold.includes(s)), at: this.was.at, played: this.saidPlayed, slow: this.saidSlow, was: this.was };
  }
}
