#!/usr/bin/env node
// The licences of what the game is made with (#1726): checks that everything a player's build holds is named, writes licences.txt beside Boat.exe (build.mjs does it after each Windows build), and reads the licence texts again at their sources when a package has moved to another version.
import { execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, mkdtempSync, readdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { licencesName, licencesText, lockOf, madeWith, parts, programsIn, readTexts, strangers, unityVersion, unnamed } from '../lib/licences.mjs';
import { here, root } from '../lib/machine.mjs';

const usage = `node tools/make/licences.mjs [check] [<build>] | write [<build>] | read [<name> ...]
  check   what is in packages-lock.json, the launcher or a build and has no licence named (the default)
  write   ${licencesName} into the build's folder, beside Boat.exe
  read    the licence texts at their sources, into tools/licences/texts/: those of another version, or the ones named
          (packages.unity.com, github.com, unity.com; Unity's own player's needs pdftotext)
A new package: a row in tools/licences/made-with.json, under packages with the files it brings into a build, or under editorOnly
with why; read its licence yourself, then run read.`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const [what = 'check', ...rest] = args;
const texts = path.join(root, 'tools', 'licences', 'texts');
const branch = unityVersion(root).split('.').slice(0, 2).join('.');
const asked = /^(LICENSE\.md|Third Party Notices\.md|.*\/Noise\/LICENSE)$/;
const unityCode = 'https://raw.githubusercontent.com/Unity-Technologies';

if (what === 'write') write(path.resolve(rest[0] ?? here.folder));
else if (what === 'read') await read(rest);
else if (what === 'check') check(rest[0]);
else { console.log(usage); process.exit(1); }

function check(build) {
  const missing = unnamed(root);
  if (build) for (const f of strangers(root, programsIn(path.resolve(build)))) missing.push(`${f} is in the build and in no row`);
  for (const m of missing) console.log(`  ${m}`);
  console.log(missing.length ? `${missing.length} to put right in tools/licences/made-with.json, or by node tools/make/licences.mjs read` : 'everything is named');
  process.exit(missing.length ? 1 : 0);
}

function write(folder) {
  const said = licencesText(root);
  writeFileSync(path.join(folder, licencesName), said);
  console.log(`${licencesName}: ${parts(root).length} programs, ${Math.round(said.length / 1024)} KB, beside the game`);
}

async function got(url) {
  const r = await fetch(url, { headers: { 'user-agent': 'Mozilla/5.0' }, signal: AbortSignal.timeout(600000) });
  if (!r.ok) throw new Error(`${url} refused: HTTP ${r.status}`);
  return Buffer.from(await r.arrayBuffer());
}

async function gotIfThere(url) {
  try { return (await got(url)).toString('utf8'); } catch (e) { if (/HTTP 404/.test(e.message)) return ''; throw e; }
}

function inTheProject(id, version) {
  const cache = path.join(root, 'unity', 'Library', 'PackageCache');
  const folder = existsSync(cache) && readdirSync(cache).map((f) => path.join(cache, f)).find((f) => path.basename(f).startsWith(`${id}@`) && existsSync(path.join(f, 'package.json')) && JSON.parse(readFileSync(path.join(f, 'package.json'), 'utf8')).version === version);
  if (!folder) return null;
  const files = readdirSync(folder, { recursive: true }).map((f) => String(f).replaceAll('\\', '/')).filter((f) => asked.test(f)).sort();
  return { from: `the package ${id}@${version} as Unity fetched it from packages.unity.com`, said: files.map((f) => readFileSync(path.join(folder, f), 'utf8')).join('\n\n') };
}

async function ofPackage(id, version) {
  const cached = inTheProject(id, version);
  if (cached) return cached;
  if (lockOf(root)[id].source === 'builtin') return builtin(id);
  const listed = JSON.parse((await got(`https://packages.unity.com/${id}`)).toString('utf8')).versions[version];
  const at = mkdtempSync(path.join(tmpdir(), 'licences-'));
  try {
    writeFileSync(path.join(at, 'p.tgz'), await got(listed.dist.tarball));
    const tar = (...a) => execFileSync('tar', a, { cwd: at, encoding: 'utf8' });
    const files = tar('-tzf', 'p.tgz').split('\n').filter((f) => f.startsWith('package/') && asked.test(f.slice(8))).sort();
    tar('-xzf', 'p.tgz', ...files);
    return { from: listed.dist.tarball, said: files.map((f) => readFileSync(path.join(at, f), 'utf8')).join('\n\n') };
  } finally { rmSync(at, { recursive: true, force: true }); }
}

async function builtin(id) {
  const from = id === 'com.unity.ugui' ? `${unityCode}/uGUI/${branch}/com.unity.ugui` : `${unityCode}/Graphics/${branch}/staging/Packages/${id}`;
  const said = (await got(`${from}/LICENSE.md`)).toString('utf8');
  return { from, said: [said, await gotIfThere(`${from}/Third%20Party%20Notices.md`)].filter(Boolean).join('\n\n') };
}

async function ofLauncher(name, version) {
  if (name === 'Velopack') {
    const spec = (await got(`https://api.nuget.org/v3-flatcontainer/velopack/${version}/velopack.nuspec`)).toString('utf8');
    const from = `https://raw.githubusercontent.com/velopack/velopack/${/commit="(\w+)"/.exec(spec)[1]}/LICENSE`;
    return { from, said: (await got(from)).toString('utf8') };
  }
  const sdk = JSON.parse(readFileSync(path.join(root, 'tools', 'update', 'global.json'), 'utf8')).sdk.version;
  const releases = JSON.parse((await got(`https://builds.dotnet.microsoft.com/dotnet/release-metadata/${version}/releases.json`)).toString('utf8').replace(/^\uFEFF/, '')).releases;
  const runtime = releases.flatMap((r) => r.sdks ?? []).find((s) => s.version === sdk)['runtime-version'];
  const from = `https://raw.githubusercontent.com/dotnet/runtime/v${runtime}`;
  const files = await Promise.all(['LICENSE.TXT', 'THIRD-PARTY-NOTICES.TXT'].map((f) => got(`${from}/${f}`)));
  return { from, said: files.map((f) => f.toString('utf8')).join('\n\n') };
}

async function ofPlayer(version) {
  const page = (await got(`https://unity.com/releases/editor/whats-new/${version}`)).toString('utf8').replace(/\\"/g, '"');
  const from = new RegExp(`"url":"([^"]+)","originalFileName":"Player-Windows-Mono-${version.replace(/\./g, '\\.')}\\.pdf"`).exec(page)?.[1];
  if (!from) throw new Error(`https://unity.com/releases/editor/whats-new/${version} names no notices of the Windows player`);
  const at = mkdtempSync(path.join(tmpdir(), 'licences-'));
  try {
    writeFileSync(path.join(at, 'p.pdf'), await got(from));
    execFileSync('pdftotext', ['-layout', 'p.pdf'], { cwd: at });
    const said = readFileSync(path.join(at, 'p.txt'), 'utf8').replace(/\f/g, '\n').split('\n')
      .filter((l) => !/^\s*Page \d+ of \d+\s+Copyright/.test(l) && l.trim() !== `Player-Windows-Mono-${version}`).map((l) => l.replace(/^ /, '')).join('\n');
    return { from, said };
  } finally { rmSync(at, { recursive: true, force: true }); }
}

async function ofUnity(id) {
  const from = `https://unity.com/legal/licenses/${id}`;
  const page = (await got(from)).toString('utf8').replace(/<(script|style|noscript)[^>]*>[\s\S]*?<\/\1>/g, '').replace(/<(br|\/p|\/li|\/h\d|\/div)[^>]*>/gi, '\n').replace(/<[^>]+>/g, '');
  const plain = page.replace(/&#x27;|&#39;|&rsquo;/g, "'").replace(/&quot;/g, '"').replace(/&nbsp;/g, ' ').replace(/&lt;/g, '<').replace(/&gt;/g, '>').replace(/&amp;/g, '&');
  const said = /(Unity (?:Companion|Package Distribution) License \("License"\)\s*v[\d.]+[\s\S]*?\(\d+[./]\d+[./]\d{4}\))/.exec(plain)?.[1];
  if (!said) throw new Error(`${from} does not hold the licence as it did: read it by hand`);
  return { from, version: /v([\d.]+)/.exec(said)[1], said };
}

async function read(names) {
  const made = madeWith(root), had = readTexts(root);
  mkdirSync(texts, { recursive: true });
  const wanted = parts(root, made).map((p) => ({ ...p, how: () => (made.packages[p.id] ? ofPackage(p.id, p.version) : made.launcher[p.name] ? ofLauncher(p.name, p.version) : ofPlayer(p.version)) }));
  for (const id of ['unity-companion-license', 'unity-package-distribution-license']) wanted.push({ text: id, version: had[id]?.version, how: () => ofUnity(id) });
  const due = wanted.filter((w) => (names.length ? names.includes(w.text) : had[w.text]?.version !== w.version || !had[w.text] || !existsSync(path.join(texts, `${w.text}.txt`))));
  const refused = [], wantedNames = new Set(wanted.map((w) => w.text));
  const keep = () => writeFileSync(path.join(root, 'tools', 'licences', 'read.json'), JSON.stringify(Object.fromEntries(Object.entries(had).filter(([k]) => wantedNames.has(k)).sort(([a], [b]) => (a < b ? -1 : 1))), null, 2) + '\n');
  await Promise.all(due.map(async (w) => {
    try {
      const { from, said, version = w.version } = await w.how();
      const clean = said.replace(/\uFEFF/g, '').replace(/\r\n?/g, '\n').split('\n').map((l) => l.replace(/\s+$/, '')).join('\n').replace(/\n{3,}/g, '\n\n').trim() + '\n';
      writeFileSync(path.join(texts, `${w.text}.txt`), clean);
      had[w.text] = { version, from };
      keep();
      console.log(`  read ${w.text} ${version}`);
    } catch (e) { refused.push(`${w.text}: ${e.message}`); }
  }));
  for (const r of refused) console.log(`  NOT read: ${r}`);
  console.log(`${due.length - refused.length} read, ${refused.length} not`);
  process.exit(refused.length ? 1 : 0);
}
