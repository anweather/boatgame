#!/usr/bin/env node
// The game's sounds as files, pictures and numbers with no Unity (T179): render writes each of the game's own sounds as a WAV (core/SoundRender; with -sound-2 the new recipes behind that switch, E1335), numbers measures a WAV (tools/sound/picture.py), and compare makes a sheet a sound (ours above, the real recordings below, on the same scales; a list naming a before folder puts the old sound above the new, and a round1 folder an earlier try between them), every number in one file and a page to listen to them side by side, from a list of which real recordings go with which of ours (docs/research/sound/first-look.json, E1335.json); ground proves each sound's set of real recordings and the fingerprint that holds them (T181, tools/sound/fingerprint.py), parts cuts the banks of the sounds made from recordings (tools/sound/parts.py), score measures a WAV's distance from its sound's real set, and blind writes a page of real and ours in pairs, each pair's order fixed by a seed and told on a tap. Python with numpy, scipy, matplotlib and soundfile: SOUND_PYTHON, or a venv named sound-venv beside the clone.
import { spawn, spawnSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, mkdtempSync, readFileSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { availableParallelism, freemem, tmpdir } from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const here = path.dirname(fileURLToPath(import.meta.url));
const root = path.resolve(here, '..', '..');
const usage = `node tools/sound/sound.mjs render [folder] [-sound-2] [-sound-3]   the game's sounds as WAVs (default unity/Builds/sound/T179/ours), the new recipes with -sound-2, the sounds made from recordings with -sound-3 (their banks from parts)
node tools/sound/sound.mjs song [folder]                 the old song's and the great storm's pieces (#1628, -song): WAVs of at most 6 MB (a longer one in two parts), MP3s (ffmpeg), the score, the storm's 22 minutes as a table and a picture (default docs/research/sound/song-and-storm)
node tools/sound/sound.mjs ground [list] [--out <dir>]   the real sets, the fingerprint and its proof (default docs/research/sound/T181.json, unity/Builds/sound/T181/ground)
node tools/sound/sound.mjs parts [list] [sound...]       the banks cut from the recordings (unity/Assets/Resources/SoundParts, Sound/RecordedPieces.cs)
node tools/sound/sound.mjs score <sound> <wav> [real left out...]   a WAV's distance from its real set
node tools/sound/sound.mjs scoreall <folder>              each rendered sound's distance from its real set, the recordings its parts came from left out (scores.json)
node tools/sound/sound.mjs blind <pairs.json> <out.html>   a blind A/B page
node tools/sound/sound.mjs listen <wav or folder...> [--ask "words"] [--as rain,surf]   what a machine hears in it (brief 221, docs/research/sound/ears.md): names, our words, its real recordings, what stands out
node tools/sound/sound.mjs critic <folder...> [--out <file without its ending>] [--title words]   the same for a whole set, one table, worst first
node tools/sound/sound.mjs prove                         the listener held to real recordings left out and to the known bad (docs/research/sound/listener.json), about 20 minutes once
node tools/sound/sound.mjs study <list.json> <folder>       the user's page: MP3s at one loudness (-23 LUFS) and hear.json from a list of {id, title, stands, listen, files: [{version, wav, from, seconds}]}
node tools/sound/sound.mjs numbers <wav>                 a WAV's numbers as JSON
node tools/sound/sound.mjs compare [list] [--refs <dir>] [--out <dir>]   a sheet a sound, numbers.json and listen.html`;

export function python() {
  const named = process.env.SOUND_PYTHON;
  if (named && existsSync(named)) return named;
  for (const p of [path.join(root, '..', 'sound-venv', 'Scripts', 'python.exe'), path.join(root, '..', 'sound-venv', 'bin', 'python')])
    if (existsSync(p)) return p;
  return null;
}

export const waitAtMost = 600000;

export function run(args, timeout = waitAtMost) {
  const py = python();
  if (!py) throw new Error('no Python for the sound tool: set SOUND_PYTHON or make a venv named sound-venv beside the clone');
  const r = spawnSync(py, ['-I', path.join(here, 'picture.py'), ...args], { encoding: 'utf8', maxBuffer: 1 << 26, timeout });
  if (r.error?.code === 'ETIMEDOUT') throw new Error(`the sound tool took over ${timeout / 1000} s on ${args.join(' ')}`);
  if (r.status !== 0) throw new Error((r.stderr || r.stdout || '').trim());
  return r.stdout;
}

export const numbers = (wav) => JSON.parse(run(['numbers', wav]));

export function runTool(script, args, timeout = waitAtMost) {
  const py = python();
  if (!py) throw new Error('no Python for the sound tool: set SOUND_PYTHON or make a venv named sound-venv beside the clone');
  const r = spawnSync(py, ['-I', path.join(here, script), ...args], { encoding: 'utf8', maxBuffer: 1 << 26, timeout, cwd: here });
  if (r.error?.code === 'ETIMEDOUT') throw new Error(`the sound tool took over ${timeout / 1000} s on ${script} ${args.join(' ')}`);
  if (r.status !== 0) throw new Error((r.stderr || r.stdout || '').trim());
  return r.stdout;
}

export const heardBy = ['numpy', 'scipy', 'matplotlib', 'soundfile', 'transformers', 'torchlibrosa', 'huggingface_hub'], torchFrom = 'https://download.pytorch.org/whl/cpu';

function earsReady() {
  if (!python()) {
    console.error('making a venv for the sound tools beside the clone, once');
    if (spawnSync(process.platform === 'win32' ? 'python' : 'python3', ['-m', 'venv', path.join(root, '..', 'sound-venv')], { stdio: 'inherit' }).status !== 0) throw new Error('no venv could be made: is Python 3.11 or later here?');
  }
  const py = python();
  if (spawnSync(py, ['-c', 'import torch, transformers, torchlibrosa, soundfile, scipy, matplotlib']).status === 0) return py;
  console.error('fetching what the listener runs on, once (about 1.5 GB)');
  for (const args of [['torch', '--index-url', torchFrom], heardBy])
    if (spawnSync(py, ['-m', 'pip', 'install', '-q', ...args], { stdio: ['ignore', 'inherit', 'inherit'] }).status !== 0) throw new Error(`pip could not fetch ${args[0]}`);
  return py;
}

function hear(args) {
  const py = earsReady();
  const quiet = { ...process.env, TRANSFORMERS_VERBOSITY: 'error', HF_HUB_DISABLE_PROGRESS_BARS: '1', TQDM_DISABLE: '1', PYTHONWARNINGS: 'ignore' };
  const listen = (a, env = {}) => new Promise((done) => spawn(py, [path.join(here, 'listen.py'), ...a], { stdio: 'inherit', env: { ...quiet, ...env } }).on('close', done));
  return listen(['fetch']).then(async (code) => {
    if (code) return code;
    const n = Math.max(1, Math.min(4, availableParallelism(), Math.floor(freemem() / 3e9)));
    if (args[0] === 'critic' && n > 1) {
      const rows = mkdtempSync(path.join(tmpdir(), 'heard-'));
      const failed = (await Promise.all(Array.from({ length: n }, (_, i) => listen([...args, '--shard', `${i}/${n}`, '--rows', rows], { OMP_NUM_THREADS: '1', EARS_THREADS: '1' })))).find((c) => c);
      const code = failed ?? (await listen([...args, '--rows', rows]));
      rmSync(rows, { recursive: true });
      return code;
    }
    if (args[0] === 'prove') {
      await Promise.all(Array.from({ length: n }, (_, i) => listen(['warm', String(i), String(n)], { OMP_NUM_THREADS: '1' })));
    }
    return listen(args);
  });
}

export const studyLufs = -23;

export function lufs(file, filters = '') {
  const r = spawnSync('ffmpeg', ['-hide_banner', '-nostats', ...(filters ? filters.split(' ') : []), '-i', file, '-af', 'ebur128', '-f', 'null', '-'], { encoding: 'utf8' });
  const said = [...(r.stderr ?? '').matchAll(/I:\s+(-?[\d.]+) LUFS/g)].pop();
  if (r.status !== 0 || !said) throw new Error(`ffmpeg could not measure ${file}`);
  return Number(said[1]);
}

function study(list, folder) {
  mkdirSync(folder, { recursive: true });
  const spec = JSON.parse(readFileSync(list, 'utf8'));
  const told = spec.map((s) => ({
    ...s,
    files: s.files.map((f) => {
      const wav = path.resolve(root, f.wav), cut = `-ss ${f.from ?? 0} -t ${f.seconds ?? 24}`, named = `${s.id}-${f.version}.mp3`, to = path.join(folder, named);
      const up = studyLufs - lufs(wav, cut);
      const r = spawnSync('ffmpeg', ['-v', 'error', '-y', ...cut.split(' '), '-i', wav, '-af', `volume=${up.toFixed(2)}dB,alimiter=limit=0.84:level=false,afade=t=in:d=0.3,afade=t=out:st=${(f.seconds ?? 24) - 0.6}:d=0.6`, '-ar', '44100', '-codec:a', 'libmp3lame', '-b:a', '96k', to], { stdio: ['ignore', 'inherit', 'inherit'] });
      if (r.status !== 0) throw new Error(`ffmpeg could not write ${named}`);
      console.log(`${named}: ${up.toFixed(1)} dB up, now ${lufs(to)} LUFS`);
      return { named, what: f.what ?? f.version };
    }),
  })).map(({ files, ...s }) => ({ ...s, files: files.map((f) => f.named), what: files.map((f) => f.what) }));
  writeFileSync(path.join(folder, 'hear.json'), JSON.stringify(told, null, 1) + '\n');
}

export const refsFolder = path.join(root, '..', 'sound-refs');
export const t181 = path.join(root, 'docs', 'research', 'sound', 'T181.json');
export const t181Out = path.join(root, 'unity', 'Builds', 'sound', 'T181');

export function seeded(seed) {
  let s = seed >>> 0 || 1;
  return () => {
    s ^= s << 13;
    s >>>= 0;
    s ^= s >>> 17;
    s ^= s << 5;
    s >>>= 0;
    return s / 4294967296;
  };
}

export function pairsInOrder(pairs, seed) {
  const unit = seeded(seed);
  return pairs.map((p) => ({ ...p, realFirst: unit() < 0.5 }));
}

export function blindPage(pairs, seed, from, copy = copyFileSync) {
  const ordered = pairsInOrder(pairs, seed);
  const rows = ordered.map((p, i) => {
    const [a, b] = (p.realFirst ? [p.real, p.ours] : [p.ours, p.real]).map((f, k) => {
      const named = path.join(from, 'blind', `${i + 1}-${'ab'[k]}${path.extname(f)}`);
      copy(f, named);
      return rel(from, named);
    });
    const answer = p.realFirst ? 'A is the real recording, B is ours' : 'A is ours, B is the real recording';
    return `<section><h2>${i + 1}. ${p.title}</h2><div class="row"><div><b>A</b><br><audio controls preload="none" src="${a}"></audio></div><div><b>B</b><br><audio controls preload="none" src="${b}"></audio></div></div>
<button onclick="this.nextElementSibling.hidden=false;this.hidden=true">Which is real?</button><p hidden>${answer}${p.note ? ' (' + p.note + ')' : ''}</p></section>`;
  });
  return `<!DOCTYPE html><html><head><meta charset="utf-8"><title>Real or ours: a blind listen (T181)</title>
<style>body{font-family:sans-serif;max-width:900px;margin:2em auto;background:#111;color:#ddd}section{border-top:1px solid #444;padding:1em 0}.row{display:flex;gap:3em}button{margin-top:.6em}</style></head>
<body><h1>Real or ours?</h1><p>Each pair is one real recording and one of the game's sounds, in an order fixed by the seed ${seed}. Listen to both, guess, then tap to see.</p>
${rows.join('\n')}</body></html>`;
}

function render(args) {
  const folder = args.find((a) => !a.startsWith('-'));
  const out = path.resolve(root, folder ?? 'unity/Builds/sound/T179/ours');
  const build = spawnSync('dotnet', ['build', path.join(root, 'core', 'SoundRender'), '-c', 'Release', '-v', 'q', '-nologo'], { stdio: 'inherit' });
  if (build.status !== 0) process.exit(1);
  const recorded = args.includes('-sound-3') ? ['-sound-3', path.join(t181Out, 'banks')] : [];
  const r = spawnSync('dotnet', [path.join(root, 'core', 'SoundRender', 'bin', 'Release', 'net8.0', 'soundrender.dll'), out, ...args.filter((a) => a === '-sound-2'), ...recorded], { stdio: 'inherit' });
  process.exit(r.status ?? 1);
}

const mostWav = 130;

function song(folder) {
  const out = path.resolve(root, folder ?? 'docs/research/sound/song-and-storm');
  const made = mkdtempSync(path.join(tmpdir(), 'song-'));
  const run = (command, args) => {
    const r = spawnSync(command, args, { stdio: ['ignore', 'inherit', 'inherit'] });
    if (r.status !== 0) throw new Error(`${command} ${args[0]} failed`);
  };
  mkdirSync(out, { recursive: true });
  run('dotnet', ['build', path.join(root, 'core', 'SoundRender'), '-c', 'Release', '-v', 'q', '-nologo']);
  run('dotnet', [path.join(root, 'core', 'SoundRender', 'bin', 'Release', 'net8.0', 'soundrender.dll'), made, '-song']);
  const quiet = ['-v', 'error', '-y'];
  for (const wav of readdirSync(made).filter((f) => f.endsWith('.wav'))) {
    const from = path.join(made, wav), to = path.join(out, wav.replace(/\.wav$/, ''));
    run('ffmpeg', [...quiet, '-i', from, '-codec:a', 'libmp3lame', '-b:a', '112k', to + '.mp3']);
    const seconds = (statSync(from).size - 44) / 44100;
    if (seconds <= mostWav) copyFileSync(from, to + '.wav');
    else {
      run('ffmpeg', [...quiet, '-i', from, '-t', String(seconds / 2), '-bitexact', to + '-part-1.wav']);
      run('ffmpeg', [...quiet, '-ss', String(seconds / 2), '-i', from, '-bitexact', to + '-part-2.wav']);
    }
  }
  for (const f of ['song.json', 'clips.tsv', 'storm-whole.tsv']) copyFileSync(path.join(made, f), path.join(out, f));
  rmSync(made, { recursive: true });
  console.log(runTool('song-pictures.py', [out]));
}

const refsOf = (refs, keys) => keys.flatMap((k) => (existsSync(path.join(refs, k + '.wav')) ? [path.join(refs, k + '.wav')] : readdirSync(refs).filter((f) => f.startsWith(k + '-') && f.endsWith('.wav')).map((f) => path.join(refs, f))));

const rel = (from, to) => path.relative(from, to).split(path.sep).join('/');

function compare(list, refs, out) {
  const spec = JSON.parse(readFileSync(list, 'utf8'));
  const ours = path.resolve(root, spec.ours);
  const before = spec.before ? path.resolve(root, spec.before) : null;
  const round1 = spec.round1 ? path.resolve(root, spec.round1) : null;
  mkdirSync(out, { recursive: true });
  const all = {};
  const rows = [];
  for (const s of spec.sounds) {
    const mine = path.join(ours, s.ours + '.wav');
    const reals = existsSync(refs) ? refsOf(refs, s.real ?? []) : [];
    const old = before && existsSync(path.join(before, (s.before ?? s.ours) + '.wav')) ? path.join(before, (s.before ?? s.ours) + '.wav') : null;
    const first = round1 && existsSync(path.join(round1, s.ours + '.wav')) ? path.join(round1, s.ours + '.wav') : null;
    all[s.ours] = { ...(old ? { before: numbers(old) } : {}), ...(first ? { round1: numbers(first) } : {}), ours: numbers(mine), real: Object.fromEntries(reals.map((r) => [path.basename(r), numbers(r)])) };
    const sheet = path.join(out, s.ours + '.png');
    const job = path.join(out, s.ours + '.json');
    const known = Object.fromEntries([[mine, all[s.ours].ours], ...(old ? [[old, all[s.ours].before]] : []), ...(first ? [[first, all[s.ours].round1]] : []), ...reals.map((r) => [r, all[s.ours].real[path.basename(r)]])]);
    writeFileSync(job, JSON.stringify({ out: sheet, ours: mine, reals, title: s.title ?? s.ours, lines: s.lines ?? [], seconds: s.seconds ?? spec.seconds ?? 12, known, ...(old ? { before: old } : {}), ...(first ? { round1: first } : {}) }));
    run(['sheet', job]);
    rows.push({ s, mine, old, first, reals, sheet });
    console.log(`${s.ours}: ${reals.length} real`);
  }
  writeFileSync(path.join(out, 'numbers.json'), JSON.stringify(all, null, 1));
  const player = (label, src, note = '') => `<div><b>${label}</b> ${note}<br><audio controls preload="none" src="${src}"></audio></div>`;
  const page = rows.map(({ s, mine, old, first, reals, sheet }) => `<section><h2>${s.title ?? s.ours}</h2><p>${(s.lines ?? []).join('<br>')}</p>
<div class="row">${old ? player('Before', rel(out, old)) : ''}${first ? player('Round 1', rel(out, first)) : ''}${player(old ? 'After' : 'ours', rel(out, mine))}${reals.map((r, i) => player(reals.length > 1 ? `Real ${i + 1}` : 'Real', 'file:///' + r.split(path.sep).join('/'), path.basename(r))).join('')}</div>
<a href="${rel(out, sheet)}"><img src="${rel(out, sheet)}" width="600"></a></section>`).join('\n');
  writeFileSync(path.join(out, 'listen.html'), `<!DOCTYPE html><html><head><meta charset="utf-8"><title>The game's sounds beside real ones</title>
<style>body{font-family:sans-serif;max-width:1000px;margin:2em auto;background:#111;color:#ddd}section{border-top:1px solid #444;padding:1em 0}.row{display:flex;gap:2em;flex-wrap:wrap}img{margin-top:.5em}</style></head>
<body><h1>${spec.heading ?? "The game's sounds beside real recordings"}</h1><p>${spec.intro ?? 'Ours first, then the real ones (kept outside the game and the repository). Click a picture for its sheet.'}</p>
${page}</body></html>`);
  console.log(`sheets, numbers.json and listen.html in ${out}`);
}

const isMain = process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url);
if (isMain) {
  const args = process.argv.slice(2);
  const flag = (name, fallback) => (args.includes(name) ? args[args.indexOf(name) + 1] : fallback);
  if (args[0] === 'render') render(args.slice(1));
  else if (args[0] === 'song') song(args[1]);
  else if (['listen', 'critic', 'prove'].includes(args[0])) process.exitCode = await hear(args);
  else if (args[0] === 'study' && args[2]) study(path.resolve(root, args[1]), path.resolve(root, args[2]));
  else if (args[0] === 'ground') {
    const list = path.resolve(root, args[1] && !args[1].startsWith('--') ? args[1] : t181);
    console.log(runTool('fingerprint.py', ['ground', list, root, path.resolve(root, flag('--out', path.join(t181Out, 'ground')))], 4 * waitAtMost));
  } else if (args[0] === 'parts') {
    const list = args[1] && args[1].endsWith('.json') ? path.resolve(root, args[1]) : t181;
    const only = args.slice(1).filter((a) => !a.endsWith('.json'));
    console.log(runTool('parts.py', [list, root, path.join(refsFolder, 'raw'), path.join(t181Out, 'banks'), ...only], 4 * waitAtMost));
  } else if (args[0] === 'score' && args[2]) {
    console.log(runTool('fingerprint.py', ['score', path.join(t181Out, 'ground', 'proof.json'), t181, root, args[1], path.resolve(args[2]), ...args.slice(3)]));
  } else if (args[0] === 'scoreall' && args[1]) {
    const folder = path.resolve(root, args[1]);
    const out = runTool('fingerprint.py', ['scoreall', path.join(t181Out, 'ground', 'proof.json'), t181, root, folder], 4 * waitAtMost);
    writeFileSync(path.join(folder, 'scores.json'), out);
    for (const [name, r] of Object.entries(JSON.parse(out))) console.log(`${name}: ${r.distance} (the real set's radius ${r.radius}, its source's own ${r.source}) tonal ${r.tonal_pct}% events ${r.events}/s worst ${r.worst.map((w) => w[0]).join(', ')}`);
  } else if (args[0] === 'blind' && args[2]) {
    const spec = JSON.parse(readFileSync(path.resolve(args[1]), 'utf8'));
    const out = path.resolve(args[2]);
    mkdirSync(path.join(path.dirname(out), 'blind'), { recursive: true });
    writeFileSync(out, blindPage(spec.pairs, spec.seed ?? 181, path.dirname(out)));
    console.log(`${spec.pairs.length} pairs in ${out}`);
  } else if (args[0] === 'numbers' && args[1]) console.log(JSON.stringify(numbers(path.resolve(args[1])), null, 1));
  else if (args[0] === 'compare') {
    const list = path.resolve(root, args[1] && !args[1].startsWith('--') ? args[1] : 'docs/research/sound/first-look.json');
    compare(list, path.resolve(flag('--refs', path.join(root, '..', 'sound-refs', 'wav'))), path.resolve(root, flag('--out', 'unity/Builds/sound/T179')));
  } else {
    console.log(usage);
    process.exit(args[0] === '--help' || args[0] === '-h' ? 0 : 1);
  }
}
