# A sun that glows (#466)

The film of flying (#1762, 118 to 128 s): by the arch the rising sun was a plain pale disc, slightly green, with a hard edge
and no glow. Drawn off Unity with the sky's bench, the same hour and place, and mended there; not yet seen in the game.

**What painted it.** Not the sun. The clouds' own pass took the air's colour, with the sun's disc in it, for the haze between
the eye and a cloud (`CloudTraced.hlsl`), so the disc was tinted onto the face of the cloud in front, by how far the cloud was
and not by how thick. At the arch that cloud lets no light through at all. Taking the disc out of that one line takes the fault
away; taking it out of the grey haze under a deck changes nothing. The worst of it is a full disc on a solid storm cloud.

**Now** (`SunSeen.hlsl`) the skybox alone draws the sun, behind the high sheets, the deck and the clouds, and each takes its
share. It has no drawn edge: a white-hot middle falling into its own glow, gold and orange at the line, whiter as it climbs. A
thin cloud glows round it, brightest nearest; behind a thick one there is nothing. So **at the arch, at the film's minute, there
is no sun to see**, only the lit gap under the deck: true, but a film that wants the sun there needs another hour or weather.

- `behind-cloud.jpg`, `through-the-day.jpg`: before on the left, now on the right.
- `rounds.jpg`: 1 a bell with an edge still; 2 a softer fall; 3 dimmer at the line, but pink round it; 4 the glow mixed in and not
  added, right at the line and dull above it; 5 the two joined.

**Noon** is the same picture dot for dot (three skies). The sun goes over to the old small disc between 17 and 41 degrees up.

**No step in one frame:** the sun a sixtieth of a second on, at a cloud's edge, in three skies: the most any dot by the sun
changes, of 255, was 8, 9 and 14 and is 2, 2 and 14 (the last at a cloud's own edge).

**Cost**, counted on the compiled shader (`bench.mjs draw --sums`; `cost.mjs table --before`), a dot of the skybox: with no sun in the picture at
noon 707 sums and 11.7 reads before, 669 and 10.7 now; facing away from a low sun 1800 and 39.1, now 1762 and 38.1; facing it
1800 and 38.3, now 1772 and 37.3. The clouds' trace lost about 270 instructions and a read. One thing went up: with every look off, the
sky's reflection needs 168 registers where it needed 128 (with the looks on, 256 both).

**The green flash** still comes on the last sliver, and no longer leaves a green stripe in the haze under the line.

**Not proved here:** the bench draws no sea and no bloom. The game's bloom comes on top, so the glow will be wider in the game
than in these pictures; if it is too much, `SunHeart` and `SunHalo` are the two numbers to turn.
