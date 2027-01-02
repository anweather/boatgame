// Guard: no exception from our code. The build started as a player starts it (wrecked on the starting island) and aboard off the village, a minute each, its log read; and the Editor's console during each guard run before it in the same set (the runner clears the console before each guard and gathers what that guard's own run logged, so errors left by anything before the set, the Editor's tests for one, are not counted). The number is how many exceptions and errors of ours were logged; the Render Graph's own errors (B203) are counted aside.
import { existsSync, readFileSync, rmSync } from 'node:fs';
import path from 'node:path';
import { here, normalGame, oldGame, runGame } from '../../lib/machine.mjs';

const notOurs = /Starter Assets|RobotKit|Render Graph Execution error|ZBinningJob|ReflectionProbeManager|Failed to handle \/api\//;

export function exceptions(log) {
  const lines = log.split(/\r?\n/);
  const found = [];
  for (let i = 0; i < lines.length; i++) {
    const l = lines[i];
    if (!/\b\w*Exception\b[:]|^Exception:|\[Error\]|^Error |^Compute shader \(\w+\): .* is not set|Error creating pipeline state/.test(l)) continue;
    let end = i + 1;
    while (end < lines.length && end < i + 8 && lines[end].trim()) end++;
    const near = lines.slice(i, end).join('\n');
    if (notOurs.test(near)) continue;
    found.push(l.trim().slice(0, 200));
  }
  return found;
}

export const renderGraphErrors = (log) => (log.match(/Render Graph Execution error/g) ?? []).length;

export default {
  name: 'errors',
  what: 'no exception from our code in the build\'s log at the start and in the Editor over the guards',
  unit: 'errors',
  build: true,
  order: 99,
  async run(ctx) {
    if (!existsSync(here.game)) throw new Error('no build: node tools/make/build.mjs first');
    const lines = [];
    let count = 0;
    for (const [label, more, seconds] of [['started as a player starts it', [normalGame], 180], ['started aboard off the village', [oldGame, '-aboard'], 60]]) {
      const log = path.join(ctx.folder, `${label.split(' ').pop()}.log`);
      rmSync(log, { force: true });
      await runGame(['-screen-width', '1280', '-screen-height', '720', '-screen-fullscreen', '0', '-logFile', log, ...more], { timeoutSeconds: seconds });
      const text = existsSync(log) ? readFileSync(log, 'utf8') : '';
      const found = exceptions(text);
      count += found.length;
      lines.push(`the build ${label}: ${found.length} of ours${found.length ? ` (first: ${found[0]})` : ''}, ${renderGraphErrors(text)} of the Render Graph's`);
    }
    const editorErrors = ctx.shared?.editorErrors ?? [];
    count += editorErrors.length;
    lines.push(`the Editor's console over the guards before: ${editorErrors.length} of ours${editorErrors.length ? ` (first, in ${editorErrors[0].guard}: ${editorErrors[0].message.slice(0, 300)})` : ''}`);
    return { value: count, max: 0, lines };
  },
};
