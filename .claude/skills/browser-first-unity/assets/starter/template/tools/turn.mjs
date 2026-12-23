// Turns every rule to JavaScript into page/made/rules.js, or says by file and line what cannot cross. Usage: node tools/turn.mjs
import { spawnSync } from 'node:child_process';
import { join } from 'node:path';
import { pathToFileURL } from 'node:url';
import { dotnet, kinder, madeAt, root, turnerAsks } from './lib.mjs';

export function turned(to = join(madeAt, 'rules.js'), ...more) {
  const said = spawnSync(dotnet(), turnerAsks(to, ...more), { encoding: 'utf8', cwd: root, maxBuffer: 1e8 });
  const told = said.stdout.startsWith('{') ? JSON.parse(said.stdout) : { fine: false, refused: [said.stderr || said.stdout] };
  return { ...told, refused: told.refused.map(kinder) };
}

if (import.meta.url === pathToFileURL(process.argv[1]).href) {
  const { fine, refused, methods, ms } = turned();
  console.log(fine ? `turned ${methods} methods in ${ms} ms: page/made/rules.js` : `not turned:\n  ${refused.join('\n  ')}`);
  process.exitCode = fine ? 0 : 1;
}
