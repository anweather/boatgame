using System.Collections.Generic;
using UnityEngine;

// The small stairs of a city in a face of rock (brief 644), hewn out of the rock they climb: a tread is a dished middle, trodden pale and a little lower than its two ends, no two treads of one depth or quite level, the ends of one darker stone for each stair. Posts and a rope go beside it; here and there a post is gone, and the rope lies on the stair where it stood. The great stairs keep the city's dark steps (StreetSteps), so they are told apart from far off.
public static class HewnStairs
{
    public const float NarrowFrom = 1.5f, EndLeast = 0.2f, EndMost = 0.44f, Dished = 0.03f, Uneven = 0.022f, Thick = 0.34f, Under = 0.02f, Hangs = 0.03f, PostsGone = 0.24f, OneSided = 0.45f, PostInside = 0.05f, Lies = 0.05f, RopeSags = 0.12f, RopeThick = 0.04f, RailHigh = 0.95f, PostRound = 0.09f;

    public static bool Is(CityPlan plan, EarthworkLooks looks, CityStreet s) => plan.rock && looks.hewn != null && s.way.halfWidth < NarrowFrom;

    public static int Of(CityStreet s) => Mathf.FloorToInt(Seeded.Unit(644, Mathf.RoundToInt(s.way.points[0].x * 4f), Mathf.RoundToInt(s.way.points[0].z * 4f)) * 1e6f);

    public static void Treads(KitRecipe r, EarthworkLooks looks, float wide, float rise, float[] treads, int stair, int seed)
    {
        string side = looks.hewnSides[stair % looks.hewnSides.Length];
        float up = rise / treads.Length, front = 0f;
        for (int k = 0; k < treads.Length; k++)
        {
            float U(int n) => Seeded.Unit(seed, k, n);
            float top = up * (k + 1) + StreetSteps.Over, back = front + treads[k] + Under, tall = Thick + up * Mathf.Max(0f, treads[k] / StreetSteps.LeastTread - 3f) * 0.5f;
            float left = Mathf.Lerp(EndLeast, EndMost, U(1)), right = wide - Mathf.Lerp(EndLeast, EndMost, U(2));
            r.Fine();
            void Stone(string look, float from, float to, float lower, int n) => r.Add(SolidShape.Box, look, new Vector3((from + to) * 0.5f, top - lower - tall * 0.5f, (front - Hangs * U(n) + back) * 0.5f), new Vector3(to - from, tall, back - front + Hangs * U(n)), Quaternion.Euler(0f, 0f, (U(n + 1) - 0.5f) * 1.6f));
            Stone(side, 0f, left, Uneven * U(3), 10);
            Stone(looks.hewn, left, right, Dished + Uneven * U(4), 20);
            Stone(side, right, wide, Uneven * U(5), 30);
            r.FineTo();
            r.Plain(SolidShape.Box, looks.hewn, new Vector3(wide * 0.5f, top - tall * 0.5f, (front + back) * 0.5f), new Vector3(wide, tall, back - front), Quaternion.identity);
            front += treads[k];
        }
    }

    static bool Gone(Vector2 joint, int side) => Seeded.Unit(645 + side, Mathf.RoundToInt(joint.x * 4f), Mathf.RoundToInt(joint.y * 4f)) < PostsGone;

    static float Leans(Vector2 joint, int side) => Seeded.Unit(647 + side, Mathf.RoundToInt(joint.x * 4f), Mathf.RoundToInt(joint.y * 4f)) - 0.5f;

    public static void Roped(KitRecipe r, EarthworkLooks looks, float wide, float run, float rise, int stair, Vector2 foot, Vector2 head)
    {
        r.Begin(KitPart.Post, looks.post);
        for (int side = 0; side < 2; side++)
        {
            if (stair % 100 < OneSided * 100f && side == stair / 100 % 2) continue;
            var tied = new List<Vector3>();
            foreach (var (joint, z, y) in new[] { (foot, 0.08f, 0f), (head, run - 0.08f, rise) })
            {
                var at = new Vector3(side == 0 ? PostInside : wide - PostInside, y + StreetSteps.Over, z);
                bool gone = Gone(joint, side);
                float tall = RailHigh + 0.24f * Leans(joint, side);
                var top = at + new Vector3(0.16f * Leans(joint, side), tall, 0f);
                if (!gone) KitParts.Beam(r, looks.post, at - Vector3.up * 0.25f, top, PostRound);
                tied.Add(gone ? at + Vector3.up * Lies : top - Vector3.up * 0.08f);
            }
            var hangs = (tied[0] + tied[1]) * 0.5f - Vector3.up * RopeSags;
            hangs.y = Mathf.Max(hangs.y, rise * 0.5f + StreetSteps.Over + Lies);
            KitParts.Beam(r, looks.roped, tied[0], hangs, RopeThick);
            KitParts.Beam(r, looks.roped, hangs, tied[1], RopeThick);
        }
    }
}
