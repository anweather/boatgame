using UnityEngine;

// The sea's small detail drifting with the wind as plain sums (Sea hands them to its shader): five layers of the detail texture, each its own size, turn, pace and slant across the wind, carried along by the clock's step; the wind's streaks' two nearest of sixteen ways and how far they have run; the water's murk, cloudier in a high sea.
public sealed class SeaDrift
{
    static readonly float[] LayerSize = { 9f, 9f, 3.7f, 3.7f, 1.3f }, LayerTurn = { 0f, 36f, 31f, 110f, 67f },
        LayerSpeed = { 1f, 0.7f, 1.25f, 0.85f, 1.6f }, LayerAcross = { 0.1f, -0.12f, -0.09f, 0.11f, 0.05f };

    public readonly Vector2[] drifted = new Vector2[5];
    double driftedAt = double.NaN;
    float streaked;

    public static Vector2 Toward(Vector2 windToward) => windToward.sqrMagnitude > 1e-6f ? windToward.normalized : Vector2.right;

    public const float WeatherFollows = 1f;

    public static float Followed(float seconds) => 1f - Mathf.Exp(-seconds / WeatherFollows);

    public static SeaWeather Follows(SeaWeather shown, SeaWeather felt, float seconds)
    {
        float k = Followed(seconds);
        var next = felt;
        next.windStrength = Mathf.Lerp(shown.windStrength, felt.windStrength, k);
        next.gusts = Mathf.Lerp(shown.gusts, felt.gusts, k);
        next.windToward = Vector2.Lerp(shown.windToward, felt.windToward, k);
        return next;
    }

    public static float Run(float speed) => 0.25f + 0.05f * speed;

    public float Drift(Vector2 toward, float run, double now)
    {
        float dt = double.IsNaN(driftedAt) ? 0f : Mathf.Clamp((float)(now - driftedAt), 0f, 0.25f);
        driftedAt = now;
        for (int i = 0; i < drifted.Length; i++)
        {
            var move = (toward * (run * LayerSpeed[i]) + new Vector2(-toward.y, toward.x) * LayerAcross[i]) * dt;
            float a = LayerTurn[i] * Mathf.Deg2Rad, c = Mathf.Cos(a), sn = Mathf.Sin(a);
            var d = drifted[i] - new Vector2(move.x * c - move.y * sn, move.x * sn + move.y * c) / LayerSize[i];
            drifted[i] = new Vector2(Mathf.Repeat(d.x, 1f), Mathf.Repeat(d.y, 1f));
        }
        return dt;
    }

    public Vector4 A => new Vector4(drifted[0].x, drifted[0].y, drifted[1].x, drifted[1].y);
    public Vector4 B => new Vector4(drifted[2].x, drifted[2].y, drifted[3].x, drifted[3].y);
    public Vector4 C => new Vector4(drifted[4].x, drifted[4].y, 0f, 0f);

    public void Streaks(Vector2 toward, float run, float dt, out Vector4 a, out Vector4 b)
    {
        float windAngle = Mathf.Atan2(toward.y, toward.x) / (Mathf.PI * 2f) * 16f;
        float slot = Mathf.Floor(windAngle), share = windAngle - slot;
        streaked = Mathf.Repeat(streaked + run * 4f * dt, 46f);
        a = Streak(slot, share, 0);
        b = Streak(slot, share, 1);
    }

    Vector4 Streak(float slot, float share, int i)
    {
        float a = (slot + i) / 16f * Mathf.PI * 2f;
        return new Vector4(Mathf.Cos(a), Mathf.Sin(a), i == 0 ? 1f - share : share, streaked);
    }

    public static float Murk(float murk, float significantHeight) => murk * (1f + 1.2f * Mathf.Clamp01((significantHeight - 1f) / 2.5f));
}
