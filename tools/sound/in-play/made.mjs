// The few clips of the places in the game that are sums and no recording, each from its own seed: a pair of choughs (a short falling rasp of a call, never a clean tone), the smith's blow as the cave's page has it, the draught that hums in a crack (noise through a narrow place, no tone), the throat that drinks the river, its race and its fall. Each gives its samples at 44,100 Hz and its takes, or its loop.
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

function smith() {
  return takesOf(6, 0.24, (k, n) => {
    const r = luck(4240 + k), y = new Float64Array(n), low = 380 + 60 * r(), high = 640 + 70 * r();
    for (let i = 0; i < n; i++) {
      const u = i / Rate;
      y[i] = (r() * 2 - 1) * Math.exp(-u * (80 + 30 * r())) * 0.7 + (Math.sin(u * 2 * Math.PI * low) * 0.4 + Math.sin(u * 2 * Math.PI * high) * 0.25) * Math.exp(-u * 48);
    }
    return y;
  });
}

const Lead = 0.15;

function looped(seconds, seed, make, peak) {
  const n = Math.round(seconds * Rate), over = Math.round(1.5 * Rate), lead = Math.round(Lead * Rate), raw = make(n + over, luck(seed)), whole = new Float64Array(n);
  for (let i = 0; i < n; i++) whole[i] = i < over ? raw[i] * Math.sin((0.5 * Math.PI * i) / over) + raw[n + i] * Math.cos((0.5 * Math.PI * i) / over) : raw[i];
  const samples = Array.from({ length: n + lead * 2 }, (_, i) => whole[(i - lead + n) % n]);
  return { samples: level(samples, peak), loop: [Lead, seconds] };
}

const slow = (r, every) => {
  let a = r() * 2 - 1, b = r() * 2 - 1, at = 0;
  return () => {
    if (++at >= every * Rate) (at = 0), (a = b), (b = r() * 2 - 1);
    const u = at / (every * Rate);
    return a + (b - a) * u * u * (3 - 2 * u);
  };
};

const water = (low, high, sways, seed, seconds, peak) => () => looped(seconds, seed, (n, r) => {
  const y = new Float64Array(n), through = band(low, high), moves = sways.map(([every, much]) => [slow(r, every), much]);
  for (let i = 0; i < n; i++) y[i] = through(r() * 2 - 1) * Math.max(0.12, 1 + moves.reduce((s, [m, much]) => s + m() * much, 0));
  return y;
}, peak);

const draught = water(150, 330, [[2.7, 0.55], [1.3, 0.3]], 4141, 21, 0.6), gulp = water(45, 230, [[1.6, 0.7], [0.55, 0.45]], 4142, 19, 0.7), roar = water(28, 170, [[2.3, 0.2], [0.7, 0.12]], 4143, 23, 0.7), race = water(420, 5200, [[1.9, 0.2], [0.31, 0.22]], 4144, 20, 0.6);

export const made = { chough, smith, draught, gulp, roar, race };
