# The canoe sails both ways: the shunt (B374)

The user, 2026-12-01, offered a fix to the float, paddling her round, or sailing both ways after B371 found the
outrigger canoe will not come about from her helm: "Sail both ways". This is the design step; nothing is built until
the user answers the questions at the end.

## What B371 found

- From her helm alone the village canoe (5.5 m dugout, 2 m2 fore-and-aft sail, her float 2 m out to port on two booms,
  `BoatDesign.Canoe`, `LashPlan.OutriggerAt`) came through the wind in 2 of 7 runs; she stalls 38 to 47 degrees off the
  wind and is paddled round from her oar place.
- In the core the bare dugout comes about from her tiller in 24 s; with her float lashed on she does not come up from a
  reach at all, even with three times her rudder. The float holds her (inferred, not found out).
- So a canoe with her float on one side is a boat that should not tack. The Pacific's answer is the proa.

## How a proa goes about

A proa never turns her bow through the wind. Her two ends are alike. To go the other way she stops (the sail let fly,
the canoe beam-on and still), the foot of her sail (its tack) is carried from one end to the other, the steering paddle
is shifted to the new stern, and she sails off: her old stern is now her bow. Her float stays on the same side of the
wind the whole time; she zigzags upwind like any boat, but each leg starts with a shunt, not a tack.

## The design

### Her float to windward (the Pacific proa)

The float is to port, so she always sails with the wind from port: on starboard tack as sailors say, whichever end is
her bow. Windward, the float's weight holds her up against the sail's heel (today it does so on one tack and is pressed
under on the other). The danger it brings, as on a real proa: caught aback (the
wind coming round to starboard, in a wind shift or when she is steered too far up), her float is lifted and she can go
over to starboard. Its warning sign is the sail's luff shivering and then filling from the wrong side, and her float
lifting clear; the crew's call ("She's backing!"). D2: seen before it happens, never a roll.

### Ordered from her helm, with no new button (D7, B371's controls)

The helm stays her one sail place: left and right steer, forward and back set the sail. **A shunt is ordered by
steering her up past where she will point**: held hard toward the wind once she is as close to it as she sails (about
50 degrees off, where she stalls today), the crew shunt her. Asked of her helm she does what the helm wants, to point
higher than she can, and the only way she has to do that is to shunt and sail off the other way. Letting go of the
stick before the crew start leaves her on her course. Bearing away never shunts.

Other ways considered: the sail all the way back and held there (a second meaning on "furl", and furling is wanted
alone); a shunt whenever the wind comes round to starboard (it takes the choice from the player and hides the danger
above).

### What the crew and the player see (a guess: 12 to 20 s, measured once built)

1. The crew's call ("Shunting!"); her sheet let fly, the sail flogging; she slows and lies beam-on, the float to windward.
2. Her two paddlers lift the sail's tack from its end and walk it, yard and all, along her to the other end; the mast
   rakes the other way. The steering paddle is lifted from the old stern and put over at the new one.
3. The sheet is hauled in and she gathers way the other way. The held mark's arrows and her hint read as before: left
   steers her to the left of the way she now goes.

If she is aback partway (the wind round to starboard), the crew finish the shunt the other way or let fly; the sail is
never held aback by them.

### Her steering at both ends

- **Her helm's place stays amidships, by the mast** (5.5 m: the steersman reaches either end with the long paddle), so
  the player does not walk. Her steering paddle is drawn at whichever end is her stern. Recommended.
- Or the helm moves to the new stern, and the player walks there (her place at each end; the one at her bow is a
  lookout's).

### What changes in her, the core first (T12)

- `BoatDesign`: `shunts` (the canoe), her mast amidships (`mastForward` 0), her two ends alike (the dugout already
  nearly is). Her heading is her hull's along with a sign (`ends`: +1 or -1), flipped at the shunt's middle.
- The sail's push, the rudder's place and the paddlers' stroke are along `ends`; the float's booms do not move.
- `WheelOrders.Work`: a stall held toward the wind past `ShuntPast` (seconds at the helm hard over while within
  `PointsAt` of the wind) starts `Shunt` (let fly, wait for way to fall below `ShuntWay`, flip `ends`, sheet in), the
  same in the core and play, shared over the network as an event and `ends` in `NetBoat`.
- The raft (she wears round) and the ship (she tacks) unchanged.

### Checks (after the user's word)

- `WheelOrdersTests` (core): the canoe shunts from her helm alone, out of a reach, and reaches back; her speed on each
  reach before and after; her float never to leeward; a gust from starboard backs her and her float lifts first.
- `helm-sail.mjs --boat canoe`: out, reach, shunt, reach back, run and in; shunts that come off of 7 tries (7 of 7):
  `unity/Builds/pictures/B374/`. Both players see the same shunt (`make/net.mjs`).

## Questions for the user (one at a time; the first first)

1. **How is a shunt ordered?** Recommended: steer her hard toward the wind once she points as high as she can, and her
   crew shunt her. Or: hold the sail all the way back (furled) for a moment and then steer.
2. **Where does the helm stand?** Recommended: one place amidships working whichever end is her stern. Or: walk to the
   new stern.
3. **Which side does her float keep?** Recommended: to windward (the Pacific proa: steadier, with being caught aback as
   her danger). Or: to leeward (the Atlantic proa: the float a buoyant hull holding her up, harder to capsize, slower).
