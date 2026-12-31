# Worlds that are kept, in the web game (brief 690)

**One comes back the next day and it is all there: the raft, the hour, what was built, who remembers one, and one's own place.** The first screen offers the last world, large, and the others below it, each with the friends in it.
It saves by itself, there is no account, and nothing has to be changed on the server by hand. **No person and no real phone has tried it;** the strangers were programs with a phone's picture and touches, without sound.

![The first screen with two worlds; the word for another phone; throwing one away](first-screen.jpg)

![Come back: in the village at the hour one left; at sea with Rar, the glass and the red lamp; where one stood, while the friend is on the raft](back-again.jpg)

## What is right

| | |
|---|---|
| **One's place** | on the very spot ashore (within half a metre), or aboard where she lies, looking ahead; from the near village too |
| **The raft** | where she lay, tied as she was, with her lamp, glass and bough; a half lashed one is half lashed |
| **The world** | the hour, what was hung and carried, the long mast where it was dropped, Rar beside whoever he went with, what each villager remembers |
| **Friends** | the link leads into that world for good. "Mia is there now, on the raft" stands on the other's first screen within ten seconds |
| **Another phone** | a word of eight signs, good once and for ten minutes; one is the same person there |
| **A new version** | the players are away for two seconds and their world goes on. A version tried beside the old one never sees the worlds; gone back from, none is lost. Shown with real containers, and with today's live server started on a folder of worlds: it leaves them untouched |
| **The server** | 109 MB with 20,000 worlds on the disk and 100 being played (it may have 160); 3.6% of a core; a world is some 4 KB |
| **Waiting** | as the fourth version, measured in turn on this machine: 4.1 s to move at 3 Mbit/s; 20 KB more |

Whoever comes for the first time sees what they saw before.

## Rulings I changed or read my own way

1. **The folder is `/heard/worlds`, inside the volume that is there,** not beside it: so the owner's `compose.yaml`, which does not renew itself, stays as it is. For the same reason all asking goes through `POST /party`: the nginx in front passes only `/room`, `/party` and `/heard`.
2. **One comes back to one's own place even when a friend is elsewhere,** as ruled; a line says where the friend is, and "Go to them" is behind the button above.
3. **A thirteenth world by a friend's link is played, not refused.** It is only not in the list.
4. **A lantern, a slab, a coconut or a float in the hand comes back; a pipe with glass on it does not.** It is work half done at a fire.
5. "Back to the start" is now "Back to the landing". It dropped people into open sea in every place but the first (older than this task), and a kept world would have kept that.

## Strangers' tricks: what I tried

Asking for a world with a wrong key, a wrong code, the hash from the disk in place of the key, a path in place of a code, thirteen at once, from another site's page: the same nothing, or refused. Guessing words for another phone: stopped after five. A flood of new worlds from one address:
24, then 24 a day; the rest play and are not kept. Coming back after being put out, with the same key, after a new start of the server: still out. Text that is no name in what a page tells: left out. The keys themselves are not on the disk.
**What stays possible:** many addresses together can fill the 500 MB in time; then no new world is kept, and those that are there go on. Whoever has the invite can spoil a world, as they could a party.

## The six strangers

**None of the six lost a world.** Each played, put the phone away, and opened the plain address "the next day", two or three evenings each; two of them were friends in one world.

| What they met | Now |
|---|---|
| Came back aboard facing empty water (two of the first three) | One faces the bow |
| "Back to the start" put one into open sea, raft and Rar gone | Dry land at the landing, the raft with one. The sixth pressed it: raft and Rar were there |
| The field for a new name took no typing | It is ready and the old name marked. The sixth named hers at once |
| "I have played before" was pressed to bring a world over, and began another game | "Begin with the raft already made" |
| "Take it off this list" sounded like hiding | If nobody else has it: "Throw this world away", "it will be gone for good", and a "No, keep it" |
| "New world": is my old one safe? | "your others stay here" |
| "Nobody else is here yet", of a friend who was there yesterday | "Joe is not here now." |
| "Nobody else yet", though Rar was along | "You were on the raft with Rar" |
| A visit of twenty seconds left "It is no longer there" (my own first try) | Kept from the sixth second; one that never lasted is not listed |

The last mends (thrown away, not here now, with Rar) came after the last stranger, so **no stranger has seen them.** Their best moments: "Mia is there now, on the raft", and coming back to the very same water.

## What is not right, worst first

1. **No person, no real phone, no real two weeks.** Time was put on by the clock.
2. **Rar greets one the next day as if it were the first** ("You! I have a verse about you."): he remembers, but his wish is still open and he says the same line. That is the people's part, not touched.
3. **One comes back standing, not at the oar.** One touch takes it.
4. **Two who come back in the same second** were not tried apart from the two strangers, who came seconds apart.
5. A world left behind by all with the raft at sea and everybody ashore elsewhere: whoever comes back far from her finds a new raft at the landing, and hers waits for who was aboard. Right by the rules, played by nobody.
6. The older scene `ends` complained once in three plays (a town that still came in while one left the sea); not seen again, and it is older code.
7. What the strangers said of other parts: a tapped sign that walks one into a plank and stays there; the sailing help printed over the oar's and the rope's signs; friends have no way to say anything; the five birds are never explained; a thumb's circle that stays after the thumb is gone.

## What was run

| | |
|---|---|
| Tests | server, room, people, site, phone 223; pipeline 14; crossing 40 and the caps' 26; walk 144: all pass. One skips itself here: a folder that cannot be written, for the machine's user was root |
| New | `server/worlds.test.mjs` 22, among them a new start, a new version, two weeks and ninety days, two of whom one comes later, a cut in the middle of a write, damaged files, the kept file of format 1; `site/worldlist.test.mjs` 10 |
| Unseen browsers | `site/try-worlds.mjs`: 45 things asked in five stories, all yes |
| Older scenes | beach, sea, land, phone, hands, been, ends, squall, back, mast; the caps' landing, the mountain's later and home, the salt city's later, the people's talks and two: all yes |
| The updater | its fourteen steps with a kept world in it, all yes (`--quick`); that was before the strangers' mends, which touch the page and two small fields of the server. The images of the last code stand and two players meet |
| Lint | no errors. The tools' test of paths names the same two as before |
| Not needed | no shader and nothing under `unity/` was touched |

## What comes next

1. **An evening with a friend, and the next evening again,** on two real phones.
2. Rar and the others greeting whoever they know as somebody they know.
3. Other seas: a world carries the number of its sea (1) already.
4. For whoever adds to the format: `tools/web-game/server/README.md`, "Kept worlds".
