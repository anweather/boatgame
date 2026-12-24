// The wind and the storms by the world's clock, as the page has them: a moment every so many seconds, the first days told beforehand by the same turned C# (airs.json, made by make.mjs), the later ones asked of it as one comes near (airs-worker.js); between two moments the wind goes from the one to the other. It decides nothing: tomorrow is the same row a day later.
const mix = (a, b, u) => a + (b - a) * u, Same = 3500, Waits = 25000;

export function between(a, b, u) {
  const x = mix(a.toward[0], b.toward[0], u), z = mix(a.toward[1], b.toward[1], u), l = Math.hypot(x, z), storms = [];
  for (const s of b.storms) {
    const was = a.storms.find((o) => Math.hypot(o.at[0] - s.at[0], o.at[1] - s.at[1]) < Same);
    storms.push(was ? { at: s.at.map((v, i) => mix(was.at[i], v, u)), wide: mix(was.wide, s.wide, u), whole: mix(was.whole, s.whole, u), life: s.life.map((v, i) => mix(was.life[i], v, u)) } : { ...s, whole: s.whole * u });
  }
  for (const s of a.storms) if (storms.length < 4 && !b.storms.some((o) => Math.hypot(o.at[0] - s.at[0], o.at[1] - s.at[1]) < Same)) storms.push({ ...s, whole: s.whole * (1 - u) });
  const turns = (((b.hour - a.hour) % 24) + 24) % 24;
  return { toward: l > 1e-3 ? [x / l, z / l] : b.toward, speed: mix(a.speed, b.speed, u), gusts: mix(a.gusts, b.gusts, u), storm: mix(a.storm, b.storm, u), rain: mix(a.rain, b.rain, u), hour: (a.hour + turns * u) % 24, sun: a.sun.map((v, i) => mix(v, b.sun[i], u)), storms };
}

export class Airs {
  constructor(told, worker = null) {
    Object.assign(this, { ...told, worker, asked: told.rows.length });
    if (!worker) return;
    setTimeout(() => {
      const own = worker();
      own.onmessage = ({ data }) => (this.rows[data.k] = data.row);
      own.postMessage({ seed: told.seed, from: told.from, each: told.each, k: this.asked });
    }, Waits);
  }

  reaches(world) {
    return (world - this.from) / this.each < this.whole() - 1;
  }

  whole() {
    while (this.rows[this.known ?? 0]) this.known = (this.known ?? 0) + 1;
    return this.known;
  }

  at(world) {
    const s = Math.max(0, (world - this.from) / this.each), last = this.whole() - 1, k = Math.min(Math.floor(s), last - 1);
    return between(this.rows[k], this.rows[k + 1], Math.min(1, s - k));
  }
}
