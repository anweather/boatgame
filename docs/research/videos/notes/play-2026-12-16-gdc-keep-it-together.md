# Patrick Redding: Keep it Together, Encouraging Cooperative Behavior During Co-op Play

- **Link:** https://youtu.be/uViXS7ozcM8
- **Channel:** GDC (GDC Festival of Gaming; 555k followers). The speaker was the co-op game director of Splinter Cell
  Conviction, before that Far Cry 2's narrative designer.
- **Numbers:** 15,300 views, 404 likes (2.6% of views), 8 comments, 57 min, uploaded 2019-01-07 (the talk is from GDC
  2011).
- **Why picked:** the second `play` note, on the crew rather than the first note's curiosity. Four searches (Sea of
  Thieves' design, Deep Rock Galactic's co-op, the diegetic interface, It Takes Two) found Sea of Thieves' talks only on
  art and engineering, essays on Deep Rock Galactic (Sir Swag's "How Deep Rock Galactic tricks players into being nice
  to each other", 816k, 5.0% likes, read too: shared rewards, roles that cover each other's weaknesses, automatic
  call-outs and a laser pointer, every meeting between players a friendly one), Game Maker's Toolkit on HUDs and on It
  Takes Two's best level, and this. The first `play` note kept this talk for a later run. It is a talk by the man who
  built a two-player game, with what his play tests showed, and its question (what makes players work together, not
  side by side) is our crew's. A channel's talk no note has read.
- **Tags:** crew-roles, pointing, overboard, knocked-down, crew-hands

## What it teaches

- **Shared intentionality (5:04 to 8:05).** Players respond more strongly to the sense that the group is doing
  something together than to any one game motive of their own. Coming back to a Minecraft server after two weeks, the
  friends' new city made him feel he was "not holding up my end of the bargain".
- **Players work together when it gets more out of the game's systems (9:05 to 16:10).** Two spies are far more than
  twice as easy to detect, but players who learn how the guards notice things can work together to be far harder to
  detect, because they read the system, not because the game told them to. That literacy also makes each player bolder:
  more risks, more optional paths, since the partner can pick them up. Where both are true ("meaningful cooperation":
  it matters to success, and the systems notice it) players forgive a rough build.
- **Seven ways to make players cooperate, from forced to free (18:12 to 36:26).** Gating (no one goes on till all
  can: an invisible wall, however dressed up); exotic challenges (one player's controls swapped, the drone pilot
  guarded by the other); punitive systems (one is trapped and only the other can save them); buffing (one makes the
  other stronger); asymmetric abilities; combined actions (a challenge just beyond one player's hands, so they split
  it: one drives the stagecoach, one shoots); and survival (play goes on while one is standing).
- **The smoker is the model rescue (24:20 to 26:20).** Its own sound sets the whole party on edge: they look for each
  other and up at the roofs. Its tongue dragging a player off is "the perfect progress bar", a timer in the world that
  everyone can read. Being caught is avoidable for a player who knows the signs.
- **Two players in identical bodies don't specialise (30:22 to 31:23).** Conviction's two spies had the same moves;
  the loadout choices that could have made them different were barely used.
- **A mark is first a way to talk (36:26).** Players marked enemies for each other ("there's a guy, there he is")
  before they used marks the way the designers meant. In co-op the shared marks got used more than in single player.
- **The best moment was unplanned (37:26 to 39:28).** A downed player bleeding out, the rescuer grabbed in a
  chokehold steps away, the one on the ground shooting the grabber ("duck!"), then the freed one reaching his friend.
  Two rescue systems met; strangers in the play test were high-fiving.
- **The pair's remarks beat the plot (39:28 to 41:30).** The two characters remarked on what the systems did, and
  their talk warmed over the game; players forgot the plot but remembered the two of them.
- **Don't dress up a wall (40:29 to 41:30).** A wall dressed to look natural costs more: players spend their
  togetherness trying to get past it. Better a plain one.
- **Readable first, pretty second (42:30 to 44:32).** Two players make noise of every kind: in the world, in the
  systems, and between themselves. Co-op's lighting was laid as plain circles for the stealth to read, then made
  pretty.
- **Co-op is where a new player is brought in (48:48 to 50:48).** Don't make co-op the hard mode; let the
  experienced player bring the new one up.

## Against ours

Ours is D7 (two hands, few actions), D24 and D27 (combat: knocked down and helped up, washing up), D52 (crew have
roles, two places drive every boat), P7 (the ship's roles on paper), B11 (lost and washing up), B252 (free arms held
up), the horn, and the loop study.

- **Ahead (the crew's literacy is the whole game):** Redding's best case is players who learn a system (the guards)
  and beat it together. Our whole world is such a system, fixed by the seed with a sign for every danger (D2); P7
  splits what each role sees (the lookout hears the signs, the navigator keeps the chart) so the reading must be said
  aloud. That is his "meaningful cooperation" built into sailing, not added to it.
- **Level (combined actions):** D52's two places that drive every boat (the sail at the helm, the stroke at the oar
  place) are his stagecoach: one alone can do it, two do it better. P7 asks whether every role has something to
  decide, which is his lesson from the identical spies; it is waiting to be played, and no new experiment is needed.
- **Level (rescue without a bar):** knocked down (B296, `Play/KnockedDown.cs`, `Play/HelpUp.cs`) is his punitive
  system: a crewmate's empty hand held on the body for 2 seconds raises them, alone they come to after 30, and the fall
  is the sign, with no number shown.
- **Level (readable first):** "every danger has a warning sign the player can learn to read" (D2) is the rule he came
  to; the looks are built to show the sign.
- **Level (no dressed-up walls):** we gate nothing; a crew may split up, and one player can sail any boat alone (D52).
- **Behind (the arm as a mark):** our mark is the body: a free hand's trigger holds the arm out (B252, seen on every
  machine), and D7's "perhaps one button to point and call" was never built because this does it. But the arm goes out
  along the body's turn, about 7 degrees outward of the look on the level and never up or down (`FreeHands.Hand`), so
  from the wheel its line may miss a fin or the white water by a lot at a kilometre. Experiment #1161.
- **Behind (the crew can't see a mate overboard tiring):** the smoker's lesson is a danger to one that everyone can
  time. Our lost swimmer's sign (from 45 seconds the view darkens and the strokes slow) is on the swimmer's own screen;
  the network sends their look, depth and state but not their weariness (`Net/NetSailor.cs`), so on the crew's screens
  they swim the same until they go under. On screen: a turn-back race the helm can't judge. Experiment #1162.
- **Behind, a little (the crew say nothing):** the ship's hands work her lines (B363, `Boats/ShipLineHands.cs`) and a
  hireling can have a lookout's knack (`Goals/Hirelings.cs`), but no hand cries out a sign or remarks on what happens.
  Redding's pair and Deep Rock Galactic's automatic call-outs show how much such voices carry. Left for P7 to say
  first: its hired lookout "says a sign a turn late".
- **Not for us (exotic challenges, survival rounds):** swapping one player's controls for a set piece is the job menu
  D7 forbids, and nobody waits out a round: a beaten sailor comes to or washes up (D24).

## Experiments

- **#1161:** can the helm read from a crewmate's held-out arm which way a sign lies, or does the arm as built point
  too far off? The bearing error worked out outside Unity, with the arm as built and aimed along the look, then one
  two-player picture. S.
- **#1162:** should a swimmer overboard show the crew they are tiring (slower strokes, head lower, an arm waved), so
  the helm can judge reaching them in time? The weariness sent to every machine and drawn on the body; pictures from
  the wheel. S.
