using UnityEngine;

// A small open boat as it is drawn, for the challenges that have one.
public static class Boat
{
    public static void Draws(Shown s, Vector3 at, float yaw, float pitch, float roll, float along)
    {
        float sy = Mathf.Sin(yaw), cy = Mathf.Cos(yaw);
        Vector3 ahead = new Vector3(sy * Mathf.Cos(pitch), Mathf.Sin(pitch), cy * Mathf.Cos(pitch)), aside = new Vector3(cy * Mathf.Cos(roll), Mathf.Sin(roll), -sy * Mathf.Cos(roll)), up = Vector3.Cross(ahead, aside);
        float half = along / 2f, wide = along * 0.17f;
        s.Puts(Shown.Box, at - up * 0.18f, aside * (wide * 1.7f), up * 0.08f, ahead * (along * 0.8f), Challenge.Wood);
        const int Parts = 6;
        for (int side = -1; side <= 1; side += 2)
            for (int row = 0; row < 2; row++)
            {
                Vector3 was = Vector3.zero;
                for (int i = 0; i <= Parts; i++)
                {
                    float t = i / (float)Parts * 2f - 1f, w = wide * (1f - 0.92f * t * t * t * t) * (row == 0 ? 0.92f : 1.08f);
                    Vector3 p = at + ahead * (t * half) + aside * (side * w) + up * ((row == 0 ? -0.03f : 0.2f) + 0.22f * t * t);
                    if (i > 0)
                    {
                        Vector3 y = p - was, x = Vector3.Cross(y, up).normalized;
                        s.Puts(Shown.Box, (p + was) * 0.5f, x * 0.07f, y * 1.04f, up * 0.27f, row == 0 ? Challenge.Wood : Challenge.Pale);
                    }
                    was = p;
                }
            }
        for (int i = -1; i <= 1; i++) s.Puts(Shown.Box, at + ahead * (i * half * 0.42f) + up * 0.1f, aside * (wide * 1.9f), up * 0.06f, ahead * 0.3f, Challenge.Pale);
    }
}
