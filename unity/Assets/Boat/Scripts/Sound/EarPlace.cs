using UnityEngine;

// Where the ears are, told by 93 rays round them, three a frame, and the ground a little way off (-ears, #1445): how open it is, how much is roofed, where the opening lies, how much of the wind gets to the ears (a wall or a hill upwind, leaves about), how much of the sea, how high they stand; and how loud and how dull the wide sounds of outside (wind, sea, rain) come in through the walls and through the door. Plain sums, eased over half a second so no step in them is a jump.
public struct EarHit
{
    public float far;
    public Stuff stuff;
    public bool over;

    public EarHit(float far, Stuff stuff, bool over = false)
    {
        this.over = over;
        this.far = far;
        this.stuff = stuff;
    }

    public bool Hit => stuff != Stuff.None;
}

public static class EarRays
{
    public const float Reach = 60f, WallFrom = 9f, WallAt = 50f;
    public const int Level = 12, Raised = 8, High = 4, Low = 6, Round = Level + Raised + High + 1 + Low, Rounds = 3, Count = Round * Rounds, AFrame = 3, Stride = 35;
    public static readonly Vector3[] Ways = MakeWays();
    public static readonly float[] Shares = MakeShares();

    static Vector3[] MakeWays()
    {
        var ways = new Vector3[Count];
        int at = 0;
        for (int r = 0; r < Rounds; r++)
        {
            Ring(ways, ref at, Level, 1f, 10f * r);
            Ring(ways, ref at, Raised, 33f, 11f + 15f * r);
            Ring(ways, ref at, High, 62f, 30f * (r + 1));
            ways[at++] = Quaternion.Euler(12f * r, 120f * r, 0f) * Vector3.up;
            Ring(ways, ref at, Low - 1, -42f, 20f + 24f * r);
            ways[at++] = Vector3.down;
        }
        return ways;
    }

    static void Ring(Vector3[] ways, ref int at, int many, float up, float from)
    {
        float c = Mathf.Cos(up * Mathf.Deg2Rad), s = Mathf.Sin(up * Mathf.Deg2Rad);
        for (int i = 0; i < many; i++)
        {
            float a = (from + i * 360f / many) * Mathf.Deg2Rad;
            ways[at++] = new Vector3(Mathf.Sin(a) * c, s, Mathf.Cos(a) * c);
        }
    }

    static float[] MakeShares()
    {
        var shares = new float[Count];
        for (int k = 0; k < Count; k++)
        {
            int i = k % Round;
            shares[k] = (i < Level ? 0.31f / Level : i < Level + Raised ? 0.24f / Raised : i < Level + Raised + High ? 0.11f / High : i == Level + Raised + High ? 0.03f : i < Round - 1 ? 0.28f / (Low - 1) : 0.03f) / Rounds;
        }
        return shares;
    }

    public const float CanopyUp = 5f;

    public static EarHit Leafed(int ray, EarHit hit, float leafy) => !hit.Hit && Ways[ray].y > 0.5f && ray * 7 % 10 < leafy * 10f - 1f ? new EarHit(CanopyUp / Ways[ray].y, Stuff.Leaves) : hit;

    public static bool Upward(int ray) => ray % Round < Level + Raised + High + 1;

    public static int Next(int cast) => (int)((long)cast * Stride % Count);
}

public struct EarPlace
{
    public float open, roofed, wind, sea, height, leafy, inside, doorSharp, throughWalls, throughWallsHz, throughDoor;
    public Vector2 door;

    public static EarPlace Outdoors => new() { open = 1f, wind = 1f, sea = 1f, throughWalls = 1f, throughWallsHz = Farness.OpenHz };

    public const float WindFrom = 1.5f, WindClear = 24f, LeastWind = 0.12f, Cracks = 0.012f, LeastThrough = 0.15f, Ridge = 1.45f, RidgeAt = 18f;

    public static EarPlace Of(EarHit[] hits, Vector2 windFrom, float leafy, float lee, float height, float sea)
    {
        var p = new EarPlace { leafy = leafy, height = height };
        float all = 0f, above = 0f, roof = 0f, blown = 0f, blowing = 0f, db = 0f, hz = 0f, walls = 0f;
        var toDoor = Vector2.zero;
        for (int i = 0; i < EarRays.Count; i++)
        {
            if (!EarRays.Upward(i)) continue;
            var way = EarRays.Ways[i];
            float share = EarRays.Shares[i];
            var hit = hits[i];
            float clear = !hit.Hit ? 1f : Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(EarRays.WallFrom, EarRays.WallAt, hit.far));
            all += share;
            p.open += share * clear;
            toDoor += new Vector2(way.x, way.z) * (share * clear);
            if (way.y > 0.8f || way.y > 0.4f && hit.over)
            {
                above += share;
                if (hit.over && hit.stuff != Stuff.Leaves) roof += share * (1f - Mathf.InverseLerp(14f, 45f, hit.far));
            }
            if (hit.Hit)
            {
                float near = share * (1f - clear);
                walls += near;
                db += near * Stuffs.Through(hit.stuff) * Stuffs.Through(hit.stuff);
                hz += near * Mathf.Log(Stuffs.ThroughHz(hit.stuff));
            }
            if (way.y > 0.7f) continue;
            float along = Vector2.Dot(new Vector2(way.x, way.z).normalized, windFrom);
            if (along < 0.45f) continue;
            float reach = hit.Hit ? Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(WindFrom, WindClear, hit.far)) : 1f;
            if (hit.stuff == Stuff.Leaves) reach = Mathf.Max(reach, 0.5f);
            blown += along * reach;
            blowing += along;
        }
        p.open /= all;
        p.roofed = roof / above;
        p.inside = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.45f, 0.85f, p.roofed)) * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.75f, 0.4f, p.open));
        p.door = toDoor.sqrMagnitude > 1e-6f ? toDoor.normalized : Vector2.zero;
        p.doorSharp = Mathf.Clamp01(toDoor.magnitude / Mathf.Max(p.open * all, 1e-4f));
        float reached = blowing > 0f ? blown / blowing : 1f;
        float shaded = reached * (1f - 0.85f * lee) * (1f - 0.55f * leafy);
        float ridge = 1f + (Ridge - 1f) * Mathf.Clamp01(height / RidgeAt);
        p.wind = Mathf.Max(LeastWind, shaded) * ridge;
        p.sea = Mathf.Clamp01(sea * Mathf.Lerp(0.35f, 1f, Mathf.Sqrt(Mathf.Clamp01(p.open * 1.25f))));
        float through = walls > 0f ? Mathf.Sqrt(db / walls) : 1f, throughHz = walls > 0f ? Mathf.Exp(hz / walls) : Farness.OpenHz;
        p.throughWalls = Mathf.Lerp(1f, Mathf.Max(through, LeastThrough), p.inside);
        p.throughWallsHz = Farness.OpenHz * Mathf.Pow(throughHz / Farness.OpenHz, p.inside);
        p.throughDoor = p.inside * Mathf.Sqrt(Mathf.Clamp01(Cracks + p.open * 1.8f));
        return p;
    }

    public static EarPlace Eased(EarPlace from, EarPlace to, float k)
    {
        var door = Vector2.Lerp(from.door, to.door, k);
        return new EarPlace
        {
            open = Mathf.Lerp(from.open, to.open, k),
            roofed = Mathf.Lerp(from.roofed, to.roofed, k),
            wind = Mathf.Lerp(from.wind, to.wind, k),
            sea = Mathf.Lerp(from.sea, to.sea, k),
            height = Mathf.Lerp(from.height, to.height, k),
            leafy = Mathf.Lerp(from.leafy, to.leafy, k),
            inside = Mathf.Lerp(from.inside, to.inside, k),
            doorSharp = Mathf.Lerp(from.doorSharp, to.doorSharp, k),
            throughWalls = Mathf.Lerp(from.throughWalls, to.throughWalls, k),
            throughWallsHz = Mathf.Exp(Mathf.Lerp(Mathf.Log(from.throughWallsHz), Mathf.Log(to.throughWallsHz), k)),
            throughDoor = Mathf.Lerp(from.throughDoor, to.throughDoor, k),
            door = door.sqrMagnitude > 1e-6f ? door.normalized : to.door,
        };
    }

    public const float Settles = 0.5f, Stills = 0.3f;

    public static float Share(float dt) => 1f - Mathf.Exp(-Mathf.Max(dt, 0f) / Settles);

    public float Lee => Mathf.Lerp(wind, 1f, inside);

    public float Still => Mathf.Lerp(Mathf.Lerp(Stills, 1f, Mathf.Clamp01(wind)), 1f, inside);

    public float WindHeard(float air) => SeaRecipes.WindLoud(air * Lee) * Still;

    public float WindHz(float air) => Mathf.Clamp(700f * Mathf.Pow(Mathf.Max(air * wind, 0.5f), 0.95f) * (1f - 0.35f * leafy), 500f, Farness.OpenHz);

    public float SeaHeard => Mathf.Lerp(sea, 1f, inside);

    public float SeaHz => Farness.OpenHz * Mathf.Pow(900f / Farness.OpenHz, 1f - SeaHeard);
}

public static class LandRound
{
    public const int Bearings = 8;
    public const float RidgeRing = 45f;
    public static readonly float[] Steps = { 8f, 18f, 35f, 65f, 120f, 220f, 400f };

    public static float Horizon(Vector2 from, float eye, Vector2 way, System.Func<Vector2, float> ground, float sea, out float shore, out float land)
    {
        float most = 0f;
        shore = -1f;
        land = 0f;
        float before = 0f;
        foreach (float d in Steps)
        {
            float high = ground(from + way * d);
            if (high > sea) land += d - before;
            else if (shore < 0f) shore = d;
            most = Mathf.Max(most, (high - eye) / d);
            before = d;
        }
        return Mathf.Atan(most) * Mathf.Rad2Deg;
    }

    public static float Lee(float horizonDegrees) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(4f, 24f, horizonDegrees));

    public static float SeaOver(float horizonDegrees, float shore) => shore < 0f ? 0.06f : Mathf.Lerp(1f, 0.12f, Mathf.InverseLerp(1f, 14f, horizonDegrees)) / (1f + shore / 600f);

    public static float Over(Vector2 from, float eye, System.Func<Vector2, float> ground, float sea)
    {
        float round = 0f;
        for (int i = 0; i < Bearings; i++)
        {
            float a = i * Mathf.PI * 2f / Bearings;
            round += Mathf.Max(ground(from + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * RidgeRing), sea);
        }
        return Mathf.Max(0f, eye - 1.6f - round / Bearings);
    }
}
