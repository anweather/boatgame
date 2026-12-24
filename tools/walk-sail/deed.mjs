// Hands one deed to a page kept open by strangers.mjs and waits until it is done. Usage: node tools/walk-sail/deed.mjs <folder> '<deed as JSON>'
import { existsSync, readFileSync, renameSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';

const [folder, deed] = process.argv.slice(2), file = join(folder, 'done.json'), told = () => {
  try {
    return JSON.parse(readFileSync(file, 'utf8'));
  } catch {
    return { n: -1 };
  }
}, was = told().n, until = Date.now() + 100e3;
JSON.parse(deed);
writeFileSync(join(folder, 'do.new'), deed);
renameSync(join(folder, 'do.new'), join(folder, 'do.json'));
while (told().n <= was && Date.now() < until) await new Promise((r) => setTimeout(r, 60));
const { n, trouble } = told();
console.log(existsSync(join(folder, 'do.json')) ? 'nobody answers' : trouble ? `that could not be done: ${trouble}` : `done (${n}); look at ${join(folder, 'see.png')}`);
