# T26. A relaunched Editor does not hang on "Recovering Scene Backups"

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by the Mac in B195 and B190**

## Goal

Twice on the Mac a relaunched Editor hung on "Recovering Scene Backups" until the stale backup (Temp/__Backupscenes)
was moved by hand. An unattended builder stalls there. The tools that start the Editor clear a stale scene backup
first (the scenes are built by script, so a backup holds nothing to keep).

## Done when

- The hang made on purpose (a stale backup left) and the tool starting the Editor through it, on the Mac and the PC.
- The tools' tests.
