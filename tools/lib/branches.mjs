// The branches of the git flow (T137, D54, the user's ruling of 2026-12-03): the development line, the release line, the work branches' prefixes and the rule that names a task's branch, held in one place.
export const developBranch = 'develop';
export const mainBranch = 'main';
export const remote = 'origin';
export const developTip = `${remote}/${developBranch}`;
export const mainTip = `${remote}/${mainBranch}`;
export const prefixes = { feature: 'feature/', bugfix: 'bugfix/', hotfix: 'hotfix/', release: 'release/' };

export const retiredBranches = [['u1', 'sailing', 'test'].join('-'), ['integrate', 'core-waiting'].join('/')];
export const retiredPattern = new RegExp(retiredBranches.map((b) => b.replace(/[/-]/g, (c) => '\\' + c)).join('|'));

const foundBy = /\(found by [^)]*\)\s*$/i;
export const isFault = (task) => foundBy.test(task.name ?? '');
export const kindOf = (task) => (isFault(task) ? 'bugfix' : 'feature');

export function slugOf(name, words = 6) {
  const plain = String(name ?? '').replace(foundBy, '').replace(/\([^)]*\)\s*$/, '').toLowerCase()
    .replace(/[^a-z0-9]+/g, ' ').trim().split(/\s+/).filter(Boolean).slice(0, words).join('-');
  return plain || 'task';
}

export const branchFor = (task) => `${prefixes[kindOf(task)]}${task.id}-${slugOf(task.name)}`;
export const hotfixBranch = (slug) => `${prefixes.hotfix}${slugOf(slug)}`;
export const releaseBranch = (version) => `${prefixes.release}${version}`;
export const isWorkBranch = (name) => Object.values(prefixes).some((p) => String(name).replace(/^(?:remotes\/)?origin\//, '').startsWith(p));
