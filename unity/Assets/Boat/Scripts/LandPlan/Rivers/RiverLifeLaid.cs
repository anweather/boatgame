// Where a river's trout, kingfisher, heron and frogs have their places (#1756, RiverLife), from the river itself: trout where a pool is deep and the water clear, perches on a fallen trunk's roots or a cut bank's edge over a pool, the heron's stands in ankle-deep slack water, frogs where still water meets mud; and the tracks they leave in what is wet. By place and seed, the same on every machine.
using System.Collections.Generic;
using UnityEngine;

public struct RiverTrack
{
    public Vector2 at, ahead;
    public float size;
    public bool hoof;
}

public static class RiverLifeLaid
{
    public const float PerchEvery = 26f;

    static float U(RiverLand land, int a, int b, int what) => RiverNoise.Hash(land.seed + 180 + what, a, b);

    public static RiverLife Of(RiverLand land, RiverThings things)
    {
        var life = new RiverLife();
        if (land.clad == RiverClad.Bare) return life;
        if (RiverStrange.Is(land.clad))
        {
            RiverStrange.Lives(land, things, life);
            if (land.clad != RiverClad.Caps) return life;
            foreach (var still in land.stills)
                if (still.kind == RiverStill.Kind.Lake) Shore(land, still, life);
            return life;
        }
        for (int c = 0; c < land.courses.Count; c++)
        {
            var course = land.courses[c];
            if (course.steps[course.steps.Length / 2].half < 1.4f) continue;
            Trout(land, course, c, life);
            Perches(land, course, things, life);
            Stands(land, course, life);
        }
        foreach (var still in land.stills)
            if (still.kind == RiverStill.Kind.Lake) Shore(land, still, life);
        return life;
    }

    static void Trout(RiverLand land, RiverCourse course, int c, RiverLife life)
    {
        float last = -100f;
        for (int k = 12; k < course.steps.Length - 12; k++)
        {
            var s = course.steps[k];
            float along = k * RiverCourse.Every;
            if (s.deep < 0.72f || s.sand > 0.2f || s.fall > 0.4f || along - last < 15f || s.pool < course.steps[k + 1].pool) continue;
            last = along;
            int many = 3 + (int)(3.99f * U(land, k, c, 0));
            for (int n = 0; n < many; n++)
            {
                var way = new Vector3(s.way.x, 0f, s.way.y);
                var side = new Vector3(-s.way.y, 0f, s.way.x);
                float outer = s.bend > 0f ? -1f : 1f;
                Vector3 At(float ahead, float aside, float down)
                {
                    var p = new Vector3(s.at.x, 0f, s.at.y) + way * ahead + side * aside;
                    var here = land.At(new Vector2(p.x, p.z));
                    p.y = here.Deep > 0.25f ? here.ground + Mathf.Max(here.Deep * down, 0.1f) : s.level - 5f;
                    return p;
                }
                var home = At((U(land, k, n, 1) - 0.5f) * 5f, outer * s.half * (0.1f + 0.5f * U(land, k, n, 2)), 0.4f);
                var hides = At(3f + 3f * U(land, k, n, 3), outer * s.half * 0.72f, 0.2f);
                if (home.y > s.level - 3f && hides.y > s.level - 3f) life.trout.Add(new RiverTrout { home = home, hides = hides, up = -way, own = U(land, k, n, 4), size = 0.24f + 0.2f * U(land, k, n, 5) });
            }
        }
    }

    static void Perches(RiverLand land, RiverCourse course, RiverThings things, RiverLife life)
    {
        float last = -100f;
        for (int k = 20; k < course.steps.Length - 20; k++)
        {
            var s = course.steps[k];
            float along = k * RiverCourse.Every;
            if (along - last < PerchEvery || s.pool < 0.75f || s.fall > 0.3f || s.sand > 0.3f || Mathf.Abs(s.bend) < 0.35f) continue;
            float outer = s.bend > 0f ? -1f : 1f;
            var p = s.at + new Vector2(-s.way.y, s.way.x) * (outer * (s.half + 0.75f));
            var at = new Vector3(p.x, Mathf.Max(land.At(p).ground, s.level) + 0.12f, p.y);
            foreach (var t in things.trunks)
                if (t.roots && t.thick > 0.2f && (new Vector2(t.from.x, t.from.z) - s.at).magnitude < s.half + 5f) at = t.from + Vector3.up * (t.thick * 1.9f);
            last = along;
            life.perches.Add(at);
            life.pools.Add(new Vector3(s.at.x, s.level - 0.05f, s.at.y));
        }
    }

    static void Stands(RiverLand land, RiverCourse course, RiverLife life)
    {
        float last = -100f;
        for (int k = 20; k < course.steps.Length - 30; k += 4)
        {
            var s = course.steps[k];
            float along = k * RiverCourse.Every;
            if (along - last < 38f || s.quick > 0.12f || s.fall > 0.1f || s.half < 2.4f) continue;
            float inner = s.bend > 0f ? 1f : -1f;
            if (!Ankle(land, s.at, new Vector2(-s.way.y, s.way.x) * inner, s.half + 1f, out var at)) continue;
            last = along;
            life.stands.Add(at);
        }
    }

    static bool Ankle(RiverLand land, Vector2 from, Vector2 way, float to, out Vector3 at)
    {
        for (float off = to; off > 0f; off -= 0.2f)
        {
            var p = from + way * off;
            var here = land.At(p);
            at = new Vector3(p.x, here.ground, p.y);
            if (here.Deep > 0.1f) return here.Deep < 0.3f;
        }
        at = default;
        return false;
    }

    static void Shore(RiverLand land, RiverStill still, RiverLife life)
    {
        const int Round = 72;
        for (int k = 0; k < Round; k++)
        {
            var way = new Vector2(RiverNoise.Wave(k / (float)Round + 0.25f), RiverNoise.Wave(k / (float)Round));
            var from = still.at + new Vector2(way.x * still.half.x, way.y * still.half.y) * 0.8f;
            float reach = Mathf.Min(still.half.x, still.half.y) * 0.2f + 7f;
            way = way.normalized;
            if (k % 18 == 5 && Ankle(land, from, way, reach, out var stand)) life.stands.Add(stand);
            if (U(land, k, still.seed, 6) > 0.6f || !Edge(land, from, way, reach, out var edge)) continue;
            for (int n = 0; n < 2; n++)
            {
                var p = edge + way * (0.12f + 0.3f * U(land, k, n, 7)) + new Vector2(-way.y, way.x) * (1.6f * (U(land, k, n, 8) - 0.5f));
                var dives = p - way * (0.9f + 0.6f * U(land, k, n, 9));
                life.frogs.Add(new RiverFrog { sits = new Vector3(p.x, land.At(p).ground, p.y), dives = new Vector3(dives.x, still.level - 0.03f, dives.y), own = U(land, k, n, 10) });
            }
        }
    }

    static bool Edge(RiverLand land, Vector2 from, Vector2 way, float to, out Vector2 at)
    {
        at = from;
        if (land.At(from).Deep < 0.02f) return false;
        for (float off = 0f; off < to; off += 0.15f)
        {
            at = from + way * off;
            if (land.At(at).Deep < 0f) return true;
        }
        return false;
    }

    public static List<RiverTrack> Tracks(RiverLand land, RiverLife life)
    {
        var tracks = new List<RiverTrack>();
        for (int k = 0; k < life.stands.Count; k++) Walked(land, new Vector2(life.stands[k].x, life.stands[k].z), k, 26, 0.31f, 0.05f, 0.13f, false, tracks);
        int herd = 0;
        foreach (var course in land.courses)
            for (int k = 40; k < course.steps.Length - 40; k += 130)
            {
                var s = course.steps[k];
                if (s.half < 1.6f || s.fall > 0.2f) continue;
                float inner = s.bend > 0f ? 1f : -1f;
                Walked(land, s.at + new Vector2(-s.way.y, s.way.x) * (inner * (s.half + 0.4f)), 500 + herd++, 34, 0.42f, 0.1f, 0.06f, true, tracks);
            }
        return tracks;
    }

    static void Walked(RiverLand land, Vector2 from, int who, int many, float stride, float wide, float size, bool hoof, List<RiverTrack> tracks)
    {
        float turn = U(land, who, 0, 11);
        for (int way = 0; way < 12; way++)
        {
            var heads = new Vector2(RiverNoise.Wave(turn + way / 12f), RiverNoise.Wave(turn + way / 12f + 0.25f)).normalized;
            if (land.At(from + heads * 1.5f).Deep > -0.02f || land.At(from + heads * 1.5f).bare < 0.5f) continue;
            for (int n = 0; n < many; n++)
            {
                heads = (heads + new Vector2(-heads.y, heads.x) * (0.22f * RiverNoise.Along(land.seed + 190 + who, n / 5f))).normalized;
                from += heads * stride;
                var p = from + new Vector2(-heads.y, heads.x) * (n % 2 == 0 ? wide : -wide);
                var here = land.At(p);
                if (here.Deep > 0f || here.bare < 0.5f || here.gravel > 0.55f || here.beyond > 9f) continue;
                tracks.Add(new RiverTrack { at = p, ahead = heads, size = size, hoof = hoof });
            }
            return;
        }
    }
}
