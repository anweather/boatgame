using UnityEngine;

// The chart sheet's plain parts (out of ChartSheet, R47): the chart's picture's rows turned for the texture, how light the sheet is by the hour, where the village's lectern stands and which way it faces, whether a sheet is looked at within reach, and how its new drawing eases in; ChartSheet holds the textures, the lecterns and the hand.
public static class ChartSheetPlan
{
    public static byte[] Flipped(byte[] rgb, int width, int height, byte[] flipped)
    {
        if (flipped == null || flipped.Length != rgb.Length) flipped = new byte[rgb.Length];
        int row = width * 3;
        for (int y = 0; y < height; y++) System.Buffer.BlockCopy(rgb, y * row, flipped, (height - 1 - y) * row, row);
        return flipped;
    }

    public static float Daylight(bool skyHere, float hour)
    {
        if (!skyHere) return 1f;
        float day = Mathf.Clamp01(Mathf.InverseLerp(5.5f, 7.5f, hour) * Mathf.InverseLerp(18.5f, 16.5f, hour));
        return Mathf.Lerp(0.18f, 1f, day);
    }

    public static float Eased(float blend, float dt, float easeSeconds) => Mathf.Min(1f, blend + dt / Mathf.Max(0.5f, easeSeconds));

    public static Vector3 VillageLectern(IslandPlan plan, float turn, float outBy, out Vector3 facing)
    {
        var middle = new Vector3(plan.village.x, plan.villageLevel, plan.village.y);
        float toward = Mathf.Atan2(plan.villageWay.x, plan.villageWay.y) * Mathf.Rad2Deg;
        var foot = middle + Quaternion.Euler(0f, toward + turn, 0f) * Vector3.forward * outBy;
        var toFire = middle - foot;
        facing = new Vector3(-toFire.x, 0f, -toFire.z);
        return foot;
    }

    public static bool LookedAt(Vector3 sheet, Vector3 eye, Vector3 forward, float reach, float high)
    {
        var to = sheet - eye;
        float t = Vector3.Dot(to, forward);
        return !(t < 0f || t > reach || (eye + forward * t - sheet).magnitude > high);
    }
}
