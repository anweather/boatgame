// The recordings of the shaders' forms joined (#1816, unity/docs/first-met.md): the plain game's chapters first in their order, each without the pipeline states an earlier one holds, then what the same chapters have besides with the new switches on, in files of their own that come last (their number and NewAfter, the name and -new), so that no state is made twice and none of the second pass is waited for by the first; and last of all, in one file, what the cities no new game meets ask for besides, each recorded in a scene of its own. Unity's files are JSON whose numbers go past what JavaScript holds, so a number is carried as it is written.
import { readForms } from './firstmet.mjs';

export const newAfter = 20, scenesFile = '40-scenes';

const carry = '#';
const numbered = (text) => text.replace(/"(?:\\.|[^"\\])*"|-?\d[\d.eE+-]*/g, (m) => (m[0] === '"' ? m : `"${carry}${m}"`));
export const read = (text) => JSON.parse(numbered(text));
export const written = (value) => `${JSON.stringify(value, null, 4).replace(new RegExp(`"${carry}(-?\\d[\\d.eE+-]*)"`, 'g'), '$1')}\n`;

const formOf = (v) => [v.shaderAssetGUID, v.shaderAssetLocalIdentifierInFile, v.shaderName, v.subShaderIndex, v.passIndex, v.keywordNames.split(' ').filter(Boolean).sort().join(' ')].join('|');
const shared = [['m_VertexLayoutInfoMap', 'vertexLayout'], ['m_RenderPassInfoMap', 'renderPass'], ['m_RenderStateMap', 'renderState']];

export function without(recording, had) {
  const variants = [];
  for (const entry of recording.m_VariantInfoMap) {
    const form = formOf(entry.second), first = !had.has(form), states = had.get(form) ?? new Set(), more = entry.second.graphicsStateInfoSet.filter((s) => !states.has(JSON.stringify(s)));
    had.set(form, states);
    for (const s of more) states.add(JSON.stringify(s));
    if (first || more.length) variants.push({ ...entry, second: { ...entry.second, graphicsStateInfoSet: more } });
  }
  const used = variants.flatMap((v) => v.second.graphicsStateInfoSet), out = { ...recording, m_VariantInfoMap: variants };
  for (const [map, by] of shared) if (recording[map]) { const kept = new Set(used.map((s) => s[by])); out[map] = recording[map].filter((e) => kept.has(e.first)); }
  return out;
}

export const statesIn = (recording) => recording.m_VariantInfoMap.reduce((n, v) => n + v.second.graphicsStateInfoSet.length, 0);

const besides = (list, had) => list.split('\n').filter((line) => line && !line.startsWith('#') && !had.has(readForms(line)[0].key));

function together(recordings) {
  const out = { ...recordings[0], m_VariantInfoMap: recordings.flatMap((r) => r.m_VariantInfoMap) };
  for (const [map] of shared) if (recordings.some((r) => r[map])) out[map] = [...new Map(recordings.flatMap((r) => r[map] ?? []).map((e) => [e.first, e])).values()];
  return out;
}

export function joined(plain, fresh, scenes = []) {
  const had = new Map(), said = new Set(), out = [];
  for (const { file, states, list } of plain) {
    const left = without(read(states), had);
    for (const f of readForms(list)) said.add(f.key);
    out.push({ file, states: left.m_VariantInfoMap.length ? written(left) : null, list, forms: left.m_VariantInfoMap.length, made: statesIn(left) });
  }
  for (const { file, states, list } of fresh) {
    const left = without(read(states), had), [, number, name] = /^(\d+)-(.*)$/.exec(file), more = besides(list, said);
    for (const line of more) said.add(readForms(line)[0].key);
    if (!left.m_VariantInfoMap.length) continue;
    const as = `${Number(number) + newAfter}-${name}-new`;
    out.push({ file: as, states: written(left), list: `# ${as}: what the game has besides with the new switches on (forms.mjs)\n${more.join('\n')}\n`, forms: left.m_VariantInfoMap.length, made: statesIn(left) });
  }
  const more = [], lefts = [];
  for (const { file, states, list } of scenes) {
    const left = without(read(states), had), lines = besides(list, said);
    for (const line of lines) said.add(readForms(line)[0].key);
    more.push(...lines);
    if (left.m_VariantInfoMap.length) lefts.push(left);
    out.push({ file, states: null, list: null, forms: left.m_VariantInfoMap.length, made: statesIn(left), besides: lines });
  }
  if (lefts.length) {
    const all = together(lefts);
    out.push({ file: scenesFile, states: written(all), list: `# ${scenesFile}: what the cities in scenes of their own ask for besides (forms.mjs)\n${more.join('\n')}\n`, forms: all.m_VariantInfoMap.length, made: statesIn(all) });
  }
  return out;
}
