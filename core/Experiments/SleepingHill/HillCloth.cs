// The cloth of cloud on a sleeping hill's table as the sea bench draws it (brief 407): beside a land already written, cloth.json with PeakCap.shader's numbers for a wind that will blow toward a bearing, and the hill's heights the cloud lies on and pours by.
using System;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

public static class HillCloth
{
    const int Side = 512;

    public static void Write(string folder, SleepingHill hill, float toward, float strength)
    {
        float half = hill.reach, step = 2f * half / (Side - 1);
        var up = new float[Side * Side * 4];
        Parallel.For(0, Side, j =>
        {
            for (int i = 0; i < Side; i++) up[(j * Side + i) * 4] = hill.Height(hill.middle + new Vector2(i * step - half, j * step - half));
        });
        var bytes = new byte[up.Length * 4];
        Buffer.BlockCopy(up, 0, bytes, 0, bytes.Length);
        File.WriteAllBytes(Path.Combine(folder, "cloth-ground.f32"), bytes);
        var lies = TableCloth.Of(2.25f, 1f, strength, new Vector2(Mathf.Sin(toward * Mathf.Deg2Rad), Mathf.Cos(toward * Mathf.Deg2Rad)));
        var laid = new ForestCap.Soft(lies, hill.middle, half, hill.peak, hill.peak, 0f);
        string Row(Vector4 v) => string.Format(CultureInfo.InvariantCulture, "[{0}, {1}, {2}, {3}]", v.x, v.y, v.z, v.w);
        File.WriteAllText(Path.Combine(folder, "cloth.json"), $"{{ \"side\": {Side}, \"_PeakCap\": {Row(laid.cap)}, \"_PeakCapAt\": {Row(laid.at)}, \"_PeakCapWay\": {Row(laid.way)}, \"_PeakCapReach\": {Row(laid.reach)}, \"_PeakCapGroundAt\": {Row(new Vector4(hill.middle.x, hill.middle.y, half, 0f))} }}\n");
    }
}
