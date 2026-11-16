# B08. The ring says what a hand is about to take

**Size:** S · **Milestone:** M1 · **Needs:** nothing

## Goal

Without a word, a new player can tell the tiller from the halyard from the
anchor before taking hold, and can tell what the move keys will do once they
have it.

## Now

- `Play/HelmHud.cs`, `Dot(Sailor)`: one soft ring, drawn on the thing a hand
  could take (a handle, a boat's side, a crew mate in the water, a loose
  part), filling while an effort is under way. It is the only thing the game
  itself draws. It is the same ring for everything.
- The textures are made in code (`Round(n, inner, outer)`).
- What a handle is: `Boats/Handle.cs`, `Grip` (Tiller, Oar, Sheet, Halyard,
  Bucket, Spar, Horn, Anchor) and its `Use` text, which only the debug panel shows.
- The rule (D7, and the user): no words on the screen; "minimal".

## Build

1. **A mark inside the ring for each kind of thing**, drawn from a few
   strokes, white, soft, small (the ring is about 3.6% of the screen's
   height; the mark fits inside it). Made in code as textures, as the ring is:
   - Tiller: a short bar with a dot at one end (a lever).
   - Oar: a bar with a blade.
   - Halyard: an arrow up and down (it raises and lowers).
   - Sheet: an arrow in and out, sideways.
   - Anchor: a small anchor, or a stone on a line.
   - Bucket: a bucket's outline.
   - Horn: a cone.
   - Spar: a plain bar.
   - A boat's side from the water: two hands' marks, or an up arrow over a line.
   - A crew mate in the water: an open hand.
   - A loose part: nothing (the plain ring), and at the frame a plus.
2. **Once it is in hand**, for two seconds and whenever the player stands
   still with it for five: the same mark near the bottom middle of the
   screen with small arrows on the sides the move keys act on (up and down
   for the halyard and the sheet and the anchor, left and right for the
   tiller, up and down for an oar). No letters. It fades out.
3. One function decides the mark from what is looked at or held
   (`static Mark For(Sailor)`), so a test can ask it.
4. A test: each `Grip` has a mark; no two fixed grips share one.

## Done when

- The tests pass.
- A contact sheet in `docs/backlog/pictures/B08/` of the ring on each of the
  eight grips, the boat's side, a crew mate and a loose part, each a crop of
  the middle of the screen at 1280x720 and at 2560x1440. The marks are
  readable at both sizes and are told apart at a glance by someone who has
  not been told what they are (the agent's own honest judgement, said in the
  log; the user's is the one that counts).
- Nothing is drawn when there is nothing to take, as now.
- The tour's lines are unchanged.

## Not in this task

- Words, tooltips, a tutorial. Colour as the only difference between marks.
- Strain signs (mast, beams) and a holed hull: those are their own task.

## Notes

- Keep the textures tiny and made once. `OnGUI` runs several times a frame:
  draw only on `EventType.Repaint`, as `Dot` does.
