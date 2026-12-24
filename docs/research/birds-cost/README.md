# The birds' cost before and after B489, and are they still birds? Yes

Issue #1261 (B489) says each bird looks at every other of its colony, and the colony's own sums are done again for each
bird. Both were mended on `develop` on 2026-12-20 and 21 (`Colony.Now`, `Colony.Neighbour`, `Birds.GatherChasers`). What
was missing was a timing of a colony of 60 and a drawing of the paths. Here they are; nothing in the game's code changes.

## The timing (.NET 8, no Unity)

The game's own `Birds.cs` and `Colony.cs`, before (8f1614855) and now (506b28f1e), run outside Unity on stand-ins for the
camera, the clock and the drawing, on a 4-core cloud machine (Xeon, 2.1 GHz). The median of three runs each.

| What | Before | Now |
|---|---|---|
| a colony of 60 terns at noon, all in the air (`Fly`) | 41 µs a frame | 27 µs |
| the same, streaming out at dawn | 43 µs | 25 µs |
| seed 1's biggest roost, 150 birds of three colonies, 9:00 (`Update`) | 0.170 ms | 0.104 ms |
| the same at 12:00 | 0.165 ms | 0.094 ms |
| the same at 17:54 | 0.073 ms | 0.033 ms |

The game's own frame costs more, as Unity runs the same code slower: the PC's bench had 0.38 ms before and 0.18 to 0.19 now
in the island views. The issue's 0.1 ms is still not met there; the curator let that stand on 2026-12-21.

**Tried and left out:** keeping each bird's 20 seeded numbers instead of working them out each frame. Every path came out
the same, and so did the time, within the noise.

## The drawing

![Ten birds for a minute, before and now](ten-birds-a-minute.png)

Ten of the 60 from above for one minute at noon, a dot every 5 s, and their heights below. The same birds fly the same
lines, circle, dive and land at the same moments. Over the minute a bird is 1 cm from where it was on average, 1.26 m at
most (the blue one, jostled at the start before and not now). The two closest birds of the 60 came to 0.36 m (0.71
before), and pairs within a wingspan are 6 in a million, against 1. **Still birds.**

## Found on the way: at dusk, birds are held under the ground beside their perches

Mended since, by #1673: `docs/research/terns-on-their-perches/`. The birds' bodies are now in `Life/Flocks.cs`, taken out of
`Birds.cs`, so what follows, and the timing above, tell of the birds before that.

Not from B489: the code before it does the same. A bird is pushed off any frigatebird or hawk within 40 m
(`Birds.cs`, the `chasers` loop), and down, even when that bird is asleep on its own perch. The frigatebirds roost
beside the terns, so terns that come home after them never reach their perch: they hang still, under the ground, all night.
Only the sea is a floor to a flying bird.

| Roost (seed 1) | Terns due to be sitting at 20:00 | Held off, all under the ground | Furthest from its perch |
|---|---|---|---|
| the home island | 46 | 18 | 18 m |
| the island 5.9 km west | 54 | 22 | 17 m |
| the island 5.7 km south | 96 | 45 | 21 m |

Seen by whoever is near at dusk: a good third of the terns never settle. Arriving after dark, one finds them all on
their perches, as a bird first given a body is put where it should be. Measured with the hour set to 18:00, then
18:36, then 20:00, a minute at each; not yet seen in the game. A likely mend: a perched frigatebird or hawk frightens nobody.
