# The sky, seen in play (2026-12-23)

Faults of the sky met in the PC's round over the new parts, all looks on, at 2560x1440. Pictures: `unity/Builds/pictures/in-play-seen/round2/`
on the PC. None is of the new parts.

1. **Islands fade in haze, the sky behind them does not.** On a hazy morning (`door-3km.png` 15:36 and `jungle-2km.png` 12:00: fog 0.20,
   one sees 1,285 m) an island 2 to 3 km off is a flat white cut-out against sharp grey clouds that are farther away. The clouds
   low over the line should go in the same haze as the island before them.
2. **Cream clouds with dark holes far from the sun.** `made-bow.png`, 17:00: clouds some 50 degrees off the sun are lit cream as if
   the sun were behind them, with round dark brown holes; the same in `door-evening.png` over the arch.
3. **White patches with hard edges** in the high cloud at `made-at-140m.png`, 10:00: small flat white pieces, all of a size, like
   torn paper. Also over the jungle's beach at noon.
4. **A straight upright edge** in a lit cloud, `door-evening.png`, a little right of the arch: one side of a line lit, the other not.
5. **With nothing switched on, the cloud on home's peak is a fan of glass discs**: some fifteen smooth, see-through plates over one
   another, each edge drawn, the first thing seen from the waking island by day. It is the old cap (`FarCap`, solid heaps); the soft
   one that belongs to the heaps of the sky is there already and comes only with `-cloud-fluff` (`PeakCap.shader`). For friends who
   play with nothing on it is the oddest thing in the sky: the soft cap could be the default by itself.

**Mended here, and worth knowing:** the clouds' shade on the sea and the land did not compile any more since the slow sunset came in:
two loops with a count the compiler knew, one inside the other's place, twice inlined, which it unrolled without end (ten minutes a
try, at every start of the Editor and in every build, then no shade at all). `CloudPass.shader`, pass `Shadow`, is one loop
now whose end is known only as it runs (`d766927b5`): 1.9 s. No long loop with a count the compiler knows, and none twice.
