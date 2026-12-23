# Water: "Wave Refraction" and "Wave refraction" (Keith Meldahl)

- **Links:** https://youtu.be/G1FIBuybN78 and https://youtu.be/E9UJjdlTQQI
- **Channel:** Keith Meldahl (7.4k followers), a geology professor (MiraCosta College, author of books on the
  Pacific coast's geology) teaching his oceanography lab.
- **Numbers:** the first 235,236 views, 1,409 likes (0.6%), 76 comments, 2:30, 2011-12-18; the second 144,370
  views, 735 likes (0.5%), 31 comments, 4:56, 2014-07-23.
- **Why these:** the curator asked for water on a question the three water notes (Acerola's FFT ocean, Sea of
  Thieves, Atlas) didn't touch: how real waves behave near land. Searches: "how waves break on a beach shoaling
  refraction", "rendering shoreline waves breaking game GDC" (Blender and Unreal tutorials, and Acerola again),
  "water clarity shallow water rendering caustics game", "underwater rendering game talk" (nothing with a talk's
  standing). His two are the best-watched explanations of refraction by someone who teaches it, a new channel,
  short and on one question, so both are read. UNSW's "How do waves break?" (113k) and Concerning Reality's
  "How do Ocean Waves Work?" (760k) are general; left.
- **Tags:** swell, surf

## What it teaches

- **Waves feel the bottom at half their length (first 0:04 to 0:30; second 0:11 to 0:36).** The water's orbit dies
  out at the wave base, half a wavelength down. In water shallower than that the orbit drags on the bottom: the
  waves slow, bunch up, grow taller and break. Before they break they bend toward the shallower water, since the
  part of a crest in the shallows goes slower than the part over deeper water.
- **Energy goes to the points, not the bays (first 0:34 to 1:25).** Off a headland the water is shallow and the
  crests slow; in the bays either side they keep their speed, so the crests wrap round the point. Drawn as arrows,
  the waves' energy crowds onto the headland (the biggest waves, the most erosion) and spreads out in the bays
  (small waves). A sailor's rule from it: land in the bay.
- **Extreme bending (second 1:05 to 1:30).** At Rincon the swell comes straight in off the Pacific and turns about 90
  degrees round the point, running down the shore. Off two small Hawaiian islands, straight crests come out
  "radically bent" because they drag near the islands and still go fast in the channels between.
- **Crests take the coast's shape, not wholly (second 2:20 to 2:30).** The rule for drawing a refraction diagram:
  slower nearer land, faster where deep; the waves tend to conform to the coastline's shape, but not completely.
- **Focusing over an underwater ridge (second 2:45 to 4:30).** A crest that bends concave in its direction of travel
  focuses its energy on one spot. Over a ridge running out under the sea, the swells slow on the ridge and wrap onto
  it from both sides: one big wave at one spot, an "A-frame" peak, low on both sides, breaking left and right
  (Jaws on Maui, Mavericks). The surf there marks the ridge below.

## Against ours

Ours: `unity/Assets/Boat/Scripts/Sea/` (`Surf.cs`, `ShoreField.cs`, `SwellBend.cs`, `SeaWaves.hlsl`'s `Surf`
functions) and `unity/docs/sea-and-waves.md` (The surf, B06; The reef's shelter, B53; Islands bend the swell, B114).

- **Level, the crests' shape near the shore.** `ShoreField` lays the breakers' crests on equal travel times to the
  shore at the shallow-water speed (`sqrt(g d)`, depth held between 0.4 and 14 m), so a crest slows in the shallows
  and wraps to the coast: his rule "slower near land, faster where deep" by construction. (Ours wraps them wholly,
  even round a shore facing away from the sea, where `Surf.Lee` keeps them a third as high.)
- **Level, shoaling and breaking.** `Surf.Envelope` grows the open sea's height 1.3 times toward the break, breaks it
  where the water is 1.69 times as deep as the wave is high, runs a broken wave in and a wash up the sand; behind a
  reef the shallowest water crossed cuts it down (B53).
- **Ahead, the swell bent round a whole island.** At sea scale `SwellBend` gives each island a lee behind it and two
  bent swells crossing either side, his two Hawaiian islands' picture; his videos show it only as a diagram.
- **Behind, where the surf is big.** The height the surf starts from is the open sea's times `Surf.Lee`, which goes
  by the dot of the shore's way and the sea's way only, and the reef's shelter. A point and the back of a bay facing
  the same way get the same breakers; the energy crowding onto the points and spreading in the bays is not there. On
  screen: the points would boom and smoke with spray, the bays lie quiet, and a crew would see from the water where
  to land. Our sea floor follows the outline (`IslandShape`, deeper by distance from the shore), so the points'
  bulging depth lines are already in the ground for a traced refraction to use. Experiment #1280.
- **Not yet ours, a ridge under the sea.** The A-frame needs a shoal or ridge running out from the shore; our floor
  has only the shore's outline and the reef. Named in #1280 as a follow-up (a lone peak of surf offshore as the
  sign of a shoal, D2), not filed on its own.

## Experiments

- #1280: an island's surf height set by the swell's bending over the shallows (big on the points, small in the
  bays), traced outside Unity on six islands' ground against today's `Surf.Lee`.
