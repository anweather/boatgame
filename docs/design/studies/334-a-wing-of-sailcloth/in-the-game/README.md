# The wing of sailcloth stands in the game (brief 412)

Behind the town's own switch, `-town peak-hanging`; no switch of its own. **Nothing here has been seen in Unity.** The rules ran in plain C# (`core/Tests.World/Wing*Tests`, `PlaceWingsTests`), both players and the
Editor's half compile, and the pictures are the bench's.

![](eight-eyes.jpg)

## One command

```sh
node tools/make/build.mjs --mountain
node tools/make/town.mjs play peak-hanging <folder>
```

**Walk in the peak hanging**, then up: the plank street, the market, the cleft stair, the Lip. The rack stands on the left as one comes out of the stair.

## What one does

| | |
|---|---|
| Take it | Look at a wing on the rack, close both hands together. Again at the rack hangs it back |
| Carry it | It is folded in the stair's mouth and opens by itself on the boards. One cannot take it down into the town: it goes back on its rack |
| Leap | Walk or run off the end. No button: with a wing in hand and nothing underfoot, one flies |
| Steer | Forward pulls the bar in (steep and fast), back pushes it out (slow), left and right lean. The look leans it a little. One hand closed takes that hand off the bar: half the say, and it creeps to one side |
| In the cloud | The horizon goes. Drops under the bar run to the low side, the ribbon streams to the high one: lean until both hang straight |
| Come down | On water: push out just above it, and swim. On a beach: gently, and one stands with the wing in hand; both hands lay it down. Too hard, or into trees, breaks the wing and not you |

## Nobody falls into nothing

- **From where:** the Lip only, and it is 14 m of boards to run on. Nobody stands in the way at any hour (a test); four of its people were moved aside for it.
- **If there is no wind:** a leap at a walk with no wind at all loses under 90 m and flies (a test). The air never sinks one faster than 14 m/s.
- **If one flies back into the rock** above the cloud: the nets. Grey, and one stands by the rack; so does the wing. Under the cloud it is the trees: the wing is broken, one stands on the slope and can walk down.
- **If the wind blows onto the wall:** the air over a sheet of cloud lies still on it, as it does over real ones, so one always gets away; the day's wind begins under the cloud. *This I changed:* with the game's wind as it was, a
  fresh day blew the wing straight back into the cliff.
- **Without a wing** the Lip is what it was: one falls into the grey and is set back.

## The questions of the brief

| | |
|---|---|
| by night | One flies as by day, but levels out more slowly, for one sees the horizon less. The wall gives no warm air |
| in a storm | The wings are lashed to the rack: no ring on them, nobody takes one. A storm met in the air shakes and turns one; it never kills (4 storms flown, each with and without a hand on it) |
| with a friend | Two wings, one each. Both reach for one: the host's word, and the other is there for the friend. Each sees the other's wing bank and the hands on its bar |
| a friend leaves in the air | Their wing hangs on the rack again |
| saved in the air | Nobody is kept there: one wakes on the Lip, the wing on its rack. A wing left on a beach or drifting is kept where it is (save version 46; another branch that also takes 46 must move one of the two) |
| the wing afterwards | It lies on the beach, or awash and riding the waves, or in the trees. By the second morning there is a new one on the rack |
| far from every boat | One swims, tires and washes up, as ever. The wing is lost |

## How far

`dotnet run --project core/Islands -c Release -- wing-reach` flies it: a pilot who does what the page's friend does, round the mountain and through its cloud. The wind blows towards the east; km from the Lip, minutes.

| one goes | none | light, 4 m/s | fresh, 8 m/s | strong, 13 m/s |
|---|---|---|---|---|
| north | 8.9 in 15 | 1.3 in 3 (the slope) | 1.3 in 3 (the slope) | 1.3 in 3 (the slope) |
| north-east | 1.1 in 2 (the slope) | 1.1 in 1 (the slope) | 1.1 in 1 (the slope) | 1.1 in 1 (the slope) |
| east | 9.3 in 14 | 15.0 in 15 | 16.7 in 15 | 18.5 in 15 |
| south-east | 9.6 in 15 | 13.4 in 15 | 14.8 in 15 | 16.5 in 15 |
| south | 10.0 in 15 | 11.0 in 15 | 11.7 in 15 | 12.8 in 16 |
| south-west | 9.7 in 15 | 6.5 in 14 | 6.4 in 15 | 6.7 in 15 |
| west | 9.7 in 15 | 4.4 in 15 | 2.6 in 15 | 1.0 in 10 |
| north-west | 9.8 in 15 | 6.7 in 16 | 6.0 in 15 | 5.8 in 15 |

About a quarter of an hour, whatever the wind; **10 km in still air**, up to 18 with a strong wind behind, as little as 1 against it. (To the north and north-east a spur of the mountain stands in the way and my pilot
came down on it: a person looks and goes round.)

Which islands lie in that ring, `wing-reach isles <seed>`; world 1, the wind the pilot's friend or not:

| island | from the peak, km | way | half as wide, m | no wind | light, 4 m/s with one | light, 4 m/s against | fresh, 8 m/s with one | fresh, 8 m/s against |
|---|---|---|---|---|---|---|---|---|
| Atoll | 6.2 | north-west | 496 | beside it, 12 min | beside it, 12 min | 1.1 km short | beside it, 12 min | 2.7 km short |
| Islet | 8.8 | north-east | 272 | 7.6 km short | on it, 13 min | 7.6 km short | beside it, 13 min | 7.6 km short |
| Islet | 9.5 | south | 256 | on it, 15 min | on it, 13 min | 4.9 km short | beside it, 13 min | 6.4 km short |
| Cay | 10.0 | north-west | 600 | beside it, 15 min | on it, 14 min | 5.0 km short | beside it, 13 min | 6.7 km short |
| Atoll | 10.1 | north | 488 | 9.6 km short | 9.6 km short | 6.0 km short | 9.6 km short | 7.4 km short |
| High | 10.8 | west | 552 | 0.5 km short | on it, 14 min | 5.6 km short | on it, 13 min | 7.3 km short |
| Cay | 11.3 | west | 592 | 1.0 km short | on it, 14 min | 6.5 km short | beside it, 13 min | 8.2 km short |
| Cay | 11.5 | north-east | 352 | 10.6 km short | 10.6 km short | 10.2 km short | 10.6 km short | 10.2 km short |
| High | 13.6 | east | 496 | 3.9 km short | 12.0 km short | 8.8 km short | 12.0 km short | 10.2 km short |
| Atoll | 14.3 | north-west | 368 | 4.2 km short | beside it, 14 min | 9.1 km short | beside it, 14 min | 11.1 km short |

**Where a ship should lie:** downwind of the peak, 10 to 14 km off, by an island if there is one. In still air 6 to 9 km. With no island, the sea is as good: one comes down within 40 m of a raft one steers for (nine flights in light wind, a test).

## The eight eyes

The first picture, row by row: the rack; carried on the Lip; just leapt; a friend leaving; in the white (the white of this one is the shader's sums worked out by themselves, for the bench cannot draw it); under the cloud; back at
the wall; a wing carried, from the Lip's end. The bench draws no hands under the bar and no island under the cloud. Low in the wall in the seventh there is a row of small holes and a hard edge of shade: the bench's, as far as
I know, but look for them.

Beside the page (left the page, right the game's own shaders):

![](beside-the-page.jpg)

## Three things most likely wrong

| What one would see | Where to mend it |
|---|---|
| Hands beside the bar, or the arms too short for it | `WingSeen.BarHigh`, `BarAhead`, `BodyAhead` (`World/WingSeen.cs`): shoulders to bar is 0.6 to 0.8 m now |
| The nets at once on leaping, for something solid stands in the way of the first metres | `WingsInPlay.RockFrom` (seconds without asking), `RockRound` |
| The white of the cloud flashes, or the sky's clouds jump as one leaves it | `WingWhite.Hides`: over it the sky's own clouds are not traced; 2 never stops them |

Then: is the cloth lit from behind? On the page the sun comes through it. The game's cloth shader has no such light, and I did not add one.

## What a frame costs in the white

Not measured: no graphics card was here. Counted: six noises a pixel, 24 hashes and one light, on a ball of 432 triangles, once. Wholly within, it is drawn before the sky with its depth, so the sky, its clouds, the sea and
the land behind it are not worked out on the card, and the pass that traces the clouds is left out. So the white should be the cheapest part of the flight; to be measured in a build. Outside a cloud the ball is off, not faded. A wing is 2,300 triangles in five materials; ribbon and drops only within 60 m.

## Not here

- The drops that run over the cloth itself: only those under the bar.
- The glory, the friend who goes first and shows the way, the oar held out to a swimmer: the page has them.
- A wing for two; taking a wing aboard. Stepping aboard with one leaves it.
- The ears that close on the way down: wind and the cloth's flapping are heard, that is not.
