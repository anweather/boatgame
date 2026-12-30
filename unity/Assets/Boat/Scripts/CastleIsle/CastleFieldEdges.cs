using UnityEngine;

// What grows and lies on the rice terraces' walls (#1823): grass along each rim, grass and fern hanging out of the joints and over the edge, a loose field stone on the lip or at the foot; and the rice, planted in rows, a patch at a time. Each is one of the island's plants, so it is drawn many at once and only near by. CastleIsleWoods asks this once the fields are laid.
public static class CastleFieldEdges
{
    static float U(int k, int salt) => Seeded.Unit(CastleIsleRock.Seed, k, salt);

    public static void Dress(CastleIsleFields fields, System.Action<CastleIsleTree, Vector3, float, float, int> put)
    {
        for (int k = 0; k < fields.lips.Count; k++)
        {
            var (a, b, down, stone) = fields.lips[k];
            Vector3 d = new(down.x, 0f, down.y);
            float turn = Mathf.Atan2(-down.x, down.y), long_ = (b - a).magnitude;
            int many = Mathf.CeilToInt(long_ / 0.62f);
            for (int i = 0; i < many; i++)
            {
                int n = k * 8 + i;
                var p = Vector3.Lerp(a, b, (i + U(n, 301)) / many);
                if (U(n, 302) < 0.62f) put(CastleIsleTree.Tuft, p - d * (0.08f + 0.2f * U(n, 303)) - Vector3.up * 0.03f, 6.283f * U(n, 304), 0.5f + 0.7f * U(n, 305), n % 2);
                if (U(n, 306) < (stone ? 0.42f : 0.7f)) put(CastleIsleTree.Hanging, p + d * 0.03f - Vector3.up * (U(n, 307) < 0.5f ? 0f : 0.5f * U(n, 308)), turn, 0.55f + 0.6f * U(n, 309), 0);
                if (stone && U(n, 310) < 0.20f) put(CastleIsleTree.Stone, U(n, 311) < 0.55f ? p + d * 0.02f - Vector3.up * 0.05f : p + d * 0.36f - Vector3.up * (CastleIsleFields.Step + 0.06f), 6.283f * U(n, 312), 0.18f + 0.3f * U(n, 313) * U(n, 314), n % 3);
            }
        }
        for (int k = 0; k < fields.planted.Count; k++) put(CastleIsleTree.Rice, fields.planted[k].at, fields.planted[k].turn, 1f, k % 2);
    }
}
