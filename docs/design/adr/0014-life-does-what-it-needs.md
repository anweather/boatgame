# D14. Life does what it needs, and the seed fixes it (2026-11-14)

**Status:** Accepted (in force; birds, fish and the reef built, a first pass each; see "As built")

- **Decision:** every living thing in the game acts from **needs**: food,
  rest, safety, young, and for some, other creatures (a flock to keep with,
  prey to follow). What it is doing at any moment is the answer to "what
  does it need most now", and that answer is plain arithmetic from the
  world's seed, the hour of the day, the shared clock and the weather (D2,
  D3). Nothing is rolled: the same birds do the same things at the same
  hour every day, for every player, whenever they arrive.
  - **Two layers.** A creature's **place and purpose** (where it should be
    and what it is doing) is a pure function, cheap to ask about any
    creature anywhere, at any time. Near the view a creature gets a
    **body** that flies (or swims) after its place: it keeps with its
    flock, turns, dives, and reacts to the bodies near it. What bodies do to
    each other (a chase, a flight from a predator) is short and local, and
    never changes where anyone should be.
  - **Behaviour is a warning sign.** Because it follows from needs and from the
    world, what an animal is doing tells a crew about the world: where land
    is, where fish are, what the weather will do (D2: every warning sign can be
    learned).
- **Why:** the user wants life that isn't "just dumb birds": different
  species, prey and predator, flocking where it fits, some near islands and
  some ranging far "but they need a reason to", nesting in the evening,
  "doing things that are appropriate for their motivations", and a
  foundation for the other life to come. And islands can't be seen from one
  another (D13): birds are the first way to find them.
- **Birds, the first life.** Three kinds, each read differently by a sailor:

  | Kind | What it is | Needs made exact | The warning sign |
  |---|---|---|---|
  | Tern | Small, white, in flocks; roosts among trees (high islands, atolls, cays with palms). Prey | Never more than 2.6 km from its roost; fishes in a wheeling flock, dives; carries fish home to its young and goes out again, all day | Land within 2.6 km. A line of birds carrying fish points at it |
  | Booby | Bigger, brown above; roosts on open ground and rock (atolls, cays, islets). Prey | Goes 5.2 km; flies low, dives from a height; feeds young | Land within about 5 km |
  | Frigatebird | Huge, black, forked tail; soars high, never touches the water. A **pirate**: it robs other birds of their catch | Goes up to 9 km, but only to where other birds are fishing; with none in reach it idles near home. It leaves late and is home early | High and far off: a flock fishing under it. At dusk, the way it flies is the way to land |

  - **The day:** by night every bird is on its roost. After dawn they
    stream out from the land; before dusk they stream back toward it (the
    oldest warning sign of land there is). Each bird keeps its own hours, a little
    apart, so a stream lasts.
  - **A storm** over its island keeps a colony ashore: no birds at sea by
    day is a warning sign too.
  - **Where the fish are** is a place the seed fixes for each colony each
    day, drifting slowly as a shoal does. (When there are fish in the sea,
    the birds will go to them.)
- **As built (`Scripts/Life`: `BirdKind`, `Colony`, `Birds`; `Look/BirdShape`;
  `Bird.shader`):** numbers are first guesses, judged on screenshots at the
  home island.
  - `Colony` answers where a bird should be and what it is doing
    (`Colony.At`), and whose fishing a pirate colony goes to
    (`Colony.Robbed`). Which kinds roost on an island goes by the island's
    kind (D13); the home island has terns (about 45) and frigatebirds (a
    few).
  - `Birds` gives bodies to the birds within 1.5 km of the view: they fly
    after their places, keep apart from flock-mates, bank, beat or glide by
    their kind, sit where they should sit, and splash when they dive (a ring
    and foam in the wake). A frigatebird that has gone hungry half a minute
    picks a bird near it that has just caught a fish and chases it; if it
    closes, the bird drops its catch. A bird with a pirate close behind it
    flees. Birds are drawn 1.7 times life size, one draw a kind.
  - The readout names the birds in sight: how many of each kind are doing
    what, and which way the ones flying home are heading.
  - **The hour stands still for now.** The hour of the day is still set by
    hand (the night is black: no stars or moon yet), so the morning and
    evening streams are kept flowing by the clock while the hour stands
    (`Colony.hourStandsStill`). When the day runs by the clock (D15, the
    night sky), each bird flies home once.
  - Tested (8): the same seed gives the same birds; by night and in a storm
    they are on the roost; by day they stay within their kind's range and
    over the sea; at dusk they close on land and at dawn leave it (the day
    running, and the hour standing still); a pirate goes where there are
    birds to rob and nowhere without that reason; a bird's place never
    jumps.
  - **The round in a day of any length** (B51, after days of 20 minutes, B50): a flight out or home takes
    at most 2.5 hours of the day, so the shorter the day the nearer the fishing (at 20 minutes: a tern's within
    1.1 km of its roost, a booby's 1.5 km, a frigatebird's 1.1 km; never nearer than 320 m past the island's edge);
    the fishing and the time at the nest are counted in hours of the day. With the day running, each bird flies
    out once, keeps its round, and flies home once from wherever its round has it, no bird faster than its kind
    flies; a colony's fishing glides from one day's place to the next instead of jumping; a frigatebird robs the
    nearest colony whose fishing is in its reach, all day. Terns are home by 18:18 at the latest and boobies by
    18:24 (they were 18:36 and 18:54), so all are home half an hour after sunset.
  - **The hawk** (a hunter, added after the first three): one or two on each
    high island, roosting on its highest ground. It never leaves the island:
    it circles over it and, once in a round of 75 to 120 seconds, comes down
    fast on the terns' roost. While it does, every bird at that roost is up
    in a cloud over it (pure arithmetic, like the rest: the same for every
    player, and seen from the sea as birds going up over an island and
    settling again). Its body goes for the nearest bird in the air; if it
    closes, that bird is gone for a minute and a half and the hawk sits on
    its roost to eat. Not yet judged by eye.
  - **Fish (2026-11-15; `Shoal`, `Fish`, `Look/FishShape`, `Fish.shader`):** the
    same two layers. The arithmetic (`Shoal`): round each island, schools of
    reef fish in the lagoon and of baitfish off the reef's outer edge; in
    the open sea a school of baitfish in about one square of 420 m in three.
    Prey need each other, so a school keeps to its home water and wanders it
    on a slow fixed round. Hunters need the prey: a pack of jacks to every
    other school of baitfish, and a shark at two islands in five, lurk off
    their prey and drive through it at their own fixed times (a jack pack
    every 45 to 90 s). The bodies (`Fish`): each fish keeps toward its
    school's middle, the school's way and clear of its neighbours, between
    the surface and the bed, and bolts from a hunter or a swimmer within a
    few metres, so a school opens round what drives through it and closes
    behind. Tested (the same fish for a seed, every school in water over its
    bed and in its home water, hunters with prey, no middle faster than its
    fish swim). Seen from under water and, in the shallows, from above.
  - On the coral (the same day): little clouds of damselfish each over its
    own head of coral, and a few parrotfish grazing along the reef.
  - Not yet for the fish: hunters catch nothing (a strike only scatters);
    the birds don't fish where the schools are (a tern diving should mark
    baitfish driven up by jacks: the warning sign a fisherman reads); nothing can be
    caught or eaten; fish don't go deep by day or come inshore by night.
- **Not yet:** boobies flying in lines; birds perching
  in the palms (they sit on the ground under them); calls; fish, turtles,
  whales, sharks; birds following fish that follow the weather; seasons
  (nesting, migration); the chase and the catch seen by every player alike
  (they are local to each machine).
- **Reopen if:** the birds give land away too cheaply (the ranges are the
  dial), or a crew can't read them at all; pure arithmetic can't make life
  feel alive without each creature remembering what happened to it.
