using System;
using System.Collections.Generic;
using UnityEngine;

// Where a crew may stop on an ordinary island (#202), laid before its plants and kept clear of them: at the view the footpath climbs to, the one great thing of the island's kind, set beyond the view so a climber comes up facing it, and something to sit on; and in the lee, on flat dry ground as near a landing as it can be, an old ring of hearth stones with a seat, and a low curved wall between it and the weather. So a hearth always means: here the wind does not reach.
public static class IslandRests
{
    public struct Rest
    {
        public PlantedPiece piece;
        public float room;
    }

    struct Crown
    {
        public IslandPlant kind;
        public int shape;
        public float size, off, room, stem;
    }

    public const int CrownTries = 144;
    public const float LookEvery = 10f, HearthRoom = 2.9f, SeatOff = 2.7f, InFront = 0.1f, NearLanding = 260f, FromTheSea = 14f;

    static Crown C(IslandPlant kind, float size, float off, float room, float stem, int shape = 0) => new Crown { kind = kind, shape = shape, size = size, off = off, room = room, stem = stem };

    static Crown? CrownOf(string biome) => biome switch
    {
        PlantFields.SaltBiome => C(IslandPlant.DesertRose, 1.15f, 6.5f, 2.2f, 1.2f),
        "ice" => C(IslandPlant.IceWindow, 1.2f, 7.5f, 3f, 0f),
        "glass" => C(IslandPlant.LightningTree, 1.55f, 7f, 2f, 0.35f, 2),
        "ashgarden" => C(IslandPlant.WarmPools, 1.1f, 7f, 3.6f, 0f),
        "rust" => C(IslandPlant.NailStone, 1.15f, 6.5f, 2.6f, 1.4f),
        "whalefall" => C(IslandPlant.JawGate, 1.05f, 6f, 2.6f, 0f),
        PlantFields.GiantBiome => C(IslandPlant.ShutEye, 1.5f, 9f, 5f, 2.2f),
        "dryreef" => C(IslandPlant.RainClam, 1.15f, 6f, 2.4f, 0f),
        "fungus" => C(IslandPlant.GiantCap, 1f, 6.5f, 1.4f, 0.55f, 3),
        "glowmoss" => C(IslandPlant.LanternTree, 1.15f, 7.5f, 2.2f, 0.8f, 2),
        "bamboo" => C(IslandPlant.WindFlutes, 1.1f, 6f, 2.4f, 0f),
        "geode" => C(IslandPlant.EggSeat, 1.1f, 6f, 2.8f, 0f),
        _ => null,
    };

    public static int SeatOf(string biome) => biome switch
    {
        "whalefall" => 2,
        PlantFields.SaltBiome or "ice" or "rust" or "dryreef" or "geode" or "organ" or "moor" or "birdmount" or "ashgarden" or PlantFields.GiantBiome => 1,
        _ => 0,
    };

    static Vector2 Way(float degrees) => new Vector2(Mathf.Sin(degrees * Mathf.Deg2Rad), Mathf.Cos(degrees * Mathf.Deg2Rad));

    static float Turn(Vector2 way) => Mathf.Repeat(Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, 360f);

    static Rest Put(IslandPlant kind, int shape, PlantPlace at, float size, float turn, float room, float stem) =>
        new Rest { room = room, piece = new PlantedPiece { kind = kind, shape = (byte)shape, at = new Vector3(at.p.x, at.height - 0.04f, at.p.y), size = size, high = size, turn = turn, up = Vector3.up, stem = stem } };

    public static List<Rest> Lay(PlantedIsland planted, Func<Vector2, PlantPlace> at, Func<Vector2, float, bool> free, float half)
    {
        var rests = new List<Rest>();
        if (planted.view.HasValue) AtTheView(planted, at, free, rests);
        InTheLee(planted, at, free, half, rests);
        return rests;
    }

    static bool Clear(List<Rest> rests, Vector2 p, float room)
    {
        foreach (var r in rests)
            if ((r.piece.Local - p).magnitude < r.room + room) return false;
        return true;
    }

    static void AtTheView(PlantedIsland planted, Func<Vector2, PlantPlace> at, Func<Vector2, float, bool> free, List<Rest> rests)
    {
        var view = planted.view.Value;
        var on = view.sqrMagnitude > 1f ? view.normalized : Vector2.up;
        var last = planted.trodden.Count > 0 ? planted.trodden[planted.trodden.Count - 1] : null;
        if (last != null && last.Count > 3 && (last[last.Count - 1] - last[last.Count - 4]).sqrMagnitude > 1f) on = (last[last.Count - 1] - last[last.Count - 4]).normalized;
        float ahead = Turn(on);
        if (CrownOf(planted.biome) is Crown c)
        {
            Rest? best = null;
            float most = float.MinValue;
            for (int k = 0; k < CrownTries; k++)
            {
                float turned = (k % 2 == 0 ? 1f : -1f) * ((k % 16 + 1) / 2) * 22.5f, off = c.off + k / 16 * 3f;
                var here = at(view + Way(ahead + turned) * off);
                if (!here.Dry || here.height < 1f || here.slope > 0.75f || here.round <= 0f || here.way < c.room * 0.6f || !free(here.p, c.room * 0.8f)) continue;
                float good = -Mathf.Abs(turned) * 0.012f - 2.5f * here.slope - 0.2f * (off - c.off) + 0.15f * here.height;
                if (good <= most) continue;
                most = good;
                best = Put(c.kind, c.shape, here, c.size, Turn(view - here.p), c.room, c.stem);
            }
            if (best.HasValue) rests.Add(best.Value);
        }
        Rest? seat = null;
        float flattest = 0.5f;
        for (int k = 0; k < 16; k++)
        {
            var aside = Way(ahead + 60f + k * 22.5f);
            if (Vector2.Dot(aside, planted.looksOver) > InFront) continue;
            var here = at(view + aside * SeatOff);
            if (!here.Dry || here.slope >= flattest || here.way < 0.7f || !free(here.p, 0.7f) || !Clear(rests, here.p, 0.8f)) continue;
            flattest = here.slope;
            seat = Put(IslandPlant.Seat, SeatOf(planted.biome), here, 1f, Turn(here.p - view), 1.15f, 0f);
        }
        if (seat.HasValue) rests.Add(seat.Value);
    }

    static void InTheLee(PlantedIsland planted, Func<Vector2, PlantPlace> at, Func<Vector2, float, bool> free, float half, List<Rest> rests)
    {
        if (planted.rounds.Count == 0) return;
        PlantPlace best = default;
        float most = 0f;
        for (float y = -half; y < half; y += LookEvery)
            for (float x = -half; x < half; x += LookEvery)
            {
                var p = new Vector2(x, y);
                float near = (planted.rounds[0].at - p).magnitude;
                if (near > NearLanding) continue;
                var here = at(p);
                if (!here.Dry || here.height < 1.4f || here.slope > 0.16f || here.ashore < FromTheSea || here.way < 4f || here.round < 4f || here.wet > 0.1f) continue;
                float good = 1f + 1.6f * here.sheltered - 1.2f * here.exposed - 0.5f * here.weather - 0.4f * near / NearLanding - 0.25f * Vector2.Dot(p / half, planted.weatherFrom) - 1.5f * here.slope;
                if (good <= most || !free(p, HearthRoom) || !Clear(rests, p, HearthRoom)) continue;
                most = good;
                best = here;
            }
        if (most <= 0f) return;
        float from = Turn(planted.weatherFrom);
        rests.Add(Put(IslandPlant.Hearth, 0, best, 1f, planted.seed % 360, HearthRoom, 0f));
        var seat = at(best.p + Way(from + 75f) * 1.5f);
        rests.Add(Put(IslandPlant.Seat, SeatOf(planted.biome), seat, 1f, Turn(best.p - seat.p), 0.9f, 0f));
        rests.Add(Put(IslandPlant.WindWall, 0, best, 1.05f, from + 180f, HearthRoom, 0f));
    }
}
