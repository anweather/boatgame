// Reads a views file (tools/views/sky/sky-views.txt, tools/views/near/water-views.txt): one view a line, fields split by spaces, # starts a comment line.
import { readFileSync } from 'node:fs';

export function views(text, names) {
  return text.split(/\r?\n/)
    .filter((l) => !/^ *#/.test(l) && !/^ *$/.test(l))
    .map((l) => {
      const fields = l.trim().split(/\s+/);
      const v = Object.fromEntries(names.slice(0, -1).map((n, i) => [n, fields[i] ?? '']));
      v[names.at(-1)] = fields.slice(names.length - 1).join(' ');
      return v;
    });
}

export const readViews = (file, names) => views(readFileSync(file, 'utf8'), names);

const stormPart = /(^|,)storm=([\d.]+)@([\d.]+):([\d.]+)/;

const flashPart = /(^|,)(flash|bolt)=(?:([\d.]+)@([\d.]+)|(off))/;

const fogPart = /(^|,)fog=([\d.]+)/;

const worldPart = /(^|,)world=([\d.]+|flat)/;

const fields = (weather) => (weather ?? '').replace(stormPart, '').replace(flashPart, '').replace(fogPart, '').replace(worldPart, '').replace(/^,+/, '').replace(/,,+/g, ',');

export function worldKm(weather) {
  const m = (weather ?? '').match(worldPart);
  return m ? (m[2] === 'flat' ? '0f' : `${m[2]}f`) : 'WorldShapes.NewGameKm';
}

export function fog(weather) {
  const m = (weather ?? '').match(fogPart);
  return m ? `new Fog.Amounts { fog = ${m[2]}f }` : 'null';
}

export function flash(weather, eye) {
  const m = (weather ?? '').match(flashPart);
  if (!m) return 'null';
  if (m[5]) return '(UnityEngine.Vector3.zero, false, 0f)';
  const b = (Number(m[4]) * Math.PI) / 180, d = Number(m[3]) * 1000;
  const x = Number(eye.x) + Math.sin(b) * d, z = Number(eye.z) + Math.cos(b) * d;
  return `(new UnityEngine.Vector3(${x.toFixed(1)}f, SkyInScene.Handed.InScene.cloudBase + 600f, ${z.toFixed(1)}f), ${m[2] === 'bolt'}, 1f)`;
}

export const forced = (weather) => {
  if (weather && stormPart.test(weather)) return 'null';
  const f = fields(weather);
  return f ? `new WeatherCells.Local { ${f.replace(/,/g, 'f, ')}f }` : 'null';
};

export function held(weather, eye) {
  const m = (weather ?? '').match(stormPart);
  if (!m) return 'null';
  const f = fields(weather);
  const sky = f ? `new WeatherCells.Local { ${f.replace(/,/g, 'f, ')}f }` : 'new WeatherCells.Local { humidity = 0.4f }';
  const w = `ViewWeather.Under(2f, ${sky}).WithStorm(${m[2]}f, ${m[3]}f, ${m[4]}f)`, e = `new UnityEngine.Vector2(${eye.x}f, ${eye.z}f)`;
  return `(UnityEngine.Vector2 at, WeatherCells.Systems into) => { WeatherCells.Hold(SkyInScene.Handed.InScene.seed, ${e}, ${w}.sky, into); Storms.Hold(SkyInScene.Handed.InScene.seed, ${w}.StormFrom(${e}), ${m[4]}f, into, true); }`;
}
