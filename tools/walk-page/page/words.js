// The words in the air, between the page and the game's own rules (WordsLaid.cs and WordsRoom.cs, D50, out of rules.js): how a line is broken into rows, how large a capital is, how long a line stays, where it finds room beside whoever says it and how it keeps that place. Here is only what hands the page's people, picture and measured words over to them, and what is the page's alone: a passer-by's name, and how much of the glow is needed over a picture whose light is not laid in plain sums. Nothing here needs a browser; letters.js draws by it, cloth.js too.
import { Color$, FaceNear$, PersonTurns$, Vector3$, WordsLaid$, WordsLaid_Line$, WordsRoom$, WordsView$ } from './rules.js';

export const Broad = 2.1, Faces = 12, soft = PersonTurns$.Soft, against = WordsLaid$.Against;
export const capitalAt = (far, tall, step = 0) => WordsLaid$.CapitalAt(far, tall, step), darkest = (letter, step) => WordsLaid$.Darkest(letter, step), lastsFor = (text, seconds) => WordsLaid$.Lasts(text, seconds);
export const lightOf = (r, g, b) => WordsLaid$.LightOf(Object.assign(Color$.fresh(), { r, g, b }));
export const needs = (behind, letter, step) => (behind <= darkest(letter, step) ? 0 : 1 - (darkest(letter, step) / behind) ** (1 / 2.2));

export const at3 = ([x, y, z]) => Object.assign(Vector3$.fresh(), { x, y, z });

export function faceOf(f) {
  const a = f.yaw + f.headYaw;
  return [f.head[0] + Math.sin(a) * 0.07 * f.size, f.head[1] - 0.06, f.head[2] + Math.cos(a) * 0.07 * f.size];
}

export const faceIs = (f) => Object.assign(FaceNear$.fresh(), { at: at3(faceOf(f)), size: f.size });

export const viewOf = ({ eye, f, r, u }, tall, aspect) => WordsView$.make_Vector3_Vector3_Vector3_Vector3_Single_Single(at3(eye), at3(f), at3(r), at3(u), tall, aspect);
export const faceIn = (view, f, more = WordsRoom$.FaceMore) => view.Box(at3(faceOf(f)), WordsRoom$.Face, f.size * more);
export const lineOf = (words, space) => Object.assign(WordsLaid_Line$.fresh(), { words: words.map((w) => w.text), wide: words.map((w) => w.wide), space });

export function bodyIn(view, { head, at, size }) {
  const low = Math.min(at?.[1] ?? head[1] - 1.5 * size, head[1] - 0.5 * size), high = head[1] - 0.15 * size, x = at ? (head[0] + at[0]) / 2 : head[0], z = at ? (head[2] + at[2]) / 2 : head[2];
  return Object.assign(view.Box(at3([x, (low + high) / 2, z]), WordsRoom$.Skull, size), { w: view.Box(at3([x, head[1] - 0.4 * size, z]), WordsRoom$.Skull, size * Broad).w, ...spanOf(view, [x, low, z], [x, high, z]), much: 0.6 });
}

function spanOf(view, low, high) {
  const [a, b] = [low, high].map((at) => view.Box(at3(at), WordsRoom$.Skull, 0.01).y);
  return { y: (a + b) / 2, h: Math.abs(b - a) / 2 };
}

const headIn = (view, { head, size }) => Object.assign(view.Box(at3(head), WordsRoom$.Skull, size), { much: 2 });

export function placed(l, { view, figure, faces, others, high, step, busy = null, above = false }, dt) {
  const chosenFor = `${view.aspect} ${step}`, isNew = !l.room || l.chosenFor !== chosenFor, room = (l.room ??= WordsRoom$.fresh()), head = above && headIn(view, figure), own = above ? [head, bodyIn(view, figure)].filter((b) => b.ahead > 0.12 && b.In(view.aspect)) : [], under = isNew && head ? [Object.assign(headIn(view, figure), { x: 0, w: 9, y: head.y + head.h - 5, h: 5, much: 1e-4 })] : [];
  l.chosenFor = chosenFor;
  const box = room.PlaceLine((l.line ??= lineOf(l.words, l.space)), high, view, faceIs(figure), [...faces, ...own, ...under, ...others.filter((b) => b.In(view.aspect))], step, dt, busy);
  return box && Object.assign(box, { em: room.em });
}

export const hung = (l, { w, h }, { view, figure, faces }, dt) => (l.room ??= WordsRoom$.fresh()).Hang(w, h, view, faceIs(figure), faces, dt);

const Known = { girl: 'A girl', boy: 'A boy' };
export function nameOf(v, who) {
  if (who?.name) return who.name;
  const bare = (v.figure?.frame?.name ?? '').replace(/^(bone|cap|chalk|cone|fjord|giant|hollow|home|hulks|peak|rookery|salt|stilt)-/, '').replace(/-/g, ' ');
  if (v.child || /child/.test(bare)) return Known[bare] ?? 'A child';
  return !bare ? 'Somebody' : `${/^[aeiou]/.test(bare) ? 'An' : 'A'} ${bare}`;
}
