#!/usr/bin/env node
// One door to everything that shows the game without Unity: `node tools/see.mjs` lists what there is, `node tools/see.mjs <what> [more]` opens the right one for a rule, a town, a sky, the sea, an island, a building, a sound or a number, and says what it cannot show. Anything after the thing's name goes on to the tool; `--dry` only says which would be run.
import { spawnSync } from 'node:child_process';
import { existsSync, readFileSync } from 'node:fs';
import { delimiter, dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { CrossesFile, NotYetFile, namesIn } from './work/rules/crossing.mjs';
import { dotnet } from './rule-page/dotnet.mjs';
import { cards } from './rule-page/serve.mjs';

const root = join(dirname(fileURLToPath(import.meta.url)), '..'), read = (p) => readFileSync(join(root, p), 'utf8');
const node = (...a) => ['node', ...a];
export const places = () => JSON.parse(read('tools/walk-page/places.json')).places.map((p) => ({ key: p.key, name: p.name }));
const plainFiles = () => [...namesIn(read(CrossesFile)), ...namesIn(read(NotYetFile))];
const fileOf = (word) => plainFiles().find((f) => f.split('/').pop().replace(/\.cs$/, '').toLowerCase() === word.replace(/^.*\//, '').replace(/\.cs$/, '').toLowerCase());
const Out = 'unity/Builds/seen';

const Drawer = { has: () => ['/opt/vksdk'].some((d) => existsSync(d)) || !!process.env.SKY_BENCH_DXC || (process.env.PATH ?? '').split(delimiter).some((d) => existsSync(join(d, 'dxc'))), says: 'it draws with the game\'s own shaders on Linux with Mesa and Microsoft\'s shader compiler; how to set that up: tools/sky-bench/README.md' };
const Net = { has: () => { try { return !!dotnet(); } catch { return false; } }, says: '.NET 8 is needed: dotnet-install.sh --channel 8.0 puts it in your home folder' };

const Made = 'the look of the built game, two players, its frame time; the page is made into a folder, and is opened there, served';
const studies = [
  ['black-river', 'tools/black-river-page/make.mjs', 'the black river on the raft, on a page', Made],
  ['castle-pictures', 'tools/castle-bench/bench.mjs', 'the island with the Japanese castle from its places at any hour, by its own shaders and the game\'s leaf shader', 'its people, its real waters, the game\'s grass and loose rock beside the ways'],
  ['castle-isle', 'tools/castle-page/make.mjs', 'the island with the Japanese castle to walk on, on a page', Made],
  ['dam', 'tools/dam-page/make.mjs', 'the island with the old stone dam and the lake behind it, on a page', Made],
  ['ledges', 'tools/ledges-page/make.mjs', 'the pass through broken ledges, with its kit of steps, on a page', Made],
  ['plank-walk', 'tools/plank-walk-page/make.mjs', 'the plank walk along a sea cliff, on a page', Made],
  ['river', 'tools/river-page/make.mjs', 'the valley isle\'s river to follow from the sea to its spring, on a page', Made],
  ['cave', 'tools/cave-page/see.mjs', 'pictures of a body in a cave: crawled, climbed and let down by a rope, on its test ground', 'a cave of the game\'s: this is a hall made to try every passage in', true],
  ['challenges', 'tools/challenges-page/make.mjs', 'fifteen small challenges for two, on a page: split screen or with a made friend', Made, 'challenges.html'],
  ['cut-isle', 'tools/cut-page/make.mjs', 'the island cut in two, on a page', Made],
  ['dark', 'tools/dark-bench/hollow.mjs', 'the city in the cave from its eyes, by the game\'s own rock, kit and beam', 'anything moving; its kept file is made first (tools/dark-bench/README.md)'],
  ['deep-pictures', 'tools/deep-bench/bench.mjs', 'the city under the sea from its eyes, by its own shaders', 'anything moving; its kept file is made first (tools/deep-bench/README.md)'],
  ['deep', 'tools/deep-page/make.mjs', 'the city under the sea to walk and swim in, on a page', Made],
  ['erosion', 'tools/erosion-page/make.mjs', 'years of water wearing an island, on a page', Made],
  ['fresh-city', 'tools/fresh-city-page/make.mjs', 'a city planned land first, to walk in, on a page (its pictures: tools/cities/make-city.mjs)', Made],
  ['great-fall', 'tools/great-fall-page/make.mjs', 'the great fall one can walk behind, on a page', Made],
  ['hill', 'tools/hill-bench/draw.mjs', 'a sleeping hill in the game\'s own sea and sky', 'its ground by the game\'s own shader: that is the bench\'s', true],
  ['hollow', 'tools/hollow-page/make.mjs', 'the city in the cave to walk in, on a page', Made],
  ['hollow-way', 'tools/hollow-way-page/make.mjs', 'the way in to the city in the cave, on a page', Made],
  ['kite', 'tools/kite-page/make.mjs', 'the kite that tells tomorrow\'s weather, on a page', Made, true],
  ['last-boat', 'tools/last-boat-page/make.mjs', 'the last boat of an evening and what brings her in, on a page', Made],
  ['peak', 'tools/peak-bench/draw.mjs', 'the mountain and its cloud from far and near, by the game\'s own clouds', 'its people and houses, anything moving', true],
  ['stem', 'tools/stem-page/make.mjs', 'an island on a stem to sail to and walk on, on a page', Made],
  ['way', 'tools/way-page/make.mjs', 'finding the way by sun, star, swell, foam, birds and cloud, for one or two on a raft, on a page', Made],
].map(([name, tool, shows, not, folder]) => ({ name, say: name, shows, not, needs: [Net], run: (more) => [node(tool, ...(folder && !more.length ? [`${Out}/${folder === true ? name : folder}`] : more))] }));

export const doors = [
  { name: 'rule', say: 'rule <Name>', shows: 'a rule moving on a page, its numbers on sliders, the file you save on it in a fifth of a second', not: 'the real look, sound, Unity\'s physics, two players',
    needs: [Net], is: (w) => cards().some((c) => c.name.toLowerCase() === w.toLowerCase()), run: ([name, ...more]) => {
      const card = cards().find((c) => c.name.toLowerCase() === name?.toLowerCase());
      if (card) return [node('tools/rule-page/serve.mjs', card.name, ...more)];
      const file = name && fileOf(name);
      if (file) return { also: `${file} has no page of its own yet; whether it runs in the browser, and the lines that stop it:`, runs: [node('tools/crossing/crossing.mjs', file)] };
      return { cannot: `no rule ${name ?? ''}; on the page are: ${cards().map((c) => c.name).join(', ') || 'none yet'}. A new one: node tools/make/new-rule.mjs <Name> --in <Module>` };
    } },
  { name: 'town', say: 'town <place>', shows: 'a town, a village or an isle to walk in with its people, their talk and its sounds, on a page run by the game\'s own files, their numbers on sliders: ' + places().map((p) => p.key).join(', '), not: 'the game\'s own shaders and controller, weather, boats under way, frame time',
    needs: [Net], is: (w) => places().some((p) => p.key === w), run: ([key, ...more]) => {
      if (!places().some((p) => p.key === key)) return { cannot: `no place ${key ?? ''}; there are: ${places().map((p) => p.key).join(', ')}` };
      return [node('tools/walk-code/serve.mjs', key, ...more)];
    } },
  { name: 'sky', say: 'sky [--hour 11 --yaw 81 --pitch 20 ...]', shows: 'a picture of the sky by the game\'s own sky and cloud shaders, 20 s', not: 'the sea, land, glow round the sun, anything moving; a graphics card\'s cost',
    needs: [Net, Drawer], picture: 'sky.png', run: (more) => [node('tools/sky-bench/bench.mjs', 'draw', '--out', `${Out}/sky.png`, ...more)] },
  { name: 'sea', say: 'sea [--look noon|low|overcast|gale]', shows: 'a picture of the open sea by the game\'s own shaders with its foam, 45 s', not: 'wakes, boats, spray in the wind, frame time; a beach is sea-bench/beach.mjs, a film sea-bench/film.mjs',
    needs: [Net, Drawer], picture: 'sea.png', run: (more) => [node('tools/sea-bench/bench.mjs', 'draw', '--out', `${Out}/sea.png`, ...more)] },
  { name: 'waves', say: 'waves', shows: 'the storm sea moving on a page, its steepness, length and sets on sliders', not: 'the water\'s real look: its light is the page\'s own',
    needs: [Net], run: (more) => [node('tools/sealook/sealook.mjs', 'bench', ...more)] },
  { name: 'island', say: 'island <seed> <key>', shows: 'an ordinary island from five places a player stands, by the game\'s own land, grass and tree shaders, 10 s', not: 'its people and houses, the sea at its shore, a film; the keys: dotnet tools/ashore-bench/build/laid/ashorelaid.dll find 1 2 3',
    needs: [Net, Drawer], picture: '', run: ([seed, key, ...more]) => (/^\d+$/.test(seed ?? '') && /^\d+$/.test(key ?? '') ? [node('tools/ashore-bench/bench.mjs', 'draw', seed, key, Out, ...more)] : { cannot: 'an island is a seed and a key, both numbers: node tools/see.mjs island 1 536936480' }) },
  { name: 'building', say: 'building <city | village:<key>> "<type>"', shows: 'one kind of building or thing of the kit from four sides, close by and in its variations, by the kit\'s own shader, 40 s the first time', not: 'its doors opening, its lights at night in the game, how a street of it runs',
    needs: [Net, Drawer], picture: '', run: ([of, type, ...more]) => (of && type ? [node('tools/kit-bench/bench.mjs', 'draw', of, type, Out, ...more)] : { cannot: 'a building is a city or a village and a type: node tools/see.mjs building village:coastal-village house' }) },
  { name: 'pictures', say: 'pictures <views.json> [--only a,b] [--fine 1]', shows: 'a place\'s whole set of pictures from the same eyes as every round before, 20 s each as a draft', not: 'walking there: that is town <place>',
    needs: [Net, Drawer], picture: '', run: ([list, ...more]) => (list && existsSync(join(root, list)) ? [node('tools/kit-bench/scenes.mjs', list, Out, ...more)] : { cannot: 'which views.json? They are listed in tools/kit-bench/README.md' }) },
  { name: 'sound', say: 'sound [folder] [-sound-3]', shows: 'every sound the game makes, as files to listen to, a minute', not: 'the mix as one plays, where a sound comes from, walls between; a town\'s sounds in their places are heard on its page (town <place>)',
    needs: [Net], picture: 'sound', run: (more) => [node('tools/sound/sound.mjs', 'render', ...(more[0] && !more[0].startsWith('-') ? [] : [`${Out}/sound`]), ...more)] },
  { name: 'boat', say: 'boat [trip | calm | swell | way | oars | reach]', shows: 'how the boats sail, in numbers: the first crossing, a calm, the swell', not: 'any picture; her look is in Unity\'s boat workbench, the raft\'s in kit-bench/raft.mjs',
    needs: [Net], run: (more) => [node('tools/check/sailing.mjs', ...more)] },
  { name: 'world', say: 'world [seed]', shows: 'a seed\'s whole world as a chart, with every island, a minute (then open tools/atlas/index.html, served)', not: 'an island close by: island <seed> <key>',
    needs: [Net], run: ([seed = '1', ...more]) => [['dotnet', 'run', '--project', 'core/Islands', '-c', 'Release', '--', 'atlas', seed, 'tools/atlas/out', ...more]] },
  { name: 'lamp', say: 'lamp', shows: 'two rafts a kilometre apart at night, a lamp with a lid in each: its lid, its winks and how far they are seen by the game\'s own files', not: 'the game\'s own sea, sky, boats and hands: those are the page\'s stand-ins',
    needs: [Net], run: (more) => ({ also: 'the page is made in tools/lamp-page/out; open its index.html in two tabs, one a raft:', runs: [node('tools/lamp-page/make.mjs', ...more)] }) },
  ...studies,
];

const Cannot = ['how a controller feels in the hand, and the weight of one\'s own body', 'Unity\'s own physics: joints, the character controller, a thing knocked over', 'the frame rate, memory and loading of the real game (tools/measure/bench.mjs, on a build)', 'two real players, their voices and the network', 'the sound\'s mix as one plays'];

export function chosen(words) {
  const [first, ...more] = words;
  const door = doors.find((d) => d.name === first?.toLowerCase());
  if (door) return { door, more };
  const by = doors.find((d) => d.is?.(first)) ?? (first && fileOf(first) ? doors[0] : null);
  return by ? { door: by, more: words } : null;
}

export const listed = () => ['node tools/see.mjs <what>: the game seen or heard with no Unity', '', ...doors.flatMap((d) => [`  ${d.say}`, `      ${d.shows}`]), '',
  'A place\'s or a rule\'s name alone does too: node tools/see.mjs cap-landing', 'A new behaviour: node tools/make/new-rule.mjs <Name> --in <Module>', '', 'Only Unity shows:', ...Cannot.map((c) => `  ${c}`)].join('\n');

function main() {
  const dry = process.argv.includes('--dry'), words = process.argv.slice(2).filter((a) => a !== '--dry');
  if (!words.length) return void console.log(listed());
  const found = chosen(words);
  if (!found) { console.error(`nothing here shows ${words[0]}\n\n${listed()}`); process.exitCode = 1; return; }
  const { door, more } = found, answer = door.run(more), { cannot, also, runs = answer } = Array.isArray(answer) ? {} : answer;
  if (cannot) { console.error(cannot); process.exitCode = 1; return; }
  console.log(`shows: ${door.shows}\ndoes not show: ${door.not}`);
  if (also) console.log(also);
  const lacks = door.needs.filter((n) => !n.has());
  if (lacks.length) { for (const n of lacks) console.error(`not on this machine: ${n.says}`); if (!dry) { process.exitCode = 1; return; } }
  for (const [tool, ...args] of runs) {
    console.log(`> ${[tool, ...args].map((a) => (/\s/.test(a) ? `"${a}"` : a)).join(' ')}`);
    if (dry) continue;
    const ran = spawnSync(tool === 'node' ? process.execPath : dotnet(), args, { cwd: root, stdio: 'inherit' });
    if (ran.status !== 0) { process.exitCode = ran.status ?? 1; return; }
  }
  if (!dry && door.picture !== undefined) console.log(`look in ${Out}/${door.picture}`);
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) main();
