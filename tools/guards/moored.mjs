// Guard (B246): the rafts moored at the village dock lie still, seen from each of three players, and one can be taken. Three copies of the build on this machine (a host and two joiners, all begun aboard off the village; the first joiner walks onto the dock and casts a moored raft off, as net.mjs's moored mode, the second stands still), each writing every frame where it draws each boat lying within 60 m of the dock's head with nobody aboard (-guard-watch, GuardWatch.cs: the moored rafts now, the bell post's raft when B255 replaces them); the number is the worst flicker: the largest jump from where a raft was going, a frame's second difference of its place, at the 99th percentile of frames, over every boat and copy, while it lies within 8 m of where it was first seen (a raft taken and sailed off is no longer lying at the dock). A failure leaves a picture of the worst boat's place frame by frame (track.py). The joiner must end aboard the raft it took (net.mjs's moored mode; when B255 replaces that mode, this part goes with it).
import { existsSync, readFileSync, rmSync, mkdirSync } from 'node:fs';
import path from 'node:path';
import { spawnSync } from 'node:child_process';
import { here, root, startGame, stopGames, setAside, putBack } from '../lib/machine.mjs';
import { wait } from '../lib/guard.mjs';

export function flicker(csv, lying = 8) {
  const byRaft = new Map();
  for (const l of csv.split(/\r?\n/).slice(1)) {
    const f = l.split(',');
    if (f.length < 9) continue;
    const [frame, , raft, x, y, z, , owned, crew] = f;
    if (owned !== '0' || crew !== '0') continue;
    if (!byRaft.has(raft)) byRaft.set(raft, []);
    byRaft.get(raft).push({ frame: Number(frame), p: [Number(x), Number(y), Number(z)] });
  }
  const out = [];
  for (const [raft, rows] of byRaft) {
    rows.sort((a, b) => a.frame - b.frame);
    const home = rows[0].p;
    const away = rows.findIndex((r) => Math.hypot(r.p[0] - home[0], r.p[2] - home[2]) > lying);
    if (away >= 0) rows.length = away;
    const jumps = [];
    for (let i = 1; i + 1 < rows.length; i++) {
      if (rows[i + 1].frame - rows[i].frame !== 1 || rows[i].frame - rows[i - 1].frame !== 1) continue;
      jumps.push(Math.hypot(...[0, 1, 2].map((k) => rows[i + 1].p[k] - 2 * rows[i].p[k] + rows[i - 1].p[k])));
    }
    jumps.sort((a, b) => a - b);
    const first = home;
    const wandered = Math.max(0, ...rows.map((r) => Math.hypot(r.p[0] - first[0], r.p[2] - first[2])));
    out.push({ id: raft, raft: Number(raft), frames: jumps.length, p99: jumps.length ? jumps[Math.floor(jumps.length * 0.99)] : NaN, most: jumps.at(-1) ?? NaN, wandered });
  }
  return out;
}

export function joinerOn(log) {
  const lines = log.split(/\r?\n/).filter((l) => /NET OWN clock=.* joiner /.test(l));
  const m = /on=(\S+)/.exec(lines.at(-1) ?? '');
  return m ? m[1] : null;
}

export default {
  name: 'moored',
  task: 'B246',
  what: 'the moored rafts at the dock still, seen by each of three players, and one taken by a joiner',
  unit: 'm',
  build: true,
  order: 70,
  async run(ctx) {
    if (!existsSync(here.game)) throw new Error('no build: node tools/build.mjs first');
    const at = (n) => path.join(ctx.folder, n);
    for (const n of ['host', 'joiner', 'third']) for (const e of ['.csv', '.log', '.txt']) rmSync(at(n + e), { force: true });
    mkdirSync(path.join(ctx.folder, 'hostfilm'), { recursive: true });
    const common = ['-aboard', '-screen-width', '960', '-screen-height', '540', '-screen-fullscreen', '0'];
    const kept = setAside();
    const games = [];
    try {
      games.push(startGame([...common, '-host-local', '-net-test-moored', '-net-report', at('host.txt'), '-logFile', at('host.log'), '-guard-watch', at('host.csv')]));
      await wait(6000);
      games.push(startGame([...common, '-join-address', '127.0.0.1', '-net-test-moored', '-net-report', at('joiner.txt'), '-logFile', at('joiner.log'), '-guard-watch', at('joiner.csv')]));
      await wait(3000);
      games.push(startGame([...common, '-join-address', '127.0.0.1', '-net-test-own', '-logFile', at('third.log'), '-guard-watch', at('third.csv')]));
      await wait(80000);
    } finally {
      stopGames(games);
      await wait(1500);
      putBack(kept);
    }
    const lines = [];
    let worst = 0, seen = 0;
    for (const who of ['host', 'joiner', 'third']) {
      const csv = existsSync(at(`${who}.csv`)) ? readFileSync(at(`${who}.csv`), 'utf8') : '';
      const rafts = flicker(csv);
      if (!rafts.length) { lines.push(`${who}: no boat seen lying at the dock (no -guard-watch rows)`); continue; }
      seen++;
      for (const r of rafts) {
        if (r.p99 > worst) ctx.worst = { who, id: r.id };
        worst = Math.max(worst, r.p99);
        lines.push(`${who}: a boat at the dock, ${r.frames} frames: jumps ${r.p99.toFixed(3)} m at the 99th percentile, ${r.most.toFixed(3)} m at most; wandered ${r.wandered.toFixed(2)} m`);
      }
    }
    const on = existsSync(at('joiner.log')) ? joinerOn(readFileSync(at('joiner.log'), 'utf8')) : null;
    lines.push(`the joiner ends aboard ${on ?? 'nothing (no NET OWN lines)'}`);
    return { value: worst, max: 0.02, pass: seen === 3 && !!on && /^Own/.test(on), lines };
  },
  async film(ctx) {
    if (!ctx.worst) return null;
    const png = path.join(ctx.folder, `track-${ctx.worst.who}.png`);
    spawnSync(here.python, [path.join(root, 'tools', 'guards', 'track.py'), path.join(ctx.folder, `${ctx.worst.who}.csv`), ctx.worst.id, png]);
    return existsSync(png) ? png : null;
  },
};
