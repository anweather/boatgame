// Writes on the page of a run that goes live how one goes back from it, with the link to press: the run of the version that is live now, whose job Live is run again and then asked for its tap. Called before the tag moves. What it cannot find it says, and it never stops a version from going live. Usage in the workflow: node tools/web-game/pipeline/back.mjs --commit <commit> (GITHUB_REPOSITORY, and GITHUB_TOKEN with `actions: read`)
import { appendFileSync } from 'node:fs';
import { at, labelsAt } from './images.mjs';
import { isMain, said } from './lib.mjs';

export const Again = 'Live, after the owner\'s tap', Days = 30;

export function runOf(runs, commit) {
  return runs.filter((r) => r.head_sha === commit && r.event !== 'pull_request' && r.conclusion !== 'failure').sort((a, b) => b.id - a.id)[0] ?? null;
}

export function saysHowBack({ now, before, run, all }) {
  if (!before) return `**${now.slice(0, 8)} goes live.** It is the first, so there is no version to go back to.\n`;
  if (before === now) return `**${now.slice(0, 8)} goes live again.** It was live already.\n`;
  const by = [`Commit \`${before}\` into the field of *Run workflow* on [the workflow's page](${all}), then *Review deployments*, tick, *Approve and deploy*.`];
  if (!run) return `**${now.slice(0, 8)} goes live. Back to ${before.slice(0, 8)}:** ${by[0]}\n`;
  return `**${now.slice(0, 8)} goes live. Back to ${before.slice(0, 8)}, from a phone too:**\n\n1. Open [the run of ${before.slice(0, 8)}](${run.html_url}).\n2. Press its job *${Again}*.\n3. *Re-run job* (the two arrows), and once more to be sure.\n4. *Review deployments*, tick, *Approve and deploy*.\n5. Within some three minutes the server has it.\n\nGitHub lets a run be run again for ${Days} days. After that: ${by[0]}\n`;
}

if (isMain(import.meta.url)) {
  const { GITHUB_API_URL = 'https://api.github.com', GITHUB_SERVER_URL = 'https://github.com', GITHUB_REPOSITORY, GITHUB_TOKEN, GITHUB_STEP_SUMMARY } = process.env, now = said('--commit');
  let text = '';
  try {
    const before = labelsAt(at('live', 'room'))?.['org.opencontainers.image.revision'] ?? null, answer = before && (await fetch(`${GITHUB_API_URL}/repos/${GITHUB_REPOSITORY}/actions/workflows/web-game.yml/runs?head_sha=${before}&per_page=50`, { headers: { authorization: `Bearer ${GITHUB_TOKEN}` } }));
    text = saysHowBack({ now, before, run: answer?.ok ? runOf((await answer.json()).workflow_runs, before) : null, all: `${GITHUB_SERVER_URL}/${GITHUB_REPOSITORY}/actions/workflows/web-game.yml` });
  } catch (e) {
    text = `How to go back could not be found out (${String(e.message).split('\n')[0]}): tools/web-game/pipeline/README.md says it.\n`;
  }
  console.log(text);
  if (GITHUB_STEP_SUMMARY) appendFileSync(GITHUB_STEP_SUMMARY, text);
}
