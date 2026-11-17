# B15. The menu by gamepad, the join code too

**Size:** S · **Milestone:** M1 · **Needs:** B14 (the settings page uses the same rows)

## Goal

A player holding a pad never has to reach for the keyboard: every page of
the menu works with it, including typing a friend's join code.

## Now

- `Play/PauseMenu.cs`: Start opens it; up and down move; the south button
  takes the chosen item. The east button does nothing. **The join code is a
  text field: a pad cannot fill it.** Buttons drawn after the list (Join)
  are not in the list, so a pad cannot reach them.
- Join codes are six characters, letters and digits (Relay's), e.g. `TMDKCH`.
- A stick held up or down moves once (`wasPressedThisFrame`); there is no repeat.

## Build

1. **East (B / circle) goes back** a page, and closes the menu from the main page.
2. **Held up or down repeats** after 0.4 s, every 0.12 s (unscaled time).
3. **Every control is an item**: Join becomes an item in the list on the
   Together page.
4. **The code by pad: done (2026-11-15), as a wheel** (the user: "add a
   radial for the letter selection"): `PauseMenu`'s `Page.Code`. A join
   code has only twenty characters (`CodeLetters`); they stand in a ring, the
   left stick points at one, the south button takes it, the west button
   takes the last one off, and with all six in, the south button with the
   stick at rest joins. The mouse points and clicks; a keyboard types. Its
   test hooks: `CodeAim(index)`, `CodeTake()`, `CodeUndo()`, `Code`. What is
   left here: the "Join" item that opens it is in the list and reachable by
   pad; check it, and that the wheel reads on a 720-high window.
5. **Show which device is in use** only by what is drawn: when the last
   input was a pad, the chosen item has a small ring beside it (the same as
   the hands' aim ring: `HelmHud.Round`), and no mouse cursor; when it was the
   mouse, the cursor.
6. The chosen item stays on screen on a small window (720 high).

## Done when

- By script (the Input System's test fixture, or by setting the menu's
  state through small public methods `Move(int)`, `Take()`, `Back()`,
  `Side(int)` that the input code itself calls): from closed, Start, down to
  "Play together", take, to "Join", take, enter `TMDKCH` on the wheel
  (`CodeAim`, `CodeTake`), take with nothing aimed: `NetSession.JoinOnline` is called with `TMDKCH` (check
  with a stand-in or by its status line "joining TMDKCH").
- East from the Together page shows the main page; east again closes the menu.
- A picture of the Together page with the code half entered, in
  `docs/backlog/pictures/B15/`.
- The mouse and the keyboard work as before (the menu's earlier checks in
  the handoff: save and load by script).

## Not in this task

- An on-screen keyboard for addresses. Rumble. Rebinding.
