using System.Collections.Generic;
using UnityEngine;

// A call coming back off the land (-ears, #1416): 36 lines level from where it was made, each stopped by the first ground or wall as high as the call; a steep face gives it back, a slope or a beach does not; neighbours at the same distance are one face, and the wider and higher the face the more comes back; each echo late by the way there and back at 343 m/s, dulled by that much air and by the stone, and falling off with distance less than in the world, as the game's calls do, so it is still heard over a calm sea from 300 m. The same land always answers the same (D2).
public struct EchoHeardBack
{
    public float late, gain, share, hz, far;
    public Vector3 from;
}

public static class EchoBack
{
    public const int Bearings = 36, AtMost = 4;
    public const float Within = 600f, Nearest = 17f, Step = 5f, FaceIn = 10f, SteepFrom = 0.55f, SteepAll = 1.5f, SameFace = 45f, Wave = 0.7f, HeardAt = 0.22f, HeardFrom = 600f, Falls = 0.45f, HeardAtMost = 0.32f, Least = 0.004f;

    public struct Face
    {
        public float far, high, gives;
        public Vector3 at;
    }

    public static Face Look(Vector3 from, Vector2 way, System.Func<Vector2, float> ground)
    {
        var flat = new Vector2(from.x, from.z);
        for (float d = Step; d <= Within; d += Step)
        {
            var p = flat + way * d;
            float high = ground(p);
            if (high < from.y) continue;
            float foot = ground(p - way * Step), top = high;
            for (float k = Step; k <= FaceIn; k += Step) top = Mathf.Max(top, ground(p + way * k));
            float steep = (top - foot) / (Step + FaceIn);
            return new Face { far = d, high = top - Mathf.Max(foot, from.y - 3f), gives = Mathf.InverseLerp(SteepFrom, SteepAll, steep) * (1f - Stuffs.Swallows(Stuff.Stone)), at = new Vector3(p.x, from.y, p.y) };
        }
        return default;
    }

    public static Face Wall(Stuff stuff, float far, float high, Vector3 at) => new() { far = far, high = Mathf.Max(high, 0f), gives = stuff is Stuff.Stone or Stuff.Wood ? 1f - Stuffs.Swallows(stuff) : 0f, at = at };

    public static List<EchoHeardBack> Of(Vector3 from, Vector3 ear, System.Func<Vector3, Vector2, Face> look)
    {
        var faces = new Face[Bearings];
        for (int i = 0; i < Bearings; i++)
        {
            float a = i * 2f * Mathf.PI / Bearings;
            faces[i] = look(from, new Vector2(Mathf.Sin(a), Mathf.Cos(a)));
        }
        int start = 0;
        for (int i = 0; i < Bearings; i++)
            if (!Same(faces[(i + Bearings - 1) % Bearings], faces[i])) { start = i; break; }
        var back = new List<EchoHeardBack>();
        for (int k = 0; k < Bearings;)
        {
            var first = faces[(start + k) % Bearings];
            int n = 1;
            while (k + n < Bearings && Same(faces[(start + k + n - 1) % Bearings], faces[(start + k + n) % Bearings])) n++;
            if (first.gives > 0f && Faces(faces, start + k, n)) Add(back, faces, start + k, n, from, ear);
            k += n;
        }
        back.Sort((a, b) => b.gain.CompareTo(a.gain));
        if (back.Count > AtMost) back.RemoveRange(AtMost, back.Count - AtMost);
        back.Sort((a, b) => a.late.CompareTo(b.late));
        return back;
    }

    static bool Faces(Face[] faces, int first, int n)
    {
        float nearest = float.MaxValue;
        for (int i = 0; i < n; i++) nearest = Mathf.Min(nearest, faces[(first + i) % Bearings].far);
        var before = faces[(first + Bearings - 1) % Bearings];
        var after = faces[(first + n) % Bearings];
        return !(before.gives > 0f && before.far < nearest) && !(after.gives > 0f && after.far < nearest);
    }

    static bool Same(Face a, Face b) => a.gives > 0f && b.gives > 0f && Mathf.Abs(a.far - b.far) < SameFace;

    static void Add(List<EchoHeardBack> back, Face[] faces, int first, int n, Vector3 from, Vector3 ear)
    {
        var nearest = faces[first % Bearings];
        float area = 0f, gives = 0f;
        for (int i = 0; i < n; i++)
        {
            var f = faces[(first + i) % Bearings];
            if (f.far < nearest.far) nearest = f;
            float wide = f.far * 2f * Mathf.PI / Bearings;
            area += wide * f.high;
            gives += f.gives / n;
        }
        if (nearest.far < Nearest) return;
        float way = (nearest.at - from).magnitude + (nearest.at - ear).magnitude;
        float share = Mathf.Min(1f, Mathf.Sqrt(area / (Wave * nearest.far * 0.5f * Mathf.PI))) * gives;
        float gain = share / way;
        if (gain * Nearest < Least) return;
        back.Add(new EchoHeardBack { late = way / Farness.SoundSpeed, gain = gain, share = share, hz = Farness.Both(Farness.Hz(way), Stuffs.BackHz(Stuff.Stone)), far = nearest.far, from = nearest.at });
    }

    public static bool Answers(string group) => group is "Bell" or "Gong" or "Horn" or "Shout" or "Peg" or "Pole" or "Whale" or "Drum" or "Offering";

    public static float Loud(EchoHeardBack echo, float volume) => volume * echo.share * Mathf.Min(HeardAtMost, HeardAt * Mathf.Pow(HeardFrom / (echo.late * Farness.SoundSpeed), Falls));
}
