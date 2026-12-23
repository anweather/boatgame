#!/usr/bin/env node
// The voyage by ear: twenty minutes of the game's own sound at fourteen places rendered with no Unity (core/SoundRender, soundrender voyage), as it plays today, with the chosen recipes (-sound-2 -sound-3) and with -ears; what is noticed first at each place beside what should be (tools/sound/voyage.py), what comes round again (tools/sound/repeats.py), and with page the short scenes and hear.json of docs/design/studies/the-voyage-by-ear. The town's clips are read from the branch that has them until they are here. ffmpeg, and Python with numpy.
import { spawnSync } from 'node:child_process';
import { existsSync, mkdirSync, readdirSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { python } from './sound.mjs';

const here = path.dirname(fileURLToPath(import.meta.url));
const root = path.resolve(here, '..', '..');
const study = path.join(root, 'docs', 'design', 'studies', 'the-voyage-by-ear');
const out = path.join(root, 'unity', 'Builds', 'sound', 'voyage');
const townBranch = 'origin/feature/town-sound', townFolder = 'unity/Assets/Resources/TownSound';
const usage = `node tools/sound/voyage.mjs [today] [chosen] [ears] [repeats] [stems] [only=place,place]   render and measure (all three when none is named)
node tools/sound/voyage.mjs page                                                           the page's scenes from what was rendered`;

const args = process.argv.slice(2);
if (args.includes('-h')) { console.log(usage); process.exit(0); }

function run(command, given, options = {}) {
  const r = spawnSync(command, given, { cwd: root, encoding: 'buffer', maxBuffer: 1 << 28, timeout: 600000, ...options });
  if (r.status !== 0) throw new Error(`${command} ${given.slice(0, 4).join(' ')}: ${r.error?.message ?? r.stderr?.toString().trim()}`);
  return r.stdout;
}

const py = python() ?? 'python3';

function wav(input, to) {
  run('ffmpeg', ['-v', 'error', '-y', '-i', typeof input === 'string' ? input : 'pipe:0', '-ar', '22050', '-ac', '1', '-c:a', 'pcm_s16le', '-bitexact', to], typeof input === 'string' ? {} : { input });
}

function banks() {
  const from = path.join(root, 'unity', 'Assets', 'Resources', 'SoundParts'), to = path.join(out, 'banks');
  mkdirSync(to, { recursive: true });
  for (const f of readdirSync(from).filter((f) => f.endsWith('.ogg'))) wav(path.join(from, f), path.join(to, f.replace('.ogg', '.wav')));
  return to;
}

function town() {
  const to = path.join(out, 'town'), inTree = path.join(root, townFolder);
  mkdirSync(to, { recursive: true });
  const names = existsSync(inTree) ? readdirSync(inTree).filter((f) => f.endsWith('.mp3')) : listed();
  for (const f of names) {
    const made = path.join(to, f.replace('.mp3', '.wav'));
    if (!existsSync(made)) wav(existsSync(inTree) ? path.join(inTree, f) : run('git', ['show', `${townBranch}:${townFolder}/${f}`]), made);
  }
  return names.length ? to : null;
}

function listed() {
  const r = spawnSync('git', ['ls-tree', '-r', '--name-only', townBranch, townFolder], { cwd: root, encoding: 'utf8' });
  if (r.status !== 0 || !r.stdout.trim()) {
    console.log(`no town clips: git fetch origin feature/town-sound:refs/remotes/${townBranch} brings them; the town is silent without`);
    return [];
  }
  return r.stdout.trim().split('\n').filter((f) => f.endsWith('.mp3')).map((f) => path.basename(f));
}

const ways = { today: [], chosen: ['-sound-2', '-sound-3'], ears: ['-ears'] };
const files = { today: 'now', chosen: 'before', ears: 'new' };

function render() {
  const wanted = Object.keys(ways).filter((w) => args.includes(w)), all = wanted.length ? wanted : Object.keys(ways);
  run('dotnet', ['build', 'core/SoundRender', '-c', 'Release', '-v', 'q', '-nologo'], { stdio: 'inherit' });
  const pieces = banks(), clips = town();
  for (const way of all) {
    const heard = way === 'today' || !clips ? [] : [`town=${path.join(study, 'town.tsv')}`, `clips=${clips}`];
    run('dotnet', ['core/SoundRender/bin/Release/net8.0/soundrender.dll', 'voyage', path.join(out, way), pieces, ...ways[way], ...heard, ...args.filter((a) => a === 'stems' || a.startsWith('only='))], { stdio: 'inherit' });
  }
  const folders = all.map((w) => path.join(out, w));
  run(py, [path.join(here, 'voyage.py'), ...folders, '--out', path.join(out, 'heard.json')], { stdio: 'inherit' });
  if (args.includes('repeats')) run(py, [path.join(here, 'repeats.py'), ...folders], { stdio: 'inherit' });
}

export const scenes = [
  { id: 'waking', from: 22, title: '1. Waking', stands: 'You lie on the sand of a small island at dawn, then get up and walk along the water.' },
  { id: 'crossing', from: 26, title: '2. The crossing', stands: 'You hold the steering oar, an hour out, in a breeze.' },
  { id: 'reef', from: 22, title: '3. A reef', stands: 'Still at the oar. There are rocks on the left.' },
  { id: 'wood', from: 14, title: '4. The hill', stands: 'You stand under trees on the hill at home. A gust is on its way.' },
  { id: 'home', from: 44, title: '5. Home', stands: 'You sit by the fire in the village at dusk.' },
  { id: 'hut', from: 24, title: '6. Rain', stands: 'You are inside a hut.' },
  { id: 'anchored', from: 4, title: '7. A still night', stands: 'You are on the raft at anchor.' },
  { id: 'gale', from: 88, title: '8. The storm', stands: 'You are on the open deck.' },
  { id: 'market', from: 36, title: '9. A great town', stands: 'You stand in the market, late in the morning.' },
  { id: 'arch', from: 10, title: '10. The Evening Door', stands: 'You sail in under a great arch of rock.' },
];

export const long = 40;

function cut(way, scene, to, filter) {
  run('ffmpeg', ['-v', 'error', '-y', '-ss', String(scene.from), '-t', String(long), '-i', path.join(out, way, `${scene.id}.wav`), '-af', `${filter}afade=t=in:d=0.5,afade=t=out:st=${long - 1.5}:d=1.5`, '-ar', '44100', '-c:a', 'libmp3lame', '-b:a', '96k', to]);
}

function loudness(file, from = 0, seconds = long) {
  const r = spawnSync('ffmpeg', ['-hide_banner', '-nostats', '-ss', String(from), '-t', String(seconds), '-i', file, '-af', 'ebur128', '-f', 'null', '-'], { encoding: 'utf8' });
  return Number(/Integrated loudness:\s+I:\s+(-?[\d.]+)/.exec(r.stderr)[1]);
}

function same(way, scene, to) {
  const by = -23 - loudness(path.join(out, way, `${scene.id}.wav`), scene.from);
  cut(way, scene, to, `volume=${by.toFixed(2)}dB,alimiter=limit=0.9:level=disabled,`);
}

const asked = [
  ['crossing', 'Is it one sea, or four noises? The raft first.'],
  ['anchored', 'Quiet water, a far shore. Does any wave come back?'],
  ['home', 'People, then fire, then sea. The song must not crackle.'],
  ['hut', 'Is it rain on a roof over you?'],
  ['wood', 'The gust comes through leaves, passes, and leaves it quiet.'],
  ['reef', 'When do you first know there are rocks?'],
  ['gale', 'Can you tell wind, sea and rain apart? Any breaking up?'],
  ['waking', 'Would you know, eyes shut, that this is a beach?'],
];

function page() {
  mkdirSync(study, { recursive: true });
  const list = asked.map(([id, listen]) => {
    const scene = scenes.find((s) => s.id === id);
    const made = Object.keys(ways).map((way) => {
      same(way, scene, path.join(study, `${id}-${files[way]}.mp3`));
      return `${id}-${files[way]}.mp3`;
    });
    return { id: `voyage-${id}`, title: scene.title.replace(/^\d+\. /, ''), stands: scene.stands, files: made, listen };
  });
  writeFileSync(path.join(study, 'hear.json'), JSON.stringify(list, null, 2) + '\n');
  for (const scene of scenes) for (const way of ['today', 'ears']) cut(way, scene, path.join(study, 'voyage', `${scene.id}-${files[way]}.mp3`), 'alimiter=limit=0.95:level=disabled,');
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  if (args[0] === 'page') {
    mkdirSync(path.join(study, 'voyage'), { recursive: true });
    page();
  } else render();
}
