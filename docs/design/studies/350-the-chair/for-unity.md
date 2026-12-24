# The chair in the game: what `HollowChair` needs from it

For a builder with Unity. The rule (`LandPlan/Hollow/HollowChair.cs`) knows no ground, no body and no net; `tools/hollow-page/chair/chair.js` is the example of everything round it.

| It asks for | From the game | On the page |
|---|---|---|
| where the one who helps stands and looks, each physics step: `Step(dt, x, z, yaw, minutes)` | the player's body and look | `step` |
| the hall's minutes from noon | the shared clock, slowed while somebody is in the hall at noon (open question 1). `Minutes(seconds)` is only the page's own day | `hour` |
| what a hand would take: `Would(...)`, for the aim ring | the ring's grab icon; it says arm, chair, down or seat | `would` |
| a hand closing: `Takes(...)` | either trigger. A chair is a thing for two hands: the free hand follows. Setting down asks first whether the ground there is level and free | `hand`, `clear` |

**A person who takes one's sleeve.** `oldX`, `oldZ`, `oldYaw` are where they are; the ground gives the height. Their hand reaches for a point on the helper's arm while `holds`; when the helper is over `Sleeve` away they let go by themselves and hold the hand out.
They must not be one of the town's people who go about (`PeopleMakeWay`): the rule moves them. They walk round nothing but the chair, so the way they are led is the helper's care.

**A thing carried in both hands.** The chair hangs before the body at `HoldsAhead`, lifted 0.5 m, its back away from one. No other carried thing in the game stands in one's view; that is wanted here. While it is carried one goes at `CarryPace`, does not run and does not jump.

**By two.** `ChairForTwo.Step` takes both players' wishes to move and gives the pace; the chair goes with it by `Borne`, and `LetDown` when it returns true. One machine works it, the one whose player took hold first; the other sends only its wish. Call `AllowsForTheLine` each step, or a wish that comes
0.2 s late counts as a false step. Draw both carriers at the chair's two ends, never where their own bodies were last heard of: they lag, and would stand in the old one.

**The crowd.** `Aside` says how far one who stands goes for a chair that comes; for anybody without a chair they stay. In `PeopleMakeWay` that is a comer with a wider berth.

**The Light.** `Lit` is the truth for any point; `Slit` narrows it at the end. The same four numbers go to the shader. It needs the laid light of the hall to go down with it (`hall.closes` in `chair.js`).

**Kept in the save:** nothing. Each noon begins afresh with the old one by the quay. (Whether they know one the next day is a question worth asking.)

**Tests that must pass there too:** `HollowChairTests`; then by hand, two players: set off together, set off apart, one leaves while carrying.
