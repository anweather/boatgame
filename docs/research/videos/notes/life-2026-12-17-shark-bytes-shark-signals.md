# The Secret Signals Sharks Use to Size Each Other Up

- **Link:** https://youtu.be/f3VMlqzw4eI
- **Channel:** SHARK BYTES (a shark scientist, not a behaviourist by field, who has co-written papers defining
  sharks' body posture and has spent years in the water with them), 198k followers
- **Numbers:** 78,332 views, 4,791 likes (6.1%), 238 comments, 11 min, uploaded 2025-03-09
- **Why picked:** the curator asked for a life question the three earlier notes (plants in the wind, ABZU's fish,
  the starlings' flock) did not ask, and named the signs before a big creature comes close. Combat is now physical
  (D24, D27): creatures hunt and are hunted, and whatever can fight you must show it first. This video is about
  exactly that: how a shark shows what it is about to do, told by someone who works with sharks, with slowed real
  footage and a high like rate. No note has read this channel. The others were the same channel's "Weird Shark
  Behaviours" (62k, a list with less on signs), Nat Geo's attack episodes (stories, not signs), a Hawaiian lure
  maker's "Reading the Birds to Find Fish" (13k, on what `FishSigns` already reads) and wayfinding searches that
  found only low-view retellings.
- **Tags:** sharks

## What it teaches

- **Sharks talk with their bodies, and people can learn it (0:00 to 2:00).** Since the 1970s more than 30 signals
  have been described, the same across many species in the same situations. The speaker has got out of the water
  more than once because a shark's posture told him to, before anything happened. The field is young; what is known
  may change.
- **A ranking settled by display, not fighting (3:35 to 4:20).** Sharks have a clear pecking order, bigger above
  smaller, and it is tested when a newcomer joins. Fighting costs energy and risks injury, so it is a last resort
  (6:45 to 7:20).
- **The signs of a challenge (4:35 to 6:45).** Two tiger sharks meet head on, both head down and tail up; one gives
  a tiny head nod ("you want to challenge me, let's go"). They curve outward into a **parallel swim**, side by side,
  sizing each other up; it ends with one turning away, or both bolting apart (a rapid withdrawal). A bull shark at
  surface bait holds its **pectoral fins pushed right down** as it does it. The earlier episode adds the **back
  arched** and the **head shaking**: the signs that a shark is annoyed.
- **The tail slap, a louder warning (7:25 to 9:45).** White and sand tiger sharks crossing a rival slap the water
  hard with the tail, toward it; the sound carries far underwater and the rival's lateral line feels it, so its
  strength may say how strong the slapper is. A shark slapped at a drone that came too close. It is told apart from
  the splashing of a shark chasing bait at the surface (7:46).
- **The loser's tantrum (10:00 to 10:45).** A white shark that lost out rolls on its side and opens and shuts its
  mouth again and again ("repetitive aerial gaping"), letting the frustration out without harming its own kind.

## Against ours

- **Ahead: when a shark hunts is the world's, and learnable.** Our shark (`FishKind.Shark`, at two islands in five,
  `Shoal.Of`) lurks off the reef and drives through the nearest bait at times fixed by the seed and the clock
  (`Shoal.Striking`, every 130 to 220 s, 30 s long), the same for every player (D2, D14). A crew that watches can
  learn its rhythm. Nature's sharks give no such schedule.
- **Level: what the island says.** The island's list of creatures already names the reef shark's sign, "a fin at the
  lagoon's mouth" (`IslandMaker/Natures.cs`), and D24 names "a fin circling" and "a creature's flank tensing" as the
  signs before a fight. The design asks for what the video shows; the game doesn't build it yet (next two lines).
- **Behind: a shark has no posture and takes no notice of a swimmer.** `Fish.Hunt` steers the shark only to its
  pack's middle, at cruise (1.1 m/s) or flat out on a strike (6 m/s). The swimmer (`Crews.Here`) is something the
  small fish flee within 3 m (`Fish.Swim`); the shark never looks at it. `_FishSwim` carries only the beat, its
  strength and the turn, so the body cannot drop its fins, hunch or swing its head. When sharks come to hunt players
  (D27), the video's look-pass, display and close pass is a ready-made warning sign with a real model behind it.
  Experiment #1321.
- **Behind: nothing of the shark shows from a boat.** Its middle keeps to its home's depth of 6 m (`home.y = -6` in
  `Shoal.Of`, kept by `Shoal.PackMiddle`), so no fin ever cuts the surface, and its strike leaves no splash; the signs
  a crew reads from the deck (`FishSigns`: birds working, boiling water) come from the jacks, tuna and bait, not from
  the shark. Only a swimmer can find out a shark is there, by meeting it. Experiment #1322.
- **Behind, small: one shark alone.** The parallel swim and the ranking only happen between sharks, and ours is one
  shark an island. Not filed: two sharks at one bait would add a sight, but nothing for a player to read that #1321
  doesn't.
- **Not for us: the tantrum.** Rolling and gaping after losing a contest is a rare sight even to the experts, filmed
  a few times; it gives a player nothing to read.

## Experiments

- #1321: would a shark that answers a swimmer with a display before it ever comes at them (a look-pass, then fins
  down, back hunched, head swinging, then a fast close pass) read as a warning a player can learn and swim away
  from? (M)
- #1322: would a shark whose fin and tail tip cut the surface when its bait is shallow and on the run in to a strike,
  and whose strike throws a splash and a tail slap, let a crew see from the deck that a shark is there? (S)
