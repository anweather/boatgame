using System.Collections.Generic;
using UnityEngine;

// The rock of the castle town's island as the island is raised, streamed and stood on (#1824): the ocean cliff (CastleRock) broken by the game's own rule on the land as it was before anybody came, for the moats' and the terraces' steep sides are the town's own walls and no cliffs.
public sealed class CastleShore : IBrokenRock, ILooksAgain
{
    readonly IslandCliffs cliffs;
    readonly float[] heights;
    readonly int n;
    readonly float step, half;

    public CastleShore(CastlePlan plan, float[] heights, int n, float step, float half)
    {
        (this.heights, this.n, this.step, this.half) = ((float[])heights.Clone(), n, step, half);
        cliffs = new IslandCliffs(CastleRock.Broken(plan, Natural(plan), n, step, half));
    }

    float[] Natural(CastlePlan plan)
    {
        var made = (float[])heights.Clone();
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                var p = new Vector2(i * step - half, j * step - half);
                float inland = plan.land.Inland(p);
                if (inland < Brow || !CastleGround.Near(p)) continue;
                float off = plan.InHold(p) ? 0f : plan.holdWall.Off(p), gentle = Mathf.Lerp(plan.recipe.castle.ground, plan.land.High(p), off / WardOver);
                made[j * n + i] = Mathf.Lerp(made[j * n + i], gentle, (inland - Brow) / JoinedOver);
            }
        });
        return made;
    }

    public const float Brow = 16f, JoinedOver = 14f, WardOver = 60f;

    public void LookAgain() => cliffs.LookAgain();

    public System.Action Aside() => cliffs.Aside();

    public RockChunks Chunks => cliffs.Chunks;
    public CliffPiece Piece(CliffKey key, out CliffSolid solid) => cliffs.Piece(key, out solid);
    public IReadOnlyList<(CliffKey key, CliffSolid solid)> Standing() => cliffs.Standing();
    public LooseStones Stones => cliffs.Stones;
    public IReadOnlyList<FreshScar> Scars => cliffs.Scars;
    public bool Hole(int i, int j) => cliffs.Hole(i, j);
    public bool InHole(float x, float z) => cliffs.InHole(x, z);
    public bool Changed(float x, float z) => cliffs.Changed(x, z);
    public float Drawn(float x, float z) => cliffs.InHole(x, z) ? cliffs.Drawn(x, z) : Ground(x, z);
    public float TopAt(float x, float z, float from = float.MaxValue) => cliffs.InHole(x, z) ? cliffs.TopAt(x, z, from) : Mathf.Min(from, Ground(x, z));
    public float StandsAt(float x, float z) => cliffs.InHole(x, z) ? cliffs.StandsAt(x, z) : Ground(x, z);
    public bool Seated(ref Vector3 at) => cliffs.Seated(ref at);

    float Ground(float x, float z)
    {
        float u = Mathf.Clamp((x + half) / step, 0f, n - 1.001f), v = Mathf.Clamp((z + half) / step, 0f, n - 1.001f);
        int i = (int)u, j = (int)v, k = j * n + i;
        return IslandPlan.Between(heights[k], heights[k + 1], heights[k + n], heights[k + n + 1], u - i, v - j);
    }
}
