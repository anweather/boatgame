// The words in the air, between the page and the game's own rules (WordsLaid.cs and WordsRoom.cs, D50, out of rules.js): how a line is broken into rows, how large a capital is, how long a line stays, where it finds room beside whoever says it and how it keeps that place. Here is only what hands the page's people, picture and measured words over to them, and what is the page's alone: a passer-by's name, and how much of the glow is needed over a picture whose light is not laid in plain sums. Nothing here needs a browser; letters.js draws by it, cloth.js too.
import { Color$, FaceNear$, PersonTurns$, Vector3$, WordsLaid$, WordsLaid_Line$, WordsRoom$, WordsView$ } from './rules.js';

export const { LineHigh: Row, CapitalLeast: Least, CapitalMost: Most, Sizes: Steps, Contrast, Against: against } = WordsLaid$, Faces = 12, soft = PersonTurns$.Soft;
export const capitalAt = (far, tall, step = 0) => WordsLaid$.CapitalAt(far, tall, step), darkest = (letter, step) => WordsLaid$.Darkest(letter, step), lastsFor = (text, seconds) => WordsLaid$.Lasts(text, seconds);
export const lightOf = (r, g, b) => WordsLaid$.LightOf(Object.assign(Color$.fresh(), { r, g, b }));
export const needs = (behind, letter, step) => (behind <= darkest(letter, step) ? 0 : 1 - (darkest(letter, step) / behind) ** (1 / 2.2));

const at3 = ([x, y, z]) => Object.assign(Vector3$.fresh(), { x, y, z });

export function faceOf(f) {
  const a = f.yaw + f.headYaw;
  return [f.head[0] + Math.sin(a) * 0.07 * f.size, f.head[1] - 0.06, f.head[2] + Math.cos(a) * 0.07 * f.size];
}

const faceIs = (f, more = 1) => Object.assign(FaceNear$.fresh(), { at: at3(faceOf(f)), size: f.size * more });

export const viewOf = ({ eye, f, r, u }, tall, aspect) => WordsView$.make_Vector3_Vector3_Vector3_Vector3_Single_Single(at3(eye), at3(f), at3(r), at3(u), tall, aspect);
export const faceIn = (view, f, more = WordsRoom$.FaceMore) => view.Box(at3(faceOf(f)), WordsRoom$.Face, f.size * more);
export const lineOf = (words, space) => Object.assign(WordsLaid_Line$.fresh(), { words: words.map((w) => w.text), wide: words.map((w) => w.wide), space });

export function placed(l, { view, figure, faces, others, high, step, busy = null }, dt) {
  const room = (l.room ??= WordsRoom$.fresh()), box = room.PlaceLine((l.line ??= lineOf(l.words, l.space)), high, view, faceIs(figure), [...faces, ...others.filter((b) => b.In(view.aspect))], step, dt, busy);
  return box && Object.assign(box, { em: room.em });
}

export const hung = (l, { w, h }, { view, figure, faces }, dt) => (l.room ??= WordsRoom$.fresh()).Hang(w, h, view, faceIs(figure), faces, dt);

const Known = { girl: 'A girl', boy: 'A boy' };
export function nameOf(v, who) {
  if (who?.name) return who.name;
  const bare = (v.figure?.frame?.name ?? '').replace(/^(bone|cap|chalk|cone|fjord|giant|home|hulks|rookery|salt|stilt)-/, '').replace(/-/g, ' ');
  if (v.child || /child/.test(bare)) return Known[bare] ?? 'A child';
  return !bare ? 'Somebody' : `${/^[aeiou]/.test(bare) ? 'An' : 'A'} ${bare}`;
}
