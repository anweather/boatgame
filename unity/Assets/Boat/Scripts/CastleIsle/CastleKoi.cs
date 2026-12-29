using System;
using UnityEngine;

// The koi in the castle's pond (#1823): each swims its own slow round and turns off the banks; when somebody stands still at the edge for a few seconds those near enough come, gather under the bank before them and hang there, and scatter a little when they move. No luck in it: each fish's round is its number's. Step it with where the watcher is and how long they have stood.
public sealed class CastleKoi
{
    public const int Many = 22;
    public const float Waits = 2.5f, Sees = 15f, Slow = 0.34f, Quick = 0.95f, Room = 0.85f;
    public readonly float[] x = new float[Many], z = new float[Many], way = new float[Many], pace = new float[Many];
    float clock;

    public CastleKoi()
    {
        for (int k = 0; k < Many; k++)
        {
            float a = k * 2.39996f, r = 9.5f + 4f * Part(k, 1);
            x[k] = CastlePond.At.x + r * (float)Math.Cos(a) * 1.1f;
            z[k] = CastlePond.At.y + r * (float)Math.Sin(a) * 0.9f;
            way[k] = a + 1.6f;
            pace[k] = Slow;
        }
    }

    static float Part(int k, int salt)
    {
        float v = k * 0.61803f + salt * 0.37f;
        return v - (float)Math.Floor(v);
    }

    static float Off(float px, float pz) => CastlePond.Off(new Vector2(px, pz));

    static float Turn(float from, float to, float most)
    {
        float d = to - from;
        d -= 6.2831853f * (float)Math.Floor((d + 3.1415927f) / 6.2831853f);
        return from + Math.Max(-most, Math.Min(most, d));
    }

    public void Step(float eyeX, float eyeZ, float stood, float seconds)
    {
        clock += seconds;
        float bank = Off(eyeX, eyeZ), away = (float)Math.Sqrt((eyeX - CastlePond.At.x) * (eyeX - CastlePond.At.x) + (eyeZ - CastlePond.At.y) * (eyeZ - CastlePond.At.y));
        bool called = stood > Waits && bank < 3.5f && away < 30f;
        float toX = eyeX, toZ = eyeZ;
        for (int k = 0; called && k < 40 && Off(toX, toZ) > -1f; k++)
        {
            float dx = Off(toX + 0.2f, toZ) - Off(toX - 0.2f, toZ), dz = Off(toX, toZ + 0.2f) - Off(toX, toZ - 0.2f), l = Math.Max(0.001f, (float)Math.Sqrt(dx * dx + dz * dz));
            toX -= dx / l * 0.25f;
            toZ -= dz / l * 0.25f;
        }
        for (int k = 0; k < Many; k++)
        {
            float gx = toX + 2.1f * (Part(k, 3) - 0.5f) * 2f, gz = toZ + 2.1f * (Part(k, 4) - 0.5f) * 2f, far = (float)Math.Sqrt((gx - x[k]) * (gx - x[k]) + (gz - z[k]) * (gz - z[k]));
            bool comes = called && far < Sees;
            float wish = comes ? (float)Math.Atan2(gz - z[k], gx - x[k]) : way[k] + 0.5f * (float)Math.Sin(clock * (0.23f + 0.1f * Part(k, 5)) + k * 1.7f), quick = comes ? Math.Min(Quick, 0.05f + far * 0.55f) : Slow * (0.7f + 0.6f * Part(k, 6)), most = 1.5f;
            float ahead = Off(x[k] + 0.9f * (float)Math.Cos(way[k]), z[k] + 0.9f * (float)Math.Sin(way[k]));
            if (ahead > -0.55f)
            {
                float dx = Off(x[k] + 0.2f, z[k]) - Off(x[k] - 0.2f, z[k]), dz = Off(x[k], z[k] + 0.2f) - Off(x[k], z[k] - 0.2f);
                wish = (float)Math.Atan2(-dz, -dx) + (comes ? 0f : 0.9f);
                most = 3.4f;
            }
            for (int j = 0; comes && j < Many; j++)
            {
                float dx = x[k] - x[j], dz = z[k] - z[j], d = dx * dx + dz * dz;
                if (j == k || d > Room * Room || d < 0.0001f) continue;
                x[k] += dx * (Room - (float)Math.Sqrt(d)) * seconds * 4f;
                z[k] += dz * (Room - (float)Math.Sqrt(d)) * seconds * 4f;
            }
            way[k] = Turn(way[k], wish, most * seconds);
            pace[k] += (quick - pace[k]) * Math.Min(1f, seconds * 1.6f);
            float nx = x[k] + pace[k] * seconds * (float)Math.Cos(way[k]), nz = z[k] + pace[k] * seconds * (float)Math.Sin(way[k]);
            if (Off(nx, nz) > -0.3f && Off(nx, nz) > Off(x[k], z[k])) continue;
            x[k] = nx;
            z[k] = nz;
        }
    }
}
