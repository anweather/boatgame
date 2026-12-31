// What a release must hold before it tags and uploads (found by review, 2026-12-16): a build stamped by build.mjs with the commit and version it was made from, matching HEAD and the version released; a clean tree; for the stable channel HEAD on main (D54); HEAD on origin's copy of its branch; and the tag not yet taken.
import { execFileSync } from 'node:child_process';
import { existsSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { mainBranch, remote } from './branches.mjs';

export const stampName = 'build-stamp.json';
export const releaseBranches = [mainBranch];
export const madeFrom = ['unity/Assets', ':(exclude)unity/Assets/*.md', 'unity/Packages', 'unity/ProjectSettings', 'docs/play/terms.txt', 'tools/make/licences', 'tools/make/licences.mjs', 'tools/make/terms.mjs'];

export const gitIn = (repo) => (...a) => execFileSync('git', ['-C', repo, ...a], { encoding: 'utf8', stdio: ['ignore', 'pipe', 'pipe'] }).trim();

const tryGit = (git, ...a) => { try { return git(...a); } catch { return null; } };
const short = (commit) => String(commit ?? '').slice(0, 9);

export function versionIn(repo) {
  const file = path.join(repo, 'unity', 'Assets', 'Boat', 'Editor', 'WindowsBuild.cs');
  if (!existsSync(file)) return null;
  return /Version = "([^"]*)"/.exec(readFileSync(file, 'utf8'))?.[1] ?? null;
}

export function stampOf(repo, version = versionIn(repo), when = new Date()) {
  const git = gitIn(repo);
  return { commit: git('rev-parse', 'HEAD'), version, dirty: git('status', '--porcelain') !== '', made: when.toISOString() };
}

export const clearStamp = (folder) => rmSync(path.join(folder, stampName), { force: true });

export const writeStamp = (folder, stamp) => writeFileSync(path.join(folder, stampName), JSON.stringify(stamp, null, 2) + '\n');

export function readStamp(folder) {
  try { return JSON.parse(readFileSync(path.join(folder, stampName), 'utf8')); } catch { return null; }
}

export function releaseGuards({ repo, build, channel, version, stampVersion = version, tag, exe = 'Boat.exe', online = true }) {
  const git = gitIn(repo);
  const refusals = [];
  const notes = [];
  const head = git('rev-parse', 'HEAD');
  const branch = tryGit(git, 'symbolic-ref', '--short', '-q', 'HEAD');

  if (git('status', '--porcelain')) refusals.push('uncommitted changes: commit and push them (or put them away), then node tools/make/build.mjs again');

  if (!branch) refusals.push(`HEAD ${short(head)} is on no branch: git switch ${mainBranch}`);
  else if (channel === 'stable' && !releaseBranches.includes(branch)) {
    refusals.push(`a release is made from ${mainBranch} only (D54), and this is ${branch}: merge it into ${mainBranch}, push ${mainBranch}, git switch ${mainBranch}, node tools/make/build.mjs, then release`);
  }

  if (branch) {
    const tracking = `${remote}/${branch}`;
    let fetched = true;
    if (online) {
      try { git('fetch', '--quiet', remote, `+refs/heads/${branch}:refs/remotes/${tracking}`); } catch (e) {
        fetched = false;
        const said = String(e.stderr || e.message).trim();
        refusals.push(/couldn't find remote ref/i.test(said)
          ? `${branch} is not on ${remote}: git push ${remote} ${branch}`
          : `could not fetch ${tracking} to see that it holds HEAD (${said.split('\n')[0]}): connect and try again`);
      }
    } else notes.push(`${tracking} as last fetched (a dry run fetches nothing: git fetch ${remote} to see it now)`);
    if (fetched) {
      const theirs = tryGit(git, 'rev-parse', '-q', '--verify', `refs/remotes/${tracking}^{commit}`);
      if (!theirs) refusals.push(`${branch} is not on ${remote}: git push ${remote} ${branch}`);
      else if (theirs !== head) {
        const behind = tryGit(git, 'merge-base', '--is-ancestor', head, theirs) !== null;
        refusals.push(behind
          ? `${tracking} is ahead of HEAD (${short(theirs)}, HEAD ${short(head)}): git pull, node tools/make/build.mjs, then release`
          : `HEAD ${short(head)} is not on ${tracking} (${short(theirs)}): git push ${remote} ${branch}`);
      }
    }
  }

  if (tag) {
    const local = tryGit(git, 'rev-parse', '-q', '--verify', `refs/tags/${tag}`);
    let theirs = null;
    if (online) {
      try { theirs = git('ls-remote', '--tags', remote, `refs/tags/${tag}`) || null; } catch { refusals.push(`could not ask ${remote} whether ${tag} is taken: connect and try again`); }
    }
    if (local || theirs) refusals.push(`${tag} is already made${theirs ? ` on ${remote}` : ' here'}: a release is never made again; bump WindowsBuild.Version (and bundleVersion) for the next`);
  }

  const stamp = readStamp(build);
  if (!existsSync(path.join(build, exe))) refusals.push(`no build at ${build}: node tools/make/build.mjs first`);
  else if (!stamp) refusals.push(`the build at ${build} has no ${stampName}, so nothing says which commit it is of (made before the release's checks, by the menu, or a build that failed): node tools/make/build.mjs first`);
  else {
    if (stamp.dirty) refusals.push(`the build of ${short(stamp.commit)} was made with uncommitted changes: commit, push, then node tools/make/build.mjs`);
    if (stamp.direct3d12) refusals.push('the build is for Direct3D 12 alone, and a machine without it would see nothing: node tools/make/build.mjs (without --direct3d12) first');
    if (stamp.played) refusals.push('the build is for the start files of a play build alone, and has looks nobody has judged always on: node tools/make/build.mjs (without --played) first');
    if (stamp.development) refusals.push('the build is a development build: node tools/make/build.mjs (without --development) first');
    if (stamp.commit !== head) {
      const same = tryGit(git, 'rev-parse', `${stamp.commit}^{tree}`) === git('rev-parse', 'HEAD^{tree}');
      if (same) notes.push(`the build is of ${short(stamp.commit)}, whose files are HEAD ${short(head)}'s to the byte (a merge that changed nothing)`);
      else if (tryGit(git, 'diff', '--name-only', stamp.commit, 'HEAD', '--', ...madeFrom) === '') notes.push(`the build is of ${short(stamp.commit)}; up to HEAD ${short(head)} nothing changed that a build is made from (notes, pictures, tools)`);
      else refusals.push(`the build is of ${short(stamp.commit)}, not HEAD ${short(head)}: node tools/make/build.mjs first`);
    }
    if (stamp.version !== stampVersion) refusals.push(`the build is of version ${stamp.version}, not ${stampVersion} being released: node tools/make/build.mjs first`);
  }

  return { head, branch, stamp, refusals, notes };
}
