#!/usr/bin/env node
import { readFileSync, writeFileSync } from 'node:fs';
import { execFileSync } from 'node:child_process';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { writers as globalWriters, findings as globalFindings, list as globalList } from './rules/globals.mjs';
import { dipFindings } from '../lib/dips.mjs';
import { farFindings, bendFindings, unbentFindings, screenFindings, twiceFindings, MostFarPixelReads } from './rules/far.mjs';
import { readRows, layerOf } from './rules/layers.mjs';
import { shadowCasterFindings } from './rules/shadowcasters.mjs';
import { wordsTwiceFindings } from './rules/wordstwice.mjs';
import { blanked, scanned } from './rules/csharp.mjs';
import { reachFindings } from './rules/modules.mjs';
import { sealedFindings, cutFindings, pieceFindings } from './rules/assemblies.mjs';
import { folderFindings } from './rules/modulefolders.mjs';
import { handedFindings } from './rules/handed.mjs';
import { BasesFile, baseFindings } from './rules/bases.mjs';
import { ClockBackFile, clockBackFindings } from './rules/clockback.mjs';
import { unityTimeFindings } from './rules/unitytime.mjs';
import { PipelineFile, pipelineFindings } from './rules/pipeline.mjs';
import { switchFindings, ListFile as switchesListFile } from './rules/switches.mjs';
import { readMap } from './rules/modules.mjs';
import { cityIdFindings, byTypeFindings, knownText as cityIdsKnownText, CatalogFile, KnownFile as cityIdsKnownFile, Fails as cityIdsFail } from './rules/cityids.mjs';
import { referenceRule, knownText as referencesKnownText, KnownFile as referencesKnownFile } from './rules/references.mjs';
import { materialRule, knownText as materialsKnownText, KnownFile as materialsKnownFile } from './rules/materials.mjs';
import { check as chemistryFindings, piece as chemistryPiece } from '../make/chemistry.mjs';
import { check as valleyIsleFindings, folder as valleyIsleFolder } from '../make/valley-isle.mjs';
import { developBranch, developTip, retiredBranches } from '../lib/branches.mjs';
import { retiredFindings } from './rules/branchnames.mjs';
import { structureFindings, readSettings as readStructure, Unlisted as structureUnlisted, lineCount, placedTests } from './rules/structure.mjs';
import { readTests as readTestRows, testsProps } from '../lib/testprojects.mjs';
import { modeFor, branchOf, split as splitFindings, readKnown, knownText as structureKnownText, readOwed, owedFindings } from '../lib/prototype.mjs';
import { readList as readSwitchList } from './rules/switches.mjs';
import { insideOf, countsOf, insideFindings, isInside, newIn, readKnown as readInside, KnownFile as insideKnownFile, held as insideHeld, said as insideSaid } from './rules/inside.mjs';
import { coreFiles, ProjectFile as coreProjectFile } from './core-share.mjs';
import { measure as coreShares, readKept as readCoreShares, shareFindings as coreShareFindings, KeptFile as coreShareFile } from './core-share.mjs';
import { CannotFile, CrossesFile, NotYetFile, crossingFindings } from './rules/crossing.mjs';
import { fallenOff } from '../crossing/still.mjs';
import { Fails as decidingFails, decidingFindings, saidOf as decidingSaid, splitComponents, watched as mayDecide } from './rules/deciding.mjs';
import { gitReader, indexReader } from '../lib/git-texts.mjs';
import { healthRule } from './health.mjs';
import { KnownFile as healthKnownFile } from './rules/health.mjs';
import { KeptFile as browserKeptFile, fallen as browserFallen, readKept as readBrowserKept, rowsOf as browserRows } from './browser-first.mjs';

export { blanked };

export const StructureFile = 'tools/work/structure.txt';
export const StructureKnownFile = 'tools/work/structure-known.txt';
export const OwedFile = 'tools/work/prototypes.txt';
export const NotPrototypesFile = 'tools/work/prototypes-known.txt';

const usage = `node tools/work/lint.mjs [--base <commit>] [--warnings] [--staged] [--globals] [--full|--prototype] [--structure-known]
The code's rules (CLAUDE.md). On a prototype line (a look/ branch, docs/work/prototype-mode.md) it runs in prototype
mode by itself and says so in its first line: the structure rules are counted warnings, every other rule stays an error;
--full runs the full lint on any branch (tools/work/merge.mjs always does), --prototype prototype mode. A line that breaks one is a warning where it was already in the code and an
error, failing the run, where it is new or changed: in the working copy since the base (default: where the
branch left origin/develop), or with --staged in what is about to be committed (since HEAD).
  --warnings   list every warning, not only how many each file has
  --globals    print every shader global our C# writes and the class that writes it (D20)
  --staged     is the fast mode, under ten seconds: what a commit does not touch is not read again for its comments, its clock and
               its retired names, and what needs every word of the repository (inside's names said nowhere else, reference) waits; the full
               lint of a merge asks all of it
Rules:
  health       (#1789, tools/work/rules/health.mjs) what makes a module worse than tools/work/health-known.txt holds: a reach into another
               module's single object (.Instance, .Mine) or changing static, by pair of modules; a module it did not use before; the
               base (what over half the modules stand on) grown; a score fallen; a new module with no guide, face or test, or under 7.
               An error; node tools/work/health.mjs says the scores and the sum
  assembly     a sealed assembly's types (tools/work/rules/assemblies.mjs: the city's look, Scripts/City/Look/) named only
               by the folders its row allows (T111)
               and each cut assembly held to its row in tools/work/modules.txt: its .asmdef's references, Boat.Analyzers,
               its files in its folder (R17); and each assembly of the chemistry piece has its row there and references no
               more than it lets (I25)
  comment      no comments in C# or shader code (the game's, unity/Assets/Boat, and the .NET build's, core/), but for
               one at the top of the file, above its first type
  clock        the game tells the time by GameClock (D17): no direct read of Unity's Time, real time, DateTime.Now, DateTimeOffset.Now
               or a Stopwatch in game code, but in the places listed as the clock's exceptions (clockFree)
  unity time   no shader of the game reads Unity's _Time (or _SinTime, _CosTime, _DeltaTime), which steps after hours of a
               session; each reads _EffectTime, the game's clock wrapped (World/Shaders/EffectClock.hlsl, X49); an error on any
               line, old or new (tools/work/rules/unitytime.mjs)
  settings     the PC's renderer settings (unity/Assets/Settings/PC_RPAsset.asset) hold the kept numbers: the shadows' range,
               cascades, map and bias, the anti-aliasing, the scale (tools/work/rules/pipeline.mjs); a tool's leftover fails
  print        a C# test (in a Tests folder, or a file named *Tests.cs) prints with TestContext.Out?.WriteLine, never
               TestContext.WriteLine: it passes in dotnet test but throws in the Editor's runner (tools/check/tests.cs);
               an error on any line, old or new
  initializer  a field of a MonoBehaviour or ScriptableObject (or a class made from one) is not set where it is
               declared from something that touches Unity (new MaterialPropertyBlock(), new Material(...),
               Shader.Find, Resources.Load, a Find, Camera.main ...): Unity runs such an initializer as it deserializes
               the component, and it leaves every other field empty (B209); set it in Awake or OnEnable
  handed       Sea.Instance and Sky.Instance named only in their roots, Scripts/Sea/SeaInScene.cs and Scripts/Sky/SkyInScene.cs,
               which hand them to what uses them (tools/work/rules/handed.mjs, R27); an error on any line, old or new
  switch       the command line read only in Scripts/World/CommandLine.cs, whose table names every switch the game's code
               reads (a string "-name" outside the tests) with its owner, its default and its experiment's issue; a switch
               read and not listed, a listed one nothing reads, or a row with no owner or default fails
               (tools/work/rules/switches.mjs, R43); an error on any line, old or new
  city id      a great city's id (a city kind's, or its kit's, hinterland's, people's or voice's, read from the catalog
               Scripts/CityKinds/CityKinds.cs) compared, switched on, used as a key or a lone argument, or named by a const,
               only in the catalog and the city's own kit (tools/work/rules/cityids.mjs, C102): an error since C103; and a
               kit reached by its type (a type of a kit's own files or a look in its name, "bone.kelp") outside the catalog,
               its kit and the kits' folder Scripts/IslandMaker/City/, but as many times as tools/work/cityids-known.txt
               lists a file (C103); --cityids-known writes that list afresh (the curator's)
  material     a substance defined outside the material library, Scripts/Materials/ (tools/work/rules/materials.mjs, M01): the
               kit's shader found by name, a material made from the kit's or Lit, a colour written to a material or a static
               colour named for a substance; a warning while tools/work/materials-known.txt lists its file at that count or
               more, an error for a file not listed or a count grown; --materials-known writes that list afresh (the curator's)
  reference    an assembly reference nothing in the module uses (tools/work/rules/references.mjs, M01): an .asmdef under
               unity/Assets/Boat/ referencing another of ours whose types no file of the assembly names; an error unless
               tools/work/references-known.txt lists it, a list that may only shrink (a listed one gone is a note);
               --references-known writes that list afresh (the curator's)
  core share   each module's share of C# lines (outside tests and Editor folders) that the plain-C# core compiles
               (core/World/World.csproj), measured by tools/work/core-share.mjs, falls below its number in
               tools/work/core-share.txt (R47): an error; the numbers may only rise (--write there keeps a rise)
  crossing     every plain file (core/World compiles it) is on one list of tools/crossing/ (tools/work/rules/crossing.mjs): a new one on
               crosses.txt (it runs in the browser: node tools/crossing/crossing.mjs --add <file>) or on cannot.txt with its reason; and a
               file on crosses.txt that this change stops there, with the line (tools/crossing/still.mjs; some 5 s when a plain file
               changed, a minute when something in it is refused that was not before; not with --staged, nor where there is no .NET 8)
  browser      each module's share of its plain lines that run in the browser (tools/work/browser-first.mjs) falls below its number in
               tools/work/browser-first.txt: an error; the numbers may only rise
  deciding     what a change adds to a component (tools/work/rules/deciding.mjs): over two numbers a designer would turn, a MoveTowards
               or SmoothDamp of its own, over nine choices by a number in what runs every frame: it belongs in a plain rule, seen on
               the page (node tools/make/new-rule.mjs); a warning until Fails there is true
  module       a reference from one module to another that tools/work/modules.txt does not allow (R01, D22) and that is not
               among the old ones in tools/work/modules-known.txt, or an old one used more times than its line there holds (R20):
               an error wherever it is; one used fewer times is a note; the old ones' count is printed
  base         a module many others stand on (tools/work/bases.txt: the base, Scripts/World/, and the faces, Scripts/Faces/) holds only the
               files of its list, each with its reason, under a limit of lines; in the base a type that only one or two modules
               use fails, in the faces a field that keeps what was not handed in; the error says where such a thing goes
               (tools/work/rules/bases.mjs, #1788); an error on any line, old or new
  clock back   a part that remembers a moment of the world's clock and is not told when an earlier save moves it back
               (tools/work/rules/clockback.mjs, tools/work/clock-back.txt); an error on any line, old or new
  branch       a retired development line (tools/lib/branches.mjs's retiredBranches) named outside the history
               (docs/work/RULINGS.md, docs/design/studies/; tools/work/rules/branchnames.mjs, T137, D54): name develop; an
               error on any line, old or new, in any file git holds or would add
  vendored     the spell chemistry's piece (packages/com.anweather.chemistry-core, D41) is read only: its files are those
               the last sync took from the 5e game, and the game's chemistry rules are the 5e ones with only the game's own
               added (tools/make/chemistry.mjs check); its code is not the game's, so the other rules skip it
  structure    (#1542, tools/work/rules/structure.mjs, settings in tools/work/structure.txt) a switch's value read by a copy of
               the reader, not the shared one; a class named by an experiment's switch that is not plain or has no test in
               its module's core/Tests.<Module>; a shader include over its size, or grown too much since the base; a shader
               line over its length; one look's names inside another look's branch. Full mode: an error unless
               tools/work/structure-known.txt lists it at that count or more (--structure-known writes that list afresh,
               the curator's); prototype mode: a counted warning
  owed         (#1542) tools/work/prototypes.txt, a line a prototype (its switch, its experiment's issue, its tidy-up's
               issue, the date it began): a switch registered with an experiment's issue has a line (or is listed in
               tools/work/prototypes-known.txt as no prototype); a listed one is in the switch table, with that issue,
               off by default; an error in both modes
  inside       (#1699, tools/work/rules/inside.mjs) a module's files over 400 lines, methods over 60 lines or four levels deep,
               statics that can change, or names said nowhere else, more than its line in tools/work/inside-known.txt holds: an
               error; a new one in a changed file is a warning; a line a module says its numbers. node tools/work/inside.mjs
               [module] prints the worst first, with what the compiler finds nobody uses
  valley isle  the valley isle's file (unity/Assets/StreamingAssets/ValleyIsle, I20) is the bytes its record names, as the
               5e game's tool made them (tools/make/valley-isle.mjs check)`;

const root = join(dirname(fileURLToPath(import.meta.url)), '..', '..');
const kinds = ['.cs', '.shader', '.hlsl', '.compute'];
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const staged = args.includes('--staged');
const everyWarning = args.includes('--warnings');
const git = (...a) => execFileSync('git', ['-C', root, ...a], { encoding: 'utf8', maxBuffer: 1 << 28 });
const reader = staged ? indexReader(root) : gitReader(root);
const mode = modeFor(branchOf(process.env, (() => { try { return git('rev-parse', '--abbrev-ref', 'HEAD').trim(); } catch { return ''; } })()), args);
const isCode = (path) => kinds.some((k) => path.endsWith(k)) && (path.startsWith('unity/Assets/Boat/') || path.startsWith('core/'));
const scripts = 'unity/Assets/Boat/Scripts/';
const gameCode = (path) => path.startsWith(scripts) && !/^unity\/Assets\/Boat\/Scripts\/.+\/Tests\//.test(path);
const clockFree = [
  { path: 'unity/Assets/Boat/Editor/', why: "the Editor's own code: the builders and the tests" },
  { pattern: /^unity\/Assets\/Boat\/Scripts\/[^/]+\/Editor\//, why: "a module's own Editor code: its scene parts (R02)" },
  { pattern: /^unity\/Assets\/Boat\/Scripts\/.+\/Tests\//, why: "a module's own Unity tests (R26)" },
  { path: scripts + 'World/GameClock.cs', why: 'the clock itself' },
  { path: 'core/Experiments/E0647/', line: /\bStopwatch\b/, why: 'how long the light in a room takes to work out, asked outside the game (#647)' },
  { path: 'core/Experiments/CitySooner/', line: /\bStopwatch\b/, why: 'what a great city costs to make, step by step, asked outside the game (brief 722)' },
  { path: 'core/Experiments/NoPlaceHolds/Hangs.cs', line: /\bStopwatch\b/, why: 'how long an island takes to make with its brooks laid on the rock, asked outside the game (brief 694)' },
  { path: 'core/Islands/', line: /\bStopwatch\b/, why: "the island tool's own timings, outside the game (the chart's cost, H10)" },
  { path: scripts + 'World/Settings.cs', why: 'the menu' },
  { path: scripts + 'World/Cost.cs', why: 'the cost lines' },
];
const clockReads = [
  /(?<![\w.])(?:UnityEngine\.)?Time\.\w+/,
  /\brealtimeSinceStartup\w*/,
  /\bunscaled(?:Delta)?Time\w*/,
  /\bDateTime(?:Offset)?\.(?:Now|UtcNow|Today)\b/,
  /\bStopwatch\b/,
  /\bWaitForSecondsRealtime\b/,
  /\bEnvironment\.TickCount/,
];
export const isTestFile = (path) => path.endsWith('.cs') && (/(^|\/)Tests\//.test(path) || /Tests\.cs$/.test(path));
export function unsafePrints(path, text) {
  if (!isTestFile(path)) return [];
  const rows = text.split('\n');
  const found = [];
  scanned(text, true).code.split('\n').forEach((code, i) => {
    if (/\bTestContext\s*\.\s*WriteLine\s*\(/.test(code)) found.push(`${path}:${i + 1}: print: TestContext.WriteLine throws in the Editor's runner; use TestContext.Out?.WriteLine: ${rows[i].trim().slice(0, 90)}`);
  });
  return found;
}
export const unityBases = ['MonoBehaviour', 'NetworkBehaviour', 'ScriptableObject', 'StateMachineBehaviour', 'EditorWindow'];
const touchesUnity = /\bnew\s+(?:UnityEngine\.)?(?:MaterialPropertyBlock|Material|Mesh|Texture2D|Texture3D|Texture2DArray|Cubemap|RenderTexture|ComputeBuffer|GraphicsBuffer|GameObject|AudioClip|PhysicsMaterial|CommandBuffer)\s*\(|\b(?:Shader\.Find|GlobalKeyword\.Create|Resources\.Load\w*|(?:Object|GameObject)\.Find\w*|FindFirstObjectByType|FindAnyObjectByType|FindObjectsByType|Camera\.main|Application\.\w+|Screen\.\w+|QualitySettings\.\w+|SystemInfo\.\w+|Instantiate)\b/;

export function unityClasses(texts, bases = unityBases) {
  const derived = new Set(bases);
  const pairs = [];
  for (const text of texts) {
    for (const m of blanked(text).matchAll(/\bclass\s+(\w+)(?:\s*<[^>{]*>)?\s*:\s*([\w.<>, ]+?)\s*(?:where\b|\{)/g)) {
      const first = m[2].split(',')[0].trim().replace(/<.*$/, '').split('.').pop();
      pairs.push([m[1], first]);
    }
  }
  for (let grew = true; grew;) {
    grew = false;
    for (const [name, base] of pairs) if (derived.has(base) && !derived.has(name)) { derived.add(name); grew = true; }
  }
  return derived;
}

export function unityInitializers(path, text, unity = new Set(unityBases)) {
  if (!path.endsWith('.cs')) return [];
  const code = blanked(text);
  const found = [];
  const stack = [];
  let start = 0;
  let line = 1;
  const lineAt = [];
  for (let i = 0; i < code.length; i++) {
    lineAt.push(line);
    if (code[i] === '\n') line++;
  }
  const statementBegins = (i) => { start = i + 1; };
  for (let i = 0; i < code.length; i++) {
    const ch = code[i];
    if (ch === '{') {
      const head = code.slice(start, i);
      const cls = /\b(?:class|struct|record|interface)\s+(\w+)(?:\s*<[^>]*>)?\s*(?::\s*([\w.<>, ]+?))?\s*(?:where\b[^{]*)?$/.exec(head);
      let kind = 'block';
      if (cls) {
        const base = (cls[2] ?? '').split(',')[0].trim().replace(/<.*$/, '').split('.').pop();
        kind = /\bclass\b/.test(cls[0]) && (unity.has(base) || unity.has(cls[1])) ? 'unity' : 'type';
      } else if (/\b(?:namespace)\b/.test(head)) kind = 'namespace';
      stack.push(kind);
      statementBegins(i);
    } else if (ch === '}') {
      stack.pop();
      statementBegins(i);
    } else if (ch === ';') {
      if (stack[stack.length - 1] === 'unity') {
        const statement = code.slice(start, i);
        const eq = /(?<![=!<>+\-*\/%&|^?])=(?![=>])/.exec(statement);
        if (eq && !/\bconst\b/.test(statement.slice(0, eq.index)) && !/[()]/.test(statement.slice(0, eq.index)) && !/=>/.test(statement.slice(0, eq.index))) {
          const value = statement.slice(eq.index + 1);
          const touch = touchesUnity.exec(value);
          if (touch) {
            const at = start + eq.index + 1 + touch.index;
            const l = lineAt[at];
            found.push({ line: l, said: `${path}:${l}: initializer: ${touch[0].replace(/\s*\($/, '')} in a field initializer of a MonoBehaviour or ScriptableObject runs as Unity deserializes it and leaves the other fields empty; set it in Awake or OnEnable: ${text.split('\n')[l - 1].trim().slice(0, 90)}` });
          }
        }
      }
      statementBegins(i);
    }
  }
  return found;
}
const clockAllowed = (path, row) => clockFree.some((e) => (e.pattern ? e.pattern.test(path) : path.startsWith(e.path)) && (!e.line || e.line.test(row)));

function base() {
  const at = args.indexOf('--base');
  if (at >= 0) return args[at + 1];
  if (staged) return 'HEAD';
  for (const from of [developTip, developBranch]) {
    try { return git('merge-base', 'HEAD', from).trim(); } catch { }
  }
  return 'HEAD';
}

export const commentLines = (text, csharp) => scanned(text, csharp).comments;

export function clockReadsIn(path, text, mine) {
  const errors = [], warnings = [];
  const rows = text.split('\n');
  scanned(text, path.endsWith('.cs')).code.split('\n').forEach((code, i) => {
    const read = clockReads.map((r) => r.exec(code)).find((m) => m);
    if (!read || clockAllowed(path, rows[i])) return;
    const said = `${path}:${i + 1}: clock: ${read[0]} in ${rows[i].trim().slice(0, 90)}`;
    if (mine === 'all' || mine?.has(i + 1)) errors.push(said);
    else warnings.push(said);
  });
  return { errors, warnings };
}

function headerEnds(text, comments, csharp) {
  const rows = text.split('\n');
  for (let l = 1; l <= rows.length; l++) {
    const row = rows[l - 1];
    if (comments.has(l) && /^\s*(\/\/|\/\*|\*)/.test(row)) continue;
    if (csharp ? /\b(class|struct|interface|enum|record|namespace)\s+\w/.test(row) : row.trim() !== '') return l;
  }
  return rows.length + 1;
}

function changedLines(from) {
  const changed = new Map();
  const diff = git('diff', '--unified=0', ...(staged ? ['--cached'] : []), from, '--', ...kinds.map((k) => '*' + k));
  let path = null;
  for (const row of diff.split('\n')) {
    if (row.startsWith('+++ ')) { path = row === '+++ /dev/null' ? null : row.slice(6); continue; }
    const hunk = /^@@ -\S+ \+(\d+)(?:,(\d+))?/.exec(row);
    if (!hunk || path === null) continue;
    if (!changed.has(path)) changed.set(path, new Set());
    const count = hunk[2] === undefined ? 1 : Number(hunk[2]);
    for (let l = Number(hunk[1]); l < Number(hunk[1]) + count; l++) changed.get(path).add(l);
  }
  if (!staged) for (const path of git('ls-files', '--others', '--exclude-standard').split('\n')) if (path) changed.set(path, 'all');
  return changed;
}

const changedPaths = (from) => git('diff', '--cached', '--name-only', '--diff-filter=d', from).split('\n').filter(Boolean);

function namingRetired(only) {
  if (only && !only.length) return [];
  const pattern = retiredBranches.map((b) => b.replace(/[/-]/g, '.')).join('|');
  if (only) return only.filter((p) => new RegExp(pattern).test(readOr(p)));
  try { return git('grep', '-l', '-I', '-E', ...(staged ? ['--cached'] : ['--untracked']), pattern).split('\n').filter(Boolean); } catch (e) { if (e.status === 1) return []; throw e; }
}

function readOr(path, fallback = '') {
  try { return staged ? reader.text(':' + path) : readFileSync(join(root, path), 'utf8'); } catch { return fallback; }
}

function textAt(from, path) {
  try { return reader.text(`${from}:${path}`); } catch { return ''; }
}

function linesAt(from, path) {
  try { return lineCount(reader.text(`${from}:${path}`)); } catch { return null; }
}

export function halves(paths, { plain, testTexts }) {
  return paths.filter((p) => p.startsWith(scripts) || /\.(shader|hlsl|compute|cginc)$/.test(p)).map((p) => {
    if (!p.endsWith('.cs')) return { path: p, half: 'engine-only (shader)' };
    const name = p.split('/').pop().replace(/\.cs$/, '');
    if (!plain.has(p)) return { path: p, half: 'engine-only' };
    const named = new RegExp(`\\b${name}\\b`);
    return { path: p, half: testTexts.some((t) => named.test(t)) ? 'plain half with tests' : 'plain half, no test names it' };
  });
}

function structure(from, texts, changed, errors, everyPath) {
  const settings = readStructure(readOr(StructureFile));
  const switchRows = readSwitchList(texts.get(switchesListFile) ?? '');
  const gamePaths = everyPath.filter((p) => p.startsWith(scripts) && p.endsWith('.cs'));
  const plain = coreFiles(readOr(coreProjectFile), gamePaths);
  const testFiles = [...[...texts].filter(([p]) => /^core\/Tests[^/]*\//.test(p)), ...placedTests([...texts], readTestRows(readOr(testsProps)), settings.testsFolder)];
  const before = new Map();
  reader.ahead([...texts.keys()].filter((p) => settings.includes.some((k) => p.endsWith(k))).map((p) => `${from}:${p}`));
  for (const [p] of texts) if (settings.includes.some((k) => p.endsWith(k))) { const n = linesAt(from, p); if (n) before.set(p, n); }
  const found = structureFindings({ files: [...texts], settings, switches: switchRows, plain, testFiles, before });
  if (args.includes('--structure-known')) {
    writeFileSync(join(root, StructureKnownFile), structureKnownText(found.filter((f) => !structureUnlisted.includes(f.rule)), '# The structure rules\' known offenders (#1542, tools/work/rules/structure.mjs): <rule> <file> <count>, a warning at that count or under; the curator\'s, only shrinking (node tools/work/lint.mjs --structure-known writes it).\n'));
    console.log(`wrote ${StructureKnownFile}`);
  }
  const known = readKnown(readOr(StructureKnownFile));
  const { errors: structureErrors, warnings, fewer } = splitFindings(found, known, mode.mode);
  errors.push(...structureErrors.map((f) => f.said));
  const byRule = new Map();
  for (const w of warnings) byRule.set(w.rule, (byRule.get(w.rule) ?? 0) + 1);
  if (everyWarning) for (const w of warnings) console.log('warning: ' + w.said);
  for (const f of fewer) console.log(`note: fewer than ${StructureKnownFile} lists (its line comes down): ${f}`);
  console.log(`the structure rules (tools/work/rules/structure.mjs, #1542): ${found.length} finding(s); ${warnings.length} warning(s)${mode.mode === 'prototype' ? ' (prototype mode)' : ` (known in ${StructureKnownFile})`}${byRule.size ? ': ' + [...byRule].map(([r, n]) => `${r} ${n}`).join(', ') : ''}; ${structureErrors.length} error(s)`);
  const owed = owedFindings({ owed: readOwed(readOr(OwedFile)), switches: switchRows, notPrototypes: new Set(readKnown(readOr(NotPrototypesFile)).keys()), file: OwedFile, table: switchesListFile });
  errors.push(...owed.errors);
  for (const n of owed.notes) console.log('note: ' + n);
  console.log(`what the prototypes owe (${OwedFile}, #1542): ${owed.owed} owed, off by default; ${owed.errors.length} error(s)`);
  if (mode.mode === 'prototype') {
    const mine = halves([...changed.keys()].filter((p) => texts.has(p)), { plain, testTexts: testFiles.map(([, t]) => t) });
    console.log(`the files this branch changed, for the tidy-up (information, not an error): ${mine.length}`);
    for (const h of mine) console.log(`  ${h.half}: ${h.path}`);
  }
}

function inside(from, texts, changed, everyPath, map, errors) {
  const kinds = staged ? insideHeld.filter((k) => k !== 'unnamed') : insideHeld;
  const others = staged ? [] : everyPath.filter((p) => !texts.has(p) && /^(tools|core|world|unity\/Assets|packages)\/.*\.(cs|mjs|unity|prefab|asset|mat|json|inputactions|csproj)$/.test(p));
  const all = new Map([...texts, ...others.map((p) => [p, readOr(p)])]);
  const { found, lines } = insideOf(all, map, null, !staged);
  const counts = countsOf(found, map.order.filter((m) => lines.has(m))), known = readInside(readOr(insideKnownFile));
  const { errors: over, fewer } = insideFindings(counts, known, kinds);
  errors.push(...over);
  const mine = [...changed.keys()].filter((p) => isInside(p) && texts.has(p));
  const old = new Map([...all].filter(([p]) => !mine.includes(p)));
  for (const p of mine) try { old.set(p, reader.text(`${from}:${p}`)); } catch { }
  if (mine.length) for (const f of newIn(found.filter((f) => mine.includes(f.path)), insideOf(old, map, new Set(mine), !staged).found)) console.log(`warning: ${f.path}:${f.line}: inside: ${f.name ? f.name + ': ' : ''}${f.what}, new on this branch`);
  for (const [m, c] of counts) console.log(`inside ${m}: ${kinds.map((k) => `${c[k]} ${insideSaid[k]}`).join(', ')}`);
  for (const f of fewer) console.log(`note: the inside of a module got better, node tools/work/inside.mjs --write keeps it: ${f}`);
  console.log(`the inside of the modules (tools/work/rules/inside.mjs, #1699): ${counts.size} modules, ${over.length} number(s) over ${insideKnownFile}`);
}

function main() {
  console.log(mode.mode === 'prototype'
    ? `lint: prototype mode (${mode.why}): the structure rules count as warnings; the walls stay errors (docs/work/prototype-mode.md)`
    : `lint: full mode (${mode.why})`);
  const from = base();
  const changed = changedLines(from);
  const files = (staged ? git('ls-files') : git('ls-files', '--cached', '--others', '--exclude-standard')).split('\n').filter((p) => p && isCode(p));
  if (staged) reader.ahead(files.map((p) => ':' + p));
  const errors = [], warnings = new Map(), clockWarnings = new Map();
  let warned = 0, clockWarned = 0, initWarned = 0;
  const texts = new Map();
  for (const path of files) {
    try { texts.set(path, staged ? reader.text(':' + path) : readFileSync(join(root, path), 'utf8')); } catch { }
  }
  const unity = unityClasses([...texts].filter(([p]) => p.endsWith('.cs')).map(([, t]) => t));
  const byGlobal = globalWriters([...texts].filter(([p]) => p.endsWith('.cs') && gameCode(p)));
  if (args.includes('--globals')) for (const l of globalList(byGlobal)) console.log(l);
  const shaderGlobals = globalFindings(byGlobal);
  errors.push(...shaderGlobals.errors);
  for (const w of shaderGlobals.warnings) console.log('warning: shader global ' + w);
  errors.push(...dipFindings([...texts].filter(([p]) => gameCode(p) || p.startsWith('unity/Assets/Boat/Shaders/'))));
  const far = farFindings([...texts].filter(([p]) => p.startsWith('unity/Assets/Boat/')));
  errors.push(...far.errors);
  for (const w of far.warnings) console.log('warning: ' + w);
  console.log(`the fog colour read outside Air.hlsl: ${far.reads} lines`);
  const casters = shadowCasterFindings([...texts].filter(([p]) => p.startsWith('unity/Assets/Boat/')));
  errors.push(...casters.errors);
  errors.push(...wordsTwiceFindings([...texts].filter(([p]) => p.startsWith('unity/Assets/Boat/'))));
  console.log(`the game's own shadow passes, each casting for a point light too (X42): ${casters.passes}`);
  const bend = bendFindings([...texts].filter(([p]) => p.startsWith('unity/Assets/Boat/')));
  errors.push(...bend.errors);
  console.log(`the world's drop written in the shaders: ${bend.sums} times`);
  const unbent = unbentFindings([...texts].filter(([p]) => p.startsWith('unity/Assets/Boat/')));
  errors.push(...unbent.errors);
  console.log(`the game's shaders placing things by the world's bend (F27): ${unbent.shaders}`);
  const layerRows = readRows(readFileSync(join(root, 'tools', 'work', 'layers.txt'), 'utf8'));
  const reach = reachFindings(new Map([...texts].filter(([p]) => /^unity\/Assets\/Boat\/(Scripts|Editor|Shaders)\//.test(p))), readFileSync(join(root, 'tools', 'work', 'modules.txt'), 'utf8'), readFileSync(join(root, 'tools', 'work', 'modules-known.txt'), 'utf8'));
  errors.push(...reach.errors);
  for (const n of reach.notes) console.log('note: ' + n);
  console.log(`reaches across the module map (tools/work/modules.txt): ${reach.old} old, listed in tools/work/modules-known.txt${reach.gone.length ? `; ${reach.gone.length} listed and gone from the code (the curator takes them out)` : ''}; ${reach.errors.length} new or grown`);
  const bases = baseFindings(new Map([...texts].filter(([p]) => p.startsWith('unity/Assets/Boat/'))), readMap(readOr('tools/work/modules.txt')), readOr(BasesFile));
  errors.push(...bases.errors);
  console.log(`what stands under many modules (tools/work/rules/bases.mjs, #1788): ${bases.counts.map((c) => `${c.module} ${c.files} files, ${c.lines} lines of at most ${c.most}`).join('; ')}; ${bases.errors.length} error(s)`);
  const clockBack = clockBackFindings(new Map([...texts].filter(([p]) => p.startsWith('unity/Assets/Boat/'))), readOr(ClockBackFile));
  errors.push(...clockBack.errors);
  console.log(`who remembers a moment when the clock goes back (tools/work/rules/clockback.mjs): ${clockBack.told} are told, ${clockBack.listed} listed with a reason in ${ClockBackFile}, ${clockBack.errors.length} error(s)`);
  const shareRows = coreShares(root, { staged, reader });
  const shareKept = readCoreShares(readFileSync(join(root, coreShareFile), 'utf8'));
  const shareFound = coreShareFindings(shareRows, shareKept);
  errors.push(...shareFound.errors);
  for (const n of shareFound.notes) console.log('note: ' + n);
  console.log(`the modules' shares in the plain-C# core (tools/work/core-share.mjs, R47): ${shareRows.length} modules, ${shareFound.errors.length} below their kept number in ${coreShareFile}`);
  const plainFiles = coreFiles(readOr(coreProjectFile), [...texts.keys()].filter((p) => p.startsWith(scripts) && p.endsWith('.cs')));
  const crossing = crossingFindings(plainFiles, { crosses: readOr(CrossesFile), cannot: readOr(CannotFile), notYet: readOr(NotYetFile) });
  errors.push(...crossing.errors);
  if (!staged) {
    const still = fallenOff(root, [...changed.keys()], new Set(plainFiles), (path) => textAt(from, path) || null);
    errors.push(...still.errors);
    console.log(`the listed files that this change stops in the browser (tools/crossing/still.mjs): ${still.errors.length}, ${still.said}`);
  }
  console.log(`the plain files that run in the browser (tools/crossing/crossing.mjs): ${crossing.crosses}; ${crossing.cannot} cannot, ${crossing.notYet} do not yet; ${crossing.errors.length} error(s)`);
  const browser = browserFallen(browserRows(new Map([...texts].filter(([p]) => p.startsWith(scripts) && p.endsWith('.cs'))), plainFiles, readOr(CrossesFile), readFileSync(join(root, 'tools', 'work', 'modules.txt'), 'utf8')), readBrowserKept(readOr(browserKeptFile)));
  errors.push(...browser.errors);
  for (const n of browser.notes) console.log('note: ' + n);
  console.log(`the modules' plain lines that run in the browser (tools/work/browser-first.mjs): ${browser.errors.length} module(s) below their kept number in ${browserKeptFile}`);
  const deciding = decidingFindings([...changed].filter(([p]) => mayDecide(p) && texts.has(p)).map(([path, added]) => ({ path, added, text: texts.get(path), before: () => (added === 'all' ? '' : textAt(from, path)) })), splitComponents([...texts].filter(([p]) => mayDecide(p)).map(([, t]) => t)));
  if (decidingFails) errors.push(...deciding.map(decidingSaid));
  else for (const f of deciding) console.log('warning: ' + decidingSaid(f));
  console.log(`what this change decides in a component (tools/work/rules/deciding.mjs): ${deciding.length}, ${decidingFails ? 'errors' : 'warnings for now'}`);
  const sealed = sealedFindings(new Map([...texts].filter(([p]) => /^unity\/Assets\/Boat\/(Scripts|Editor)\//.test(p))), undefined, staged ? changed : null);
  errors.push(...sealed.errors);
  console.log(`the sealed assemblies (tools/work/rules/assemblies.mjs, T111): ${sealed.types} types, ${sealed.errors.length} named from outside`);
  const asmdefs = new Map();
  for (const p of (staged ? git('ls-files') : git('ls-files', '--cached', '--others', '--exclude-standard')).split('\n').filter((x) => x.startsWith('unity/Assets/Boat/') && x.endsWith('.asmdef'))) {
    try { asmdefs.set(p, staged ? reader.text(':' + p) : readFileSync(join(root, p), 'utf8')); } catch { }
  }
  const cut = cutFindings(new Map([...texts].filter(([p]) => /^unity\/Assets\/Boat\/(Scripts|Editor)\//.test(p))), asmdefs, readFileSync(join(root, 'tools', 'work', 'modules.txt'), 'utf8'));
  errors.push(...cut.errors);
  console.log(`the cut assemblies (tools/work/modules.txt's rows with an .asmdef, R17): ${cut.cut.length} (${cut.cut.join(', ')}), ${cut.errors.length} not as their rows say`);
  const pieceDefs = new Map();
  for (const p of (staged ? git('ls-files') : git('ls-files', '--cached', '--others', '--exclude-standard')).split('\n').filter((x) => x.startsWith(chemistryPiece + '/') && x.endsWith('.asmdef'))) {
    try { pieceDefs.set(p, staged ? reader.text(':' + p) : readFileSync(join(root, p), 'utf8')); } catch { }
  }
  const pieceAsm = pieceFindings(pieceDefs, readFileSync(join(root, 'tools', 'work', 'modules.txt'), 'utf8'));
  errors.push(...pieceAsm.errors);
  console.log(`the chemistry piece's assemblies (tools/work/modules.txt's rows, I25): ${pieceAsm.named.length} (${pieceAsm.named.join(', ')}), ${pieceAsm.errors.length} not as their rows say`);
  const defs = new Map();
  for (const p of (staged ? git('ls-files') : git('ls-files', '--cached', '--others', '--exclude-standard')).split('\n').filter((x) => x.startsWith('unity/Assets/Boat/') && /\.asm(def|ref)$/.test(x))) {
    try { defs.set(p, staged ? reader.text(':' + p) : readFileSync(join(root, p), 'utf8')); } catch { }
  }
  const refs = referenceRule(staged ? new Map() : new Map([...texts].filter(([p]) => p.startsWith('unity/Assets/Boat/'))), defs, readFileSync(join(root, referencesKnownFile), 'utf8'));
  if (args.includes('--references-known')) writeFileSync(join(root, referencesKnownFile), referencesKnownText(refs.unused));
  else errors.push(...refs.errors);
  if (!staged) for (const g of refs.gone) console.log(`note: an unused assembly reference listed in ${referencesKnownFile} and gone from the code (its row comes out): ${g}`);
  if (!staged) console.log(`assembly references nothing in the module uses (tools/work/rules/references.mjs, M01): ${refs.unused.length} of ${refs.read} read (${refs.known} listed in ${referencesKnownFile}), ${refs.errors.length} new`);
  const everyPath = (staged ? git('ls-files') : git('ls-files', '--cached', '--others', '--exclude-standard')).split('\n').filter(Boolean);
  const testsText = staged ? reader.text(':core/Tests.props') : readFileSync(join(root, 'core', 'Tests.props'), 'utf8');
  const folders = folderFindings({ paths: everyPath, texts, mapText: readFileSync(join(root, 'tools', 'work', 'modules.txt'), 'utf8'), testsText, cut: cut.cut });
  errors.push(...folders.errors);
  console.log(`the modules' own folders (tools/work/rules/modulefolders.mjs, R25): ${folders.counts.claude} of ${folders.modules} with a CLAUDE.md, ${folders.counts.shaders} shaders, ${folders.counts.tests} core tests, ${folders.counts.parts} scene parts and ${folders.counts.unityTests} Unity tests inside them (R26), ${folders.counts.editorTests} Unity tests left in Editor/Tests/ (they name the rest of the game or the Editor); ${folders.errors.length} outside`);
  const handed = handedFindings([...texts].filter(([p]) => p.startsWith('unity/Assets/Boat/')));
  errors.push(...unityTimeFindings([...texts].filter(([p]) => p.startsWith('unity/Assets/Boat/'))).errors);
  errors.push(...pipelineFindings(staged ? reader.text(':' + PipelineFile) : readFileSync(join(root, PipelineFile), 'utf8')).errors);
  errors.push(...handed.errors);
  console.log(`the sea and the sky handed (tools/work/rules/handed.mjs, R27): Sea.Instance and Sky.Instance ${handed.inRoots} times in their roots, ${handed.errors.length} outside`);
  const switches = switchFindings([...texts].filter(([p]) => p.startsWith('unity/Assets/Boat/')), new Set(readMap(readFileSync(join(root, 'tools', 'work', 'modules.txt'), 'utf8')).uses.keys()));
  errors.push(...switches.errors);
  console.log(`the command-line switches (tools/work/rules/switches.mjs, R43): ${switches.listed} listed in ${switchesListFile}, ${switches.read} read, ${switches.readers} file(s) reading the command line; ${switches.errors.length} error(s)`);
  structure(from, texts, changed, errors, everyPath);
  inside(from, texts, changed, everyPath, readMap(readOr('tools/work/modules.txt')), errors);
  const health = healthRule(texts, everyPath, readOr, new Set(changed.keys()));
  errors.push(...health.errors.map((e) => e.said));
  for (const b of health.better) console.log(`note: health: ${b} (kept at the merge: node tools/work/health.mjs --write)`);
  console.log(`the health of the modules (tools/work/rules/health.mjs, #1789): ${health.now.modules.size} modules, ${health.errors.length} thing(s) worse than ${healthKnownFile} holds`);
  const retired = retiredFindings(namingRetired(staged ? [...changedPaths(from)] : null).map((p) => [p, staged ? reader.text(':' + p) : readFileSync(join(root, p), 'utf8')]));
  errors.push(...retired.errors);
  console.log(`the retired development lines (tools/work/rules/branchnames.mjs, T137): named ${retired.inHistory} times in the history, ${retired.errors.length} outside it`);
  const cityIds = cityIdFindings([...texts], texts.get(CatalogFile) ?? '');
  errors.push(...cityIds.errors);
  if (everyWarning) for (const w of cityIds.warnings) console.log('warning: ' + w);
  else {
    const byFile = new Map();
    for (const f of cityIds.findings) byFile.set(f.path, (byFile.get(f.path) ?? 0) + 1);
    if (!cityIdsFail) for (const [path, n] of [...byFile].sort((x, y) => y[1] - x[1])) console.log(`warning: ${path}: ${n} check(s) by a city's id`);
  }
  console.log(`a city's id in code (tools/work/rules/cityids.mjs, C102): ${cityIds.kinds} kinds in the catalog, ${cityIds.findings.length} checks by a city's id outside it and the city's own kit, ${cityIdsFail ? 'errors' : 'warnings until C103'}`);
  const byType = byTypeFindings([...texts], texts.get(CatalogFile) ?? '', readFileSync(join(root, cityIdsKnownFile), 'utf8'));
  if (args.includes('--cityids-known')) writeFileSync(join(root, cityIdsKnownFile), cityIdsKnownText(byType.uses));
  else errors.push(...byType.errors);
  for (const f of byType.fewer) console.log(`note: a kit reached by its type fewer times than listed: ${f}`);
  console.log(`a city's kit reached by its type (tools/work/rules/cityids.mjs, C103): ${byType.types} types of the kits' own files, ${byType.findings.length} uses in ${byType.uses.size} files outside the catalog, the kit and the kits' folder (${byType.known} listed in ${cityIdsKnownFile}), ${byType.errors.length} new or grown`);
  const materials = materialRule([...texts], readFileSync(join(root, materialsKnownFile), 'utf8'));
  if (args.includes('--materials-known')) writeFileSync(join(root, materialsKnownFile), materialsKnownText(materials.uses));
  else errors.push(...materials.errors);
  if (everyWarning) for (const f of materials.findings) console.log(`warning: ${f.path}:${f.line}: ${f.what} outside the material library`);
  else for (const w of materials.warnings) console.log('warning: ' + w);
  for (const f of materials.fewer) console.log(`note: a substance defined outside the library fewer times than listed: ${f}`);
  console.log(`a substance defined outside the material library (tools/work/rules/materials.mjs, M01): ${materials.findings.length} in ${materials.uses.size} files (${materials.known} listed in ${materialsKnownFile}), ${materials.errors.length} new or grown`);
  const vendored = chemistryFindings(root);
  errors.push(...vendored);
  console.log(`the chemistry piece (${chemistryPiece}): ${vendored.length ? `${vendored.length} problems` : 'as synced'}`);
  const isle = valleyIsleFindings(root);
  errors.push(...isle);
  console.log(`the valley isle's file (${valleyIsleFolder}): ${isle.length ? `${isle.length} problems` : 'as synced'}`);
  const twice = twiceFindings([...texts].filter(([p]) => p.startsWith('unity/Assets/Boat/')));
  errors.push(...twice.errors);
  console.log(`the numbers typed in both the far haze and the sky's shaders (F25): ${twice.twice.length}`);
  const screen = screenFindings([...texts].filter(([p]) => p.startsWith('unity/Assets/Boat/')), (p) => layerOf(p, layerRows));
  errors.push(...screen.errors);
  for (const w of screen.warnings) console.log('warning: ' + w);
  console.log(`the screen read on far pixels (a shader both near and far, T62): ${screen.farPixels.length} lines, at most ${MostFarPixelReads}`);
  console.log(`the screen read in far and sky code: ${screen.errors.filter((e) => !e.startsWith('the screen read on far pixels')).length} lines; in the sea's near water (SeaNear.hlsl, F07): ${screen.sea.length} lines (${[...new Set(screen.sea.map((x) => x.split(' ')[1]))].join(', ')})`);
  for (const path of staged ? files.filter((p) => changed.has(p)) : files) {
    const text = texts.get(path);
    if (text === undefined) continue;
    const csharp = path.endsWith('.cs');
    const comments = commentLines(text, csharp);
    const header = headerEnds(text, comments, csharp);
    const rows = text.split('\n');
    const mine = changed.get(path);
    if (csharp) errors.push(...unsafePrints(path, text));
    if (csharp)
      for (const f of unityInitializers(path, text, unity)) {
        if (mine === 'all' || mine?.has(f.line)) errors.push(f.said);
        else { initWarned++; if (everyWarning) console.log('warning: ' + f.said); }
      }
    for (const l of [...comments].sort((a, b) => a - b)) {
      if (l < header) continue;
      const said = `${path}:${l}: comment: ${rows[l - 1].trim().slice(0, 90)}`;
      if (mine === 'all' || mine?.has(l)) errors.push(said);
      else { warned++; if (!warnings.has(path)) warnings.set(path, []); warnings.get(path).push(said); }
    }
    const clock = clockReadsIn(path, text, mine);
    errors.push(...clock.errors);
    if (clock.warnings.length) { clockWarned += clock.warnings.length; clockWarnings.set(path, clock.warnings); }
  }
  if (everyWarning) for (const list of warnings.values()) console.log(list.map((w) => 'warning: ' + w).join('\n'));
  else for (const [path, list] of [...warnings].sort((a, b) => b[1].length - a[1].length)) console.log(`warning: ${path}: ${list.length} comment line(s) below the top of the file`);
  console.log(`${warned} warning(s) in ${warnings.size} file(s): already in the code, to be taken out (task C02)`);
  if (everyWarning) for (const list of clockWarnings.values()) console.log(list.map((w) => 'warning: ' + w).join('\n'));
  else for (const [path, list] of [...clockWarnings].sort((a, b) => b[1].length - a[1].length)) console.log(`warning: ${path}: ${list.length} direct read(s) of the time, not by GameClock`);
  console.log(`${clockWarned} clock warning(s) in ${clockWarnings.size} file(s): already in the code`);
  console.log(`${initWarned} initializer warning(s): already in the code`);
  if (errors.length) {
    console.error(errors.map((e) => 'error: ' + e).join('\n'));
    console.error(`${errors.length} error(s): new or changed lines since ${from.slice(0, 7)}, or prints that throw in the Editor, that break a rule (CLAUDE.md: no comments in code but one at the top of a file; the time read only from GameClock, D17; a test prints by TestContext.Out?.WriteLine; nothing that touches Unity in a component's field initializer, T33; no retired development line named outside the history, D54). Take a comment out: say it with a name or a test, or in the docs. Read the time from GameClock.`);
    process.exit(1);
  }
  console.log('no errors');
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) main();
