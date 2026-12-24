// What the game's own rule hands the clouds' shaders for the mountain (MountainCloud, CloudsBeforeLand), as JSON for the peak bench, and its ground as the picture the shaders read: cloud-peak clouds <file> <x> <z> <humidity> <wind east> <wind north> <eye x> <eye z>.
using System;
using System.IO;
using System.Linq;
using UnityEngine;

public static class PeakClouds
{
    public const float CloudBase = 1500f;

    public static MountainCloud Mountain(Vector2 at) => MountainCloud.Of(at, CloudPeakGround.Farthest, CloudPeakGround.Natural);

    public static int Write(string file, float[] v) => WriteOf(Mountain(new Vector2(v[0], v[1])), file, v[2..]);

    public static int WriteOf(MountainCloud m, string file, float[] v)
    {
        var shown = CloudsBeforeLand.For(m, MountainCloud.Wears(v[0], 0f, 0f, new Vector2(v[1], v[2])), CloudBase, Vector2.zero, new Vector2(v[3], v[4]), true);
        string Of(Vector4 a) => $"[{a.x:R},{a.y:R},{a.z:R},{a.w:R}]";
        Console.WriteLine($"{{\"_MountainAt\":{Of(shown.at)},\"_MountainForm\":{Of(shown.form)},\"_MountainWind\":{Of(shown.wind)},\"_MountainBelt\":{Of(shown.belt)},\"_MountainLid\":{Of(shown.lid)},\"_MountainGroundAt\":{Of(shown.groundAt)},\"_MountainDay\":{Of(shown.day)},\"_CloudRoof\":[{m.HoldsTo:R}]}}");
        var ground = m.Ground();
        File.WriteAllBytes(file, ground.SelectMany(h => new[] { h, 0f, 0f, 1f }).SelectMany(BitConverter.GetBytes).ToArray());
        return 0;
    }
}
