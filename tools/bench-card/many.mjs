// Runs a list of commands given as JSON on its input ([program, words] each), as many at once as the machine has cores, and prints what each said as JSON; the first that fails ends it. tools/bench-card/machine.mjs starts it, so that the shaders compile side by side.
import { execFile } from 'node:child_process';
import { readFileSync } from 'node:fs';
import { availableParallelism } from 'node:os';

const jobs = JSON.parse(readFileSync(0, 'utf8')), said = [];
let next = 0;

const one = ([cmd, args]) => new Promise((done, fail) => execFile(cmd, args, { maxBuffer: 64 << 20 }, (e, out, err) => (e ? fail(new Error(`${cmd} ${args.join(' ')} failed:\n${out}${err}`)) : done(out + err))));

async function worker() {
  while (next < jobs.length) {
    const i = next++;
    said[i] = await one(jobs[i]);
  }
}

try {
  await Promise.all(Array.from({ length: Math.max(1, availableParallelism()) }, worker));
  process.stdout.write(JSON.stringify(said));
} catch (e) {
  process.stderr.write(e.message, () => process.exit(1));
}
