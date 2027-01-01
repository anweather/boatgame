// Asks islands or cities whether they hold a player, never filling the machine: at most three programs at once, 8 GB together, one started only with 10 GB free; all stopped while somebody plays. `node sweep.mjs sweep <answers> <list> [<list> ...] [--alone <key,key>]` goes on where it stopped; `node sweep.mjs ask|hash719 <answers> <key> ...` for single places. `<answers>.log` says what it does, `<answers>.pid` who it is.
import { spawn, execFileSync } from 'node:child_process';
import { appendFileSync, existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { freemem, setPriority } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const GB = 1024 ** 3, MOST = 3, TOGETHER = 8, FREE = 10, ROOM = 4.5, SETTLES = 60_000, EACH = 3;
const players = ['Boat.exe', 'MCC.exe', 'mcclauncher.exe'];
const here = dirname(fileURLToPath(import.meta.url));
const exe = process.env.NOPLACEHOLDS ?? join(here, 'bin/Release/net8.0/noplaceholds.exe');
const args = process.argv.slice(2);
const at = args.indexOf('--alone');
const aloneKeys = at < 0 ? [] : args.splice(at, 2)[1].split(',');
const [how, answersGiven, ...rest] = args;
const answers = resolve(answersGiven);
const parts = `${answers}.parts`;
mkdirSync(parts, { recursive: true });
writeFileSync(`${answers}.pid`, String(process.pid));
const say = line => appendFileSync(`${answers}.log`, `${new Date().toISOString()} ${line}\n`);
const lines = file => existsSync(file) ? readFileSync(file, 'utf8').split('\n').filter(l => l && l[0] !== '#') : [];
const keyOf = line => line.split(' ')[0];

function jobs() {
  if (how !== 'sweep') return rest.map(k => ({ keys: [k], alone: false }));
  const had = new Set(lines(answers).filter(l => l[0] !== ' ').map(keyOf));
  const wanted = [...new Set(rest.flatMap(lines).map(keyOf))].filter(k => !had.has(k));
  const made = [];
  for (const key of wanted.filter(k => !aloneKeys.includes(k))) {
    const last = made.findLast(j => j.world === key.split('/')[0]);
    if (last && last.keys.length < EACH) last.keys.push(key);
    else made.push({ world: key.split('/')[0], keys: [key], alone: false });
  }
  return [...made, ...wanted.filter(k => aloneKeys.includes(k)).map(k => ({ keys: [k], alone: true }))];
}

const listed = () => execFileSync('tasklist', ['/fo', 'csv', '/nh'], { encoding: 'utf8', maxBuffer: 1 << 26 }).split('\r\n')
  .map(l => l.slice(1, -1).split('","')).filter(w => w.length > 4)
  .map(w => ({ name: w[0], pid: Number(w[1]), gb: Number(w[4].replace(/\D/g, '')) / 1024 ** 2 }));

const waiting = jobs(), running = [];
let count = 0, lastStart = 0, wasPlayed = false;
say(`${waiting.length} jobs, as ${process.pid}`);

function start(job) {
  const n = ++count, out = join(parts, `${process.pid}-${n}.txt`), list = `${out}.list`;
  writeFileSync(list, job.keys.join('\n') + '\n');
  const given = how === 'sweep' ? ['sweep', list, out, '--part', '1/1', '--most', String(EACH)] : [how, ...job.keys];
  const child = spawn(exe, given, { cwd: resolve(here, '../..'), windowsHide: true, env: { ...process.env, DOTNET_PROCESSOR_COUNT: '4' } });
  const run = { job, child, out, peak: 0, began: Date.now(), stopped: false, said: '' };
  try { setPriority(child.pid, 10); } catch { say(`no lower priority for ${child.pid}`); }
  child.stdout.on('data', d => { run.said += d; });
  child.stderr.on('data', d => { run.said += d; });
  child.on('close', code => ended(run, code));
  running.push(run);
  lastStart = Date.now();
  say(`start ${child.pid} ${job.keys.join(' ')}${job.alone ? ' alone' : ''}, ${(freemem() / GB).toFixed(1)} GB free`);
}

function ended(run, code) {
  running.splice(running.indexOf(run), 1);
  const text = how === 'sweep' ? (existsSync(run.out) ? readFileSync(run.out, 'utf8') : '') : run.stopped ? '' : run.said;
  if (text) appendFileSync(answers, text);
  say(`end ${run.child.pid} code ${code}, ${Math.round((Date.now() - run.began) / 1000)} s, most ${run.peak.toFixed(1)} GB`);
  if (how !== 'sweep') { if (run.stopped) waiting.push({ ...run.job, alone: run.stopped === 'memory' }); return; }
  const had = new Set(text.split('\n').filter(l => l && l[0] !== ' ').map(keyOf));
  const left = run.job.keys.filter(k => !had.has(k));
  if (run.stopped === 'play') { if (left.length) waiting.unshift({ ...run.job, keys: left }); return; }
  if (run.stopped && !run.job.alone) { waiting.push(...left.map(k => ({ keys: [k], alone: true }))); return; }
  for (const key of left) appendFileSync(answers, `${key} - not answered: ${run.stopped ? 'over 8 GB alone' : `ended with ${code}`}\n`);
}

function stop(run, why) {
  run.stopped = why;
  say(`stop ${run.child.pid} for ${why}: ${run.job.keys.join(' ')}`);
  run.child.kill();
}

function watch() {
  const all = listed();
  const played = all.some(p => players.some(n => n.toLowerCase() === p.name.toLowerCase()));
  if (played !== wasPlayed) say(played ? 'somebody plays: all stopped' : 'nobody plays: going on');
  wasPlayed = played;
  for (const run of running) { run.gb = all.find(p => p.pid === run.child.pid)?.gb ?? 0; run.peak = Math.max(run.peak, run.gb); }
  const live = running.filter(r => !r.stopped);
  if (played) { live.forEach(r => stop(r, 'play')); return; }
  const together = running.reduce((s, r) => s + r.gb, 0);
  if (live.length && (together > TOGETHER || freemem() < 5 * GB)) { stop(live.at(-1), 'memory'); return; }
  if (!waiting.length || running.length >= MOST || freemem() < FREE * GB || together > ROOM) return;
  if (running.some(r => r.job.alone) || Date.now() - lastStart < SETTLES && running.length) return;
  if (waiting[0].alone && running.length) return;
  start(waiting.shift());
}

const timer = setInterval(() => {
  try { watch(); } catch (e) { say(`could not look: ${e.message.split('\n')[0]}`); }
  if (!waiting.length && !running.length) { say('done'); clearInterval(timer); }
}, 3000);
process.on('SIGTERM', () => { running.forEach(r => r.child.kill()); process.exit(1); });
