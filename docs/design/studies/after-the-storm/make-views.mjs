// Writes this study's views.json: the same places of the home village as they were and as the storm left them at seven in the morning, from the village's own frame (across, up, to the sea). Usage: node docs/design/studies/after-the-storm/make-views.mjs.
import { writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const middle = [1286.28, 866.83], sea = [0.98734, 0.15861], side = [sea[1], -sea[0]];
const at = ([u, up, v]) => [middle[0] + side[0] * u + sea[0] * v, up, middle[1] + side[1] * u + sea[1] * v].map((x) => Math.round(x * 100) / 100);

const lights = {
  morning: { sun: '15,112', 'sun-strength': 1.75, 'sun-colour': '1,0.84,0.62', low: '0.93,0.86,0.76', high: '0.42,0.58,0.76', haze: 1500, sky: '0.58,0.66,0.78', side: '0.6,0.58,0.55', ground: '0.36,0.32,0.26', shade: 0.6, lit: 0, wet: 0.45, sea: '0.46,0.66,0.60,0.10,0.28,0.36,3.4', clouds: '0.35,1.1,3,2' },
  flash: { sun: '48,74', 'sun-strength': 1.15, 'sun-colour': '0.60,0.70,1', low: '0.33,0.39,0.50', high: '0.05,0.07,0.12', haze: 300, sky: '0.09,0.12,0.20', side: '0.06,0.08,0.13', ground: '0.02,0.025,0.04', shade: 0.6, lit: 0, wet: 0.95, sea: '0.16,0.21,0.25,0.05,0.08,0.12,3.4', clouds: '0.98,1.6,5,3' },
  dark: { sun: '48,74', 'sun-strength': 0.03, 'sun-colour': '0.6,0.7,1', low: '0.045,0.055,0.075', high: '0.012,0.016,0.026', haze: 330, sky: '0.030,0.038,0.055', side: '0.02,0.025,0.035', ground: '0.008,0.01,0.013', shade: 0.6, lit: 0, wet: 0.95, sea: '0.02,0.028,0.035,0.01,0.014,0.02,3.4', clouds: '0.98,1.6,5,3' },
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
const folk = [
  ['10-the-fire-is-mended', [4.8, 1.6, -5.4], [-0.6, 0.8, 0.3], 58, 10.2],
  ['11-the-pot-and-the-boat', [-1.4, 1.35, -0.7], [-3.9, 0.35, -2.5], 48, 10.2],
  ['12-he-says-he-built-it', [-6.2, 1.6, 21.6], [0.6, 1.1, 26.4], 60, 10.2],
  ['13-she-is-not-throwing-any', [-24.6, 1.5, 12.2], [-31, 0.7, 18], 62, 10.2],
];
for (const [name, eye, to, fov, hour] of folk) views.push({ name, key: 'home-village-after', eye: at(eye), at: at(to), fov, light: 'morning', hour });
const ridge = [-16, 1.65, -66];
for (const [name, key, light] of [['20-first-flash', 'home-village', 'flash'], ['21-second-flash', 'home-village-eye', 'flash'], ['22-third-flash', 'home-village-after', 'flash'], ['23-between-the-flashes', 'home-village-after', 'dark']])
  views.push({ name, key, eye: at(ridge), at: at([2, -5.5, 6]), fov: 46, light, reach: 420 });
const sitting = { hour: 21, light: 'flash' };
views.push({ name: '24-in-the-lee', key: 'home-village-eye', eye: at([-44, 1.65, -129]), at: at([-54, 0.4, -141]), fov: 58, ...sitting });
views.push({ name: '25-after-the-eye', key: 'home-village-after', eye: at([-58, 2, -95]), at: at([-50, 0.2, -80]), fov: 60, ...sitting });
writeFileSync(join(dirname(fileURLToPath(import.meta.url)), 'views.json'), JSON.stringify({ size: '1600x900', lights, views }, null, 1) + '\n');
