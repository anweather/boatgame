// What the game is made with and whose it is, as the text beside Boat.exe (licences.txt): the packages the lock file brings into a player's build, Unity's own player, the launcher's packages, the letters, the sounds and the people's figure, each named in tools/licences/made-with.json or in the credits beside it, with the licence texts read at their sources by tools/make/licences.mjs. It says what is in a build and not in the file; a release refuses that.
import { existsSync, readdirSync, readFileSync } from 'node:fs';
import path from 'node:path';

export const licencesName = 'licences.txt';
export const freeLicences = /^(CC0( 1\.0)?|Public Domain Mark 1\.0)$/;
const resources = path.join('unity', 'Assets', 'Resources');
const kept = path.join('tools', 'licences');

const text = (repo, ...at) => readFileSync(path.join(repo, ...at), 'utf8').replace(/^\uFEFF/, '').replace(/\r\n/g, '\n');
const json = (repo, ...at) => JSON.parse(text(repo, ...at));

export const madeWith = (repo) => json(repo, kept, 'made-with.json');
export const readTexts = (repo) => (existsSync(path.join(repo, kept, 'read.json')) ? json(repo, kept, 'read.json') : {});
export const lockOf = (repo) => json(repo, 'unity', 'Packages', 'packages-lock.json').dependencies;
export const unityVersion = (repo) => /m_EditorVersion: (\S+)/.exec(text(repo, 'unity', 'ProjectSettings', 'ProjectVersion.txt'))[1];

export function launcherVersions(repo) {
  const project = text(repo, 'tools', 'update', 'Launcher', 'Launcher.csproj');
  const versions = Object.fromEntries([...project.matchAll(/<PackageReference Include="([^"]+)" Version="([^"]+)"/g)].map((m) => [m[1], m[2]]));
  if (/<SelfContained>true</.test(project)) versions['.NET'] = /<TargetFramework>net([\d.]+)</.exec(project)[1];
  return versions;
}

export function packagesIn(lock) {
  return Object.entries(lock).filter(([id, p]) => !id.startsWith('com.unity.modules.') && p.source !== 'local' && p.source !== 'embedded').map(([id, p]) => ({ id, version: p.version }));
}

export function parts(repo, made = madeWith(repo)) {
  const lock = lockOf(repo), launcher = launcherVersions(repo);
  const rows = [{ id: made.engine.text, version: unityVersion(repo), ...made.engine }];
  for (const { id, version } of packagesIn(lock)) if (made.packages[id]) rows.push({ id, name: id, version, whose: 'Unity Technologies', text: id, ...made.packages[id] });
  for (const [name, version] of Object.entries(launcher)) if (made.launcher[name]) rows.push({ id: made.launcher[name].text, name, version, ...made.launcher[name] });
  return rows;
}

export function unnamed(repo, made = madeWith(repo), read = readTexts(repo)) {
  const missing = [];
  for (const { id, version } of packagesIn(lockOf(repo))) {
    if (!made.packages[id] && !made.editorOnly[id]) missing.push(`${id} ${version} is new in packages-lock.json`);
  }
  for (const name of Object.keys(launcherVersions(repo))) if (!made.launcher[name]) missing.push(`${name} is new in the launcher`);
  for (const p of parts(repo, made)) {
    if (!read[p.text]) missing.push(`${p.name}: its licence was never read`);
    else if (read[p.text].version !== p.version) missing.push(`${p.name} is ${p.version}, and its licence was read at ${read[p.text].version}`);
  }
  return missing;
}

export function sounds(repo) {
  const files = readdirSync(path.join(repo, resources), { recursive: true }).map(String).filter((f) => /CREDITS[^/\\]*\.md$/.test(f) && !f.startsWith('Lettering')).sort();
  const heard = new Map();
  for (const f of files) {
    for (const m of text(repo, resources, f).matchAll(/^- (?:[\w, -]+: )?"(.+)" by (.*?), (https?:\/\/\S+) \(([^()]+)\)$/gm)) {
      heard.set(m[3], { title: m[1], by: m[2].trim(), url: m[3], licence: m[4] });
    }
  }
  return [...heard.values()];
}

export function soundLines(repo) {
  const files = readdirSync(path.join(repo, resources), { recursive: true }).map(String).filter((f) => /CREDITS[^/\\]*\.md$/.test(f) && !f.startsWith('Lettering'));
  return files.flatMap((f) => text(repo, resources, f).split('\n').filter((l) => /^- .*https?:\/\//.test(l)));
}

export function letters(repo) {
  const folder = path.join(resources, 'Lettering');
  return readdirSync(path.join(repo, folder)).filter((f) => f.endsWith('.ttf')).sort().map((f) => {
    const people = f.slice(0, -4), row = new RegExp(`^\\| ${people} \\| (.+?) \\|`, 'm').exec(text(repo, folder, 'CREDITS.md'));
    const own = text(repo, folder, `${people}-OFL.txt`), at = own.search(/^-{5,}\nSIL OPEN FONT LICENSE/m);
    if (!row || at < 0) throw new Error(`the letters ${f} have no name in CREDITS.md or no OFL text`);
    return { file: f, font: row[1], notice: own.slice(0, at).trim(), licence: own.slice(at).trim() };
  });
}

function named(rows) {
  return rows.map((r) => `${r.name}\n    version ${r.version}, ${r.whose}\n    ${r.licence}`).join('\n');
}

export function licencesText(repo, { year = new Date().getFullYear() } = {}) {
  const made = madeWith(repo), rows = parts(repo, made), fonts = letters(repo), heard = sounds(repo);
  const long = (l) => l.replace(/\bUCL\b/, 'Unity Companion License').replace(/\bUPDL\b/, 'Unity Package Distribution License');
  const rule = '='.repeat(78);
  const head = (title) => `\n${rule}\n${title}\n${rule}\n`;
  const out = [
    'What Boat is made with, whose it is, and under which licence.',
    '',
    'Boat was made with Unity\u00ae. Unity is a trademark or registered trademark of Unity Technologies',
    `Copyright \u00a9 2005-${year} Unity Technologies. All rights reserved.`,
    head('PROGRAMS'),
    named(rows.map((r) => ({ ...r, licence: long(r.licence) }))),
    head('THE PEOPLE'),
    named([made.figure]) + `\n    ${made.figure.from}\n    changed by us: the skeleton, the ages, the clothes and the colours`,
  ];
  if (existsSync(path.join(repo, made.robot.folder))) out.push(`${made.robot.name}\n    ${made.robot.whose}\n    ${made.robot.licence}`);
  out.push(head('THE LETTERS'), 'Each is cut down to the letters anybody says and renamed, under the SIL Open Font License 1.1.\n');
  out.push(fonts.map((f) => `${f.file}, made from ${f.font}\n${f.notice}`).join('\n\n'));
  out.push(head('THE SOUNDS'), 'Cut from these recordings, all given to everybody by their makers:\nCC0 1.0 is https://creativecommons.org/publicdomain/zero/1.0/\nPublic Domain Mark 1.0 is https://creativecommons.org/publicdomain/mark/1.0/\n');
  out.push(heard.map((s) => `"${s.title}"${s.by ? ` by ${s.by}` : ''}, ${s.url} (${s.licence})`).join('\n'));
  out.push(head('THE LICENCES IN FULL'));
  for (const id of ['unity-companion-license', 'unity-package-distribution-license', ...rows.map((r) => r.text)]) out.push(head(`${rows.find((r) => r.text === id)?.name ?? id}`), text(repo, kept, 'texts', `${id}.txt`).trim());
  out.push(head('SIL Open Font License 1.1, for the letters'), fonts[0].licence);
  return out.join('\n') + '\n';
}

export function programsIn(folder) {
  const found = [];
  const walk = (at) => {
    for (const e of readdirSync(at, { withFileTypes: true })) {
      if (e.isDirectory()) { if (!e.name.includes('DoNotShip')) walk(path.join(at, e.name)); } else if (/\.(dll|exe)$/i.test(e.name)) found.push(e.name);
    }
  };
  walk(folder);
  return [...new Set(found)].sort();
}

export function ownAssemblies(repo) {
  const names = [];
  for (const top of [path.join('unity', 'Assets'), 'packages']) {
    for (const f of readdirSync(path.join(repo, top), { recursive: true }).map(String)) {
      if (f.endsWith('.asmdef') && !f.startsWith('Starter Assets')) names.push(json(repo, top, f).name);
    }
  }
  return names;
}

export function strangers(repo, programs, made = madeWith(repo)) {
  const ours = new Set([...made.ours, ...ownAssemblies(repo).map((n) => `${n}.dll`)]);
  const known = parts(repo, made).flatMap((p) => (p.files ?? []).map((f) => new RegExp(`^${f.replace(/\.(dll|exe)$/, '\\.$1')}$`, 'i')));
  return programs.filter((p) => !ours.has(p) && !known.some((k) => k.test(p)));
}

export function licenceRefusals(repo, build) {
  if (!existsSync(path.join(build, 'Boat.exe'))) return [];
  const again = 'node tools/make/licences.mjs says how to put it right';
  const refusals = unnamed(repo).map((m) => `${m}: ${again}`);
  const alien = strangers(repo, programsIn(build));
  if (alien.length) refusals.push(`in the build and in no row of tools/licences/made-with.json: ${alien.join(', ')}: ${again}`);
  const file = path.join(build, licencesName);
  if (!existsSync(file)) return [...refusals, `the build has no ${licencesName}: node tools/make/build.mjs, or node tools/make/licences.mjs write`];
  const said = readFileSync(file, 'utf8');
  const lacks = parts(repo).filter((p) => !said.includes(`${p.name}\n    version ${p.version},`)).map((p) => `${p.name} ${p.version}`);
  if (lacks.length) refusals.push(`the build's ${licencesName} does not name ${lacks.join(', ')}: node tools/make/licences.mjs write`);
  return refusals;
}
