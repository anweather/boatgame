# T17. The core's tests fast again, and safe in both runners

**Size:** S · **Milestone:** process

## Goal

Found by the first batch merge (2026-11-18): `dotnet test core` now takes about 7 minutes, not seconds
(likely B88's every-seed path tests and B109's 60-day storm test), which slows every cloud and core
builder. And a test that prints with `TestContext.WriteLine` passes in `dotnet test` but throws in the
Editor's runner (`tools/tests.cs`), so cloud builders cannot catch it.

## Build

1. Time each core test class; put the slow ones (over 10 s) in a "long" category that `dotnet test core`
   skips by default and a named filter runs (say how in `docs/backlog/README.md`'s "Without Unity").
2. `node tools/lint.mjs` errors on `TestContext.WriteLine(` in a test file (use `TestContext.Out?.WriteLine`).

## Done when

- `dotnet test core` by default under a minute; the long ones run by their filter and pass; the lint
  rule's test.
