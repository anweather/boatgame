using UnityEngine;

// A long cloth hung by its upper edge from a pole, high over nothing (D67: the blue one on the mountain's Lip): with no air it hangs in folds; a wind leans it out as a weight on a line leans, runs waves down it and beats its hem, and one that blows against the rock presses it to the struts. Each strong gale it hung through has torn its hem a little more. The cloth keeps its length whatever the wind does. Plain sums; whoever draws it lays the corners into a mesh.
public static class ClothHung
{
    public const int Across = 8, Down = 30, Rows = Down + 1, Columns = Across + 1, MostTears = 3;
    public const float LeansBy = 0.021f, MostLean = 74f, Folds = 0.16f, StillBelow = 1.2f, FlapsFrom = 3f, TearsFrom = 17f;

    public static float Lean(float speed) => Mathf.Min(MostLean, Mathf.Atan(LeansBy * speed * speed) * Mathf.Rad2Deg);

    static float Calm(float speed) => 1f - Mathf.SmoothStep(0f, 1f, speed / FlapsFrom);

    public static float Hem(int column, int tears)
    {
        float torn = 0f;
        for (int k = 0; k < tears && k < MostTears; k++) torn = Mathf.Max(torn, (0.05f + 0.045f * k) * Mathf.Max(0f, 1f - Mathf.Abs(column - (1.5f + 2.7f * k)) * 0.8f));
        return 1f - torn - 0.012f * tears * (column % 2);
    }

    public static void Lay(Vector3[] into, float wide, float long_, Vector2 wind, float gusts, float seconds, int tears)
    {
        float speed = wind.magnitude, gust = 1f + gusts * 0.5f * (Mathf.Sin(seconds * 0.9f) * 0.6f + Mathf.Sin(seconds * 2.3f + 1f) * 0.4f), lean = Lean(speed * gust) * Mathf.Deg2Rad, calm = Calm(speed);
        var way = speed > 0.01f ? wind / speed : new Vector2(0f, 1f);
        if (way.y < 0f) (way, lean) = (new Vector2(way.x, way.y * 0.15f), lean * Mathf.Lerp(1f, 0.45f, -way.y));
        float beats = Mathf.Min(1f, speed / 14f), runs = 1.6f + speed * 0.55f;
        for (int i = 0; i <= Across; i++)
        {
            float u = (float)i / Across - 0.5f, hem = Hem(i, tears), step = long_ * hem / Down;
            var p = new Vector3(u * wide, 0f, 0f);
            into[i] = p;
            for (int j = 1; j <= Down; j++)
            {
                float v = (j - 0.5f) / Down, wave = beats * (0.1f + 0.5f * v) * Mathf.Sin(v * 11f - seconds * runs + u * 1.7f) + beats * beats * v * v * 0.5f * Mathf.Sin(v * 27f - seconds * runs * 2.3f + u * 5f);
                float fold = calm * Folds * Mathf.Min(1f, v * 3f) * Mathf.Sin(u * 15f + 1.2f * Mathf.Sin(v * 2f)) * (0.9f + 0.1f * Mathf.Sin(seconds * 0.35f + v * 3f));
                float a = lean * (0.8f + 0.2f * v) + wave;
                p += new Vector3(way.x * Mathf.Sin(a), -Mathf.Cos(a), way.y * Mathf.Sin(a)) * step;
                into[j * Columns + i] = p + new Vector3(-u * wide * 0.22f * calm * v, 0f, fold);
            }
        }
    }

    public static int[] Faces()
    {
        var t = new int[Across * Down * 12];
        int n = 0, back = Rows * Columns;
        for (int j = 0; j < Down; j++)
            for (int i = 0; i < Across; i++)
            {
                int a = j * Columns + i, b = a + 1, c = a + Columns, d = c + 1;
                foreach (int k in new[] { a, b, c, b, d, c, back + a, back + c, back + b, back + b, back + c, back + d }) t[n++] = k;
            }
        return t;
    }
}
