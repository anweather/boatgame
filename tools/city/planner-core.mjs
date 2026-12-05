// The paper map's own logic (tools/city/planner.html, its script "planner-core") taken out of the page for Node: the PNG reader, the ground, the layout's save format and the checks, the same code the page runs.
import { readFileSync } from 'node:fs';
import path from 'node:path';
import vm from 'node:vm';
import { fileURLToPath } from 'node:url';

const here = path.dirname(fileURLToPath(import.meta.url));

export function plannerCore(file = path.join(here, 'planner.html')) {
  const html = readFileSync(file, 'utf8');
  const m = /<script id="planner-core">([\s\S]*?)<\/script>/.exec(html);
  if (!m) throw new Error(`${file} holds no planner-core script`);
  const ctx = { Blob, Response, DecompressionStream };
  vm.createContext(ctx);
  vm.runInContext(m[1], ctx);
  return ctx.PlannerCore;
}

export async function loadExport(folder, C = plannerCore()) {
  const read = (f) => JSON.parse(readFileSync(path.join(folder, f), 'utf8'));
  const island = read('island.json');
  const rules = read('rules.json');
  const plan = read('plan.json');
  const bare = C.makeGround(island, await C.decodePng(new Uint8Array(readFileSync(path.join(folder, island.heights.file)))));
  const today = C.makeGround(island, await C.decodePng(new Uint8Array(readFileSync(path.join(folder, island.heights.today)))));
  return { island, rules, plan, bare, today };
}
