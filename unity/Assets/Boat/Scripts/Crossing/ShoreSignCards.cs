using System.Collections.Generic;
using UnityEngine;

// What a shore's sign is drawn from (ShoreSign.shader), as numbers, for the game and for the bench: how many cards each kind takes, how high it stands and how wide, its colour, how long a puff of it lives, and how much of it is drawn at an hour and from a distance (Share: all of it at the distance somebody promises it from and a little beyond, nothing over the island itself, where the island's own smoke and spray take over). The cards are one mesh a kind that never changes, each with four numbers of its own and its order.
public static class ShoreSignCards
{
    public const float SeenPast = 1.35f, NearFrom = 900f, NearTo = 2200f, Eases = 0.6f, PixelsLeast = 1f;

    public readonly struct Look
    {
        public readonly int cards;
        public readonly float high, wide, life;
        public readonly Color colour;

        public Look(int cards, float high, float wide, float life, Color colour)
        {
            this.cards = cards;
            this.high = high;
            this.wide = wide;
            this.life = life;
            this.colour = colour;
        }
    }

    public static bool Drawn(ShoreLook look) => look is not (ShoreLook.Land or ShoreLook.Birds);

    public static Look Of(ShoreSign sign) => sign.look switch
    {
        ShoreLook.Smoke => new(190, 520f, 0f, 320f, new Color(0.42f, 0.47f, 0.56f)),
        ShoreLook.Plume => new(280, 1150f, 0f, 540f, new Color(0.16f, 0.145f, 0.14f)),
        ShoreLook.Steam => new(240, 520f, 0f, 240f, new Color(0.84f, 0.94f, 1.08f)),
        ShoreLook.Dust => new(210, 430f, 0f, 420f, new Color(0.5f, 0.36f, 0.25f)),
        ShoreLook.Cloud => new(230, 330f, 950f, 60f, new Color(0.86f, 0.95f, 1.1f)),
        ShoreLook.Spouts => new(150, 95f, 0f, 60f, new Color(0.88f, 0.95f, 1.06f)),
        ShoreLook.Glints => new(26, 60f, 0f, 60f, sign.sign.StartsWith("violet") ? new Color(0.72f, 0.4f, 1f) : new Color(1f, 0.95f, 0.8f)),
        ShoreLook.Glow => new(9, 420f, 900f, 60f, sign.sign.StartsWith("a green") ? new Color(0.1f, 0.75f, 0.32f, 0.5f) : sign.sign.StartsWith("pink") ? new Color(1f, 0.42f, 0.5f, 0.6f) : sign.sign.StartsWith("ice") ? new Color(0.85f, 0.95f, 1f, 0.55f) : new Color(0.35f, 0.75f, 0.85f, 0.4f)),
        _ => default,
    };

    public static float Share(ShoreSign sign, float hour, float away)
    {
        float from = sign.from, to = sign.to <= sign.from ? sign.to + 24f : sign.to, h = hour < from - Eases ? hour + 24f : hour;
        float byHour = to - from >= 24f ? 1f : Mathf.Clamp01((h - from) / Eases + 1f) * Mathf.Clamp01((to - h) / Eases + 1f);
        float far = sign.km * 1000f * SeenPast, byFar = 1f - Mathf.SmoothStep(0f, 1f, (away - far) / (far * 0.35f)), byNear = NearFades(sign.look) ? Mathf.SmoothStep(0f, 1f, (away - NearFrom) / (NearTo - NearFrom)) : 1f;
        return byHour * byFar * byNear;
    }

    static bool NearFades(ShoreLook look) => look is ShoreLook.Smoke or ShoreLook.Glow or ShoreLook.Glints or ShoreLook.Dust;

    public static Vector4 Clock(ShoreSign sign, long shore, double world)
    {
        float life = Of(sign).life;
        double own = world + (shore & 1023) * 7.3;
        return new Vector4((float)(own / life - System.Math.Floor(own / life)), (float)(own % 7200.0), 0f, 0f);
    }

    public static Vector4 Kind(ShoreSign sign, float peak, float half, float pixelShare)
    {
        var look = Of(sign);
        float high = sign.look == ShoreLook.Glints ? Mathf.Max(20f, peak * 0.7f) : look.high, wide = sign.look == ShoreLook.Cloud ? Mathf.Clamp(half * 0.8f, 520f, look.wide) : sign.look == ShoreLook.Glow ? Mathf.Clamp(half, 500f, look.wide) : look.wide;
        return new Vector4((float)sign.look, high, pixelShare * PixelsLeast, wide);
    }

    public static float FootUp(ShoreSign sign, float peak) => sign.look switch
    {
        ShoreLook.Plume or ShoreLook.Cloud => peak * 0.97f,
        ShoreLook.Smoke => Mathf.Min(peak * 0.3f, 14f),
        ShoreLook.Dust or ShoreLook.Steam => Mathf.Min(peak * 0.35f, 25f),
        _ => 0f,
    };

    public static (List<Vector3> own, List<Vector3> more, List<Vector2> corner, List<int> tris) Cards(int count)
    {
        var (own, more, corner, tris) = (new List<Vector3>(), new List<Vector3>(), new List<Vector2>(), new List<int>());
        for (int i = 0; i < count; i++)
        {
            float U(int k) => Seeded.Unit(4811, i, k);
            for (int c = 0; c < 4; c++)
            {
                own.Add(new Vector3(U(1), U(2), U(3)));
                more.Add(new Vector3(U(4), (i + 0.5f) / count, 0f));
                corner.Add(new Vector2(c is 1 or 2 ? 1f : 0f, c >= 2 ? 1f : 0f));
            }
            tris.AddRange(new[] { i * 4, i * 4 + 2, i * 4 + 1, i * 4, i * 4 + 3, i * 4 + 2 });
        }
        return (own, more, corner, tris);
    }
}
