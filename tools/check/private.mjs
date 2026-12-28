#!/usr/bin/env node
// Looks through a finished build's every file for what is somebody's own and not the game's: this machine's folders and names, the names and addresses in git, any path of a user's folder, any mail address. Read as plain text and as the wide text a .NET code file keeps. What others left in their own files (Unity's, Mono's, Newtonsoft's) is told apart and does not fail; this machine's own words do, whoever's file they are in, but for a first name alone, which is many people's.
import { execFileSync } from 'node:child_process';
import { existsSync, readFileSync, readdirSync } from 'node:fs';
import { homedir, hostname, userInfo } from 'node:os';
import path from 'node:path';
import { pathToFileURL } from 'node:url';
import { companyOf, here, root } from '../lib/machine.mjs';

const usage = `node tools/check/private.mjs [<the build's folder>]     (default this machine's build)
    each private thing found, with its file; exits 1 when there is one. A release refuses such a build`;

const theirs = /^(UnityPlayer\.dll|UnityCrashHandler64\.exe|D3D12\/|MonoBleedingEdge\/|Boat_Data\/Plugins\/|Boat_Data\/Managed\/(?!Boat\.|Chem|Assembly-CSharp)|Boat\.app\/Contents\/(Frameworks|MacOS|PlugIns)\/|Boat\.app\/Contents\/Resources\/Data\/Managed\/(?!Boat\.|Chem|Assembly-CSharp)|licences\.txt$)/;
const paths = /(?:[A-Za-z]:[\\/]+Users[\\/]+|\/(?:Users|home)\/)[^\\/\0-\x1f"'<>|:*?]{1,60}(?:[\\/]+[^\\/\0-\x1f"'<>|:*?]{1,120})*/g;
const mails = /[A-Za-z0-9._%+-]{2,64}@(?:[A-Za-z0-9-]{1,63}\.)+(?:com|net|org|io|edu|dev|me|info|uk|de|fr|eu)\b/g;

const fontMakers = new Set(['omnibus.type@gmail.com', 'info@indiantypefoundry.com']);

const git = (...a) => { try { return execFileSync('git', ['-C', root, ...a], { encoding: 'utf8', stdio: ['ignore', 'pipe', 'ignore'] }).trim(); } catch { return ''; } };
const common = new Set(['root', 'user', 'admin', 'runner', 'home', 'claude', 'localhost', 'boat', 'unity', 'noreply']);

export function ownWords({ home = homedir(), user = userInfo().username, host = hostname(), clone = root, authors = git('log', '-500', '--format=%an%n%ae').split('\n'), me = [git('config', 'user.name'), git('config', 'user.email')], company = companyOf(readSettings()) } = {}) {
  const words = new Set([home, clone, user, host, ...authors, ...me].map((w) => (w ?? '').trim()).filter((w) => w.length >= 4 && !common.has(w.toLowerCase()) && !/noreply|^claude\b/i.test(w)));
  words.delete(company);
  return [...words];
}

function readSettings() {
  const file = path.join(root, 'unity', 'ProjectSettings', 'ProjectSettings.asset');
  return existsSync(file) ? readFileSync(file, 'utf8') : '';
}

const escaped = (w) => [...w].map((c) => (c === '\\' || c === '/' ? '[\\\\/]+' : c.replace(/[.*+?^${}()|[\]]/g, '\\$&'))).join('');
const anyOf = (words) => (words.length ? new RegExp(`(?<![A-Za-z0-9])(?:${words.sort((a, b) => b.length - a.length).map(escaped).join('|')})(?![A-Za-z0-9])`, 'gi') : null);

function readings(bytes) {
  const even = bytes.subarray(0, bytes.length & ~1), odd = bytes.subarray(1, 1 + ((bytes.length - 1) & ~1));
  return [bytes.toString('latin1'), ...(bytes.length > 1 ? [even.toString('utf16le'), odd.toString('utf16le')] : [])];
}

export function foundIn(bytes, file, words) {
  const own = anyOf([...words]), found = new Map(), add = (kind, text, fails) => { if (!found.has(text)) found.set(text, { file, kind, text, fails }); };
  const others = theirs.test(file);
  for (const text of readings(bytes)) {
    for (const [m] of text.matchAll(paths)) add('a path of a user\'s folder', m, !others || !!own && new RegExp(own.source, 'i').test(m));
    for (const [m] of text.matchAll(mails)) add('a mail address', m, !(others || fontMakers.has(m.toLowerCase())) || words.some((w) => w.toLowerCase() === m.toLowerCase()));
    if (own) for (const [m] of text.matchAll(own)) if (![...found.keys()].some((k) => k.includes(m))) add('a name or folder of this machine or of git', m, !others || !/^[A-Za-z]+$/.test(m));
  }
  return [...found.values()];
}

function walk(folder, at = '') {
  return readdirSync(path.join(folder, at), { withFileTypes: true }).flatMap((e) => {
    const f = at ? `${at}/${e.name}` : e.name;
    if (!kept(f)) return [];
    return e.isDirectory() ? walk(folder, f) : e.isFile() ? [f] : [];
  });
}

export const besideTheGame = /DoNotShip|DontShipIt|BackUpThisFolder/;
export const kept = (file) => !besideTheGame.test(file) && !['.tour-built', 'build-stamp.json'].includes(path.posix.basename(file));

export function scan(folder, words = ownWords()) {
  const files = walk(folder);
  return { files: files.length, found: files.flatMap((f) => [...foundIn(readFileSync(path.join(folder, f)), f, words), ...foundIn(Buffer.from(f), f, words)]) };
}

export const said = ({ files, found }) => {
  const own = found.filter((f) => f.fails), others = found.length - own.length;
  return [
    ...own.map((f) => `  - ${f.file}: ${f.kind}: ${f.text}`),
    `${own.length ? `${own.length} private thing${own.length === 1 ? '' : 's'}` : 'nothing private'} in ${files} files${others ? ` (${others} path${others === 1 ? '' : 's'} or address${others === 1 ? '' : 'es'} of others in their own files, as they came)` : ''}`,
  ].join('\n');
};

if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) {
  if (process.argv.includes('--help') || process.argv.includes('-h')) { console.log(usage); process.exit(0); }
  const folder = path.resolve(process.argv[2] ?? here.folder);
  if (!existsSync(folder)) { console.log(`no build at ${folder}`); process.exit(1); }
  const result = scan(folder);
  console.log(said(result));
  process.exit(result.found.some((f) => f.fails) ? 1 : 0);
}
