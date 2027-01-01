#!/usr/bin/env node
// The build's licences.txt: every piece of others' work that is in the game, its author, its licence and the licence's text, put beside Boat.exe by build.mjs from tools/make/licences/ (parts.json, a row a piece; the texts as their owners give them) and the credits kept beside the fonts and the sounds. What the build holds and no row names is said and fails: a package or a version not in parts.json, a font without its licence, a sound or picture of a folder nobody answers for, a DLL of the finished build.
import { existsSync, readFileSync, readdirSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { pathToFileURL } from 'node:url';
import { here, root } from '../lib/machine.mjs';

const usage = `node tools/make/licences.mjs [<the build's folder>]     (build.mjs does this itself)
    writes licences.txt into the folder (default this machine's build), and says each thing in it that no row of tools/make/licences/parts.json names`;

export const fileName = 'licences.txt';
const texts = path.join('tools', 'make', 'licences');
const made = /\.(png|jpe?g|exr|hdr|tga|psd|ogg|mp3|wav|aiff?|flac|ttf|otf|fbx|obj|glb|blend|bytes|bin|walls|dll|so|dylib|bundle)$/i;
const font = /\.(ttf|otf)$/i;
const program = /\.(dll|exe|so|dylib)$/i;

const read = (repo, file) => readFileSync(path.join(repo, file), 'utf8').replace(/^﻿/, '').replaceAll('\r\n', '\n');
export const partsIn = (repo = root) => JSON.parse(read(repo, path.join(texts, 'parts.json')));

function walk(folder, at = '') {
  return readdirSync(path.join(folder, at), { withFileTypes: true }).flatMap((e) => {
    const f = at ? `${at}/${e.name}` : e.name;
    return e.isDirectory() ? walk(folder, f) : [f];
  });
}

const workedOutHere = ['Resources/Sky/Cirrus smoke.bytes', 'Resources/CastleLight/rooms.bytes', 'Resources/ShipLight/new.bytes'];

export function gameHolds(repo = root) {
  const lock = JSON.parse(read(repo, 'unity/Packages/packages-lock.json')).dependencies;
  const packages = Object.entries(lock).filter(([name]) => !name.startsWith('com.unity.modules.')).map(([name, p]) => ({
    name,
    version: p.source === 'local' ? JSON.parse(read(repo, path.posix.join('unity/Packages', p.version.replace(/^file:/, ''), 'package.json'))).version : p.version,
  }));
  const launcher = read(repo, 'tools/update/Launcher/Launcher.csproj');
  return {
    packages,
    nugets: [...launcher.matchAll(/<PackageReference Include="([^"]+)" Version="([^"]+)"/g)].map(([, name, version]) => ({ name, version })),
    framework: /<TargetFramework>([^<]+)</.exec(launcher)[1],
    engine: /m_EditorVersion: (\S+)/.exec(read(repo, 'unity/ProjectSettings/ProjectVersion.txt'))[1],
    assets: walk(path.join(repo, 'unity', 'Assets')).filter((f) => made.test(f) && !f.startsWith('Starter Assets/') && !workedOutHere.includes(f)).map((f) => `unity/Assets/${f}`),
  };
}

export const onPlatform = (part, platform) => !part.only || part.only === platform;
const textsOf = (part, platform) => (Array.isArray(part.texts) ? part.texts : part.texts?.[platform]) ?? [];
const fontsOf = (repo, part) => (part.fonts ? readdirSync(path.join(repo, part.fonts)).filter((f) => font.test(f)).map((f) => f.replace(font, '')) : []);

export function faultsOf(parts, holds, repo = root) {
  const faults = [], by = (key) => new Map(parts.filter((p) => p[key]).map((p) => [p[key], p]));
  const asked = (kind, key, things) => {
    const rows = by(key);
    for (const { name, version } of things) {
      const row = rows.get(name);
      if (!row) faults.push(`${kind} ${name} ${version} has no row in ${texts}/parts.json`);
      else if (row.version !== version) faults.push(`${kind} ${name} is ${version}, its row and its licence are ${row.version}'s: read the new one's licence and notices`);
    }
    for (const name of rows.keys()) if (!things.some((t) => t.name === name)) faults.push(`${kind} ${name} is not in the game any more: take its row out`);
  };
  asked('package', 'package', holds.packages);
  asked('launcher package', 'nuget', holds.nugets);
  if (!by('framework').has(holds.framework)) faults.push(`the launcher is built for ${holds.framework}, and no row is`);
  const engine = parts.find((p) => p.versionIn);
  if (engine?.version !== holds.engine) faults.push(`Unity is ${holds.engine}, its notices are ${engine?.version}'s: the new ones are named "Third Party Notices" on https://unity.com/releases/editor/whats-new/${holds.engine}`);
  for (const f of holds.assets) if (!parts.some((p) => p.assets?.some((a) => f === a || a.endsWith('/') && f.startsWith(a)))) faults.push(`${f}: no row says whose it is`);
  for (const f of holds.assets.filter((a) => font.test(a))) {
    const name = path.posix.basename(f).replace(font, ''), row = parts.find((p) => p.fonts && f.startsWith(`${p.fonts}/`));
    if (!row || !existsSync(path.join(repo, row.fonts, `${name}-OFL.txt`))) faults.push(`the font ${name} has no ${name}-OFL.txt beside it`);
    if (!row?.credits.some((c) => read(repo, c).includes(`| ${name} |`))) faults.push(`the font ${name} is not in the credits beside it`);
  }
  for (const p of parts) {
    if (!p.name || !p.by) faults.push(`a row without a name or an author: ${JSON.stringify(p).slice(0, 80)}`);
    if (!p.ours && !p.notInTheBuild && (!p.licence || !p.source)) faults.push(`${p.name}: no licence or no source`);
    for (const t of ['win32', 'darwin'].flatMap((o) => textsOf(p, o))) if (!existsSync(path.join(repo, texts, t)) || !read(repo, path.join(texts, t)).trim()) faults.push(`${p.name}: its text ${t} is missing`);
    for (const c of p.credits ?? []) if (!existsSync(path.join(repo, c))) faults.push(`${p.name}: its credits ${c} are missing`);
    for (const c of p.code ?? []) if (!existsSync(path.join(repo, c))) faults.push(`${p.name}: ${c} is gone; is it still in the game?`);
  }
  return faults;
}

export function unnamedIn(parts, files) {
  const known = parts.flatMap((p) => (p.files ?? []).map((f) => new RegExp(f)));
  return files.filter((f) => program.test(f) && !known.some((k) => k.test(f)));
}

export const filesOf = (folder) => walk(folder).map((f) => f.replace(/^Boat\.app\/Contents\/Resources\/Data\//, 'Boat_Data/')).filter((f) => !f.startsWith('Boat.app/') && !/DoNotShip/.test(f));

const line = '='.repeat(78);

export function licencesText(repo = root, platform = 'win32', parts = partsIn(repo)) {
  const shown = parts.filter((p) => !p.ours && !p.notInTheBuild && onPlatform(p, platform)), given = new Set(), out = [
    'BOAT: WHOSE WORK IS IN IT', '',
    'Boat was made with Unity\u00ae. Unity is a trademark or registered trademark of Unity Technologies.',
    `Copyright \u00a9 2005-${new Date().getFullYear()} Unity Technologies. All rights reserved.`, '',
    'Everything here that is not the game\'s own, with its author and its licence. The licences\' own texts follow each.', '',
    ...shown.filter((p) => !p.text).map((p) => `- ${p.name}${p.version ? ` ${p.version}` : ''}\n    by ${p.by}\n    ${p.licence}\n    ${p.source}`),
  ];
  const give = (title, body) => out.push('', line, title, line, '', body.trim());
  for (const p of shown) {
    for (const c of p.credits ?? []) give(`${p.name}: the credits`, read(repo, c));
    for (const f of p.fonts ? fontsOf(repo, p) : []) give(`${p.name}: ${f}`, read(repo, path.join(p.fonts, `${f}-OFL.txt`)));
    for (const t of textsOf(p, platform)) {
      if (given.has(t)) continue;
      given.add(t);
      give(t === 'cc0.txt' ? 'CC0 1.0' : p.name, read(repo, path.join(texts, t)));
    }
  }
  return `${out.join('\n')}\n`;
}

export const faultsIn = (folder, repo = root, parts = partsIn(repo)) => [
  ...faultsOf(parts, gameHolds(repo), repo),
  ...unnamedIn(parts, filesOf(folder)).map((f) => `${f} is in the build and no row names it`),
];

export function putIn(folder, { repo = root, platform = process.platform } = {}) {
  const parts = partsIn(repo), text = licencesText(repo, platform, parts);
  writeFileSync(path.join(folder, fileName), platform === 'win32' ? text.replaceAll('\n', '\r\n') : text);
  return { faults: faultsIn(folder, repo, parts), parts: parts.filter((p) => !p.ours && !p.notInTheBuild && onPlatform(p, platform)).length };
}

export const said = ({ faults, parts }) => [
  ...faults.map((f) => `  - ${f}`),
  faults.length ? `${fileName} is written, but ${faults.length} thing${faults.length === 1 ? ' is' : 's are'} not named in it` : `${fileName}: ${parts} pieces of others' work, each with its author and licence`,
].join('\n');

if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) {
  if (process.argv.includes('--help') || process.argv.includes('-h')) { console.log(usage); process.exit(0); }
  const folder = path.resolve(process.argv[2] ?? here.folder);
  if (!existsSync(folder)) { console.log(`no build at ${folder}: node tools/make/build.mjs first`); process.exit(1); }
  const { faults, parts } = putIn(folder, { platform: existsSync(path.join(folder, 'Boat.app')) ? 'darwin' : 'win32' });
  console.log(said({ faults, parts }));
  process.exit(faults.length ? 1 : 0);
}
