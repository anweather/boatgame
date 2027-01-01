// Runs a command as on a slow machine (GitHub's two cores, a weak phone): held to a few cores with a busy loop beside it (of a lower rank: it takes what is left and a little more), every page's processor slowed (WEB_GAME_SLOW, ../site/browsers.mjs), and the drawing of its hidden browsers stopped and let go by turns, which is what a picture that software draws on too few cores does: it comes late by half a second and more, again and again. Linux alone. Usage: node tools/web-game/pipeline/slow.mjs [--cores 0,1] [--busy 1] [--pages 2 (times slower)] [--drawing 600,900 (ms stopped, ms let go; 0,0: not at all)] -- <command and its words>
import { spawn } from 'node:child_process';
import { readFileSync, readdirSync } from 'node:fs';
import { isMain, wait } from './lib.mjs';

export function asked(words) {
  const own = words.slice(0, words.indexOf('--')), of = (name, other) => (own.includes(`--${name}`) ? own[own.indexOf(`--${name}`) + 1] : other);
  if (!words.includes('--') || words.at(-1) === '--') throw new Error('which command? slow.mjs [--cores 0,1] -- <command>');
  return { cores: of('cores', '0,1'), busy: Number(of('busy', 1)), pages: of('pages', '2'), drawing: of('drawing', '600,900').split(',').map(Number), command: words.slice(words.indexOf('--') + 1) };
}

export function under(all, root) {
  const found = new Set([root]);
  for (let many = 0; many !== found.size; ) {
    many = found.size;
    for (const { pid, parent } of all) if (found.has(parent)) found.add(pid);
  }
  return all.filter(({ pid }) => found.has(pid));
}

const running = () => readdirSync('/proc').filter((p) => /^\d+$/.test(p)).flatMap((p) => {
  try {
    return [{ pid: Number(p), parent: Number(readFileSync(`/proc/${p}/stat`, 'utf8').split(') ').at(-1).split(' ')[1]), draws: readFileSync(`/proc/${p}/cmdline`, 'utf8').includes('--type=gpu-process') }];
  } catch {
    return [];
  }
}), sends = (pids, signal) => pids.forEach((p) => {
  try {
    process.kill(p, signal);
  } catch {}
});

if (isMain(import.meta.url)) {
  const { cores, busy, pages, drawing: [off, on], command } = asked(process.argv.slice(2)), held = (args, more) => spawn('taskset', ['-c', cores, ...args], more);
  const loops = Array.from({ length: busy }, () => held(['nice', '-n', '10', process.execPath, '-e', 'for(;;);'], { stdio: 'ignore' })), its = held(command, { stdio: 'inherit', env: { ...process.env, WEB_GAME_SLOW: pages } });
  let code = null;
  its.on('exit', (c) => (code = c ?? 1));
  for (const s of ['SIGINT', 'SIGTERM']) process.on(s, () => its.kill(s));
  for (let n = 0, drawers = []; code === null; n++) {
    if (!off) {
      await wait(200);
      continue;
    }
    if (n % 4 === 0) drawers = under(running(), its.pid).filter((p) => p.draws).map((p) => p.pid);
    sends(drawers, 'SIGSTOP');
    await wait(off);
    sends(drawers, 'SIGCONT');
    await wait(on);
  }
  for (const l of loops) l.kill();
  process.exit(code);
}
