using UnityEngine;

// The treads of a great stair in a face of rock (707): a dark edge of the city's hard stone either side, all between worn pale and a little lower where everybody walks; the worn part wanders from side to side as it climbs, and every few metres up a tread is long enough to rest on. Under each worn edge runs a dark line, so from below the steps are told apart.
public static class HillTreads
{
    public const float LandingEvery = 3.4f, Dished = 0.025f, Uneven = 0.018f, Thick = 0.34f, Under = 0.02f, WornLeast = 0.74f, WornMost = 0.86f, WandersBy = 0.04f, EdgeLeast = 0.2f, LipHigh = 0.05f, LineHigh = 0.06f, LineProud = 0.006f;

    public static void Lay(KitRecipe r, HillLooks looks, float wide, float rise, float[] treads, int seed, Vector2 foot)
    {
        float up = rise / treads.Length, front = 0f, wanders = Mathf.Sin(foot.x * 0.13f + foot.y * 0.09f) * WandersBy * wide;
        for (int k = 0; k < treads.Length; k++)
        {
            float U(int n) => Seeded.Unit(seed, k, 7100 + n);
            float top = up * (k + 1) + StreetSteps.Over, back = front + treads[k] + Under, tall = Thick + up * Mathf.Max(0f, treads[k] / StreetSteps.LeastTread - 3f) * 0.5f, half = wide * Mathf.Lerp(WornLeast, WornMost, U(1)) * 0.5f, mid = wide * 0.5f + wanders + 0.12f * (U(2) - 0.5f);
            float left = Mathf.Max(EdgeLeast, mid - half), right = Mathf.Min(wide - EdgeLeast, mid + half);
            void Stone(string look, float from, float to, float lower) => r.Add(SolidShape.Box, look, new Vector3((from + to) * 0.5f, top - lower - tall * 0.5f, (front + back) * 0.5f), new Vector3(to - from, tall, back - front), Quaternion.identity);
            r.Fine();
            Stone(looks.tread, 0f, left, Uneven * U(3));
            Stone(looks.worn, left, right, Dished + Uneven * U(4));
            Stone(looks.tread, right, wide, Uneven * U(6));
            Vector3 lineAt = new((left + right) * 0.5f, top - LipHigh - Dished - LineHigh * 0.5f, front - LineProud + 0.02f), line = new(right - left, LineHigh, 0.04f);
            r.Add(SolidShape.Box, looks.tread, lineAt, line, Quaternion.identity);
            r.FineTo();
            r.Plain(SolidShape.Box, looks.tread, lineAt, line, Quaternion.identity);
            r.Plain(SolidShape.Box, looks.worn, new Vector3(wide * 0.5f, top - tall * 0.5f, (front + back) * 0.5f), new Vector3(wide, tall, back - front), Quaternion.identity);
            front += treads[k];
        }
    }
}
