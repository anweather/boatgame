// The retired branches not named again (T137, D54): the old development lines are named only in the history (docs/work/RULINGS.md and the studies, docs/design/studies/); anywhere else in the tools, the skills, the docs or the code is an error, a new line or an old one.
import { retiredPattern } from '../../lib/branches.mjs';

export const history = ['docs/work/RULINGS.md', 'docs/design/studies/'];
export const isHistory = (path) => history.some((h) => (h.endsWith('/') ? path.startsWith(h) : path === h));

export function retiredFindings(files) {
  const errors = [];
  let inHistory = 0;
  for (const [path, text] of files) {
    const rows = text.split('\n');
    for (let l = 0; l < rows.length; l++) {
      const m = retiredPattern.exec(rows[l]);
      if (!m) continue;
      if (isHistory(path)) { inHistory++; continue; }
      errors.push(`${path}:${l + 1}: branch: ${m[0]} is retired; name develop (tools/lib/branches.mjs, D54): ${rows[l].trim().slice(0, 90)}`);
    }
  }
  return { errors, inHistory };
}
