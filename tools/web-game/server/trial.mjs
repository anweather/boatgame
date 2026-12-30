// Tries the room server as a crowd would: 50 parties of 4 who say where they are ten times a second, a tenth of them on a bad line (late, standing still, cut), one stranger who floods, a stop and a start in the middle. The server runs by itself, so what it takes is its own; the crowd stands in two more processes. Says processor, memory, how late the words are and whether two parties ever mixed. Usage: node tools/web-game/server/trial.mjs [answer.json] [--seconds 60] [--parties 50] [--rate 10] [--size 600 (bytes a word)] [--container <name> (a room server in a container that gives port 18090, in place of one of its own)].
import { execFileSync, spawn } from 'node:child_process';
import { readFileSync, writeFileSync } from 'node:fs';
import { setTimeout as rest } from 'node:timers/promises';
import { fileURLToPath } from 'node:url';
import { laid } from './badline.mjs';

const here = (f) => fileURLToPath(new URL(f, import.meta.url)), Origin = 'http://trial.example', Seats = 4, Crowds = 2;
const now = () => performance.timeOrigin + performance.now();
const at = (sorted, share) => (sorted.length ? Math.round(sorted[Math.min(sorted.length - 1, Math.floor(sorted.length * share))] * 10) / 10 : null);
const late = (all) => (all.sort((a, b) => a - b), { words: all.length, half: at(all, 0.5), of100: at(all, 0.99), of1000: at(all, 0.999), worst: at(all, 1) });

async function crowd({ port, codes, rate, size, first }) {
  const { WebSocket } = await import('ws'), good = [], bad = [], back = [], roads = [], found = { mixed: 0, strange: 0, sent: 0, falls: 0 };
  let runs = true, calm = true;
  class Friend {
    constructor(code, n, road) {
      Object.assign(this, { code, n, to: road?.port ?? port, bad: !!road, key: (BigInt(first + n) + (BigInt(Math.floor(Math.random() * 2 ** 40)) << 64n)).toString(16).padStart(32, '0'), fell: 0, tries: 0, peer: '' });
      this.comes();
      this.telling = setInterval(() => this.says(), 1000 / rate);
    }

    comes() {
      const s = (this.s = new WebSocket(`ws://127.0.0.1:${this.to}/room`, { headers: { origin: Origin } }));
      s.on('error', () => {});
      s.on('open', () => {
        s.send(JSON.stringify({ t: 'hello', party: this.code, key: this.key, rooms: [] }));
        s.send(JSON.stringify({ t: 'in', r: 'the-crossing', s: {} }));
      });
      s.on('message', (d) => [JSON.parse(d)].flat().forEach((w) => this.hears(w)));
      s.on('close', () => {
        if (!runs) return;
        this.fell ||= now();
        found.falls++;
        setTimeout(() => runs && this.comes(), Math.min(4000, 200 * 2 ** this.tries++) * (0.5 + Math.random() / 2));
      });
    }

    says() {
      if (this.s.readyState !== 1 || !this.peer) return;
      found.sent++;
      this.s.send(JSON.stringify({ t: 'is', r: 'the-crossing', s: { party: this.code, bad: this.bad, s: now(), more: 'x'.repeat(Math.max(0, size - 110)) } }));
    }

    hears(w) {
      if (w.t === 'hi') {
        if (this.peer && this.peer !== w.peer) found.strange++;
        this.peer = w.peer;
        this.tries = 0;
        if (this.fell) back.push(now() - this.fell);
        this.fell = 0;
      }
      if (w.t !== 'is' || !w.s.s) return;
      if (w.s.party !== this.code) found.mixed++;
      if (calm) (this.bad || w.s.bad ? bad : good).push(Math.round((now() - w.s.s) * 10) / 10);
    }
  }
  const friends = [];
  for (const [i, code] of codes.entries()) for (let k = 0; k < Seats; k++) {
    const isBad = (i * Seats + k) % 10 === 3, road = isBad ? await laid(port, { late: 60, more: 80, stops: { every: 17000 + i * 300, long: 2000 }, cuts: { every: 41000 + i * 700 } }) : null;
    if (road) roads.push(road);
    friends.push(new Friend(code, i * Seats + k, road));
    await rest(10);
  }
  process.on('message', (m) => {
    if (m === 'calm') calm = true;
    if (m === 'storm') calm = false;
    if (m !== 'end') return;
    runs = false;
    process.send({ good, bad, back, ...found, there: friends.filter((f) => f.s.readyState === 1 && f.peer).length }, () => {
      friends.forEach((f) => (clearInterval(f.telling), f.s.terminate()));
      roads.forEach((r) => r.close());
      process.exit(0);
    });
  });
  process.send('there');
}

async function floods(port, party) {
  const { WebSocket } = await import('ws'), s = new WebSocket(`ws://127.0.0.1:${port}/room`, { headers: { origin: Origin } });
  s.on('error', () => {});
  await new Promise((r) => s.on('open', r));
  const began = now(), closed = new Promise((r) => s.on('close', (code) => r({ code, afterMs: Math.round(now() - began), sent })));
  s.send(JSON.stringify({ t: 'hello', party, key: 'f'.repeat(32), rooms: [] }));
  s.send(JSON.stringify({ t: 'in', r: 'the-crossing', s: {} }));
  let sent = 0;
  while (s.readyState === 1 && now() - began < 5000) {
    for (let i = 0; i < 100; i++) (s.send(JSON.stringify({ t: 'is', r: 'the-crossing', s: { party, i, more: 'x'.repeat(3000) } })), sent++);
    await rest(1);
  }
  return closed;
}

async function main() {
  const args = process.argv.slice(2), taken = (n, d) => (args.includes(`--${n}`) ? Number(args.splice(args.indexOf(`--${n}`), 2)[1]) : d);
  const box = args.includes('--container') ? args.splice(args.indexOf('--container'), 2)[1] : null, docker = (...a) => execFileSync('docker', a, { encoding: 'utf8', stdio: ['ignore', 'pipe', 'ignore'] });
  const seconds = taken('seconds', 60), parties = taken('parties', 50), rate = taken('rate', 10), size = taken('size', 600), port = 18090, [answer] = args, log = [];
  const well = async () => {
    while (!(await fetch(`http://127.0.0.1:${port}/healthz`).catch(() => null))?.ok) await rest(20);
  };
  const boxed = async () => {
    docker('start', box);
    await well();
    return { pid: Number(docker('inspect', '-f', '{{.State.Pid}}', box)), kill: () => docker('stop', box), once: (_, h) => h() };
  };
  const starts = async () => {
    if (box) return boxed();
    const child = spawn(process.execPath, ['--max-old-space-size=96', here('trial-server.mjs')], { env: { ...process.env, PORT: String(port), ORIGINS: Origin }, stdio: ['ignore', 'pipe', 'inherit'] });
    child.stdout.on('data', (d) => log.push(String(d)));
    await well();
    return child;
  };
  const uses = (pid) => {
    const f = readFileSync(`/proc/${pid}/stat`, 'utf8').split(') ')[1].split(' '), m = readFileSync(`/proc/${pid}/status`, 'utf8');
    return { cpu: (Number(f[11]) + Number(f[12])) / 100, now: Number(/VmRSS:\s+(\d+)/.exec(m)[1]) / 1024, most: Number(/VmHWM:\s+(\d+)/.exec(m)[1]) / 1024 };
  };
  let server = await starts();
  const codes = [];
  for (let i = 0; i < parties; i++) codes.push((await (await fetch(`http://127.0.0.1:${port}/party`, { method: 'POST', headers: { origin: Origin } })).json()).party);
  const crowds = Array.from({ length: Crowds }, (_, i) => spawn(process.execPath, [here('trial.mjs'), '--crowd', JSON.stringify({ port, codes: codes.filter((_, k) => k % Crowds === i), rate, size, first: i * 10000 })], { stdio: ['ignore', 'inherit', 'inherit', 'ipc'] }));
  await Promise.all(crowds.map((c) => new Promise((r) => c.once('message', r))));
  await rest(2000);
  const cores = [], memory = [], half = (seconds / 2) * 1000, all = (m) => crowds.forEach((c) => c.send(m));
  const watches = async (ms) => {
    for (let left = ms; left > 0; left -= 5000) {
      const a = uses(server.pid), t = now(), long = Math.min(5000, left);
      await rest(long);
      const b = uses(server.pid);
      cores.push(((b.cpu - a.cpu) * 1000) / (now() - t));
      memory.push(b.most);
    }
  };
  await watches(half / 2);
  const flood = await floods(port, codes[0]);
  await watches(half / 2);
  all('storm');
  const stopped = now();
  server.kill('SIGTERM');
  await new Promise((r) => server.once('exit', r));
  server = await starts();
  const awayMs = Math.round(now() - stopped);
  await rest(8000);
  all('calm');
  await watches(half);
  const ended = crowds.map((c) => new Promise((r) => c.once('message', r)));
  all('end');
  const told = await Promise.all(ended), sum = (k) => told.reduce((s, x) => s + x[k], 0), join = (k) => told.flatMap((x) => x[k]);
  server.kill('SIGTERM');
  cores.sort((a, b) => a - b);
  const result = {
    seconds, parties, friends: parties * Seats, rate, size, lateMs: { goodLines: late(join('good')), badLines: late(join('bad')) },
    ofOneCore: { half: at(cores.map((c) => c * 100), 0.5) / 100, worstFiveSeconds: at(cores.map((c) => c * 100), 1) / 100 }, memoryMB: Math.round(Math.max(...memory)),
    mixed: sum('mixed'), cameBackAsAnother: sum('strange'), sent: sum('sent'), falls: sum('falls'), backAfterMs: late(join('back')), stillThere: sum('there'), flood, serverAwayMs: awayMs, serverLogLines: log.join('').trim().split('\n').slice(-3),
  };
  console.log(JSON.stringify(result, null, 1));
  if (answer) writeFileSync(answer, `${JSON.stringify(result, null, 1)}\n`);
}

if (process.argv[2] === '--crowd') await crowd(JSON.parse(process.argv[3]));
else await main();
