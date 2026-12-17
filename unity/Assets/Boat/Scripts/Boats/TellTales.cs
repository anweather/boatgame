// Tell-tales (E1175, #1175): three pairs of short yarns near a sail's luff, one of each pair on either face, read by eye and never worked (D7); both stream aft along the cloth while the sail's angle of attack is in its good band, the windward one lifts and turns over as it falls toward the luff's shiver, the lee one as it climbs toward the stall, and all hang in a calm; drawn on the cloth's shape from SailShape, shown only with -tell-tales.
using UnityEngine;

public static class TellTales
{
    public enum Reading { Slack, Streaming, WindwardLifts, LeeLifts }

    public const float WindwardFrom = 12f, WindwardWhole = 4f, LeeFrom = 28f, LeeWhole = 36f;
    public const float SlackWind = 1f, StreamWind = 3f;
    public const float Length = 0.3f, OffCloth = 0.012f, TurnsOver = 160f, Twirl = 25f, Shake = 4f;
    public const int Segments = 3, Points = Segments + 1, InFromLuff = 3;
    public static readonly int[] Rows = { 5, 9, 13 };
    public const int Yarns = 6;

    public static float WindwardLift(float alpha) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(WindwardFrom, WindwardWhole, alpha));

    public static float LeeLift(float alpha) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(LeeFrom, LeeWhole, alpha));

    public static float Flow(float apparentWind) => Mathf.Clamp01(Mathf.InverseLerp(SlackWind, StreamWind, apparentWind));

    public static Reading Read(float alpha, float set, float apparentWind)
    {
        if (set < 0.01f || apparentWind < SlackWind) return Reading.Slack;
        if (WindwardLift(alpha) >= 0.5f) return Reading.WindwardLifts;
        if (LeeLift(alpha) >= 0.5f) return Reading.LeeLifts;
        return Reading.Streaming;
    }

    public static Reading Read(Sail sail) => Read(sail.AngleOfAttack, sail.set, sail.ApparentWind.magnitude);

    static Vector3 At(Vector3[] cloth, int i, int j) => cloth[j * (SailShape.Across + 1) + i];

    public static Vector3 Normal(Vector3[] cloth, int column, int row, int toward, float face)
    {
        int above = row < SailShape.Up ? row + 1 : row - 1;
        int next = Mathf.Clamp(column + toward, 0, SailShape.Across);
        if (next == column) next = column - toward;
        var along = (At(cloth, next, row) - At(cloth, column, row)) * (next - column == toward ? 1f : -1f);
        var up = (At(cloth, column, above) - At(cloth, column, row)) * (above > row ? 1f : -1f);
        var normal = Vector3.Cross(along, up);
        normal = normal.sqrMagnitude > 1e-10f ? normal.normalized : Vector3.right;
        return normal.x * face < 0f ? -normal : normal;
    }

    static Vector3 Along(Vector3[] cloth, int column, int row, int toward)
    {
        int next = Mathf.Clamp(column + toward, 0, SailShape.Across);
        if (next == column) next = column - toward;
        var along = (At(cloth, next, row) - At(cloth, column, row)) * (next - column == toward ? 1f : -1f);
        return along.sqrMagnitude > 1e-10f ? along.normalized : Vector3.back;
    }

    public static int LuffColumn(bool luffAtStart) => luffAtStart ? InFromLuff : SailShape.Across - InFromLuff;

    public static void Yarn(Vector3[] cloth, Vector3[] yarn, int row, bool luffAtStart, float face, float lift, float flow, float time)
    {
        int toward = luffAtStart ? 1 : -1;
        int luff = LuffColumn(luffAtStart);
        float seed = row * 2.3f + (face > 0f ? 0f : 1.1f);
        float segment = Length / Segments;
        float columnWide = Mathf.Max(Vector3.Distance(At(cloth, luff, row), At(cloth, luff + toward, row)), 1e-4f);
        yarn[0] = At(cloth, luff, row) + Normal(cloth, luff, row, toward, face) * OffCloth;
        for (int k = 1; k <= Segments; k++)
        {
            int column = Mathf.Clamp(luff + toward * Mathf.FloorToInt((k - 0.5f) * segment / columnWide), 0, SailShape.Across);
            var along = Along(cloth, column, row, toward);
            var normal = Normal(cloth, column, row, toward, face);
            float share = k / (float)Segments;
            float turned = lift * share * TurnsOver + lift * Twirl * Mathf.Sin(time * 9f + k * 1.7f + seed) + (1f - lift) * Shake * Mathf.Sin(time * 23f + k * 2.9f + seed);
            float rad = Mathf.Max(turned, 0f) * Mathf.Deg2Rad;
            var dir = along * Mathf.Cos(rad) + normal * Mathf.Sin(rad);
            dir = Vector3.Lerp(Vector3.down, dir, flow);
            dir = dir.sqrMagnitude > 1e-10f ? dir.normalized : Vector3.down;
            yarn[k] = yarn[k - 1] + dir * segment;
        }
    }

    public static void All(Vector3[] cloth, Vector3[] yarns, bool luffAtStart, float leeSide, float windwardLift, float leeLift, float flow, float time)
    {
        var one = new Vector3[Points];
        for (int r = 0; r < Rows.Length; r++)
            for (int f = 0; f < 2; f++)
            {
                bool lee = f == 1;
                Yarn(cloth, one, Rows[r], luffAtStart, lee ? leeSide : -leeSide, lee ? leeLift : windwardLift, flow, time);
                System.Array.Copy(one, 0, yarns, (r * 2 + f) * Points, Points);
            }
    }
}
