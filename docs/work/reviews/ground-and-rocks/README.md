# The ground that holds in time, and the same rocks for everybody, together

2027-01-02, `batch/ground-and-rocks`: [when the ground holds](../ground-holds/README.md) with [rocks by threads](../rocks-by-threads/README.md) (728, c17e3e0a1) joined to it.

## Where the two meet

Both set the rock's memory of its fallen stones aside: the early solids, so that the look afterwards finds it as if nobody had asked (`Aside`); the look, so that stones are laid
anew beside those it has just wedged (`AmongItsStones`). They never run at the same time: every early solid is made and the memory given back before the look begins
(`CliffsLater.All`), and nothing of the rock is asked for while it runs. A test holds that order now (`CliffsLaterTests.TheLookBeginsOnlyWhenEveryFirstSolidIsMadeAndTheMemoryGivenBack`).

Each island was made twice, with early solids and without, and the finished rock compared block by block, to the bit (`island-sums first`):

| | blocks | end otherwise | early solids |
|---|--:|--:|--:|
| home | 533 | 0 | 0.6 s |
| the cliff city, world 1 | 596 | 0 | 0.9 s |
| the cone city, world 4 | 616 | 0 | 1.0 s |
| 3/534970256, jungle | 662 | 0 | 0.7 s |
| 4/539426816, cone | 206 | 0 | 0.2 s |
