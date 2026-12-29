using System.Collections.Generic;
using UnityEngine;

// The way out of a building's door as feet have it (#1785): what is underfoot from the sill outward, a part of the building or the ground (Underfoot), the greatest drop on it (Drop) and how far the ground stands over it (Buried); a house under its own raised street lifted to it (StreetOver) and joined to it (Causeway); the height a building's floor must stand at to clear the ground under its flat floors and at its door (Clears); and steps laid where the drop is more than a stride, in the stuff of what the door stands on, down to the ground (Steps).
public static class KitDoorstep
{
    public const float Stride = 0.3f, Rise = 0.2f, Tread = 0.32f, Every = 0.1f, Foot = 0.13f, OutTo = 7f, Beside = 0.15f, ClearOver = 0.02f, BeforeTheDoor = 1.2f, FloorThick = 0.6f, FloorHighest = 2.5f, FloorLeast = 1f, DeepestSteps = 4.5f;
    public const float CausewayLongest = 6f, CausewayIn = 0.6f, CausewayOver = 0.3f, RaisedMost = 3.5f;
    public const int Flights = 6;

    static bool TopAt(KitSolid s, float x, float z, float under, out float top)
    {
        top = float.MinValue;
        var back = Quaternion.Inverse(s.turn);
        Vector3 from = back * (new Vector3(x, under, z) - s.at), way = back * Vector3.down;
        float enter = 0f, leave = float.MaxValue;
        for (int k = 0; k < 3; k++)
        {
            float half = s.size[k] * 0.5f;
            if (Mathf.Abs(way[k]) < 1e-5f)
            {
                if (Mathf.Abs(from[k]) > half) return false;
                continue;
            }
            float a = (-half - from[k]) / way[k], b = (half - from[k]) / way[k];
            enter = Mathf.Max(enter, Mathf.Min(a, b));
            leave = Mathf.Min(leave, Mathf.Max(a, b));
        }
        if (enter > leave || leave < 0f) return false;
        top = under - enter;
        return true;
    }

    static (float high, string look) Stood(List<KitSolid> near, KitDoor d, float z, float under, float bare)
    {
        var best = (high: bare, look: (string)null);
        for (int i = 0; i < near.Count * 3; i++)
        {
            int k = i % 3 - 1;
            var s = near[i / 3];
            if (TopAt(s, d.at.x + k * 0.03f, z + k * Foot, under, out float top) && top > best.high) best = (top, s.look);
        }
        return best;
    }

    public static List<(float z, float high, float ground, string look)> Underfoot(KitRecipe r, KitDoor d, Vector3 corner, Vector2 front, bool mirrored, System.Func<Vector2, float> ground)
    {
        var near = r.near.FindAll(s =>
        {
            s.Bounds(out var lo, out var hi);
            return lo.x < d.at.x && hi.x > d.at.x && lo.z < d.at.z + 0.5f && lo.y < d.at.y + Stride;
        });
        var way = new List<(float, float, float, string)>();
        float at = d.at.y;
        for (float out_ = 0f; out_ <= OutTo; out_ += Every)
        {
            float z = d.at.z - out_, bare = ground(KitOnGround.Placed(r, corner, front, mirrored, d.at.x, z)) - corner.y;
            var (high, look) = Stood(near, d, z, at + Stride, bare);
            way.Add((z, high, bare, look));
            at = high;
        }
        return way;
    }

    public static float Drop(List<(float z, float high, float ground, string look)> way, float sill, out int where)
    {
        float most = 0f, at = sill;
        where = 0;
        for (int i = 0; i < way.Count; i++)
        {
            if ((i == 0 || way[i - 1].look != null) && at - way[i].high > most) (most, where) = (at - way[i].high, i);
            at = way[i].high;
        }
        return most;
    }

    public static float Buried(List<(float z, float high, float ground, string look)> way, float sill)
    {
        float most = 0f;
        for (int i = 0; i < way.Count && i * Every < BeforeTheDoor; i++) most = Mathf.Max(most, way[i].ground - sill);
        return most;
    }

    static IEnumerable<(float x, float z)> Over(Vector3 lo, Vector3 hi)
    {
        int nx = Mathf.CeilToInt(hi.x - lo.x), nz = Mathf.CeilToInt(hi.z - lo.z);
        for (int i = 0; i < (nx + 1) * (nz + 1); i++) yield return (Mathf.Min(lo.x + i % (nx + 1), hi.x), Mathf.Min(lo.z + i / (nx + 1), hi.z));
    }

    public static float Clears(KitRecipe r, Vector3 corner, Vector2 front, bool mirrored, System.Func<Vector2, float> ground)
    {
        float most = float.MinValue;
        foreach (var s in r.near)
        {
            s.Bounds(out var lo, out var hi);
            if (hi.y > FloorHighest || hi.x - lo.x < FloorLeast || hi.z - lo.z < FloorLeast || hi.y - lo.y > FloorThick) continue;
            foreach (var (x, z) in Over(lo, hi)) most = Mathf.Max(most, ground(KitOnGround.Placed(r, corner, front, mirrored, x, z)) + ClearOver - hi.y);
        }
        foreach (var d in r.doors) most = Mathf.Max(most, AtTheDoor(r, d, corner, front, mirrored, ground));
        return most;
    }

    public static float AtTheDoor(KitRecipe r, KitDoor d, Vector3 corner, Vector2 front, bool mirrored, System.Func<Vector2, float> ground)
    {
        float most = float.MinValue;
        for (float out_ = 0f; out_ < BeforeTheDoor; out_ += 0.3f) most = Mathf.Max(most, ground(KitOnGround.Placed(r, corner, front, mirrored, d.at.x, d.at.z - out_)) - d.at.y);
        return most;
    }

    public static int Steps(KitRecipe r, Vector3 corner, Vector2 front, bool mirrored, System.Func<Vector2, float> ground, string poles = null)
    {
        int laid = 0;
        foreach (var d in r.doors.ToArray())
            for (int flight = 0; flight < Flights; flight++)
            {
                int steps = Flight(r, d, Underfoot(r, d, corner, front, mirrored, ground), poles);
                if (steps == 0) break;
                laid += steps;
            }
        return laid;
    }

    static (float high, float away) StreetAt(CityStreet street, Vector2 at)
    {
        var best = (high: 0f, away: float.MaxValue);
        var line = street.way.points;
        for (int i = 1; i < line.Count; i++)
        {
            Vector2 a = new Vector2(line[i - 1].x, line[i - 1].z), along = new Vector2(line[i].x, line[i].z) - a;
            float t = Mathf.Clamp01(Vector2.Dot(at - a, along) / Mathf.Max(1e-4f, along.sqrMagnitude)), far = (a + along * t - at).magnitude - street.way.halfWidth;
            if (far < best.away) best = (Mathf.Lerp(line[i - 1].y, line[i].y, t), far);
        }
        return best;
    }

    public static System.Func<Vector2, float> WithItsStreet(CityPlot p, System.Func<Vector2, float> ground)
    {
        if (p.street == null || !p.street.level) return ground;
        return at =>
        {
            var (high, away) = StreetAt(p.street, at);
            return away <= CausewayOver ? Mathf.Max(ground(at), high) : ground(at);
        };
    }

    public static bool StreetOver(CityPlot p, Vector2 before, float floor, out float high, out float away)
    {
        high = floor;
        away = float.MaxValue;
        if (p.street == null || !p.street.level) return false;
        (high, away) = StreetAt(p.street, before);
        away = Mathf.Max(0f, away);
        return away <= CausewayLongest && high > floor + Stride && high <= floor + RaisedMost;
    }

    public const float BoardsOver = 0.07f, BoardsThick = 0.08f, BoardWide = 0.27f, BoardPost = 0.18f, BoardPostsEvery = 2.4f;

    static void OnPosts(KitRecipe r, float x, float wide, float away, EarthworkLooks looks)
    {
        float from = CausewayIn, length = away + CausewayIn + CausewayOver, across = wide + Beside * 4f, y = BoardsOver + BoardsThick * 0.5f;
        int boards = Mathf.Max(2, Mathf.RoundToInt(length / BoardWide)), posts = Mathf.Max(1, Mathf.CeilToInt(length / BoardPostsEvery));
        r.Begin(KitPart.Floor, looks.old);
        for (int k = 0; k < boards; k++)
            r.near.Add(new KitSolid(SolidShape.Box, k % 3 == 1 ? looks.stone : looks.old, r.parts.Count - 1, new Vector3(x, y, from - length * (k + 0.5f) / boards), new Vector3(across, BoardsThick, length / boards - 0.016f), Quaternion.identity, 0, 0f, BoneForm.Plain));
        for (int k = 0; k <= posts; k++)
            foreach (float side in new[] { -0.44f, 0.44f })
                r.near.Add(new KitSolid(SolidShape.Round, looks.boarded, r.parts.Count - 1, new Vector3(x + across * side, BoardsOver * 0.5f, from - 0.15f - (length - 0.3f) * k / posts), new Vector3(BoardPost, BoardsOver, BoardPost), Quaternion.identity, 0, 0f, BoneForm.Plain));
    }

    public static void Causeway(KitRecipe r, float x, float wide, float away, string look, EarthworkLooks looks)
    {
        if (looks?.boarded != null)
        {
            OnPosts(r, x, wide, away, looks);
            return;
        }
        r.Begin(KitPart.Floor, look);
        r.near.Add(new KitSolid(SolidShape.Box, look, r.parts.Count - 1, new Vector3(x, -0.06f, (CausewayIn - away - CausewayOver) * 0.5f), new Vector3(wide + Beside * 4f, 0.12f, away + CausewayIn + CausewayOver), Quaternion.identity, 0, 0f, BoneForm.Plain));
    }

    public const float Rung = 0.12f;

    static string LookOf(KitRecipe r, List<(float z, float high, float ground, string look)> way, int where)
    {
        for (int i = where - 1; i >= 0; i--)
            if (way[i].look != null) return way[i].look;
        return r.near[0].look;
    }

    static int Flight(KitRecipe r, KitDoor d, List<(float z, float high, float ground, string look)> way, string poles)
    {
        float drop = Drop(way, d.at.y, out int where);
        if (drop <= Stride || drop > DeepestSteps) return 0;
        float from = where > 0 ? way[where - 1].high : d.at.y, z = where > 0 ? way[where - 1].z - Foot : d.at.z, wide = d.wide + Beside * 2f;
        string look = LookOf(r, way, where);
        for (int k = 1; ; k++)
        {
            float top = from - k * Rise, near = z - (k - 1) * Tread, bare = way[Mathf.Clamp(Mathf.RoundToInt((d.at.z - near + Tread) / Every), 0, way.Count - 1)].ground;
            if (top <= bare + 0.03f || k * Rise > DeepestSteps + 1f) return k - 1;
            r.Begin(KitPart.Stair, poles ?? look);
            if (poles != null)
            {
                foreach (float off in new[] { 0.28f, 0.72f }) r.near.Add(new KitSolid(SolidShape.Round, poles, r.parts.Count - 1, new Vector3(d.at.x, top - Rung * 0.5f, near - Tread * off), new Vector3(Rung, wide, Rung), Quaternion.Euler(0f, 0f, 90f), 0, 0f, BoneForm.Plain));
                continue;
            }
            r.near.Add(new KitSolid(SolidShape.Box, look, r.parts.Count - 1, new Vector3(d.at.x, (top + bare) * 0.5f - 0.1f, near - Tread * 0.5f), new Vector3(wide, top - bare + 0.2f, Tread + 0.02f), Quaternion.identity, 0, 0f, BoneForm.Plain));
        }
    }
}
