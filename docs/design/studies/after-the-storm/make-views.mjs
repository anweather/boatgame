// Writes this study's views.json: the same places of the home village as they were and as the storm left them at seven in the morning, from the village's own frame (across, up, to the sea). Usage: node docs/design/studies/after-the-storm/make-views.mjs.
import { writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const middle = [1286.28, 866.83], sea = [0.98734, 0.15861], side = [sea[1], -sea[0]];
const at = ([u, up, v]) => [middle[0] + side[0] * u + sea[0] * v, up, middle[1] + side[1] * u + sea[1] * v].map((x) => Math.round(x * 100) / 100);

const lights = {
  morning: { sun: '15,112', 'sun-strength': 1.75, 'sun-colour': '1,0.84,0.62', low: '0.93,0.86,0.76', high: '0.42,0.58,0.76', haze: 1500, sky: '0.58,0.66,0.78', side: '0.6,0.58,0.55', ground: '0.36,0.32,0.26', shade: 0.6, lit: 0, wet: 0.45, sea: '0.46,0.66,0.60,0.10,0.28,0.36,3.4', clouds: '0.35,1.1,3,2' },
};

const places = [
  ['1-the-gate', [2.2, 1.65, 37.5], [-1.2, 3.2, 14], 66],
  ['2-the-fire', [5.4, 1.65, 7.6], [-6, 2.1, -6], 72],
  ['3-the-long-house', [-16.2, 1.65, 9.6], [-24.5, 1.9, 1.2], 74],
  ['4-the-weavers', [-1.2, 1.65, 12.2], [9.6, 1.5, 15.4], 70],
  ['5-the-shore', [-27.5, 1.65, 16.5], [-8.2, 1.4, 17], 70],
  ['6-the-boatwrights', [11.2, 1.65, 21.4], [22.5, 2, 29.5], 70],
  ['7-from-the-hill', [5.5, 1.65, -44], [0, -3.4, 20], 64],
  ['8-from-the-sea', [4, 2.2, 78], [0, 5.5, 10], 50],
  ['9-the-family-yard', [7.9, 1.65, 5.7], [14.6, 1.35, 8.6], 68],
];

const views = places.flatMap(([name, eye, to, fov]) => ['was', 'is'].map((when) => ({ name: `${name}-${when}`, key: when === 'was' ? 'home-village' : 'home-village-after', eye: at(eye), at: at(to), fov, light: 'morning' })));
writeFileSync(join(dirname(fileURLToPath(import.meta.url)), 'views.json'), JSON.stringify({ size: '1600x900', lights, views }, null, 1) + '\n');
