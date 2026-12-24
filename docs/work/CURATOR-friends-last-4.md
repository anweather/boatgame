# From the curator, 10:17 (UTC-7), for the one who joins: the clouds' X8000 on Windows. Take this file out when it is read

The PC's builder has the same error in three passes (Sky Frag; Cloud Pass Line and Trace: component 3 of a temp not initialized) and tries these now, all at once:
1. **StormBody.hlsl line 20: static AfarStorm StormHeld;** has no first value and is filled only in [branch] if (StormHeldIs != k). It came with 0b4e4d1e2; the storm's own newest text (db7d32e08) has thrown it out for this very compiler. Mend: = (AfarStorm)0, or take db7d32e08's way of asking the storm (its message says how it stands on top of the sky's branch).
2. HeapsDensity.hlsl, HeapsOfMap: float2 warp, wander; gets = 0.0 for both.
3. StormBodyAt: float under; = 0.0.
If you have it through under Wine first, push it as one commit and say in its first line PROVED ON THE OLDER COMPILER. If the PC pushes first, look at its commit under Wine for the forms the PC did not reach. No other change to the sky's text, please: the Mac compiles it once more.
