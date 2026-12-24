// Where everything small stands in the city under the sea (brief 316): corals by depth and by how the rock lies, in heaps with bare rock between; weed on the houses; kelp in two banks along every current, leaning the way it runs; gardens of anemones; and nothing in a door, a pen or a street.
using System.Collections.Generic;
using UnityEngine;

public struct DeepThing
{
    public string shape;
    public Vector3 at, up;
    public float turn, size, gives;
    public Color colour;
}

public sealed class DeepGrowth
{
    readonly DeepField field;
    readonly DeepTown town;
    public readonly List<DeepThing> things = new();
    public readonly List<(Vector3 at, float high, Vector3 lean, float turn)> kelp = new();

    static readonly Color[] Bright = { new(0.86f, 0.6f, 0.28f), new(0.86f, 0.42f, 0.5f), new(0.7f, 0.5f, 0.72f), new(0.92f, 0.84f, 0.62f), new(0.55f, 0.62f, 0.32f), new(0.9f, 0.5f, 0.3f), new(0.35f, 0.6f, 0.62f), new(0.78f, 0.7f, 0.32f) };

    public DeepGrowth(DeepField field)
    {
        this.field = field;
        town = field.town;
    }

    static float U(Vector3 p, int salt) => GorgeNoise.Hash(Mathf.FloorToInt(p.x * 50f), Mathf.FloorToInt(p.y * 50f), Mathf.FloorToInt(p.z * 50f), salt);

    bool Kept(Vector3 p, float size)
    {
        town.currents.At(p, out float off);
        if (off < 1.5f + size) return true;
        foreach (var (at, wide, _) in town.pens)
            if (Mathf.Abs(p.y - at.y) < 3f && new Vector2(p.x - at.x, p.z - at.z).magnitude < wide + 0.8f) return true;
        if (field.Homes(p + Vector3.up * 0.4f, out int h) < 0.3f + size * 0.5f) return true;
        foreach (var home in field.homes)
        {
            var l = home.home.Local(p);
            if (home.home.hull is { } hull && Mathf.Abs(l.x) < hull.half + 0.4f && Mathf.Abs(l.z) < hull.beam + 0.5f && l.y > -1f && l.y < hull.high) return true;
            if ((l - (home.home.lo + home.home.hi) * 0.5f).magnitude > 13f) continue;
            foreach (var hole in home.home.holes)
                if (hole.wide > 0.5f && (l - hole.at - hole.way * 0.9f).magnitude < 1.5f + size) return true;
            foreach (var r in home.home.rooms)
                if ((l - r).magnitude < 2.1f) return true;
        }
        foreach (bool upper in new[] { true, false })
            if ((p - DeepRock.BellAt(upper)).magnitude < 5f) return true;
        return false;
    }

    struct Family { public float near, kind, hue; }

    static Family Of(Vector3 p)
    {
        const float wide = 4.6f;
        var best = new Family { near = 0f };
        int i = Mathf.FloorToInt(p.x / wide), j = Mathf.FloorToInt(p.y / wide), k = Mathf.FloorToInt(p.z / wide);
        for (int c = -1; c <= 1; c++)
            for (int b = -1; b <= 1; b++)
                for (int a = -1; a <= 1; a++)
                {
                    float H(int salt) => GorgeNoise.Hash(i + a, j + b, k + c, 32450 + salt);
                    if (H(0) > 0.72f) continue;
                    var at = new Vector3(i + a + 0.2f + 0.6f * H(1), j + b + 0.2f + 0.6f * H(2), k + c + 0.2f + 0.6f * H(3)) * wide;
                    float near = 1f - (p - at).magnitude / (1.7f + 1.9f * H(4));
                    if (near > best.near) best = new Family { near = near, kind = H(5), hue = H(6) };
                }
        return best;
    }

    Vector3 Feeds(Vector3 p, out bool fed)
    {
        var way = town.currents.Nearest(p, out float off);
        bool open = p.z > DeepRock.Edge(p.x) - 3f;
        fed = off < 8f || open;
        return off < 11f ? way : new Vector3(1f, 0.12f, -(DeepRock.Edge(p.x + 1f) - DeepRock.Edge(p.x - 1f)) * -0.5f).normalized;
    }

    static float Broadside(Vector3 up, Vector3 way)
    {
        var side = (Mathf.Abs(up.y) > 0.99f ? Vector3.right : Vector3.Cross(Vector3.up, up)).normalized;
        return Mathf.Atan2(-Vector3.Dot(way, side), Vector3.Dot(way, Vector3.Cross(side, up))) * Mathf.Rad2Deg;
    }

    public void OnRock(Vector3 p, Vector3 n, bool sand)
    {
        float u = U(p, 32401), heap = DeepSums.Mottle(p, 5.5f, 32402) + 0.5f * DeepSums.Mottle(p, 2.1f, 32403), depth = -p.y;
        bool grotto = p.z < DeepRock.Edge(p.x) - 9f && depth > 11f;
        if (sand)
        {
            if (u < 0.012f && !grotto) Lay(p, n, U(p, 1) < 0.5f ? "weed0" : "weed1", 0.5f + 0.5f * U(p, 2), DeepTown.Olive, 0.1f);
            else if (u > 0.965f && u < 0.99f) Lay(p, Vector3.up, U(p, 1) < 0.35f ? "brain0" : U(p, 1) < 0.6f ? "staghorn1" : U(p, 1) < 0.8f ? "sponge0" : "lettuce1", 0.16f + 0.4f * U(p, 2) * U(p, 5), Bright[(int)(U(p, 3) * 7.9f)] * 0.85f, 0.2f);
            else if (u > 0.996f) Lay(p, Vector3.up, U(p, 1) < 0.5f ? "star" : "shell", 0.12f + 0.1f * U(p, 2), Bright[(int)(U(p, 3) * 7.9f)], 0f);
            return;
        }
        var family = Of(p);
        bool home = family.near > 0f;
        float much = (depth < 11f ? 0.55f : depth < 24f ? 0.42f : depth < 38f ? 0.26f : 0.16f) * (home ? 1.15f + 0.5f * family.near : 0.46f);
        if (grotto)
        {
            if (!home || u > 0.16f + 0.2f * family.near || n.y < -0.5f || p.y < DeepRock.GrottoFloor + 1f || !Sunned(p, n)) return;
            var fan = Feeds(p, out bool fed);
            float w = family.kind;
            if (!fed && w < 0.6f) return;
            Lay(p, (n + Vector3.up * 0.45f).normalized, w < 0.6f ? w < 0.3f ? "fan0" : "fan1" : w < 0.86f ? "sponge0" : "lettuce1", (0.55f + 1.5f * family.near) * (0.75f + 0.5f * U(p, 32413)), Bright[(int)(family.hue * 2.99f)] * (0.9f + 0.2f * U(p, 32414)), 0.4f, fan);
            return;
        }
        if (u > much * Mathf.Clamp01(0.6f + heap * 1.4f)) return;
        float v = home && U(p, 32415) < 0.84f ? family.kind : U(p, 32404), size = home ? (0.32f + 1.15f * family.near) * (0.6f + 0.7f * U(p, 32405)) : 0.3f + 0.55f * U(p, 32405) * U(p, 32406);
        int variant = U(p, 32416) < 0.5f ? 0 : 1;
        string shape;
        if (depth < 11f) shape = n.y < 0.5f ? v < 0.5f ? "lettuce" : "staghorn" : v < 0.4f ? "staghorn" : v < 0.5f ? "table" : v < 0.7f ? "brain" : v < 0.88f ? "lettuce" : "weed";
        else if (depth < 24f) shape = n.y < 0.45f ? v < 0.42f ? "fan" : v < 0.6f ? "sponge" : v < 0.85f ? "lettuce" : "weed" : v < 0.25f ? "table" : v < 0.5f ? "staghorn" : v < 0.7f ? "brain" : "sponge";
        else shape = n.y < 0.45f ? v < 0.6f ? "fan" : v < 0.85f ? "sponge" : "weed" : v < 0.5f ? "sponge" : v < 0.75f ? "weed" : "brain";
        var way = Vector3.zero;
        if (shape == "fan")
        {
            way = Feeds(p, out bool fed);
            if (!home || !fed) return;
            size *= 1.35f;
        }
        if (shape == "table") size *= 1.2f;
        if (n.y < -0.35f && shape != "fan" && shape != "sponge") return;
        var bright = Bright[(int)(Mathf.Clamp01(home ? family.hue + 0.07f * (U(p, 32408) - 0.5f) : 0.5f + 0.55f * DeepSums.Mottle(p, 4f, 32407)) * 7.99f)];
        if (shape == "weed") bright = v > 0.9f ? DeepTown.Gold : DeepTown.Olive;
        Lay(p, shape is "fan" or "sponge" or "lettuce" ? (n + Vector3.up * 0.35f).normalized : (n + Vector3.up * 1.4f).normalized, shape + variant, size, bright, size, way);
    }

    static readonly Vector3 Noon = new Vector3(0.297f, 0.859f, 0.416f);

    bool Sunned(Vector3 p, Vector3 n) => field.Clear(p + n * 0.5f, Noon, 30f) > 0f || field.Clear(p + n * 0.5f, new Vector3(0.05f, 1f, 0.05f), 30f) > 0f;

    void Lay(Vector3 p, Vector3 up, string shape, float size, Color c, float room, Vector3 way = default)
    {
        if (Kept(p, room * 0.6f)) return;
        things.Add(new DeepThing { shape = shape, at = p - up * 0.04f, up = up, turn = way == default ? U(p, 32410) * 360f : Broadside(up, way) + 24f * (U(p, 32410) - 0.5f), size = size, colour = c * (0.8f + 0.35f * U(p, 32411)) });
    }

    public void OnHome(DeepHome h, Vector3 local, Vector3 n)
    {
        if (n.y < -0.1f || U(local, 32420) > 0.03f) return;
        foreach (var hole in h.holes) if ((local - hole.at).magnitude < hole.wide + 0.5f) return;
        foreach (var r in h.rooms) if ((local - r).magnitude < 1.9f) return;
        foreach (var (c, r) in h.eggs) if (DeepSums.Egg(local, c, r - Vector3.one * 0.12f) < 0f) return;
        foreach (var (c, r) in h.open) if (DeepSums.Egg(local, c, r + Vector3.one * 0.3f) < 0f) return;
        float v = U(local, 32421);
        string shape = v < 0.3f ? "weed0" : v < 0.5f ? "staghorn1" : v < 0.68f ? "lettuce0" : v < 0.82f ? "sponge1" : v < 0.92f ? "brain0" : "fan1";
        things.Add(new DeepThing { shape = shape, at = h.World(local), up = h.Turned((n + Vector3.up * 0.5f).normalized), turn = v * 999f, size = 0.22f + 0.38f * U(local, 32422), colour = shape == "weed0" ? DeepTown.Olive : Color.Lerp(h.second, Bright[(int)(U(local, 32423) * 7.9f)], 0.5f) });
    }

    public void Road()
    {
        var fall = town.currents.lines[0].at;
        for (int i = 44; i + 2 < fall.Length; i++)
            for (int s = -1; s <= 1; s += 2)
            {
                float u = Seeded.Unit(32440, i, s + 2), v = Seeded.Unit(32441, i, s + 2);
                if (u > 0.8f || fall[i].y > -8f) continue;
                var way = (fall[i + 1] - fall[i - 1]).normalized;
                var p = fall[i] + new Vector3(s * (2.6f + 2.4f * v), 0f, 0f);
                float gone = 0f;
                while (gone < 14f && field.Rock(p) > 0f) { p.z -= 0.25f; gone += 0.25f; }
                if (gone is < 1f or >= 14f || field.Homes(p + Vector3.forward, out _) < 0.6f) continue;
                kelp.Add((p, Mathf.Min(gone * 0.75f + 1.6f, 7f), (way * 0.8f + Vector3.forward * 0.9f) * 1.15f, u * 700f));
            }
    }

    public void RoundTheCorner()
    {
        for (float x = -55f; x > -126f; x -= 0.48f)
            for (int s = 0; s < 2; s++)
            {
                float u = Seeded.Unit(32445, Mathf.RoundToInt(x * 10f), s), v = Seeded.Unit(32446, Mathf.RoundToInt(x * 10f), s);
                if (u > 0.9f) continue;
                var p = DeepRock.OnWall(x + u, DeepRock.Road + 1.5f, s == 0 ? 0.9f + 0.7f * v : 6.1f + 0.9f * v);
                float g = Ground(p, 5f);
                if (float.IsNaN(g) || field.Homes(p, out _) < 0.6f) continue;
                var way = (DeepRock.OnWall(x - 1f, 0f, 0f) - DeepRock.OnWall(x + 1f, 0f, 0f)).normalized;
                kelp.Add((new Vector3(p.x, g - 0.1f, p.z), 3f + 3.4f * v, way * (0.55f + 0.25f * u), u * 700f));
            }
    }

    float Ground(Vector3 p, float most)
    {
        for (float down = 0f; down < most; down += 0.25f)
            if (field.Rock(p + Vector3.down * down) < 0f) return p.y - down;
        return float.NaN;
    }

    public void Banks()
    {
        foreach (var line in town.currents.lines)
            for (int i = 1; i + 1 < line.at.Length; i++)
                for (int s = 0; s < 4; s++)
                {
                    var way = (line.at[i + 1] - line.at[i - 1]).normalized;
                    var side = Vector3.Cross(Vector3.up, way);
                    if (side.magnitude < 0.45f) continue;
                    float u = Seeded.Unit(32430, i * 4 + s, line.name.Length), v = Seeded.Unit(32431, i * 4 + s, line.name.Length);
                    float clump = DeepSums.Mottle(line.at[i] + side * ((s & 1) * 9f), 3.2f, 32432);
                    if (u > 0.4f + 1.25f * clump) continue;
                    var p = line.at[i] + side.normalized * ((s & 1) == 0 ? 1f : -1f) * (2.4f + 2.8f * v * v - 0.5f * clump) + way * (u - 0.3f) * 2.6f;
                    float g = Ground(p + Vector3.up * 0.5f, 9f);
                    if (float.IsNaN(g)) continue;
                    var foot = new Vector3(p.x, g - 0.1f, p.z);
                    if (field.Homes(foot + Vector3.up * 0.8f, out _) < 0.7f) continue;
                    town.currents.At(foot + Vector3.up * 2f, out float off);
                    if (off < 1.7f) continue;
                    if (foot.z < DeepRock.Edge(foot.x) - 9f && g < -20f && u > 0.12f) continue;
                    float high = foot.z < DeepRock.Edge(foot.x) - 9f && g < -20f ? 1.3f + v : Mathf.Min(1.2f + 3f * v + 2f * clump + (line.at[i].y - g) * 0.55f, -1.2f - g);
                    if (field.Rock(foot + Vector3.up * high) < 0.4f) high *= 0.5f;
                    if (high < 0.9f) continue;
                    kelp.Add((foot, high, new Vector3(way.x, 0f, way.z).normalized * (0.55f + 0.25f * u), u * 700f));
                }
    }

    public void Gardens()
    {
        foreach (var (mid, wide, deep, kind) in new[] { (DeepRock.OnWall(-33f, -22.4f, 3.6f), 5f, 1.3f, 0), (DeepRock.OnWall(-33.5f, -34.4f, 3.4f), 2.6f, 1.5f, 1), (new Vector3(-17f, -32.8f, -29f), 4f, 3f, 0), (new Vector3(-27f, -9.5f, -23f), 5f, 4f, 1), (new Vector3(33f, -32.8f, -49f), 3f, 3f, 0), (DeepRock.OnWall(-8f, -45f, 8f), 4f, 1.6f, 2) })
            for (float x = -wide; x <= wide; x += 1.05f)
                for (float z = -deep; z <= deep; z += 0.95f)
                {
                    var p = mid + new Vector3(x + 0.25f * (U(new Vector3(x, 1f, z), 5) - 0.5f), 1.5f, z);
                    float g = Ground(p, 4f);
                    if (float.IsNaN(g) || field.Homes(new Vector3(p.x, g + 0.4f, p.z), out _) < 0.6f) continue;
                    town.currents.At(new Vector3(p.x, g, p.z), out float off);
                    if (off < 1.7f) continue;
                    int row = Mathf.RoundToInt((z + deep) / 0.95f);
                    var c = Bright[(row * 2 + kind + 1) % 8];
                    things.Add(new DeepThing { shape = kind == 1 && row % 2 == 0 ? "sponge0" : kind == 2 ? "weed1" : "anemone", at = new Vector3(p.x, g, p.z), up = Vector3.up, turn = x * 90f + z * 31f, size = 0.6f + 0.35f * U(p, 6), colour = c });
                }
    }
}
