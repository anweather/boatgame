using UnityEngine;

// The crew's chafed sheets as plain sums (out of ChafedSheets, R47): how long a step is, a frayed sheet's loose strands where it rubs (one springing out and back while its moment waits), a parted sheet's end whipping from the sail's corner, and the CHAFE line of a renewal; ChafedSheets keeps the line renderers and the hand.
public static class ChafedSheetsShown
{
    public const float Reach = 1.2f, LooksWithin = 12f, RubsAt = 0.35f, StrandLong = 0.09f, StrandWide = 0.008f, SpringsHz = 1.5f, PartedEnd = 1.1f, FlogHz = 2.5f, FlogSwing = 0.35f, ToldAgainEvery = 5f, StepsAtMost = 1f;
    public const int StrandPoints = 7;

    public static float Step(double now, double steppedAt) => double.IsNaN(steppedAt) || now < steppedAt ? 0f : Mathf.Min(StepsAtMost, (float)(now - steppedAt));

    public static bool ToldAgain(double now, double toldAt) => now - toldAt >= ToldAgainEvery || now < toldAt;

    public static void Strands(Vector3 from, Vector3 to, Vector3 boatUp, Vector3 boatRight, bool straining, float t, Vector3[] into)
    {
        var at = Vector3.Lerp(from, to, RubsAt);
        var along = (to - from).sqrMagnitude > 1e-6f ? (to - from).normalized : boatUp;
        var side = Vector3.Cross(along, boatUp);
        if (side.sqrMagnitude < 1e-6f) side = boatRight;
        side.Normalize();
        var up = Vector3.Cross(side, along).normalized;
        float sprung = straining ? StrandLong * (2f + 2f * Mathf.Sin(t * SpringsHz * 2f * Mathf.PI)) : StrandLong;
        into[0] = at;
        into[1] = at + (side + 0.4f * along) * StrandLong;
        into[2] = at;
        into[3] = at + (up - 0.3f * along) * StrandLong;
        into[4] = at;
        into[5] = at + (-side + up * 0.5f) * sprung;
        into[6] = at;
    }

    public static Vector3 Flogged(Vector3 clew, Vector3 away, Vector3 boatRight, int k, int n, float t)
    {
        float along = 1f - k / (float)(n - 1);
        float swing = FlogSwing * along * Mathf.Sin(t * FlogHz * 2f * Mathf.PI + along * 2.5f);
        return clew + away * along + boatRight * swing;
    }

    public static string Renewed(string boat, int renewed) => $"CHAFE {boat}: {renewed} worn sheet{(renewed == 1 ? "" : "s")} renewed at the village";
}
