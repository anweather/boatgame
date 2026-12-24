// Dry sand running in the wind on the sea bench's beach (#1731, --sand <m/s>, --gusts, --frames-filmed, --rate, --sand-still): the shelter's map and each frame's gusts and carried sand from the game's own rules (Inputs/SandLaid.cs), and a film's frames drawn one after another in one run of the host, the sky, the sun's shadows and the wet sand held as in the first. The sea is not drawn in a film and nothing sways: judge the sand and nothing else of it.
import { mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';

export function sandIn({ run, t, seq, beach, dll, folder, v, g }) {
  const r = (Number(v.more['wind-to'] ?? 53.13) * Math.PI) / 180, toward = [Math.sin(r), Math.cos(r)], into = join(folder, 'sand'), eye = g._WorldSpaceCameraPos;
  run(t.dotnet, [dll, 'sand', beach.folder, into, v.seed, eye[0], eye[2], ...toward, v.sand.wind, v.sand.gusts, v.world, v.sand.frames, v.sand.rate].map(String), t.env);
  const made = JSON.parse(readFileSync(join(into, 'frames.json'), 'utf8'));
  seq.texture('_SandShelter', { dims: 2, width: made.side, height: made.side, depth: 1, mips: 1, channels: 2, wrap: 'clamp', filter: 'linear', path: join(into, 'shelter.f32') });
  seq.known.add('_SandShelter');
  const asked = Object.fromEntries(Object.entries(v.sets).filter(([n]) => n.startsWith('_Sand')));
  const frames = made.frames.map(({ wind, ...f }) => ({ wind: wind[0], globals: { ...f, _SandShelterRect: made.rect, _SeaWind: [...toward, g._SeaWind[2], v.sand.wind], ...asked } }));
  Object.assign(g, frames[0].globals);
  return { frames, runs: !v.sand.still };
}

export function sandFilmed({ seq, reflects, shore, sand, g, images, wide, high }) {
  seq.target('filmed', wide, high);
  seq.lines.push(`depth filmedDeep ${wide} ${high}`);
  sand.frames.forEach((f, k) => {
    const now = { ...g, ...f.globals };
    seq.step('whole.vert.spv', 'behind', reflects.behind, { globals: now, outputs: ['filmed'], images: { _BenchBehind: 'behind' } });
    seq.lines.push('wipe filmedDeep 0 0 0 0');
    shore.draw(reflects, now, 'filmed', 'filmedDeep', images, sand.runs);
    seq.target(`film${k}`, wide, high);
    seq.step('tone.vert.spv', 'tone', reflects.tone, { globals: now, outputs: [`film${k}`], images: { _BlitTexture: 'filmed' } });
    seq.lines.push(`save film${k} film${k}.f32`);
  });
}

export function sandKept({ seq, sand, v, picture }) {
  const folder = v.out.replace(/\.png$/, '');
  mkdirSync(folder, { recursive: true });
  sand.frames.forEach((_, k) => writeFileSync(join(folder, `${String(k).padStart(4, '0')}.png`), picture(seq.read(`film${k}.f32`))));
  writeFileSync(join(folder, 'wind.json'), JSON.stringify(sand.frames.map((f) => Number(f.wind.toFixed(2)))));
  return folder;
}
