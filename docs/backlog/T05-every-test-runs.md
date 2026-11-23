# T05. Every test file runs

**Size:** S · **Group:** process

## Goal

`node tools/tests.mjs` runs the EditMode tests through `tools/tests.cs`,
which names each test class by hand. `StormTests` (added by B50) is not
in that list, so its tests have never been run by the checks (the Mac's
builder found it, 2026-11-17). A new test file should never be left out
again.

## Build

1. `tools/tests.cs` finds every class with a `[Test]` method in the
   Editor's test assembly (`unity/Assets/Boat/Editor/Tests/`) by
   reflection, instead of a hand-kept list.
2. Run them all. A test that fails because of this change's discovery is
   fixed here; a test that fails because the game is wrong is left
   failing, written up, and the task is `Blocked` on it only if the fix is
   larger than a small one (say which).

## Done when

- `node tools/tests.mjs` lists the tests of all 15 files in
  `Editor/Tests/` (a count per class in the log), and ends with "all
  passed".
- A test class added to that folder runs without touching `tests.cs`
  (shown with a throwaway class, not committed).
- `node --test "tools/**/*.test.mjs"` passes; lint clean.
