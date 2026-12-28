using System.Collections.Generic;
using UnityEngine;

// What grows on one patch of a reef's bed, point by point (Reef.cs): the same in every way the bed is found. Under the
// scripted clock the bed is asked of the physics row by row; in play the patch is grown on a worker, guessing each bed
// not yet known from the island's plan, then the guessed points are cast as one batch on the main thread and the patch
// is grown again until no bed is guessed, so its coral, kinds, sizes and colours come out as if each bed had been cast.
// One wrong guess (a rock on the bed, no ground past the island's edge) moves every point after it, so a bed is guessed
// as far over or under the plan as the nearest one cast beside it, and as none where that found none.
public sealed class ReefGrowing
{
    public delegate bool BedAt(Vector2 xz, float guess, out float height);

    public const float Step = 0.8f;
    public const float NoBed = -1000f;
    static readonly Color[] Corals =
    {
        new(0.95f, 0.47f, 0.22f), new(0.92f, 0.42f, 0.55f), new(0.58f, 0.38f, 0.78f), new(0.92f, 0.76f, 0.28f), new(0.62f, 0.82f, 0.9f), new(0.85f, 0.3f, 0.25f),
    };
    static readonly Color Rock = new(0.4f, 0.35f, 0.29f), ReefRock = new(0.46f, 0.33f, 0.22f);

    public static bool AsInLife = UnderwaterClear.Shown > 0f;

    readonly bool inLife;
    readonly IslandPlan plan;
    readonly Vector2 corner;
    readonly float patch, thick;
    readonly int scatter;
    readonly Dictionary<Vector2, float> beds = new();
    public readonly List<Vector2> guessed = new();

    public ReefGrowing(IslandPlan plan, Vector2 corner, float patch, float thick, int x, int z, bool? asInLife = null)
    {
        inLife = asInLife ?? AsInLife;
        this.plan = plan;
        this.corner = corner;
        this.patch = patch;
        this.thick = thick;
        scatter = plan.seed * 7919 + x * 613 + z * 104729;
    }

    const float Beside = 1.2f;
    readonly Dictionary<(int, int), List<Vector2>> cast = new();
    readonly Dictionary<Vector2, float> plans = new();

    static (int, int) Square(Vector2 xz) => (Mathf.FloorToInt(xz.x / Beside), Mathf.FloorToInt(xz.y / Beside));

    public void Found(Vector2 xz, float height)
    {
        beds[xz] = height;
        var square = Square(xz);
        if (!cast.TryGetValue(square, out var here)) cast[square] = here = new List<Vector2>();
        here.Add(xz);
    }

    float AsBeside(Vector2 xz, float plain)
    {
        var (i, j) = Square(xz);
        float least = Beside * Beside, bed = plain;
        for (int k = 0; k < 9; k++)
        {
            if (!cast.TryGetValue((i + k % 3 - 1, j + k / 3 - 1), out var here)) continue;
            foreach (var at in here)
            {
                float away = (at - xz).sqrMagnitude;
                if (away >= least) continue;
                least = away;
                bed = beds[at] <= NoBed + 1f ? NoBed : plain + beds[at] - plans[at];
            }
        }
        return bed;
    }

    public bool Guess(ReefShape shape)
    {
        guessed.Clear();
        var rows = Rows(shape, Known);
        while (rows.MoveNext()) { }
        return guessed.Count == 0;
    }

    bool Known(Vector2 xz, float guess, out float height)
    {
        if (beds.TryGetValue(xz, out height)) return height > NoBed + 1f;
        guessed.Add(xz);
        plans[xz] = guess;
        height = AsBeside(xz, guess);
        return height > NoBed + 1f;
    }

    public IEnumerator<int> Rows(ReefShape shape, BedAt bedAt)
    {
        shape.Again(scatter);
        for (float dz = 0f; dz < patch; dz += Step)
        {
            yield return shape.verts.Count;
            for (float dx = 0f; dx < patch; dx += Step)
            {
                float chance = shape.Next(), kind = shape.Next(), big = shape.Next(), tint = shape.Next();
                var xz = corner + new Vector2(dx + (shape.Next() - 0.5f) * Step, dz + (shape.Next() - 0.5f) * Step);
                float plain = plan.Shape(xz, out float coral, out float rock, out _, false);
                if (plain > -0.45f || plain < -9f || plan.Taken(xz)) continue;
                float clump = IslandPlan.Noise(xz * 0.045f + new Vector2(plan.seed % 89, 11f)), fine = IslandPlan.Noise(xz * 0.21f + new Vector2(7f, plan.seed % 53));
                bool head = coral <= 0.3f && rock <= 0.5f && clump + fine * 0.6f > 0.22f;
                bool grows = coral > 0.3f || head, stone = !grows && rock > 0.5f;
                bool grass = !grows && !stone && IslandPlan.Noise(xz * 0.06f + new Vector2(plan.seed % 97, 3f)) >= 0.06f;
                float most = grows ? thick * (head ? 0.75f : 0.5f + 0.5f * coral) : stone ? thick * 0.7f : grass ? thick : 0f;
                if (chance > most) continue;
                if (!bedAt(xz, plain, out float bed) || bed > -0.4f) continue;
                var at = new Vector3(xz.x, bed, xz.y);
                float room = Mathf.Min(-bed - 0.25f, 1.7f);

                if (grows)
                {
                    var colour = Coral(tint) * (0.8f + 0.3f * big);
                    float under = head ? 0.45f + 0.55f * big : 0.22f + 0.2f * big;
                    under = Mathf.Min(under, room * 0.6f);
                    if (inLife) shape.Knobbed(at - Vector3.up * (under * 0.3f), under, ReefShape.FootInLife(head), 0.4f);
                    else shape.Boulder(at - Vector3.up * (under * 0.3f), under, head ? Rock : ReefRock, 0.4f);
                    float top = under * 0.4f;
                    float size = Mathf.Min((head ? 0.6f : 0.45f) + 1.2f * big * big, room - top);
                    if (size < 0.15f) continue;
                    One(shape, at + Vector3.up * top, kind, size, colour, room - top);
                    if (head)
                        for (int more = 0; more < 2; more++)
                        {
                            float a = shape.Next() * 6.28f, off = under * (0.45f + 0.3f * shape.Next());
                            var beside = at + new Vector3(Mathf.Cos(a) * off, top * 0.55f, Mathf.Sin(a) * off);
                            One(shape, beside, shape.Next(), size * (0.45f + 0.35f * shape.Next()), Coral(shape.Next()), room - top);
                        }
                }
                else if (stone)
                {
                    if (kind < 0.45f && inLife) shape.Knobbed(at - Vector3.up * 0.1f, Mathf.Min(0.3f + 0.7f * big, room), ReefShape.FootInLife(true), 0.45f);
                    else if (kind < 0.45f) shape.Boulder(at - Vector3.up * 0.1f, Mathf.Min(0.3f + 0.7f * big, room), Rock, 0.45f);
                    else shape.Grass(at, Mathf.Min(0.6f + 0.9f * big, room), inLife ? ReefShape.GreenInLife(true) : new Color(0.3f, 0.42f, 0.16f));
                }
                else shape.Grass(at, Mathf.Min(0.45f + 0.6f * big, room), inLife ? ReefShape.GreenInLife(false) : new Color(0.2f, 0.55f, 0.28f));
            }
        }
    }

    void One(ReefShape shape, Vector3 at, float kind, float size, Color colour, float room)
    {
        if (inLife)
        {
            shape.InLife(at, kind, size, colour, room);
            return;
        }
        if (kind < 0.36f) shape.Branching(at, Mathf.Min(size * 1.3f, room), colour);
        else if (kind < 0.62f) shape.Boulder(at, size * 0.55f, Color.Lerp(colour, new Color(0.5f, 0.52f, 0.28f), 0.6f), 0.25f);
        else if (kind < 0.8f) shape.Table(at, size * 1.2f, Color.Lerp(colour, new Color(0.75f, 0.68f, 0.5f), 0.4f));
        else if (kind < 0.93f) shape.Fan(at, size, Color.Lerp(colour, new Color(0.7f, 0.15f, 0.3f), 0.5f));
        else shape.Grass(at, Mathf.Min(0.5f + 0.5f * size, room), new Color(0.35f, 0.5f, 0.2f));
    }

    Color Coral(float u) => inLife ? ReefShape.CoralInLife(u) : Corals[(int)(u * Corals.Length) % Corals.Length];
}
