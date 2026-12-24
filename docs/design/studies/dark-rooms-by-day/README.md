# A room by day

Dark places (`-dark-places`, off) had made rooms people live in too dark by day. This is what was wrong, what it is now, and what four strangers said. How it works: [`unity/docs/dark-places.md`](../../../../unity/docs/dark-places.md).
**Never seen in Unity.** Every picture is the kit bench's, by the game's own shaders, 1600 by 900, the light as it was at the left and as it is at the right.

## What was measured

In hundredths of the light out of doors (`tools/dark-bench/Rooms`, on a server's processor, 4 cores). The first two columns are the light laid on a face turned that way; the last two are what reaches the picture from the box of cells once the eye has opened, without the daylight a house's door and windows throw besides.

A home of 7.5 by 10 m, a door and two windows: laid in 0.5 s
| place | the light laid, as it was | by day | what the eye had | what it has |
|---|---|---|---|---|
| a face 3 m from a window | 1.7 | 3.1 | 14 | 82 |
| the table | 1.1 | 1.7 | 16 | 84 |
| the corner | 0.9 | 1.6 | 10 | 66 |
| the floor under a window | 4.3 | 4.7 | 21 | 94 |
| the floor in the open door | 23.0 | 23.3 | 57 | 70 |

A round hut, a door alone: laid in 0.1 s
| place | the light laid, as it was | by day | what the eye had | what it has |
|---|---|---|---|---|
| a face 3 m from the door | 2.6 | 6.1 | 15 | 94 |
| the back wall | 1.8 | 3.7 | 10 | 78 |
| the floor in the door | 20.7 | 21.5 | 57 | 71 |

The ship: laid in 13.4 s
| place | the light laid, as it was | by day | what the eye had | what it has |
|---|---|---|---|---|
| stern room, a face 3 m from the windows | 3.0 | 3.6 | 19 | 94 |
| stern room, a corner | 1.3 | 1.6 | 14 | 72 |
| lower deck, a face by the hatch | 3.1 | 4.0 | 28 | 89 |
| lower deck, a face forward | 0.5 | 0.7 | 4 | 39 |
| the hold | 0.0 | 0.0 | 0 | 0 |

**What a real room has.** Under 2 in a hundred on average a room counts as not well lit, over 5 as well lit (CIBSE's guide LG10, as [Wikipedia](https://en.wikipedia.org/wiki/Daylight_factor) tells it). A traditional Malay house was measured at 1.5 on average, as a search's summary of vernacular studies gave it; that paper was not read. No source was found for the brief's 2 to 10 by a window and half deep in the room. The pupil closes about a second after a light comes on ([a study of healthy people](https://www.ncbi.nlm.nih.gov/pmc/articles/PMC11642143/)). No source was found for a step from sun into a room.

**So the light laid was about right, and what was done with it was not:**

| What was too low | How much it was | Mended |
|---|---|---|
| the eye: slow (9 s), and one gain for a picture that holds both a window and a corner | nearly all of it | at home by day open in under 2 s, four times at most; the dark parts raised as an eye that looks into them has them (share to the power 0.46) |
| the light of the door and the windows on what faces them | the room looked flat | the game's own, which the dark had switched off, is back by day |
| the sunlit ground before a window | a face got 1.6 times as much with it | laid, by day alone |
| only two bounces | a fifth more with six | five in a house, four in the ship, by day alone |
| walls darker than whitewash | a third more with whitewash | left: a home's walls are daub |

## The four rounds

| | |
|---|---|
| 1, the ground, the bounces, the quick eye | ![](round-1-house-day.jpg) ![](round-1-stern-room-noon.jpg) ![](round-1-lower-deck-work.jpg) |
| 2, the walls' colour in the light, corners brown | ![](round-2-house-day.jpg) ![](round-2-stern-room-noon.jpg) ![](round-2-lower-deck-work.jpg) |
| 3, shown to three strangers | ![](round-3-house-day.jpg) ![](round-3-stern-room-noon.jpg) ![](round-3-lower-deck-work.jpg) |
| 4, the door's light back, the eye half closed by the door | ![](round-4-house-day.jpg) ![](round-4-house-back-day.jpg) ![](round-4-stern-room-noon.jpg) ![](round-4-lower-deck-work.jpg) ![](round-4-lower-deck-fore.jpg) |
| the hold keeps its dark | ![](round-4-hold-noon.jpg) |
| by night nothing changes: not one pixel of the home or of the lower deck | ![](round-4-house-night.jpg) |

## Stepping in and out, 12 frames a second for 3 s

![](stepping-in.jpg)
![](stepping-out.jpg)

In: the threshold is crossed at about 1.9 s; the room is read through the door all along. Out: crossed at about 1.0 s, blue sky again at about 1.4 s.

## What the strangers said

They were four agents who knew nothing of the game, shown six pictures and the two strips.

- **Round 3, three of them:** the ship's rooms are right ("I'd eat, read and work here"). The house is too dark for noon and no light spills in at its door. Going out is dazzling for half a second to a second; one would switch it off.
- **Round 4, before its last change, one:** would live in every room and find things there; going in does not annoy. Going out was still too white by the twentieth door. **The eye that half closes near the door was made after that, and no stranger has seen it.**
- **Still said:** the hold is dead black (as asked); the light in the house is flat, with no patch of sun on the floor; white slits where the ship's side meets her deck look like holes; a small window with grass behind it is a flat lime green.
