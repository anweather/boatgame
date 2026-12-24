# The sea before and under a storm knows of it (#1725, brief 293)

Behind `-storm-on-the-sea`, off. Every picture is the sea bench's (the game's own shaders and weather, no Unity), before on the left, after on the right, from 1.7 m; the distance is to the storm's
middle, and a great storm's rain begins 5.7 km out from it. **Nothing here has been seen in Unity.**

![Noon: 26, 16, 12, 8, 6.4 and 3 km toward the storm, 3 km toward the way out, under its middle](noon.jpg)
![Five o'clock, sunset, night with a flash: 26, 16, 12, 8, 3 km each](five-sunset-night.jpg)
![An ordinary storm at 12 and at 20 km; the storm that ruins the village at 30 km](leftovers.jpg)

`line-coming-on.mp4`: 20 s from a raft, the wind's line from 92 m off to 12 m off at the storm's own 4 m a second. It ends before the wind is felt.

| Sign | What is drawn | Its cause, as read | Where from |
|---|---|---|---|
| The shade | slate water where the storm hides the sun, and less of the sky's light; the storm itself mirrored, met from where the water lies | a rough sea mirrors a wide part of the sky | Cox and Munk 1954; Mobley 2015, sea-surface reflectance |
| The gust | a dark rough line, bent as the wind's edge is, white caps behind it | water darkens to windward, white caps form as the gust nears | SAIL, "Sliding past the squalls"; UBC ATSC 113 (gust fronts) |
| The rain's foot | the sea's line lost behind rain, a low pale foot, near by rings and beaten small waves, fewer white caps | rain damps short waves, makes ring waves, and white caps go in seconds | Tsimplis and Thorpe, Nature 1989; Cavaleri and others, JGR 2015 |
| The way out | a grey-green light low down, brightest where the edge is nearest | thick cloud water takes red out of light; the green is weak, and its cause is still argued | Bohren (NASA Goddard colloquium); Gallagher's thesis, Oklahoma 1997 |
| The flash | the lit cloud mirrored in the water | the cloud spreads the channel's light | NSSL Severe Weather 101; WMO Cloud Atlas |

The sources were read through a search's summaries, not in full; the shade's two are about reflection in general, neither says "slate under a storm".

**The numbers are the weather's.** The line lies where `GustFront.Share` begins, from the same blow; a test holds the two sums equal at some thousands of places. It wavers by up to 40 m either way.
So it runs **600 m** before the rain, not the kilometres of a real one: that is where the game's wind begins (the pace's `gustFront`), and the line must not lie.

**The storm's own body did cast into the shadow picture** near by; the sea threw it away wherever the weather map said storm, and past the picture's 4.5 km there was none. Both are mended. A storm past the march (17 to
22 km) with a low sun behind it casts too.

**The deck** needed nothing new: its sun is the shadow picture's share at the eye. Sunlight there at noon, red: 1.14 at 16 km, 0.96 at 8, 0.28 at 6.4, 0 at 3.

**Leftovers.** The high veil's edge is ragged and uneven, not a disc. The storm that ruins the village has the new body, a third wider, till 19 km; from there to 13 km it goes over to its own wall and open eye. Its
signs are untouched. It has no dark line: its wind is not a `GustFront` blow.

**Costs** (counted, not timed; every branch once):

| | Off, or no storm about | A storm about |
|---|---|---|
| the sea, reads and sums a pixel | 152, 12241: as before this branch | 153, 12971 (a whale's part is in the same word) |
| the clouds' trace, compiled | 207, 8234: as before | 207, 8246 |
| the sky over the line | 76, 2483: as before | 82, 2598 |
| the shadow picture | 85, 2417: as before | 85, 2486 |

The trace's reads a ray are the same on and off at every distance: 26 km 1664, 16 km 1049, 12 km 734, 8 km 729, 3 km 858, under it 1100. The sea's sums do not hang on the distance; each further storm of the four
walks its loops again. Off or with no storm, `SEA_MET` and `SKY_STORM` are not compiled in. The price is variants: the skybox's, the trace's, the line's and the shadow's are doubled.

**Strangers** (three fresh agents, not people, told nothing; on the round before the last): at 12 km "reads instantly", "a clear warning and a clear choice"; asked what they would do in a small boat: "reef now and steer for the bright gap",
"turn away and go round it", and inside "sail down, bow to the waves". **Against it:** "the rain never touches the water" (the pale foot was too high and pale: made lower and dimmer since); the wind's line "a seam or glitch" from a still, and
"it fails to say a squall is arriving" (its edge a little softer since, **not shown to strangers again**); toward the green light, "nothing tells me which way is out"; the foam "cracked glass", the waves too low, straight edges in the rain.

**Not right yet.** From 1.7 m, water past a kilometre is a pixel or two high, so at 8 km and more what changes is chiefly the mirror; the line shows plainly only from some 100 m, about 25 s before the wind at the storm's 4 m a second: a short warning. The green light is plain beside the old picture and
not by itself. The foam's cracked look and the rain's straight edges were there before. In the bench a held storm has always stood there, so its sea is grown at once.

**With Unity look first:** the frame's time at 8 km and at 3; whether the picture stalls when a storm first comes into reach (new variants); then sail through the line and see that the wind strikes with it.
