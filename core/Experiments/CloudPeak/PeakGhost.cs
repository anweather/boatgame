using System;
using System.IO;
using UnityEngine;

// One's own shadow on the cloud laid over a picture of the bench (tools/peak-bench/film.mjs): what CloudGhost adds and darkens at every pixel of an eye that looks so, at that hour and height, as eight bits each of red, green, blue and dark, row by row from the top; `cloud-peak ghost <file> <wide> <high> <fov> <yaw> <pitch> <hour> <height> <cloud base>`.
public static class PeakGhost
{
    public static int Write(string file, int wide, int high, float fov, float yaw, float pitch, float hour, float height, float cloudBase)
    {
        var toward = CloudGhost.Toward(Sky.SunDirection(hour, Sky.DefaultLatitude));
        Quaternion eye = Quaternion.Euler(-pitch, yaw, 0f), square = Quaternion.LookRotation(toward, Vector3.up);
        float much = WayUpAir.Ghost(height, cloudBase), tall = Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad), half = CloudGhost.Across * 0.5f;
        var dots = new byte[wide * high * 4];
        for (int j = 0; j < high; j++)
            for (int i = 0; i < wide; i++)
            {
                var ray = eye * new Vector3(((i + 0.5f) / wide * 2f - 1f) * tall * wide / high, (1f - (j + 0.5f) / high * 2f) * tall, 1f);
                float on = Vector3.Dot(ray, toward);
                if (on < 0.05f) continue;
                var at = ray * (CloudGhost.Off / on) - toward * CloudGhost.Off;
                float x = Vector3.Dot(at, square * Vector3.right) / half, y = Vector3.Dot(at, square * Vector3.up) / half;
                if (Mathf.Abs(x) >= 1f || Mathf.Abs(y) >= 1f) continue;
                var c = CloudGhost.At(x, y) * much;
                int k = (j * wide + i) * 4;
                for (int n = 0; n < 4; n++) dots[k + n] = (byte)Mathf.RoundToInt(255f * Mathf.Clamp01(n switch { 0 => c.r, 1 => c.g, 2 => c.b, _ => c.a }));
            }
        File.WriteAllBytes(file, dots);
        Console.WriteLine($"ghost {much:0.00} toward {toward}");
        return 0;
    }
}
