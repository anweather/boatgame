# Charlie Cleveland: The Design of Subnautica

- **Link:** https://youtu.be/7R-x9NSBS2Y
- **Channel:** GDC Festival of Gaming (555k followers). The speaker is Subnautica's design director (Unknown Worlds).
- **Numbers:** 75,200 views, 2,490 likes (3.3% of views), 124 comments, 62 min, uploaded 2019-07-09 (GDC 2019).
- **Why picked:** the fourth `play` note (play, sound and world tied at four; play first in the table). Three searches
  (Sea of Thieves' design, systemic and emergent design at GDC, Subnautica's design) found RimWorld's "Contrarian,
  Ridiculous, and Impossible Game Design Methods" (287k), GMTK's "Rise of the Systemic Game" (1.7M, a channel read
  twice already), Subnautica's postmortem (125k, on early access and business) and this, the design talk. Subnautica is
  the nearest game to ours on play: a sea to explore with no guns, a world made by hand once and only hidden, no quests,
  and creatures you avoid rather than fight (our D2, D7, D24). No note has read the GDC channel on `play`'s loop, nor
  Subnautica.
- **Tags:** discovery, first-crossing, making-by-hand, swimming, great-creatures

## What it teaches

- **Pillars with an emotion (8:15 to 11:15).** Each pillar a system and, in brackets, the feeling it serves: "vessel
  design and building (intoxicating creation)", "exploration and discovery (the thrill of the unknown)". They built
  only the second; the first prototype was a menu with a piece of music that held the feeling, gone back to whenever
  the team lost its way.
- **Minutes of fun (15:00 to 17:16).** Each prototype adds playable minutes: 5 (the menu), 20 (swim one place, pick up
  things), 40 (a raft, a knife, cut kelp), an hour (creatures, a small sub), on to 30 hours. A "minimum crappy
  playable" first.
- **Placeholder goals (17:16 to 18:46).** Before the game had an aim: "collect five chests, then you may quit", told
  and not even programmed. It freed the team to work on swimming, oxygen, crafting and creatures.
- **The blackout kept (18:46 to 20:17).** A bug: out of oxygen, the screen goes black, yet a diver still rising reaches
  the surface and lives. Players were "jubilant that they made it with all their loot". Kept, never discussed.
- **The world's edge as an abyss (20:17 to 21:45).** The height map drops away to endless depth at the map's edge, with
  great creatures out there; it made the bounded world feel endless. The scuba mask's frame on the view adds a little
  claustrophobia.
- **Big creatures (21:45 to 24:00).** The reefback, a huge slow creature that does nothing, drew a streamer's "I found
  Cthulhu"; against the cost, more big creatures followed, and the hunting leviathans became the game's best-known
  moments.
- **The map leads down (24:00 to 26:15).** No one is told to go down, but the map is a pyramid: from a random start near
  the top, any way you swim runs down the slope to the deeper, stranger places. The random start made players think
  the world procedurally made.
- **Never tell the player what to do (26:15 to 30:00).** Only intrinsic rewards: no quests, no ranks. Learning is the
  fun, so explaining kills it ("like the monster in a horror movie: as soon as you see it the thrill goes away"); a
  player at the wiki is fine. Frustration overcome is exhilaration, so long as they don't quit (watched by telemetry).
- **Training wheels (30:00 to 34:30).** Hunger and thirst give the first hour its errands (fish, water, back to base)
  and fall away as the player masters them. The crafting menu starts with a handful of things (fins, a tank, a repair
  tool, and there is one thing to repair: the radio, which starts a story) and grows with what is found; each new tool
  opens a place (a radiation suit, so the wreck; a laser cutter, so sealed rooms), so the player's goals feel their
  own.
- **Story as many threads (35:15 to 36:46).** Seven linear threads, each started by a deed (repairing the radio,
  finding the first escape pod) or a time, so every player is at a different slice of all of them.
- **The first look (36:46 to 37:30).** Wherever the random start, the escape pod's door faces the burning wreck, with a
  sting of music: "even though we'd never dare tell you".
- **A sub under attack (37:30 to 39:47).** No guns on the big sub; a reframe from fighting to being hunted, as in Das
  Boot: hide, run silent, work the switches, put out fires. The scanner (61:00 to 62:00) as "very simple light combat":
  get close, keep it in sight, don't get hurt.
- **Let the artists make the world (57:46 to 59:15).** Level design and art built the world they loved; the design
  fitted the play to it.

## Against ours

Ours: D16 (wrecked, a raft by hand, sail to the smoke), D7 (no words on the screen, two hands), D2 (the world fixed by
the seed and only hidden), D24 (combat physical, avoiding better), D25 and `Goals/` (deeds, asks, coins), D8 (the song,
not built), `Play/SailorSwimming.cs` (a 30 s breath).

- **Ahead (made by hand, no menu):** his crafting menu is the training wheels; ours has no menu at all (`making-by-hand`,
  level 4): what the hands hold decides. His "never tell" is our D7's no words on the screen, kept from the first
  minute.
- **Ahead (a world really made from numbers):** players took Subnautica's random start for a made world; ours is one,
  the same for every crew, and a world 240 by 120 km that wraps east to west, its north an ice cliff: a limit read in
  the world, as his abyss is.
- **Level (the first look):** his pod faces the wreck; our wrecked crew wakes facing the smoke (D16, "facing the
  smoke"), and the first crossing has its goal with no words. `first-crossing` stays 3.
- **Level (training wheels):** D16's way-finding in steps (smoke, then the sky and the sea, a mark, a compass) is the
  same idea: an early guide that falls away. Our boats are his tools that open places: the raft to 8 km, the canoe to
  25, the ship beyond (`AskPace`).
- **Level (the dark as a sign):** our view darkens as breath runs low (`HelmHud`, below 60%), as his does.
- **Behind (no stake at the end of a breath):** at no breath ours rises by itself at 1.6 m/s from any depth and loses
  nothing. His blackout gives the relief of making it because not making it costs. The loop study makes breath the
  diver's clock; it doesn't bite. Experiment #1501.
- **Behind (nothing large to come upon):** we have fish, sharks, reef life and birds, nothing big and nothing met in
  open water; the crossing's empty middle (D16) has nothing to see. His most-told moments came from big creatures,
  the first a harmless one. Whales wait in K20 (#246, size L, later). Experiment #1502. A new tag, `great-creatures`,
  in the `life` area, says so.
- **Behind (finds that start a thread):** his story is threads each started by a deed; our finds point nowhere
  (`discovery`, level 1) and the song is unbuilt. Already the question of #1125; a comment there names this video and
  adds threads and an hour without the board.
- **Not for us, perhaps (coins as the guide):** his rule is no extrinsic rewards. Ours pays asks in coins and standing
  (D25); it is the user's choice and gives co-op crews errands, but #1125 asks whether curiosity alone would do.
- **Not for us (the sub's hiding play):** being hunted with no way to strike back is against D24, where a weapon is a
  thing a hand holds; but his lesson that avoiding is the better answer is ours too.
- **Level (how it was made):** his minutes of fun and placeholder goals are our paper prototypes first
  (`docs/design/PROTOTYPES.md`) and the first crossing built at six minutes; his telemetry is #1273's playtest paths.

## Experiments

- **#1501:** would running out of breath under water cost something (the dark closing in, no more rising by yourself,
  washing up on the nearest beach without what the hands held if you don't reach the air), so a deep dive is a gamble?
  A play by two diving at 5, 10 and 15 m. S.
- **#1502:** would a great harmless creature met on a crossing (a whale on a road the seed fixes, its spout seen from
  2 km) give the crossing's empty middle a sight a crew turns to watch? A play by two and pictures from the deck. M.
- Commented on **#1125** (finds that point to another island) with his threads started by deeds and his no-quests rule.
