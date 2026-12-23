// Today's school rules as E1157's OursTrial has them, with the threat a swimmer, fled within 3 m as Fish.Swim has it, where OursTrial's are hunters fled within 5.5 m.
using System.Collections.Generic;
using UnityEngine;

public static class SwimmerTrial
{
    public static void Swim(SchoolBodies s, FishKind kind, float top, float bottom, List<Vector3> threats, float dt)
    {
        int n = s.at.Length;
        float hold = kind.apart * Mathf.Sqrt(n) * 0.75f;
        for (int i = 0; i < n; i++)
        {
            var p = s.at[i];
            var v = s.going[i];
            var toMiddle = s.middle - p;
            var want = toMiddle * (0.35f * Mathf.Max(toMiddle.magnitude / Mathf.Max(hold, 0.1f) - 0.35f, 0f)) + s.heading * 0.6f;
            want += Vector3.Cross(Vector3.up, toMiddle).normalized * (kind.cruise * 0.7f);
            for (int k = 1; k <= 5; k++)
            {
                var away = p - s.at[(i + k * 7) % n];
                float d = away.magnitude;
                if (d < kind.apart && d > 1e-4f) want += away / d * ((kind.apart - d) / kind.apart * 2.5f);
            }
            float fear = 0f;
            foreach (var t in threats) OursTrial.Flee(p, t, 3f, ref want, ref fear);
            float fastest = Mathf.Lerp(kind.cruise * 1.6f, kind.burst, fear);
            v += want * (dt * Mathf.Lerp(1.6f, 6f, fear));
            if (p.y > top) v.y -= (p.y - top) * 8f * dt + 0.5f * dt;
            if (p.y < bottom) v.y += (bottom - p.y) * 8f * dt + 0.5f * dt;
            v.y *= 1f - 1.5f * dt;
            float speed = v.magnitude;
            if (speed > fastest) v *= Mathf.Lerp(1f, fastest / speed, 1f - Mathf.Exp(-dt / 0.3f));
            if (speed < kind.cruise * 0.5f) v += (speed > 1e-3f ? v / speed : Vector3.forward) * (kind.cruise * dt);
            s.going[i] = v;
            s.at[i] = p + v * dt;
        }
    }
}
