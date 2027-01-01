// The web game's two images, and the tags that say which version is where. Usage: node tools/web-game/pipeline/images.mjs build [--commit <commit>] (from the made site, and the server's folder with the minds laid beside it as for an install by hand; names them <to>/web-game-room:<commit> and <to>/web-game-pages:<commit>) | push --commit <commit> (to the registry, by commit alone) | packs <file> (both images of that commit into one file, for another machine to load) | moves <next or live> --commit <commit> (moves that tag to the images of that commit, which must be there: the room's first, for a server takes the two only when both are of one version) | same <tag> --commit <commit> (says whether what a player would meet at that tag is the same as this commit's). --to <registry/owner> says where (ghcr.io/anweather if not said); WEB_GAME_BUILD holds more words for docker build, for a machine behind a proxy.
import { createHash } from 'node:crypto';
import { appendFileSync, mkdtempSync, readFileSync, readdirSync, rmSync, statSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { laysRoom, mindsLaid } from '../pages/lay.mjs';
import { asks, commitOf, Images, isMain, live, runs, said, web } from './lib.mjs';

export const to = said('--to', process.env.WEB_GAME_TO || 'ghcr.io/anweather').toLowerCase(), Tags = ['next', 'live'], Source = 'https://github.com/anweather/boatgame';
export const named = (commit) => Object.fromEntries(Images.map((i) => [i.replace('web-game-', ''), `${to}/${i}:${commit}`]));

export function printOf(site, server, minds = null) {
  const sum = createHash('sha256'), takes = (folder, wants) => {
    for (const f of readdirSync(folder, { recursive: true, encoding: 'utf8' }).filter((n) => wants(n) && statSync(join(folder, n)).isFile()).sort()) {
      const text = readFileSync(join(folder, f));
      sum.update(`${f} `).update(f === 'index.html' ? String(text).replace(/ data-version="[^"]*"/, '').replace(/(<p id="ask-version">)[^<]*/, '$1') : text);
    }
  };
  takes(site, (f) => !['version', 'index.html.br', 'index.html.gz'].includes(f));
  takes(server, (f) => /^([\w-]+\.mjs|(package(-lock)?|prices)\.json|Dockerfile|pages\.Dockerfile|nginx-pages\.conf)$/.test(f) && !/\.test\.mjs$|^(trial|badline)/.test(f));
  const laid = minds ? mindsLaid() : [];
  if (minds) takes(minds, (f) => laid.includes(f));
  return sum.digest('hex').slice(0, 16);
}

export const at = (tag, what) => `${to}/web-game-${what}:${tag}`;
export const Updater = ['compose.yaml', 'update.sh', 'web-game-update.service', 'web-game-update.timer'];
export const updaterOf = (folder = live) => Updater.map((f) => `${f}=${createHash('sha256').update(readFileSync(join(folder, f))).digest('hex').slice(0, 12)}`).join(' ');

export function builds({ commit, date }, print = printOf(join(web, 'site/out'), join(web, 'server'), join(web, 'minds'))) {
  const its = JSON.parse(readFileSync(join(web, 'site/out/version'), 'utf8'));
  if (its.commit !== commit) throw new Error(`the made site is of ${its.commit}, not of ${commit}: make it again`);
  const labels = Object.entries({ 'org.opencontainers.image.revision': commit, 'org.opencontainers.image.created': date, 'org.opencontainers.image.source': Source, 'web-game.print': print, 'web-game.updater': updaterOf() }).flatMap(([k, v]) => ['--label', `${k}=${v}`]), { room, pages } = named(commit);
  const more = (process.env.WEB_GAME_BUILD ?? '').split(' ').filter(Boolean);
  const laid = mkdtempSync(join(tmpdir(), 'web-game-room-'));
  try {
    laysRoom(laid);
    runs('docker', ['build', '-q', '--provenance=false', ...more, ...labels, '--build-arg', `WEB_GAME_COMMIT=${commit}`, '--build-arg', `WEB_GAME_DATE=${date}`, '-t', room, laid]);
  } finally {
    rmSync(laid, { recursive: true, force: true });
  }
  runs('docker', ['build', '-q', '--provenance=false', ...more, ...labels, '-f', join(web, 'server/pages.Dockerfile'), '-t', pages, web]);
  return { room, pages, print };
}

export function labelsAt(name) {
  try {
    return JSON.parse(asks('docker', ['buildx', 'imagetools', 'inspect', name, '--format', '{{json .Image}}'])).config.Labels;
  } catch (e) {
    if (/not found|manifest unknown|name unknown|denied|403/i.test(String(e.stderr))) return null;
    throw e;
  }
}

export function moves(tag, commit) {
  if (!Tags.includes(tag)) throw new Error(`the tags that move are ${Tags.join(' and ')}`);
  const all = Object.values(named(commit));
  for (const image of all) if (labelsAt(image)?.['org.opencontainers.image.revision'] !== commit) throw new Error(`${image} is not in the registry, or not of that commit`);
  for (const image of all) runs('docker', ['buildx', 'imagetools', 'create', '--prefer-index=false', '-t', image.replace(/:[^:/]+$/, `:${tag}`), image]);
}

export function same(tag, commit) {
  const all = Object.values(named(commit)).map((i) => [labelsAt(i), labelsAt(i.replace(/:[^:/]+$/, `:${tag}`))]);
  return all.every(([its, there]) => !!its?.['web-game.print'] && its['web-game.print'] === there?.['web-game.print']);
}

export async function wholeOf(commit, { GITHUB_ACTIONS, GITHUB_REPOSITORY, GITHUB_TOKEN, GITHUB_API_URL } = process.env) {
  if (!/^[0-9a-f]{7,40}$/.test(commit)) throw new Error('a commit is 7 to 40 of the signs 0 to 9 and a to f');
  if (commit.length === 40) return commit;
  if (!GITHUB_ACTIONS) return commitOf(commit).commit;
  const answer = await fetch(`${GITHUB_API_URL}/repos/${GITHUB_REPOSITORY}/commits/${commit}`, { headers: { authorization: `Bearer ${GITHUB_TOKEN}` } });
  if (!answer.ok) throw new Error(`no commit begins with ${commit} (${answer.status})`);
  return (await answer.json()).sha;
}

if (isMain(import.meta.url)) {
  const [does, tag] = process.argv.slice(2), asked = said('--commit'), version = does === 'build' || !asked ? commitOf(asked ?? 'HEAD') : { commit: await wholeOf(asked) };
  if (does === 'build') console.log(builds(version));
  else if (does === 'push') for (const image of Object.values(named(version.commit))) runs('docker', ['push', '-q', image]);
  else if (does === 'packs') runs('docker', ['save', '-o', tag, ...Object.values(named(version.commit))]);
  else if (does === 'moves') moves(tag, version.commit);
  else if (does === 'same') {
    const is = same(tag, version.commit);
    console.log(is ? `a player at ${tag} meets the same as ${version.commit} already` : `${version.commit} is new to ${tag}`);
    if (process.env.GITHUB_OUTPUT) appendFileSync(process.env.GITHUB_OUTPUT, `same=${is}\n`);
  } else throw new Error('build, push, packs, moves or same?');
}
