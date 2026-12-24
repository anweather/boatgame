// Turns the game's C# into the rules the walking page runs on (tools/walk-page/page/rules.js): the types and members in Asked, with whatever they call. Run it after changing one of those files; the page's tests say when the two are not the same. Usage: node tools/walk-code/make.mjs
import { execFileSync, spawnSync } from 'node:child_process';
import { existsSync, mkdtempSync, readFileSync, readdirSync, rmSync, statSync, utimesSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

export const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), out = join(here, 'out'), kept = join(root, 'tools/walk-page/page/rules.js');
export const Asked = [
  'Murmur:Beats,Seconds,Syllables,Salt', 'TownHearing:Heard,Strokes,ShareAt,Fall,Cutoff,Luck,CapOver,OffLine,WindAt,Along,Most,Salted', 'WindByShape:At,Lee', 'WindStood:speed,open,squeezed,over', 'TownShape+Room:Holds,new5',
  'SittingAsks:Answers,Rouses,Step,Asks,Roused', 'SitTogether:new0,Seats,StepAshore,passing', 'PassingTime:Pace,FastestByDefault', 'SitAsked:Answered,WalkWaits,Step,Now,About,Much,Told', 'SitAsked+Mate:id,asks,told', 'SitWords:SitsDown,GotUp,LookedUp,StillUp,WasAsked,Nobody,Code,Asks,Told,Roused',
  'WordsLaid:Several,CapitalAt,Lasts,Darkest,Against,LightOf,Sizes,Contrast,LineHigh,CapitalLeast,CapitalMost', 'WordsLaid+Line:words', 'WordsRoom:PlaceLine,Hang,Sides,block,side,em,Face,FaceMore', 'WordsView:Box,new6', 'WordsBox:In,Over', 'PersonTurns:Soft', 'FaceNear', 'SolidWalk:Stand,Step,Given,FaceKept', 'WalkedLine:At', 'FolkManners:GoesOn,GivesTo,Clears,Gives,Back', 'UnityEngine.Color:r', 'UnityEngine.Vector3:x,new3',
  'OneBody:Numbers,Ladders', 'LadderPace', 'LadderWalk:TakesHold,Climbs,Onto,pace', 'ClimbLine:new6,FeetOut', 'BodyNumbers', 'BodyFelt', 'BodyState', 'OwnWalk:Strides,Leaps,Moves,Lands,Gives,Eyes,Goes,Falls', 'OwnWalk+Seen', 'OwnSwim:Judges,Sinks,RoofAt,Settles,Eases,Dry,Dived', 'OwnFall:Pushed,Staggers,Lies', 'KnockedDown:Knock,Step,Down', 'OwnRest:StandsUp,Rises,Looks,Settles,Takes,Lowers', 'Rest:EdgeAt,CanLie,Pace,Seated,HeadAt,SitEyes,Wet', 'SailorSums:Afloat', 'OwnHang:Step', 'OwnDeck:Walks,Slides,Keeps', 'OwnDive:OffLand,DeepEnough,Begins,Falls,Glides', 'TownStride:new2,Steps,Settled,Hauls,numbers,At,Rise,InAir,Lift,Slope', 'UnityEngine.Vector2:x,new2',
  'RopeBridge:Until,Place,Over,Holds,KeptBetweenTheRopes,Pose,new3', 'BridgeCrew:Begin,Take,End,loads,new0',
  'ClothWing:new2,Runs,Flies,Meets,Stalled,Flutters,DropsRun,RibbonTo,Carried,OverGround,SteadySpeed,SteadySink,Glide,at,stage,end,fast,climb,heading,bank,slip,steep,sinks,steps,foot,lent', 'WingAir:new0,Blows,breath,wall,At,Tilts,Within,ByHeight,ground,thick,top,wind,sea,floor,seed',
];
const Head = '// The rules of the game this page runs on, made from the game\'s C# by tools/walk-code/make.mjs and never changed here.\n';

export const hasNet = () => [...(spawnSync('dotnet', ['--list-sdks'], { encoding: 'utf8' }).stdout ?? '').matchAll(/^(\d+)\./gm)].some((m) => Number(m[1]) >= 8);

export function turner() {
  const made = join(here, 'build/turner/turner.dll'), from = join(here, 'Turner'), newest = Math.max(...readdirSync(from).filter((f) => /\.(cs|js|csproj)$/.test(f)).map((f) => statSync(join(from, f)).mtimeMs));
  if (!existsSync(made) || statSync(made).mtimeMs < newest) {
    execFileSync('dotnet', ['publish', from, '-c', 'Release', '-o', dirname(made), '-v', 'q', '--nologo'], { stdio: ['ignore', 2, 2] });
    utimesSync(made, new Date(), new Date());
  }
  return made;
}

export function small(text) {
  const wanted = new Set(readdirSync(dirname(kept)).filter((f) => f.endsWith('.js') && f !== 'rules.js').flatMap((f) => [...readFileSync(join(dirname(kept), f), 'utf8').matchAll(/import \{([^}]*)\} from '\.\/rules\.js'/g)].flatMap((m) => m[1].split(',').map((n) => n.trim()))));
  let all = text.split('\n').map((l) => l.trim()).filter((l) => l && !(l.startsWith('export const ') && !wanted.has(l.split(' ')[2]))).join('\n');
  const names = [...new Set([...all.matchAll(/^(?:(?:class|function) ([A-Za-z]\w*)|let ([A-Z][A-Za-z\d]*_\w+))/gm)].map((m) => m[1] ?? m[2]))], called = new Map(names.map((n, i) => [n, `_${i.toString(36)}`]));
  return `${Head}${all.replace(/("(?:[^"\\]|\\.)*"|'(?:[^'\\]|\\.)*'|\/(?:\^|\\p)[^\n]*?\/u?)|(?<![\w$]|(?<!\.\.)\.)([A-Za-z_][\w$]*)| ?([{}();,=<>?:*&|]) ?/g, (s, kept, name, sign) => kept ?? sign ?? called.get(name) ?? name)}\n`;
}

export function turned(asked, to) {
  const said = spawnSync('dotnet', [turner(), root, to, '--small', ...asked], { encoding: 'utf8', maxBuffer: 1e8 }), told = JSON.parse(said.stdout || '{}');
  if (!told.fine) throw new Error(`the page keeps its rules; not turned:\n  ${(told.refused ?? [said.stderr]).join('\n  ')}`);
  return small(readFileSync(to, 'utf8'));
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const folder = mkdtempSync(join(tmpdir(), 'rules-')), text = turned(Asked, join(folder, 'rules.js'));
  writeFileSync(kept, text);
  rmSync(folder, { recursive: true });
  console.log(`${kept.slice(root.length + 1)}: ${text.length} bytes`);
}
