# Water: "Are Rogue Waves Real?" (Veritasium)

- **Link:** https://youtu.be/WbM7GP7QoEM
- **Channel:** Veritasium (21.5M followers), a science channel that takes its questions to the labs: here the wave
  tanks of Imperial College's wave laboratory and one of the largest wave flumes in the world, with the scientists
  who run them.
- **Numbers:** 15,688,526 views, 94,406 likes (0.6%), 4,200 comments; 28:04; dated 2026-11-25.
- **Why this one:** the five water notes read how the sea is drawn (Acerola, Sea of Thieves, Atlas), how waves bend
  near land (Meldahl) and how a storm makes its swell (Surf Simply); none read the rogue wave, which the game has
  twice over (a great storm's rogues, B163, and the freak wave aimed at a boat, B292 and B490) and which no note has
  compared. Searches: "underwater rendering game caustics" (tutorials only, Ben Cloward's at 16k the best),
  "shallow water color absorption scattering rendering" (engine how-tos), "breaking waves rendering game shoreline
  talk" (Acerola's "How Games Fake Water", 327k, a channel already read), "rogue waves science explained". This is
  by far the most watched of the last (NOVA 496k, Physics Girl 941k, SciShow 381k), by a channel no water note has
  read, and it shows each mechanism made in a real tank.
- **Tags:** rogue-wave, waves, chance-moments

## What it teaches

- **A rogue is about twice the sea around it (0:00 to 0:40, 10:15 to 10:40).** The Draupner platform's wave, 1995:
  the sea about 8 m, then one crest 18.5 m above still water, 25.6 m trough to crest, "a wall of water rising
  vertically out of the sea". In 2000 the MaxWave survey found more than ten waves over 25 m in three weeks of
  satellite pictures: rare at one place, common over the whole ocean.
- **The wind can only build a wave so steep (4:50 to 6:20).** In the wind-wave tank, ripples grow as the wind catches
  more of them; past a steepness the crest breaks into whitecaps and the energy goes into foam. A hurricane's wind
  makes bigger waves but still breaking ones: "there is still a breaking limit".
- **Why a sea's waves are mostly middling (7:00 to 10:40).** Stones as energy shared among four waves: there are far
  more ways to spread the energy than to put it all in one wave, so a big wave's odds fall away exponentially. But a
  wave twice as tall carries four times the energy, so the middle heights gather the most ways: few small waves, few
  giants, most in between, and the tail never quite reaches zero. A 3,000-year wave by those sums hit Draupner, and
  MaxWave said they come weekly: the sums were missing something.
- **Dispersion, and running it backwards (12:00 to 17:20).** Longer waves run faster (the water's circles must cover
  more ground), so a heap of many lengths spreads out. Run in reverse, short waves sent first and long ones after
  catch each other up at one place and one moment: **dispersive focusing**. In the tank the paddles do it on purpose
  and a model ship's bow is buried by a crest that would be 17 to 18 m at sea (17:30 to 18:40).
- **The group that robs its neighbours (19:15 to 21:20).** Waves travel in groups; a taller wave runs a little
  faster, so the back of a group stretches and the front bunches "like a traffic jam", which feeds on itself until
  the group collapses into one spike for a moment, then falls apart. "Kids on a trampoline": one jumps much higher
  because it robs the energy of its neighbours (the Benjamin-Feir instability). The spike stands among waves that are
  lower than the sea's.
- **Seas that cross stand higher before they break (21:20 to 23:10).** One train from one way can only be pushed so
  far before it breaks earlier. Add a second at 45 degrees (Draupner sat between two storms) and the sea becomes a
  checkerboard; where crests meet "there's nowhere for the water to go except up", past the single sea's breaking
  limit. Waves focused from every way at one point reach 30 to 35 m at sea scale.
- **Where they gather (23:30 to 24:00).** 429 recorded events from 2005 to 2021; the sea off South Africa, where the
  Agulhas current runs against the swell, is so notorious that ships route round it.
- **The rogue hole (24:30 to 25:05).** The same focusing can open a trough instead of a crest: a hole in the sea.
  Made in the lab, not yet measured at sea.

## Against ours

Read: `unity/docs/sea-and-waves.md` (the wave bank and its sets, B157 and B158; water added for a while, D41; a great
storm's rogue waves, B163; a freak wave at a boat, B292 and B490), `Scripts/Strike/StormRogues.cs`'s header and
constants, `docs/design/adr/0012-the-sea-is-a-wave-bank-that-remembers-the-wind.md` (its build order, step 3), and
B163's issue (#104) for what it left unbuilt.

- **Level: how our rogue is made.** `StormRogues` raises a wave group (`WaveGroup.Rogue`) that rises 3.5 lengths
  upwind on a 24-degree arc and runs in, standing higher as it gathers, peaks at its place and runs out fading:
  that is the tank's directional and dispersive focusing done by hand, and it falls apart after as the real one does.
  Its height, about 1.7 times the significant height alone and about twice it on the sea's own waves, is the
  oceanographers' rogue (Draupner's crest against its sea is much the same). Every hull floats on it on every
  machine (D41's sea sum).
- **Level: the wave heights of an ordinary sea.** Our sea is hundreds of waves summed (560 in the bank, 64 drawn),
  which gives the video's spread by itself: few small, few giants, most middling. The giants' tail beyond what the
  sum makes is what the seed's rogues add.
- **Ahead: it is seen coming and fixed by the seed.** The video's rogue comes out of nowhere; ours is a long wall
  rising upwind a minute before it arrives, its place and time fixed by the seed (D2), and the freak wave's only
  chance is whether its crest breaks, shown by the white along its top while undecided (D23). The tank's ship
  buried at the bow is our ship met head-on: hurt, never capsized (#1262's ruling).
- **Level: it stands past the breaking limit while it waits.** The freak wave stands 1.6 times steeper before it
  breaks (`RingInSea.WaitingSteeper`), which is what crossing seas do to a real one, though ours says no cause.
- **Behind: it comes anywhere in a great storm, not where seas cross.** D12's plan was a rogue "placed by the seed
  and the clock where seas cross", the crossing sea being its warning sign; what was built (B163) puts one in half
  of all 2 km squares and 10-minute slots wherever the sea is a great storm's, and its way is the wind's. Our sea
  already has crossing seas that a crew can see: the old sea lingering after a front turns the wind (D12's memory),
  a storm's swell from its own quarter under the wind sea, and the bent swell crossing beside an island (B114). The
  video says those are where the tallest, steepest rogues stand. On screen and in play: today a crew cannot learn
  where in a storm a rogue is likelier; with it, a checkerboard sea would be a place to leave. Filed: #1520.
- **Behind: no lull before it.** The video's rogue robs its neighbours: the waves before and after it are lower than
  the sea's. B163's spec asked for exactly that sign (a longer lull in the sets before it, heard as well as seen) and
  left it unbuilt (#104, "Not done"); our rogue is added on top of an unchanged sea. Filed: #1521.
- **Not for us: the rogue hole.** A hole in the sea that swallows ships, rarely if ever seen: our rogue already opens
  a deep trough before its wall (B292), which is the readable half of it.
- **Not for us now: a current against the swell.** Agulhas-like seas steepened where a stream runs against the
  waves would be a fixed, learnable place of danger, but the open sea's streams barely touch the waves today; the
  reef gaps' version (steep waves where the ebb meets the swell) is already #1510's.

## Experiments

- #1520: would a great storm's rogues coming where seas cross (and the crossing seen as a checkerboard from the
  deck) let a crew learn where in a storm a rogue is likelier, where now one may come anywhere in it?
- #1521: would the waves just before a rogue going low (a long lull, the sea robbed by the wave that is gathering)
  give a crew a second sign besides the wall, as B163 asked?
