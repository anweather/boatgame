# Jokes that are funny, and what the user saw beside Rar (brief 723)

**Whoever asks for a joke now gets one written by hand, word for word, at once and with no mind asked:** 24 of Rar, 8 of each of the seven others. None comes twice before all of that person's were told.
The stones by the post stay, the words stand over the head, and the three small things from the live site are mended.
One of the three slowed rounds was not clean (2 below).
Nobody has laughed yet: the jokes were judged by whoever wrote them. They stand below, all of them, for the curator to read.

![Rar tells one, on an upright phone](joke.jpg)

## What is not right, worst first

1. **Whether they are funny, only people can say.** My own doubts among the kept: Rar's "faults" (one has to count), "lesson" and "thanked" (two more on his knots), the pilot's "behind".
2. **The third of three slowed rounds failed,** in `six`; the live version fails there now and then too. GitHub's own run may need a second press, and it may not fit in its 50 minutes. See part 4.
3. **"Tell me another" still goes to the mind,** as the brief asks. It is handed the next written joke and told to say it word for word, but nothing forces it to. The button under a joke says "Another joke, please." and is answered at once without it. If "tell me another" should be too, it is one line (`asksForJoke` in `minds/jokes.js`).
4. **No real mind was asked** in any of this, and no real phone was used: hidden browsers alone.
5. **Which jokes were told is kept in the browser,** not in the world: it holds over Continue and over every world on that phone, but the same player on another phone hears them from the start.
6. **When all are told they come again,** the one told longest ago first.
7. **Under a joke there is no deed** (sit down, take an end): there are a reply, another joke, and the way out.
8. Riddles and knock-knocks are no jokes here; they go to the mind as before.
9. **The stones by the post are coarser on a slow phone** than on a quick one: some 30 faces each in place of 57, and one sees their corners. They no longer go.
10. **Found on the way, not mended, for it is in the live version too:** two who take the same seat at the same moment part only while somebody steers (`if (by) this.parts();` in `tools/walk-sail/page/along.js`). When the mast breaks nobody steers, and they stay in one another. Seen several times in `six` and `things`, slowed. It is a small change, but it wants its own three rounds.

## 1. Why they were not funny, and how they go now

The mind had a bracket for a lesson, answered at once, and was told that shorter is better. So it is no longer asked for one.

| | |
|---|---|
| **Who gets one** | "Tell me a joke", "know any good jokes?", "make me laugh", "a hen joke" and the like, typed or by the button. Not "I don't get the joke", "I have a joke for you", "no more jokes" |
| **About something** | a fitting one comes first. If there is none they say so and tell another: "On that I have nothing. But listen." |
| **What stands under it** | a reply written for that very joke ("Was the hen all right?"), "Another joke, please.", and a way out |
| **The way out fits the hour** | "See you later." by day, "See you tomorrow." in the evening, "Good night." at night. A mind's own "Goodnight, Rar." in daylight is no longer let through, under a joke or anywhere else |
| **Afterwards** | "I don't get it" or "that was funny" goes to the mind, which now reads the joke and its one sentence, so that it can say what it meant |
| **An old page left open** | gets the written ones from the server, without a mind |
| **The owner's numbers** | count them as "a written joke" |

Stories are as they were.

## 2. What the user's pictures showed

**The stones.** Each thing has a fine form and a plain one for afar. In the plain one a path's 9,500 faces are 20, and a ring of stones is not there at all. When a phone grows slow the page draws fewer things finely, also some of those right beside one.
The shadow is a picture of its own, and that was not made anew. So it lay there alone. A few steps from Rar I had it happen in the old version. The first two pictures are the live version, the phone quick and then slow: the stone at the lower right has gone, and the post with its ring, and their shadows lie there. The last two are the same two moments now:

![Before and after](stones.jpg)

- Whatever all but goes from a shape's plain form now has a form in between, about half the faces. It is made ready first and drawn within 26 m, whatever the phone can do. This is so in all seven places, and for posts and pots as for stones.
- The near shadow is made anew whenever what is drawn near by changes. It is the shadow of just that.
- The same for plants: one that is thinned out for a slow phone casts no shadow, and none within 10 m is thinned out.
- Held by `tools/walk-page/stays.test.mjs`, in every place, and by the scene `stones`.

Three mends of mine were wrong before this one, and pictures or the slowed rounds showed it, not the tests: one missed the path's stones, for their slab counted as a form; one let the slab poke out between them; and with one the stones came minutes late on a very slow machine. Each has a test or a scene now.

**The words** had only the face to keep clear of, and from 1.5 m a long line lay on the chest. Now they stand over the head, near and far, and only where there is no room there do they go beside it. A line before no longer pushes the next one aside. At sea, where the words have another form, a long line slid out of the picture at the top; it stays in now.

## 3. The three small ones

| | |
|---|---|
| **The first page** | offers to go on in the world one was in last, one's own or the shared one. The other stands under "Your worlds and more", the shared one also for who has never been in it |
| **Two on one spot of the beach** | each page chose its place before it knew who else was there. Now whoever comes looks who lies there, and if two come at the same moment one of them moves. Six come in the scene, the last two together: 0.85 m apart at the least |
| **Rar's empty greeting** | the code says why: a mind was allowed to say nothing to somebody who only walks up, and the rules then did not step in. Now an empty greeting is refused, and he says a line of his own |

## 4. What was run

**Three slowed rounds of the final version, 30 scenes each, and they are not all clean.** The third one failed.

| Round (`slow.mjs`, two cores) | Minutes | |
|---|---|---|
| 1 | 42 | 30 of 30, each at the first try |
| 2 | 57 | 30 of 30; `beside`, `six` and `things` at the second try |
| 3 | 58 | 29 of 30; **`six` failed twice**, `things` at the second try |

`six` and `things` are the two with six and seven phones at once, and they are played side by side. In round 3 `six` failed once because a page saw nobody else for three minutes (its longest picture took 50 seconds), and once by the fault of two on one seat, number 10 above.
So I played the two together on the live version as well, at the same slowness:

| `six` and `things` together | `things` took | Failed |
|---|---|---|
| This version | 848 s | none |
| This version, again | 1,076 s | one in `six` |
| The live version | 1,149 s | one in `six` |
| The live version, again | 777 s | one in `things` |

The times are alike and both versions fail now and then, so I take it for the machine's limit; four tries are few. `things` also gives up after 20 minutes. On GitHub either may need its second try, or fail.

| | |
|---|---|
| **The jokes' scene, slowed** | four times more, clean: eight asked for, eight different ones, no call to the mind; after Continue the ninth is new |
| **`beside`, slowed** | four times on each version: the raft waited each time. Here the light jumped once by a little more than the scene allows |
| **Tests** | the walk 218, the crossing 119, the site, the phone and the pipeline 107, the room and the people 198, the crossing over the real room 2: all pass. 153 of the walk's and one of the room's are left out on this machine, as before |
| **Lint** | no errors |
| **What a phone draws** | all seven places opened as on a phone, within its limit of faces and draws |
| **A world of the live version** | found again at the same spot, one's own and the shared one; one's own is now the one to go on in. Tried before the last mends to the stones and the words |
| **A page of it left open** while the server changes | stands where it stood and sees a friend with the new page. Tried at the same moment |
| **Outside the pipeline** | `sea` of `try-minds.mjs` (Rar takes the sail down) failed four times of five, on the live version too |
| **Keys, names, addresses** | none in what changed |

Changed in the pipeline: four scenes more, `jokes`, `stones`, `comes` and `last`. They stand before the two big ones, for beside them those failed more often. `things` gives one more touch when a page asks for it. The workflow's limit is still 50 minutes, and I have not seen whether that is enough with four more.
The images were built on a base with the packages already in it, since a container cannot reach the net from this machine. The Dockerfiles are unchanged.

## 5. All the jokes

"One expects" is the sentence each had to have, the thrown out ones too; beside those stands why they went.
The user's two for the tone ("The trick is falling in", "A gull came by to complain") are not among them.
Of the old ones only the hen who rows on the left is still there.

### Rar

Kept, in the order they come:

| | The joke | What one expects, and what comes |
|---|---|---|
| 1 | A hen fell off the dock and I jumped in after her. She got us both out. | One expects him to save the hen; the hen saved him. |
| 2 | My wife says my singing goes straight to her feet. | One expects "to her heart"; it goes to her feet, so she walks off. |
| 3 | I mended every single hole in my wife's net. Now not even water gets through. | One expects a good net at last; he has sewn up the holes a net is made of. |
| 4 | Everybody clapped all through my song last night. We have so many mosquitoes. | One expects applause; they were hitting mosquitoes. |
| 5 | Nobody in the village can undo my knots. Only the sea can. | One expects knots that hold; the one thing they should hold against undoes them. |
| 6 | I taught a hen to row. She only does the left. | One expects that a hen cannot row at all; she can, but on one side. |
| 7 | Old Neth gives me a coconut every time I sing. He is a very good thrower. | One expects a present; it is thrown at him. |
| 8 | Once I had a fish on the line so big that in the end it let me go. | One expects that he let the fish go; the fish let him go. |
| 9 | I have only three faults. I sing too softly, and I cannot count. | One expects three faults; he names two, and the second is why. |
| 10 | Last night I slept in my canoe, tied safely to the dock. I woke up next to a whale. | One expects him to wake at the dock; his knot had let go and he was far out at sea. |
| 11 | I asked Loth to build me a boat that even I cannot sink. She gave me a plank. | One expects a very good boat; she gave him something that cannot sink because it is no boat. |
| 12 | When I sing in the evening, people come running from every house. They ask who is hurt. | One expects that they come to listen; they think somebody is screaming. |
| 13 | My wife gave me a dry shirt for when I fall in. I wear it in between. | One expects a shirt he seldom needs; falling in is the usual thing, and dry is the time between. |
| 14 | I asked old Zer how one stays married for fifty years. She said, go fishing. | One expects wisdom about love; the advice is to be out of the house. |
| 15 | I once rowed right across the bay without stopping. That is also how I arrived. | One expects a boast about strength; he did not stop at the shore either. |
| 16 | I tie up all the boats for the children here. It is how they learn to swim. | One expects that he keeps them safe; his knots come loose and they have to swim. |
| 17 | I carved a fish so well that a gull stole it. An hour later it brought it back. | One expects the theft to prove how good the fish is; even the gull gave it back. |
| 18 | One man stayed to the very end of my longest song. We had to cut him out of the net. | One expects a true admirer; he was caught in a net and could not leave. |
| 19 | At sea I decide everything, and my wife never says a word. She stays at home. | One expects a wife who trusts him; she is not there. |
| 20 | Kas asks me to sing under his breadfruit trees. He says it saves him the climbing. | One expects that his singing helps them grow; the fruit drops to get away. |
| 21 | I pulled a man out of the sea once, and he thanked me for days. I never told him who had tied up his boat. | One expects a hero; it was his knot that put the man in the water. |
| 22 | I sing to the hens every morning, and they lay an egg at once. It is from fright. | One expects that hens like his singing; they are frightened. |
| 23 | Since I sing in the canoe, the fishing has never been better. In the next bay. | One expects that his song draws the fish; it drives them all away to the neighbours. |
| 24 | Old Zer always stays for my whole song. She says it takes her that long to get up. | One expects that she enjoys it; she is trying to leave. |

Thrown out:

| The joke | What one expects, and what comes | Why it went |
|---|---|---|
| My canoe had a hole in it. So I made a second one, to let the water out. | One expects that he mends the hole; he makes another. | told all over the world already. |
| I know every rock in this bay. I have met them all by canoe. | One expects knowledge; it is collisions. | an old sailor's joke, and "arrived" does the same better. |
| Yesterday I did not get wet the whole day. My wife made me stay in bed. | One expects that he was careful; he was not let out. | mild; "shirt" is the better one on being wet. |
| I sang my wife a song of nine verses, and at the eighth she cried. She had thought it was the last. | One expects that she was moved; she had hoped it was over. | one has to keep count of the verses. |
| I know a song that brings rain. I know no other. | One expects a gift; all his songs bring rain. | needs a second thought. |
| Kas says climbing has two parts, up and down. I am much quicker at the second. | One expects skill; he falls. | falling is Kas's own joke. |
| I came second in the canoe race, and Loth came next to last. There were two of us. | One expects that he beat her; she won. | a sum, not a laugh. |
| My paddle broke far out, so I sang for help. Everybody heard me, and shut their doors. | One expects a rescue; they shut him out. | too sad at the end. |
| In fog I sing, so that the other boats can hear where I am. None has ever come near. | One expects safety; they flee. | the same turn as "next-bay". |
| I have a verse for every kind of weather. The weather changes at once. | One expects that the verse suits; the weather flees. | fainter than the others on his singing. |
| At my first verse people smile. By the third they smile from far away. | One expects that it gets better; they are leaving. | "feet" says it in half the words. |
| A whale sang to me once, and I sang back. Now they all swim round the other side. | One expects a friendship; the whales avoid him. | the same turn a third time. |
| A wave took my hat, and the next one brought it back. Even the sea has seen my hat. | One expects luck; the sea did not want it. | the last words explain it. |
| My wife says the best songs stay in the heart. She asks me to leave mine there. | One expects praise; she wants him to be quiet. | near to "feet", and slower. |
| In our house we eat what I catch. Breadfruit, mostly. | One expects fish; he catches none. | one must know that breadfruit is not a fish. |
| I fish best at night, when nobody is looking. Not even the fish. | One expects a secret; the fish are asleep too. | the turn is too small. |

Asked about something they have none on: "On that I have nothing. But listen." When those are all told: "That was the last of those. But listen."

### Zer (old, sharp of hearing; husband Neth, who sleeps)

Kept, in the order they come:

| | The joke | What one expects, and what comes |
|---|---|---|
| 1 | My husband talks in his sleep. It is the only time he finishes a sentence. | One expects a complaint; asleep he does better than awake, when she ends his sentences. |
| 2 | My husband promised to mend the roof before the rain. He did not say which rain. | One expects a mended roof; he only never said when. |
| 3 | I never cheat at shells when I play with children. They notice. | One expects that she is too kind to; they are the only ones who would catch her. |
| 4 | My fifty years with Neth went by like one afternoon. He slept through that too. | One expects something tender; he sleeps through everything. |
| 5 | I asked my husband if he would marry me again. He said he would sleep on it, and he still is. | One expects a loving yes, or a no; he simply fell asleep. |
| 6 | With my good ears I can tell from far away when it is Rar's canoe. So can the deaf. | One expects proof of her fine hearing; Rar sings so loudly that anybody can. |
| 7 | I taught Kas to count to ten. He stops at nine and says, nearly. | One expects that he learned it; he says "nearly" to everything. |
| 8 | I can hear a fish turn over in the bay. When my husband wants his supper, I am old. | One expects fine ears; she is deaf when it suits her. |

Thrown out:

| The joke | What one expects, and what comes | Why it went |
|---|---|---|
| My husband built a boat indoors. We have a new door now. | One expects a boat; he had to break the wall to get it out. | one has to work out why. |
| A young man asked me for the secret of a long life. I told him to come back in forty years. | One expects wisdom; he must live it first. | a saying more than a joke. |
| I used to lose things all the time. Now I have a husband who does it. | One expects that he finds them; he loses them instead. | unkind, and not true of them. |
| I sit here for the view. My husband has the same view, from the inside. | One expects that he looks too; his eyes are shut. | a fourth one about sleep, and hard to see. |

Asked about something they have none on: "On that, nothing. Take this one." When those are all told: "Those are all told. This one is not."

### Kas (climbs, falls, says "nearly")

Kept, in the order they come:

| | The joke | What one expects, and what comes |
|---|---|---|
| 1 | My wife never watches when I climb. She listens. | One expects that she cannot bear it; she waits for the thump. |
| 2 | Getting up the tall palm takes me as long as a song. Getting down takes me one word. | One expects a climb down; he falls, with a shout. |
| 3 | A breadfruit fell on my head, and everybody came running. They asked me if it was ripe. | One expects that they worry about him; they want to eat it. |
| 4 | This hat once saved my life. I landed on it. | One expects that something hit the hat on his head; he fell on top of it, hence the dent. |
| 5 | I told Loth I would come and carry for her in the morning. She asked me, of which year? | One expects thanks; she knows how late he always is. |
| 6 | I saw a whale yesterday. Well, a log, and it was on the beach, and I was sitting on it. | One expects one small correction; each makes it worse, until he is sitting on it. |
| 7 | I planted ten trees last spring and only nine came up. I was standing on the tenth. | One expects bad luck or bad weather; it was his own foot. |
| 8 | There are two ways down from my tree. One of them does not use the tree. | One expects two paths; the second is falling. |

Thrown out:

| The joke | What one expects, and what comes | Why it went |
|---|---|---|
| I have never fallen out of a tree. Sometimes the last step is very long. | One expects a proud truth; he fell. | a fifth one about falling. |
| From up there I see everybody who comes home. On the way down they see me. | One expects that he keeps watch; he falls before their eyes. | the same turn, weaker. |
| I nearly caught a bird once. It nearly noticed. | One expects a near success; he was never close. | a riddle. |
| Nobody on this island climbs as fast as I do. The goat is not from here. | One expects a boast; the goat beats him. | nobody has seen a goat here. |

Asked about something they have none on: "I nearly had one on that. This one, then." When those are all told: "No more of those up here. This one, then."

### Niloth (dries nets; married to Rar, whom she never says cannot sing)

Kept, in the order they come:

| | The joke | What one expects, and what comes |
|---|---|---|
| 1 | My husband sings for me every single evening. I have never walked so much in my life. | One expects that she is touched; she walks away from it. |
| 2 | A net is a lot of holes, tied together. Rar tied this one, so it is only the holes. | One expects a wise word about nets; with his knots nothing is left but the holes. |
| 3 | People ask how I always know when it is going to rain. I hang out my washing. | One expects a gift for the weather; it rains because she hangs out the washing. |
| 4 | We share the work with the fishing. My husband gets wet, and I hang him up to dry. | One expects that she hangs up the nets; she hangs up her husband. |
| 5 | Kas once saw a fish so big that he needed both arms to show us. He was up a tree. | One expects that he exaggerates; he let go of the tree. |
| 6 | My husband ties up the canoe with seven knots, to be quite sure. Then I tie one, so that it stays. | One expects that seven are plenty; only hers holds. |
| 7 | All day I sit here and watch the nets dry. Some days I am so tired that they have to do it alone. | One expects that the work does not get done; they dry just as well without her. |
| 8 | I told my husband to go wherever his heart leads him. He was back for supper. | One expects a great journey, or that he came back for love; it was the food. |

Thrown out:

| The joke | What one expects, and what comes | Why it went |
|---|---|---|
| Rar hung the nets up to dry and left one end in the sea. It was our best catch. | One expects trouble; it helped. | a small story with a happy end, no laugh. |
| My husband said he would be home before dark. He did not say which. | One expects him soon; he never said the day. | Zer has it about the roof, and better. |
| Rar brought me a flower from behind the hill. He had carried the whole hill home on his feet. | One expects something tender; mud. | one has to guess at the mud. |
| We never quarrel after dark. He is asleep by then. | One expects wisdom; he sleeps. | Zer's husband is the one who sleeps. |

Asked about something they have none on: "That one has not come by yet. ...This one has." When those are all told: "Those are all told. ...This one is not."

### The widow (keeps the lanterns)

Kept, in the order they come:

| | The joke | What one expects, and what comes |
|---|---|---|
| 1 | People tell me how beautiful the early morning is. I ask them to tell me quietly. | One expects that she agrees or is curious; she wants to go on sleeping. |
| 2 | I said I could use two more arms up here. A man came by and folded his. | One expects that he helps; he only stands and watches. |
| 3 | People worry because I talk to the lanterns. I only worry when they change the subject. | One expects that she explains herself; she says the lanterns answer. |
| 4 | A young man hung a lantern for the girl he loves. He asked me to turn it so that the other girl would not see it. | One expects true love; there are two girls. |
| 5 | I kept a lantern burning for three nights so that a fisherman would find home. He was asleep underneath it. | One expects somebody lost at sea; he had been home all the time. |
| 6 | One lantern always hung crooked, and I straightened it for three evenings. Then I noticed that it was me. | One expects a bad hook; she was the one who leaned. |
| 7 | I let a moth stay for the night because it was so cold outside. It ate my blanket. | One expects that kindness is repaid; now she is the cold one. |
| 8 | My fingers are purple, and nothing washes it off. So everybody always knows who tried the cake. | One expects a complaint about her work; the trouble is that she cannot steal cake. |

Thrown out:

| The joke | What one expects, and what comes | Why it went |
|---|---|---|
| I told the lanterns a story, and they listened to the end. Then one of them went out. | One expects sleep; "went out" means two things. | a play on words, lost on a friend from far away. |
| I need four arms for this line. I asked an octopus, but it was busy. | One expects a helper; it has no time. | an animal that talks for its own sake. |
| The pilot bows to me from the far end of the pier every evening. I think he has lost a button. | One expects courtship; he is looking for something. | it makes fun of something tender. |
| Eleven lanterns went dark at once last night, and I thought it was the wind. Somebody had sneezed. | One expects a storm; a sneeze. | nothing in it is anybody's fault. |

Asked about something they have none on: "Nobody has left me one of those. There is this." When those are all told: "Those have all gone home. This one stayed."

### Loth (builds boats, measures by her own feet)

Kept, in the order they come:

| | The joke | What one expects, and what comes |
|---|---|---|
| 1 | I measure everything with my own feet. So nobody borrows my ruler. | One expects a reason of craft; nobody can walk off with her feet. |
| 2 | I told a man his boat would be ready soon. His son came for it. | One expects a boat in a few days; it took a lifetime. |
| 3 | Measure twice, cut once. Then go and get a longer plank. | One expects that measuring twice makes it right; it was too short all the same. |
| 4 | Rar brought me his canoe to mend. Most of it. | One expects a canoe with some damage; part of it is missing. |
| 5 | A man wanted a boat that never lets in water. I built him a bench. | One expects a perfect boat; only what stays ashore stays dry. |
| 6 | I dropped a mallet on my foot once. Every boat was a little longer after that. | One expects pain; the foot swelled, and the foot is her measure. |
| 7 | My husband says no to everything. He said yes once, and we have been married ever since. | One expects that he never says yes; the one time was at the wedding. |
| 8 | At noon I sleep on a heap of wood chips. It is the only bed I ever finished. | One expects that she likes it there; she never finishes anything for herself. |

Thrown out:

| The joke | What one expects, and what comes | Why it went |
|---|---|---|
| I built a boat backwards once. It came home by itself. | One expects that it did not float; it returns. | nonsense, one cannot say what one expected. |
| Kas took the light end of the plank. Then he sat down on it. | One expects that he is lazy; he is lazier still. | she is waiting for him, and not laughing about it. |
| Hold this plank, I said to my husband. He asked how long, and I said eleven feet. | One expects minutes; she says feet. | a play on words. |
| I always ask a piece of wood what it would like to be. They all say, a tree. | One expects a boat; it wants its old life back. | pretty, and it makes one sorry for the wood. |

Asked about something they have none on: "None. Take this." When those are all told: "Used up. Take this."

### The pilot (tells boats where they are)

Kept, in the order they come:

| | The joke | What one expects, and what comes |
|---|---|---|
| 1 | I told a boat this morning that it was about to hit the pier. I was right. | One expects that his warning saved it; it only proved him right. |
| 2 | A man fell in just here and shouted that he was drowning. I told him how deep it is, and he stood up. | One expects a rescue; the water was only waist deep. |
| 3 | I told a captain to keep to the left of the rock. He asked me which rock, and then he found it. | One expects that he explains; the boat ran on to it. |
| 4 | One boat last summer did everything exactly as I told it. I was talking to the one behind. | One expects his proudest day; it was chance. |
| 5 | One should always walk in the middle of a pier. I have seen people walk along the edge, though never for long. | One expects that they come to like the middle; they fall in. |
| 6 | There is a simple way to tell that a boat is too full. One counts the people swimming behind it. | One expects a mark on the hull; by then it is too late. |
| 7 | In twenty years this coat has never once been wet. When it rains I leave it at home. | One expects great care or skill; he goes out in the rain without it. |
| 8 | I have told four hundred boats how to come in. Most of them were already tied up. | One expects a life of great service; his advice comes too late. |

Thrown out:

| The joke | What one expects, and what comes | Why it went |
|---|---|---|
| I was wrong about the wind only once. That was the day I thought I had been wrong. | One expects a modest word; he was right again. | one has to think it over. |
| Nobody lands here without my advice. Only the gull does, and it lands on me. | One expects respect; the gull has none. | the end is only silly. |
| I promised the widow a dry evening. We had it under her roof. | One expects a good forecast; it rained. | one must work out that it rained. |
| I know this water as well as my own bath. I have been in neither. | One expects knowledge; he has touched no water. | it gives away what he never talks of. |

Asked about something they have none on: "On that, nothing has come in. This has." When those are all told: "Those have all sailed. This one is still here."

### The glass-blower

Kept, in the order they come:

| | The joke | What one expects, and what comes |
|---|---|---|
| 1 | I made a bottle that will never spill a drop. I forgot the hole. | One expects clever work; nothing can get in or out. |
| 2 | You will learn very quickly not to touch hot glass. I learned it nine times. | One expects once to be enough; he is a slow learner. |
| 3 | I made a cup so thin that you will hardly see it. I have not seen it since noon. | One expects great skill; he has lost the cup. |
| 4 | Visitors ask me if the mountain will ever wake up. I ask them to keep their voices down. | One expects that he calms them; he takes it quite seriously. |
| 5 | My town is nothing but stairs, and I make glass. I will never be poor. | One expects a complaint; everybody falls and needs new glass. |
| 6 | At noon I sleep with my back against the furnace. In an hour I will turn over. | One expects a nice warm rest; he is being roasted on both sides. |
| 7 | I made a glass ball for a fisherman, so that his net will float. Now he wants one for his boat. | One expects a happy customer; his boat must be sinking. |
| 8 | Up in the great glasshouse there is always somebody who knows better. I came down here to be him. | One expects that he wanted peace; he wanted to be the one who knows better. |

Thrown out:

| The joke | What one expects, and what comes | Why it went |
|---|---|---|
| People ask if my glass will break when it falls. No, only when it lands. | One expects strong glass; it breaks all the same. | told everywhere already. |
| It is four steps to the fire, and I can do it in three. You will see it by my eyebrows. | One expects speed; he burned them off. | one sees his eyebrows, and they are there. |
| That mountain has smoked since I was born. It will never finish that pipe. | One expects danger; it is a pipe. | a picture, not a turn. |
| A glass fell up the stairs once. Nobody will ever believe it. | One expects down; it went up. | nonsense. |

Asked about something they have none on: "There is none. You will get this one." When those are all told: "Those are gone. You will get this one."
