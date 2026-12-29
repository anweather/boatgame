using UnityEngine;

// Which high cloud the weather gives (#1814, the user, 28 December 2026: "multiple flavors of the high clouds based on the weather patterns that we have"; off, -high-clouds turns it on). How much of it there is stays the weather's old word (Local.cirrus); this says of what kind, and never by chance. A warm front sends its cloud ahead of it in order: combed threads while it is far, a torn sheet as it draws nearer, a smooth veil just before the grey (Ahead, km to the front: at the front's 20 m/s about an hour of the game each). A storm to come ripples the high air into rows of small clouds; one that has passed leaves its own top behind, streaming after it. Two may stand in one sky: the front's kinds side by side along its way, the storm's in patches among them. -high-clouds and a kind's name holds that kind still for a picture. HighCloudsShown hands it to the shaders, HighClouds.hlsl draws it by a compiled form of its own (Keyword), so off costs nothing.
public static class HighClouds
{
    public const string Flag = "-high-clouds", Keyword = "SKY_HIGH_CLOUDS";

    public enum Kind { None = -1, Threads, Sheet, Veil, Ripples, Plume }

    public static readonly string[] Names = { "threads", "sheet", "veil", "ripples", "plume" };

    public const float ThreadsWhole = 19f, SheetFrom = 16f, SheetTill = 11.5f, VeilWhole = 9f;
    public const float HeldThreads = 20.5f, HeldSheet = 13.8f, HeldVeil = 4f, HeldStormOff = 9000f, HeldStormReach = 3500f, StormStepMost = 2000f, StormLetGo = 0.02f, Follows = 12f, NearsMost = 0.04f;

    public const float RipplesTill = 0.15f, OrderedFrom = 0.28f, RipplesFrom = 0.8f, FirstTill = 0.95f, StormAhead = 29f, StormCloser = 8f;

    public static readonly bool On = Asked(CommandLine.Given);

    public static readonly Kind Held = HeldBy(CommandLine.Given);

    public static bool Asked(string[] args) => System.Array.IndexOf(args, Flag) >= 0 && CirrusCombed.Strength(args) > 0f;

    public static bool Drawn(string looks) => On && (looks == SkyLooks.All || looks == SkyLooks.Mixed);

    public static Kind HeldBy(string[] args)
    {
        int at = System.Array.IndexOf(args, Flag);
        return at < 0 || at + 1 >= args.Length ? Kind.None : Named(args[at + 1]);
    }

    public static Kind Named(string name) => (Kind)System.Array.IndexOf(Names, name);

    public struct Told
    {
        public float front, ripples, plume, ahead, reach;
        public Vector2 away, storm, track;

        public readonly float All => front + ripples + plume;

        public void Front(float much, float km, Vector2 farther)
        {
            float w = much * much * much * much;
            if (w <= 0f) return;
            ahead += w * km;
            away += w * farther;
            weighed += w;
            front = Mathf.Max(front, much);
        }

        public void Storm(float much, float gone, Vector2 at, Vector2 way, float wide, float size, float nears)
        {
            float ordered = Eased(RipplesTill, OrderedFrom, size), first = Eased(RipplesFrom, FirstTill, nears), inOrder = Mathf.Max(ordered, first), before = much * (1f - gone);
            ripples = Mathf.Max(ripples, before * (1f - inOrder));
            Front(before * inOrder, Mathf.Lerp(HeldThreads, AheadOf(nears), ordered), way);
            if (much * gone <= plume) return;
            plume = much * gone;
            (storm, track, reach) = (at, way, wide);
        }

        float weighed;

        public readonly Told Shared()
        {
            var t = this;
            if (weighed > 0f) (t.ahead, t.away, t.weighed) = (ahead / weighed, away.normalized, 0f);
            float all = All;
            if (all > 0f) (t.front, t.ripples, t.plume) = (front / all, ripples / all, plume / all);
            return t;
        }

        public readonly float Of(Kind kind) => kind switch
        {
            Kind.Threads => front * Threads(ahead),
            Kind.Sheet => front * (1f - Threads(ahead) - Veil(ahead)),
            Kind.Veil => front * Veil(ahead),
            Kind.Ripples => ripples,
            Kind.Plume => plume,
            _ => 0f,
        };

        public readonly Kind Most
        {
            get
            {
                var most = Kind.None;
                float least = 0f;
                for (var k = Kind.Threads; k <= Kind.Plume; k++)
                    if (Of(k) > least) (most, least) = (k, Of(k));
                return most;
            }
        }

        public readonly Vector4 ForFront => new(ahead, away.x, away.y, front);

        public readonly Vector4 ForStorm(Vector2 by) => new(storm.x - by.x, storm.y - by.y, track.x, track.y);

        public readonly Vector4 ForShares => new(ripples, plume, reach, 0f);

        readonly bool SameStorm(in Told to) => (to.storm - storm).sqrMagnitude < StormStepMost * StormStepMost;

        public readonly Told Toward(in Told to, float seconds)
        {
            float share = 1f - Mathf.Exp(-seconds / Follows);
            bool same = SameStorm(to) || plume < StormLetGo;
            var t = this;
            t.front = Mathf.Lerp(front, to.front, share);
            t.ripples = Mathf.Lerp(ripples, to.ripples, share);
            t.plume = Mathf.Lerp(plume, same ? to.plume : 0f, share);
            t.ahead = front < StormLetGo ? to.ahead : ahead + Mathf.Clamp((to.ahead - ahead) * share, -NearsMost * seconds, NearsMost * seconds);
            t.away = Vector2.Lerp(away, to.away, share);
            if (same) (t.storm, t.track, t.reach) = (SameStorm(to) ? Vector2.Lerp(storm, to.storm, share) : to.storm, to.track, to.reach);
            return t;
        }
    }

    public static float AheadOf(float nears) => Mathf.Max(StormAhead * nears - StormCloser, 0f);

    static float Eased(float from, float to, float x)
    {
        float t = Mathf.Clamp01((x - from) / (to - from));
        return t * t * (3f - 2f * t);
    }

    public static float Threads(float km) => Eased(SheetFrom, ThreadsWhole, km);

    public static float Veil(float km) => Eased(SheetTill, VeilWhole, km);

    public static Told At(int seed, Vector2 xz, WeatherCells.Local here, WeatherCells.Systems s)
    {
        var told = new Told();
        if (here.cirrus <= 0f) return ByLook(seed, xz, here);
        if (s.background == null) WeatherCells.WarmFronts(xz, s, ref told);
        Storms.HighCloud(xz, s, ref told);
        return told.All > 0f ? told.Shared() : ByLook(seed, xz, here);
    }

    public static Told ByLook(int seed, Vector2 xz, WeatherCells.Local here) =>
        Still(here.high > 0.6f || here.mid > 0.3f ? Kind.Veil : here.high > 0.1f || here.cirrus > 0.7f ? Kind.Sheet : Kind.Threads, seed, xz);

    public static Told Still(float km, int seed, Vector2 xz)
    {
        var told = Still(Kind.Sheet, seed, xz);
        told.ahead = km;
        told.away = WeatherCells.Steering(seed).normalized;
        return told;
    }

    public static Told Still(Kind kind, int seed, Vector2 xz)
    {
        var way = WeatherCells.Steering(seed).normalized;
        return new Told
        {
            front = kind <= Kind.Veil ? 1f : 0f, ripples = kind == Kind.Ripples ? 1f : 0f, plume = kind == Kind.Plume ? 1f : 0f,
            ahead = kind == Kind.Threads ? HeldThreads : kind == Kind.Veil ? HeldVeil : HeldSheet, storm = xz + way * HeldStormOff, track = way, reach = HeldStormReach,
        };
    }
}
