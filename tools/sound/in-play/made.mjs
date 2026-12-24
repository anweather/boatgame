// The few clips of the places in the game that are sums and no recording, each from its own seed: a pair of choughs (a short falling rasp of a call, never a clean tone). Each gives its samples at 44,100 Hz and its takes, or its loop.
const Rate = 44100;

const luck = (seed) => () => {
  seed = (seed + 0x6d2b79f5) | 0;
  let t = Math.imul(seed ^ (seed >>> 15), 1 | seed);
  t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
  return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
};

export function band(low, high) {
  const k = (hz) => 1 - Math.exp((-2 * Math.PI * hz) / Rate);
  let a = 0, b = 0, c = 0, d = 0;
  return (x) => {
    a += k(high) * (x - a), b += k(high) * (a - b), c += k(low) * (b - c), d += k(low) * (c - d);
    return b - d;
  };
}

export function level(samples, peak) {
  const most = samples.reduce((m, v) => Math.max(m, Math.abs(v)), 1e-9);
  return samples.map((v) => (v * peak) / most);
}

export function takesOf(many, seconds, make) {
  const n = Math.round(seconds * Rate), samples = [], takes = [];
  for (let k = 0; k < many; k++) {
    takes.push([+(k * seconds).toFixed(4), seconds]);
    const one = make(k, n);
    for (let i = 0; i < n; i++) samples.push(one[i] * Math.min(1, i / 60, (n - i) / 900));
  }
  return { samples: level(samples, 0.7), takes };
}

function chough() {
  return takesOf(6, 1.4, (k, n) => {
    const r = luck(4140 + k), y = new Float64Array(n), calls = 1 + Math.floor(r() * 3);
    let at = 0.05;
    for (let c = 0; c < calls; c++) {
      const long = 0.2 + 0.1 * r(), top = 2500 + 500 * r(), falls = 0.36 + 0.12 * r(), rough = 62 + 26 * r(), loud = 0.7 + 0.3 * r(), throat = band(900, 5200);
      let phase = r() * 6, wobble = 0;
      for (let i = 0; i < long * Rate; i++) {
        const u = i / (long * Rate), at_ = Math.round(at * Rate) + i;
        if (at_ >= n) break;
        wobble += 0.02 * (r() * 2 - 1 - wobble);
        phase += (2 * Math.PI * top * (1 + 0.16 * Math.sin(Math.PI * Math.min(1, u * 3)) - falls * u) * (1 + 0.6 * wobble)) / Rate;
        const rasp = 0.55 + 0.45 * Math.sin((2 * Math.PI * rough * i) / Rate + 3 * wobble), shape = Math.min(1, u / 0.08) * (1 - u) ** 0.8;
        y[at_] += throat((Math.sin(phase) + 0.5 * Math.sin(2 * phase + 1) + 0.25 * Math.sin(3 * phase) + 0.9 * (r() * 2 - 1)) * rasp) * shape * loud;
      }
      at += long + 0.1 + 0.16 * r();
    }
    return y;
  });
}

export const made = { chough };
