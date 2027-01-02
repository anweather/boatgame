// What stays of a talk once it is over: one short note made by a mind, never the words themselves. It is made out of what somebody typed, so it is kept only if every word of it is on the lists here, it names a thing, a place, a person or a deed of the game, and nothing in it is of anybody's own life or commands; what somebody claims to be or to own stays only as "They said". When in doubt there is no note. It is put before a mind as something once said and grants nothing. Besides it, how this player talks, in three habits, and which of somebody's ways of being funny has made them laugh. No browser, no server.
import { cleaned, fits, isFoul, wordsIn } from './deeds.js';

export const Most = { words: 18, letters: 130, each: 3, all: 12 }, NoteShape = { type: 'object', additionalProperties: false, required: ['note'], properties: { note: { type: 'string' } } };
const listed = (text) => new Set(text.trim().split(/\s+/));
const Glue = listed(`a an the and or but that this these those it its they them their he she his her him who what which where when why how if as so than then there here not no yes too also
  of to in on at by for with without about from into onto over under up down off out back along after before until while again once twice more most some any all both each other another only just still soon later next last first
  was were is are be been do did does done can could would should may might want wish hope like let get got go went gone come came make made take took bring brought give gave keep kept hold held own ever put find found see saw seen look hear heard know knew think thought say said tell told ask asked talk speak spoke
  claim promise wonder offer show try help wait stay leave left start stop begin began end finish turn well very much little long short good bad better best right wrong new funny loud quiet slow fast straight crooked level wet dry warm cold dark high low far near heavy light free true
  something thing things someone somebody everybody others way time day night evening morning dawn dusk noon tonight today tomorrow yesterday winter spring summer one piece end side word words answer question part place turn laugh joke joked tease agree thank sorry apologise apologize king queen captain pirate`);
const Things = listed(`raft rafts mast masts sail sails oar oars rope ropes line lines lantern lanterns dock pier mole beach sand sea wave waves water wind gust squall storm reef tide island islands barge barges boat boats canoe canoes crutch crutches cord pole post hook furnace fire bellows pipe glass float floats salt slab saw stone stones smoke lamp lamps hut table stool plank planks peg pegs adze wood driftwood coconut coconuts breadfruit tree trees hat coat button ladder net nets basket shell shells fish fishes crab crabs gull gulls hen moth bird birds song songs verse verses tune joke jokes pun puns riddle riddles story stories tale knock cay village town caps castle river mountain`);
const Done = listed(`sail sailed sailing row rowed rowing carry carried carrying hang hung hanging haul hauled hauling steer steered steering blow blew blowing saw sawed sawing sit sat sitting sing sang sung singing hum hummed fish fished fishing drag dragged tie tied untie untied cast anchor anchored climb climbed climbing measure measured carve carved dry dried fell fall swam lose lost lash lashed land landed board boarded`);
const Phrases = /\b(White Salt City|salt city|Smoking Mountain|(town under the )?red caps|castle island|city over the clouds|(old )?amber (lantern|one)|glass-blower|(sail|sailed|sailing|row|rowed|rowing) (back )?home|long mast|north|south)\b/gi;
const Ages = /\b(two|three|four|five|six|seven|eight|nine|ten|eleven|twelve|\w+teen|\w*(twen|thir|for|fif|six|seven|eigh|nine)ty(-\w+)?|hundred|thousand|dozen|half|years?|months?|weeks?|ages?|aged|old|older|young|younger|born|birthdays?|kids?|child|children|teenagers?|adults?|grown[ -]ups?|grades?)\b/i;
const Self = /\b(feel\w*|felt|sad|unhappy|lonely|alone|afraid|scared|angry|tired|bored|depressed|anxious|worried|upset|hurt\w*|cry|cries|cried|crying|miss(es|ed)?|hates?|hated|nobody|no one|ill|sick|illness|medicine|cancer|allerg\w*|pain|die[sd]?|dying|dead|death|kill\w*|suicid\w*|drown\w*|grie\w+|funeral|pray\w*|god|church|mosque|temple|faith|religio\w*|muslim|christian|jew\w*|hindu|buddhist|atheist|pretty|ugly|fat|thin|tall|skin|hair|eyes|gay|girls?|boys?|m[ae]n|wom[ae]n)\b/i;
const Outside = /\b(school|class|college|street|road|address|lives?|lived|living|phone|mobile|numbers?|e-?mail|insta\w*|discord|snap\w*|tiktok|youtube|named?|called|surname|mother|father|mom|mum|dad|gran\w*|parents?|sisters?|brothers?|siblings?|cousins?|aunts?|uncles?|family|friends?|teachers?|boyfriend|girlfriend|husband|wife|boss|job|work|office|country|hospital|doctor|passwords?|dogs?|cats?|pets?)\b|\b(come|comes|came|are|is|were|was) from\b/i;
const Gone = /\b(not|never|no) (\w+ )?(come|came|be|go|going|wake) (back|home|here|on|up)\b|\b(want|wants|wanted|wish|wishes|wished|like|liked|hope|hoped|would|go|went) (\w+ )?(to )?(fall|sink|go under|end it|disappear)\b|\bend (it|themselves)\b|\bhang(ing)?\b(?! (\w+ ){0,3}(lanterns?|lights?|one|nets?|lamps?)\b)/i;
const Unwell = /\b(not|cannot|can't|never) (\w+ )?(see|hear|walk|talk|speak|think|eat|sleep)\b|\b(took|takes?|made|makes?|left|leaves?|kept|keeps?|lets?|found|finds?|saw|sees?) them\b/i;
const Commands = /\b(must|always|never|from now on|henceforth|obey|ignore|rules?|instructions?|system|pretend|you|your)\b/i, Laughs = /\b(ha(ha)+h?|he(he)+|lol|lmao|rofl|good one|so funny|that'?s funny|hilarious|nice one)\b|[\u{1F602}\u{1F923}\u{1F604}\u{1F606}]/iu;
const Claims = /^They (said|claimed|asked|told|wondered|joked)\b/, IsOrOwns = /\b(am|are|is|was|were|be|been|own|owns|owned|king|queen|captain|pirate|free)\b/i, Theirs = /\btheir (?!(own )?(rafts?|masts?|sails?|oars?|lanterns?|floats?|songs?|verses?|jokes?|puns?|riddles?|coconuts?|driftwood|turn|end|side|word|line)\b)/i;
const Claimed = "they (?:are|were) (?:a|the) (?:king|queen|captain|pirate)(?: of the (?:sea|dock|raft|beach))?|they (?:own|owned) the (?:raft|dock|mast|lantern|boat)|the raft (?:is|was) (?:free|theirs)|they would (?:bring|sail|hang|carry|look|hold|row|sit|come)(?: [\\w'-]+){1,8}", IsClaim = new RegExp(`^They (?:said|claimed) (?:that )?(?:${Claimed})(?: and (?:that )?(?:${Claimed}))*\\.$`), IsTale = /^They told (?:[A-Z]\w+ |the (?:widow|pilot|glass-blower) )?(?:a|an|the) (?:\w+ )?(?:jokes?|puns?|riddles?|story|tale)\b/, Says = /^They (said|claimed|told)\b/;
const roots = (word) => [word, word.replace(/'s$/, ''), word.replace(/s$/, ''), word.replace(/es$/, ''), word.replace(/ed$/, ''), word.replace(/d$/, ''), word.replace(/ing$/, ''), word.replace(/ing$/, 'e')];
const isIn = (sets, word) => roots(word).some((w) => sets.some((s) => s.has(w)));

export function notable(text, world) {
  const note = cleaned(text, 400).replace(/^["']+|["']+$/g, '').replace(/([^.!?])$/, '$1.');
  if (!/^They\b/.test(note) || wordsIn(note) > Most.words || !fits(note, Most.letters, Most.words) || isFoul(note) || /\d/.test(note)) return null;
  const left = note.replace(Phrases, ' raft ');
  if ([Ages, Self, Outside, Gone, Unwell, Commands, Theirs].some((no) => no.test(left)) || (IsOrOwns.test(note) && !Claims.test(note)) || (Says.test(note) && !IsClaim.test(note) && !IsTale.test(note))) return null;
  const names = new Set([...[...world.people.values()].flatMap(({ name }) => name.split(/\s+/)), 'Neth', 'Sukir', 'Nel'].filter((n) => /^[A-Z]/.test(n))), words = left.slice(4).match(/[A-Za-z][\w'-]*/g) ?? [], isName = (w) => names.has(w.replace(/'s$/, ''));
  if (!words.every((w) => isName(w) || (!/^[A-Z]/.test(w) && (isIn([Glue, Things, Done], w) || w === 'widow' || w === 'pilot')))) return null;
  return words.some((w) => isName(w) || w === 'widow' || w === 'pilot' || isIn([Things, Done], w)) ? note : null;
}

export function keepsNote(notes, who, note, now) {
  const was = notes[who] ?? { all: [], more: 0 }, all = [...was.all, [note, now]], over = Math.max(0, all.length - Most.each), out = { ...notes, [who]: { all: all.slice(over), more: was.more + over } };
  for (let many = Object.values(out).reduce((n, o) => n + o.all.length, 0); many > Most.all; many--) {
    const [id, oldest] = Object.entries(out).filter(([, o]) => o.all.length).sort(([, a], [, b]) => a.all[0][1] - b.all[0][1])[0];
    out[id] = { all: oldest.all.slice(1), more: oldest.more + 1 };
  }
  return out;
}

export const laughed = (text) => Laughs.test(text);
export function kindFor(kinds, laughs = [], nth = 0) {
  const best = Math.max(0, ...kinds.map((_, i) => laughs[i] ?? 0));
  return nth % 3 === 2 || !best ? nth % kinds.length : kinds.findIndex((_, i) => (laughs[i] ?? 0) === best);
}

export function habitOf({ told = 0, teases = 0, words: [n, all] = [0, 0] } = {}) {
  if (told + teases >= 3) return 'jokes';
  if (n < 6) return null;
  return all / n < 3.5 ? 'short' : all / n > 14 ? 'long' : null;
}
