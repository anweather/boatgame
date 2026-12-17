#!/usr/bin/env node
// Adds, shows or removes the nightly run's task in Windows Task Scheduler (T42): every night at 03:00 (or --at), while the user is logged on (the Editor and the game need the desktop), it starts the nightly clone's own tools/make/nightly.mjs through a small nightly.cmd in the nightly folder that carries this shell's PATH (node, git, unity, ffmpeg, python), its output appended to scheduler.log there. install makes the clone first if there is none.
import { execFileSync } from 'node:child_process';
import { mkdirSync, writeFileSync } from 'node:fs';
import { homedir } from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { developBranch } from '../lib/branches.mjs';

const usage = `node tools/make/nightly-install.mjs install [--at 03:00] [--home <folder>] | show | remove | run`;
const args = process.argv.slice(2);
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : d; };
export const taskName = 'Boatgame nightly';
const home = path.resolve(flag('--home', path.join(homedir(), 'Nightly')));
const here = path.join(path.dirname(fileURLToPath(import.meta.url)), '..', '..');

export function cmdFile({ node, script, home: h, pathEnv, branch = developBranch }) {
  const win = path.win32, log = `>> "${win.join(h, 'scheduler.log')}" 2>&1`;
  return ['@echo off', `set "PATH=${pathEnv}"`, `cd /d "${win.dirname(win.dirname(win.dirname(script)))}"`, `echo %DATE% %TIME% started by the scheduler >> "${win.join(h, 'scheduler.log')}"`,
    `git fetch --quiet origin ${branch} ${log}`, `git checkout --quiet --force -B ${branch} origin/${branch} ${log}`,
    `"${node}" "${script}" --home "${h}" ${log}`, ''].join('\r\n');
}

const schtasks = (a) => execFileSync('schtasks', a, { encoding: 'utf8' });

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const what = args[0];
  if (process.platform !== 'win32') { console.log('the nightly runs on the PC'); process.exit(1); }
  if (what === 'install') {
    const at = flag('--at', '03:00');
    mkdirSync(home, { recursive: true });
    execFileSync(process.execPath, [path.join(here, 'tools', 'make', 'nightly.mjs'), '--prepare', '--home', home], { stdio: 'inherit' });
    const script = path.join(home, 'boatgame', 'tools', 'make', 'nightly.mjs');
    const cmd = path.join(home, 'nightly.cmd');
    writeFileSync(cmd, cmdFile({ node: process.execPath, script, home, pathEnv: process.env.PATH }));
    console.log(schtasks(['/Create', '/F', '/TN', taskName, '/SC', 'DAILY', '/ST', at, '/TR', `"${cmd}"`]).trim());
    console.log(`the nightly runs at ${at} every night: ${cmd}`);
  } else if (what === 'show') {
    console.log(schtasks(['/Query', '/TN', taskName, '/V', '/FO', 'LIST']));
  } else if (what === 'remove') {
    console.log(schtasks(['/Delete', '/F', '/TN', taskName]).trim());
  } else if (what === 'run') {
    console.log(schtasks(['/Run', '/TN', taskName]).trim());
  } else { console.log(usage); process.exit(what === '--help' || what === '-h' ? 0 : 1); }
}
