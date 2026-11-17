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

export const forced = (weather) => (weather ? `new WeatherCells.Local { ${weather.replace(/,/g, 'f, ')}f }` : 'null');
