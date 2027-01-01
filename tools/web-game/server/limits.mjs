// The room server's limits in one place, what each is for said in README.md beside it, and the bucket they are counted with: it holds `most`, fills by `each` a second, and whoever asks for more than is in it is refused.
const second = 1000, minute = 60 * second, hour = 60 * minute;

export const Limits = {
  seats: 8, ofAll: 16, fromOne: 8, wants: { least: 2, been: 2 * minute, out: 24 * hour }, held: minute, empty: hour, stays: minute, unused: 2 * minute, parties: 500, connections: 1000,
  message: 4096 + 256, presence: 4096, rooms: 6,
  states: { most: 30, each: 30 }, bytes: { most: 80000, each: 40000 }, asks: { most: 12, each: 2 }, excess: { most: 300, each: 10 }, thoughts: { most: 8, each: 0.4 }, keptForWords: 2, aheads: { most: 6, each: 0.25 },
  perAddress: { connections: 40, comes: { most: 60, each: 1 }, makes: { most: 20, each: 20 / 3600 }, tells: { most: 10, each: 10 / 3600 }, went: { most: 60, each: 0.1 }, misses: { most: 5, each: 1 / 60 }, thoughts: { most: 40, each: 2 }, looks: { most: 60, each: 0.5 }, lends: { most: 10, each: 10 / 3600 }, births: { most: 24, each: 24 / 86400 } }, missCosts: 20, floodCosts: 20, wider: 4,
  hello: 5 * second, beat: 15 * second, quiet: 2 * second, silent: 4.5 * second, dead: 15 * second,
  heard: 4096, told: { most: 100, each: 100 / 3600 }, went: { most: 600, each: 10 }, known: 64, sentOut: 32, kept: 10, keepsEach: 8 * second, done: 48, didEach: 0.4 * second, born: 6 * second, lent: 10 * minute, lends: 500, wrong: { most: 60, each: 0.5 }, listed: 20,
  gathers: 30, crowded: 8, gathersMany: 60, anew: 500, waiting: 16 * 1024, drowned: 512 * 1024, look: 250,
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

const Kinds = ['comes', 'makes', 'tells', 'went', 'misses', 'thoughts', 'looks', 'lends', 'births'];

export class Addresses {
  constructor(limits) {
    Object.assign(this, { limits, all: new Map() });
  }

  of(address, now) {
    let a = this.all.get(address);
    if (!a) this.all.set(address, (a = { open: 0, name: address, ...Object.fromEntries(Kinds.map((k) => [k, new Bucket(this.limits[k], now)])) }));
    return a;
  }

  forgets(now) {
    for (const [k, a] of this.all) if (!a.open && Kinds.every((b) => a[b].filled(now) >= a[b].most)) this.all.delete(k);
  }
}

export function neighbourhood(address) {
  const plain = String(address).replace(/^::ffff:(?=\d+\.)/i, '').replace(/%.*$/, '');
  if (!plain.includes(':')) return plain;
  const [head, tail] = plain.split('::'), front = head ? head.split(':') : [], back = tail ? tail.split(':') : [], gap = plain.includes('::') ? Array(Math.max(0, 8 - front.length - back.length)).fill('0') : [];
  return [...front, ...gap, ...back].slice(0, 4).map((p) => parseInt(p, 16).toString(16)).join(':');
}

export const areaOf = (name) => (name.includes(':') ? name.split(':').slice(0, 3).join(':') : name);

export function widened({ connections, ...buckets }, by) {
  return { connections: connections * by, ...Object.fromEntries(Object.entries(buckets).map(([k, { most, each }]) => [k, { most: most * by, each: each * by }])) };
}
