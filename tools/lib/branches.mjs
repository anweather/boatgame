// The branches of the git flow (T137, T142, D54, the user's rulings of 2026-12-03; the prototype line, #1542): the development line, the release line, the work branches' prefixes and the rule that names a task's branch, held in one place.
export const developBranch = 'develop';
export const mainBranch = 'main';
export const remote = 'origin';
export const developTip = `${remote}/${developBranch}`;
export const mainTip = `${remote}/${mainBranch}`;
export const prefixes = { feature: 'feature/', bugfix: 'bugfix/', chore: 'chore/', hotfix: 'hotfix/', release: 'release/', look: 'look/' };
export const choreLabel = 'kind:chore';
export const experimentLabels = ['experiment', 'kind:experiment'];

export const retiredBranches = [['u1', 'sailing', 'test'].join('-'), ['integrate', 'core-waiting'].join('/')];
export const retiredPattern = new RegExp(retiredBranches.map((b) => b.replace(/[/-]/g, (c) => '\\' + c)).join('|'));

const foundBy = /\(found by [^)]*\)\s*$/i;
export const isFault = (task) => foundBy.test(task.name ?? '');
export const isChore = (task) => task.kind === 'chore' || (task.labels ?? []).includes(choreLabel);
export const isExperiment = (task) => task.kind === 'experiment' || (task.labels ?? []).some((l) => experimentLabels.includes(l)) || /^experiment\b/i.test(task.name ?? '');
export const kindOf = (task) => (isFault(task) ? 'bugfix' : isChore(task) ? 'chore' : 'feature');

export function slugOf(name, words = 6) {
  const plain = String(name ?? '').replace(foundBy, '').replace(/\([^)]*\)\s*$/, '').toLowerCase()
    .replace(/[^a-z0-9]+/g, ' ').trim().split(/\s+/).filter(Boolean).slice(0, words).join('-');
  return plain || 'task';
}

export const branchFor = (task) => `${prefixes[kindOf(task)]}${task.id}-${slugOf(task.name)}`;
export const lookBranch = (task) => `${prefixes.look}${task.number ?? task.id}-${slugOf(String(task.name ?? '').replace(/^experiment\s*:\s*/i, ''))}`;
export const isPrototypeLine = (name) => stripRemote(name).startsWith(prefixes.look);
export const hotfixBranch = (slug) => `${prefixes.hotfix}${slugOf(slug)}`;
export const releaseBranch = (version) => `${prefixes.release}${version}`;
const stripRemote = (name) => String(name ?? '').replace(/^(?:refs\/heads\/|refs\/remotes\/|remotes\/)?(?:origin\/)?/, '');
export const isWorkBranch = (name) => Object.values(prefixes).some((p) => stripRemote(name).startsWith(p));
export const branchKindOf = (name) => Object.entries(prefixes).find(([, p]) => stripRemote(name).startsWith(p))?.[0] ?? null;
