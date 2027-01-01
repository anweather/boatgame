// The jokes, written by hand (people.json, `jokes`: what each is about, the line itself, in `turn` what one expects and what comes instead, in `reply` what a player may say to it). Whoever asks for one gets one of them word for word, at once and with no mind asked; none comes twice to the same player before all of that person's were told, and then the one told longest ago; asked for one about something a fitting one comes first, and where there is none they say so and tell another (`jokeleads`: nothing on that, those are all told). What is said after it is a mind's again, which is told which joke it was and which comes next. No browser, no server.
const Themes = {
  hens: /\b(hens?|chickens?|chicks?|roosters?|eggs?)\b/i, birds: /\b(birds?|gulls?|seagulls?|parrots?)\b/i, fish: /\b(fish\w*|whales?|sharks?|catch)\b/i, boats: /\b(boats?|rafts?|canoes?|ships?|sail\w*|row\w*|oars?|captains?)\b/i, singing: /\b(sing\w*|songs?|music|verses?|voice)\b/i, knots: /\b(knots?|ropes?|tie|tying)\b/i, nets: /\b(nets?)\b/i,
  wife: /\b(wife|wives|marriage|married|niloth|nel|husbands? and wives)\b/i, husband: /\b(husbands?|marriage|married|neth|rar|sukir)\b/i, love: /\b(love|girls?|boys?|girlfriends?|boyfriends?|marriage)\b/i, old: /\b(old|age|zer|grandm\w*|grandp\w*)\b/i, children: /\b(children|child|kids?|school)\b/i,
  trees: /\b(trees?|palms?|climb\w*|falling|coconuts?|kas)\b/i, food: /\b(foods?|eat\w*|cook\w*|cakes?|breadfruit|coconuts?|supper|dinner|hungry)\b/i, sleep: /\b(sleep\w*|beds?|dreams?|snor\w*|mornings?|nights?)\b/i, weather: /\b(weather|rain\w*|wind\w*|storms?|sun)\b/i, water: /\b(water|sea|swim\w*|wet|drown\w*|waves?)\b/i, sea: /\b(sea|ocean)\b/i, depth: /\b(deep|depth)\b/i, rocks: /\b(rocks?|stones?|reefs?)\b/i,
  wood: /\b(wood|planks?|saws?)\b/i, work: /\b(work\w*|jobs?|build\w*)\b/i, feet: /\b(feet|foot|shoes?)\b/i, arms: /\b(arms?|hands?)\b/i, clothes: /\b(clothes|coats?|hats?|shirts?)\b/i, house: /\b(houses?|homes?|roofs?|huts?)\b/i, games: /\b(games?|shells?|cheat\w*)\b/i, walking: /\b(walk\w*)\b/i, carving: /\b(carv\w*|wood)\b/i, colour: /\b(colou?rs?|purple)\b/i,
  lanterns: /\b(lanterns?|lamps?|lights?)\b/i, moths: /\b(moths?|insects?|butterfl\w*)\b/i, pier: /\b(piers?|docks?)\b/i, glass: /\b(glass\w*|cups?|bottles?)\b/i, fire: /\b(fires?|hot|furnaces?)\b/i, mountain: /\b(mountains?|volcano\w*|smoke)\b/i,
};
export const About = Object.keys(Themes);

const Word = /\bjokes?\b/i, Laughs = /\bmake (me|us) laugh\b|\b(say|tell (me|us)|know|got|have)\b.*\bsomething funny\b|^(please )?be funny\b/i, Bare = /^(ok(ay)?,? |so,? |and |now |please |no,? |yes,? |well,? |hey,? )*((a|an|any|one|another|one more|more|some|the next|next) )?((good|better|best|new|short|other|different|funny|second|third|last) )?([a-z]+ )?jokes?\b(?!.*\b(is|was|are|were)\b)/i;
const Tells = /\b(tell|give|share|say|know|got|have|hear|want|need|like|love|try|another|one more|how about|what about)\b.*\bjokes?\b/i, Not = /\b(no more|no|enough|without|stop|hate|don'?t (tell|want|like|need|get|understand)|do not|didn'?t|did not|not (a|funny)) (\w+ ){0,3}jokes?\b|\b(that|this|the|your|my|last|first) (\w+ )?jokes?\b|\bjokes? (is|was|are|were|again)\b|\b(i|we)('ve| have| know| got|'ll| will| can| could)( \w+)? (got |tell |know |have )?(you |u )?(a|an|one|some|another)( \w+)? jokes?\b|\b(want|like|care) to (hear|know)\b|\b(shall|can|may|could|let) (i|me|we) tell\b|\bdo (you|u) (like|love|want|need)\b|\bexplain\b/i, Wishes = /\b(i|we)('d| would| want| need| wanna)\b.*\b(hear|like|love|want|need)\b/i, Best = /\b(your|the) (best|next|favou?rite|funniest|other|worst) jokes?\b/i;

const partsOf = (text) => String(text).split(/(?<=[.?!])\s+|\n+/).filter((p) => /\S/.test(p));
const isAsk = (part) => {
  const text = part.trim();
  if (Laughs.test(text)) return true;
  if (!Word.test(text)) return false;
  if (/\b(tell|give)\b.*\bjokes?\b/i.test(text) && Best.test(text)) return true;
  if (Not.test(text) && !(Wishes.test(text) && !/\b(don'?t|not|no more)\b/i.test(text))) return false;
  return Bare.test(text) || Tells.test(text);
};
export const asksForJoke = (text) => partsOf(text).some(isAsk);

const Another = /^(ok(ay)?,? |haha,? |good,? |no,? |yes,? |please,? )*((can you |could you |please )?(tell|give)( me| us)? |i want |know )?((another|one more)( one)?(,? please| then)?(,? (about|with|on) .*)?|(more|next|again)(,? please)?)\W*$/i;
export const wantsAnother = (text) => partsOf(text).some((p) => Another.test(p.trim()));

const Vague = /^(you|yourself|me|it|this|that|anything|something|whatever|everything|nothing|us|them)\b/i;
export function subjectOf(text) {
  const part = partsOf(text).find((p) => isAsk(p) || Another.test(p.trim())) ?? text, [, after] = /\b(?:about|with|on|of)\s+(?:the |a |an |some |your |my )?(.+?)\W*$/i.exec(part) ?? [], before = /\b([a-z]+) jokes?\b/i.exec(part)?.[1] ?? '', themesIn = (words) => About.filter((t) => Themes[t].test(words));
  if (after && !Vague.test(after)) return { themes: themesIn(after), named: true };
  const themes = themesIn(before);
  return { themes, named: themes.length > 0 };
}

const most = (joke, themes) => themes.filter((t) => joke.about.includes(t)).length;
export function nextOf(person, told = [], text = '') {
  const before = told.map((id) => person.jokes.find((j) => j.id === id)).filter(Boolean), fresh = person.jokes.filter((j) => !before.includes(j)), left = fresh.length ? fresh : before.slice(0, Math.ceil(before.length / 2)), { themes, named } = subjectOf(text), [first] = left;
  if (!named) return { joke: first, say: first.say };
  const fitting = left.filter((j) => most(j, themes)).sort((a, b) => most(b, themes) - most(a, themes))[0];
  if (fitting) return { joke: fitting, say: fitting.say };
  return { joke: first, say: `${person.jokeleads[person.jokes.some((j) => most(j, themes)) ? 1 : 0]} ${first.say}` };
}

export const jokeIn = (person, line) => person.jokes?.find((j) => line.endsWith(j.say)) ?? null;
export function justTold(m, world) {
  const person = world.people.get(m.who), own = (m.talk ?? []).filter(([who]) => who).slice(-3).reverse();
  for (const [, line] of own) if (jokeIn(person, line)) return jokeIn(person, line);
  return null;
}

const Goes = { morning: 'See you later.', day: 'See you later.', evening: 'See you tomorrow.', night: 'Good night.' };
export const offersUnder = (joke, hour) => [{ do: 'say', with: '', say: joke.reply }, { do: 'say', with: '', say: 'Another joke, please.' }, { do: 'leave', with: '', say: Goes[hour] ?? Goes.day }];

export function tellsJoke(m, world, told = []) {
  const text = m.why === 'words' ? m.words : m.why === 'said' ? m.chose?.say : '', person = world.people.get(m.who);
  if (!text || !person.jokes?.length || !asksForJoke(text)) return null;
  const { say, joke } = nextOf(person, told, text);
  return { deed: 'look', with: 'you', say, offers: offersUnder(joke, m.hour), by: 'jokes' };
}
export const adds = (told = [], joke) => [...told.filter((id) => id !== joke.id), joke.id];
