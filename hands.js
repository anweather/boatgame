// The hands that make a world: one worker for the chart's own questions and a few that make islands, the ones wanted first being made first. The engine is fetched and unpacked once for all of them.
let engine;

async function unpacked(parts, said) {
  const texts = await Promise.all(parts.map(async (p) => {
    const [text] = await (await fetch(`./engine/${p}`)).json();
    said(text.length);
    return text;
  }));
  const packed = Uint8Array.from(atob(texts.join('')), (c) => c.charCodeAt(0));
  return new Uint8Array(await new Response(new Blob([packed]).stream().pipeThrough(new DecompressionStream('gzip'))).arrayBuffer());
}

export function fetchEngine(said = () => {}) {
  return (engine ??= (async () => {
    const list = await (await fetch('./engine/engine.json')).json();
    let had = 0;
    const files = {};
    await Promise.all(list.files.map(async (f) => {
      files[f.name] = await unpacked(f.parts, (n) => said((had += n) / list.length));
    }));
    return { list, files };
  })());
}

function shoalsOf(heights, n) {
  const picture = new ImageData(n, n);
  heights.forEach((h, k) => {
    if (h >= 0 || h < -100) return;
    picture.data.set(h > -20 ? [255, 90, 54, 190] : [255, 214, 140, 110], k * 4);
  });
  return picture;
}

class Hand {
  constructor() {
    this.worker = new Worker(new URL('./worker.js', import.meta.url), { type: 'module' });
    this.asked = new Map();
    this.next = 1;
    this.worker.onmessage = ({ data }) => {
      const { yes, no } = this.asked.get(data.id);
      this.asked.delete(data.id);
      if (data.wrong) no(new Error(data.wrong));
      else yes(data.told);
    };
    this.worker.onerror = (e) => {
      for (const { no } of this.asked.values()) no(new Error(e.message || 'the worker could not start'));
      this.asked.clear();
    };
  }

  ask(ask, given, moved = []) {
    return new Promise((yes, no) => {
      this.asked.set(this.next, { yes, no });
      this.worker.postMessage({ id: this.next++, ask, with: given }, moved);
    });
  }

  async wake({ list, files }, data) {
    const own = Object.fromEntries(list.files.filter((f) => !f.data).map((f) => [f.name, files[f.name]]));
    await this.ask('wake', { files: own, assembly: list.assembly });
    for (const f of list.files) if (f.data && data(f.name)) await this.ask('file', { name: f.name, bytes: files[f.name] });
  }
}

export const makersHere = () => {
  const cores = navigator.hardwareConcurrency || 4, small = matchMedia('(pointer: coarse)').matches;
  return Math.max(1, Math.min(small ? 2 : 6, cores - 1));
};

export class World {
  constructor(seed, makers = makersHere()) {
    this.seed = seed;
    this.islands = new Map();
    this.made = new Map();
    this.grounds = new Set();
    this.rockfalls = new Map();
    this.waiting = [];
    this.heard = new Set();
    this.gone = false;
    this.makers = makers;
    this.chart = new Hand();
    this.hands = [this.chart];
  }

  say(what, about) {
    for (const f of this.heard) f(what, about);
  }

  async begin(said) {
    const found = await fetchEngine(said);
    await this.chart.wake(found, (n) => !n.endsWith('.walls'));
    this.told = await this.chart.ask('begin', { seed: this.seed });
    for (const i of this.told.islands) this.islands.set(i.key, i);
    for (const i of this.told.handed) this.islands.set(i.key, { ...i, x: i.x, handed: true, kind: i.name, km: 0 });
    const dock = this.told.dock;
    this.order((i) => this.apart(i.x, i.z, dock[0], dock[1]));
    for (let k = 0; k < this.makers; k++) this.maker(found);
    this.chart.ask('still').then((s) => ((this.still = s), this.say('still')));
    this.chart.ask('creatures').then((c) => ((this.creatures = c), this.say('creatures')));
    return this.told;
  }

  apart(x, z, ax, az) {
    const { around } = this.told, d = ((((x - ax + around / 2) % around) + around) % around) - around / 2;
    return Math.hypot(d, z - az);
  }

  order(by) {
    const waits = [...this.islands.values()].filter((i) => !this.made.has(i.key) && !this.inHand?.has(i.key));
    const off = new Map(waits.map((i) => [i.key, by(i)]));
    this.waiting = waits.map((i) => i.key).sort((a, b) => off.get(a) - off.get(b));
  }

  async maker(found) {
    const hand = new Hand();
    this.hands.push(hand);
    this.inHand ??= new Set();
    this.jobs ??= [];
    try {
      await hand.wake(found, (n) => !n.endsWith('.txt'));
      await hand.ask('begin', { seed: this.seed });
    } catch (e) {
      this.say('trouble', e.message);
      return;
    }
    while (!this.gone) {
      const job = this.jobs.shift();
      if (job) {
        try {
          job.yes(await hand.ask(job.ask, job.given));
        } catch (e) {
          job.no(e);
        }
        continue;
      }
      const key = this.waiting.shift();
      if (key === undefined) {
        await new Promise((f) => (this.idle ??= []).push(f));
        continue;
      }
      this.inHand.add(key);
      try {
        this.take(key, await hand.ask('island', { key, day: 0, most: 200 }));
      } catch (e) {
        this.made.set(key, { key, wrong: e.message, sites: [], cliffs: [], looks: [] });
        this.say('island', key);
      }
      this.inHand.delete(key);
    }
  }

  stir() {
    const idle = this.idle ?? [];
    this.idle = [];
    for (const f of idle) f();
  }

  job(ask, given) {
    return new Promise((yes, no) => {
      this.jobs.push({ ask, given, yes, no });
      this.stir();
    });
  }

  async take(key, { told, rgba, heights }) {
    this.made.set(key, told);
    const shoals = shoalsOf(new Int16Array(heights.buffer, heights.byteOffset, heights.length / 2), told.n);
    this.chart.ask('ground', { key, reach: told.reach, n: told.n, heights }, [heights.buffer]).then(() => {
      this.grounds.add(key);
      this.say('ground', key);
    });
    told.picture = await createImageBitmap(new ImageData(new Uint8ClampedArray(rgba.buffer, rgba.byteOffset, rgba.length), told.n, told.n));
    told.shoals = await createImageBitmap(shoals);
    this.say('island', key);
  }

  first(keys) {
    const want = new Set(keys);
    this.waiting = [...keys.filter((k) => this.waiting.includes(k)), ...this.waiting.filter((k) => !want.has(k))];
    this.stir();
  }

  async finer(key) {
    const told = this.made.get(key);
    if (!told || told.fine || told.wrong) return;
    told.fine = true;
    const { told: again, rgba } = await this.job('island', { key, day: 0, most: 720 });
    told.finePicture = await createImageBitmap(new ImageData(new Uint8ClampedArray(rgba.buffer, rgba.byteOffset, rgba.length), again.n, again.n));
    this.say('island', key);
  }

  async rockfall(key) {
    if (!this.rockfalls.has(key)) this.rockfalls.set(key, this.job('rockfall', { key }));
    return this.rockfalls.get(key);
  }

  async passage(points, boat, at, said = () => {}) {
    const wants = await this.chart.ask('wants', { points });
    const left = () => wants.filter((k) => !this.grounds.has(k));
    this.first(wants);
    if (left().length) {
      await new Promise((yes) => {
        const look = () => {
          const n = left().filter((k) => !this.made.get(k)?.wrong).length;
          said(n);
          if (n > 0) return;
          this.heard.delete(look);
          yes();
        };
        this.heard.add(look);
        look();
      });
    }
    return this.chart.ask('passage', { points, boat, at });
  }

  end() {
    this.gone = true;
    this.stir();
    for (const h of this.hands) h.worker.terminate();
  }
}
