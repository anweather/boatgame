# Big spells from charms: the rogue wave, the lightning and the iceberg (X23, X24, X25)

The user, 2026-11-30 (dictated): "really big spells that we can play with the charms" (`docs/work/RULINGS.md`, "Three
big spell charms, each a design first"). Three designs, each shown to the user before it is built (the rogue wave's answers are in `rogue-wave.md`, "Decided"; X23 built it; the lightning's in `lightning.md`, "Decided"; X24 built it; the iceberg's in `iceberg.md`, "Decided"; X25 built it):

| Spell | Task | Design | In a line |
|---|---|---|---|
| Rogue wave | X23, #862 | `rogue-wave.md` | A wave 9 m from trough to crest rises on the far side of where you aim and runs in to peak there about 40 s later, then spreads and fades; it dies in the shallows |
| Lightning | X24, #863 | `lightning.md` | A bolt falls on the tallest thing within 30 m of the aim: on the sea it knocks down whoever is in the water within 7.5 m; on a mast, dry wood catches fire and wet wood bursts |
| Iceberg | X25, #864 | `iceberg.md` | A berg three times the ship's length rises where you aim, drifts with the wind, holes a hull that strikes it, and calves and sinks after 20 minutes |

They were written from the tip of the integration line (now `develop`), a8819c09 and the meteor's two branches,
which are not merged into it yet: `task/X21-meteor-in-play` (e1523469: `Scripts/Meteor/`, `Scripts/Strike/`,
`Sea/SeaHeightSources.cs`, `Scripts/Sea/Shaders/SeaRingWaves.hlsl`, `strikes.json`) and `task/X21-the-chemistry-rules-a-piece`
(c9ffdadf: the piece's README and the rules). X22's pegboard has no branch yet. Nothing here was measured: every number
is a first guess from the code and the files named, to be measured when built (each step's "Done when").

## What the three share

- **The charm and the cast.** Each is a charm on X22's pegboard, its own peg with its symbol above it (a wave, a bolt,
  a berg), cast as the meteor is (D7): hold the charm, aim with the look (the aim ring shows where), close the other,
  empty hand. No new button and no new kind of hold: `MeteorCharm`'s hold and `MeteorAim` serve all four, with the
  spell's own ring and reach.
- **One sea mechanism: a wave group on a ring.** The meteor's ring wave (`RingWave`, `RingRise`, `RingInSea`) is a group
  of crests on a circle, moving out from its middle at the group speed, falling as one over the square root of its
  radius. The rogue wave is the same group on a part of a circle, moving *in* to its middle (the focus) and out again
  past it; the iceberg's rise and its calving are plain meteor rings. All of them are one `ISeaHeightSource` kind and one
  loop in the sea's shader, so where two meet their heights simply add, on every hull and in the drawn sea alike
  (`rogue-wave.md`, "The sea").
- **One strike message (built in X23).** The meteor's `Shared.Send.Meteor(from, aim, tick, landedOn, boat)` became
  `Shared.Send.Charm(kind, from, aim, tick, landedOn, boat)` (`CharmKind`: Meteor, Wave, Lightning, Iceberg): the caster sends the cast, the keeper (the wave master
  of the domain where it lands, the host today, D19) resolves what it needs to (the bolt's target, whether a berg may
  rise there) and sends it again; every peer rebuilds the same thing from whole-number sums of the strike and the
  files.
- **One new patch state: broken.** Lightning bursting wet wood and an iceberg stoving in a hull both break patches
  without burning them (D38 has only "burnt through"). A broken patch harms exactly as a burnt-through one does
  (X16's leak below the sea, X20's opening onto the deck below, a mast's row all round failing it), with no smoke
  first: its warning is the spell's own sign, seconds before.
- **The numbers are data:** each spell gets a block in the game's own `strikes.json` beside the meteor's; nothing in
  the chemistry piece is changed (D41). A spell the 5e rules should carry is asked of the 5e game for a later tag.
- **No chance (D2, D23):** none is a chance moment. Where, when and what each does is fixed by the cast, the clock,
  the world's wind and the rules; a choice (which mast, which side of a berg) is fixed by the geometry or by `Seeded`
  from the cast.
- **Harm by sight (D24):** each shows itself before it harms: the rogue wave's line on the horizon for 39 s, the
  bolt's dark cloud and the glow on what it will strike for 3 s, the berg's rise over 8 s and then its white bulk,
  its pale shelf under the water and the ice round it.

## Order

X23 first (it makes the shared wave group and the `Charm` message), X24 (it makes the broken patch), X25 (it uses
both). Each is its own task branch off the integrate tip of the day, after X21's meteor and X22's pegboard are in.

## Decided for all three (the user, 2026-11-30)

**With D24's switch off (players may not hurt players), a charm can still harm another crew's boat.** All charms can
hurt any crew's boat, the switch or not: the rogue wave and the iceberg are the sea's once raised and meet every boat
alike, as a storm does, and the lightning strikes what it strikes. Each is seen before it harms, and avoiding it is
the play. (The lightning's grey aim ring near another crew, recommended before, is not built.) **But not a player's
body (the user, 2026-12-16, B492):** with the switch off, another player's lightning knocks down, jolts or washes up no
player; it still strikes the boats, the masts and the sea. One setting, one meaning: every harm one player can do
another (`PlayerHarm`).
