// The room server's limits in one place, what each is for said in README.md beside it, and the bucket they are counted with: it holds `most`, fills by `each` a second, and whoever asks for more than is in it is refused.
const second = 1000, minute = 60 * second, hour = 60 * minute;

export const Limits = {
  seats: 8, held: minute, empty: hour, parties: 500, connections: 1000,
  message: 4096 + 256, presence: 4096, rooms: 6,
  states: { most: 30, each: 30 }, bytes: { most: 80000, each: 40000 }, asks: { most: 12, each: 2 }, excess: { most: 300, each: 10 }, thoughts: { most: 8, each: 0.4 },
  perAddress: { connections: 40, comes: { most: 60, each: 1 }, makes: { most: 20, each: 20 / 3600 }, tells: { most: 10, each: 10 / 3600 }, went: { most: 60, each: 0.1 }, misses: { most: 5, each: 1 / 60 } }, missCosts: 20, floodCosts: 20,
  hello: 5 * second, beat: 15 * second, quiet: 2 * second, silent: 4.5 * second, dead: 15 * second,
  heard: 4096, told: { most: 100, each: 100 / 3600 }, went: { most: 600, each: 10 }, known: 64, sentOut: 32, kept: 10, keepsEach: 8 * second, done: 48, didEach: 0.4 * second,
  gathers: 30, waiting: 16 * 1024, drowned: 512 * 1024, look: 250,
};

export class Bucket {
  constructor({ most, each }, now) {
    Object.assign(this, { most, each, has: most, at: now });
  }

  filled(now) {
    this.has = Math.min(this.most, this.has + (Math.max(0, now - this.at) * this.each) / 1000);
    this.at = now;
    return this.has;
  }

  takes(n, now) {
    if (this.filled(now) < n) return false;
    this.has -= n;
    return true;
  }

  until(n, now) {
    return Math.max(0, ((n - this.filled(now)) / this.each) * 1000);
  }
}

export class Addresses {
  constructor(limits) {
    Object.assign(this, { limits, all: new Map() });
  }

  of(address, now) {
    let a = this.all.get(address);
    if (!a) this.all.set(address, (a = { open: 0, comes: new Bucket(this.limits.comes, now), makes: new Bucket(this.limits.makes, now), tells: new Bucket(this.limits.tells, now), went: new Bucket(this.limits.went, now), misses: new Bucket(this.limits.misses, now), name: address }));
    return a;
  }

  forgets(now) {
    for (const [k, a] of this.all) if (!a.open && ['comes', 'makes', 'tells', 'went', 'misses'].every((b) => a[b].filled(now) >= a[b].most)) this.all.delete(k);
  }
}

export function neighbourhood(address) {
  const plain = String(address).replace(/^::ffff:(?=\d+\.)/i, '').replace(/%.*$/, '');
  if (!plain.includes(':')) return plain;
  const [head, tail] = plain.split('::'), front = head ? head.split(':') : [], back = tail ? tail.split(':') : [], gap = plain.includes('::') ? Array(Math.max(0, 8 - front.length - back.length)).fill('0') : [];
  return [...front, ...gap, ...back].slice(0, 4).map((p) => parseInt(p, 16).toString(16)).join(':');
}
