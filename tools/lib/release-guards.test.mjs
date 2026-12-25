// The release's checks (release-guards.mjs) on stand-in clones of a bare origin and stand-in build folders: a build of HEAD on a pushed main passes, as does one of a merge that changed no file; an old build, a wrong version, a wrong branch, an unpushed HEAD, a build made with uncommitted changes, an unstamped build and a taken tag are each refused; and release.mjs --dry-run stops on an old build before it packs anything.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { execFileSync, spawnSync } from 'node:child_process';
import { existsSync, mkdirSync, mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { readStamp, releaseGuards, stampName, stampOf, versionIn, writeStamp } from './release-guards.mjs';

const tools = path.join(path.dirname(fileURLToPath(import.meta.url)), '..');
const git = (cwd, ...args) => execFileSync('git', args, { cwd, encoding: 'utf8', stdio: ['ignore', 'pipe', 'pipe'] }).trim();

function standIn() {
  const dir = mkdtempSync(path.join(tmpdir(), 'release-guards-'));
  const origin = path.join(dir, 'origin.git');
  const clone = path.join(dir, 'clone');
  git(dir, 'init', '--quiet', '--bare', '--initial-branch=main', origin);
  git(dir, 'init', '--quiet', '--initial-branch=main', clone);
  git(clone, 'config', 'user.name', 'Release Test');
  git(clone, 'config', 'user.email', 'release-test@example.invalid');
  git(clone, 'config', 'commit.gpgsign', 'false');
  git(clone, 'config', 'tag.gpgsign', 'false');
  git(clone, 'config', 'core.hooksPath', path.join(clone, '.no-hooks'));
  git(clone, 'remote', 'add', 'origin', origin);
  const setVersion = (v) => {
    const file = path.join(clone, 'unity', 'Assets', 'Boat', 'Editor', 'WindowsBuild.cs');
    mkdirSync(path.dirname(file), { recursive: true });
    writeFileSync(file, `public static class WindowsBuild\n{\n    public const string Version = "${v}";\n}\n`);
  };
  const commit = (file, text, message) => {
    mkdirSync(path.dirname(path.join(clone, file)), { recursive: true });
    writeFileSync(path.join(clone, file), text);
    git(clone, 'add', '-A');
    git(clone, 'commit', '--quiet', '-m', message);
    return git(clone, 'rev-parse', 'HEAD');
  };
  setVersion('0.0.13');
  commit('README.md', 'boat\n', 'first');
  git(clone, 'push', '--quiet', 'origin', 'main');
  git(clone, 'push', '--quiet', 'origin', 'main:develop');
  git(clone, 'fetch', '--quiet', 'origin');
  const build = path.join(dir, 'Builds', 'Windows');
  mkdirSync(build, { recursive: true });
  writeFileSync(path.join(build, 'Boat.exe'), 'a stand-in game');
  const stampHere = (extra = {}) => writeStamp(build, { ...stampOf(clone), ...extra });
  const check = (o = {}) => releaseGuards({ repo: clone, build, channel: 'stable', version: '0.0.13', tag: 'v0.0.13-alpha', ...o });
  return { dir, origin, clone, build, setVersion, commit, stampHere, check, done: () => rmSync(dir, { recursive: true, force: true }) };
}

const refused = (r, pattern) => assert.ok(r.refusals.some((x) => pattern.test(x)), `a refusal like ${pattern} among: ${r.refusals.join(' | ') || 'none'}`);

test('a build stamped at a pushed main HEAD with the version released passes, online and as a dry run sees it', () => {
  const s = standIn();
  try {
    s.stampHere();
    assert.equal(readStamp(s.build).version, '0.0.13');
    assert.equal(readStamp(s.build).dirty, false);
    for (const online of [true, false]) {
      const r = s.check({ online });
      assert.deepEqual(r.refusals, [], `online ${online}`);
      assert.equal(r.branch, 'main');
      assert.equal(r.head, git(s.clone, 'rev-parse', 'HEAD'));
    }
  } finally { s.done(); }
});

test('a build of develop passes on main after a merge that changed no file, with a note that says so', () => {
  const s = standIn();
  try {
    git(s.clone, 'switch', '--quiet', '-c', 'develop', '--track', 'origin/develop');
    s.commit('notes.md', 'what is new\n', 'notes');
    git(s.clone, 'push', '--quiet', 'origin', 'develop');
    s.stampHere();
    git(s.clone, 'switch', '--quiet', 'main');
    git(s.clone, 'merge', '--quiet', '--no-ff', '-m', 'release', 'develop');
    git(s.clone, 'push', '--quiet', 'origin', 'main');
    const r = s.check();
    assert.deepEqual(r.refusals, []);
    assert.ok(r.notes.some((n) => /a merge that changed nothing/.test(n)));
  } finally { s.done(); }
});

test('notes and pictures that came after the build leave it fit to go out, a line of the game does not', () => {
  const s = standIn();
  try {
    s.stampHere();
    s.commit('docs/play/next-release.md', 'a picture out of this build\n', 'pictures');
    s.commit('unity/Assets/Boat/Scripts/Sea/CLAUDE.md', 'what the sea costs\n', 'a folder\'s notes');
    git(s.clone, 'push', '--quiet', 'origin', 'main');
    const r = s.check();
    assert.deepEqual(r.refusals, []);
    assert.ok(r.notes.some((n) => /nothing changed that a build is made from/.test(n)));
    s.commit('unity/Assets/Boat/Scripts/Sea/SeaGlow.cs', 'another sea\n', 'the sea');
    git(s.clone, 'push', '--quiet', 'origin', 'main');
    assert.match(s.check().refusals.join(), /the build is of .*, not HEAD/);
  } finally { s.done(); }
});

test('an old build is refused: the stamp names a commit before HEAD whose files differ', () => {
  const s = standIn();
  try {
    s.stampHere();
    const before = readStamp(s.build).commit;
    s.commit('unity/Assets/Boat/Scripts/Raft.cs', 'a raft, changed\n', 'a change after the build');
    git(s.clone, 'push', '--quiet', 'origin', 'main');
    const r = s.check();
    refused(r, new RegExp(`the build is of ${before.slice(0, 9)}, not HEAD .*node tools/make/build.mjs first`));
  } finally { s.done(); }
});

test('a wrong version is refused: the version bumped and committed but not built, or a build stamped with another', () => {
  const s = standIn();
  try {
    s.stampHere();
    s.setVersion('0.0.14');
    s.commit('README.md', 'boat 0.0.14\n', 'bump');
    git(s.clone, 'push', '--quiet', 'origin', 'main');
    assert.equal(versionIn(s.clone), '0.0.14');
    const bumped = s.check({ version: '0.0.14', tag: 'v0.0.14-alpha' });
    refused(bumped, /the build is of version 0\.0\.13, not 0\.0\.14 being released/);
    s.stampHere({ version: '0.0.12' });
    const other = s.check({ version: '0.0.14', tag: 'v0.0.14-alpha' });
    assert.equal(other.refusals.length, 1, other.refusals.join(' | '));
    refused(other, /the build is of version 0\.0\.12, not 0\.0\.14/);
  } finally { s.done(); }
});

test('a wrong branch is refused for the stable channel: develop, pushed and built, is not main; the nightly may ship it', () => {
  const s = standIn();
  try {
    git(s.clone, 'switch', '--quiet', '-c', 'develop', '--track', 'origin/develop');
    s.commit('README.md', 'boat on develop\n', 'work');
    git(s.clone, 'push', '--quiet', 'origin', 'develop');
    s.stampHere();
    const r = s.check();
    assert.equal(r.refusals.length, 1, r.refusals.join(' | '));
    refused(r, /a release is made from main only \(D54\), and this is develop: merge it into main/);
    const nightly = s.check({ channel: 'nightly', version: '0.0.14-nightly.20261216.1200', stampVersion: '0.0.13', tag: null });
    assert.deepEqual(nightly.refusals, []);
    git(s.clone, 'switch', '--quiet', '--detach');
    refused(s.check(), /is on no branch: git switch main/);
  } finally { s.done(); }
});

test('an unpushed HEAD is refused, and one behind origin, and a branch origin does not have', () => {
  const s = standIn();
  try {
    const pushed = git(s.clone, 'rev-parse', 'HEAD');
    s.commit('README.md', 'boat, not pushed\n', 'local only');
    s.stampHere();
    for (const online of [true, false]) refused(s.check({ online }), /HEAD [0-9a-f]{9} is not on origin\/main .*git push origin main/);
    git(s.clone, 'push', '--quiet', 'origin', 'main');
    git(s.clone, 'reset', '--quiet', '--hard', pushed);
    s.stampHere();
    refused(s.check(), /origin\/main is ahead of HEAD .*git pull/);
    git(s.clone, 'switch', '--quiet', '-c', 'release/0.0.13');
    s.stampHere();
    refused(s.check({ channel: 'nightly', tag: null }), /release\/0\.0\.13 is not on origin: git push origin release\/0\.0\.13/);
  } finally { s.done(); }
});

test('a build made with uncommitted changes, one with no stamp, no build, a dirty tree and a taken tag are each refused', () => {
  const s = standIn();
  try {
    writeFileSync(path.join(s.clone, 'README.md'), 'boat, half done\n');
    s.stampHere();
    assert.equal(readStamp(s.build).dirty, true);
    const dirty = s.check();
    refused(dirty, /made with uncommitted changes/);
    refused(dirty, /^uncommitted changes: commit and push/);
    git(s.clone, 'checkout', '--quiet', '--', 'README.md');
    rmSync(path.join(s.build, stampName));
    refused(s.check(), new RegExp(`has no ${stampName.replace('.', '\\.')}, so nothing says which commit`));
    rmSync(path.join(s.build, 'Boat.exe'));
    refused(s.check(), /no build at .*node tools\/make\/build\.mjs first/);
    writeFileSync(path.join(s.build, 'Boat.exe'), 'a stand-in game');
    s.stampHere();
    git(s.clone, 'tag', 'v0.0.13-alpha');
    git(s.clone, 'push', '--quiet', 'origin', 'v0.0.13-alpha');
    git(s.clone, 'tag', '-d', 'v0.0.13-alpha');
    refused(s.check(), /v0\.0\.13-alpha is already made on origin: a release is never made again/);
    refused(s.check({ online: false }), /v0\.0\.13-alpha is already made here/);
  } finally { s.done(); }
});

test('release.mjs --dry-run stops on a build whose stamp names another commit, and packs, tags and uploads nothing', () => {
  const dir = mkdtempSync(path.join(tmpdir(), 'release-dry-'));
  try {
    const build = path.join(dir, 'Windows');
    mkdirSync(build, { recursive: true });
    writeFileSync(path.join(build, 'Boat.exe'), 'a stand-in game');
    const version = versionIn(path.join(tools, '..'));
    writeStamp(build, { commit: '0'.repeat(40), development: true, direct3d12: true, version, dirty: false, made: new Date(0).toISOString() });
    const run = spawnSync(process.execPath, [path.join(tools, 'make', 'release.mjs'), 'alpha', '--dry-run', '--build', build, '--version', version], { encoding: 'utf8' });
    assert.equal(run.status, 1, run.stdout + run.stderr);
    assert.match(run.stdout, /this release would be refused/);
    assert.match(run.stdout, /the build is a development build/);
    assert.match(run.stdout, /the build is for Direct3D 12 alone/);
    assert.match(run.stdout, /the build is of 000000000, not HEAD [0-9a-f]{9}: node tools\/make\/build\.mjs first/);
    assert.doesNotMatch(run.stdout, /the checks pass|would tag/);
    assert.deepEqual(readStamp(build).commit, '0'.repeat(40), 'the build folder is left as it was');
  } finally { rmSync(dir, { recursive: true, force: true }); }
});
