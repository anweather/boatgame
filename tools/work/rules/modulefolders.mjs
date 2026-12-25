// Each cut module a folder one could lift out (R25, the user: "each one of these modules has its own claude.md file"): every cut assembly's folder holds its CLAUDE.md, its shaders (by tools/work/modules.txt's module of each .shader, .hlsl and .compute) in its Shaders/, its core tests (core/Tests.props's rows for its module) in core/Tests.<Module>/ or, when the Editor runs them too, in its Tests/, its scene parts in its Editor/ beside a Boat.Parts.asmref, and its Unity tests in its Tests/, its own test assembly (R26); no scene part lies in the shared Editor/Parts/. A Unity test in the shared Editor/Tests/ naming only the cut assemblies' types fails (it can move: into the Tests/ of the highest it names); one naming the rest of the game or the Editor's own code stays, and is counted. The Editor's own assembly (Boat.Editor, R24: the builder, the network's and the helm's scene parts, the Editor's checks) stands over every module and is none to lift out: it holds its CLAUDE.md, and nothing else of this rule holds it.
import { readMap, moduleOf, boat, indexTypes, csharpReferences } from './modules.mjs';
import { readPlan, assemblyMap } from './assembly-plan.mjs';
import { readTests, projectName } from '../../lib/testprojects.mjs';

const shader = /\.(shader|hlsl|compute)$/;
const part = /\bclass\s+\w+\s*:\s*ScenePart\b/;
const unityTest = /\[\s*(?:Test|TestCase|UnityTest)\b/;
export const PartsRef = 'Boat.Parts.asmref';
export const SharedParts = boat + 'Editor/Parts/';
export const SharedTests = boat + 'Editor/Tests/';
export const isTestAssembly = (name) => /\.Tests$/.test(name) || name === 'Boat.TestKit';
export const TheEditor = 'Boat.Editor';

export function folderFindings({ paths, texts, mapText, testsText, cut }) {
  const map = readMap(mapText);
  const plan = readPlan(mapText, map);
  const cutRows = plan.assemblies.filter((a) => a.home && cut.includes(a.name) && !isTestAssembly(a.name));
  const liftable = cutRows.filter((a) => a.name !== TheEditor);
  const homeOf = (module) => liftable.find((a) => a.modules.includes(module));
  const testsOf = (a) => `${boat}${a.home}Tests/`;
  const has = new Set(paths);
  const errors = [];
  const counts = { claude: 0, shaders: 0, tests: 0, parts: 0, unityTests: 0, editorTests: 0 };
  for (const a of cutRows) {
    if (has.has(`${boat}${a.home}CLAUDE.md`)) counts.claude++;
    else errors.push(`${boat}${a.home}: module: ${a.name} has no CLAUDE.md (R25): what it is and is not, its faces, what it may reference, its shaders and tests, how to prove a change, its gotchas, its doc`);
  }
  for (const p of paths) {
    if (!p.startsWith(boat) || !shader.test(p)) continue;
    const a = homeOf(moduleOf(p, map));
    if (!a) continue;
    if (p.startsWith(`${boat}${a.home}Shaders/`)) counts.shaders++;
    else errors.push(`${p}: module: a shader of ${a.name} outside its folder: git mv it and its .meta into ${boat}${a.home}Shaders/ (a shader two modules use goes to the lower, R25)`);
  }
  const coreRows = new Map();
  for (const t of readTests(testsText)) {
    const a = homeOf(t.project);
    if (!a) continue;
    const own = `core/${projectName(t.project)}/`;
    coreRows.set(t.file, a);
    if (t.file.startsWith(own) || t.file.startsWith(testsOf(a))) counts.tests++;
    else if (!t.file.startsWith(SharedTests)) errors.push(`${t.file}: module: a core test of ${a.name} outside ${own} and ${testsOf(a)}: git mv it there and give its row in core/Tests.props that path (R25, R26)`);
  }
  const holderOf = (p) => liftable.filter((a) => p.startsWith(boat + a.home)).sort((x, y) => y.home.length - x.home.length)[0];
  for (const [p, text] of texts) {
    if (!p.endsWith('.cs') || !p.startsWith(boat) || !part.test(text)) continue;
    if (p.startsWith(SharedParts)) { errors.push(`${p}: module: a scene part in the shared ${SharedParts}, which holds only what every part is made with: move it into its module's Editor/ (R25)`); continue; }
    const holder = holderOf(p);
    if (!holder) continue;
    const dir = `${boat}${holder.home}Editor/`;
    if (!p.startsWith(dir)) errors.push(`${p}: module: a scene part of ${holder.name} outside its Editor/ folder (${dir}, R25)`);
    else if (!has.has(dir + PartsRef)) errors.push(`${p}: module: ${dir} has no ${PartsRef}, so its parts compile into ${holder.name} and not the Editor (R25)`);
    else counts.parts++;
  }
  const shared = [];
  for (const [p, text] of texts) {
    if (!p.endsWith('.cs') || !p.startsWith(boat) || !unityTest.test(text)) continue;
    if (p.startsWith(SharedTests)) { shared.push(p); continue; }
    const holder = holderOf(p);
    if (!holder) continue;
    if (!p.startsWith(testsOf(holder))) { errors.push(`${p}: module: a Unity test of ${holder.name} outside its Tests/ folder (${testsOf(holder)}, its own test assembly, R26)`); continue; }
    const row = coreRows.get(p);
    if (row && row !== holder) { errors.push(`${p}: module: in ${holder.name}'s Tests/ but its row in core/Tests.props runs it in ${row.name}'s project: move it to ${testsOf(row)} (R26)`); continue; }
    counts.unityTests++;
  }
  if (shared.length) {
    const amap = assemblyMap(map, plan);
    const cs = new Map([...texts].filter(([p]) => p.endsWith('.cs') && p.startsWith(boat)));
    const { refs } = csharpReferences(new Map(shared.map((p) => [p, texts.get(p)])), amap, indexTypes(cs));
    const order = plan.assemblies.map((a) => a.name);
    const movable = new Set([...liftable.map((a) => a.name), ...plan.assemblies.filter((a) => isTestAssembly(a.name) && cut.includes(a.name)).map((a) => a.name)]);
    for (const p of shared) {
      const to = new Set(refs.filter((r) => r.path === p && r.to).map((r) => r.to));
      const row = coreRows.get(p);
      const modules = [...to].filter((n) => liftable.some((a) => a.name === n));
      const stays = [...to].some((n) => !movable.has(n)) || (!row && modules.length === 0);
      if (stays) { counts.editorTests++; continue; }
      const into = row ?? liftable.find((a) => a.name === modules.sort((x, y) => order.indexOf(y) - order.indexOf(x))[0]);
      errors.push(`${p}: module: a Unity test naming only cut assemblies (${[...to].join(', ') || 'none'}): git mv it with its .meta into ${testsOf(into)}, ${into.name}'s own test assembly (R26)`);
    }
  }
  return { errors, counts, modules: cutRows.length };
}
