// Runs the Door's program and says how many seconds each part took (#1660): `node core/Experiments/E1660Door/run.mjs <the program's own arguments>`; the program itself reads no clock, it only says what it has done.
import { spawn } from 'node:child_process';
import { dirname, join } from 'node:path';
import { createInterface } from 'node:readline';
import { fileURLToPath } from 'node:url';

const program = join(dirname(fileURLToPath(import.meta.url)), 'bin/Release/net8.0/e1660door.dll');
const run = spawn('dotnet', [program, ...process.argv.slice(2)], { stdio: ['ignore', 'pipe', 'pipe'] });
let last = process.hrtime.bigint();
const said = (line) => {
  const now = process.hrtime.bigint();
  console.log(`${(Number(now - last) / 1e9).toFixed(1).padStart(6)} s  ${line}`);
  last = now;
};
createInterface({ input: run.stdout }).on('line', said);
createInterface({ input: run.stderr }).on('line', said);
run.on('close', (code) => {
  process.exitCode = code ?? 1;
});
