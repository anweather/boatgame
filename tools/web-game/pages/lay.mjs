// Lays the web game's made files out as the branch pages/web-game holds them (site/, server/, speed/, run.mjs) and, asked to, makes one commit of them on that branch with nothing of this working copy touched. Make them first: node tools/web-game/site/make.mjs and the same with --speed. Usage: node tools/web-game/pages/lay.mjs [--commit "what is new"] [--on pages/<another branch>]
import { execFileSync } from 'node:child_process';
import { cpSync, existsSync, mkdirSync, readdirSync, readFileSync, rmSync, statSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), web = resolve(here, '..'), root = resolve(web, '../..'), out = join(here, 'out'), onto = process.argv.indexOf('--on'), Name = onto > 0 ? process.argv[onto + 1] : 'pages/web-game', Branch = `refs/heads/${Name}`, Largest = 15e6;
const Server = ['package.json', 'package-lock.json', 'limits.mjs', 'parties.mjs', 'hears.mjs', 'heard.mjs', 'room-server.mjs', 'matterskept.mjs', 'server.mjs', 'minds.mjs', 'doors.mjs', 'purse.mjs', 'prices.json', 'world.mjs', 'worlds.mjs', 'commons.mjs', 'nears.mjs', 'asks.mjs', 'steering.mjs', 'standing.mjs', 'learnt.mjs', 'ties.mjs', 'errands.mjs', 'errandkept.mjs', 'Dockerfile', '.dockerignore', 'compose.yaml', 'nginx-pages.conf', 'nginx-front.conf.example', 'PUT-IT-UP.md'];
const ofMinds = (f) => join(web, 'minds', f);
export const mindsLaid = () => [...readdirSync(ofMinds('')).filter((f) => f.endsWith('.js')).sort(), 'places.json', 'people.json', 'story.json', 'errands.json', 'matters.json', 'steering/rules.md', 'steering/words.json', ...JSON.parse(readFileSync(ofMinds('people.json'), 'utf8')).people.map(({ id }) => `people/${id}.json`)];

export function laysRoom(to) {
  for (const f of Server) cpSync(join(web, 'server', f), join(to, f));
  for (const f of mindsLaid()) cpSync(join(web, 'minds', f), join(to, 'minds', f));
}

export function lay() {
  rmSync(out, { recursive: true, force: true });
  mkdirSync(join(out, 'server'), { recursive: true });
  for (const [from, to] of [['site/out', 'site'], ['site/out-speed', 'speed']]) {
    if (!existsSync(join(web, from, 'index.html'))) {
      if (to === 'site') throw new Error(`${from} is not made`);
      console.log(`no ${to}/: ${from} is not made`);
      continue;
    }
    cpSync(join(web, from), join(out, to), { recursive: true });
  }
  laysRoom(join(out, 'server'));
  cpSync(join(web, 'room/room.js'), join(out, 'server/room.js'));
  for (const f of ['run.mjs', 'README.md']) cpSync(join(here, f), join(out, f));
  const files = readdirSync(out, { recursive: true, encoding: 'utf8' }).filter((f) => statSync(join(out, f)).isFile()), large = files.filter((f) => statSync(join(out, f)).size >= Largest);
  if (large.length) throw new Error(`too large: ${large}`);
  return files;
}

function commit(what) {
  const env = { ...process.env, GIT_INDEX_FILE: join(here, 'out.index'), GIT_WORK_TREE: out, GIT_DIR: execFileSync('git', ['rev-parse', '--absolute-git-dir'], { cwd: root, encoding: 'utf8' }).trim() }, git = (...a) => execFileSync('git', a, { cwd: out, env, encoding: 'utf8', maxBuffer: 1e8 }).trim();
  rmSync(env.GIT_INDEX_FILE, { force: true });
  git('-c', 'core.autocrlf=false', 'add', '-A', '-f', '.');
  const tree = git('write-tree'), was = git('for-each-ref', '--format=%(objectname)', Branch, `refs/remotes/origin/${Name}`).split('\n')[0];
  rmSync(env.GIT_INDEX_FILE, { force: true });
  const made = git('commit-tree', tree, ...(was ? ['-p', was] : []), '-m', what);
  git('update-ref', Branch, made);
  return made;
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const files = lay(), at = process.argv.indexOf('--commit');
  console.log(`${files.length} files in ${out}`);
  if (at > 0) console.log(`${Name} is ${commit(process.argv[at + 1])}`);
}
