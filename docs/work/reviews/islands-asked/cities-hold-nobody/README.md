# The seventh build's cities hold nobody (719)

Branch `bugfix/cities-hold-nobody`, from `bugfix/nobody-held` (716). **The pit of 363 m² in world 4's cone city is gone, and of the 30 great cities of worlds 1 to 6 none holds more than it may.** Nobody has opened it in Unity.

![before and after, from the same spot](pit.jpg)

*From the eye of somebody standing in the pit, at (219, 13, -509), looking in under the street. Shapes only, drawn from what the check walks on: no grass, no paint. The ashore bench cannot draw on this PC (it needs a Vulkan SDK).*

## What is not right, worst first

1. **The cut beside the street is still there and still looks wrong.** The hollow under the street is now full of fallen rock and one climbs out of the cut, but the ground beside the street is as missing as before, and its edge hangs over in ragged strips (the green in the picture). The new rock stands in big flat faces; nobody has judged its look.
2. **Three places still fail `NoPlaceHoldsTests`, by their shore alone**, as they did before: 1/cliff, 2/537198560 and 1/cone (below).
3. **The second look costs three and a half times as much in such a city:** 109 s of work in world 4's cone, the greatest, 31 before. It runs beside the game once the island stands. Nobody has timed it in the game.
4. **Seven cities that held nobody have slightly other rock now:** 1, 5 and 6/chalk, 1, 2 and 4/cliff, 6/cone. 2, 3 and 4/chalk and 4/caps are the same to the bit; the others I compared have no cut rock.
5. In the cities made of ships the check still lets a swimmer haul himself up through a floor. Without that, 1, 2 and 6/hulks show one or two more shores of 1 m.

## What opened it

- **No merge of new land.** It was `-paved-streets`, switched on in all start files by 114c1324d. The sixth build's tip had the same pit (369 m²), and every later one; without that word 4/cone holds 1.1 m² as in 708.
- With worn streets the broken rock is laid lower under every street, so that it does not stand out of it (`StreetsOverRock`): up to 5.4 m here. That makes new steep rock, which is then cut as a cliff is.
- **What a player would have seen:** the ground missing beside the street, a cut 3 to 4 m deep in bare rock that runs in under the street.
- The second look for hollows walked only the bare rock. There it saw ways out; in the city a retaining wall stood in them.

## What is mended

- **The second look is told what the city stands there with:** the streets' ground, its walls, steps, paving and houses. It calls nothing a way out that lies under a street or at a wall's foot, and lays stone to climb out by. No switch is off.
- **It lays none where it cannot see the way out.** My first version did, and made two traps of up to 2.8 m² in world 2's cliff city.
- **It sees slits and what only just seems shut.** 5/cone's 8.1 m² has one way in, under a wall: 1.62 m high, and a body needs 1.6.
- **5/cone, 1.2 m²:** a tall retaining wall leans, and behind its foot was a slot one could stand in. Walls that lean over 0.45 m are filled behind.
- **5/stilt, 16 m², was no trap.** The honey seller's door is shut. The check let a wader haul himself up through the shop's floor; now it does not.

## The cities

| | before | now | may |
|---|--:|--:|--:|
| 4/cone | 363 and 0.4 m² | 0.4 | 1.1 |
| 5/stilt | 16 | 0 | 0 |
| 5/cone | 8.1 and 1.2 | 0 | 0 |
| 1/cone | 4.3, 1.1, 0.7 | 0 | 0 |
| 3/cone, 2/cone | 1.9, 1.3 | 0 | 0 |
| 6/caps, 6/hulks, 1/hulks, 5/hulks, 3/caps, 2/hulks | | 3.6, 2.3, 0.8, 0.6, 0.5, 0.4 (the largest) | the same |
| the other 18 | | 0 | |

`left.txt` is stricter: seven rows are gone, 4/cone's is one place of 0.4.

Where: 6/caps (-322, 8, 415), (-67, 29, 279), (-191, 3, 419); 6/hulks (723, 5, 368); 1/hulks (-478, 1, 369), (-594, 5, 317); 5/hulks (120, 5, 610); 3/caps (-190, 29, 288); 2/hulks (-618, 1, 228); 4/cone (28, 20, -465).

## The shores

- **1/cliff, 21 m:** a cave of some 440 m² under the city, with sea water in it. One falls 1.5 to 3 m into it. There is a way out, by jumps of up to 1.2 m, so narrow that only the finest columns find it. Worth a broad one; not plain enough to mend here.
- **2/537198560, 1 m:** a slit half a metre wide between two rocks, open to the sky, with deep water at its foot.
- **1/cone, 1 m:** a false alarm. With columns of 25 cm one gets out there.

## Checks

- Passed on the last code: all quick tests of `Tests.Landplan` (1,226) and `Tests.Land` (390), `HeldPlacesTests` (26). All 88 assemblies compile as Unity would, lint has no errors.
- Passed: a great city of each of worlds 1 to 20 is made the same as before (`RaisedTheSameTests`; the stones are laid later, so it does not see them), and so is the near isle of world 1; the quick starts but one. Not run: that test's home and other near isles; nothing of this branch is asked there.
- Failed, not from this branch: `MakingAnIslandAsksForNoMoreMemoryThanATenthMore`, 438 MB, limit 419 (437 before).
- Not run: Unity, frame times, the rest of the `Long` set. `NoPlaceHoldsTests` itself was not run: I asked its places one by one with the same code.
