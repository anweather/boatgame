// The rules by which a build leaves out shader forms the game never draws, as unity/Assets/Boat/Editor/FormsNeverMet.cs has them, for counting with no Unity (tools/measure/shader-forms.mjs): the same names in the same order (forms-never-met.test.mjs), each with which form is never met and which is drawn in its place. A form goes only where the one in its place is there.
const any = (f, words) => words.some((w) => f.has(w)), many = 'INSTANCING_ON', fades = 'STAND_IN_FADES', cliff = 'Boat/Broken Cliff';
const kinds = ['_ROCK_COLUMNS', '_ROCK_LAYERS', '_ROCK_GORGE', '_ROCK_GORGE_LAYERS', '_ROCK_PEAK', '_ROCK_STEM', '_ROCK_POOLS', '_ROCK_FLOWS', '_ROCK_KNOT', '_ROCK_FEET', '_ROCK_FEET_LAYERS', '_ROCK_FEET_KNOT', fades];
const wholeSky = ['SKY_HIGH_CLOUDS', 'SKY_CLEAR_EVENING', 'SKY_NO_STRIPES'], skies = ['SKY_FLUFF', 'SKY_LOW_SUN', 'SKY_SEA', 'SKY_COMBED', 'SKY_GLOW', 'SKY_HEAPS', 'SKY_ALL', 'SKY_MIXED'];
const boxes = ['SKY_KEPT', 'SKY_KEPT_RAYS', 'SKY_KEPT_STARS', 'SKY_KEPT_RAYS_STARS', 'SKY_STARS_HELD'], starred = ['SEA_ALL_STARS', 'SEA_ALL_STARS_LAMP', 'SEA_ALL_LOW'], seas = ['SEA_BLUE', 'SEA_TORN', 'SEA_GLOW', 'SEA_SILVER', 'SEA_ALL', ...starred];

const withoutHeaps = ['_ROCK_COLUMNS', '_ROCK_FEET', '_ROCK_FEET_LAYERS', '_ROCK_GORGE', '_ROCK_GORGE_LAYERS', '_ROCK_GMASSES', '_ROCK_PEAK', '_ROCK_STEM', '_ROCK_POOLS', '_ROCK_PAVED'];
export const rules = [
  { name: 'fog of another kind', never: (f) => !f.has('FOG_EXP2'), off: ['FOG_LINEAR', 'FOG_EXP'], on: ['FOG_EXP2'] },
  { name: "the sun's rings with a hard edge", never: (f) => f.has('_MAIN_LIGHT_SHADOWS_CASCADE') && ![...f].some((w) => w.startsWith('_SHADOWS_SOFT')), on: ['_SHADOWS_SOFT'] },
  { name: 'many in one draw with no sky in them', never: (f) => f.has('_ENVIRONMENTREFLECTIONS_OFF') && f.has(many), off: [many] },
  { name: 'a paved floor in rock of another kind', never: (f) => f.has('_ROCK_PAVED') && any(f, kinds), off: kinds },
  { name: "a mountain's cloud in front of one the sky passes behind", never: (f) => f.has('SKY_COAST') && f.has('SKY_MOUNTAIN'), off: ['SKY_COAST'] },
  { name: 'a new high cloud, evening or march in a sky without its looks', never: (f) => any(f, wholeSky) && !any(f, ['SKY_ALL', 'SKY_MIXED']), off: wholeSky },
  { name: 'a broken cliff many in one draw while it fades', shader: cliff, never: (f) => f.has(many) && f.has(fades), off: [many] },
  { name: 'a broken cliff many in one draw in rock with no loose stones', shader: cliff, where: '_ROCK_COLUMNS', never: (f) => f.has(many) && !f.has('_ROCK_COLUMNS'), off: [many] },
  { name: 'gravel by a stream where nothing lies near the eye', shader: 'Boat/Land', never: (f) => f.has('GRAVEL_STREAMS') && !any(f, ['LAND_UNDERFOOT', 'LAND_LEFT']), off: ['GRAVEL_STREAMS'] },
  { name: "a heap's grit in rock that has no such heap", shader: cliff, never: (f) => f.has('_HEAP_GRIT') && any(f, withoutHeaps), off: ['_HEAP_GRIT'] },
];

const always = (word) => ({ name: `a play build without ${word}`, never: (f) => !f.has(word), on: [word] }), instead = (word, by) => ({ name: `a play build with ${word}`, never: (f) => f.has(word), off: [word], on: [by] });
export const inPlay = [
  { name: "a play build's sky without its looks", where: 'SKY_ALL', never: (f) => !f.has('SKY_ALL'), off: skies, on: ['SKY_ALL'] },
  ...['SKY_NO_STRIPES', 'SKY_CLEAR_EVENING', 'SKY_HIGH_CLOUDS', 'LOW_HAZE'].map(always),
  instead('SKY_KEPT', 'SKY_KEPT_STARS'), instead('SKY_KEPT_RAYS', 'SKY_KEPT_RAYS_STARS'),
  { name: "a play build's march through the sky with every star as wide as a dot", where: 'SKY_STARS_HELD', never: (f) => !any(f, boxes), on: ['SKY_STARS_HELD'] },
  { name: "a play build's sea without the many stars", where: 'SEA_ALL_STARS', never: (f) => !any(f, starred), off: seas, on: ['SEA_ALL_STARS'] },
];

const keyOf = (words) => [...new Set(words)].filter(Boolean).sort().join(' ');

export function drawn(forms, shader, played = false) {
  const there = new Set(forms.map((f) => keyOf(f.split(' ')))), declared = new Set(forms.flatMap((f) => f.split(' '))), here = [...rules, ...(played ? inPlay : [])].filter((r) => (!r.shader || r.shader === shader) && (!r.where || declared.has(r.where)));
  return forms.filter((f) => { const words = new Set(f.split(' ').filter(Boolean)); return !here.some((r) => r.never(words) && there.has(keyOf([...[...words].filter((w) => !(r.off ?? []).includes(w)), ...(r.on ?? [])]))); });
}
