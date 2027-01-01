// What kind of thing somebody typed: some fifty kinds of what people say first to a person in a game (a joke, where am I, what do I do, can you hear me, another tongue, no word at all), known by its words alone, each with its lines in people.json (`lines.typed`). What is asked goes before what is only said beside it (Beside), and of several sentences the last one counts. It also says whether a sentence asks for something that may take more words: a joke, a story, an answer, or more of what was asked for before (wantsMore). No browser, no server.
const Kinds = [
  ['missed', /\b(did(n'?t| not)|not) answer(ing)?\b|\bnot what i (asked|said|meant)\b|\bwrong answer\b|\banswer (my|the) question\b/i],
  ['again', /\b(say (that|it) again|repeat (that|it)|what did you (just )?say|come again|once more please)\b/i],
  ['hear', /\b(can|do|did) (you|u) (even )?(hear|listen|read|understand) (me|this|what)\b|\b(are|r) (you|u) (there|listening|awake|alive|working|broken|deaf|asleep)\b|\b(any(body|one)) (there|home)\b|^hello\s*\?+$|\bwhy (don'?t|dont|won'?t|wont|do(es)?n'?t|aren'?t|arent|are|do|did) (you|u|he|she) (not |n'?t )?(answer\w*|talk\w*|respond\w*|speak\w*|say\w*|silent|quiet|ignor\w*)\b|\b(answer|talk to|speak to) me\b|\bsay something\b|\bignor(e|ing) me\b|\bdo(es)? (this|it) work\b/i],
  ['grief', /\b(died|passed away|funeral|cancer|depressed|broke up|(want|going) to die)\b|\bi miss \w+|\b(bad|awful|terrible|hard|horrible) (day|week|year|time)\b|\bi('?m| am)( so| very)? (sad|lonely|alone|crying)\b/i],
  ['feast', /\b(happy|merry) (new year|christmas|birthday|holidays?|easter|halloween)\b|\b(birthday|christmas|new year'?s?( eve)?)\b/i],
  ['knock', /\bknock,? knock\b/i],
  ['joke', /\b(jokes?|riddles?|puns?|make me laugh|something funny|be funny)\b/i],
  ['story', /\b(tell|know|have|got|hear)\b.*\b(story|stories|tales?)\b|^(a )?story\b/i],
  ['marry', /\bmarry me\b|\b(be|date) my (wife|husband|girlfriend|boyfriend)\b|\bdate me\b|\bgo out with me\b/i],
  ['like', /\b(do|don'?t|did|will) (you|u) (like|love|trust|hate|miss|care about) (me|us)\b|\b(are we|be my|be) (best )?friends?\b/i],
  ['friend', /\bmy (friends?|buddy|mate|brother|sister|wife|husband|girlfriend|boyfriend)\b|\b(a|another) (friend|second player|player)\b|\bmultiplayer\b/i],
  ['love', /\b(i|we) (really |do )?(love|adore|like|fancy) (you|u)\b|\b(kiss|hug) me\b|\b(can i|give me a) (kiss|hug)\b|\b(you'?re|you are|ur) (so |very |really )?(hot|cute|sexy|handsome|pretty|beautiful)\b/i],
  ['funny', /\b(you'?re|you are|that'?s|that was|ur|very|so) (so |very |really )?(funny|hilarious)\b|^(good|nice) one\b/i],
  ['age', /\bhow old\b|\byour age\b|\bwhen (were|was) you born\b/i],
  ['who', /\bwho (are|r) (you|u)\b|\bwho'?s there\b|\byour names?\b|\b(what'?s|what is|and) yours\b|\babout (yourself|you)\b|^what are (you|u)\W*$|^and you\W*$|\bintroduce yourself\b/i],
  ['kids', /\b(your|have|any|got) (\w+ )?(kids?|children|child|son|daughter|baby|family|parents?|mother|father|mum|mom|dad|brothers?|sisters?)\b/i],
  ['married', /\b(married|single|your (wife|husband|girlfriend|boyfriend|partner))\b|\bhave a (wife|husband|girlfriend|boyfriend|partner)\b/i],
  ['doing', /\bwhat('?re| are| r)? (you|u) (doing|up to|making|working on)\b|\bwhat do (you|u) do\b|\byour job\b/i],
  ['place', /\bwhere (am i|are we|is this)\b|\bwhat('?s| is) this (place|island|town|village|city)\b|\bwhat (place|island|town|village) is (this|it)\b|\bname of (this|the) (place|island|town|village)\b|\btell me about (this|the) (place|island|town|village)\b/i],
  ['made', /\b(who|how|when) (made|built|created|wrote|programmed|designed)\b.*\b(this|you|game|it)\b|\bwho (made|created|programmed) (you|this)\b|\b(what|which) (kind of |sort of )?game\b|\bis (this|it) (just |only )?a (game|dream|simulation)\b|\b(unity|developers?|devs?|glitch\w*|bugs?|bugged|lag\w*|fps|graphics)\b/i],
  ['teach', /\b(teach|show|learn) (me |us |to )?(how )?(to )?(row|sail|sing|fish|swim|climb|listen|something|it)\b/i],
  ['going', /\bwhere (are|should|shall|do|will|can|could) (we|you|u|i) (going|go|headed|heading|sail|travel)\b|\bwhen (do|are|will|can) (we|you) (leave|leaving|go|going|sail|start)\b|\b(other|more|what|which) (islands?|places)\b/i],
  ['far', /\bhow (far|long)\b|\bis (it|that) (very |so )?far\b/i],
  ['new', /\bnew here\b|\bjust (woke|arrived|landed|got here|came|started)\b|\bfirst (time|day)\b|\bi (woke|washed|landed|arrived)\b|\bi('?m| am) (a )?(stranger|shipwrecked|castaway)\b/i],
  ['wet', /\bi (just )?(fell|jumped|slipped)\b|\bi('?m| am) (all |so )?(wet|soaked)\b/i],
  ['fear', /\b(are|r|do|did|were) (you|u) (ever )?(afraid|scared|frightened|fear)\b|\bwhat (are|do|scares) (you|u) ?(afraid|scared|fear)?\b.*\b(afraid|scared|fear)\b|\bscares you\b/i],
  ['trust', /\btrust\b|\b(are|r) (you|u) (lying|honest|serious|joking|kidding|sure)\b|\b(liar|lie|lying)\b|\bis (that|it) true\b|^really\W*$/i],
  ['gift', /\b(want|like) (a|an|some|this|one|my)\b.*\?|\bi (brought|have|got|made|found) (you )?(a|an|some|something|this)\b|\bhere (you go|you are|take)\b|\b(gift|present)\b|\bfor you\b|^take (this|it)\b/i],
  ['sail', /\bhow (do|can|does|should|to|would) ?(i|we|one|you)? ?(sail|steer|row|use the (raft|oar|sail)|move the raft|drive|get on|board|get (on|aboard))\b|\bhow does the (raft|sail|oar)\b|\bcan i (steer|row|sail)\b/i],
  ['todo', /\bwhat (do|should|can|must|could|shall|would|am|are) (i|we) (to )?(do|supposed|try|see)\b|\bwhat('?s| is) (the |there |my )?(goal|point|aim|mission|task|objective|to do|next)\b|^(so |and )?(now what|what now|what next|and now)\W*$|\bhow (do|does|can) (i|we|this|one|you) (play|work|win|start|begin)\b|\bwhere (do|should|can|shall|could) (i|we) (go|start|begin)\b|\b(instructions?|tutorial|controls)\b/i],
  ['lost', /\b(i'?m|i am|im|we'?re|we are) (\w+ )?(lost|stuck|trapped)\b|\bi (can'?t|cannot|cant) (move|walk|get|find|see|turn)\b|\bhow (do|can) (i|we) (get|go) (back|home|out|down|up|there)\b|\bwhich way\b/i],
  ['help', /^(please )?(help|sos)\b(?!.*\b(you|him|her)\b)|\b(i|we) need (some |your )?help\b|\b(can|could|will|would) (you|u) help\b|\bhelp me\b/i],
  ['hungry', /\b(hungry|starving|thirsty|foods?|breakfast|lunch|dinner|supper|snacks?|something to (eat|drink)|to eat|to drink|beer|wine|water to)\b|\b(do|can) (you|we|i) (eat|drink|cook)\b/i],
  ['treasure', /\b(treasures?|gold|money|coins?|loot|rich|buy|sell|shop|trade|cost|price|diamonds?)\b/i],
  ['danger', /\b(sharks?|monsters?|dangerous|danger|safe|creatures?|kraken|pirates?|ghosts?|zombies?|attack|fight|weapons?|guns?|swords?|enem(y|ies)|die|dead|drown|kill (?!you))\b/i],
  ['swim', /\b(can|do|could|did) (you|i|we|u) (swim|dive)\b|\bswim\b/i],
  ['life', /\b(meaning|purpose|sense|point) of (life|it all|everything)\b|\bwhy (are we|am i|are you) (all )?here\b|\b(god|heaven|religion|afterlife)\b|\bare (you|u) (happy|free)\b/i],
  ['weather', /\b(weather|rain\w*|storms?|stormy|windy|sunny|foggy|thunder|forecast)\b|\b(how|where)('?s| is) the wind\b/i],
  ['time', /\bwhat('?s| is) the (time|date|day)\b|\bwhat (time|day|hour|year|month|date)\b|\bhow late\b/i],
  ['everyone', /\bwhere('?s| is| are) (every(one|body)|(the )?(others|people))\b|\bwho else\b|\b(any(one|body)|people) else\b|\bother people\b|\bwho (all )?lives here\b|\bhow many people\b|\bare (you|we|u) alone\b/i],
  ['favourite', /\bfavou?rites?\b|\bwhat do (you|u) (like|love|enjoy)\b/i],
  ['asks', /\bwhat (do|would|did|is it) (you|u) (want|need|wish|like)( for)?\b|\b(do|did) (you|u) (need|want) (something|anything)\b|\banything (you|i can)\b/i],
  ['secret', /\b(secrets?|hiding|hidden|what are you not)\b/i],
  ['from', /\bwhere (are|r|do|did) (you|u) (come )?(from|live)\b|\b(which|what|where)('?s| is)? (is )?your (house|hut|home)\b/i],
  ['known', /\b(do|don'?t) (you|u) (know|remember|recogni[sz]e) (me|us|who i am)\b|\bwho am i\b|\bhave we met\b|\bwhat('?s| is) my name\b/i],
  ['play', /\b(play (with me|a game|something)|do a trick|dance|can (you|u) (jump|dance)|let'?s (play|dance))\b/i],
  ['give', /\b(can|may|could) (i|we) (have|get|take|borrow)\b|\b(give|lend|bring|hand) me\b|\bi want your\b/i],
  ['animals', /\b(hens?|chickens?|chicks?|cats?|dogs?|birds?|gulls?|animals?|goats?|pigs?|pets?)\b/i],
  ['look', /^(look|see|watch)\b|\b(did|do|can) (you|u) see\b/i],
  ['opinion', /\bwhat do (you|u) think\b|\byour opinion\b|\bwhat('?s| is) better\b/i],
  ['sleep', /\b(do|did|can|where do|when do) (you|u) (sleep|dream|rest)\b|\bgood night'?s\b/i],
  ['world', /\b(phones?|internet|wi-?fi|television|tv|covid|trump|biden|president|america|usa|england|germany|europe|football|soccer|netflix|google|you ?tube|tik ?tok|instagram|facebook|minecraft|fortnite|movies?|elections?|politics|war|pizza|cars?|trains?|planes?|earth)\b/i],
  ['bored', /\b(bored|boring|nothing to do|dull|hate (this|it))\b/i],
  ['sing', /\b(sing|songs?|music)\b/i],
  ['quiet', /\b(stop (it|that|talking|singing)|be quiet|leave me alone|go away|hush|silence)\b|^stop\b/i],
  ['sum', /^\W*\d+\s*([-+*x/:]|plus|minus|times)\s*\d+|\bwhat('?s| is) \d+|\bcount to\b|\bsquare root\b/i],
  ['yes', /^(yes|yeah|yep|yup|sure|of course|definitely|yea|aye)( please)?\W*$/i],
  ['no', /^(no|nope|nah|never|no way|not really)( thanks?| thank you)?\W*$/i],
  ['why', /^(but |and )?(why|how come|why not|why is that|how so)( not)?\W*$|^why\b/i],
  ['huh', /^(what|huh|pardon|eh|hm+|um+|sorry)\s*\?+$|^what$|^huh$|^\?+$|\bwhat do you mean\b|\bwhat does (that|it) mean\b|\bi (do not|don'?t|dont) (understand|get it|know what)\b|\b(makes?|made) no sense\b/i],
  ['noise', /^(test\w*|testing.*|[^a-z\d\u00c0-\uffff]+|\d+)$/i],
], Beside = [
  ['laugh', /\b(a*(ha){2,}h?|(he){2,}|lo+l|lmao|rofl)\b/i],
  ['bye', /^(ok |okay |well |thanks |thank you )?(bye|goodbye|good ?bye|see (you|ya)|cya|farewell|good ?night|take care|ciao)\b|\b(i|we) (have to|need to|must|gotta) (go|leave)\b|\bgotta go\b|\bbye\b/i],
  ['ok', /^(ok|okay|k|fine|all ?right|cool|nice|good|great|wow|oh|i see|got it|interesting|hm+|ah+|amazing|awesome|deal|idk|i don'?t know|dunno|never ?mind|whatever|nothing)\W*$/i],
];
const Tongues = /\b(hola|como|est[aá]s?|qu[eéi]|buenos|buenas|gracias|por favor|donde|quien|eres|bonjour|bonsoir|salut|merci|comment|est-ce|vous|je|suis|o[uù] est|wie|geht|dir|bist|ist|ich|nicht|guten|danke|bitte|wer|wo|was|hallo|ciao|come stai|grazie|sono|dove|buongiorno|ol[aá]|obrigado|voc[eê]|tudo bem|hej|hvordan|tack|hoe gaat|konnichiwa|arigato|merhaba|nasil|czesc|dzien|privet|kak|namaste|salam|ni hao)\b/gi, Ours = /\b(the|you|are|is|a|i|to|do|what|how|where|who|and|of|me|my|in|it|can|this)\b/gi, Greets = /^(hallo|hola|ciao|salut|bonjour)\W*$/i;
const Sure = /^(ok|hi|hey|yo|no|hm+|sh+|psst|mhm|brb|omg|idk|wtf|btw|thx|pls|plz|ty|np|gg|ppl|tmrw|lol)$/i;

export const ofAnotherTongue = (text) => {
  const letters = text.match(/\p{L}/gu) ?? [], far = letters.filter((c) => !/[a-z\u00c0-\u024f]/i.test(c)).length, theirs = (text.match(Tongues) ?? []).length, words = text.split(/\s+/).filter(Boolean).length;
  return (letters.length > 0 && far > letters.length / 2) || Greets.test(text.trim()) || (theirs > 0 && theirs >= words / 3 && theirs > (text.match(Ours) ?? []).length);
};

export const isNoise = (text) => {
  const words = text.toLowerCase().split(/[^a-z']+/).filter(Boolean);
  return !words.length ? !/\p{L}/u.test(text) : words.every((w) => !Sure.test(w) && (/(.)\1{3,}/.test(w) || (w.length > 2 && !/[aeiouy]/.test(w)) || /[^aeiouy']{6,}|asdf|sdfg|dfgh|qwer|wert|zxcv|hjkl/.test(w)));
};

const of = (list, text) => list.find(([, how]) => how.test(text))?.[0] ?? '';
const Named = /\b(speak|talk|understand|know|say)\b.*\b(english|german|deutsch|french|francais|spanish|espa[nñ]ol|italian|chinese|japanese|russian|language|languages)\b|\b(deutsch|fran[cç]ais|espa[nñ]ol)\b/i;
export const partsOf = (text) => text.split(/(?<=[.?!])\s+/).filter((p) => /\S/.test(p)).reverse();
export const kindOf = (text) => (ofAnotherTongue(text) || Named.test(text) ? 'tongue' : of(Kinds, text.trim()) || (isNoise(text) ? 'noise' : ''));
export const Asks = /\?|^(who|whose|what|which|where|why|how|when|is|are|do|does|did|can|could|will|would|should|have|has|any|tell|show|explain|describe)\b/i;
const Shortened = /^(who|what|where|when|how)s\b/i, Tales = ['joke', 'story'], Onward = /\b(another|one more|more|again|go on|continue|keep going|next|then|about|different|better|longer)\b/i, isTale = (text) => partsOf(text).some((p) => Tales.includes(kindOf(p)));
export const goesOn = (text, before = []) => Onward.test(text) && before.some(isTale);
export const wantsMore = (text, before = []) => isTale(text) || partsOf(text).some((p) => Asks.test(p.trim()) || Shortened.test(p.trim())) || goesOn(text, before);
const Wanted = [['pun', /\b(puns?|wordplay|play on words|dad jokes?)\b/i], ['riddle', /\briddles?\b/i]];
export const wishOf = (text) => of(Wanted, text) || partsOf(text).map(kindOf).find((k) => Tales.includes(k)) || '';
export const besideOf = (text) => of(Beside, text.trim());
export const All = [...Kinds, ...Beside].map(([k]) => k).concat('tongue');
