// Makes the page's hums (page/hum.json) from the game's own sums (unity/Assets/Boat/Scripts/Sound/ReefHum.cs, by core/SoundRender): six throats in five feelings, both ears, as small MP3s in one file. Needs .NET 8 and ffmpeg. Usage: node tools/reef-people/hum.mjs [a folder to keep the WAVs in].
import { execFileSync } from 'node:child_process';
import { mkdtempSync, readFileSync, readdirSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { here } from './picture.mjs';

const root = join(here, '../..'), folder = process.argv[2] ?? mkdtempSync(join(tmpdir(), 'reef-hum-')), out = {};
execFileSync('dotnet', ['run', '--project', 'core/SoundRender', '-c', 'Release', '--', 'reef-hum', folder], { cwd: root, stdio: 'inherit' });
for (const f of readdirSync(folder).filter((n) => n.endsWith('-0.wav')).sort()) {
  const name = f.slice(0, -6), mp3 = join(folder, `${name}.mp3`);
  execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-i', join(folder, f), '-i', join(folder, `${name}-1.wav`), '-filter_complex', '[0][1]join=inputs=2:channel_layout=stereo', '-ar', '24000', '-b:a', '48k', '-map_metadata', '-1', mp3]);
  out[name] = readFileSync(mp3).toString('base64');
}
writeFileSync(join(here, 'page/hum.json'), JSON.stringify(out));
console.log(`hum: ${Object.keys(out).length} hums, ${(JSON.stringify(out).length / 1e6).toFixed(2)} MB`);
