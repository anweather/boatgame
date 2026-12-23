#!/usr/bin/env node
// The bench to listen on (brief 221): opens a page on this machine where one stands in any of the ten places at any hour and weather and hears them by the game's own C# rules and clips, both ears, each voice with its slider and a solo button, two versions of the sounds switched while they play, a slider's number written into EarLevels.cs by Keep; with "render" the places are written to files instead, for the listener and the user's page. The town's rules and clips come from feature/one-set-of-rules until they are in this tree. .NET 8, ffmpeg and Node, no Unity.
import { spawn, spawnSync } from 'node:child_process';
import { existsSync, mkdirSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const here = path.dirname(fileURLToPath(import.meta.url));
const root = path.resolve(here, '..', '..');
const brought = path.join(root, 'unity', 'Builds', 'sound', 'bench', 'town');
export const townFrom = 'feature/one-set-of-rules';
const rules = 'unity/Assets/Boat/Scripts/Sound/', clips = 'unity/Assets/Resources/TownSound/';
const usage = `node tools/sound/hear.mjs [place] [--port 8221]            the page (oar, anchor, beach, fire, wood, market, lane, roof, gale, storm, below, arch)
node tools/sound/hear.mjs render [folder] [--versions now,ears] [--places all] [--seconds 60] [--only Wind]   the places as WAVs and how loud each kind of sound is in them (default unity/Builds/sound/places)`;

function git(args) {
  const r = spawnSync('git', ['-C', root, ...args], { maxBuffer: 1 << 28 });
  if (r.status !== 0) throw new Error(r.stderr.toString().trim());
  return r.stdout;
}

export function townFolder() {
  if (existsSync(path.join(root, rules, 'TownHearing.cs'))) {
    rmSync(brought, { recursive: true, force: true });
    return path.join(root, clips);
  }
  if (existsSync(path.join(brought, 'TownHearing.cs'))) return brought;
  let ref = 'origin/' + townFrom;
  if (spawnSync('git', ['-C', root, 'rev-parse', '-q', '--verify', ref]).status !== 0) {
    try {
      git(['fetch', 'origin', townFrom]);
      ref = 'FETCH_HEAD';
    } catch {
      console.log('the town is silent: its rules are on ' + townFrom + ', which could not be fetched');
      return brought;
    }
  }
  const files = git(['ls-tree', '--name-only', ref, clips]).toString().split('\n').filter((f) => /\.(mp3|json)$/.test(f));
  mkdirSync(brought, { recursive: true });
  for (const f of [...files, rules + 'PlainJson.cs', rules + 'TownHearing.cs']) writeFileSync(path.join(brought, path.basename(f)), git(['show', `${ref}:${f}`]));
  return brought;
}

function build() {
  const r = spawnSync('dotnet', ['build', path.join(here, 'Bench'), '-c', 'Release', '-v', 'q', '-nologo', '-clp:ErrorsOnly'], { stdio: 'inherit' });
  if (r.error) throw new Error('the bench needs .NET 8: ' + r.error.message);
  if (r.status !== 0) throw new Error('the bench does not compile');
  return path.join(here, 'Bench', 'bin', 'Release', 'net8.0', 'soundbench.dll');
}

function opened(url) {
  const [command, ...args] = process.platform === 'win32' ? ['cmd', '/c', 'start', '', url] : process.platform === 'darwin' ? ['open', url] : ['xdg-open', url];
  spawn(command, args, { stdio: 'ignore', detached: true }).on('error', () => console.log('open ' + url)).unref();
}

const isMain = process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url);
if (isMain) {
  const args = process.argv.slice(2);
  const flag = (name, usual) => (args.includes(name) ? args[args.indexOf(name) + 1] : usual);
  if (args.some((a) => a === '-h' || a === '--help')) console.log(usage);
  else {
    const town = townFolder();
    const dll = build();
    if (args[0] === 'render') {
      const out = path.resolve(root, args[1] && !args[1].startsWith('--') ? args[1] : 'unity/Builds/sound/places');
      const only = flag('--only', null);
      const r = spawnSync('dotnet', [dll, 'render', root, town, out, flag('--versions', 'now,ears'), flag('--places', 'all'), flag('--seconds', '60'), ...(only ? [only] : [])], { stdio: 'inherit' });
      process.exitCode = r.status ?? 1;
      if (r.status === 0) console.log(`${readdirSync(out).filter((f) => f.endsWith('.wav')).length} files in ${out}`);
    } else {
      const port = flag('--port', '8221');
      const place = args[0] && !args[0].startsWith('--') ? '#' + args[0] : '';
      const server = spawn('dotnet', [dll, 'serve', root, town, port], { stdio: ['ignore', 'pipe', 'inherit'] });
      server.stdout.on('data', (d) => {
        process.stdout.write(d);
        if (d.toString().includes('the bench: ') && !args.includes('--no-open')) opened(`http://localhost:${port}/${place}`);
      });
      for (const s of ['SIGINT', 'SIGTERM']) process.on(s, () => server.kill());
      server.on('close', (code) => (process.exitCode = code ?? 0));
    }
  }
}
