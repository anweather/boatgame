// Each cut module a folder one could lift out (R25, the user: "each one of these modules has its own claude.md file"): every cut assembly's folder holds its CLAUDE.md, its shaders (by tools/work/modules.txt's module of each .shader, .hlsl and .compute) in its Shaders/, its core tests (core/Tests.props's rows for its module) in core/Tests.<Module>/, and its scene parts in its Editor/ beside a Boat.Parts.asmref; no scene part lies in the shared Editor/Parts/. The Editor's own tests of a cut module stay in Editor/Tests/ until the Editor's tests are an assembly, and are counted.
import { readMap, moduleOf, boat } from './modules.mjs';
import { readPlan } from './assembly-plan.mjs';
import { readTests, projectName } from '../../lib/testprojects.mjs';

const shader = /\.(shader|hlsl|compute)$/;
const part = /\bclass\s+\w+\s*:\s*ScenePart\b/;
export const PartsRef = 'Boat.Parts.asmref';
export const SharedParts = boat + 'Editor/Parts/';

export function folderFindings({ paths, texts, mapText, testsText, cut }) {
  const map = readMap(mapText);
  const plan = readPlan(mapText, map);
  const cutRows = plan.assemblies.filter((a) => a.home && cut.includes(a.name));
  const homeOf = (module) => cutRows.find((a) => a.modules.includes(module));
  const has = new Set(paths);
  const errors = [];
  const counts = { claude: 0, shaders: 0, tests: 0, parts: 0, editorTests: 0 };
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
  for (const t of readTests(testsText)) {
    const a = homeOf(t.project);
    if (!a) continue;
    const own = `core/${projectName(t.project)}/`;
    if (t.file.startsWith(own)) counts.tests++;
    else if (t.file.startsWith(boat + 'Editor/Tests/')) counts.editorTests++;
    else errors.push(`${t.file}: module: a core test of ${a.name} outside ${own}: git mv it there and give its row in core/Tests.props that path (R25)`);
  }
  for (const [p, text] of texts) {
    if (!p.endsWith('.cs') || !p.startsWith(boat) || !part.test(text)) continue;
    if (p.startsWith(SharedParts)) { errors.push(`${p}: module: a scene part in the shared ${SharedParts}, which holds only what every part is made with: move it into its module's Editor/ (R25)`); continue; }
    const holder = cutRows.filter((a) => p.startsWith(boat + a.home)).sort((x, y) => y.home.length - x.home.length)[0];
    if (!holder) continue;
    const dir = `${boat}${holder.home}Editor/`;
    if (!p.startsWith(dir)) errors.push(`${p}: module: a scene part of ${holder.name} outside its Editor/ folder (${dir}, R25)`);
    else if (!has.has(dir + PartsRef)) errors.push(`${p}: module: ${dir} has no ${PartsRef}, so its parts compile into ${holder.name} and not the Editor (R25)`);
    else counts.parts++;
  }
  return { errors, counts, modules: cutRows.length };
}
