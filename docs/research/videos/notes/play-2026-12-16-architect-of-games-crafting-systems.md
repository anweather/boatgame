# Craft: "Building Better Crafting Systems" (Architect of Games)

- **Link:** https://youtu.be/Nj7EaryBgak
- **Channel:** Architect of Games (435k followers), Adam Millard's game-design essays.
- **Numbers:** 859,477 views, 43,224 likes (5.0%), 2,000 comments; 18:23; 2021-08-29.
- **Why this one:** the curator named the theme as making things by hand (weaving, lashing, carving, building a boat
  or a tool from gathered stuff), not the table's "how games are made fast" row; the first craft note read No Man's
  Sky. Four searches: "traditional canoe building Pacific outrigger", "coconut fibre sennit rope making", "Raft game
  development crafting GDC", "pandanus sail weaving", then "VR physical crafting game design talk hands" and "Valheim
  building system developer". The real-craft films were small or short (the Samoan sennit films under 5k; Tim
  Gilliom's Maui canoes, Tmpw5czJ7OE, 52k at 1.1%); SLICE's Kanak canoe builders (NnQR-z5zyyA, 162k, 0.7%) the best of
  them, left for a later run on the boats' or the world's side. No studio talk on Raft or Valheim's building turned
  up. This essay is the most loved by far (5% likes at 860k), a new channel for the notes, and it answers the
  question that matters for us: what makes making things a pleasure in a game and not a chore.
- **Tags:** making-by-hand, material-choices, lashing, trade

## What it teaches

- **Crafting is a loop through the world (1:54 to 2:28).** Gather out in the world, make, use what you made back in
  the world. A good and a bad system have the same three steps; what tells them apart is how each step ties to the
  rest of the game.
- **Gathering should lead somewhere new (2:45 to 3:57).** Valheim's copper and tin send you back over ground you have
  beaten, slowed further by stamina, a tool's wear and what you can carry. Terraria's and Subnautica's next stuff lies
  in a new place with new dangers, so gathering and surviving pull the same way.
- **A stuff is not a coin (4:03 to 5:11).** Fixed drops spent like tokens lose the bond; Prey's four materials each
  come a different way (organic from the gardens, metal by taking apart a weapon you may need, synthetic always
  short, exotic from fighting) and so decide where you go and what you give up.
- **Keep a decision in the making (5:34 to 6:30).** Horizon Zero Dawn's arrows cost metal shards that are also money,
  a real choice early; later the stuff is plentiful and the choice is gone. When you no longer think about what you
  make or why, the system has failed.
- **Tactile, not recipes and menus (6:46 to 7:37).** Breath of the Wild cooks any mix on a real fire, tied to its
  weather; Atelier mixes by tags; Potion Craft moves you across a map with each ingredient.
- **Making as a skill (7:39 to 8:31).** Final Fantasy XIV makes crafting a small game of its own whose skill sets the
  quality, with a road to mastery as long as fighting's.
- **What you make must change how you play (8:34 to 10:07).** Factorio's and Satisfactory's makings make the next
  making easier: the first truck changes the shape of the factory. SevTech's clay kilns make the plain furnace a big
  day.
- **Fewer options that matter (10:52 to 11:49).** The Last of Us: rags make a firebomb or a medkit, blades a shiv or
  a club that kills at a blow; each choice changes how you meet the next fight. Red Dead's bigger bags are a forced
  grind with no expression.
- **The thing made shows the work (11:51 to 12:43).** Monster Hunter's armour is the beast you hunted, worn.
- **Not every game wants it (13:10 to 15:05).** Resident Evil's craft-in-the-pause breaks its tension; Dragon Age's
  gathering chores break its story's pace; Ghost of Tsushima's materials have one use each, so no decision is ever
  made: crafting as a checklist.

## Against ours

Ours: D7 (`docs/design/adr/0007-two-hands-few-actions.md`), D9 (boats made of parts), D16 (the wreck and the raft),
D34 (how the boats are earned), the glossary's flax, loom, woven sail, timber log, resin, canoe yard;
`unity/Assets/Boat/Scripts/Play/SailorHands.cs`, `Boats/BoatLashing.cs`, `BoatPlan/LashPlan.cs`,
`Goals/Goods.cs`, `Goals/Economy.cs`, `tools/loop/rules.js`.

- **Ahead, no menu and no pause.** Everything is made by the hands (D7): the raft is the wreck's logs, mast and sail
  carried and laid in the shallows (D16), a spar let go on a broken mast's step is a new mast, a woven sail carried
  aboard and let go at the mast is fitted, a timber log is dragged by one or carried by two at either end. Nothing
  stops the world while you make; his Resident Evil warning can't happen.
- **Ahead, gathering leads somewhere new.** Flax grows on every high island but home (the first reason for a second
  crossing), timber and resin on the forest island; a log towed astern slows the boat and tugs at her stern in a sea.
  Getting the stuff is a voyage, his Subnautica case, not a mine in beaten ground.
- **Ahead, what is made changes how you play.** The woven sail is half again the raft's (18 m2 to 12) on a stouter
  mast; the canoe brings reach and an outrigger; the ship opens anchorages and the cities (D34). Each is his
  Satisfactory truck: a new way to cross the world, not a number.
- **Level, a stuff is more than a token.** In the closed economy (K22) flax, timber and resin each have a worth and
  a weight (`Goods.cs`) and can be sold, carried in a hold, or kept for the village; so each bundle is already a
  small choice between coins and a boat. But those are its only two ends.
- **Behind, one stuff, one thing made.** Twelve bundles of flax are the woven sail and nothing else; two logs and five
  lumps of resin are the canoe; the ship's price takes all three. That is his Ghost of Tsushima: no choice of what to
  make, only whether to make it. His fix is a few stuffs with two uses for the boat that compete. Experiment #1167.
- **Behind, the lashing has no craft in it.** The one making a player does with the hands beyond carrying, lashing a
  beam, is one act: a spar let go looking at the other hull lashes it at once, its strength fixed by the hulls and
  the gap (`BoatLashing.Lash`, `LashPlan`), and the raft's parts are counted, not placed. His Final Fantasy XIV and
  Monster Hunter points ask for a making with a skill in it whose result shows; binding a lashing by alternate pulls
  fits D7 as the sheet does. Experiment #1168.
- **Level, the village makes the rest.** The loom weaves an hour a bundle and the canoe yard hollows and seals over
  game hours while the crew sails (D6); the crew fetches, the village makes. Right for us: the long work would be a
  chore by hand, and seeing the cloth grow on the loom and the canoe on its trestles is his "the thing shows the
  work".
- **Not for us, recipe play and quality scores.** Free-mix cooking, alchemy tags, a crafting mini-game with a score:
  they want menus or a screen of their own, against D7 and the rule of no words on the screen. Bigger bags and
  stat-only upgrades likewise.

## Experiments

- #1167: would a stuff with two uses for the boat (flax woven into the bigger sail, or twisted into rope that makes a
  lashing's beam stronger) give a crew a choice they argue over, where now each stuff gathered makes one thing?
- #1168: would binding a lashing by hand (alternate pulls, each a turn of rope seen, its strength by the turns) make
  lashing two hulls a craft the crew is proud of, where now a spar let go across them lashes them at once?
