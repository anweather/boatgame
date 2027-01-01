// What is asked of the web game before it is put into images: its own tests (the walk's, the crossing's, the site's, the phone's, the room's and the pipeline's), the crossing's friends over the real room, and the lint. One of the walk's is left out here, the two tabs over the stand-in room: the played scenes ask the same of the real room (`land`, `menu`). Each file ends when its tests have, whatever a failed one left open: else it is never said which failed. The site is made first (tools/web-game/site/make.mjs). Usage: node tools/web-game/pipeline/checks.mjs [--base <commit> (what the lint reads the change since; where this branch left develop if it is not said or not known, the commit before if it has not left)] [--no-lint]
import { spawn } from 'node:child_process';
import { asks, hasWires, root, said } from './lib.mjs';

const Played = '^two tabs see each other, wave, share the hour and part$';

hasWires();

function baseOf(told) {
  const is = (...a) => {
    try {
      return asks('git', a);
    } catch {
      return '';
    }
  }, head = is('rev-parse', 'HEAD'), known = told && !/^0+$/.test(told) ? is('rev-parse', '--verify', '--quiet', `${told}^{commit}`) : '', left = known || is('merge-base', 'HEAD', 'origin/develop');
  return left && left !== head ? left : is('rev-parse', 'HEAD~1');
}

const base = baseOf(said('--base')), all = {
  'the walk': ['--test', '--test-force-exit', `--test-skip-pattern=${Played}`, 'tools/walk-page/*.test.mjs'],
  'the crossing': ['--test', '--test-force-exit', 'tools/walk-sail/*.test.mjs'],
  'the site and the phone': ['--test', '--test-force-exit', 'tools/web-game/site/*.test.mjs', 'tools/web-game/phone/*.test.mjs', 'tools/web-game/pipeline/*.test.mjs'],
  'the room': ['--test', '--test-force-exit', 'tools/web-game/server/*.test.mjs', 'tools/web-game/room/*.test.mjs', 'tools/web-game/minds/*.test.mjs'],
  'the crossing over the real room': ['--import', './tools/web-game/room/over.mjs', 'tools/walk-sail/pair.test.mjs'],
  ...(process.argv.includes('--no-lint') ? {} : { lint: ['tools/work/lint.mjs', ...(base ? ['--base', base] : [])] }),
};

function notOk(text) {
  const lines = text.split('\n');
  return lines.flatMap((l, i) => (/^\s*(not ok|✖)/.test(l) ? lines.slice(i, i + 14) : [])).join('\n').slice(0, 20000);
}

function done([name, args]) {
  const from = Date.now();
  let text = '';
  return new Promise((r) => {
    const its = spawn(process.execPath, args, { cwd: root, stdio: ['ignore', 'pipe', 'pipe'] });
    for (const s of [its.stdout, its.stderr]) s.on('data', (d) => (text += d));
    its.on('exit', (code) => {
      const sum = ['pass', 'fail', 'skipped'].map((k) => new RegExp(`^(?:#|ℹ) ${k} (\\d+)`, 'm').exec(text)).filter(Boolean).map((m) => m[0].slice(2)).join(', ');
      console.log(`${code ? 'NO ' : 'yes'} ${name}, ${Math.round((Date.now() - from) / 1000)} s ${sum}`);
      if (code) {
        console.log(notOk(text));
        console.log(text.length > 20000 ? text.slice(-20000) : text);
      }
      r(!code);
    });
  });
}

const [walk, ...todo] = Object.entries(all), fine = [await done(walk)];
await Promise.all([0, 1].map(async () => {
  for (let one; (one = todo.shift()); ) fine.push(await done(one));
}));
process.exit(fine.every(Boolean) ? 0 : 1);
