// Makes the page of finding the way (brief 535) as one file, tools/way-page/out/finding-the-way.html: the passage, its signs, the raft and the sun board are the game's own C# (unity/Assets/Boat/Scripts/Crossing/Way/ and what it stands on) turned to JavaScript by tools/walk-code, beside this folder's page/. Usage: node tools/way-page/make.mjs [--again (keeps the rules last turned)]
import { existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { turned } from '../walk-code/make.mjs';

const here = dirname(fileURLToPath(import.meta.url)), out = join(here, 'out');
export const Asked = [
  'WayPassage:new2,Way,Bearing,Wind,SkyHour,ToShore,home,start,isle,bearing,length,radius,top,reach,moon,lagoon,cloud,lived,currents,belts,seed,number,HomeRadius',
  'PassageSigns:At,OfHome,LandSeen,EyeHeight', 'PassageSigns+Settings:Usual', 'PassageSigns+Seen', 'PassageSigns+Home', 'WayRaft:Begin,Step,Speed', 'WayRaft+Settings:Usual', 'WayRaft+State', 'WayRaft+Hands',
  'WayTools:ShadowEnd,DayLine,ShadowOnBoard,BoardSettles,OffTheLine,Pin,Rim', 'NightStars:All,Plan,ToWorld,HomeLatitude,PoleStands', 'NightStars+Star:Shine', 'StarCompass:Groups,Tint', 'SeaBirds:Home', 'SeaCurrents:StreamShare,StreamWay', 'WindBelts:Across,Edge,width',
  'SkyFaces:FillPlan', 'WeatherSteering:Of', 'UnityEngine.Vector2:x,new2', 'UnityEngine.Vector3:x,new3',
];
const Names = Asked.map((a) => `${a.split(':')[0].replace('UnityEngine.', '').replace('+', '_')}$`), Files = ['gl.js', 'shaders.js', 'shapes.js', 'sound.js', 'chart.js', 'friends.js', 'main.js'];

export const Filled = `SkyFaces$.FillPlan({ Steering: (seed) => WeatherSteering$.Of(seed) });\n`;
const bare = (text) => text.replace(/^import .*$/gm, '').replace(/^export (?=const|function|class|let)/gm, '');

export async function made(again = false) {
  mkdirSync(out, { recursive: true });
  const rules = join(out, 'rules.mjs');
  if (!again || !existsSync(rules)) { turned(Asked, rules, Names); writeFileSync(rules, `${readFileSync(rules, 'utf8')}\n${Filled}`); }
  const { placed } = await import(pathToFileURL(join(here, 'places.mjs'))), places = placed(await import(`${pathToFileURL(rules)}?${Date.now()}`));
  const page = (f) => readFileSync(join(here, 'page', f), 'utf8'), code = [bare(readFileSync(rules, 'utf8')), `const Places = ${JSON.stringify(places)};`, ...Files.map((f) => bare(page(f)))].join('\n');
  const html = page('index.html').replace('/*code*/', () => code.replace(/<\/script/g, '<\\/script'));
  writeFileSync(join(out, 'finding-the-way.html'), html);
  return { places, bytes: html.length };
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const { places, bytes } = await made(process.argv.includes('--again'));
  for (const p of places) console.log(`${p.id}: world ${p.seed} passage ${p.number}, ${Math.round(p.seconds)} s`);
  console.log(`tools/way-page/out/finding-the-way.html: ${bytes} bytes`);
}
