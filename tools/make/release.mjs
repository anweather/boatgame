#!/usr/bin/env node
// Packs the Windows build (node tools/make/build.mjs first) and publishes it as a GitHub release of this commit: the zip as before, and with Velopack (T87) the launcher beside the game, an installer, a full package, a delta against the release before it and the channel's feed. It refuses unless the build's stamp is of HEAD and the version released, the tree is clean, HEAD is on origin's copy of its branch, and for stable that branch is main (lib/release-guards.mjs); --dry-run says what it would tag and upload and touches nothing; --dry-run --feed packs a stand-in into a local feed. Releases are made on the PC.
import { execFileSync } from 'node:child_process';
import { cpSync, existsSync, mkdirSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { builtHere, here, root } from '../lib/machine.mjs';
import { releaseGuards, stampName, versionIn } from '../lib/release-guards.mjs';
import { notesFor } from '../lib/release-notes.mjs';
import * as updates from '../lib/updates.mjs';
import { filesIn, paintingsIn, shippedIn } from './island-files.mjs';
import { scan } from '../check/private.mjs';
import { goesOut, outgoing } from '../lib/release-files.mjs';
import { faultsIn, fileName as licencesFile } from './licences.mjs';
import { faultsIn as termsFaults } from './terms.mjs';
import { faultsIn as togetherFaults } from './code-together.mjs';
import { releaseLines, readRows as owedPrototypes } from '../work/prototypes.mjs';

const usage = `node tools/make/release.mjs [alpha] [--channel stable|nightly] [--dry-run [--feed <folder>]] [--build <folder>] [--version <v>]
  alpha                    tag v0.0.1-alpha, Boat-0.0.1-alpha-windows.zip, a pre-release (stable: the release a player's copy takes)
  --channel nightly        the nightly's build for players on the nightly channel: version <next>-nightly.<date>.<hhmm>,
                           its packages on the feed repository's one rolling release "nightly" (the last 5 kept)
  --dry-run                the release's checks, then what it would tag and upload; touches nothing (origin as last fetched)
  --dry-run --feed <dir>   a stand-in's rehearsal: pack into <dir> as the feed (a delta against the version before already
                           there), the launcher pointed at <dir>; no checks, publishes nothing
  --build <folder>         the game's folder (default ${builtHere ? path.relative(root, here.folder) : "this machine's, none here"}); it is copied, never changed
  --version <v>            the package's version (default WindowsBuild.Version, or the nightly's from it)
Before it publishes: the build's ${stampName} (written by build.mjs) names HEAD, or a commit since which nothing changed that a build is made from (madeFrom), and the
version released; its licences.txt names everything in it; nothing uncommitted; HEAD on origin's copy of its branch; for stable the branch is main (D54) and the tag new.
The feed repository is ${updates.feedRepo} (tools/lib/updates.mjs, feedRepo): players' copies read its releases.`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const stop = (why) => { console.log(why); process.exit(1); };
const flag = (name) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : undefined; };
const valued = new Set(['--list', '--channel', '--feed', '--build', '--version']);
const positional = args.filter((a, i) => !a.startsWith('--') && !valued.has(args[i - 1]));
const stage = positional[0] ?? '';
const dryRun = args.includes('--dry-run');
const channel = flag('--channel') ?? 'stable';
const build = path.resolve(flag('--build') ?? here.folder);
const git = (...a) => execFileSync('git', ['-C', root, ...a], { encoding: 'utf8' }).trim();
const gh = (...a) => execFileSync('gh', a, { cwd: root, encoding: 'utf8', maxBuffer: 1 << 26 }).trim();

if (!updates.channels.includes(channel)) stop(`no channel ${channel}: ${updates.channels.join(' or ')}`);
if (args.includes('--feed') && !dryRun) stop('--feed is for a dry run\'s rehearsal: --dry-run --feed <folder>');
const gameVersion = versionIn(root);
if (!gameVersion) stop('no version in WindowsBuild.cs');
const version = flag('--version') ?? (channel === 'nightly' ? updates.nightlyVersion(gameVersion) : gameVersion);
const name = version + (stage ? `-${stage}` : '');
const rehearsal = dryRun && args.includes('--feed');
const feedFolder = rehearsal ? path.resolve(flag('--feed') ?? stop('--dry-run --feed needs a folder')) : null;
let notesSaid = `Boat ${version}, ${channel === 'nightly' ? "a night's build that passed its checks. Not a release" : 'a rehearsal of the updates'}.\n`;
let notesRefused = null;
if (!rehearsal && channel === 'stable') {
  try { notesSaid = notesFor(root, version, flag('--list') ?? undefined); } catch (e) { notesRefused = e.message; }
}
if (!rehearsal) for (const l of releaseLines(owedPrototypes(root))) console.log(l);
if (!rehearsal) {
  const tag = channel === 'stable' ? `v${name}` : null;
  const checked = releaseGuards({ repo: root, build, channel, version, stampVersion: channel === 'nightly' ? gameVersion : version, tag, online: !dryRun });
  if (notesRefused) checked.refusals.push(notesRefused);
  for (const n of checked.notes) console.log(`  note: ${n}`);
  if (!filesIn(shippedIn(build, 'win32')).length) console.log('  note: the build has no island files, so a player\'s first start works everything out: node tools/make/island-files.mjs after the build');
  if (!filesIn(paintingsIn(shippedIn(build, 'win32'))).length) checked.refusals.push('the build has no paintings, so each wall holds the game up as it is first seen: node tools/make/island-files.mjs after the build');
  if (!existsSync(path.join(build, licencesFile))) checked.refusals.push(`the build has no ${licencesFile} naming others' work in it: node tools/make/licences.mjs`);
  else checked.refusals.push(...faultsIn(build));
  checked.refusals.push(...termsFaults(build));
  checked.refusals.push(...togetherFaults(build));
  if (existsSync(build)) checked.refusals.push(...scan(build).found.filter((f) => f.fails).map((f) => `${f.file} holds ${f.kind}, ${f.text}: node tools/check/private.mjs`));
  if (checked.refusals.length) {
    console.log(`${dryRun ? 'this release would be refused' : 'not released'}: ${checked.refusals.length} thing${checked.refusals.length === 1 ? '' : 's'} to put right first`);
    for (const r of checked.refusals) console.log(`  - ${r}`);
    process.exit(1);
  }
  if (dryRun) {
    const ownFiles = channel === 'stable' ? `unity/Builds/Boat-${name}-windows.zip and ` : '';
    console.log(`dry run: the checks pass; nothing was packed, tagged or uploaded`);
    console.log(`  the build ${path.relative(root, build) || build} of ${checked.stamp.commit.slice(0, 9)}, version ${checked.stamp.version}`);
    if (channel === 'stable') console.log(`  would tag v${name} on ${checked.head.slice(0, 9)} (${checked.branch}), title "${(stage ? stage[0].toUpperCase() + stage.slice(1) + ' ' : '') + gameVersion}"${stage ? ', a pre-release' : ''}`);
    else console.log(`  would add ${version} to the rolling release "nightly" on ${updates.feedRepo} (no tag)`);
    console.log(`  would upload ${ownFiles}the ${channel} packages of ${version} (full, a delta against the release before, Setup.exe, Portable.zip) and releases.${channel}.json to ${updates.feedRepo}`);
    process.exit(0);
  }
}
if (process.platform !== 'win32') stop('releases are of the Windows build and are made on the PC');
if (!existsSync(path.join(build, 'Boat.exe'))) stop(`no build at ${build}: node tools/make/build.mjs first`);
if (channel === 'stable') console.log(`before the user approves this release: node tools/check/golden.mjs release-sheet <the last release's tag>, every golden view then beside now on one sheet (T159)`);

const work = path.join(root, '.cache', 'update', `release-${name}-${channel}`);
rmSync(work, { recursive: true, force: true });
const staged = path.join(work, 'game');
cpSync(build, staged, { recursive: true, filter: (from) => goesOut(path.relative(build, from)) });
if (!rehearsal) for (const f of termsFaults(staged)) stop(f);
updates.addLauncher(staged, dryRun ? feedFolder : `https://github.com/${updates.feedRepo}`);
const notes = path.join(work, 'release-notes.md');
writeFileSync(notes, notesSaid);

if (dryRun) {
  const packed = updates.pack({ dir: staged, version, channel, out: feedFolder, notes, installers: path.join(feedFolder, 'installers'), quiet: false });
  console.log(`dry run: ${version} on ${channel} into ${feedFolder}`);
  console.log(`  full ${packed.full.file} ${mb(packed.full.size)} MB`);
  console.log(packed.delta ? `  delta ${packed.delta.file} ${mb(packed.delta.size)} MB` : '  no delta (no version before it in the feed)');
  console.log(`  the game folder ${mb(updates.folderBytes(staged))} MB; nothing published`);
  process.exit(0);
}

const packDir = path.join(work, 'pack');
mkdirSync(packDir, { recursive: true });
const base = channel === 'stable' ? stableBase() : nightlyBase();
const packed = updates.pack({ dir: staged, version, channel, out: packDir, notes, quiet: false });
if (base && !packed.delta) stop(`no delta was made from ${base}: nothing published`);
const own = updates.made(packDir, channel, version);
const files = [own.full, own.delta].filter(Boolean).map((f) => path.join(packDir, f.file));
for (const f of readdirSync(packDir).filter((f) => /-(Setup\.exe|Portable\.zip)$/.test(f))) files.push(path.join(packDir, f));
const feedFile = path.join(packDir, `releases.${channel}.json`);

if (channel === 'nightly') {
  publishNightly();
  process.exit(0);
}

const zip = path.join(root, 'unity', 'Builds', `Boat-${name}-windows.zip`);
rmSync(zip, { force: true });
const zipped = path.join(work, 'zipped.json');
writeFileSync(zipped, JSON.stringify(outgoing(build)));
execFileSync(here.python, ['-c', `import json, os, sys, zipfile
with zipfile.ZipFile(sys.argv[2], 'w', zipfile.ZIP_DEFLATED, compresslevel=6) as z:
    for f in json.load(open(sys.argv[3], encoding='utf-8')):
        z.write(os.path.join(sys.argv[1], f), os.path.join('Boat', f))`, build, zip, zipped], { stdio: 'inherit' });
console.log(`unity/Builds/Boat-${name}-windows.zip ${Math.floor(statSync(zip).size / (1024 * 1024))} MB`);
const title = (stage ? stage[0].toUpperCase() + stage.slice(1) + ' ' : '') + gameVersion;
const prerelease = stage ? ['--prerelease'] : [];
const codeRepo = gh('repo', 'view', '--json', 'nameWithOwner', '-q', '.nameWithOwner');
if (updates.feedRepo === codeRepo) {
  gh('release', 'create', `v${name}`, zip, ...files, '--title', title, '--notes-file', notes, '--target', git('rev-parse', 'HEAD'), ...prerelease);
} else {
  gh('release', 'create', `v${name}`, zip, '--title', title, '--notes-file', notes, '--target', git('rev-parse', 'HEAD'), ...prerelease);
  gh('release', 'create', `v${name}`, ...files, '-R', updates.feedRepo, '--title', title, '--notes-file', notes, ...prerelease);
}
gh('release', 'upload', `v${name}`, feedFile, '-R', updates.feedRepo, '--clobber');
console.log(`published v${name}: the zip, and for ${channel} ${files.map((f) => path.basename(f)).join(', ')} and releases.${channel}.json on ${updates.feedRepo}`);

function mb(bytes) { return (bytes / (1024 * 1024)).toFixed(2); }

function olderThan(a, b) {
  const pa = a.split(/[.-]/).slice(0, 3).map(Number);
  const pb = b.split(/[.-]/).slice(0, 3).map(Number);
  for (let i = 0; i < 3; i++) if (pa[i] !== pb[i]) return pa[i] < pb[i];
  return false;
}

function fetchBase(tag, entryVersion) {
  const listed = JSON.parse(gh('release', 'download', tag, '-R', updates.feedRepo, '-p', `releases.${channel}.json`, '-O', '-').replace(/^﻿/, ''));
  const full = listed.Assets.filter((a) => a.Type === 'Full' && (!entryVersion || a.Version === entryVersion)).at(-1);
  if (!full) stop(`${tag}'s releases.${channel}.json lists no full package`);
  gh('release', 'download', tag, '-R', updates.feedRepo, '-p', full.FileName, '-D', packDir);
  return listed;
}

function stableBase() {
  const tags = gh('api', `repos/${updates.feedRepo}/releases`, '--paginate', '--jq',
    `.[] | select(.draft | not) | select(any(.assets[]; .name == "releases.${channel}.json")) | .tag_name`).split('\n').filter(Boolean);
  const before = tags.map((t) => ({ t, v: /^v(\d+\.\d+\.\d+)/.exec(t)?.[1] })).filter((x) => x.v && olderThan(x.v, version))
    .sort((a, b) => (olderThan(a.v, b.v) ? 1 : -1))[0];
  if (!before) { console.log(`no published release before ${version} has releases.${channel}.json: a full package only`); return null; }
  const listed = fetchBase(before.t, before.v);
  writeFileSync(path.join(packDir, `releases.${channel}.json`), JSON.stringify({ Assets: listed.Assets.filter((a) => a.Type === 'Full' && a.Version === before.v) }));
  return before.t;
}

function nightlyBase() {
  let exists = true;
  try { gh('release', 'view', 'nightly', '-R', updates.feedRepo); } catch { exists = false; }
  if (!exists) {
    gh('release', 'create', 'nightly', '-R', updates.feedRepo, '--prerelease', '--title', 'Nightly', '--notes', 'Each night\'s build that passed its checks, for players on the nightly channel. Not a release.');
    return null;
  }
  let listed;
  try { listed = fetchBase('nightly'); } catch { return null; }
  writeFileSync(path.join(packDir, `releases.${channel}.json`), JSON.stringify(listed));
  return 'nightly';
}

function publishNightly() {
  const feed = updates.feedOf(packDir, channel);
  const versions = [...new Set(feed.Assets.map((a) => a.Version))];
  const keep = new Set(versions.slice(-5));
  feed.Assets = feed.Assets.filter((a) => keep.has(a.Version));
  writeFileSync(feedFile, JSON.stringify(feed));
  gh('release', 'upload', 'nightly', ...files, '-R', updates.feedRepo, '--clobber');
  gh('release', 'upload', 'nightly', feedFile, '-R', updates.feedRepo, '--clobber');
  const listedNames = new Set([...feed.Assets.map((a) => a.FileName), `releases.${channel}.json`, ...files.map((f) => path.basename(f))]);
  const held = gh('release', 'view', 'nightly', '-R', updates.feedRepo, '--json', 'assets', '-q', '.assets[].name').split('\n').filter(Boolean);
  for (const asset of held.filter((n) => !listedNames.has(n))) gh('release', 'delete-asset', 'nightly', asset, '-R', updates.feedRepo, '--yes');
  console.log(`published ${version} on the nightly channel: ${files.map((f) => path.basename(f)).join(', ')}; the feed keeps ${[...keep].join(', ')}`);
}
