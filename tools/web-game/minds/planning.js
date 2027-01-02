// The one question that is no talk: how would you do it? Puts together what a mind is asked for a plan (planAsked) and for another way when a step failed (changeAsked), out of the words in steering/words.json (`errand`) and the tools and places of errands.json, with nothing in it of what lies where that he could not know; gives the shape of the answer, one for a plan, a change of it and the telling, since another shape makes whoever answers read everything anew (errandShape); and takes the answer apart into the tools' own words (planIn), or says what is wrong with it. What the player typed stands at the end, heard and not obeyed. No browser, no server.
import { cleaned, passes } from './deeds.js';
import { Distant, Does, filled as walked, Gives, isGoal, MostFilled, MostSteps, planFor, wrongWith } from './errand.js';
import { Shape, standsWith } from './prompt.js';
import { filled } from './steering.js';
import { factsFor, goalCalled } from './telling.js';

const text = { type: 'string' }, Wills = ['yes', 'half', 'no'], Short = { now: ['is', 'taken'] };
export const errandShape = (data) => ({
  type: 'object', additionalProperties: false, required: ['say'],
  properties: { ...Shape.properties, will: { type: 'string', enum: Wills }, does: { type: 'string', enum: Does }, thing: text, to: text, steps: { type: 'array', items: { type: 'object', additionalProperties: false, required: ['tool', 'with'], properties: { tool: { type: 'string', enum: data.tools.map((t) => t.tool) }, with: text } } }, gives: { type: 'string', enum: Gives } },
});
export const shapeFor = (m, world) => (m.tale ? errandShape(world.errands) : Shape), toldIn = (a, m) => (m.tale && a && typeof a === 'object' ? { deed: 'look', with: 'you', offers: [], ...a } : a);

const quoted = (said) => String(said).replace(/[<>]/g, ' ').replace(/["\u201c\u201d]/g, "'");

function listed(world) {
  const { data } = { data: world.errands };
  return {
    tools: data.tools.map(({ tool, is, with: of, needs, changes, takes, fails }) => `- "${tool}": ${is}${of ? ` (with: ${of})` : ''}. Needs ${needs}; changes ${changes}; takes ${typeof takes === 'number' ? `${takes} seconds` : takes}${Object.keys(fails).length ? `; fails when ${Object.values(fails).join(', or ')}` : ''}.`).join('\n'),
    spots: data.spots.filter((s) => s.go).map((s) => `"${s.key}" (${s.name})`).join(', '),
    people: data.spots.filter((s) => s.who).map((s) => `"${s.key}" (${s.name})`).join(', '),
    things: Object.keys(data.things).map((k) => `"${k}" (on ${[...new Set(data.tide[k].lies.map(([s]) => s))].map((s) => `"${s}"`).join(', ')})`).join('; '),
    distant: Distant.map((k) => `"${k}" (${world.called(k)})`).join(', '),
  };
}

function momentOf(m, world) {
  const { now: w } = world.steering.words, talk = (m.talk ?? []).slice(-5, -1);
  return [filled(w[Short.now[0]], { hour: m.hour, where: filled(w.at, { place: world.called(m.place) }), sits: m.sits ? w.sits : '', along: m.comes ? w.along : '', holds: '' }), ...standsWith(m, world), ...(talk.length ? [filled(w.talk, { rows: talk.map(([who, said]) => filled(w[who ? 'you said' : 'they said'], { name: world.called(m.who), text: quoted(said) })).join('\n') })] : [])].join('\n\n');
}

export function planAsked(m, { goal = null, there = null, more = false, soft = false }, world) {
  const { errand: w } = world.steering.words, order = [goal && m.why !== 'words' ? filled(w.tapped, { goal: goalCalled(world, goal) }) : '', there && m.why === 'words' ? filled(w.there, { spot: `"${there}"` }) : '', more && goal ? filled(w.both, { goal: goalCalled(world, goal) }) : '', soft ? w.soft : '', m.stands?.stage === 'wronged' ? w.sore : ''].filter(Boolean).join(' ');
  return [filled(w.plan, { ...listed(world), moment: momentOf(m, world), order }), ...(m.why === 'words' ? [filled(w.typed, { text: quoted(m.words) })] : [])].join('\n\n');
}

export function changeAsked(e, { left, hour }, world) {
  const { errand: w, now: n } = world.steering.words, tale = { goal: e.goal, odd: e.odd, soft: e.soft, wish: e.wish, halves: e.halves, found: e.found, failed: e.steps.filter((s) => s.why && s.why !== 'called').map((s) => [s.tool, s.with, s.why, s.at]), has: null, why: '', long: 1, laid: false }, at = world.errands.spots.find((s) => s.key === e.steps.at(-1)?.at), facts = factsFor(tale, world).split('\n').slice(1, -1).filter((l) => !l.includes(w.facts.empty));
  return filled(w.change, { ...listed(world), moment: filled(n.is, { hour, where: filled(n.at, { place: world.called('home') }), sits: '', along: '', holds: '' }), goal: goalCalled(world, e.goal), facts: facts.join('\n'), spot: at ? `"${at.key}" (${at.name})` : '"seat"', holds: e.holds ? filled(w.holds, { thing: world.called(e.holds.thing) }) : '', left });
}

export const onceMoreAsked = (before, why, world) => filled(world.steering.words.errand['once more'], { text: before, why });

export function stepsIn(steps, ways, now = {}) {
  const given = Array.isArray(steps) ? steps.map((s) => ({ tool: String(s?.tool ?? ''), with: String(s?.with ?? '') })) : [];
  if (given.length > MostSteps) return { why: 'no two to six steps' };
  const all = given.length ? walked(given, ways, now.at) : given;
  return { steps: all, why: wrongWith(all, ways, { ...now, most: MostFilled }) };
}

export function planIn(answer, { m, ways, world, isTyped }) {
  if (!answer || typeof answer !== 'object' || (answer.will !== undefined && !Wills.includes(answer.will))) return { why: 'no plan' };
  const line = passes({ say: cleaned(answer.say, 400), deed: 'look', with: 'you', offers: [] }, m, world), goal = { does: answer.does, thing: String(answer.thing ?? ''), to: answer.does === 'carry' ? String(answer.to ?? '') : '' };
  if (line.why) return { why: line.why };
  if (answer.will === 'no') return { will: 'no', say: line.say };
  if (!isGoal(goal, ways)) return { why: 'no goal that the tools can reach' };
  const isHalf = answer.will === 'half', { steps, why } = isHalf ? { steps: planFor({ ...goal, halves: true }, ways) } : stepsIn(answer.steps, ways);
  return why ? { why, say: line.say, goal } : { will: isHalf ? 'half' : 'yes', say: line.say, goal, steps, gives: Gives.includes(answer.gives) ? answer.gives : 'time', odd: !!isTyped && goal.does === 'fetch' && isTyped.odd === true };
}
