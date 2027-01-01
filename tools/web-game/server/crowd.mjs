// How many can be in one world: so many programs who say what a real page says (its very words, taken from one), as often as it does (12 times a second), either all on one dock or as evenings go (rafts of four on the sea, or of as many as `--raft` says, one such raft and the rest ashore, the rest in the village and the towns), each measured for some seconds. Says the bytes a second that come to each, how often one hears whoever is beside one and whoever is far, how late a word is, and what the server takes. Usage: node tools/web-game/server/crowd.mjs [--many 2,4,8,16,32,50] [--seconds 8] [--as dock,evening] [--raft 6] [--all (nobody is sent less often: as it was)]
import { spawn } from 'node:child_process';
import { readFileSync } from 'node:fs';
import { setTimeout as rest } from 'node:timers/promises';
import { fileURLToPath } from 'node:url';

const args = process.argv.slice(2), said = (n, d) => (args.includes(`--${n}`) ? args[args.indexOf(`--${n}`) + 1] : d), Origin = 'http://crowd.example', now = () => performance.timeOrigin + performance.now(), Beats = 1000 / 12;
const Her = [71289712, 539328, 183, 867220, -33, -9671, -201, 223, 295, 49, 14, -34, -62, 0, 0, 450, -450, 0, 0, 6, 0, -1, 540727, 869821, 1600, 328], Folk = { h: [[0, 1, 6, 11415, 0, 0, 0, 132090, 102, 87160, 1900, 1, 0, 4, -1, ...Array(27).fill(0)], [1, 1, 6, 11415, 0, 0, 0, 132460, 172, 85390, 1100, 1, 0, 5, -1, ...Array(27).fill(0)]] }, Towns = [['home-village', 1326, 866], ['cap-landing', 300, 130], ['cone-landing', 448, 296], ['salt-quarter', 236, 69]];

export function wordOf(i, as, t, aboard = 0) {
  const common = { yaw: Math.round(Math.sin(t + i) * 3000) / 1000, pitch: 0.02, doing: 'walk', who: i % 16, sits: [0, 1, 0], s: Math.round(t * 1000) / 1000, waves: 0, high: 0.42, found: 0, me: 1899454706 + i, term: 1, sentAt: now() };
  const raft = aboard ? 1 : Math.floor(i / 4) + 1, sails = as === 'evening' && (aboard ? i < aboard : i % 8 < 4);
  if (sails) return { ...common, place: 'the-cay', raft, aboard: [28, -85, -2583, 1020, 0, 0, -1, 0], ...((aboard ? i : i % 4) ? {} : { her: Her.map((v, k) => (k === 1 ? v + raft * 900000 : k === 0 ? v + Math.round(t * 100) : v)) }), folk: { h: [] } };
  const [place, x, z] = as === 'dock' ? Towns[0] : Towns[Math.floor(i / 8) % 4];
  return { ...common, place, at: [Math.round((x + Math.cos(i * 2.4) * (1 + i * 0.12) + Math.sin(t)) * 1000) / 1000, 1.04, Math.round((z + Math.sin(i * 2.4) * (1 + i * 0.12)) * 1000) / 1000], ...(i ? {} : { folk: Folk }), mast: [0, 0, 0, 32240, -14560, 32600, -14810] };
}

async function crowd({ port, many, as, seconds, raft }) {
  const { WebSocket } = await import('ws'), { party } = await (await fetch(`http://127.0.0.1:${port}/party`, { method: 'POST', headers: { origin: Origin } })).json(), all = [], late = [], began = now();
  let runs = false;
  for (let i = 0; i < many; i++) {
    const s = new WebSocket(`ws://127.0.0.1:${port}/room`, { headers: { origin: Origin } }), one = { i, s, bytes: 0, messages: 0, of: new Map(), peer: '' };
    s.on('message', (d) => {
      const words = [JSON.parse(d)].flat();
      for (const w of words) if (w.t === 'hi') one.peer = w.peer;
      if (!runs) return;
      one.bytes += d.length;
      one.messages++;
      for (const w of words) if (w.t === 'is') one.of.set(w.p, (one.of.get(w.p) ?? 0) + 1), late.push(now() - w.s.sentAt);
    });
    await new Promise((r, no) => s.on('open', r).on('error', no));
    s.send(JSON.stringify({ t: 'hello', party, key: (i + 1).toString(16).padStart(32, '0'), rooms: [] }));
    s.send(JSON.stringify({ t: 'in', r: 'the-crossing', s: wordOf(i, as, 0, raft) }));
    all.push(one);
  }
  const timers = all.map((o) => setTimeout(() => (o.telling = setInterval(() => o.s.send(JSON.stringify({ t: 'is', r: 'the-crossing', s: wordOf(o.i, as, (now() - began) / 1000, raft) })), Beats)), Math.random() * Beats));
  await rest(1500);
  process.send('runs');
  runs = true;
  await rest(seconds * 1000);
  runs = false;
  const rates = all.flatMap((o) => [...o.of.values()].map((n) => n / seconds)).sort((a, b) => b - a), sorted = late.sort((a, b) => a - b), at = (v, k) => v[Math.min(v.length - 1, Math.floor(v.length * k))] ?? 0;
  process.send({ there: all.filter((o) => o.s.readyState === 1 && o.peer).length, kb: all.reduce((n, o) => n + o.bytes, 0) / many / seconds / 1000, most: Math.max(...all.map((o) => o.bytes)) / seconds / 1000, messages: all.reduce((n, o) => n + o.messages, 0) / many / seconds, often: rates[0] ?? 0, seldom: rates.at(-1) ?? 0, half: at(sorted, 0.5), worst: at(sorted, 0.99) }, () => process.exit(0));
  timers.forEach(clearTimeout);
}

function takes(pid) {
  const f = readFileSync(`/proc/${pid}/stat`, 'utf8').split(') ')[1].split(' '), m = readFileSync(`/proc/${pid}/status`, 'utf8');
  return { cpu: (Number(f[11]) + Number(f[12])) / 100, mb: Number(/VmRSS:\s+(\d+)/.exec(m)[1]) / 1024 };
}

if (process.argv[1] !== fileURLToPath(import.meta.url)) {
} else if (args[0] === '--crowd') await crowd(JSON.parse(args[1]));
else {
  const seconds = Number(said('seconds', 8)), n = (v, k = 0) => v.toFixed(k).padStart(7);
  console.log('as       people  there  KB/s each  most  messages/s  often/s  seldom/s  half ms  99 of 100 ms  of a core    MB');
  for (const as of said('as', 'dock,evening').split(',')) for (const many of said('many', '2,4,8,16,32,50').split(',').map(Number)) {
    const port = 18200 + many + (as === 'dock' ? 0 : 100), server = spawn(process.execPath, ['--max-old-space-size=96', '--input-type=module', '-e', `const { RoomServer } = await import(${JSON.stringify(new URL('./room-server.mjs', import.meta.url).href)}); await new RoomServer({ limits: { seats: 64, perAddress: { connections: 200, comes: { most: 200, each: 50 } }, ${args.includes('--all') ? 'anew: 1e12, crowded: 1e9, everybody: true,' : ''} }, mayCome: () => true }).opens(${port});`], { stdio: 'inherit' });
    while (!(await fetch(`http://127.0.0.1:${port}/healthz`).catch(() => null))?.ok) await rest(50);
    const people = spawn(process.execPath, [fileURLToPath(import.meta.url), '--crowd', JSON.stringify({ port, many, as, seconds, raft: Number(said('raft', 0)) })], { stdio: ['ignore', 'inherit', 'inherit', 'ipc'] });
    await new Promise((r) => people.once('message', r));
    const from = takes(server.pid), t = now(), f = await new Promise((r) => people.once('message', r)), to = takes(server.pid);
    console.log(`${as.padEnd(8)} ${n(many)} ${n(f.there)}   ${n(f.kb, 1)} ${n(f.most, 1)}  ${n(f.messages)}  ${n(f.often, 1)}  ${n(f.seldom, 1)}  ${n(f.half)}       ${n(f.worst)}    ${n(((to.cpu - from.cpu) * 1000) / (now() - t), 3)}  ${n(to.mb)}`);
    server.kill('SIGTERM');
    await new Promise((r) => server.once('exit', r));
  }
}
