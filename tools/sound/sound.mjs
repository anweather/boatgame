#!/usr/bin/env node
// The game's sounds as files, pictures and numbers with no Unity (T179): render writes each of the game's own sounds as a WAV (core/SoundRender; with -sound-2 the new recipes behind that switch, E1335), numbers measures a WAV (tools/sound/picture.py), and compare makes a sheet a sound (ours above, the real recordings below, on the same scales; a list naming a before folder puts the old sound above the new, and a round1 folder an earlier try between them), every number in one file and a page to listen to them side by side, from a list of which real recordings go with which of ours (docs/research/sound/first-look.json, E1335.json). Python with numpy, scipy, matplotlib and soundfile: SOUND_PYTHON, or a venv named sound-venv beside the clone.
import { spawnSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, readdirSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const here = path.dirname(fileURLToPath(import.meta.url));
const root = path.resolve(here, '..', '..');
const usage = `node tools/sound/sound.mjs render [folder] [-sound-2]   the game's sounds as WAVs (default unity/Builds/sound/T179/ours), the new recipes with -sound-2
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

function render(args) {
  const folder = args.find((a) => !a.startsWith('-'));
  const out = path.resolve(root, folder ?? 'unity/Builds/sound/T179/ours');
  const build = spawnSync('dotnet', ['build', path.join(root, 'core', 'SoundRender'), '-c', 'Release', '-v', 'q', '-nologo'], { stdio: 'inherit' });
  if (build.status !== 0) process.exit(1);
  const r = spawnSync('dotnet', [path.join(root, 'core', 'SoundRender', 'bin', 'Release', 'net8.0', 'soundrender.dll'), out, ...args.filter((a) => a === '-sound-2')], { stdio: 'inherit' });
  process.exit(r.status ?? 1);
}

const refsOf = (refs, keys) => keys.flatMap((k) => readdirSync(refs).filter((f) => f.startsWith(k + '-') && f.endsWith('.wav')).map((f) => path.join(refs, f)));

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
  else if (args[0] === 'numbers' && args[1]) console.log(JSON.stringify(numbers(path.resolve(args[1])), null, 1));
  else if (args[0] === 'compare') {
    const list = path.resolve(root, args[1] && !args[1].startsWith('--') ? args[1] : 'docs/research/sound/first-look.json');
    compare(list, path.resolve(flag('--refs', path.join(root, '..', 'sound-refs', 'wav'))), path.resolve(root, flag('--out', 'unity/Builds/sound/T179')));
  } else {
    console.log(usage);
    process.exit(args[0] === '--help' || args[0] === '-h' ? 0 : 1);
  }
}
