// The played scenes (tools/web-game/site/try.mjs; `salt`, a slab sawn by two on the quay of the White Salt City, is try-salt.mjs's; `tied`, `evening` and `asleep` are try-tied.mjs's, try-evening.mjs's and try-asleep.mjs's; `along` and `oars` are try-along.mjs's `bow` and `mast`; `lands`, `rafts`, `talks`, `water`, `beside`, `calls` and `waits`, and the menu, try-menu.mjs's, and `six` and `things`, try-six.mjs's and six-things.mjs's, and `comes` and `last`, try-beach.mjs's as `stones` is, play the world everybody lands in, try-common.mjs's, on a server set as the live one is, while the others have it turned off and make parties of their own) in hidden browsers against the images of a commit: each scene has containers of its own, so that one address may ask for as many parties as it likes, all put up before the first browser opens and taken away after the last (a network that comes or goes on the machine cuts a browser's lines, and its last address comes seconds after its containers: so the first browser waits until nothing has changed for three seconds), and two scenes go side by side; `things`, six phones at once, is the last, so that it has most of its time to itself. `ends` needs a server that lets an empty party go after seconds, so it plays the same made files with the room of this folder, and so do `slow`, `ahead`, `greets`, `friend` and `knock`, try-talk.mjs's, and `regard` and `again`, try-regard.mjs's, which need a mind that answers as they like, and `errand`, `away` and `wanted`, try-errands.mjs's, which turn the server's clock on, and `doors` and `due`, try-matters.mjs's. A scene that fails is played once more; one that needed it is named as shaky, with what went wrong the first time, at the end of the log, on the run's page and in a warning of GitHub's: it is no clean yes. WEB_GAME_SLOW=<times> makes every page's processor that many times slower (README.md says how to play them as on a slow machine). After `land`, where a player says what they think, the server is asked whether it heard that and from which version. Usage: node tools/web-game/pipeline/played.mjs <folder for the pictures> [--only beach,sea] [--commit <commit>] [--to <registry/owner>]
import { spawn } from 'node:child_process';
import { appendFileSync, mkdirSync, writeFileSync } from 'node:fs';
import { join, resolve } from 'node:path';
import { named } from './images.mjs';
import { commitOf, hasWires, networkIsStill, said, stands, web } from './lib.mjs';

const Scenes = ['mast', 'land', 'ends', 'sea', 'beach', 'squall', 'back', 'hands', 'been', 'phone', 'salt', 'tied', 'evening', 'asleep', 'lands', 'rafts', 'talks', 'water', 'beside', 'calls', 'waits', 'menu', 'along', 'oars', 'slow', 'ahead', 'greets', 'friend', 'knock', 'regard', 'again', 'errand', 'away', 'wanted', 'doors', 'due', 'stones', 'comes', 'last', 'six', 'things'], Common = ['menu', 'lands', 'rafts', 'talks', 'water', 'beside', 'calls', 'waits', 'six', 'things', 'comes', 'last'], Else = { salt: ['try-salt.mjs', 'saw'], tied: ['try-tied.mjs', 'tied'], evening: ['try-evening.mjs', 'ashore'], asleep: ['try-asleep.mjs', 'asleep'], along: ['try-along.mjs', 'bow'], oars: ['try-along.mjs', 'mast'], slow: ['try-talk.mjs', 'slow'], ahead: ['try-talk.mjs', 'ahead'], greets: ['try-talk.mjs', 'greets'], friend: ['try-talk.mjs', 'friend'], knock: ['try-talk.mjs', 'knock'], regard: ['try-regard.mjs', 'loth'], again: ['try-regard.mjs', 'back'], errand: ['try-errands.mjs', 'fetch'], away: ['try-errands.mjs', 'body'], wanted: ['try-errands.mjs', 'two'], doors: ['try-matters.mjs', 'doors'], due: ['try-matters.mjs', 'late'], stones: ['try-beach.mjs', 'stones'], ...Object.fromEntries(Common.map((s) => [s, [{ menu: 'try-menu.mjs', six: 'try-six.mjs', things: 'six-things.mjs', comes: 'try-beach.mjs', last: 'try-beach.mjs' }[s] ?? 'try-common.mjs', s]])) }, Own = ['ends', 'slow', 'ahead', 'greets', 'friend', 'knock', 'regard', 'again', 'errand', 'away', 'wanted', 'doors', 'due'], Longest = Number(process.env.WEB_GAME_SLOW ?? 1) > 1 ? 1200000 : 480000;
const folder = resolve(process.argv[2]), only = said('--only')?.split(',') ?? Scenes, { commit } = commitOf(said('--commit') ?? 'HEAD'), images = named(commit), rows = [], up = new Map(), firsts = new Map();
mkdirSync(folder, { recursive: true });
hasWires();

function plays(scene, port) {
  let text = '';
  const [file, part] = Else[scene] ?? ['try.mjs', scene];
  return new Promise((r) => {
    const its = spawn(process.execPath, [join(web, 'site', file), folder, '--part', part], { env: { ...process.env, ...(port ? { WEB_GAME_AT: String(port) } : {}) }, stdio: ['ignore', 'pipe', 'pipe'], timeout: Longest });
    for (const s of [its.stdout, its.stderr]) s.on('data', (d) => (text += d));
    its.on('exit', (code) => r({ fine: code === 0, text }));
  });
}

function heardIn(s) {
  const page = s.compose('exec', '-T', 'room', 'node', 'heard.mjs', '/heard'), is = page.includes(`version ${commit.slice(0, 8)}`) && page.includes('Sail to the next smoke');
  if (!is) console.log(`NO  land: the server heard it, with the version\n${page}`);
  return is;
}

async function scene(name) {
  const from = Date.now();
  for (let time = 1; time <= 2; time++) {
    const s = up.get(name), { fine: played, text } = await plays(name, s?.port), fine = played && (name !== 'land' || heardIn(s));
    if (!fine) console.log(text);
    if (!fine && time === 1) firsts.set(name, text.split('\n').filter((l) => /^NO /.test(l)));
    if (!fine && s) console.log(s.compose('logs', '--no-color', '--tail', '20', 'room'));
    writeFileSync(join(folder, `${name}-${time}.log`), text);
    if (fine || time === 2) return rows.push({ name, fine, time, long: Math.round((Date.now() - from) / 1000), asked: text.split('\n').filter((l) => /^(yes|NO )/.test(l)).length });
  }
}

const todo = Scenes.filter((s) => only.includes(s));
try {
  for (const s of todo) if (!Own.includes(s)) up.set(s, await stands(s, images, Common.includes(s)));
  await networkIsStill();
  await Promise.all([0, 1].map(async () => {
    for (let one; (one = todo.shift()); ) {
      await scene(one);
      const { name, fine, time, long, asked } = rows.find((r) => r.name === one);
      console.log(`${fine ? 'yes' : 'NO '} ${name}: ${asked} things asked, ${long} s${time > 1 ? fine ? ', SHAKY: at the second try' : ', twice' : ''}`);
    }
  }));
} finally {
  for (const s of up.values()) s.away();
}
const shaky = rows.filter((r) => r.fine && r.time > 1).map((r) => r.name);
for (const name of shaky) console.log(`shaky: ${name}\n${firsts.get(name).join('\n')}`);
if (shaky.length && process.env.GITHUB_ACTIONS) console.log(`::warning title=Shaky scenes::${shaky.join(', ')} passed only at the second try`);
if (process.env.GITHUB_STEP_SUMMARY) appendFileSync(process.env.GITHUB_STEP_SUMMARY, `| Scene | | Seconds |\n| --- | --- | --- |\n${rows.map((r) => `| ${r.name} | ${r.fine ? 'yes' : '**no**'}${r.time > 1 ? r.fine ? ', **shaky**: at the second try' : ', twice' : ''} | ${r.long} |`).join('\n')}\n`);
process.exit(rows.length && rows.every((r) => r.fine) ? 0 : 1);
