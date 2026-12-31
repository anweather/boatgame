// A small open boat for the plank walk's page (brief 700): planked sides, a keel, three thwarts and a pair of oars, five metres long, its bow toward +z.
using UnityEngine;

public static class RowingBoat
{
    public static PlankPieces Made()
    {
        var p = new PlankPieces { stuff = PlankStuff.Wood, own = 0.4f };
        const int along = 14, up = 5;
        const float half = 2.5f;
        Vector3 At(int i, int j, float side, float inward)
        {
            float t = (float)i / along, z = Mathf.Lerp(-half, half, t), full = Mathf.Pow(Mathf.Max(0f, 1f - Mathf.Pow(Mathf.Abs(t - 0.42f) / 0.58f, 2.4f)), 0.75f), v = (float)j / up;
            float sheer = 0.42f + 0.34f * Mathf.Pow(Mathf.Max(0f, t - 0.4f) / 0.6f, 2f) + 0.12f * Mathf.Pow(Mathf.Max(0f, 0.4f - t) / 0.4f, 2f), keel = -0.22f + 0.4f * Mathf.Pow(Mathf.Max(0f, t - 0.78f) / 0.22f, 2f);
            return new Vector3(side * (0.03f + 0.78f * full * Mathf.Pow(v, 0.55f) - inward), Mathf.Lerp(keel, sheer, v * v * 0.6f + v * 0.4f) + inward, z);
        }
        foreach (float side in new[] { -1f, 1f })
            foreach (float inward in new[] { 0f, 0.03f })
                for (int j = 0; j < up; j++)
                    for (int i = 0; i < along; i++)
                    {
                        p.paint = j == up - 1 && inward == 0f ? new Color(0.18f, 0.3f, 0.33f) : new Color(0.42f, 0.33f, 0.23f) * (0.85f + 0.08f * (j % 2));
                        p.Face(At(i, j, side, inward), At(i + 1, j, side, inward), At(i + 1, j + 1, side, inward), At(i, j + 1, side, inward), new Vector3(inward == 0f ? side : -side, inward == 0f ? -0.3f : 0.4f, 0f), 0.36f, 0.14f, PlankSinks.Still, PlankSinks.Still);
                    }
        p.paint = new Color(0.45f, 0.36f, 0.25f);
        foreach (float z in new[] { -1.5f, -0.2f, 1.05f }) p.Board(new Vector3(-0.72f, 0.2f, z), new Vector3(0.72f, 0.2f, z), Vector3.forward, new Vector2(-0.12f, 0.12f), new Vector2(-0.12f, 0.12f), 0.035f, 2, 0.4f, 3, PlankSinks.Still, PlankSinks.Still);
        foreach (float side in new[] { -1f, 1f })
        {
            p.Log(new Vector3(side * 0.42f, 0.29f, -1.9f), new Vector3(side * 0.3f, 0.31f, 1f), 0.045f, 0.04f, 6, 2, 0.03f, 4, PlankSinks.Still, PlankSinks.Still);
            p.Board(new Vector3(side * 0.3f, 0.31f, 1f), new Vector3(side * 0.27f, 0.31f, 1.75f), Vector3.right, new Vector2(-0.05f, 0.05f), new Vector2(-0.08f, 0.08f), 0.02f, 2, 0.2f, 5, PlankSinks.Still, PlankSinks.Still);
        }
        return p;
    }
}
