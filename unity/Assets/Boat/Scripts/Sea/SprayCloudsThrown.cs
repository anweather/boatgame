using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The spray clouds as plain sums (SprayClouds draws them, B160): which breaking crests round the eye throw a cloud in a gale and its puffs, the cliffs and rocky shores near the eye (SeaCliffs, found off the main thread) whose foot the sea peaks at, and the plume and mist a peak throws; every puff from a fixed scatter (D2).
public sealed class SprayCloudsThrown
{
    public const int Clouds = 0, Plumes = 1;

    public float cloudsFrom = 3.5f, cloudsAll = 5.5f, reach = 150f, breaksAtLeast = 0.15f, cliffReach = 700f, plumeFrom = 0.35f, plumeSea = 1.2f;
    public int crestsLooked = 80, feetWatched = 320;

    public SprayScatter scatter = new(2891336453u);
    readonly Vector3[] lookAt = new Vector3[128], lookFlow = new Vector3[128];
    readonly float[] lookHeight = new float[128], lookBreaks = new float[128];
    readonly List<IslandSeen> near = new();
    readonly Dictionary<Vector2, Shore> shores = new();
    readonly List<Shore> watched = new();
    Vector3[] footAt = new Vector3[0], footFlow = new Vector3[0];
    float[] footHeight = new float[0];
    readonly List<(Shore shore, int foot)> footOf = new();

    sealed class Shore
    {
        public Task<SeaCliff[]> finding;
        public SeaCliff[] feet;
        public float[] was;
        public bool[] rising;
        public double[] quietTill;
    }

    public static float Gale(float strength, float from, float all) => Mathf.Clamp01((strength - from) / Mathf.Max(all - from, 0.01f));

    public const float PlumeWhole = 4f, FairHigh = 0.15f, FairMany = 0.35f, FairWide = 0.3f, FairThick = 0.6f;

    public static float Rough(float hs, float from) => Mathf.Clamp01((hs - from) / Mathf.Max(PlumeWhole - from, 0.01f));

    public static float PlumeHeight(float crest, float cliff) => Mathf.Min(10f + crest * 6f, cliff + crest * 2f + 10f);

    public void Forget()
    {
        shores.Clear();
        watched.Clear();
    }

    void Puff(ISprayDrawn drawn, int system, Vector3 at, Vector3 velocity, float life, float size, float alpha) =>
        drawn.Emit(system, at, velocity, life, size, alpha, scatter.Next() * 360f);

    public void Crests(ISprayedSea sea, ISprayDrawn drawn, Vector3 eye, Vector3 wind, float strength, float hs, float dt)
    {
        float gale = Gale(strength * sea.Gust(eye), cloudsFrom, cloudsAll);
        int looks = Mathf.Min(Mathf.RoundToInt(crestsLooked * gale * dt * 60f), lookAt.Length);
        if (looks <= 0) return;
        for (int i = 0; i < looks; i++)
        {
            float a = scatter.Next() * Mathf.PI * 2f, r = Mathf.Lerp(10f, reach, scatter.Next());
            lookAt[i] = new Vector3(eye.x + Mathf.Cos(a) * r, 0f, eye.z + Mathf.Sin(a) * r);
        }
        sea.BreakingMany(lookAt, looks, lookBreaks);
        sea.SampleMany(lookAt, looks, lookHeight, lookFlow);
        for (int i = 0; i < looks; i++)
        {
            float breaks = lookBreaks[i];
            if (breaks < breaksAtLeast) continue;
            var at = lookAt[i];
            at.y = lookHeight[i] - sea.UndrawnHeight(at) + 0.4f;
            float big = Mathf.Clamp(hs, 1f, 9f) * (0.6f + 0.6f * breaks);
            int puffs = 2 + Mathf.RoundToInt(3f * breaks * gale * scatter.Next());
            for (int k = 0; k < puffs; k++)
                Puff(drawn, Clouds, at + new Vector3((scatter.Next() - 0.5f) * big, scatter.Next() * 0.5f * big, (scatter.Next() - 0.5f) * big),
                    lookFlow[i] * 0.5f + wind * (0.55f + 0.35f * scatter.Next()) + Vector3.up * (1f + 2.5f * scatter.Next()),
                    3f + 3f * scatter.Next(), big * (0.7f + 0.7f * scatter.Next()), (0.28f + 0.2f * scatter.Next()) * (0.6f + 0.4f * breaks));
        }
    }

    public void Watch(bool islandsHere, int islandsSeed, Vector3 eye)
    {
        near.Clear();
        if (islandsHere) IslandsSeen.Near(islandsSeed, new Vector2(eye.x, eye.z), cliffReach, near);
        watched.Clear();
        foreach (var p in near)
        {
            if (!shores.TryGetValue(p.centre, out var s))
            {
                var plan = p;
                shores[p.centre] = s = new Shore { finding = LowWork.Run(() => SeaCliffs.Of(plan)) };
            }
            watched.Add(s);
        }
    }

    public void Cliffs(ISprayedSea sea, ISprayDrawn drawn, float level, Vector3 eye, Vector3 wind, float hs, double now)
    {
        if (hs < plumeSea) return;
        footOf.Clear();
        float reach2 = cliffReach * cliffReach;
        foreach (var s in watched)
        {
            if (s.feet == null)
            {
                if (s.finding == null || !s.finding.IsCompleted) continue;
                s.feet = s.finding.IsCompletedSuccessfully ? s.finding.Result : new SeaCliff[0];
                s.was = new float[s.feet.Length];
                s.rising = new bool[s.feet.Length];
                s.quietTill = new double[s.feet.Length];
                s.finding = null;
            }
            for (int i = 0; i < s.feet.Length && footOf.Count < feetWatched; i++)
            {
                var f = s.feet[i].at;
                float dx = f.x - eye.x, dz = f.y - eye.z;
                if (dx * dx + dz * dz < reach2) footOf.Add((s, i));
            }
        }
        int n = footOf.Count;
        if (n == 0) return;
        if (footAt.Length < n)
        {
            footAt = new Vector3[n];
            footFlow = new Vector3[n];
            footHeight = new float[n];
        }
        for (int i = 0; i < n; i++)
        {
            var f = footOf[i].shore.feet[footOf[i].foot].at;
            footAt[i] = new Vector3(f.x, 0f, f.y);
        }
        sea.SampleMany(footAt, n, footHeight, footFlow);
        for (int i = 0; i < n; i++)
        {
            var (s, k) = footOf[i];
            float h = footHeight[i] - level;
            bool rising = h > s.was[k];
            bool peaked = s.rising[k] && !rising;
            float top = s.was[k];
            s.was[k] = h;
            s.rising[k] = rising;
            if (!peaked || now < s.quietTill[k] || top < plumeFrom * hs) continue;
            s.quietTill[k] = now + 1.5;
            Plume(drawn, s.feet[k], new Vector3(footAt[i].x, level + top, footAt[i].z), top, hs, wind);
        }
    }

    void Plume(ISprayDrawn drawn, SeaCliff foot, Vector3 at, float crest, float hs, Vector3 wind)
    {
        var face = new Vector3(foot.facing.x, 0f, foot.facing.y);
        var along = new Vector3(-face.z, 0f, face.x);
        float rough = Rough(hs, plumeSea), wide = Mathf.Lerp(FairWide, 1f, rough), thick = Mathf.Lerp(FairThick, 1f, rough), many = Mathf.Lerp(FairMany, 1f, rough);
        float rise = PlumeHeight(crest, foot.high) * Mathf.Lerp(FairHigh, 1f, rough);
        float up = Mathf.Sqrt(2f * 9.81f * 0.9f * rise);
        float power = Mathf.Clamp01(crest / Mathf.Max(hs * 1.4f, 0.5f));
        int puffs = Mathf.RoundToInt((14f + 22f * power) * many);
        for (int k = 0; k < puffs; k++)
            Puff(drawn, Plumes, at + along * ((scatter.Next() - 0.5f) * 10f) + face * (scatter.Next() * 1.5f),
                Vector3.up * (up * (0.35f + 0.65f * scatter.Next())) + face * (1f + 4f * scatter.Next()) + along * ((scatter.Next() - 0.5f) * 3f) + wind * 0.2f,
                (2.2f + 1.6f * scatter.Next()) * thick, (3f + 3f * scatter.Next()) * wide + 0.12f * rise, (0.3f + 0.2f * scatter.Next()) * thick);
        int mist = Mathf.RoundToInt((2f + 4f * power) * rough);
        for (int k = 0; k < mist; k++)
            Puff(drawn, Clouds, at + Vector3.up * (rise * (0.3f + 0.6f * scatter.Next())) + along * ((scatter.Next() - 0.5f) * 10f) + face * (2f + 3f * scatter.Next()),
                wind * (0.6f + 0.3f * scatter.Next()) + Vector3.up * (0.4f + 0.8f * scatter.Next()) + face * scatter.Next(),
                5f + 4f * scatter.Next(), (4f + 4f * scatter.Next()) * wide + 0.12f * rise, 0.12f + 0.1f * scatter.Next());
    }
}
