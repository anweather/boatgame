using System;
using UnityEngine;

// Somebody who can fly a wing of sailcloth, for tests and for asking how far one gets (wing-reach): in the clear they turn to where they mean to go and hold the bar so that the height lasts; what stands before them is gone round if they look (looks); within a cloud they do only what the drops say; close over the water they push out gently. The page's own friend who goes first flies so (tools/walk-page/page/wing.js, steers).
public sealed class WingPilot
{
    const float Thinks = 0.4f, Close = 3.6f, Sees = 1600f, Glides = 3.6f, Spare = 40f;

    public Vector2 to;
    public bool glides;
    public bool looks;
    float next, push;
    Vector2 move;

    public WingWish Wishes(WingFlight f, float dt)
    {
        var w = f.wing;
        float over = w.at.y - Mathf.Max(f.air.sea, f.surface(w.at.x, w.at.z));
        if (over < Close + 1f)
        {
            push = Mathf.Max(-0.32f, push - dt * 0.6f);
            return new WingWish(new Vector2(Mathf.Clamp(-w.bank * 3f, -1f, 1f), push), w.heading, 2);
        }
        next -= dt;
        if (next > 0f) return new WingWish(move, w.heading, 2);
        next = Thinks;
        if (f.Within > 0.3f) move.x = Mathf.Abs(w.DropsRun) < 0.008f ? 0f : -Mathf.Sign(w.DropsRun) * 0.4f;
        else
        {
            var at = new Vector2(w.at.x, w.at.z);
            var way = to - at;
            float far = (to - at).magnitude, spare = f.OverTheSea * 4f - far, bearing = Mathf.Atan2(way.x, way.y);
            if (!glides && spare > 500f && far < 500f) bearing += 1.35f;
            if (looks && f.OverTheSea > 300f) bearing = Past(w.at, bearing, f.air.ground);
            move.x = Mathf.Clamp((Mathf.Clamp(WingFlight.Turned(w.heading, bearing) * 0.8f, -0.5f, 0.5f) - w.bank) * 2.2f, -1f, 1f);
            move.y = glides ? 0f : Mathf.Clamp(spare / 3200f, 0.05f, 0.5f);
        }
        return new WingWish(move, w.heading, 2);
    }

    static readonly float[] Asides = { 0f, 0.3f, -0.3f, 0.6f, -0.6f, 0.9f, -0.9f, 1.3f, -1.3f, 1.8f, -1.8f, 2.4f, -2.4f, 3.1f };

    float Past(Vector3 at, float bearing, Func<float, float, float> ground)
    {
        float best = bearing, most = float.MinValue;
        foreach (float aside in Asides)
        {
            float room = Room(at, bearing + aside, ground);
            if (room > Spare) return bearing + aside;
            if (room > most) (best, most) = (bearing + aside, room);
        }
        return best;
    }

    static float Room(Vector3 at, float bearing, Func<float, float, float> ground)
    {
        float least = float.MaxValue, s = Mathf.Sin(bearing), c = Mathf.Cos(bearing);
        for (float d = 80f; d <= Sees; d += 80f) least = Mathf.Min(least, at.y - Mathf.Min(d, at.y * 2f) / Glides - Mathf.Max(0f, ground(at.x + s * d, at.z + c * d)));
        return least;
    }
}
