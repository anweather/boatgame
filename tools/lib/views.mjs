// Reads a views file (tools/sky-views.txt, tools/water-views.txt): one view a line, fields split by spaces, # starts a comment line.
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

const fields = (weather) => (weather ?? '').replace(stormPart, '').replace(/^,/, '');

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
  return `(UnityEngine.Vector2 at, WeatherCells.Systems into) => { WeatherCells.Hold(Sky.Instance.seed, ${e}, ${w}.sky, into); Storms.Hold(Sky.Instance.seed, ${w}.StormFrom(${e}), ${m[4]}f, into, true); }`;
}
