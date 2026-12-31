// What the three places of the voyage sound like (heard/<key>.json: which clip, where, how far it carries and at which hours), made into the page's own files: the clips that Heard/ writes (the game's recipes; the old song sung by the village), those cut out of the game's own towns (`of`, from which second and how long: a loop is laid into itself, takes are kept as they lie) and the footsteps of the game's towns, as small mp3s, sound-<key>.json and its parts of under 1 MB. Usage: node tools/walk-page/hear.mjs <folder of walkheard's WAVs> [key,key].
import { execFileSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), steps = join(here, '../../unity/Assets/Resources/TownSound'), PartMost = 900000, Before = 0.15;
const [wavs, asked] = process.argv.slice(2), small = join(resolve(wavs), 'small'), song = existsSync(join(wavs, 'song.json')) ? JSON.parse(readFileSync(join(wavs, 'song.json'), 'utf8')) : null, game = JSON.parse(readFileSync(join(steps, 'cap-landing.json'), 'utf8'));
mkdirSync(small, { recursive: true });
const secondsOf = (file) => {
  const wav = readFileSync(file);
  return (wav.length - 44) / wav.readUInt32LE(28);
};

const Rate = 44100, Laid = 1.2;
function cutOut(name, { of, from = 0, long, takes }) {
  const pcm = execFileSync('ffmpeg', ['-v', 'error', '-i', join(steps, game.clips[of].file), '-f', 's16le', '-ac', '1', '-ar', String(Rate), '-'], { maxBuffer: 1e9 }), all = new Int16Array(pcm.buffer, pcm.byteOffset, pcm.length >> 1), at = (s) => Math.round(s * Rate), kept = takes ? game.clips[of].takes.slice(0, takes) : null, end = kept ? kept.at(-1)[0] + kept.at(-1)[1] + 0.1 : 0;
  let data = kept ? all.slice(0, at(end)) : null;
  if (!data) {
    const n = at(long), over = at(Laid), a = at(from), loop = Float32Array.from({ length: n }, (_, i) => (i < over ? all[a + i] * Math.sqrt(i / over) + all[a + n + i] * Math.sqrt(1 - i / over) : all[a + i]));
    data = Int16Array.from({ length: at(Before) + n + at(0.25) }, (_, i) => Math.max(-32767, Math.min(32767, loop[(i - at(Before) + n) % n])));
  }
  const head = Buffer.alloc(44);
  head.write('RIFF', 0), head.writeUInt32LE(36 + data.length * 2, 4), head.write('WAVEfmt ', 8), head.writeUInt32LE(16, 16), head.writeUInt16LE(1, 20), head.writeUInt16LE(1, 22), head.writeUInt32LE(Rate, 24), head.writeUInt32LE(Rate * 2, 28), head.writeUInt16LE(2, 32), head.writeUInt16LE(16, 34), head.write('data', 36), head.writeUInt32LE(data.length * 2, 40);
  writeFileSync(join(wavs, `${name}.wav`), Buffer.concat([head, Buffer.from(data.buffer, data.byteOffset, data.byteLength)]));
  return kept;
}

function sent(name, kbps) {
  const to = join(small, `${name}.mp3`);
  execFileSync('ffmpeg', ['-y', '-v', 'error', '-i', join(wavs, `${name}.wav`), '-ac', '1', '-ar', kbps < 48 ? '32000' : '44100', '-b:a', `${kbps}k`, to]);
  return readFileSync(to).toString('base64');
}

for (const file of readdirSync(join(here, 'heard')).filter((f) => !asked || asked.split(',').includes(f.slice(0, -5)))) {
  const key = file.slice(0, -5), own = new RegExp(`^sound-${key}(-\\d+)?\\.json$`), list = JSON.parse(readFileSync(join(here, 'heard', file), 'utf8')), clips = {}, parts = [{}];
  let size = 0;
  const put = (name, text) => {
    if (size + text.length > PartMost && size) {
      parts.push({});
      size = 0;
    }
    for (let at = 0, k = 0; at < text.length; at += PartMost, k++) {
      if (k) parts.push({});
      parts.at(-1)[k ? `${name}+${k}` : name] = text.slice(at, at + PartMost);
      size += Math.min(PartMost, text.length - at);
    }
  };
  for (const [name, how] of Object.entries(list.clips)) {
    const { kbps = 56, takes, whole } = how, kept = how.of ? cutOut(name, how) : null;
    const long = secondsOf(join(wavs, `${name}.wav`)), each = long / (takes ?? 1);
    clips[name] = kept ? { takes: kept } : takes || whole ? { takes: Array.from({ length: takes ?? 1 }, (_, i) => [i * each, each]) } : { loop: [Before, long - Before - 0.25] };
    put(name, sent(name, kbps));
  }
  const walks = game.sounds.filter((s) => s.walks && list.feet.under.includes(s.walks));
  for (const w of walks) {
    clips[w.clip] = game.clips[w.clip];
    put(w.clip, readFileSync(join(steps, game.clips[w.clip].file)).toString('base64'));
  }
  const usual = walks.find((w) => w.walks === list.feet.under[0]), sounds = [...list.sounds, ...['boards', 'tuff', 'sand', 'moss'].map((under) => ({ ...(walks.find((w) => w.walks === under) ?? usual), walks: under }))];
  for (const f of readdirSync(join(here, 'page'))) if (own.test(f)) rmSync(join(here, 'page', f));
  writeFileSync(join(here, 'page', `sound-${key}.json`), JSON.stringify({ parts: parts.length, town: key, seed: list.seed, clips, sounds, feet: { sandUnder: list.feet.sandUnder, paved: [] }, ...(list.wind ? { wind: list.wind } : {}) }));
  parts.forEach((p, i) => writeFileSync(join(here, 'page', `sound-${key}-${i}.json`), JSON.stringify(p)));
  if (existsSync(join(here, 'out'))) for (const f of readdirSync(join(here, 'page'))) if (own.test(f)) copyFileSync(join(here, 'page', f), join(here, 'out', f));
  console.log(`hear: ${key}: ${sounds.length - 4} sounds, ${Object.keys(clips).length} clips, ${(parts.reduce((n, p) => n + JSON.stringify(p).length, 0) / 1e6).toFixed(2)} MB`);
}
if (song) writeFileSync(join(here, 'heard-song.json'), `${JSON.stringify(song)}\n`);
