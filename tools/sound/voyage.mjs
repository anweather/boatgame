#!/usr/bin/env node
// The voyage by ear: twenty minutes of the game's own sound at fourteen places rendered with no Unity (core/SoundRender, soundrender voyage), as it plays today, with the chosen recipes (-sound-2 -sound-3) and with -ears; what is noticed first at each place beside what should be (tools/sound/voyage.py), what comes round again (tools/sound/repeats.py), and with page the short scenes and hear.json of docs/design/studies/the-voyage-by-ear. The town's clips are read from the branch that has them until they are here. ffmpeg, and Python with numpy.
import { spawn, spawnSync } from 'node:child_process';
import { cpSync, existsSync, mkdirSync, readdirSync, statSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { python } from './sound.mjs';

const here = path.dirname(fileURLToPath(import.meta.url));
const root = path.resolve(here, '..', '..');
const study = path.join(root, 'docs', 'design', 'studies', 'all-by-ear'), before = path.join(root, 'docs', 'design', 'studies', 'the-voyage-by-ear');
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

async function banks() {
  const from = path.join(root, 'unity', 'Assets', 'Resources'), to = path.join(out, 'banks'), due = [];
  for (const [folder, into] of [['SoundParts', ''], ['SoundParts/Sea', 'sea'], ['SoundParts/Places', 'places'], ['LivingSound', 'living'], ['TownSound', 'town']]) {
    mkdirSync(path.join(to, into), { recursive: true });
    for (const f of readdirSync(path.join(from, folder))) {
      const bank = path.join(from, folder, f), made = path.join(to, into, f.replace(/\.(ogg|mp3)$/, '.wav'));
      if (f.endsWith('.txt')) cpSync(bank, made);
      else if (/\.(ogg|mp3)$/.test(f) && !(existsSync(made) && statSync(made).mtimeMs > statSync(bank).mtimeMs)) due.push([bank, made]);
    }
  }
  const cut = async () => {
    for (let next = due.pop(); next; next = due.pop())
      await new Promise((good, bad) => spawn('ffmpeg', ['-v', 'error', '-y', '-i', next[0], '-ar', '22050', '-ac', '1', '-c:a', 'pcm_s16le', next[1]], { stdio: 'inherit' }).on('close', (code) => (code === 0 ? good() : bad(new Error('ffmpeg: ' + next[0])))).on('error', bad));
  };
  await Promise.all([cut(), cut(), cut(), cut()]);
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

async function render() {
  const wanted = Object.keys(ways).filter((w) => args.includes(w)), all = wanted.length ? wanted : Object.keys(ways);
  run('dotnet', ['build', 'core/SoundRender', '-c', 'Release', '-v', 'q', '-nologo'], { stdio: 'inherit' });
  const pieces = await banks(), clips = town();
  for (const way of all) {
    const heard = way === 'today' || !clips ? [] : [`town=${path.join(before, 'town.tsv')}`, `clips=${clips}`];
    run('dotnet', ['core/SoundRender/bin/Release/net8.0/soundrender.dll', 'voyage', path.join(out, way), pieces, ...ways[way], ...heard, ...args.filter((a) => a === 'stems' || a.startsWith('only='))], { stdio: 'inherit' });
  }
  const folders = all.map((w) => path.join(out, w));
  run(py, [path.join(here, 'voyage.py'), ...folders, '--first', path.join(study, 'first-heard.json'), '--out', path.join(out, 'heard.json')], { stdio: 'inherit' });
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
  { id: 'lane', from: 2, title: '11. The town at night', stands: 'You walk a narrow lane, nearly midnight.' },
  { id: 'walk', from: 14, title: '12. Up from the beach', stands: 'You walk from the beach through home and up the hill.' },
  { id: 'below', from: 10, title: '13. Below deck', stands: 'You lie in the ship at night, under way.' },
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
  ['crossing', 'Which side do the waves strike? Is it a raft of logs?'],
  ['home', 'Who is near you, and what are they doing? Is it evening?'],
  ['hut', 'Is it rain on a roof over you?'],
  ['walk', 'Do you hear where you are walking, and when you pass the fire?'],
  ['anchored', 'Quiet water, a far shore. Is it a night one could sleep in?'],
  ['wood', 'Does the gust come through the leaves and pass?'],
  ['market', 'Is it a crowd, or a recording of one?'],
  ['gale', 'Can you tell wind, sea and rain apart? Does anything break up?'],
  ['waking', 'Would you know, eyes shut, that this is a beach?'],
  ['lane', 'Is it a narrow lane, and is anybody awake?'],
];

function page() {
  mkdirSync(study, { recursive: true });
  const list = asked.map(([id, listen]) => {
    const scene = scenes.find((s) => s.id === id), made = [];
    for (const way of ['today', 'ears']) {
      made.push(`voyage-${id}-${files[way]}.mp3`);
      same(way, scene, path.join(study, made.at(-1)));
    }
    return { id: `voyage-${id}`, title: scene.title.replace(/^\d+\. /, ''), stands: scene.stands, files: made, listen };
  });
  const voices = ['hummed', 'spoken', 'joined'].filter((v) => existsSync(path.join(study, `who-is-talking-${v}.mp3`)));
  if (voices.length) list.push({ id: 'voyage-who-is-talking', title: 'Who is talking', stands: 'Somebody speaks to you. Three ways to do it.', files: voices.map((v) => `who-is-talking-${v}.mp3`), listen: 'Which of the three is a person?' });
  writeFileSync(path.join(study, 'hear.json'), JSON.stringify(list, null, 2) + '\n');
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  if (args[0] === 'page') {
    page();
  } else await render();
}
