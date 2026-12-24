using UnityEngine;
using static RaftMade;

// What the sea has grown on the raft's logs since she went afloat (RaftMade, RaftSea): strands of weed and beds of barnacles, under her waterline.
public static class RaftMadeGrowth
{
    public static void Lay(RaftSkins s, RaftDressed d)
    {
        var r = TheRaft;
        float weed = RaftSea.Weed(d.daysAfloat), crust = RaftSea.Barnacles(d.daysAfloat);
        int strands = weed <= 0.01f ? 0 : 34, within = weed <= 0.01f ? 0 : 18;
        for (int i = 0; i < r.logs; i++)
        {
            bool outer = i == 0 || i == r.logs - 1;
            float half = r.LogThick(i) * 0.5f, low = d.waterline - 0.02f;
            for (int k = 0; k < (outer ? strands : within); k++)
            {
                int key = i * 100 + k;
                float t = U(i * 100 + k / 5, 80), z = Mathf.Lerp(r.Stern(i) + 0.12f, r.LogMiddle(i) + r.LogLong(i) * 0.5f - 0.35f, t) + 0.07f * Off(key, 86);
                float down = Mathf.Lerp(low, -half * 1.98f, U(key, 81)), dx = Mathf.Sqrt(Mathf.Max(0f, half * half - (down + half) * (down + half))) * (k % 2 == 0 ? -1f : 1f);
                float patch = 0.35f + 0.65f * Mathf.Clamp01(0.5f + Mathf.Sin(z * 3.1f + i * 2f) + 0.4f * Mathf.Sin(z * 7f + i));
                float far = weed * patch * (0.5f + 0.9f * U(key, 82));
                var root = new Vector3(r.LogX(i) + dx, down, z);
                var sway = new Vector3(0.05f * Off(key, 83), 0f, -1f).normalized;
                var line = new Vector3[4];
                for (int j = 0; j < 4; j++)
                {
                    float t1 = j / 3f;
                    line[j] = root + Vector3.down * (far * (t1 - 0.25f * t1 * t1)) + sway * (far * 0.55f * t1 * t1) + Vector3.right * (0.018f * Mathf.Sin(key + j * 2.1f) * t1);
                }
                float lie = Mathf.PI * U(key, 84);
                s.Ribbon(CityLooks.SeaWeed, line, new Vector3(Mathf.Cos(lie), 0f, Mathf.Sin(lie)), 0.026f + 0.026f * U(key, 85));
            }
            int shells = Mathf.RoundToInt(crust * (outer ? 14f : 10f));
            for (int k = 0; k < shells; k++)
            {
                int key = 2000 + i * 40 + k, bed = k / 4;
                float z = Mathf.Lerp(r.Stern(i) + 0.06f, r.LogMiddle(i) + r.LogLong(i) * 0.4f, U(2000 + i * 40 + bed, 90)) + 0.07f * Off(key, 91);
                float a = Mathf.Lerp(200f, 340f, U(2000 + i * 40 + bed, 92)) + 9f * Off(key, 93);
                var way = new Vector3(Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad), 0f);
                var at = new Vector3(r.LogX(i), -half, z) + way * (half * 0.97f);
                if (at.y > d.waterline) continue;
                s.Round(CityLooks.Barnacle, at, Quaternion.FromToRotation(Vector3.up, way), new[] { (0f, 0.017f), (0.022f, 0.008f) }, 5);
            }
        }
    }
}
