// What a player is to one of the people: worked out from what they did (rows of memory.js), from how they spoke to them (the tone a mind heard in typed words, off a short list: the game alone says what it is worth, little, and no more than so much a visit) and from whom they came with (a third of what that one did, less than what one does oneself, and sooner gone). Out of it comes one of five stages (stranger, known, relied, wronged, mended), and from the stage what one sees of it: how near they come, whether they leave off working, whether they turn away. The same deed pleases one and puts another off (`takes` in people.json). A wrong is mended by each one's own deed (`mends`) or a granted wish, and fades by itself; nothing the game needs hangs on any of it. No number is ever shown or told to a mind. No browser, no server.
const Hour = 3600e3, Day = 24 * Hour;
export const Tones = ['kind', 'plain', 'teasing', 'unkind'], Stages = ['stranger', 'known', 'relied', 'wronged', 'mended'], Wrongs = ['rude', 'left'], Share = 1 / 3;
export const Worth = { met: 0, carried: 1, hung: 1, sailed: 1, gave: 1, sat: 1, blew: 1, sawed: 1, pulled: 3, left: -2, rude: -3, heard: 0, saw: 0, told: 1, granted: 3, joked: 0, mended: 1, sorry: 0, sent: 0 };
const Tone = { kind: 0.5, plain: 0, teasing: 0, unkind: -1 }, Visit = 3 * Hour, Caps = { tone: { up: 1, down: -2, all: [-3, 2] }, company: { up: 1, down: -1, all: [-1, 1] } }, Fades = { deed: 7 * Day, tone: 4 * Day, company: 2 * Day }, Settles = Hour / 4, Relied = 5, Twice = 2, Stays = 1 * Day, Sour = -1.5;

const clamp = (v, lo, hi) => Math.max(lo, Math.min(hi, v)), round = (v) => Math.round(v * 100) / 100, left = (at, now, fades) => clamp(1 - Math.max(0, now - at) / fades, 0, 1);
export const worthOf = (person, what, thing = '') => person?.takes?.[`${what} ${thing}`.trim()]?.[0] ?? (person?.takes && Object.hasOwn(person.takes, what) ? person.takes[what][0] : Object.hasOwn(Worth, what) ? Worth[what] : 0);

function adds(was, much, cap, now) {
  const [all, visit, at] = was ?? [0, 0, 0], same = now - at < Visit, before = same ? visit : 0, next = clamp(before + much, cap.down, cap.up);
  return [round(clamp(all + next - before, ...cap.all)), round(next), now];
}

export function hearsTone(entry, tone, person, now) {
  const much = !Tones.includes(tone) ? 0 : (person?.takes?.[tone]?.[0] ?? Tone[tone]);
  return much ? { ...entry, tone: adds(entry?.tone, much, Caps.tone, now) } : (entry ?? {});
}

export function byCompany(entry, much, by, now) {
  return much ? { ...entry, company: [...adds(entry?.company, much * Share, Caps.company, now), by] } : (entry ?? {});
}

const freed = ({ company, ...rest }) => rest;
export const isFreedBy = (entry, what, much) => entry?.company?.[0] < 0 && (much > 0 || what === 'sat' || what === 'mended');
export const frees = freed;

export function regardOf(rows, worn = 0, entry = {}, person = null, now = Date.now(), isWith = () => true) {
  const mends = [...(person?.mends ?? []), 'mended', 'granted'], keyOf = (r) => `${r[2]} ${r[3]}`.trim(), isMend = (r) => mends.includes(r[2]) || mends.includes(keyOf(r)), wrong = rows.filter((r) => Wrongs.includes(r[2])).reduce((t, r) => Math.max(t, r[4]), 0), sour = (entry?.tone?.[0] ?? 0) * left(entry?.tone?.[2] ?? 0, now, Fades.tone) <= Sour ? entry.tone[2] : 0, last = Math.max(wrong && now - wrong < Fades.deed ? wrong : 0, sour), mended = rows.filter((r) => isMend(r) && r[4] >= Math.max(wrong, sour)).reduce((t, r) => Math.max(t, r[4]), 0), groups = new Map();
  let n = clamp(worn, -2, 3);
  for (const r of rows) {
    const much = worthOf(person, r[2], r[3]);
    if (much < 0 && !(Wrongs.includes(r[2]) && mended)) n += much * left(r[4], now, Fades.deed);
    if (much > 0) groups.set(keyOf(r), Math.min((groups.get(keyOf(r)) ?? 0) + much, much * Twice));
  }
  for (const much of groups.values()) n += much;
  const [tone = 0, , toneAt = 0] = entry?.tone ?? [];
  n += tone < 0 ? (mended ? 0 : tone * left(toneAt, now, Fades.tone)) : tone;
  const [much = 0, , at = 0, by = ''] = entry?.company ?? [], company = much < 0 && !isWith(by) ? 0 : much * left(at, now, Fades.company), met = rows.some((r) => r[2] !== 'saw' && (r[2] !== 'met' || now - r[4] > Settles)), hadWrong = (wrong || sour) && mended;
  n += company;
  const stage = last && !mended ? 'wronged' : hadWrong && now - mended < Stays ? 'mended' : n >= Relied ? 'relied' : met ? 'known' : 'stranger';
  const why = rows.findLast((r) => r[4] === wrong && now - wrong < Fades.deed && Wrongs.includes(r[2]))?.[2] ?? 'unkind', sorry = rows.some((r) => r[2] === 'sorry' && r[4] >= last);
  return { n: round(n), stage, ...(stage === 'wronged' ? { wrong: why, sorry } : {}), company: Math.abs(company) < 0.15 ? null : company < 0 ? 'bad' : 'good' };
}

const Manners = {
  stranger: { beside: 0, notices: 0, comes: 0, stops: true, turns: false, offers: false },
  known: { beside: 0, notices: 5.5, comes: 0, stops: true, turns: false, offers: true },
  relied: { beside: -0.5, notices: 9, comes: 1.7, stops: true, turns: false, offers: true },
  wronged: { beside: 1.5, notices: 0, comes: 0, stops: false, turns: true, offers: false },
  sorry: { beside: 0.7, notices: 0, comes: 0, stops: true, turns: false, offers: false },
  mended: { beside: 0, notices: 7.5, comes: 2.3, stops: true, turns: false, offers: false },
};
const Sorry = /\b(sorry|sorri|srr?y|soz|apologi[sz]e|apolog(y|ies)|forgive me|my fault|my bad|did(n'?t| not) mean (it|to|that)|take (it|that) back)\b/i, NotSorry = /\b(not|never|n'?t) (at all |really )?(sorry|sorri|srr?y|soz|going to apologi[sz]e)\b/i;
export const isSorry = (text = '') => Sorry.test(text) && !NotSorry.test(text);
export const moodOf = ({ stage, sorry }) => (stage === 'wronged' && sorry ? 'sorry' : stage);
export const mannersOf = (stage) => Manners[stage] ?? Manners.stranger;
