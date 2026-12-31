// Says whether the environment web-game-live asks its owner before anything goes live. GitHub makes an environment that is missing by itself, with nobody to ask, and the job would go straight through: so the job that goes live is begun only when this has seen a reviewer there. What cannot be seen counts as not guarded. Usage in the workflow: node tools/web-game/pipeline/guarded.mjs (GITHUB_REPOSITORY and GITHUB_TOKEN with `actions: read`)
import { appendFileSync } from 'node:fs';
import { isMain } from './lib.mjs';

export const Named = 'web-game-live';
export const isGuarded = (environment) => (environment?.protection_rules ?? []).some((r) => r.type === 'required_reviewers' && r.reviewers?.length > 0);

if (isMain(import.meta.url)) {
  const { GITHUB_API_URL = 'https://api.github.com', GITHUB_REPOSITORY, GITHUB_TOKEN, GITHUB_OUTPUT, GITHUB_STEP_SUMMARY } = process.env;
  const answer = await fetch(`${GITHUB_API_URL}/repos/${GITHUB_REPOSITORY}/environments/${Named}`, { headers: { accept: 'application/vnd.github+json', authorization: `Bearer ${GITHUB_TOKEN}` } }), is = answer.ok && isGuarded(await answer.json());
  const says = is ? `${Named} asks its owner first.` : `Nothing can go live yet: the environment ${Named} has nobody who is asked (${answer.status}). Settings, Environments, New environment, name it ${Named}, tick Required reviewers, put yourself there, save. Then run this again.`;
  console.log(says);
  if (GITHUB_OUTPUT) appendFileSync(GITHUB_OUTPUT, `guarded=${is}\n`);
  if (GITHUB_STEP_SUMMARY) appendFileSync(GITHUB_STEP_SUMMARY, `${says}\n`);
}
