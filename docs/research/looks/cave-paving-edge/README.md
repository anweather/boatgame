# The paving of the city in the cave ends stone by stone (#485)

Drawn without Unity by `tools/dark-bench/hollow.mjs`, the game's own shaders. Before above, now below.

- [the-users-eye.jpg](the-users-eye.jpg): the first street, where the saw teeth were seen (-89, 42.2 at nine o'clock).
- [edge.jpg](edge.jpg): the same street at the houses' side, with the gutter and the sills.
- [quay.jpg](quay.jpg): its side to the water.
- [terrace.jpg](terrace.jpg), [market-edge.jpg](market-edge.jpg), [year-stair.jpg](year-stair.jpg): a lane on a terrace, the market's edge, the foot of the year stair.

## Why it was in steps

A corner of the rock said paved or not, and the whole triangle took the word of its first corner: teeth as large as a triangle, some 0.8 m. Now a corner keeps how far inside the paving's edge it lies
(`HollowStone.Edge`, the way's fourth byte), which between corners follows the way's own line: 11 of 427 triangles across the first street's edge are more than 0.1 m off it, where a lane joins. No finer mesh was needed. A flag is laid or not by
where its own middle lies.

## What a dot of paving costs

Instructions truly gone through (`hollow.mjs --count`), at 480x270.

| Where | before | now |
|---|---|---|
| paving near by | 2878 | 1793 |
| paving 16 m off | 2441 | 1765 |
| a picture of the edge itself | 5003 | 2551 |
| the first street, whole | 4057 | 3656 |

The dearest single dot, at the edge, where stone and bare rock are both worked out: 9811 before, 10805 now.
