# The paving of the city in the cave: its end, and its stones sunk in the ground (#485)

Drawn without Unity by `tools/dark-bench/hollow.mjs`, the game's own shaders. Before above, now below; all with both halves in.

- [the-users-eye.jpg](the-users-eye.jpg): the first street, where the saw teeth were seen (-89, 42.2 at nine o'clock).
- [standing.jpg](standing.jpg), [crouch.jpg](crouch.jpg): the stones from standing height (1.6 m) and from a crouch.
- [walking-down-the-street.mp4](walking-down-the-street.mp4): six seconds down the street.
- [edge.jpg](edge.jpg): the houses' side, with the gutter and the sills. [quay.jpg](quay.jpg): the side to the water.
- [terrace.jpg](terrace.jpg), [market-edge.jpg](market-edge.jpg), [year-stair.jpg](year-stair.jpg): a lane on a terrace, the market's edge, the foot of the year stair.

## Why it was in steps

A corner of the rock said paved or not, and the whole triangle took the word of its first corner: teeth as large as a triangle, some 0.8 m. Now a corner keeps how far inside the paving's edge it lies
(`HollowStone.Edge`, the way's fourth byte), which between corners follows the way's own line: 11 of 427 triangles across the first street's edge are more than 0.1 m off it, where a lane joins. No finer mesh was needed.
A flag is laid or not by where its own middle lies.

## What a dot of paving costs

Instructions truly gone through (`hollow.mjs --count`, `--shallow` for A alone), at 480x270. No time on a card was measured: there is none here.

| Where | before | the edge alone | A: better shading | A and B: joints with depth |
|---|---|---|---|---|
| paving near by | 2878 | 1793 | 2233 | 2617 |
| paving 16 m off | 2441 | 1765 | 1944 | 1959 |
| a picture of the edge itself | 5003 | 2551 | 2946 | 3436 |
| the first street, whole | 4057 | 3656 | 3719 | 3845 |

- The dearest single dot, at the edge, where stone and bare rock are both worked out: 9811 before, some 12,080 now. There are few of them.
- What pays for it: a flag is asked for once a dot, not three times, and its bend is two sines, not two noises.
- B is `_ROCK_PAVED_DEEP`, asked for by `Hollow rock.mat`. Take the word out of the material and A stands alone.
- The relief fades into its mean with no line: near paving is as light as the far mean to within 4% at 2, 5, 9 and 14 m.
- C, the loose stones: 23 thousand triangles over three streets, laid with the town's small things, so drawn near by only and never stood on.
- Out of doors the cliffs' shader is the same to the byte.
