// What the room's image needs with the common world full: sixteen programs, each from an address of its own, say a page's words twelve times a second, keep where they stand every three seconds so that the world is written, and talk with all the people, whose minds stand behind a made-up key on a network with no way out, so nothing is asked of anybody and nothing is paid. The container has the live one's own bounds (a quarter of a core, 160 MB, nothing written but /heard). Says its memory every ten seconds, the most it ever had and how the world lies on the disk; it is wrong over 120 MB or if anybody is dropped. Usage: node tools/web-game/pipeline/sixteen.mjs [--commit <commit>] [--seconds 60]
import { readFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { join } from 'node:path';
import { wordOf } from '../server/crowd.mjs';
import { named } from './images.mjs';
import { asks, commitOf, hasWires, said, wait, web } from './lib.mjs';

hasWires();
const { WebSocket } = createRequire(join(web, 'server/package.json'))('ws'), seconds = Number(said('--seconds', 60)), Many = 16, Most = 120, Beats = 1000 / 12, name = `web-game-sixteen-${process.pid}`, { room: image } = named(commitOf(said('--commit') ?? 'HEAD').commit), People = JSON.parse(readFileSync(join(web, 'minds/people.json'), 'utf8')).people, Asked = JSON.parse(readFileSync(join(web, 'minds/typed.json'), 'utf8'));
const docker = (...a) => asks('docker', a), MB = 1024 * 1024, key = (n) => n.toString(16).padStart(32, '0');
const memory = () => {
  const [now, peak, own] = docker('exec', name, 'sh', '-c', 'cd /sys/fs/cgroup; if [ -f memory.current ]; then cat memory.current memory.peak; grep -E "^anon " memory.stat; else cat memory/memory.usage_in_bytes memory/memory.max_usage_in_bytes; grep -E "^rss " memory/memory.stat; fi').split('\n').map((l) => Number(l.split(' ').at(-1)) / MB);
  return { now, peak, own };
};
const wrong = [], holds = (what, fine, more = '') => {
  console.log(`${fine ? 'yes' : 'NO '} ${what}${more ? ` (${more})` : ''}`);
  if (!fine) wrong.push(what);
};

docker('network', 'create', '--internal', name);
try {
  docker('run', '-d', '--name', name, '--network', name, '--read-only', '--cap-drop', 'ALL', '--cpus', '0.25', '--memory', '160m', '--memory-swap', '160m', '--pids-limit', '64', '-e', `ANTHROPIC_API_KEY=${'made-up-'.repeat(4)}`, '-e', 'MINDS_MONTH=50', '-e', 'MINDS_DAY=4', '-v', `${name}:/heard`, image);
  const host = `${docker('inspect', '-f', '{{range .NetworkSettings.Networks}}{{.IPAddress}}{{end}}', name)}:8090`, headers = (i) => ({ origin: `http://${host}`, 'x-real-ip': `203.0.113.${i + 1}`, 'content-type': 'application/json' });
  for (let i = 0; i < 80 && !(await fetch(`http://${host}/healthz`).catch(() => null))?.ok; i++) await wait(250);
  console.log(`alone: ${memory().own.toFixed(0)} MB`);
  const { common } = await (await fetch(`http://${host}/party`, { method: 'POST', headers: headers(0), body: JSON.stringify({ t: 'worlds', all: [], common: true }) })).json(), { code } = common, all = [], from = performance.now();
  for (let i = 0; i < Many; i++) {
    const s = new WebSocket(`ws://${host}/room`, { headers: headers(i) }), one = { i, s, got: 0, thoughts: 0, closed: 0 };
    s.on('message', (d) => [JSON.parse(d)].flat().forEach((w) => (w.t === 'is' ? one.got++ : w.t === 'thought' ? one.thoughts++ : null)));
    s.on('close', (c) => (one.closed = c));
    await new Promise((r, no) => s.on('open', r).on('error', no));
    const says = (w) => s.readyState === 1 && s.send(JSON.stringify(w));
    says({ t: 'hello', party: code, key: key(i + 1), crew: key(i + 101), rooms: ['lobby'] });
    await wait(60);
    says({ t: 'in', r: 'the-crossing', s: wordOf(i, 'evening', 0) });
    let asked = 0;
    one.timers = [setInterval(() => says({ t: 'is', r: 'the-crossing', s: wordOf(i, 'evening', (performance.now() - from) / 1000) }), Beats), setInterval(() => says({ t: 'keep', name: `Player ${i}`, own: { place: 'home-village', on: 0, spot: [1326 + i, 1, 866, Math.random()], raft: 0, who: i, birds: { 'home-village': 3 } }, all: { raft: { id: 1 + (i >> 2), her: wordOf(0, 'evening', 1).her, glass: [] } } }), 3000), setInterval(() => {
      const p = People[(i + asked++) % People.length];
      says({ t: 'think', n: asked, p: { who: p.id, why: 'words', words: Asked[(i * 7 + asked) % Asked.length], place: p.place, me: i, seen: [], near: ['sea'], hour: 'day', rows: [], talk: [] } });
      says({ t: 'did', v: [i, p.id, 'met', ''] });
    }, 2500)];
    all.push(one);
  }
  const end = Date.now() + seconds * 1000;
  let last = memory();
  while (Date.now() < end) {
    await wait(Math.min(10000, Math.max(100, end - Date.now())));
    last = memory();
    console.log(`${Math.round((performance.now() - from) / 1000)} s: ${last.own.toFixed(0)} MB of its own, ${last.now.toFixed(0)} with what the disk lends, ${last.peak.toFixed(0)} at the most`);
  }
  holds('all sixteen are still there and hear one another', all.every((o) => !o.closed && o.got > seconds * 10), `${Math.min(...all.map((o) => o.got))} words at the least, closed: ${all.filter((o) => o.closed).map((o) => o.closed)}`);
  holds('whoever asked got an answer', all.every((o) => o.thoughts > 0), `${all.reduce((n, o) => n + o.thoughts, 0)} in all`);
  const files = docker('exec', name, 'sh', '-c', 'find /heard/worlds -type f | wc -l; du -sk /heard/worlds | cut -f1').split('\n');
  holds('the world is written', Number(files[0]) > 0, `${files[0]} files, ${files[1]} KB`);
  holds(`its memory stays under ${Most} MB`, last.peak < Most, `${last.peak.toFixed(0)} at the most, of 160`);
  for (const o of all) o.timers.forEach(clearInterval), o.s.close(1000);
} finally {
  for (const a of [['rm', '-f', name], ['volume', 'rm', name], ['network', 'rm', name]]) try {
    docker(...a);
  } catch (e) {
    console.log(e.message.split('\n')[0]);
  }
}
process.exit(wrong.length ? 1 : 0);
