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
4. **The code by pad:** a row of six slots under "Join code". With the row
   chosen, left and right move between slots, up and down step the slot
   through `A..Z 0..9` (held: repeats), the south button on the last slot or
   the Join item joins. Typing on a keyboard still fills it (and an address
   with dots is still accepted when typed: the slots are only for codes).
   The west button clears a slot.
5. **Show which device is in use** only by what is drawn: when the last
   input was a pad, the chosen item has a small ring beside it (the same ring
   as the hands': `HelmHud.Round`), and no mouse cursor; when it was the
   mouse, the cursor.
6. The chosen item stays on screen on a small window (720 high).

## Done when

- By script (the Input System's test fixture, or by setting the menu's
  state through small public methods `Move(int)`, `Take()`, `Back()`,
  `Side(int)` that the input code itself calls): from closed, Start, down to
  "Play together", take, to the code row, enter `TMDKCH` with ups, downs and
  rights, take Join: `NetSession.JoinOnline` is called with `TMDKCH` (check
  with a stand-in or by its status line "joining TMDKCH").
- East from the Together page shows the main page; east again closes the menu.
- A picture of the Together page with the code half entered, in
  `docs/backlog/pictures/B15/`.
- The mouse and the keyboard work as before (the menu's earlier checks in
  the handoff: save and load by script).

## Not in this task

- An on-screen keyboard for addresses. Rumble. Rebinding.
