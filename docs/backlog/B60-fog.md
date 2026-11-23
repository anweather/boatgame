# B60. Fog, as weather: banks round dawn and after rain

**Size:** S · **Milestone:** M1 · **Needs:** W01 (a kind of weather is one pattern)

## Goal

The user, 2026-11-17: "glassy calm, fog and land breezes, write them up."
Fog is cloud lying on the sea, the weather most made for a game about
finding your way. This task is the weather's part, numbers only; its look
is B66 and steering by sound in it B67. Split from the first fog spec by
D02.

## Build

1. Fog, as a kind of weather on W01's pattern: banks drifting with what
   wind there is, most often in the hour round dawn and after rain, in
   light winds only (none at wind level 3 or more). Settings: how often
   (about once a day at a place), how long (3 to 10 minutes), how thick
   (how far you can see at its thickest, 40 m). Allowed in the home
   waters. Not on the first trip.
2. Its warning signs, from at least 3 minutes before: the wind falling
   light, a haze growing so the horizon softens and far islands fade, then
   a grey wall coming over the water. The core gives how far you can see,
   by place and time, for the look (B66) to draw.

## Done when

- Core (`dotnet test core`, `weather.mjs fog`): over 60 hours at the
  village, the crossing's middle and three places 20 km apart, each fog's
  hour and length; over half within an hour of dawn or after rain; none at
  wind level 3 or more (a table).
- The signs in order for the first five fogs at the village, the first at
  least 3 minutes ahead; how far you can see at a fog's thickest within
  25% of the setting.
- The forecast within 30 s of the tool in play; the check layers the change
  touches.
