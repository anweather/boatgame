# A Practical Guide to Arson at Sea | A History of Fireships (Lesser of Two Weevils)

- **Link:** https://youtu.be/OZ_QwOc8nfc
- **Channel:** Lesser of Two Weevils (16,400 followers), a naval history channel run by two age-of-sail enthusiasts.
- **Numbers:** 17,339 views, 1,458 likes (8.4%), 144 comments, 28:49, uploaded 2025-10-12.
- **Why it was picked:** fire had three notes, on how fire looks (inFAMOUS, Shader Sauce) and how it spreads over land
  (a fire chief). None had read fire *at sea*: what fire does to a wooden ship, and how a burning ship becomes a danger
  to the boats around it. Our game burns boats (X16) and has boats ram and board (D24). This video's like rate is the
  best of the fire-at-sea videos found, and no note has read this channel before. Rejected: Noita's GDC talk
  (291k views; its physics hardly touch fire, two mentions in 30 minutes), Invicta's Byzantine fire ships (923k
  views, a documentary on Greek fire as a weapon, further from us), Gold and Gunpowder's "How Fire Ships Changed
  Naval Warfare" (12k views, 6% likes, the same ground), Szydlo's "Burning Wood" (6.6k views, chemistry with no
  ships in it), and the age-of-sail damage videos (Drachinifel's splinters, 888k views, which belong to `boats`).
- **Tags:** burning, boat-harm

## What it teaches

- **A wooden ship is fuel from end to end (0:07 to 2:30).** Oak hull, canvas sails, hemp rigging and caulked seams
  all burn, and the hold carried pitch, spirits and powder. A ship could be fought for while she took on water, and
  her crew could take to the boats. Fire was "immediate, chaotic, and often fatal". The fear itself sank ships:
  panic sealed a ship's fate "before the flames did". At the Nile (1798) the nearest ships of both sides stopped
  firing, shut their gunports and edged away from the burning Orient before she blew up.
- **A fire ship was a cheap hull made to spread fire (3:09 to 4:40).** An old or bought merchantman was packed with
  brushwood, reeds, resin, sulphur, pitch and oil. Its guns were left loaded to go off as the fire reached them.
  Barrels under chimneys sent the fire up into the rigging, and grappling hooks on the yardarms held it fast to its
  target "like a blazing leech".
- **Its power was mostly the sight of it (4:07 to 4:35, 13:40 to 14:20).** A flaming hulk drifting downwind into a
  crowded anchorage made seasoned captains cut their cables and break formation. At Calais (1588) eight fire ships
  burned nothing, but the Armada cut its cables and scattered, and gunfire finished the job.
- **It went where the wind and tide took it (5:00 to 6:40, 7:13 to 7:30).** At Tyre a burning hulk was towed into the
  siege towers. At Lake Tunis and Red Cliffs burning rafts and ships were let go upwind of a moored fleet, and the
  blaze went "from ship to ship to ship". The Vandals attacked at night with the wind pinning the Romans to the
  shore. Ships rafted together or tangled in each other's rigging died together (Lowestoft, 1665, 14:50).
- **It was easy to dodge with room and warning (8:45 to 9:00, 20:30 to 21:00, 22:40 to 23:00, 23:55 to 24:25).**
  "Easily dodged if the enemy was alert and had room to manoeuvre", and as dangerous to its own side. Once fleets
  fought in open water and kept their way on, it found few victims. Navarino's allies kept fast boats on hand to stop
  fire ships. On the Mississippi, Union gunboats sheered off or towed the fire rafts aside.
- **The designed fire ship (16:25 to 18:05).** A "fire room" of troughs lined with kindling and a slow match, and fire
  trunks (chimneys) up through the decks to throw flame into the sails. Gunports hinged at the bottom dropped open
  and vented the blast outward, so the hull held together as it burned in. A sally port at the stern let the crew
  step into a boat on a chain and row clear.
- **Why it ended (27:30 to 28:00):** steam freed ships from the wind, iron armour didn't burn, and shells reached
  further than a drifting hulk.

## Against ours

(Read 2026-12-19 in the research worktree: `Boats/BoatFire.cs`, `Boats/FireHarm.cs`, `Boats/CLAUDE.md` "Fire harms the
boat after its warning", `Patches/PatchFire.cs`, `Patches/CLAUDE.md`, `StreamingAssets/patches.json`, the head of
`Land/VillagePatches.cs`.)

- **Ahead: the ship burns the way the video says a ship burns.** Every patch is its own material: canvas catches at
  half a plank's heat and burns in 32 s, tarred plank and pitch catch sooner, and mast timber holds out eight minutes.
  Heat passes up twice as readily as across and down half as readily (`up` 2, `down` 0.5), which is the fire trunks'
  lesson without the trunks. A spilt pitch pot burns even on a soaked patch, and one bucket doesn't put it out. A
  cooking fire spills its embers past 25 degrees of roll. A burnt hull patch under the sea is a hole the bilge fills
  by, the sail loses its burnt share, a mast burnt through all round falls, and a deck burnt through drops you to the
  deck below. The video only names these steps, and we count each one.
- **Ahead: the warning comes first, and the boat is never removed.** Smoke and glow come before flame, and nothing
  harms her until `harmAfter` (60 s) after a patch first smokes. She is left crippled or awash, never deleted
  (D24, D2). The video's fire was "immediate and chaotic". Ours is readable, which suits a game a crew learns.
- **Level: what fighting it does.** Two buckets from the second minute halve the flames but don't save the ship from
  a fire at the mast's foot (`mast-fire.mjs`: mast down at 9.5 min against 8.8). The video says much the same of a
  fire that has taken hold. Rain and a crest aboard put patches out.
- **Behind: fire never leaves the thing it started on.** Each thing's patches (the ship, each hut, the dock) are
  stepped apart, and a hut catches only from a torch held or lying against it. A burning raft lying against the
  ship's side, the ship tied up at a burning dock, or a hut beside a burning hut don't pass any heat. That is the
  video's whole subject: ships rafted or tangled together burning "ship to ship to ship", and a burning hulk let
  drift downwind into a moored fleet. On screen, a burning boat would be something you keep upwind of and pole off,
  or cut your line and run from. Today it is harmless unless you stand in it. Filed as #1442, with a downwind weight
  so the wind decides which neighbour catches, which also gives the danger its sign (the smoke blows onto the boat at
  risk).
- **Behind, later: the wind doesn't lean a fire within one ship.** `PatchFire.Step` takes the wind only for drying;
  the heat between patches doesn't care which way it blows, where real deck fire runs downwind. It isn't filed: the
  valley isle's field fire already has a downwind term, and #1442's downwind weight would test the same idea first.
- **Not for us: powder magazines and floating bombs** (the Orient, the hellburners, Operation Chariot). We have no
  gunpowder, and a blast that takes a ship at once is a whole loss with no warning time (D23, D24).
- **Not for us: the fear of the crew** (rumours of no quarter, panic sealing a ship's fate). Our crews are players,
  and their own fear is the game's to earn through readable danger, not a morale number.
- **An idea for play, not filed:** a fire raft (pitch and brushwood on a few logs, lit with a torch and let go upwind)
  as a crew's own tool against a rival boat or a creature's nest fits D24's physical combat and D7 (the torch does
  it). It only means something once #1442 lets fire pass between things, so it is named here as the next step.

## Experiments

- #1442: would a burning thing's heat reach the patches of another thing within a couple of metres, more strongly
  downwind, so that a burning raft drifted onto the moored ship, a hut beside a burning hut, or the ship alongside a
  burning dock catches, and fire becomes a danger a crew keeps upwind of and fends off?
