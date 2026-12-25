# Charms: holding, casting, dropping and throwing

How a spell's charm plays (X22, X28; the code is `Scripts/Meteor/`, its detail in
`Assets/Boat/Scripts/Meteor/CLAUDE.md`). The user, 2026-12-06: "pick up, stay in hands,
use hands to cast" and "Throw and drop are same button. Just press or hold and
release." The feel follows the 5e game's unified casting: press, the charm gathers
visibly in the hand, release fires.

## Taking one

- Look at a charm on a **charm shelf** (at home by the dock's foot, or in the ship's
  cabin) or one lying on a deck or the ground, within arm's reach, and close a free
  hand. The charm goes straight into that palm (`SpellCharm.InHand`, `TakeInto`).
- It **stays there** with the hand's button let go, until it is dropped or thrown.
  A charm in a hand shows its spell's **symbol** low on the screen on that hand's
  side (left hand left of the middle, right hand right of it), the same painted
  shapes as over its peg (`CharmCasting.Icon`).
- Holding it, the look's point on the sea or the ground shows as the spell's **aim
  ring** (the meteor's burst, the wave's focus, the bolt's striking distance, the
  berg's waterline).

## Casting: the gather

- **Close the other, empty hand** to start the **gather** (`CharmCasting`,
  `CharmGlow`). Over **1.2 s** (`GatherSeconds`):
  - at its start: a glow of the charm's colour in the **casting hand**, the one you
    see reach out (twice the stone's size), a small light, a rising swell, a light pad
    rumble; the charm in the other palm starts to swell too;
  - half way: the glow at four times the stone, the light brighter, a chime, a
    stronger rumble;
  - full: the glow at six times the stone, the light at its brightest, a higher
    chime and the strongest rumble; the glow, the light, the aim ring and the
    hand's icon then beat twice a second until you let go.
  - From your own eyes the glow is smaller (X29; the user, 2026-12-06: "Smaller from
    the eyes"): it grows the same way but at full covers about 4% of your view
    (`CharmCasting.EyesShare`, whatever the hand's distance), and its light is about a
    third as bright (`CharmCasting.EyesLight`), so the sea and the aim ring stay clear.
    Every other player still sees it at two to six times the stone, as above (kept
    15 cm short of their eyes, `CharmGlow.NearEyes`).
  - All the while the aim ring is wider (1.5 to 3 times) and the hand's icon fills.
- **Let the hand go once the gather is full** and the spell is cast where the ring
  was: the glow flashes and goes, the pad gives one more rumble.
- **Let it go before it is full** and it is **cancelled**: the glow fizzles and
  shrinks away, nothing is cast.
- **Spent and good again** (`CharmRest`; the user, 2026-12-24: "It took a minute for it to go ... more of a cooldown"):
  the stone goes out and shrinks in the palm the moment it is cast and stays dark; when it is good again it flashes
  alight with a chime and a rumble. A hand closed on a dark stone gets a dead knock and one weak flicker (wait); one
  closed where the spell takes no cast, a fizz (aim elsewhere).
- **The great wave answers at once:** a low sound from out where it will rise, the birds within 350 m go up
  (`World/Frights`), and the sea draws back from the shore it will strike and stays back until it comes
  (`docs/sea-and-waves.md`, `SeaFlood`). Every player's machine does the same from the cast alone.
- No gather starts while the last cast is not ready yet (a meteor still falling and
  half a second more, a wave not yet peaked, a bolt not yet struck, a berg not yet
  risen), while the wave's ring lies over land, or while the berg's outline is grey
  (refused). Looking at a shelf or a lying charm, the closing hand takes, it does not
  gather.
- Playing together, every other player sees the gather at the caster's hand (the
  same glow, light and sounds), its cast or its cancel; the cast itself is shared as
  before.

## Dropping and throwing: the holding hand's own button

- The charm's own hand's button counts once it has been let up after the take.
- **A tap** (shorter than 0.25 s, `TapSeconds`) **drops** it: under the hand on a deck
  or the ground, where it can be taken again and fades after two minutes, or over
  the water it sinks, gone.
- **Hold and let go** to **throw** it along the look, lifted a little: the longer the
  hold, the harder, from 4 m/s just past a tap to 14 m/s after a second more
  (`ThrowLeast`, `ThrowMost`, `ThrowWindUp`). Looking level from standing that is
  about 3 m after 0.4 s, 8 m after 0.8 s and 14 m after 1.3 s. It lies where it
  comes down on a deck or the ground, or sinks in the water.
- A handle or loose thing that hand takes, a jolt or a knock-down drops it too.
- The shelves always have more: a charm lost is another from the shelf.

## Checks

- `dotnet test core/Tests.Chemistry --filter CharmCastingTests` (the gather's stages,
  the tap and the throw's distance against the hold, the icons).
- `node tools/measure/meteor/charm.mjs [--pictures <folder>] [--size WxH] [--hour <h>]`:
  in Play mode, a charm taken stays in the palm, a full gather casts once, an early
  release cancels, a tap drops, three holds throw farther each, and each of the four
  charms gathers and casts; the full glow's share of the view from the eyes (under 8%);
  pictures of each and a contact sheet, the game view's (ScreenCapture) with the hand's icon.
- `node tools/measure/meteor/meteor.mjs` (the shelves and the meteor charm) and
  `node tools/make/net.mjs <folder> 150 local meteor` (each player sees the other's
  gather).
